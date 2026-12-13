using System;

// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// pixelfx 帧缓冲移植：两张等大的 uint 缓冲，color 存不透明像素、light 存加色辉光，
    /// 最后按上游 composite 的规则合成成 RGBA 字节。帧的左上角对应世界坐标 (Ox, Oy)。
    /// </summary>
    public sealed class PxFrame
    {
        public readonly int W;
        public readonly int H;
        public readonly int Ox;
        public readonly int Oy;
        public readonly uint[] Color;
        public readonly uint[] Light;

        public PxFrame(int w, int h, int ox = 0, int oy = 0)
        {
            W = Math.Max(1, w);
            H = Math.Max(1, h);
            Ox = ox;
            Oy = oy;
            Color = new uint[W * H];
            Light = new uint[W * H];
        }

        public void Clear()
        {
            Array.Clear(Color, 0, Color.Length);
            Array.Clear(Light, 0, Light.Length);
        }

        /// <summary>
        /// 合成到 RGBA 字节（每像素 4 字节，顺序 R,G,B,A）。
        /// bg 传 0xFFFFFF 之类的底色时按 alpha 混合；传 PxColor.None 表示透明底，此时辉光按自身亮度的 alpha 叠加，
        /// 在暗背景上读作加色。
        /// </summary>
        public void Composite(byte[] outRgba, uint bg = PxColor.None, float lightK = 1f)
        {
            if (outRgba == null || outRgba.Length < W * H * 4)
                throw new ArgumentException("outRgba too small", "outRgba");

            int n = W * H;
            for (int i = 0; i < n; i++)
            {
                uint c = Color[i];
                uint l = Light[i] & 0xFFFFFFu;
                int ca = (int)(c >> 24);
                float r, g, b, a;

                if (ca == 255)
                {
                    r = PxColor.Red(c);
                    g = PxColor.Green(c);
                    b = PxColor.Blue(c);
                    a = 255f;
                }
                else if (bg == PxColor.None)
                {
                    r = PxColor.Red(c);
                    g = PxColor.Green(c);
                    b = PxColor.Blue(c);
                    a = ca;
                }
                else
                {
                    float f = ca / 255f;
                    r = PxColor.Red(c) * f + PxColor.Red(bg) * (1f - f);
                    g = PxColor.Green(c) * f + PxColor.Green(bg) * (1f - f);
                    b = PxColor.Blue(c) * f + PxColor.Blue(bg) * (1f - f);
                    a = 255f;
                }

                if (l != 0u)
                {
                    float lr = PxColor.Red(l) * lightK;
                    float lg = PxColor.Green(l) * lightK;
                    float lb = PxColor.Blue(l) * lightK;
                    if (a < 255f)
                    {
                        float pa = a / 255f;
                        float pr = r * pa + lr, pg = g * pa + lg, pb = b * pa + lb;
                        float na = Math.Min(1f, Math.Max(pa, Math.Max(lr, Math.Max(lg, lb)) / 255f));
                        if (na > 0f)
                        {
                            r = Math.Min(255f, pr / na);
                            g = Math.Min(255f, pg / na);
                            b = Math.Min(255f, pb / na);
                            a = na * 255f;
                        }
                    }
                    else
                    {
                        r = Math.Min(255f, r + lr);
                        g = Math.Min(255f, g + lg);
                        b = Math.Min(255f, b + lb);
                    }
                }

                int j = i * 4;
                outRgba[j] = (byte)r;
                outRgba[j + 1] = (byte)g;
                outRgba[j + 2] = (byte)b;
                outRgba[j + 3] = (byte)a;
            }
        }

        /// <summary>
        /// 画布边缘的辉光渐隐（上游 tools/lib/fxlib.mjs 的 edgeFade）：被画布裁断的辉光放到游戏里会显出一个方框，
        /// 所以把最外圈 e 像素内的光照按 smoothstep 压暗，颜色不动。只在出帧/验收时调用，属于呈现层处理。
        /// </summary>
        public void EdgeFade(int e = 8)
        {
            for (int y = 0; y < H; y++)
            {
                int ey = Math.Min(y, H - 1 - y);
                for (int x = 0; x < W; x++)
                {
                    int edge = Math.Min(ey, Math.Min(x, W - 1 - x));
                    if (edge >= e) { x = W - 1 - e; continue; }
                    int i = y * W + x;
                    uint l = Light[i];
                    if ((l & 0xFFFFFFu) == 0u) continue;
                    float u = (edge + 0.5f) / e;
                    float k = u * u * (3f - 2f * u);
                    uint r = (uint)Math.Round((l & 0xFFu) * k);
                    uint g = (uint)Math.Round(((l >> 8) & 0xFFu) * k);
                    uint b = (uint)Math.Round(((l >> 16) & 0xFFu) * k);
                    Light[i] = (l & 0xFF000000u) | r | (g << 8) | (b << 16);
                }
            }
        }
    }
}
