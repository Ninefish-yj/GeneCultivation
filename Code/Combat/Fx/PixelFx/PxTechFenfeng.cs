using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 焚风卷·Blazing Gust（px-tech-fenfeng）：WorldBox 单位逐帧动作重做。
    /// 动作母题：摆袖横风卷——侧身压低蓄势（大袖收在腰后）→ 一记摆袖挥臂，卷出一道横向风墙横扫右侧
    /// → 风锋撞定格（白闪冲击帧 + 横扩冲击波环 + 水平速度线 + 火星/尘屑）→ 收臂回弹、风墙散成拖尾余韵。
    /// 128×84、原点 (64,42)、3.0s、30fps、贴地。
    /// </summary>
    public sealed class PxTechFenfeng : IPxEffect
    {
        public const int FrameW = 128;
        public const int FrameH = 84;
        public const int FrameOx = 64;
        public const int FrameOy = 42;
        public const float Duration = 3.0f;
        public const int Fps = 30;

        public static readonly PxEffectMeta Meta = new PxEffectMeta("px-tech-fenfeng", "焚风卷·Blazing Gust",
            FrameW, FrameH, FrameOx, FrameOy, Duration, Fps, "ground");

        // 节拍：预备 → 摆袖发力 → 撞击定格 → 回弹 → 余韵
        private const float PrepEnd = 0.50f;
        private const float SwingEnd = 0.72f;
        private const float HoldEnd = 1.30f;
        private const float RecoilEnd = 2.05f;
        private const float TailEnd = 2.85f;
        private const float ImpactAt = 0.78f;

        private const float CY = -12f;   // 风墙中线（局部坐标，贴地）
        private const float Band = 22f;  // 风团纵深
        private const float XMin = -56f, XMax = 56f; // 绘制安全边距（不触画布裁切）

        private readonly uint[] _hot;
        private readonly uint _mistA, _mistB;
        private readonly uint[] _spark;
        private readonly int _seed;
        private float _t;

        // WorldBox 单位骨架关键姿态：u, hx, hy, lean, aL1, aL2, aR1, aR2, lL1, lL2, lR1, lR2, scale
        private static readonly float[] PoseKeys =
        {
            0.000f, -8f, -11f, -10f, -25f, -75f, -110f,  45f, -24f, 62f,  24f, -62f, 0.92f, // 预备蹲身收袖
            0.150f, -8f, -11f, -12f, -30f, -70f, -118f,  40f, -26f, 64f,  26f, -64f, 0.92f, // 蓄势 hold
            0.190f, -6f, -16f,  16f, -60f,  30f,   98f,  10f, -18f, 30f,  18f, -30f, 1.12f, // 摆袖发力（stretch）
            0.240f, -5f, -16f,  14f, -66f,  22f,  104f,   8f, -16f, 26f,  16f, -26f, 1.06f, // 定格过冲
            0.380f, -5f, -15f,  10f, -60f,  24f,   92f,  12f, -16f, 24f,  16f, -24f, 1.02f, // 撞击 hold
            0.550f, -7f, -13f,  -4f, -30f, -30f,   30f, -10f, -18f, 30f,  18f, -30f, 1.00f, // 收臂回弹
            0.750f, -8f, -12f,   2f, -18f, -12f,   18f,  12f, -14f, 10f,  14f, -10f, 1.00f, // 回稳垂臂
            1.000f, -8f, -12f,   4f, -14f,  -8f,   14f,   8f, -14f,  8f,  14f,  -8f, 1.00f,
        };

        // 体温（0 炭灰 → 1 白热）：蓄势渐热 → 摆袖到顶 → 冷却
        private static readonly float[] HeatKeys =
        {
            0.000f, 0.12f, 0.150f, 0.18f, 0.190f, 0.82f, 0.240f, 1.00f,
            0.380f, 0.82f, 0.550f, 0.44f, 0.750f, 0.16f, 1.000f, 0.05f
        };

        private static readonly float[] AlphaKeys =
        {
            0.000f, 0.24f, 0.150f, 0.50f, 0.190f, 1.00f, 0.380f, 0.95f,
            0.550f, 0.70f, 0.750f, 0.36f, 0.950f, 0.14f, 1.000f, 0.00f
        };

        public PxTechFenfeng(uint[] palette = null, int seed = 7)
        {
            _hot = PxColor.Fit(palette ?? new[]
            {
                PxColor.White, PxColor.Hex("#FFE4C4"), PxColor.Hex("#FFB05A"),
                PxColor.Hex("#FF7A2A"), PxColor.Hex("#D0561F"), PxColor.Hex("#8F2B10"),
                PxColor.Hex("#2A1208")
            }, 7);
            _mistA = PxColor.Hex("#6E2A12");
            _mistB = PxColor.Hex("#3A1A10");
            _spark = new[]
            {
                PxColor.Hex("#FFF3A6"), PxColor.Hex("#FFE26B"),
                PxColor.Hex("#FF8A2A"), PxColor.Hex("#F2561D")
            };
            _seed = seed * 13 + 3;
        }

        public void Update(float dt) { _t += dt; }

        private uint HeatColor(float heat)
        {
            if (heat < 0.30f) return PxColor.Mix(_hot[6], _hot[5], heat / 0.30f);
            if (heat < 0.60f) return PxColor.Mix(_hot[5], _hot[4], (heat - 0.30f) / 0.30f);
            if (heat < 0.86f) return PxColor.Mix(_hot[4], _hot[2], (heat - 0.60f) / 0.26f);
            return PxColor.Mix(_hot[2], _hot[0], (heat - 0.86f) / 0.14f);
        }

        // ======================= 背层：贴地薄雾、风墙雾体、卷臂 =======================

        public void DrawBack(PxPainter p)
        {
            float t = _t;
            float env = WindEnv(t);

            // 常驻贴地薄烟：两道断续暗薄雾，两道风之间不散成纯黑
            DrawGroundHaze(p, t);

            if (env <= 0.01f) return;
            float front = Math.Min(XMax, FrontX(t));
            float rear = Math.Max(XMin, front - Band);
            float span = Math.Max(4f, front - rear);

            // 雾体：锋后水平细带，后缘淡、前缘厚
            float[] rows = { -9f, -4.5f, 0f, 4.5f, 9f };
            for (int i = 0; i < rows.Length; i++)
            {
                float y = CY + rows[i];
                p.Line(rear, y, rear + span * 0.5f, y, _mistB, 0.16f * env);
                p.Line(rear + span * 0.5f, y, front, y, _mistA, 0.20f * env);
            }

            // 三道左下卷向右上的卷臂：逐格相连，读成被风撕开的火条
            for (int j = 0; j < 3; j++)
            {
                for (int xi = 0; xi <= Band; xi += 1)
                {
                    float behind = xi / Band;
                    float x = rear + span * behind;
                    float y = ArmY(j, behind, x);
                    float a = env * (0.70f - 0.36f * behind);
                    uint core = j == 1 ? _hot[2] : _hot[3];
                    p.Blend(x, y, core, a);
                    p.Blend(x, y - 1f, _hot[4], a * 0.70f);
                    p.Blend(x, y + 1f, _hot[4], a * 0.55f);
                }
            }
        }

        /// <summary>卷臂锚点 y：后段偏低、前段抬高，带弧度抖动。</summary>
        private float ArmY(int j, float behind, float x)
        {
            float baseY = CY + Off(j) + 4f - 9f * behind;
            float curl = (float)Math.Sin(behind * 3.14f + j * 2.1f) * 1.5f;
            float jit = (PxMath.Noise(x * 0.18f + j * 7f, 51) - 0.5f) * 1.2f;
            return baseY + curl + jit;
        }

        private static float Off(int j) { return j == 0 ? -6f : j == 1 ? 1f : 8f; }

        /// <summary>风墙存活包络：摆袖起风，后段散掉。</summary>
        private static float WindEnv(float t)
        {
            return PxMath.Seg(t, PrepEnd, PrepEnd + 0.08f) * (1f - PxMath.Seg(t, HoldEnd + 0.25f, RecoilEnd));
        }

        /// <summary>本道风的锋面 x。</summary>
        private static float FrontX(float t)
        {
            float q = PxMath.Seg(t, 0.55f, 1.25f);
            return -50f + 100f * PxMath.OutQuad(q);
        }

        /// <summary>贴地断续薄烟 + 悬停余烬，保证任意帧都有底纹。</summary>
        private void DrawGroundHaze(PxPainter p, float t)
        {
            float end = 1f - PxMath.Seg(t, TailEnd, Duration);
            for (int i = 0; i < 2; i++)
            {
                float y = CY + 9f + i * 2.2f;
                for (int x = -52; x <= 52; x++)
                {
                    if (PxMath.Rand(x, i, 917) < 0.30f) continue;
                    p.Blend(x, y, _mistB, 0.15f * end);
                }
            }
            float[] ex = { -22f, 0f, 20f };
            float[] ey = { -1f, 1.5f, -2f };
            for (int i = 0; i < 3; i++)
            {
                float k = (0.30f + 0.24f * PxMath.Noise(t * 2.3f + i * 1.7f, 73 + i)) * end;
                if (k <= 0.02f) continue;
                p.Dot(ex[i], ey[i], _spark[1], k);
                if (k > 0.3f) p.Glow(ex[i], ey[i], 2.2f, _spark[2], 0.18f * k);
            }
            // 收尾残留：最后一帧仍留一颗淡烬，不出现全空帧
            if (t > TailEnd - 0.10f)
                p.Dot(4f, -4f, _hot[3], 0.60f);
        }

        // ======================= 前层：WorldBox 单位 + 风锋 + 冲击定格 =======================

        public void Draw(PxPainter p)
        {
            float t = _t, u = t / Duration;
            float heat = PxStick.Key(u, PxStick.Ease.InOut, HeatKeys);
            float alpha = PxStick.Key(u, PxStick.Ease.InOut, AlphaKeys);
            float env = WindEnv(t);

            PxStick.Shake(t, ImpactAt, 0.28f, 2.6f, _seed + 21, out float shx, out float shy);

            // 1) 水平速度线：摆袖发力到风锋推进段
            float sl = PxMath.Seg(t, 0.60f, 0.72f) * (1f - PxMath.Seg(t, 1.05f, 1.30f));
            if (sl > 0.01f)
                PxStick.SpeedLines(p, -2f + shx, CY + shy, 1f, 0f, 30f, 18f, 7, _seed + 23,
                    _hot[2], 0.75f * sl);

            // 2) 卷臂风丝：臂缘向后拖的短风线
            if (env > 0.01f)
                DrawFilaments(p, FrontX(t), env);

            // 3) 姿态残影（smear）：摆袖前后 2~3 个错位骨架淡影
            float sm = PxMath.Seg(u, 0.175f, 0.195f) * (1f - PxMath.Seg(u, 0.260f, 0.360f));
            if (sm > 0.01f)
                PxStick.Smear(p, u, 0.075f, 3, 0.50f, uu => DrawFigureLayer(p, uu, 0.9f * sm, heat * 0.85f + 0.12f, shx, shy));

            // 4) 主体骨架
            if (alpha > 0.01f) DrawFigureLayer(p, u, alpha, heat, shx, shy);

            // 5) 风锋：连续向右上微倾的亮带，中线暖白、两侧橙红
            if (env > 0.01f)
                DrawFront(p, FrontX(t), env);

            // 6) 命中定格白闪（冲击点：摆袖出手的手侧）
            PxStick.Impact(p, 10f + shx, -20f + shy, t, ImpactAt, 18f, 0.75f, _hot[0], _hot[2],
                _hot[1], _seed + 31, 9, 0.22f);

            // 7) 横扩冲击波环：贴地椭圆环 OutCubic 外扩 + 一道延迟残环
            DrawShockRing(p, t, shx, shy);

            // 8) 火星与尘屑：被风卷起向右抛，慢半拍
            PxStick.Sparks(p, -4f, -8f, t, ImpactAt, 0.80f, 22, -2.70f, -0.50f, 40f, 95f, 170f,
                _seed + 41, _spark, 1f, 1.3f, 0f);
            PxStick.Shards(p, -8f, -6f, t - ImpactAt, 9, -2.50f, -0.80f, 28f, 60f, 250f,
                _seed + 51, 1.7f, _hot[5], _hot[6], 1f, 1f, 0f, 0.60f);
        }

        /// <summary>画一层骨架（heat 定色：炭灰 → 暗红 → 橙 → 白热）。</summary>
        private void DrawFigureLayer(PxPainter p, float u, float alpha, float heat, float shx, float shy)
        {
            PxStick.Figure pose = PxStick.SamplePose(u, PoseKeys);
            pose.Hx += shx;
            pose.Hy += shy;
            uint body = HeatColor(heat);
            uint core = heat > 0.45f ? (heat > 0.82f ? _hot[0] : _hot[1]) : 0u;
            PxStick.DrawFigure(p, pose, body, core, alpha, 2);
            if (heat > 0.50f)
                p.Glow(pose.Hx, pose.Hy - 6f * pose.Scale, 12f * pose.Scale, _hot[2], 0.20f * alpha);
        }

        /// <summary>臂缘风丝：1px 短线，长 3–7px，随风向后拖并微弯。</summary>
        private void DrawFilaments(PxPainter p, float front, float env)
        {
            for (int i = 0; i < 10; i++)
            {
                float behind = 0.15f + 0.75f * PxStick.H(_seed, i, 1);
                float x = Math.Max(XMin, Math.Min(XMax, front - Band * behind));
                float y = ArmY(i % 3, behind, x);
                float k = env * (0.60f - 0.30f * behind);
                if (k <= 0.05f) continue;
                float len = 3f + 4f * PxStick.H(_seed, i, 2);
                float bend = 1.5f * PxStick.HS(_seed, i, 3);
                float x0 = x - len;
                float y0 = y + 1.2f + bend * 0.4f;
                p.Line(x0, y0, x, y, _hot[2], 0.55f * k);
                p.Line(x0, y0, x0 + len * 0.5f, (y0 + y) * 0.5f, _hot[3], 0.35f * k);
            }
        }

        /// <summary>锋面：微倾 18° 的斜立亮带，中线暖白、两侧橙红。</summary>
        private void DrawFront(PxPainter p, float front, float env)
        {
            const float Tilt = 0.325f; // tan(18°)
            const float Half = 2.4f;
            float xTop = front - (-Half) * Tilt;
            float yTop = CY - Half;
            float xBot = front - Half * Tilt;
            float yBot = CY + Half;

            p.Line(xTop - 1.2f, yTop, xBot - 1.2f, yBot, _hot[3], 0.65f * env);
            p.Line(xTop + 1.2f, yTop, xBot + 1.2f, yBot, _hot[3], 0.55f * env);
            p.Line(xTop, yTop, xBot, yBot, _hot[1], 0.95f * env);
            p.Line(xTop - 0.6f, yTop, xBot - 0.6f, yBot, _hot[2], 0.70f * env);
            p.Glow(front, CY, 9f, _hot[2], 0.28f * env);
        }

        /// <summary>横扩冲击波：贴地椭圆环 OutCubic 外扩 + 延迟残环 + 贴地放射短丝。</summary>
        private void DrawShockRing(PxPainter p, float t, float shx, float shy)
        {
            float age = t - ImpactAt;
            if (age < 0f) return;
            float q = PxMath.Seg(age, 0f, 0.52f);
            if (q >= 1f) return;
            float e = PxMath.OutCubic(q);
            float rx = 10f + 24f * e;
            float ry = rx * 0.30f;
            float a = (float)Math.Pow(1f - q, 1.25f);
            float cx = 10f + shx, cy = -20f + shy;

            uint c1 = q < 0.35f ? _hot[0] : q < 0.65f ? _hot[1] : _hot[3];
            PxStick.Ring(p, cx, cy, rx, ry, 4.5f - 3.0f * q, c1, a, 0f, 0f, 0);

            float q2 = PxMath.Seg(age - 0.07f, 0f, 0.52f);
            if (q2 > 0f && q2 < 1f)
            {
                float e2 = PxMath.OutCubic(q2);
                float rx2 = 10f + 24f * e2;
                PxStick.Ring(p, cx, cy, rx2, rx2 * 0.30f, 2.2f - 1.0f * q2, _hot[3],
                    0.55f * (float)Math.Pow(1f - q2, 1.4f), 0.18f, 0.08f, 0);
            }

            if (q < 0.5f)
                PxStick.Rays(p, cx, cy, rx * 0.92f, rx * 1.10f + 8f, 10, -0.35f, 0.35f,
                    _seed + 5, _hot[2], 0.8f * (1f - q * 2f), 0.30f, 0.35f);
        }
    }
}
