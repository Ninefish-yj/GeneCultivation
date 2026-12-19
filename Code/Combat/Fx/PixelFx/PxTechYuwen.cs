using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 余温护体·Lingering Warmth（px-tech-yuwen）：WorldBox 单位逐帧动作重做。
    /// 动作母题：壳层两拍外弹——WorldBox 单位含胸收势护住（预备）→ 壳层第一拍小幅外弹（挺胸张臂）→
    /// 壳层收回半拍 → 第二拍 Snap 大弹开（展臂 stretch，白闪冲击帧 + 震屏 + 壳屑剥落，受击右肩短促发亮）
    /// → 壳层呼吸渐弱、身形回稳 → 壳层剥落淡出。
    /// 现象保留：本体近黑暗红剪影，体表外浮一层暖壳带（外侧亮边、中间半透、与本体留暗缝）；
    /// 壳外缘带缺口剥蚀，边缘按两拍呼吸整体外扩再收回；受击处短促发亮、局部凹陷、掉 3–4 粒壳屑。
    /// 88×84、原点 (44,68)、2.4s、30fps、贴地。
    /// </summary>
    public sealed class PxTechYuwen : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta("px-tech-yuwen", "余温护体·Lingering Warmth",
            88, 84, 44, 68, 2.4f, 30, "ground");

        private const float RiseEnd = 0.30f;
        private const float HitAt = 1.00f;
        private const float Gone = 2.40f;
        private const float Hx = 6f, Hy = -26f;   // 受击点：右肩
        private const int Seed = 419;

        private struct Chip
        {
            public float X, Y, Vx, Vy, B0, Life, Size, Rot;
        }

        private readonly uint[] _s;
        private readonly uint[] _emb;
        private readonly uint[] _body;
        private readonly float[][] _veins;
        private readonly List<Chip> _chips = new List<Chip>();
        private readonly PxMath.Rng _r;
        private readonly int _seed;
        private float _t;

        // WorldBox 单位骨架关键姿态：u, hx, hy, lean, aL1, aL2, aR1, aR2, lL1, lL2, lR1, lR2, scale
        private static readonly float[] PoseKeys =
        {
            0.000f, 0f, -15f,  0f, -35f, -60f, 35f,  60f, -14f,  8f, 14f,  -8f, 0.96f, // 抱臂护持
            0.250f, 0f, -14f, -3f, -40f, -50f, 40f,  50f, -16f,  9f, 16f,  -9f, 0.93f, // 含胸收势
            0.420f, 0f, -16f,  3f, -60f, -20f, 60f,  20f, -16f,  9f, 16f,  -9f, 1.02f, // 第一拍：挺胸小张臂
            0.600f, 0f, -15f,  0f, -45f, -35f, 45f,  35f, -15f,  8f, 15f,  -8f, 0.97f, // 回收半拍
            0.820f, 0f, -17f,  4f, -75f, -12f, 75f,  12f, -18f, 10f, 18f, -10f, 1.10f, // 第二拍：展臂大弹开（stretch）
            0.980f, 0f, -16f,  2f, -60f, -18f, 60f,  18f, -17f, 10f, 17f, -10f, 1.04f, // hold 呼吸
            1.000f, 0f, -15f,  0f, -25f,  -8f, 25f,   8f, -14f,  8f, 14f,  -8f, 1.00f, // 垂手淡出
        };

        // 体温（0 暗 → 1 亮）：护体不爆，两拍渐热，受击瞬间冲一下，随后冷却
        private static readonly float[] HeatKeys =
        {
            0.000f, 0.10f, 0.250f, 0.15f, 0.420f, 0.30f, 0.600f, 0.20f,
            0.820f, 0.55f, 0.980f, 0.40f, 1.000f, 0.03f
        };

        private static readonly float[] AlphaKeys =
        {
            0.000f, 0.25f, 0.200f, 0.60f, 0.450f, 0.95f, 0.980f, 0.88f, 1.000f, 0.00f
        };

        public PxTechYuwen(uint[] palette = null, int seed = 8)
        {
            _s = PxColor.Fit(palette ?? new[]
            {
                PxColor.Hex("#17100C"), PxColor.Hex("#4A382C"), PxColor.Hex("#7A5E48"),
                PxColor.Hex("#A87E5C"), PxColor.Hex("#D2A87C"), PxColor.Hex("#EECFA4")
            }, 6);
            _emb = new[] { PxColor.Hex("#FF8A2A"), PxColor.Hex("#FFC06A"), PxColor.White };
            _body = new[] { PxColor.Hex("#1E0D09"), PxColor.Hex("#33170E") };
            _r = new PxMath.Rng(seed);
            _seed = seed * 13 + 5;

            // 壳面火纹：5 条短裂线，固定在壳带上，按各自相位明灭；不铺经纬网格
            _veins = new float[5][];
            for (int i = 0; i < 5; i++)
            {
                float a = _r.Range(-0.9f, 0.9f);
                _veins[i] = new[]
                {
                    _r.Range(-6f, 6f), _r.Range(-30f, -8f), a,
                    _r.Range(3f, 5f), _r.Range(0f, PxMath.TAU)
                };
            }

            // 受击剥落的碎屑：3–4 粒，在 HitAt 从受击点掉下
            for (int i = 0; i < 4; i++)
                _chips.Add(new Chip
                {
                    X = Hx, Y = Hy,
                    Vx = _r.Range(-10f, 16f), Vy = _r.Range(-16f, 4f),
                    B0 = HitAt, Life = _r.Range(0.5f, 0.8f), Size = _r.Range(0.7f, 1.1f),
                    Rot = _r.Range(0f, PxStick.Tau)
                });
        }

        public void Update(float dt)
        {
            _t += dt;
            for (int i = 0; i < _chips.Count; i++)
            {
                var c = _chips[i];
                if (c.B0 > _t) continue;
                c.Vy += 160f * dt;
                c.Vx -= c.Vx * 1.6f * dt;
                c.X += c.Vx * dt;
                c.Y += c.Vy * dt;
                _chips[i] = c;
            }
        }

        /// <summary>两拍壳层外扩量（像素）：第一拍小胀、第二拍 Snap 大弹。</summary>
        private float ShellExtra()
        {
            float beat1 = PxStick.Pulse(_t, 0.30f, 0.12f, 0.10f, 0.16f);
            float beat2 = PxStick.Pulse(_t, 0.78f, 0.10f, 0.18f, 0.30f);
            float breath = 0.4f + 0.6f * (float)Math.Sin(_t * 2.2f);
            return 1.2f * beat1 + 3.0f * beat2 + 0.5f * breath * (1f - PxMath.Seg(1.30f, Gone, _t));
        }

        /// <summary>受击凹陷：受击点一带壳边往里收，收得越深越亮。</summary>
        private float Dent()
        {
            if (_t <= HitAt) return 0f;
            float u = (_t - HitAt) / 0.18f;
            return Math.Min(1f, u) * (1f - PxMath.Smooth(0.5f, 1f, u));
        }

        public void DrawBack(PxPainter p)
        {
            float u = _t / Meta.Duration;
            float alpha = PxStick.Key(u, PxStick.Ease.InOut, AlphaKeys);
            float heat = PxStick.Key(u, PxStick.Ease.InOut, HeatKeys);
            if (alpha <= 0.01f) return;
            // 第二拍展臂残影：2 个错位骨架淡影
            float sm = PxMath.Seg(u, 0.70f, 0.78f) * (1f - PxMath.Seg(u, 0.90f, 1.00f));
            if (sm > 0.01f)
                PxStick.Smear(p, u, 0.07f, 2, 0.52f, uu => DrawGhost(p, uu, 0.85f * sm, heat));
            DrawGhost(p, u, alpha, heat);
        }

        private void DrawGhost(PxPainter p, float uu, float alpha, float heat)
        {
            PxStick.Figure pose = PxStick.SamplePose(uu, PoseKeys);
            uint body = PxColor.Mix(_body[1], _s[4], heat * 0.65f);
            PxStick.DrawFigure(p, pose, body, 0u, alpha, 2);
        }

        public void Draw(PxPainter p)
        {
            float rise = PxMath.Smooth(0f, RiseEnd, _t);
            float fade = 1f - PxMath.Smooth(Gone - 0.3f, Gone, _t);
            if (rise > 0f && fade > 0f)
            {
            float extra = ShellExtra();
            float dent = Dent();
            PxStick.Shake(_t, HitAt, 0.20f, 1.4f, _seed + 21, out float shx, out float shy);

            const float Cx = 0f, Cy = -16f;
            float rx = 13f + extra;
            float ry = 21f + extra * 0.85f;

            // 壳带：内侧半透暖带 → 外侧亮边缘线，与本体之间留一条暗缝
            PxStick.Ring(p, Cx + shx, Cy + shy, Math.Max(6f, rx - 1.6f), Math.Max(9f, ry - 1.4f), 1.6f,
                _s[3], 0.34f * rise * fade, 0.16f, _t * 0.5f, 0);
            PxStick.Ring(p, Cx + shx, Cy + shy, rx, ry, 2.2f, _s[5], 0.92f * rise * fade, 0.10f, _t * 0.8f, 0);
            PxStick.Ring(p, Cx + shx, Cy + shy, rx - 0.8f, ry - 0.7f, 1f, _s[4], 0.55f * rise * fade, 0f, 0f, 0);

            // 受击凹陷：右肩一带壳边向内收一道暗缝，透出暖光
            if (dent > 0.02f)
            {
                float g = (float)Math.Exp(-((Hy - Cy) * (Hy - Cy)) / 40f);
                p.Dot(Hx + shx, Hy + shy, _s[0], 0.85f * dent * g);
                PxStick.Ring(p, Cx + shx, Cy + shy, rx * 0.92f, ry * 0.92f, 1.2f, _emb[0], 0.30f * dent * g, 0f, 0f, 0);
            }

            // 壳面火纹：短裂线透暗红，重相位亮一点
            foreach (var v in _veins)
            {
                float blink = 0.5f + 0.5f * (float)Math.Sin(_t * 4.5f + v[4]);
                float k = blink * rise * fade;
                if (k <= 0.05f) continue;
                float ex = v[0] + (float)Math.Cos(v[2]) * v[3];
                float ey = v[1] + (float)Math.Sin(v[2]) * v[3];
                p.Line(v[0], v[1], ex, ey, _emb[0], 0.7f * k);
                if (blink > 0.75f) p.Glow(ex, ey, 2.5f, _emb[0], 0.22f * k);
            }

            // 受击处：短促发亮，凹陷一带透暖
            if (_t > HitAt - 0.03f && _t < HitAt + 0.30f)
            {
                float k = 1f - PxMath.Smooth(HitAt, HitAt + 0.30f, _t);
                p.Glow(Hx + shx, Hy + shy, 8f * k + 3f, _emb[1], 0.45f * k);
                p.Px(Hx + shx, Hy + shy, _emb[2]);
            }

            // 第二拍受击定格：小冲击帧（白闪锯齿 + 放射）
            PxStick.Impact(p, Hx + shx, Hy + shy, _t, HitAt, 15f, 0.85f,
                PxColor.White, _emb[0], _emb[1], _seed + 31, 7, 0.18f);

            // 壳屑剥落：受击点掉出 3–4 粒棱角壳片
            foreach (var c in _chips)
            {
                float age = _t - c.B0;
                if (age < 0f || age > c.Life) continue;
                float k = 1f - age / c.Life;
                PxStick.Shard(p, c.X, c.Y, c.Vx, c.Vy, 160f, age, c.Size,
                    c.Rot, 10f, _s[2], _s[0], 0.9f * k, -1f);
                if (k > 0.5f) PxEmberBrush.Ember(p, c.X, c.Y, k, 0.8f, _emb, 0f);
            }
            }

            // 收尾残温：最后一段留一粒暖核（不透明，保证末帧非空）
            if (_t > Gone - 0.16f)
            {
                float k = PxMath.Clamp(1f - (_t - (Gone - 0.16f)) / 0.16f);
                p.Glow(0f, -16f, 4f, _emb[0], 0.35f * k);
                p.Px(0f, -16f, _emb[1]);
                if (k > 0.4f) p.Px(1f, -15f, _emb[0]);
            }
        }
    }
}
