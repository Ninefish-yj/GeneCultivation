using System;

// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// pixelfx 数学层移植：缓动、哈希随机、值噪声。
    /// 与上游 src/core/math.js 一一对应，纯函数、确定性——同一时刻 t 画出的像素永远一样。
    /// </summary>
    public static class PxMath
    {
        public const float TAU = (float)(Math.PI * 2.0);
        public const float PI = (float)Math.PI;

        public static float Clamp(float x, float a = 0f, float b = 1f)
        {
            return x < a ? a : (x > b ? b : x);
        }

        public static int ClampInt(int x, int a, int b)
        {
            return x < a ? a : (x > b ? b : x);
        }

        public static float Lerp(float a, float b, float t)
        {
            return a + (b - a) * t;
        }

        public static float Fract(float x)
        {
            return x - (float)Math.Floor(x);
        }

        public static float Wrap(float x, float m)
        {
            return ((x % m) + m) % m;
        }

        public static int WrapInt(int x, int m)
        {
            return ((x % m) + m) % m;
        }

        /// <summary>t 在 [t0, t1] 里的进度，之前 0、之后 1。</summary>
        public static float Seg(float t, float t0, float t1)
        {
            return Clamp((t - t0) / (t1 - t0));
        }

        /// <summary>Hermite smoothstep。</summary>
        public static float Smooth(float e0, float e1, float x)
        {
            float t = Seg(x, e0, e1);
            return t * t * (3f - 2f * t);
        }

        /// <summary>0 → 1 → 0 的正弦鼓包。</summary>
        public static float Bump(float t, float t0, float t1)
        {
            if (t <= t0 || t >= t1) return 0f;
            return (float)Math.Sin(Math.PI * Seg(t, t0, t1));
        }

        // ---- 缓动：输入输出都在 0..1（back 会过冲）

        public static float InQuad(float t) { return t * t; }

        public static float OutQuad(float t) { return 1f - (1f - t) * (1f - t); }

        public static float OutCubic(float t)
        {
            float u = 1f - t;
            return 1f - u * u * u;
        }

        public static float InCubic(float t) { return t * t * t; }

        public static float OutQuart(float t)
        {
            float u = 1f - t;
            return 1f - u * u * u * u;
        }

        public static float InOutQuad(float t)
        {
            if (t < 0.5f) return 2f * t * t;
            float u = -2f * t + 2f;
            return 1f - u * u / 2f;
        }

        public static float InSine(float t) { return 1f - (float)Math.Cos(t * Math.PI / 2.0); }

        public static float OutSine(float t) { return (float)Math.Sin(t * Math.PI / 2.0); }

        public static float OutExpo(float t)
        {
            if (t >= 1f) return 1f;
            return 1f - (float)Math.Pow(2.0, -10.0 * t);
        }

        public static float InBack(float t, float s = 1.70158f)
        {
            if (t <= 0f) return 0f;
            if (t >= 1f) return 1f;
            return (s + 1f) * t * t * t - s * t * t;
        }

        public static float OutBack(float t, float s = 1.70158f)
        {
            if (t <= 0f) return 0f;
            if (t >= 1f) return 1f;
            float u = t - 1f;
            return 1f + (s + 1f) * u * u * u + s * u * u;
        }

        public static float OutBounce(float t)
        {
            const float n = 7.5625f, d = 2.75f;
            if (t < 1f / d) return n * t * t;
            if (t < 2f / d) { t -= 1.5f / d; return n * t * t + 0.75f; }
            if (t < 2.5f / d) { t -= 2.25f / d; return n * t * t + 0.9375f; }
            t -= 2.625f / d;
            return n * t * t + 0.984375f;
        }

        // ---- 哈希随机：与上游 hash/rand/Rng 逐位对齐

        public static uint Hash(params int[] ns)
        {
            unchecked
            {
                uint h = 0x9e3779b9;
                for (int i = 0; i < ns.Length; i++)
                {
                    h = (uint)((h ^ (uint)ns[i]) * 0x85ebca6b);
                    h ^= h >> 13;
                    h = h * 0xc2b2ae35;
                    h ^= h >> 16;
                }
                return h;
            }
        }

        /// <summary>[0,1) 的确定性随机。</summary>
        public static float Rand(params int[] ns)
        {
            return Hash(ns) / 4294967296f;
        }

        /// <summary>值噪声，[-1,1]。</summary>
        public static float Noise(float x, int seed = 0)
        {
            float fl = (float)Math.Floor(x);
            int i = (int)fl;
            float f = x - fl, u = f * f * (3f - 2f * f);
            return Lerp(Rand(i, seed), Rand(i + 1, seed), u) * 2f - 1f;
        }

        /// <summary>二维值噪声，[-1,1]。</summary>
        public static float Noise2(float x, float y, int seed = 0)
        {
            float fx0 = (float)Math.Floor(x), fy0 = (float)Math.Floor(y);
            int ix = (int)fx0, iy = (int)fy0;
            float fx = x - fx0, fy = y - fy0;
            float ux = fx * fx * (3f - 2f * fx), uy = fy * fy * (3f - 2f * fy);
            float a = Rand(ix, iy, seed), b = Rand(ix + 1, iy, seed);
            float c = Rand(ix, iy + 1, seed), d = Rand(ix + 1, iy + 1, seed);
            return Lerp(Lerp(a, b, ux), Lerp(c, d, ux), uy) * 2f - 1f;
        }

        public static float Fbm(float x, float y, int seed = 0, int octaves = 3)
        {
            float s = 0f, a = 0.5f, n = 0f;
            for (int o = 0; o < octaves; o++)
            {
                s += Noise2(x, y, seed + o * 101) * a;
                n += a;
                x *= 2.03f;
                y *= 2.03f;
                a *= 0.5f;
            }
            return s / n;
        }

        /// <summary>按周期重复的平滑值噪声，[-1,1]（火焰循环不接缝用）。</summary>
        public static float Pnoise(float x, int period, int seed = 0)
        {
            float fl = (float)Math.Floor(x);
            int i = (int)fl;
            float f = x - fl, u = f * f * (3f - 2f * f);
            float a = Rand(WrapInt(i, period), seed);
            float b = Rand(WrapInt(i + 1, period), seed);
            return (a + (b - a) * u) * 2f - 1f;
        }

        /// <summary>以 seed 起始、按粒子序号取值的确定性随机流（mulberry32）。</summary>
        public sealed class Rng
        {
            private uint _s;

            public Rng(int seed = 1)
            {
                _s = (uint)seed;
                if (_s == 0u) _s = 1u;
            }

            /// <summary>用新种子重置随机流；之后产生的序列与新构造 <see cref="Rng(int)"/> 完全一致。</summary>
            public void Reset(int seed)
            {
                _s = (uint)seed;
                if (_s == 0u) _s = 1u;
            }

            public float Next()
            {
                unchecked
                {
                    _s = _s + 0x6d2b79f5u;
                    uint t = _s;
                    t = (uint)((int)(t ^ (t >> 15)) * (int)(t | 1u));
                    t ^= t + (uint)((int)(t ^ (t >> 7)) * (int)(t | 61u));
                    return (t ^ (t >> 14)) / 4294967296f;
                }
            }

            public float Range(float a, float b)
            {
                return a + (b - a) * Next();
            }

            public int Int(int a, int b)
            {
                return (int)Math.Floor(Range(a, b + 1f));
            }

            public bool Chance(float p)
            {
                return Next() < p;
            }

            /// <summary>按 50% 概率取 ±1。</summary>
            public float Sign()
            {
                return Next() < 0.5f ? -1f : 1f;
            }

            /// <summary>从一组候选里等概率取一个。</summary>
            public T Pick<T>(T[] items)
            {
                return items[Int(0, items.Length - 1)];
            }

            public float Gauss()
            {
                return (Next() + Next() + Next() + Next() - 2f) * 1.732f;
            }
        }
    }
}
