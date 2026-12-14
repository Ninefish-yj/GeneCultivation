using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 焚天火沼·Ember Mire（px-tech-huozhao）：Field·落点焦土翻涌。
    /// 现象：落点地面灼裂成缝，缝里翻出贴地的火沼；池心几簇高舌慢呼吸，
    /// 池缘一圈低舌快舔，中间过渡翻卷亮纹，池底明暗炭斑交错、放射裂缝透暗红。
    /// 造型全部自绘：焦土走 <see cref="PxCharBrush"/>，火舌走 <see cref="PxFlameBrush"/>，
    /// 烬屑走 <see cref="PxEmberBrush"/>；不画六边形网格、规则圆盘或蜂窝。
    /// 184×104、原点 (92,86)、时长 2.5s、30fps、贴地单发。
    /// </summary>
    public sealed class PxTechHuozhao : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta("px-tech-huozhao", "焚天火沼·Ember Mire",
            184, 104, 92, 86, 2.5f, 30, "ground");

        private const float Sy = 0.38f;
        private const float Charge = 0.25f;
        private const float Spread = 0.45f;
        private const float Fall = 1.90f;
        private const float Gone = 2.50f;
        private const float Rx = 48f;
        private const float Ry = 20f;

        private struct Tongue
        {
            public float A, X, Y, H, W, Phase;
            public int Seed;
            public int Tier;   // 0 里层高舌 / 1 过渡亮纹 / 2 外缘低舌
        }

        private struct Ember
        {
            public float X0, Y0, Vx, Vy, B0, Life;
        }

        private readonly uint[] _hot;
        private readonly uint _soot, _charCol, _emberCol;
        private readonly uint[] _spark;
        private readonly List<Tongue> _tongues = new List<Tongue>();
        private readonly List<Ember> _embers = new List<Ember>();
        private float _t;

        public PxTechHuozhao(uint[] palette = null, int seed = 7)
        {
            var pal = palette ?? new[]
            {
                PxColor.White, PxColor.Hex("#FFE8C0"), PxColor.Hex("#FFB05A"),
                PxColor.Hex("#FF7A2A"), PxColor.Hex("#C83E12"), PxColor.Hex("#8F2B10"),
                PxColor.Hex("#3A1008")
            };
            _hot = PxColor.Fit(pal, 7);
            _soot = PxColor.Hex("#2A1A12");
            _charCol = PxColor.Hex("#170B06");
            _emberCol = PxColor.Hex("#B03A10");
            _spark = new[]
            {
                PxColor.Hex("#FFF3A6"), PxColor.Hex("#FFE26B"),
                PxColor.Hex("#FF8A2A"), PxColor.Hex("#F2561D")
            };

            var r = new PxMath.Rng(seed * 19 + 7);

            // 里层：池心 4 簇高舌，慢呼吸
            for (int i = 0; i < 4; i++)
            {
                float a = (i / 4f) * PxMath.TAU + r.Range(-0.4f, 0.4f);
                float q = r.Range(0.15f, 0.45f);
                _tongues.Add(new Tongue
                {
                    A = a,
                    X = (float)Math.Cos(a) * Rx * q,
                    Y = (float)Math.Sin(a) * Ry * Sy * r.Range(0.3f, 1f),
                    H = r.Range(14f, 20f),
                    W = r.Range(2.8f, 3.8f),
                    Phase = r.Range(0f, PxMath.TAU),
                    Seed = r.Int(0, 90000),
                    Tier = 0
                });
            }
            // 过渡层：中层翻卷亮纹短舌
            for (int i = 0; i < 8; i++)
            {
                float a = (i / 8f) * PxMath.TAU + r.Range(-0.2f, 0.2f);
                float q = r.Range(0.55f, 0.75f);
                _tongues.Add(new Tongue
                {
                    A = a,
                    X = (float)Math.Cos(a) * Rx * q,
                    Y = (float)Math.Sin(a) * Ry * Sy,
                    H = r.Range(5f, 8f),
                    W = r.Range(2.2f, 2.8f),
                    Phase = r.Range(0f, PxMath.TAU),
                    Seed = r.Int(0, 90000),
                    Tier = 1
                });
            }
            // 外层：池缘一圈低舌，快速舔动
            for (int i = 0; i < 16; i++)
            {
                float a = (i / 16f) * PxMath.TAU + r.Range(-0.14f, 0.14f);
                float q = r.Range(0.85f, 1f);
                _tongues.Add(new Tongue
                {
                    A = a,
                    X = (float)Math.Cos(a) * Rx * q,
                    Y = (float)Math.Sin(a) * Ry * Sy,
                    H = r.Range(4f, 7f),
                    W = r.Range(2.0f, 2.8f),
                    Phase = r.Range(0f, PxMath.TAU),
                    Seed = r.Int(0, 90000),
                    Tier = 2
                });
            }

            for (int i = 0; i < 10; i++)
            {
                var rr = new PxMath.Rng(seed * 29 + i * 5);
                _embers.Add(new Ember
                {
                    X0 = rr.Range(-16f, 16f),
                    Y0 = -rr.Range(0f, 3f),
                    Vx = rr.Range(-12f, 12f),
                    Vy = -rr.Range(20f, 44f),
                    B0 = Charge + 0.25f + 1.3f * (i / 9f),
                    Life = rr.Range(0.45f, 0.85f)
                });
            }
        }

        private static float Active(float t)
        {
            if (t < Charge) return 0f;
            float open = PxMath.OutCubic(PxMath.Clamp((t - Charge) / Spread));
            float fade = 1f - PxMath.Smooth(Fall, Gone, t);
            return open * fade;
        }

        public void Update(float dt)
        {
            _t += dt;
        }

        /// <summary>背层：瓣状焦土池底（明暗斑交错）+ 放射裂缝 + 后半圈外缘低舌。</summary>
        public void DrawBack(PxPainter p)
        {
            if (_t < Charge)
            {
                float k = _t / Charge;
                // 首帧即有一层暗红底光 + 弱火星，不留空帧
                p.Glow(0f, -2f, 10f, _hot[4], 0.12f + 0.18f * k);
                p.Dot(0f, -1f, _hot[3], 0.4f);
                if (k > 0.25f)
                    PxCharBrush.Cracks(p, 0f, 0f, Rx * 0.7f, Ry * Sy, 91, _emberCol, 5, 0.35f * k);
                return;
            }
            float active = Active(_t);
            if (active <= 0f) return;

            // 瓣状池底：几摊错位炭斑叠成不规则池子，明暗斑交错
            PxCharBrush.Patch(p, -6f, 1f, Rx * 0.72f, Ry * Sy * 1.5f, 313,
                _soot, _charCol, _emberCol, 0.7f * active);
            PxCharBrush.Patch(p, 8f, -1f, Rx * 0.62f, Ry * Sy * 1.3f, 419,
                _soot, _charCol, _emberCol, 0.6f * active);

            // 池底明暗斑驳：灼亮处与冷炭处交错
            for (int y = (int)(-Ry * Sy); y <= (int)(Ry * Sy); y += 2)
            {
                for (int x = (int)-Rx; x <= (int)Rx; x += 2)
                {
                    float q = (x * x) / (Rx * Rx) + (y * y) / (Ry * Ry * Sy * Sy);
                    if (q > 1f) continue;
                    float h = PxMath.Rand(x, y, 713);
                    uint c = h < 0.30f ? _charCol : h < 0.58f ? _soot : _emberCol;
                    p.Blend(x, y, c, 0.5f * active * (1f - q * 0.4f));
                }
            }

            // 放射裂缝：池心向外 5 条不规则裂纹，缝里透亮暗红，全程可见
            PxCharBrush.Cracks(p, 0f, 0f, Rx * 0.92f, Ry * Sy, 91, _hot[4], 5, 0.85f * active);
            PxCharBrush.Cracks(p, 4f, 1f, Rx * 0.6f, Ry * Sy, 137, _hot[4], 3, 0.7f * active);

            foreach (var s in _tongues)
            {
                if (s.Tier != 2) continue;
                if (Math.Sin(s.A) >= 0f) continue;
                DrawTongue(p, s, active);
            }
        }

        /// <summary>前层：过渡亮纹、里层高舌、前半圈外缘低舌、烬屑。</summary>
        public void Draw(PxPainter p)
        {
            if (_t < Charge)
            {
                p.Dot(0f, -1f, _hot[2], 0.35f);
                return;
            }
            float active = Active(_t);
            if (active <= 0f) return;

            // 沼面翻卷亮纹：里层慢转的斑 + 中层快碎火
            var nz = PxFireLib.NoiseAt(_t);
            for (int i = 0; i < 22; i++)
            {
                float a = (i / 22f) * PxMath.TAU + _t * (i % 2 == 0 ? 0.5f : 1.6f);
                float rr = Rx * (0.25f + 0.6f * PxMath.Rand(i, 9, 3));
                float x = (float)Math.Cos(a) * rr;
                float y = (float)Math.Sin(a) * Ry * Sy * 0.8f;
                float h = 0.5f + 0.5f * nz(2f, i + 3, 0f);
                p.Dot(x, y, h > 0.6f ? _hot[4] : _hot[3], 0.55f * active * h);
                if (h > 0.72f) p.Dot(x + 1f, y, _hot[2], 0.35f * active);
            }

            foreach (var s in _tongues)
            {
                if (s.Tier != 2) continue;
                if (Math.Sin(s.A) < 0f) continue;
                DrawTongue(p, s, active);
            }
            foreach (var s in _tongues)
            {
                if (s.Tier != 1) continue;
                DrawTongue(p, s, active);
            }
            foreach (var s in _tongues)
            {
                if (s.Tier != 0) continue;
                DrawTongue(p, s, active);
            }

            // 烬屑：从沼面蹦起，上浮后被风带偏
            foreach (var e in _embers)
            {
                float age = _t - e.B0;
                if (age < 0f || age > e.Life) continue;
                float k = 1f - age / e.Life;
                float x, y;
                PxEmberBrush.Fly(e.X0, e.Y0, e.Vx, e.Vy, age, 8f, -10f, out x, out y);
                PxEmberBrush.Ember(p, x, y, k, 1f + 0.6f * k, _spark, 3f);
            }

            PxFireLib.FloorLight(p, 0f, -2f, Rx * 0.9f, Ry, _hot[3], 0.26f * active);
        }

        /// <summary>
        /// 一簇沼火：里层慢呼吸涨收，过渡层中频翻卷，外缘快频抖动；起势快冒、末段随 active 收住。
        /// </summary>
        private void DrawTongue(PxPainter p, Tongue s, float active)
        {
            float rise = PxMath.OutBack(PxMath.Clamp((_t - Charge) / 0.12f), 2f);
            float beat = s.Tier == 0
                ? 0.78f + 0.22f * (float)Math.Sin(_t * (PxMath.TAU / 1.3f) + s.Phase)
                : s.Tier == 1
                    ? 0.72f + 0.28f * PxMath.Noise(_t * 5.5f + s.Phase, s.Seed)
                    : 0.70f + 0.30f * PxMath.Noise(_t * 9f + s.Phase, s.Seed);
            float h = s.H * rise * active * beat;
            if (h < 1.6f) return;
            PxFlameBrush.Tongue(p, s.X, s.Y, h, s.W, 0.15f, s.Seed, _t, _hot, s.Tier == 0 ? 1.5f : 1f);
        }
    }
}
