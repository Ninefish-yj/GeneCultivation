using Code.Realm.AbilityCodex;

namespace Code.Combat.Moves
{
    /// <summary>
    /// 单个终极技的机制参数（存档 §2.2）。数据与表现分离：这里的半径 / 状态 / 倍率才是进结算的东西，
    /// 演出层只负责画。纯逻辑：不碰 Unity / Actor，可进无头单测。
    /// </summary>
    public sealed class UltimateMechanic
    {
        /// <summary>交付方式：落点 / 贯穿 / 周身 / 连锁 / 自身增益。</summary>
        public readonly UltimateDeliver Deliver;

        /// <summary>结算半径（世界单位）；与视觉圈对齐，不参与美术。</summary>
        public readonly float Radius;

        /// <summary>相对「基础终极单体伤害」的系数，用作范围结算基数。</summary>
        public readonly float DamageMul;

        /// <summary>命中后附加的敌方状态 id；空表示不加。</summary>
        public readonly string Status;

        /// <summary>招式所属系别；束缚状态按系别派生为系别专属状态。</summary>
        public readonly AbilitySeries Series;

        /// <summary>敌方状态时长（秒）。</summary>
        public readonly float StatusDuration;

        /// <summary>施法者自身增益状态 id；空表示不加。</summary>
        public readonly string SelfStatus;

        /// <summary>自身增益时长（秒）。</summary>
        public readonly float SelfDuration;

        /// <summary>按最大生命百分比自愈（0~1，0 表示不治疗）。</summary>
        public readonly float SelfHealPct;

        /// <summary>Path / Chain 的采样点数；其余交付方式不消费。</summary>
        public readonly int Samples;

        /// <summary>
        /// 字段缺省值集中注释（入参缺省时的兜底口径；12 招现行值已按《终极技参数_12存档.csv》逐条核对一致）：
        /// 半径默认 3f；伤害倍率默认 0.55；敌方 / 自身状态时长默认 0；自愈百分比默认 0；采样默认 4。
        /// </summary>
        public UltimateMechanic(
            UltimateDeliver pDeliver, float pRadius, float pDamageMul,
            string pStatus, AbilitySeries pSeries, float pStatusDuration,
            string pSelfStatus, float pSelfDuration, float pSelfHealPct, int pSamples)
        {
            Deliver = pDeliver;
            Radius = pRadius;
            DamageMul = pDamageMul;
            Status = pStatus;
            Series = pSeries;
            StatusDuration = pStatusDuration;
            SelfStatus = pSelfStatus;
            SelfDuration = pSelfDuration;
            SelfHealPct = pSelfHealPct;
            Samples = pSamples;
        }

        /// <summary>随境界缩放后的结算半径；超神档覆盖世界对角。</summary>
        public float ScaledRadius(int pTier, float pWorldDiagonal)
        {
            return UltimateBand.ScaledRadius(Radius, UltimateBand.BandOf(pTier), pWorldDiagonal);
        }

        /// <summary>随境界缩放后的范围伤害倍率。</summary>
        public float ScaledDamageMul(int pTier)
        {
            return UltimateBand.ScaledDamageMul(DamageMul, UltimateBand.BandOf(pTier));
        }

        /// <summary>随境界缩放后的敌方减益时长。</summary>
        public float ScaledStatusDuration(int pTier)
        {
            return UltimateBand.ScaledDuration(StatusDuration, UltimateBand.BandOf(pTier));
        }

        /// <summary>随境界缩放后的自身增益时长。</summary>
        public float ScaledSelfDuration(int pTier)
        {
            return UltimateBand.ScaledDuration(SelfDuration, UltimateBand.BandOf(pTier));
        }

        /// <summary>随境界缩放后的自愈百分比。</summary>
        public float ScaledHealPct(int pTier)
        {
            return SelfHealPct * UltimateBand.DamageMulAt(UltimateBand.BandOf(pTier));
        }

        /// <summary>随境界缩放后的路径 / 连锁采样段数。</summary>
        public int ScaledSamples(int pTier)
        {
            return UltimateBand.ScaledSamples(Samples, UltimateBand.BandOf(pTier));
        }
    }
}
