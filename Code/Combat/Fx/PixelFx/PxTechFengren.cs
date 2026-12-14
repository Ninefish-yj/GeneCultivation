using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 焚风刃·Gust Lash（px-tech-fengren）：Beam·单体。一道细长压缩热风刃从手侧斜向甩出——
    /// 前端尖、中段最厚、后端拖 2–3 条尾流丝；飞行中每帧轻微横向抖动（风的不稳）；
    /// 命中处炸开一小簇横向风丝与几点火星，不做大星爆、不做剑斩月牙。
    /// 造型全部自绘：只用 1px 描边 + 逐行宽度收敛 + 抖动，几何由本条自行定义。
    /// 128×96、原点 (36,84)、1.0s 一次性、30fps、贴地。
    /// </summary>
    public sealed class PxTechFengren : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta("px-tech-fengren", "焚风刃·Gust Lash",
            128, 96, 36, 84, 1f, 30, "ground");

        private const float Form = 0.07f;      // 手侧凝刃
        private const float Launch = 0.09f;    // 出手
        private const float Hit = 0.43f;       // 命中
        private const float Fade = 0.95f;
        private const float Travel = 74f;      // 手到落点距离
        private const float BladeLen = 46f;
        private const float BladeW = 2.6f;
        private const float TUx = 1f, TUy = -0.11f;   // 甩出方向：略斜向上

        private struct Streak
        {
            public float X, Y, Vx, Vy, T0, Life, Len;
        }

        private readonly uint[] _hot;
        private readonly uint[] _spark;
        private readonly List<Streak> _streaks = new List<Streak>();
        private float _t;

        public PxTechFengren(uint[] palette = null, int seed = 7)
        {
            var pal = palette ?? new[]
            {
                PxColor.White, PxColor.Hex("#FFE4C4"), PxColor.Hex("#FFA04A"),
                PxColor.Hex("#E85526"), PxColor.Hex("#B83218"), PxColor.Hex("#6E1610"),
                PxColor.Hex("#240A06")
            };
            _hot = PxColor.Fit(pal, 7);
            _spark = new[]
            {
                PxColor.Hex("#FFF3A6"), PxColor.Hex("#FFE26B"),
                PxColor.Hex("#FF8A2A"), PxColor.Hex("#F2561D")
            };

            // 命中处炸开的横向风丝：左右各散，短而快
            var r = new PxMath.Rng(seed * 37 + 11);
            float hx = 2f + Travel, hy = -44f + Travel * TUy;
            for (int i = 0; i < 9; i++)
            {
                float sign = i % 2 == 0 ? 1f : -1f;
                float ang = r.Range(-0.30f, 0.30f);
                float sp = r.Range(120f, 260f);
                _streaks.Add(new Streak
                {
                    X = hx + sign * r.Range(0f, 2f),
                    Y = hy + r.Range(-3f, 3f),
                    Vx = (float)Math.Cos(ang) * sp * sign,
                    Vy = (float)Math.Sin(ang) * sp * 0.55f,
                    T0 = Hit + r.Range(0f, 0.04f),
                    Life = r.Range(0.16f, 0.3f),
                    Len = r.Range(5f, 11f)
                });
            }
        }

        /// <summary>手到落点的插值位置。</summary>
        private static void BladeAt(float u, out float x, out float y)
        {
            x = 2f + Travel * u;
            y = -44f - Travel * 0.04f * u;
        }

        public void Update(float dt)
        {
            _t += dt;
        }

        public void DrawBack(PxPainter p) { }

        public void Draw(PxPainter p)
        {
            if (_t > Fade) return;

            // 手侧凝刃：短促的一道压紧热痕，随即被甩出
            if (_t < Launch + 0.04f)
            {
                float k = PxMath.Clamp(1f - _t / (Launch + 0.04f));
                // 手侧先把热气压成一道短痕：1px 白热芯 + 两侧暖边，甩出前读得出"刃在成形"
                for (int i = 0; i < 3; i++)
                {
                    float yy = -41f - i * 1.6f;
                    float ww = 2.4f - i * 0.5f;
                    p.Line(-ww, yy, ww, yy - 0.9f, i == 0 ? _hot[0] : i == 1 ? _hot[1] : _hot[2], 0.55f + 0.45f * k);
                }
                p.Glow(0f, -43f, 7f, _hot[3], 0.45f * k);
            }

            float u = PxMath.Clamp((_t - Launch) / (Hit - Launch));
            if (_t >= Launch && _t < Hit)
            {
                float bx, by;
                BladeAt(u, out bx, out by);
                // 风的不稳：横向逐帧抖动 + 慢频摆动
                float jit = 0.9f * (float)Math.Sin(_t * 92f) + 1.2f * (PxMath.Noise(_t * 13f, 907) - 0.5f) * 2f;
                DrawBlade(p, bx, by + jit, TUx, TUy, BladeLen, BladeW, 1f);
                // 尾流丝：从刃根拖出 3 条，长短不一，风把它们吹得更散
                for (int i = 0; i < 3; i++)
                {
                    float ph = _t * 26f + i * 2.1f;
                    float tl = 9f + 7f * PxMath.Noise(_t * 9f + i * 3.3f, 311 + i);
                    float oy = (i - 1) * 1.7f + 0.8f * (float)Math.Sin(ph);
                    p.Line(bx - BladeLen * 0.6f, by + oy, bx - BladeLen * 0.6f - tl, by + oy + 1.2f * (float)Math.Sin(ph + 1f),
                        _hot[3], 0.55f + 0.3f * PxMath.Noise(_t * 17f + i, 77));
                    p.Line(bx - BladeLen * 0.6f, by + oy, bx - BladeLen * 0.6f - tl * 0.5f, by + oy + 0.8f * (float)Math.Sin(ph + 1f),
                        _hot[1], 0.35f);
                }
                p.Glow(bx, by, 8f, _hot[2], 0.14f);
            }

            // 命中：一小簇横向风丝 + 几点火星，弹开后迅速收住
            float ih = PxMath.Clamp(1f - (_t - Hit) / 0.34f);
            if (_t >= Hit && ih > 0f)
            {
                float hx = 2f + Travel, hy = -44f + Travel * TUy;
                p.Glow(hx, hy, 7f + 7f * (1f - ih), _hot[3], 0.20f * ih * ih);

                // 刃尖炸开：一点白热 + 几道短风丝从落点向前扇开（不做竖切线、不做星爆）
                p.Px(hx, hy, _hot[0]);
                p.Px(hx - 1f, hy, _hot[1]);
                int fan = (int)Math.Round(5f * ih) + 1;
                for (int i = 0; i < fan; i++)
                {
                    float a2 = (i - (fan - 1) * 0.5f) * 0.17f;   // 只向两侧扇开，不做放射星爆
                    float ln = 6f + 7f * ih;
                    p.Line(hx, hy, hx + ln * (float)Math.Cos(a2), hy + ln * (float)Math.Sin(a2),
                        i == fan / 2 ? _hot[0] : _hot[2]);
                }

                foreach (var s in _streaks)
                {
                    float age = _t - s.T0;
                    if (age < 0f || age > s.Life) continue;
                    float k = 1f - age / s.Life;
                    float x = s.X + s.Vx * age, y = s.Y + s.Vy * age;
                    float dx = s.Vx, dy = s.Vy;
                    float sp = (float)Math.Sqrt(dx * dx + dy * dy);
                    if (sp < 0.01f) continue;
                    float lx = dx / sp * s.Len * (0.55f + 0.45f * k);
                    float ly = dy / sp * s.Len * (0.55f + 0.45f * k);
                    // 风丝带一点上扬的弧：中段抬 1px
                    int ci = k > 0.55f ? 1 : k > 0.28f ? 2 : 4;
                    p.Line(x, y, x - lx * 0.5f, y - ly * 0.5f + 0.9f, _hot[ci]);
                    p.Line(x - lx * 0.5f, y - ly * 0.5f + 0.9f, x - lx, y - ly, _hot[Math.Min(_hot.Length - 1, ci + 1)]);
                    if (k > 0.5f) p.Px(x, y, _hot[0]);
                }
            }

            // 余烬：刃路与落点各留几点，随风偏，渐暗
            for (int i = 0; i < 6; i++)
            {
                float b0 = Launch + 0.30f + i * 0.05f;
                float age = _t - b0;
                if (age < 0f || age > 0.5f) continue;
                float k = 1f - age / 0.5f;
                float sx = 2f + Travel * PxMath.Clamp((b0 - Launch) / (Hit - Launch)) - 8f - i * 2.4f;
                float sy = -44f + TUy * (sx - 2f) + (i % 2 == 0 ? -1f : 1f) * 1.5f;
                float ex, ey;
                PxEmberBrush.Fly(sx, sy, -6f, -4f, age, 7f, -10f, out ex, out ey);
                PxEmberBrush.Ember(p, ex, ey, k, 1f, _spark, 3f);
            }
        }

        /// <summary>一道压缩刃：前端收成尖、中段最薄的一条亮线、尾端收细；芯白热、外缘暖橙。</summary>
        private void DrawBlade(PxPainter p, float cx, float cy, float ux, float uy, float len, float w, float heat)
        {
            float nx = -uy, ny = ux;
            int n = _hot.Length;
            // 尾(-len*0.28) → 尖(len*0.72)
            float s0 = -len * 0.28f, s1 = len * 0.72f;
            for (float s = s0; s <= s1; s += 0.4f)
            {
                float u = (s - s0) / (s1 - s0);              // 0 尾 → 1 尖
                float half = w * (float)Math.Pow(Math.Sin(Math.PI * Math.Pow(u, 1.35f)), 0.85f);
                half = Math.Max(half, 0.30f);
                float bow = 1.8f * u * u;                     // 末端微微上扬，不成月牙
                float px = cx + ux * s + nx * bow, py = cy + uy * s + ny * bow;

                for (float q = -half; q <= half; q += 0.4f)
                {
                    float r = Math.Abs(q) / half;
                    // 1px 白热芯 → 暖白 → 橙 → 红 → 最外 1px 暗红收边（贴着黑场给出刃的剪影）
                    int idx = r < 0.28f ? 0 : r < 0.55f ? 1 : r < 0.78f ? 2 : r < 0.93f ? 3 : 4;
                    idx = Math.Min(n - 1, idx + (int)Math.Round((1f - heat) * 2f));
                    p.Px(px + nx * q, py + ny * q, _hot[idx]);
                }
            }
        }
    }
}