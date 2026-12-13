using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 抓握之手（上游 shadow/grasping-hands）：数条黑雾手臂从两侧探出，分段扭动、探向身前，攥住后指节收拢、松手消散。
    /// 200×116、原点 (100,100)、时长 3.1s 一次性、地面背景。
    /// 改编自 pixelfx（MIT，Copyright (c) 2026 Patch、Copyright (c) 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxGraspingHands : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta("grasping-hands", "抓握之手", 200, 116, 100, 100, 3.1f, 30, "ground");

        private const float FLOOR = -18f;
        private const int SEED = 5;

        private sealed class Arm
        {
            public float X, Y, Len, A, Seed, U, Grip, Free, Emit;
            public int Segs;
        }

        private readonly uint[] _C;
        private readonly PxMath.Rng _r;
        private readonly List<Arm> _arms = new List<Arm>();
        private readonly PxParticles _ps;
        private readonly PxParticles _embers;
        private readonly PxShadowLib.Puffs _puffs;
        private readonly PxBits _bits;

        private float _t;

        public PxGraspingHands()
        {
            _C = PxColor.Fit(PxShadowLib.Ramp(PxShadowLib.VOID), 8);
            _r = new PxMath.Rng(SEED);
            _ps = new PxParticles(SEED, null, new[] { PxColor.White, _C[7], _C[6], _C[5] });
            _embers = new PxParticles(SEED, null, new[] { _C[7], _C[6], _C[5], _C[4] });
            _puffs = new PxShadowLib.Puffs(_r,
                new[] { "#ffffff", "#f6eaff", "#cfa6ff", "#9d5cec", "#6f2cc0", "#461a84", "#2a1150", "#150c26", "#06040b" },
                new[] { "#" + HexMix(_C[3], _C[2], 0.5f), "#" + HexMix(_C[2], _C[1], 0.5f) },
                "#" + HexMix(_C[4], _C[2], 0.5f),
                new[] { "#" + Hex(_C[6]), "#" + Hex(_C[5]), "#" + Hex(_C[4]) }, x => FLOOR);
            _bits = new PxBits(null);

            int n = SEED != 0 ? 6 : 5;
            for (int i = 0; i < n; i++)
            {
                bool side = SEED != 0;
                var a = new Arm
                {
                    X = side ? _r.Range(48f, 94f) : _r.Range(-94f, -48f),
                    Y = _r.Range(-20f, 20f),
                    Len = _r.Range(44f, 64f),
                    Seed = _r.Next() * 100f,
                    Free = 1f,
                    Emit = 0f,
                    A = _r.Range(side ? -0.35f : (float)Math.PI - 0.35f, side ? 0.35f : (float)Math.PI + 0.35f)
                };
                a.Segs = (int)Math.Round(a.Len / 6f) + 2;
                _arms.Add(a);
            }
        }

        private static string Hex(uint c)
        {
            return ((c >> 16) & 255).ToString("x2") + ((c >> 8) & 255).ToString("x2") + (c & 255).ToString("x2");
        }

        private static string HexMix(uint a, uint b, float t) { return Hex(PxColor.Mix(a, b, t)); }

        private (float x, float y, float ang) Joint(Arm a, float u)
        {
            float len = a.Len * u, seg = len / a.Segs;
            float x = a.X, y = a.Y, ang = a.A;
            for (int s = 0; s < a.Segs; s++)
            {
                float segLen = Math.Min(seg, len - s * seg);
                ang += (float)Math.Sin(a.Seed + _t * 4f + s) * 0.05f;
                x += (float)Math.Cos(ang) * segLen;
                y += (float)Math.Sin(ang) * segLen;
            }
            return (x, y, ang);
        }

        public void Update(float dt)
        {
            _t += dt;
            for (int i = _arms.Count - 1; i >= 0; i--)
            {
                var a = _arms[i];
                if (a.Free <= 0f) continue;
                a.Emit -= dt;
                if (a.U < 1f)
                {
                    a.U = Math.Min(1f, a.U + dt / 1.3f);
                    a.Grip = Math.Max(0f, a.Grip - dt * 0.8f);
                }
                else
                {
                    a.Grip = Math.Min(1f, a.Grip + dt * 1.6f);
                    a.A += (float)Math.Sin(_t * 5f + a.Seed) * 0.12f * dt;
                }
                var j = Joint(a, a.U);
                if (a.Emit <= 0f)
                {
                    _ps.Spawn(PxKind.Spark, j.x, j.y, _r.Range(-20f, 20f), _r.Range(-30f, 10f), _r.Range(0.1f, 0.3f));
                    _embers.Spawn(PxKind.Ember, j.x, j.y, _r.Range(-8f, 8f), _r.Range(0f, 18f), _r.Range(0.4f, 0.8f));
                    a.Emit = _r.Range(0.06f, 0.16f);
                }
                if (a.Free < 1f)
                {
                    a.Free -= dt;
                    if (a.Free <= 0f)
                    {
                        _ps.Spawn(PxKind.Spark, j.x, j.y, _r.Range(-60f, 60f), _r.Range(-80f, 20f), _r.Range(0.2f, 0.4f));
                        _puffs.Spawn(PxShadowLib.PuffKind.Soot, j.x, j.y, _r.Range(-10f, 10f), -_r.Range(10f, 24f), _r.Range(0.7f, 1.2f), _r.Range(3f, 5f));
                    }
                }
                if (a.U >= 1f && a.Grip >= 1f && a.Free >= 1f && _r.Chance(dt * 2.4f))
                    a.Free = 0.5f;
            }
            _bits.Update(dt);
            _ps.Update(dt);
            _embers.Update(dt);
            _puffs.Update(dt);
        }

        private void Grasp(PxPainter p, Arm a, float hx, float hy, float grip)
        {
            float tx = a.X + (float)Math.Cos(a.A) * a.Len * 0.5f;
            float ty = a.Y + (float)Math.Sin(a.A) * a.Len * 0.5f;
            float reach = Math.Max(2f, Math.Abs(hx - tx) * grip * 0.3f);
            float fx = hx - tx, fy = hy - ty;
            if (Math.Abs(fx) < reach) fx = 0f; else fx -= Math.Sign(fx) * reach;
            if (Math.Abs(fy) < reach) fy = 0f; else fy -= Math.Sign(fy) * reach;
            p.Line(a.X, a.Y, tx, ty, _C[1], 1f);
            p.Line(tx, ty, hx, hy, _C[2], 1f);
            p.Px(tx, ty, _C[2]);
            p.Dot(hx, hy, _C[3], 0.9f);
            if (grip > 0.5f)
            {
                for (int f = -1; f <= 1; f++)
                    p.Line(hx + f * 2f, hy, hx + f * 2f + (float)Math.Cos(a.A) * 4f, hy + (float)Math.Sin(a.A) * 4f, _C[2], 1f);
            }
            p.Line(hx, hy, hx + fx, hy + fy, _C[2], 1f);
        }

        public void DrawBack(PxPainter p)
        {
            _puffs.Draw(p, PxShadowLib.PuffKind.Soot, new PxShadowLib.PuffLight { X = 0, Y = 0, K = 0.25f, Reach = 80f });
            p.Glow(0, -2, 66f, _C[4], 0.16f);
        }

        public void Draw(PxPainter p)
        {
            foreach (var a in _arms)
            {
                var j = Joint(a, a.U);
                Grasp(p, a, j.x, j.y, a.Grip);
                if (a.U >= 1f)
                {
                    var j2 = Joint(a, Math.Max(0f, a.U - 0.12f));
                    p.Line(j2.x, j2.y, j.x, j.y, _C[2], 1f);
                    p.Glow(j.x, j.y, 10f, _C[5], 0.25f * a.Grip);
                    if (a.Grip > 0.5f)
                    {
                        p.Circle(j.x, j.y, 4f + 2f * a.Grip, _C[4], 0.25f);
                        PxShadowLib.RingLight(p, j.x, j.y, 4f + 2f * a.Grip, 2f, _C[6], 0.3f * a.Grip);
                    }
                }
            }
            _bits.Draw(p);
            _puffs.Draw(p, PxShadowLib.PuffKind.Flame);
            _ps.Draw(p);
            _embers.Draw(p);
        }
    }
}
