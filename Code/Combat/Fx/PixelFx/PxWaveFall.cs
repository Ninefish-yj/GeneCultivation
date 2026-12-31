using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 巨浪拍落（wave-fall，九律被动「三拍演出」水系 143 倾天落点母题）：一堵巨浪自画布上方垂直压落，
    /// 浪顶翻卷出白沫浪头、唇口前卷，浪身水柱自上而下、两侧水沫喷碎；砸到地面后泡沫水花向两侧铺开，
    /// 回落成地面薄水膜与飞溅水珠，雾汽淡出。轮廓是浪墙，不是整块蓝团。200×176、原点 (100,156)、1.3s。
    /// </summary>
    public sealed class PxWaveFall : IPxEffect, IPxDomainFieldEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta("wave-fall", "巨浪拍落",
            200, 176, 100, 156, 1.3f, 30, "ground");

        /// <summary>领域圈（边界环）在画布上的水平半径 px：92。</summary>
        public float DiskRadiusPx { get { return 92f; } }

        private const float SLAM = 0.45f, SPREAD = 0.55f, SETTLE = 0.95f;
        private const float G = 600f, HALF_W = 75f;

        private readonly uint[] _c;
        private readonly int _seed;
        private readonly PxMath.Rng _r;
        private readonly List<Drop> _drops = new List<Drop>();
        private readonly PxWaterLib.Mist _mist = new PxWaterLib.Mist();
        private float _t;
        private bool _spawned;

        private sealed class Drop
        {
            public float X, Y, VX, VY, Life, Max;
            public int Size;
        }

        public PxWaveFall() : this(null, 37) { }

        public PxWaveFall(uint[] palette = null, int seed = 37)
        {
            _seed = seed;
            _r = new PxMath.Rng(seed);
            _c = PxColor.Fit(palette ?? PxWaterLib.WaterRamp(), 8);
        }

        private float Fade()
        {
            float inK = PxMath.Smooth(0f, 0.08f, _t);
            float outK = 1f - PxMath.Smooth(SETTLE, Meta.Duration - 0.05f, _t);
            return inK * outK;
        }

        private void SpawnSlam()
        {
            for (int i = 0; i < 16; i++)
            {
                _drops.Add(new Drop
                {
                    X = _r.Range(-20f, 20f),
                    Y = -_r.Range(2f, 10f),
                    VX = _r.Range(-140f, 140f),
                    VY = -_r.Range(40f, 170f),
                    Life = _r.Range(0.5f, 0.75f),
                    Max = 0.75f,
                    Size = _r.Chance(0.3f) ? 3 : _r.Chance(0.5f) ? 2 : 1
                });
            }
            for (int i = 0; i < 6; i++)
                _mist.Add(_r.Range(-30f, 30f), -_r.Range(3f, 12f), _r.Range(-30f, 30f), -_r.Range(10f, 30f),
                    3f, _r.Range(7f, 12f), _r.Range(0.7f, 1.0f), _c[6], 0.22f, _r.Range(0f, 0.12f));
        }

        public void Update(float dt)
        {
            _t = Math.Min(Meta.Duration, _t + dt);
            if (!_spawned && _t >= SLAM)
            {
                _spawned = true;
                SpawnSlam();
            }
            for (int i = _drops.Count - 1; i >= 0; i--)
            {
                Drop d = _drops[i];
                d.Life -= dt;
                if (d.Life <= 0f) { _drops.RemoveAt(i); continue; }
                d.VY += G * dt;
                d.X += d.VX * dt;
                d.Y += d.VY * dt;
            }
            _mist.Update(dt);
        }

        private void Wall(PxPainter p, float fade)
        {
            if (_t >= SLAM) return;
            float u = _t / SLAM;
            float wallA = fade * PxMath.Smooth(0f, 0.1f, u);
            if (wallA <= 0.02f) return;
            float A = 110f * u * u;
            if (A < 2f) return;
            float halfW = HALF_W * (0.3f + 0.7f * u);

            // 浪身水柱：顶缘随噪声起伏成浪峰，自浪顶压到地面；纵向深浅渐变。
            p.Shade(-halfW - 2f, -A - 3f, halfW + 2f, 1f, (x, y, o) =>
            {
                if (y > 0f) return; // 地面线
                // 起伏浪顶：中部高、两侧圆转落下，叠加噪声齿边
                float arch = 10f * (x / halfW) * (x / halfW);
                float crest = -A + arch + 6f * PxMath.Noise(x * 0.06f, _seed) + 3f * PxMath.Noise(x * 0.15f, _seed + 3);
                if (y < crest) return;
                float v = (y - crest) / Math.Max(1f, A);
                if (v > 1f) return;

                // 肩部斜收 + 两侧破碎淡出，不切垂直硬边
                float wNow = halfW * (0.5f + 0.5f * v);
                float ax = Math.Abs(x);
                if (ax > wNow) return;
                float sideD = (wNow - ax) / Math.Max(1f, wNow);
                float brk = PxMath.Noise2(x * 0.3f, y * 0.3f, _seed + 7);
                float edgeA = sideD < 0.18f
                    ? PxMath.Clamp(sideD / 0.18f) * (0.7f + 0.3f * brk)
                    : 1f;
                float baseA = 1f - PxMath.Smooth(0.85f, 1f, v);

                float n = PxMath.Noise2(x * 0.08f, y * 0.1f + _t * 2f, _seed + 2);
                uint col;
                if (v < 0.12f) col = n > 0.2f ? PxColor.White : _c[6];
                else if (v < 0.35f) col = n > 0.25f ? _c[4] : _c[3];
                else if (v < 0.7f) col = n > 0.3f ? _c[3] : _c[2];
                else col = n > 0.3f ? _c[2] : _c[1];

                o.C = col;
                o.A = wallA * edgeA * baseA;
            });

            // 浪头白沫：沿浪顶一条翻卷白沫带（白/浅蓝块面，噪声成团）
            for (int x = (int)-halfW; x <= (int)halfW; x++)
            {
                float arch = 10f * (x / halfW) * (x / halfW);
                float crest = -A + arch + 6f * PxMath.Noise(x * 0.06f, _seed) + 3f * PxMath.Noise(x * 0.15f, _seed + 3);
                float foam = PxMath.Noise2(x * 0.25f, _seed + 5);
                if (foam > 0.15f)
                {
                    p.Dot(x, crest, PxColor.White, wallA * 0.9f);
                    if (foam > 0.45f) p.Dot(x, crest + 1.5f, _c[6], wallA * 0.7f);
                }
            }

            // 浪唇：浪顶两侧向下/前卷的白弧
            if (A > 20f)
            {
                for (int s = -1; s <= 1; s += 2)
                {
                    float lx = s * halfW * 0.4f;
                    p.Line(lx, -A + 2f, lx + s * 6f, -A + 10f, PxColor.White, 0.7f * wallA);
                    p.Line(lx + s * 6f, -A + 10f, lx + s * 2f, -A + 15f, _c[6], 0.5f * wallA);
                }
            }

            // 两侧水沫喷溅的碎点
            for (int s = -1; s <= 1; s += 2)
            {
                float sx = s * halfW * 0.85f;
                p.Line(sx, -A + 6f, sx, -A + A * 0.8f, _c[6], 0.2f * wallA * u);
            }
            p.Glow(0f, -A * 0.4f, halfW * 1.1f, _c[4], 0.16f * wallA);
        }

        private void Film(PxPainter p, float fade)
        {
            if (_t < SPREAD) return;
            float u = PxMath.Clamp((_t - SPREAD) / (SETTLE - SPREAD));
            float rx = PxMath.Lerp(60f, 88f, PxMath.OutCubic(u));
            float ry = rx * 0.3f;
            float filmA = fade * (1f - 0.3f * PxMath.Smooth(SETTLE, Meta.Duration, _t));
            p.Shade(-rx - 1f, -ry - 1f, rx + 1f, 1f, (x, y, o) =>
            {
                if (y > 0f) return;
                float dx = x / rx, dy = y / ry;
                float d = (float)Math.Sqrt(dx * dx + dy * dy);
                if (d > 1f) return;
                float n = PxMath.Noise2(x * 0.12f, y * 0.2f + _t * 2f, _seed + 6);
                uint col = n > 0.5f ? _c[6] : _c[3];
                o.C = col;
                o.A = 0.5f * filmA * (1f - d * 0.5f);
            });
            // 拍地扩散的地面水膜环
            float ringR = 20f + 60f * PxMath.OutCubic(u);
            PxWaterLib.Ring(p, 0f, 0f, ringR, 0.3f, 0.5f * fade * (1f - u * 0.5f), _c,
                new PxWaterLib.RingOpts { N = 1, Seed = _seed + 9, Wob = 0.6f });
        }

        private void Drops(PxPainter p, float fade)
        {
            foreach (Drop d in _drops)
            {
                float a = PxMath.Clamp(d.Life / 0.2f) * fade;
                PxWaterLib.Bead(p, d.X, d.Y, d.VX, d.VY, d.Size, _c, a);
            }
        }

        public void DrawBack(PxPainter p)
        {
            float fade = Fade();
            if (fade <= 0.01f) return;
            Film(p, fade);
            _mist.Draw(p, _c[5]);
        }

        public void Draw(PxPainter p)
        {
            float fade = Fade();
            if (fade <= 0.01f) return;
            Wall(p, fade);
            Drops(p, fade);
        }
    }
}
