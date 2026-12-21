using System;
using System.Threading;
using System.Threading.Tasks;

namespace BaseApi.Services
{
    /// <summary>保留一筆程序內喚醒訊號，供單一背景總管輪詢使用。</summary>
    public sealed class CmdMgrWakeSvc : IDisposable
    {
        private readonly SemaphoreSlim _signal = new(0, 1);

        /// <summary>發出喚醒訊號，已有待處理訊號時合併。</summary>
        public void Wake()
        {
            try
            {
                _signal.Release();
            }
            catch (SemaphoreFullException)
            {
                // 另一筆訊號已在等待下一輪輪詢。
            }
        }

        /// <summary>收到訊號或逾時即返回，取消時傳遞取消例外。</summary>
        public async Task WaitA(TimeSpan timeout, CancellationToken ct)
        {
            // 分段等待，支援排程原有的長間隔，並保留 SemaphoreSlim 的取消行為。
            var maxWait = TimeSpan.FromMilliseconds(int.MaxValue);
            while (timeout > maxWait)
            {
                if (await _signal.WaitAsync(maxWait, ct).ConfigureAwait(false))
                    return;
                timeout -= maxWait;
            }
            await _signal.WaitAsync(timeout, ct).ConfigureAwait(false);
        }

        public void Dispose()
        {
            _signal.Dispose();
        }
    }
}
