using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 冲锋枪连发（上游 projectiles/muzzle-smg）：每秒十二发持续开火——每发一记形状不同的白芯尖刺火光，
    /// 火星、烟缕层层堆积飘开，黄铜弹壳在地板上弹跳。112×72、原点 (56,66)、时长 1s 循环、地面背景。
    /// 火光叶片、火星、烟缕与弹壳配方改编自 Sprite Fusion 的开源枪口火焰
    /// （https://www.spritefusion.com/pixel-art-vfx/muzzle-flash），MIT License，Copyright (c) 2026 Hugo Duprez。
    /// 改编自 pixelfx（MIT，Copyright (c) 2026 Patch、Copyright (c) 2026 Hugo Duprez）。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxMuzzleSmg : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta("muzzle-smg", "冲锋枪连发", 112, 72, 56, 66, 1f, 30, "ground");

        private const int ShotsCount = 12;
        private const float F1 = 1f / 30f;
        private const float Height = 26f;
        private const int Seed = 6;

        private readonly uint[] _f;
        private readonly uint[] _b;
        private readonly uint[] _sm;
        private float _t;

        public PxMuzzleSmg()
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
        }

        // 每一发的存活副本：发 s 在 s*D/SHOTS 开火，age 未满 life 时回调 fn(s, age)
        private static void Shots(float t, float D, float life, Action<int, float> fn)
        {
            for (int s = 0; s < ShotsCount; s++)
            {
                for (float age = PxMath.Wrap(t - s * D / ShotsCount + 1e-7f, D); age < life; age += D)
                    fn(s, age);
            }
        }

        // 抛体闭式解：受重力 g、线性阻力 drag 后的位置与速度（上游 core/particles.js 的 fly/flyV）
        private static float[] Fly(float x, float y, float vx, float vy, float t, float g, float drag)
        {
            if (drag <= 0f) return new[] { x + vx * t, y + vy * t + 0.5f * g * t * t };
            float f = (1f - (float)Math.Exp(-drag * t)) / drag, vt = g / drag;
            return new[] { x + vx * f, y + vt * t + (vy - vt) * f };
        }

        private static float[] FlyV(float vx, float vy, float t, float g, float drag)
        {
            if (drag <= 0f) return new[] { vx, vy + g * t };
            float e = (float)Math.Exp(-drag * t), vt = g / drag;
            return new[] { vx * e, vt + (vy - vt) * e };
        }

        public void Update(float dt) { _t += dt; }

        public void DrawBack(PxPainter p) { }

        public void Draw(PxPainter p)
        {
            float t = _t % Meta.Duration;
            float D = Meta.Duration;
            float my = -Height;
            const float MX = 0f;
            float top = -Meta.Oy + 1;
            uint[] sp = { _f[7], _f[6], _f[4], _f[3] };

            // 最近一拍的光涌，用来点亮它照亮的烟
            float pop = 0f;
            Shots(t, D, 0.2f, (s, age) =>
                pop = Math.Max(pop, (float)Math.Exp(-(age + 0.008f) / 0.035f)));

            // 烟：每发留几缕推出、放慢、鼓胀升起，堆积成飘移的雾霭
            var puffs = new List<PxProjectileLib.PuffQ>();
            Shots(t, D, 2.2f, (s, age) =>
            {
                for (int j = 0; j < 3; j++)
                {
                    var r = PxArt.RngOf(Seed, s, j, 11);
                    float life = r.Range(1.5f, 2.2f), dl = j * 0.03f;
                    if (age < dl || age - dl >= life) continue;
                    float a = age - dl, k = a / life;
                    bool port = j == 2;
                    float vx = port ? r.Range(-12f, 6f) : r.Range(45f, 100f) * (1f - j * 0.4f);
                    float vy = port ? -r.Range(14f, 26f) : -r.Range(4f, 16f);
                    float x = (port ? -7f : MX + 3f) + vx * (1f - (float)Math.Exp(-3.2f * a)) / 3.2f
                        - r.Range(3f, 7f) * a * a + (float)Math.Sin(a * 2.1f + r.Range(0f, PxMath.TAU)) * a * 2.5f;
                    float y = (port ? my - 2f : my) + vy * (1f - (float)Math.Exp(-2.4f * a)) / 2.4f
                        - 0.5f * r.Range(9f, 16f) * a * a;
                    float rad = (port ? 1f : 1.2f) + r.Range(2f, 4.5f) * (1f - (float)Math.Exp(-1.4f * a));
                    if (y - rad < top + 1f) continue;
                    float edge = Math.Min(1f, (y - rad - top) / 12f);
                    puffs.Add(new PxProjectileLib.PuffQ
                    {
                        X = x, Y = y, R = rad,
                        A = Math.Min(1f, a * 10f) * (float)Math.Pow(1f - k, 1.6f) * (port ? 0.24f : 0.34f) * edge,
                        B = PxMath.Clamp(0.92f - k * 0.6f),
                        W = pop * (float)Math.Exp(-Math.Sqrt((x - MX) * (x - MX) + (y - my) * (y - my)) / 9f)
                    });
                }
            });
            PxProjectileLib.Cloud(p, puffs, _sm, new[]
            {
                _sm[0], PxColor.Mix(_f[1], _sm[1], 0.5f), PxColor.Mix(_f[2], _sm[2], 0.4f),
                _f[3], _f[4], _f[5], _f[7]
            }, 1.4f, 0.7f, null, 1.3f);

            // 弹壳：抛出向上向后、翻滚、地板弹跳，躺一会儿
            Shots(t, D, D, (s, age) =>
            {
                var r = PxArt.RngOf(Seed, s, 7);
                var k = PxProjectileLib.CasingAt(-7f, my - 1f, -r.Range(18f, 48f), -r.Range(85f, 135f),
                    r.Sign() * r.Range(20f, 32f), age, 850f, -0.5f, 0.42f, r.Range(0f, PxMath.TAU));
                PxProjectileLib.DrawCasing(p, k, _b, PxMath.Clamp((D - age) / 0.25f));
            });

            // 火光：白芯英雄帧，再接一帧更冷更小；每发形状都不同
            Shots(t, D, 2f * F1, (s, age) =>
            {
                var r = PxArt.RngOf(Seed, s);
                int f = age < F1 ? 1 : 2;
                float tilt = r.Range(-0.06f, 0.06f);
                var opts = new PxProjectileLib.FlashOpts
                {
                    Size = r.Range(0.95f, 1.2f), Spike0 = 12f, Spike1 = 21f, Diag0 = 6f, Diag1 = 11f,
                    Cross0 = 4f, Cross1 = 7.5f, Back0 = 2.5f, Back1 = 5f
                };
                var L = PxProjectileLib.FlashShape(r, f, opts);
                uint[] c = f == 1
                    ? new[] { PxColor.White, _f[7], _f[6], _f[3] }
                    : new[] { _f[7], _f[6], _f[4], _f[2] };
                PxProjectileLib.Flash(p, MX, my, tilt, L, c, s * 7 + f);
            });

            // 火星与未燃火药粒随每发向前喷出，放慢后下落
            Shots(t, D, 0.3f, (s, age) =>
            {
                for (int j = 0; j < 5; j++)
                {
                    var r = PxArt.RngOf(Seed, s, j, 11);
                    float life = r.Range(0.05f, 0.16f) * (j > 2 ? 1.8f : 1f);
                    if (age >= life) continue;
                    float a = r.Range(-0.3f, 0.3f), sp = r.Range(170f, 380f) * (j > 2 ? 0.5f : 1f);
                    var pos = Fly(MX + 2f, my, (float)Math.Cos(a) * sp, (float)Math.Sin(a) * sp, age, 420f, 2.2f);
                    var vel = FlyV((float)Math.Cos(a) * sp, (float)Math.Sin(a) * sp, age, 420f, 2.2f);
                    if (j > 2) p.Px(pos[0], pos[1], age / life < 0.5f ? _f[6] : _f[4]);
                    else
                        PxProjectileLib.Spark(p, pos[0], pos[1], vel[0], vel[1], 1f - age / life,
                            new[] { _f[7], _f[6], _f[4], _f[3] }, 0.45f, 0.011f);
                }
            });

            // 光：每发枪口一记热涌，地面与烟接住它
            Shots(t, D, 0.15f, (s, age) =>
            {
                float k = (float)Math.Exp(-(age + 0.008f) / 0.03f);
                p.Glow(MX + 4f, my, 26f, _f[4], 0.8f * k);
                p.Glow(MX + 2f, my, 7f, PxColor.White, 0.45f * k);
                p.Glow(MX + 2f, 0f, 12f, _f[4], 0.16f * k);
            });
        }
    }
}
