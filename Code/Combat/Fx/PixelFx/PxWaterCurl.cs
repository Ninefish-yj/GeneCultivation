using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 水幕回卷（water-curl，九律被动「三拍演出」水系特效之一）：两侧水幕自足底外侧向上向内卷起，
    /// 在头顶合成一道倒扣弧形水幕护住身体；上端向内回卷、落下水珠，收尾水幕淡出、地面留小水纹。
    /// 112×128、原点 (56,108)、时长 1.1s 一次性。纯确定性随机。
    /// </summary>
    public sealed class PxWaterCurl : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta("water-curl", "水幕回卷",
            112, 128, 56, 108, 1.1f, 30, "ground");

        private const float RISE = 0.35f, MERGE = 0.6f, CURL = 0.85f;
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

        public PxWaterCurl() : this(null, 41) { }

        public PxWaterCurl(uint[] palette = null, int seed = 41)
        {
            _seed = seed;
            _r = new PxMath.Rng(seed);
            _c = PxColor.Fit(palette ?? PxWaterLib.WaterRamp(), 8);
        }

        private float Fade()
        {
            float inK = PxMath.Smooth(0f, 0.08f, _t);
            float outK = 1f - PxMath.Smooth(CURL, Meta.Duration - 0.05f, _t);
            return inK * outK;
        }

        private void SpawnDrops()
        {
            for (int i = 0; i < 8; i++)
            {
                float s = (i & 1) == 0 ? -1f : 1f;
                _drops.Add(new Drop
                {
                    X = s * _r.Range(8f, 16f),
                    Y = -_r.Range(28f, 44f),
                    VX = -s * _r.Range(5f, 20f),
                    VY = _r.Range(50f, 110f),
                    Life = _r.Range(0.3f, 0.45f),
                    Max = 0.45f,
                    Size = _r.Chance(0.3f) ? 2 : 1
                });
            }
        }

        public void Update(float dt)
        {
            _t = Math.Min(Meta.Duration, _t + dt);
            if (!_spawned && _t >= MERGE)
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

        /// <summary>路径点：两侧卷升段用二次贝塞尔；合幕后为头顶倒扣拱弧。</summary>
        private void PathPoint(float s, float v, out float px, out float py)
        {
            if (_t < RISE)
            {
                float u = _t / RISE;
                float bx = s * 18f, by = 0f;
                float tx = s * PxMath.Lerp(16f, 8f, u);
                float ty = -PxMath.Lerp(30f, 48f, u);
                float cx = s * 22f, cy = -18f;
                float w = 1f - v;
                px = w * w * bx + 2f * w * v * cx + v * v * tx;
                py = w * w * by + 2f * w * v * cy + v * v * ty;
            }
            else
            {
                float mu = PxMath.Clamp((_t - RISE) / (MERGE - RISE));
                float halfW = PxMath.Lerp(18f, 22f, mu);
                float apex = -PxMath.Lerp(40f, 56f, mu);
                // 拱弧：端点 (±halfW, -6)， apex (0, apex)
                float theta = v * PxMath.PI;
                px = s * halfW * (float)Math.Cos(theta);
                py = -6f + (apex + 6f) * (float)Math.Sin(theta);
            }
        }

        private void Curtain(PxPainter p, float fade)
        {
            float curtainA;
            if (_t < RISE) curtainA = (_t / RISE) * fade;
            else if (_t < CURL) curtainA = fade;
            else curtainA = fade * (1f - PxMath.Smooth(MERGE + 0.15f, CURL, _t));
            if (curtainA <= 0.02f) return;

            float thick = PxMath.Lerp(3f, 6f, PxMath.Clamp(_t / MERGE));
            for (int side = -1; side <= 1; side += 2)
            {
                const int N = 14;
                float prevX = 0f, prevY = 0f;
                for (int i = 0; i <= N; i++)
                {
                    float v = i / (float)N;
                    PathPoint(side, v, out float x, out float y);
                    // 外法向：卷升段近似水平向外，拱弧段径向向外
                    float nx, ny;
                    if (_t < RISE)
                    {
                        nx = side; ny = 0f;
                    }
                    else
                    {
                        float dx = x, dy = y + 6f;
                        float len = Math.Max(1f, (float)Math.Sqrt(dx * dx + dy * dy));
                        nx = dx / len; ny = dy / len;
                    }
                    p.Circle(x, y, thick * 0.6f, _c[5], curtainA);
                    p.Dot(x + nx * thick * 0.6f, y + ny * thick * 0.6f, _c[7], 0.8f * curtainA);
                    if (i > 0)
                        p.Line(prevX, prevY, x, y, _c[5], curtainA);
                    prevX = x; prevY = y;
                }
            }
            p.Glow(0f, -24f, 26f, _c[5], 0.16f * curtainA);
        }

        private void Drops(PxPainter p, float fade)
        {
            foreach (Drop d in _drops)
            {
                float a = PxMath.Clamp(d.Life / 0.15f) * fade;
                PxWaterLib.Bead(p, d.X, d.Y, d.VX, d.VY, d.Size, _c, a);
            }
        }

        private void GroundRipple(PxPainter p, float fade)
        {
            if (_t < CURL) return;
            float u = PxMath.Clamp((_t - CURL) / (Meta.Duration - CURL));
            float rad = 16f + 6f * u;
            float k = (1f - u) * 0.6f * fade;
            PxWaterLib.Ring(p, 0f, 0f, rad, 0.3f, k, _c, new PxWaterLib.RingOpts
            {
                N = 1, Seed = _seed + 3, Wob = 0.4f
            });
        }

        public void DrawBack(PxPainter p)
        {
        }

        public void Draw(PxPainter p)
        {
            float fade = Fade();
            if (fade <= 0.01f) return;
            Curtain(p, fade);
            Drops(p, fade);
            GroundRipple(p, fade);
        }
    }
}
