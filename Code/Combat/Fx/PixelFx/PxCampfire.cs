using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 篝火（上游 src/fx/fire/campfire.js 的移植）：交叉架起的原木、铺在下面的炭床、活泼的火——
    /// 舔舐乱窜的火舌、爆响的火星、飘升的余烬、卷起的烟，还有地上一摊暖光。
    /// 128×128、原点 (64, 112)、时长 3s 循环。
    /// 火舌/火苗/火团/烟/余烬/火星配方改编自 Sprite Fusion 的开源火焰（MIT，Copyright 2026 Hugo Duprez）。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxCampfire : IPxEffect
    {
        public const int FrameW = 128;
        public const int FrameH = 128;
        public const int FrameOx = 64;
        public const int FrameOy = 112;
        public const float Duration = 3f;
        public const int Fps = 30;

        public static readonly PxEffectMeta Meta = new PxEffectMeta("campfire", "篝火",
            FrameW, FrameH, FrameOx, FrameOy, Duration, Fps, "ground");

        private const float D = Duration;
        private const float Cross = 0.56f;

        /// <summary>原木：近端 (x0, y0) 到远端 (x1, y1)，半径 r。</summary>
        private static readonly float[][] Logs =
        {
            new[] { -19f, 2f, 15f, -12f, 3.4f },
            new[] { 19f, 2f, -15f, -12f, 3.4f }
        };

        /// <summary>火：[x, 底, 高度（height 的占比）, 半宽, 是否远排]。</summary>
        private static readonly float[][] Tongs =
        {
            new[] { -7.5f, -7f, 0.42f, 1.8f, 1f },
            new[] { 7.5f, -7f, 0.46f, 1.8f, 1f },
            new[] { -3f, -9f, 0.78f, 2f, 1f },
            new[] { 3.2f, -9f, 0.82f, 2f, 1f },
            new[] { -12f, -3f, 0.14f, 1.3f, 0f },
            new[] { 12.5f, -3f, 0.16f, 1.3f, 0f },
            new[] { -9.5f, -4.5f, 0.3f, 1.9f, 0f },
            new[] { 9.5f, -4.5f, 0.34f, 1.9f, 0f },
            new[] { -5f, -6f, 0.6f, 2.6f, 0f },
            new[] { 5.2f, -6f, 0.66f, 2.6f, 0f },
            new[] { 0f, -7f, 1f, 3.4f, 0f }
        };

        private static readonly uint Smoke1 = PxColor.Hex("#5b5566");
        private static readonly uint[] Ash = { PxColor.Hex("#2a2530"), PxColor.Hex("#4a4350"), PxColor.Hex("#6b6270") };

        private readonly uint[] _hot;
        private readonly uint[] _wood;
        private readonly int _s;
        private readonly float _h;
        private float _t;

        public PxCampfire(uint[] palette = null, uint[] wood = null, int seed = 3, float height = 22f)
        {
            var pal = palette ?? new[]
            {
                PxColor.Hex("#4a1712"), PxColor.Hex("#8a1f17"), PxColor.Hex("#c9281f"),
                PxColor.Hex("#f2561d"), PxColor.Hex("#ff8a2a"), PxColor.Hex("#ffc23d"),
                PxColor.Hex("#ffe26b"), PxColor.Hex("#fff3a6"), PxColor.Hex("#ffffff")
            };
            _hot = PxFireLib.HotFirst(PxColor.Fit(pal, 9));
            _wood = PxColor.Fit(wood ?? new[]
            {
                PxColor.Hex("#0e080a"), PxColor.Hex("#24130f"), PxColor.Hex("#3b2216"),
                PxColor.Hex("#5a3520"), PxColor.Hex("#8a5a34"), PxColor.Hex("#b9884f")
            }, 6);
            _s = seed;
            _h = height;
        }

        public void Update(float dt)
        {
            _t += dt;
            if (_t > D) _t -= D;
        }

        public void DrawBack(PxPainter p)
        {
        }

        /// <summary>
        /// 一根原木：从近端到远端、半径 r，只画 u0~u1 这段——1 像素暗边、受光的顶面、顺纹的沟槽、
        /// 阴影里的底面；靠近火的部分焦黑，缝里透出呼吸的余烬。
        /// </summary>
        private void Log(PxPainter p, float[] L, float u0, float u1)
        {
            uint[] W = _wood, H = _hot;
            float x0 = L[0], y0 = L[1], x1 = L[2], y1 = L[3], r = L[4], t = _t;
            int S = _s;
            float dx = x1 - x0, dy = y1 - y0, len = (float)Math.Sqrt(dx * dx + dy * dy), ax = dx / len, ay = dy / len;
            float nx = -ay, ny = ax;
            if (ny < 0f) { nx = -nx; ny = -ny; }
            float rim = 1f - 1.05f / r;
            p.Shade(Math.Min(x0, x1) - r - 1f, Math.Min(y0, y1) - r - 1f,
                Math.Max(x0, x1) + r + 1f, Math.Max(y0, y1) + r + 1f, (x, y, o) =>
            {
                float along = (x - x0) * ax + (y - y0) * ay, u = along / len;
                float s = ((x - x0) * nx + (y - y0) * ny) / r;
                if (u < u0 || u > u1 || Math.Abs(s) > 1f) return;
                float burn = PxMath.Clamp(1.2f - Math.Abs(x) / 8f);
                int lane = (int)Math.Round(s * r * 0.85f);
                float run = PxMath.Rand((int)Math.Floor(along / 3f), lane, S);
                if (Math.Abs(s) > rim || along > len - 1f) { o.C = s < 0f && burn > 0.4f ? H[7] : W[0]; return; }
                if (burn > 0.35f && lane < 2)
                {
                    // 焦黑：黑炭，顺纹的裂缝里有余烬在呼吸
                    if (run < 0.55f && lane > -2)
                    {
                        float g = 0.5f + 0.5f * (float)Math.Sin((t / D) * Math.PI * 6 + PxMath.Rand((int)Math.Floor(along / 2f), lane, S + 1) * 6.3f);
                        o.K = 0.3f * burn * g;
                        o.C = g > 0.72f ? H[3] : g > 0.4f ? H[4] : H[5];
                        return;
                    }
                    o.C = lane < -1 ? W[1] : W[0];
                    return;
                }
                if (lane <= -2) { o.C = run < 0.25f ? W[2] : PxColor.Mix(W[3], H[4], 0.45f * burn); return; }
                if (lane == -1) { o.C = run < 0.45f ? W[1] : W[2]; return; }
                if (lane == 0) { o.C = run < 0.2f ? W[1] : W[2]; return; }
                o.C = run < 0.4f ? W[0] : W[1];
            });
            // 近端的切面：暗边、浅色边材、年轮绕着一颗深心
            if (u0 <= 0f)
                p.Ellipse(x0, y0, r * 0.62f, r + 0.2f, d => d > 0.78f ? W[0] : d > 0.56f ? W[5] : d > 0.32f ? W[4] : W[3]);
        }

        /// <summary>原木底下的炭床：炭在热里呼吸，边缘是一圈灰白的冷灰。</summary>
        private void Coals(PxPainter p)
        {
            uint[] W = _wood, H = _hot;
            float t = _t;
            int S = _s;
            p.Shade(-15f, -3f, 15f, 2f, (x, y, o) =>
            {
                float dx = x / 14f, dy = (y + 0.3f) / 2.2f, d = dx * dx + dy * dy;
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
            float t = _t, HC = _h;
            int S = _s;
            uint[] H = _hot;
            PxFireLib.NoiseFn n = PxFireLib.LoopNoiseAt(t, D);
            float Fl(float tt) => 0.74f + 0.16f * PxFireLib.LoopNoiseAt(tt, D)(7.3f, S + 1, 0f)
                                        + 0.1f * PxFireLib.LoopNoiseAt(tt, D)(19f, S + 2, 0f);
            float fl = Fl(t);
            uint glow = PxColor.Mix(PxColor.Mix(H[3], H[4], 0.5f), PxColor.White, 0.25f);
            uint smoke = PxColor.Mix(Smoke1, H[6], 0.25f);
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

            // 烟：顶端升起卷曲的羽流，留在最后面；每团烟带着离火时的摆动，wiggle 顺着羽流往上爬
            int smokeN = (int)Math.Round(48f * D);
            for (int i = 0; i < smokeN; i++)
            {
                float qx = rnd.Range(-5f, 5f), qy = -HC * 0.8f - rnd.Range(0f, 8f);
                float qvx = rnd.Range(-2f, 2f), qvy = -rnd.Range(10f, 17f);
                float life = rnd.Range(2f, 2.9f), size = rnd.Range(2.4f, 3.8f);
                for (float age = PxMath.Wrap(t, D); age < life; age += D)
                {
                    float x, y, vx, vy;
                    PxFireLib.Drift(qx, qy, qvx, qvy, age, 4f, -20f, 1.6f, 1f, out x, out y, out vx, out vy);
                    PxFireLib.SmokePuff(p, x + PxFireLib.LoopNoiseAt(t - age, D)(0.8f, S + 60, 0f) * (2f + 3f * age), y,
                        1f - age / life, size, smoke);
                }
            }

            // 火团：从舌尖甩出，在火上方烧尽，一部分化成烟
            var puffs = new List<float[]>();
            int puffPer = (int)Math.Round(24f * D);
            int puffTotal = cnt * puffPer;
            for (int j = 0; j < puffTotal; j++)
            {
                int i = j % cnt;
                float fire = rnd.Range(0.14f, 0.3f), sl = rnd.Range(0.8f, 1.4f);
                bool smokes = rnd.Chance(0.45f);
                float ox = rnd.Range(-1f, 1f), oy = rnd.Range(0f, 4f);
                float qvx = rnd.Range(-4f, 4f), qvy = -rnd.Range(15f, 30f);
                float ps = rnd.Range(0.8f, 1.6f) * (0.8f + 0.6f * env[i]), pf = rnd.Next();
                float life = fire + (smokes ? 1.4f : 0f);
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
                    PxFireLib.SmokePuff(p, sx, sy, 1f - (age - fire) / sl, ps * 0.7f, 0u);
                }
            }

            Coals(p);
            foreach (var L in Logs) Log(p, L, Cross, 1f);
            for (int i = 0; i < cnt; i++)
            {
                if (!back[i]) continue;
                float h = Height(i, t);
                PxFireLib.FlameTongue(p, dx[i], by[i], h, ws[i], Sweep(i, t, h), n, seedOf[i], H,
                    PxFireLib.BackLayers, 0.5f, 1.1f + h * 0.04f);
            }
            // 从烧着的木头往上舔的小火
            int lickFire = (int)Math.Round(90f * D);
            for (int i = 0; i < lickFire; i++)
            {
                float qx = rnd.Range(-10f, 10f), qy = -rnd.Range(3f, 8f);
                float qvx = rnd.Range(-5f, 5f), qvy = -rnd.Range(20f, 40f);
                float life = rnd.Range(0.16f, 0.3f), size = rnd.Range(1f, 1.8f), f = rnd.Next();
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
            int lickN = (int)Math.Round(12f * D);
            for (int j = 0; j < cnt * lickN; j++)
            {
                int i = j % cnt;
                float qvx = rnd.Range(-3f, 3f), qvy = -rnd.Range(12f, 22f);
                float size = rnd.Range(0.9f, 1.6f) * (0.8f + 0.5f * env[i]);
                for (float age = PxMath.Wrap(t, D); age < 0.26f; age += D)
                {
                    float tx, ty;
                    Tip(i, t - age, out tx, out ty);
                    PxFireLib.Lick(p, tx + qvx * age, ty - 2f + qvy * age, 1f - age / 0.26f, size, H);
                }
            }
            foreach (var q in puffs) PxFireLib.FirePuff(p, q[0], q[1], q[2], q[3], q[4], H);
            foreach (var L in Logs) Log(p, L, 0f, Cross);

            // 爆响：一声裂响、一闪、一把火星从木柴里崩出来，落在地上还弹
            int pops = (int)Math.Round(4f * D);
            for (int i = 0; i < pops; i++)
            {
                float qx = rnd.Range(-9f, 9f), qy = -rnd.Range(4f, 9f);
                int qn = rnd.Int(3, 5), qseed = rnd.Int(0, 999999);
                const float life = 0.7f;
                for (float age = PxMath.Wrap(t, D); age < life; age += D)
                {
                    if (age < 0.08f)
                    {
                        p.Px(qx, qy, PxColor.White);
                        p.Glow(qx, qy, 12f, H[1], 0.7f * (1f - age / 0.08f));
                    }
                    var r2 = new PxMath.Rng(qseed);
                    for (int j = 0; j < qn; j++)
                    {
                        float a = -(float)Math.PI / 2f + r2.Range(-0.8f, 0.8f), sp = r2.Range(110f, 220f);
                        float slife = r2.Range(0.25f, 0.6f);
                        if (age >= slife) continue;
                        float x, y, vx, vy;
                        PxFireLib.SparkAt(qx, qy, (float)Math.Cos(a) * sp, (float)Math.Sin(a) * sp, age, 427f, 2.2f,
                            out x, out y, out vx, out vy);
                        PxFireLib.Spark(p, x, y, vx, vy, 1f - age / slife, sparks);
                    }
                }
            }
            // 被热气带上去的余烬：游走、冷却
            int embN = (int)Math.Round(36f * D);
            for (int i = 0; i < embN; i++)
            {
                float qx = rnd.Range(-7f, 7f), qy = -rnd.Range(8f, 18f);
                float qvx = rnd.Range(-15f, 15f), qvy = -rnd.Range(25f, 60f);
                float life = rnd.Range(1.1f, 2.5f), size = rnd.Chance(0.15f) ? 2f : rnd.Range(1f, 1.6f);
                float a0 = rnd.Range(0f, 6.3f), b0 = rnd.Range(0f, 6.3f);
                for (float age = PxMath.Wrap(t, D); age < life; age += D)
                {
                    float x, y, vx, vy;
                    PxFireLib.Drift(qx, qy, qvx, qvy, age, 0f, -30f, 1.6f, 1.6f, out x, out y, out vx, out vy);
                    PxFireLib.Ember(p,
                        x + 7f * ((float)Math.Sin(age * 2.3f + a0) - (float)Math.Sin(a0)),
                        y + 2f * ((float)Math.Sin(age * 3f + b0) - (float)Math.Sin(b0)),
                        1f - age / life, size, emb, age * 40f + a0);
                }
            }

            // 光：一团大的暖房光、三颗火心、地上一摊亮，都跟着火焰呼吸
            float br = 0.92f + 0.08f * n(0.67f, S + 3, 0f);
            float lx = Lean(t) * 12f;
            p.Glow(lx, -8f, 74f * br * (0.9f + 0.1f * fl), glow, 0.3f * fl);
            foreach (var g in new[] { new[] { -6f, -17f, 0.85f }, new[] { 0f, -21f, 1f }, new[] { 6f, -17f, 0.85f } })
            {
                p.Glow(g[0] + lx, g[1], 46f * br, glow, 0.3f * g[2] * fl);
                p.Glow(g[0] * 0.6f, g[1] + 13f, 15f, H[2], 0.16f * g[2] * fl);
            }
            p.Glow(0f, -3f, 9f, H[0], 0.16f * fl);
            PxFireLib.FloorLight(p, 0f, 0.5f, 48f, 8f, glow, 0.3f * fl);
        }
    }
}
