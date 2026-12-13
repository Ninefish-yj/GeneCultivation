using Code.Combat.Fx.PixelFx;

namespace PxfxRender
{
    /// <summary>预览用的夜空背景（上游 core/scene.js 的 "sky" 移植）：带抖动的夜渐层，零星几点星。</summary>
    internal static class PxBackdrop
    {
        private static readonly uint SkyBase = PxColor.Hex("#15131d");
        private static readonly uint Top = PxColor.Hex("#0d0b14");
        private static readonly uint Low = PxColor.Hex("#221d33");
        private static readonly uint Star = PxColor.Hex("#cfc8ff");

        private static readonly int[] Bayer = { 0, 8, 2, 10, 12, 4, 14, 6, 3, 11, 1, 9, 15, 7, 13, 5 };

        private static readonly uint FloorEdge = PxColor.Hex("#4a4263");
        private static readonly uint Floor = PxColor.Hex("#2b2639");
        private static readonly uint FloorDark = PxColor.Hex("#211d2d");
        private static readonly uint Mortar = PxColor.Hex("#1a1724");

        /// <summary>地面背景（上游 core/scene.js 的 "ground" 移植）：groundY 以下是石砖地，逐行错缝、带灰浆。</summary>
        public static void Ground(byte[] rgba, int w, int h, int groundY)
        {
            uint baseCol = SkyBase;
            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    uint c = baseCol;
                    if (y >= groundY)
                    {
                        int gy = y - groundY;
                        if (gy == 0) c = FloorEdge;
                        else
                        {
                            int row = (gy - 1) / 5, off = row % 2 != 0 ? 6 : 0;
                            bool mortar = (gy - 1) % 5 == 4 || (x + off) % 12 == 0;
                            c = mortar ? Mortar : gy < 3 ? Floor : FloorDark;
                        }
                    }
                    int i = (y * w + x) * 4;
                    rgba[i] = (byte)PxColor.Red(c);
                    rgba[i + 1] = (byte)PxColor.Green(c);
                    rgba[i + 2] = (byte)PxColor.Blue(c);
                    rgba[i + 3] = 255;
                }
            }
        }

        /// <summary>纯色背景（上游 "light" 等）。</summary>
        public static void Flat(byte[] rgba, int w, int h, uint c)
        {
            for (int i = 0; i < w * h; i++)
            {
                int j = i * 4;
                rgba[j] = (byte)PxColor.Red(c);
                rgba[j + 1] = (byte)PxColor.Green(c);
                rgba[j + 2] = (byte)PxColor.Blue(c);
                rgba[j + 3] = 255;
            }
        }

        public static void Sky(byte[] rgba, int w, int h)
        {
            for (int y = 0; y < h; y++)
            {
                float t = y / (float)System.Math.Max(1, h - 1);
                for (int x = 0; x < w; x++)
                {
                    int step = (int)(t * 5f + Bayer[((y & 3) << 2) | (x & 3)] / 16f);
                    uint c = PxColor.Mix(Top, Low, System.Math.Min(1f, step / 4f));
                    float r = PxMath.Hash(x, y, 77) / 4294967296f;
                    if (r > 0.994f) c = PxColor.Mix(c, Star, 0.35f + (r - 0.994f) * 90f);
                    int i = (y * w + x) * 4;
                    rgba[i] = (byte)PxColor.Red(c);
                    rgba[i + 1] = (byte)PxColor.Green(c);
                    rgba[i + 2] = (byte)PxColor.Blue(c);
                    rgba[i + 3] = 255;
                }
            }
        }

        /// <summary>把特效（直通色 + alpha）叠到已铺好的夜空上。</summary>
        public static void Blend(byte[] rgba, byte[] fx, int w, int h)
        {
            for (int i = 0; i < w * h * 4; i += 4)
            {
                float a = fx[i + 3] / 255f;
                if (a <= 0f) continue;
                rgba[i] = (byte)(fx[i] * a + rgba[i] * (1f - a));
                rgba[i + 1] = (byte)(fx[i + 1] * a + rgba[i + 1] * (1f - a));
                rgba[i + 2] = (byte)(fx[i + 2] * a + rgba[i + 2] * (1f - a));
            }
        }
    }
}
