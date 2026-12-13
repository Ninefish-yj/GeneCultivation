using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 手枪射击（上游 projectiles/muzzle-pistol）：枪口一记带白芯的尖刺火光，火星溅出，一缕烟勾着向后上方卷，
    /// 一枚弹壳抛出、弹跳后躺定。96×72、原点 (44,66)、时长 1.8s 一次性、地面背景。
    /// 火光叶片、火星、烟团与弹壳配方改编自 Sprite Fusion 的开源枪口火焰
    /// （https://www.spritefusion.com/pixel-art-vfx/muzzle-flash），MIT License，Copyright (c) 2026 Hugo Duprez。
    /// 改编自 pixelfx（MIT，Copyright (c) 2026 Patch、Copyright (c) 2026 Hugo Duprez）。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxMuzzlePistol : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta("muzzle-pistol", "手枪射击", 96, 72, 44, 66, 1.8f, 30, "ground");

        private const float F1 = 1f / 30f;
        private const float Height = 26f;
        private const int Seed = 3;

        private readonly uint[] _f;
        private readonly uint[] _b;
        private readonly uint[] _sm;
        private readonly PxMath.Rng _r;
        private readonly PxParticles _ps;
        private readonly PxProjectileLib.Smoke _smoke;
        private readonly List<PxProjectileLib.Lobe> _lobes;
        private readonly float _tilt;
        private readonly int _shapeSeed;
        private readonly float _shellVx, _shellVy, _shellVa, _shellA0;
        private float _t;

        public PxMuzzlePistol()
        {
            _f = PxColor.Fit(new[]
            {
                PxColor.Hex("#4a1712"), PxColor.Hex("#8a1f17"), PxColor.Hex("#c9281f"), PxColor.Hex("#f2561d"),
                PxColor.Hex("#ff8a2a"), PxColor.Hex("#ffc23d"), PxColor.Hex("#ffe26b"), PxColor.Hex("#fff3a6"),
                PxColor.White
            }, 9);
            _b = PxColor.Fit(new[]
            {
                PxColor.Hex("#4a2e10"), PxColor.Hex("#8c5c1c"), PxColor.Hex("#d9a441"), PxColor.Hex("#ffe39a")
            }, 4);
            _sm = PxColor.Fit(new[]
            {
                PxColor.Hex("#26222e"), PxColor.Hex("#3b3644"), PxColor.Hex("#544e5e"), PxColor.Hex("#6f6979"),
                PxColor.Hex("#8c8596"), PxColor.Hex("#aca5b5"), PxColor.Hex("#cbc4d2")
            }, 7);
            _r = new PxMath.Rng(Seed);
            _ps = new PxParticles(Seed, x => 0f, new[] { _f[7], _f[6], _f[4], _f[3] });
            _smoke = new PxProjectileLib.Smoke(_r);

            _shapeSeed = _r.Int(0, 1000000);
            _tilt = _r.Range(-0.05f, 0.05f);

            // 火星向前喷出，几粒未燃尽的火药粒下落
            for (int i = 0; i < 6; i++)
            {
                float a = _r.Range(-0.3f, 0.3f), sp = _r.Range(180f, 400f);
                _ps.Spawn(PxKind.Spark, 3f, -Height, (float)Math.Cos(a) * sp, (float)Math.Sin(a) * sp, _r.Range(0.06f, 0.16f));
            }
            for (int i = 0; i < 5; i++)
            {
                float a = _r.Range(-0.35f, 0.25f), sp = _r.Range(60f, 160f);
                _ps.Spawn(PxKind.Ember, 3f, -Height, (float)Math.Cos(a) * sp, (float)Math.Sin(a) * sp,
                    _r.Range(0.25f, 0.5f), _f[5]);
            }

            // 一蓬燃气向前，随后一缕缕烟推出、放慢、勾回枪口上方
            for (int i = 0; i < 3; i++)
                _smoke.Add(3f, -Height, _r.Range(70f, 120f), _r.Range(-12f, 6f), 1.6f, _r.Range(4.5f, 6f),
                    _r.Range(0.8f, 1.05f), 0.55f, warm: 0.9f, drag: 3.5f, rise: 10f, delay: i * 0.012f);
            for (int i = 0; i < 14; i++)
            {
                float k = i / 13f;
                _smoke.Add(2f, -Height, 115f - 75f * k + _r.Range(-12f, 12f), -6f - 10f * k + _r.Range(-5f, 5f),
                    1.4f, (3.6f + k * 2.6f) * _r.Range(0.75f, 1.25f), 1.15f + k * 0.3f, 0.62f,
                    b: _r.Range(0.85f, 1f), warm: 0.7f, drag: 2.2f, rise: 6f,
                    curl: -4.4f + k * 1.8f + _r.Range(-0.5f, 0.5f), grow: 1.6f, delay: 0.02f + i * 0.022f);
            }
            _smoke.Add(-7f, -Height - 2f, -6f, -18f, 1.2f, 4f, 1.05f, 0.4f, rise: 8f, delay: 0.03f);

            _shellVx = -_r.Range(25f, 45f);
            _shellVy = -_r.Range(95f, 130f);
            _shellVa = _r.Sign() * _r.Range(22f, 32f);
            _shellA0 = _r.Range(0f, 6.28f);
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
            float pop = (float)Math.Exp(-(_t + 0.008f) / 0.035f);
            var list = _smoke.Puffs();
            foreach (var q in list) q.W *= 0.4f + pop;
            PxProjectileLib.Cloud(p, list, _sm, new[]
            {
                _sm[0], PxColor.Mix(_f[1], _sm[1], 0.5f), PxColor.Mix(_f[2], _sm[2], 0.4f),
                _f[3], _f[4], _f[5], _f[7]
            }, 1.5f, 0.8f, null, 1.4f);

            // 弹壳：出膛、向上向后翻滚，弹一两下，躺下淡出
            if (_t < Meta.Duration)
            {
                var casing = PxProjectileLib.CasingAt(-7f, my - 1f, _shellVx, _shellVy, _shellVa, _t,
                    850f, -0.5f, 0.42f, _shellA0);
                PxProjectileLib.DrawCasing(p, casing, _b, Math.Min(1f, (Meta.Duration - 0.05f - _t) / 0.3f));
            }

            // 火光：白芯英雄帧，再接一帧更冷更小的同形
            if (_t < 2f * F1)
            {
                int f = _t < F1 ? 1 : 2;
                var opts = new PxProjectileLib.FlashOpts
                {
                    Size = 1.15f, Spike0 = 15f, Spike1 = 22f, Diag0 = 7f, Diag1 = 12f,
                    Cross0 = 4.5f, Cross1 = 8f, Back0 = 3f, Back1 = 5.5f
                };
                var lobes = PxProjectileLib.FlashShape(PxArt.RngOf(_shapeSeed), f, opts);
                uint[] c = f == 1
                    ? new[] { PxColor.White, _f[7], _f[6], _f[3] }
                    : new[] { _f[7], _f[6], _f[4], _f[2] };
                PxProjectileLib.Flash(p, 0f, my, _tilt, lobes, c, f + Seed);
            }
            _ps.Draw(p);

            // 光：爆发的暖池、一点白心、落到地面的一抹
            p.Glow(4f, my, 30f, _f[4], 0.85f * pop);
            p.Glow(2f, my, 8f, PxColor.White, 0.5f * pop);
            p.Glow(4f, 0f, 16f, _f[4], 0.2f * pop);
        }
    }
}
