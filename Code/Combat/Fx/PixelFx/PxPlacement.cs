using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 像素特效贴世界的统一几何口径（实机 PxStage 与离线预览共用）：
    /// 32 个画布像素 = 1 格（与 PxStick 的单位像素格换算及既有实机口径一致）；
    /// 画布原点 (meta.Ox, meta.Oy) 对齐锚点 —— Sprite pivot = (Ox/W, 1 - Oy/H)（y 自底向上）；
    /// 纯领域场按判定半径贴合：层缩放 = 判定半径(格) / DiskRadiusPx。
    /// </summary>
    public static class PxPlacement
    {
        public const float PixelsPerTile = 32f;
        public const float MinWorldTiles = 0.4f;

        public static float WorldTilesOf(int pCanvasW, float pScale)
        {
            if (pCanvasW <= 0) return 1f;
            return Math.Max(MinWorldTiles, pCanvasW / PixelsPerTile * Math.Max(0.05f, pScale));
        }

        /// <summary>领域场：把画布宽度换算成世界格数，使水平判定半径（DiskRadiusPx）恰好等于 fitRadiusTiles 格。</summary>
        public static float FieldWorldTiles(int pCanvasW, float pFitRadiusTiles, float pDiskRadiusPx)
        {
            if (pCanvasW <= 0 || pFitRadiusTiles <= 0f || pDiskRadiusPx <= 1f) return 0f;
            return pFitRadiusTiles * pCanvasW / pDiskRadiusPx;
        }

        public static float ResolveWorldTiles(int pCanvasW, float pBaseWorldTiles, float pFitRadiusTiles, float pDiskRadiusPx)
        {
            float fieldTiles = FieldWorldTiles(pCanvasW, pFitRadiusTiles, pDiskRadiusPx);
            if (fieldTiles > 0f) return fieldTiles;
            return pBaseWorldTiles > 0f ? pBaseWorldTiles : WorldTilesOf(pCanvasW, 1f);
        }

        /// <summary>Sprite 以 pixelsPerUnit=1 创建时的 localScale：世界格数 / 画布宽。</summary>
        public static float LayerScale(int pCanvasW, float pWorldTiles)
        {
            if (pCanvasW <= 0) return 1f;
            return Math.Max(0.0001f, pWorldTiles) / Math.Max(1, pCanvasW);
        }

        public static float PivotX(int pCanvasW, int pOx)
        {
            if (pCanvasW <= 0) return 0.5f;
            return Clamp01((float)pOx / pCanvasW);
        }

        public static float PivotY(int pCanvasH, int pOy)
        {
            if (pCanvasH <= 0) return 0.5f;
            return Clamp01(1f - (float)pOy / pCanvasH);
        }

        /// <summary>1 格 = 32 屏幕像素时，1 个画布像素占多少屏幕像素（用于离线按实机世界缩放投屏）。</summary>
        public static float ScreenPixelsPerCanvasPixel(int pCanvasW, float pScale, float pFitRadiusTiles, float pDiskRadiusPx)
        {
            float worldTiles = ResolveWorldTiles(pCanvasW, WorldTilesOf(pCanvasW, pScale), pFitRadiusTiles, pDiskRadiusPx);
            return LayerScale(pCanvasW, worldTiles) * PixelsPerTile;
        }

        private static float Clamp01(float v)
        {
            if (v < 0f) return 0f;
            if (v > 1f) return 1f;
            return v;
        }
    }
}