using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 心焰·Heart Flame（px-tech-xinyan）：Melee·Damage 短促爆发·二阶 · WorldBox 单位逐帧动作重做。
    /// 动作母题：直拳白痕回卷——一拳直直打出，拳路留下一道白痕，末梢回卷。
    /// 关键姿态链：侧身收拳后坐（预备）→ 拧腰前探（预兆）→ 直拳猛打向右、右臂打满、身体前探
    /// （发力 2~3 帧到位，2~3 道错位残影）→ 拳点白闪定格 + 轻震屏 + 前方速度线/放射线
    /// → 痕迹末梢上勾回卷、拳收回弹（OutBack）→ 白痕冷却成暗红细痕、两粒烬屑飘散（余韵）。
    /// 0.9s 单发、30fps；152×80、原点在起手侧 (28,48)。
    /// </summary>
    public sealed class PxTechXinyan : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta("px-tech-xinyan", "心焰·Heart Flame",
            152, 80, 28, 48, 0.9f, 30, "ground");

        private const float Dur = 0.90f;
        private const float Dash = 0.08f;
        private const float StrikeEnd = 0.42f;
        private const float CurlEnd = 0.60f;
        private const float Gone = 0.90f;

        // 白痕起讫：拳位 A → 掠到 B
        private const float Ax = 0f, Ay = -16f;
        private const float Bx = 46f, By = -22f;
        private const float HitAt = 0.15f;

        private readonly uint[] _hot;
        private readonly uint[] _spark;
        private readonly int _seed;
        private float _t;

        // WorldBox 单位骨架关键姿态：u, hx, hy, lean, aL1, aL2, aR1, aR2, lL1, lL2, lR1, lR2, scale
        private static readonly float[] PoseKeys =
        {
            0.000f, 0f, -13f, -8f, -30f, -10f,  16f, -72f, -18f, 18f, 16f, -16f, 0.94f, // 收拳后坐
            0.055f, 0f, -13f,  8f, -40f, -10f,  34f, -28f, -12f, 10f, 14f, -12f, 1.02f, // 拧腰前探
            0.120f, 0f, -13f, 18f, -58f,  -8f,  86f,   2f, -24f, 26f, 20f, -22f, 1.10f, // 直拳打满
            0.220f, 0f, -13f, 16f, -54f,  -8f,  82f,   0f, -22f, 24f, 18f, -20f, 1.06f, // 定格
            0.340f, 0f, -13f,  6f, -34f, -10f,  40f, -52f, -16f, 16f, 14f, -14f, 0.98f, // 回卷收拳
            0.500f, 0f, -13f,  2f, -26f,  -8f,  26f, -18f, -12f, 12f, 12f, -12f, 1.00f, // 回弹略松
            0.660f, 0f, -13f,  3f, -22f,  -6f,  22f,   6f, -10f, 10f, 10f, -10f, 0.98f, // 余韵垂手
            1.000f, 0f, -13f,  3f, -22f,  -6f,  22f,   6f, -10f, 10f, 10f, -10f, 0.96f,
        };

        // 体温（0 灰 → 1 白热）
        private static readonly float[] HeatKeys =
        {
            0.000f, 0.15f, 0.055f, 0.55f, 0.120f, 1.00f, 0.220f, 0.85f,
            0.340f, 0.45f, 0.500f, 0.25f, 0.660f, 0.10f, 1.000f, 0.02f
        };

        private static readonly float[] AlphaKeys =
        {
            0.000f, 0.30f, 0.055f, 0.90f, 0.120f, 1.00f, 0.450f, 0.80f,
            0.660f, 0.45f, 0.920f, 0.15f, 1.000f, 0.00f
        };

        public PxTechXinyan(uint[] palette = null, int seed = 7)
        {
            var pal = palette ?? new[]
            {
                PxColor.Hex("#FFE6E0"), PxColor.Hex("#FFB0A0"), PxColor.Hex("#FF6A5A"),
                PxColor.Hex("#E8301E"), PxColor.Hex("#A81A12"), PxColor.Hex("#6A0F0A"),
                PxColor.Hex("#2A0605")
            };
            _hot = PxColor.Fit(pal, 7);
            _spark = new[]
            {
                PxColor.Hex("#FFD8CE"), PxColor.Hex("#FF9A86"),
                PxColor.Hex("#F05030"), PxColor.Hex("#B02414")
            };
            _seed = seed * 17 + 9;
        }

        public void Update(float dt) { _t += dt; }

        private static uint HeatColor(uint[] hot, float heat)
        {
            if (heat < 0.30f) return PxColor.Mix(hot[6], hot[5], heat / 0.30f);
            if (heat < 0.60f) return PxColor.Mix(hot[5], hot[4], (heat - 0.30f) / 0.30f);
            if (heat < 0.86f) return PxColor.Mix(hot[4], hot[2], (heat - 0.60f) / 0.26f);
            return PxColor.Mix(hot[2], hot[0], (heat - 0.86f) / 0.14f);
        }

        // ======================= 背层：起手侧贴地暗影 =======================

        public void DrawBack(PxPainter p)
        {
            // 拳位下方一小片贴地暗影，读成"拳从这边起"，不铺炭床
            p.Ellipse(Ax + 3f, 1f, 5f, 1.4f, _hot[6], 0.30f);
        }

        // ======================= 前层：骨架 + 白痕 + 回卷 =======================

        public void Draw(PxPainter p)
        {
            float t = _t, u = t / Dur;
            float heat = PxStick.Key(u, PxStick.Ease.InOut, HeatKeys);
            float alpha = PxStick.Key(u, PxStick.Ease.InOut, AlphaKeys);

            // 命中瞬间轻震屏 2px
            PxStick.Shake(t, HitAt, 0.20f, 2.2f, _seed + 21, out float shx, out float shy);

            // 起手：拳位一点红热微光
            if (t <= Dash)
            {
                float q = PxMath.Smooth(0f, Dash, t);
                p.Glow(Ax, Ay, 4.5f, _hot[3], 0.35f * q);
                p.Dot(Ax, Ay, _hot[0], 0.9f * q);
                p.Dot(Ax - 1.2f, Ay + 1f, _hot[2], 0.6f * q);
                p.Dot(Ax + 1.2f, Ay - 1f, _hot[2], 0.6f * q);
            }

            // 拳路白痕 + 速度线（背在骨架后）
            DrawStreak(p, t, shx, shy);

            // 姿态残影（smear）：发力段留 2~3 个错位骨架淡影
            float sm = PxMath.Seg(u, 0.055f, 0.080f) * (1f - PxMath.Seg(u, 0.140f, 0.240f));
            if (sm > 0.01f)
                PxStick.Smear(p, u, 0.065f, 3, 0.50f,
                    uu => DrawFigureLayer(p, uu, 0.85f * sm, heat * 0.85f + 0.12f, shx, shy));

            // 主体骨架
            if (alpha > 0.01f) DrawFigureLayer(p, u, alpha, heat, shx, shy);

            // 命中定格白闪（拳点起 0.18s）
            PxStick.Impact(p, Bx + shx, By + shy, t, HitAt, 18f, 0.92f,
                PxColor.White, _hot[2], _hot[1], _seed + 31, 8, 0.18f);

            // 回卷：痕迹远端往上勾、往起始侧回卷一下
            DrawCurl(p, t);

            // 余韵：残痕凉成暗红细线 + 两粒烬屑
            DrawResidual(p, t);
            DrawEmbers(p, t);
        }

        /// <summary>画一层骨架（heat 定色：灰 → 暗红 → 橙 → 白热）。</summary>
        private void DrawFigureLayer(PxPainter p, float u, float alpha, float heat, float shx, float shy)
        {
            PxStick.Figure pose = PxStick.SamplePose(u, PoseKeys);
            pose.Hx += shx;
            pose.Hy += shy;
            uint body = HeatColor(_hot, heat);
            uint core = heat > 0.45f ? (heat > 0.82f ? _hot[0] : _hot[1]) : 0u;
            PxStick.DrawFigure(p, pose, body, core, alpha, 2);
            if (heat > 0.50f)
                p.Glow(pose.Hx, pose.Hy - 6f * pose.Scale, 12f * pose.Scale, _hot[2], 0.20f * alpha);
        }

        /// <summary>拳路白痕：2px 痕体（上缘近白、下缘橙）+ 沿途热点 + 身后平行速度线。</summary>
        private void DrawStreak(PxPainter p, float t, float shx, float shy)
        {
            float grow = PxMath.OutQuad(PxMath.Seg(t, Dash, 0.16f));
            float cool = 1f - PxMath.Smooth(StrikeEnd, CurlEnd, t);
            float streakK = grow * cool;
            if (streakK <= 0.02f) return;

            float ex = Ax + (Bx - Ax) * grow;
            float ey = Ay + (By - Ay) * grow;
            p.GlowLine(Ax, Ay, ex, ey, 2.0f, _hot[2], 0.18f * streakK);
            p.Line(Ax, Ay + 1f, ex, ey + 1f, _hot[4], 0.50f * streakK);
            p.Line(Ax, Ay - 1f, ex, ey - 1f, _hot[3], 0.55f * streakK);
            p.Line(Ax, Ay, ex, ey, _hot[0], 1f * streakK);
            p.Line(Ax, Ay + 1f, ex, ey + 1f, _hot[2], 0.95f * streakK);
            p.Dot(Ax, Ay, _hot[3], 0.60f * streakK);
            p.Dot(ex, ey, _hot[3], 0.60f * streakK);

            // 痕上沿途四颗白热点，错位抖动
            for (int i = 1; i <= 4; i++)
            {
                float q = i / 5f * grow;
                float jx = (PxStick.H(_seed, i, 3) - 0.5f) * 1.6f;
                float jy = (PxStick.H(_seed, i, 5) - 0.5f) * 1.6f;
                p.Px(Ax + (Bx - Ax) * q + jx, Ay + (By - Ay) * q + jy, _hot[0]);
            }

            // 发力段身后平行速度线（沿出拳方向 +x）
            if (t < 0.24f)
                PxStick.SpeedLines(p, shx + 12f, shy + Ay, 1f, 0f, 22f, 12f, 6,
                    _seed + 41, _hot[2], 0.55f * streakK);
        }

        /// <summary>回卷：痕远端上勾、往起始侧卷一下；弧段拉长两成，前端带橙红余辉多留两三帧。</summary>
        private void DrawCurl(PxPainter p, float t)
        {
            float curlK = PxMath.Bump(t, StrikeEnd, CurlEnd);
            if (curlK <= 0.02f) return;

            // 上勾月牙弧（自拳点向上、往起始侧回卷），带一道拖影
            PxStick.Crescent(p, Bx, By, 10f, 0.15f, 2.30f, 4.5f, 1f,
                _hot[0], _hot[2], _hot[4], curlK, 1, 0.10f, 0.52f);

            float cx1 = Bx - 8.4f, cy1 = By - 5.4f;
            float cx2 = Bx - 14.4f, cy2 = By - 1.8f;
            p.Line(Bx, By, cx1, cy1, _hot[3], 0.60f * curlK);
            p.Line(cx1, cy1, cx2, cy2, _hot[2], 0.55f * curlK);
            p.Px(cx2, cy2, _hot[1]);

            // 前端余辉：芯白边橙，回卷峰值后再留两三帧
            float hold = 1f - PxMath.Smooth(CurlEnd, CurlEnd + 0.10f, t);
            if (hold > 0.02f)
            {
                p.Glow(cx2, cy2, 2.2f, _hot[2], 0.25f * hold);
                p.Dot(cx2 + 1f, cy2, _hot[2], 0.60f * hold);
                p.Dot(cx2, cy2, _hot[1], 0.80f * hold);
            }
        }

        /// <summary>余韵：残痕凉成一条暗红细线，散几粒暗红点；不拖长时长。</summary>
        private void DrawResidual(PxPainter p, float t)
        {
            if (t <= StrikeEnd) return;
            float tk = 1f - PxMath.Smooth(CurlEnd + 0.05f, Gone, t);
            if (tk <= 0.02f) return;
            p.Line(Ax, Ay, Bx, By, _hot[5], 0.70f * tk);
            p.Line(Ax, Ay + 1f, Bx, By + 1f, _hot[4], 0.50f * tk);
            for (int i = 0; i < 5; i++)
            {
                float q = (i + 1) / 6f;
                p.Dot(Ax + (Bx - Ax) * q, Ay + (By - Ay) * q, _hot[3], 0.55f * tk);
            }
        }

        /// <summary>两粒烬屑自拳点错峰飘散。</summary>
        private void DrawEmbers(PxPainter p, float t)
        {
            for (int i = 0; i < 2; i++)
            {
                float t0 = 0.45f + 0.15f * i;
                float age = t - t0;
                if (age < 0f) continue;
                float k = PxMath.Clamp(1f - age / 0.5f);
                if (k <= 0.02f) continue;
                float vx = (PxStick.H(_seed, i, 7) - 0.5f) * 16f;
                float vy = -14f - 8f * PxStick.H(_seed, i, 8);
                PxEmberBrush.Fly(Bx, By, vx, vy, age, 1f, 12f, out float lx, out float ly);
                PxEmberBrush.Ember(p, lx, ly, k, 0.9f, _spark, 1f);
            }
        }
    }
}
