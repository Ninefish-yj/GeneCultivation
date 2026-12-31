using System;
using Code.Combat.Fx.BigFx;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 整屏长时跨格轨迹（雷系「麻索·缠筋」母题放大）瓦片画家：纯 C#，无 UnityEngine。
    /// 每个瓦片都按 plan 局部坐标整条重画，越界由 <see cref="PxPainter"/> 自动裁剪；
    /// 画法与 <see cref="TrailPlan"/> 的纯逻辑口径（包络、节点环半径、脉冲弧长）一一对应。
    /// 像素口径：主干走 <see cref="PxTechThunder.Bolt"/> 分叉电弧，支脉走 <see cref="PxLightningLib.Crackle"/>
    /// 断续细弧；节点环由锯齿电弧首尾相接围成；脉冲颗粒为 1–3px 硬像素火花，不做平滑光团。
    /// 禁用图元：不调用 p.Disc / p.Circle / p.Ellipse / p.BlendPx。
    /// 坐标口径：plan 坐标为整条链的局部坐标，画家先减去瓦片原点换算到本瓦片帧坐标。
    /// </summary>
    public static class PxLongTrailPainter
    {
        // 雷系：白芯 + 紫晕（Volt 深紫影 → 电蓝 → 冰白）
        private static uint[] VoltRamp { get { return PxTechThunder.Volt; } }

        // 火系：白黄芯 + 橙红晕（PxParticles.FireRamp 热度阶，hot-first 9 阶）
        private static uint[] FireRamp { get { return PxParticles.FireRamp; } }

        // 水系：白沫高光 + 蓝体（PxWaterLib.WaterRamp 8 阶）
        private static uint[] WaterRamp { get { return PxWaterLib.WaterRamp(); } }

        private static uint[] RampFor(BigFxElement pElement)
        {
            switch (pElement)
            {
                case BigFxElement.Fire: return FireRamp;
                case BigFxElement.Water: return WaterRamp;
                default: return VoltRamp;
            }
        }

        /// <summary>
        /// 画一块瓦片。p 为已 Reset 的 256×160 帧画家（Ox=Oy=0）；plan 局部坐标 y 向下。
        /// </summary>
        public static void PaintTile(PxPainter p, TrailPlan plan, int col, int row, float t)
        {
            if (p == null || plan == null || plan.NodeCount < TrailPlan.MinNodes) return;
            float env = TrailPlan.Envelope(t, plan.DurationSeconds);
            if (env <= 0.004f) return;

            // plan 局部坐标 → 本瓦片帧坐标：减去瓦片网格原点。
            float originX = plan.GridLeft + col * TiledFxGeometry.TileW;
            float originY = plan.GridTop + row * TiledFxGeometry.TileH;
            p.Place(0f, 0f);
            p.Fade = env;

            uint[] ramp = RampFor(plan.Element);
            int frame = (int)Math.Floor(t * 12f);

            // 沿节点分段：主干分叉电弧（白芯+紫晕分层），段内叠 1–3 条断续支脉。
            // 目标连锁（plan.Chained）时按 SegmentRamp 逐跳点亮：未到的段不画，刚点亮的段 0.12s 爬升。
            for (int i = 0; i < plan.NodeCount - 1; i++)
            {
                float segRamp = plan.Chained ? plan.SegmentRamp(t, i) : (plan.SegmentLit(t, i) ? 1f : 0f);
                if (segRamp <= 0.01f) continue;
                float segEnv = env * segRamp;

                float ax = plan.NodeX[i] - originX;
                float ay = plan.NodeY[i] - originY;
                float bx = plan.NodeX[i + 1] - originX;
                float by = plan.NodeY[i + 1] - originY;

                var segRng = PxLightningLib.RngOf(plan.Seed, i, frame, 17);
                PxTechThunder.Bolt(p, segRng, ax, ay, bx, by,
                    segEnv * 0.85f, 0.28f, 1f, i == 0);

                // 索链链节（仿缠筋母题）：每段缀 2–3 个亮节，白蓝芯交替。
                int links = segRng.Int(2, 3);
                for (int j = 1; j <= links; j++)
                {
                    float q = j / (float)(links + 1);
                    float lx = ax + (bx - ax) * q;
                    float ly = ay + (by - ay) * q;
                    p.Dot(lx, ly, ramp[5], segEnv * 0.75f);
                    if (segRng.Chance(0.35f)) p.Dot(lx, ly, ramp[7], segEnv * 0.8f);
                }

                PaintSegmentForks(p, plan.Element, ramp, ax, ay, bx, by,
                    plan.Seed, i, frame, segEnv);

                // 逐跳传导：每段点亮瞬间在段尾节点处补一次短促电弧爆裂（串跳的「接上」节拍）。
                if (plan.Chained && segRamp < 0.999f)
                {
                    var hopRng = PxLightningLib.RngOf(plan.Seed, i, frame, 5);
                    PxTechThunder.HitBurst(p, hopRng, t, bx, by,
                        TrailPlan.NodeRingRadiusPx(t, plan.DurationSeconds) * 0.7f, segEnv * 0.9f, 0.85f);
                }
            }

            // 节点电环：锯齿电弧围成，半径随包络外扩；节点处短促爆裂。未点亮的跳节点不画（目标连锁按序接通）。
            for (int i = 0; i < plan.NodeCount; i++)
            {
                if (!plan.NodeActive(t, i)) continue;
                float nodeRamp = i <= 0 ? 1f : (plan.Chained ? plan.SegmentRamp(t, i - 1) : 1f);
                float nodeEnv = env * (0.45f + 0.55f * nodeRamp);
                float nx = plan.NodeX[i] - originX;
                float ny = plan.NodeY[i] - originY;
                float ringR = TrailPlan.NodeRingRadiusPx(t, plan.DurationSeconds);
                PaintJaggedRing(p, ramp, plan.Element, nx, ny, ringR, nodeEnv, plan.Seed, i, frame);

                // 节点爆裂按帧闪烁：仅在哈希拍格亮时出 HitBurst，避免每帧常驻一团白闪。
                var burstRng = PxLightningLib.RngOf(plan.Seed, i, frame, 5);
                if (burstRng.Chance(0.45f))
                    PxTechThunder.HitBurst(p, burstRng, t, nx, ny, ringR * 0.55f, nodeEnv * 0.7f, 0.85f);
            }

            // 沿线推进的电荷脉冲：只在已点亮段上游走（目标连锁时随链接通逐段延长）；硬像素火花颗粒，不做平滑光团。
            PaintPulse(p, plan, ramp, originX, originY, env, frame, t);
        }

        /// <summary>段内支脉：1–3 条 6–18px 短分叉电弧；火系挑火舌、水系撒白沫点。</summary>
        private static void PaintSegmentForks(PxPainter p, BigFxElement element, uint[] ramp,
            float ax, float ay, float bx, float by, int seed, int seg, int frame, float env)
        {
            var rng = PxLightningLib.RngOf(seed, seg, frame, 91);
            float dx = bx - ax, dy = by - ay;
            float len = (float)Math.Sqrt(dx * dx + dy * dy);
            if (len < 8f) return;

            if (element == BigFxElement.Fire)
            {
                // 火舌：沿段挑 2–3 道锯齿短舌向上（y 负方向），白黄尖、橙红晕。
                int tongues = rng.Int(2, 3);
                for (int k = 0; k < tongues; k++)
                {
                    float u = rng.Next();
                    float fx = ax + dx * u, fy = ay + dy * u;
                    float tongue = rng.Range(4f, 9f);
                    var tongueBolt = PxLightningLib.Zigzag(rng, fx, fy,
                        fx + rng.Range(-3f, 3f), fy - tongue, 0.4f, 0f, 0.5f);
                    PxLightningLib.Crackle(p, tongueBolt, env * 0.55f, FireRamp, 0.20f, env);
                }
                return;
            }

            if (element == BigFxElement.Water)
            {
                // 白沫：沿线两侧撒 1–2px 亮点，靠段中前段更密。
                int ticks = Math.Max(1, (int)(len / 26f));
                for (int k = 0; k < ticks; k++)
                {
                    float u = (k + 0.5f) / ticks;
                    float x = ax + dx * u, y = ay + dy * u;
                    if (!rng.Chance(0.55f)) continue;
                    float off = rng.Range(-2.5f, 2.5f);
                    p.Dot(x + off, y + off * 0.4f, ramp[6], env * 0.9f);
                    if (rng.Chance(0.35f)) p.Dot(x - off, y, ramp[7], env * 0.8f);
                }
                return;
            }

            // 雷系：段内 1–3 条断续分叉细弧（Volt 或 Plasma 火花色）。
            int forks = rng.Int(1, 3);
            for (int k = 0; k < forks; k++)
            {
                float u = rng.Next();
                float fx = ax + dx * u, fy = ay + dy * u;
                float ang = rng.Range(0f, PxMath.TAU);
                float flen = rng.Range(6f, 18f);
                var fork = PxLightningLib.Zigzag(rng, fx, fy,
                    fx + (float)Math.Cos(ang) * flen, fy + (float)Math.Sin(ang) * flen,
                    0.38f, 0f, 0.5f);
                // Crackle 按 8 阶色板取色，支脉统一走本系 8 阶 ramp（Plasma 仅 4 阶，不进 Crackle）。
                PxLightningLib.Crackle(p, fork, env * 0.5f, ramp, 0.20f, env);
            }
        }

        /// <summary>
        /// 节点电环：8 段锯齿电弧首尾相接围成一圈（不用平滑圆环/圆盘）；
        /// 内圈白芯小电点，外圈深紫/深色细晕。
        /// </summary>
        private static void PaintJaggedRing(PxPainter p, uint[] ramp, BigFxElement element,
            float nx, float ny, float ringR, float env, int seed, int node, int frame)
        {
            if (ringR < 1.5f)
            {
                p.Dot(nx, ny, ramp[7], env);
                return;
            }

            const int arcs = 8;
            for (int k = 0; k < arcs; k++)
            {
                float a0 = PxMath.TAU * k / arcs;
                float a1 = PxMath.TAU * (k + 1) / arcs;
                var rng = PxLightningLib.RngOf(seed, node, frame, k + 31);
                float jitter = rng.Range(-1.5f, 1.5f);
                float x0 = nx + (float)Math.Cos(a0) * ringR;
                float y0 = ny + (float)Math.Sin(a0) * ringR;
                float x1 = nx + (float)Math.Cos(a1) * ringR;
                float y1 = ny + (float)Math.Sin(a1) * ringR;
                var arc = PxLightningLib.Zigzag(rng, x0, y0, x1, y1, 0.30f, 0f, 0.6f);
                PxLightningLib.Crackle(p, arc, env * 0.85f, ramp, 0.18f, env);
            }

            // 外圈细晕：半径略大一圈的断续暗弧。
            for (int k = 0; k < arcs; k += 2)
            {
                float a0 = PxMath.TAU * k / arcs;
                float a1 = PxMath.TAU * (k + 1) / arcs;
                float rx = ringR + 2.5f;
                var halo = PxLightningLib.Zigzag(
                    PxLightningLib.RngOf(seed, node, frame, k + 57),
                    nx + (float)Math.Cos(a0) * rx, ny + (float)Math.Sin(a0) * rx,
                    nx + (float)Math.Cos(a1) * rx, ny + (float)Math.Sin(a1) * rx,
                    0.30f, 0f, 0.5f);
                PxLightningLib.Crackle(p, halo, env * 0.30f, ramp, 0.10f, env);
            }

            // 内圈白芯小电点 + 十字加固。
            p.Dot(nx, ny, ramp[7], env);
            p.Dot(nx - 1, ny, ramp[6], env * 0.8f);
            p.Dot(nx + 1, ny, ramp[6], env * 0.8f);
            p.Dot(nx, ny - 1, ramp[6], env * 0.8f);
            p.Dot(nx, ny + 1, ramp[6], env * 0.8f);
        }

        /// <summary>
        /// 沿线推进的电荷脉冲：按弧长取点，落 1–3px 硬火花（带 1–2px 尾迹），前后各一段短弧。
        /// </summary>
        private static void PaintPulse(PxPainter p, TrailPlan plan, uint[] ramp,
            float originX, float originY, float env, int frame, float t)
        {
            float litLen = plan.Chained ? plan.LitArcLengthPx(t) : plan.LengthPx;
            if (litLen <= 1f) return;
            float arc = TrailPlan.PulseArcPx(t, litLen);
            if (!plan.PointAt(arc, out float px, out float py)) return;

            plan.PointAt(Math.Min(litLen, arc + 14f), out float fx, out float fy);
            plan.PointAt(Math.Max(0f, arc - 14f), out float bx, out float by);
            px -= originX; py -= originY;
            fx -= originX; fy -= originY;
            bx -= originX; by -= originY;

            // 前后短弧：细 1px 折线感，白芯。
            p.Line(bx, by, px, py, ramp[6], env);
            p.Line(px, py, fx, fy, ramp[6], env);

            // 硬像素火花：每帧哈希出 2–3 颗，尾迹沿速度反方向，头为亮白/冰白。
            var pr = PxLightningLib.RngOf(plan.Seed, 77, frame, 12);
            int sparks = pr.Int(2, 3);
            for (int k = 0; k < sparks; k++)
            {
                float sx = px + pr.Range(-3f, 3f);
                float sy = py + pr.Range(-3f, 3f);
                float ang = pr.Range(0f, PxMath.TAU);
                float tail = pr.Range(1.5f, 3.5f);
                float tx = sx - (float)Math.Cos(ang) * tail;
                float ty = sy - (float)Math.Sin(ang) * tail;
                p.Line(tx, ty, sx, sy, ramp[5], env * 0.7f);
                p.Dot(sx, sy, ramp[7], env);
            }
        }
    }
}
