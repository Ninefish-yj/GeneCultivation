using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 离线预览与实机共用的帧渲染 → 合成分解管线。
    ///
    /// 合成口径（与 PxFrame.Composite(bg) 等价）：
    ///   dest = clamp( baseRGB * baseA + bg * (1 - baseA) + light )
    /// 实机拆成两层 SpriteRenderer：
    ///   · 底色层：直通 RGBA（Sprites/Default 正常 alpha 混合，等价 baseRGB*baseA + bg*(1-baseA)）
    ///   · 辉光层：RGB=light、A=255（Particles/Additive，在底色层之后加色）
    /// 不再把 light 折进直通 RGBA 的 alpha（那会让辉光处 alpha 抬高、遮蔽背景，实机偏暗/硬边）。
    /// </summary>
    public static class PxRenderPipeline
    {
        public const int EdgeFadePixels = 8;

        /// <summary>
        /// 清帧 → 放置画布原点 (meta.Ox, meta.Oy) → DrawBack/Draw → EdgeFade(8) → 拆底色层/辉光层 → 应用色相/透明度。
        /// 返回帧内是否含辉光；lightRgba 按需分配（无辉光时不分配）。
        /// </summary>
        public static bool RenderFrame(PxFrame pFrame, PxPainter pPainter, IPxEffect pFx, PxEffectMeta pMeta,
            byte[] pBaseRgba, ref byte[] pLightRgba, float pHueDeg = 0f, float pAlpha = 1f)
        {
            if (pFrame == null || pPainter == null || pFx == null || pMeta == null) return false;
            pFrame.Clear();
            pPainter.Reset();
            pPainter.Place(pMeta.Ox, pMeta.Oy);
            pFx.DrawBack(pPainter);
            pFx.Draw(pPainter);
            pFrame.EdgeFade(EdgeFadePixels);
            return SplitLayers(pFrame, pBaseRgba, ref pLightRgba, pHueDeg, pAlpha);
        }

        /// <summary>把 PxFrame 的 Color/Light 拆成底层直通 RGBA 与加色层（RGB + A=255）。</summary>
        public static bool SplitLayers(PxFrame pFrame, byte[] pBaseRgba, ref byte[] pLightRgba,
            float pHueDeg = 0f, float pAlpha = 1f)
        {
            if (pFrame == null) return false;
            int n = pFrame.W * pFrame.H;
            int need = n * 4;
            if (pBaseRgba == null || pBaseRgba.Length < need)
                throw new ArgumentException("baseRgba too small", "pBaseRgba");

            bool hasLight = false;
            for (int i = 0; i < n; i++)
            {
                uint c = pFrame.Color[i];
                int j = i * 4;
                pBaseRgba[j] = (byte)(c & 255u);
                pBaseRgba[j + 1] = (byte)((c >> 8) & 255u);
                pBaseRgba[j + 2] = (byte)((c >> 16) & 255u);
                pBaseRgba[j + 3] = (byte)(c >> 24);
                if ((pFrame.Light[i] & 0xFFFFFFu) != 0u) hasLight = true;
            }

            if (hasLight)
            {
                if (pLightRgba == null || pLightRgba.Length < need) pLightRgba = new byte[need];
                for (int i = 0; i < n; i++)
                {
                    uint l = pFrame.Light[i] & 0xFFFFFFu;
                    int j = i * 4;
                    pLightRgba[j] = (byte)(l & 255u);
                    pLightRgba[j + 1] = (byte)((l >> 8) & 255u);
                    pLightRgba[j + 2] = (byte)((l >> 16) & 255u);
                    pLightRgba[j + 3] = l != 0u ? (byte)255 : (byte)0;
                }
            }
            else if (pLightRgba != null)
            {
                Array.Clear(pLightRgba, 0, Math.Min(pLightRgba.Length, need));
            }

            PxTint.ApplyLayers(pBaseRgba, hasLight ? pLightRgba : null, pHueDeg, pAlpha);
            return hasLight;
        }

        /// <summary>按 rgba 底色填满整个缓冲（BGRA→RGBA 字节序见 PxColor：低字节 R）。</summary>
        public static void FillBackground(byte[] pDstRgba, int pWidth, int pHeight, uint pBg)
        {
            if (pDstRgba == null) return;
            int need = pWidth * pHeight * 4;
            if (pDstRgba.Length < need) throw new ArgumentException("dstRgba too small", "pDstRgba");
            byte r = (byte)(pBg & 255u);
            byte g = (byte)((pBg >> 8) & 255u);
            byte b = (byte)((pBg >> 16) & 255u);
            byte a = (byte)(pBg >> 24);
            for (int i = 0; i < need; i += 4)
            {
                pDstRgba[i] = r;
                pDstRgba[i + 1] = g;
                pDstRgba[i + 2] = b;
                pDstRgba[i + 3] = a;
            }
        }

        /// <summary>
        /// 单像素两阶段合成（模拟实机两层材质）：
        /// base 正常 alpha 混合到 dst，再叠加 additive light；返回值均已 clamp 到 0..255。
        /// </summary>
        public static void BlendPixel(byte[] pDst, int pDstIndex,
            byte pBr, byte pBg, byte pBb, byte pBa,
            byte pLr, byte pLg, byte pLb, byte pLa,
            float pLightK = 1f)
        {
            float ba = pBa / 255f;
            float inv = 1f - ba;
            float dr = pDst[pDstIndex];
            float dg = pDst[pDstIndex + 1];
            float db = pDst[pDstIndex + 2];
            float da = pDst[pDstIndex + 3] / 255f;

            float r = pBr * ba + dr * inv;
            float g = pBg * ba + dg * inv;
            float b = pBb * ba + db * inv;
            float a = ba + da * inv;

            if (pLa != 0 && pLightK > 0f)
            {
                float lk = pLa / 255f * pLightK;
                r += pLr * lk;
                g += pLg * lk;
                b += pLb * lk;
                a = Math.Min(1f, a + lk);
            }

            pDst[pDstIndex] = (byte)Math.Min(255f, r);
            pDst[pDstIndex + 1] = (byte)Math.Min(255f, g);
            pDst[pDstIndex + 2] = (byte)Math.Min(255f, b);
            pDst[pDstIndex + 3] = (byte)(Math.Min(1f, a) * 255f);
        }

        /// <summary>把已拆分的两层合成到已有背景缓冲上（预览/无头对照使用，等价实机两层 GPU 混合）。</summary>
        public static void CompositeOver(byte[] pDstRgba, byte[] pBaseRgba, byte[] pLightRgba)
        {
            if (pDstRgba == null || pBaseRgba == null) return;
            int n = Math.Min(pDstRgba.Length, pBaseRgba.Length) / 4;
            bool hasLight = pLightRgba != null && pLightRgba.Length >= pBaseRgba.Length;
            for (int i = 0; i < n; i++)
            {
                int j = i * 4;
                byte la = 0, lr = 0, lg = 0, lb = 0;
                if (hasLight && pLightRgba[j + 3] != 0)
                {
                    la = pLightRgba[j + 3];
                    lr = pLightRgba[j];
                    lg = pLightRgba[j + 1];
                    lb = pLightRgba[j + 2];
                }
                BlendPixel(pDstRgba, j,
                    pBaseRgba[j], pBaseRgba[j + 1], pBaseRgba[j + 2], pBaseRgba[j + 3],
                    lr, lg, lb, la);
            }
        }

        /// <summary>直接按 frame 的单帧合成到平铺底色（与 PxFrame.Composite(bg) 逐字节一致）。</summary>
        public static void CompositeFrameOverBackground(PxFrame pFrame, byte[] pDstRgba, uint pBg, float pLightK = 1f)
        {
            if (pFrame == null || pDstRgba == null) return;
            FillBackground(pDstRgba, pFrame.W, pFrame.H, pBg);
            CompositeFrameOverBuffer(pFrame, pDstRgba, pLightK);
        }

        /// <summary>直接按 frame 的单帧合成到已有背景缓冲（预览天空/地面底图复用）。</summary>
        public static void CompositeFrameOverBuffer(PxFrame pFrame, byte[] pDstRgba, float pLightK = 1f)
        {
            if (pFrame == null || pDstRgba == null) return;
            int n = pFrame.W * pFrame.H;
            for (int i = 0; i < n; i++)
            {
                uint c = pFrame.Color[i];
                uint l = pFrame.Light[i] & 0xFFFFFFu;
                int j = i * 4;
                BlendPixel(pDstRgba, j,
                    (byte)(c & 255u), (byte)((c >> 8) & 255u), (byte)((c >> 16) & 255u), (byte)(c >> 24),
                    (byte)(l & 255u), (byte)((l >> 8) & 255u), (byte)((l >> 16) & 255u),
                    l != 0u ? (byte)255 : (byte)0, pLightK);
            }
        }
    }
}