using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 钝击（上游 impacts/blunt-hit，逐函数移植）：白热的瘤块在暖光池里冷成奶油色，
    /// 九根墨楔刺出又弹回，一圈被压扁的尘团鼓起来飘走，土块落地砸出小尘。0.9s。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxBluntHit : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta("blunt-hit", "钝击", 128, 88, 64, 72, 0.9f, 30, "ground");

        private struct Puff
        {
            public float X, Y, VX, VY, R, Life, Max, T0, Lift;
        }

        private struct Wedge
        {
            public float A, Len, W, R0, T0, Out, Back;
        }

        private readonly uint[] _c;
        private readonly uint _warm, _dust;
        private readonly PxStone _st;
        private readonly float _x, _y, _ph;
        private readonly List<Puff> _puffs = new List<Puff>();
        private readonly List<Puff> _kicks = new List<Puff>();
        private readonly List<Wedge> _wedges = new List<Wedge>();
        private readonly PxBits _bits;
        private readonly PxLights _lights;
        private readonly PxMath.Rng _r;
        private float _t;

        public PxBluntHit(uint[] palette = null, uint warm = 0u, uint dust = 0u, uint clod = 0u,
            float height = 22f, int seed = 9)
        {
            var pal = palette ?? new[]
            {
                PxColor.Hex("#1d1620"), PxColor.Hex("#4a3a3c"), PxColor.Hex("#7d6a66"), PxColor.Hex("#b09c90"),
                PxColor.Hex("#dccab4"), PxColor.Hex("#f6ead2"), PxColor.Hex("#ffffff")
            };
            _c = PxColor.Fit(pal, 7);
            _warm = warm != 0u ? warm : PxColor.Hex("#ffc98a");
            _dust = dust != 0u ? dust : PxColor.Hex("#b7a8a6");
            _st = PxStone.From(clod != 0u ? clod : PxColor.Hex("#6e5a5a"));
            _r = new PxMath.Rng(seed);
            _x = 0f;
            _y = -height;
            _ph = _r.Range(0f, PxMath.TAU);
            _bits = new PxBits(x => 0f);
            _lights = new PxLights();

            _lights.Add(_x, _y, 48f, _warm, 0.6f, 0.4f);
            _lights.Add(_x, _y, 16f, PxColor.White, 0.6f, 0.07f);
            _lights.Add(_x, -2f, 36f, _warm, 0.25f, 0.4f);

            for (int i = 0; i < 9; i++)
                _wedges.Add(new Wedge
                {
                    A = (i / 9f) * PxMath.TAU + _r.Range(-0.2f, 0.2f),
                    Len = _r.Range(6f, 15f), W = _r.Range(3.2f, 5f), R0 = _r.Range(13f, 16f),
                    T0 = _r.Range(0.015f, 0.04f), Out = _r.Range(0.04f, 0.06f), Back = _r.Range(0.09f, 0.14f)
                });

            // 被压扁的尘环：从瘤块边缘甩出去，宽大于高，各自有大小、节奏与寿命
            for (int i = 0; i < 30; i++)
            {
                float a = (i / 30f) * PxMath.TAU + _r.Range(-0.12f, 0.12f), side = Math.Abs((float)Math.Cos(a));
                float v = _r.Range(40f, 140f) * (0.6f + 0.5f * side);
                _puffs.Add(new Puff
                {
                    X = _x + (float)Math.Cos(a) * 9f, Y = _y + (float)Math.Sin(a) * 6f,
                    VX = (float)Math.Cos(a) * v, VY = (float)Math.Sin(a) * v * 0.5f,
                    R = _r.Range(2.4f, 6.2f) * (0.75f + 0.35f * side), Life = _r.Range(0.35f, 0.85f),
                    T0 = _r.Range(0.03f, 0.1f), Lift = _r.Range(4f, 16f)
                });
            }
            for (int i = 0; i < 5; i++)
                _puffs.Add(new Puff
                {
                    X = _x + _r.Range(-6f, 6f), Y = _y - _r.Range(3f, 6f), VX = _r.Range(-30f, 30f), VY = -_r.Range(20f, 45f),
                    R = _r.Range(3.5f, 5.5f), Life = _r.Range(0.6f, 0.85f), T0 = _r.Range(0.05f, 0.1f), Lift = _r.Range(14f, 24f)
                });
            for (int i = 0; i < _puffs.Count; i++)
            {
                var q = _puffs[i];
                q.Max = q.Life;
                _puffs[i] = q;
            }

            for (int i = 0; i < 5; i++)
            {
                float s = _r.Sign(), a = -(float)Math.PI / 2f + s * _r.Range(0.5f, 1.3f), v = _r.Range(70f, 140f);
                _bits.Add(new PxBit
                {
                    Kind = PxBitKind.Chunk, X = _x + s * _r.Range(4f, 8f), Y = _y + _r.Range(-3f, 3f),
                    VX = (float)Math.Cos(a) * v, VY = (float)Math.Sin(a) * v, G = 1f, Drag = 0.6f, Bounce = 0.28f,
                    Life = _r.Range(0.65f, 0.85f), A = _r.Range(0f, PxMath.TAU), VA = s * _r.Range(8f, 16f),
                    S = _r.Chance(0.4f) ? 2f : 1f, Pts = PxImpactsLib.RockShape(_r)
                });
            }
        }

        /// <summary>瘤块的起伏轮廓：某角度上的半径。</summary>
        private static float Lump(float r, float a, float ph)
        {
            return r * (1f + 0.15f * (float)Math.Sin(5f * a + ph) + 0.08f * (float)Math.Sin(9f * a + ph * 2.3f));
        }

        private void StepPuff(List<Puff> list, float dt, bool allowSpawn)
        {
            for (int i = 0; i < list.Count; i++)
            {
                var q = list[i];
                if (_t < q.T0) continue;
                q.Life -= dt;
                q.VX -= q.VX * 4.5f * dt;
                q.VY -= q.VY * 4.5f * dt + q.Lift * dt;
                q.X += q.VX * dt;
                q.Y += q.VY * dt;
                list[i] = q;
            }
        }

        public void Update(float dt)
        {
            _t += dt;
            StepPuff(_puffs, dt, false);
            foreach (var b in _bits.List) b.PrevVy = b.VY;
            _bits.Update(dt);
            foreach (var b in _bits.List)
                if (b.PrevVy > 60f && b.VY <= 0f)
                {
                    for (int i = 0; i < 2; i++)
                        _kicks.Add(new Puff
                        {
                            X = b.X, Y = -1f, VX = _r.Sign() * _r.Range(8f, 22f), VY = -_r.Range(3f, 10f),
                            R = _r.Range(1.2f, 2f), Life = 0.4f, Max = 0.4f, T0 = 0f
                        });
                    b.PrevVy = 0f;
                }
            StepPuff(_kicks, dt, true);
            _lights.Update(dt);
        }

        public void DrawBack(PxPainter p)
        {
        }

        public void Draw(PxPainter p)
        {
            // 尘：每团一边鼓大一边变淡，先被暖光照着，上沿吃到光
            for (int i = 0; i < _puffs.Count + _kicks.Count; i++)
            {
                var q = i < _puffs.Count ? _puffs[i] : _kicks[i - _puffs.Count];
                float k = q.Life / q.Max;
                if (_t < q.T0 || k <= 0f) continue;
                float r = q.R * (0.7f + (1f - k) * 0.85f);
                float a = (float)Math.Pow(k, 1.25) * Math.Min(1f, (_t - q.T0) / 0.03f);
                uint c = PxColor.Mix(_dust, _warm, PxMath.Clamp(1f - (_t - 0.03f) / 0.25f) * 0.55f);
                p.Disc(q.X, q.Y, r, c, d => 0.58f * a * (1f - d * d * 0.75f));
                p.Disc(q.X - r * 0.22f, q.Y - r * 0.32f, r * 0.58f, PxColor.Mix(c, PxColor.White, 0.55f), d => 0.48f * a * (1f - d * d));
            }

            foreach (var b in _bits.List) PxImpactsLib.Rock(p, b, _st);

            // 瘤块：白热、起伏的一帧，然后奶油色、稍大一点，再散进尘里
            if (_t < 0.058f)
            {
                int f = _t < 0.025f ? 0 : 1;
                float r0 = f == 1 ? 13.5f : 11.5f;
                float X = _x, Y = _y, PH = _ph;
                uint[] c = _c;
                p.Shade(X - r0 * 1.4f, Y - r0 * 1.4f, X + r0 * 1.4f, Y + r0 * 1.4f, (x, y, o) =>
                {
                    float dx = x - X, dy = (y - Y) * (f == 1 ? 1.25f : 1.1f);
                    float d = (float)Math.Sqrt(dx * dx + dy * dy), ro = Lump(r0, (float)Math.Atan2(dy, dx), PH + f * 0.6f);
                    if (d > ro) return;
                    float q = d / ro;
                    o.C = f == 0
                        ? (q < 0.55f ? PxColor.White : q < 0.86f ? c[5] : c[4])
                        : (q < 0.3f ? PxColor.White : q < 0.72f ? c[5] : q < 0.9f ? c[4] : c[3]);
                });
            }

            // 墨楔：刺出去再弹回来，外面一圈墨边、里面一道亮芯
            foreach (var w in _wedges)
            {
                float u = _t - w.T0;
                if (u < 0f || u > w.Out + w.Back) continue;
                float s = u < w.Out ? PxMath.OutCubic(u / w.Out) : 1f - PxMath.InQuad((u - w.Out) / w.Back);
                float L = w.Len * s;
                if (L < 1.5f) continue;
                float ca = (float)Math.Cos(w.A), sa = (float)Math.Sin(w.A), r0 = w.R0 + 2f * s, hw = w.W * (0.6f + 0.4f * s) / 2f;
                float tipX = _x + ca * r0, tipY = _y + sa * r0, endX = _x + ca * (r0 + L), endY = _y + sa * (r0 + L);
                float nx = -sa * hw, ny = ca * hw;
                Func<float, float[][]> wedge = g => new[]
                {
                    new[] { tipX - ca * g, tipY - sa * g },
                    new[] { endX + nx * (1f + g * 0.45f) + ca * g, endY + ny * (1f + g * 0.45f) + sa * g },
                    new[] { endX - nx * (1f + g * 0.45f) + ca * g, endY - ny * (1f + g * 0.45f) + sa * g }
                };
                p.Poly(wedge(1f), _c[1]);
                p.Poly(wedge(0f), u < w.Out + 0.02f ? PxColor.White : _c[5]);
            }

            float pop = (float)Math.Exp(-_t / 0.06f);
            if (pop > 0.02f) p.Glow(_x, _y, 28f, _warm, 0.5f * pop);
            _lights.Draw(p);
        }
    }
}
