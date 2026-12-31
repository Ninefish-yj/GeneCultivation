using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 灰壳碎裂（ash-shell，九律被动·三拍演出）：受击——身体外先凝一层薄灰壳，胸口裂出亮暖裂缝，
    /// 随后沿裂缝碎成小灰片向外抛落、变暗，落地余灰散尽；裂缝透出一点暖橙光。
    /// 88×88、原点 (44,70)、时长 1.0s 一次性、地面背景。
    /// 纯特效层：无 actor 剪影，壳体按身体固定轮廓（宽 ~24、高 ~40）近似。
    /// </summary>
    public sealed class PxAshShell : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta("ash-shell", "灰壳碎裂", 88, 88, 44, 70, 1.0f, 30, "ground");

        private const float BodyW = 24f;   // 壳宽
        private const float BodyH = 40f;    // 壳高（自 Oy 向上）
        private const float Cx = 0f;
        private const float Cy = -20f;     // 壳体中心
        private const float ShatterT = 0.25f;

        private static readonly uint[] DefaultPalette =
        {
            PxColor.Hex("#1c1c22"), PxColor.Hex("#34343c"), PxColor.Hex("#46464e"), PxColor.Hex("#66666e"),
            PxColor.Hex("#84848c"), PxColor.Hex("#a2a2aa"), PxColor.Hex("#c2c2ca"), PxColor.Hex("#e2e2ea")
        };
        private static readonly uint Hot1 = PxColor.Hex("#ffe9c0");
        private static readonly uint Hot2 = PxColor.Hex("#ff9a4c");
        private static readonly uint Hot3 = PxColor.Hex("#ff5a2a");

        private sealed class Crack
        {
            public List<(float X, float Y)> Pts = new List<(float, float)>();
            public float Len;
        }

        private sealed class Piece
        {
            public float X, Y, Vx, Vy, Size, Rot, Vr;
            public uint Col;
            public List<(float Ox, float Oy)> Poly = new List<(float, float)>();
        }

        private readonly uint[] _c;
        private readonly PxMath.Rng _r;
        private readonly List<Crack> _cracks = new List<Crack>();
        private readonly List<Piece> _pieces = new List<Piece>();
        private float _t;

        public PxAshShell() : this(null, 23) { }

        public PxAshShell(uint[] palette = null, int seed = 23)
        {
            _c = PxColor.Fit(palette ?? DefaultPalette, 8);
            _r = new PxMath.Rng(seed);

            // 5 条亮裂缝：自胸口向外扇出，锯齿折线走到壳边
            for (int k = 0; k < 5; k++)
            {
                var cr = new Crack();
                float th = PxMath.Lerp(-2.6f, -0.5f, k / 4f);
                float tx = Cx + (BodyW / 2f) * (float)Math.Cos(th);
                float ty = Cy + (BodyH / 2f) * (float)Math.Sin(th);
                cr.Pts.Add((0f, -18f));
                float px = 0f, py = -18f;
                int steps = 4 + _r.Int(0, 2);
                for (int s = 1; s <= steps; s++)
                {
                    float u = s / (float)steps;
                    px = PxMath.Lerp(0f, tx, u) + _r.Range(-1.4f, 1.4f);
                    py = PxMath.Lerp(-18f, ty, u) + _r.Range(-1.4f, 1.4f);
                    cr.Pts.Add((px, py));
                }
                cr.Len = (float)Math.Sqrt(tx * tx + (ty + 18f) * (ty + 18f));
                _cracks.Add(cr);
            }

            // 15 片小灰片：起点布在壳轮廓上，径向外抛、上抛，落地后摊成余灰
            for (int i = 0; i < 15; i++)
            {
                float th = _r.Range(0f, PxMath.TAU);
                float sx = Cx + (BodyW / 2f - 1f) * (float)Math.Cos(th);
                float sy = Cy + (BodyH / 2f - 1f) * (float)Math.Sin(th);
                float dx = sx - Cx, dy = sy - Cy;
                float d = (float)Math.Sqrt(dx * dx + dy * dy) + 1f;
                float sp = _r.Range(28f, 72f);
                var pc = new Piece
                {
                    X = sx,
                    Y = sy,
                    Vx = dx / d * sp,
                    Vy = dy / d * sp * 0.6f - _r.Range(30f, 70f),
                    Size = _r.Range(2f, 4.6f),
                    Rot = _r.Range(0f, PxMath.TAU),
                    Vr = _r.Range(-14f, 14f),
                    Col = _r.Chance(0.5f) ? _c[4] : _c[5]
                };
                int n = 3 + _r.Int(0, 1);
                for (int v = 0; v < n; v++)
                {
                    float a = v / (float)n * PxMath.TAU;
                    pc.Poly.Add((pc.Size * (float)Math.Cos(a), pc.Size * (float)Math.Sin(a)));
                }
                _pieces.Add(pc);
            }
        }

        public void Update(float dt)
        {
            _t = Math.Min(Meta.Duration, _t + dt);
        }

        // 灰壳可见度：0.03–0.15s 凝出，0.22–0.30s 碎裂褪掉
        private float ShellK()
        {
            return PxMath.Smooth(0.03f, 0.15f, _t) * (1f - PxMath.Smooth(0.22f, 0.30f, _t));
        }

        private void DrawShell(PxPainter p)
        {
            float k = ShellK();
            if (k <= 0.01f) return;
            // 薄壳面：半透明灰面，不规则椭圆
            p.Ellipse(Cx, Cy, BodyW / 2f, BodyH / 2f, _c[3], 0.22f * k);
            p.Ellipse(Cx - 2f, Cy - 3f, BodyW / 4f, BodyH / 4f, _c[5], 0.14f * k);

            // 不规则轮廓描边：沿椭圆周采样，抖动成 2–3px 灰边
            int per = 36;
            for (int i = 0; i < per; i++)
            {
                float th = i / (float)per * PxMath.TAU;
                float jit = 1f + 0.12f * PxMath.Noise(th * 3f, 5);
                float x = Cx + (BodyW / 2f) * jit * (float)Math.Cos(th);
                float y = Cy + (BodyH / 2f) * jit * (float)Math.Sin(th);
                uint col = i % 3 == 0 ? _c[7] : (i % 3 == 1 ? _c[5] : _c[3]);
                p.Dot(x, y, col, k);
                p.Dot(x + 0.6f * (float)Math.Cos(th), y + 0.6f * (float)Math.Sin(th), col, k * 0.8f);
            }
        }

        private void DrawCracks(PxPainter p)
        {
            // 0.08–0.25s 裂缝自胸口向外裂开
            float grow = PxMath.Smooth(0.08f, 0.25f, _t);
            float k = grow * (1f - PxMath.Smooth(0.25f, 0.34f, _t));
            if (k <= 0.01f) return;
            foreach (var cr in _cracks)
            {
                float g = grow * cr.Len;
                for (int i = 1; i < cr.Pts.Count; i++)
                {
                    var a = cr.Pts[i - 1];
                    var b = cr.Pts[i];
                    p.Line(a.X, a.Y, b.X, b.Y, u => u < 0.35f ? Hot1 : (u < 0.75f ? Hot2 : Hot3), u => k);
                }
            }
            // 裂缝透出一点暖橙光（不白闪）
            p.Glow(0f, -18f, 10f, Hot2, 0.22f * k);
        }

        private void DrawPieces(PxPainter p)
        {
            float age = _t - ShatterT;
            if (age < 0f) return;
            // 0.7–1.0s 落地余灰散尽
            float fade = 1f - PxMath.Smooth(0.7f, 1.0f, _t);
            if (fade <= 0.01f) return;

            foreach (var pc in _pieces)
            {
                PxFireLib.Drift(pc.X, pc.Y, pc.Vx, pc.Vy, age, 0f, 130f, 0.7f, 0.7f,
                    out float x, out float y, out float vx, out float vy);
                // 地面钳制：局部 y 不低于 0
                bool landed = y >= 0f;
                if (landed) y = 0.2f;
                float rot = pc.Rot + pc.Vr * age * 0.15f;

                // 抛落中变暗：灰 → 深灰
                uint col = PxColor.Mix(pc.Col, _c[2], PxMath.Smooth(0.25f, 0.7f, age));
                float a = fade * (landed ? 0.8f : 1f);

                var pts = new float[pc.Poly.Count][];
                for (int v = 0; v < pc.Poly.Count; v++)
                {
                    float ca = (float)Math.Cos(rot), sa = (float)Math.Sin(rot);
                    float ox = pc.Poly[v].Ox, oy = pc.Poly[v].Oy;
                    pts[v] = new[] { x + ox * ca - oy * sa, y + ox * sa + oy * ca };
                }
                p.Poly(pts, col, a);
                if (!landed) p.Dot(x, y, Hot3, 0.25f * fade);
            }
        }

        public void DrawBack(PxPainter p)
        {
            // 壳后一层很淡的暖底光
            float k = ShellK();
            if (k > 0.01f) p.Disc(Cx, Cy, BodyW * 0.7f, _c[1], 0.12f * k);
        }

        public void Draw(PxPainter p)
        {
            DrawShell(p);
            DrawCracks(p);
            DrawPieces(p);
        }
    }
}
