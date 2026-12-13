using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 火炮射击（上游 projectiles/cannonball）：炮口（原点上方 height 处）白闪一记、吐出火舌，
    /// 铁球抛物飞出、拖出细烟，一团粗大的硝烟滚滚涌出。208×116、原点 (48,102)、时长 3.8s 一次性、
    /// 地面背景。
    /// 火焰、火星与烟雾配方改编自 Sprite Fusion 的开源枪口火焰与爆炸
    /// （https://www.spritefusion.com/pixel-art-vfx/muzzle-flash），MIT License，Copyright (c) 2026 Hugo Duprez。
    /// 上游整体：pixelfx，MIT，Copyright (c) 2026 Patch、Copyright (c) 2026 Hugo Duprez。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxCannonball : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta("cannonball", "炮弹",
            208, 116, 48, 102, 3.8f, 30, "ground");

        private const float Ang = -0.32f;
        private const float F1 = 1f / 30f;
        private const float Height = 12f;

        private readonly uint[] _f;
        private readonly uint[] _sm;
        private readonly uint[] _ir;
        private readonly PxMath.Rng _r = new PxMath.Rng(4);
        private readonly PxParticles _ps;
        private readonly PxProjectileLib.Smoke _smoke;
        private readonly PxLights _lights = new PxLights();
        private readonly float[] _jit = new float[16];
        private readonly float _my;
        private readonly float _right;
        private readonly float _top;
        private readonly float _bvx;
        private float _bx, _by, _bvy;
        private bool _ballOut;
        private float _wisp;
        private float _t;

        public PxCannonball()
        {
            _f = PxColor.Fit(new[]
            {
                PxColor.Hex("#4a1712"), PxColor.Hex("#8a1f17"), PxColor.Hex("#c9281f"), PxColor.Hex("#f2561d"),
                PxColor.Hex("#ff8a2a"), PxColor.Hex("#ffc23d"), PxColor.Hex("#ffe26b"), PxColor.Hex("#fff3a6"),
                PxColor.White
            }, 9);
            _sm = PxColor.Fit(new[]
            {
                PxColor.Hex("#3a3542"), PxColor.Hex("#55505e"), PxColor.Hex("#736d7c"), PxColor.Hex("#938d9b"),
                PxColor.Hex("#b3adba"), PxColor.Hex("#d2cdd6"), PxColor.Hex("#ece8ee")
            }, 7);
            _ir = PxColor.Fit(new[]
            {
                PxColor.Hex("#141218"), PxColor.Hex("#2c2a34"), PxColor.Hex("#4c4a58"), PxColor.Hex("#8a8898")
            }, 4);
            _ps = new PxParticles(4, x => 0f, new[] { _f[7], _f[6], _f[4], _f[3] });
            _smoke = new PxProjectileLib.Smoke(_r);

            for (int i = 0; i < 16; i++) _jit[i] = _r.Next();

            _my = -Height;
            _right = Meta.W - Meta.Ox - 3f;
            _top = -Meta.Oy + 3f;
            float ca = (float)Math.Cos(Ang), sa = (float)Math.Sin(Ang);
            _bvx = ca * 330f;
            _bvy = sa * 330f;
            _bx = 4f;
            _by = _my;

            _lights.Add(12f, _my - 2f, 44f, PxColor.Hex("#ffb060"), 1f, 0.35f);
            _lights.Add(6f, _my, 18f, PxColor.White, 0.9f, 0.08f);

            // 随炮口抛出的燃烧填料与火星
            for (int i = 0; i < 22; i++)
            {
                float a = Ang + _r.Range(-0.45f, 0.45f), sp = _r.Range(140f, 380f);
                _ps.Spawn(PxKind.Spark, 6f, _my, (float)Math.Cos(a) * sp, (float)Math.Sin(a) * sp, _r.Range(0.1f, 0.4f));
            }
            for (int i = 0; i < 10; i++)
            {
                float a = Ang + _r.Range(-0.3f, 0.3f), sp = _r.Range(70f, 170f);
                _ps.Spawn(PxKind.Spark, 6f, _my, (float)Math.Cos(a) * sp, (float)Math.Sin(a) * sp, _r.Range(0.5f, 0.9f));
            }
            for (int i = 0; i < 8; i++)
            {
                float a = Ang + _r.Range(-0.5f, 0.3f), sp = _r.Range(40f, 110f);
                _ps.Spawn(PxKind.Ember, 8f, _my, (float)Math.Cos(a) * sp, (float)Math.Sin(a) * sp,
                    _r.Range(0.7f, 1.4f), _f[5], 2f);
            }
            // 炮口涌出的大股硝烟：先顶住、再翻卷、膨胀上升
            for (int i = 0; i < 34; i++)
            {
                float a = Ang + _r.Range(-0.4f, 0.35f);
                float sp = _r.Range(40f, 260f) * (i < 12 ? 1.1f : 0.75f);
                _smoke.Add(6f + _r.Range(0f, 6f), _my + _r.Range(-2f, 2f),
                    (float)Math.Cos(a) * sp, (float)Math.Sin(a) * sp,
                    _r.Range(3f, 4.5f), _r.Range(9f, 16f), _r.Range(2.7f, 3.5f),
                    _r.Range(0.6f, 0.75f), _r.Range(0.9f, 1f), 1f,
                    _r.Range(2.2f, 3.2f), _r.Range(7f, 13f), _r.Range(1.5f, 2.4f),
                    _r.Range(-1.2f, 0.4f), _r.Range(0f, 0.05f));
            }
        }

        public void Update(float dt)
        {
            _t += dt;
            if (!_ballOut)
            {
                float x0 = _bx, y0 = _by;
                float bvy = _bvy + 260f * dt;
                float bx = _bx + _bvx * dt;
                float by = _by + bvy * dt;
                // 铁球热皮上每飞两像素留下一缕细烟
                for (_wisp += (float)Math.Sqrt((bx - x0) * (bx - x0) + (by - y0) * (by - y0)) / 2f;
                     _wisp > 1f; _wisp--)
                {
                    float f = _r.Next();
                    float x = x0 + (bx - x0) * f, y = y0 + (by - y0) * f;
                    if (x < _right - 8f && x > 24f && _t < 0.6f)
                        _smoke.Add(x - 3f, y, -_bvx * 0.04f, -bvy * 0.04f, 1f,
                            _r.Range(2.5f, 3.6f) * (1f - _t), _r.Range(0.7f, 1.1f),
                            0.5f * (1f - _t), 0.95f, 0f, 2f, 5f, 2f);
                }
                // 回写球状态（字段只读形式存不下，这里用局部更新后的量判断出界）
                if (bx > _right || by < _top) _ballOut = true;
                _bvy = bvy;
                _bx = bx;
                _by = by;
            }
            _ps.Update(dt);
            _smoke.Update(dt);
            _lights.Update(dt);
        }

        public void DrawBack(PxPainter p)
        {
        }

        public void Draw(PxPainter p)
        {
            float pop = (float)Math.Exp(-(_t + 0.008f) / 0.06f);
            var list = _smoke.Puffs();
            foreach (var q in list) q.W *= 0.2f + pop * 1.3f;
            var wr = new[]
            {
                _sm[0], PxColor.Mix(_f[1], _sm[1], 0.5f), PxColor.Mix(_f[2], _sm[2], 0.45f),
                _f[3], _f[4], _f[6], _f[7]
            };
            PxProjectileLib.Cloud(p, list, _sm, wr, 1.35f, 0.86f, null, 1.3f);

            _ps.Draw(p);

            // 铁球：暗铁、受光月牙、火痕未褪时一点热光
            if (!_ballOut)
            {
                float x = _bx, y = _by;
                p.Circle(x, y, 3.2f, _ir[0]);
                p.Circle(x, y, 2.6f, _ir[1]);
                p.Circle(x - 0.7f, y - 0.7f, 1.8f, _ir[2]);
                p.Px(x - 1f, y - 1.5f, _ir[3]);
                p.Px(x - 2f, y - 1f, _ir[3]);
                p.Px(x + 1.5f, y + 1f, _t < 0.3f ? _f[5] : _ir[2]);
                p.Glow(x, y, 6f, _f[4], 0.45f * PxMath.Clamp(1f - _t / 0.5f));
            }

            // 炮口焰：头一帧白球火舌，随后是冷却、铺开的一大团燃气
            if (_t < 3f * F1)
            {
                int f = _t < F1 ? 1 : _t < 2f * F1 ? 2 : 3;
                float k = (f == 1 ? 1f : f == 2 ? 1.15f : 0.8f) * 1.3f;
                var lobes = new List<PxProjectileLib.Lobe>
                {
                    new PxProjectileLib.Lobe { Off = 0f, Ang = 0f, Len = 12f * k, Wid = 5f * k, Core = 0.55f },
                    new PxProjectileLib.Lobe { Off = 2f, Ang = 0f, Len = (24f + _jit[0] * 8f) * k, Wid = 2.2f * k, Core = 0.4f }
                };
                for (int i = 0; i < 6; i++)
                {
                    float a = (i < 3 ? -1f : 1f) * (0.4f + (i % 3) * 0.45f + _jit[i + 1] * 0.2f);
                    float down = (float)Math.Sin(Ang + a);
                    float len = (8f + _jit[i + 7] * 7f) * k * (f == 3 ? 0.7f : 1f);
                    if (down > 0.1f) len = Math.Min(len, (Height - 3f) / down);
                    lobes.Add(new PxProjectileLib.Lobe { Off = 2f, Ang = a, Len = len, Wid = 1.6f * k, Core = 0.25f });
                }
                uint[] c = f == 1
                    ? new[] { PxColor.White, _f[7], _f[6], _f[3] }
                    : f == 2
                        ? new[] { _f[7], _f[6], _f[4], _f[2] }
                        : new[] { _f[5], _f[4], _f[3], _f[1] };
                PxProjectileLib.Flash(p, 4f, _my, Ang, lobes, c, f);
                if (f == 1)
                {
                    p.Circle(7f, _my - 1f, 6.5f, PxColor.White);
                    PxArt.Ring(p, 7f, _my - 1f, 7.5f, 1f, _f[7]);
                }
            }

            _lights.Draw(p);
            p.Glow(14f, 0f, 22f, _f[4], 0.25f * pop);
        }
    }
}
