using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 流血（上游 status/bleeding）：三处伤口渗血、血珠鼓胀脱落、落地溅成亮泽血洼并随心跳泛起涟漪，
    /// 心跳时从第一处伤口挤出一小股血点。60×56、原点 (30,46)、时长 2.4s 循环、地面背景。
    /// 注：上游 actor=2，伤口位置按角色 actor.mask 的轮廓推算、心跳时整身闪红；本工程无 actor 剪影，
    /// 本移植仅画特效层——伤口锚点改为相对原点的固定位置，身体闪红层省略，此为已知差异。
    /// 血珠、落滴、干涸血渍与血冠改编自 Sprite Fusion 的开源血效（https://www.spritefusion.com/pixel-art-vfx/blood），
    /// MIT License，Copyright (c) 2026 Hugo Duprez。
    /// 改编自 pixelfx（MIT，Copyright (c) 2026 Patch、Copyright (c) 2026 Hugo Duprez）。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxBleeding : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta("bleeding", "流血", 60, 56, 30, 46, 2.4f, 30, "ground");

        private const float D = 2.4f;
        private const float BEAT = D / 2f;
        private const float G = 900f;

        private sealed class Wound
        {
            public float X, Y0, Yb;
            public int Drops, Index;
            public float Phase;
            public int Side;
        }

        private readonly uint[] _c;
        private readonly Wound[] _wounds;

        private float _t;

        public PxBleeding(uint[] palette = null, int seed = 5)
        {
            _c = PxColor.Fit(palette ?? new[]
            {
                PxColor.Hex("#350711"), PxColor.Hex("#5e0c1b"), PxColor.Hex("#931327"),
                PxColor.Hex("#c71e33"), PxColor.Hex("#f2384a"), PxColor.Hex("#ff8a7a")
            }, 6);
            // 无 actor 固定锚点：左臂缘、身前、右臂缘（对应上游三处伤口的大致位置）
            _wounds = new[]
            {
                new Wound { X = -8f, Y0 = -14f, Yb = -12f, Drops = 3, Index = 0, Phase = 0f, Side = -1 },
                new Wound { X = 0f, Y0 = -19f, Yb = -16f, Drops = 2, Index = 1, Phase = 0.35f, Side = 1 },
                new Wound { X = 8f, Y0 = -14f, Yb = -12f, Drops = 2, Index = 2, Phase = 0.7f, Side = 1 }
            };
        }

        public void Update(float dt) { _t += dt; }

        // 飞行中的血滴：速度快时带一条尾（上游 drop）
        private void Drop(PxPainter p, float x, float y, float v, int s)
        {
            var C = _c;
            float tail = Math.Min(5f, v * 0.012f);
            if (tail >= 1f) p.Line(x, y - tail, x, y - 1f, s >= 2 ? C[3] : C[2]);
            if (s >= 2)
            {
                p.Px(x, y, C[5]);
                p.Px(x + 1, y, C[4]);
                p.Px(x, y + 1, C[3]);
                p.Px(x + 1, y + 1, C[2]);
            }
            else p.Px(x, y, C[4]);
        }

        // 落地点血渍：摊开、甩出血冠，随后变暗褪色（上游 splat）
        private void Splat(PxPainter p, float x, float ground, float age, bool big, int seed)
        {
            var C = _c;
            float life = D * 0.85f;
            if (age < 0f || age > life) return;
            float spread = PxMath.Smooth(0f, 0.1f, age);
            float hw = (big ? 2.2f : 1.4f) * (0.5f + 0.5f * spread);
            float fade = 1f - PxMath.Smooth(life - 0.5f, life, age);
            int dry = age < 0.35f ? 4 : age < 1f ? 3 : 2;
            for (int xx = (int)Math.Floor(x - hw); xx <= (int)Math.Ceiling(x + hw); xx++)
                p.Dot(xx, ground - 1f, Math.Abs(xx + 0.5f - x) > hw * 0.75f ? C[dry - 1] : C[dry], fade);
            if (age < 0.3f) p.Px(x - 0.5f, ground - 1f, C[5]);
            // 血冠
            if (age < 0.4f)
                for (int j = 0; j < (big ? 3 : 2); j++)
                {
                    float vx = (j % 2 == 1 ? 1f : -1f) * (18f + 24f * PxMath.Rand(seed, j, 1));
                    float vy = -(40f + 40f * PxMath.Rand(seed, j, 2));
                    float tt = age;
                    float dx = vx * tt, dy = vy * tt + 0.5f * G * tt * tt;
                    if (dy <= 0f) p.Px(x + dx, ground - 1f + dy, j != 0 ? C[3] : C[4]);
                }
        }

        public void DrawBack(PxPainter p)
        {
            var C = _c;
            float t = _t % D;
            // 最低两处伤口下方的血洼：暗而亮泽，每滴血落下处泛起涟漪
            float px = (_wounds[0].X + _wounds[2].X) / 2f - 1f, rx = 6.5f;
            float ph = PxMath.Wrap(t, BEAT);
            float beat = (float)Math.Exp(-ph / 0.25f);
            for (int x = (int)Math.Floor(px - rx - 1f); x <= px + rx + 1f; x++)
            {
                float q = Math.Abs(x + 0.5f - px) / rx;
                if (q > 1.1f) continue;
                p.Px(x, -1f, q > 0.85f ? C[2] : C[1]);
                if (q < 0.8f) p.Px(x, 0f, q < 0.5f ? C[1] : C[0]);
                if (q < 0.45f) p.Px(x, 1f, C[0]);
            }
            p.Px(px - 2, -1f, C[4]);
            p.Px(px - 1, -1f, C[3]);
            p.Px(px + 3, -1f, C[3]);
            p.Glow(px, -1f, 8f, C[3], 0.06f + 0.04f * beat);
        }

        public void Draw(PxPainter p)
        {
            var C = _c;
            float t = _t % D;
            float ph = PxMath.Wrap(t, BEAT);
            float hurt = Math.Max(0f, 1f - ph / 0.12f);

            foreach (var w in _wounds)
            {
                // 伤口：深色裂口配湿润唇缘，血自裂口往下淌
                p.Px(w.X, w.Y0 - 1f, C[1]);
                p.Px(w.X - w.Side, w.Y0 - 1f, C[0]);
                p.Px(w.X - w.Side, w.Y0, C[2]);
                for (float y = w.Y0; y < w.Yb; y++)
                    p.Px(w.X, y, y == w.Y0 ? C[4] : y >= w.Yb - 1f ? C[3] : C[2]);

                // 血滴：珠子鼓起、下垂、脱落、坠落、溅开
                float period = D / w.Drops;
                for (int k = 0; k < w.Drops; k++)
                {
                    float born = w.Phase * period + k * period;
                    float age = PxMath.Wrap(t - born, D);
                    float swell = period * 0.62f;
                    bool big = (k + w.Index) % 2 == 0;
                    float fallH = Math.Max(1f, -1f - w.Yb);
                    float fall = (float)Math.Sqrt(2f * fallH / G);
                    if (age < swell)
                    {
                        // 珠子在淌血末端鼓起、垂长
                        float u = age / swell;
                        int len = u < 0.35f ? 1 : u < 0.75f ? 2 : 3;
                        for (int j = 0; j < len; j++) p.Px(w.X, w.Yb + j, j == len - 1 ? C[2] : C[3]);
                        if (len == 3) p.Px(w.X - 1f, w.Yb + 2f, C[1]);
                        p.Px(w.X, w.Yb + len - 2f, u > 0.5f ? C[5] : C[4]);
                    }
                    else if (age < swell + fall)
                    {
                        float f = age - swell;
                        float y = w.Yb + 2f + 0.5f * G * f * f;
                        Drop(p, w.X, y, G * f, big ? 2 : 1);
                    }
                    else Splat(p, w.X, 0f, age - swell - fall, big, w.Index * 31 + k);
                }
            }

            // 心跳从第一处伤口挤出一股血点：甩成弧线落下
            var w0 = _wounds[0];
            if (ph < 0.5f)
                for (int j = 0; j < 7; j++)
                {
                    float vx = w0.Side * (18f + 42f * PxMath.Rand(j, 7));
                    float vy = -(15f + 50f * PxMath.Rand(j, 8));
                    float tt = ph - j * 0.012f;
                    if (tt <= 0f) continue;
                    float x = w0.X + PxStatusLib.Travel(vx, 0f, 1.2f, tt);
                    float y = w0.Y0 + PxStatusLib.Travel(vy, G * 0.8f, 0.6f, tt);
                    float x2 = w0.X + PxStatusLib.Travel(vx, 0f, 1.2f, tt - 0.02f);
                    float y2 = w0.Y0 + PxStatusLib.Travel(vy, G * 0.8f, 0.6f, tt - 0.02f);
                    if (y >= -1f) continue;
                    p.Line(x2, y2, x, y, j % 3 != 0 ? C[3] : C[2]);
                    p.Px(x, y, j % 2 != 0 ? C[5] : C[4]);
                }
            p.Glow(w0.X, w0.Y0, 6f, C[4], 0.25f * hurt);
        }
    }
}
