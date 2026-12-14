using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 退火·Ash Retreat（px-tech-tuihuo）：施法者本人当着原地塌成一蓬灰，灰被气流带走，
    /// 原地只留一摊还冒烟的余烬。是"散掉"——人形轮廓塌下、化成灰蓬、被带走，最后不重新聚起。
    /// 112×92、原点 (56,80)、1.6s 单发、30fps、贴地。
    /// </summary>
    public sealed class PxTechTuihuo : IPxEffect
    {
        public const int FrameW = 112;
        public const int FrameH = 92;
        public const int FrameOx = 56;
        public const int FrameOy = 80;
        public const float Duration = 1.6f;
        public const int Fps = 30;

        public static readonly PxEffectMeta Meta = new PxEffectMeta("px-tech-tuihuo", "退火·Ash Retreat",
            FrameW, FrameH, FrameOx, FrameOy, Duration, Fps, "ground");

        private const float CollapseEnd = 0.16f;
        private const float DisperseEnd = 0.90f;
        private const float CY = -17f;

        // 躯干轮廓半宽表：脚底 0 → 头顶 -38，读出"一个人"而不是一团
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

        public PxTechTuihuo() : this(null, 21) { }

        public PxTechTuihuo(uint[] palette = null, int seed = 21)
        {
            _ash = PxColor.Fit(palette ?? new[]
            {
                PxColor.Hex("#1A120E"), PxColor.Hex("#3E2E24"), PxColor.Hex("#6B5244"),
                PxColor.Hex("#96725A"), PxColor.Hex("#C29872")
            }, 5);
            // 烬屑拖尾色阶：亮头 → 中间 → 冷却 → 暗尾
            _cols = new[]
            {
                PxColor.Hex("#FF8A3A"), PxColor.Hex("#C83E12"),
                PxColor.Hex("#6B5244"), PxColor.Hex("#3E2E24")
            };
            _r = new PxMath.Rng(seed);

            // 轮廓外缘零散剥落的碎灰点，不做规则横纹
            _flecks = new Fleck[14];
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

            // 塌下来的灰蓬：错峰从躯干脱开，被右侧气流带走，边飘边冷
            for (int i = 0; i < 34; i++)
            {
                float a = _r.Range(0f, PxMath.TAU);
                _motes.Add(new Mote
                {
                    X = (float)Math.Cos(a) * 4f,
                    Y = CY + (float)Math.Sin(a) * 6f,
                    Vx = _r.Range(-6f, 16f),
                    Vy = _r.Range(-14f, 8f),
                    B0 = 0.05f + (i / 33f) * 0.65f,
                    Life = _r.Range(0.7f, 1.2f),
                    Size = _r.Range(0.8f, 1.6f),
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
                m.Vx += 8f * dt;            // 气流向右带
                m.Vx -= m.Vx * 2.5f * dt;
                m.Vy += 14f * dt;           // 灰屑渐沉
                m.Vy -= m.Vy * 2.5f * dt;
                m.X += m.Vx * dt;
                m.Y += m.Vy * dt;
                _motes[i] = m;
            }
        }

        /// <summary>塌缩中的人形轮廓：上身先向前塌偏、竖直压扁、宽度内收，烧成灰褐，不重新聚起。</summary>
        private void DrawBody(PxPainter p)
        {
            float u = PxMath.Clamp(_t / CollapseEnd);
            if (u >= 1f) return;
            float vScale = 0.78f - 0.25f * u;
            float wScale = 0.88f - 0.30f * u;
            float alpha = 0.70f - 0.35f * u;
            uint warm = PxColor.Hex("#4A160C");
            uint col = PxColor.Mix(_ash[2], warm, 0.25f * (1f - u));

            for (int ny = -38; ny <= 0; ny++)
            {
                float y = ny * vScale;
                float shear = (ny / 38f) * -3.5f; // 上身向前塌偏、侧倾
                float hw = BodyHalf(ny) * wScale;
                if (hw < 0.8f) continue;
                for (int px = (int)-hw; px <= (int)hw; px++)
                {
                    if (Math.Abs(px) > hw) continue;
                    if (ny > -13 && Math.Abs(px) < 1.5f) continue; // 腿间缝
                    // 外缘先被风啃掉：碎边缺口，不是规整轮廓
                    if (Math.Abs(px) / hw > 0.78f && PxMath.Rand(px, ny, 55) < 0.30f) continue;
                    p.Blend(px + shear, y, col, alpha * 0.85f);
                }
            }
            // 外缘剥落的碎灰点（含少量暗红暖点）
            foreach (var f in _flecks)
            {
                float fy = f.Y * vScale;
                float fx = f.X * wScale;
                float hw = BodyHalf(f.Y) * wScale;
                if (Math.Abs(fx) > hw) continue;
                uint fc = f.Warm ? _cols[1] : (f.Shade > 0.6f ? _ash[4] : _ash[3]);
                p.Dot(fx + (f.Y / 38f) * -2.2f, fy, fc, alpha * 0.8f);
            }
        }

        private void DrawMotes(PxPainter p)
        {
            foreach (var m in _motes)
            {
                float age = _t - m.B0;
                if (age < 0f || age > m.Life) continue;
                float k = 1f - age / m.Life;
                PxEmberBrush.Ember(p, m.X, m.Y, k, m.Size, _cols, 2.5f);
            }
        }

        public void DrawBack(PxPainter p)
        {
            // 原地余烬摊的一缕暗红余光，散掉后还留着
            if (_t > CollapseEnd)
            {
                float k = 1f - PxMath.Smooth(DisperseEnd, Duration, _t);
                p.Glow(0f, -1f, 10f, _cols[1], 0.16f * k);
            }
        }

        public void Draw(PxPainter p)
        {
            DrawBody(p);
            DrawMotes(p);

            // 原地一摊冒烟的余烬：贴地焦面 + 几颗明灭暗红火芯 + 上浮的烟
            if (_t > CollapseEnd)
            {
                float settle = 1f - PxMath.Smooth(DisperseEnd, Duration, _t);
                PxCharBrush.Patch(p, 0f, -0.5f, 7f, 1.5f, 313, _ash[0], _ash[1], _cols[1],
                    0.20f + 0.20f * settle);
                for (int i = 0; i < 3; i++)
                {
                    float bx = -3.5f + 3.5f * i;
                    float blink = 0.5f + 0.5f * (float)Math.Sin(_t * 5f + i * 2.1f);
                    PxEmberBrush.Ember(p, bx, -0.6f, blink * settle, 0.9f, _cols, 0f);
                }
                // 烟：三粒渐淡的灰点往上飘，不做烟柱
                for (int i = 0; i < 3; i++)
                {
                    float age = PxMath.Wrap(_t * 0.8f + i * 0.33f, 1f);
                    float sx = (i - 1f) * 1.6f + (float)Math.Sin(age * 4f) * 1.2f;
                    float sy = -1.5f - age * 8f;
                    p.Blend(sx, sy, _ash[2], 0.30f * (1f - age) * settle);
                }
            }
        }
    }
}
