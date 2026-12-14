using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 灰步·Ash Step（px-tech-huibu）：聚光、白闪，挤成光线再收成一点，爆开成暖烬/火星/星芒，脚下贴地环。
    /// 136×96、原点 (68, 80)、时长 1.6s 单发。聚拢/收束/爆发/贴地环几何逐字复用 <see cref="PxBlinkOut"/>，
    /// 奥术冷板换焚风暖橙，烟灰走暖灰槽位不带紫灰；不叠烟团造型。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxTechHuibu : IPxEffect
    {
        public const int FrameW = 136;
        public const int FrameH = 96;
        public const int FrameOx = 68;
        public const int FrameOy = 80;
        public const float Duration = 1.6f;
        public const int Fps = 30;

        public static readonly PxEffectMeta Meta = new PxEffectMeta("px-tech-huibu", "灰步·Ash Step",
            FrameW, FrameH, FrameOx, FrameOy, Duration, Fps, "ground");

        private const float OUT = 0.32f;
        private const float SQUEEZE = 0.12f;
        private const float COLLAPSE = 0.08f;
        private const float POP = OUT + SQUEEZE + COLLAPSE;
        private const int Seed = 11;

        // 无 actor 版沿用上游占位角色的高度/中线几何，仅用于光线与光团定位，不画角色掩膜。
        private const float StandH = 38f;
        private const float MX = 0f;
        private const float MY = -17.1f;

        private readonly uint[] _c;
        private readonly uint[] _cols;
        private readonly PxMath.Rng _r;
        private readonly PxParticles _ps;
        private readonly PxLights _lights = new PxLights();
        private float _t;
        private bool _out, _popped;

        public PxTechHuibu() : this(null, Seed) { }

        public PxTechHuibu(uint[] palette = null, int seed = Seed)
        {
            var pal = palette ?? new[]
            {
                PxColor.Hex("#241A12"), PxColor.Hex("#6B3A18"), PxColor.Hex("#B5652A"), PxColor.Hex("#E89A3C"),
                PxColor.Hex("#F5C06A"), PxColor.Hex("#FBE7C4"), PxColor.Hex("#FFE26B"), PxColor.White
            };
            _c = PxColor.Fit(pal, 8);
            _r = new PxMath.Rng(seed);
            uint[] sparks = { PxColor.White, _c[6], _c[5], _c[4] };
            _ps = new PxParticles(seed, x => 0f, sparks);
            _cols = new[] { PxColor.White, _c[6], _c[6], _c[5], _c[4] };
        }

        public void Update(float dt)
        {
            _t += dt;
            var R = _r;
            uint[] C = _c;
            // 聚拢：光线汇入中线
            if (_t < OUT - 0.04f && R.Chance(0.7f))
            {
                float a = R.Range(0f, PxMath.TAU);
                float D = R.Range(22f, 44f);
                float T = R.Range(0.12f, 0.18f);
                float v = (D * 3f) / ((float)Math.Exp(3f * T) - 1f);
                float x = MX + (float)Math.Cos(a) * D;
                float y = Math.Min(-2f, MY + (float)Math.Sin(a) * D);
                float l = (float)Math.Sqrt((x - MX) * (x - MX) + (y - MY) * (y - MY));
                if (l <= 0.0001f) l = 1f;
                _ps.Spawn(PxKind.Streak, x, y, ((MX - x) / l) * v, ((MY - y) / l) * v, T,
                    R.Chance(0.5f) ? C[6] : C[5]);
            }
            if (!_out && _t >= OUT)
            {
                _out = true;
                _lights.Add(MX, MY - 6f, 54f, C[5], 0.9f, 0.3f);
                _lights.Add(MX, MY, 26f, PxColor.White, 0.8f, 0.1f);
            }
            if (!_popped && _t >= POP)
            {
                _popped = true;
                _lights.Add(MX, MY - 6f, 58f, C[5], 0.9f, 0.35f);
                _lights.Add(MX, MY, 24f, PxColor.White, 0.9f, 0.08f);
                // 光线爆开：碎屑沿竖带飞散，火星与星芒散射
                for (int i = 0; i < 110; i++)
                {
                    float y = -StandH + R.Range(2f, StandH - 2);
                    float s = R.Sign();
                    _ps.Spawn(PxKind.Ember, MX + R.Range(-1f, 1f), y,
                        s * R.Range(25f, 105f), R.Range(-70f, 10f), R.Range(0.5f, 0.95f),
                        R.Pick(_cols), R.Chance(0.3f) ? 2f : 1f);
                }
                for (int i = 0; i < 18; i++)
                {
                    float a = R.Range(0f, PxMath.TAU);
                    float sp = R.Range(80f, 240f);
                    _ps.Spawn(PxKind.Spark, MX, MY, (float)Math.Cos(a) * sp, (float)Math.Sin(a) * sp - 40f,
                        R.Range(0.2f, 0.5f));
                }
                for (int i = 0; i < 14; i++)
                {
                    float a = R.Range(0f, PxMath.TAU);
                    float sp = R.Range(20f, 110f);
                    _ps.Spawn(i % 2 != 0 ? PxKind.Star : PxKind.Mote, MX, MY,
                        (float)Math.Cos(a) * sp, (float)Math.Sin(a) * sp * 0.8f - 20f,
                        R.Range(0.4f, 0.9f), R.Pick(new[] { PxColor.White, C[6], C[5] }), R.Range(0.8f, 1.8f));
                }
            }
            _ps.Update(dt);
            _lights.Update(dt);
        }

        public void DrawBack(PxPainter p)
        {
            uint[] C = _c;
            float k = (_t - POP) / 0.5f;
            if (k >= 0f && k < 1f)
                PxSim.Band(p, 0f, 0f, 4f + 30f * PxMath.OutCubic(k), 0.2f, Math.Max(1f, 3f * (1f - k)),
                    1.15f - k, new[] { C[3], C[5], C[6], PxColor.White }, g => (float)Math.Sin(g) < 0f, k < 0.25f);
            if (_t < POP + 0.3f)
                p.Glow(0f, -1f, 26f, C[5], 0.3f * (_t < OUT ? _t / OUT : 1f - PxMath.Clamp((_t - POP) / 0.3f)));
        }

        public void Draw(PxPainter p)
        {
            uint[] C = _c;
            if (_t < OUT)
            {
                // 无 actor 版：身体点亮/轮廓相位不画，仅留中心渐亮的光团
                float k = _t / OUT;
                p.Glow(MX, MY, 30f, C[5], 0.5f * k);
            }
            else if (_t < OUT + 0.05f)
            {
                p.Glow(MX, MY, 40f, C[5], 0.8f);
            }
            else if (_t < OUT + SQUEEZE)
            {
                p.Glow(MX, MY, 34f, C[5], 0.8f);
            }
            else if (_t < POP)
            {
                // 光线收成一点
                float q = (_t - OUT - SQUEEZE) / COLLAPSE;
                float hh = (StandH / 2f + 2f) * (1f - PxMath.InQuad(q));
                for (float y = -hh - 3f; y <= hh + 3f; y++)
                    p.Dot(MX, MY + y, Math.Abs(y) < hh ? PxColor.White : C[6], Math.Abs(y) < hh ? 1f : 0.7f);
                if (hh > 4f)
                    for (float y = -hh * 0.7f; y <= hh * 0.7f; y++)
                    {
                        p.Dot(MX - 1f, MY + y, C[5], 0.6f);
                        p.Dot(MX + 1f, MY + y, C[5], 0.6f);
                    }
                p.Glow(MX, MY, 30f, C[5], 0.9f);
                p.Glow(MX, MY, 8f, PxColor.White, 0.5f);
            }

            if (_t >= POP && _t < POP + 0.22f)
            {
                float q = (_t - POP) / 0.22f;
                PxSim.Flare(p, MX, MY, 22f * (float)Math.Pow(1f - q, 1.5f) + 2f, 1f - q, C);
                if (q < 0.3f) p.Circle(MX, MY, 4f * (1f - q / 0.3f) + 1f, PxColor.White);
            }
            float k2 = (_t - POP) / 0.5f;
            if (k2 >= 0f && k2 < 1f)
                PxSim.Band(p, 0f, 0f, 4f + 30f * PxMath.OutCubic(k2), 0.2f, Math.Max(1f, 3f * (1f - k2)),
                    1.15f - k2, new[] { C[3], C[5], C[6], PxColor.White }, g => (float)Math.Sin(g) >= 0f, k2 < 0.25f);
            if (_t > POP && _t < POP + 0.3f)
                PxSim.Sparkle(p, MX, MY - 1f, 3f, C[6], C[5], 0.3f * (1f - (_t - POP) / 0.3f));

            _ps.Draw(p);
            _lights.Draw(p);
        }
    }
}
