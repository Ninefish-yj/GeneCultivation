using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 养火环·Kindling Ward（px-tech-yanghuo）：自身位常驻的低矮温养小火盆——脚下一圈贴地炭烬床，
    /// 节拍性小火舌明灭、偶发爆火星、少量余烬上浮。稳态小火盆，不向外扩张圆盘/圆环，也没有高立柱。
    /// 稳态火舌呼吸节拍与炭床几何参考 <see cref="PxCampfire"/>（campfire），把交叉原木压低简化成
    /// 一圈低矮炭烬环。128×128、原点 (64, 112)（脚底）、时长 3.0s 循环、30fps；地面层。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxTechYanghuo : IPxEffect
    {
        public const int FrameW = 128;
        public const int FrameH = 128;
        public const int FrameOx = 64;
        public const int FrameOy = 112;
        public const float Duration = 3f;
        public const int Fps = 30;

        public static readonly PxEffectMeta Meta = new PxEffectMeta("px-tech-yanghuo", "养火环·Kindling Ward",
            FrameW, FrameH, FrameOx, FrameOy, Duration, Fps, "ground");

        private const float D = Duration;
        private const float HC = 14f;

        /// <summary>火：[x, 底, 高度（height 的占比）, 半宽, 是否远排]。整体压低，只在炭床里舔起。</summary>
        private static readonly float[][] Tongs =
        {
            new[] { -8f, -2f, 0.34f, 1.6f, 1f }, new[] { 8f, -2f, 0.36f, 1.6f, 1f },
            new[] { -3f, -3f, 0.62f, 1.8f, 1f }, new[] { 3.4f, -3f, 0.66f, 1.8f, 1f },
            new[] { -10.5f, -1f, 0.16f, 1.3f, 0f }, new[] { 11f, -1f, 0.18f, 1.3f, 0f },
            new[] { -7f, -1.6f, 0.3f, 1.7f, 0f }, new[] { 7f, -1.6f, 0.32f, 1.7f, 0f },
            new[] { -3f, -2.2f, 0.52f, 2.2f, 0f }, new[] { 3f, -2.2f, 0.56f, 2.2f, 0f },
            new[] { 0f, -2.6f, 0.8f, 2.8f, 0f }
        };

        /// <summary>远侧火焰（7 级色阶版，档位不越界）。</summary>
        private static readonly float[][] BackLayers7 =
        {
            new[] { 1f, 1f, 6f }, new[] { 0.76f, 0.86f, 4f },
            new[] { 0.54f, 0.68f, 3f }, new[] { 0.3f, 0.42f, 2f }
        };

        /// <summary>暖灰冷烬：只取暖褐灰，不用冷紫灰。</summary>
        private static readonly uint[] Ash =
        {
            PxColor.Hex("#3a2c20"), PxColor.Hex("#574434"), PxColor.Hex("#75604a")
        };

        private readonly uint[] _hot;
        private readonly uint[] _coal;
        private readonly uint _smoke;
        private readonly int _s;
        private float _t;

        public PxTechYanghuo(uint[] palette = null, int seed = 7)
        {
            _hot = PxFireLib.HotFirst(PxColor.Fit(palette ?? new[]
            {
                PxColor.Hex("#2A140C"), PxColor.Hex("#5C2A12"), PxColor.Hex("#9A4A1E"),
                PxColor.Hex("#D97A33"), PxColor.Hex("#F2A95C"), PxColor.Hex("#FBE0B8"),
                PxColor.Hex("#FFF4E6")
            }, 7));
            _coal = PxColor.Fit(new[]
            {
                PxColor.Hex("#170B06"), PxColor.Hex("#2A140C"), PxColor.Hex("#3B1D10")
            }, 3);
            _smoke = PxColor.Mix(_hot[6], _hot[5], 0.35f);
            _s = seed;
        }

        public void Update(float dt)
        {
            _t += dt;
            if (_t > D) _t -= D;
        }

        public void DrawBack(PxPainter p)
        {
        }

        /// <summary>脚下炭烬床：一圈贴地扁椭圆，炭块在热里呼吸，外缘是暖灰白冷灰。</summary>
        private void Coals(PxPainter p)
        {
            uint[] W = _coal, H = _hot;
            float t = _t;
            int S = _s;
            p.Shade(-17f, -3.5f, 17f, 2.5f, (x, y, o) =>
            {
                float dx = x / 16f, dy = (y + 0.3f) / 3.2f, d = dx * dx + dy * dy;
                if (d > 1f) return;
                float h = PxMath.Rand((int)Math.Floor(x / 2f), (int)Math.Floor(y), S + 20);
                if (d > 0.55f && h < 0.55f) { o.C = Ash[h < 0.15f ? 2 : h < 0.32f ? 1 : 0]; return; }
                if (h > 0.5f)
                {
                    float g = (0.5f + 0.5f * (float)Math.Sin((t / D) * Math.PI * 4 + h * 40f)) * (1.1f - d);
                    o.K = 0.35f * g;
                    o.C = g > 0.7f ? H[2] : g > 0.5f ? H[3] : g > 0.3f ? H[4] : H[5];
                    return;
                }
                o.C = h > 0.3f ? W[1] : W[0];
            });
        }

        public void Draw(PxPainter p)
        {
            float t = _t;
            int S = _s;
            uint[] H = _hot;
            PxFireLib.NoiseFn n = PxFireLib.LoopNoiseAt(t, D);
            float Fl(float tt) => 0.74f + 0.16f * PxFireLib.LoopNoiseAt(tt, D)(7.3f, S + 1, 0f)
                                        + 0.1f * PxFireLib.LoopNoiseAt(tt, D)(19f, S + 2, 0f);
            float fl = Fl(t);
            uint glow = PxColor.Mix(PxColor.Mix(H[3], H[4], 0.5f), PxColor.White, 0.25f);
            uint[] sparks = { H[1], H[2], H[4], H[5] };
            uint[] emb = { H[1], H[2], H[4], H[6] };
            var rnd = new PxMath.Rng(S);

            // 火舌：位置/高度/半宽带随机抖动，越宽的火舌用越多层橙色（免得光洗白形状）
            int cnt = Tongs.Length;
            var dx = new float[cnt];
            var by = new float[cnt];
            var hs = new float[cnt];
            var ws = new float[cnt];
            var back = new bool[cnt];
            var env = new float[cnt];
            var seedOf = new int[cnt];
            for (int i = 0; i < cnt; i++)
            {
                float[] row = Tongs[i];
                dx[i] = row[0] + rnd.Range(-0.4f, 0.4f);
                by[i] = row[1];
                hs[i] = 3f + HC * row[2] * rnd.Range(0.92f, 1.08f);
                ws[i] = row[3] * rnd.Range(0.9f, 1.1f);
                back[i] = row[4] != 0f;
                env[i] = row[2];
                seedOf[i] = (S * 7 + i) * 13;
            }

            float Lean(float tt) => PxFireLib.LoopNoiseAt(tt, D)(0.67f, S + 90, 0f) * 0.12f;
            float Height(int i, float tt)
            {
                float leap = Math.Max(0f, PxFireLib.LoopNoiseAt(tt, D)(2.6f, seedOf[i] + 70, 0f) - 0.55f) * 1.4f;
                return (hs[i] + 0.25f * hs[i] * PxFireLib.LoopNoiseAt(tt, D)(3.3f, seedOf[i], 0f) + hs[i] * leap)
                       * (0.9f + 0.1f * Fl(tt));
            }
            float Sweep(int i, float tt, float h)
            {
                return PxFireLib.LoopNoiseAt(tt, D)(2.2f, seedOf[i] + 40, 0f) * (1f + h * 0.08f)
                       + Lean(tt) * h * 0.9f - PxMath.Clamp(dx[i] * 0.3f, -2.5f, 2.5f);
            }
            void Tip(int i, float tt, out float tx, out float ty)
            {
                float h = Height(i, tt);
                tx = dx[i] + Sweep(i, tt, h) * 0.85f;
                ty = by[i] - h * 0.88f + 3f;
            }

            // 薄烟：顶端缓缓升起，留在最后面
            int smokeN = (int)Math.Round(14f * D);
            for (int i = 0; i < smokeN; i++)
            {
                float qx = rnd.Range(-4f, 4f), qy = -HC * 0.7f - rnd.Range(0f, 6f);
                float qvx = rnd.Range(-2f, 2f), qvy = -rnd.Range(8f, 13f);
                float life = rnd.Range(2f, 2.8f), size = rnd.Range(2.2f, 3.2f);
                for (float age = PxMath.Wrap(t, D); age < life; age += D)
                {
                    float x, y, vx, vy;
                    PxFireLib.Drift(qx, qy, qvx, qvy, age, 4f, -20f, 1.6f, 1f, out x, out y, out vx, out vy);
                    PxFireLib.SmokePuff(p, x + PxFireLib.LoopNoiseAt(t - age, D)(0.8f, S + 60, 0f) * (2f + 3f * age), y,
                        1f - age / life, size, _smoke, false, 0.6f);
                }
            }

            // 火团：从舌尖甩出，在火上方烧尽，一部分化成烟
            var puffs = new List<float[]>();
            int puffPer = (int)Math.Round(12f * D);
            int puffTotal = cnt * puffPer;
            for (int j = 0; j < puffTotal; j++)
            {
                int i = j % cnt;
                float fire = rnd.Range(0.14f, 0.3f), sl = rnd.Range(0.8f, 1.3f);
                bool smokes = rnd.Chance(0.35f);
                float ox = rnd.Range(-1f, 1f), oy = rnd.Range(0f, 3f);
                float qvx = rnd.Range(-4f, 4f), qvy = -rnd.Range(12f, 24f);
                float ps = rnd.Range(0.8f, 1.5f) * (0.8f + 0.6f * env[i]), pf = rnd.Next();
                float life = fire + (smokes ? 1.3f : 0f);
                for (float age = PxMath.Wrap(t, D); age < life; age += D)
                {
                    float tx, ty;
                    Tip(i, t - age, out tx, out ty);
                    float x, y, vx, vy;
                    PxFireLib.Drift(tx + ox, ty + oy, qvx, qvy, Math.Min(age, fire), 0f, -95f, 5f, 3.2f,
                        out x, out y, out vx, out vy);
                    if (age < fire) { puffs.Add(new[] { x, y, 1f - age / fire, ps, pf }); continue; }
                    if (age - fire > sl) continue;
                    float sx, sy, svx, svy;
                    PxFireLib.Drift(x, y, vx * 0.6f, vy * 0.6f - 6f, age - fire, 2f, -16f, 1.6f, 1.2f,
                        out sx, out sy, out svx, out svy);
                    PxFireLib.SmokePuff(p, sx, sy, 1f - (age - fire) / sl, ps * 0.7f, _smoke);
                }
            }

            Coals(p);
            for (int i = 0; i < cnt; i++)
            {
                if (!back[i]) continue;
                float h = Height(i, t);
                PxFireLib.FlameTongue(p, dx[i], by[i], h, ws[i], Sweep(i, t, h), n, seedOf[i], H,
                    BackLayers7, 0.5f, 1.1f + h * 0.04f);
            }
            // 从炭床往上舔的小火
            int lickFire = (int)Math.Round(50f * D);
            for (int i = 0; i < lickFire; i++)
            {
                float qx = rnd.Range(-8f, 8f), qy = -rnd.Range(2f, 6f);
                float qvx = rnd.Range(-5f, 5f), qvy = -rnd.Range(16f, 32f);
                float life = rnd.Range(0.16f, 0.3f), size = rnd.Range(1f, 1.7f), f = rnd.Next();
                for (float age = PxMath.Wrap(t, D); age < life; age += D)
                {
                    float x, y, vx, vy;
                    PxFireLib.Drift(qx, qy, qvx, qvy, age, 0f, -95f, 5f, 3.2f, out x, out y, out vx, out vy);
                    PxFireLib.FirePuff(p, x, y, 1f - age / life, size, f, H);
                }
            }
            for (int i = 0; i < cnt; i++)
            {
                if (back[i]) continue;
                float h = Height(i, t);
                PxFireLib.FlameTongue(p, dx[i], by[i], h, ws[i], Sweep(i, t, h), n, seedOf[i], H,
                    ws[i] > 2.2f ? PxFireLib.BigLayers : PxFireLib.Layers, 0.5f, 1.1f + h * 0.04f);
            }
            // 从舌尖撕下的火苗：上升、收小
            int lickN = (int)Math.Round(8f * D);
            for (int j = 0; j < cnt * lickN; j++)
            {
                int i = j % cnt;
                float qvx = rnd.Range(-3f, 3f), qvy = -rnd.Range(10f, 18f);
                float size = rnd.Range(0.9f, 1.5f) * (0.8f + 0.5f * env[i]);
                for (float age = PxMath.Wrap(t, D); age < 0.26f; age += D)
                {
                    float tx, ty;
                    Tip(i, t - age, out tx, out ty);
                    PxFireLib.Lick(p, tx + qvx * age, ty - 2f + qvy * age, 1f - age / 0.26f, size, H);
                }
            }
            foreach (var q in puffs) PxFireLib.FirePuff(p, q[0], q[1], q[2], q[3], q[4], H);

            // 爆响：偶发一声裂响、一闪、一把火星从炭床里崩出来
            int pops = (int)Math.Round(3f * D);
            for (int i = 0; i < pops; i++)
            {
                float qx = rnd.Range(-8f, 8f), qy = -rnd.Range(3f, 6f);
                int qn = rnd.Int(3, 5), qseed = rnd.Int(0, 999999);
                const float life = 0.7f;
                for (float age = PxMath.Wrap(t, D); age < life; age += D)
                {
                    if (age < 0.08f)
                    {
                        p.Px(qx, qy, PxColor.White);
                        p.Glow(qx, qy, 10f, H[1], 0.6f * (1f - age / 0.08f));
                    }
                    var r2 = new PxMath.Rng(qseed);
                    for (int j = 0; j < qn; j++)
                    {
                        float a = -(float)Math.PI / 2f + r2.Range(-0.8f, 0.8f), sp = r2.Range(90f, 190f);
                        float slife = r2.Range(0.25f, 0.55f);
                        if (age >= slife) continue;
                        float x, y, vx, vy;
                        PxFireLib.SparkAt(qx, qy, (float)Math.Cos(a) * sp, (float)Math.Sin(a) * sp, age, 427f, 2.2f,
                            out x, out y, out vx, out vy);
                        PxFireLib.Spark(p, x, y, vx, vy, 1f - age / slife, sparks);
                    }
                }
            }
            // 被热气带上去的余烬：游走、冷却
            int embN = (int)Math.Round(26f * D);
            for (int i = 0; i < embN; i++)
            {
                float qx = rnd.Range(-6f, 6f), qy = -rnd.Range(6f, 12f);
                float qvx = rnd.Range(-12f, 12f), qvy = -rnd.Range(20f, 45f);
                float life = rnd.Range(1.1f, 2.2f), size = rnd.Chance(0.15f) ? 2f : rnd.Range(1f, 1.5f);
                float a0 = rnd.Range(0f, 6.3f), b0 = rnd.Range(0f, 6.3f);
                for (float age = PxMath.Wrap(t, D); age < life; age += D)
                {
                    float x, y, vx, vy;
                    PxFireLib.Drift(qx, qy, qvx, qvy, age, 0f, -30f, 1.6f, 1.6f, out x, out y, out vx, out vy);
                    PxFireLib.Ember(p,
                        x + 6f * ((float)Math.Sin(age * 2.3f + a0) - (float)Math.Sin(a0)),
                        y + 2f * ((float)Math.Sin(age * 3f + b0) - (float)Math.Sin(b0)),
                        1f - age / life, size, emb, age * 40f + a0);
                }
            }

            // 光：一团暖房光、两颗火心、地上一摊亮，都跟着火焰呼吸
            float br = 0.92f + 0.08f * n(0.67f, S + 3, 0f);
            float lx = Lean(t) * 10f;
            p.Glow(lx, -6f, 52f * br * (0.9f + 0.1f * fl), glow, 0.3f * fl);
            foreach (var g in new[] { new[] { -5f, -12f, 0.85f }, new[] { 0f, -15f, 1f }, new[] { 5f, -12f, 0.85f } })
            {
                p.Glow(g[0] + lx, g[1], 32f * br, glow, 0.3f * g[2] * fl);
                p.Glow(g[0] * 0.6f, g[1] + 9f, 12f, H[2], 0.16f * g[2] * fl);
            }
            p.Glow(0f, -3f, 8f, H[0], 0.16f * fl);
            PxFireLib.FloorLight(p, 0f, 0.5f, 34f, 6f, glow, 0.3f * fl);
        }
    }
}
