using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 拾烬·Gather Ash（px-tech-shijin）：纯特效层。
    /// 母题：灰从地上升起，贴住轮廓化成一层薄光。
    /// 保留特效：脚边灰粒带、自地面飘起的灰粒、贴体窄长暗红薄光。
    /// 单位本身姿态由 ActorPosture 姿态控制器直接驱动，本层不再自绘单位剪影。
    /// 112×100、原点 (56,84)、2.2s、30fps、贴地。
    /// </summary>
    public sealed class PxTechShijin : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-shijin", "拾烬·Gather Ash", 112, 100, 56, 84, 2.2f, 30, "ground");

        private const float Dur = 2.20f;
        private const float BandEnd = 0.25f;
        private const float RiseEnd = 1.20f;
        private const float SettleEnd = 1.65f;
        private const float Gone = 2.20f;

        private struct Mote
        {
            public float X0, Ty, Delay, Rise, Fall, Size, Ph, Drift;
        }

        private struct Speck
        {
            public float X, Y, Shade, Size;
        }

        private readonly uint[] _ash;
        private readonly uint[] _coat;
        private readonly uint _ember, _deep;
        private readonly Mote[] _motes;
        private readonly Speck[] _band;
        private readonly int _seed;
        private float _t;

        public PxTechShijin(uint[] palette = null, int seed = 7)
        {
            _ash = PxColor.Fit(palette ?? new[]
            {
                PxColor.Hex("#F2EAE0"), PxColor.Hex("#D8CBAE"), PxColor.Hex("#B0A088"),
                PxColor.Hex("#8A6A50"), PxColor.Hex("#6A2A10"), PxColor.Hex("#221008")
            }, 6);
            _coat = new[]
            {
                PxColor.Hex("#F2EAE0"), PxColor.Hex("#B0A088"), PxColor.Hex("#8A6A50"),
                PxColor.Hex("#6A2A10"), PxColor.Hex("#221008")
            };
            _ember = PxColor.Hex("#C04818");
            _deep = PxColor.Hex("#6A2A10");
            _seed = seed * 17 + 3;

            // 地面灰带：起手就铺在脚边，全程留一层薄底
            _band = new Speck[56];
            for (int i = 0; i < _band.Length; i++)
            {
                _band[i] = new Speck
                {
                    X = PxStick.H(_seed, i, 11) * 54f - 27f,
                    Y = -1.8f + 1.5f * PxStick.H(_seed, i, 12),
                    Shade = PxStick.H(_seed, i, 13),
                    Size = 0.8f + 0.6f * PxStick.H(_seed, i, 14)
                };
            }

            // 离地飘起的灰粒：落点散在灰带上，上升快慢错开、带左右摆，到顶后回落贴体
            _motes = new Mote[70];
            for (int i = 0; i < _motes.Length; i++)
            {
                _motes[i] = new Mote
                {
                    X0 = PxStick.H(_seed, i, 21) * 54f - 27f,
                    Ty = -7f - 23f * PxStick.H(_seed, i, 22),
                    Delay = BandEnd + 0.75f * PxStick.H(_seed, i, 23),
                    Rise = 0.34f + 0.30f * PxStick.H(_seed, i, 24),
                    Fall = 0.30f + 0.20f * PxStick.H(_seed, i, 25),
                    Size = 1.2f + 0.6f * PxStick.H(_seed, i, 26),
                    Ph = PxStick.H(_seed, i, 27) * PxStick.Tau,
                    Drift = 0.6f + 0.8f * PxStick.H(_seed, i, 28)
                };
            }
        }

        public void Update(float dt) { _t += dt; }

        // ======================= 背层：地面灰带 =======================

        public void DrawBack(PxPainter p)
        {
            float bandK = 1f - 0.45f * PxMath.Smooth(BandEnd, RiseEnd, _t);
            bandK = Math.Max(bandK, 0.40f * (1f - PxMath.Smooth(SettleEnd, Gone, _t)));
            PxBrushAsh.Patch(p, 0f, -0.5f, 27f, 1.7f, _seed + 17, _ash, 0.55f * bandK);
            foreach (var s in _band)
            {
                uint c = s.Shade > 0.6f ? _ash[1] : s.Shade > 0.3f ? _ash[2] : _ash[3];
                p.Blend(s.X, s.Y, c, 0.70f * bandK);
            }
        }

        // ======================= 前层：灰流 + 贴体薄光 =======================

        public void Draw(PxPainter p)
        {
            float t = _t;

            DrawRisingMotes(p, t);

            // 回落贴体：窄长暗红薄光裹住躯干
            DrawCoat(p, t);
        }

        /// <summary>灰粒成片离地：快慢不一、左右摆，越高越稀；到顶后回落贴体。</summary>
        private void DrawRisingMotes(PxPainter p, float t)
        {
            foreach (var m in _motes)
            {
                float tA = m.Delay, tB = tA + m.Rise, tC = tB + m.Fall;
                if (t < tA || t > tC) continue;

                float x, y, k;
                if (t < tB)
                {
                    float v = PxMath.Clamp((t - tA) / m.Rise);
                    float e = PxMath.OutQuad(v);
                    y = m.Ty * e;
                    x = m.X0 + (float)Math.Sin(t * 3.2f + m.Ph) * m.Drift * v;
                    k = (1f - 0.45f * (-y / 30f)) * (1f - 0.15f * v);
                }
                else
                {
                    float v = PxMath.Clamp((t - tB) / m.Fall);
                    y = m.Ty * (1f - v) + (-6f) * v;
                    x = m.X0 * (1f - v);
                    k = 1f - v;
                }
                PxBrushAsh.Grain(p, x, y, k, m.Size, _ash, m.Ph);
            }
        }

        /// <summary>贴体薄光：窄长暗红残光裹住躯干，两点错开高度的暗红火芯。</summary>
        private void DrawCoat(PxPainter p, float t)
        {
            if (t <= RiseEnd) return;
            float env = PxMath.Smooth(RiseEnd, SettleEnd, t)
                      * (1f - PxMath.Smooth(1.85f, Gone, t));
            if (env <= 0.02f) return;

            p.Glow(0f, -11f, 8.5f, _ember, 0.14f * env);
            PxBrushAsh.Column(p, 0f, -1f, 13f, 2.6f, _seed + 17, _coat, 0.55f * env,
                0.24f, 1f, 0.30f);

            float blink = 0.55f + 0.45f * (float)Math.Sin(t * 5.2f);
            PxBrushAsh.UnderGlow(p, -1.0f, -8f, env * blink, _ember);
            PxBrushAsh.UnderGlow(p, 1.1f, -4f, env * (1f - blink * 0.5f), _deep);
        }
    }
}
