using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 伤害数字（上游 src/fx/ui/damage-number.js 的移植）：红色 -27 从命中火花里顶出，白一帧，
    /// 上抛、落地压扁再小跳一次，最后上浮淡出。76×68、原点 (30,52)、时长 1.05s、暗底。
    /// 改编自 pixelfx（MIT，Copyright (c) 2026 Patch、Copyright (c) 2026 Hugo Duprez）。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxDamageNumber : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta("damage-number", "伤害数字",
            76, 68, 30, 52, 1.05f, 30, "dark");

        private static readonly uint[] DefaultPal =
        {
            PxColor.Hex("#1a0508"), PxColor.Hex("#4a0b12"), PxColor.Hex("#8c1420"), PxColor.Hex("#d42a2e"),
            PxColor.Hex("#ff5a4a"), PxColor.Hex("#ff9a86"), PxColor.Hex("#ffd8cc"), PxColor.Hex("#ffffff")
        };

        private const float Land = -8f, Fade = 0.84f;

        private readonly uint[] _c;
        private readonly string _text;
        private readonly PxMath.Rng _r;
        private readonly PxParticles _ps;
        private readonly PxLights _lights;
        private readonly List<float[]> _spikes = new List<float[]>();
        private readonly PxUiLib.UiWord _word;

        private float _x, _y, _vx, _vy, _sq;
        private int _hops;
        private bool _hit;
        private float _t;

        public PxDamageNumber(uint[] palette = null, string text = "-27", int seed = 2)
        {
            _c = PxColor.Fit(palette ?? DefaultPal, 8);
            _text = text;
            _r = new PxMath.Rng(seed);
            _ps = new PxParticles(seed, null, new[] { _c[7], _c[6], _c[4], _c[2] });
            _lights = new PxLights();
            _word = PxUiLib.Spell(_text, "big");
            _y = Land;
            _vx = 34f; _vy = -175f;
            for (int i = 0; i < 9; i++)
            {
                float a = _r.Range(-(float)Math.PI * 0.95f, -0.05f) + (i % 2 != 0 ? (float)Math.PI * 0.08f : 0f);
                float l = _r.Range(8f, 14f);
                _spikes.Add(new[] { a, l });
            }
        }

        public void Update(float dt)
        {
            _t += dt;
            if (!_hit)
            {
                _hit = true;
                _lights.Add(0f, -4f, 30f, _c[5], 0.7f, 0.25f);
                _lights.Add(0f, -4f, 14f, PxColor.White, 0.6f, 0.08f);
                for (int i = 0; i < 9; i++)
                {
                    float a = _r.Range(-(float)Math.PI * 0.95f, -0.05f);
                    float sp = _r.Range(90f, 200f);
                    _ps.Spawn(PxKind.Spark, 0f, -4f, (float)Math.Cos(a) * sp, (float)Math.Sin(a) * sp,
                        _r.Range(0.1f, 0.25f));
                }
            }
            if (_hops < 2)
            {
                _vy += 900f * dt;
                _vx -= _vx * 2f * dt;
                _x += _vx * dt;
                _y += _vy * dt;
                if (_y >= Land && _vy > 0f)
                {
                    _y = Land;
                    _sq = 1f;
                    _hops++;
                    _vy = _hops < 2 ? -_vy * 0.36f : 0f;
                    if (_hops == 1)
                        foreach (var s in new[] { -1f, 1f })
                            _ps.Spawn(PxKind.Star, _x + s * 14f, Land + _r.Range(-2f, 1f), s * _r.Range(15f, 35f),
                                -_r.Range(5f, 20f), _r.Range(0.2f, 0.35f), _c[6], _r.Range(0.5f, 1.2f));
                }
            }
            _sq = Math.Max(0f, _sq - dt / 0.09f);
            _ps.Update(dt);
            _lights.Update(dt);
        }

        public void DrawBack(PxPainter p) { }

        public void Draw(PxPainter p)
        {
            // 命中：两帧白热尖星，随后一点闪光与一圈扩散环
            if (_t < 0.07f)
            {
                bool big = _t < 0.035f;
                foreach (var sp in _spikes)
                {
                    float a = sp[0], l = sp[1] * (big ? 1f : 1.3f);
                    float ca = (float)Math.Cos(a), sa = (float)Math.Sin(a);
                    if (big)
                    {
                        p.Line(-sa, -4f + ca, ca * l * 0.7f - sa, -4f + sa * l * 0.7f + ca, _c[4]);
                        p.Line(sa, -4f - ca, ca * l * 0.7f + sa, -4f + sa * l * 0.7f - ca, _c[4]);
                    }
                    p.Line(ca * (big ? 0f : l * 0.45f), -4f + sa * (big ? 0f : l * 0.45f),
                        ca * l, -4f + sa * l, big ? PxColor.White : (_spikes.IndexOf(sp) % 2 != 0 ? _c[6] : _c[5]));
                }
                if (big) p.Circle(0f, -4f, 3.2f, PxColor.White);
            }
            else if (_t < 0.16f)
                PxSim.Sparkle(p, 0f, -4f, 5f * (1f - (_t - 0.07f) / 0.09f), PxColor.White, _c[5], 0.6f);

            float rk = _t / 0.22f;
            if (rk < 1f)
                PxArt.Ring(p, 0f, -4f, 3f + 10f * PxMath.OutCubic(rk), Math.Max(1f, 2f * (1f - rk)),
                    rk < 0.4f ? PxColor.White : _c[5], 1.2f - rk);

            _ps.Draw(p);

            float outK = PxMath.Seg(_t, Fade, Meta.Duration - 0.04f);
            if (outK < 1f)
            {
                float s = 2f + 1.4f * (float)Math.Exp(-_t * 22f) * (float)Math.Cos(_t * 30f);
                float sx = s, sy = s;
                if (_sq > 0f) { sx = s * (1f + 0.18f * _sq); sy = s * (1f - 0.2f * _sq); }
                else if (_hops < 2 && Math.Abs(_vy) > 120f) { sx = s * 0.92f; sy = s * 1.1f; }
                float W = _word.W * sx, H = 7f * sy;
                float x0 = _x - W / 2f, y0 = _y - H - 6f * PxMath.InQuad(outK);
                float flash = _t < 0.035f ? 1f : _t < 0.07f ? 0.4f : 0f;
                var items = new List<PxUiLib.UiItem>();
                foreach (var L in _word.Letters)
                {
                    if (L.G == null) continue;
                    items.Add(new PxUiLib.UiItem
                    {
                        G = L.G, X = x0 + L.X * sx, Y = y0, Sx = sx, Sy = sy, Flash = flash, A = 1f - outK
                    });
                }
                PxUiLib.DrawWord(p, items, new PxUiLib.UiStyle
                {
                    Fill = new[] { _c[3], _c[3], _c[4], _c[5] },
                    Edge = _c[6], Under = _c[2], Outline = _c[0],
                    Shadow = PxColor.Scale(_c[0], 0.5f)
                });
                p.Glow(_x, y0 + H / 2f, 18f, _c[4], 0.3f * (1f - outK) + (_t < 0.1f ? 0.4f * (1f - _t / 0.1f) : 0f));
            }
            _lights.Draw(p);
        }
    }
}
