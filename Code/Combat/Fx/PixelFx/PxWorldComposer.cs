using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>世界取景参数：输出图以 1 格 = PixelsPerTile 屏幕像素取景，Anchor 为画布锚点（原画布 Ox/Oy）在输出图里的位置。</summary>
    public struct PxWorldView
    {
        public int Width;
        public int Height;
        public float PixelsPerTile;
        public float AnchorX;
        public float AnchorY;
        public bool MirrorX;
    }

    /// <summary>
    /// 把画布层按实机世界缩放/锚点/朝向投到世界取景图上（离线世界预览与无头实机对照共用）。
    /// 映射与实机 SpriteRenderer 完全一致：pivot = (Ox/W, 1-Oy/H)，localScale = LayerScale，
    /// 屏幕像素 = 画布像素 × LayerScale × PixelsPerTile；最近邻采样；镜像绕锚点翻转。
    /// </summary>
    public static class PxWorldComposer
    {
        /// <summary>画布坐标（以像素左上角为 0，连续像素网格）→ 输出图坐标。</summary>
        public static void CanvasToView(PxWorldView pView, PxEffectMeta pMeta, float pLayerScale,
            float pCanvasX, float pCanvasY, out float pViewX, out float pViewY)
        {
            float factor = pLayerScale * pView.PixelsPerTile;
            float relX = (pCanvasX - pMeta.Ox) * factor;
            if (pView.MirrorX) relX = -relX;
            pViewX = pView.AnchorX + relX;
            pViewY = pView.AnchorY + (pCanvasY - pMeta.Oy) * factor;
        }

        /// <summary>输出图整数像素中心 → 画布整数像素坐标；越界返回 false。</summary>
        public static bool TryMapViewPixel(PxWorldView pView, PxEffectMeta pMeta, float pLayerScale,
            int pViewX, int pViewY, out int pCanvasX, out int pCanvasY)
        {
            pCanvasX = pCanvasY = 0;
            if (pMeta == null || pMeta.W <= 0 || pMeta.H <= 0) return false;
            float factor = pLayerScale * pView.PixelsPerTile;
            if (factor <= 0f) return false;
            float relX = (pViewX + 0.5f - pView.AnchorX) / factor;
            if (pView.MirrorX) relX = -relX;
            float relY = (pViewY + 0.5f - pView.AnchorY) / factor;
            int cx = (int)Math.Floor(pMeta.Ox + relX);
            int cy = (int)Math.Floor(pMeta.Oy + relY);
            if (cx < 0 || cy < 0 || cx >= pMeta.W || cy >= pMeta.H) return false;
            pCanvasX = cx;
            pCanvasY = cy;
            return true;
        }

        /// <summary>按实机世界缩放把两层画布合成到世界取景缓冲（dst 已铺好底图/网格）。</summary>
        public static void Composite(byte[] pDstRgba, PxWorldView pView, PxEffectMeta pMeta, float pLayerScale,
            byte[] pBaseRgba, byte[] pLightRgba)
        {
            if (pDstRgba == null || pMeta == null || pBaseRgba == null) return;
            bool hasLight = pLightRgba != null && pLightRgba.Length >= pMeta.W * pMeta.H * 4;
            for (int sy = 0; sy < pView.Height; sy++)
            {
                for (int sx = 0; sx < pView.Width; sx++)
                {
                    int cx, cy;
                    if (!TryMapViewPixel(pView, pMeta, pLayerScale, sx, sy, out cx, out cy)) continue;
                    int si = (cy * pMeta.W + cx) * 4;
                    int di = (sy * pView.Width + sx) * 4;
                    byte la = 0, lr = 0, lg = 0, lb = 0;
                    if (hasLight && pLightRgba[si + 3] != 0)
                    {
                        la = pLightRgba[si + 3];
                        lr = pLightRgba[si];
                        lg = pLightRgba[si + 1];
                        lb = pLightRgba[si + 2];
                    }
                    PxRenderPipeline.BlendPixel(pDstRgba, di,
                        pBaseRgba[si], pBaseRgba[si + 1], pBaseRgba[si + 2], pBaseRgba[si + 3],
                        lr, lg, lb, la);
                }
            }
        }
    }
}