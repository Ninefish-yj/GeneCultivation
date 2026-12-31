using System;

namespace Code.Combat.Moves
{
    /// <summary>
    /// 终极技境界成长曲线（存档 §2.3）。纯逻辑：不碰 Unity / Actor，供数据层、演出调度与单元测试共用。
    ///
    /// 五档阶梯跳变：档内不变，跨档才跳一档；超神档（档 4）半径不走倍率，直接取地图对角。
    /// 分档口径与领域视觉段、描边分档同源（存档 §2.3 / §1.3）。
    /// </summary>
    public static class UltimateBand
    {
        /// <summary>范围边缘伤害保底：真实距离衰减 1 − d/r，外圈不低于该系数（存档 §2.2）。</summary>
        public const float EdgeDecay = 0.55f;

        /// <summary>主目标保留的单体伤害系数；与范围结算叠加后约等于原伤害（存档 §2.2）。</summary>
        public const float SoloMul = 0.62f;

        /// <summary>档 0 凡境（0–5 阶）。</summary>
        public const int BandMortal = 0;

        /// <summary>档 1（6–8 阶）。</summary>
        public const int BandRising = 1;

        /// <summary>档 2（9–10 阶）。</summary>
        public const int BandAdvanced = 2;

        /// <summary>档 3 登神·真神（11–12 阶）。</summary>
        public const int BandGod = 3;

        /// <summary>档 4 超神（13 阶）。</summary>
        public const int BandOvergod = 4;

        /// <summary>各档半径倍率（档 4 不取此值，走地图对角）。</summary>
        private static readonly float[] RadiusMul = { 1.00f, 1.30f, 1.70f, 2.20f, 1.00f };

        /// <summary>各档伤害倍率。</summary>
        private static readonly float[] DamageMul = { 1.00f, 1.15f, 1.35f, 1.60f, 2.00f };

        /// <summary>各档时长倍率（敌方减益 / 自身增益时长共用）。</summary>
        private static readonly float[] DurationMul = { 1.00f, 1.20f, 1.45f, 1.75f, 2.10f };

        /// <summary>各档路径 / 连锁采样加点。</summary>
        private static readonly int[] SampleAdd = { 0, 1, 2, 3, 5 };

        /// <summary>境界档位：≥13→4，≥11→3，≥9→2，≥6→1，其余 0（存档 §2.3）。</summary>
        public static int BandOf(int pTier)
        {
            if (pTier >= 13) return BandOvergod;
            if (pTier >= 11) return BandGod;
            if (pTier >= 9) return BandAdvanced;
            if (pTier >= 6) return BandRising;
            return BandMortal;
        }

        /// <summary>世界对角（格）：从任意落点都能罩住整张地图；宽高非法时回落保守半径 60 格。</summary>
        public static float Diagonal(float pWorldW, float pWorldH)
        {
            if (pWorldW <= 0f || pWorldH <= 0f) return 60f;
            return (float)Math.Sqrt(pWorldW * pWorldW + pWorldH * pWorldH);
        }

        /// <summary>档 4 是否覆盖世界对角（不走半径倍率）。</summary>
        public static bool IsOvergodDiagonal(int pBand) => pBand >= BandOvergod;

        /// <summary>随境界缩放后的结算半径；超神档返回地图对角。</summary>
        public static float ScaledRadius(float pBaseRadius, int pBand, float pWorldDiagonal)
        {
            if (IsOvergodDiagonal(pBand)) return pWorldDiagonal;
            int band = ClampBand(pBand);
            return pBaseRadius * RadiusMul[band];
        }

        /// <summary>随境界缩放后的范围伤害倍率。</summary>
        public static float ScaledDamageMul(float pBaseDamageMul, int pBand)
        {
            return pBaseDamageMul * DamageMul[ClampBand(pBand)];
        }

        /// <summary>随境界缩放后的时长倍率（敌方减益 / 自身增益共用）。</summary>
        public static float ScaledDurationMul(int pBand)
        {
            return DurationMul[ClampBand(pBand)];
        }

        /// <summary>某档伤害倍率（自愈百分比与旧实现同口径，按伤害倍率档缩放）。</summary>
        public static float DamageMulAt(int pBand)
        {
            return DamageMul[ClampBand(pBand)];
        }

        /// <summary>随境界缩放后的时长（敌方减益 / 自身增益共用）。</summary>
        public static float ScaledDuration(float pBaseDuration, int pBand)
        {
            return pBaseDuration * DurationMul[ClampBand(pBand)];
        }

        /// <summary>随境界增加的路径 / 连锁采样段数；下限 2。</summary>
        public static int ScaledSamples(int pBaseSamples, int pBand)
        {
            return Math.Max(2, pBaseSamples + SampleAdd[ClampBand(pBand)]);
        }

        /// <summary>
        /// 单点距离衰减系数：1 − d/r，外圈不低于 <see cref="EdgeDecay"/> 保底；d ≤ 0 记 1。
        /// 供结算层与单测对照；实际范围伤害仍走现役 AoE 管线传入的边缘保底参数。
        /// </summary>
        public static float EdgeFactor(float pDistance, float pRadius)
        {
            if (pRadius <= 0f) return EdgeDecay;
            if (pDistance <= 0f) return 1f;
            float factor = 1f - pDistance / pRadius;
            return Math.Max(EdgeDecay, Math.Min(1f, factor));
        }

        private static int ClampBand(int pBand)
        {
            if (pBand < BandMortal) return BandMortal;
            if (pBand > BandOvergod) return BandOvergod;
            return pBand;
        }
    }
}
