using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 圣柱（上游 holy/holy-pillar）：自天顶裂开，顶部日轮张开，扇形光柱向落点汇聚、脉动，地面烙出法阵；随后扇面收拢、光抬升。
    /// 192×232、原点 (96,204)、时长 3.5s 一次性、地面背景。
    /// 改编自 pixelfx（MIT，Copyright (c) 2026 Patch、Copyright (c) 2026 Hugo Duprez）。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxHolyPillar : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta("holy-pillar", "圣柱", 192, 232, 96, 204, 3.5f, 30, "ground");

        private const float Top = -204f;
        private const float Py = -1f;
        private const float Sun = Top + 38f;
        private const float Sy = 0.24f;
        private const float Rx = 26f;
        private const float Open = 0.3f;
        private const float Hit = 0.66f;
        private const float Fold = 2.05f;
        private const float Shut = 2.45f;
        private const float Lift = 2.75f;

        private sealed class Shaft
        {
            public float Th, Spread, B, Ph, Far;
        }

        private sealed class Mote
        {
            public float X, Y, V, Amp, F, Ph;
        }

        private readonly uint[] _c;
        private readonly uint[] _wing;
        private readonly PxMath.Rng _r;
        private readonly PxParticles _ps;
        private readonly PxLights _lights;
        private readonly PxHolyLib.Feathers _feathers;
        private readonly List<Shaft> _shafts = new List<Shaft>();
        private readonly List<Mote> _motes = new List<Mote>();
        private readonly float[] _row = new float[192];
        private readonly byte[] _core = new byte[192];
        private float _t;
        private bool _hit, _shut, _glinted;

        public PxHolyPillar(uint[] palette = null, int shafts = 7, int seed = 3)
        {
            _c = PxColor.Fit(palette ?? PxHolyLib.Gold, 8);
            _wing = new[] { _c[2], _c[3], _c[4], _c[5], _c[6], PxColor.White };
            _r = new PxMath.Rng(seed);
            _ps = new PxParticles(seed, x => 0f, new[] { PxColor.White, _c[6], _c[5], _c[3] });
            _lights = new PxLights();
            _feathers = new PxHolyLib.Feathers(_r, 0f);

            int N = Math.Max(3, shafts);
            float mid = (N - 1) / 2f;
            for (int i = 0; i < N; i++)
            {
                float off = i - mid, far = Math.Abs(off) / mid;
                _shafts.Add(new Shaft
                {
                    Th = off * (0.4f / mid) + _r.Range(-0.02f, 0.02f),
                    Spread = _r.Range(0.05f, 0.085f) * (1f - far * 0.25f),
                    B = (1f - far * 0.35f) * _r.Range(0.8f, 1f),
                    Ph = _r.Range(0f, 1f),
                    Far = far
                });
            }
            for (int i = 0; i < 72; i++)
                _motes.Add(new Mote
                {
                    X = _r.Range(-80f, 80f), Y = _r.Range(0f, 1f), V = _r.Range(7f, 18f),
                    Amp = _r.Range(0.5f, 2.5f), F = _r.Range(0.6f, 1.5f), Ph = _r.Range(0f, PxMath.TAU)
                });
            for (int i = 0; i < 6; i++)
                _feathers.Add(_r.Range(-46f, 46f), _r.Range(-150f, -100f), _r.Range(-8f, 8f), _r.Range(0f, 8f),
                    _r.Range(-0.4f, 0.4f), _r.Range(7f, 9f), _r.Range(1.9f, 2.3f), _r.Range(1.4f, 1.7f),
                    Hit + 0.1f + i * 0.16f + _r.Range(0f, 0.08f), i % 3 == 0, 0f, _r.Range(26f, 36f), 0f);
        }

        private float Dmax { get { return Py - Top; } }

        private float Angle(Shaft s, float tt)
        {
            float st = s.Far * 0.1f;
            float open = PxMath.OutBack(PxMath.Seg(tt, Open + st, Open + st + 0.42f), 1.5f);
            float fold = PxHolyLib.InOutCubic(PxMath.Seg(tt, Fold - s.Far * 0.1f, Shut));
            return s.Th * open * (1f - fold);
        }

        private float FrontD(Shaft s, float tt)
        {
            return Dmax * (1f - PxMath.InQuad(PxMath.Seg(tt, Open + s.Far * 0.06f, Hit + s.Far * 0.06f)));
        }

        private float LiftD(float tt)
        {
            return Dmax * PxMath.InQuad(PxMath.Seg(tt, Shut + 0.05f, Lift));
        }

        private float Fade(float tt)
        {
            return PxMath.Smooth(Open, Open + 0.1f, tt) * (1f - PxMath.Smooth(Lift - 0.05f, Lift + 0.05f, tt));
        }

        private float Width(Shaft s, float d, float tt)
        {
            return (1.4f + d * s.Spread) * PxMath.Lerp(1f, 0.25f, PxMath.Smooth(Shut, Lift, tt));
        }

        private float Pulse(Shaft s, float d, float tt)
        {
            if (tt < Hit || tt > Shut) return 1f;
            float D = Dmax * (1f - PxMath.Fract((tt - Hit) / 0.6f + s.Ph));
            return 1f + 0.9f * (float)Math.Exp(-((d - D) / 12f) * ((d - D) / 12f));
        }

        private float LightAt(float x, float y)
        {
            float dy = Py - y;
            if (dy <= 0f) return 0f;
            float I = 0f;
            foreach (var s in _shafts)
            {
                float a = Angle(s, _t), d = dy / (float)Math.Cos(a), xc = (float)Math.Tan(a) * dy;
                float hw = Width(s, d, _t) / 2f / (float)Math.Cos(a);
                if (d < LiftD(_t) || d < FrontD(s, _t)) continue;
                float v = (x - xc) / hw;
                if (Math.Abs(v) < 1f) I += (1f - v * v) * s.B;
            }
            return I * Fade(_t);
        }

        private void Fan(PxPainter p)
        {
            float k = Fade(_t);
            if (k <= 0f) return;
            float lift = LiftD(_t);
            for (float y = (float)Math.Ceiling(Top); y < Py; y++)
            {
                float dy = Py - (y + 0.5f);
                Array.Clear(_row, 0, _row.Length);
                Array.Clear(_core, 0, _core.Length);
                bool any = false;
                foreach (var s in _shafts)
                {
                    float a = Angle(s, _t), ca = (float)Math.Cos(a), d = dy / ca;
                    if (d < lift || d < FrontD(s, _t) - 6f) continue;
                    float xc = (float)Math.Tan(a) * dy;
                    float hw = Width(s, d, _t) / 2f / ca;
                    float soft = PxMath.Smooth(FrontD(s, _t) - 6f, FrontD(s, _t) + 4f, d) * PxMath.Smooth(lift, lift + 6f, d);
                    float I0 = s.B * Pulse(s, d, _t) * soft * k;
                    for (int x = (int)Math.Floor(xc - hw); x <= (int)Math.Ceiling(xc + hw); x++)
                    {
                        float v = (x + 0.5f - xc) / hw;
                        int i = x + 96;
                        if (i < 0 || i >= 192 || Math.Abs(v) >= 1f) continue;
                        _row[i] += I0 * (float)Math.Pow(1f - v * v, 1.3);
                        any = true;
                    }
                    int ci = (int)Math.Round(xc - 0.5f) + 96;
                    if (ci >= 0 && ci < 192) _core[ci] = (byte)Math.Max(_core[ci], Math.Min(255, (int)(I0 * 200f)));
                }
                if (!any) continue;
                for (int i = 0; i < 192; i++)
                {
                    float I = _row[i];
                    if (I < 0.02f) continue;
                    float x = i - 96;
                    p.Blend(x, y, _c[6], Math.Min(0.6f, I * 0.38f));
                    p.Light(x, y, _c[4], Math.Min(0.9f, I * 0.32f));
                    if (_core[i] != 0) p.Dot(x, y, _core[i] > 150 ? PxColor.White : _c[6], Math.Min(1f, _core[i] / 180f));
                }
            }
            if (_t > Hit - 0.05f) p.Glow(0f, Py - 3f, 20f, _c[5], 0.5f * k);
        }

        private void DrawSun(PxPainter p)
        {
            float r = 15f * PxMath.OutBack(PxMath.Seg(_t, 0.02f, 0.45f), 1.8f)
                * (1f - PxMath.InBack(PxMath.Seg(_t, Shut, Lift + 0.1f), 1.5f));
            if (r > 0.5f)
            {
                float spin = _t * 0.6f;
                p.Glow(0f, Sun, Math.Min(32f, r * 3f), _c[4], 0.5f);
                p.Glow(0f, Sun, r * 1.4f, PxColor.White, 0.35f);
                p.Circle(0f, Sun, r * 0.45f, PxColor.White);
                PxHolyLib.Oval(p, 0f, Sun, r * 0.62f, r * 0.62f, _c[6], 1f);
                PxHolyLib.Oval(p, 0f, Sun, r, r, g => Math.Sin(g * 6f + spin * 4f) > 0.5f ? PxColor.White : _c[5], 1f);
                for (int j = 0; j < 16; j++)
                {
                    float g = spin + (j * PxMath.TAU) / 16f, l = j % 2 != 0 ? 3f : 6f;
                    p.Line((float)Math.Cos(g) * (r + 2f), Sun + (float)Math.Sin(g) * (r + 2f),
                        (float)Math.Cos(g) * (r + 2f + l), Sun + (float)Math.Sin(g) * (r + 2f + l),
                        u => u < 0.4f ? _c[6] : _c[4], u => 1.1f - u);
                }
            }
            if (_t > Lift && _t < Lift + 0.3f)
                PxSim.Sparkle(p, 0f, Sun, 10f * (1f - (_t - Lift) / 0.3f), PxColor.White, _c[5], 0.6f);
        }

        private void Sigil(PxPainter p, bool back)
        {
            if (_t < Hit) return;
            float u = PxMath.Seg(_t, Hit, Hit + 0.2f);
            float heat = 1f - PxMath.Smooth(Shut, Shut + 0.8f, _t);
            float outp = 1f - PxMath.Smooth(Shut + 0.4f, Shut + 1f, _t);
            if (outp <= 0f) return;
            Func<float, bool> keep = back ? (Func<float, bool>)PxHolyLib.Far : PxHolyLib.Near;
            bool Burnt(float g)
            {
                float d = PxMath.Wrap(g - (float)Math.PI / 2f + (float)Math.PI, PxMath.TAU) - (float)Math.PI;
                return Math.Abs(d) <= u * (float)Math.PI + 0.01f;
            }
            uint Col(float g, bool hot)
            {
                if (!Burnt(g)) return 0u;
                bool flick = PxMath.Rand((int)Math.Round(g * 40f), (int)Math.Floor(_t * 20f)) < 0.18f;
                if (_t < Hit + 0.08f || (flick && heat > 0.4f)) return PxColor.White;
                if (heat > 0.6f) return hot ? _c[6] : _c[5];
                if (heat > 0.3f) return _c[4];
                if (heat > 0.1f) return _c[3];
                return _c[2];
            }
            PxHolyLib.Oval(p, 0f, 0f, Rx, Rx * Sy, g => Col(g, true), outp, g => keep(g) && Burnt(g));
            PxHolyLib.Oval(p, 0f, 0f, Rx * 0.72f, Rx * 0.72f * Sy, g => Col(g, false), outp, g => keep(g) && Burnt(g));
            for (int j = 0; j < 12; j++)
            {
                float g = _t * 0.35f + (j * PxMath.TAU) / 12f;
                if (!keep(g) || !Burnt(g)) continue;
                uint c = Col(g, j % 2 == 0);
                if (c == 0u) continue;
                float r0 = Rx * 0.78f, r1 = Rx * (j % 3 == 0 ? 0.95f : 0.88f);
                p.Line((float)Math.Cos(g) * r0, (float)Math.Sin(g) * r0 * Sy,
                    (float)Math.Cos(g) * r1, (float)Math.Sin(g) * r1 * Sy, c, outp);
            }
            if (!back)
            {
                for (int i = -2; i <= 2; i++)
                    p.Glow(i * Rx * 0.45f, -2f, 16f, _c[4], (0.34f - Math.Abs(i) * 0.05f) * outp * (0.5f + 0.5f * heat));
                p.Glow(0f, -1f, 10f, PxColor.White, 0.3f * heat * outp);
            }
        }

        public void Update(float dt)
        {
            _t += dt;
            if (_t < Open + 0.1f && _r.Chance(0.5f))
            {
                float a = _r.Range(0f, PxMath.TAU), D = _r.Range(22f, 34f);
                float x = (float)Math.Cos(a) * D, y = Sun + (float)Math.Sin(a) * D;
                float T = _r.Range(0.18f, 0.28f), v = ((D - 10f) * 3f) / ((float)Math.Exp(3f * T) - 1f);
                _ps.Spawn(PxKind.Streak, x, y, (-x / D) * v, ((Sun - y) / D) * v, T, _r.Chance(0.5f) ? _c[6] : _c[5]);
            }
            if (!_hit && _t >= Hit)
            {
                _hit = true;
                _lights.Add(0f, -30f, 64f, _c[5], 0.85f, 0.5f);
                _lights.Add(0f, -6f, 30f, PxColor.White, 0.8f, 0.12f);
                for (int i = 0; i < 26; i++)
                {
                    float a = -(float)Math.PI / 2f + _r.Range(-1.2f, 1.2f), sp = _r.Range(70f, 190f);
                    _ps.Spawn(PxKind.Spark, _r.Range(-3f, 3f), -2f, (float)Math.Cos(a) * sp, (float)Math.Sin(a) * sp,
                        _r.Range(0.25f, 0.6f));
                }
            }
            if (_t > Hit && _t < Shut + 0.1f && _r.Chance(0.35f))
            {
                float g = _r.Range(0f, PxMath.TAU), r = Rx * (_r.Chance(0.5f) ? 1f : 0.72f);
                _ps.Spawn(PxKind.Ember, (float)Math.Cos(g) * r, (float)Math.Sin(g) * r * Sy - 1f,
                    _r.Range(-6f, 6f), -_r.Range(12f, 30f), _r.Range(0.5f, 0.8f), _c[5], 1f, 0f,
                    Math.Sin(g) < 0f ? PxFlag.Back : PxFlag.None);
            }
            if (_t > Hit && _t < Fold && _r.Chance(0.05f))
                _ps.Spawn(PxKind.Star, _r.Range(-1f, 1f) * 40f, -_r.Range(20f, 160f), 0f, _r.Range(2f, 8f),
                    _r.Range(0.3f, 0.6f), _r.Chance(0.5f) ? PxColor.White : _c[6], _r.Range(0.8f, 1.8f));
            if (!_shut && _t >= Shut)
            {
                _shut = true;
                _lights.Add(0f, -60f, 70f, _c[5], 0.7f, 0.35f);
                for (int i = 0; i < 12; i++)
                    _ps.Spawn(PxKind.Star, _r.Range(-4f, 4f), -_r.Range(10f, 170f), _r.Range(-25f, 25f),
                        _r.Range(-10f, 10f), _r.Range(0.4f, 0.8f), _r.Chance(0.5f) ? PxColor.White : _c[6], _r.Range(0.8f, 2f));
            }
            if (!_glinted && _t >= Lift)
            {
                _glinted = true;
                _lights.Add(0f, Sun, 40f, PxColor.White, 0.6f, 0.2f);
            }
            _ps.Update(dt);
            _feathers.Update(dt);
            _lights.Update(dt);
        }

        public void DrawBack(PxPainter p)
        {
            Fan(p);
            Sigil(p, true);
            _feathers.Draw(p, _wing, "back");
            _ps.Draw(p, "back");
        }

        public void Draw(PxPainter p)
        {
            Sigil(p, false);
            // 尘粒缓缓落下，只有被光柱照到才显形
            foreach (var m in _motes)
            {
                float y = Top + ((((m.Y * Dmax + _t * m.V) % Dmax) + Dmax) % Dmax);
                float x = m.X + (float)Math.Sin(_t * m.F + m.Ph) * m.Amp;
                float I = LightAt(x, y);
                if (I < 0.2f) continue;
                p.Dot(x, y, I > 0.7f ? PxColor.White : _c[6], Math.Min(1f, I * 1.3f));
                p.Light(x, y, _c[5], 0.4f * Math.Min(1f, I));
            }
            DrawSun(p);
            if (_t > Hit - 0.02f && _t < Hit + 0.25f)
                PxSim.Sparkle(p, 0f, Py - 2f, 12f * (1f - (_t - Hit) / 0.25f), PxColor.White, _c[5], 0.7f);
            if (_t > Shut && _t < Shut + 0.2f)
                PxSim.Sparkle(p, 0f, Py - 2f, 8f * (1f - (_t - Shut) / 0.2f), PxColor.White, _c[5], 0.5f);
            _feathers.Draw(p, _wing, "front");
            _ps.Draw(p, "front");
            _lights.Draw(p);
        }
    }
}
