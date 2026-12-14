using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 涅槃归位·Nirvana Rebirth（px-tech-niepan）：天光收束、羽翼展合、光环/射线/余烬粒子几何、
    /// 时序、4.8s 帧结构逐字复刻 <see cref="PxResurrection"/>，只把圣光金板换成暖金白火板。无自绘图元逻辑。
    /// 光自天倾洒，光翼展开、光环成形，一记振翅后羽翼散作羽毛。
    /// 192×160、原点 (96,140)、时长 4.8s 一次性、地面背景。
    /// 上游此处含 actor 骨骼、身体去色/回色、轮廓受光与贴地碎光层；本移植仅画特效层（光柱、光池、光翼、光环、散羽、光粒），人物层未移植。
    /// 贴地亮线改编自 Sprite Fusion 开源治愈特效（MIT，Copyright (c) 2026 Hugo Duprez）。
    /// 改编自 pixelfx（MIT，Copyright (c) 2026 Patch、Copyright (c) 2026 Hugo Duprez）。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxTechNiepan : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta("px-tech-niepan", "涅槃归位·Nirvana Rebirth", 192, 160, 96, 140, 4.8f, 30, "ground");

        private const float Top = -140f;
        private const float Pour = 0.34f;
        private const float Cl0 = 0.5f;
        private const float Cl1 = 1.15f;
        private const float W0 = 1.1f;
        private const float H0 = 1.24f;
        private const float H1 = 1.5f;
        private const float B0 = 1.95f;
        private const float B1 = 2.25f;
        private const float B2 = 2.37f;
        private const float B3 = 2.8f;
        private const float Sc = 2.95f;
        private const float Hx = 0f;
        private const float Hy = -47f;
        private const float Hrx = 9.5f;
        private const float Hry = 2.6f;

        private static readonly float[] Shoulder = { 4f, -20f };
        private static readonly float[][] ArmOpen =
        {
            new[] { 0f, 0f }, new[] { 7f, -9f }, new[] { 15f, -19f }, new[] { 20f, -27f }
        };
        private static readonly float[][] ArmFold =
        {
            new[] { 0f, 0f }, new[] { 2f, -2f }, new[] { 3f, -3f }, new[] { 4f, -3f }
        };
        private static readonly float[][] Quills =
        {
            new[] { 0.14f, 1.35f, 11f, 2.6f, 1 }, new[] { 0.26f, 1.12f, 14f, 2.8f, 1 },
            new[] { 0.38f, 0.88f, 17f, 3f, 1 }, new[] { 0.5f, 0.62f, 19f, 3.1f, 1 },
            new[] { 0.62f, 0.35f, 21f, 3.2f, 1 }, new[] { 0.72f, 0.08f, 23f, 3.3f, 1 },
            new[] { 0.8f, -0.2f, 26f, 3.4f, 0 }, new[] { 0.85f, -0.45f, 29f, 3.5f, 0 },
            new[] { 0.9f, -0.72f, 31f, 3.6f, 0 }, new[] { 0.95f, -1f, 30f, 3.6f, 0 },
            new[] { 1f, -1.3f, 26f, 3.4f, 0 },
            new[] { 0.22f, 1.2f, 7f, 2.2f, 2 }, new[] { 0.34f, 0.98f, 8f, 2.3f, 2 },
            new[] { 0.46f, 0.75f, 9f, 2.4f, 2 }, new[] { 0.58f, 0.5f, 10f, 2.5f, 2 },
            new[] { 0.7f, 0.22f, 10f, 2.5f, 2 }, new[] { 0.81f, -0.1f, 11f, 2.6f, 2 },
            new[] { 0.92f, -0.5f, 11f, 2.6f, 2 }
        };
        private static readonly float[] Flex = { 1f, 0.5f, 0.3f };

        private sealed class Ray { public float O, W, B, F, Ph; }
        private sealed class Mote { public float Q, Y, V, Amp, Ph, F; }
        private sealed class Quill
        {
            public float S, Ang, Len, Wid, Fold, Open;
            public int Kind;
            public float[] Off = new float[2];
            public bool[] Gone = new bool[2];
        }
        private sealed class WingFeather
        {
            public int I;
            public Quill Q;
            public float X, Y, Ang, Len, Wid, A, Hot;
        }

        private readonly uint[] _c;
        private readonly uint[] _wing;
        private readonly PxMath.Rng _r;
        private readonly PxParticles _ps;
        private readonly PxLights _lights;
        private readonly PxHolyLib.Feathers _loose;
        private readonly List<Ray> _rays = new List<Ray>();
        private readonly List<Ray> _cores = new List<Ray>();
        private readonly List<Mote> _motes = new List<Mote>();
        private readonly List<Quill> _quills = new List<Quill>();
        private readonly float[] _profile = new float[121];
        private float _t;
        private bool _poured, _flashed, _formed, _beaten;

        public PxTechNiepan(uint[] palette = null, int seed = 5)
        {
            _c = PxColor.Fit(palette ?? new[]
            {
                PxColor.Hex("#2A180E"), PxColor.Hex("#6E3A18"), PxColor.Hex("#B86A28"), PxColor.Hex("#E89A3C"),
                PxColor.Hex("#FFC06A"), PxColor.Hex("#FFE8B8"), PxColor.Hex("#FFF3D8"), PxColor.White
            }, 8);
            _wing = new[] { _c[2], _c[3], _c[4], _c[5], _c[6], PxColor.White };
            _r = new PxMath.Rng(seed);
            _ps = new PxParticles(seed, x => 0f, new[] { PxColor.White, _c[6], _c[5], _c[3] }, _c[4]);
            _lights = new PxLights();
            _loose = new PxHolyLib.Feathers(_r, 0f);

            for (int i = 0; i < 6; i++)
                _rays.Add(new Ray
                {
                    O = -0.75f + i * 0.3f + _r.Range(-0.08f, 0.08f), W = _r.Range(0.1f, 0.2f),
                    B = _r.Range(0.55f, 1f), F = _r.Range(1.5f, 3.5f), Ph = _r.Range(0f, PxMath.TAU)
                });
            foreach (var r in _rays) if (_cores.Count < 2) _cores.Add(r);
            _cores.Sort((a, b) => b.B.CompareTo(a.B));
            for (int i = 0; i < 34; i++)
                _motes.Add(new Mote
                {
                    Q = _r.Range(-1f, 1f), Y = _r.Range(0f, 1f), V = _r.Range(4f, 11f),
                    Amp = _r.Range(0.6f, 2.4f), Ph = _r.Range(0f, PxMath.TAU), F = _r.Range(0.6f, 1.4f)
                });

            float[] reach = new float[Quills.Length];
            for (int i = 0; i < Quills.Length; i++)
            {
                float[] b = Along(ArmOpen, Quills[i][0]);
                reach[i] = (float)Math.Sqrt((b[0] + (float)Math.Cos(Quills[i][1]) * Quills[i][2]) * (b[0] + (float)Math.Cos(Quills[i][1]) * Quills[i][2])
                    + (b[1] + (float)Math.Sin(Quills[i][1]) * Quills[i][2]) * (b[1] + (float)Math.Sin(Quills[i][1]) * Quills[i][2]));
            }
            float far = 0f;
            foreach (float v in reach) far = Math.Max(far, v);
            for (int i = 0; i < Quills.Length; i++)
            {
                var q = Quills[i];
                var quill = new Quill
                {
                    S = q[0], Ang = q[1], Len = q[2], Wid = q[3], Kind = (int)q[4],
                    Fold = 1.45f + (i % 6) * 0.04f,
                    Open = q[4] == 0 ? 0.06f + (q[0] - 0.8f) * 0.45f : q[4] == 1 ? q[0] * 0.06f : 0.03f + q[0] * 0.05f
                };
                quill.Off[0] = Sc + (1f - reach[i] / far) * 0.2f + _r.Range(0f, 0.04f);
                quill.Off[1] = Sc + (1f - reach[i] / far) * 0.2f + _r.Range(0f, 0.04f);
                _quills.Add(quill);
            }
        }

        private static float[] Along(float[][] pts, float s)
        {
            float L = 0f;
            var seg = new float[pts.Length - 1];
            for (int i = 1; i < pts.Length; i++)
            {
                float dx = pts[i][0] - pts[i - 1][0], dy = pts[i][1] - pts[i - 1][1];
                seg[i - 1] = (float)Math.Sqrt(dx * dx + dy * dy);
                L += seg[i - 1];
            }
            float d = s * L;
            for (int i = 0; i < seg.Length; i++)
            {
                if (d <= seg[i] || i == seg.Length - 1)
                {
                    float f = seg[i] == 0f ? 0f : PxMath.Clamp(d / seg[i]);
                    return new[] { PxMath.Lerp(pts[i][0], pts[i + 1][0], f), PxMath.Lerp(pts[i][1], pts[i + 1][1], f) };
                }
                d -= seg[i];
            }
            return pts[pts.Length - 1];
        }

        private float Beat(float t)
        {
            if (t < B0) return 0f;
            if (t < B1) return -0.34f * PxHolyLib.InOutSine(PxMath.Seg(t, B0, B1));
            if (t < B2) return PxMath.Lerp(-0.34f, 0.66f, PxMath.InQuad(PxMath.Seg(t, B1, B2)));
            return 0.66f * (1f - PxMath.OutBack(PxMath.Seg(t, B2, B3), 1.3f));
        }

        private (List<WingFeather> Out, float[][] Arm) Wing(float tt, int side)
        {
            float oa = PxMath.OutBack(PxMath.Seg(tt, W0, W0 + 0.4f), 1.6f);
            float rot = Beat(tt);
            float om = (Beat(tt) - Beat(tt - 0.03f)) / 0.03f;
            var arm = new float[ArmFold.Length][];
            for (int i = 0; i < ArmFold.Length; i++)
                arm[i] = new[] { PxMath.Lerp(ArmFold[i][0], ArmOpen[i][0], oa), PxMath.Lerp(ArmFold[i][1], ArmOpen[i][1], oa) };
            float cr = (float)Math.Cos(rot), sr = (float)Math.Sin(rot);
            float[] Place(float[] pt) => new[]
            {
                side * (Shoulder[0] + pt[0] * cr - pt[1] * sr),
                Shoulder[1] + pt[0] * sr + pt[1] * cr
            };
            float a0 = PxMath.Smooth(W0, W0 + 0.1f, tt);
            var outp = new List<WingFeather>();
            foreach (var q in _quills)
            {
                if (tt >= q.Off[side > 0 ? 0 : 1] + 0.05f) continue;
                float of = PxMath.OutBack(PxMath.Seg(tt, W0 + q.Open, W0 + q.Open + 0.42f), 2f);
                var bp = Place(Along(arm, q.S));
                float ang = PxMath.Lerp(q.Fold, q.Ang, of) + rot - PxMath.Clamp(om * 0.045f * Flex[q.Kind], -0.5f, 0.5f);
                outp.Add(new WingFeather
                {
                    I = _quills.IndexOf(q), Q = q, X = bp[0], Y = bp[1],
                    Ang = side > 0 ? ang : (float)Math.PI - ang,
                    Len = q.Len * PxMath.Lerp(0.3f, 1f, of), Wid = q.Wid, A = a0,
                    Hot = tt < W0 + q.Open + 0.07f || tt >= q.Off[side > 0 ? 0 : 1] ? 1f : 0f
                });
            }
            return (outp, arm);
        }

        private void DrawWing(PxPainter p, int side)
        {
            var (outp, arm) = Wing(_t, side);
            if (outp.Count == 0) return;
            var order = new List<WingFeather>(outp);
            order.Sort((a, b) => b.Q.Ang.CompareTo(a.Q.Ang));
            foreach (var f in order) if (f.Q.Kind != 2) PxHolyLib.Feather(p, f.X, f.Y, f.Ang, f.Len, f.Wid, _wing, f.A, side, f.Hot);
            foreach (var f in order) if (f.Q.Kind == 2) PxHolyLib.Feather(p, f.X, f.Y, f.Ang, f.Len, f.Wid, _wing, f.A, side, f.Hot);

            float k = outp.Count / (float)_quills.Count;
            if (k > 0.5f)
            {
                for (int i = 1; i < arm.Length; i++)
                    p.Line(arm[i - 1][0], arm[i - 1][1] + 1f, arm[i][0], arm[i][1] + 1f, _c[5], outp[0].A);
                for (int i = 1; i < arm.Length; i++)
                    p.Line(arm[i - 1][0], arm[i - 1][1], arm[i][0], arm[i][1], PxColor.White, outp[0].A);
            }
            p.Glow(side * 28f, -36f, 38f, _c[4], 0.26f * outp[0].A * k);
            float g = PxMath.Fract((_t - W0 - 0.45f) * 1.3f);
            if (k > 0.9f && _t > W0 + 0.45f && g < 0.8f)
            {
                var gp = Along(arm, g / 0.8f);
                PxSim.Sparkle(p, gp[0], gp[1], 2f + (float)Math.Sin((g / 0.8f) * (float)Math.PI) * 2f, PxColor.White, _c[6], 0.4f);
            }
            p.GlowLine(arm[0][0], arm[0][1], arm[3][0], arm[3][1], 7f, _c[5], 0.25f * outp[0].A * k);
        }

        private float ShaftK(float tt)
        {
            return PxMath.Smooth(0f, 0.12f, tt) * (1f - PxMath.Smooth(3.0f, 3.75f, tt));
        }

        private float ShaftW(float tt)
        {
            return PxMath.Lerp(0.4f, 1f, PxMath.OutCubic(PxMath.Seg(tt, 0f, 0.6f)))
                * PxMath.Lerp(1f, 0.12f, PxMath.InCubic(PxMath.Seg(tt, 2.9f, 3.6f)));
        }

        private float HalfW(float y, float tt)
        {
            return PxMath.Lerp(8f, 25f, (y - Top) / -Top) * ShaftW(tt);
        }

        private void Shaft(PxPainter p)
        {
            float k = ShaftK(_t);
            if (k <= 0f) return;
            for (int i = 0; i < _profile.Length; i++)
            {
                float q = (i - 60f) / 40f, I = 0f;
                foreach (var r in _rays)
                {
                    float d = (q - r.O) / r.W;
                    I += r.B * (float)Math.Exp(-d * d) * (0.72f + 0.28f * (float)Math.Sin(_t * r.F + r.Ph));
                }
                _profile[i] = (I * 0.6f + 0.35f * Math.Max(0f, 1f - q * q)) * PxMath.Smooth(1.25f, 0.7f, Math.Abs(q));
            }
            float front = PxMath.Lerp(Top, 1f, PxMath.InQuad(PxMath.Seg(_t, 0f, Pour)));
            float w0 = HalfW(0f, _t) * 1.3f;
            p.Each(-w0 - 1f, Top, w0 + 1f, Math.Min(front, 0.5f), (x, y, sx, sy) =>
            {
                float w = HalfW(y, _t), q = x / w;
                if (q < -1.5f || q > 1.5f) return;
                int idx = Math.Max(0, Math.Min(120, (int)Math.Round(q * 40f) + 60));
                float I = _profile[idx] * k * (0.75f + 0.25f * PxMath.Smooth(Top, 0f, y)) * PxMath.Smooth(front, front - 10f, y);
                if (I <= 0.01f) return;
                p.BlendPx(sx, sy, _c[6], I * 0.24f);
                p.Add(sx, sy, _c[4], I * 0.3f);
            });
            foreach (var r in _cores)
            {
                float sh = 0.75f + 0.25f * (float)Math.Sin(_t * r.F + r.Ph);
                for (float y = Top; y < Math.Min(front, 0f); y++)
                {
                    float pulse = 0.5f + 0.5f * (float)Math.Sin(y * 0.13f - _t * 11f + r.Ph);
                    p.Dot(r.O * HalfW(y, _t), y, pulse > 0.8f ? PxColor.White : _c[6],
                        k * sh * (0.15f + 0.55f * pulse) * PxMath.Smooth(front, front - 10f, y));
                }
            }
            if (_t < Pour + 0.05f && front > Top + 14f)
            {
                float fy = Math.Min(front, 0f);
                p.Glow(0f, fy, 14f, _c[5], 0.7f * k);
                for (int dy = -6; dy <= 0; dy++) p.Dot(0f, fy + dy, dy > -3 ? PxColor.White : _c[6], 1f + dy / 7f);
            }
            foreach (var m in _motes)
            {
                float y = Top + ((((m.Y * -Top + _t * m.V) % -Top) + -Top) % -Top);
                if (y > front) continue;
                float w = HalfW(y, _t), x = m.Q * w + (float)Math.Sin(_t * m.F + m.Ph) * m.Amp;
                int mi = Math.Max(0, Math.Min(120, (int)Math.Round((x / w) * 40f) + 60));
                float I = _profile[mi] * k;
                if (I < 0.25f) continue;
                p.Dot(x, y, I > 0.75f ? PxColor.White : I > 0.5f ? _c[6] : _c[5], Math.Min(1f, I * 1.4f));
                p.Light(x, y, _c[5], I * 0.5f);
            }
        }

        private void Pool(PxPainter p, bool back)
        {
            float k = ShaftK(_t) * PxMath.Smooth(Pour - 0.05f, Pour + 0.1f, _t);
            float w = HalfW(0f, _t) * 1.25f;
            if (k <= 0f) return;
            if (back) { p.Glow(0f, -2f, w * 1.6f, _c[4], 0.3f * k); return; }
            for (int y = 0; y <= 3; y++)
                for (int x = (int)Math.Floor(-w); x <= w; x++)
                {
                    float u = (float)Math.Sqrt((x / w) * (x / w) + (y / 4f) * (y / 4f));
                    if (u >= 1f) continue;
                    float a = k * (y == 0 ? (float)Math.Sqrt(1f - u) * 1.2f : (1f - u) * 0.9f);
                    p.Dot(x, y, u < 0.3f ? (y != 0 ? _c[5] : PxColor.White) : u < 0.6f ? _c[5] : u < 0.85f ? _c[4] : _c[3], a);
                }
        }

        private void Halo(PxPainter p)
        {
            float form = PxMath.OutCubic(PxMath.Seg(_t, H0, H1)), k = 1f - PxMath.Smooth(3.35f, 3.9f, _t);
            if (form <= 0f || k <= 0f) return;
            bool white = _t >= H1 && _t < H1 + 0.06f;
            float gl = (_t - H1) * 4.2f + (float)Math.PI / 2f;
            int n = 96;
            for (int j = 0; j < n; j++)
            {
                float g = (j / (float)n) * PxMath.TAU;
                float fromFront = Math.Abs(PxMath.Wrap(g - (float)Math.PI / 2f + (float)Math.PI, PxMath.TAU) - (float)Math.PI);
                if (fromFront > form * (float)Math.PI + 0.02f) continue;
                float x = Hx + (float)Math.Cos(g) * Hrx * (0.9f + 0.1f * form);
                float y = Hy + (float)Math.Sin(g) * Hry;
                bool near = Math.Sin(g) >= 0f;
                float dg = Math.Abs(PxMath.Wrap(g - gl + (float)Math.PI, PxMath.TAU) - (float)Math.PI);
                bool hot = white || dg < 0.22f || fromFront > form * (float)Math.PI - 0.3f;
                if (near)
                {
                    p.Dot(x, y, hot ? PxColor.White : _c[6], k);
                    p.Dot(x, y + 1f, hot ? _c[6] : _c[4], k);
                }
                else p.Dot(x, y, hot ? _c[6] : _c[5], k * 0.9f);
            }
            p.Glow(Hx, Hy, 20f, _c[4], 0.4f * k * form);
            p.Glow(Hx, Hy + 1f, 9f, PxColor.White, 0.2f * k * form);
            float gx = Hx + (float)Math.Cos(gl) * Hrx, gy = Hy + (float)Math.Sin(gl) * Hry;
            if (_t > H1 && (float)Math.Sin(gl) > 0.2f)
                PxSim.Sparkle(p, gx, gy + 0.5f, 2f + 2f * (float)Math.Sin(gl), _c[6], _c[4], 0.35f * k);
            if (_t >= H1 && _t < H1 + 0.3f)
                PxSim.Sparkle(p, Hx, Hy + Hry + 0.5f, 7f * (1f - (_t - H1) / 0.3f), PxColor.White, _c[5], 0.6f);
        }

        public void Update(float dt)
        {
            _t += dt;
            if (_t > 0.05f && _t < 2.9f && _r.Chance(0.16f))
            {
                float q = _r.Range(-0.9f, 0.9f), y = Top + _r.Range(8f, 24f), v0 = _r.Range(50f, 90f);
                float life = (float)Math.Log(1f + (3f * (-y - 2f)) / v0) / 3f;
                _ps.Spawn(PxKind.Streak, q * HalfW(y, _t), y, q * 2f, v0, life, _r.Chance(0.5f) ? _c[6] : _c[5]);
            }
            if (_t > 0.3f && _t < 2.8f && _r.Chance(0.05f))
                _ps.Spawn(PxKind.Star, _r.Range(-1f, 1f) * HalfW(-30f, _t), -_r.Range(4f, 90f),
                    _r.Range(-3f, 3f), _r.Range(-4f, 6f), _r.Range(0.4f, 0.8f),
                    _r.Chance(0.5f) ? _c[6] : PxColor.White, _r.Range(0.6f, 1.8f));
            if (!_poured && _t >= Pour)
            {
                _poured = true;
                _lights.Add(0f, -12f, 42f, _c[5], 0.9f, 0.4f);
                _lights.Add(0f, -6f, 16f, PxColor.White, 0.6f, 0.1f);
                for (int i = 0; i < 14; i++)
                    _ps.Spawn(PxKind.Star, _r.Range(-18f, 18f), -_r.Range(0f, 6f), _r.Range(-20f, 20f), -_r.Range(10f, 50f),
                        _r.Range(0.5f, 1.1f), _r.Chance(0.5f) ? PxColor.White : _c[6], _r.Range(0.6f, 2.2f));
                for (int i = 0; i < 10; i++)
                {
                    float a = -(float)Math.PI / 2f + _r.Range(-1.2f, 1.2f), sp = _r.Range(60f, 150f);
                    _ps.Spawn(PxKind.Spark, _r.Range(-3f, 3f), -1f, (float)Math.Cos(a) * sp, (float)Math.Sin(a) * sp, _r.Range(0.25f, 0.5f));
                }
            }
            if (!_flashed && _t >= Cl1)
            {
                _flashed = true;
                _lights.Add(0f, -24f, 64f, _c[5], 0.7f, 0.5f);
                _lights.Add(0f, -30f, 28f, PxColor.White, 0.7f, 0.1f);
                for (int i = 0; i < 18; i++)
                {
                    float a = _r.Range(0f, PxMath.TAU), sp = _r.Range(30f, 110f);
                    _ps.Spawn(PxKind.Star, (float)Math.Cos(a) * 6f, -24f + (float)Math.Sin(a) * 12f,
                        (float)Math.Cos(a) * sp, (float)Math.Sin(a) * sp * 0.7f - 20f, _r.Range(0.4f, 0.9f),
                        _r.Chance(0.5f) ? PxColor.White : _c[6], _r.Range(0.6f, 2f));
                }
            }
            if (_t > H0 - 0.2f && _t < H0 + 0.1f && _r.Chance(0.6f))
            {
                float g = _r.Range(0f, PxMath.TAU), D = _r.Range(14f, 24f);
                float x = Hx + (float)Math.Cos(g) * D, y = Hy + (float)Math.Sin(g) * D * 0.5f;
                float tx = Hx + (float)Math.Cos(g + 0.6f) * Hrx, ty = Hy + (float)Math.Sin(g + 0.6f) * Hry;
                float T = _r.Range(0.16f, 0.24f), l = (float)Math.Sqrt((tx - x) * (tx - x) + (ty - y) * (ty - y)) == 0f
                    ? 1f : (float)Math.Sqrt((tx - x) * (tx - x) + (ty - y) * (ty - y));
                float v = (l * 3f) / ((float)Math.Exp(3f * T) - 1f);
                _ps.Spawn(PxKind.Streak, x, y, ((tx - x) / l) * v, ((ty - y) / l) * v, T, _r.Chance(0.5f) ? _c[6] : _c[5]);
            }
            if (!_formed && _t >= H1)
            {
                _formed = true;
                _lights.Add(Hx, Hy, 30f, _c[6], 0.8f, 0.3f);
            }
            if (_t > W0 && _t < W0 + 0.35f && _r.Chance(0.5f))
                for (int side = -1; side <= 1; side += 2)
                {
                    var w = Wing(_t, side).Out;
                    if (w.Count == 0) continue;
                    var f = w[_r.Int(0, w.Count - 1)];
                    _ps.Spawn(PxKind.Star, f.X + (float)Math.Cos(f.Ang) * f.Len, f.Y + (float)Math.Sin(f.Ang) * f.Len,
                        side * _r.Range(5f, 25f), -_r.Range(5f, 25f), _r.Range(0.3f, 0.6f),
                        _r.Chance(0.5f) ? PxColor.White : _c[6], _r.Range(0.6f, 1.6f));
                }
            if (_t > W0 + 0.45f && _t < Sc)
                for (int side = -1; side <= 1; side += 2)
                {
                    if (_r.Chance(0.045f))
                    {
                        var w = Wing(_t, side).Out.Find(q => q.Q.Kind == 0);
                        if (w != null)
                            _ps.Spawn(PxKind.Star, w.X + (float)Math.Cos(w.Ang) * (w.Len - 2f), w.Y + (float)Math.Sin(w.Ang) * (w.Len - 2f),
                                0f, -_r.Range(2f, 8f), _r.Range(0.3f, 0.6f), _r.Chance(0.5f) ? PxColor.White : _c[6], _r.Range(1f, 2.4f));
                    }
                    if (_r.Chance(0.03f))
                    {
                        var w = Wing(_t, side).Out;
                        if (w.Count > 0)
                        {
                            var f = w[_r.Int(0, w.Count - 1)];
                            _ps.Spawn(PxKind.Ember, f.X + (float)Math.Cos(f.Ang) * f.Len * 0.7f, f.Y + (float)Math.Sin(f.Ang) * f.Len * 0.7f,
                                _r.Range(-8f, 8f), -_r.Range(8f, 25f), _r.Range(0.6f, 1.1f), _c[5]);
                        }
                    }
                }
            if (!_beaten && _t >= B2 - 0.03f)
            {
                _beaten = true;
                for (int side = -1; side <= 1; side += 2)
                {
                    _lights.Add(side * 30f, -34f, 46f, _c[5], 0.6f, 0.4f);
                    for (int i = 0; i < 7; i++)
                        _ps.Spawn(PxKind.Mote, side * _r.Range(8f, 22f), -_r.Range(1f, 4f), side * _r.Range(90f, 160f),
                            -_r.Range(0f, 8f), _r.Range(0.25f, 0.45f), _r.Chance(0.5f) ? _c[6] : _c[5], _r.Range(0.6f, 1f));
                    foreach (var f in Wing(_t, side).Out)
                        if (f.Q.Kind == 0)
                        {
                            float tx = f.X + (float)Math.Cos(f.Ang) * f.Len, ty = f.Y + (float)Math.Sin(f.Ang) * f.Len;
                            _ps.Spawn(PxKind.Spark, tx, ty, side * _r.Range(30f, 90f), _r.Range(60f, 160f), _r.Range(0.3f, 0.6f));
                        }
                    for (int i = 0; i < 3; i++)
                    {
                        var w = Wing(_t, side).Out.Find(q => q.Q.Kind == 1);
                        if (w != null)
                            _loose.Add(w.X + (float)Math.Cos(w.Ang) * w.Len * 0.6f, w.Y + (float)Math.Sin(w.Ang) * w.Len * 0.6f,
                                side * _r.Range(20f, 70f), _r.Range(10f, 50f), w.Ang, _r.Range(9f, 12f), _r.Range(2.2f, 2.8f),
                                _r.Range(1.2f, 1.6f), 0f, false, side);
                    }
                }
            }
            for (int side = -1; side <= 1; side += 2)
            {
                int si = side > 0 ? 0 : 1;
                foreach (var q in _quills)
                {
                    if (q.Gone[si] || _t < q.Off[si]) continue;
                    q.Gone[si] = true;
                    var f = Wing(q.Off[si] - 0.001f, side).Out.Find(w => w.Q == q);
                    if (f == null) continue;
                    float ca = (float)Math.Cos(f.Ang), sa = (float)Math.Sin(f.Ang);
                    int n = q.Kind == 2 ? 0 : 1;
                    for (int j = 0; j < n; j++)
                    {
                        float u = 0.55f, x = f.X + ca * f.Len * u, y = f.Y + sa * f.Len * u;
                        float ox = x - side * 4f, oy = y + 20f, l = (float)Math.Sqrt(ox * ox + oy * oy) == 0f ? 1f : (float)Math.Sqrt(ox * ox + oy * oy);
                        float sp = _r.Range(60f, 150f);
                        _loose.Add(x, y, (ox / l) * sp + _r.Range(-15f, 15f), (oy / l) * sp * 0.5f - _r.Range(20f, 50f),
                            f.Ang + _r.Range(-0.4f, 0.4f), _r.Range(9f, 12f), _r.Range(2.2f, 2.8f),
                            _r.Range(1f, 1.45f), 0f, _r.Chance(0.35f), side);
                    }
                    for (int j = 0; j < 2; j++)
                        _ps.Spawn(PxKind.Ember, f.X + ca * f.Len * _r.Range(0.3f, 1f), f.Y + sa * f.Len * _r.Range(0.3f, 1f),
                            _r.Range(-15f, 15f), -_r.Range(10f, 40f), _r.Range(0.6f, 1.1f), _c[5]);
                    if (_r.Chance(0.6f))
                        _ps.Spawn(PxKind.Star, f.X + ca * f.Len, f.Y + sa * f.Len, 0f, -_r.Range(5f, 15f),
                            _r.Range(0.3f, 0.6f), PxColor.White, _r.Range(1f, 2f));
                }
            }
            if (_t > 3.35f && _t < 3.75f && _r.Chance(0.4f))
            {
                float g = _r.Range(0f, PxMath.TAU);
                _ps.Spawn(PxKind.Ember, Hx + (float)Math.Cos(g) * Hrx, Hy + (float)Math.Sin(g) * Hry,
                    _r.Range(-6f, 6f), -_r.Range(10f, 25f), _r.Range(0.5f, 0.9f), _c[5]);
            }
            _ps.Update(dt);
            _lights.Update(dt);
            _loose.Update(dt);
        }

        public void DrawBack(PxPainter p)
        {
            Shaft(p);
            Pool(p, true);
            if (_t > Pour && _t < Pour + 0.4f)
                PxSim.Band(p, 0f, 0f, 4f + 32f * PxMath.OutCubic(PxMath.Seg(_t, Pour, Pour + 0.4f)), 0.18f,
                    2.5f * (1f - PxMath.Seg(_t, Pour, Pour + 0.4f)) + 0.5f, 1.1f - PxMath.Seg(_t, Pour, Pour + 0.4f),
                    Sub(_c, 3), PxHolyLib.Far, _t < Pour + 0.06f);
            DrawWing(p, -1);
            DrawWing(p, 1);
            _loose.Draw(p, _wing, "back");
            _ps.Draw(p, "back");
        }

        public void Draw(PxPainter p)
        {
            Pool(p, false);
            if (_t > Pour && _t < Pour + 0.4f)
                PxSim.Band(p, 0f, 0f, 4f + 32f * PxMath.OutCubic(PxMath.Seg(_t, Pour, Pour + 0.4f)), 0.18f,
                    2.5f * (1f - PxMath.Seg(_t, Pour, Pour + 0.4f)) + 0.5f, 1.1f - PxMath.Seg(_t, Pour, Pour + 0.4f),
                    Sub(_c, 3), PxHolyLib.Near, _t < Pour + 0.06f);
            // 振翅贴地光浪
            if (_t > B2 - 0.03f && _t < B2 + 0.45f)
            {
                float u = PxMath.Seg(_t, B2 - 0.03f, B2 + 0.45f), fx = 10f + 70f * PxMath.OutCubic(u);
                for (int s = -1; s <= 1; s += 2)
                    for (int d = 0; d < 12; d++)
                        p.Dot(s * (fx - d), 0f, d < 2 ? PxColor.White : d < 5 ? _c[6] : _c[4], (1f - u) * (1f - d / 12f) * 1.3f);
            }
            Halo(p);
            _loose.Draw(p, _wing, "front");
            _ps.Draw(p, "front");
            _lights.Draw(p);
        }

        private static uint[] Sub(uint[] src, int start)
        {
            int n = src.Length - start;
            var o = new uint[n];
            Array.Copy(src, start, o, 0, n);
            return o;
        }
    }
}
