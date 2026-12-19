using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 火种·Ember Seed（px-tech-huozhong）：Ranged·Projectile，火之引火·二阶。
    /// 动作母题：搓火压点抛投——WorldBox 单位双手在胸前搓动聚火（预备）→ 双手合拢下压把火压成一个白热小点
    /// → 发力甩臂前抛（2~3 帧大姿态变化，stretch，2 层错位残影）→ 火点沿短弧飞出落地，
    /// 落地白芯爆一下（冲击帧 + 震屏 + 贴地环扫）→ 落点腾起一簇矮火，塌成炭痕与余烬，收尾淡出。
    /// 现象保留：一点火种离手划一道短弧落地，落地处先亮一下，再腾起一小簇火；尾端冷却成烟丝。
    /// 176×88、原点 (24,72)、1.2s、30fps、贴地单发。
    /// </summary>
    public sealed class PxTechHuozhong : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-huozhong", "火种·Ember Seed", 176, 88, 24, 72, 1.2f, 30, "ground");

        private const float Launch = 0.10f;   // 掌心里压成一点
        private const float FlyEnd = 0.62f;   // 落地
        private const float FlashEnd = 0.78f; // 落地白芯与环扫
        private const float Gone = 1.20f;

        private const float X0 = 4f;
        private const float X1 = 126f;
        private const float PeakH = 34f;

        private struct Cinder
        {
            public float Lag;    // 落后头部的秒数（尾迹采样）
            public float Off;    // 横向偏移
            public float Size;
            public float Seed;
        }

        private struct Flame
        {
            public float X, W, Delay, H, Seed;
        }

        private readonly uint[] _hot;
        private readonly uint[] _spark;
        private readonly uint _soot, _char, _ember, _smoke;
        private readonly Cinder[] _tail;
        private readonly Flame[] _cluster;
        private readonly int _seed;
        private float _t;

        // WorldBox 单位骨架关键姿态：u, hx, hy, lean, aL1, aL2, aR1, aR2, lL1, lL2, lR1, lR2, scale
        private static readonly float[] PoseKeys =
        {
            0.000f, -2f, -13f,  6f, -35f, -70f, 35f,  70f, -16f,  8f, 16f,  -8f, 0.95f, // 双手搓火预备
            0.100f, -2f, -14f, 10f, -30f, -80f, 30f,  80f, -18f,  9f, 18f,  -9f, 0.90f, // 压成火点（squash）
            0.200f,  2f, -13f, 24f, -70f, -10f, 75f, -20f, -30f, 20f, 32f, -22f, 1.10f, // 甩臂前抛（stretch）
            0.350f,  6f, -14f, 18f, -55f,  -8f, 55f, -12f, -26f, 16f, 28f, -18f, 1.04f, // 随势前送
            0.600f,  4f, -15f,  4f, -35f, -12f, 35f,  12f, -16f,  9f, 16f,  -9f, 1.00f, // 回稳
            1.000f,  2f, -15f,  2f, -25f,  -8f, 25f,   8f, -14f,  8f, 14f,  -8f, 1.00f, // 垂臂淡出
        };

        private static readonly float[] HeatKeys =
        {
            0.000f, 0.20f, 0.100f, 0.50f, 0.200f, 0.90f, 0.350f, 0.70f,
            0.600f, 0.30f, 1.000f, 0.05f
        };

        private static readonly float[] AlphaKeys =
        {
            0.000f, 0.30f, 0.100f, 0.70f, 0.200f, 0.95f, 0.600f, 0.80f,
            0.900f, 0.35f, 1.000f, 0.00f
        };

        public PxTechHuozhong(uint[] palette = null, int seed = 7)
        {
            var pal = palette ?? new[]
            {
                PxColor.Hex("#FFFFFF"), PxColor.Hex("#FFE8C0"), PxColor.Hex("#FFB05A"),
                PxColor.Hex("#FF7A2A"), PxColor.Hex("#C83E12"), PxColor.Hex("#8F2B10"),
                PxColor.Hex("#3A1008")
            };
            _hot = PxColor.Fit(pal, 7);
            _spark = new[]
            {
                PxColor.Hex("#FFF3A6"), PxColor.Hex("#FFE26B"),
                PxColor.Hex("#FF8A2A"), PxColor.Hex("#F2561D")
            };
            _soot = PxColor.Hex("#3E2118");
            _char = PxColor.Hex("#1E0D06");
            _ember = PxColor.Hex("#B03A10");
            _smoke = PxColor.Hex("#6B5A50");
            _seed = seed * 17 + 3;

            var r = new PxMath.Rng(seed * 17 + 3);

            // 尾迹：头后面拖的一串烬屑，滞后越久越冷、越散
            _tail = new Cinder[9];
            for (int i = 0; i < _tail.Length; i++)
            {
                _tail[i] = new Cinder
                {
                    Lag = 0.018f + 0.014f * i + 0.006f * r.Next(),
                    Off = r.Range(-1.6f, 1.6f),
                    Size = 2.1f - 0.11f * i,
                    Seed = r.Int(0, 9000)
                };
            }

            // 落点火簇：五簇高低不齐，靠后的晚起、矮
            _cluster = new Flame[6];
            for (int i = 0; i < _cluster.Length; i++)
            {
                float u = (i + 0.5f) / _cluster.Length;
                _cluster[i] = new Flame
                {
                    X = X1 + (u - 0.5f) * 20f + r.Range(-1.6f, 1.6f),
                    W = 1.7f + 0.9f * r.Next(),
                    Delay = 0.02f + 0.10f * Math.Abs(u - 0.5f) * 2f,
                    H = 7.5f + 4.5f * r.Next(),
                    Seed = r.Int(0, 9000)
                };
            }
        }

        /// <summary>飞行段的头位置：短弧抛体，出手快、落点前略慢。</summary>
        private static void HeadAt(float t, out float x, out float y)
        {
            if (t <= Launch) { x = X0; y = -4f; return; }
            float u = PxMath.Clamp((t - Launch) / (FlyEnd - Launch));
            float e = PxMath.OutQuad(u) * 0.55f + u * 0.45f;
            x = X0 + (X1 - X0) * e;
            y = -4f - 4f * PeakH * (e - e * e);
        }

        public void Update(float dt) { _t += dt; }

        private static uint HeatColor(uint[] hot, float heat)
        {
            if (heat < 0.30f) return PxColor.Mix(hot[6], hot[5], heat / 0.30f);
            if (heat < 0.60f) return PxColor.Mix(hot[5], hot[4], (heat - 0.30f) / 0.30f);
            if (heat < 0.86f) return PxColor.Mix(hot[4], hot[2], (heat - 0.60f) / 0.26f);
            return PxColor.Mix(hot[2], hot[0], (heat - 0.86f) / 0.14f);
        }

        /// <summary>背层：落点炭痕（落地后才出现）与飞行影子。</summary>
        public void DrawBack(PxPainter p)
        {
            // 飞行段：地面上跟着头走的一小片暗影，读成"有东西在空中过去"
            if (_t > Launch && _t < FlyEnd)
            {
                float x, y;
                HeadAt(_t, out x, out y);
                float k = PxMath.Clamp(1f - (-y) / (PeakH + 6f));
                p.Ellipse(x, 1f, 4.5f, 1.5f, _soot, 0.35f * k);
            }

            // 落地后：炭痕从中心往外铺，热从中心退
            if (_t > FlyEnd)
            {
                float age = _t - FlyEnd;
                float grow = PxMath.Clamp(age / 0.30f);
                float rx = 6f + 9f * PxMath.OutQuad(grow);
                float ry = 2.2f + 1.6f * grow;
                float heat = PxMath.Clamp(1f - age / 0.55f);
                PxCharBrush.Patch(p, X1, 0.5f, rx, ry, 913, _soot, _char, _ember, heat);
                if (age < 0.42f)
                {
                    float k = PxMath.Clamp(1f - age / 0.42f);
                    PxCharBrush.Cracks(p, X1, 0.5f, rx * 0.7f, ry, 77, _ember, 4, k * 0.85f);
                }
            }
        }

        /// <summary>前层：骨架残影、压核、飞行头与尾迹、落地白芯与环扫、落点火簇、余烬。</summary>
        public void Draw(PxPainter p)
        {
            float t = _t, u = t / Meta.Duration;
            float x, y;
            HeadAt(t, out x, out y);

            float heat = PxStick.Key(u, PxStick.Ease.InOut, HeatKeys);
            float alpha = PxStick.Key(u, PxStick.Ease.InOut, AlphaKeys);
            PxStick.Shake(t, FlyEnd, 0.22f, 2.0f, _seed + 21, out float shx, out float shy);

            // 发力段姿态残影（smear）：甩臂前后 2 个错位骨架淡影
            float sm = PxMath.Seg(u, 0.105f, 0.150f) * (1f - PxMath.Seg(u, 0.260f, 0.360f));
            if (sm > 0.01f)
                PxStick.Smear(p, u, 0.070f, 2, 0.52f, uu => DrawFigureLayer(p, uu, 0.9f * sm, heat * 0.85f + 0.12f, shx, shy));

            // 主体骨架
            if (alpha > 0.01f) DrawFigureLayer(p, u, alpha, heat, shx, shy);

            // —— 起手：掌心的火被压成一点，外圈收进来 ——
            if (t <= Launch + 0.04f)
            {
                float uu = PxMath.Clamp(t / Launch);
                float rad = 6.5f - 4.8f * PxMath.InQuad(uu);
                float k = 0.35f + 0.65f * uu;
                p.Glow(X0, y, rad * 2.1f, _hot[3], 0.34f * k);
                p.Circle(X0, y, rad, _hot[4], 0.55f * k);
                p.Dot(X0, y, _hot[0], 0.9f * k);
                // 被压出来的两点火星
                p.Px(X0 - rad - 1.2f, y - 1.5f, _hot[2]);
                p.Px(X0 + rad + 1.0f, y + 0.5f, _hot[3]);
            }

            // —— 主体：短弧上的白热点 + 沿路细热丝 + 冷却尾迹 ——
            if (t > Launch && t < FlyEnd)
            {
                float uu = PxMath.Clamp((t - Launch) / (FlyEnd - Launch));
                float k = 1f - 0.15f * uu;

                // 细热丝：连到 0.05s 前的位置，读成"划过去的一道线"
                float px, py, hx, hy;
                HeadAt(t - 0.05f, out px, out py);
                HeadAt(t, out hx, out hy);
                p.Line(px, py, hx, hy, _hot[2], 0.55f * k);
                p.Line(px + (hx - px) * 0.5f, py + (hy - py) * 0.5f, hx, hy, _hot[1], 0.75f * k);

                // 尾迹烬屑：越落后越暗、越往下沉
                for (int i = 0; i < _tail.Length; i++)
                {
                    float tt = t - _tail[i].Lag;
                    if (tt <= Launch) continue;
                    float tx, ty;
                    HeadAt(tt, out tx, out ty);
                    float life = 1f - (float)i / _tail.Length * 0.85f;
                    float sy = ty + _tail[i].Off - 0.6f * i;
                    PxEmberBrush.Ember(p, tx + _tail[i].Off * 0.5f, sy, life * k, _tail[i].Size, _spark, 0f);
                }

                // 尾端冒的一丝薄烟（暖灰，不许发青）
                if (t > FlyEnd - 0.16f)
                {
                    float st = (t - (FlyEnd - 0.16f)) / 0.16f;
                    float sx = x - 16f - 8f * st, sy = y + 5f - 5f * st;
                    p.Dot(sx, sy, _smoke, 0.30f * st);
                    p.Dot(sx - 2f, sy - 1.5f, _smoke, 0.18f * st);
                }

                // 头部：白核心 + 暖光
                p.Glow(x, y, 5.5f, _hot[2], 0.42f * k);
                p.Dot(x, y, _hot[0], 0.97f);
                p.Dot(x + 0.8f, y + 0.6f, _hot[1], 0.75f * k);
            }

            // —— 命中：落地白芯爆一下，一圈环扫贴地推开，火星沿地皮散 ——
            if (t >= FlyEnd - 0.02f && t < FlashEnd + 0.06f)
            {
                float age = t - FlyEnd;
                float k = PxMath.Clamp(1f - age / 0.16f);

                p.Glow(X1, 0.5f, 4f + 12f * PxMath.OutQuad(PxMath.Clamp(age / 0.10f)), _hot[1], 0.55f * k);
                p.Dot(X1, 0.5f, _hot[0], k);
                p.Dot(X1 - 1f, 1.5f, _hot[0], 0.7f * k);

                float rr = 3f + 15f * PxMath.OutQuad(PxMath.Clamp(age / 0.18f));
                p.Ellipse(X1, 0.5f, rr, rr * 0.34f, _hot[2], 0.55f * k);
                p.Ellipse(X1, 0.5f, rr * 0.62f, rr * 0.21f, _hot[4], 0.30f * k);

                for (int i = 0; i < 7; i++)
                {
                    float a = (i / 7f) * PxMath.TAU + 0.4f;
                    float sp = 26f + 12f * PxMath.Rand(31, i, 5);
                    float vx = (float)Math.Cos(a) * sp;
                    float vy = (float)Math.Sin(a) * sp * 0.45f;
                    float lx, ly;
                    PxEmberBrush.Fly(X1, 0.5f, vx, vy, Math.Max(0f, age - 0.02f), 0f, 18f, out lx, out ly);
                    PxEmberBrush.Spark(p, lx, ly, vx, vy, k, _spark);
                }
            }

            // 落地冲击定格帧（白闪锯齿 + 放射）
            PxStick.Impact(p, X1, -6f + shy, t, FlyEnd, 22f, 0.62f,
                PxColor.White, _hot[2], _hot[1], _seed + 31, 8, 0.20f);

            // —— 余韵：落点腾起一簇矮火，随后塌成炭痕，余烬往上飘 ——
            if (t > FlyEnd + 0.02f)
            {
                float age = t - FlyEnd;
                for (int i = 0; i < _cluster.Length; i++)
                {
                    Flame f = _cluster[i];
                    float a = age - f.Delay;
                    if (a < 0f) continue;
                    // 起：0.10s 内顶起来；落：0.75s 之后开始塌
                    float rise = PxMath.Clamp(a / 0.10f);
                    float fall = PxMath.Clamp(1f - (a - 0.30f) / 0.42f);
                    float h = f.H * rise * fall;
                    if (h < 1.5f) continue;
                    PxFlameBrush.Tongue(p, f.X, 0.5f, h, f.W, 0f, (int)f.Seed, t, _hot, 1f);
                }

                // 火头的火星：先往上窜，再被自身余温托着散
                if (age < 0.62f)
                {
                    for (int i = 0; i < 5; i++)
                    {
                        float b0 = 0.04f + 0.10f * i;
                        float a2 = age - b0;
                        if (a2 < 0f) continue;
                        float lx, ly;
                        float vx = PxMath.Rand(101, i, 3) * 16f - 8f;
                        float vy = -30f - 12f * PxMath.Rand(101, i, 7);
                        PxEmberBrush.Fly(X1 + (i - 2) * 3.4f, -3f, vx, vy, a2, 4f, 12f, out lx, out ly);
                        PxEmberBrush.Ember(p, lx, ly, PxMath.Clamp(1f - a2 / 0.5f), 1.2f, _spark, 2f);
                    }
                }

                // 收尾：整簇塌净，只剩贴地的暗红余温
                if (age > 0.46f)
                {
                    float k = PxMath.Clamp(1f - (age - 0.46f) / 0.24f);
                    p.Dot(X1 - 3f, 0.5f, _ember, 0.55f * k);
                    p.Dot(X1 + 4f, 0.5f, _hot[5], 0.45f * k);
                }
            }
        }

        /// <summary>画一层骨架（heat 定色：灰 → 暗红 → 橙 → 白热）。</summary>
        private void DrawFigureLayer(PxPainter p, float uu, float alpha, float h, float shx, float shy)
        {
            PxStick.Figure pose = PxStick.SamplePose(uu, PoseKeys);
            pose.Hx += shx;
            pose.Hy += shy;
            uint body = HeatColor(_hot, h);
            uint core = h > 0.45f ? (h > 0.82f ? _hot[0] : _hot[1]) : 0u;
            PxStick.DrawFigure(p, pose, body, core, alpha, 2);
            if (h > 0.50f)
                p.Glow(pose.Hx, pose.Hy - 6f * pose.Scale, 12f * pose.Scale, _hot[2], 0.20f * alpha);
        }
    }
}
