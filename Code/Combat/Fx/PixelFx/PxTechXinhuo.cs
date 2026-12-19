using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 心火燃血·Heartfire（px-tech-xinhuo）：Boon·自身增益 · WorldBox 单位逐帧动作重做。
    /// 动作母题：双拍心跳血丝——两拍心跳，一缩一胀，血丝般的火络从胸口放射。
    /// 关键姿态链：立身虚按胸前（预备）→ 第一拍胸口一胀、双肩张开挺身（lub 发力，stretch）
    /// → dub 回缩 squash → 回稳 → 第二拍再次胀起、白热放射火络（lub 冲击定格 + 轻震屏）
    /// → dub 回缩回弹 → 余烬旋升、淡出消散。
    /// 112×100、原点 (56,88)、2.4s、30fps、贴地。
    /// </summary>
    public sealed class PxTechXinhuo : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta("px-tech-xinhuo", "心火燃血·Heartfire",
            112, 100, 56, 88, 2.4f, 30, "ground");

        private const float Duration = 2.4f;
        private const float GoneAt = 2.28f;

        // 两拍心跳：lub 重拍（胀），dub 轻拍（缩），时刻沿用原母题
        private const float Lub1 = 0.10f, Dub1 = 0.30f;
        private const float Lub2 = 1.30f, Dub2 = 1.50f;

        private readonly uint[] _hot;
        private readonly uint[] _spark;
        private readonly int _seed;
        private const int seedGround = 907;
        private float _t;

        // WorldBox 单位骨架关键姿态：u, hx, hy, lean, aL1, aL2, aR1, aR2, lL1, lL2, lR1, lR2, scale
        private static readonly float[] PoseKeys =
        {
            0.000f, 0f, -15f,  2f, -38f, -26f,  38f, 26f, -12f, 10f, 12f, -10f, 0.96f, // 预备立身
            0.042f, 0f, -15f,  6f, -66f, -12f,  66f, 12f, -10f,  8f, 10f,  -8f, 1.09f, // lub1 胀起
            0.075f, 0f, -15f,  8f, -76f,  -6f,  76f, -6f, -10f,  8f, 10f,  -8f, 1.12f, // lub1 顶
            0.125f, 0f, -14f, -4f, -44f, -26f,  44f, 26f, -16f, 16f, 16f, -16f, 0.92f, // dub1 回缩
            0.250f, 0f, -15f,  2f, -24f,  -8f,  24f,  8f, -10f, 10f, 10f, -10f, 1.00f, // 回稳
            0.542f, 0f, -15f,  6f, -66f, -12f,  66f, 12f, -10f,  8f, 10f,  -8f, 1.09f, // lub2 胀起
            0.575f, 0f, -15f,  8f, -76f,  -6f,  76f, -6f, -10f,  8f, 10f,  -8f, 1.12f, // lub2 顶（白热）
            0.625f, 0f, -14f, -4f, -44f, -26f,  44f, 26f, -16f, 16f, 16f, -16f, 0.92f, // dub2 回缩
            0.750f, 0f, -15f,  2f, -24f,  -8f,  24f,  8f, -10f, 10f, 10f, -10f, 1.00f, // 回稳
            1.000f, 0f, -15f,  3f, -22f,  -6f,  22f,  6f, -10f, 10f, 10f, -10f, 0.98f, // 余韵垂手
        };

        // 体温（0 灰 → 1 白热）
        private static readonly float[] HeatKeys =
        {
            0.000f, 0.12f, 0.042f, 0.55f, 0.075f, 0.82f, 0.125f, 0.35f, 0.250f, 0.18f,
            0.542f, 0.70f, 0.575f, 1.00f, 0.625f, 0.40f, 0.750f, 0.16f, 1.000f, 0.03f
        };

        private static readonly float[] AlphaKeys =
        {
            0.000f, 0.30f, 0.042f, 0.95f, 0.250f, 0.85f, 0.542f, 1.00f,
            0.750f, 0.55f, 0.950f, 0.20f, 1.000f, 0.00f
        };

        public PxTechXinhuo() : this(null, 35) { }

        public PxTechXinhuo(uint[] palette = null, int seed = 7)
        {
            var pal = palette ?? new[]
            {
                PxColor.Hex("#160403"), PxColor.Hex("#3E0A06"), PxColor.Hex("#7A140C"),
                PxColor.Hex("#B02415"), PxColor.Hex("#D93A1E"), PxColor.Hex("#FF7A3A"),
                PxColor.Hex("#FFC79A"), PxColor.White
            };
            // hot-first：0 白热 → 末位近黑
            _hot = PxColor.HotFirst(PxColor.Fit(pal, 8));
            _spark = new[]
            {
                PxColor.Hex("#FFF3A6"), PxColor.Hex("#FFE26B"),
                PxColor.Hex("#FF8A2A"), PxColor.Hex("#F2561D")
            };
            _seed = seed * 13 + 7;
        }

        public void Update(float dt) { _t += dt; }

        /// <summary>单拍包络：快涨 0.055s、慢落 0.24s。</summary>
        private static float BeatEnv(float t, float t0)
        {
            float a = t - t0;
            if (a <= 0f) return 0f;
            if (a < 0.055f) return PxMath.Smooth(0f, 0.055f, a);
            return Math.Max(0f, 1f - PxMath.Smooth(0.055f, 0.24f, a));
        }

        /// <summary>两拍心跳：lub 重拍强度、dub 轻拍强度、当前峰值（取最强重拍）。</summary>
        private void Beat(out float lub, out float dub, out float peak)
        {
            lub = Math.Min(1f, BeatEnv(_t, Lub1) + BeatEnv(_t, Lub2));
            dub = Math.Min(1f, BeatEnv(_t, Dub1) + BeatEnv(_t, Dub2));
            peak = Math.Max(BeatEnv(_t, Lub1), BeatEnv(_t, Lub2));
        }

        private static uint HeatColor(uint[] hot, float heat)
        {
            if (heat < 0.30f) return PxColor.Mix(hot[6], hot[5], heat / 0.30f);
            if (heat < 0.60f) return PxColor.Mix(hot[5], hot[4], (heat - 0.30f) / 0.30f);
            if (heat < 0.86f) return PxColor.Mix(hot[4], hot[2], (heat - 0.60f) / 0.26f);
            return PxColor.Mix(hot[2], hot[0], (heat - 0.86f) / 0.14f);
        }

        // ======================= 背层：胸口暖光、脚下余烬 =======================

        public void DrawBack(PxPainter p)
        {
            Beat(out float lub, out float dub, out _);
            float g = 0.055f + 0.075f * lub + 0.03f * dub;
            p.Glow(0f, -19f, 19f + 5f * lub, _hot[3], g);
            p.Glow(0f, -15f, 12f + 3f * lub, _hot[4], g * 0.9f);

            // 脚下一小摊贴地余烬，把"烧"钉在脚下（不铺大炭床）
            PxCharBrush.Patch(p, 0f, -1f, 7.5f, 1.6f, seedGround, _hot[7], _hot[7], _hot[5],
                0.10f + 0.16f * lub);
        }

        // ======================= 前层：骨架 + 血丝火络 + 心跳冲击 =======================

        public void Draw(PxPainter p)
        {
            float t = _t, u = t / Duration;
            float heat = PxStick.Key(u, PxStick.Ease.InOut, HeatKeys);
            float alpha = PxStick.Key(u, PxStick.Ease.InOut, AlphaKeys);

            Beat(out float lub, out float dub, out float peak);

            // 双拍轻震屏：重拍瞬间 1~2px
            PxStick.Shake(t, Lub1, 0.16f, 1.4f, _seed + 21, out float shx, out float shy);
            PxStick.Shake(t, Lub2, 0.22f, 2.0f, _seed + 22, out float sh2, out float sh2y);
            shx += sh2; shy += sh2y;

            // 血丝火络：随拍从胸口放射拉长（背在骨架后）
            DrawVeins(p, t, shx, shy, lub, dub);

            // 姿态残影（smear）：两次发力拍各留 2~3 个错位骨架淡影
            float sm = PxMath.Seg(u, 0.028f, 0.042f) * (1f - PxMath.Seg(u, 0.075f, 0.130f))
                     + PxMath.Seg(u, 0.528f, 0.542f) * (1f - PxMath.Seg(u, 0.575f, 0.630f));
            sm = Math.Min(1f, sm);
            if (sm > 0.01f)
                PxStick.Smear(p, u, 0.070f, 3, 0.50f,
                    uu => DrawFigureLayer(p, uu, 0.85f * sm, heat * 0.85f + 0.12f, shx, shy));

            // 主体骨架
            if (alpha > 0.01f) DrawFigureLayer(p, u, alpha, heat, shx, shy);

            // 胸口热核：重拍时一团亮核，白热到顶
            if (peak > 0.02f)
            {
                p.Glow(shx, -19f + shy, 8f + 5f * peak, _hot[2], 0.42f * peak);
                p.Dot(shx, -19f + shy, _hot[0], Math.Min(1f, 0.85f * peak));
            }

            // 第二拍冲击定格白闪（lub2 起 0.20s）
            PxStick.Impact(p, shx, -19f + shy, t, Lub2, 17f, 0.90f,
                PxColor.White, _hot[2], _hot[1], _seed + 31, 8, 0.20f);

            // 心跳冲击波环：重拍起贴胸小环外扩
            DrawHeartRing(p, t, shx, shy, lub);

            // 余韵：旋升余烬 + 头顶一缕淡热浪
            DrawEmbers(p, t);
            DrawCrest(p, peak);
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
                p.Glow(pose.Hx, pose.Hy - 6f * pose.Scale, 13f * pose.Scale, _hot[2], 0.20f * alpha);
        }

        /// <summary>11 条血丝火络：自胸口向四周放射，中段上挑、末梢收敛，随拍拉长变亮。</summary>
        private void DrawVeins(PxPainter p, float t, float shx, float shy, float lub, float dub)
        {
            float grow = 1f + 0.55f * lub + 0.20f * dub;
            float heat = PxMath.Clamp(0.20f + 0.65f * lub + 0.35f * dub);
            const int N = 11;
            float cx = shx, cy = -19f + shy;
            for (int i = 0; i < N; i++)
            {
                float ang = PxStick.Tau * i / N + 0.26f + PxStick.HS(_seed, i, 1) * 0.18f;
                float len = (9.5f + 6.5f * PxStick.H(_seed, i, 2)) * grow;
                float bow = PxStick.HS(_seed, i, 3) * 0.18f;
                float ph = 0.34f + 0.30f * PxStick.H(_seed, i, 4);

                float xa = cx + (float)Math.Cos(ang) * len * 0.34f;
                float ya = cy + (float)Math.Sin(ang) * len * 0.34f;
                float xb = xa + (float)Math.Cos(ang + bow) * len * 0.34f;
                float yb = ya + (float)Math.Sin(ang + bow) * len * 0.34f;
                float xc = xb + (float)Math.Cos(ang - bow * 0.6f) * len * 0.32f;
                float yc = yb + (float)Math.Sin(ang - bow * 0.6f) * len * 0.32f;

                uint ca = heat > 0.70f ? _hot[1] : _hot[2];
                uint cb = _hot[3];
                uint cc = _hot[5];
                float ka = (0.60f + 0.30f * ph) * (0.60f + 0.40f * heat);
                float kb = (0.55f + 0.35f * ph) * (0.60f + 0.40f * heat);
                float kc = (0.35f + 0.30f * ph) * (0.55f + 0.45f * heat);
                p.Line(cx, cy, xa, ya, ca, ka);
                p.Line(xa, ya, xb, yb, cb, kb);
                p.Line(xb, yb, xc, yc, cc, kc);
                if (heat > 0.45f) p.Glow(xb, yb, 2.1f, cb, 0.18f * heat * ph);
                // 末梢小分叉点
                if (i % 2 == 0)
                    p.Dot(xc + PxStick.HS(_seed, i, 5) * 1.2f, yc + PxStick.HS(_seed, i, 6) * 1.2f,
                        cc, kc * 0.8f);
            }
        }

        /// <summary>重拍起贴胸小环外扩一圈，随拍衰减。</summary>
        private void DrawHeartRing(PxPainter p, float t, float shx, float shy, float lub)
        {
            for (int b = 0; b < 2; b++)
            {
                float t0 = b == 0 ? Lub1 : Lub2;
                float age = t - t0;
                if (age < 0f || age > 0.40f) continue;
                float q = PxMath.Seg(age, 0f, 0.40f);
                float e = PxMath.OutCubic(q);
                float rx = 8f + 24f * e;
                float a = (float)Math.Pow(1f - q, 1.2f) * (0.55f + 0.45f * lub);
                PxStick.Ring(p, shx, -19f + shy, rx, rx * 0.72f, 1.6f,
                    q < 0.35f ? _hot[1] : _hot[3], a, 0f, 0f, 0);
            }
        }

        /// <summary>余韵：从胸口旋升的余烬，收尾淡出。</summary>
        private void DrawEmbers(PxPainter p, float t)
        {
            if (t < Lub2) return;
            float fadeEnd = 1f - PxMath.Seg(t, GoneAt, Duration);
            if (fadeEnd <= 0.01f) return;
            const int N = 6;
            for (int i = 0; i < N; i++)
            {
                float life = 0.85f + 0.75f * PxStick.H(_seed, i, 21);
                float delay = 0.92f * PxStick.H(_seed, i, 22);
                float a = t - Lub2 - delay;
                if (a <= 0f) continue;
                float cyc = (a % life) / life;
                float k = (1f - cyc) * fadeEnd;
                if (k <= 0.03f) continue;
                float ang = PxStick.H(_seed, i, 23) * PxStick.Tau;
                float r0 = 6f + 20f * PxStick.H(_seed, i, 24);
                float x = (float)Math.Cos(ang) * r0 * (0.55f + 0.45f * cyc) + 5f * (float)Math.Sin(cyc * 7f + i);
                float y = -17f - (18f + 34f * PxStick.H(_seed, i, 25)) * cyc;
                PxEmberBrush.Ember(p, x, y, k, 1.0f + 0.6f * PxStick.H(_seed, i, 26), _spark, 0.5f);
            }
        }

        /// <summary>头顶一缕极淡热浪：1–2px 抖动点左右摆，不做蒸汽柱。</summary>
        private void DrawCrest(PxPainter p, float peak)
        {
            float y = -32f;
            float a = 0.22f + 0.20f * peak;
            for (int i = -3; i <= 3; i++)
            {
                float wob = (float)Math.Sin(_t * 7.4f + i * 1.7f) * 0.9f;
                float yy = y - Math.Abs(i) * 0.7f + wob;
                float aa = a * (1f - Math.Abs(i) / 4.2f);
                if (aa <= 0.02f) continue;
                p.Blend(i * 1.5f + wob * 0.8f, yy, _hot[5], aa);
            }
        }
    }
}
