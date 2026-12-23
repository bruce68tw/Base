using Base.Enums;
using Base.Interfaces;
using Base.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;

namespace BaseApi.Services
{
    /// <summary>在網站啟動後輪詢管理庫背景工作，並接收手動喚醒。</summary>
    public class CmdMgrSvc(IServiceScopeFactory scopeFactory, IHostEnvironment environment,
        IHostApplicationLifetime lifetime, CmdMgrWakeSvc wakeSvc) : BackgroundService
    {
        // 只接受應用組件中名稱唯一的具體工作類別。
        private readonly Dictionary<string, Type> jobTypes = Assembly.Load(new AssemblyName(environment.ApplicationName)).GetTypes()
            .Where(type => typeof(ICmdJobSvc).IsAssignableFrom(type) &&
                !type.IsAbstract && !type.ContainsGenericParameters)
            .GroupBy(type => type.Name, StringComparer.Ordinal)
            .Where(group => group.Count() == 1)
            .ToDictionary(group => group.Key, group => group.Single(), StringComparer.Ordinal);

        protected override async Task ExecuteAsync(CancellationToken ct)
        {
            // 等網站完成初始化，各工作才能使用管理庫。
            var started = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
            using var registration = lifetime.ApplicationStarted.Register(() => started.TrySetResult());
            await started.Task.WaitAsync(ct);

            var mgrStartTime = DateTime.Now;
            while (!ct.IsCancellationRequested)
            {
                try
                {
                    await RunJobsA(mgrStartTime, ct);
                }
                catch (OperationCanceledException) when (ct.IsCancellationRequested)
                {
                    return;
                }
                catch (Exception error)
                {
                    _Log.Error("背景工作 XpCmdJob 執行失敗：" + error.GetType().Name);
                }

                await wakeSvc.WaitA(TimeSpan.FromMinutes(1), ct);
            }
        }

        private sealed record JobTmp(string Id, DateTime? EndTime, double GapMinutes,
            bool IsWake);

        private async Task RunJobsA(DateTime mgrStartTime, CancellationToken ct)
        {
            ct.ThrowIfCancellationRequested();
            var jobs = new List<JobTmp>();
            await using (var db = new Db())
            {
                using var reader = await db.GetReaderA($@"
select Id, EndTime, GapMinutes, IsWake
from XpCmdJob
where Status=1
and JobStatus != '{JobStatusEstr.Run}'
order by IsWake desc, Sort
");
                if (reader == null)return;
                while (reader.Read())
                {
                    jobs.Add(new JobTmp(
                        Convert.ToString(reader["Id"])!,
                        reader["EndTime"] is DBNull ? null : Convert.ToDateTime(reader["EndTime"]),
                        Convert.ToDouble(reader["GapMinutes"]),
                        Convert.ToBoolean(reader["IsWake"])));
                }
            }

            var now = DateTime.Now;
            foreach (var job in jobs)
            {
                ct.ThrowIfCancellationRequested();
                if (!job.IsWake && (_Fun.IsDev ||
                    now < (job.EndTime ?? mgrStartTime).AddMinutes(job.GapMinutes)))
                    continue;
                if (jobTypes.TryGetValue(job.Id, out var jobType))
                    await RunJobA(job, jobType, ct);
            }
        }

        private async Task RunJobA(JobTmp jobTmp, Type jobType, CancellationToken ct)
        {
            await using (var db = new Db())
            {
                var claimed = await db.ExecSqlA($@"
update XpCmdJob
set IsWake=0, JobStatus='{JobStatusEstr.Run}', StartTime=@startTime,
    EndTime=null, ErrorMsg=null
where Id='{jobTmp.Id}'
", ["startTime", DateTime.Now]);
                if (claimed != 1) return;
            }

            string? error = null;
            try
            {
                //await CallRunA(jobType, ct);
                await using var scope = scopeFactory.CreateAsyncScope();
                var job = (ICmdJobSvc)ActivatorUtilities.CreateInstance(scope.ServiceProvider, jobType);
                try
                {
                    await job.RunA(ct);
                }
                finally
                {
                    if (job is IAsyncDisposable asyncDisposable)
                        await asyncDisposable.DisposeAsync();
                    else if (job is IDisposable disposable)
                        disposable.Dispose();
                }
            }
            catch (OperationCanceledException) when (ct.IsCancellationRequested)
            {
                //throw;
                error = "用戶取消。";
            }
            catch (Exception ex)
            {
                error = "背景工作執行失敗：" + ex.GetType().Name;
            }

            //ct.ThrowIfCancellationRequested();

            //寫入執行結果
            await using var db2 = new Db();
            await db2.ExecSqlA($@"
update XpCmdJob
set JobStatus=@status, EndTime=@endTime, ErrorMsg=@error
where Id='{jobTmp.Id}'
",
                ["status", error == null ? JobStatusEstr.Success : JobStatusEstr.Fail,
                "endTime", DateTime.Now, "error", (object?)error ?? DBNull.Value]);
        }

    }
}
