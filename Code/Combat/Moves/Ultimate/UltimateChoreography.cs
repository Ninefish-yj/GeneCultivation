namespace Code.Combat.Moves
{
    /// <summary>终极技三段编排相位（存档 §2.5：起手 / 中段 / 收尾；Release 为收尾结束标记，不排轨）。</summary>
    public enum UltimatePhase
    {
        /// <summary>起手聚气（蓄势预兆）。</summary>
        Charge = 0,

        /// <summary>中段（主体出手 / 贯穿 / 铺场）。</summary>
        Critical = 1,

        /// <summary>收尾（爆点 / 收束）。</summary>
        Burst = 2,

        /// <summary>序列结束标记（不排轨）。</summary>
        Release = 3,
    }

    /// <summary>轨道演出锚点：与现役技巧演出的落点口径对齐。</summary>
    public enum UltimateAnchor
    {
        /// <summary>施法者自身脚下。</summary>
        Self = 0,

        /// <summary>目标 / 落点（命中处）。</summary>
        Target = 1,

        /// <summary>落点地面（余韵留痕）。</summary>
        Ground = 2,

        /// <summary>施法者手位（起手聚气）。</summary>
        Hand = 3,
    }

    /// <summary>
    /// 一条相位轨道：一个现役已注册像素特效 + 相位时长 + 锚点 + 缩放 / 透明度。
    /// 纯数据：不碰 Unity，演出调度层只负责按时序把 <see cref="FxId"/> 交给 <c>PxStage</c>。
    /// </summary>
    public readonly struct UltimateTrackSpec
    {
        /// <summary>相位（起手 / 中段 / 收尾）。</summary>
        public readonly UltimatePhase Phase;

        /// <summary>现役已注册像素特效 id（PxEffects 目录）；不新造外部美术。</summary>
        public readonly string FxId;

        /// <summary>本段相位时长（秒）。</summary>
        public readonly float Duration;

        /// <summary>层缩放（1 = 现役默认尺度）。</summary>
        public readonly float Scale;

        /// <summary>透明度（0~1）。</summary>
        public readonly float Alpha;

        /// <summary>演出锚点。</summary>
        public readonly UltimateAnchor Anchor;

        public UltimateTrackSpec(UltimatePhase pPhase, string pFxId, float pDuration,
            float pScale, float pAlpha, UltimateAnchor pAnchor)
        {
            Phase = pPhase;
            FxId = pFxId;
            Duration = pDuration;
            Scale = pScale;
            Alpha = pAlpha;
            Anchor = pAnchor;
        }
    }

    /// <summary>
    /// 十二招三段式编排表（存档 §2.5）。纯逻辑：只描述「哪一招在哪个相位播哪个现役像素特效」，
    /// 不直接起层；实际起层由 <c>UltimateDirector</c> 按轨推进、复用 <c>PxStage</c> 既有能力。
    ///
    /// 口径说明：存档只规定三段相位结构；《终极技参数_12存档.csv》只含数值参数、不含特效 id，
    /// 故本表 fx id 按现役 PxEffects 目录内既有 id 按招式语义映射（起手 / 中段 / 收尾），
    /// 相位时长（Charge 0.45s / Critical 0.35s / Burst 0.60s）为派生默认值。
    /// </summary>
    public static class UltimateChoreography
    {
        /// <summary>起手段默认时长（秒，派生默认值）。</summary>
        public const float DefaultChargeDuration = 0.45f;

        /// <summary>中段段默认时长（秒，派生默认值）。</summary>
        public const float DefaultCriticalDuration = 0.35f;

        /// <summary>收尾段默认时长（秒，派生默认值）。</summary>
        public const float DefaultBurstDuration = 0.60f;

        private static readonly System.Collections.Generic.Dictionary<string, UltimateTrackSpec[]> Table =
            new System.Collections.Generic.Dictionary<string, UltimateTrackSpec[]>(16, System.StringComparer.Ordinal);

        static UltimateChoreography()
        {
            Register("mv_element_doom",
                UltimateDeliver.Path,
                "flame-pillar", "arcane-beam", "big-explosion");
            Register("mv_beast_avatar",
                UltimateDeliver.Area,
                "claw-swipe", "boulder", "big-explosion");
            Register("mv_blood_ocean",
                UltimateDeliver.Burst,
                "earth-stomp", "big-explosion", "soul-rise");
            Register("mv_spirit_sense",
                UltimateDeliver.Area,
                "god-rays", "rune-circle", "god-rays");
            Register("mv_mind_abyss",
                UltimateDeliver.Area,
                "void-orb", "black-hole", "black-hole");
            Register("mv_space_tear",
                UltimateDeliver.Path,
                "void-orb", "arcane-beam", "black-hole");
            Register("mv_time_freeze",
                UltimateDeliver.Area,
                "frozen", "frost-nova", "time-stop");
            Register("mv_life_bloom",
                UltimateDeliver.Rally,
                "blessing", "healing-bloom", "cherry-blossoms");
            Register("mv_death_ferry",
                UltimateDeliver.Area,
                "soul-rise", "flying-skull", "soul-drain");
            Register("mv_fate_verdict",
                UltimateDeliver.Area,
                "rune-circle", "god-rays", "exclamation");
            Register("mv_machine_flood",
                UltimateDeliver.Chain,
                "magic-missile", "arcane-missiles", "arcane-missiles");
            Register("mv_concept_null",
                UltimateDeliver.Area,
                "void-orb", "black-hole", "disintegrate");
        }

        private static void Register(string pMoveId, UltimateDeliver pDeliver,
            string pChargeFx, string pCriticalFx, string pBurstFx)
        {
            UltimateAnchor anchor = pDeliver == UltimateDeliver.Burst || pDeliver == UltimateDeliver.Rally
                ? UltimateAnchor.Self
                : UltimateAnchor.Target;
            Table[pMoveId] = new[]
            {
                new UltimateTrackSpec(UltimatePhase.Charge, pChargeFx, DefaultChargeDuration, 1f, 0.94f, anchor),
                new UltimateTrackSpec(UltimatePhase.Critical, pCriticalFx, DefaultCriticalDuration, 1f, 1f, anchor),
                new UltimateTrackSpec(UltimatePhase.Burst, pBurstFx, DefaultBurstDuration, 1.1f, 1f, anchor),
            };
        }

        /// <summary>按招式 id 取三段轨道；无登记返回 null。</summary>
        public static UltimateTrackSpec[] TracksOf(string pMoveId)
        {
            if (string.IsNullOrEmpty(pMoveId)) return null;
            UltimateTrackSpec[] tracks;
            return Table.TryGetValue(pMoveId, out tracks) ? tracks : null;
        }

        /// <summary>在册招式 id 列表（登记顺序）。</summary>
        public static System.Collections.Generic.IReadOnlyCollection<string> AllIds
        {
            get { return Table.Keys; }
        }

        /// <summary>在册轨道条数。</summary>
        public static int Count { get { return Table.Count; } }
    }
}
