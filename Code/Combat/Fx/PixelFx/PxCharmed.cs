using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 心动（上游 status/charmed）：头顶一颗大心脏随心跳鼓胀，每跳甩出一圈心形光环并透出红晕，
    /// 小颗爱心向上漂浮、末尾闪成星芒。60×76、原点 (30,68)、时长 2.4s 循环、地面背景。
    /// 注：上游 actor=2，粉色眼妆与腮红画在角色眼部像素上；本工程无 actor 剪影，本移植仅画特效层，
    /// 眼妆/腮红层省略，此为已知差异。
    /// 描边爱心改编自 Sprite Fusion 的开源治愈（https://www.spritefusion.com/pixel-art-vfx/heal），
    /// MIT License，Copyright (c) 2026 Hugo Duprez。
    /// 改编自 pixelfx（MIT，Copyright (c) 2026 Patch、Copyright (c) 2026 Hugo Duprez）。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxCharmed : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta("charmed", "心动", 60, 76, 30, 68, 2.4f, 30, "ground");

        private const float D = 2.4f;
        private const float BEAT = D / 2f;

        private readonly uint[] _c;
        private readonly int _seed;
        private readonly Func<float, float, string> _heart5;
        private readonly Func<float, float, string> _heart7;

        private float _t;

        public PxCharmed(uint[] palette = null, int seed = 8)
        {
            _c = PxColor.Fit(palette ?? new[]
            {
                PxColor.Hex("#3a0a1e"), PxColor.Hex("#7a1238"), PxColor.Hex("#c4245a"), PxColor.Hex("#f04e86"),
                PxColor.Hex("#ff8ab0"), PxColor.Hex("#ffc8da"), PxColor.Hex("#ffffff")
            }, 7);
            _seed = seed;
            _heart5 = PxStatusLib.Bitmap(new[] { ".#.#.", "#####", "#####", ".###.", "..#.." });
            _heart7 = PxStatusLib.Bitmap(new[] { ".##.##.", "#######", "#######", ".#####.", "..###..", "...#..." });
        }

        public void Update(float dt) { _t += dt; }

        // 心跳：一记重跳加一记轻跳
        private static float Thump(float ph)
        {
            return (float)Math.Exp(-((ph - 0.04f) / 0.07f) * ((ph - 0.04f) / 0.07f))
                + 0.6f * (float)Math.Exp(-((ph - 0.26f) / 0.07f) * ((ph - 0.26f) / 0.07f));
        }

        // 小爱心向上漂浮（back=true 的一半落在角色身后）
        private void Hearts(PxPainter p, float t, bool back)
        {
            var C = _c;
            PxStatusLib.Cycle(t, D, 12, _seed + 4, 1.3f, 1.9f, (age, life, r, i) =>
            {
                if ((i % 3 == 0) != back) return;
                float u = age / life;
                float side = r.Next() < 0.5f ? -1f : 1f;
                float ph = r.Range(0f, PxMath.TAU);
                bool big = r.Next() < 0.3f;
                float x = side * r.Range(4f, 15f) + (float)Math.Sin(age * 4f + ph) * 2.2f;
                float y = r.Range(8f, 30f) - age * r.Range(14f, 22f);
                float k = Math.Min(1f, u * 6f);
                if (u > 0.88f)
                {
                    // 飘到末尾闪成星芒
                    float q = (u - 0.88f) / 0.12f;
                    PxSim.Sparkle(p, x, y, (float)Math.Round(2f * (1f - q)), C[5], C[4], 0.4f * (1f - q));
                    return;
                }
                var R = back ? new[] { C[0], C[1], C[2], C[3] } : new[] { C[0], C[2], C[3], C[4] };
                PxStatusLib.Icon(p, x, y, 4, big ? _heart7 : _heart5, R, k);
                if (!back) p.Px(x - (big ? 2f : 1f), y - 1f, C[6]);
                p.Glow(x, y, 6f, C[3], (back ? 0.12f : 0.22f) * k);
            });
        }

        public void DrawBack(PxPainter p)
        {
            var C = _c;
            float t = _t % D;
            float ph = PxMath.Wrap(t, BEAT);
            float th = Thump(ph);
            p.Glow(0f, -8f, 26f + 8f * th, C[3], 0.16f + 0.22f * th);
            Hearts(p, t, true);
        }

        public void Draw(PxPainter p)
        {
            var C = _c;
            float t = _t % D;
            float ph = PxMath.Wrap(t, BEAT);
            float th = Thump(ph);

            Hearts(p, t, false);

            // 大心脏，随心跳鼓胀
            float hx = 0f, hy = -10f;
            float s = 5.6f * (1f + 0.24f * th);

            // 每跳甩出一圈心形光环
            var beats = new (float t0, float kk)[] { (0.04f, 1f), (0.26f, 0.6f) };
            foreach (var (t0, kk) in beats)
            {
                float u = (ph - t0) / 0.5f;
                if (u < 0f || u > 1f) continue;
                float S1 = 5.6f * (1.25f + 1.3f * u);
                var outer = PxStatusLib.Shaped(PxStatusLib.HeartShape, S1);
                var inner = PxStatusLib.Shaped(PxStatusLib.HeartShape, S1 - 1.3f);
                int E = (int)Math.Ceiling(S1 * 1.2f) + 1;
                for (int dy = -E; dy <= E; dy++)
                    for (int dx = -E; dx <= E; dx++)
                        if (outer(dx, dy) != "" && inner(dx, dy) == "")
                            p.Dot(hx + dx, hy + dy, u < 0.3f ? C[5] : C[4], (1f - u) * kk * 1.3f);
            }

            PxStatusLib.Icon(p, hx, hy, 9, PxStatusLib.Shaped(PxStatusLib.HeartShape, s), new[] { C[0], C[2], C[3], C[4] });
            // 左瓣上一道高光
            int gx = (int)Math.Round(hx - s * 0.55f), gy = (int)Math.Round(hy - s * 0.45f);
            p.Px(gx, gy, C[6]);
            p.Px(gx + 1, gy, C[5]);
            p.Px(gx, gy + 1, C[5]);
            p.Glow(hx, hy, 12f + 6f * th, C[4], 0.3f + 0.4f * th);
            if (th > 0.5f) PxSim.Sparkle(p, hx + s * 0.9f, hy - s * 0.8f, (float)Math.Round(3f * th), C[5], C[4], 0.4f * th);

            // 心脏四周零星星芒轮闪
            PxStatusLib.Cycle(t, D, 8, _seed + 2, 0.3f, 0.5f, (age, life, r, i) =>
            {
                float an = r.Range(0f, PxMath.TAU);
                float d = r.Range(8f, 15f);
                float u = age / life;
                PxSim.Sparkle(p, hx + (float)Math.Cos(an) * d, hy + (float)Math.Sin(an) * d * 0.8f,
                    (float)Math.Round(1.6f * (float)Math.Sin(Math.PI * u)), C[5], C[4], 0.3f * (float)Math.Sin(Math.PI * u));
            });
        }
    }
}
