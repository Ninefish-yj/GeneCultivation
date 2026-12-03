namespace Code.Combat.Moves
{
    /// <summary>
    /// 终极技的交付方式。它决定「这一招的伤害与状态从哪个点、以什么形状扩散出去」，
    /// 是十二招彼此区分的第一维。
    /// </summary>
    internal enum UltDeliver
    {
        /// <summary>无专属机制，走旧的单体重击。</summary>
        None = 0,

        /// <summary>在目标点上一次性范围结算（落点型）。</summary>
        Area = 1,

        /// <summary>沿施法者→目标采样若干点，形成贯穿（射线型）。</summary>
        Path = 2,

        /// <summary>以施法者自身为圆心爆发（周身型）。</summary>
        Burst = 3,

        /// <summary>沿路径多段连锁，段半径更小但覆盖更长（连锁型）。</summary>
        Chain = 4,

        /// <summary>只作用于自身：治疗与自身增益，不产生敌方范围伤害。</summary>
        Rally = 5
    }

    /// <summary>
    /// 单个终极技的机制参数。数据与表现分离：表现层只负责画，
    /// 这里的半径/状态/倍率才是真正进结算的东西。
    /// </summary>
    internal sealed class UltimateMechanic
    {
        public UltDeliver Deliver = UltDeliver.None;

        /// <summary>结算半径（世界单位）。与视觉圈对齐，不参与美术。</summary>
        public float Radius = 3f;

        /// <summary>相对「基础终极单体伤害」的系数，用作范围结算的基数。</summary>
        public float DamageMul = 0.55f;

        /// <summary>命中后附加的状态 id；空表示不加。</summary>
        public string Status;

        /// <summary>招式所属系别；束缚状态按系别派生为系别专属状态。</summary>
        public Code.Realm.AbilityCodex.AbilitySeries Series;

        public float StatusDuration;

        /// <summary>施法者自身的增益状态 id。</summary>
        public string SelfStatus;

        public float SelfDuration;

        /// <summary>按最大生命百分比自愈，0 表示不治疗。</summary>
        public float SelfHealPct;

        /// <summary>Path / Chain 的采样点数。</summary>
        public int Samples = 4;

        /// <summary>
        /// 范围边缘的伤害保底。真实距离衰减是 1 - d/r，若不设保底，
        /// 半径 5 格的领域技在外圈只能打出个位数伤害，等于没打。
        /// </summary>
        public const float EdgeDecay = 0.55f;

        /// <summary>主目标保留的单体伤害系数。与范围结算叠加后约等于原伤害。</summary>
        public const float SoloMul = 0.62f;

        /// <summary>按招式 id 取机制；没有专属机制的招式返回 null。</summary>
        public static UltimateMechanic Get(string pId)
        {
            if (string.IsNullOrEmpty(pId)) return null;
            return Table.TryGetValue(pId, out UltimateMechanic m) ? m : null;
        }

        private static System.Collections.Generic.Dictionary<string, UltimateMechanic> _table;

        private static System.Collections.Generic.Dictionary<string, UltimateMechanic> Table
        {
            get
            {
                if (_table != null) return _table;
                var t = new System.Collections.Generic.Dictionary<string, UltimateMechanic>(16);

                // ── 元素系：四色光柱贯穿，沿路径持续烧灼 ──
                t["mv_element_doom"] = new UltimateMechanic
                {
                    Deliver = UltDeliver.Path, Radius = 2.1f, DamageMul = 0.62f, Samples = 4,
                    Status = "weakened", StatusDuration = 4.5f
                };

                // ── 兽系：扑杀落点砸坑，落点周围被震散 ──
                t["mv_beast_avatar"] = new UltimateMechanic
                {
                    Deliver = UltDeliver.Area, Radius = 3.2f, DamageMul = 0.60f,
                    Status = "weakened", StatusDuration = 3.5f
                };

                // ── 体修：血浪以自身为圆心，换血式自愈 ──
                t["mv_blood_ocean"] = new UltimateMechanic
                {
                    Deliver = UltDeliver.Burst, Radius = 4.6f, DamageMul = 0.55f,
                    Status = "slow", StatusDuration = 3f, SelfHealPct = 0.08f
                };

                // ── 感知：神识铺开成界，界内定身 ──
                t["mv_spirit_sense"] = new UltimateMechanic
                {
                    Deliver = UltDeliver.Area, Radius = 5.0f, DamageMul = 0.45f,
                    Status = "ds_rooted", Series = Code.Realm.AbilityCodex.AbilitySeries.Perception, StatusDuration = 2.5f
                };

                // ── 心系：精神压垮，长时间虚弱 ──
                t["mv_mind_abyss"] = new UltimateMechanic
                {
                    Deliver = UltDeliver.Area, Radius = 4.8f, DamageMul = 0.50f,
                    Status = "weakened", StatusDuration = 5f
                };

                // ── 空间：裂缝纵深贯穿，越远越慢 ──
                t["mv_space_tear"] = new UltimateMechanic
                {
                    Deliver = UltDeliver.Path, Radius = 2.4f, DamageMul = 0.56f, Samples = 5,
                    Status = "slow", StatusDuration = 3f
                };

                // ── 时间：领域内全体迟滞，半径最大、单体倍率最低 ──
                t["mv_time_freeze"] = new UltimateMechanic
                {
                    Deliver = UltDeliver.Area, Radius = 5.2f, DamageMul = 0.42f,
                    Status = "slow", StatusDuration = 4.5f
                };

                // ── 生命：不杀生，回血 + 自身护体 ──
                t["mv_life_bloom"] = new UltimateMechanic
                {
                    Deliver = UltDeliver.Rally, Radius = 4.5f, DamageMul = 0.30f,
                    SelfStatus = "shield", SelfDuration = 5f, SelfHealPct = 0.12f
                };

                // ── 死亡：镰锋所过之处衰老蔓延 ──
                t["mv_death_ferry"] = new UltimateMechanic
                {
                    Deliver = UltDeliver.Area, Radius = 3.0f, DamageMul = 0.60f,
                    Status = "weakened", StatusDuration = 5f
                };

                // ── 命运：因果崩塌，短暂定身 ──
                t["mv_fate_verdict"] = new UltimateMechanic
                {
                    Deliver = UltDeliver.Area, Radius = 3.4f, DamageMul = 0.65f,
                    Status = "ds_rooted", Series = Code.Realm.AbilityCodex.AbilitySeries.Fate, StatusDuration = 1.6f
                };

                // ── 机械：金属洪流连锁贯穿，每段更窄但覆盖更远 ──
                t["mv_machine_flood"] = new UltimateMechanic
                {
                    Deliver = UltDeliver.Chain, Radius = 2.6f, DamageMul = 0.58f, Samples = 3,
                    Status = "slow", StatusDuration = 3f
                };

                // ── 概念：把「存在」本身擦掉，最强控制 ──
                t["mv_concept_null"] = new UltimateMechanic
                {
                    Deliver = UltDeliver.Area, Radius = 4.0f, DamageMul = 0.62f,
                    Status = "ds_rooted", Series = Code.Realm.AbilityCodex.AbilitySeries.Concept, StatusDuration = 2.0f
                };

                _table = t;
                return t;
            }
        }
    }
}
