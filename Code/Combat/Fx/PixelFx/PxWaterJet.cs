using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 水柱（上游 water/water-jet.js 的移植）：受压水流向右喷出，玻璃质感细杆上有流丝奔行，
    /// 中段变糙、远端断成碎块，甩出水珠与雾团。188×80、原点 (14,32)、时长 1s 循环。
    /// 纯特效版本：无角色锚定层。柱体（白芯分层、边缘变暗、沿长受光）改编自 Sprite Fusion 开源能量束
    /// （MIT，© 2026 Hugo Duprez）。移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxWaterJet : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta("water-jet", "水柱",
            188, 80, 14, 32, 1f, 30, "dark");

        private const float G = 520f, SPEED = 260f, L = 118f;

        private readonly uint[] _c;
        private readonly int _seed;
        private float _t;

        public PxWaterJet() : this(null, 118, 3) { }

        public PxWaterJet(uint[] palette, float length, int seed)
        {
            _c = PxColor.Fit(palette ?? PxWaterLib.WaterRamp(), 8);
            _seed = seed;
        }

        private static float Drop(float x, float L) => (x / L) * (x / L) * 9f;
        private static float Thick(float x, float L) => 2.6f + 5.4f * (float)Math.Pow(x / L, 1.1f);

        public void Update(float dt) { _t += dt; }

        public void DrawBack(PxPainter p) { }

        public void Draw(PxPainter p)
        {
            float ph = _t / Meta.Duration, T = ph * (float)Math.PI * 2f; int S = _seed;

            for (int X = 0; X <= (int)L + 3; X++)
            {
                float x = X + 0.5f, u = x / L;
                if (u > 1f) break;
                float yc = Drop(x, L), rough = PxMath.Smooth(0.25f, 1f, u);
                float sd = ((((x - ph * SPEED * 2f) % 130f) + 130f) % 130f) - 65f;
                float w0 = Thick(x, L) + (float)Math.Exp(-(sd * sd) / 90f) * 1.4f * (1f - u * 0.5f);
                float up = w0 + PxScifiLib.TileNoise(x * 0.18f - ph * 30f, 9f, 30, 0, S + 1) * 2.2f * rough;
                float dn = w0 + PxScifiLib.TileNoise(x * 0.18f - ph * 30f, 3f, 30, 0, S + 1) * 2.2f * rough;
                for (int Y = (int)Math.Floor(yc - up); Y <= (int)Math.Ceiling(yc + dn); Y++)
                {
                    float y = Y + 0.5f, q = (y - yc) / Math.Max(0.8f, y < yc ? up : dn), aq = Math.Abs(q);
                    if (aq > 1f) continue;
                    if (u > 0.55f && PxScifiLib.TileNoise(x * 0.12f - ph * 25f, (y - yc) * 0.25f, 25, 0, S + 2)
                        < -0.9f + 1.6f * PxMath.Smooth(0.55f, 1f, u)) continue;
                    float streak = PxScifiLib.TileNoise(x * 0.06f - ph * 40f, (float)Math.Floor(y - yc + 20f) * 1.7f, 40, 0, S);
                    int lvl = aq < 0.2f ? 0 : aq < 0.48f ? 1 : aq < 0.78f ? 2 : 3;
                    if (streak > 0.35f) lvl = Math.Max(0, lvl - 1);
                    if (q > 0.4f) lvl = Math.Min(3, lvl + 1);
                    uint[] ramp = { PxColor.White, _c[6], _c[5], _c[4] };
                    p.Px(X, Y, ramp[lvl]);
                    if (lvl == 0) p.Light(x, y, _c[5], 0.12f);
                }
            }

            float fl = 0.85f + 0.15f * (float)Math.Sin(T * 6f);
            p.Circle(0, 0, 4.4f * fl, _c[5]);
            p.Circle(0, 0, 3.4f * fl, _c[6]);
            p.Circle(0, 0, 2.2f * fl, PxColor.White);
            for (float a = 0f; a < (float)Math.PI * 2f; a += 0.35f)
                p.Dot((float)Math.Cos(a + T * 2f) * 5.2f * fl, (float)Math.Sin(a + T * 2f) * 5.2f * fl, _c[5], 0.6f);
            p.Glow(0, 0, 24f, _c[5], 0.6f * fl);
            p.Glow(0, 0, 8f, PxColor.White, 0.4f * fl);

            for (int k = 0; k < 6; k++)
            {
                float x = L * 0.82f + ((k * 13f + ph * SPEED) % 78f);
                float y = Drop(Math.Min(x, L), L) + (x > L ? (float)Math.Pow((x - L) / 60f, 2f) * 10f : 0f)
                    + (float)Math.Sin(k * 2.1f) * 1.5f;
                if (x < L + 34f)
                    PxWaterLib.Bead(p, x, y, SPEED, 40f, k % 3 == 0 ? 3 : 2, _c);
            }

            PxScifiLib.Cycle(_t, Meta.Duration, 70, S + 3, g => g.Range(0.2f, 0.42f), (age, life, r, i) =>
            {
                float f = (float)Math.Sqrt(r.Next());
                float x0 = L * (0.3f + 0.7f * f), y0 = Drop(x0, L) + r.Range(-1f, 1f) * Thick(x0, L);
                float vx = r.Range(150f, 270f) * (0.55f + 0.45f * f);
                float vy = r.Range(-1f, 1f) * 110f * f + r.Range(-10f, 20f);
                float x = x0 + vx * age, y = y0 + vy * age + 0.5f * G * age * age, k = age / life;
                if (x > L + 50f || y > 40f || y < -28f || (k > 0.75f && r.Next() < (k - 0.75f) * 4f)) return;
                if (r.Next() < 0.45f) p.Px(x, y, k < 0.5f ? PxColor.White : _c[6]);
                else PxWaterLib.Bead(p, x, y, vx, vy + G * age, r.Next() < 0.2f ? 2 : 1, _c);
            });

            PxScifiLib.Cycle(_t, Meta.Duration, 12, S + 4, g => g.Range(0.7f, 1f), (age, life, r, i) =>
            {
                float k = age / life;
                float x = L * r.Range(0.7f, 1f) + age * r.Range(20f, 45f);
                float y = Drop(Math.Min(x, L), L) + r.Range(-5f, 5f) + age * r.Range(4f, 14f);
                float rad = r.Range(3f, 5f) + k * r.Range(5f, 9f);
                float a = r.Range(0.1f, 0.18f) * Math.Min(1f, k / 0.15f) * (float)Math.Pow(1f - k, 1.5f);
                p.Disc(x, y, rad, _c[6], d => a * (1f - d * d));
            });

            for (float x = 0f; x < L; x += 10f)
                p.Glow(x, Drop(x, L), 14f + x * 0.1f, _c[4], 0.26f * (1f - (x / L) * 0.5f));
            p.Glow(L * 0.9f, Drop(L * 0.9f, L), 26f, _c[5], 0.22f);
        }
    }
}
