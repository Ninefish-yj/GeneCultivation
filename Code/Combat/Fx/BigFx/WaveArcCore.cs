using System;

namespace Code.Combat.Fx.BigFx
{
    /// <summary>
    /// 整屏级浪弧（大尺度一次性能量弧）的纯逻辑口径：
    /// 3 列 × 2 行瓦片 = 768×320 画布（24×10 格），落在 600–900px 档；2–5 秒；
    /// 波峰线随时间自左向右「前推」，不是原地静贴；弧头前缘带白沫。
    /// 画布坐标 x 向右、y 向下；波峰基准线在 y = CrestBaseY，波体往 y 正方向（下方）铺开。
    /// </summary>
    public sealed class WaveArcSpec
    {
        public const int Cols = 3;
        public const int Rows = 2;
        public const float WidthPx = Cols * TiledFxGeometry.TileW;     // 768
        public const float HeightPx = Rows * TiledFxGeometry.TileH;    // 320
        public const float WidthTiles = WidthPx / TiledFxGeometry.PixelsPerTile;   // 24
        public const float HeightTiles = HeightPx / TiledFxGeometry.PixelsPerTile; // 10

        public const float MinDuration = 2f;
        public const float MaxDuration = 5f;
        public const float DefaultDuration = 3.2f;

        /// <summary>波峰基准线（网格内 y，px）。</summary>
        public const float CrestBaseY = 120f;
        /// <summary>弧形起伏幅度（px）。</summary>
        public const float CrestAmpPx = 26f;
        /// <summary>弧头前缘鼓包高度（px）。</summary>
        public const float HeadBulgePx = 18f;
        /// <summary>波体自波峰向下的最大深度（px）。</summary>
        public const float BodyDepthPx = 150f;
        /// <summary>白沫带厚度（px）。</summary>
        public const float FoamBandPx = 10f;
        /// <summary>波体拖尾最大长度（px，弧头身后多远处收尽）。</summary>
        public const float TrailLengthPx = 660f;
        /// <summary>弧头起点/终点的网格内 x（px）。</summary>
        public const float HeadStartX = 24f;
        public const float HeadEndX = WidthPx - 24f;

        public BigFxElement Element = BigFxElement.Water;
        public float DurationSeconds = DefaultDuration;
        public int Seed = 1;

        public float ForwardTravelPx { get { return HeadEndX - HeadStartX; } }
        public float ForwardTravelTiles { get { return ForwardTravelPx / TiledFxGeometry.PixelsPerTile; } }

        public static WaveArcSpec Default(BigFxElement pElement = BigFxElement.Water, float pDuration = DefaultDuration, int pSeed = 1)
        {
            return new WaveArcSpec { Element = pElement, DurationSeconds = WaveArcCore.ClampDuration(pDuration), Seed = pSeed };
        }
    }

    public static class WaveArcCore
    {
        /// <summary>寿命包络：0.12s 起势 → 保持到 70% → 收尾 30% 渐隐。</summary>
        public static float Envelope(float pT, float pDuration)
        {
            if (pDuration <= 0f || pT <= 0f || pT >= pDuration) return 0f;
            float rise = Math.Min(0.12f, pDuration * 0.08f);
            float k = pT < rise ? pT / rise : 1f;
            float holdEnd = pDuration * 0.70f;
            if (pT <= holdEnd) return k;
            float u = (pT - holdEnd) / (pDuration - holdEnd);
            return k * (1f - u * u * (3f - 2f * u));
        }

        /// <summary>弧头推进进度 0..1（ease-out：前半程推得快，后段压住）。</summary>
        public static float Progress(float pT, float pDuration)
        {
            if (pDuration <= 0f || pT <= 0f) return 0f;
            float u = pT / pDuration;
            if (u >= 1f) return 1f;
            float inv = 1f - u;
            return 1f - inv * inv;
        }

        /// <summary>弧头 x（网格内 px）：从 HeadStartX 一路推到 HeadEndX（前推位移 = 24 格档 ≥ 700px）。</summary>
        public static float HeadX(float pT, float pDuration)
        {
            return WaveArcSpec.HeadStartX + (WaveArcSpec.HeadEndX - WaveArcSpec.HeadStartX) * Progress(pT, pDuration);
        }

        public static float HeadTiles(float pT, float pDuration)
        {
            return HeadX(pT, pDuration) / TiledFxGeometry.PixelsPerTile;
        }

        /// <summary>弧头身后拖尾强度 0..1（0 = 已收尽，1 = 紧贴弧头）。</summary>
        public static float TrailFactor(float pX, float pHeadX)
        {
            float behind = pHeadX - pX;
            if (behind < -2f) return 0f;
            if (behind < 0f) behind = 0f;
            float u = 1f - behind / WaveArcSpec.TrailLengthPx;
            if (u < 0f) return 0f;
            if (u > 1f) return 1f;
            return u;
        }

        /// <summary>
        /// 波峰线 y（网格内 px，y 向下）：弧头处鼓起，身后是随 x 起伏的浪脊；弧头前方（x &gt; headX + 2）返回 NaN。
        /// </summary>
        public static float CrestY(float pX, float pT, float pDuration, int pSeed = 1)
        {
            float headX = HeadX(pT, pDuration);
            if (pX > headX + 2f) return float.NaN;
            float trail = TrailFactor(pX, headX);
            float behind = headX - pX;
            if (behind < 0f) behind = 0f;
            // 切向弧：以弧头为圆心的弓形，越靠弧头越紧；身后按正弦浪脊起伏。
            float bulge = WaveArcSpec.HeadBulgePx * (float)Math.Exp(-(behind * behind) / (2f * 46f * 46f));
            float phase = pX * 0.030f + pT * 6.4f + (pSeed % 7) * 0.31f;
            float ridge = (float)Math.Sin(phase) * WaveArcSpec.CrestAmpPx * trail;
            return WaveArcSpec.CrestBaseY - bulge - ridge;
        }

        /// <summary>波体下缘 y（网格内 px）：紧贴弧头最深，往身后收浅。</summary>
        public static float BodyBottomY(float pX, float pT, float pDuration, int pSeed = 1)
        {
            float headX = HeadX(pT, pDuration);
            float trail = TrailFactor(pX, headX);
            if (trail <= 0f) return float.NaN;
            float crest = CrestY(pX, pT, pDuration, pSeed);
            if (float.IsNaN(crest)) return float.NaN;
            return crest + WaveArcSpec.BodyDepthPx * (0.35f + 0.65f * trail);
        }

        public static float ClampDuration(float pDuration)
        {
            if (float.IsNaN(pDuration) || pDuration <= 0f) return WaveArcSpec.DefaultDuration;
            if (pDuration < WaveArcSpec.MinDuration) return WaveArcSpec.MinDuration;
            if (pDuration > WaveArcSpec.MaxDuration) return WaveArcSpec.MaxDuration;
            return pDuration;
        }

        /// <summary>规格自检：画幅 600–900px、时长 2–5s、前推位移 ≥ 16 格。</summary>
        public static bool WithinSpec(float pDuration)
        {
            return WaveArcSpec.WidthPx >= 600f && WaveArcSpec.WidthPx <= 900f
                && pDuration >= WaveArcSpec.MinDuration && pDuration <= WaveArcSpec.MaxDuration
                && (WaveArcSpec.HeadEndX - WaveArcSpec.HeadStartX) >= 16f * TiledFxGeometry.PixelsPerTile;
        }
    }
}