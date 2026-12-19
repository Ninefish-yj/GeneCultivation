using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 拾烬·Gather Ash（px-tech-shijin）：WorldBox 单位逐帧动作重做。
    /// 母题：灰从地上升起，贴住身体化成一层薄光。
    /// 关键姿态链：静立（预备：脚边散一层灰粒带）
    /// → 沉身抬手引势（主体：灰粒自地面飘起，快慢不一、左右轻摆，越高越稀）
    /// → 回落贴体（灰粒落回贴住躯干，化成窄长暗红薄光裹住身体，hold 片刻）
    /// → 余韵（薄光转暗，灰屑落回地面，淡出）。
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

        // WorldBox 单位骨架关键姿态：u, hx, hy, lean, aL1, aL2, aR1, aR2, lL1, lL2, lR1, lR2, scale
        private static readonly float[] PoseKeys =
        {
            0.000f, 0f, -16f, 2f, -30f,  -8f, 30f,  -8f, -10f,  8f, 10f, -8f, 1.00f, // 静立
            0.300f, 0f, -13f, 4f, -46f, -24f, 46f, -24f, -14f, 12f, 14f, -12f, 0.95f, // 沉身抬手
            0.750f, 0f, -14f, 3f, -42f, -20f, 42f, -20f, -12f, 10f, 12f, -10f, 0.96f, // 引势 hold
            1.200f, 0f, -15f, 2f, -34f, -14f, 34f, -14f, -10f,  8f, 10f, -8f, 0.98f, // 灰贴体
            1.650f, 0f, -15f, 2f, -30f, -10f, 30f, -10f, -10f,  8f, 10f, -8f, 0.99f, // 薄光 hold
        };

        // 体温（0 灰褐 → 1 暗红暖）：引势渐暖 → 贴体到顶 → 冷却回暗
        private static readonly float[] HeatKeys =
        {
            0.000f, 0.10f, 0.300f, 0.28f, 0.750f, 0.45f, 1.200f, 0.82f,
            1.650f, 0.55f, 1.000f, 0.08f
        };

        private static readonly float[] AlphaKeys =
        {
            0.000f, 0.50f, 0.300f, 0.90f, 1.200f, 1.00f, 1.650f, 0.90f,
            1.900f, 0.40f, 1.000f, 0.00f
        };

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

        // ======================= 前层：骨架 + 灰流 + 贴体薄光 =======================

        public void Draw(PxPainter p)
        {
            float t = _t, u = t / Dur;
            float heat = PxStick.Key(u, PxStick.Ease.InOut, HeatKeys);
            float alpha = PxStick.Key(u, PxStick.Ease.InOut, AlphaKeys);

            // 姿态残影（smear）：引势抬手段 2~3 个错位骨架淡影
            float sm = PxMath.Seg(u, 0.260f, 0.360f) * (1f - PxMath.Seg(u, 0.700f, 0.900f));
            if (sm > 0.01f)
                PxStick.Smear(p, u, 0.075f, 3, 0.50f, uu => DrawFigureLayer(p, uu, 0.85f * sm, heat * 0.8f + 0.12f));

            if (alpha > 0.01f) DrawFigureLayer(p, u, alpha, heat);

            DrawRisingMotes(p, t);

            // 回落贴体：窄长暗红薄光裹住躯干
            DrawCoat(p, t);
        }

        /// <summary>画一层骨架（heat 定色：褐灰 → 暗红暖）。</summary>
        private void DrawFigureLayer(PxPainter p, float u, float alpha, float heat)
        {
            PxStick.Figure pose = PxStick.SamplePose(u, PoseKeys);
            uint body = heat < 0.5f
                ? PxColor.Mix(_ash[3], _ash[2], heat / 0.5f)
                : PxColor.Mix(_ash[2], _ember, (heat - 0.5f) / 0.5f);
            uint core = heat > 0.62f ? _ember : 0u;
            PxStick.DrawFigure(p, pose, body, core, alpha, 2);
            if (heat > 0.50f)
                p.Glow(pose.Hx, pose.Hy - 6f * pose.Scale, 11f * pose.Scale, _ember, 0.16f * alpha);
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
