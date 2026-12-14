using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 余温护体·Lingering Warmth（px-tech-yuwen）：本体是近黑暗红的剪影（几乎沉在黑底里），
    /// 体表外偏 1–2px 浮起一层暖壳带——外侧亮边缘线（橙→暖白）、中间半透、与本体之间留一条 1px 暗缝；
    /// 壳外缘带缺口剥蚀，边缘按两拍呼吸整体外扩再收回；受击处短促发亮、局部凹陷、掉 3–4 粒壳屑。
    /// 不是平面色块、不是盾形、不是六边形、不是闭合圆壳、不是蓝膜。88×84、原点 (44,68)、2.4s、30fps、贴地。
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

        // 躯干轮廓半宽表：脚底 0 → 头顶 -34
        private static readonly float[][] Body =
        {
            new[] { 0f, 6.4f }, new[] { -2f, 6.8f }, new[] { -6f, 6.2f }, new[] { -10f, 5.6f },
            new[] { -14f, 5.6f }, new[] { -19f, 6.6f }, new[] { -24f, 9.0f }, new[] { -28f, 10.6f },
            new[] { -30f, 4.6f }, new[] { -32f, 4.4f }, new[] { -34f, 3.4f }
        };

        private static float BodyHalf(float y)
        {
            if (y >= 0f) return Body[0][1];
            if (y <= -34f) return Body[Body.Length - 1][1];
            for (int i = 1; i < Body.Length; i++)
                if (y >= Body[i][0])
                    return PxMath.Lerp(Body[i][1], Body[i - 1][1],
                        (y - Body[i][0]) / (Body[i - 1][0] - Body[i][0]));
            return Body[Body.Length - 1][1];
        }

        private struct Chip
        {
            public float X, Y, Vx, Vy, B0, Life, Size;
        }

        private readonly uint[] _s;
        private readonly uint[] _emb;
        private readonly uint[] _body;
        private readonly float[][] _veins;
        private readonly List<Chip> _chips = new List<Chip>();
        private readonly PxMath.Rng _r;
        private float _t;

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
                    B0 = HitAt, Life = _r.Range(0.5f, 0.8f), Size = _r.Range(0.7f, 1.1f)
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

        /// <summary>受击凹陷：受击点一带壳边往里收，收得越深越亮。</summary>
        private float Dent()
        {
            if (_t <= HitAt) return 0f;
            float u = (_t - HitAt) / 0.18f;
            return Math.Min(1f, u) * (1f - PxMath.Smooth(0.5f, 1f, u));
        }

        /// <summary>本体近黑剪影：沉在黑底里，只留轮廓边，不抢壳。</summary>
        private void DrawBody(PxPainter p, float fade)
        {
            for (int ny = -34; ny <= 0; ny++)
            {
                float hw = BodyHalf(ny);
                for (int px = (int)-hw; px <= (int)hw; px++)
                {
                    if (Math.Abs(px) > hw) continue;
                    if (ny > -12 && Math.Abs(px) < 1.5f) continue;
                    float edge = Math.Abs(px) / hw;
                    p.Blend(px, ny, edge > 0.85f ? _body[1] : _body[0],
                        (0.50f + 0.15f * edge) * fade);
                }
            }
        }

        private void DrawShell(PxPainter p)
        {
            float rise = PxMath.Smooth(0f, RiseEnd, _t);
            float fade = 1f - PxMath.Smooth(Gone - 0.3f, Gone, _t);
            if (rise <= 0f || fade <= 0f) return;
            // 呼吸：两拍一胀一缩，壳整体外扩/收回 1px 左右
            float br = 0.5f + 0.5f * (float)Math.Sin(_t * 2.2f);
            float dent = Dent();

            for (int ny = -34; ny <= 0; ny++)
            {
                float hw = BodyHalf(ny);
                // 受击点附近凹陷：该高度壳边向内收
                float g = (float)Math.Exp(-((ny - Hy) * (ny - Hy)) / 36f);
                float dentPull = 0.22f * dent * g;
                float gap = 1.0f;
                float off = hw + 1.6f + br * 1.0f - dentPull;
                if (off < hw + 1.2f) continue;

                for (int px = (int)Math.Ceiling(-off); px <= (int)Math.Floor(off); px++)
                {
                    float ax = Math.Abs(px);
                    if (ny > -12 && Math.Abs(px) < 1.5f) continue;
                    if (ax <= hw) continue; // 本体由 DrawBody 画，留 1px 暗缝
                    // 外缘剥蚀：随机缺口，不做规整轮廓
                    if (ax > off - 1.0f && PxMath.Noise(px * 0.7f + Seed, (int)(ny * 0.6f)) < 0.18f) continue;
                    uint col;
                    float a;
                    if (ax > off - 0.8f)
                    {
                        col = _s[5]; // 外侧亮边缘线
                        a = 0.95f;
                    }
                    else if (ax > off - 1.6f)
                    {
                        col = _s[4];
                        a = 0.55f;
                    }
                    else
                    {
                        col = _s[3]; // 中间半透暖带
                        a = 0.32f;
                    }
                    p.Blend(px, ny, col, a * rise * fade);
                }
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
                p.Glow(Hx, Hy, 8f * k + 3f, _emb[1], 0.45f * k);
                p.Px(Hx, Hy, _emb[2]);
            }
        }

        private void DrawChips(PxPainter p)
        {
            foreach (var c in _chips)
            {
                float age = _t - c.B0;
                if (age < 0f || age > c.Life) continue;
                float k = 1f - age / c.Life;
                float r = c.Size;
                p.Shade(c.X - r - 1f, c.Y - r - 1f, c.X + r + 1f, c.Y + r + 1f, (x, y, o) =>
                {
                    float d = (float)Math.Sqrt((x - c.X) * (x - c.X) + (y - c.Y) * (y - c.Y));
                    if (d > r) return;
                    o.C = d > r - 0.4f ? _s[0] : _s[2];
                    o.A = 0.9f * k;
                });
                if (k > 0.5f) PxEmberBrush.Ember(p, c.X, c.Y, k, 0.8f, _emb, 0f);
            }
        }

        public void DrawBack(PxPainter p)
        {
            float fade = 1f - PxMath.Smooth(Gone - 0.3f, Gone, _t);
            DrawBody(p, fade);
        }

        public void Draw(PxPainter p)
        {
            DrawShell(p);
            DrawChips(p);
        }
    }
}
