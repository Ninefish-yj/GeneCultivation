using System.Collections.Generic;
using Code.Realm.AbilityCodex;

namespace Code.Combat.Moves
{
    /// <summary>
    /// 十二招终极技注册表（存档 §2.4）。纯逻辑：按招式 id 与系别双索引，不碰 Unity / Actor，可进无头单测。
    ///
    /// 数据口径：逐招参数已按项目目录存档《终极技参数_12存档.csv》逐条核对一致
    /// （交付方式 / 半径 / 伤害倍率 / 状态 / 状态时长 / 自身状态 / 自身时长 / 自愈% / 采样点；采样点空值按默认 4）。
    /// 招式中文名沿用旧 CombatMoveRegistry.cs 原值。状态 id（weakened / slow / ds_rooted / shield）
    /// 均在现役 AbilityResolutionPlan.SafeStatus 白名单内有效。
    /// 字段缺省值集中在 <see cref="UltimateMechanic"/> 构造注释。
    /// </summary>
    public static class UltimateDb
    {
        private static readonly Dictionary<string, UltimateMechanic> ById =
            new Dictionary<string, UltimateMechanic>(16, System.StringComparer.Ordinal);

        private static readonly Dictionary<AbilitySeries, string> BySeries =
            new Dictionary<AbilitySeries, string>(16);

        private static readonly Dictionary<string, string> NameZh =
            new Dictionary<string, string>(16, System.StringComparer.Ordinal);

        static UltimateDb()
        {
            // ── 元素系：四色光柱贯穿，沿路径持续烧灼 ──
            Add("mv_element_doom", "元素终焉", AbilitySeries.Element,
                new UltimateMechanic(UltimateDeliver.Path, 2.1f, 0.62f, "weakened",
                    AbilitySeries.Element, 4.5f, string.Empty, 0f, 0f, 4));

            // ── 兽系：扑杀落点砸坑，落点周围被震散 ──
            Add("mv_beast_avatar", "兽神降世", AbilitySeries.Beast,
                new UltimateMechanic(UltimateDeliver.Area, 3.2f, 0.60f, "weakened",
                    AbilitySeries.Beast, 3.5f, string.Empty, 0f, 0f, 4));

            // ── 体修：血浪以自身为圆心，换血式自愈 ──
            Add("mv_blood_ocean", "血海无涯", AbilitySeries.Body,
                new UltimateMechanic(UltimateDeliver.Burst, 4.6f, 0.55f, "slow",
                    AbilitySeries.Body, 3.0f, string.Empty, 0f, 0.08f, 4));

            // ── 感知：神识铺开成界，界内定身 ──
            Add("mv_spirit_sense", "神识洞天", AbilitySeries.Perception,
                new UltimateMechanic(UltimateDeliver.Area, 5.0f, 0.45f, "ds_rooted",
                    AbilitySeries.Perception, 2.5f, string.Empty, 0f, 0f, 4));

            // ── 心系：精神压垮，长时间虚弱 ──
            Add("mv_mind_abyss", "心渊", AbilitySeries.Mind,
                new UltimateMechanic(UltimateDeliver.Area, 4.8f, 0.50f, "weakened",
                    AbilitySeries.Mind, 5.0f, string.Empty, 0f, 0f, 4));

            // ── 空间：裂缝纵深贯穿，越远越慢 ──
            Add("mv_space_tear", "空间撕裂", AbilitySeries.Space,
                new UltimateMechanic(UltimateDeliver.Path, 2.4f, 0.56f, "slow",
                    AbilitySeries.Space, 3.0f, string.Empty, 0f, 0f, 5));

            // ── 时间：领域内全体迟滞，半径最大、单体倍率最低 ──
            Add("mv_time_freeze", "时间凝滞", AbilitySeries.Time,
                new UltimateMechanic(UltimateDeliver.Area, 5.2f, 0.42f, "slow",
                    AbilitySeries.Time, 4.5f, string.Empty, 0f, 0f, 4));

            // ── 生命：不杀生，回血 + 自身护体 ──
            Add("mv_life_bloom", "生生不息", AbilitySeries.Life,
                new UltimateMechanic(UltimateDeliver.Rally, 4.5f, 0.30f, string.Empty,
                    AbilitySeries.Life, 0f, "shield", 5.0f, 0.12f, 4));

            // ── 死亡：镰锋所过之处衰老蔓延 ──
            Add("mv_death_ferry", "黄泉引", AbilitySeries.Death,
                new UltimateMechanic(UltimateDeliver.Area, 3.0f, 0.60f, "weakened",
                    AbilitySeries.Death, 5.0f, string.Empty, 0f, 0f, 4));

            // ── 命运：因果崩塌，短暂定身 ──
            Add("mv_fate_verdict", "命运裁决", AbilitySeries.Fate,
                new UltimateMechanic(UltimateDeliver.Area, 3.4f, 0.65f, "ds_rooted",
                    AbilitySeries.Fate, 1.6f, string.Empty, 0f, 0f, 4));

            // ── 机械：金属洪流连锁贯穿，每段更窄但覆盖更远 ──
            Add("mv_machine_flood", "天工洪流", AbilitySeries.Machine,
                new UltimateMechanic(UltimateDeliver.Chain, 2.6f, 0.58f, "slow",
                    AbilitySeries.Machine, 3.0f, string.Empty, 0f, 0f, 3));

            // ── 概念：把「存在」本身擦掉，最强控制 ──
            Add("mv_concept_null", "概念湮灭", AbilitySeries.Concept,
                new UltimateMechanic(UltimateDeliver.Area, 4.0f, 0.62f, "ds_rooted",
                    AbilitySeries.Concept, 2.0f, string.Empty, 0f, 0f, 4));
        }

        private static void Add(string pId, string pNameZh, AbilitySeries pSeries, UltimateMechanic pMechanic)
        {
            ById[pId] = pMechanic;
            BySeries[pSeries] = pId;
            NameZh[pId] = pNameZh;
        }

        /// <summary>按招式 id 取机制；无登记返回 null。</summary>
        public static UltimateMechanic Get(string pId)
        {
            if (string.IsNullOrEmpty(pId)) return null;
            UltimateMechanic m;
            return ById.TryGetValue(pId, out m) ? m : null;
        }

        /// <summary>按系别选招；该系别无终极技返回 null。</summary>
        public static string MoveIdOf(AbilitySeries pSeries)
        {
            string id;
            return BySeries.TryGetValue(pSeries, out id) ? id : null;
        }

        /// <summary>按系别取机制；无登记返回 null。</summary>
        public static UltimateMechanic OfSeries(AbilitySeries pSeries)
        {
            string id = MoveIdOf(pSeries);
            return id == null ? null : Get(id);
        }

        /// <summary>招式中文名（沿用旧 CombatMoveRegistry.cs 原值）。</summary>
        public static string NameOf(string pId)
        {
            if (string.IsNullOrEmpty(pId)) return null;
            string name;
            return NameZh.TryGetValue(pId, out name) ? name : null;
        }

        /// <summary>全部在册机制（登记顺序）。</summary>
        public static IReadOnlyCollection<UltimateMechanic> All { get { return ById.Values; } }

        /// <summary>在册招式条数（应为 12）。</summary>
        public static int Count { get { return ById.Count; } }

        /// <summary>全部在册招式 id（登记顺序）。</summary>
        public static IReadOnlyCollection<string> AllIds { get { return ById.Keys; } }
    }
}
