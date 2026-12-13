using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 霰弹枪开火（上游 projectiles/muzzle-shotgun）：一片宽大参差的火焰扇面，弹丸曳迹，一团厚重翻滚的烟，
    /// 泵壳抛出一枚红弹壳。160×88、原点 (44,82)、时长 3.2s 一次性、地面背景。
    /// 火焰叶片、火星、烟团与弹壳配方改编自 Sprite Fusion 的开源枪口火焰
    /// （https://www.spritefusion.com/pixel-art-vfx/muzzle-flash），MIT License，Copyright (c) 2026 Hugo Duprez。
    /// 改编自 pixelfx（MIT，Copyright (c) 2026 Patch、Copyright (c) 2026 Hugo Duprez）。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxMuzzleShotgun : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta("muzzle-shotgun", "霰弹枪开火", 160, 88, 44, 82, 3.2f, 30, "ground");

        private const float F1 = 1f / 30f;
        private const float Height = 26f;
        private const int Seed = 5;

        private sealed class Pellet { public float A, V, D0; }

        private readonly uint[] _f;
        private readonly uint[] _sm;
        private readonly uint[] _sh;
        private readonly PxMath.Rng _r;
        private readonly PxParticles _ps;
        private readonly PxProjectileLib.Smoke _smoke;
        private readonly float[] _jit;
        private readonly List<Pellet> _pellets = new List<Pellet>();
        private readonly float _shellT0;
        private readonly float _shellVx, _shellVy, _shellVa, _shellA0;
        private readonly float _right;
        private float _t;

        public PxMuzzleShotgun()
        {
            _f = PxColor.Fit(new[]
            {
                PxColor.Hex("#4a1712"), PxColor.Hex("#8a1f17"), PxColor.Hex("#c9281f"), PxColor.Hex("#f2561d"),
                PxColor.Hex("#ff8a2a"), PxColor.Hex("#ffc23d"), PxColor.Hex("#ffe26b"), PxColor.Hex("#fff3a6"),
                PxColor.White
            }, 9);
            _sm = PxColor.Fit(new[]
            {
                PxColor.Hex("#221e2a"), PxColor.Hex("#36313f"), PxColor.Hex("#4e4858"), PxColor.Hex("#6a6474"),
                PxColor.Hex("#888192"), PxColor.Hex("#a8a1b1"), PxColor.Hex("#c8c1cf")
            }, 7);
            _sh = PxColor.Fit(new[]
            {
                PxColor.Hex("#4a0f14"), PxColor.Hex("#9a1e22"), PxColor.Hex("#d8423a"), PxColor.Hex("#8c5c1c"),
                PxColor.Hex("#e9b54a")
            }, 5);
            _r = new PxMath.Rng(Seed);
            _ps = new PxParticles(Seed, x => 0f, new[] { _f[7], _f[6], _f[4], _f[3] });
            _smoke = new PxProjectileLib.Smoke(_r);
            _right = Meta.W - Meta.Ox - 2;

            _jit = new float[32];
            for (int i = 0; i < 32; i++) _jit[i] = _r.Next();

            for (int i = 0; i < 10; i++)
                _pellets.Add(new Pellet { A = _r.Range(-0.13f, 0.13f), V = _r.Range(900f, 1150f), D0 = _r.Range(0f, 4f) });

            // 火星与燃烧的药垫，甩得很开
            for (int i = 0; i < 16; i++)
            {
                float a = _r.Range(-0.55f, 0.55f), sp = _r.Range(180f, 460f);
                _ps.Spawn(PxKind.Spark, 4f, -Height, (float)Math.Cos(a) * sp, (float)Math.Sin(a) * sp - 20f, _r.Range(0.08f, 0.3f));
            }
            for (int i = 0; i < 7; i++)
            {
                float a = _r.Range(-0.5f, 0.3f), sp = _r.Range(70f, 200f);
                _ps.Spawn(PxKind.Ember, 4f, -Height, (float)Math.Cos(a) * sp, (float)Math.Sin(a) * sp,
                    _r.Range(0.4f, 0.9f), _f[5]);
            }

            // 烟：一股厚重燃气向前推出、放慢、翻滚、鼓胀升起，最先的几团被火光照亮
            for (int i = 0; i < 26; i++)
            {
                float a = _r.Range(-0.45f, 0.35f), sp = _r.Range(60f, 230f) * (i < 8 ? 1.15f : 0.8f);
                _smoke.Add(4f + _r.Range(0f, 4f), -Height + _r.Range(-1.5f, 1.5f),
                    (float)Math.Cos(a) * sp, (float)Math.Sin(a) * sp,
                    _r.Range(2.5f, 3.5f), _r.Range(7f, 12.5f), _r.Range(2.1f, 2.9f),
                    _r.Range(0.55f, 0.72f), b: _r.Range(0.9f, 1f), warm: 1f,
                    drag: _r.Range(2.6f, 3.6f), rise: _r.Range(9f, 15f), grow: _r.Range(1.8f, 2.8f),
                    delay: _r.Range(0f, 0.04f));
            }
            for (int i = 0; i < 6; i++)
                _smoke.Add(2f, -Height, _r.Range(15f, 50f), -_r.Range(10f, 25f), 1.5f, _r.Range(4f, 6f),
                    _r.Range(1.8f, 2.4f), 0.5f, b: 1f, drag: 2f, rise: 10f,
                    curl: -_r.Range(1.5f, 3f), warm: 0.6f, delay: 0.08f + i * 0.05f);

            // 泵壳隔一拍把空弹壳抛出
            _shellT0 = 0.42f;
            _shellVx = -_r.Range(30f, 55f);
            _shellVy = -_r.Range(110f, 150f);
            _shellVa = _r.Sign() * _r.Range(16f, 24f);
            _shellA0 = _r.Range(0f, 6.28f);
        }

        // 扇面：枪口一颗火团，锥面上参差伸出火舌，各自长短
        private List<PxProjectileLib.Lobe> Fan(int f)
        {
            float k = f == 1 ? 1f : f == 2 ? 0.82f : 0.55f;
            float w = f == 1 ? 1f : 1.25f;
            var L = new List<PxProjectileLib.Lobe>
            {
                new PxProjectileLib.Lobe { Off = 0.5f, Ang = 0f, Len = 11f * k, Wid = 3.6f * w, Core = 0.5f }
            };
            for (int i = 0; i < 9; i++)
            {
                float u = i / 8f - 0.5f;
                float a = u * 1.15f + _jit[i * 3] * 0.12f;
                float len = (17f + 11f * (1f - Math.Abs(u) * 1.4f) + _jit[i * 3 + 1] * 7f) * k;
                L.Add(new PxProjectileLib.Lobe
                {
                    Off = 2f, Ang = a, Len = len, Wid = (1.7f + _jit[i * 3 + 2]) * w, Core = f == 1 ? 0.32f : 0f
                });
            }
            if (f == 1)
            {
                for (int s = -1; s <= 1; s += 2)
                {
                    float a = s * (1.6f + _jit[27 + (s > 0 ? 1 : 0)] * 0.4f);
                    L.Add(new PxProjectileLib.Lobe { Off = 1f, Ang = a, Len = 5f + _jit[29] * 3f, Wid = 1.2f, Core = 0f });
                }
            }
            return L;
        }

        public void Update(float dt)
        {
            _t += dt;
            _ps.Update(dt);
            _smoke.Update(dt);
        }

        public void DrawBack(PxPainter p) { }

        public void Draw(PxPainter p)
        {
            float my = -Height;
            float pop = (float)Math.Exp(-(_t + 0.008f) / 0.05f);
            var list = _smoke.Puffs();
            foreach (var q in list) q.W *= 0.25f + pop * 1.2f;
            PxProjectileLib.Cloud(p, list, _sm, new[]
            {
                _sm[0], PxColor.Mix(_f[1], _sm[1], 0.5f), PxColor.Mix(_f[2], _sm[2], 0.4f),
                _f[3], _f[4], _f[5], _f[7]
            }, 1.4f, 0.86f, null, 1.4f);

            // 弹壳：红壳铜头，向上向后翻滚、弹跳、躺一会儿
            if (_t > _shellT0 && _t < Meta.Duration - 0.05f)
            {
                var k = PxProjectileLib.CasingAt(-9f, my, _shellVx, _shellVy, _shellVa, _t - _shellT0,
                    850f, -1f, 0.35f, _shellA0);
                float ca = (float)Math.Cos(k.A), sa = (float)Math.Sin(k.A);
                float fade = PxMath.Clamp((Meta.Duration - 0.05f - _t) / 0.3f);
                for (float d = -1.5f; d <= 1.5f; d += 0.5f)
                {
                    uint c = d > 0.8f ? (d > 1.2f ? _sh[4] : _sh[3]) : d > -0.6f ? _sh[2] : _sh[1];
                    p.Dot(k.X + ca * d, k.Y + sa * d - 0.5f, c, fade);
                }
                for (float d = -1f; d <= 1f; d += 0.5f)
                    p.Dot(k.X + ca * d - sa, k.Y + sa * d + ca - 0.5f, d > 0.6f ? _sh[3] : _sh[0], fade);
                if (k.Hit >= 0f && k.Hit < 0.07f)
                    p.Glow(k.X, k.Y, 5f, _sh[4], 0.5f * (1f - k.Hit / 0.07f));
            }

            // 火光：白热英雄帧，扇面随燃气鼓起逐帧冷却铺开
            if (_t < 3f * F1)
            {
                int f = _t < F1 ? 1 : _t < 2f * F1 ? 2 : 3;
                uint[] c = f == 1
                    ? new[] { PxColor.White, _f[7], _f[6], _f[3] }
                    : f == 2
                        ? new[] { _f[7], _f[6], _f[4], _f[2] }
                        : new[] { _f[5], _f[4], _f[3], _f[1] };
                PxProjectileLib.Flash(p, 0f, my, 0f, Fan(f), c, f + 9);
            }

            // 弹丸：热头拖着尾迹冷却成橙，到画布边缘裁掉
            if (_t < 0.2f)
            {
                foreach (var q in _pellets)
                {
                    float head = 6f + q.D0 + q.V * _t;
                    float tail = Math.Max(4f, head - 26f);
                    float ca = (float)Math.Cos(q.A), sa = (float)Math.Sin(q.A);
                    for (float d = tail; d <= head; d += 0.5f)
                    {
                        float x = ca * d;
                        if (x > _right) break;
                        float u = (d - tail) / Math.Max(1f, head - tail);
                        p.Dot(x, my + sa * d, u > 0.85f ? PxColor.White : u > 0.5f ? _f[6] : _f[4], u > 0.3f ? 1f : u / 0.3f);
                    }
                    if (ca * head < _right) p.Glow(ca * head, my + sa * head, 4f, _f[6], 0.5f);
                }
            }
            _ps.Draw(p);

            // 光：淹没地面的大爆发、白心、地面接住的一抹
            p.Glow(8f, my, 46f, _f[4], 0.95f * pop);
            p.Glow(4f, my, 12f, PxColor.White, 0.6f * pop);
            p.Glow(10f, 0f, 30f, _f[4], 0.28f * pop);
        }
    }
}
