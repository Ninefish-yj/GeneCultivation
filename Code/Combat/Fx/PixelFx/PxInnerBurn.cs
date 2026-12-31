using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 内烧（inner-burn，九律被动·三拍演出）：余韵——胸腔一块低亮度深红脉动辉光，三慢脉冲，
    /// 外圈细如血管的暗红纹上下延伸；更暗、更散、像在体内烧，绝不出现明火与白热。
    /// 72×72、原点 (36,40)、时长 1.6s 一次性、地面背景。
    /// 纯特效层：无 actor 剪影，辉光按胸口固定锚点近似。
    /// </summary>
    public sealed class PxInnerBurn : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta("inner-burn", "内烧", 72, 72, 36, 40, 1.6f, 30, "ground");

        // 胸口锚点（局部坐标，y 向下为正）
        private const float Cx = 0f;
        private const float Cy = -13f;
        // 可见范围 ≤ 30px
        private const float Rmax = 28f;

        private static readonly uint[] DefaultPalette =
        {
            PxColor.Hex("#220509"), PxColor.Hex("#3a080d"), PxColor.Hex("#5a0e14"), PxColor.Hex("#7a1218"),
            PxColor.Hex("#a01824"), PxColor.Hex("#c02426"), PxColor.Hex("#e03a2a"), PxColor.Hex("#e85030")
        };

        private sealed class Vein
        {
            public List<(float X, float Y)> Pts = new List<(float, float)>();
        }

        private readonly uint[] _c;
        private readonly PxMath.Rng _r;
        private readonly List<Vein> _veins = new List<Vein>();
        private float _t;

        public PxInnerBurn() : this(null, 11) { }

        public PxInnerBurn(uint[] palette = null, int seed = 11)
        {
            _c = PxColor.Fit(palette ?? DefaultPalette, 8);
            _r = new PxMath.Rng(seed);

            // 3 条血管纹：两条向上、一条向下，锯齿折线自胸口伸出
            for (int i = 0; i < 3; i++)
            {
                var v = new Vein();
                float dir = i == 2 ? 1f : -1f; // 1 向下，-1 向上
                float x = Cx, y = Cy;
                v.Pts.Add((x, y));
                int steps = 4 + _r.Int(0, 2);
                float side = i == 0 ? -1f : i == 1 ? 1f : _r.Sign();
                for (int s = 0; s < steps; s++)
                {
                    float step = _r.Range(3f, 5f);
                    x += side * _r.Range(-1.6f, 1.6f);
                    y += dir * step;
                    v.Pts.Add((x, y));
                }
                _veins.Add(v);
            }
        }

        // 整体起落：0–0.2s 渐亮，1.2–1.6s 收灭
        private float Env()
        {
            return PxMath.Smooth(0f, 0.2f, _t) * (1f - PxMath.Smooth(1.2f, 1.6f, _t));
        }

        // 三个慢脉冲：每 0.4s 一次，暗→亮→暗，亮度上限克制
        private float Pulse()
        {
            float p = 0f;
            for (int i = 0; i < 3; i++)
            {
                float c = 0.33f + i * 0.4f;
                p = Math.Max(p, PxMath.Bump(_t, c - 0.17f, c + 0.17f));
            }
            return p;
        }

        public void Update(float dt)
        {
            _t = Math.Min(Meta.Duration, _t + dt);
        }

        public void DrawBack(PxPainter p)
        {
            float env = Env();
            if (env <= 0.01f) return;
            // 体外一层很淡的暗红晕，绝不白热
            p.Disc(Cx, Cy, Rmax, _c[1], 0.10f * env);
            p.Disc(Cx, Cy, Rmax * 0.62f, _c[2], 0.12f * env);
        }

        public void Draw(PxPainter p)
        {
            float env = Env();
            if (env <= 0.01f) return;
            float pulse = Pulse();
            float heat = 0.45f + 0.55f * pulse; // 亮度克制：峰值也只到中红

            // 血管纹：贴在体表的细暗红线，随脉动微微提亮
            foreach (var v in _veins)
            {
                for (int i = 1; i < v.Pts.Count; i++)
                {
                    var a = v.Pts[i - 1];
                    var b = v.Pts[i];
                    float a0 = env * (0.35f + 0.3f * pulse);
                    p.Line(a.X, a.Y, b.X, b.Y, u => _c[2], u => a0);
                }
            }

            // 胸腔脉动辉光：由外到内三层暗红，半径随呼吸小幅胀缩
            float rCore = 6f + 2.2f * pulse;
            p.Disc(Cx, Cy, rCore + 4f, _c[2], 0.20f * env * heat);
            p.Disc(Cx, Cy, rCore * 0.7f, _c[4], 0.26f * env * heat);
            p.Disc(Cx, Cy, rCore * 0.38f, _c[5], 0.28f * env * heat);
            // 最中心一小点深红（不上 _c[6] 满亮，更不上白）
            p.Dot(Cx, Cy, PxColor.Mix(_c[5], _c[6], 0.5f), 0.5f * env * heat);
            // 加色光只给很弱的一团暖红
            p.Glow(Cx, Cy, rCore + 3f, _c[3], 0.16f * env * heat);
        }
    }
}
