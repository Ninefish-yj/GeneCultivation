using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 烧荒·Burn the Field（px-tech-shaohuang）：WorldBox 单位逐帧动作重做。
    /// 动作母题：镰刀式烧荒锋横扫——WorldBox 单位压低收弓、把长镰举过左后上方蓄势，随即拧腰前探，
    /// 大弧线一记镰刀式横扫整片地面，锋头扫出一道长长的烧荒锋线；弧上崩出棱角碎块与火星，
    /// 落端白闪冲击定格，锋后留下斑驳焦带与复燃余温，碎块甩落滚停，焦带渐冷成余烬细烟。
    /// 关键姿态链：中立立身 → 压低收弓后倾 → 拉满蓄势（squash）→ 拧腰甩镰横扫（stretch + 错位残影 +
    /// 大月牙弧刃 + 横向速度线）→ 随势定格（冲击帧 hold）→ 收镰回弹 → 贴地焦带余温淡出。
    /// 220×110、原点 (110,86)、3.0s、30fps、贴地铺场。
    /// </summary>
    public sealed class PxTechShaohuang : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-shaohuang", "烧荒·Burn the Field", 220, 110, 110, 86, 3.0f, 30, "ground");

        private const float Dur = 3.00f;
        private const float WindupEnd = 0.34f;  // 收弓蓄势结束
        private const float HitAt = 0.62f;      // 镰锋扫到落端 / 冲击定格
        private const float HoldEnd = 1.10f;    // 随势定格结束
        private const float RecoverEnd = 1.85f; // 收镰回弹结束
        private const float Gone = 3.00f;

        private const float SweepStart = 0.30f; // 地面火锋起扫
        private const float SweepEnd = 1.20f;   // 火锋扫到右端
        private const float Rx = 88f;
        private const float HB = 8f; // 烧过带半高（整带宽 16px 内，落在 8–14px 可见区间）

        // 镰刀弧心 / 半径 / 压扁 / 起止角（220° 左后上方 → 17° 右前下方）
        private const float CX = 0f, CY = -13f, R = 45f, SY = 0.55f;
        private const float A0 = 3.85f, A1 = 0.30f;
        private const float Ix = 43f, Iy = -6f; // 落端冲击点

        private struct ReSpark
        {
            public float X, B0;
            public int Seed;
        }

        private struct SmokeSpot
        {
            public float X, B0;
            public int Seed;
        }

        private readonly uint[] _hot;
        private readonly uint[] _spark;
        private readonly uint _soot, _charCol, _emberCol, _bed, _smoke;
        private readonly ReSpark[] _resparks;
        private readonly SmokeSpot[] _smokes;
        private readonly int _seed;
        private float _t;

        // WorldBox 单位骨架关键姿态：u, hx, hy, lean, aL1, aL2, aR1, aR2, lL1, lL2, lR1, lR2, scale
        private static readonly float[] PoseKeys =
        {
            0.000f,  0f, -16f,  0f, -20f,  0f,  20f,  0f, -14f,  4f, 14f, -4f, 1.00f, // 中立立身
            0.130f, -5f, -12f,-14f, -55f,-18f, -30f,-55f, -22f, 10f, 22f,-10f, 0.92f, // 压低收弓后倾
            0.300f, -8f, -11f,-20f,-140f,-30f,-110f,-25f, -26f, 12f, 26f,-12f, 0.88f, // 拉满蓄势（双臂举左后上）
            0.430f,  6f, -14f, 20f, -70f,-10f,  72f,-12f, -26f, 10f, 26f,-10f, 1.12f, // 拧腰甩镰横扫
            0.560f,  8f, -15f, 14f, -50f, -8f,  58f, -8f, -24f,  9f, 24f, -9f, 1.06f, // 随势定格
            0.800f,  2f, -16f,  4f, -30f, -4f,  30f, 10f, -16f,  6f, 16f, -6f, 0.98f, // 收镰回弹
            1.000f,  0f, -16f,  0f, -20f,  0f,  20f,  0f, -14f,  4f, 14f, -4f, 1.00f,
        };

        // 体温（0 灰 → 1 白热）：蓄势渐热 → 横扫到顶 → 冷却回灰
        private static readonly float[] HeatKeys =
        {
            0.000f, 0.10f, 0.130f, 0.25f, 0.300f, 0.55f, 0.430f, 1.00f,
            0.560f, 0.88f, 0.800f, 0.35f, 1.000f, 0.10f
        };

        private static readonly float[] AlphaKeys =
        {
            0.000f, 0.45f, 0.130f, 0.75f, 0.430f, 1.00f, 0.800f, 0.85f,
            0.920f, 0.40f, 1.000f, 0.10f
        };

        public PxTechShaohuang(uint[] palette = null, int seed = 7)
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
            _smoke = PxColor.Hex("#6B5A50");

            var r = new PxMath.Rng(seed * 29 + 9);

            // 复燃亮点：宽带烧过之后，零星地点一下又灭掉
            _resparks = new ReSpark[6];
            for (int i = 0; i < _resparks.Length; i++)
            {
                _resparks[i] = new ReSpark
                {
                    X = -Rx * 0.8f + 1.6f * Rx * (i / 5f) + r.Range(-4f, 4f),
                    B0 = 0.5f + 1.5f * (i / 5f),
                    Seed = r.Int(0, 9000)
                };
            }

            _smokes = new SmokeSpot[10];
            for (int i = 0; i < _smokes.Length; i++)
            {
                _smokes[i] = new SmokeSpot
                {
                    X = -Rx * 0.85f + 1.7f * Rx * (i / 9f) + r.Range(-3f, 3f),
                    B0 = 0.4f + 1.6f * (i / 9f),
                    Seed = r.Int(0, 9000)
                };
            }

            _seed = seed * 13 + 7;
        }

        public void Update(float dt) { _t += dt; }

        private static uint HeatColor(uint[] hot, float heat)
        {
            if (heat < 0.30f) return PxColor.Mix(hot[6], hot[5], heat / 0.30f);
            if (heat < 0.60f) return PxColor.Mix(hot[5], hot[4], (heat - 0.30f) / 0.30f);
            if (heat < 0.86f) return PxColor.Mix(hot[4], hot[2], (heat - 0.60f) / 0.26f);
            return PxColor.Mix(hot[2], hot[0], (heat - 0.86f) / 0.14f);
        }

        /// <summary>火锋当前横座标（从左扫到右）。</summary>
        private float FrontX()
        {
            if (_t <= SweepStart) return -Rx - 4f;
            float u = PxMath.Clamp((_t - SweepStart) / (SweepEnd - SweepStart));
            return -Rx + 8f + (2f * Rx - 16f) * PxMath.OutQuad(u);
        }

        // ======================= 背层：锋后斑驳焦带 =======================

        public void DrawBack(PxPainter p)
        {
            float front = FrontX();
            if (front < -Rx) return;
            float bandK = 1f - PxMath.Smooth(Gone - 0.35f, Gone, _t);
            if (bandK <= 0.01f) return;
            float coolK = 1f - PxMath.Smooth(1.85f, 2.90f, _t); // 尾段床面渐冷压暗
            float settle = 1f - PxMath.Smooth(SweepEnd, Gone, _t) * 0.4f;

            for (float x = -Rx; x <= front; x += 1.5f)
            {
                float near = PxMath.Clamp((front - x) / 10f); // 靠近锋面还热
                float heat = near * settle;
                for (float y = -HB; y <= 1f; y += 1.2f)
                {
                    float h = PxMath.Noise(x * 0.27f + y * 1.3f, 13);
                    // 贴地两排偏暗床色撑起带高，上排斑驳炭/余烬
                    uint c = y > -2.5f ? _bed : h < 0.45f ? _bed : h < 0.78f ? _soot : _charCol;
                    p.Blend(x, y, c, 0.9f * bandK * (0.55f + 0.45f * coolK));
                    if (h > 0.84f) p.Dot(x, y, _emberCol, 0.55f * heat * bandK);
                    else if (y > -2f && heat > 0.5f) p.Dot(x, y, _bed, 0.4f * heat * bandK);
                }
            }

            // 复燃亮点：在已烧黑的带上零星点一下
            foreach (var rs in _resparks)
            {
                if (rs.X > front) continue;
                float age = _t - rs.B0;
                if (age < 0f || age > 0.34f) continue;
                float k = PxMath.Bump(age, 0f, 0.34f) * bandK;
                p.Dot(rs.X, -1f, _emberCol, 0.7f * k);
                p.Dot(rs.X + 1f, -1.5f, _hot[4], 0.45f * k);
            }

            // 烧过的宽带冒细烟
            foreach (var s in _smokes)
            {
                if (s.X > front) continue;
                float age = _t - s.B0;
                if (age < 0f) continue;
                float k = PxMath.Clamp(1f - age / 1.40f) * settle * bandK;
                PxBrushWildfire.SmokeWisp(p, s.X, -1f, PxMath.Clamp(age / 1.0f), k, s.Seed, _smoke);
            }
        }

        // ======================= 前层：镰刀横扫 =======================

        public void Draw(PxPainter p)
        {
            float t = _t, u = t / Dur;
            float heat = PxStick.Key(u, PxStick.Ease.InOut, HeatKeys);
            float alpha = PxStick.Key(u, PxStick.Ease.InOut, AlphaKeys);

            PxStick.Shake(t, HitAt, 0.28f, 2.6f, _seed + 21, out float shx, out float shy);

            // 1) 镰刀大弧刃：左后上方起手，扫过贴地弧面到右前下方，2 道拖影
            DrawCrescent(p, t, alpha);

            // 2) 横扫横向速度线：发力瞬间成束甩出
            float sl = PxMath.Seg(t, WindupEnd, HitAt) * (1f - PxMath.Seg(t, HitAt, HoldEnd + 0.08f));
            if (sl > 0.02f)
                PxStick.SpeedLines(p, 0f, -16f, 1f, 0f, 40f, 18f, 8, _seed + 11, _hot[3], 0.55f * sl * alpha);

            // 3) 旋身残影：发力前后 2~3 个错位淡骨架
            float sm = PxMath.Seg(u, 0.300f, 0.380f) * (1f - PxMath.Seg(u, 0.500f, 0.660f));
            if (sm > 0.01f)
                PxStick.Smear(p, u, 0.075f, 3, 0.50f, uu => DrawFigureLayer(p, uu, 0.9f * sm * alpha, heat * 0.85f + 0.12f, shx, shy));

            // 4) 主体骨架
            if (alpha > 0.01f) DrawFigureLayer(p, u, alpha, heat, shx, shy);

            // 5) 落端白闪冲击定格
            PxStick.Impact(p, Ix + shx, Iy + shy, t, HitAt, 19f, 0.92f, PxColor.White, _hot[2], _hot[1],
                _seed + 31, 10, 0.22f);

            // 6) 推进火锋：贴地亮边 + 朝扫向（右）倾的火舌
            DrawFrontFire(p, t);

            // 7) 弧上崩出的棱角碎块 + 火星
            PxStick.Shards(p, Ix, Iy, t - HitAt, 11, -0.20f, 2.50f, 42f, 115f, 340f, _seed + 51, 2.2f,
                _hot[4], _hot[6], 1f, 1f, -1f, 0.62f);
            PxStick.Sparks(p, FrontX() + shx, -3f + shy, t, SweepStart, 0.55f, 24, -0.30f, 1.20f, 55f, 190f, 300f,
                _seed + 41, _spark, 1f, 1.3f, -1f);

            // 8) 余韵：焦带旋升余烬
            DrawRisingEmbers(p, t);
        }

        private void DrawFigureLayer(PxPainter p, float u, float alpha, float heat, float shx, float shy)
        {
            PxStick.Figure pose = PxStick.SamplePose(u, PoseKeys);
            pose.Hx += shx;
            pose.Hy += shy;
            uint body = HeatColor(_hot, heat);
            uint core = heat > 0.45f ? (heat > 0.82f ? _hot[0] : _hot[1]) : 0u;
            PxStick.DrawFigure(p, pose, body, core, alpha, 2);
            if (heat > 0.50f)
                p.Glow(pose.Hx, pose.Hy - 6f * pose.Scale, 13f * pose.Scale, _hot[2], 0.20f * alpha);
        }

        /// <summary>镰刀弧刃：弧锋推进，前缘白热芯、后缘橙红衬边；拖 2 道滞后重影。</summary>
        private void DrawCrescent(PxPainter p, float t, float alpha)
        {
            if (t < WindupEnd - 0.04f || t > RecoverEnd + 0.05f) return;
            float head;
            if (t <= HitAt)
            {
                head = PxStick.EaseT(PxStick.Ease.Out, PxMath.Seg(t, WindupEnd, HitAt));
            }
            else
            {
                head = 1f;
            }
            float fade = 1f - PxMath.Seg(t, HoldEnd, RecoverEnd + 0.05f);
            if (fade <= 0.01f) return;

            float a1 = A0 - (A0 - A1) * head;
            float w = 11f * (0.30f + 0.70f * head);
            PxStick.Crescent(p, CX, CY, R, A0, a1, w, SY, _hot[0], _hot[2], _hot[4],
                alpha * fade, 2, 0.12f, 0.52f);

            // 弧锋落端亮核
            p.Glow(Ix, Iy, 7f, _hot[2], 0.22f * alpha * fade);
        }

        /// <summary>起手左端点燃 + 推进亮锋与前倾火舌；收尾焦带散见暗红余烬。</summary>
        private void DrawFrontFire(PxPainter p, float t)
        {
            float front = FrontX();

            // 起手：左端一点亮边
            if (t < SweepStart + 0.18f)
            {
                float k = PxMath.Clamp(1f - t / (SweepStart + 0.18f));
                p.Glow(-Rx + 8f, -2f, 8f, _hot[3], 0.5f * k);
                p.Dot(-Rx + 8f, -1f, _hot[0], 0.9f * k);
            }

            // 推进亮锋：贴地竖亮边 + 3~4 株朝前（右）倾的火舌
            if (t < SweepEnd + 0.30f && front > -Rx)
            {
                float fire = PxMath.Clamp(1f - PxMath.Smooth(SweepEnd, SweepEnd + 0.30f, t));
                for (float y = -HB; y <= 0f; y += 1.5f)
                    p.Dot(front, y, _hot[2], 0.55f * fire);
                p.Dot(front, -1f, _hot[0], 0.95f * fire);
                p.Glow(front, -3f, 12f, _hot[3], 0.26f * fire);

                const int Tongues = 4;
                for (int i = 0; i < Tongues; i++)
                {
                    float off = (i - (Tongues - 1) * 0.5f) * 2.6f;
                    float h = (5.5f + 5f * PxMath.Rand(31, i, 3))
                        * (0.75f + 0.25f * PxMath.Noise(t * 6.1f + i * 2.1f, 51 + i)) * fire;
                    if (h < 1.8f) continue;
                    PxFlameBrush.Tongue(p, front + off * 0.4f, -0.5f, h, 2.1f, 1.0f,
                        211 + i * 13, t, _hot, 0.8f);
                }
            }

            // 收尾：焦带上散见暗红余烬点
            if (t > SweepEnd)
            {
                float k = PxMath.Clamp(1f - (t - SweepEnd) / 0.60f);
                for (float x = -Rx; x <= Rx; x += 5f)
                {
                    if (PxMath.Rand((int)x, 9, 3) > 0.76f)
                        p.Dot(x, -1f - 2f * PxMath.Rand((int)x, 2, 5), _emberCol, 0.5f * k);
                }
            }
        }

        /// <summary>余韵：从焦带面旋升的余烬，收尾淡出。</summary>
        private void DrawRisingEmbers(PxPainter p, float t)
        {
            if (t < HitAt) return;
            float fadeEnd = 1f - PxMath.Smooth(Gone - 0.25f, Gone, t);
            if (fadeEnd <= 0.01f) return;
            const int N = 28;
            for (int i = 0; i < N; i++)
            {
                float life = 0.85f + 0.75f * PxStick.H(_seed, i, 21);
                float delay = 0.92f * PxStick.H(_seed, i, 22);
                float a = t - HitAt - delay;
                if (a <= 0f) continue;
                float cyc = (a % life) / life;
                float k = (1f - cyc) * fadeEnd;
                if (k <= 0.03f) continue;
                float x = -Rx * 0.85f + 1.7f * Rx * PxStick.H(_seed, i, 23) + 5f * (float)Math.Sin(cyc * 7f + i);
                float y = -10f - Math.Min(54f, (18f + 38f * PxStick.H(_seed, i, 25)) * cyc);
                PxEmberBrush.Ember(p, x, y, k, 1.0f + 0.6f * PxStick.H(_seed, i, 26), _spark, 0.5f);
            }
        }
    }
}
