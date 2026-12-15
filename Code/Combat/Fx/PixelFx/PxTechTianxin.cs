using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 添薪·Feed the Hearth（px-tech-tianxin）：Boon·自身增益，薪火律·二阶。
    /// 现象：手插进脚下火里一搅，火苗整簇抬高、烧得更旺，火星往上窜。
    /// 盲读造型：脚下先是一小簇火，2–3 块薪团从上方斜落进火里（带下落轨迹与落点冲击），
    /// 落点爆出向上窜的新火，整簇明显比添之前更高、更宽。
    /// 四拍：起手 0–0.18s 小簇压底 / 主体 0.18–1.30s 薪团接连落入、逐次爆出新火涨高
    ///      / 定帧 1.30–1.55s 全簇最旺一拍 / 余韵 1.55–2.20s 收成高宽稳火，火星上窜。
    /// 剪影特征：新火从落点窜高，整体更高更宽。
    /// 造型全自绘：只调 PxFlameBrush / PxEmberBrush / PxCharBrush 与 PxPainter 通用手法。
    /// 112×100、原点 (56,88)、2.2s、30fps、贴地。
    /// </summary>
    public sealed class PxTechTianxin : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-tianxin", "添薪·Feed the Hearth", 112, 100, 56, 88, 2.2f, 30, "ground");

        private const float Flight = 0.34f;   // 薪团下落用时
        private const float GrowEnd = 1.30f;
        private const float PeakEnd = 1.55f;
        private const float Gone = 2.20f;

        private struct Chunk
        {
            public float X0, Y0, Vx, Vy, B0, LandX, Seed;
        }

        private struct Tongue
        {
            public float Off, W, LowH, TallH, Lean, Seed;
        }

        private readonly uint[] _hot;
        private readonly uint[] _spark;
        private readonly uint _soot, _char, _ember, _smoke;
        private readonly Chunk[] _chunks;
        private readonly Tongue[] _tongues;
        private readonly Tongue[] _bursts;
        private float _t;

        public PxTechTianxin(uint[] palette = null, int seed = 7)
        {
            var pal = palette ?? new[]
            {
                PxColor.Hex("#FFF8E2"), PxColor.Hex("#FFE7A8"), PxColor.Hex("#FFC258"),
                PxColor.Hex("#FF9128"), PxColor.Hex("#D05711"), PxColor.Hex("#7E300B"),
                PxColor.Hex("#33110A")
            };
            _hot = PxColor.Fit(pal, 7);
            _spark = new[]
            {
                PxColor.Hex("#FFFBCC"), PxColor.Hex("#FFE07A"),
                PxColor.Hex("#FFA032"), PxColor.Hex("#E8601A")
            };
            _soot = PxColor.Hex("#33110A");
            _char = PxColor.Hex("#241006");
            _ember = PxColor.Hex("#D05711");
            _smoke = PxColor.Hex("#6B5A50");

            var r = new PxMath.Rng(seed * 17 + 3);

            // 三块落入的薪团：错峰从上方斜落，落点铺在簇面上
            _chunks = new Chunk[3];
            float[] landX = { -9f, 0f, 9f };
            for (int i = 0; i < _chunks.Length; i++)
            {
                _chunks[i] = new Chunk
                {
                    X0 = landX[i] + (i == 1 ? 10f : -10f),
                    Y0 = -30f - 2f * i,
                    Vx = landX[i] == 0f ? -5f : 6f,
                    Vy = 10f + 1.5f * i,
                    B0 = 0.20f + 0.30f * i,
                    LandX = landX[i],
                    Seed = r.Int(0, 9000)
                };
            }

            // 主体火簇：先矮，随落入薪团逐次长高长宽
            _tongues = new Tongue[5];
            for (int i = 0; i < _tongues.Length; i++)
            {
                float u = (i + 0.5f) / _tongues.Length;
                _tongues[i] = new Tongue
                {
                    Off = (u - 0.5f) * 24f + r.Range(-1.2f, 1.2f),
                    W = 1.7f + 0.7f * r.Next(),
                    LowH = 5f,
                    TallH = 16f + 9f * (1f - Math.Abs(u - 0.5f) * 1.6f) + 3f * r.Next(),
                    Lean = r.Range(-0.30f, 0.30f),
                    Seed = r.Int(0, 9000)
                };
            }

            // 每个落点的冲击爆火：两小舌
            _bursts = new Tongue[6];
            for (int i = 0; i < _bursts.Length; i++)
            {
                _bursts[i] = new Tongue
                {
                    Off = landX[i / 2] + (i % 2 == 0 ? -1.6f : 1.6f),
                    W = 1.2f,
                    LowH = 3f,
                    TallH = 7f,
                    Lean = (i % 2 == 0 ? -0.3f : 0.3f),
                    Seed = r.Int(0, 9000)
                };
            }
        }

        public void Update(float dt) { _t += dt; }

        /// <summary>背层：脚下炭痕，随火涨铺宽。</summary>
        public void DrawBack(PxPainter p)
        {
            int landed = 0;
            foreach (var c in _chunks)
                if (_t >= c.B0 + Flight) landed++;
            float fedK = PxMath.Clamp(landed / 3f);
            float heat = 0.16f + 0.30f * fedK;
            PxCharBrush.Patch(p, 0f, 0.5f, 6f + 8f * fedK, 1.8f, 313, _soot, _char, _ember, heat);
        }

        public void Draw(PxPainter p)
        {
            int landed = 0;
            foreach (var c in _chunks)
                if (_t >= c.B0 + Flight) landed++;
            float fedK = PxMath.Clamp(landed / 3f);
            float grow = PxMath.Smooth(0.18f, GrowEnd, _t);
            float fall = 1f - PxMath.Smooth(PeakEnd, Gone, _t);
            float peak = PxMath.Bump(_t, 0.18f, PeakEnd);

            // —— 主体火簇：随添入薪团逐次抬高、铺宽 ——
            for (int i = 0; i < _tongues.Length; i++)
            {
                Tongue f = _tongues[i];
                float h = f.LowH + (f.TallH - f.LowH) * fedK * grow;
                if (h < 1.5f) continue;
                float flick = 0.86f + 0.26f * PxMath.Noise(_t * 6.2f + f.Seed, (int)f.Seed);
                PxFlameBrush.Tongue(p, f.Off * (0.7f + 0.6f * fedK), 0.5f, h * flick, f.W,
                    f.Lean, (int)f.Seed, _t, _hot, 1f);
            }

            // —— 薪团下落 + 落点冲击 ——
            for (int i = 0; i < _chunks.Length; i++)
            {
                Chunk c = _chunks[i];
                float landT = c.B0 + Flight;

                // 下落段：薪团 + 向上拖的轨迹
                float age = _t - c.B0;
                if (age >= 0f && age < Flight)
                {
                    float x, y;
                    PxEmberBrush.Fly(c.X0, c.Y0, c.Vx, c.Vy, age, 0f, 26f, out x, out y);
                    p.Line(x, y, x - c.Vx * 0.06f, y - c.Vy * 0.06f, _hot[5], 0.5f);
                    p.Px(x, y, _soot);
                    p.Px(x + 1f, y, _char);
                    p.Dot(x, y - 1f, _hot[5], 0.7f);
                }

                // 落点冲击：一小簇向上窜的新火 + 白热闪
                float ba = _t - landT;
                if (ba >= 0f && ba < 0.26f)
                {
                    float k = 1f - ba / 0.26f;
                    int b0 = i * 2;
                    for (int b = 0; b < 2; b++)
                    {
                        Tongue bt = _bursts[b0 + b];
                        PxFlameBrush.Tongue(p, bt.Off, 0.5f, bt.TallH * k, bt.W, bt.Lean,
                            (int)bt.Seed, _t, _hot, 0.7f);
                    }
                    p.Dot(c.LandX, 0.5f, _hot[0], 0.9f * k);
                    p.Glow(c.LandX, 0.5f, 4f, _hot[2], 0.30f * k);
                }
            }

            // 簇底白热：定帧一拍透白
            float core = 0.35f + 0.65f * peak;
            p.Glow(0f, -1f, 5.5f + 3.5f * peak, _hot[2], 0.30f * core);
            if (peak > 0.55f)
            {
                p.Dot(0f, -1f, _hot[0], 0.95f * peak);
                p.Dot(-1f, 0f, _hot[1], 0.7f * peak);
            }

            // 上窜火星
            for (int i = 0; i < 6; i++)
            {
                float b0 = 0.30f + 0.10f * i;
                float a = _t - b0;
                if (a < 0f || a > 0.6f) continue;
                float k = 1f - a / 0.6f;
                float lx, ly;
                PxEmberBrush.Fly((i - 2.5f) * 4.4f, -3f,
                    PxMath.Rand(101, i, 3) * 16f - 8f, -30f - 12f * PxMath.Rand(101, i, 7),
                    a, 4f, 12f, out lx, out ly);
                PxEmberBrush.Ember(p, lx, ly, k, 1.1f, _spark, 2f);
            }

            // 收尾：稳火暗红余温 + 一缕暖灰烟
            if (_t > PeakEnd)
            {
                float k = 1f - PxMath.Smooth(PeakEnd, Gone, _t);
                p.Dot(-3f, 0.5f, _ember, 0.50f * k);
                p.Dot(3f, 0.5f, _hot[5], 0.40f * k);
                float st = PxMath.Smooth(PeakEnd + 0.10f, Gone, _t);
                p.Dot(-1f - 3f * st, -8f - 5f * st, _smoke, 0.22f * k);
                p.Dot(-2f - 4f * st, -11f - 5f * st, _smoke, 0.14f * k);
            }
        }
    }
}
