namespace Code.Realm
{
    /// <summary>
    /// 觉醒 / 突破播报分级档位（纯枚举，无 Unity / Actor 依赖）。
    /// </summary>
    public enum BroadcastTier
    {
        /// <summary>世界首位（先驱者）：历史 + 轻量顶条（既有口径）。</summary>
        Pioneer,
        /// <summary>高阶突破（≥8 阶，非首位）：历史 + 轻量顶条（既有口径）。</summary>
        HighTier,
        /// <summary>普通 2~7 阶突破：只入历史，不弹顶条。</summary>
        LowTierBreakthrough,
        /// <summary>普通觉醒：只入历史，不弹顶条。</summary>
        OrdinaryAwakening
    }

    /// <summary>
    /// 单条事件的播报判定结果：是否写入历史、是否弹顶条。
    /// </summary>
    public struct BroadcastVerdict
    {
        public BroadcastTier Tier;
        public bool WriteHistory;
        public bool NotifyTop;
    }

    /// <summary>
    /// 觉醒 / 突破播报分级纯规则（无 UnityEngine / Actor 依赖，可单测）。
    /// 口径：世界首位、≥8 阶高阶保留轻量顶条；普通觉醒与 2~7 阶普通突破只记历史，避免全量刷屏。
    /// </summary>
    public static class RealmBroadcastPolicy
    {
        /// <summary>高阶顶条阈值：≥8 阶沿用既有顶条口径。</summary>
        public const int HighTierThreshold = 8;

        /// <summary>突破事件分级：首位 > 高阶 > 低阶普通。</summary>
        public static BroadcastVerdict Breakthrough(bool isPioneer, int tier)
        {
            if (isPioneer) return Verdict(BroadcastTier.Pioneer, true, true);
            if (tier >= HighTierThreshold) return Verdict(BroadcastTier.HighTier, true, true);
            return Verdict(BroadcastTier.LowTierBreakthrough, true, false);
        }

        /// <summary>觉醒事件分级：世界首位超能者保留顶条，其余普通觉醒只入历史。</summary>
        public static BroadcastVerdict Awakening(bool isPioneer)
        {
            if (isPioneer) return Verdict(BroadcastTier.Pioneer, true, true);
            return Verdict(BroadcastTier.OrdinaryAwakening, true, false);
        }

        private static BroadcastVerdict Verdict(BroadcastTier tier, bool writeHistory, bool notifyTop)
        {
            return new BroadcastVerdict { Tier = tier, WriteHistory = writeHistory, NotifyTop = notifyTop };
        }
    }
}
