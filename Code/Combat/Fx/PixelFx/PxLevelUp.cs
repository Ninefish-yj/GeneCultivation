using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 升级（上游 src/fx/ui/level-up.js 的移植）：金光光环自下旋出、星光爆发，LEVEL UP! 大字
    /// 弹入底板，扫光后环绕星光停留，最后收折。176×138、原点 (88,114)、时长 3.2s、地面背景。
    /// 上游此处含 actor 骨骼光晕层，本移植仅画特效层。改编自 pixelfx（MIT，Copyright (c) 2026 Patch、
    /// Copyright (c) 2026 Hugo Duprez）。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxLevelUp : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta("level-up", "升级",
            176, 138, 88, 114, 3.2f, 30, "ground");

        private static readonly uint[] DefaultPal =
        {
            PxColor.Hex("#2a1802"), PxColor.Hex("#6a3a06"), PxColor.Hex("#b8720c"), PxColor.Hex("#f0a81c"),
            PxColor.Hex("#ffd23a"), PxColor.Hex("#fff08a"), PxColor.Hex("#fffce0"), PxColor.Hex("#ffffff")
        };

        private const float Up = 0.12f, Arrive = 0.7f, Go = 0.82f, Hold = 2.35f, Fold = 2.55f, Sh = 1.0f, R = 30f;
        private const float Top = -(float)Math.PI / 2f;

        private readonly uint[] _c;
        private readonly PxMath.Rng _r;
        private readonly PxParticles _ps;
        private readonly PxBits _bits;
        private readonly PxLights _lights;
        private readonly PxUiLib.UiWord _word;
        private readonly uint _inkOutline, _inkRim, _inkTop, _inkBody, _inkLow;

        private float _t;
        private bool _arrived, _gone;

        public PxLevelUp(uint[] palette = null, string text = "LEVEL UP!", int seed = 5)
        {
            _c = PxColor.Fit(palette ?? DefaultPal, 8);
            _r = new PxMath.Rng(seed);
            _ps = new PxParticles(seed, x => 0f, new[] { _c[7], _c[6], _c[5], _c[3] });
            _bits = new PxBits();
            _lights = new PxLights();
            _word = PxUiLib.Spell(text);
            _inkOutline = PxColor.Hex("#0d0a14");
            _inkRim = PxColor.Hex("#4a4060");
            _inkTop = PxColor.Hex("#2a2338");
            _inkBody = PxColor.Hex("#1e1929");
            _inkLow = PxColor.Hex("#141019");
        }

        public void Update(float dt)
        {
            _t += dt;
            float end = Meta.Duration - 0.05f;
            if (_t < Arrive && _r.Chance(0.2f))
                _ps.Spawn(PxKind.Dust, _r.Range(-30f, 30f), -2f, _r.Range(-15f, 15f), -_r.Range(10f, 25f),
                    _r.Range(0.4f, 0.7f), PxColor.Hex("#5a4f6e"), _r.Range(2f, 3.5f));
            if (!_arrived && _t >= Arrive)
            {
                _arrived = true;
                _lights.Add(0f, 0f, 60f, PxColor.White, 0.8f, 0.15f);
                _lights.Add(0f, 0f, 56f, _c[5], 0.6f, 0.6f);
                for (int i = 0; i < 22; i++)
                {
                    float an = (i / 22f) * PxMath.TAU + _r.Range(-0.1f, 0.1f), sp = _r.Range(80f, 180f);
                    _ps.Spawn(PxKind.Spark, (float)Math.Cos(an) * R, (float)Math.Sin(an) * R,
                        (float)Math.Cos(an) * sp, (float)Math.Sin(an) * sp - 20f, _r.Range(0.15f, 0.32f));
                }
            }
            if (!_gone && _t >= Go)
            {
                _gone = true;
                for (int i = 0; i < 12; i++)
                {
                    float an = _r.Range(0f, PxMath.TAU), sp = _r.Range(30f, 70f), rr = _r.Range(12f, 26f);
                    _ps.Spawn(PxKind.Star, (float)Math.Cos(an) * rr, (float)Math.Sin(an) * rr,
                        (float)Math.Cos(an) * sp, (float)Math.Sin(an) * sp - 10f,
                        Math.Min(_r.Range(0.4f, 0.7f), end - _t),
                        _r.Pick(new[] { _c[7], _c[6], _c[5] }), _r.Range(1.5f, 3f));
                }
            }
            if (_t > Hold && _t < Fold && _r.Chance(0.15f))
            {
                float an = _r.Range(0f, PxMath.TAU), rr = R * 1.2f;
                _ps.Spawn(PxKind.Star, (float)Math.Cos(an) * rr, (float)Math.Sin(an) * rr, 0f, 0f,
                    _r.Range(0.3f, 0.5f), _r.Pick(new[] { _c[7], _c[6] }), _r.Chance(0.3f) ? 1.6f : 0.6f);
            }
            _ps.Update(dt);
            _bits.Update(dt);
            _lights.Update(dt);
        }

        public void DrawBack(PxPainter p)
        {
            float k = (_t - Arrive) / 0.4f;
            if (k > 0 && k < 1f)
            {
                for (int i = 0; i < 4; i++)
                {
                    float a = (i / 4f) * (PxMath.TAU / 2f) + 0.3f;
                    PxArt.Beam(p, 0f, 0f, (float)Math.Cos(a) * 70f, (float)Math.Sin(a) * 70f, 4f,
                        (u, v) => u < 0.5f ? PxColor.White : _c[5], (u, v) => 0.3f * (1 - k));
                }
            }
            p.Glow(0f, 0f, 60f, _c[4], 0.25f + 0.2f * Math.Max(0f, 1f - _t / Hold));
            _ps.Draw(p, "back");
        }

        public void Draw(PxPainter p)
        {
            var (sx, sy) = PxUiLib.Shake(_t, 3f, Arrive, 0.25f, 5);
            float grow = _t < Up ? 0.4f + 0.6f * _t / Up : 1f;
            float open = PxMath.OutBack(PxMath.Seg(_t, 0.1f, 0.3f), 2.2f) *
                         (1f - PxMath.InBack(PxMath.Seg(_t, Fold, Fold + 0.2f), 2f));

            if (_t < Arrive)
            {
                PxArt.Ring(p, sx, sy, R * grow, 3f, (v, ang) => v > 0.7f ? _c[6] : _c[3], (v, ang) => 1f);
                for (int i = 0; i < 16; i++)
                {
                    float an = Top + (i / 16f) * PxMath.TAU + _t * 0.8f;
                    p.Dot(sx + (float)Math.Cos(an) * (R - 4f), sy + (float)Math.Sin(an) * (R - 4f),
                        i % 4 == 0 ? _c[6] : _c[3]);
                }
            }
            else
            {
                float rk = (_t - Arrive) / 0.3f;
                if (rk < 1f)
                    PxArt.Ring(p, sx, sy, R + 8f + 24f * PxMath.OutCubic(rk), Math.Max(1f, 2.5f * (1 - rk)),
                        rk < 0.3f ? PxColor.White : _c[5], 1.3f * (1 - rk));
            }

            if (open > 0.04f)
            {
                float px = -76f, py = 86f, ph = 34f * open, y0 = py + (34f - ph) / 2f;
                float sh = PxMath.Seg(_t, Sh, Sh + 0.24f);
                var ink = new PxUiLib.UiPanelCol
                {
                    Outline = _inkOutline, Rim = _inkRim, Top = _inkTop, Body = _inkBody, Low = _inkLow
                };
                PxUiLib.Panel(p, px, y0, 152f, ph, ink, Math.Min(5f, ph / 2f), 1f,
                    sh > 0 && sh < 1 ? px - 6f + (152f + 16f) * sh : (float?)null);
                if (open > 0.7f)
                {
                    float tk = PxMath.Seg(_t, Go, Go + 0.22f);
                    if (tk > 0f)
                    {
                        float s = 3f * tk, W = _word.W * s, H = 7f * s;
                        var items = PxUiLib.WordItems(_word, px + (152f - W) / 2f, y0 + (34f - H) / 2f, s, s,
                            _t < Go + 0.06f ? 1f : 0f, tk, 0.6f);
                        PxUiLib.DrawWord(p, items, new PxUiLib.UiStyle
                        {
                            Fill = new[] { _c[4], _c[5], _c[6], _c[7] }, Edge = PxColor.White, Under = _c[3],
                            Outline = _inkOutline, Ow = 2, Shadow = PxColor.Scale(_inkOutline, 0.5f)
                        });
                    }
                }
            }
            _bits.Draw(p);
            _ps.Draw(p, "front");
            _lights.Draw(p);
        }
    }
}
