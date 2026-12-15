using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 逆风·Against the Wind（px-tech-nifeng）：Mobility·Buff，焚风律·四阶。
    /// 现象：身后地面被风压出一道弧痕，人顺着风滑开半步，原地留一圈扬尘。
    /// 四拍：起手 0–0.10s（脚下一沉，风压向身后）→ 主体 0.10–0.42s（人顺风滑开半步，
    ///      身后压出 2px 风压弧痕，拖一道浅暖灰拖影带）→ 定帧 0.42–0.58s（滑开定住，
    ///      原地完整一圈扬尘腾起，尘屑按角速度散开、一侧更密）
    ///      → 余韵 0.58–1.00s（扬尘落回，弧痕与尘圈留淡痕，最后一帧只剩两点尘屑）。
    /// 造型全自绘：人形为暗暖简笔剪影（无五官、无衣物细节），弧痕/尘环/尘屑走暖灰与色板
    /// 第 3–4 档暖色，拖影带 3–4px 浅暖灰、边缘噪声抖散。
    /// 与灰步拉开：本形不散不塌、只滑半步，原地留弧痕与尘圈，没有塌灰、没有落点回聚。
    /// 150×92、原点 (40,76)、1.0s、30fps、贴地单发。
    /// </summary>
    public sealed class PxTechNifeng : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-nifeng", "逆风·Against the Wind", 150, 92, 40, 76, 1.0f, 30, "ground");

        private const float Form = 0.10f;
        private const float SlideEnd = 0.42f;
        private const float PeakEnd = 0.58f;
        private const float Gone = 1.00f;
        private const float Step = 26f;   // 滑开半步的距离

        private struct ArcMote
        {
            public float Ang;   // 弧上角度
            public float Size;
            public float Seed;
        }

        private struct RingMote
        {
            public float Ang0;  // 初始角
            public float Omega; // 角速度 rad/s
            public float Rad;   // 环半径
            public float Size;
            public float Seed;
        }

        private struct Puff
        {
            public float X0, Y0, Vx, Vy, T0, Life, Size;
        }

        private readonly uint[] _hot;
        private readonly uint[] _dust;
        private readonly uint _char, _soot;
        private readonly ArcMote[] _arc;
        private readonly RingMote[] _ring;
        private readonly Puff[] _puffs;
        private float _t;

        public PxTechNifeng(uint[] palette = null, int seed = 7)
        {
            var pal = palette ?? new[]
            {
                PxColor.Hex("#FFFFFF"), PxColor.Hex("#FFEBC8"), PxColor.Hex("#FFC078"),
                PxColor.Hex("#FF8A38"), PxColor.Hex("#C24E16"), PxColor.Hex("#7A2C0E"),
                PxColor.Hex("#2E1209")
            };
            _hot = PxColor.Fit(pal, 7);
            _dust = PxBrushGust.DustRamp();
            _char = PxColor.Hex("#2E1209");
            _soot = PxColor.Hex("#4A3B33");

            var r = new PxMath.Rng(seed * 31 + 17);

            // 弧痕上的扫起尘屑：沿弧分布，1px 暖灰、带短拖尾
            _arc = new ArcMote[7];
            for (int i = 0; i < _arc.Length; i++)
            {
                _arc[i] = new ArcMote
                {
                    Ang = (float)Math.PI * (0.55f + 0.98f * (i + 0.5f) / _arc.Length),
                    Size = r.Range(1.1f, 1.7f),
                    Seed = r.Int(0, 9000)
                };
            }

            // 原地尘环：11 颗，7 颗偏聚在左后（起风侧），4 颗散开；按角速度缓慢旋开
            _ring = new RingMote[11];
            for (int i = 0; i < _ring.Length; i++)
            {
                bool biased = i < 7;
                _ring[i] = new RingMote
                {
                    Ang0 = biased
                        ? (float)Math.PI * r.Range(0.60f, 1.40f)
                        : (float)Math.PI * r.Range(1.40f, 2.60f),
                    Omega = r.Range(0.5f, 0.9f) * (r.Chance(0.5f) ? 1f : -1f),
                    Rad = r.Range(8.5f, 10.5f),
                    Size = r.Range(1.0f, 1.7f),
                    Seed = r.Int(0, 9000)
                };
            }

            // 原地扬尘：从起脚点向外、向上短散，随后落回地面
            _puffs = new Puff[9];
            for (int i = 0; i < _puffs.Length; i++)
            {
                _puffs[i] = new Puff
                {
                    X0 = r.Range(-3f, 3f),
                    Y0 = -1f,
                    Vx = r.Range(-16f, 20f),
                    Vy = -r.Range(8f, 24f),
                    T0 = SlideEnd + r.Range(0f, 0.06f),
                    Life = r.Range(0.30f, 0.42f),
                    Size = r.Range(1.1f, 1.9f)
                };
            }
        }

        /// <summary>人形当前滑开位置。</summary>
        private float SlideX()
        {
            if (_t <= Form) return 0f;
            float u = PxMath.Clamp((_t - Form) / (SlideEnd - Form));
            return Step * PxMath.OutSine(u);
        }

        /// <summary>简笔人形：头 + 躯干 + 双腿，暗暖填充，两侧一道暖边；无五官、无衣物细节。</summary>
        private void DrawFigure(PxPainter p, float cx, float alpha, float warm)
        {
            if (alpha <= 0.03f) return;
            uint body = PxColor.Mix(_char, _hot[5], warm);
            // 头
            p.Solid(cx, -30f, 3.2f, body);
            // 躯干
            float[][] torso =
            {
                new[] { cx - 4.6f, -26f }, new[] { cx + 4.6f, -26f },
                new[] { cx + 3.6f, -12f }, new[] { cx - 3.6f, -12f }
            };
            p.Poly(torso, body, alpha);
            // 双腿
            p.Rect(cx - 3.4f, -12f, 2.6f, 12f, body, alpha);
            p.Rect(cx + 0.8f, -12f, 2.6f, 12f, body, alpha);
            // 迎风侧暖边
            p.Line(cx + 4.6f, -26f, cx + 3.6f, -12f, _hot[4], 0.55f * alpha);
            p.Line(cx + 3.4f, -12f, cx + 3.4f, -1f, _hot[5], 0.45f * alpha);
        }

        /// <summary>弧痕几何：(x, y) 与切向尾迹方向。</summary>
        private static void ArcAt(float ang, out float x, out float y, out float tx, out float ty)
        {
            x = -3f + (float)Math.Cos(ang) * 10f;
            y = 0.6f + (float)Math.Sin(ang) * 2.4f;
            tx = -(float)Math.Sin(ang);
            ty = (float)Math.Cos(ang) * 0.4f;
        }

        public void Update(float dt) { _t += dt; }

        /// <summary>背层：脚下影子、身后 2px 风压弧痕、落定尘环淡痕。</summary>
        public void DrawBack(PxPainter p)
        {
            float cx = SlideX();

            // 脚下影子：随人滑开，落地压暗
            p.Ellipse(cx, 0.6f, 6.5f, 1.6f, _soot, 0.35f);

            // 身后弧痕：起手后压出，2px 粗、色板第 2–3 档暖色，弧长拉满一圈的大半
            if (_t > Form)
            {
                float env = _t < PeakEnd ? 0.65f
                    : 0.25f * (1f - PxMath.Clamp((_t - PeakEnd) / (Gone - PeakEnd)));
                if (env > 0.02f)
                {
                    const int seg = 22;
                    for (int i = 0; i <= seg; i++)
                    {
                        float u = i / (float)seg;
                        float ang = (float)Math.PI * (0.55f + 0.98f * u);
                        float x, y, tx, ty;
                        ArcAt(ang, out x, out y, out tx, out ty);
                        p.Dot(x, y, _hot[2], 0.60f * env);
                        p.Dot(x, y + 1f, _hot[3], 0.45f * env);
                    }

                    // 弧上被扫起的尘屑：暖灰 1px + 沿切向短拖尾
                    foreach (var m in _arc)
                    {
                        float x, y, tx, ty;
                        ArcAt(m.Ang, out x, out y, out tx, out ty);
                        PxBrushGust.DustMote(p, x, y, env, m.Size, _dust);
                        p.Dot(x - tx * 1.5f, y - ty * 1.5f, _dust[2], 0.5f * env);
                    }
                }
            }

            // 余韵：原地留一圈淡尘痕（尘屑落回外圈）
            if (_t > PeakEnd)
            {
                float v = PxMath.Clamp((_t - PeakEnd) / (Gone - PeakEnd));
                float k = 0.45f * (1f - v);
                if (k > 0.03f)
                {
                    foreach (var m in _ring)
                    {
                        float x = (float)Math.Cos(m.Ang0) * m.Rad;
                        float y = 0.5f + (float)Math.Sin(m.Ang0) * 2.4f;
                        p.Dot(x, y, _dust[2], k);
                    }
                }
            }
        }

        /// <summary>前层：滑开拖影带、人形与残影、原地扬尘尘环、落定尘屑。</summary>
        public void Draw(PxPainter p)
        {
            // 起手：微蹲压身
            float crouch = _t <= Form ? 1f - 0.07f * (_t / Form) : 1f;
            float cx = SlideX();

            // 拖影带：滑走途中从起点拉到位移后的位置，3–4px 浅暖灰，边缘噪声抖散
            if (_t > Form && _t < SlideEnd)
            {
                float u = PxMath.Clamp((_t - Form) / (SlideEnd - Form));
                float bandA = 0.20f * (1f - 0.25f * u);
                for (float x = -2f; x <= cx; x += 1f)
                {
                    for (int row = 0; row < 4; row++)
                    {
                        float y = -15f + row;
                        // 上下边缘抖散、中段更实
                        float th = row == 1 || row == 2 ? 0.08f : 0.35f;
                        if (PxMath.Rand((int)Math.Round(x), row, m_seed) < th) continue;
                        p.Blend(x, y, _dust[0], bandA);
                    }
                }
                // 贴地一道浅灰拖痕，补读"贴着地面滑走"
                p.Blend(-2f, 0.3f, _dust[1], 0.22f * (1f - u));
            }

            // 滑开途中留一道淡残影，读成"顺着风滑过去"
            if (_t > Form && _t < SlideEnd)
            {
                float u = PxMath.Clamp((_t - Form) / (SlideEnd - Form));
                float ghost = cx - Step * 0.35f * (1f - u);
                DrawFigure(p, ghost, 0.28f * (1f - u), 0.2f);
            }

            DrawFigure(p, cx, 0.95f, 0.15f + 0.2f * crouch);

            // 定帧：原地完整一圈扬尘腾起，尘屑按角速度旋开、一侧偏密
            if (_t >= SlideEnd && _t < PeakEnd + 0.10f)
            {
                float age = _t - SlideEnd;
                float k = PxMath.Clamp(1f - Math.Max(0f, _t - PeakEnd) / 0.10f);
                foreach (var m in _ring)
                {
                    float ang = m.Ang0 + m.Omega * age;
                    float x = (float)Math.Cos(ang) * m.Rad;
                    float y = -1.2f + (float)Math.Sin(ang) * 2.6f;
                    PxBrushGust.DustMote(p, x, y, k, m.Size, _dust);
                }
            }

            // 扬尘尘粒：短抛上升再落回
            foreach (var pu in _puffs)
            {
                float pa = _t - pu.T0;
                if (pa < 0f || pa > pu.Life) continue;
                float pk = 1f - pa / pu.Life;
                float px = pu.X0 + pu.Vx * pa;
                float py = pu.Y0 + pu.Vy * pa + 20f * pa * pa;
                PxBrushGust.DustMote(p, px, py, pk, pu.Size, _dust);
            }

            // 余韵：两脚落点各留一粒暗尘，散尽后只剩这两点
            if (_t > PeakEnd)
            {
                float v = PxMath.Clamp((_t - PeakEnd) / (Gone - PeakEnd));
                p.Dot(cx - 2f, 0.4f, _dust[2], 0.5f * (1f - v));
                p.Dot(cx + 3f, 0.4f, _dust[2], 0.4f * (1f - v));
            }
        }

        private const int m_seed = 517;
    }
}
