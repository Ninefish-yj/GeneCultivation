using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 养火环·Kindling Ward（px-tech-yanghuo）：自身位常驻温养。脚下一摊边缘不规则的扁平炭烬床，
    /// 中央 4 簇矮火舌按两拍呼吸明灭（涨—收），偶尔崩出火星，床沿一圈暗红光晕。
    /// 不向外扩张、不成环盘、无立柱。
    /// 造型全部自绘：炭床走 PxCharBrush，火舌走 PxFlameBrush，火星走 PxEmberBrush。
    /// 128×128、原点 (64,112)、3.0s 循环、30fps、贴地。
    /// </summary>
    public sealed class PxTechYanghuo : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta("px-tech-yanghuo", "养火环·Kindling Ward",
            128, 128, 64, 112, 3f, 30, "ground");

        private const float D = 3f;

        private struct Clump
        {
            public float X, Y, H, W, Lean;
            public int Seed;
        }

        private struct Pop
        {
            public float X, B0, Vx, Vy, Life;
        }

        private readonly uint[] _hot;
        private readonly uint _soot, _char, _ember;
        private readonly uint[] _spark;
        private readonly List<Clump> _clumps = new List<Clump>();
        private readonly List<Pop> _pops = new List<Pop>();
        private float _t;

        public PxTechYanghuo(uint[] palette = null, int seed = 7)
        {
            var pal = palette ?? new[]
            {
                PxColor.Hex("#FFF4E6"), PxColor.Hex("#FBE0B8"), PxColor.Hex("#F2A95C"),
                PxColor.Hex("#D97A33"), PxColor.Hex("#9A4A1E"), PxColor.Hex("#5C2A12"),
                PxColor.Hex("#2A140C")
            };
            _hot = PxColor.Fit(pal, 7);
            _soot = PxColor.Hex("#3A241C");
            _char = PxColor.Hex("#190C07");
            _ember = PxColor.Hex("#C2531F");
            _spark = new[]
            {
                PxColor.Hex("#FFF3A6"), PxColor.Hex("#FFE26B"),
                PxColor.Hex("#FF9A3A"), PxColor.Hex("#E06A22")
            };

            var r = new PxMath.Rng(seed * 29 + 5);
            // 6 簇火舌贴在脚下余烬圈上（不是堆在中央）：沿地面椭圆分布，前后错开
            float[] angs = { 0.30f, 2.62f, 3.36f, 4.10f, 5.62f, 6.10f };
            float[] hs = { 11.0f, 8.0f, 12.0f, 7.5f, 9.5f, 7.0f };
            for (int i = 0; i < angs.Length; i++)
            {
                float ang = angs[i] + r.Range(-0.10f, 0.10f);
                float rx = 13.5f * r.Range(0.94f, 1.06f);
                _clumps.Add(new Clump
                {
                    X = (float)Math.Cos(ang) * rx,
                    Y = (float)Math.Sin(ang) * 5.0f,
                    H = hs[i] * r.Range(0.92f, 1.08f),
                    W = r.Range(3.4f, 4.6f),
                    Lean = (float)Math.Cos(ang) * 0.30f + r.Range(-0.15f, 0.15f),
                    Seed = r.Int(0, 90000)
                });
            }

            // 偶发爆火星：3s 内 6 颗，循环内周期重放
            for (int i = 0; i < 6; i++)
            {
                _pops.Add(new Pop
                {
                    X = r.Range(-14f, 14f),
                    B0 = (i + 0.37f) / 6f * D,
                    Vx = r.Range(-9f, 9f),
                    Vy = -r.Range(26f, 46f),
                    Life = r.Range(0.42f, 0.68f)
                });
            }
        }

        /// <summary>两拍呼吸包络：u 为 1.5s 周期内的相位，两拍各自快涨慢落。</summary>
        private static float Beat(float u)
        {
            return Math.Max(Pulse(u, 0.10f, 0.05f, 0.28f), Pulse(u, 0.56f, 0.06f, 0.34f) * 0.72f);
        }

        private static float Pulse(float u, float c, float rise, float fall)
        {
            if (u < c - rise || u > c + fall) return 0f;
            return u < c
                ? PxMath.Smooth(c - rise, c, u)
                : 1f - PxMath.Smooth(c, c + fall, u);
        }

        public void Update(float dt)
        {
            _t += dt;
            if (_t > D) _t -= D;
        }

        /// <summary>背层：炭烬床与床沿暗红光晕。</summary>
        public void DrawBack(PxPainter p)
        {
            float u = PxMath.Wrap(_t, 1.5f) / 1.5f;
            float beat = Beat(u);

            // 脚下一圈被烧红的余烬：断续的弧，不是圆环也不是炭堆
            DrawEmberRing(p, beat);

            // 床沿暗红光晕：随呼吸微微起伏
            PxFireLib.FloorLight(p, 0f, -1f, 27f + 2f * beat, 7.5f, _ember, 0.27f + 0.12f * beat);
        }

        /// <summary>
        /// 脚下余烬圈：9 段长短不一、彼此断开的小弧，半径带噪声，只贴地面一条线。
        /// 读成"脚下地面被烧红了一圈"，不是"这儿堆了一垛炭"。
        /// </summary>
        private void DrawEmberRing(PxPainter p, float beat)
        {
            const float rx = 14.5f, ry = 5.0f;
            for (int a = 0; a < 9; a++)
            {
                float a0 = a * (PxMath.TAU / 9f) + 0.22f * (PxMath.Rand(451, a, 3) - 0.5f);
                float span = 0.16f + 0.22f * PxMath.Rand(451, a, 7);
                int steps = 5;
                for (int i = 0; i <= steps; i++)
                {
                    float ang = a0 + span * i / steps;
                    float wob = 0.9f * (PxMath.Noise(ang * 3.1f + _t * 0.7f, 61 + a) - 0.5f) * 2f;
                    float rr = 1f + wob * 0.06f;
                    float x = (float)Math.Cos(ang) * rx * rr;
                    float y = (float)Math.Sin(ang) * ry * rr;
                    float k = 0.35f + 0.45f * beat + 0.25f * PxMath.Noise(ang * 5.7f + _t * 3.3f, 97 + a);
                    uint c = k > 0.72f ? _ember : k > 0.45f ? _char : _soot;
                    p.Blend(x, y, c, 0.55f + 0.42f * k);
                    if (i % 2 == 1) p.Blend(x, y + 0.6f, _soot, 0.30f);
                }
            }
        }

        /// <summary>前层：矮火舌两拍呼吸、偶发火星。</summary>
        public void Draw(PxPainter p)
        {
            float u = PxMath.Wrap(_t, 1.5f) / 1.5f;
            float beat = Beat(u);
            var nz = PxFireLib.LoopNoiseAt(_t, D);

            // 火舌只在脚边一圈腾起又收：dub 时缩到 2px 几乎灭掉，才不像一直烧着的火堆
            int idx = 0;
            foreach (var c in _clumps)
            {
                float flick = 0.80f + 0.20f * nz(6.8f, c.Seed * 0.01f, 0f);
                float h = c.H * (0.34f + 0.76f * beat) * flick;
                if (h < 1.8f) continue;
                PxFlameBrush.Tongue(p, c.X, c.Y, h, c.W * (0.85f + 0.25f * beat), c.Lean, c.Seed, _t, _hot, 1f);
                idx++;
            }

            // 中央不点火：只留一层随呼吸亮一下的暗红热光，避免读成"火堆中心"
            p.Glow(0f, -2f, 9f + 3f * beat, _hot[3], 0.12f + 0.10f * beat);

            foreach (var s in _pops)
            {
                float age = PxMath.Wrap(_t - s.B0, D);
                if (age <= 0f || age > s.Life) continue;
                float k = 1f - age / s.Life;
                float x, y;
                PxEmberBrush.Fly(s.X, -1f, s.Vx, s.Vy, age, 2.5f, -26f, out x, out y);
                PxEmberBrush.Spark(p, x, y, s.Vx, s.Vy + 26f * age, k, _spark);
            }
        }
    }
}