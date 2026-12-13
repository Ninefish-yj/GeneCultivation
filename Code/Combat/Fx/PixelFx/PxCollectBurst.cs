using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 拾取迸发（上游 pickups/collect-burst）：拾取的一瞬——白闪与十字光、一圈细环先弹出去、
    /// 后面跟一圈软环；星芒沿弯曲路径甩出，减速、悬停、眨眼熄灭，尾迹渐淡。112×108、原点 (56,94)、
    /// 时长 1.35s 一次性、地面背景。
    /// 迸发（白闪、弹环、带短尾的星芒）改编自 Sprite Fusion 的开源拾取物
    /// （https://www.spritefusion.com/pixel-art-vfx/pickup），MIT License，Copyright (c) 2026 Hugo Duprez。
    /// 改编自 pixelfx（MIT，Copyright (c) 2026 Patch、Copyright (c) 2026 Hugo Duprez）。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxCollectBurst : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta("collect-burst", "拾取迸发", 112, 108, 56, 94, 1.35f, 30, "ground");

        private const float CY = -30f;

        private sealed class StarQ
        {
            public float X, Y, A, Sp, Turn, Life, Age, Size, Ph;
            public uint C;
            public List<float[]> Tr = new List<float[]>();
        }

        private sealed class MoteQ
        {
            public float X, Y, Vy, Life, D, W;
        }

        private readonly uint[] _c;
        private readonly List<StarQ> _stars = new List<StarQ>();
        private readonly List<MoteQ> _motes = new List<MoteQ>();
        private readonly PxLights _lights = new PxLights();
        private float _t;

        public PxCollectBurst(uint[] palette = null, int seed = 3)
        {
            _c = PxColor.Fit(palette ?? new[]
            {
                PxColor.Hex("#1a0516"), PxColor.Hex("#3d0a33"), PxColor.Hex("#701560"), PxColor.Hex("#b0228f"),
                PxColor.Hex("#f53cd1"), PxColor.Hex("#ff86e6"), PxColor.Hex("#ffd2f6"), PxColor.Hex("#ffffff")
            }, 8);
            var r = new PxMath.Rng(seed);
            _lights.Add(0f, CY, 36f, _c[5], 0.85f, 0.32f);
            _lights.Add(0f, CY, 14f, PxColor.White, 0.75f, 0.08f);
            // 星芒沿弯曲路径甩出：转向边飞边转，阻力减速
            for (int i = 0; i < 14; i++)
            {
                float a = (i / 14f) * PxMath.TAU + r.Range(-0.2f, 0.2f);
                float sp = r.Range(145f, 225f) * (i % 3 == 0 ? 1.12f : 0.85f);
                _stars.Add(new StarQ
                {
                    X = 0f, Y = CY, A = a, Sp = sp,
                    Turn = (i % 2 != 0 ? 1f : -1f) * r.Range(2.5f, 5f),
                    Life = r.Range(0.75f, 1.15f), Age = 0f,
                    Size = i % 3 == 0 ? 2.6f : r.Range(1.2f, 2f),
                    C = i % 4 == 0 ? PxColor.White : i % 2 != 0 ? _c[6] : _c[5],
                    Ph = r.Range(0f, PxMath.TAU)
                });
            }
            for (int i = 0; i < 7; i++)
                _motes.Add(new MoteQ
                {
                    X = r.Range(-8f, 8f), Y = CY + r.Range(-4f, 6f), Vy = -r.Range(12f, 30f),
                    Life = r.Range(0.5f, 0.9f), D = r.Range(0.05f, 0.25f), W = r.Range(0f, PxMath.TAU)
                });
        }

        public void Update(float dt)
        {
            _t += dt;
            foreach (var s in _stars)
            {
                if (s.Age > s.Life) continue;
                s.Age += dt;
                s.Tr.Insert(0, new[] { s.X, s.Y });
                if (s.Tr.Count > 4) s.Tr.RemoveAt(s.Tr.Count - 1);
                s.A += s.Turn * dt * Math.Max(0f, 1f - s.Age * 1.5f);
                s.Sp -= s.Sp * 4.3f * dt;
                s.X += (float)Math.Cos(s.A) * s.Sp * dt;
                s.Y += (float)Math.Sin(s.A) * s.Sp * dt + 6f * s.Age * dt;
                // 地面把它们弹回去
                if (s.Y > -2f) { s.Y = -2f; s.A = -Math.Abs(s.A); s.Sp *= 0.5f; }
            }
            _lights.Update(dt);
        }

        public void DrawBack(PxPainter p) { }

        public void Draw(PxPainter p)
        {
            float t = Math.Min(_t, Meta.Duration);
            // 白闪：一颗白盘 + 十字光，几帧内消失
            if (t < 0.07f) p.Circle(0f, CY, 5.5f * (1f - t / 0.07f) + 1f, PxColor.White);
            if (t < 0.16f)
            {
                float k = 1f - t / 0.16f;
                float L = 26f * PxMath.OutCubic(Math.Min(1f, t / 0.03f + 0.4f)) * k;
                var arms = new[] { new[] { 1f, 0f, 1f }, new[] { -1f, 0f, 1f }, new[] { 0f, 1f, 0.6f }, new[] { 0f, -1f, 0.6f } };
                foreach (var arm in arms)
                    p.Line(0f, CY, arm[0] * L * arm[2], CY + arm[1] * L * arm[2],
                        u => u < 0.3f ? PxColor.White : u < 0.65f ? _c[6] : _c[5],
                        u => (u < 0.5f ? 1f : (1f - u) * 2f) * (0.5f + k));
                p.Glow(0f, CY, 20f * k + 4f, _c[5], 0.6f * k);
            }
            // 细环快速弹出，后面跟一圈软环
            float u1 = t / 0.32f;
            if (u1 < 1f)
            {
                float r = 3f + 23f * PxMath.OutExpo(u1);
                PxArt.Ring(p, 0f, CY, r, 1f, u1 < 0.3f ? PxColor.White : _c[6], 1.3f - u1 * 1.2f);
                p.GlowRing(0f, CY, r, 4f, _c[5], 0.4f * (1f - u1));
            }
            float u2 = (t - 0.04f) / 0.5f;
            if (u2 > 0f && u2 < 1f)
            {
                float r = 2f + 16f * PxMath.OutCubic(u2);
                PxArt.Ring(p, 0f, CY, r, Math.Max(1f, 2.6f * (1f - u2)), _c[5], 1f - u2);
            }
            // 星芒：短尾，悬停时闪烁，眨眼熄灭
            foreach (var s in _stars)
            {
                if (s.Age > s.Life) continue;
                float k = 1f - s.Age / s.Life;
                float tw = 0.65f + 0.35f * (float)Math.Sin(s.Age * 26f + s.Ph);
                for (int i = 0; i < s.Tr.Count; i++)
                {
                    var tp = s.Tr[i];
                    if (i > 0) p.Dot(tp[0], tp[1], i < 2 ? _c[5] : _c[4], (1f - i / 4f) * k * 1.4f);
                }
                if (k < 0.3f && (float)Math.Sin(s.Age * 40f + s.Ph) < 0f) continue;
                PxPickupLib.Glint(p, s.X, s.Y, (float)Math.Round(s.Size * tw * Math.Min(1f, k * 2.5f)), s.C, 0.45f * k);
            }
            // 之后缓缓上浮的微尘
            foreach (var m in _motes)
            {
                float a = t - m.D;
                if (a < 0f || a > m.Life) continue;
                float k = 1f - a / m.Life;
                float x = m.X + (float)Math.Sin(a * 6f + m.W) * 1.5f;
                float y = m.Y + m.Vy * a;
                p.Dot(x, y, k > 0.5f ? _c[6] : _c[5], k * 1.5f);
                p.Glow(x + 0.5f, y + 0.5f, 3f, _c[5], 0.3f * k);
            }
            _lights.Draw(p);
        }
    }
}
