using System;
using System.Collections.Generic;

// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 落地后持续燃烧的小火堆（上游 sim.js 的 Blazes 移植）：每摊有寿命与强度，
    /// 按强度每秒吐 6~22 颗背层火苗，偶尔弹一颗余烬，绘制时是一颗跳动的心火加一圈光。
    /// </summary>
    public sealed class PxBlazes
    {
        public sealed class Blaze
        {
            public float X, Y, Life, Max, Acc, Power;
        }

        private static readonly uint[] Hot =
        {
            PxColor.Hex("#fff3a6"), PxColor.Hex("#ffe26b"), PxColor.Hex("#ff8a2a"), PxColor.Hex("#f2561d")
        };

        private readonly PxParticles _ps;
        private readonly List<Blaze> _list = new List<Blaze>();

        public PxBlazes(PxParticles ps) { _ps = ps; }

        public List<Blaze> List { get { return _list; } }
        public int Count { get { return _list.Count; } }

        public Blaze Add(float x, float y, float life, float power)
        {
            var b = new Blaze { X = x, Y = y, Life = life, Max = life, Acc = _ps.Rng.Next(), Power = power };
            _list.Add(b);
            return b;
        }

        public void Update(float dt)
        {
            var r = _ps.Rng;
            for (int i = _list.Count - 1; i >= 0; i--)
            {
                var b = _list[i];
                b.Life -= dt;
                if (b.Life <= 0f) { _list.RemoveAt(i); continue; }
                float k = b.Life / b.Max, intensity = b.Power * (k > 0.7f ? 1f : 0.35f + (k / 0.7f) * 0.65f);
                for (b.Acc += dt * (6f + 16f * intensity); b.Acc > 1f; b.Acc -= 1f)
                {
                    float s = r.Range(1.2f, 2.8f) * intensity;
                    _ps.Spawn(PxKind.Fire, b.X + r.Range(-1.5f, 1.5f), b.Y - s * 0.6f, r.Range(-6f, 6f), r.Range(-30f, -12f),
                        r.Range(0.28f, 0.6f), 0u, s, 0f, PxFlag.Back | (r.Chance(0.3f) ? PxFlag.Smokes : PxFlag.None));
                    if (r.Chance(0.06f))
                        _ps.Spawn(PxKind.Ember, b.X, b.Y - 1.5f, r.Range(-15f, 15f), r.Range(-45f, -15f),
                            r.Range(0.6f, 1.4f), Hot[2], 1f, 0f, PxFlag.Back);
                }
            }
        }

        public void DrawBack(PxPainter p)
        {
            foreach (var b in _list)
            {
                float k = b.Life / b.Max;
                p.Px(b.X, b.Y, k > 0.4f ? ((float)Math.Sin(b.Life * 31f + b.X) > 0f ? Hot[1] : Hot[2]) : Hot[3]);
                p.Glow(b.X, b.Y, 6f + 5f * k * b.Power, Hot[2], 0.3f * k * b.Power);
            }
        }
    }
}
