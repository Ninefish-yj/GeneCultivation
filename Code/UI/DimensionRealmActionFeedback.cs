namespace Code.UI
{
    /// <summary>维度空间操作卡片反馈决策：是否 Pulse 高亮、是否弹完成提示。</summary>
    public sealed class DimensionRealmActionFeedback
    {
        /// <summary>是否刷新卡片点击高亮（Pulse）。</summary>
        public bool Pulse;

        /// <summary>是否弹出「操作完成」通知。</summary>
        public bool NotifyDone;

        public static DimensionRealmActionFeedback Succeeded => new DimensionRealmActionFeedback { Pulse = true, NotifyDone = true };
        public static DimensionRealmActionFeedback Rejected => new DimensionRealmActionFeedback { Pulse = false, NotifyDone = false };

        public static DimensionRealmActionFeedback Apply(bool pSucceeded)
        {
            return pSucceeded ? Succeeded : Rejected;
        }
    }
}
