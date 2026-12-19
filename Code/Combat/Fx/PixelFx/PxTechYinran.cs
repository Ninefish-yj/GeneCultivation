using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 引燃·Kindle Field（px-tech-yinran）：WorldBox 单位逐帧动作重做。
    /// 动作母题：火线贴地奔涌分叉——WorldBox 单位蹲伏拉弓蓄势 → 贴地低姿俯冲冲出（2~3 帧大姿态变化，
    /// 2~3 层错位残影）→ 前锋火线爆一下（白闪冲击帧 + 震屏 + 贴地环扫 + 火星）→ 起身回弹回稳 →
    /// 火线塌成连片炭痕与余烬，收尾淡出。
    /// 现象保留：细火线自落点向前奔涌，前锋撕裂成数条分叉火舌；线过之处留下连片炭红火面，面上舔 1–2px 小火苗；
    /// 末段余烬被风带偏、逐颗渐暗。160×116、原点 (12,72)、1.6s、30fps、贴地单发。
    /// </summary>
    public sealed class PxTechYinran : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta("px-tech-yinran", "引燃·Kindle Field",
            160, 116, 12, 72, 1.6f, 30, "ground");

        private const float Ignite = 0.06f;
        private const float RunEnd = 1.10f;
        private const float Gone = 1.60f;
        private const float R = 118f;
        private const float BurstAt = 0.50f;

        private struct Spot
        {
            public float X, W, Seed, H;
        }

        private struct Ember
        {
            public float X0, Y0, Vx, Vy, B0, Life;
        }

        private readonly uint[] _hot;
        private readonly uint _soot, _char, _ember;
        private readonly uint[] _spark;
        private readonly List<Spot> _spots = new List<Spot>();
        private readonly List<Ember> _embers = new List<Ember>();
        private readonly int _seed;
        private float _t;

        // WorldBox 单位骨架关键姿态：u, hx, hy, lean, aL1, aL2, aR1, aR2, lL1, lL2, lR1, lR2, scale
        private static readonly float[] PoseKeys =
        {
            0.000f,  9f, -10f, -14f, -55f, -30f, 55f, 30f, -30f, 35f, 38f, -30f, 0.92f, // 蹲伏拉弓
            0.180f,  9f, -11f, -18f, -70f, -20f, 70f, 20f, -32f, 38f, 40f, -32f, 0.88f, // 蓄势压低（squash）
            0.300f, 16f,  -9f,  28f, -80f,  10f, 80f, -10f, -55f, 40f, 55f, -35f, 1.10f, // 俯冲发力（stretch）
            0.420f, 28f,  -8f,  34f, -95f,   5f, 95f,  -5f, -62f, 30f, 60f, -28f, 1.08f, // 大步俯冲
            0.550f, 32f, -11f,  10f, -70f, -25f, 70f,  25f, -35f, 30f, 38f, -28f, 0.95f, // 定帧半蹲
            0.800f, 30f, -15f,   4f, -40f, -15f, 40f,  15f, -18f, 10f, 18f, -10f, 1.00f, // 回弹起身
            1.000f, 28f, -15f,   2f, -25f,  -8f, 25f,   8f, -14f,  8f, 14f,  -8f, 1.00f, // 垂臂淡出
        };

        // 体温（0 灰 → 1 白热）：蓄势渐热 → 俯冲爆发到顶 → 冷却回灰
        private static readonly float[] HeatKeys =
        {
            0.000f, 0.08f, 0.180f, 0.12f, 0.300f, 0.55f, 0.420f, 0.85f, 0.550f, 0.95f,
            0.720f, 0.72f, 0.850f, 0.40f, 1.000f, 0.06f
        };

        private static readonly float[] AlphaKeys =
        {
            0.000f, 0.30f, 0.150f, 0.55f, 0.300f, 0.95f, 0.550f, 1.00f,
            0.800f, 0.85f, 0.920f, 0.40f, 1.000f, 0.00f
        };

        public PxTechYinran(uint[] palette = null, int seed = 7)
        {
            var pal = palette ?? new[]
            {
                PxColor.Hex("#FFFFFF"), PxColor.Hex("#FFE8C0"), PxColor.Hex("#FFB05A"),
                PxColor.Hex("#FF7A2A"), PxColor.Hex("#C83E12"), PxColor.Hex("#8F2B10"),
                PxColor.Hex("#3A1008")
            };
            _hot = PxColor.Fit(pal, 7);
            _soot = PxColor.Hex("#3E2118");
            _char = PxColor.Hex("#1E0D06");
            _ember = PxColor.Hex("#B03A10");
            _spark = new[]
            {
                PxColor.Hex("#FFF3A6"), PxColor.Hex("#FFE26B"),
                PxColor.Hex("#FF8A2A"), PxColor.Hex("#F2561D")
            };
            _seed = seed * 17 + 3;

            var r = new PxMath.Rng(seed * 17 + 3);
            // 床面小火苗的落位：沿路径铺开，靠近前锋的更旺
            for (int i = 0; i < 24; i++)
            {
                float q = (i + 0.5f) / 24f;
                _spots.Add(new Spot
                {
                    X = 3f + q * (R - 6f) + r.Range(-2.2f, 2.2f),
                    W = 1.9f + 1.3f * r.Next(),
                    Seed = r.Int(0, 90000),
                    H = 0.5f + 0.5f * q
                });
            }

            // 末端余烬：在前锋推进过程中陆续被甩出，之后被右侧来风带偏
            for (int i = 0; i < 16; i++)
            {
                float b0 = Ignite + 0.18f + 0.92f * (i / 15f);
                _embers.Add(new Ember
                {
                    X0 = FrontAt(b0) - r.Range(0f, 6f),
                    Y0 = -r.Range(0.5f, 3f),
                    Vx = r.Range(-4f, 10f),
                    Vy = -r.Range(14f, 34f),
                    B0 = b0,
                    Life = r.Range(0.42f, 0.82f)
                });
            }
        }

        private static float FrontAt(float t)
        {
            if (t <= Ignite) return -6f;
            float u = PxMath.Clamp((t - Ignite) / (RunEnd - Ignite));
            return -6f + (R + 6f) * PxMath.OutQuad(u);
        }

        private static float IgniteAt(float x)
        {
            float v = PxMath.Clamp((x + 6f) / (R + 6f));
            float u = 1f - (float)Math.Sqrt(Math.Max(0f, 1f - v));
            return Ignite + u * (RunEnd - Ignite);
        }

        public void Update(float dt)
        {
            _t += dt;
        }

        private static uint HeatColor(uint[] hot, float heat)
        {
            if (heat < 0.30f) return PxColor.Mix(hot[6], hot[5], heat / 0.30f);
            if (heat < 0.60f) return PxColor.Mix(hot[5], hot[4], (heat - 0.30f) / 0.30f);
            if (heat < 0.86f) return PxColor.Mix(hot[4], hot[2], (heat - 0.60f) / 0.26f);
            return PxColor.Mix(hot[2], hot[0], (heat - 0.86f) / 0.14f);
        }

        // ======================= 背层：炭痕、裂缝、贴地影 =======================

        public void DrawBack(PxPainter p)
        {
            float front = FrontAt(_t);
            if (front < -4f) return;

            float settle = 1f - PxMath.Smooth(RunEnd, Gone, _t) * 0.55f;

            // 沿路铺炭：每 4px 一摊，宽随远离起点变宽，读成"烧开的一片"
            for (float x = 1f; x <= front; x += 4f)
            {
                float q = PxMath.Clamp(x / R);
                float w = 4.5f + 9.5f * q;
                float age = _t - IgniteAt(x);
                if (age < 0f) continue;
                float heat = PxMath.Clamp(1f - age / 1.15f) * settle;
                float ry = 1.5f + 1.2f * q;
                PxCharBrush.Patch(p, x, 0f, w, ry, (int)(x * 13f), _soot, _char, _ember, heat);
            }

            // 几道放射裂纹，只在前半段还热着的时候
            if (_t < RunEnd + 0.2f)
            {
                float k = PxMath.Clamp(1f - (_t - Ignite) / 1.2f);
                PxCharBrush.Cracks(p, 14f, 0f, 12f, 3.2f, 91, _ember, 4, k * 0.9f);
                PxCharBrush.Cracks(p, 46f, 0f, 15f, 3.8f, 137, _ember, 4, k * 0.8f);
            }
        }

        // ======================= 前层：骨架残影、火线、分叉前锋、余烬 =======================

        public void Draw(PxPainter p)
        {
            float t = _t, u = t / Meta.Duration;
            float front = FrontAt(t);
            float live = 1f - PxMath.Smooth(RunEnd, Gone, t);
            float heat = PxStick.Key(u, PxStick.Ease.InOut, HeatKeys);
            float alpha = PxStick.Key(u, PxStick.Ease.InOut, AlphaKeys);

            PxStick.Shake(t, BurstAt, 0.28f, 2.2f, _seed + 21, out float shx, out float shy);

            // 起手：落点一点亮，随即被火线接管
            if (t < Ignite + 0.18f)
            {
                float k = PxMath.Clamp(1f - t / (Ignite + 0.18f));
                p.Glow(0f, -1f, 7f + 8f * (1f - k), _hot[2], 0.5f * k);
                p.Dot(0f, -1f, _hot[0], 0.9f * k);
            }

            // 连片矮火层：沿床面每 7px 一簇宽矮火，把烧痕连成"一片火面"
            for (float bx = 2f; bx <= front - 2f; bx += 7f)
            {
                float age = t - IgniteAt(bx);
                if (age < 0f) continue;
                float lift = PxMath.Clamp(age * 5f) * live;
                float bh = (2.2f + 1.8f * PxMath.Noise(t * 4.7f + bx * 0.13f, 611)) * lift;
                if (bh < 1.4f) continue;
                PxFlameBrush.Tongue(p, bx, 0f, bh, 3.6f + 1.4f * PxMath.Noise(bx * 0.31f, 77), 0.30f, 900 + (int)bx, t, _hot, 0f);
            }

            float nz = PxMath.Noise(t * 6.2f, 33);
            foreach (var s in _spots)
            {
                if (s.X > front - 1f) continue;
                float age = t - IgniteAt(s.X);
                if (age < 0f) continue;
                float flare = 0.55f + 0.45f * PxMath.Noise(t * 5.4f + s.Seed * 0.01f, (int)s.Seed);
                float h = (2.6f + 4.2f * s.H) * flare * PxMath.Clamp(age * 6f) * live;
                if (h < 1.4f) continue;
                PxFlameBrush.Tongue(p, s.X, 0f, h, s.W, 0.45f + 0.2f * nz, (int)s.Seed, t, _hot, 1f);
            }

            // 前锋：一条细亮火线 + 撕裂出去的 3–5 条分叉火舌
            if (t > Ignite - 0.02f && t < RunEnd + 0.26f)
            {
                float fire = PxMath.Clamp(1f - PxMath.Smooth(RunEnd, RunEnd + 0.26f, t));
                float hh = 7.5f + 4.5f * (0.5f + 0.5f * PxMath.Noise(t * 9.1f, 71));

                p.Dot(front, -1f, _hot[0], 0.95f * fire);
                p.Dot(front - 1f, -1f, _hot[1], 0.8f * fire);
                p.Dot(front + 1f, -1.6f, _hot[2], 0.6f * fire);

                int forks = 3 + (int)(2f * PxMath.Noise(t * 3.3f, 17));
                for (int i = 0; i < forks; i++)
                {
                    float off = (i - (forks - 1) * 0.5f) * 3.1f;
                    float h = hh * (0.72f + 0.5f * PxMath.Noise(t * 7.7f + i * 2.1f, 51 + i));
                    PxFlameBrush.Tongue(p, front + off * 0.5f, -0.5f, h, 2.3f, 1.05f, 211 + i * 13, t, _hot, 1f);
                }
                p.Glow(front, -3f, 13f + 4f * fire, _hot[3], 0.30f * fire);
            }

            // 发力段姿态残影（smear）：俯冲前后 2~3 个错位骨架淡影
            float sm = PxMath.Seg(u, 0.185f, 0.240f) * (1f - PxMath.Seg(u, 0.440f, 0.560f));
            if (sm > 0.01f)
                PxStick.Smear(p, u, 0.075f, 3, 0.50f, uu => DrawFigureLayer(p, uu, 0.9f * sm, heat * 0.85f + 0.12f, shx, shy));

            // 主体骨架
            if (alpha > 0.01f) DrawFigureLayer(p, u, alpha, heat, shx, shy);

            // 前锋撞击定格白闪（爆点跟随当前火线前锋，0.22s）
            PxStick.Impact(p, front * 0.55f + shx, -10f + shy, t, BurstAt, 26f, 0.72f,
                PxColor.White, _hot[2], _hot[1], _seed + 31, 9, 0.22f);

            // 前锋火星沿地皮散出
            PxStick.Sparks(p, front, -2f, t, BurstAt, 0.70f, 24, -0.30f, 1.30f, 40f, 150f, 260f,
                _seed + 41, _spark, 1f, 1.4f, -1f);

            // 末端余烬：右侧来风把烬屑横向带偏，逐颗变暗
            foreach (var e in _embers)
            {
                float age = t - e.B0;
                if (age < 0f || age > e.Life) continue;
                float k = 1f - age / e.Life;
                float x, y;
                PxEmberBrush.Fly(e.X0, e.Y0, e.Vx, e.Vy, age, 9f, -8f, out x, out y);
                PxEmberBrush.Ember(p, x, y, k, 1f + 0.6f * k, _spark, 3.5f);
            }
        }

        /// <summary>画一层骨架（heat 定色：灰 → 暗红 → 橙 → 白热）。</summary>
        private void DrawFigureLayer(PxPainter p, float uu, float alpha, float h, float shx, float shy)
        {
            PxStick.Figure pose = PxStick.SamplePose(uu, PoseKeys);
            pose.Hx += shx;
            pose.Hy += shy;
            uint body = HeatColor(_hot, h);
            uint core = h > 0.45f ? (h > 0.82f ? _hot[0] : _hot[1]) : 0u;
            PxStick.DrawFigure(p, pose, body, core, alpha, 2);
            if (h > 0.50f)
                p.Glow(pose.Hx, pose.Hy - 6f * pose.Scale, 12f * pose.Scale, _hot[2], 0.20f * alpha);
        }
    }
}
