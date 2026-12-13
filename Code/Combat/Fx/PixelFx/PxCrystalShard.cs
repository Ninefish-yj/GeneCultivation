using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 水晶碎晶（上游 pickups/crystal-shard）：一块断裂的琥珀碎晶悬浮摇摆——崩碴不平的面、
    /// 顶部被切斜，光沿裂缝往上脉动、从断口 flare，碎碴绕着它转。64×76、原点 (32,68)、
    /// 时长 3.2s 循环、地面背景。
    /// 晶体明暗（亮脊、受光面、暗边）与绕尘改编自 Sprite Fusion 的开源冰晶与拾取物
    /// （https://www.spritefusion.com/pixel-art-vfx/ice），MIT License，Copyright (c) 2026 Hugo Duprez。
    /// 改编自 pixelfx（MIT，Copyright (c) 2026 Patch、Copyright (c) 2026 Hugo Duprez）。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxCrystalShard : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta("crystal-shard", "水晶碎晶", 64, 76, 32, 68, 3.2f, 30, "ground");

        private const float Half = 6f, Tilt = 0.18f, Lean = 0.2f;
        private const float Hover = 27f, Rx = 15f, Ry = 3.8f;

        private readonly uint[] _c;
        private readonly int _seed;
        private readonly PxPickupLib.PxPickupLayer _layer = new PxPickupLib.PxPickupLayer(32, 52);
        private readonly PxPickupLib.PxPickupLayer _sl = new PxPickupLib.PxPickupLayer(16, 16);
        private readonly PxPickupLib.GemSolid _solid;
        private float _t;

        // 穿过晶体的裂缝（自身参考系，y 向上），随晶体一起转
        private static readonly float[][][] Cracks =
        {
            new[] { new[] { 0.5f, -9f, 0.3f }, new[] { -0.8f, -5f, 0.5f }, new[] { 0.6f, -1f, 0.2f }, new[] { -0.4f, 3f, 0.6f }, new[] { 1.4f, 6.5f, 0.4f }, new[] { 2.2f, 8.5f, 0.6f } },
            new[] { new[] { 0.6f, -1f, 0.2f }, new[] { 2.4f, 1.5f, 1f }, new[] { 3.4f, 4.2f, 1.2f } },
            new[] { new[] { -0.4f, 3f, 0.6f }, new[] { -2f, 6.5f, 0.4f }, new[] { -2.6f, 10.5f, 0.2f }, new[] { -2.4f, 14.5f, 0.1f } },
            new[] { new[] { -0.8f, -5f, 0.5f }, new[] { -2.8f, -3f, 0.8f } }
        };

        public PxCrystalShard(uint[] palette = null, int seed = 8)
        {
            _c = PxColor.Fit(palette ?? new[]
            {
                PxColor.Hex("#1a0a04"), PxColor.Hex("#3e1606"), PxColor.Hex("#702a08"), PxColor.Hex("#a8480c"),
                PxColor.Hex("#e07818"), PxColor.Hex("#ffa838"), PxColor.Hex("#ffd890"), PxColor.Hex("#ffffff")
            }, 8);
            _seed = seed;
            _solid = BuildSolid();
        }

        public void Update(float dt) { _t += dt; }

        private static float[] Roll(float x, float y, float z)
        {
            float cs = (float)Math.Cos(Lean), sn = (float)Math.Sin(Lean);
            return new[] { x * cs - y * sn, x * sn + y * cs, z };
        }

        private static float[] Unit(float x, float y, float z)
        {
            float l = (float)Math.Sqrt(x * x + y * y + z * z);
            return new[] { x / l, y / l, z / l };
        }

        // 碎裂碎晶：不平的六面体，一侧被断口削去顶尖，下方偏斜的底尖，两角崩掉
        private static PxPickupLib.GemSolid BuildSolid()
        {
            var planes = new List<PxPickupLib.GemPlane>();
            float deg = (float)Math.PI / 180f;
            var jit = new[] { 0, 8, -6, 4, -9, 5 };
            var rr = new[] { 1f, 0.86f, 1.08f, 0.94f, 0.82f, 1.04f };
            var low = new[] { 6.5f, 5.5f, 7f, 6f, 5f, 6.8f };
            for (int k = 0; k < 6; k++)
            {
                float a = (k * 60 + jit[k]) * deg;
                float r = 4.8f * rr[k];
                float ct = (float)Math.Atan2(13f, r);
                float cb = (float)Math.Atan2(low[k], r);
                planes.Add(new PxPickupLib.GemPlane { Nx = (float)Math.Cos(a), Ny = 0f, Nz = (float)Math.Sin(a), D = r, Kind = 6 });
                planes.Add(new PxPickupLib.GemPlane
                {
                    Nx = (float)Math.Sin(ct) * (float)Math.Cos(a), Ny = (float)Math.Cos(ct), Nz = (float)Math.Sin(ct) * (float)Math.Sin(a),
                    D = (float)Math.Sin(ct) * r + (float)Math.Cos(ct) * Half, Kind = 7
                });
                planes.Add(new PxPickupLib.GemPlane
                {
                    Nx = (float)Math.Sin(cb) * (float)Math.Cos(a), Ny = -(float)Math.Cos(cb), Nz = (float)Math.Sin(cb) * (float)Math.Sin(a),
                    D = (float)Math.Sin(cb) * r + (float)Math.Cos(cb) * Half, Kind = 8
                });
            }
            var shear = Unit(0.7f, 0.62f, 0.34f);
            planes.Add(new PxPickupLib.GemPlane { Nx = shear[0], Ny = shear[1], Nz = shear[2], D = shear[1] * 7.2f + shear[0] * -0.6f, Kind = 9 });
            var chips = new (float[] N, float D)[]
            {
                (Unit(-0.7f, -0.25f, 0.65f), 4.0f),
                (Unit(0.75f, 0.15f, 0.6f), 3.9f),
                (Unit(-0.55f, 0.5f, 0.3f), 6.8f)
            };
            foreach (var chip in chips)
                planes.Add(new PxPickupLib.GemPlane { Nx = chip.N[0], Ny = chip.N[1], Nz = chip.N[2], D = chip.D, Kind = 10 });
            // 整块碎晶偏离直立
            for (int i = 0; i < planes.Count; i++)
            {
                var q = planes[i];
                var rn = Roll(q.Nx, q.Ny, q.Nz);
                planes[i] = new PxPickupLib.GemPlane { Nx = rn[0], Ny = rn[1], Nz = rn[2], D = q.D, Kind = q.Kind };
            }
            return new PxPickupLib.GemSolid { Planes = planes, R = 8f, Top = Half + 13f, Bottom = Half + 8f };
        }

        private void Pose(float ph, out float y, out float spin)
        {
            y = -Hover - 1.8f * (float)Math.Sin(ph * PxMath.TAU);
            spin = 0.3f + 0.62f * (float)Math.Sin(ph * PxMath.TAU);
        }

        // 光沿裂缝往上爬，一个循环两次：从碎晶下方 (-0.3) 爬到顶外
        private static float Climb(float ph)
        {
            return ((ph * 2f) % 1f) * 1.7f - 0.3f;
        }

        // 碎晶上一点转过 spin、略俯后的落点
        private float[] Project(float[] pt, float spin, float cy)
        {
            var r = Roll(pt[0], pt[1], pt[2]);
            float xr = r[0] * (float)Math.Cos(spin) - r[2] * (float)Math.Sin(spin);
            float zr = r[0] * (float)Math.Sin(spin) + r[2] * (float)Math.Cos(spin);
            return new[] { xr, cy - (r[1] * (float)Math.Cos(Tilt) - zr * (float)Math.Sin(Tilt)) };
        }

        private void DrawCracks(PxPainter p, float spin, float cy, float ph)
        {
            float s0 = Climb(ph);
            uint rim = _c[0] >>> 0;
            foreach (var crack in Cracks)
                for (int i = 1; i < crack.Length; i++)
                {
                    var p0 = Project(crack[i - 1], spin, cy);
                    var p1 = Project(crack[i], spin, cy);
                    int n = (int)Math.Ceiling((float)Math.Sqrt((p1[0] - p0[0]) * (p1[0] - p0[0]) + (p1[1] - p0[1]) * (p1[1] - p0[1])) * 2f);
                    for (int j = 0; j <= n; j++)
                    {
                        float u = j / (float)n;
                        float x = p0[0] + (p1[0] - p0[0]) * u;
                        float y = p0[1] + (p1[1] - p0[1]) * u;
                        float h = crack[i - 1][1] + (crack[i][1] - crack[i - 1][1]) * u;
                        uint c = _layer.Get(x, y) >>> 0;
                        if (c == 0u || c == rim) continue;
                        // 光沿裂缝跑：脉峰处最亮
                        float b = 0.3f + (float)Math.Exp(-((((h + 9f) / 22f - s0) / 0.14f) * (((h + 9f) / 22f - s0) / 0.14f)));
                        p.Px(x, y, b > 0.9f ? PxColor.White : b > 0.55f ? _c[6] : _c[5]);
                        if (j % 4 == 0 && b > 0.5f) p.Glow(x + 0.5f, y + 0.5f, 2f + 3f * b, _c[5], 0.16f * b);
                    }
                }
        }

        // 一颗碎碴：双色细片、暗边，按角 a 转过
        private void Splinter(PxPainter p, float x, float y, float len, float a, bool far)
        {
            float ca = (float)Math.Cos(a), sa = (float)Math.Sin(a);
            int X = (int)Math.Round(x), Y = (int)Math.Round(y);
            _sl.Begin(X - 7, Y - 7);
            _sl.Fill(X - 7, Y - 7, X + 6, Y + 6, (px, py) =>
            {
                float dx = px - X, dy = py - Y;
                float u = dx * ca + dy * sa, v = -dx * sa + dy * ca;
                if (Math.Abs(u) / len + Math.Abs(v) / (u > 0f ? 1.7f : 1.1f) > 1f) return 0u;
                float lit = -(ca * 0.6f + sa * 0.8f) * Math.Sign(v == 0f ? 1f : v);
                return far ? (v < 0f ? _c[4] : _c[3])
                    : Math.Abs(v) < 0.5f && u < 0f ? PxColor.White
                    : v < 0f == lit > 0f ? _c[6] : _c[4];
            });
            _sl.Outline(_c[far ? 1 : 0]).Draw(p);
        }

        // 碎碴在倾斜环上：后层画远半、前层画近半
        private void Splinters(PxPainter p, float ph, float cy, bool back)
        {
            for (int i = 0; i < 3; i++)
            {
                float a = ph * PxMath.TAU + (i * PxMath.TAU) / 3f;
                float s = (float)Math.Sin(a);
                if ((s < 0f) != back) continue;
                float x = (float)Math.Cos(a) * Rx;
                float y = cy + 1f + s * Ry - (float)Math.Cos(a) * 1.5f;
                float near = (s + 1f) / 2f;
                Splinter(p, x, y, 3f + 1.6f * near, a * 2f + i * 1.7f, back);
                p.Glow(x, y, 6f + 3f * near, _c[5], (back ? 0.18f : 0.32f) * (0.6f + 0.4f * near));
                if (!back && s > 0.92f)
                    PxPickupLib.Glint(p, x - 1f, y - 1f, (2.5f * (s - 0.92f)) / 0.08f, PxColor.White, 0.4f);
            }
        }

        public void DrawBack(PxPainter p)
        {
            float t = _t % Meta.Duration;
            float ph = t / Meta.Duration;
            Pose(ph, out float y, out _);
            PxPickupLib.BlobShadow(p, 0f, 6f, 0.75f);
            PxPickupLib.Pool(p, 0f, 0.5f, 20f, 3.5f, _c[4], 0.3f);
            p.GlowRing(0f, y, 7f, 20f, _c[4], 0.22f);
            Splinters(p, ph, y, true);
        }

        public void Draw(PxPainter p)
        {
            float t = _t % Meta.Duration;
            float ph = t / Meta.Duration;
            Pose(ph, out float y, out float spin);
            float s0 = Climb(ph);
            PxPickupLib.DrawGem(_layer, p, _solid, 0f, y, spin, _c, new PxPickupLib.GemDrawOpts { Tilt = Tilt, Gain = 0.6f });
            DrawCracks(p, spin, y, ph);
            // 内部受光，脉峰在石内时更亮
            float inside = (float)Math.Exp(-(((s0 - 0.45f) / 0.45f) * (((s0 - 0.45f) / 0.45f))));
            p.Glow(0f, y, 10f, _c[5], 0.2f * inside);
            Splinters(p, ph, y, false);
            // 脉峰到达断口时从切面 flare，抛出余烬
            var fp = Project(new[] { 1.8f, 8.4f, 0.9f }, spin, y);
            float fx = fp[0], fy = fp[1];
            float outp = PxMath.Clamp(1f - Math.Abs(s0 - 1.05f) / 0.18f);
            if (outp > 0f)
            {
                PxPickupLib.Glint(p, fx, fy, 3.5f * outp, PxColor.White, 0.55f * outp);
                p.Glow(fx, fy, 12f, _c[5], 0.4f * outp);
            }
            float p2 = Meta.Duration / 2f;
            float burst = ((1.05f + 0.3f) / 1.7f) * p2;
            for (int i = 0; i < 7; i++)
            {
                float born = burst + PxMath.Rand(i, _seed, 1) * 0.12f;
                float at = (((t - born) % p2) + p2) % p2;
                float life = 0.6f + PxMath.Rand(i, _seed, 2) * 0.45f;
                if (at > life) continue;
                float k = 1f - at / life;
                float x = fx + (PxMath.Rand(i, _seed, 3) - 0.5f) * 4f + (float)Math.Sin(at * 5f + i) * 2f * (at / life);
                float yy = fy - at * (14f + PxMath.Rand(i, _seed, 4) * 14f);
                p.Px(x, yy, k > 0.6f ? PxColor.White : k > 0.3f ? _c[6] : _c[5]);
                p.Glow(x + 0.5f, yy + 0.5f, 3f, _c[5], 0.35f * k);
            }
        }
    }
}
