using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 曳光弹（上游 projectiles/bullet-tracer）：一枚白热弹头疾飞，身后拖出长长的曳光——近弹头是白芯、
    /// 金橙焰体，远端一缕冷却到暗红的断续轨迹，一路抖落火星与一丝青烟。200×40、原点 (184,18)、
    /// 时长 0.6s 循环、夜空背景。
    /// 火星与拖尾配方改编自 Sprite Fusion 的开源反弹冲击特效
    /// （https://www.spritefusion.com/pixel-art-vfx/impact），MIT License，Copyright (c) 2026 Hugo Duprez。
    /// 上游整体：pixelfx，MIT，Copyright (c) 2026 Patch、Copyright (c) 2026 Hugo Duprez。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxBulletTracer : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta("bullet-tracer", "曳光弹",
            200, 40, 184, 18, 0.6f, 30, "sky");

        // 弹头（朝右，尖端在 (0,0)）：w 白、p 亮白、y 金黄、o 橙边
        private static readonly string[] Slug =
        {
            "..oyyp..",
            ".ypwwwwp",
            "ywwwwwww",
            ".ypwwwwp",
            "..oyyp.."
        };

        private readonly uint[] _f;
        private readonly uint[] _sm;
        private readonly float _length = 120f;
        private readonly float _speed = 520f;
        private readonly int _seed = 4;
        private float _t;

        public PxBulletTracer()
        {
            _f = PxColor.Fit(new[]
            {
                PxColor.Hex("#4a1712"), PxColor.Hex("#8a1f17"), PxColor.Hex("#c9281f"), PxColor.Hex("#f2561d"),
                PxColor.Hex("#ff8a2a"), PxColor.Hex("#ffc23d"), PxColor.Hex("#ffe26b"), PxColor.Hex("#fff3a6"),
                PxColor.White
            }, 9);
            _sm = PxColor.Fit(new[]
            {
                PxColor.Hex("#2e2a36"), PxColor.Hex("#46404f"), PxColor.Hex("#625b6b"),
                PxColor.Hex("#817a8a"), PxColor.Hex("#a39caa")
            }, 5);
        }

        public void Update(float dt)
        {
            _t += dt;
        }

        public void DrawBack(PxPainter p)
        {
        }

        public void Draw(PxPainter p)
        {
            float t = _t % Meta.Duration;
            float d = Meta.Duration, L = _length, V = _speed;
            int S = _seed;
            float ph = PxMath.TAU * t / d;
            int fr = (int)Math.Floor(t * 30f + 1e-6f);
            float left = -Meta.Ox + 2f;

            // 曳光冷端拖出的一缕青烟，越往后越细、越抖
            var puffs = new List<PxProjectileLib.PuffQ>();
            PxProjectileLib.Beat(t, d, 18, S + 7, r => r.Range(0.5f, 0.7f), (age, life, r, idx) =>
            {
                float k = age / life;
                float x = -L * r.Range(0.45f, 0.8f) - age * 90f;
                float y = 0.5f + (float)Math.Sin(age * 6f + r.Range(0f, PxMath.TAU)) * age * 3f - age * age * 8f;
                if (x < left + 6f) return;
                puffs.Add(new PxProjectileLib.PuffQ
                {
                    X = x, Y = y,
                    R = 1.2f + age * 4f,
                    A = 0.55f * (1f - k) * Math.Min(1f, age * 8f) * PxMath.Smooth(left, left + 30f, x),
                    B = 0.95f - k * 0.4f,
                    W = 0f
                });
            });
            PxProjectileLib.Cloud(p, puffs, _sm, _sm, 1.2f, 0.6f);

            // 近弹头的燃烧气体：白芯、金橙焰体；亮度沿程脉动，冷端断成虚点
            float Hot = L * 0.32f;
            float Heat(float dd)
            {
                return 1f - (float)Math.Pow(dd / L, 0.8f)
                    + PxMath.Noise(dd * 0.12f - t * 40f, S) * 0.12f
                    + 0.08f * (float)Math.Sin(dd * 0.35f - ph * 9f);
            }
            float YAt(float dd)
            {
                return 0.5f + (float)Math.Sin(dd * 0.09f + ph * 2f) * (dd / L) * 0.8f;
            }

            p.Shade(-Hot - 1f, -4f, 1f, 5f, (x, y, o) =>
            {
                float dd = -x, u = dd / Hot;
                if (u < 0f || u > 1f) return;
                float w = 0.7f + 2.3f * (float)Math.Pow(1f - u, 1.4f) * (0.9f + 0.1f * (float)Math.Sin(dd * 0.8f - ph * 12f));
                float v = Math.Abs(y - YAt(dd)) / w;
                if (v > 1f) return;
                float h = Heat(dd);
                if (v < 0.38f) o.C = h > 0.8f ? PxColor.White : _f[7];
                else if (v < 0.7f) o.C = h > 0.75f ? _f[7] : h > 0.6f ? _f[6] : _f[5];
                else o.C = u < 0.5f ? _f[5] : _f[4];
            });

            for (float dd = Hot; dd <= L; dd += 0.5f)
            {
                float u = dd / L, h = Heat(dd);
                if (u > 0.55f && PxMath.Rand((int)Math.Floor(dd / 3f), fr, S) < (u - 0.55f) * 1.6f) continue;
                uint c = h > 0.55f ? _f[6] : h > 0.42f ? _f[5] : h > 0.3f ? _f[4] : h > 0.18f ? _f[3] : h > 0.08f ? _f[2] : _f[1];
                p.Dot(-dd, YAt(dd), c, u < 0.85f ? 1f : (1f - u) / 0.15f);
            }
            p.GlowLine(-2f, 1f, -L * 0.45f, 1f, 6f, _f[4], 0.35f);
            p.GlowLine(-2f, 1f, -L * 0.2f, 1f, 3f, _f[7], 0.3f);

            // 曳光上抖落的燃烧碎屑，落后下坠、一路冷却
            var sp = new uint[] { _f[7], _f[6], _f[4], _f[3] };
            PxProjectileLib.Beat(t, d, 16, S + 2, r => r.Range(0.1f, 0.28f), (age, life, r, idx) =>
            {
                float[] w = PxProjectileLib.Wake(
                    -r.Range(4f, L * 0.5f), 0.5f + r.Range(-0.5f, 1f),
                    -r.Range(10f, 80f), r.Range(-60f, 50f), age, V * 0.35f, 3f, 260f);
                if (w[0] > left + 8f)
                    PxProjectileLib.Spark(p, w[0], w[1], w[2], w[3], 1f - age / life, sp, 0.45f, 0.012f, 6f);
            });

            // 弹头：白热尖圆、淡边、尖端一点光
            PxArt.Sprite(p, Slug, ch =>
            {
                switch (ch)
                {
                    case 'w': return PxColor.White;
                    case 'p': return _f[7];
                    case 'y': return _f[6];
                    case 'o': return _f[5];
                    default: return 0u;
                }
            }, -1f, -1f);
            p.Glow(2f, 1f, 24f, _f[4], 0.5f);
            p.Glow(3f, 1f, 8f, PxColor.White, 0.55f);
        }
    }
}
