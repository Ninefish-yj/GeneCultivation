using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 睡眠（上游 status/sleep）：闭眼沉睡，三个 Z 字逐个自头顶飘起、摇摆长大，末尾散成碎光，
    /// 梦尘缓缓上浮，头部一团随呼吸起伏的柔光。60×82、原点 (26,74)、时长 2.4s 循环、地面背景。
    /// 注：上游 actor=2，闭眼（描皮画眼睑）画在角色眼部像素上；本工程无 actor 剪影，本移植仅画特效层，
    /// 闭眼层省略，Z 字与梦尘锚点按头部固定位置放置，此为已知差异。
    /// 描边字母改编自 Sprite Fusion 的开源治愈（https://www.spritefusion.com/pixel-art-vfx/heal），
    /// MIT License，Copyright (c) 2026 Hugo Duprez。
    /// 改编自 pixelfx（MIT，Copyright (c) 2026 Patch、Copyright (c) 2026 Hugo Duprez）。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxSleep : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta("sleep", "睡眠", 60, 82, 26, 74, 2.4f, 30, "ground");

        private const float D = 2.4f;
        private const int NZ = 3;
        // 无 actor 固定锚点：头部中心 (0,-28)，Z 字自头顶偏右起飘
        private const float HEAD_X = 0f;
        private const float HEAD_Y = -28f;

        private readonly uint[] _c;
        private readonly int _seed;
        private readonly Func<float, float, string>[] _zs;

        private float _t;

        public PxSleep(uint[] palette = null, int seed = 3)
        {
            _c = PxColor.Fit(palette ?? new[]
            {
                PxColor.Hex("#1a1636"), PxColor.Hex("#3c3a7a"), PxColor.Hex("#6f78c8"),
                PxColor.Hex("#a9b8f0"), PxColor.Hex("#dfe6ff"), PxColor.Hex("#ffffff")
            }, 6);
            _seed = seed;
            _zs = new[]
            {
                PxStatusLib.Bitmap(new[] { "#####", "...#.", "..#..", ".#...", "#####" }),
                PxStatusLib.Bitmap(new[] { "#######", ".....#.", "....#..", "...#...", "..#....", ".#.....", "#######" }),
                PxStatusLib.Bitmap(new[] { ".#######.", "#########", "......##.", ".....##..", "....##...", "...##....", "..##.....", "#########", ".#######." }),
                PxStatusLib.Bitmap(new[] { ".#########.", "###########", ".......###.", "......###..", ".....###...", "....###....", "...###.....", "..###......", ".###.......", "###########", ".#########." })
            };
        }

        public void Update(float dt) { _t += dt; }

        // 一个 Z 在年龄 u(0..1) 时的位置、尺寸与实心度
        private void ZAt(int i, float u, out float x, out float y, out int size, out float k)
        {
            float side = i % 2 != 0 ? 1f : 0.6f;
            float x0 = HEAD_X + 17f, y0 = HEAD_Y - 1f;
            x = x0 + 13f * side * u + 2.5f * (float)Math.Sin(PxMath.TAU * 1.1f * u + i * 2.1f);
            y = y0 - 32f * (1f - (float)Math.Pow(1f - u, 1.35f));
            size = u < 0.18f ? 0 : u < 0.42f ? 1 : u < 0.68f ? 2 : 3;
            k = Math.Min(1f, u / 0.06f);
        }

        public void DrawBack(PxPainter p)
        {
            var C = _c;
            float breath = 0.5f + 0.5f * (float)Math.Sin((_t / D) * PxMath.TAU * 2f);
            // 头部缓慢呼吸的柔光
            p.Glow(0f, HEAD_Y + 10f, 24f, C[3], 0.1f + 0.1f * breath);

            // 头部四周漂浮的柔和梦光
            PxStatusLib.Cycle(_t, D, 5, _seed + 6, D, D, (age, life, r, i) =>
            {
                float u = age / life;
                float x = r.Range(-8f, 10f) + (float)Math.Sin(u * PxMath.TAU + r.Next() * PxMath.TAU) * 3f;
                float y = HEAD_Y + r.Range(-6f, 8f) - u * 10f;
                float rad = r.Range(3f, 5f) * (0.8f + 0.4f * u);
                float k = (float)Math.Sin(Math.PI * u);
                p.Glow(x, y, rad * 2.4f, C[3], 0.1f * k);
            });
        }

        public void Draw(PxPainter p)
        {
            var C = _c;

            // 上浮的梦尘，闪烁
            PxStatusLib.Cycle(_t, D, 14, _seed + 4, 1.2f, 2f, (age, life, r, i) =>
            {
                float u = age / life;
                float x = r.Range(-8f, 11f) + (float)Math.Sin(age * 2f + r.Next() * PxMath.TAU) * 2f;
                float y = HEAD_Y + r.Range(0f, 10f) - age * r.Range(10f, 18f);
                float tw = (float)Math.Sin(Math.PI * u) * (0.6f + 0.4f * (float)Math.Sin(age * 9f + r.Next() * PxMath.TAU));
                if (tw < 0.15f) return;
                PxSim.Sparkle(p, x, y, tw > 0.7f && r.Next() < 0.4f ? 1f : 0f, C[4], C[3], 0.3f * tw);
                p.Dot(x, y, tw > 0.6f ? C[5] : C[4], tw * 1.3f);
            });

            // Z 字：最老（最大）的先画，新的压在上层
            var zs = new List<(int i, float u)>(NZ);
            for (int i = 0; i < NZ; i++)
            {
                float u = PxMath.Wrap(_t - i * D / NZ, D) / D;
                zs.Add((i, u));
            }
            zs.Sort((a, b) => b.u.CompareTo(a.u));

            foreach (var z in zs)
            {
                ZAt(z.i, z.u, out float x, out float y, out int size, out float k);
                if (z.u > 0.9f)
                {
                    // 末尾散成碎光
                    float q = (z.u - 0.9f) / 0.1f;
                    for (int j = 0; j < 7; j++)
                    {
                        float an = (j / 7f) * PxMath.TAU + z.i;
                        float d = 3f + 6f * (float)Math.Sqrt(q);
                        p.Dot(x + (float)Math.Cos(an) * d, y + (float)Math.Sin(an) * d * 0.8f, j % 2 != 0 ? C[4] : C[5], 1.2f - q);
                    }
                    p.Glow(x, y, 10f, C[3], 0.25f * (1f - q));
                    continue;
                }
                // 身后一串落点虚线
                for (int j = 1; j <= 6; j++)
                {
                    float qu = Math.Max(0f, z.u - j * 0.025f);
                    if (j % 2 == 0 || qu < 0.05f) continue;
                    ZAt(z.i, qu, out float qx, out float qy, out int qs, out _);
                    p.Dot(qx - 1f, qy + 4f + qs, C[3], (1f - j / 7f) * 0.9f);
                }
                // 年老后沿色阶压暗
                bool old = z.u > 0.78f;
                var R = old ? new[] { C[0], C[1], C[2], C[3] } : new[] { C[1], C[2], C[3], C[4] };
                PxStatusLib.Icon(p, x, y, 7, _zs[size], R, k);
                if (!old) p.Px(x - 2f - size, y - 2f - size * 0.8f, C[5]);
                p.Glow(x, y, 7f + size * 3f, C[3], (old ? 0.12f : 0.26f) * k);
            }
        }
    }
}
