using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 喷火器（上游 src/fx/fire/flamethrower.js 的移植）：朝右喷出的加压火流——喷嘴一点蓝色引火，
    /// 火流里有一道道涌波、中途呛一下，甩下燃烧的油滴，末端卷起来化成烟。
    /// 184×104、原点 (30, 60)、时长 1.6s 循环。火团/烟/火星配方改编自 Sprite Fusion 开源爆炸（MIT，© 2026 Hugo Duprez）。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxFlamethrower : IPxEffect
    {
        public const int FrameW = 184;
        public const int FrameH = 104;
        public const int FrameOx = 30;
        public const int FrameOy = 60;
        public const float Duration = 1.6f;
        public const int Fps = 30;

        public static readonly PxEffectMeta Meta = new PxEffectMeta("flamethrower", "喷火器",
            FrameW, FrameH, FrameOx, FrameOy, Duration, Fps, "dark");

        private const float D = Duration;
        private const float Cough = 0.55f;
        private static readonly uint Soot = PxColor.Hex("#2a2430");

        private readonly uint[] _hot;
        private readonly uint[] _pilot;
        private readonly int _s;
        private readonly float _reach;
        private readonly float _speed;
        private float _t;

        public PxFlamethrower(uint[] palette = null, float reach = 112f, float speed = 280f, int seed = 3)
        {
            _hot = PxFireLib.HotFirst(PxColor.Fit(palette ?? new[]
            {
                PxColor.Hex("#4a1712"), PxColor.Hex("#8a1f17"), PxColor.Hex("#c9281f"),
                PxColor.Hex("#f2561d"), PxColor.Hex("#ff8a2a"), PxColor.Hex("#ffc23d"),
                PxColor.Hex("#ffe26b"), PxColor.Hex("#fff3a6"), PxColor.Hex("#ffffff")
            }, 9));
            _pilot = PxColor.Fit(new[]
            {
                PxColor.Hex("#1b2a8a"), PxColor.Hex("#3a62e0"), PxColor.Hex("#a8d4ff")
            }, 3);
            _reach = reach;
            _speed = speed;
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

        /// <summary>流量：一圈里在 COUGH 处呛一下，随后又涌回来。</summary>
        private static float Flow(float te)
        {
            float u = PxMath.Wrap(te, D);
            float d = u - Cough - 0.2f;
            return 1f - PxMath.Smooth(Cough, Cough + 0.04f, u) * (1f - PxMath.Smooth(Cough + 0.1f, Cough + 0.16f, u))
                   + 0.25f * (float)Math.Exp(-(d / 0.05f) * (d / 0.05f));
        }

        public void Draw(PxPainter p)
        {
            float t = _t, L = _reach, V = _speed;
            int S = _s;
            uint[] H = _hot;
            PxFireLib.NoiseFn n = PxFireLib.LoopNoiseAt(t, D);
            uint glow = PxColor.Mix(PxColor.Mix(H[3], H[4], 0.5f), PxColor.White, 0.25f);
            uint[] sparks = { H[1], H[2], H[4], H[5] };
            uint smoke = PxColor.Mix(Soot, H[7], 0.3f);

            // 火流中心线：喷嘴处笔直，越远越下垂、越晃
            float Cy(float x)
            {
                float u = x / L;
                return 5f * u * u + n(1.2f, S + 9, x * 0.02f) * 2.2f * (float)Math.Pow(u, 1.5f);
            }
            float Width(float x) => (2.1f + 5f * (float)Math.Pow(x / L, 0.7f)) * Flow(t - x / V);

            // 末端卷曲：推力用尽处，燃着的燃料卷上去、往回翻，最后化成烟
            var fire = new System.Collections.Generic.List<float[]>();
            var smokeList = new System.Collections.Generic.List<float[]>();
            var rnd = new PxMath.Rng(unchecked((int)PxMath.Hash(S + 100, 80)));
            int curlN = (int)Math.Round(80f * D);
            for (int i = 0; i < curlN; i++)
            {
                float a0 = rnd.Range(-0.3f, 0.5f), R0 = rnd.Range(9f, 15f), w = rnd.Range(5f, 7.5f);
                float up = rnd.Range(4f, 12f), ddx = rnd.Range(-6f, 2f);
                float fl = rnd.Range(0.38f, 0.62f), sl = rnd.Range(0.6f, 1f);
                float size = rnd.Range(2.4f, 4.4f), f = rnd.Next();
                for (float age = PxMath.Wrap(t, D); age < 1.6f; age += D)
                {
                    float k = Flow(t - age - L / V);
                    if (k < 0.4f) continue;
                    float x0 = L + ddx, y0 = Cy(L), a = Math.Min(age, fl) * w + a0;
                    float x = x0 + R0 * (float)Math.Sin(a), y = y0 - R0 * (1f - (float)Math.Cos(a)) - up * age;
                    if (age < fl) { fire.Add(new[] { age / fl, x, y, size, f, k }); continue; }
                    if (age - fl < sl) smokeList.Add(new[] { (age - fl) / sl, x - (age - fl) * 6f, y - (age - fl) * 16f, size });
                }
            }
            foreach (var q in smokeList)
                PxFireLib.SmokePuff(p, q[1], q[2], 1f - q[0], q[3] * 1.2f, smoke, true, 0.85f);
            fire.Sort((a, b) => b[0].CompareTo(a[0]));
            foreach (var q in fire)
                PxFireLib.FirePuff(p, q[1], q[2], 1f - q[0], q[3] * (0.8f + 1.1f * q[0]) * q[5], q[4], H, 0.1f);

            // 顺着火流往上舔、被气流往后压的火舌
            for (int i = 0; i < 13; i++)
            {
                int nb = (S * 3 + i) * 19;
                float phase = (i * 0.618f + t / D) % 1f, x = 10f + phase * (L - 14f), k = Flow(t - x / V);
                if (k < 0.35f) continue;
                float h = (2f + 11f * (x / L)) * (0.55f + 0.6f * (0.5f + 0.5f * n(5f, nb + 1, 0f))) * k
                          * Math.Min(1f, (1f - phase) * 6f);
                PxFireLib.FlameTongue(p, x, Cy(x) - Width(x) * 0.6f, h, 1.1f + 1.6f * (x / L), -h * 0.55f, n, nb, H,
                    PxFireLib.Layers);
            }

            // 火流本体：白芯包在黄、橙、红皮里，一道涌波顺流往下冲
            int P = (int)Math.Round(D * 3f);
            for (float x = 0; x <= L; x++)
            {
                float c = Cy(x);
                float w = Width(x) * (1f + 0.15f * PxMath.Pnoise(x * 0.4f - (t / D) * 24f, 24, S + 4));
                if (w < 0.4f) continue;
                float su = PxMath.Wrap(x * 0.035f - (t / D) * P, 1f);
                int surge = su < 0.12f ? 1 : 0;
                for (int y = (int)Math.Floor(c - w - 1f); y <= (int)Math.Ceiling(c + w + 1f); y++)
                {
                    float q = Math.Abs(y + 0.5f - c) / w;
                    if (q > 1.15f) continue;
                    int lvl = (q < 0.3f ? 0 : q < 0.55f ? 1 : q < 0.78f ? 2 : q < 1f ? 3 : 4)
                              + (x > L * 0.45f && q < 0.55f ? 1 : 0);
                    lvl = Math.Max(0, Math.Min(4, lvl - surge));
                    if (lvl == 4 && PxMath.Pnoise(x * 0.5f + y * 7.3f - (t / D) * 40f, 40, S + 6) < 0f) continue;
                    p.Px(x, y, new[] { H[0], H[2], H[4], H[6], H[7] }[lvl]);
                }
                // 两条在燃料里拧着往前跑的亮丝
                for (int ph = 0; ph < 2; ph++)
                {
                    float a = x * 0.22f - (t / D) * (float)Math.PI * 2f * 9f + ph * (float)Math.PI;
                    float sy = c + (float)Math.Sin(a) * w * 0.55f;
                    if ((float)Math.Cos(a) > -0.1f && w > 1.2f) p.Px(x, sy, (float)Math.Cos(a) > 0.55f ? H[0] : H[1]);
                }
            }

            // 喷嘴的引火：一小锥蓝气
            float pk = Flow(t);
            for (int x = 0; x < 6; x++)
                for (int y = -2; y <= 2; y++)
                    if (Math.Abs(y) <= 2f - x * 0.3f) p.Px(x, y, Math.Abs(y) < 1 ? (x < 2 ? _pilot[2] : _pilot[1]) : _pilot[0]);
            p.Circle(1f, 0f, 1.6f * pk, PxColor.White);

            // 被甩下来的燃烧油滴：拖着火弧落下、烧尽
            var dropRnd = new PxMath.Rng(unchecked((int)PxMath.Hash(S + 200, 10)));
            int dropN = (int)Math.Round(10f * D);
            for (int i = 0; i < dropN; i++)
            {
                float d0 = dropRnd.Range(20f, 95f), vxK = dropRnd.Range(0.3f, 0.6f), vy0 = dropRnd.Range(-25f, 15f);
                float life = dropRnd.Range(0.35f, 0.6f);
                for (float age = PxMath.Wrap(t, D); age < life; age += D)
                {
                    if (Flow(t - age - d0 / V) < 0.5f) continue;
                    void At(float a, out float x, out float y)
                    {
                        float ox, oy, ovx, ovy;
                        PxFireLib.Drift(d0, Cy(d0), V * vxK, vy0, a, 0f, 260f, 1.2f, 0.5f, out ox, out oy, out ovx, out ovy);
                        x = ox; y = oy;
                    }
                    for (int j = 4; j >= 1; j--)
                    {
                        float a = age - j * 0.035f;
                        if (a < 0f) continue;
                        At(a, out float x, out float y);
                        PxFireLib.FirePuff(p, x, y, 1f - Math.Min(0.99f, j * 0.18f + age / life * 0.4f), 1.8f - j * 0.25f, 0.3f, H, 0.06f);
                    }
                    At(age, out float dx, out float dy);
                    float k = 1f - age / life;
                    p.Px(dx, dy, k > 0.5f ? H[0] : H[2]);
                    p.Px(dx + 1f, dy, H[3]);
                    p.Glow(dx, dy, 6f, H[3], 0.45f * k);
                }
            }

            // 呛的那一下：喷嘴喷出火星和一口烟
            var coughRnd = new PxMath.Rng(unchecked((int)PxMath.Hash(S + 300, 12)));
            int spitN = (int)Math.Round(12f * D);
            for (int i = 0; i < spitN; i++)
            {
                float born = Cough + coughRnd.Range(0f, 0.08f), a0 = coughRnd.Range(-0.8f, 0.8f);
                float v = coughRnd.Range(120f, 240f), life = coughRnd.Range(0.2f, 0.45f);
                for (float age = PxMath.Wrap(t, D); age < life; age += D)
                {
                    if (Math.Abs(PxMath.Wrap(t - age, D) - born) > 0.06f) continue;
                    float x, y, vx, vy;
                    PxFireLib.Drift(4f, 0f, (float)Math.Cos(a0) * v, (float)Math.Sin(a0) * v, age, 0f, 300f, 2.5f, 2.5f,
                        out x, out y, out vx, out vy);
                    PxFireLib.Spark(p, x, y, vx, vy, 1f - age / life, sparks);
                }
            }
            var blobRnd = new PxMath.Rng(unchecked((int)PxMath.Hash(S + 350, 5)));
            int blobN = (int)Math.Round(5f * D);
            for (int i = 0; i < blobN; i++)
            {
                float born = Cough + blobRnd.Range(0.01f, 0.1f), v = blobRnd.Range(90f, 170f);
                float vy0 = blobRnd.Range(-30f, 10f), life = blobRnd.Range(0.25f, 0.4f), size = blobRnd.Range(1.6f, 2.6f);
                for (float age = PxMath.Wrap(t, D); age < life; age += D)
                {
                    if (Math.Abs(PxMath.Wrap(t - age, D) - born) > 0.05f) continue;
                    float x, y, vx, vy;
                    PxFireLib.Drift(4f, 0f, v, vy0, age, 0f, 200f, 2f, 1f, out x, out y, out vx, out vy);
                    PxFireLib.FirePuff(p, x, y, 1f - age / life, size, 0.2f, H, 0.1f, -0.86f, -0.5f);
                }
            }
            {
                float a = PxMath.Wrap(t, D) - Cough;
                if (a > 0f && a < 0.7f) PxFireLib.SmokePuff(p, 8f + a * 20f, -a * 18f, 1f - a / 0.7f, 3f, smoke, false, 0.8f);
            }

            // 光：引火、火流、烧着的末端
            p.Glow(2f, 0f, 34f * pk, glow, 0.8f * pk);
            p.Glow(2f, 0f, 9f, _pilot[2], 0.45f * pk);
            for (float d = 8f; d <= L; d += 8f) p.Glow(d, Cy(d), 12f + d * 0.16f, glow, 0.3f * Flow(t - d / V));
            p.Glow(L, Cy(L) - 10f, 52f, glow, 0.34f * Flow(t - L / V));
        }
    }
}
