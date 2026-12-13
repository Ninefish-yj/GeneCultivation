using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 能量圆盘（上游 projectiles/energy-disc）：一枚噼啪作响的能量锯齿盘平旋飞出——齿缘迎光面发白，
    /// 白芯套暗色颈圈，螺旋能量臂搅动，齿尖甩落火星。120×52、原点 (92,26)、时长 0.5s 循环、夜空背景。
    /// 切向火星拖尾改编自 Sprite Fusion 的开源能量与冲击特效
    /// （https://www.spritefusion.com/pixel-art-vfx/energy），MIT License，Copyright (c) 2026 Hugo Duprez。
    /// 上游整体：pixelfx，MIT，Copyright (c) 2026 Patch、Copyright (c) 2026 Hugo Duprez。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxEnergyDisc : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta("energy-disc", "能量圆盘",
            120, 52, 92, 26, 0.5f, 30, "sky");

        private readonly uint[] _c;
        private readonly float _size = 9f;
        private readonly int _teeth = 8;
        private readonly float _speed = 220f;
        private readonly int _seed = 5;
        private float _t;

        public PxEnergyDisc()
        {
            _c = PxColor.Fit(new[]
            {
                PxColor.Hex("#0a0f2e"), PxColor.Hex("#172a78"), PxColor.Hex("#2550d0"), PxColor.Hex("#3f8cff"),
                PxColor.Hex("#7cc8ff"), PxColor.Hex("#c8f0ff"), PxColor.White
            }, 7);
        }

        public void Update(float dt)
        {
            _t += dt;
        }

        public void DrawBack(PxPainter p)
        {
        }

        public void Draw(PxPainter p)
        {
            float t = _t % Meta.Duration;
            float R = _size, V = _speed, D = Meta.Duration;
            int N = _teeth, S = _seed;
            float left = -Meta.Ox + 2f;
            float rot = PxMath.TAU * 3f * t / D;
            float seg = PxMath.TAU / N;

            // 轮缘上下剥出的速度线，向后拉长、冷却
            PxProjectileLib.Beat(t, D, 8, S + 4, r => r.Range(0.12f, 0.22f), (age, life, r, idx) =>
            {
                float k = age / life;
                float side = r.Chance(0.5f) ? -1f : 1f;
                float x0 = -2f - age * r.Range(180f, 260f);
                float len = r.Range(8f, 16f) * (0.5f + k);
                float y = side * (R + r.Range(0.5f, 3f));
                if (x0 - len < left) return;
                uint c = k < 0.35f ? _c[5] : k < 0.7f ? _c[4] : _c[3];
                p.Line(x0, y, x0 - len, y, u => c, u => u < 0.65f ? 1f : (1f - u) / 0.35f);
            });
            p.GlowLine(-2f, 0f, -26f, 0f, 8f, _c[3], 0.35f);

            // 齿尖沿旋向甩出的火星，随后被留在空气里
            var sp = new uint[] { PxColor.White, _c[5], _c[4], _c[3] };
            PxProjectileLib.Beat(t, D, 20, S, r => r.Range(0.12f, 0.3f), (age, life, r, idx) =>
            {
                float a = rot + r.Range(0f, PxMath.TAU);
                float tip = R + 3.5f;
                float x0 = (float)Math.Cos(a) * tip, y0 = (float)Math.Sin(a) * tip;
                float v = r.Range(120f, 230f);
                float[] w = PxProjectileLib.Wake(x0, y0, -(float)Math.Sin(a) * v, (float)Math.Cos(a) * v,
                    age, V * 0.6f, 2.4f, 60f);
                if (w[0] > left + 8f && Math.Abs(w[1]) < 23f)
                    PxProjectileLib.Spark(p, w[0], w[1], w[2], w[3], 1f - age / life, sp, 0.45f, 0.014f, 7f);
            });

            // 圆盘：白芯套暗色颈圈，螺旋臂搅动、亮缘；缘外是钩齿，迎光面发白，齿后留一圈淡影
            p.Shade(-R - 5f, -R - 5f, R + 5f, R + 5f, (x, y, o) =>
            {
                float rr = (float)Math.Sqrt(x * x + y * y);
                float th = (float)Math.Atan2(y, x);
                if (rr > R + 4.6f) return;
                if (rr <= R)
                {
                    if (rr < 1.8f) { o.C = PxColor.White; return; }
                    if (rr < 2.9f) { o.C = _c[1]; return; }
                    if (rr > R - 1.1f) { o.C = _c[5]; return; }
                    float arm = (float)Math.Sin(3f * (th - rot * 0.5f) - rr * 0.85f);
                    o.C = arm > 0.65f ? _c[5] : arm > 0.2f ? _c[4] : arm > -0.3f ? _c[3] : _c[2];
                    return;
                }
                float ph = PxMath.Fract((th - rot) / seg);
                float h = 4.2f * (float)Math.Pow(ph, 1.4);
                if (rr - R < h)
                {
                    o.C = ph > 0.86f ? PxColor.White : ph > 0.6f ? _c[6] : ph > 0.35f ? _c[5] : _c[4];
                    return;
                }
                if (rr - R < 1.6f) o.C = _c[2];
            });

            // 芯到缘的能量丝，每帧重新噼啪生成
            int fr = (int)Math.Floor(t * 30f + 1e-6f);
            for (int j = 0; j < 3; j++)
            {
                var g = PxArt.RngOf(fr, j, S);
                float a0 = g.Range(0f, PxMath.TAU);
                var pts = new float[5][];
                for (int i = 0; i <= 4; i++)
                {
                    float rad = 2.5f + (R - 3f) * i / 4f;
                    float a = a0 + i * 0.25f + (i > 0 ? g.Range(-0.35f, 0.35f) : 0f);
                    pts[i] = new[] { (float)Math.Cos(a) * rad, (float)Math.Sin(a) * rad };
                }
                uint col = j > 0 ? _c[6] : PxColor.White;
                for (int i = 1; i < pts.Length; i++)
                    p.Line(pts[i - 1][0], pts[i - 1][1], pts[i][0], pts[i][1], col);
            }
            PxArt.Ring(p, 0f, 0f, R + 0.5f, 1f, _c[6]);

            // 光：一片柔光、热芯、骑在缘顶的一点反光
            p.Glow(0f, 0f, 30f, _c[3], 0.4f);
            p.Glow(0f, 0f, 6f, _c[5], 0.35f);
            p.Glow((float)Math.Cos(rot) * R, (float)Math.Sin(rot) * R, 5f, _c[6], 0.4f);
        }
    }
}
