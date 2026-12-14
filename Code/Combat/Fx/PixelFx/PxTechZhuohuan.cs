using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 灼环·Scorch Ring（px-tech-zhuohuan）：Field·落点环火推出。
    /// 现象：一圈火浪从脚下贴地向外推出去，推过的地面被烧黑，推到边缘就散掉；
    /// 环锋是一道正在推进的火墙——同圈有前后推进差、锋缘白热、锋后立刻转暗红，
    /// 半径分瓣有鼓有瘪，留两段缓慢漂移的真缺口；环内留下分瓣啃缺的炭黑灼痕与余烬星点。
    /// 造型全部自绘：火舌走 <see cref="PxFlameBrush"/>，炭痕走 <see cref="PxCharBrush"/>，
    /// 烬屑走 <see cref="PxEmberBrush"/>；不借用任何上游特效的几何或时序。
    /// 224×128、原点 (112,92)、时长 3.9s、30fps、贴地单发。
    /// </summary>
    public sealed class PxTechZhuohuan : IPxEffect
    {
        public const int FrameW = 224;
        public const int FrameH = 128;
        public const int FrameOx = 112;
        public const int FrameOy = 92;
        public const float Duration = 3.9f;
        public const int Fps = 30;

        public static readonly PxEffectMeta Meta = new PxEffectMeta("px-tech-zhuohuan", "灼环·Scorch Ring",
            FrameW, FrameH, FrameOx, FrameOy, Duration, Fps, "ground");

        private const float Sy = 0.30f;
        private const float Charge = 0.28f;
        private const float Spread = 0.95f;
        private const float Reach = 92f;

        private struct TongueSite
        {
            public float A, Off, H, W, Lean;
            public int Seed;
        }

        private struct Ember
        {
            public float X0, Y0, Vx, Vy, B0, Life;
        }

        private readonly uint[] _hot;
        private readonly uint _soot, _charCol, _emberCol;
        private readonly uint[] _spark;
        private readonly List<TongueSite> _sites = new List<TongueSite>();
        private readonly List<Ember> _embers = new List<Ember>();
        private float _t;

        public PxTechZhuohuan(uint[] palette = null, int seed = 6)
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

            var r = new PxMath.Rng(seed * 17 + 3);
            const int N = 64;
            for (int i = 0; i < N; i++)
            {
                float a = (i / (float)N) * PxMath.TAU + r.Range(-0.04f, 0.04f);
                _sites.Add(new TongueSite
                {
                    A = a,
                    Off = r.Range(-4f, 8f),          // 同圈前后推进差
                    H = r.Range(3f, 14f),
                    W = r.Range(1.8f, 2.8f),
                    Lean = (float)Math.Cos(a) * 0.45f,
                    Seed = r.Int(0, 90000)
                });
            }

            // 环锋推过之际陆续甩出的余烬，之后被风带偏、逐颗渐暗
            for (int i = 0; i < 22; i++)
            {
                var rr = new PxMath.Rng(seed * 31 + i * 7);
                _embers.Add(new Ember
                {
                    X0 = rr.Range(-6f, 6f),
                    Y0 = -rr.Range(0f, 3f),
                    Vx = rr.Range(-16f, 16f),
                    Vy = -rr.Range(16f, 38f),
                    B0 = Charge + 0.10f + 0.75f * (i / 21f),
                    Life = rr.Range(0.5f, 0.95f)
                });
            }
        }

        /// <summary>角度分瓣：±10% 鼓瘪叠加细锯齿，轮廓不是正椭圆。</summary>
        private static float Lobe(float a)
        {
            return 1f
                + 0.10f * (PxMath.Noise(a * 2.3f, 11) - 0.5f) * 2f
                + 0.05f * (PxMath.Noise(a * 5.1f, 29) - 0.5f) * 2f;
        }

        /// <summary>角度差（绝对值，0..π）。</summary>
        private static float ADiff(float a, float b)
        {
            float d = Math.Abs(PxMath.Wrap(a - b, PxMath.TAU));
            return Math.Min(d, PxMath.TAU - d);
        }

        /// <summary>当前整体环锋半径。</summary>
        private static float FrontR(float t)
        {
            if (t <= Charge) return 6f;
            float u = PxMath.Clamp((t - Charge) / Spread);
            return 6f + (Reach - 6f) * PxMath.OutCubic(u);
        }

        /// <summary>某半径处被环锋烧到的时刻。</summary>
        private static float ReachedAt(float r)
        {
            if (r <= 6f) return 0f;
            float x = PxMath.Clamp((r - 6f) / (Reach - 6f));
            float u = 1f - (float)Math.Pow(1f - x, 1.0 / 3.0);
            return Charge + Spread * u;
        }

        public void Update(float dt)
        {
            _t += dt;
        }

        /// <summary>背层：烧过的炭痕底 + 后半环火墙。</summary>
        public void DrawBack(PxPainter p)
        {
            Scorch(p);
            RingWall(p, true);
        }

        /// <summary>前层：前半环火墙、甩出的余烬、起势热光。</summary>
        public void Draw(PxPainter p)
        {
            RingWall(p, false);
            Embers(p);

            // 起势：脚底越烧越亮，破势那一下白闪
            if (_t < Charge)
            {
                float k = _t / Charge;
                p.Glow(0f, -3f, 8f + 20f * k, _hot[3], 0.5f * k);
            }
            if (_t >= Charge && _t < Charge + 0.12f)
            {
                float k = 1f - (_t - Charge) / 0.12f;
                p.Ellipse(0f, -1f, 14f * (0.6f + 0.4f * k), 4f, _hot[2]);
                p.Ellipse(0f, -1f, 9f * (0.6f + 0.4f * k), 2.6f, k > 0.5f ? PxColor.White : _hot[1]);
            }
        }

        /// <summary>
        /// 推进的火墙：两段缓慢漂移的真缺口；同圈半径带分瓣与前后差；
        /// 锋缘 1px 白热、锋后 2–3px 立刻转暗红，读成"推过去就熄"。
        /// </summary>
        private void RingWall(PxPainter p, bool back)
        {
            float fr = FrontR(_t);
            float fade = 1f - PxMath.Smooth(Charge + Spread, Charge + Spread + 1.1f, _t);
            if (fade <= 0f) return;

            // 两段缺口中心随推进缓慢漂移
            float g1 = 0.6f + _t * 0.16f;
            float g2 = g1 + PxMath.PI;

            var nz = PxFireLib.NoiseAt(_t);
            foreach (var s in _sites)
            {
                bool half = Math.Sin(s.A) < 0;
                if (half != back) continue;

                if (ADiff(s.A, g1) < 0.22f || ADiff(s.A, g2) < 0.22f) continue;

                float ra = fr * Lobe(s.A) + s.Off;
                float age = _t - ReachedAt(ra);
                if (age < 0f) continue;

                float rx = (float)Math.Cos(s.A) * ra;
                float ry = (float)Math.Sin(s.A) * ra * Sy;

                // 墙身横截：锋缘白热 1px → 次锋橙 → 锋后暗红 → 近炭，后段迅速压暗
                for (int k = 0; k < 4; k++)
                {
                    float rr = ra - k * 1.2f;
                    float x = (float)Math.Cos(s.A) * rr;
                    float y = (float)Math.Sin(s.A) * rr * Sy;
                    uint c = k == 0 ? _hot[0] : k == 1 ? _hot[2] : k == 2 ? _hot[5] : _hot[6];
                    float a = k == 0 ? 0.9f : k == 1 ? 0.7f : 0.4f * (1f - k * 0.2f);
                    p.Blend(x, y, c, a * fade);
                }

                // 墙顶火舌：3–14px，向外倾，随锋推进长高
                float rise = PxMath.OutBack(PxMath.Clamp(age / 0.09f), 2f);
                float h = s.H * rise * fade * (0.85f + 0.15f * nz(3.2f, s.Seed, 0f));
                if (h < 1.6f) continue;
                PxFlameBrush.Tongue(p, rx, ry, h, s.W, s.Lean, s.Seed, _t, _hot, 1f);
            }
        }

        /// <summary>环内灼痕：沿分瓣边界啃缺的炭黑面，余热处冒暗红余烬点，尾段慢慢冷下去。</summary>
        private void Scorch(PxPainter p)
        {
            float fr = FrontR(_t);
            if (fr < 3f) return;
            float settle = 1f - PxMath.Smooth(Charge + Spread + 0.4f, Duration - 0.1f, _t) * 0.5f;

            int x0 = (int)Math.Floor(-fr * 1.1f), x1 = (int)Math.Ceiling(fr * 1.1f);
            int y0 = (int)Math.Floor(-fr * Sy * 1.1f), y1 = (int)Math.Ceiling(fr * Sy * 1.1f);
            for (int y = y0; y <= y1; y++)
            {
                for (int x = x0; x <= x1; x++)
                {
                    float ang = (float)Math.Atan2(y / Sy, x);
                    float d = (float)Math.Sqrt(x * x + (y / Sy) * (y / Sy));
                    float rlim = fr * Lobe(ang) - 2.5f * PxMath.Noise(x * 0.31f, y + 17);
                    if (d > rlim) continue;
                    float age = _t - ReachedAt(d);
                    if (age < 0f) continue;

                    float h = PxMath.Rand(x, y, 517);
                    float heat = PxMath.Clamp(1f - age / 1.25f) * settle;
                    if (heat > 0.35f && h < 0.02f + 0.03f * heat)
                    {
                        p.Px(x, y, heat > 0.6f ? _hot[3] : _hot[4]);
                        continue;
                    }
                    p.Blend(x, y, h < 0.5f ? _charCol : _soot,
                        Math.Min(1f, age * 3f) * (0.5f - (d / Reach) * 0.2f) * settle);
                }
            }

            // 几摊贴地炭痕压在网格之上，沿分瓣边界摆，把烧痕揉成不规则的一摊摊
            for (float rr = 14f; rr < fr - 6f; rr += 15f)
            {
                float age = _t - ReachedAt(rr);
                if (age < 0f) continue;
                for (int i = 0; i < 8; i++)
                {
                    float a = (i / 8f) * PxMath.TAU + rr * 0.13f;
                    float px = (float)Math.Cos(a) * rr * Lobe(a);
                    float py = (float)Math.Sin(a) * rr * Sy;
                    PxCharBrush.Patch(p, px, py, 5.5f, 1.8f, 411 + i * 17 + (int)rr, _soot, _charCol, _emberCol,
                        PxMath.Clamp(1f - age / 1.25f) * settle);
                }
            }
        }

        /// <summary>被环锋卷出的烬屑：向上抛起后受重力回落、被风横向带偏。</summary>
        private void Embers(PxPainter p)
        {
            foreach (var e in _embers)
            {
                float age = _t - e.B0;
                if (age < 0f || age > e.Life) continue;
                float k = 1f - age / e.Life;
                float x, y;
                PxEmberBrush.Fly(e.X0, e.Y0, e.Vx, e.Vy, age, 8f, -12f, out x, out y);
                PxEmberBrush.Ember(p, x, y, k, 1f + 0.6f * k, _spark, 3.5f);
            }
        }
    }
}
