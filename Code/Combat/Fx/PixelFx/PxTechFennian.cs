using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 焚念·Burn the Thought（px-tech-fennian）：WorldBox 单位逐帧动作重做。
    /// 母题：念片逐层上挑烧碎——空中悬着几片虚念，招式自下而上逐片挑起点燃，
    /// 每片先亮橙边、再整体透红，最后碎成灰屑上飘，末段只剩灰屑与一点残红。
    /// 关键姿态链：垂手站立（预备：四片虚念暗灰悬浮）→ 后坐蓄势（右臂后拉）
    /// → 发力上挑（Snap：身形拔起、右臂自左下划弧挑到右上，月牙斩带两道拖影，
    /// 挑起点燃第一片，小冲击白闪 + 轻震屏）→ 挑举定格（火焰沿念片自下而上烧穿）
    /// → 松臂回落（OutBack 回稳）→ 灰屑缓飘、残红余烬（余韵淡出）。
    /// 动作方向与「内收下压」类特效区分：本式是一条向上的挑斩弧线。
    /// 112×96、原点 (56,76)、1.8s、30fps、贴地单发。
    /// </summary>
    public sealed class PxTechFennian : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta("px-tech-fennian", "焚念·Burn the Thought",
            112, 96, 56, 76, 1.8f, 30, "ground");

        private const float Dur = 1.80f;
        private const float Gone = 1.80f;
        private const float IgniteAt = 0.18f;  // 第一片点燃拍

        private struct Flake
        {
            public float[][] Verts;
            public float X, Y, Size, T0, Ph;
        }

        private readonly uint[] _hot;
        private readonly uint[] _spark;
        private readonly uint _ashDark, _ashPale, _ashBit;
        private readonly uint _white;
        private readonly Flake[] _flakes;
        private readonly float[][][] _debris;
        private readonly int _seed;
        private float _t;

        // WorldBox 单位骨架关键姿态：u, hx, hy, lean, aL1, aL2, aR1, aR2, lL1, lL2, lR1, lR2, scale
        private static readonly float[] PoseKeys =
        {
            0.000f, 0f, -13f, 4f, -28f, -8f, 28f, 8f, -7f, 7f, 7f, -7f, 1.00f, // 垂手站立
            0.100f, 0f, -11f, -10f, -42f, -10f, -30f, 70f, -10f, 12f, 10f, -12f, 0.92f, // 后坐蓄势
            0.200f, 0f, -16f, 12f, -55f, -20f, 118f, -10f, -14f, 16f, 10f, -12f, 1.12f, // 发力上挑
            0.340f, 0f, -15f, 16f, -60f, -16f, 88f, -24f, -14f, 16f, 10f, -12f, 1.08f, // 挑到右上
            0.500f, 0f, -15f, 10f, -52f, -14f, 100f, -18f, -10f, 12f, 8f, -10f, 1.04f, // 举臂定格
            0.700f, 0f, -13f, 4f, -34f, -10f, 34f, 10f, -8f, 10f, 8f, -10f, 1.00f,   // 回落
            1.000f, 0f, -13f, 3f, -30f, -8f, 30f, 8f, -7f, 7f, 7f, -7f, 0.98f,       // 垂手
        };

        private static readonly float[] HeatKeys =
        {
            0.000f, 0.20f, 0.100f, 0.25f, 0.200f, 0.70f, 0.340f, 0.85f,
            0.500f, 0.70f, 0.700f, 0.35f, 1.000f, 0.05f
        };

        private static readonly float[] AlphaKeys =
        {
            0.000f, 0.55f, 0.100f, 0.80f, 0.200f, 1.00f, 0.700f, 0.90f,
            0.900f, 0.50f, 1.000f, 0.00f
        };

        public PxTechFennian(uint[] palette = null, int seed = 7)
        {
            var pal = palette ?? new[]
            {
                PxColor.Hex("#FFE6E0"), PxColor.Hex("#FFB0A0"), PxColor.Hex("#FF6A5A"),
                PxColor.Hex("#E8301E"), PxColor.Hex("#A81A12"), PxColor.Hex("#6A0F0A"),
                PxColor.Hex("#2A0605")
            };
            _hot = PxColor.Fit(pal, 7);
            _spark = new[]
            {
                PxColor.Hex("#FFD8CE"), PxColor.Hex("#FF9A86"),
                PxColor.Hex("#F05030"), PxColor.Hex("#B02414")
            };
            _ashDark = PxColor.Hex("#4A3B33");
            _ashPale = PxColor.Hex("#8A766C");
            _ashBit = PxColor.Hex("#5A463C");
            _white = PxColor.White;
            _seed = seed * 17 + 11;

            // 四片虚念：高低错落、左右不对称；自下而上编号点燃
            float[][] anchors =
            {
                new[] { -3.0f, -13f, 5.4f, 0.18f },
                new[] {  6.0f, -21f, 4.4f, 0.46f },
                new[] { -7.0f, -28f, 5.6f, 0.74f },
                new[] {  2.0f, -35f, 4.2f, 1.02f }
            };
            _flakes = new Flake[anchors.Length];
            for (int i = 0; i < _flakes.Length; i++)
            {
                var a = anchors[i];
                var verts = new float[5][];
                for (int v = 0; v < verts.Length; v++)
                {
                    float ang = PxStick.Tau * v / 5f + PxStick.HS(_seed, i, v) * 0.35f;
                    float rr = a[2] * (0.70f + 0.35f * PxStick.H(_seed, i, v + 5));
                    verts[v] = new[] { (float)Math.Cos(ang) * rr, (float)Math.Sin(ang) * rr };
                }
                _flakes[i] = new Flake
                {
                    Verts = verts, X = a[0], Y = a[1], Size = a[2], T0 = a[3],
                    Ph = PxStick.H(_seed, i, 13) * PxStick.Tau
                };
            }

            // 每片碎裂后的灰屑相对偏移：x 偏移、y 偏移、上飘速度、横向漂移
            _debris = new float[_flakes.Length][][];
            for (int i = 0; i < _flakes.Length; i++)
            {
                _debris[i] = new float[6][];
                for (int j = 0; j < 6; j++)
                {
                    _debris[i][j] = new[]
                    {
                        PxStick.HS(_seed, i * 6 + j, 1) * 4f,
                        PxStick.HS(_seed, i * 6 + j, 2) * 3f,
                        7f + 6f * PxStick.H(_seed, i * 6 + j, 3),
                        PxStick.HS(_seed, i * 6 + j, 4) * 2.5f
                    };
                }
            }
        }

        public void Update(float dt) { _t += dt; }

        private static uint HeatColor(uint[] hot, float heat)
        {
            if (heat < 0.30f) return PxColor.Mix(hot[6], hot[5], heat / 0.30f);
            if (heat < 0.60f) return PxColor.Mix(hot[5], hot[4], (heat - 0.30f) / 0.30f);
            if (heat < 0.86f) return PxColor.Mix(hot[4], hot[2], (heat - 0.60f) / 0.26f);
            return PxColor.Mix(hot[2], hot[0], (heat - 0.86f) / 0.14f);
        }

        // ======================= 背层：暖灰雾 =======================

        public void DrawBack(PxPainter p)
        {
            // 念片悬在空中，背后只留极淡一团暖灰雾
            p.Glow(0f, -22f, 12f, _ashBit, 0.10f * PxMath.Smooth(0f, 0.3f, _t));
        }

        // ======================= 前层：挑斩骨架 + 念片烧碎 + 灰屑 =======================

        public void Draw(PxPainter p)
        {
            float t = _t, u = t / Dur;
            float heat = PxStick.Key(u, PxStick.Ease.InOut, HeatKeys);
            float alpha = PxStick.Key(u, PxStick.Ease.InOut, AlphaKeys);

            PxStick.Shake(t, IgniteAt, 0.22f, 1.5f, _seed + 21, out float shx, out float shy);

            // 姿态残影（smear）：上挑发力段 2~3 个错位骨架淡影
            float sm = PxMath.Seg(u, 0.150f, 0.190f) * (1f - PxMath.Seg(u, 0.340f, 0.460f));
            if (sm > 0.01f)
                PxStick.Smear(p, u, 0.070f, 3, 0.50f, uu => DrawFigureLayer(p, uu, 0.85f * sm, heat * 0.85f + 0.12f, shx, shy));

            if (alpha > 0.01f) DrawFigureLayer(p, u, alpha, heat, shx, shy);

            DrawUppercutArc(p, t, shx, shy);

            DrawFlakes(p, t);
            DrawDebris(p, t);

            // 第一片挑起点燃：小冲击白闪
            PxStick.Impact(p, -3f + shx, -13f + shy, t, IgniteAt, 12f, 0.85f, _white, _hot[2], _hot[1],
                _seed + 31, 8, 0.16f);

            // 错峰上飘火星
            for (int i = 0; i < 3; i++)
            {
                float age = t - (0.45f + i * 0.32f);
                if (age < 0f || age > 0.55f) continue;
                float k = PxMath.Clamp(1f - age / 0.55f);
                float ex = -4f + i * 4f;
                p.Dot(ex, -18f - age * 12f, _spark[2], 0.60f * k);
            }

            // 余韵：灰屑散净，空中留一点残红
            float rest = 1f - PxMath.Smooth(1.50f, Gone - 0.05f, t);
            if (rest > 0.03f)
            {
                p.Dot(0f, -20f, _hot[5], 0.55f * rest);
                p.Glow(0f, -20f, 3.2f, _hot[6], 0.18f * rest);
            }
        }

        /// <summary>画一层骨架（heat 定色：灰 → 暗红 → 橙 → 白热）。</summary>
        private void DrawFigureLayer(PxPainter p, float u, float alpha, float heat, float shx, float shy)
        {
            PxStick.Figure pose = PxStick.SamplePose(u, PoseKeys);
            pose.Hx += shx;
            pose.Hy += shy;
            uint body = HeatColor(_hot, heat);
            uint core = heat > 0.45f ? (heat > 0.82f ? _hot[0] : _hot[1]) : 0u;
            PxStick.DrawFigure(p, pose, body, core, alpha, 2);
            if (heat > 0.50f)
                p.Glow(pose.Hx, pose.Hy - 6f * pose.Scale, 12f * pose.Scale, _hot[2], 0.20f * alpha);
        }

        /// <summary>上挑月牙斩：自左腰下扫到右上，随挑斩进度展开，带两道拖影 + 斜向速度线。</summary>
        private void DrawUppercutArc(PxPainter p, float t, float shx, float shy)
        {
            float age = t - IgniteAt;
            if (age < -0.06f) return;
            float fade = 1f - PxMath.Seg(age, 0.18f, 0.55f);
            if (fade <= 0.01f) return;
            float sweep = PxStick.EaseT(PxStick.Ease.Out, PxMath.Seg(age + 0.06f, 0f, 0.18f));
            const float a0 = 2.30f, a1 = 5.70f; // 左腰下 → 右上
            float head = PxMath.Lerp(a0, a1, sweep);
            PxStick.Crescent(p, 2f + shx, -16f + shy, 21f, a0, head, 8f * (0.30f + 0.70f * sweep), 1f,
                _hot[0], _hot[2], _hot[4], fade, 2, 0.12f, 0.52f);

            // 斜向速度线：左下 → 右上，强化上挑方向
            PxStick.SpeedLines(p, 2f + shx, -14f + shy, 0.7f, -0.7f, 26f, 12f, 5,
                _seed + 41, _hot[3], 0.55f * fade * sweep);
        }

        /// <summary>四片虚念：未点燃暗灰悬浮 → 橙边点燃 → 透红烧穿 → 交给灰屑。</summary>
        private void DrawFlakes(PxPainter p, float t)
        {
            for (int i = 0; i < _flakes.Length; i++)
            {
                var f = _flakes[i];
                float bob = 0.6f * (float)Math.Sin(t * 2.1f + f.Ph);
                float fx = f.X;
                float fy = f.Y + bob;

                float age = t - f.T0;
                if (age < 0f)
                {
                    // 虚念：暗灰半透明，边缘一点灰白，形状不规则
                    p.Poly(f.Verts, _ashDark, 0.72f);
                    p.Dot(fx, fy, _ashBit, 0.70f);
                    for (int v = 0; v < f.Verts.Length; v++)
                        p.Dot(fx + f.Verts[v][0], fy + f.Verts[v][1], _ashPale, 0.80f);
                    continue;
                }

                // 点燃：橙边先亮，内部随后透红
                float ignite = PxMath.Smooth(0f, 0.18f, age);
                float consume = PxMath.Smooth(0.26f, 0.42f, age);
                if (consume >= 0.98f) continue; // 已烧尽，交给灰屑

                float bodyK = 0.85f * (1f - consume);
                p.Poly(f.Verts, _hot[4], 0.45f * bodyK + 0.15f * ignite);
                p.Poly(f.Verts, _hot[3], 0.20f * ignite * (1f - consume));
                for (int v = 0; v < f.Verts.Length; v++)
                    p.Dot(fx + f.Verts[v][0], fy + f.Verts[v][1],
                        _hot[2], 0.75f * ignite * (1f - consume));
                p.Dot(fx, fy, _hot[1], 0.55f * ignite * (1f - consume));
            }
        }

        /// <summary>灰屑：每片烧尽后碎成小灰点，缓飘上移，暖灰渐暗。</summary>
        private void DrawDebris(PxPainter p, float t)
        {
            for (int i = 0; i < _flakes.Length; i++)
            {
                var f = _flakes[i];
                float burnAge = t - (f.T0 + 0.30f);
                if (burnAge < 0f) continue;
                float k = PxMath.Clamp(1f - burnAge / 0.70f);
                if (k <= 0.02f) continue;
                for (int j = 0; j < _debris[i].Length; j++)
                {
                    var d = _debris[i][j];
                    float lx = f.X + d[0] + d[3] * burnAge + 0.6f * (float)Math.Sin(t * 5f + j);
                    float ly = f.Y + d[1] - d[2] * burnAge;
                    p.Dot(lx, ly, j % 2 == 0 ? _ashBit : _hot[5], 0.70f * k);
                }
            }
        }
    }
}
