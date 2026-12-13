using System;
using System.Collections.Generic;

// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez）。
namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 燎刃专属特效「月牙刃 · 余温线」：一根月牙刃是本条的视觉主体，余温线只是它的锋口。
    /// 单类四阶段——出刃(0–0.08s) / 挥出(0.08–0.26s) / 算账(0.26–0.40s) / 余温(0.40–1.2s)。
    /// 不叠任何现成特效、不出粒子云、不做大爆闪；配色四档：冷白 #FFFFFF / 亮橙 #FF7A2A / 暗红 #8F2B10 / 炭黑 #1A1010。
    /// 160×160、1.2s、30fps 共 36 帧；全像素取整对齐，无半像素、无抗锯齿、无渐变；每帧只画当前阶段图元。
    /// </summary>
    public sealed class PxTechLiaoren : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-liaoren", "燎刃·月牙刃", 160, 160, 80, 80, 1.2f, 30, "ground");

        private static readonly uint White = PxColor.Hex("#FFFFFF");
        private static readonly uint Orange = PxColor.Hex("#FF7A2A");
        private static readonly uint Ember = PxColor.Hex("#8F2B10");
        private static readonly uint Coal = PxColor.Hex("#1A1010");

        // 阶段时间锚（秒）。渲染第 i 帧的 _t ≈ (i+1)/fps。
        private const float BladeEnd = 0.08f;   // 出刃
        private const float SwingEnd = 0.26f;   // 挥出
        private const float ScrewEnd = 0.40f;   // 算账
        private const float SwingSpan = 0.176f; // 挥出实际扫完的跨度
        private const float ScrewSpan = 0.107f; // 螺旋在阶段三末帧前拧满

        // ---- 阶段一：刀身（局部坐标，原点画布中心）
        private const float Gx = -36f, Gy = 38f;      // 握把
        private const float BladeDx = 0.63f, BladeDy = -0.77f; // 刃指向（指向月牙起点）

        // ---- 阶段二：月牙（以弧心 + 半径描述，前端为生长点）
        private const float ArcX = 16f, ArcY = 34f, ArcR = 40f;
        private const float Phi0 = -2.7925f;          // -160°
        private const float SweepA = 2.6180f;         // 150°
        private const float BodyW = 12.5f;            // 弧中部最宽（含 2px 锋口）

        // ---- 阶段三：接触点（月牙向此收拢，螺旋在此拧成）
        private const float Cx = 48f, Cy = 22f;
        private const float SpiralTurns = 2.5f;
        private const float SpiralB = 0.75f;

        // 余温阶段落点（地面 4 个 2px 暗红点，确定性位置）。
        private static readonly int[,] Embers =
        {
            { 48, 34 }, { 38, 42 }, { 58, 28 }, { 28, 40 }
        };

        private float _t;

        public PxTechLiaoren() { }

        public void Update(float dt)
        {
            _t += dt;
            if (_t > Meta.Duration) _t = Meta.Duration;
        }

        public void DrawBack(PxPainter p) { }

        public void Draw(PxPainter p)
        {
            if (_t < BladeEnd) DrawBlade(p);
            else if (_t < SwingEnd) DrawSwing(p);
            else if (_t < ScrewEnd) DrawScrew(p);
            else DrawEmbers(p);
        }

        // ================= 阶段一：出刃 =================
        // 一把刀：锋口 2px 亮橙 + 刃脊 1px 亮橙夹住暗红刃身，刃身从护格 6px 收到刃尖 0；
        // 刃根 1px 短柄 + 2px 护格缺口 + 2×2 柄头。长度 9→24px。
        private void DrawBlade(PxPainter p)
        {
            float u = PxMath.Clamp(_t / BladeEnd);
            float len = PxMath.Lerp(9f, 24f, u);

            float nx = -BladeDy, ny = BladeDx; // 刃身法向（指向刃背）

            // 在刃坐标系里做实体填充：i 沿刃、k 跨刃，逐像素判定，保证整块实心不出洞。
            for (int py = 6; py <= 52; py++)
            {
                for (int px = -48; px <= 12; px++)
                {
                    float rx = px - Gx, ry = py - Gy;
                    float i = rx * BladeDx + ry * BladeDy;
                    float k = rx * nx + ry * ny;

                    if (i < -9.5f || i > len + 0.4f) continue;

                    if (i < -2f)
                    {
                        // 柄头 2px + 短柄 1px
                        if (i < -8f) { if (Math.Abs(k) < 1.1f) p.Px(px, py, Ember); }
                        else if (Math.Abs(k) < 0.6f) p.Px(px, py, Orange);
                        continue;
                    }
                    if (i < 0f) continue; // 护格缺口 2px

                    float t = i / len;
                    float back = 6f * (1f - t * t); // 护格 6px → 刃尖 0
                    if (k > 2.2f || k < -back - 0.5f) continue;

                    bool rim = k >= 0.6f || k <= -back + 0.6f;
                    p.Px(px, py, rim ? Orange : Ember);
                }
            }
        }

        // ================= 阶段二：挥出 =================
        // 刃扫成月牙带：外缘 2px 锋口、内缘暗红带（前端 0 宽 → 中部约 11px → 尾端 1px）；
        // 领先端 2px 白芯亮 2 帧；外缘再贴一条 1px 余温线，滞后一帧。
        private void DrawSwing(PxPainter p)
        {
            float progress = PxMath.Clamp((_t - BladeEnd) / SwingSpan);
            DrawCrescent(p, progress, 0f, 0.7f);

            // 领先端白芯：2px，只亮 2 帧
            int frame = (int)Math.Round(_t * Meta.Fps);
            if (frame == 3 || frame == 4)
            {
                float front = Phi0 + SweepA * progress;
                int tx = (int)Math.Round(ArcX + ArcR * (float)Math.Cos(front));
                int ty = (int)Math.Round(ArcY + ArcR * (float)Math.Sin(front));
                Plot(p, tx, ty, White);
                Plot(p, tx + 1, ty, White);
            }
        }

        // ================= 阶段三：算账 =================
        // 月牙整体向接触点收拢（连续形变，不断档），末帧收成 2.5 圈螺旋 + 2×2 白芯亮一帧。
        private void DrawScrew(PxPainter p)
        {
            float k = PxMath.Clamp((_t - SwingEnd) / ScrewSpan);
            float ease = PxMath.OutCubic(k);

            // 月牙：先补完扫满，再随 k 收缩；收缩比例 1 → 0.15。
            float progress = PxMath.Clamp((_t - BladeEnd) / SwingSpan);
            DrawCrescent(p, Math.Max(progress, 0.93f), ease, 0.7f * (1f - ease));

            // 螺旋：与收缩同步从中心长出，末帧 2.5 圈，线径 2px。
            float thetaMax = SpiralTurns * PxMath.TAU * ease;
            for (float th = 0f; th <= thetaMax; th += 0.12f)
            {
                float r = SpiralB * th;
                float sx = Cx + r * (float)Math.Cos(th);
                float sy = Cy + r * (float)Math.Sin(th);
                Plot(p, sx, sy, Orange);
                Plot(p, sx + 1, sy, Orange);
            }

            // 白芯：仅一帧，2×2 共 4px，只占螺旋中心。
            if ((int)Math.Round(_t * Meta.Fps) == 10) Block(p, (int)Cx, (int)Cy, White);
        }

        // ================= 阶段四：余温 =================
        private void DrawEmbers(PxPainter p)
        {
            int frame = (int)Math.Round(_t * Meta.Fps);
            if (frame >= Meta.Fps * Meta.Duration - 1) return;

            bool on = ((frame - 11) / 4) % 2 == 0;
            uint c = on ? Ember : Coal;
            for (int i = 0; i < Embers.GetLength(0); i++)
                Block(p, Embers[i, 0], Embers[i, 1], c);
        }

        // ================= 月牙带 =================

        /// <summary>画月牙带。progress 为扫出的弧长比例，shrink 为向接触点的收缩比例（0 = 不缩）。</summary>
        private static void DrawCrescent(PxPainter p, float progress, float shrink, float trailA)
        {
            if (progress <= 0.001f) return;

            float front = Phi0 + SweepA * progress;
            float s = 1f - 0.85f * shrink;

            var body = new HashSet<int>();
            var edge = new HashSet<int>();

            // 沿弧的法向（径向）逐条填充：内缘跟弧走，边缘干净，不会锯齿成串。
            for (float a = Phi0; a <= front + 1e-4f; a += 0.006f)
            {
                float u = (front - a) / SweepA; // 0 = 生长前端，越大越靠尾
                float w = Width(u);
                float ca = (float)Math.Cos(a), sa = (float)Math.Sin(a);

                for (float rn = ArcR; rn >= ArcR - w - 1e-3f; rn -= 0.5f)
                {
                    float xr = ArcX + ca * rn, yr = ArcY + sa * rn;
                    int px = (int)Math.Round(Cx + (xr - Cx) * s);
                    int py = (int)Math.Round(Cy + (yr - Cy) * s);
                    int key = (px + 128) * 512 + (py + 128);

                    if (rn > ArcR - 2f) { edge.Add(key); continue; }
                    if (Notch(u, rn - (ArcR - w))) continue;
                    body.Add(key);
                }
            }

            foreach (int key in body) p.Px((key / 512) - 128, (key % 512) - 128, Ember);
            foreach (int key in edge) p.Px((key / 512) - 128, (key % 512) - 128, Orange);

            // 余温线：贴着锋口外 1px 走，只覆盖滞后一帧的旧段，1px 亮橙 α0.7。
            if (trailA > 0.02f)
            {
                float trailFront = Math.Min(front, Phi0 + SweepA * (progress - 0.19f));
                for (float a = Phi0; a <= trailFront; a += 0.02f)
                {
                    float tx = ArcX + (ArcR + 1f) * (float)Math.Cos(a);
                    float ty = ArcY + (ArcR + 1f) * (float)Math.Sin(a);
                    int px = (int)Math.Round(Cx + (tx - Cx) * s);
                    int py = (int)Math.Round(Cy + (ty - Cy) * s);
                    p.Dot(px, py, Orange, trailA);
                }
            }
        }

        /// <summary>带宽：前端 0.6px → 弧中部 BodyW → 尾端 1px。</summary>
        private static float Width(float u)
        {
            if (u <= 0f) return 0.6f;
            if (u >= 1f) return 1f;
            if (u < 0.5f) return 0.6f + (BodyW - 0.6f) * Smooth(u / 0.5f);
            float v = (u - 0.5f) / 0.5f;
            return BodyW - (BodyW - 1f) * (float)Math.Pow(v, 1.5f);
        }

        /// <summary>内缘烧穿缺口：固定三处，宽约 1–2px，不做均匀分布。</summary>
        private static bool Notch(float u, float dFromInner)
        {
            if (dFromInner > 1.7f) return false;
            return Math.Abs(u - 0.42f) < 0.030f
                || Math.Abs(u - 0.66f) < 0.026f
                || Math.Abs(u - 0.84f) < 0.022f;
        }

        // ================= 笔触工具 =================

        private static float Smooth(float x)
        {
            if (x < 0f) x = 0f;
            if (x > 1f) x = 1f;
            return x * x * (3f - 2f * x);
        }

        /// <summary>像素键（px/py 打包成整数，便于去重）。</summary>
        private static int Key(float x, float y)
        {
            return ((int)Math.Round(x) + 128) * 512 + ((int)Math.Round(y) + 128);
        }

        /// <summary>落点取整后写单像素，杜绝半像素。</summary>
        private static void Plot(PxPainter p, float x, float y, uint c)
        {
            p.Px((int)Math.Round(x), (int)Math.Round(y), c);
        }

        /// <summary>2×2 实心小块（余温点 / 白芯）。</summary>
        private static void Block(PxPainter p, int x, int y, uint c)
        {
            p.Px(x, y, c);
            p.Px(x + 1, y, c);
            p.Px(x, y + 1, c);
            p.Px(x + 1, y + 1, c);
        }
    }
}
