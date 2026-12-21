namespace Base.Models
{
    /// <summary>背景工作的啟用狀態與每批完成後的等待分鐘數。</summary>
    public sealed class CmdJobDto
    {
        /// <summary>背景工作服務的類別名稱。</summary>
        public string SvcName { get; set; } = "";

        public bool Enabled { get; set; }
        public int GapMinutes { get; set; }
    }
}
