using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 战利品光柱（上游 pickups/loot-beam）：一把掉落的剑立在稀有度光柱里——白芯向天际收窄，
    /// 光环在地面脉动，光尘向上飘，一道高光沿剑身滑上。96×176、原点 (48,162)、时长 2.4s 循环、地面背景。
    /// 光柱配方（白芯外推色带、飘丝、抖动边缘、隔行加光）改编自 Sprite Fusion 的圣光
    /// （https://www.spritefusion.com/pixel-art-vfx/holy-light），MIT License，Copyright (c) 2026 Hugo Duprez。
    /// 改编自 pixelfx（MIT，Copyright (c) 2026 Patch、Copyright (c) 2026 Hugo Duprez）。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxLootBeam : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta("loot-beam", "战利品光柱", 96, 176, 48, 162, 2.4f, 30, "ground");

        private readonly uint[] _c;
        private readonly int _seed;
        private readonly PxPickupLib.PxPickupLayer _layer = new PxPickupLib.PxPickupLayer(40, 24);

        private const float H = 150f;
        private static readonly float[] RINGS = { 0.08f, 0.58f };
        private const float OX = 4f;

        private static readonly uint[] Steel =
        {
            PxColor.Hex("#151726"), PxColor.Hex("#2c3149"), PxColor.Hex("#4f5775"), PxColor.Hex("#8a93b3"),
            PxColor.Hex("#d6dcef"), PxColor.White
        };
        private static readonly uint[] Gold =
        {
            PxColor.Hex("#3a2008"), PxColor.Hex("#7a4a10"), PxColor.Hex("#b8801c"), PxColor.Hex("#e8b432"),
            PxColor.Hex("#ffe27a"), PxColor.Hex("#fff6cc")
        };
        private static readonly uint[] Leather =
        {
            PxColor.Hex("#1e0f0e"), PxColor.Hex("#3e2016"), PxColor.Hex("#633620")
        };
        private static readonly uint Ink = PxColor.Hex("#0d0b14");

        private float _t;

        public PxLootBeam(uint[] palette = null, int seed = 4)
        {
            _c = PxColor.Fit(palette ?? new[]
            {
                PxColor.Hex("#140a24"), PxColor.Hex("#2c1250"), PxColor.Hex("#4b1d86"), PxColor.Hex("#7330c0"),
                PxColor.Hex("#a050f0"), PxColor.Hex("#c890ff"), PxColor.Hex("#ecd4ff"), PxColor.White
            }, 8);
            _seed = seed;
        }

        public void Update(float dt) { _t += dt; }

        // 距上一道光环离开脚下多久（循环相位），第 k 道
        private static float Since(float ph, int k)
        {
            return (((ph - RINGS[k]) % 1f) + 1f) % 1f;
        }

        private static int Axis(float x)
        {
            return (int)Math.Floor(-4f + (x + 4f) / 7f + 0.5f);
        }

        // 掉落的剑：从柄首到剑尖 22px，靠护手与剑尖落地，柄把离地。光柱从护手升起，剑身向右探出光外。
        private void Sword(PxPainter p, uint[] C, float ph)
        {
            uint EdgeLit(float x)
            {
                return Math.Abs(x + OX - 0.5f) < 6f ? C[6] : PxColor.Mix(Steel[4], C[6], 0.45f);
            }
            _layer.Begin(-16f, -12f);
            void SetSword(float x, float y, uint col) => _layer.Set(x + OX, y, col);

            for (int x = -11; x <= 10; x++)
            {
                int a = Axis(x);
                if (x <= -9)
                {
                    // 柄首：一颗嵌着光柱颜色的石
                    int m = x + 10;
                    if (m == 0)
                    {
                        SetSword(x, a - 1, C[6]); SetSword(x, a, PxColor.White); SetSword(x, a + 1, C[4]);
                    }
                    else SetSword(x, a, m < 0 ? C[5] : C[3]);
                }
                else if (x <= -5)
                {
                    // 缠皮柄把
                    SetSword(x, a, Leather[x % 2 != 0 ? 2 : 1]);
                    SetSword(x, a + 1, Leather[x % 2 != 0 ? 1 : 0]);
                }
                else if (x <= -3)
                {
                    // 护手：迎光面吃光柱色，中心嵌一颗小石
                    for (int y = a - 3; y <= a + 3; y++)
                    {
                        bool end = y == a - 3 || y == a + 3;
                        uint col = y == a ? (x == -4 ? C[6] : C[4])
                            : x == -4 ? (end ? Gold[3] : PxColor.Mix(Gold[4], C[6], 0.3f))
                            : end ? Gold[0] : Gold[1];
                        SetSword(x, y, col);
                    }
                }
                else
                {
                    // 剑身：上刃受光、钢身、下脊暗，收尖到剑尖；被光柱背光，暗体沿上刃走光色
                    int tip = x - 8;
                    if (tip < 1) SetSword(x, a - 1, EdgeLit(x));
                    if (tip < 2) SetSword(x, a, tip == 1 ? EdgeLit(x) : PxColor.Mix(Steel[3], C[4], 0.2f));
                    SetSword(x, a + 1, tip == 2 ? Steel[2] : Steel[0]);
                }
            }
            _layer.Outline(Ink).Draw(p);

            // 一道高光沿剑身上滑，一个循环一次
            float g = (ph - 0.72f) / 0.16f;
            if (g > 0f && g < 1f)
            {
                float x = -1f + 9f * InOutSine(g);
                PxPickupLib.Glint(p, x + OX, Axis((int)Math.Round(x)) - 1, 2.6f * (float)Math.Sin(g * Math.PI), PxColor.White, 0.5f);
            }
        }

        private static float InOutSine(float u) { return -(float)(Math.Cos(Math.PI * u) - 1.0) / 2f; }

        // 一圈光从脚下脉动着铺开
        private void Ring(PxPainter p, uint[] C, float a, bool back)
        {
            float L1 = 1.1f, k = a / L1;
            if (k >= 1f) return;
            float r = 3f + 24f * PxMath.OutCubic(k), th = Math.Max(1f, 3.2f * (1f - k));
            var ramp = new[] { C[2], C[4], C[5], C[6] };
            PxSim.Band(p, 0.5f, 0f, r, 0.2f, th, Math.Min(1f, 1.25f * (1f - k)), ramp,
                g => (Math.Sin(g) < 0f) == back, k < 0.12f);
            if (!back)
                foreach (float s in new[] { -1f, 1f })
                    p.Glow(0.5f + s * r, -1f, 8f, C[5], 0.35f * (1f - k));
        }

        // 光柱：白芯外推色带、飘丝穿过、脉冲上爬，整体向天际收窄抖动；每道光环离脚时鼓起一截
        private void Column(PxPainter p, uint[] C, float t, float T)
        {
            float ph = t / T;
            float beat = 0f;
            for (int k = 0; k < RINGS.Length; k++)
            {
                float s = Since(ph, k) * T;
                beat = Math.Max(beat, Math.Max((float)Math.Exp(-s * 7f) * (s < 0.5f ? 1f : 0f), (float)Math.Exp(-((T - s) * 30f))));
            }

            // 高光沿杆上滑，一个循环一次
            float gq = (ph - 0.22f) / 0.42f;
            float gh = gq > 0f && gq < 1f ? 4f + (H - 4f) * PxMath.InQuad(gq) : -100f;
            int shimmer = (int)Math.Floor(ph * 24f);

            for (int y = -1; y >= -H; y--)
            {
                float h = -y - 0.5f, u = h / H, fade = 1f - PxMath.Smooth(0.25f, 1f, u);
                // 越高越窄只剩芯，芯在近顶断成短划
                float w = (4.2f * (1f - 0.45f * u) + 3.2f * (float)Math.Exp(-h / 7f)) * (1f + 0.2f * beat);
                int seg = (int)Math.Floor(h / 3f + PxMath.Rand((int)Math.Floor(h / 9f), 5) * 2f);
                int flick = (int)Math.Floor(ph * 12f);
                if (u > 0.66f && PxMath.Rand(seg, flick, 7) > 1.75f - u * 1.65f) continue;
                bool thread = u > 0.58f && PxMath.Rand(seg, flick, 9) < (u - 0.58f) * 3f;
                int climb = (((h / 30f - ph * 3f) % 1f) + 1f) % 1f < 0.1f ? 1 : 0;
                float trail = gh - h > 0f && gh - h < 18f ? 1f - (gh - h) / 18f : 0f;
                int X = thread ? 0 : (int)Math.Ceiling(w * 1.6f);

                for (int x = -X; x <= X; x++)
                {
                    float q = Math.Abs(x) / w;
                    float cw = 0.2f + 0.18f * (1f - PxMath.Smooth(0f, 0.5f, u));
                    int lvl = q < cw ? 0 : q < 0.47f ? 1 : q < 0.72f ? 2 : q < 1f ? 3 : 4;
                    for (int s = 0; s < 3; s++)
                    {
                        float sx = (s - 1) * w * 0.55f + (float)Math.Sin(h * 0.09f + ph * PxMath.TAU * (s + 1) + s * 2f) * 0.9f;
                        if (Math.Abs(x - sx) < 0.5f) lvl = Math.Max(0, lvl - 1);
                    }
                    if (PxMath.Rand(y, shimmer, 3) < 0.05f && lvl > 0) lvl--;
                    if (q < 0.72f) lvl = Math.Max(0, lvl - climb - (trail > 0.3f ? 1 : 0));
                    // 芯与内带是实光，只有边缘抖动，且边缘先散
                    float a = lvl <= 2 ? 1f : ((1.55f - q) / 0.75f) * fade * 1.2f;
                    if (a <= 0f) continue;
                    uint col = thread ? (u > 0.85f ? C[6] : PxColor.White)
                        : lvl == 0 ? (u > 0.8f ? C[6] : PxColor.White) : C[7 - lvl];
                    p.Dot(x, y, col, a);
                }

                // 沿全长加光：近处一圈紧光，远处一圈随光柱变淡的薄雾
                float near = PxMath.Smooth(8f, 20f, h);
                if ((y & 3) == 0) p.Glow(0.5f, y, w * 2.6f + 6f, C[5], 0.36f * near * (0.3f + 0.7f * fade) * (1f + 0.4f * beat));
                if ((y & 15) == 0) p.Glow(0.5f, y, 34f, C[4], 0.2f * near * (0.25f + 0.75f * fade));
            }

            if (gh > 0f)
            {
                PxPickupLib.Glint(p, 0f, -gh, 3.5f * (1f - gq * 0.5f), C[6], 0.6f);
                p.Glow(0.5f, -gh, 14f, C[5], 0.45f);
            }
            // 光柱脚下最亮：物品冒出处一小团火光
            PxSim.Flare(p, 0.5f, -5f, 8f + 3f * beat + (float)Math.Sin(ph * PxMath.TAU * 4f) * 0.8f, 0.6f + 0.4f * beat, C);
            p.Glow(0.5f, -16f, 16f, C[4], 0.12f + 0.25f * beat);
        }

        // 光柱四周上飘的光尘，有几颗闪烁
        private void Motes(PxPainter p, uint[] C, float t, float T, int seed)
        {
            PxPickupLib.Cycle(t, T, 30, seed, g => g.Range(1.0f, 2.2f), (age, life, r, i) =>
            {
                bool inner = r.Chance(0.3f);
                float side = r.Sign();
                float x0 = inner ? r.Range(-3f, 3f) : side * r.Range(4f, 15f);
                float vy = r.Range(22f, 52f) * (inner ? 1.5f : 1f);
                float x = x0 + (float)Math.Sin(age * r.Range(1.5f, 3.5f) + r.Range(0f, PxMath.TAU)) * 1.6f;
                float y = -r.Range(1f, 10f) - vy * age;
                float k = Math.Min(1f, Math.Min(age / 0.25f, (life - age) / 0.5f));
                if (k <= 0f || y < -H) return;
                if (r.Chance(0.22f))
                {
                    float tw = 0.5f + 0.5f * (float)Math.Sin(age * r.Range(9f, 14f) + r.Range(0f, PxMath.TAU));
                    if (tw * k > 0.3f) PxPickupLib.Glint(p, x, y, tw > 0.75f ? 2f : 1f, C[6], 0.4f * k);
                    return;
                }
                p.Dot(x, y, inner ? PxColor.White : C[6], k * 1.5f);
                p.Dot(x, y + 1, inner ? C[6] : C[4], k);
                p.Dot(x, y + 2, C[3], k * 0.6f);
                p.Glow(x + 0.5f, y + 0.5f, 3.5f, C[5], 0.35f * k);
            });
        }

        public void DrawBack(PxPainter p)
        {
            float t = _t % Meta.Duration;
            float T = Meta.Duration, ph = t / T;
            // 地面一摊稀有度光，物品正下方最亮
            PxPickupLib.Pool(p, 0.5f, 0f, 34f, 5f, _c[4], 0.14f);
            // 光投到身前地面，避开物品本身
            p.Shade(-30f, -0.5f, 31f, 6f, (x, y, o) =>
            {
                float dx = (x - 0.5f) / 30f, dy = y / 6f, d = dx * dx + dy * dy;
                if (d >= 1f) return;
                o.L = _c[5];
                o.K = 0.4f * (float)Math.Pow(1f - (float)Math.Sqrt(d), 2);
            });
            for (int x = -16; x <= 16; x++)
            {
                float q = Math.Abs(x) / 16.5f, a = 1.35f - q * 1.25f;
                p.Dot(x, 0f, q < 0.3f ? PxColor.White : q < 0.6f ? _c[6] : _c[5], a);
                if (q < 0.75f) p.Dot(x, 1f, q < 0.3f ? _c[6] : q < 0.55f ? _c[5] : _c[4], a * 0.8f);
                if (q < 0.4f) p.Dot(x, 2f, _c[4], a * 0.5f);
            }
            // 每道光环的远半圈，在物品与光柱之后
            for (int k = 0; k < RINGS.Length; k++) Ring(p, _c, Since(ph, k) * T, true);
            Column(p, _c, t, T);
        }

        public void Draw(PxPainter p)
        {
            float t = _t % Meta.Duration;
            float T = Meta.Duration, ph = t / T;
            // 躺着的软影，亮地中间压暗
            PxPickupLib.BlobShadow(p, OX - 0.5f, 12.5f, 0.95f);
            Sword(p, _c, ph);
            for (int k = 0; k < RINGS.Length; k++) Ring(p, _c, Since(ph, k) * T, false);
            Motes(p, _c, t, T, _seed);
        }
    }
}
