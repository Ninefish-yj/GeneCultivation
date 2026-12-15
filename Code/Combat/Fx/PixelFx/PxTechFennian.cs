using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 焚念·Burn the Thought（px-tech-fennian）：Hex·Debuff 爆发·四阶。
    /// 现象：念想被逐片烧掉——空中浮着几片抽象虚念，火从最下面一片开始往上烧，
    /// 每片先亮橙边、再整体透红，最后碎成灰屑上飘，末段只剩灰屑与一点残红。
    /// 四拍：起手 0–0.18s 四片虚念暗灰半透明悬浮 / 主体 0.18–1.30s 自下而上逐片点燃、透红、碎裂
    ///      / 余韵 1.30–1.8s 灰屑缓飘，留一点残红。
    /// 造型全自绘：念片为不规则多边形（无对称、无火角、不拟人）；灰屑自绘上飘小点。
    /// 与焚身区分：焚身是贴着身体的火；本条不画躯干、不画体廓，主体是空中悬着的念头片。
    /// 112×96、原点 (56,76)、1.8s、30fps、贴地单发。
    /// </summary>
    public sealed class PxTechFennian : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta("px-tech-fennian", "焚念·Burn the Thought",
            112, 96, 56, 76, 1.8f, 30, "ground");

        private const float Gone = 1.80f;

        private struct Flake
        {
            public float[][] Verts;
            public float X, Y, Size, T0, Ph;
        }

        private readonly uint[] _hot;
        private readonly uint[] _spark;
        private readonly uint _ashDark;
        private readonly uint _ashPale;
        private readonly uint _ashBit;
        private readonly Flake[] _flakes;
        private readonly float[][][] _debris;
        private float _t;

        public PxTechFennian(uint[] palette = null, int seed = 7)
        {
            var pal = palette ?? new[]
            {
                PxColor.Hex("#FFE6E0"), PxColor.Hex("#FFB0A0"), PxColor.Hex("#FF6A5A"),
                PxColor.Hex("#E8301E"), PxColor.Hex("#A81A12"), PxColor.Hex("#6A0F0A"),
                PxColor.Hex("#2A0605")
            };
            _hot = PxColor.Fit(pal, 7);
            _spark = new[]
            {
                PxColor.Hex("#FFD8CE"), PxColor.Hex("#FF9A86"),
                PxColor.Hex("#F05030"), PxColor.Hex("#B02414")
            };
            _ashDark = PxColor.Hex("#4A3B33");
            _ashPale = PxColor.Hex("#8A766C");
            _ashBit = PxColor.Hex("#5A463C");

            var r = new PxMath.Rng(seed * 17 + 11);

            // 四片虚念：高低错落、左右不对称；自下而上编号点燃
            float[][] anchors =
            {
                new[] { -3.0f, -13f, 5.4f, 0.18f },
                new[] {  6.0f, -21f, 4.4f, 0.46f },
                new[] { -7.0f, -28f, 5.6f, 0.74f },
                new[] {  2.0f, -35f, 4.2f, 1.02f }
            };
            _flakes = new Flake[anchors.Length];
            for (int i = 0; i < _flakes.Length; i++)
            {
                var a = anchors[i];
                var verts = new float[5][];
                for (int v = 0; v < verts.Length; v++)
                {
                    float ang = (v / 5f) * PxMath.TAU + r.Range(-0.35f, 0.35f);
                    float rr = a[2] * r.Range(0.70f, 1.05f);
                    verts[v] = new[] { (float)Math.Cos(ang) * rr, (float)Math.Sin(ang) * rr };
                }
                _flakes[i] = new Flake
                {
                    Verts = verts, X = a[0], Y = a[1], Size = a[2], T0 = a[3],
                    Ph = r.Range(0f, PxMath.TAU)
                };
            }

            // 每片碎裂后的灰屑相对偏移：x 偏移、y 偏移、上飘速度、横向漂移
            _debris = new float[_flakes.Length][][];
            for (int i = 0; i < _flakes.Length; i++)
            {
                _debris[i] = new float[6][];
                for (int j = 0; j < 6; j++)
                {
                    _debris[i][j] = new[]
                    {
                        r.Range(-4f, 4f), r.Range(-3f, 3f),
                        r.Range(7f, 13f), r.Range(-2.5f, 2.5f)
                    };
                }
            }
        }

        public void Update(float dt) { _t += dt; }

        public void DrawBack(PxPainter p)
        {
            // 不画躯干、不画体廓：念片悬在空中，背后只留极淡一团暖灰雾
            p.Glow(0f, -22f, 12f, _ashBit, 0.10f * PxMath.Smooth(0f, 0.3f, _t));
        }

        public void Draw(PxPainter p)
        {
            for (int i = 0; i < _flakes.Length; i++)
            {
                var f = _flakes[i];
                float bob = 0.6f * (float)Math.Sin(_t * 2.1f + f.Ph);
                float fx = f.X;
                float fy = f.Y + bob;

                float age = _t - f.T0;
                if (age < 0f)
                {
                    // 虚念：暗灰半透明，边缘一点灰白，形状不规则
                    p.Poly(f.Verts, _ashDark, 0.72f);
                    p.Dot(fx, fy, _ashBit, 0.7f);
                    for (int v = 0; v < f.Verts.Length; v++)
                        p.Dot(fx + f.Verts[v][0], fy + f.Verts[v][1], _ashPale, 0.8f);
                    continue;
                }

                // 点燃：橙边先亮，内部随后透红
                float ignite = PxMath.Smooth(0f, 0.18f, age);
                float consume = PxMath.Smooth(0.26f, 0.42f, age);
                if (consume >= 0.98f) continue; // 已烧尽，交给灰屑

                float bodyK = 0.85f * (1f - consume);
                p.Poly(f.Verts, _hot[4], 0.45f * bodyK + 0.15f * ignite);
                p.Poly(f.Verts, _hot[3], 0.20f * ignite * (1f - consume));
                for (int v = 0; v < f.Verts.Length; v++)
                {
                    p.Dot(fx + f.Verts[v][0], fy + f.Verts[v][1],
                        _hot[2], 0.75f * ignite * (1f - consume));
                }
                p.Dot(fx, fy, _hot[1], 0.55f * ignite * (1f - consume));
            }

            // —— 灰屑：每片烧尽后碎成小灰点，缓飘上移，暖灰渐暗 ——
            for (int i = 0; i < _flakes.Length; i++)
            {
                var f = _flakes[i];
                float burnAge = _t - (f.T0 + 0.30f);
                if (burnAge < 0f) continue;
                float k = PxMath.Clamp(1f - burnAge / 0.70f);
                if (k <= 0.02f) continue;
                for (int j = 0; j < _debris[i].Length; j++)
                {
                    var d = _debris[i][j];
                    float lx = f.X + d[0] + d[3] * burnAge + 0.6f * (float)Math.Sin(_t * 5f + j);
                    float ly = f.Y + d[1] - d[2] * burnAge;
                    p.Dot(lx, ly, j % 2 == 0 ? _ashBit : _hot[5], 0.7f * k);
                }
            }

            // —— 余韵：灰屑散净，空中留一点残红 ——
            float rest = 1f - PxMath.Smooth(1.40f, Gone - 0.2f, _t);
            if (rest > 0.03f)
            {
                p.Dot(0f, -20f, _hot[5], 0.55f * rest);
                p.Glow(0f, -20f, 3.2f, _hot[6], 0.18f * rest);
            }

            // 少量上飘火星，错峰脱开
            for (int i = 0; i < 3; i++)
            {
                float age = _t - (0.45f + i * 0.32f);
                if (age < 0f || age > 0.55f) continue;
                float k = PxMath.Clamp(1f - age / 0.55f);
                float ex = -4f + i * 4f;
                p.Dot(ex, -18f - age * 12f, _spark[2], 0.6f * k);
            }
        }
    }
}
