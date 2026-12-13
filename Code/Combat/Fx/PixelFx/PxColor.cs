using System;
using System.Collections.Generic;

// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// pixelfx 颜色层移植：颜色用 uint 表示，内存布局与上游一致（低字节 R、然后 G、B、高字节 A），
    /// 这样帧缓冲可以直接按字节贴到 Texture2D。
    /// </summary>
    public static class PxColor
    {
        public const uint None = 0u;
        public const uint White = 0xFFFFFFFFu;

        public static uint Rgb(int r, int g, int b)
        {
            return (255u << 24) | ((uint)(b & 255) << 16) | ((uint)(g & 255) << 8) | (uint)(r & 255);
        }

        public static uint Rgba(int r, int g, int b, int a)
        {
            return ((uint)(a & 255) << 24) | ((uint)(b & 255) << 16) | ((uint)(g & 255) << 8) | (uint)(r & 255);
        }

        public static int Red(uint c) { return (int)(c & 255u); }
        public static int Green(uint c) { return (int)((c >> 8) & 255u); }
        public static int Blue(uint c) { return (int)((c >> 16) & 255u); }
        public static int Alpha(uint c) { return (int)((c >> 24) & 255u); }

        /// <summary>"#rgb" / "#rrggbb"（带不带 # 都认）。</summary>
        public static uint Hex(string h)
        {
            if (string.IsNullOrEmpty(h)) return None;
            string s = h[0] == '#' ? h.Substring(1) : h;
            if (s.Length == 3)
            {
                s = new string(new[] { s[0], s[0], s[1], s[1], s[2], s[2] });
            }
            if (s.Length < 6) return None;
            int v = Convert.ToInt32(s.Substring(0, 6), 16);
            return Rgb((v >> 16) & 255, (v >> 8) & 255, v & 255);
        }

        public static uint Mix(uint a, uint b, float t)
        {
            t = PxMath.Clamp(t);
            return Rgb(
                (int)(Red(a) + (Red(b) - Red(a)) * t),
                (int)(Green(a) + (Green(b) - Green(a)) * t),
                (int)(Blue(a) + (Blue(b) - Blue(a)) * t));
        }

        public static uint Scale(uint c, float k)
        {
            return Rgb(
                Math.Min(255, (int)(Red(c) * k)),
                Math.Min(255, (int)(Green(c) * k)),
                Math.Min(255, (int)(Blue(c) * k)));
        }

        public static float Luma(uint c)
        {
            return (0.299f * Red(c) + 0.587f * Green(c) + 0.114f * Blue(c)) / 255f;
        }

        /// <summary>把任意长度的色阶重采样到 n 级，两端保持不动。</summary>
        public static uint[] Fit(IList<uint> ramp, int n)
        {
            if (ramp == null || ramp.Count == 0) return new uint[0];
            if (ramp.Count == n) return new List<uint>(ramp).ToArray();
            var outp = new uint[n];
            int last = Math.Max(1, n - 1);
            for (int i = 0; i < n; i++)
            {
                int idx = (int)Math.Round(i * (ramp.Count - 1) / (float)last);
                outp[i] = ramp[PxMath.ClampInt(idx, 0, ramp.Count - 1)];
            }
            return outp;
        }

        /// <summary>火焰色阶：上游传的是「暗 → 亮」，取用时要反转成 hot-first。</summary>
        public static uint[] HotFirst(uint[] ramp)
        {
            var h = new uint[ramp.Length];
            for (int i = 0; i < ramp.Length; i++) h[i] = ramp[ramp.Length - 1 - i];
            return h;
        }
    }
}
