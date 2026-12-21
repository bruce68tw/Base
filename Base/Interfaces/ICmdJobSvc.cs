using System.Threading;
using System.Threading.Tasks;

namespace Base.Interfaces
{
    /// <summary>定義可由背景排程或命令列執行一次的工作。</summary>
    public interface ICmdJobSvc
    {
        Task RunA(CancellationToken ct);
    }
}
