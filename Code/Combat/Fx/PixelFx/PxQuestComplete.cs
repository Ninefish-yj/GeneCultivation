using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 任务完成（上游 src/fx/ui/quest-complete.js 的移植）：绿色勾选徽章弹入底板，白闪一圈，
    /// QUEST COMPLETE 标签扫光，环绕星光与纸片收尾。204×92、原点 (102,46)、时长 2.6s、暗底。
    /// 勾选参考 Sprite Fusion 开源对勾（MIT，Copyright (c) 2026 Hugo Duprez）。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxQuestComplete : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta("quest-complete", "任务完成",
            204, 92, 102, 46, 2.6f, 30, "dark");

        private static readonly uint[] DefaultPal =
        {
            PxColor.Hex("#0b2410"), PxColor.Hex("#16501c"), PxColor.Hex("#22882a"), PxColor.Hex("#3cc23a"),
            PxColor.Hex("#7ee84c"), PxColor.Hex("#c4ff8a"), PxColor.Hex("#f0ffd6"), PxColor.Hex("#ffffff")
        };

        private const float Go = 0.3f, Hold = 1.7f, Fold = 2.1f, Sh = 0.82f;
        private const float Chx = -76f, Chy = 0f, Chr = 19f;

        private readonly uint[] _c;
        private readonly PxMath.Rng _r;
        private readonly PxParticles _ps;
        private readonly PxBits _bits;
        private readonly PxLights _lights;
        private readonly PxUiLib.UiWord _word;
        private readonly uint _inkOutline, _inkRim, _inkTop, _inkBody, _inkLow;

        private float _t;
        private bool _gone;

        public PxQuestComplete(uint[] palette = null, string text = "QUEST COMPLETE", int seed = 8)
        {
            _c = PxColor.Fit(palette ?? DefaultPal, 8);
            _r = new PxMath.Rng(seed);
            _ps = new PxParticles(seed, null, new[] { _c[7], _c[6], _c[5], _c[3] });
            _bits = new PxBits();
            _lights = new PxLights();
            _word = PxUiLib.Spell(text, "mini");
            _inkOutline = PxColor.Hex("#0d0a14");
            _inkRim = PxColor.Hex("#4a4060");
            _inkTop = PxColor.Hex("#2a2338");
            _inkBody = PxColor.Hex("#1e1929");
            _inkLow = PxColor.Hex("#141019");
        }

        private void Box(PxPainter p, float x, float y, float r, float s)
        {
            p.Circle(x, y, r + 2f, _c[0]);
            p.Circle(x, y, r, _c[3]);
            p.Circle(x, y, r - 2f, _c[2]);
            p.Dot(x - r * 0.3f * s, y - r * 0.35f, PxColor.White);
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
            if (!_gone && _t >= Go)
            {
                _gone = true;
                _lights.Add(Chx, Chy, 40f, PxColor.White, 0.7f, 0.15f);
                _lights.Add(Chx, Chy, 44f, _c[5], 0.5f, 0.5f);
                for (int i = 0; i < 16; i++)
                {
                    float an = (i / 16f) * PxMath.TAU + _r.Range(-0.15f, 0.15f), sp = _r.Range(70f, 150f);
                    _ps.Spawn(PxKind.Spark, Chx + (float)Math.Cos(an) * Chr, Chy + (float)Math.Sin(an) * Chr,
                        (float)Math.Cos(an) * sp, (float)Math.Sin(an) * sp, _r.Range(0.12f, 0.28f));
                }
            }
            if (_t > Hold && _t < Fold && _r.Chance(0.25f))
            {
                float x = -90f + _r.Range(0f, 180f), y = -18f + _r.Range(0f, 12f);
                _bits.Add(new PxBit
                {
                    Kind = PxBitKind.Shard, X = x, Y = y, VX = _r.Range(-30f, 30f), VY = -_r.Range(10f, 40f),
                    G = 0.4f, Drag = 1f, Life = Math.Min(_r.Range(0.4f, 0.7f), end - _t),
                    A = _r.Range(0f, PxMath.TAU), VA = _r.Range(-16f, 16f),
                    S = _r.Range(1.5f, 3f), Col = _r.Pick(new[] { _c[7], _c[6], _c[5], _c[3] })
                });
            }
            if (_t > Go && _t < Hold && _r.Chance(0.1f))
            {
                float an = _r.Range(0f, PxMath.TAU), rr = _r.Range(20f, 30f);
                _ps.Spawn(PxKind.Star, Chx + (float)Math.Cos(an) * rr, Chy + (float)Math.Sin(an) * rr, 0f,
                    -_r.Range(4f, 12f), _r.Range(0.3f, 0.6f), _r.Pick(new[] { _c[7], _c[6] }), _r.Chance(0.3f) ? 1.6f : 0.6f);
            }
            _ps.Update(dt);
            _bits.Update(dt);
            _lights.Update(dt);
        }

        public void DrawBack(PxPainter p)
        {
            float k = (_t - Go) / 0.4f;
            if (k > 0 && k < 1f)
            {
                for (int i = 0; i < 4; i++)
                {
                    float a = (i / 4f) * (PxMath.TAU / 2f) + 0.5f;
                    PxArt.Beam(p, Chx, Chy, Chx + (float)Math.Cos(a) * 60f, Chy + (float)Math.Sin(a) * 60f, 4f,
                        (u, v) => u < 0.5f ? PxColor.White : _c[5], (u, v) => 0.3f * (1 - k));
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
                float px = -96f, py = -20f, ph = 40f * open, y0 = py + (40f - ph) / 2f;
                float sh = PxMath.Seg(_t, Sh, Sh + 0.24f);
                var ink = new PxUiLib.UiPanelCol
                {
                    Outline = _inkOutline, Rim = _inkRim, Top = _inkTop, Body = _inkBody, Low = _inkLow
                };
                PxUiLib.Panel(p, px, y0, 192f, ph, ink, Math.Min(5f, ph / 2f), 1f,
                    sh > 0 && sh < 1 ? px - 6f + (192f + 16f) * sh : (float?)null);
                if (open > 0.7f)
                {
                    bool shine = _t < Go + 0.12f;
                    Box(p, Chx, Chy, Chr, shine ? 1.2f : 1f);
                    Check(p, Chx, Chy, 6f, 2f);
                    float tk = PxMath.Seg(_t, Go, Go + 0.2f);
                    if (tk > 0f)
                    {
                        float s = 2f * tk, W = _word.W * s;
                        var items = PxUiLib.WordItems(_word, Chx + 18f, y0 + (40f - 5f * s) / 2f, s, s, 0f, tk);
                        PxUiLib.DrawWord(p, items, new PxUiLib.UiStyle
                        {
                            Fill = new[] { _c[5], _c[6], _c[7] }, Edge = PxColor.White, Under = _c[3], Outline = _inkOutline, Shadow = 0u
                        });
                        p.Glow(Chx, Chy, 28f, _c[5], 0.3f * tk);
                    }
                }
                float bk = PxMath.Seg(_t, Go, Go + 0.1f);
                if (bk > 0f)
                {
                    float r = Chr + 8f + 20f * bk;
                    PxArt.Ring(p, Chx, Chy, r, 2f * (1 - bk) + 1f, bk < 0.4f ? PxColor.White : _c[5], 1.3f * (1 - bk));
                }
            }
            _bits.Draw(p);
            _ps.Draw(p, "front");
            _lights.Draw(p);
        }
    }
}
