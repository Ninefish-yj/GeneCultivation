using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 青蛙（上游 src/fx/critters/frog.js 的移植）：鼓腮、眨眼、蹲伏蹬起跳扑空中的飞虫，
    /// 落地压扁扬尘、吞咽后归位。112×88、原点 (56,80)、时长 2.6s 循环，地面底色。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxFrog : IPxEffect
    {
        public const int FrameW = 112;
        public const int FrameH = 88;
        public const int FrameOx = 56;
        public const int FrameOy = 80;
        public const float Duration = 2.6f;
        public const int Fps = 30;

        public static readonly PxEffectMeta Meta = new PxEffectMeta("frog", "青蛙",
            FrameW, FrameH, FrameOx, FrameOy, Duration, Fps, "ground");

        private const float D = Duration;
        private const float T_CROUCH = 0.95f, T_UP = 1.2f, T_LAND = 1.62f, T_SNAP = 1.4f, T_BACK = 1.95f;
        private const float G = 1000f;
        private static readonly float HOP = G * (T_LAND - T_UP) * (T_LAND - T_UP) / 8f;

        private static readonly uint[] Eye =
        {
            PxColor.Hex("#3a2a08"), PxColor.Hex("#c89420"), PxColor.Hex("#ffd860")
        };
        private static readonly uint Tongue = PxColor.Hex("#e8607a");
        private static readonly uint Fly = PxColor.Hex("#141018");
        private static readonly uint Wings = PxColor.Hex("#c8d0e0");
        private static readonly uint Dust = PxColor.Hex("#8a7f92");
        private static readonly uint GritA = PxColor.Hex("#6a6074");
        private static readonly uint GritB = PxColor.Hex("#9a90a4");

        private sealed class Pose
        {
            public float By, Rot, Sq, Leg, Throat;
            public bool Shut, Air;
        }

        private readonly uint[] _pal;
        private readonly uint[] _belly;
        private readonly int _seed;
        private readonly PxCritterGrid _g = new PxCritterGrid(-22, -40, 44, 44);
        private readonly PxParticles _ps = new PxParticles(1);
        private float _t;

        public PxFrog() : this(null, null, 1) { }

        public PxFrog(uint[] palette = null, uint[] belly = null, int seed = 1)
        {
            _pal = PxColor.Fit(palette ?? new[]
            {
                PxColor.Hex("#0a160c"), PxColor.Hex("#173a18"), PxColor.Hex("#256024"), PxColor.Hex("#3a8a2e"),
                PxColor.Hex("#62b440"), PxColor.Hex("#a8e070"), PxColor.Hex("#e8ffc0")
            }, 7);
            _belly = PxColor.Fit(belly ?? new[]
            {
                PxColor.Hex("#5e5a24"), PxColor.Hex("#bdb45a"), PxColor.Hex("#efe9a8")
            }, 3);
            _seed = seed;
        }

        private Pose PoseAt(float t)
        {
            var p = new Pose();
            float age = PxMath.Wrap(t - T_LAND, D);
            float[,] th = { { 0.05f, 0.45f }, { 0.5f, 0.85f }, { 1.75f, 1.95f } };
            for (int i = 0; i < th.GetLength(0); i++)
            {
                float a = th[i, 0], b = th[i, 1];
                if (t > a && t < b)
                {
                    p.Throat = (float)Math.Pow(Math.Sin(Math.PI * ((t - a) / (b - a))), 0.7) * (a > 1f ? 0.6f : 1f);
                }
            }
            if (t > 0.88f && t < 0.95f) p.Shut = true;
            if (t >= T_CROUCH && t < T_UP)
            {
                float u = PxCritterShared.InOutSine(PxMath.Seg(t, T_CROUCH, T_UP));
                p.Sq = -0.18f * u;
                p.Rot = -0.12f * u;
            }
            else if (t >= T_UP && t < T_LAND)
            {
                float q = (t - T_UP) / (T_LAND - T_UP);
                p.By = -HOP * 4f * q * (1f - q);
                p.Rot = PxMath.Lerp(0.42f, -0.25f, q);
                p.Sq = PxMath.Lerp(0.18f, 0.02f, Math.Min(1f, q * 2f));
                p.Leg = q < 0.75f ? 1f : 1f - (q - 0.75f) / 0.25f;
                p.Air = true;
            }
            else
            {
                p.Sq = -0.24f * PxCritterShared.Spring(age, 2.4f, 6.5f);
                p.Rot = -0.08f * (float)Math.Exp(-age * 6f);
            }
            return p;
        }

        /// <summary>飞虫：在青蛙上方小环飞，T_SNAP~T_BACK 被吞，T_BACK 后从侧面飞回。</summary>
        private float[] FlyAt(float t)
        {
            if (t > T_SNAP && t < T_BACK) return null;
            float a = (t / D) * PxMath.TAU * 3f;
            float hx = 16f + 6f * (float)Math.Sin(a);
            float hy = -40f + 3f * (float)Math.Sin(2f * a);
            float inn = PxMath.Wrap(t - T_BACK, D);
            if (inn < 0.45f)
            {
                float u = PxMath.OutCubic(inn / 0.45f);
                return new[]
                {
                    PxMath.Lerp(-52f, hx, u),
                    PxMath.Lerp(-46f, hy, u) + (float)Math.Sin(inn * 30f) * 1.5f
                };
            }
            return new[] { hx, hy };
        }

        private void FrogBody(PxCritterGrid g, uint[] C, uint[] Bl, Pose pz)
        {
            g.Clear();
            float cs = (float)Math.Cos(pz.Rot), sn = (float)Math.Sin(pz.Rot);
            float sx = 1f + pz.Sq * -0.6f, sy = 1f + pz.Sq;

            // 青蛙自身坐标系：随身体居中、随身体旋转、随身体压扁
            float LocalX(float x, float y) { float dx = x, dy = y + 7f; return (dx * cs + dy * sn) / sx; }
            float LocalY(float x, float y) { float dx = x, dy = y + 7f; return (-dx * sn + dy * cs) / sy - 7f; }

            bool InBody(float x, float y)
            {
                return ((x + 1f) / 10.5f) * ((x + 1f) / 10.5f) + ((y + 7f) / 6f) * ((y + 7f) / 6f) <= 1f
                    || ((x - 6f) / 6.2f) * ((x - 6f) / 6.2f) + ((y + 8.6f) / 4.8f) * ((y + 8.6f) / 4.8f) <= 1f;
            }
            bool InEye(float x, float y)
            {
                return (x - 5.5f) * (x - 5.5f) + (y + 13.2f) * (y + 13.2f) <= 3.2f * 3.2f;
            }
            bool Lit(float x, float y, float k) => InBody(-4f + (x + 4f) / k, -13f + (y + 13f) / k);

            g.Shade(-15, -22, 15, 1, (x, y, o) =>
            {
                float u = LocalX(x, y), v = LocalY(x, y);
                if (!InBody(u, v) && !InEye(u, v)) return 0u;
                if (InEye(u, v))
                {
                    float d = (float)Math.Sqrt((u - 5.5f) * (u - 5.5f) + (v + 13.2f) * (v + 13.2f));
                    if (pz.Shut) return v < -13.2f ? C[4] : C[3];
                    if (Math.Abs(v + 13f) < 0.7f && Math.Abs(u - 6f) < 1.8f) return C[0];
                    if (u < 4.7f && v < -14f) return Eye[2];
                    return d < 2.4f ? Eye[1] : Eye[0];
                }
                if (v > -5f && u > -6f) return v > -3f ? Bl[1] : Bl[2];
                float[,] spots = { { -5f, -10f, 1.6f }, { 0f, -11.5f, 1.3f }, { -8f, -7f, 1.2f }, { 3f, -12.5f, 0.9f } };
                for (int i = 0; i < spots.GetLength(0); i++)
                    if (Math.Sqrt((u - spots[i, 0]) * (u - spots[i, 0]) + (v - spots[i, 1]) * (v - spots[i, 1])) < spots[i, 2]) return C[2];
                if (!InBody(u + 2f, v + 2.4f)) return C[2];
                return Lit(u, v, 0.5f) ? C[5] : Lit(u, v, 0.8f) ? C[4] : C[3];
            });

            // 后腿：臀后折叠的大腿，或起跳时伸直踢出
            var legs = new List<float[]>();
            if (pz.Leg < 0.5f)
            {
                g.Ellipse(-7.5f, -4.5f + (1f - sy) * 3f, 5f, 3.6f, (nx, ny) =>
                    nx * -0.6f + ny * -0.8f > 0.35f ? C[4] : ny > 0.4f ? C[2] : C[3]);
                legs.Add(new[] { -4f, -1.5f });
                legs.Add(new[] { -9f, -1f });
                legs.Add(new[] { -3f, -0.5f });
                legs.Add(new[] { 4f, -0.5f });
            }
            else
            {
                float ex = -8f - 10f * pz.Leg, ey = 4f + 6f * pz.Leg;
                legs.Add(new[] { -6f, -5f });
                legs.Add(new[] { -10f, 0f });
                legs.Add(new[] { ex, ey });
                legs.Add(new[] { ex - 5f, ey + 2f });
            }
            g.Tube(legs, u => PxMath.Lerp(2f, 0.7f, u), (u, v) => v > 0.55f ? C[2] : u > 0.66f ? C[3] : C[4]);
            {
                float fx = legs[legs.Count - 1][0], fy = legs[legs.Count - 1][1];
                float px = legs[legs.Count - 2][0], py = legs[legs.Count - 2][1];
                float dx = fx - px, dy = fy - py;
                float l = (float)Math.Sqrt(dx * dx + dy * dy);
                if (l <= 0f) l = 1f;
                for (int k = -1; k <= 1; k++)
                    g.Line(fx, fy, fx + (dx / l) * 2f - (dy / l) * k * 1.6f, fy + (dy / l) * 2f + (dx / l) * k * 1.6f, C[3]);
            }

            // 眼中高光、嘴线
            if (!pz.Shut)
            {
                float gx = 4.6f, gy = -14.4f;
                float X = gx * cs - (gy + 7f) * sn;
                float Y = gx * sn + (gy + 7f) * cs - 7f;
                g.Set(X, Y, C[6]);
            }
            for (float u = 3f; u <= 11f; u++)
            {
                float v = -7.8f + (u - 3f) * 0.05f;
                float X = (u * sx) * cs - ((v + 7f) * sy) * sn;
                float Y = (u * sx) * sn + ((v + 7f) * sy) * cs - 7f;
                g.Set(X, Y, C[1]);
            }

            // 前腿：撑起身体，起跳时收起
            var fl = pz.Air ? new[] { new[] { 7f, -4f }, new[] { 9f, -1f } }
                            : new[] { new[] { 7f, -4f }, new[] { 8f, -0.5f } };
            g.Line(fl[0][0], fl[0][1], fl[1][0], fl[1][1], C[3]);
            g.Set(fl[1][0] + 1, fl[1][1], C[3]);
            g.Set(fl[1][0] - 1, fl[1][1], C[3]);

            // 喉囊：下巴下鼓起的亮泡
            if (pz.Throat > 0.05f)
            {
                float r = 0.8f + 2.8f * pz.Throat, cx = 7f, cy = -5.2f + r * 0.25f;
                g.Ellipse(cx, cy, r * 1.1f, r, (nx, ny) =>
                    nx * -0.6f + ny * -0.8f > 0.55f ? Bl[2] : ny > 0.5f ? Bl[1] : PxColor.Mix(Bl[2], C[5], 0.4f), 0.9f);
                g.Set(cx - r * 0.4f, cy - r * 0.45f, C[6]);
            }
            g.Outline(C[0]);
        }

        public void Update(float dt)
        {
            _t += dt;
            if (_t > D) _t -= D;
        }

        public void DrawBack(PxPainter p)
        {
            float t = PxCritterShared.Shift(_t, D, _seed);
            var pz = PoseAt(t);
            float hgt = PxMath.Clamp(-pz.By / HOP);
            PxCritterShared.Shadow(p, 0f, -0.2f, 13f * (1f - 0.35f * hgt), 1.6f, _pal[0], 0.6f - 0.3f * hgt);
        }

        public void Draw(PxPainter p)
        {
            float t = PxCritterShared.Shift(_t, D, _seed);
            var C = _pal;
            var pz = PoseAt(t);
            FrogBody(_g, C, _belly, pz);
            _g.Draw(p, 1f, 0f, (float)Math.Round(pz.By));

            // 舌头甩出卷向飞虫再收回
            float ts = (t - T_SNAP + 0.06f) / 0.14f;
            if (ts > 0f && ts < 1f)
            {
                var f = FlyAt(T_SNAP - 0.001f);
                float e = (float)Math.Sin(Math.PI * ts);
                float mx = 11f, my = pz.By - 8f;
                float x1 = PxMath.Lerp(mx, f[0], e), y1 = PxMath.Lerp(my, f[1], e);
                p.Line(mx, my, x1, y1, Tongue);
                p.Line(mx, my + 1f, x1, y1 + 1f, PxColor.Mix(Tongue, C[0], 0.4f));
                p.Circle(x1, y1, 1.4f, Tongue);
            }

            // 飞虫振翅
            var fly = FlyAt(t);
            if (fly != null)
            {
                bool flap = (float)Math.Sin(t * 90f) > 0f;
                p.Px(fly[0], fly[1], Fly);
                p.Px(fly[0] + 1, fly[1], Fly);
                p.Dot(fly[0], fly[1] - (flap ? 1f : 0f), Wings, 0.8f);
                p.Dot(fly[0] + 1, fly[1] - (flap ? 0f : 1f), Wings, 0.8f);
                p.Glow(fly[0], fly[1], 3f, Wings, 0.15f);
            }

            // 起飞/落地扬尘，弹起的砂砾
            _ps.List.Clear();
            _ps.SetSimTime(t);
            var bursts = new[] { new[] { T_UP, 7f, 0.6f }, new[] { T_LAND, 18f, 1f } };
            foreach (var b in bursts)
            {
                float t0 = b[0], n = b[1], pow = b[2];
                float age = PxMath.Wrap(t - t0, D);
                for (int i = 0; i < (int)n; i++)
                {
                    var r = new PxMath.Rng(unchecked((int)PxMath.Hash(_seed, i, (int)(t0 * 100f))));
                    float L = r.Range(0.6f, 1.1f) * pow;
                    if (age > L) continue;
                    float s = r.Sign(), v = r.Range(24f, 70f) * pow;
                    float x = s * (7f + (v / 3.5f) * (1f - (float)Math.Exp(-age * 3.5f)));
                    float y = -1.5f - r.Range(1f, 5f) * age;
                    var q = _ps.Spawn(PxKind.Smoke, x, y, 0f, 0f, L, Dust,
                        r.Range(2.2f, 4.2f) * (0.65f + 0.35f * pow), 0f, PxFlag.Big);
                    q.Life = L - age;
                }
                if (Math.Abs(pow - 1f) < 0.01f)
                {
                    for (int i = 0; i < 8; i++)
                    {
                        var r = new PxMath.Rng(unchecked((int)PxMath.Hash(_seed, i, 909)));
                        var bt = PxCritterShared.Toss(r.Range(-8f, 8f), -1f, r.Range(-40f, 40f), -r.Range(30f, 70f), age, 700f, -0.5f);
                        if (age < 0.7f)
                            p.Dot(bt.X, bt.Y, i % 2 == 0 ? GritA : GritB, bt.Landed ? 1.4f - age * 2f : 1f);
                    }
                }
            }
            _ps.Draw(p);
        }
    }
}
