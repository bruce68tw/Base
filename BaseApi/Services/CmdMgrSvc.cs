using Base.Services;
using Microsoft.Extensions.Hosting;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace BaseApi.Services
{
    /// <summary>在網站啟動後，依傳入的工作陣列分別執行各項排程。</summary>
    public sealed class CmdMgrSvc(
        (string Name, TimeSpan Gap, Func<CancellationToken, Task> RunOnceA)[] jobs, IHostApplicationLifetime lifetime,
        CmdMgrWakeSvc? wakeSvc = null) : BackgroundService
    {
        protected override async Task ExecuteAsync(CancellationToken ct)
        {
            // 等網站完成初始化，各工作才能使用專案共用服務。
            var started = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
            using var registration = lifetime.ApplicationStarted.Register(() => started.TrySetResult());
            await started.Task.WaitAsync(ct);

            var names = new HashSet<string>(StringComparer.Ordinal);
            var tasks = new List<Task>();
            var signals = new List<CmdMgrWakeSvc>();
            foreach (var job in jobs)
            {
                if (job.Gap < TimeSpan.FromMinutes(1) || job.Gap > TimeSpan.FromMilliseconds(uint.MaxValue - 1) ||
                    string.IsNullOrWhiteSpace(job.Name) || !names.Add(job.Name))
                {
                    _Log.Error("背景工作間隔無效或名稱重複：" + job.Name);
                    continue;
                }
                var signal = wakeSvc == null ? null : new CmdMgrWakeSvc();
                if (signal != null)
                    signals.Add(signal);
                tasks.Add(RunJobA(job, signal, ct));
            }

            if (signals.Count > 0)
                tasks.Add(DispatchWakeA(signals, ct));

            try
            {
                await Task.WhenAll(tasks);
            }
            finally
            {
                foreach (var signal in signals)
                    signal.Dispose();
            }
        }

        private async Task DispatchWakeA(List<CmdMgrWakeSvc> signals, CancellationToken ct)
        {
            // 總管接收外部訊號，再通知各輪詢迴圈。執行中的工作會保留一次通知。
            while (!ct.IsCancellationRequested)
            {
                await wakeSvc!.WaitA(Timeout.InfiniteTimeSpan, ct);
                foreach (var signal in signals)
                    signal.Wake();
            }
        }

        private async Task RunJobA((string Name, TimeSpan Gap, Func<CancellationToken, Task> RunOnceA) job, CmdMgrWakeSvc? signal, CancellationToken ct)
        {
            while (!ct.IsCancellationRequested)
            {
                try
                {
                    await job.RunOnceA(ct);
                }
                catch (OperationCanceledException) when (ct.IsCancellationRequested) { return; }
                catch (Exception error)
                {
                    _Log.Error("背景工作 " + job.Name + " 執行失敗：" + error.GetType().Name);
                }

                // 輪詢結束後才開始等待，收到訊號或逾時後進入同一條輪詢路徑。
                try
                {
                    if (signal == null)
                        await Task.Delay(job.Gap, ct);
                    else
                        await signal.WaitA(job.Gap, ct);
                }
                catch (OperationCanceledException) when (ct.IsCancellationRequested) { return; }
            }
        }
    }
}
