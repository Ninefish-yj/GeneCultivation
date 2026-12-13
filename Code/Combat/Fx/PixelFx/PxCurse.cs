using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 诅咒（上游 shadow/curse）：一团旋绕的黑雾裹住头部，两只眼睛忽隐忽现，黑烟与冷紫焰不断溢出，
    /// 碎骨悬在雾里、落灰成墨。112×124、原点 (56,108)、时长 3.4s 一次性、地面背景。
    /// 注：上游 actor=2，身体洪水填充与轮廓描边依赖角色 actor.mask；本工程无 actor 剪影，按 BRIEF 第 4 节
    /// 仅做无 actor 版本——头部一团黑雾替代，不画角色轮廓，此为已知差异。
    /// 改编自 pixelfx（MIT，Copyright (c) 2026 Patch、Copyright (c) 2026 Hugo Duprez）。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxCurse : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta("curse", "诅咒", 112, 124, 56, 108, 3.4f, 30, "ground");

        private const float CY = -60f;
        private const float CH = 22f;
        private const float FLOOR = -16f;
        private const int SEED = 9;

        private sealed class Eye { public float X, Y, Ph; }

        private readonly uint[] _C;
        private readonly PxMath.Rng _r;
        private readonly PxParticles _ps;
        private readonly PxParticles _embers;
        private readonly PxShadowLib.Puffs _puffs;
        private readonly PxBits _bits;
        private readonly List<Eye> _eyes = new List<Eye>();
        private readonly Dictionary<PxBit, bool> _dusted = new Dictionary<PxBit, bool>();

        private float _t;

        public PxCurse()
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
            _eyes.Add(new Eye { X = -7f, Y = -3f, Ph = _r.Range(0f, PxMath.TAU) });
            _eyes.Add(new Eye { X = 7f, Y = -3f, Ph = _r.Range(0f, PxMath.TAU) });
        }

        private static string Hex(uint c)
        {
            return ((c >> 16) & 255).ToString("x2") + ((c >> 8) & 255).ToString("x2") + (c & 255).ToString("x2");
        }

        private static string HexMix(uint a, uint b, float t) { return Hex(PxColor.Mix(a, b, t)); }

        public void Update(float dt)
        {
            _t += dt;
            if (_t > 0.15f)
            {
                for (int i = 0; i < 3; i++)
                {
                    _ps.Spawn(PxKind.Star, _r.Range(-10f, 10f), CY + _r.Range(-8f, 8f),
                        _r.Range(-20f, 20f), _r.Range(-30f, 0f), _r.Range(0.5f, 1f));
                    _embers.Spawn(PxKind.Ember, _r.Range(-10f, 10f), CY + _r.Range(-8f, 8f),
                        _r.Range(-10f, 10f), _r.Range(0f, 18f), _r.Range(0.4f, 0.8f));
                    _puffs.Spawn(PxShadowLib.PuffKind.Flame, _r.Range(-6f, 6f), CY + _r.Range(-6f, 6f),
                        _r.Range(-12f, 12f), _r.Range(-20f, 10f), _r.Range(0.3f, 0.7f), _r.Range(2f, 4f), 0f, true);
                }
            }
            if (_t > 0.5f && _t < 2.4f && _r.Chance(dt * 7f))
                _ps.Spawn(PxKind.Mote, 0f, CY, _r.Range(-40f, 40f), _r.Range(-30f, 10f), _r.Range(0.6f, 1.2f));

            PxShadowLib.Attract(_ps.List, 0, CY, 260f, 42f, 0.6f, 10f, dt,
                q => q.Kind == PxKind.Mote ? 1f : 0f, 300f);

            foreach (var b in _bits.List)
            {
                bool dusted;
                if (b.Rest && !(_dusted.TryGetValue(b, out dusted) && dusted))
                {
                    _dusted[b] = true;
                    _embers.Spawn(PxKind.Spark, b.X, b.Y, _r.Range(-20f, 20f), _r.Range(-10f, 20f), _r.Range(0.2f, 0.4f));
                }
            }
            _bits.Update(dt);
            _ps.Update(dt);
            _embers.Update(dt);
            _puffs.Update(dt);
        }

        public void DrawBack(PxPainter p)
        {
            _puffs.Draw(p, PxShadowLib.PuffKind.Soot, new PxShadowLib.PuffLight { X = 0, Y = CY, K = 0.3f, Reach = 50f });
            p.Glow(0, CY, 50f, _C[4], 0.16f);
        }

        public void Draw(PxPainter p)
        {
            // 无 actor 版本：跳过上游依赖 actor.mask 的身体洪水填充与轮廓描边。
            _puffs.Draw(p, PxShadowLib.PuffKind.Flame);
            // 两只眼睛，在黑雾里忽隐忽现
            foreach (var e in _eyes)
            {
                float ph = _t * 4f + e.Ph;
                float blink = (float)Math.Sin(ph) > 0.7f ? 0.4f : 1f;
                float x = e.X, y = e.Y + (float)Math.Sin(ph * 1.3f) * 0.5f;
                PxShadowLib.RingFast(p, x, y, 3.5f, 1.6f, PxColor.White, blink);
                PxShadowLib.RingFast(p, x, y, 2f, 1f, _C[7], blink * 0.8f);
                p.Glow(x, y, 8f, _C[7], 0.4f * blink);
            }
            // 头部一团旋绕的黑雾，顶与侧缘受光（替代上游 actor 头部剪影）
            p.Shade(-14f, CY - CH, 14f, CY + 8f, (x, y, o) =>
            {
                float dx = x, dy = y - CY, d = (float)Math.Sqrt(dx * dx + dy * dy);
                if (d > 14f) return;
                float I = 1f - d / 14f;
                float top = 1f - PxMath.Clamp((y - (CY - CH * 0.6f)) / 6f);
                float side = (float)Math.Sqrt(Math.Abs(dx) / 14f);
                float rim = Math.Max(top, side * 0.8f) * I;
                uint body = PxColor.Mix(_C[2], _C[1], 0.4f);
                o.C = rim > 0.25f ? PxColor.Mix(_C[4], body, rim) : body;
                o.A = Math.Min(1f, I * 2f);
            });
            if ((float)Math.Sin(_t * 2.4f) > 0.3f)
                PxShadowLib.RingFast(p, 0, CY - CH, 16f + 2f * (float)Math.Sin(_t * 3f), 1f, _C[6], 0.5f);
            // 黑雾滴下落地成墨斑
            _bits.Draw(p);
            _ps.Draw(p);
            _embers.Draw(p);
        }
    }
}
