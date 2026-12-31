using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 水球下压（water-press，九律被动「三拍演出」水系特效之一）：一颗大水球自目标胸口上方加速压落，
    /// 砸中后被压扁横向撑开、震出压迫环，随即溃散成水滴四溅下落落尽淡出。
    /// 96×176、原点 (48,150)（锚点=目标胸口）、时长 1.2s 一次性。纯确定性随机。
    /// </summary>
    public sealed class PxWaterPress : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta("water-press", "水球下压",
            96, 176, 48, 150, 1.2f, 30, "ground");

        private const float FALL = 0.35f, PRESS = 0.55f;
        private const float G = 500f;

        private readonly uint[] _c;
        private readonly int _seed;
        private readonly PxMath.Rng _r;
        private readonly List<Drop> _drops = new List<Drop>();
        private float _t;
        private bool _spawned;

        private sealed class Drop
        {
            public float X, Y, VX, VY, Life, Max;
            public int Size;
        }

        public PxWaterPress() : this(null, 23) { }

        public PxWaterPress(uint[] palette = null, int seed = 23)
        {
            _seed = seed;
            _r = new PxMath.Rng(seed);
            _c = PxColor.Fit(palette ?? PxWaterLib.WaterRamp(), 8);
        }

        private float Fade()
        {
            float inK = PxMath.Smooth(0f, 0.08f, _t);
            float outK = 1f - PxMath.Smooth(0.95f, Meta.Duration - 0.05f, _t);
            return inK * outK;
        }

        private void SpawnDrops()
        {
            for (int i = 0; i < 10; i++)
            {
                _drops.Add(new Drop
                {
                    X = _r.Range(-8f, 8f),
                    Y = -16f,
                    VX = _r.Range(-36f, 36f),
                    VY = _r.Range(50f, 150f),
                    Life = _r.Range(0.5f, 0.65f),
                    Max = 0.65f,
                    Size = _r.Chance(0.3f) ? 2 : 1
                });
            }
        }

        public void Update(float dt)
        {
            _t = Math.Min(Meta.Duration, _t + dt);
            if (!_spawned && _t >= PRESS)
            {
                _spawned = true;
                SpawnDrops();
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
        }

        private void Ball(PxPainter p, float fade)
        {
            float cy, rx, ry;
            if (_t < FALL)
            {
                float u = _t / FALL;
                cy = PxMath.Lerp(-128f, -18f, PxMath.InQuad(u));
                float r = PxMath.Lerp(14f, 24f, PxMath.OutSine(u));
                rx = ry = r;
            }
            else if (_t < PRESS)
            {
                float u = (_t - FALL) / (PRESS - FALL);
                cy = -16f;
                rx = PxMath.Lerp(20f, 32f, u);
                float r = 24f;
                ry = r * PxMath.Lerp(0.6f, 0.35f, u);
            }
            else return;

            p.Ellipse(0f, cy, rx, ry, (d, ang) =>
            {
                // 左上受光、右下深影
                float lit = (-(float)Math.Cos(ang) - (float)Math.Sin(ang)) * 0.5f;
                if (lit > 0.45f) return _c[6];
                if (lit > -0.05f) return _c[5];
                if (lit > -0.5f) return _c[3];
                return _c[2];
            }, fade);

            // 高光白点
            p.Dot(-rx * 0.3f, cy - ry * 0.35f, PxColor.White, 0.9f * fade);
            p.Dot(-rx * 0.15f, cy - ry * 0.2f, _c[7], 0.7f * fade);

            // 内部 2–3 条弧纹
            for (int g = 0; g < 2; g++)
            {
                float gy = cy + ry * (-0.1f + g * 0.35f);
                p.Line(-rx * 0.5f, gy, rx * 0.45f, gy - ry * 0.15f, _c[2], 0.5f * fade);
            }

            p.Glow(0f, cy, rx * 1.4f, _c[4], 0.25f * fade);
        }

        private void SpeedLines(PxPainter p, float fade)
        {
            if (_t >= FALL) return;
            float u = _t / FALL;
            float cy = PxMath.Lerp(-128f, -18f, PxMath.InQuad(u));
            float r = PxMath.Lerp(14f, 24f, PxMath.OutSine(u));
            float a = 0.3f * fade * u;
            for (int i = -1; i <= 1; i++)
            {
                float x = i * 13f;
                p.Line(x, cy - r - 3f, x, cy - r - 15f, _c[6], a);
            }
        }

        private void PressureRings(PxPainter p, float fade)
        {
            if (_t < FALL || _t >= PRESS) return;
            float age = (_t - FALL) / (PRESS - FALL);
            for (int j = 0; j < 2; j++)
            {
                float rad = 6f + j * 5f + 24f * PxMath.OutCubic(age);
                float k = (1f - age) * 0.55f * fade;
                PxWaterLib.Ring(p, 0f, -14f, rad, 0.5f, k, _c, new PxWaterLib.RingOpts
                {
                    N = 1, Half = 0, Seed = _seed + j, Wob = 0.5f
                });
            }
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
        }

        public void Draw(PxPainter p)
        {
            float fade = Fade();
            if (fade <= 0.01f) return;
            SpeedLines(p, fade);
            Ball(p, fade);
            PressureRings(p, fade);
            Drops(p, fade);
        }
    }
}
