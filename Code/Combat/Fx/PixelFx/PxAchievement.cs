using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 成就解锁（上游 src/fx/ui/achievement.js 的移植）：金牌徽章带绶带砸入 Hint 底板，白闪一圈，
    /// 标题与 UNLOCKED 标签弹入，扫光后彩色纸屑收尾。220×72、原点 (110,36)、时长 2.4s、暗底。
    /// 徽章参考 Sprite Fusion 开源徽章（MIT，Copyright (c) 2026 Hugo Duprez）。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxAchievement : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta("achievement", "成就解锁",
            220, 72, 110, 36, 2.4f, 30, "dark");

        private static readonly uint[] DefaultPal =
        {
            PxColor.Hex("#160a2e"), PxColor.Hex("#34175e"), PxColor.Hex("#5a2a96"), PxColor.Hex("#8a3fd0"),
            PxColor.Hex("#c45ef5"), PxColor.Hex("#f09aff"), PxColor.Hex("#ffd8f6"), PxColor.Hex("#ffffff")
        };
        private static readonly uint[] DefaultRib =
        {
            PxColor.Hex("#3a1d05"), PxColor.Hex("#7a4a10"), PxColor.Hex("#c47a18"), PxColor.Hex("#f5b92c"), PxColor.Hex("#ffde5e")
        };

        private const float Pop = 0.16f, Go = 0.62f, Hold = 1.78f, Fold = 2.0f, Sh = 0.72f;

        private readonly uint[] _c, _rib;
        private readonly PxMath.Rng _r;
        private readonly PxParticles _ps;
        private readonly PxBits _bits;
        private readonly PxLights _lights;
        private readonly PxUiLib.UiWord _title, _tag;
        private readonly uint _inkOutline, _inkRim, _inkTop, _inkBody, _inkLow;
        private float _t;
        private bool _popped;

        public PxAchievement(uint[] palette = null, uint[] ribbon = null, string title = "ACHIEVEMENT",
            string text = "UNLOCKED", int seed = 9)
        {
            _c = PxColor.Fit(palette ?? DefaultPal, 8);
            _rib = PxColor.Fit(ribbon ?? DefaultRib, 5);
            _r = new PxMath.Rng(seed);
            _ps = new PxParticles(seed, null, new[] { _c[7], _c[6], _c[5], _c[3] });
            _bits = new PxBits();
            _lights = new PxLights();
            _title = PxUiLib.Spell(title, "mini");
            _tag = PxUiLib.Spell(text, "mini");
            _inkOutline = PxColor.Hex("#0d0a14");
            _inkRim = PxColor.Hex("#4a4060");
            _inkTop = PxColor.Hex("#2a2338");
            _inkBody = PxColor.Hex("#1e1929");
            _inkLow = PxColor.Hex("#141019");
        }

        private void Ribbon(PxPainter p, float x, float y, float w, float h, int dir)
        {
            var body = new List<float[]>
            {
                new[] { x, y }, new[] { x + w, y }, new[] { x + w - dir * 3, y + h }, new[] { x + dir * 3, y + h }
            };
            p.Poly(body.ToArray(), _rib[1]);
            var wing = new[]
            {
                new[] { x + dir * 1f, y + h * 0.35f },
                new[] { x - dir * 5f, y + h },
                new[] { x + dir * 1f, y + h }
            };
            p.Poly(wing, _rib[0]);
            for (int i = 0; i < 3; i++)
                p.Dot(x + 3f + i * ((w - 6f) / 2f), y + h * 0.5f, _rib[3]);
        }

        private void Medal(PxPainter p, float x, float y, float rr, bool shine)
        {
            p.Circle(x, y, rr + 2f, _rib[0]);
            p.Circle(x, y, rr, _rib[3]);
            p.Circle(x, y, rr - 2f, _rib[2]);
            if (shine)
            {
                p.Dot(x - rr * 0.35f, y - rr * 0.35f, PxColor.White);
                p.Dot(x - rr * 0.15f, y - rr * 0.45f, PxColor.White);
            }
        }

        private void Check(PxPainter p, float x, float y, float s, float w)
        {
            var pts = new[]
            {
                new[] { x - 0.9f * s, y - 0.1f * s }, new[] { x - 0.25f * s, y + 0.7f * s },
                new[] { x + 1f * s, y - 0.7f * s }
            };
            p.Poly(pts, _c[7], w);
        }

        public void Update(float dt)
        {
            _t += dt;
            float end = Meta.Duration - 0.05f;
            if (!_popped && _t >= Pop)
            {
                _popped = true;
                _lights.Add(-78f, 0f, 46f, PxColor.White, 0.8f, 0.16f);
                _lights.Add(-78f, 0f, 50f, _rib[3], 0.6f, 0.5f);
                for (int i = 0; i < 16; i++)
                {
                    float an = (i / 16f) * PxMath.TAU + _r.Range(-0.15f, 0.15f), sp = _r.Range(70f, 160f);
                    _ps.Spawn(PxKind.Spark, -78f + (float)Math.Cos(an) * 14f, (float)Math.Sin(an) * 14f,
                        (float)Math.Cos(an) * sp, (float)Math.Sin(an) * sp, _r.Range(0.12f, 0.28f));
                }
            }
            if (_t > Go && _t < Hold && _r.Chance(0.1f))
            {
                float an = _r.Range(0f, PxMath.TAU), rr = _r.Range(20f, 30f);
                _ps.Spawn(PxKind.Star, -78f + (float)Math.Cos(an) * rr, (float)Math.Sin(an) * rr, 0f,
                    -_r.Range(4f, 12f), _r.Range(0.3f, 0.6f), _r.Pick(new[] { _c[7], _c[6] }), _r.Chance(0.3f) ? 1.6f : 0.6f);
            }
            if (_t > Hold && _t < Fold && _r.Chance(0.25f))
            {
                float x = -90f + _r.Range(0f, 180f), y = -20f + _r.Range(0f, 12f);
                _bits.Add(new PxBit
                {
                    Kind = PxBitKind.Shard, X = x, Y = y, VX = _r.Range(-30f, 30f), VY = -_r.Range(10f, 40f),
                    G = 0.4f, Drag = 1f, Life = Math.Min(_r.Range(0.4f, 0.7f), end - _t),
                    A = _r.Range(0f, PxMath.TAU), VA = _r.Range(-16f, 16f),
                    S = _r.Range(1.5f, 3f), Col = _r.Pick(new[] { _c[7], _c[6], _c[5], _c[3], _rib[3] })
                });
            }
            _ps.Update(dt);
            _bits.Update(dt);
            _lights.Update(dt);
        }

        public void DrawBack(PxPainter p)
        {
            float k = (_t - Pop) / 0.5f;
            if (k > 0 && k < 1f)
            {
                float f = 1f - k;
                for (int i = 0; i < 4; i++)
                {
                    float a = (i / 4f) * (PxMath.TAU / 2f) + 0.4f;
                    PxArt.Beam(p, -78f, 0f, -78f + (float)Math.Cos(a) * 70f, (float)Math.Sin(a) * 70f,
                        4f, (u, v) => u < 0.5f ? PxColor.White : _rib[3], (u, v) => 0.35f * f);
                }
            }
            _ps.Draw(p, "back");
        }

        public void Draw(PxPainter p)
        {
            float open = PxMath.OutBack(PxMath.Seg(_t, 0.08f, 0.28f), 2.2f) *
                         (1f - PxMath.InBack(PxMath.Seg(_t, Fold, Fold + 0.18f), 2f));
            if (open > 0.04f)
            {
                float px = -105f, py = -29f, ph = 58f * open, y0 = py + (58f - ph) / 2f;
                float sh = PxMath.Seg(_t, Sh, Sh + 0.24f);
                var ink = new PxUiLib.UiPanelCol
                {
                    Outline = _inkOutline, Rim = _inkRim, Top = _inkTop, Body = _inkBody, Low = _inkLow
                };
                PxUiLib.Panel(p, px, y0, 210f, ph, ink, Math.Min(5f, ph / 2f), 1f,
                    sh > 0 && sh < 1 ? px - 6f + (210f + 16f) * sh : (float?)null);
                if (open > 0.7f)
                {
                    Ribbon(p, -86f, -16f, 16f, 14f, -1);
                    Ribbon(p, -76f, -16f, 16f, 14f, 1);
                    bool shine = _t < Pop + 0.12f || PxMath.Seg(_t, 0.5f, 0.7f) > 0;
                    Medal(p, -78f, 0f, 16f, shine);
                    Check(p, -78f, 0f, 5f, 2f);

                    float tk = PxMath.Seg(_t, Go, Go + 0.2f);
                    if (tk > 0f)
                    {
                        float s = 2f * tk, tw = _title.W * s, th = 5f * s;
                        var items = PxUiLib.WordItems(_title, -50f, -14f, s, s, 0f, tk);
                        PxUiLib.DrawWord(p, items, new PxUiLib.UiStyle
                        {
                            Fill = new[] { _c[5], _c[6], _c[7] }, Edge = PxColor.White, Under = _c[3], Outline = _inkOutline, Shadow = 0u
                        });
                        var tagItems = PxUiLib.WordItems(_tag, -50f, 2f, s, s, 0f, tk);
                        PxUiLib.DrawWord(p, tagItems, new PxUiLib.UiStyle
                        {
                            Fill = new[] { _rib[3], _rib[4], PxColor.White }, Edge = _rib[1], Under = _rib[2], Outline = 0u
                        });
                        p.Glow(-78f, 0f, 30f, _rib[3], 0.3f * tk);
                    }
                }
                float bk = PxMath.Seg(_t, Pop, Pop + 0.1f);
                if (bk > 0f)
                {
                    float r = 18f + 26f * bk;
                    PxArt.Ring(p, -78f, 0f, r, 2f * (1 - bk) + 1f, bk < 0.4f ? PxColor.White : _rib[3], 1.3f * (1 - bk));
                }
            }
            _bits.Draw(p);
            _ps.Draw(p, "front");
            _lights.Draw(p);
        }
    }
}
