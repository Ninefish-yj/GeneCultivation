using Code.Realm.AbilityCodex;

namespace Code.Combat.Fx
{
    /// <summary>
    /// 演出信封记录（#417/#425）：领域层记录载体
    /// <see cref="Code.Realm.AbilityCodex.CodexDomainRecord"/> 持有的纯数据信封，
    /// 承载 1188 段规格中与场域构图/配色/节奏/扩散相关的参数。
    /// 图元 Art/SubArt 由领域记录直接携带；本记录只携带时序/粒子/通道/弹道/环境等信封参数。
    /// 领域侧只消费方案 §4 保留项；弹道/顿帧/震屏等招式专用字段类型层保留，但不被领域演出读取。
    /// 无专属信封时，演出回退 <see cref="Default"/> 门面基准信封。
    /// 纯数据 POCO：弹道/混合/锚点以原始 int 存储（对齐规格 f[] 口径），枚举转换在 Fx 门面层完成，
    /// 以便纯逻辑测试工程不依赖 UnityEngine 与 Fx 枚举定义文件。
    /// </summary>
    public sealed class CodexFxEnvelope
    {
        public readonly float Scale;
        public readonly float TimeMult;
        public readonly uint Rgb;
        public readonly bool Capped;

        public readonly float Windup, Charge, Release, Impact, Settle;
        public readonly float Size0, Size1, Alpha0, Alpha1, Life, Spin;
        public readonly int Count;
        public readonly float Ring0, Ring1;
        public readonly float HitStop;

        public readonly float Brightness, Intensity, PulseFreq, WaveAmp;
        public readonly float LengthScale, WidthScale, Curve, Twist;
        public readonly int Ballistic;
        public readonly float HomingTurn, ArcHeight, CurveBend;
        public readonly int Blend;
        public readonly int Anchor;

        public readonly string[] Extras;
        public readonly int Shake, Terrain, Residue, Ambient;

        public CodexFxEnvelope(float pScale, float pTimeMult, uint pRgb, bool pCapped,
            float pWindup, float pCharge, float pRelease, float pImpact, float pSettle,
            float pSize0, float pSize1, float pAlpha0, float pAlpha1, float pLife, float pSpin,
            int pCount, float pRing0, float pRing1, float pHitStop,
            float pBrightness, float pIntensity, float pPulseFreq, float pWaveAmp,
            float pLengthScale, float pWidthScale, float pCurve, float pTwist,
            int pBallistic, float pHomingTurn, float pArcHeight, float pCurveBend,
            int pBlend, int pAnchor,
            string[] pExtras, int pShake, int pTerrain, int pResidue, int pAmbient)
        {
            Scale = pScale > 0f ? pScale : 1f;
            TimeMult = pTimeMult > 0f ? pTimeMult : 1f;
            Rgb = pRgb;
            Capped = pCapped;

            Windup = pWindup;
            Charge = pCharge;
            Release = pRelease;
            Impact = pImpact;
            Settle = pSettle;
            Size0 = pSize0;
            Size1 = pSize1;
            Alpha0 = Clamp01(pAlpha0);
            Alpha1 = Clamp01(pAlpha1);
            Life = pLife;
            Spin = pSpin;
            Count = System.Math.Max(1, pCount);
            Ring0 = pRing0;
            Ring1 = pRing1;
            HitStop = pHitStop;

            Brightness = System.Math.Max(0f, pBrightness);
            Intensity = System.Math.Max(0f, pIntensity);
            PulseFreq = System.Math.Max(0f, pPulseFreq);
            WaveAmp = Clamp01(pWaveAmp);
            LengthScale = System.Math.Max(0.05f, pLengthScale);
            WidthScale = System.Math.Max(0.05f, pWidthScale);
            Curve = pCurve;
            Twist = pTwist;
            Ballistic = pBallistic;
            HomingTurn = System.Math.Max(0f, pHomingTurn);
            ArcHeight = pArcHeight;
            CurveBend = pCurveBend;
            Blend = pBlend;
            Anchor = pAnchor;

            Extras = pExtras ?? System.Array.Empty<string>();
            Shake = pShake;
            Terrain = pTerrain;
            Residue = pResidue;
            Ambient = pAmbient;
        }

        public float LeadTime { get { return (Windup + Charge) * TimeMult; } }
        public float ImpactDelay { get { return (Windup + Charge + Release) * TimeMult; } }

        /// <summary>
        /// 低阶门面默认信封（#418 分流用）：无专属信封的技巧回退此基准。
        /// 基准值为保守中性常量；#419 全量迁移时按 Pattern 分组从段 1 代表值提炼细化。
        /// </summary>
        public static CodexFxEnvelope Default(AbilityFxPattern pPattern)
        {
            int count = 1;
            switch (pPattern)
            {
                case AbilityFxPattern.Burst: count = 3; break;
                case AbilityFxPattern.Wave: count = 3; break;
                case AbilityFxPattern.Chain: count = 2; break;
                default: count = 1; break;
            }
            return new CodexFxEnvelope(
                1.00f, 1.00f, 0u, false,
                0.06f, 0.12f, 0.35f, 0.20f, 0.50f,
                0.36f, 0.95f, 0.95f, 0.00f, 0.60f, 60f,
                count, 0.26f, 0.80f, 0.04f,
                1.00f, 1.00f, 0f, 0f,
                1.00f, 1.00f, 0f, 0f,
                0, 0f, 0f, 0f,
                0, 0,
                System.Array.Empty<string>(), 0, 0, 0, 0);
        }

        private static float Clamp01(float pValue)
        {
            return pValue < 0f ? 0f : (pValue > 1f ? 1f : pValue);
        }
    }
}
