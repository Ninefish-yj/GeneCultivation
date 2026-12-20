using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 播火·Seed the Flames（px-tech-bohuo）：三连抛撒火星特效。
    /// 母题：一阵接一阵把火星扇形撒出 → 三团火种各走短弧抛物线落地，落地白芯爆一下（扁环 + 小冲击帧 + 震屏）
    /// → 落点 0.4s 内自己长成一小片 3–4 条火舌的 patch，火头高低不齐 → 末段各 patch 塌成余烬，收尾淡出。
    /// 现象保留：多点多次投播、落地后有可见的"长起来"过程，不是末端一簇固定不动。
    /// 单位本身姿态由 ActorPosture 姿态控制器驱动，本特效只画掌心火团、扇形火星、飞行火团尾迹、落地爆簇、生长火片、火床炭斑等纯特效形状。
    /// 188×92、原点 (20,74)、1.8s、30fps、贴地单发。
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
        private readonly int _seed;
        private float _t;


        // 体温（0 灰 → 1 白热）：蓄势渐热 → 三甩逐次冲高 → 冷却回灰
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
            _seed = seed * 17 + 11;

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
            x = c.X * u;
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

        /// <summary>前层：抛撒扇火、飞行火团与尾迹、落地爆簇、生长火片、收尾余烬。</summary>
        public void Draw(PxPainter p)
        {
            float t = _t;

            // 三甩各自的震屏（第三甩落地最重）
            PxStick.Shake(t, _casts[2].Land, 0.22f, 1.8f, _seed + 21, out float shx, out float shy);

            // 起手：掌心火团收拢（首帧即有可见亮核，不留空帧）
            if (t <= Gather + 0.05f)
            {
                float uu = PxMath.Clamp(t / Gather);
                float rad = 5.5f - 3.5f * PxMath.InQuad(uu);
                float k = 0.5f + 0.5f * uu;
                p.Glow(0f, -3f, rad * 2.0f, _hot[3], 0.36f * k);
                p.Circle(0f, -3f, rad, _hot[4], 0.5f * k);
                p.Dot(0f, -3f, _hot[0], 0.95f * k);
                p.Dot(-1.2f, -2.2f, _hot[1], 0.7f * k);
                p.Dot(1.2f, -3.6f, _hot[2], 0.6f * k);
            }

            // 三甩各自的扇状火星：出手瞬间从掌心朝右前方撒出一阵
            for (int i = 0; i < _casts.Length; i++)
            {
                Cast c = _casts[i];
                PxStick.Sparks(p, 2f, -6f, t, c.Throw, 0.42f, i == 2 ? 12 : 8,
                    -0.55f, 0.25f, 34f, 92f, 150f, _seed + 41 + i, _spark, 1f, 1.3f, -1f);
            }

            foreach (var c in _casts)
            {
                // —— 飞行段：火团 + 尾迹拖线 ——
                float fAge = t - c.Throw;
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
                float age = t - c.Land;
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
                        float hh = hs[i] * local * fall;
                        if (hh < 1.6f) continue;
                        float lean = (i - 2f) * 0.10f;
                        PxFlameBrush.Tongue(p, c.X + off[i], c.Y, hh, 1.9f, lean,
                            c.Seed + i * 13, t, _hot, i == 1 ? 1f : 0.6f);
                    }
                    if (age > 0.85f && age < 1.50f)
                        p.Dot(c.X, c.Y, _emberCol, 0.5f * fall);
                }
            }

            // 第三甩落地冲击定格（白闪锯齿 + 放射）
            PxStick.Impact(p, _casts[2].X, -8f + shy, t, _casts[2].Land, 19f, 0.66f,
                PxColor.White, _hot[2], _hot[1], _seed + 31, 8, 0.20f);

        }
    }
}
