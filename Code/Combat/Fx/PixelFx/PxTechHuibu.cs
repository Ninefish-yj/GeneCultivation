using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 灰步·Ash Step（px-tech-huibu）：人塌成一蓬灰往一侧退开，原地留一摊冒烟的灰，
    /// 落点再聚出形。与退火拉开：原地塌灰 → 灰痕拖向落点 → 落点重新聚回人形（有回聚段），
    /// 灰痕在地面看得出来。136×96、原点 (68,80)、1.6s 单发、30fps、贴地。
    /// </summary>
    public sealed class PxTechHuibu : IPxEffect
    {
        public const int FrameW = 136;
        public const int FrameH = 96;
        public const int FrameOx = 68;
        public const int FrameOy = 80;
        public const float Duration = 1.6f;
        public const int Fps = 30;

        public static readonly PxEffectMeta Meta = new PxEffectMeta("px-tech-huibu", "灰步·Ash Step",
            FrameW, FrameH, FrameOx, FrameOy, Duration, Fps, "ground");

        private const float CollapseEnd = 0.25f;
        private const float TravelEnd = 0.65f;
        private const float ReformEnd = 1.10f;
        private const float CY = -17f;
        private const float LX = 34f;   // 落点水平距离

        // 躯干轮廓半宽表：脚底 0 → 头顶 -38
        private static readonly float[][] Body =
        {
            new[] { 0f, 6.4f }, new[] { -2f, 6.8f }, new[] { -6f, 6.2f }, new[] { -10f, 5.6f },
            new[] { -14f, 5.6f }, new[] { -19f, 6.6f }, new[] { -24f, 9.0f }, new[] { -28f, 10.6f },
            new[] { -30f, 4.6f }, new[] { -32f, 4.4f }, new[] { -33.5f, 6.2f }, new[] { -38f, 3.4f }
        };

        private static float BodyHalf(float y)
        {
            if (y >= 0f) return Body[0][1];
            if (y <= -38f) return Body[Body.Length - 1][1];
            for (int i = 1; i < Body.Length; i++)
                if (y >= Body[i][0])
                    return PxMath.Lerp(Body[i][1], Body[i - 1][1],
                        (y - Body[i][0]) / (Body[i - 1][0] - Body[i][0]));
            return Body[Body.Length - 1][1];
        }

        private struct Mote
        {
            public float X, Y, Vx, Vy, B0, Life, Size, Seed;
        }

        private struct Fleck
        {
            public float X, Y, Shade;
            public bool Warm;
        }

        private readonly uint[] _ash;
        private readonly uint[] _cols;
        private readonly Fleck[] _flecks;
        private readonly PxMath.Rng _r;
        private readonly List<Mote> _motes = new List<Mote>();
        private float _t;

        public PxTechHuibu() : this(null, 11) { }

        public PxTechHuibu(uint[] palette = null, int seed = 11)
        {
            _ash = PxColor.Fit(palette ?? new[]
            {
                PxColor.Hex("#1A120E"), PxColor.Hex("#3E2E24"), PxColor.Hex("#6B5244"),
                PxColor.Hex("#96725A"), PxColor.Hex("#C29872")
            }, 5);
            _cols = new[]
            {
                PxColor.Hex("#FF8A3A"), PxColor.Hex("#C83E12"),
                PxColor.Hex("#6B5244"), PxColor.Hex("#3E2E24")
            };
            _r = new PxMath.Rng(seed);

            // 轮廓边缘零散剥落的碎灰点：固定散布在体表外缘，不铺规则横纹
            _flecks = new Fleck[16];
            for (int i = 0; i < _flecks.Length; i++)
            {
                _flecks[i] = new Fleck
                {
                    X = _r.Range(-9f, 9f),
                    Y = _r.Range(-36f, -1f),
                    Shade = _r.Range(0f, 1f),
                    Warm = _r.Chance(0.25f)
                };
            }

            // 拖向落点的灰：从原地脱开，沿低弧退到 LX，路上留下灰痕
            for (int i = 0; i < 30; i++)
            {
                float a = _r.Range(0f, PxMath.TAU);
                _motes.Add(new Mote
                {
                    X = (float)Math.Cos(a) * 4f,
                    Y = CY + (float)Math.Sin(a) * 6f,
                    Vx = _r.Range(18f, 38f),
                    Vy = _r.Range(-12f, 6f),
                    B0 = 0.05f + (i / 29f) * 0.5f,
                    Life = _r.Range(0.6f, 1.0f),
                    Size = _r.Range(0.8f, 1.5f),
                    Seed = _r.Int(0, 100000)
                });
            }
        }

        public void Update(float dt)
        {
            _t += dt;
            for (int i = 0; i < _motes.Count; i++)
            {
                var m = _motes[i];
                if (m.B0 > _t) continue;
                m.Vx -= m.Vx * 1.8f * dt;
                m.Vy += 12f * dt;
                m.Vy -= m.Vy * 1.8f * dt;
                m.X += m.Vx * dt;
                m.Y += m.Vy * dt;
                _motes[i] = m;
            }
        }

        /// <summary>暗暖剪影：平涂暗暖色 + 外缘零散碎灰点，不做规则横纹/逐像素噪色块。</summary>
        private void DrawSilhouette(PxPainter p, float cx, float scale, float alpha, float warm)
        {
            for (int ny = -38; ny <= 0; ny++)
            {
                float y = ny * scale;
                float hw = BodyHalf(ny) * scale;
                if (hw < 0.8f) continue;
                uint col = PxColor.Mix(_ash[2], _ash[3], warm);
                for (int px = (int)-hw; px <= (int)hw; px++)
                {
                    if (Math.Abs(px) > hw) continue;
                    if (ny > -13 && Math.Abs(px) < 1.5f) continue;
                    p.Blend(px + cx, y, col, alpha * 0.85f);
                }
            }
            // 外缘剥落的碎灰点（含少量暗红暖点）
            foreach (var f in _flecks)
            {
                float fy = f.Y * scale;
                float fx = f.X * scale;
                float hw = BodyHalf(f.Y) * scale;
                if (Math.Abs(fx) > hw) continue;
                uint fc = f.Warm ? _cols[1] : (f.Shade > 0.6f ? _ash[4] : _ash[3]);
                p.Dot(cx + fx, fy, fc, alpha * 0.8f);
            }
        }

        /// <summary>原地塌缩的人形：压扁内收成灰蓬，0.25s 后原地不再有人形。</summary>
        private void DrawCollapse(PxPainter p)
        {
            float u = PxMath.Clamp(_t / CollapseEnd);
            if (u >= 1f) return;
            float vScale = 1f - 0.35f * u;
            float wScale = 1f - 0.30f * u;
            float alpha = 1f - 0.40f * u;
            DrawSilhouette(p, 0f, vScale * wScale, alpha, u * 0.6f);
        }

        /// <summary>落点回聚的人形：灰烬从地面重新立起，轮廓由灰转淡暖，0.65–1.1s 聚成。</summary>
        private void DrawReform(PxPainter p)
        {
            if (_t <= TravelEnd) return;
            float u = PxMath.Clamp((_t - TravelEnd) / (ReformEnd - TravelEnd));
            float scale = PxMath.OutCubic(u);
            float alpha = 0.85f * scale;
            DrawSilhouette(p, LX, scale, alpha, 0.35f);
            // 聚起时落点一点淡暖光
            if (u > 0.2f) p.Glow(LX, CY, 10f * scale, _cols[1], 0.18f * scale);
        }

        private void DrawMotes(PxPainter p)
        {
            foreach (var m in _motes)
            {
                float age = _t - m.B0;
                if (age < 0f || age > m.Life) continue;
                float k = 1f - age / m.Life;
                PxEmberBrush.Ember(p, m.X, m.Y, k, m.Size, _cols, 2f);
            }
        }

        public void DrawBack(PxPainter p)
        {
            // 地面灰痕：从原地拖向落点的一长条贴地灰印，近处深、远处淡
            if (_t > CollapseEnd)
            {
                for (float x = 0f; x <= LX; x += 1.5f)
                {
                    float q = x / LX;
                    float along = 1f - q;
                    float wob = 1f + 0.3f * (PxMath.Noise(x * 0.3f, 12) - 0.5f) * 2f;
                    p.Blend(x, 0.1f, _ash[3], 0.12f * along * wob);
                    p.Blend(x, -0.6f, _ash[1], 0.34f * along * wob);
                    p.Blend(x, -1.2f, _ash[2], 0.22f * along * wob);
                }
                // 灰痕上几颗暗火心，看得出是烧过的灰
                for (int i = 1; i <= 4; i++)
                {
                    float ex = LX * (i / 5f);
                    if (PxMath.Rand(i, 5, 3) > 0.35f)
                        PxEmberBrush.Ember(p, ex, -0.6f, 0.4f, 0.8f, _cols, 0f);
                }
            }
        }

        public void Draw(PxPainter p)
        {
            DrawCollapse(p);
            DrawMotes(p);
            DrawReform(p);

            // 原地一摊冒烟的灰：贴地焦面 + 烟点上浮
            if (_t > CollapseEnd)
            {
                float settle = 1f - PxMath.Smooth(TravelEnd, Duration, _t);
                PxCharBrush.Patch(p, 0f, -0.5f, 6f, 1.4f, 213, _ash[0], _ash[1], _cols[1],
                    0.16f + 0.16f * settle);
                for (int i = 0; i < 3; i++)
                {
                    float age = PxMath.Wrap(_t * 0.8f + i * 0.33f, 1f);
                    float sx = (i - 1f) * 1.5f + (float)Math.Sin(age * 4f) * 1.1f;
                    float sy = -1.5f - age * 7f;
                    p.Blend(sx, sy, _ash[2], 0.26f * (1f - age) * settle);
                }
            }
        }
    }
}
