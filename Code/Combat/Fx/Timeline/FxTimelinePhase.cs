namespace Code.Combat.Fx
{
    /// <summary>
    /// 编排轴相位：条目层出手/命中/残留，以及大招进入 track / 序列收尾。
    /// 发布方按相位广播不可变快照，订阅方按相位分桶消费。
    /// </summary>
    internal enum FxTimelinePhase
    {
        /// <summary>主形态出手完成（条目层 Play switch 之后）。</summary>
        Enter,

        /// <summary>命中反馈：环/震屏/屏幕层/命中停帧/地形/形态专属命中痕迹。</summary>
        Impact,

        /// <summary>残留贴花（仅 residue &gt; 0）。</summary>
        Residue,

        /// <summary>大招进入单条 track（cinema/OnEnter 之前广播）。</summary>
        TrackEnter,

        /// <summary>大招序列收尾（Undim 收尾前广播）。</summary>
        Finish
    }
}
