using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 破防裂纹（fracture-red）：目标胸腹区浮现 3–4 条分叉的红色发光裂纹，细 1–2px；
    /// 0.05–0.25s 自胸口向上下裂开，0.25–0.7s 低频脉动 2 次，0.7–1.2s 褪成暗红消失；
    /// 体表 overlay，不画成大光团。56×64、原点 (28,44)、时长 1.2s 一次性、地面背景；无方向。
    /// </summary>
    public sealed class PxFractureRed : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "fracture-red", "破防裂纹", 56, 64, 28, 44, 1.2f, 30, "ground");

        private const float RootY = -14f;
        private const float MinY = -2f;

        // 色阶：暗红 → 深红 → 红 → #ff4040 → 亮红 → #ff8a6a → 浅粉 → 白芯
        private static readonly uint[] DefaultPalette =
        {
            PxColor.Hex("#2a0608"), PxColor.Hex("#6a1018"), PxColor.Hex("#a81820"),
            PxColor.Hex("#ff4040"), PxColor.Hex("#ff5a4a"), PxColor.Hex("#ff8a6a"),
            PxColor.Hex("#ffd0b0"), PxColor.Hex("#fff0e8")
        };

        private sealed class Crack
        {
            public List<float[]> Pts = new List<float[]>(); // [x,y,d]
            public float Len, T0;
            public bool Main;
        }

        private readonly uint[] _c;
        private readonly List<Crack> _cracks = new List<Crack>();
        private float _t;

        public PxFractureRed() : this(null, 31) { }

        public PxFractureRed(uint[] palette = null, int seed = 31)
        {
            _c = PxColor.Fit(palette ?? DefaultPalette, 8);
            var r = new PxMath.Rng(seed);
            float[] baseAngles = { -2.30f, -0.84f, 3.14f, 1.30f };
            float[] baseLen = { 24f, 24f, 16f, 11f };
            for (int i = 0; i < baseAngles.Length; i++)
            {
                var cr = new Crack { Len = r.Range(baseLen[i] * 0.85f, baseLen[i] * 1.1f), T0 = r.Range(0f, 0.03f), Main = i == 0 };
                float x = 0f, y = RootY, a = baseAngles[i], d = 0f;
                cr.Pts.Add(new[] { x, y, 0f });
                while (d < cr.Len - 0.01f)
                {
                    float s = Math.Min(cr.Len - d, r.Range(3f, 4.5f));
                    a += r.Range(-0.35f, 0.35f);
                    x += (float)Math.Cos(a) * s;
                    y += (float)Math.Sin(a) * s;
                    if (y > MinY) y = MinY;
                    d += s;
                    cr.Pts.Add(new[] { x, y, d });
                }
                _cracks.Add(cr);
            }
        }

        public void Update(float dt)
        {
            _t += dt;
            if (_t >= Meta.Duration) _t = Meta.Duration;
        }

        private uint CrackColor(float h)
        {
            if (h > 0.7f) return _c[6];
            if (h > 0.45f) return _c[5];
            if (h > 0.2f) return _c[3];
            return _c[1];
        }

        public void DrawBack(PxPainter p) { }

        public void Draw(PxPainter p)
        {
            float grow = PxMath.Seg(_t, 0.05f, 0.10f);
            float fade = 1f - PxMath.Seg(_t, 0.70f, 1.20f);
            // 0.25–0.70s：低频脉动两个鼓包，不做高频闪烁
            float pulseEnv = PxMath.Seg(_t, 0.25f, 0.30f) * (1f - PxMath.Seg(_t, 0.65f, 0.75f));
            float pulse = 0.72f + 0.28f * Math.Abs(
                (float)Math.Sin(Math.PI * 2f * (_t - 0.25f) / 0.45f));
            float k = grow * fade;
            float kPulse = k * (0.75f + 0.25f * pulseEnv * pulse);

            foreach (var cr in _cracks)
            {
                float G = cr.Len * PxMath.OutCubic(PxMath.Seg(_t, 0.05f + cr.T0, 0.25f + cr.T0));
                if (G <= 0.05f) continue;
                for (int i = 1; i < cr.Pts.Count; i++)
                {
                    var a0 = cr.Pts[i - 1];
                    var a1 = cr.Pts[i];
                    if (a0[2] >= G) break;
                    float f = a1[2] > G ? (G - a0[2]) / (a1[2] - a0[2]) : 1f;
                    float ex = a0[0] + (a1[0] - a0[0]) * f;
                    float ey = a0[1] + (a1[1] - a0[1]) * f;
                    float h0 = 1f - a0[2] / cr.Len;
                    p.Line(a0[0], a0[1], ex, ey, u => CrackColor(h0), u => kPulse * (cr.Main ? 1f : 0.85f));
                    // 主裂纹外侧一道细弱副线，显出 1–2px 厚度
                    if (cr.Main)
                        p.Line(a0[0] + 1f, a0[1], ex + 1f, ey, u => _c[3], u => kPulse * 0.5f);
                }
            }

            // 胸口热点：一小团克制的红光，不铺成大光团
            if (k > 0.02f)
                p.Glow(0f, RootY, 4f, _c[4], 0.22f * k * pulse);
        }
    }
}
