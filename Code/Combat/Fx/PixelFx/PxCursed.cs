using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 诅咒（上游 status/cursed）：紫烟自身体缕缕缠升，脚下积起一滩带发光边缘的暗渍，
    /// 一枚骷髅在头顶故障式闪现、错位拉扯，扫描线噼啪闪烁。64×84、原点 (32,76)、时长 2.4s 循环、地面背景。
    /// 注：上游 actor=2，暗渍沿身体轮廓自下而上爬、眼瞳烧亮都画在角色像素上；本工程无 actor 剪影，
    /// 本移植仅画特效层——身体染色与眼妆省略，烟雾锚点改为固定位置，此为已知差异。
    /// 软烟团与描边骷髅改编自 Sprite Fusion 的开源毒素（https://www.spritefusion.com/pixel-art-vfx/poison），
    /// MIT License，Copyright (c) 2026 Hugo Duprez。
    /// 改编自 pixelfx（MIT，Copyright (c) 2026 Patch、Copyright (c) 2026 Hugo Duprez）。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxCursed : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta("cursed", "诅咒", 64, 84, 32, 76, 2.4f, 30, "ground");

        private const float D = 2.4f;
        private const float IN = 0.5f, HOLD = 0.75f, OUT = 1.85f, GONE = 2.1f;
        private const float BODY_H = 40f; // 无 actor 版本的虚拟身体高度（用于暗渍/冷光落点）

        private readonly uint[] _c;
        private readonly int _seed;
        private readonly Func<float, float, string> _skull;

        private float _t;

        public PxCursed(uint[] palette = null, int seed = 9)
        {
            _c = PxColor.Fit(palette ?? new[]
            {
                PxColor.Hex("#0c0612"), PxColor.Hex("#1f0f2e"), PxColor.Hex("#3a1a55"), PxColor.Hex("#5e2a85"),
                PxColor.Hex("#8a3fc0"), PxColor.Hex("#b86ef0"), PxColor.Hex("#e0b0ff"), PxColor.Hex("#ffffff")
            }, 8);
            _seed = seed;
            _skull = PxStatusLib.Bitmap(new[]
            {
                "...#####...", ".#########.", "###########", "##eee#eee##", "##eEe#eEe##",
                "##eee#eee##", "#####.#####", ".####.####.", "..#######..", "..#.#.#.#..", "...#####..."
            });
        }

        public void Update(float dt) { _t += dt; }

        private static float Tide(float t)
        {
            return 0.3f + 0.12f * (float)Math.Sin((t / D) * PxMath.TAU);
        }

        private float Reach(float x, float t)
        {
            return Tide(t) + 0.13f * PxStatusLib.TileFbm(x * 0.35f, (t / D) * 4f, 0, 4, _seed, 2);
        }

        // 烟缕：自身上一处成串软盘缠升，膨起、转凉、变薄
        private void Trails(PxPainter p, float t, bool front)
        {
            var C = _c;
            // 无 actor 固定锚点：左右身后两缕、身前左右两缕（对应上游四处出烟位置）
            var spots = new (float x0, float y0, int side)[]
            {
                (-9f, -10f, -1), (9f, -12f, 1), (-7f, -22f, -1), (7f, -22f, 1)
            };
            const float life = 1.6f;
            const int n = 18;
            for (int j = 0; j < spots.Length; j++)
            {
                if ((j % 2 == 0) != front) continue;
                var (x0, y0, side) = spots[j];
                for (int i = n - 1; i >= 0; i--)
                {
                    float age = PxMath.Wrap(t - (i / (float)n) * D - j * 0.37f, D);
                    float tb = t - age;
                    float u = age / life;
                    if (u >= 1f) continue;
                    float sway = (float)Math.Sin((tb / D) * PxMath.TAU * 2f + j * 1.7f) * 4f * Math.Min(1f, u * 1.6f);
                    float x = x0 + side * u * 7f + sway + (PxMath.Rand(i, j, 71) - 0.5f) * 2.5f * u;
                    float y = y0 - age * 19f - 5f * u * u;
                    float rad = (1.3f + 3.6f * (1f - (float)Math.Pow(1f - u, 3f))) * (0.7f + 0.6f * PxMath.Rand(i, j, 72));
                    float k = PxMath.Smooth(0f, 0.12f, u) * (1f - PxMath.Smooth(0.45f, 1f, u)) * (front ? 0.5f : 0.62f);
                    uint baseCol = PxMath.Rand(i, j, 70) < 0.5f ? C[4] : PxColor.Mix(C[4], C[3], 0.4f);
                    uint c = PxColor.Mix(baseCol, C[1], u * 0.85f);
                    p.Disc(x, y, rad * 1.08f, c, k * 0.4f);
                    p.Disc(x + rad * 0.05f, y + rad * 0.08f, rad * 0.76f, c, k * 0.55f);
                    p.Disc(x - rad * 0.22f, y - rad * 0.3f, rad * 0.48f, PxColor.Mix(c, C[6], 0.25f), k * 0.38f * (1f - u * 0.6f));
                    if (i % 3 == 0) p.Glow(x, y, rad * 1.6f, C[4], 0.08f * k);
                }
            }
        }

        public void DrawBack(PxPainter p)
        {
            var C = _c;
            float t = _t % D;

            // 脚下积起的暗渍，边缘发光
            float cx = 0f, rx = 12f + 2f * (float)Math.Sin((t / D) * PxMath.TAU);
            for (int x = (int)Math.Floor(cx - rx - 1f); x <= cx + rx + 1f; x++)
            {
                float q = Math.Abs(x + 0.5f - cx) / rx;
                float n = PxMath.Rand(x, 31);
                if (q > 1f + n * 0.12f) continue;
                p.Px(x, 0f, q > 0.8f ? C[4] : n < 0.2f ? C[3] : C[2]);
                if (q < 0.85f) p.Px(x, 1f, C[1]);
                if (q < 0.55f && n < 0.7f) p.Px(x, 2f, C[1]);
            }
            p.Shade(cx - rx - 6f, -4f, cx + rx + 6f, 5f, (x, y, o) =>
            {
                float d = (float)Math.Sqrt((x - cx) / (rx + 6f) * (x - cx) / (rx + 6f) + (y / 4f) * (y / 4f));
                if (d < 1f) { o.L = C[4]; o.K = 0.2f * (1f - d) * (1f - d); }
            });

            Trails(p, t, false);
        }

        public void Draw(PxPainter p)
        {
            var C = _c;
            float t = _t % D;

            Trails(p, t, true);

            // 骷髅故障式闪现：切入、悬停、切出
            if (t >= IN && t < GONE)
            {
                float glitch = t < HOLD ? 1f - (t - IN) / (HOLD - IN) : t > OUT ? (t - OUT) / (GONE - OUT) : 0f;
                int f = (int)Math.Floor(t * 30f);
                bool on = glitch < 0.15f || PxMath.Rand(f, 3) > glitch * 0.6f;
                float x = 0f;
                float y = -12f + (float)Math.Sin((t / D) * PxMath.TAU * 2f) * 1.2f;
                if (on)
                {
                    // 按行错位拉扯出残影
                    Func<float, float, string> tear = (dx, dy) =>
                    {
                        int row = (int)dy + 6;
                        int shift = 0;
                        if (glitch > 0f && PxMath.Rand(f, row >> 1, 7) < glitch * 0.8f)
                            shift = (int)Math.Round((PxMath.Rand(f, row, 9) - 0.5f) * 6f * glitch);
                        return _skull(dx - shift, dy);
                    };
                    if (glitch > 0f)
                    {
                        PxStatusLib.Icon(p, x - 2f, y, 7, tear, new[] { 0u, C[2], C[2], C[3] }, 0.7f * glitch);
                        PxStatusLib.Icon(p, x + 2f, y, 7, tear, new[] { 0u, C[6], C[6], C[6] }, 0.5f * glitch);
                    }
                    var paint = new Dictionary<string, uint> { ["e"] = C[0], ["E"] = C[7] };
                    PxStatusLib.Icon(p, x, y, 8, tear, new[] { C[0], C[4], C[6], C[7] }, 1f, paint);
                    p.Glow(x - 3f, y - 1f, 5f, C[5], 0.6f);
                    p.Glow(x + 3f, y - 1f, 5f, C[5], 0.6f);
                    p.Glow(x, y, 16f, C[4], 0.24f + 0.3f * glitch);
                }
                // 切入切出时噼啪的扫描线
                if (glitch > 0.1f)
                    for (int k = 0; k < 3; k++)
                    {
                        float ly = y - 5f + (float)Math.Floor(PxMath.Rand(f, k, 11) * 11f);
                        float lx = (float)Math.Round((PxMath.Rand(f, k, 12) - 0.5f) * 10f);
                        float len = 3f + (float)Math.Floor(PxMath.Rand(f, k, 13) * 8f);
                        p.Line(lx - len / 2f, ly, lx + len / 2f, ly, k % 2 != 0 ? C[6] : C[4], glitch);
                    }
            }

            p.Glow(0f, BODY_H * (1f - Tide(t)), 24f, C[4], 0.2f);
            p.Glow(0f, BODY_H * 0.45f, 30f, C[3], 0.12f);
        }
    }
}
