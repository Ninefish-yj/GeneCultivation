using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 播火·Seed the Flames（px-tech-bohuo）：Ranged·Damage/Projectile，燎原律·三阶。
    /// 现象：一把火星撒出去，落地处四面同时冒火，火头各不一样高。
    /// 三段因果（三次投播，落点错开）：抛出（火团带尾迹划弧）→ 落地（爆一小簇 + 扁环）
    ///      → 生长（0.4s 内那一小簇自己长成一小片 3–4 条火舌的火 patch），火头高低不齐；
    ///      末段各 patch 塌成余烬。
    /// 与火种区分：多点多次投播、落地后有可见的"长起来"过程，不是末端一簇固定不动。
    /// 造型全自绘：PxEmberBrush / PxFlameBrush / PxCharBrush 与 PxPainter 通用手法；
    /// 不借任何上游特效几何与时序。188×92、原点 (20,74)、1.8s、30fps、贴地单发。
    /// </summary>
    public sealed class PxTechBohuo : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-bohuo", "播火·Seed the Flames", 188, 92, 20, 74, 1.8f, 30, "ground");

        private const float Gather = 0.10f;
        private const float Gone = 1.80f;

        private struct Cast
        {
            public float X, Y;       // 落点
            public float Throw, Land, Flight, Arch;
            public float H0, H1, H2, H3;
            public int Seed;
        }

        private readonly uint[] _hot;
        private readonly uint[] _spark;
        private readonly uint _soot, _charCol, _emberCol, _bed;
        private readonly Cast[] _casts;
        private float _t;

        public PxTechBohuo(uint[] palette = null, int seed = 7)
        {
            var pal = palette ?? new[]
            {
                PxColor.Hex("#FFF6D0"), PxColor.Hex("#FFDE96"), PxColor.Hex("#FFAE4E"),
                PxColor.Hex("#FF7A22"), PxColor.Hex("#C93C0C"), PxColor.Hex("#8A2808"),
                PxColor.Hex("#341007")
            };
            _hot = PxColor.Fit(pal, 7);
            _spark = new[]
            {
                PxColor.Hex("#FFF8C8"), PxColor.Hex("#FFDC7E"),
                PxColor.Hex("#FFA040"), PxColor.Hex("#E2560F")
            };
            _soot = PxColor.Hex("#3A2418");
            _charCol = PxColor.Hex("#170B06");
            _emberCol = PxColor.Hex("#B03A10");
            _bed = PxColor.Hex("#4A1809");

            var r = new PxMath.Rng(seed * 17 + 11);

            // 三次投播：抛出/落地时刻错开，落点横向错开，四株火舌预定高低
            _casts = new Cast[3];
            float[] landX = { 52f, 92f, 132f };
            float[] throwT = { 0.10f, 0.30f, 0.50f };
            for (int i = 0; i < _casts.Length; i++)
            {
                _casts[i] = new Cast
                {
                    X = landX[i] + r.Range(-3f, 3f),
                    Y = -r.Range(0f, 2f),
                    Throw = throwT[i],
                    Flight = r.Range(0.34f, 0.38f),
                    Arch = r.Range(9f, 14f),
                    H0 = 6f + 2.5f * r.Next(),
                    H1 = 9f + 4.5f * r.Next(),
                    H2 = 5.5f + 2.5f * r.Next(),
                    H3 = 8f + 4f * r.Next(),
                    Seed = r.Int(0, 90000)
                };
                _casts[i].Land = _casts[i].Throw + _casts[i].Flight;
            }
        }

        /// <summary>某次投播火团在飞行段的位置与速度（抛物线短弧）。</summary>
        private void BallAt(Cast c, float age, out float x, out float y, out float vx, out float vy)
        {
            float u = PxMath.Clamp(age / c.Flight);
            x = (c.X) * u;
            y = -3f + (c.Y + 3f) * u - c.Arch * (float)Math.Sin(PxMath.PI * u);
            vx = c.X / c.Flight;
            vy = (c.Y + 3f) / c.Flight - c.Arch * PxMath.PI * (float)Math.Cos(PxMath.PI * u) / c.Flight;
        }

        public void Update(float dt) { _t += dt; }

        /// <summary>背层：各落点长出来的小片火床（炭斑 + 暗红外皮）。</summary>
        public void DrawBack(PxPainter p)
        {
            foreach (var c in _casts)
            {
                float age = _t - c.Land;
                if (age < 0f) continue;
                float grow = PxMath.Clamp(age / 0.40f);
                float heat = PxMath.Clamp(1f - age / 1.10f);
                float rx = 6f + 6f * grow;
                PxCharBrush.Patch(p, c.X, c.Y, rx, 2.6f, c.Seed, _soot, _charCol, _emberCol, heat);
                // 火床暗红外皮：小片椭圆压实
                for (float dy = -3.2f; dy <= 0.5f; dy += 1.3f)
                {
                    for (float dx = -rx; dx <= rx; dx += 1.4f)
                    {
                        float d = (dx / rx) * (dx / rx) + (dy / 3.4f) * (dy / 3.4f);
                        if (d > 1f) continue;
                        p.Blend(c.X + dx, c.Y + dy, _bed, 0.7f * heat * (1f - 0.3f * d));
                    }
                }
            }
        }

        /// <summary>前层：收核、飞行火团与尾迹、落地爆簇、生长火片、收尾余烬。</summary>
        public void Draw(PxPainter p)
        {
            // 起手：掌心火团收拢（首帧即有可见亮核，不留空帧）
            if (_t <= Gather + 0.05f)
            {
                float u = PxMath.Clamp(_t / Gather);
                float rad = 5.5f - 3.5f * PxMath.InQuad(u);
                float k = 0.5f + 0.5f * u;
                p.Glow(0f, -3f, rad * 2.0f, _hot[3], 0.36f * k);
                p.Circle(0f, -3f, rad, _hot[4], 0.5f * k);
                p.Dot(0f, -3f, _hot[0], 0.95f * k);
                p.Dot(-1.2f, -2.2f, _hot[1], 0.7f * k);
                p.Dot(1.2f, -3.6f, _hot[2], 0.6f * k);
            }

            foreach (var c in _casts)
            {
                // —— 飞行段：火团 + 尾迹拖线 ——
                float fAge = _t - c.Throw;
                if (fAge >= 0f && fAge < c.Flight)
                {
                    float x, y, vx, vy;
                    BallAt(c, fAge, out x, out y, out vx, out vy);
                    float k = PxMath.Clamp(1f - fAge / c.Flight);
                    PxEmberBrush.Spark(p, x, y, vx, vy, k, _spark);
                    // 尾迹：0.06s 前的两个旧位置点
                    for (int s = 1; s <= 2; s++)
                    {
                        float pa = fAge - 0.03f * s;
                        if (pa < 0f) continue;
                        float px, py, pvx, pvy;
                        BallAt(c, pa, out px, out py, out pvx, out pvy);
                        p.Dot(px, py, _spark[2], 0.45f * k / s);
                    }
                }

                // —— 落地：一小簇爆亮 + 扁环 ——
                float age = _t - c.Land;
                if (age >= -0.02f && age < 0.18f)
                {
                    float k = PxMath.Clamp(1f - age / 0.16f);
                    p.Glow(c.X, c.Y, 5f + 6f * PxMath.OutQuad(PxMath.Clamp(age / 0.10f)), _hot[1], 0.5f * k);
                    p.Dot(c.X, c.Y, _hot[0], k);
                    p.Dot(c.X - 1f, c.Y, _hot[1], 0.7f * k);
                    float rr = 2.5f + 6f * PxMath.OutQuad(PxMath.Clamp(age / 0.16f));
                    p.Ellipse(c.X, c.Y, rr, rr * 0.32f, _hot[2], 0.45f * k);
                }

                // —— 生长：0.4s 内从小簇长成 3–4 条火舌的小片，高度错开 ——
                if (age >= 0f)
                {
                    float grow = PxMath.Clamp(age / 0.40f);
                    float fall = PxMath.Clamp(1f - (age - 0.85f) / 0.55f);
                    float[] hs = { c.H0, c.H1, c.H2, c.H3, c.H2 };
                    float[] off = { -3.6f, -1.2f, 0f, 1.2f, 3.6f };
                    for (int i = 0; i < 5; i++)
                    {
                        // 片内火舌依次顶起
                        float local = PxMath.Clamp((grow - i * 0.10f) / 0.30f);
                        float h = hs[i] * local * fall;
                        if (h < 1.6f) continue;
                        float lean = (i - 2f) * 0.10f;
                        PxFlameBrush.Tongue(p, c.X + off[i], c.Y, h, 1.9f, lean,
                            c.Seed + i * 13, _t, _hot, i == 1 ? 1f : 0.6f);
                    }
                    if (age > 0.85f && age < 1.50f)
                        p.Dot(c.X, c.Y, _emberCol, 0.5f * fall);
                }
            }
        }
    }
}
