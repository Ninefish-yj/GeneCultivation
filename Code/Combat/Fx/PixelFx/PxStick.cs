using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 九律技巧/领域重做 · 火柴人逐帧手绘动作风共用动作库（纯 PxPainter，无 UnityEngine 依赖）。
    /// 动作公式：预备（蓄势/收势/预兆）→ 发力（2~3 帧内大姿态变化）→ 定格/撞击（hold 2~4 帧 + 白闪/高对比冲击帧）
    /// → 缓冲回弹（过冲再回稳）→ 余韵消散。
    /// 提供：关键姿态轨道（Key/Key2/SamplePose）、包络（Pulse/Hit）、多段残影（Smear）、
    /// 冲击定格（Impact/Burst）、放射线与速度线（Rays/SpeedLines）、冲击波环（Ring）、
    /// 月牙弧刃（Crescent/Arc）、抛体碎片与火星（Shards/Shard/Sparks）、震屏（Shake）、火柴人骨架（DrawFigure/Seg）。
    /// 所有随机均为确定性哈希（H），同参数逐帧可复现。
    /// </summary>
    internal static class PxStick
    {
        public const float Tau = PxMath.TAU;
        public const float Deg = (float)(Math.PI / 180.0);

        /// <summary>无分配确定性哈希 [0,1)。</summary>
        public static float H(int a, int b, int c = 0)
        {
            unchecked
            {
                uint h = 0x9e3779b9u;
                h = (h ^ (uint)a) * 0x85ebca6bu; h ^= h >> 13; h *= 0xc2b2ae35u; h ^= h >> 16;
                h = (h ^ (uint)b) * 0x85ebca6bu; h ^= h >> 13; h *= 0xc2b2ae35u; h ^= h >> 16;
                h = (h ^ (uint)c) * 0x85ebca6bu; h ^= h >> 13; h *= 0xc2b2ae35u; h ^= h >> 16;
                return h / 4294967296f;
            }
        }

        /// <summary>带符号确定性抖动 [-1,1]。</summary>
        public static float HS(int a, int b, int c = 0) { return H(a, b, c) * 2f - 1f; }

        // ============ 1. 缓动与关键姿态轨道 ============

        public enum Ease
        {
            /// <summary>匀速。</summary>
            Lin,
            /// <summary>慢起（蓄）。</summary>
            In,
            /// <summary>快起慢收（发力/落地）。</summary>
            Out,
            /// <summary>两头缓（默认关键姿态插值）。</summary>
            InOut,
            /// <summary>极快出（2~3 帧大姿态变化）。</summary>
            Snap,
            /// <summary>过冲回弹。</summary>
            OutBack,
            /// <summary>回缩过冲。</summary>
            InBack
        }

        public static float EaseT(Ease e, float t)
        {
            t = PxMath.Clamp(t);
            switch (e)
            {
                case Ease.Lin: return t;
                case Ease.In: return t * t;
                case Ease.Out: return 1f - (1f - t) * (1f - t);
                case Ease.Snap: { float k = 1f - t; return 1f - k * k * k * k; }
                case Ease.OutBack: return PxMath.OutBack(t);
                case Ease.InBack: return PxMath.InBack(t);
                default: return t * t * (3f - 2f * t);
            }
        }

        /// <summary>关键值轨道：kv = {u0,v0,u1,v1,...}（u 递增，通常在 0..1），段内按 ease 插值，两端夹紧。</summary>
        public static float Key(float u, Ease e, float[] kv)
        {
            if (kv == null || kv.Length < 2) return 0f;
            int n = kv.Length >> 1;
            if (u <= kv[0]) return kv[1];
            if (u >= kv[(n - 1) * 2]) return kv[(n - 1) * 2 + 1];
            for (int i = 1; i < n; i++)
            {
                float u1 = kv[i * 2];
                if (u > u1) continue;
                float u0 = kv[(i - 1) * 2], v0 = kv[(i - 1) * 2 + 1], v1 = kv[i * 2 + 1];
                float span = u1 - u0;
                float t = span > 1e-6f ? (u - u0) / span : 1f;
                return v0 + (v1 - v0) * EaseT(e, t);
            }
            return kv[(n - 1) * 2 + 1];
        }

        /// <summary>默认缓（InOut）关键值轨道。</summary>
        public static float Key(float u, float[] kv) { return Key(u, Ease.InOut, kv); }

        /// <summary>二维关键轨道：kv = {u0,x0,y0,u1,x1,y1,...}。</summary>
        public static void Key2(float u, float[] kv, out float x, out float y)
        {
            x = 0f; y = 0f;
            if (kv == null || kv.Length < 3) return;
            int n = kv.Length / 3;
            if (u <= kv[0]) { x = kv[1]; y = kv[2]; return; }
            if (u >= kv[(n - 1) * 3]) { x = kv[(n - 1) * 3 + 1]; y = kv[(n - 1) * 3 + 2]; return; }
            for (int i = 1; i < n; i++)
            {
                float u1 = kv[i * 3];
                if (u > u1) continue;
                float u0 = kv[(i - 1) * 3];
                float span = u1 - u0;
                float t = span > 1e-6f ? EaseT(Ease.InOut, (u - u0) / span) : 1f;
                x = PxMath.Lerp(kv[(i - 1) * 3 + 1], kv[i * 3 + 1], t);
                y = PxMath.Lerp(kv[(i - 1) * 3 + 2], kv[i * 3 + 2], t);
                return;
            }
        }

        // ============ 2. 包络（拍点） ============

        /// <summary>脉冲：t0 起 rise 秒 0→1，hold 秒保持 1，fall 秒 1→0，其余 0。</summary>
        public static float Pulse(float t, float t0, float rise, float hold, float fall)
        {
            float a = t - t0;
            if (a <= 0f) return 0f;
            if (a < rise) return EaseT(Ease.Out, a / rise);
            a -= rise;
            if (a < hold) return 1f;
            a -= hold;
            if (a < fall) return 1f - PxMath.Smooth(0f, 1f, a / fall);
            return 0f;
        }

        /// <summary>命中拍：t0 起 rise 秒冲上 1（默认 1 帧 0.033s），随后按 decay 秒指数衰减。</summary>
        public static float Hit(float t, float t0, float rise, float decay)
        {
            float a = t - t0;
            if (a <= 0f) return 0f;
            if (a < rise) return EaseT(Ease.Out, a / rise);
            return (float)Math.Exp(-(a - rise) / Math.Max(1e-3f, decay));
        }

        /// <summary>拍格随机：每 fps 秒重掷一次（逐帧手绘的抖动/火花闪烁，不做平滑）。</summary>
        public static float StepRand(float t, float fps, int seed, int salt = 0)
        {
            int f = (int)Math.Floor(t * fps);
            return H(seed, f, salt);
        }

        // ============ 3. 淡层与多段残影（smear） ============

        /// <summary>在当前 Fade 上乘 k 执行 draw（画半透明残影/淡层），结束后恢复。</summary>
        public static void Fade(PxPainter p, float k, Action draw)
        {
            float f = p.Fade;
            p.Fade = f * k;
            draw();
            p.Fade = f;
        }

        /// <summary>
        /// 多段残影：按 u - span*i/n（从远到近）调用 drawPrev，p.Fade 依次乘 fadePow^i（最近一层 fadePow^1）；
        /// 调用结束后恢复 Fade。典型 n=3、span=0.07、fadePow=0.55（同一形状 3 个错位半透明拖影）。
        /// </summary>
        public static void Smear(PxPainter p, float u, float span, int n, float fadePow, Action<float> drawPrev)
        {
            if (n <= 0) return;
            float f = p.Fade;
            for (int i = n; i >= 1; i--)
            {
                float k = (float)Math.Pow(fadePow, i);
                p.Fade = f * k;
                drawPrev(u - span * i / n);
            }
            p.Fade = f;
        }

        // ============ 4. 冲击波环 ============

        /// <summary>
        /// 椭圆环（像素点铺边）：(cx,cy) 中心，rx/ry 半径，thick 环厚（像素，≥1），
        /// dash 断线周期（0=实线，>0 每 dash 弧度亮一段），rot 旋转，half=1 只画近半（sin>0）、-1 只画远半、0 全环。
        /// </summary>
        public static void Ring(PxPainter p, float cx, float cy, float rx, float ry, float thick, uint col, float a,
            float dash = 0f, float rot = 0f, int half = 0)
        {
            if (rx < 0.6f || ry < 0.4f || a <= 0.01f) return;
            int n = Math.Max(48, (int)(Math.Max(rx, ry) * 4.5f));
            float ratio = ry / Math.Max(1f, rx);
            for (int i = 0; i < n; i++)
            {
                float ang = Tau * i / n + rot;
                if (dash > 0f && PxMath.Fract(ang / (dash * Tau)) > 0.55f) continue;
                float sn = (float)Math.Sin(ang);
                if (half > 0 && sn < 0f) continue;
                if (half < 0 && sn > 0f) continue;
                float c = (float)Math.Cos(ang);
                int th = Math.Max(1, (int)Math.Ceiling(thick));
                for (int k = 0; k < th; k++)
                {
                    float ax = rx - k, ay = ry - k * ratio;
                    if (ax < 0.5f || ay < 0.3f) break;
                    p.Dot(cx + c * ax, cy + sn * ay, col, a * (1f - 0.45f * k / th));
                }
            }
        }

        // ============ 5. 锯齿爆裂与冲击定格帧 ============

        /// <summary>锯齿星爆（手绘爆裂形）：r 外径，sy 纵向压扁，spikes 尖角数，inner 内径比，rot 旋转，jitter 每角长短抖动。</summary>
        public static void Burst(PxPainter p, float cx, float cy, float r, float sy, int spikes, float inner, float rot,
            int seed, float jitter, uint col, float a)
        {
            if (r < 1f || a <= 0.01f || spikes < 3) return;
            int n = spikes * 2;
            var pts = new float[n][];
            for (int i = 0; i < n; i++)
            {
                float ang = rot + Tau * i / n;
                bool tip = (i & 1) == 0;
                float rr = tip ? r * (1f + jitter * HS(seed, i, 7)) : r * inner;
                pts[i] = new[] { cx + (float)Math.Cos(ang) * rr, cy + (float)Math.Sin(ang) * rr * sy };
            }
            p.Poly(pts, col, a);
        }

        /// <summary>
        /// 命中定格（impact frame）：白闪锯齿爆（hold 2 帧）→ 暖色第二层错齿 → 放射速度线外扩。
        /// 默认寿命 ttl=0.22s；size 为主爆半径（像素）。
        /// </summary>
        public static void Impact(PxPainter p, float x, float y, float t, float t0, float size, float sy,
            uint white, uint hot, uint ray, int seed, int spikes = 9, float ttl = 0.22f)
        {
            float age = t - t0;
            if (age < 0f || age > ttl) return;
            float q = age / ttl;
            float w = 1f - PxMath.Seg(age, ttl * 0.25f, ttl * 0.55f);
            if (w > 0.02f)
            {
                float r = size * (0.94f + 0.16f * q);
                Burst(p, x, y, r, sy, spikes, 0.36f, H(seed, 1) * Tau, seed, 0.30f, white, 1f);
                Burst(p, x, y, r * 0.62f, sy, spikes - 2, 0.42f, 0.31f + H(seed, 2) * Tau, seed + 3, 0.22f, hot, 0.95f * w);
                p.Glow(x, y, r * 0.42f, white, 0.5f * w);
            }
            float rq = PxMath.Seg(age, ttl * 0.10f, ttl);
            if (rq > 0f && rq < 1f)
            {
                float k = 1f - rq * rq;
                // 放射线纵向压扁（0.6×sy）：贴地命中时不至于扎出画布底边
                Rays(p, x, y, size * (0.30f + 0.55f * rq), size * (1.05f + 0.75f * rq), spikes + 5, 0f, Tau, seed, ray,
                    0.85f * k, sy * 0.6f, 0.45f);
            }
        }

        // ============ 6. 速度线 / 放射线 ============

        /// <summary>放射速度线：从 (x,y) 朝角度 [a0,a1] 拉 n 条 r0→r1 的线，长短随机；sy 纵向压扁。</summary>
        public static void Rays(PxPainter p, float x, float y, float r0, float r1, int n, float a0, float a1, int seed,
            uint col, float a, float sy = 1f, float jitter = 0.4f)
        {
            if (a <= 0.01f || r1 <= r0 || n <= 0) return;
            for (int i = 0; i < n; i++)
            {
                float ang = a0 + (a1 - a0) * (i + 0.35f * H(seed, i, 3)) / n;
                float len = r1 * (1f - jitter * 0.65f * H(seed, i, 5));
                if (len <= r0) continue;
                float c = (float)Math.Cos(ang), s = (float)Math.Sin(ang);
                p.Line(x + c * r0, y + s * r0 * sy, x + c * len, y + s * len * sy, col,
                    a * (0.55f + 0.45f * H(seed, i, 9)));
            }
        }

        /// <summary>
        /// 平行速度线束：以 (x,y) 为中心、沿方向 (dirX,dirY) 拉 length 长、width 宽的带，铺 n 条平行细线。
        /// 用于冲刺/突刺/砸落的运动帧。
        /// </summary>
        public static void SpeedLines(PxPainter p, float x, float y, float dirX, float dirY, float length, float width,
            int n, int seed, uint col, float a)
        {
            float dl = (float)Math.Sqrt(dirX * dirX + dirY * dirY);
            if (dl < 1e-3f || a <= 0.01f || n <= 0) return;
            float ux = dirX / dl, uy = dirY / dl;
            float nx = -uy, ny = ux;
            for (int i = 0; i < n; i++)
            {
                float off = (i + 0.5f) / n - 0.5f;
                float ln = length * (0.45f + 0.55f * H(seed, i, 5));
                float c0 = (H(seed, i, 7) - 0.5f) * length * 0.35f;
                float bx = x + nx * off * width + ux * c0;
                float by = y + ny * off * width + uy * c0 + HS(seed, i, 3) * 1.5f;
                p.Line(bx - ux * ln * 0.5f, by - uy * ln * 0.5f, bx + ux * ln * 0.5f, by + uy * ln * 0.5f,
                    col, a * (0.45f + 0.55f * H(seed, i, 11)));
            }
        }

        // ============ 7. 月牙弧刃 / 弧线 ============

        /// <summary>
        /// 月牙弧刃：圆心 (cx,cy)、半径 r、角度 a0→a1（弧度）、最大厚度 w（u≈0.6 最厚两头收尖）、sy 压扁；
        /// colCore 外缘白热芯 / colMid 中段 / colEdge 内侧暗边；smear&gt;0 沿扫动反方向拖 smear 道衰减重影。
        /// </summary>
        public static void Crescent(PxPainter p, float cx, float cy, float r, float a0, float a1, float w, float sy,
            uint colCore, uint colMid, uint colEdge, float a, int smear = 0, float smearStep = 0.10f, float fadePow = 0.55f)
        {
            if (a <= 0.01f || r < 1f || Math.Abs(a1 - a0) < 0.01f) return;
            float baseFade = p.Fade;
            for (int s = smear; s >= 0; s--)
            {
                float lag = s * smearStep;
                float k = s == 0 ? 1f : (float)Math.Pow(fadePow, s);
                p.Fade = baseFade * k;
                CrescentOne(p, cx, cy, r, a0 - lag, a1 - lag, w, sy, colCore, colMid, colEdge, a);
            }
            p.Fade = baseFade;
        }

        private static void CrescentOne(PxPainter p, float cx, float cy, float r, float a0, float a1, float w, float sy,
            uint colCore, uint colMid, uint colEdge, float a)
        {
            float span = a1 - a0;
            int steps = Math.Max(10, (int)(Math.Abs(span) * r * 0.9f));
            for (int i = 0; i <= steps; i++)
            {
                float u = i / (float)steps;
                float prof = (float)Math.Pow(Math.Sin(Math.PI * Math.Pow(u, 0.72f)), 0.8f);
                float th = w * prof;
                if (th < 0.35f) continue;
                float ang = a0 + span * u;
                float c = (float)Math.Cos(ang), s = (float)Math.Sin(ang);
                int layers = (int)Math.Ceiling(th);
                for (int j = 0; j < layers; j++)
                {
                    float rr = r - j;
                    float q = j / Math.Max(1f, th);
                    uint col = q < 0.30f ? colCore : q < 0.68f ? colMid : colEdge;
                    float aa = a * (q < 0.30f ? 1f : q < 0.68f ? 0.92f : 0.78f);
                    p.Dot(cx + c * rr, cy + s * rr * sy, col, aa);
                }
            }
        }

        /// <summary>单段弧线（风弧/刀痕/残影线）：角度 a0→a1，半径 r，sy 压扁，thick 像素厚。</summary>
        public static void Arc(PxPainter p, float cx, float cy, float r, float a0, float a1, uint col, float a,
            float sy = 1f, float thick = 1f)
        {
            if (a <= 0.01f || r < 1f) return;
            float span = a1 - a0;
            int steps = Math.Max(8, (int)(Math.Abs(span) * r * 0.9f + Math.Abs(span) * 16f));
            int th = Math.Max(1, (int)Math.Ceiling(thick));
            for (int i = 0; i <= steps; i++)
            {
                float u = i / (float)steps;
                float ang = a0 + span * u;
                float c = (float)Math.Cos(ang), s = (float)Math.Sin(ang);
                for (int k = 0; k < th; k++)
                {
                    float rr = r - k;
                    float q = th > 1 ? k / (float)th : 0f;
                    p.Dot(cx + c * rr, cy + s * rr * sy, col, a * (1f - 0.5f * q));
                }
            }
        }

        // ============ 8. 抛体碎片 / 火星 ============

        /// <summary>棱角碎片：自 (x0,y0) 以初速 (vx,vy)、重力 gy 抛出，age 秒后画一块 size 半径的旋转棱角小块（暗底+亮面）。</summary>
        public static void Shard(PxPainter p, float x0, float y0, float vx, float vy, float gy, float age, float size,
            float rot0, float spin, uint col, uint colDark, float a = 1f, float floorY = 999f)
        {
            if (age <= 0f || a <= 0.01f || size < 0.4f) return;
            float x = x0 + vx * age;
            float y = y0 + vy * age + 0.5f * gy * age * age;
            if (y > floorY) y = floorY;
            float rot = rot0 + spin * age;
            var pts = new float[4][];
            for (int i = 0; i < 4; i++)
            {
                float ang = rot + Tau * i / 4f;
                float rr = size * ((i & 1) == 0 ? 1f : 0.52f);
                pts[i] = new[] { x + (float)Math.Cos(ang) * rr, y + (float)Math.Sin(ang) * rr };
            }
            p.Poly(pts, col, a);
            p.Dot(x - 0.6f, y + 0.6f, colDark, a);
        }

        /// <summary>一批弹道碎片：角度范围 [a0,a1]、速度 [v0,v1]、重力 gy、各片错开几帧起飞。</summary>
        public static void Shards(PxPainter p, float x, float y, float age, int n, float a0, float a1, float v0, float v1,
            float gy, int seed, float size, uint col, uint colDark, float a = 1f, float sy = 1f, float floorY = 999f,
            float life = 999f)
        {
            if (age <= 0f || a <= 0.01f || n <= 0) return;
            for (int i = 0; i < n; i++)
            {
                float ag = age - 0.07f * H(seed, i, 17);
                if (ag <= 0f || ag > life) continue;
                float ang = a0 + (a1 - a0) * H(seed, i, 3);
                float sp = v0 + (v1 - v0) * H(seed, i, 5);
                float sz = size * (0.5f + 0.7f * H(seed, i, 9));
                Shard(p, x, y, (float)Math.Cos(ang) * sp, (float)Math.Sin(ang) * sp * sy, gy, ag, sz,
                    H(seed, i, 11) * Tau, HS(seed, i, 13) * 16f, col, colDark, a, floorY);
            }
        }

        /// <summary>溅射火星：t0 起喷发、life 寿命，n 颗带拖尾；cols = {亮头, 中, 暗尾}。</summary>
        public static void Sparks(PxPainter p, float x, float y, float t, float t0, float life, int n,
            float a0, float a1, float v0, float v1, float gy, int seed, uint[] cols, float sy = 1f, float drag = 1.2f,
            float floorY = 999f)
        {
            float age = t - t0;
            if (age <= 0f || age > life + 0.08f || cols == null || cols.Length < 3) return;
            for (int i = 0; i < n; i++)
            {
                float ag = age - 0.07f * H(seed, i, 17);
                if (ag <= 0f) continue;
                float k = 1f - ag / life;
                if (k <= 0.02f) continue;
                float ang = a0 + (a1 - a0) * H(seed, i, 3);
                float sp = v0 + (v1 - v0) * H(seed, i, 5);
                float vx = (float)Math.Cos(ang) * sp, vy = (float)Math.Sin(ang) * sp * sy;
                float damp = (1f - (float)Math.Exp(-drag * ag)) / drag;
                float px = x + vx * damp, py = y + vy * damp + 0.5f * gy * ag * ag;
                if (py > floorY) continue;
                float tx = vx * (float)Math.Exp(-drag * ag), ty = vy * (float)Math.Exp(-drag * ag) + gy * ag;
                float tl = (float)Math.Sqrt(tx * tx + ty * ty);
                float ux = tl > 1e-3f ? tx / tl : 0f, uy = tl > 1e-3f ? ty / tl : 0f;
                float len = 1.4f + Math.Min(7f, 0.8f + tl * 0.045f) * k;
                p.Line(px - ux * len, py - uy * len, px, py, cols[2], 0.6f * k);
                p.Dot(px, py, k > 0.55f ? cols[0] : cols[1], Math.Min(1f, 0.35f + k));
                if (k > 0.6f) p.Glow(px, py, 2.2f, cols[0], 0.25f * k);
            }
        }

        // ============ 9. 震屏 ============

        /// <summary>衰减抖屏：t0 起 dur 秒，幅度 amp 像素，30fps 拍格跳变；命中时刻给 2~3px。</summary>
        public static void Shake(float t, float t0, float dur, float amp, int seed, out float dx, out float dy)
        {
            dx = 0f; dy = 0f;
            float a = t - t0;
            if (a < 0f || a > dur || amp <= 0f) return;
            float k = 1f - a / dur;
            k *= k;
            int f = (int)Math.Floor(t * 30f);
            dx = HS(seed, f, 1) * amp * k;
            dy = HS(seed, f, 2) * amp * 0.6f * k;
        }

        // ============ 10. 火柴人骨架姿态 ============

        /// <summary>
        /// 火柴人姿态（局部坐标，y 向下为正）：Hx/Hy 胯部位置；Lean 脊柱与竖直夹角（度，正向右倾）；
        /// ArmL1/ArmL2 左臂上斜/前臂角、ArmR1/ArmR2 右臂（0=垂下，正=向 +x 转，左臂常给负值）；
        /// LegL1/LegL2、LegR1/LegR2 大腿/小腿角；Scale 体型倍率（1=约 40px 高）。
        /// </summary>
        public struct Figure
        {
            public float Hx, Hy, Lean;
            public float ArmL1, ArmL2, ArmR1, ArmR2;
            public float LegL1, LegL2, LegR1, LegR2;
            public float Scale;
        }

        /// <summary>姿态关键表采样：kv 每键 13 个值 {u, hx, hy, lean, aL1, aL2, aR1, aR2, lL1, lL2, lR1, lR2, scale}。</summary>
        public static Figure SamplePose(float u, float[] kv)
        {
            var f = new Figure { Scale = 1f };
            if (kv == null || kv.Length < 13) return f;
            int n = kv.Length / 13;
            int a = 0, b = 0;
            float t = 0f;
            if (u >= kv[(n - 1) * 13]) { a = b = (n - 1) * 13; }
            else if (u > kv[0])
            {
                for (int i = 1; i < n; i++)
                {
                    if (u > kv[i * 13]) continue;
                    a = (i - 1) * 13; b = i * 13;
                    float u0 = kv[a], u1 = kv[b];
                    float span = u1 - u0;
                    t = span > 1e-6f ? EaseT(Ease.InOut, (u - u0) / span) : 1f;
                    break;
                }
            }
            f.Hx = PxMath.Lerp(kv[a + 1], kv[b + 1], t);
            f.Hy = PxMath.Lerp(kv[a + 2], kv[b + 2], t);
            f.Lean = PxMath.Lerp(kv[a + 3], kv[b + 3], t);
            f.ArmL1 = PxMath.Lerp(kv[a + 4], kv[b + 4], t);
            f.ArmL2 = PxMath.Lerp(kv[a + 5], kv[b + 5], t);
            f.ArmR1 = PxMath.Lerp(kv[a + 6], kv[b + 6], t);
            f.ArmR2 = PxMath.Lerp(kv[a + 7], kv[b + 7], t);
            f.LegL1 = PxMath.Lerp(kv[a + 8], kv[b + 8], t);
            f.LegL2 = PxMath.Lerp(kv[a + 9], kv[b + 9], t);
            f.LegR1 = PxMath.Lerp(kv[a + 10], kv[b + 10], t);
            f.LegR2 = PxMath.Lerp(kv[a + 11], kv[b + 11], t);
            f.Scale = PxMath.Lerp(kv[a + 12], kv[b + 12], t);
            if (f.Scale <= 0.01f) f.Scale = 1f;
            return f;
        }

        /// <summary>粗线段：thick=1 单像素，2~3 用垂直偏移平行线叠厚，端点补圆点。</summary>
        public static void Seg(PxPainter p, float x0, float y0, float x1, float y1, int thick, uint col, float a = 1f)
        {
            float dx = x1 - x0, dy = y1 - y0;
            float l = (float)Math.Sqrt(dx * dx + dy * dy);
            if (l < 1e-3f) { p.Dot(x0, y0, col, a); return; }
            float nx = -dy / l, ny = dx / l;
            int n = Math.Max(1, thick);
            for (int k = 0; k < n; k++)
            {
                float off = (k - (n - 1) * 0.5f);
                p.Line(x0 + nx * off, y0 + ny * off, x1 + nx * off, y1 + ny * off, col, a);
            }
        }

        /// <summary>画火柴人剪影：2px 粗骨线 + 实心圆头；colHot 可选在胸口/头部点一点高光（传 0 不点）。</summary>
        public static void DrawFigure(PxPainter p, Figure f, uint col, uint colHot, float a, int thick = 2)
        {
            if (a <= 0.01f) return;
            float s = f.Scale;
            float lean = f.Lean * Deg;
            float sl = 13f * s, ua = 7.5f * s, fa = 7f * s, th = 8f * s, sh = 8f * s, hr = 3.1f * s;
            float hx = f.Hx, hy = f.Hy;
            float nx = hx + (float)Math.Sin(lean) * sl;
            float ny = hy - (float)Math.Cos(lean) * sl;
            // 头
            float hcx = nx + (float)Math.Sin(lean) * (hr + 0.8f);
            float hcy = ny - (float)Math.Cos(lean) * (hr + 0.8f);
            p.Circle(hcx, hcy, hr, col, a);
            // 脊柱
            Seg(p, hx, hy, nx, ny, thick, col, a);
            // 左臂（画面左）
            float sx0 = nx - (float)Math.Sin(lean) * 1.6f * s, sy0 = ny + (float)Math.Cos(lean) * 1.6f * s;
            float l1 = f.ArmL1 * Deg, l2 = l1 + f.ArmL2 * Deg;
            float elx = sx0 + (float)Math.Sin(l1) * ua, ely = sy0 + (float)Math.Cos(l1) * ua;
            float lhx = elx + (float)Math.Sin(l2) * fa, lhy = ely + (float)Math.Cos(l2) * fa;
            Seg(p, sx0, sy0, elx, ely, thick, col, a);
            Seg(p, elx, ely, lhx, lhy, thick, col, a);
            // 右臂（画面右）
            float r1 = f.ArmR1 * Deg, r2 = r1 + f.ArmR2 * Deg;
            float erx = sx0 + (float)Math.Sin(r1) * ua, ery = sy0 + (float)Math.Cos(r1) * ua;
            float rhx = erx + (float)Math.Sin(r2) * fa, rhy = ery + (float)Math.Cos(r2) * fa;
            Seg(p, sx0, sy0, erx, ery, thick, col, a);
            Seg(p, erx, ery, rhx, rhy, thick, col, a);
            // 左腿（画面左）
            float g1 = f.LegL1 * Deg, g2 = g1 + f.LegL2 * Deg;
            float klx = hx + (float)Math.Sin(g1) * th, kly = hy + (float)Math.Cos(g1) * th;
            float flx = klx + (float)Math.Sin(g2) * sh, fly = kly + (float)Math.Cos(g2) * sh;
            Seg(p, hx, hy, klx, kly, thick, col, a);
            Seg(p, klx, kly, flx, fly, thick, col, a);
            // 右腿（画面右）
            float h1 = f.LegR1 * Deg, h2 = h1 + f.LegR2 * Deg;
            float krx = hx + (float)Math.Sin(h1) * th, kry = hy + (float)Math.Cos(h1) * th;
            float frx = krx + (float)Math.Sin(h2) * sh, fry = kry + (float)Math.Cos(h2) * sh;
            Seg(p, hx, hy, krx, kry, thick, col, a);
            Seg(p, krx, kry, frx, fry, thick, col, a);
            if (colHot != 0u)
            {
                p.Dot(nx, ny + 2f * s, colHot, a);
                p.Dot(hcx, hcy, colHot, a * 0.8f);
            }
        }
    }
}