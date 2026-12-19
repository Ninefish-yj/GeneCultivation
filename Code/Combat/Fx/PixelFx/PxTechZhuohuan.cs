using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 灼环·Scorch Ring（px-tech-zhuohuan）：跺脚震地冲环·WorldBox 单位逐帧动作重做。
    /// 关键姿态链：站立沉身（预备）→ 一脚高抬屈膝、双臂后摆蓄势（压低重心）
    /// → 高抬腿重跺落地（发力：squash 下沉，双臂前甩，2~3 帧大姿态变化）
    /// → 跺地定格 hold（白闪冲击帧 + 震屏 + 贴地冲环两道外扩 + 贴地放射 + 火星碎屑）
    /// → 缓冲回弹（身子弹起站直、双臂回落）→ 余烬旋升、余韵淡出。
    /// 224×128、原点 (112,92)、时长 3.9s、30fps、贴地单发。
    /// </summary>
    public sealed class PxTechZhuohuan : IPxEffect
    {
        public const int FrameW = 224;
        public const int FrameH = 128;
        public const int FrameOx = 112;
        public const int FrameOy = 92;
        public const float Duration = 3.9f;
        public const int Fps = 30;

        public static readonly PxEffectMeta Meta = new PxEffectMeta("px-tech-zhuohuan", "灼环·Scorch Ring",
            FrameW, FrameH, FrameOx, FrameOy, Duration, Fps, "ground");

        private const float Dur = 3.9f;
        private const float ChargeEnd = 0.45f;   // 蓄势结束
        private const float StompAt = 0.70f;     // 重跺命中拍
        private const float GoneAt = 3.50f;     // 余韵收尾起点（最后 ~5% 淡出）

        private readonly uint[] _hot;
        private readonly uint[] _spark;
        private readonly uint _soot, _charCol, _emberCol;
        private readonly uint _white;
        private readonly int _seed;
        private float _t;

        // WorldBox 单位骨架关键姿态：u, hx, hy, lean, aL1, aL2, aR1, aR2, lL1, lL2, lR1, lR2, scale
        private static readonly float[] PoseKeys =
        {
            0.000f, 0f, -14f, 3f, -20f, -12f, 20f, 12f, -8f, 14f, 8f, -14f, 1.00f, // 站立沉身
            0.120f, 0f, -10f, -5f, -58f, -18f, 34f, 8f, -16f, 22f, 72f, -84f, 0.94f, // 高抬蓄势
            0.180f, 0f, -7f, 9f, -88f, -28f, 88f, 28f, -12f, 16f, 12f, 8f, 0.88f,  // 重跺落地 squash
            0.215f, 0f, -16f, 4f, -108f, -14f, 108f, 14f, -8f, 10f, 8f, -10f, 1.07f, // 定格过冲 stretch
            0.300f, 0f, -13f, 3f, -72f, -16f, 72f, 16f, -10f, 12f, 10f, -12f, 1.00f, // 撞痕 hold
            0.500f, 0f, -16f, 1f, -26f, -8f, 26f, 8f, -6f, 8f, 6f, -8f, 1.00f,    // 回弹站直
            0.720f, 0f, -15f, 3f, -22f, -6f, 22f, 6f, -6f, 8f, 6f, -8f, 0.98f,    // 余韵垂臂
            1.000f, 0f, -15f, 3f, -22f, -6f, 22f, 6f, -6f, 8f, 6f, -8f, 0.98f,
        };

        // 体温（0 灰 → 1 白热）：蓄势渐热 → 跺地到顶 → 冷却回暗暖
        private static readonly float[] HeatKeys =
        {
            0.000f, 0.15f, 0.120f, 0.32f, 0.180f, 0.80f, 0.215f, 1.00f,
            0.300f, 0.82f, 0.500f, 0.40f, 0.720f, 0.20f, 1.000f, 0.04f
        };

        private static readonly float[] AlphaKeys =
        {
            0.000f, 0.40f, 0.100f, 0.75f, 0.180f, 1.00f, 0.550f, 0.95f,
            0.850f, 0.50f, 0.940f, 0.18f, 1.000f, 0.00f
        };

        public PxTechZhuohuan(uint[] palette = null, int seed = 6)
        {
            var pal = palette ?? new[]
            {
                PxColor.White, PxColor.Hex("#FFE8C0"), PxColor.Hex("#FFB05A"),
                PxColor.Hex("#FF7A2A"), PxColor.Hex("#C83E12"), PxColor.Hex("#8F2B10"),
                PxColor.Hex("#3A1008")
            };
            _hot = PxColor.Fit(pal, 7);
            _soot = PxColor.Hex("#2A1A12");
            _charCol = PxColor.Hex("#170B06");
            _emberCol = PxColor.Hex("#B03A10");
            _spark = new[]
            {
                PxColor.Hex("#FFF3A6"), PxColor.Hex("#FFE26B"),
                PxColor.Hex("#FF8A2A"), PxColor.Hex("#F2561D")
            };
            _white = PxColor.White;
            _seed = seed * 17 + 3;
        }

        public void Update(float dt) { _t += dt; }

        private static uint HeatColor(uint[] hot, float heat)
        {
            if (heat < 0.30f) return PxColor.Mix(hot[6], hot[5], heat / 0.30f);
            if (heat < 0.60f) return PxColor.Mix(hot[5], hot[4], (heat - 0.30f) / 0.30f);
            if (heat < 0.86f) return PxColor.Mix(hot[4], hot[2], (heat - 0.60f) / 0.26f);
            return PxColor.Mix(hot[2], hot[0], (heat - 0.86f) / 0.14f);
        }

        // ======================= 背层：焦痕底、余烬尘圈 =======================

        public void DrawBack(PxPainter p)
        {
            float burn = PxStick.Hit(_t, StompAt, 0.033f, 0.45f);
            // 尾帧留一点残烬，不画成全空帧
            float fadeEnd = Math.Max(0.08f, 1f - PxMath.Seg(_t, GoneAt, Dur));

            // 跺地后脚下摊开一摊焦面，余热处冒暗红；整摊随尾帧淡出抖散
            float spread = PxMath.OutQuad(PxMath.Seg(_t, StompAt, StompAt + 0.45f));
            float rx = 16f + 30f * spread;
            float ry = 4.6f + 3.0f * spread;
            PxStick.Fade(p, Math.Max(0f, fadeEnd), () =>
            {
                PxCharBrush.Patch(p, 0f, -1f, rx, ry, _seed + 3, _soot, _charCol, _emberCol, 0.10f + 0.60f * burn);
                if (burn > 0.05f)
                    PxCharBrush.Cracks(p, 0f, -1f, rx * 0.85f, ry * 0.85f, _seed + 9, _hot[3], 7, 0.70f * burn);
            });

            // 余韵：贴地一圈淡尘痕，随时间散淡
            if (_t > StompAt + 0.55f)
            {
                float k = 0.30f * (1f - PxMath.Seg(_t, StompAt + 0.55f, GoneAt));
                if (k > 0.03f)
                    PxStick.Ring(p, 0f, -1f, 34f, 10f, 1f, _hot[5], k, 0.22f, 0f, 0);
            }
        }

        // ======================= 前层：WorldBox 单位 + 冲击定格 + 冲环余韵 =======================

        public void Draw(PxPainter p)
        {
            float t = _t, u = t / Dur;
            float heat = PxStick.Key(u, PxStick.Ease.InOut, HeatKeys);
            float alpha = PxStick.Key(u, PxStick.Ease.InOut, AlphaKeys);

            PxStick.Shake(t, StompAt, 0.30f, 2.6f, _seed + 21, out float shx, out float shy);

            // 1) 蓄势：脚底越烧越亮（预备节拍）
            if (t < StompAt)
            {
                float k = PxMath.Seg(t, 0.10f, StompAt);
                p.Glow(shx, -3f + shy, 8f + 14f * k, _hot[3], 0.40f * k);
            }

            // 2) 姿态残影（smear）：发力前后 2~3 个错位骨架淡影
            float sm = PxMath.Seg(u, 0.155f, 0.185f) * (1f - PxMath.Seg(u, 0.240f, 0.340f));
            if (sm > 0.01f)
                PxStick.Smear(p, u, 0.075f, 3, 0.50f, uu => DrawFigureLayer(p, uu, 0.9f * sm, heat * 0.85f + 0.12f, shx, shy));

            // 3) 主体骨架
            if (alpha > 0.01f) DrawFigureLayer(p, u, alpha, heat, shx, shy);

            // 4) 跺地命中定格白闪（burst 起 0.24s）
            PxStick.Impact(p, shx, -2f + shy, t, StompAt, 32f, 0.85f, _white, _hot[2], _hot[1], _seed + 31, 10, 0.24f);

            // 5) 贴地冲环：主环 OutCubic 外扩 + 一道延迟残环 + 贴地放射
            DrawShockRing(p, t, shx, shy);

            // 6) 火星溅射 + 棱角碎屑
            PxStick.Sparks(p, 0f, -2f, t, StompAt, 0.75f, 26, -3.00f, -0.15f, 42f, 115f, 300f, _seed + 41, _spark, 1f, 1.2f, -1f);
            PxStick.Shards(p, 0f, -1f, t - StompAt, 10, -2.75f, -0.40f, 40f, 100f, 340f, _seed + 51, 2.2f,
                _hot[5], _charCol, 1f, 1f, -1f, 0.60f);

            // 7) 余韵：旋升余烬
            DrawRisingEmbers(p, t);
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

        /// <summary>贴地冲环：主环 + 延迟残环外扩，贴地放射线；环锋白热、锋后转暗红。</summary>
        private void DrawShockRing(PxPainter p, float t, float shx, float shy)
        {
            float age = t - StompAt;
            if (age < 0f) return;
            float fadeEnd = 1f - PxMath.Seg(t, GoneAt, Dur);

            float q = PxMath.Seg(age, 0f, 0.55f);
            if (q >= 1f) return;
            float e = PxMath.OutCubic(q);
            float rx = 10f + 66f * e;
            float ry = rx * 0.30f;
            float a = (float)Math.Pow(1f - q, 1.25f) * fadeEnd;

            uint c1 = q < 0.35f ? _hot[0] : q < 0.65f ? _hot[1] : _hot[3];
            PxStick.Ring(p, shx, -1f + shy, rx, ry, 4.5f - 3.0f * q, c1, a, 0f, 0f, 0);

            // 延迟残环（落后 0.08s）
            float q2 = PxMath.Seg(age - 0.08f, 0f, 0.55f);
            if (q2 > 0f && q2 < 1f)
            {
                float e2 = PxMath.OutCubic(q2);
                float rx2 = 10f + 66f * e2;
                PxStick.Ring(p, shx, -1f + shy, rx2, rx2 * 0.30f, 2.2f - 1.0f * q2, _hot[3],
                    0.55f * (float)Math.Pow(1f - q2, 1.4f) * fadeEnd, 0.18f, 0.08f, 0);
            }

            // 贴地放射速度线（左右两侧压平）
            if (q < 0.5f)
            {
                PxStick.Rays(p, shx, -1f + shy, rx * 0.92f, rx * 1.20f + 10f, 10, -0.55f, 0.55f,
                    _seed + 5, _hot[2], 0.70f * (1f - q * 2f), 0.30f, 0.35f);
                PxStick.Rays(p, shx, -1f + shy, rx * 0.92f, rx * 1.20f + 10f, 10, PxStick.Tau - 0.55f, PxStick.Tau + 0.55f,
                    _seed + 6, _hot[2], 0.70f * (1f - q * 2f), 0.30f, 0.35f);
            }
        }

        /// <summary>余韵：从焦面旋升的余烬，收尾淡出。</summary>
        private void DrawRisingEmbers(PxPainter p, float t)
        {
            if (t < StompAt) return;
            float fadeEnd = Math.Max(0.06f, 1f - PxMath.Seg(t, GoneAt + 0.20f, Dur));
            if (fadeEnd <= 0.02f) return;
            const int N = 26;
            for (int i = 0; i < N; i++)
            {
                float life = 0.80f + 0.70f * PxStick.H(_seed, i, 21);
                float delay = 0.90f * PxStick.H(_seed, i, 22);
                float a = t - StompAt - delay;
                if (a <= 0f) continue;
                float cyc = (a % life) / life;
                float k = (1f - cyc) * fadeEnd;
                if (k <= 0.03f) continue;
                float ang = PxStick.H(_seed, i, 23) * PxStick.Tau;
                float r0 = 8f + 46f * PxStick.H(_seed, i, 24);
                float x = (float)Math.Cos(ang) * r0 * (0.55f + 0.45f * cyc) + 6f * (float)Math.Sin(cyc * 7f + i);
                float y = -10f - (24f + 52f * PxStick.H(_seed, i, 25)) * cyc;
                PxEmberBrush.Ember(p, x, y, k, 1.0f + 0.6f * PxStick.H(_seed, i, 26), _spark, 0.5f);
            }
        }
    }
}
