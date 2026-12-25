
using System.Collections.Generic;

namespace Code.Sect
{
    /// <summary>
    /// 单个可任职职位的评定口径：贡献门槛、境界下限、入会年资、晋升消耗、同组织人数上限。
    /// 自动晋升链（年度评定）与任命制职位（首领授职 / AI 首领年度补任）统一在此描述。
    /// </summary>
    public sealed class SectRankRequirement
    {
        /// <summary>晋升/任命后达到的职位</summary>
        public SectRank Target;
        /// <summary>所需个人贡献（达到即可，评定时不扣减；扣减在晋升成功后发生）</summary>
        public float RequiredContribution;
        /// <summary>所需境界下限（GetRealmTier）</summary>
        public int MinTier;
        /// <summary>所需入会年资（年）</summary>
        public int MinTenure;
        /// <summary>晋升/任命成功后消耗的个人贡献</summary>
        public float PromotionCost;
        /// <summary>同组织至多可持有人数（0 = 不限）</summary>
        public int MaxHolders;
        /// <summary>true=任命制职位（副领袖/守护者/顾问/继承者）；false=年度评定自动晋升</summary>
        public bool Appointed;
    }

    /// <summary>
    /// 组织职位体系的静态口径表。数值集中在此，便于调平衡与复核。
    /// 自动晋升链：见习 → 正式 → 资深 → 队长 → 指挥官；
    /// 任命制职位由首领（或 AI 首领年度补任）授予：副领袖 / 守护者 / 顾问 / 继承者；
    /// 创始人(Founder)为荣誉身份，仅由首领禅让/传承产生，不进入自动评定。
    /// </summary>
    public static class SectRankDefinitions
    {
        // 自动晋升链：当前职位 → 下一职级口径
        private static readonly Dictionary<SectRank, SectRankRequirement> _autoChain =
            new Dictionary<SectRank, SectRankRequirement>
            {
                { SectRank.Probationary, new SectRankRequirement
                    { Target = SectRank.Member,       RequiredContribution = 30f,  MinTier = 2, MinTenure = 1, PromotionCost = 20f,  MaxHolders = 0, Appointed = false } },
                { SectRank.Member, new SectRankRequirement
                    { Target = SectRank.Senior,       RequiredContribution = 60f,  MinTier = 3, MinTenure = 2, PromotionCost = 40f,  MaxHolders = 0, Appointed = false } },
                { SectRank.Senior, new SectRankRequirement
                    { Target = SectRank.Captain,      RequiredContribution = 150f, MinTier = 4, MinTenure = 4, PromotionCost = 100f, MaxHolders = 0, Appointed = false } },
                { SectRank.Captain, new SectRankRequirement
                    { Target = SectRank.Commander,    RequiredContribution = 300f, MinTier = 5, MinTenure = 6, PromotionCost = 200f, MaxHolders = 0, Appointed = false } },
            };

        // 任命制职位：目标职位 → 口径与可来源职级
        private static readonly Dictionary<SectRank, SectRankRequirement> _appointed =
            new Dictionary<SectRank, SectRankRequirement>
            {
                { SectRank.DeputyLeader, new SectRankRequirement
                    { Target = SectRank.DeputyLeader, RequiredContribution = 400f, MinTier = 5, MinTenure = 5, PromotionCost = 250f, MaxHolders = 1, Appointed = true } },
                { SectRank.Guardian, new SectRankRequirement
                    { Target = SectRank.Guardian,     RequiredContribution = 150f, MinTier = 4, MinTenure = 3, PromotionCost = 120f, MaxHolders = 2, Appointed = true } },
                { SectRank.Advisor, new SectRankRequirement
                    { Target = SectRank.Advisor,      RequiredContribution = 100f, MinTier = 6, MinTenure = 2, PromotionCost = 100f, MaxHolders = 2, Appointed = true } },
                { SectRank.Heritor, new SectRankRequirement
                    { Target = SectRank.Heritor,      RequiredContribution = 500f, MinTier = 6, MinTenure = 5, PromotionCost = 300f, MaxHolders = 1, Appointed = true } },
            };

        // 任命制职位允许的来源职级（低于目标职级、且在自动链上）
        private static readonly Dictionary<SectRank, SectRank[]> _appointedSources =
            new Dictionary<SectRank, SectRank[]>
            {
                { SectRank.DeputyLeader, new[] { SectRank.Commander, SectRank.Captain } },
                { SectRank.Guardian,     new[] { SectRank.Commander, SectRank.Captain, SectRank.Senior } },
                { SectRank.Advisor,      new[] { SectRank.Commander, SectRank.Captain, SectRank.Senior } },
                { SectRank.Heritor,      new[] { SectRank.Commander, SectRank.Captain } },
            };

        /// <summary>取当前职级的自动晋升口径；已是最高自动链职级或任命/荣誉职位时返回 null。</summary>
        public static SectRankRequirement GetAutoRequirement(SectRank current)
        {
            return _autoChain.TryGetValue(current, out var req) ? req : null;
        }

        /// <summary>取任命制职位的口径；非任命职位返回 null。</summary>
        public static SectRankRequirement GetAppointedRequirement(SectRank target)
        {
            return _appointed.TryGetValue(target, out var req) ? req : null;
        }

        /// <summary>该职位是否为任命制。</summary>
        public static bool IsAppointedRank(SectRank rank) => _appointed.ContainsKey(rank);

        /// <summary>任命制职位允许的来源职级列表。</summary>
        public static SectRank[] GetSourceRanks(SectRank target)
        {
            return _appointedSources.TryGetValue(target, out var src) ? src : new SectRank[0];
        }

        /// <summary>该职级是否可作为指定任命职位的来源。</summary>
        public static bool IsSourceRank(SectRank target, SectRank source)
        {
            var src = GetSourceRanks(target);
            foreach (var r in src) if (r == source) return true;
            return false;
        }

        /// <summary>任命制职位的全部目标职级（供 UI / AI 补任遍历）。</summary>
        public static IEnumerable<SectRank> AppointedTargets => _appointed.Keys;
    }
}
