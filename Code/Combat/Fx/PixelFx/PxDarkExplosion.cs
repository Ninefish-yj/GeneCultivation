using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 暗爆（上游 shadow/dark-explosion）：一道黑光先炸开成环，随后被四周翻卷的黑雾吞回，
    /// 碎块抛散、墨滴落地成潭并漾开涟漪。280×248、原点 (140,206)、时长 3.8s 一次性、地面背景。
    /// 改编自 pixelfx（MIT，Copyright (c) 2026 Patch、Copyright (c) 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxDarkExplosion : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta("dark-explosion", "暗爆", 280, 248, 140, 206, 3.8f, 30, "ground");

        private const float Y = -74f;
        private const float FLOOR = -24f;
        private const int SEED = 6;

        private readonly uint[] _C;
        private readonly PxMath.Rng _r;
        private readonly PxParticles _ps;
        private readonly PxParticles _embers;
        private readonly PxShadowLib.Puffs _puffs;
        private readonly PxBits _bits;
        private readonly PxShadowLib.Drops _drops;
        private readonly List<PxShadowLib.Ripple> _ripples = new List<PxShadowLib.Ripple>();

        private float _t;

        public PxDarkExplosion()
        {
            _C = PxColor.Fit(PxShadowLib.Ramp(PxShadowLib.VOID), 8);
            _r = new PxMath.Rng(SEED);
            _ps = new PxParticles(SEED, null, new[] { PxColor.White, _C[7], _C[6], _C[5], _C[4] });
            _embers = new PxParticles(SEED, null, new[] { _C[7], _C[6], _C[5], _C[4], _C[3] });
            _puffs = new PxShadowLib.Puffs(_r,
                new[] { "#ffffff", "#f6eaff", "#cfa6ff", "#9d5cec", "#6f2cc0", "#461a84", "#2a1150", "#150c26", "#06040b" },
                new[] { "#" + HexMix(_C[3], _C[2], 0.5f), "#" + HexMix(_C[2], _C[1], 0.5f) },
                "#" + HexMix(_C[4], _C[2], 0.5f),
                new[] { "#" + Hex(_C[6]), "#" + Hex(_C[5]), "#" + Hex(_C[4]) }, x => FLOOR);
            _bits = new PxBits(null);
            _drops = new PxShadowLib.Drops(x => FLOOR, (x, y, v, s) =>
            {
                _ripples.Add(new PxShadowLib.Ripple { X = x, T0 = _t, Life = 0.7f, W = 1f });
                if (_r.Chance(0.4f))
                    _bits.Add(new PxBit
                    {
                        Kind = PxBitKind.Chunk, X = x, Y = y,
                        VX = _r.Range(-20f, 20f), VY = _r.Range(-10f, 20f),
                        G = 0.5f, Drag = 0.5f, Bounce = 0.3f, Life = 0.8f,
                        A = _r.Range(0f, PxMath.TAU), VA = _r.Range(-2f, 2f), S = 2f, Col = _C[5]
                    });
            }, 0.9f);
        }

        private static string Hex(uint c)
        {
            return ((c >> 16) & 255).ToString("x2") + ((c >> 8) & 255).ToString("x2") + (c & 255).ToString("x2");
        }

        private static string HexMix(uint a, uint b, float t) { return Hex(PxColor.Mix(a, b, t)); }

        public void Update(float dt)
        {
            _t += dt;
            if (_t < 0.55f)
            {
                for (int i = 0; i < (int)Math.Ceiling(dt * 260f); i++)
                {
                    float a = _r.Range(0f, PxMath.TAU), sp = (float)Math.Pow(_r.Next(), 1.6) * _r.Range(60f, 200f);
                    _ps.Spawn(PxKind.Streak, (float)Math.Cos(a) * 10f, Y + (float)Math.Sin(a) * 10f,
                        (float)Math.Cos(a) * sp, (float)Math.Sin(a) * sp - 40f, _r.Range(0.25f, 0.6f),
                        _r.Chance(0.5f) ? _C[7] : _C[6]);
                }
                if (_r.Chance(dt * 20f))
                    _puffs.Spawn(PxShadowLib.PuffKind.Flame, _r.Range(-6f, 6f), Y + _r.Range(-6f, 6f),
                        _r.Range(-20f, 20f), _r.Range(-30f, 20f), _r.Range(0.3f, 0.7f), _r.Range(2f, 4f), 0f, true);
            }
            else
            {
                PxShadowLib.Attract(_ps.List, 0, Y, 120f, 150f, 0.5f, 14f, dt, q => 1f, 340f);
                if (_r.Chance(dt * 16f))
                {
                    float a = _r.Range(0f, PxMath.TAU), D = _r.Range(40f, 110f), hgt = _r.Range(-30f, 30f);
                    _puffs.Spawn(PxShadowLib.PuffKind.Soot, (float)Math.Cos(a) * D, Y + (float)Math.Sin(a) * D + hgt,
                        _r.Range(-10f, 10f), _r.Range(0f, 20f), _r.Range(0.8f, 1.4f), _r.Range(3f, 6f));
                }
                if (_r.Chance(dt * 10f))
                {
                    float a = _r.Range(0f, PxMath.TAU), D = _r.Range(30f, 100f);
                    _bits.Add(new PxBit
                    {
                        Kind = PxBitKind.Chunk, X = (float)Math.Cos(a) * D, Y = Y + (float)Math.Sin(a) * D,
                        VX = _r.Range(-20f, 20f), VY = _r.Range(-30f, 10f),
                        G = _r.Range(0.3f, 0.6f), Drag = 0.5f, Bounce = 0.4f, Life = _r.Range(1f, 1.6f),
                        A = _r.Range(0f, PxMath.TAU), VA = _r.Range(-2f, 2f), S = _r.Range(3f, 5f),
                        Col = _r.Pick(new[] { _C[7], _C[6], _C[5] })
                    });
                }
            }
            if (_r.Chance(dt * 6f))
            {
                float a = _r.Range(0f, PxMath.TAU), D = _r.Range(60f, 120f), v = _r.Range(40f, 110f);
                _drops.Add((float)Math.Cos(a) * D, Y + (float)Math.Sin(a) * D * 0.5f + _r.Range(-20f, 20f),
                    (float)Math.Cos(a) * v, (float)Math.Sin(a) * v, _r.Chance(0.5f) ? 1f : 2f);
            }
            PxShadowLib.Attract(_ps.List, 0, Y, 160f, 120f, 0.6f, 12f, dt, q => q.Kind == PxKind.Mote ? 1f : 0f, 260f);

            _bits.Update(dt);
            _drops.Update(dt);
            _ps.Update(dt);
            _embers.Update(dt);
            _puffs.Update(dt);
        }

        public void DrawBack(PxPainter p)
        {
            _puffs.Draw(p, PxShadowLib.PuffKind.Soot, new PxShadowLib.PuffLight { X = 0, Y = Y, K = 0.3f, Reach = 90f });
            p.Glow(0, Y, 90f, _C[4], 0.18f);
        }

        public void Draw(PxPainter p)
        {
            _puffs.Draw(p, PxShadowLib.PuffKind.Flame);
            if (_t < 0.55f)
            {
                float u = _t / 0.55f;
                PxShadowLib.RingFast(p, 0, Y, 12f + 90f * PxMath.OutCubic(u), Math.Max(1f, 4f * (1f - u)),
                    u < 0.4f ? PxColor.White : _C[6], 1f - u);
                p.Shade(-20f, Y - 20f, 20f, Y + 20f, (x, y, o) =>
                {
                    float r = (float)Math.Sqrt(x * x + (y - Y) * (y - Y));
                    if (r > 16f) return;
                    float I = (1f - r / 16f) * (1f - u * 0.5f);
                    o.A = I;
                    o.C = r > 11f ? _C[1] : _C[0];
                });
                if (_t < 0.15f)
                {
                    float ring = 12f + _t * 220f;
                    PxShadowLib.RingFast(p, 0, Y, ring, 3f, _C[7], 1f - _t / 0.15f);
                }
            }
            else
            {
                // 黑核：被四周烟雾围住的漩涡，层叠的暗盘把中心咬空
                p.Shade(-26f, Y - 26f, 26f, Y + 26f, (x, y, o) =>
                {
                    float dx = x, dy = y - Y, r = (float)Math.Sqrt(dx * dx + dy * dy);
                    if (r > 26f) return;
                    float a = (float)Math.Atan2(dy, dx);
                    float spiral = (float)Math.Sin(a * 5f - (float)Math.PI * 2f * _t / 1.1f + r * 0.35f);
                    float I = Math.Max(0f, 1f - r / 26f);
                    if (r < 8f) return;
                    o.A = I;
                    o.C = spiral > 0.3f ? _C[2] : _C[1];
                });
                p.Circle(0, Y, 8f, _C[0]);
                for (int i = 0; i < 3; i++)
                {
                    float rr = 26f + i * 5f + (float)Math.Sin(_t * 3f + i) * 2f;
                    PxShadowLib.RingLight(p, 0, Y, rr, 3f, _C[4], 0.3f / (1f + i * 0.5f));
                }
            }
            // 抛散的碎片
            foreach (var b in _bits.List) PxShadowLib.Shard(p, b, _C, 0, Y, 0.25f);
            _ps.Draw(p);
            _embers.Draw(p);
            // 落地墨潭与涟漪
            PxShadowLib.FloorPool(p, _C, 60f, _t, _ripples);
        }
    }
}
