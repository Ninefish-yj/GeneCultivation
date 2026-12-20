using System;

namespace Code.Combat.Fx.PixelFx
{
    // 火龙·升龙 v8 —— 实绘多姿态 pose-to-pose 技能分镜（整条实绘立绘硬切姿态，不再程序拼身体）
    public sealed partial class PxFireDragon
    {
        private const int P_COIL = 0, P_DASH = 1, P_APEX = 2, P_BREATH = 3;
        // 各姿态在立绘内锚点：中心 + 龙口
        private static readonly float[] PCx = { 98f, 97f, 97f, 98f };
        private static readonly float[] PCy = { 94f, 98f, 98f, 85f };
        private static readonly float[] PMx = { 0f, 172f, 176f, 186f };
        private static readonly float[] PMy = { 0f, 26f, 82f, 124f };

        private float _shx, _shy;
        private float _mouthX, _mouthY;
        private bool _breathEmit;

        // 强度曲线（帧）
        private float FlashK(float frame)
        {
            int f = (int)Math.Floor(frame + 1e-4f);
            if (f == 42) return 0.5f; if (f == 43) return 0.75f; if (f == 44) return 0.3f;
            if (f == 49) return 0.7f; if (f == 50) return 0.45f;
            if (f == 77) return 1f; if (f == 78) return 1f; if (f == 79) return 0.7f; if (f == 80) return 0.3f;
            if (f == 104) return 1f; if (f == 105) return 1f; if (f == 106) return 0.65f; if (f == 107) return 0.28f;
            return 0f;
        }

        private void UpdateShake(float t, float u)
        {
            _shx = _shy = 0f;
            float dx, dy;
            if (u > 0.205f && u < 0.235f) { PxStick.Shake(t, 0.205f * 6f, 0.16f, 1.8f, 3, out dx, out dy); _shx += dx; _shy += dy; }
            if (u > 0.225f && u < 0.335f) { PxStick.Shake(t, 0.225f * 6f, 0.62f, 3.6f, 11, out dx, out dy); _shx += dx; _shy += dy; }
            if (u > 0.335f && u < 0.39f) { PxStick.Shake(t, 0.335f * 6f, 0.30f, 2.2f, 17, out dx, out dy); _shx += dx; _shy += dy; }
            if (u > 0.635f && u < 0.73f) { PxStick.Shake(t, 0.635f * 6f, 0.55f, 2.6f, 23, out dx, out dy); _shx += dx; _shy += dy; }
            if (u > 0.795f && u < 0.87f) { PxStick.Shake(t, 0.795f * 6f, 0.42f, 5.5f, 37, out dx, out dy); _shx += dx; _shy += dy; }
        }

        // ---------- 实绘姿态贴图：刚性变换 + 拉伸压缩 + 白热/残影着色 ----------

        private void DrawPose(PxPainter p, int pose, float cx, float cy, float sx, float sy, float rotDeg,
            float alpha, float hotK, bool ghost = false, float burn = 0f, float tint = 0f)
        {
            if (alpha <= 0.01f) return;
            int w = _pw[pose], h = _ph[pose];
            sbyte[] pi = _pi[pose];
            float rad = rotDeg * PxStick.Deg;
            float c = (float)Math.Cos(rad), s = (float)Math.Sin(rad);
            float ax = PCx[pose], ay = PCy[pose];
            float ox = cx + _shx, oy = cy + _shy;
            // 逆向最近邻采样：对目标像素反算源像素，缩放/旋转都无空洞、保持像素颗粒
            float hw = Math.Max(Math.Abs((w - ax) * sx), Math.Abs((0 - ax) * sx));
            float hh = Math.Max(Math.Abs((h - ay) * sy), Math.Abs((0 - ay) * sy));
            float ext = (float)Math.Sqrt(hw * hw + hh * hh) + 1.5f;
            int x0 = Math.Max(0, (int)Math.Floor(ox - ext)), x1 = Math.Min(FrameW - 1, (int)Math.Ceiling(ox + ext));
            int y0 = Math.Max(0, (int)Math.Floor(oy - ext)), y1 = Math.Min(FrameH - 1, (int)Math.Ceiling(oy + ext));
            float baseFade = p.Fade;
            p.Fade = 1f;
            for (int py = y0; py <= y1; py++)
            {
                float dy = py + 0.5f - oy;
                for (int px = x0; px <= x1; px++)
                {
                    float dx = px + 0.5f - ox;
                    float lx = (dx * c + dy * s) / sx + ax;
                    float ly = (-dx * s + dy * c) / sy + ay;
                    int ix = (int)Math.Floor(lx + 0.5f), iy = (int)Math.Floor(ly + 0.5f);
                    if ((uint)ix >= (uint)w || (uint)iy >= (uint)h) continue;
                    sbyte si = pi[iy * w + ix];
                    if (si < 0) continue;
                    if (burn > 0.01f && PxStick.H(ix, iy, 71) < burn * 0.92f) continue;
                    uint col = _pal[si];
                    if (ghost)
                    {
                        col = si >= 20 ? YEL : ORA;
                        p.BlendPx(px, py, col, alpha);
                        continue;
                    }
                    if (hotK > 0.02f) col = PxColor.Mix(col, WHT, hotK * 0.85f);
                    if (tint > 0.02f) col = PxColor.Mix(col, ORA, tint);
                    p.BlendPx(px, py, col, alpha);
                }
            }
            p.Fade = baseFade;
            _mouthX = ox + ((PMx[pose] - ax) * sx) * c - ((PMy[pose] - ay) * sy) * s;
            _mouthY = oy + ((PMx[pose] - ax) * sx) * s + ((PMy[pose] - ay) * sy) * c;
        }

        // ---------- 细线法阵（固定暗红细实线：三环 + 刻度 + 小篆纹，无金环无点阵） ----------

        private void DrawArcPx(PxPainter p, float cx, float cy, float rx, float ry, float a0, float a1, uint col, int n)
        {
            float px = cx + (float)Math.Cos(a0) * rx, py = cy + (float)Math.Sin(a0) * ry;
            p.Dot(px, py, col, 1f);
            for (int i = 1; i <= n; i++)
            {
                float a = a0 + (a1 - a0) * i / n;
                float x = cx + (float)Math.Cos(a) * rx, y = cy + (float)Math.Sin(a) * ry;
                p.Line(px, py, x, y, col, 1f);
                px = x; py = y;
            }
        }

        private void DrawArray(PxPainter p, float cx, float cy, float rx, float ry, float a, float spin)
        {
            if (a <= 0.02f) return;
            // 固定色系：低饱和暗红细线（全程不变色，不出现金环）
            uint c1 = PxColor.Rgb(112, 26, 22);
            uint c2 = PxColor.Rgb(150, 40, 28);
            int n = 96;
            DrawArcPx(p, cx, cy, rx, ry, 0f, PxStick.Tau, c1, n);
            DrawArcPx(p, cx, cy, rx * 0.82f, ry * 0.82f, 0f, PxStick.Tau, c1, n);
            DrawArcPx(p, cx, cy, rx * 0.50f, ry * 0.50f, spin, spin + PxStick.Tau, c2, n);
            DrawArcPx(p, cx, cy, rx * 0.42f, ry * 0.42f, -spin, -spin + PxStick.Tau, c1, 48);
            for (int i = 0; i < 24; i++)
            {
                float ang = PxStick.Tau * i / 24f + spin;
                float c = (float)Math.Cos(ang), s = (float)Math.Sin(ang);
                float r0 = i % 3 == 0 ? 0.70f : 0.86f;
                p.Line(cx + c * rx * r0, cy + s * ry * r0, cx + c * rx * 0.985f, cy + s * ry * 0.985f, i % 3 == 0 ? c2 : c1, 1f);
            }
            int[] g = { 0x1E, 0x12, 0x1E, 0x12, 0x1E, 0x0A, 0x1F, 0x0A, 0x0A, 0x1B, 0x11, 0x1B, 0x11, 0x1B, 0x1D, 0x11, 0x1F, 0x11, 0x1D, 0x11, 0x1F, 0x15, 0x1F, 0x15, 0x15, 0x0F, 0x11, 0x0F, 0x11, 0x0F, 0x17, 0x11, 0x17, 0x11, 0x17, 0x1B, 0x09, 0x1B, 0x09, 0x1B };
            for (int k = 0; k < 8; k++)
            {
                float ang = PxStick.Tau * k / 8f - spin * 0.8f;
                int gx = (int)Math.Round(cx + (float)Math.Cos(ang) * rx * 0.66f);
                int gy = (int)Math.Round(cy + (float)Math.Sin(ang) * ry * 0.66f);
                for (int yy = 0; yy < 5; yy++)
                {
                    int bits = g[k * 5 + yy];
                    for (int xx = 0; xx < 4; xx++)
                        if ((bits & (1 << xx)) != 0) p.Dot(gx - 2 + xx, gy - 2 + yy, c2, 1f);
                }
            }
        }

        // ---------- 火焰涡流（内聚火星） ----------

        private void DrawSwirl(PxPainter p, float cx, float cy, float t, float u)
        {
            float env = PxMath.Seg(u, 0.0f, 0.04f) * (1f - PxMath.Seg(u, 0.20f, 0.26f));
            if (env <= 0.01f) return;
            float prog = PxMath.Clamp(u / 0.25f);
            for (int i = 0; i < 42; i++)
            {
                float ph = PxStick.H(5, i, 1);
                float cyc = prog * 1.6f + ph;
                float q = cyc - (float)Math.Floor(cyc);
                float ang = PxStick.H(5, i, 2) * PxStick.Tau + q * 4.6f + t * 2.2f;
                float r = (1f - q) * (58f + 88f * PxStick.H(5, i, 3)) + 14f;
                float x = cx + (float)Math.Cos(ang) * r;
                float y = cy + (float)Math.Sin(ang) * r * 0.52f + (1f - q) * 20f;
                uint col = q < 0.35f ? YEL : q < 0.65f ? ORA : RED;
                if (q < 0.62f)
                {
                    float ang0 = ang - 0.18f, r1 = r + 10f;
                    p.Line(x, y, cx + (float)Math.Cos(ang0) * r1, cy + (float)Math.Sin(ang0) * r1 * 0.52f + (1f - q) * 20f, col, 1f);
                }
                else p.Dot(x, y, col, 1f);
            }
        }

        // ---------- 喷息手绘火流 + 前端扇形火墙 ----------

        private void DrawBreath(PxPainter p, float mouthX, float mouthY, float t, float prog, float alpha, float dirDeg)
        {
            if (prog <= 0.01f || alpha <= 0.01f) return;
            float dir = dirDeg * PxStick.Deg;
            float delta = dir - 45f * PxStick.Deg;
            float c = (float)Math.Cos(delta), s = (float)Math.Sin(delta);
            const float sc = 1.05f;
            float mx = mouthX + _shx, my = mouthY + _shy;
            float reachPx = 132f * sc;
            int x0 = Math.Max(0, (int)(mx - 20)), x1 = Math.Min(FrameW - 1, (int)(mx + reachPx + 24));
            int y0 = Math.Max(0, (int)(my - 20)), y1 = Math.Min(FrameH - 1, (int)(my + reachPx + 24));
            for (int py = y0; py <= y1; py++)
            {
                for (int px = x0; px <= x1; px++)
                {
                    float dx = px + 0.5f - mx, dy = py + 0.5f - my;
                    float ax = dx * c + dy * s, ay = -dx * s + dy * c;
                    if (ax < -2f || ay < -2f) continue;
                    float q = (float)Math.Sqrt(ax * ax + ay * ay) / (132f * sc * 0.96f);
                    if (q > prog) continue;
                    float wob = (float)Math.Sin(q * 14f - t * 20f) * 4.5f * PxMath.Clamp(q * 3f) * (1f - 0.4f * q);
                    ay -= wob;
                    int ix = (int)Math.Floor(ax / sc + 1.5f), iy = (int)Math.Floor(ay / sc + 1.5f);
                    if ((uint)ix >= (uint)BW || (uint)iy >= (uint)BH) continue;
                    sbyte si = _bidx[iy * BW + ix];
                    if (si < 0) continue;
                    float a = 1f;
                    if (q > prog - 0.07f) a = 1f - (q - (prog - 0.07f)) / 0.07f;
                    p.BlendPx(px, py, _pal[si], alpha * a);
                }
            }
            float reach = prog * 132f * sc * 0.92f;
            DrawFanWall(p, mx + (float)Math.Cos(dir) * reach, my + (float)Math.Sin(dir) * reach, dir, t, alpha);
        }

        private void DrawFanWall(PxPainter p, float fx, float fy, float dir, float t, float alpha)
        {
            const int tongues = 7;
            for (int i = 0; i < tongues; i++)
            {
                float a = dir + (i - (tongues - 1) * 0.5f) * 0.20f + 0.05f * (float)Math.Sin(t * 11f + i);
                float len = 40f + 42f * PxStick.H(91, i, 1);
                float tx = (float)Math.Cos(a), ty = (float)Math.Sin(a);
                int n = (int)(len / 3f);
                for (int pass = 0; pass < 2; pass++)
                for (int j = 0; j < n; j++)
                {
                    float q = j / (float)Math.Max(1, n);
                    float rr = (1f - q) * 7.5f + 1.0f;
                    float x = fx + tx * j * 3.2f, y = fy + ty * j * 3.2f + (float)Math.Sin(t * 12f + i + q * 5f) * 2f * q;
                    if (pass == 0) p.Disc(x, y, rr + 1.4f, OUT, alpha);
                    else
                    {
                        p.Disc(x, y, rr, q < 0.35f ? YEL : q < 0.7f ? ORA : RED, alpha);
                        if (q < 0.35f) p.Disc(x, y, rr * 0.5f, HOT, alpha);
                    }
                }
            }
            DrawFireBurst(p, fx + (float)Math.Cos(dir) * 20f, fy + (float)Math.Sin(dir) * 20f, 40f, 1f, alpha, 0.85f);
        }

        // ---------- 爆燃焰爆（锯齿火焰色块，无圆珠/无白色星芒） ----------

        private void DrawFireBurst(PxPainter p, float cx, float cy, float r, float age, float alpha, float flat)
        {
            if (alpha <= 0.01f || r < 1f) return;
            float rr = r * (0.55f + 0.55f * age);
            // 不透明色块叠层（无 dither 网格）：外暗红 → 红 → 橙 → 黄心，轮廓低锯齿偏圆润，不是星芒
            uint cOut = PxColor.Mix(DKR, RED, 0.45f);
            PxStick.Burst(p, cx + _shx, cy + _shy, rr, flat, 12, 0.74f, 0.21f, 71, 0.50f, cOut, 1f);
            PxStick.Burst(p, cx + _shx, cy + _shy, rr * 0.80f, flat, 11, 0.78f, 0.47f, 73, 0.44f, RED, 1f);
            PxStick.Burst(p, cx + _shx, cy + _shy, rr * 0.58f, flat, 10, 0.80f, 0.83f, 79, 0.38f, ORA, 1f);
            PxStick.Burst(p, cx + _shx, cy + _shy, rr * 0.32f, flat, 9, 0.82f, 0.63f, 83, 0.32f, YEL, 1f);
        }

        // ---------- 冲击波细环 / 火星余烬 ----------

        private void DrawShock(PxPainter p, float u0, float cx, float cy, float r1, float dur, float maxA, uint col)
        {
            float u = PxMath.Clamp(_t / Duration);
            float q = (u - u0) / dur;
            if (q <= 0f || q >= 1f) return;
            float r = 26f + (r1 - 26f) * PxMath.OutCubic(q);
            float a = maxA * (1f - q) * (1f - q);
            PxStick.Ring(p, cx + _shx, cy + _shy, r, r * 0.62f, 1.6f + (1f - q), col, a);
            PxStick.Ring(p, cx + _shx, cy + _shy, r * 0.86f, r * 0.86f * 0.62f, 1.2f, ORA, a * 0.75f);
        }

        private void DrawEmbers(PxPainter p, float u, float t, float cx, float cy)
        {
            float k = PxMath.Seg(u, 0.845f, 0.88f);
            if (k <= 0.01f) return;
            float fade = 1f - PxMath.Seg(u, 0.90f, 0.995f);
            if (fade <= 0.01f) return;
            const int N = 84;
            for (int i = 0; i < N; i++)
            {
                float delay = 0.05f * PxStick.H(33, i, 1);
                float age = PxMath.Clamp((u - 0.845f - delay) / 0.12f);
                if (age <= 0f) continue;
                float bx = cx + PxStick.HS(33, i, 3) * 86f, by = cy + PxStick.HS(33, i, 4) * 72f;
                float ang = PxStick.H(33, i, 5) * PxStick.Tau;
                float spd = 26f + 56f * PxStick.H(33, i, 6);
                float x = bx + (float)Math.Cos(ang) * spd * age + (float)Math.Sin(t * 3f + i) * 4f * age;
                float y = by + (float)Math.Sin(ang) * spd * age * 0.7f - 28f * age;
                float a = fade * (1f - age * 0.5f);
                uint col = age < 0.35f ? YEL : age < 0.65f ? ORA : RED;
                float sz = age < 0.3f ? 2.6f : age < 0.6f ? 2.0f : 1.4f;
                p.Disc(x, y, sz, col, a);
                if (age < 0.45f) p.Dot(x, y, HOT, a);
            }
        }

        private void DrawSparks(PxPainter p, float cx, float cy, float u, float u0, float spread, int seed, float amp)
        {
            float q = (u - u0) / 0.16f;
            if (q <= 0f || q >= 1f) return;
            for (int i = 0; i < 26; i++)
            {
                float ang = PxStick.H(seed, i, 1) * PxStick.Tau;
                float spd = (0.4f + 0.6f * PxStick.H(seed, i, 2)) * spread;
                float dist = spd * PxMath.OutCubic(q);
                float x = cx + (float)Math.Cos(ang) * dist, y = cy + (float)Math.Sin(ang) * dist * 0.8f + 40f * q * q;
                float a = (1f - q) * amp;
                p.Disc(x, y, 1.6f - q, q < 0.4f ? YEL : ORA, a);
            }
        }

        // ---------- 主绘制 ----------

        private const float PI = 3.14159265f;
        private const float U_LAND = 0.800f;          // 高空俯冲砸落落点帧（落点反馈：白线冲击帧）
        private const float LandX = 262f, LandY = 316f; // 落点（地面爆燃/白线冲击帧）

        private void DrawLandImpact(PxPainter p, float u, float t)
        {
            // 落点反馈：2~3 帧白线冲击帧（细白放射线 + 十字横线 + 细白环），只在落点，不染龙身
            float du = u - U_LAND;
            if (du < 0f || du > 0.045f) return;
            float k = 1f - du / 0.045f;
            float cx = LandX + _shx, cy = LandY + _shy;
            uint wc = WHT, hc = HOT;
            PxStick.Rays(p, cx, cy, 14f, 78f + 46f * (1f - k), 14, 0f, PxStick.Tau, 97, wc, 0.95f * k + 0.05f, 0.62f, 0.55f);
            PxStick.Rays(p, cx, cy, 10f, 54f + 30f * (1f - k), 10, 0f, PxStick.Tau, 99, hc, 0.9f * k + 0.05f, 0.55f, 0.5f);
            p.Line(cx - 96f * (0.5f + 0.5f * k), cy, cx + 96f * (0.5f + 0.5f * k), cy, wc, 1f);
            p.Line(cx, cy - 34f * (0.5f + 0.5f * k), cx, cy + 20f, wc, 1f);
            PxStick.Ring(p, cx, cy, 28f + 86f * (1f - k), (28f + 86f * (1f - k)) * 0.42f, 1.6f, wc, k);
            PxStick.Ring(p, cx, cy, 16f + 60f * (1f - k), (16f + 60f * (1f - k)) * 0.42f, 1.2f, hc, k * 0.9f);
        }

        private void DrawBackShow(PxPainter p, float u, float frame)
        {
            float t = _t;
            // 地面法阵（全套统一：暗红细实线 + 刻度 + 小篆，固定色系，不中途变金）
            float arr = PxMath.Seg(u, 0.0f, 0.045f) * (1f - PxMath.Seg(u, 0.905f, 0.99f));
            if (arr > 0.02f)
            {
                float flare = PxMath.Seg(u, 0.0f, 0.03f) * (1f - PxMath.Seg(u, 0.05f, 0.10f)); // 蓄势起手法阵骤亮（形态：环扩，不变色）
                DrawArray(p, 200f, 368f, 112f + 8f * flare, 21f + 1.6f * flare, arr, t * 0.35f);
            }
            // 环场包场：地面大 AOE 阵环自中心扩出（同套暗红细线阵纹）
            float aoe = PxMath.Seg(u, 0.50f, 0.56f) * (1f - PxMath.Seg(u, 0.745f, 0.82f));
            if (aoe > 0.02f)
            {
                float grow = PxMath.OutCubic(PxMath.Seg(u, 0.50f, 0.565f));
                float rx = 62f + 112f * grow, ry = 14f + 38f * grow;
                DrawArray(p, 200f, 332f, rx, ry, aoe, -t * 0.55f);
                DrawArray(p, 200f, 332f, rx * 0.66f, ry * 0.66f, aoe * 0.9f, t * 0.8f);
            }
            DrawSwirl(p, 200f, 278f, t, u);
            // 冲击波细环
            DrawShock(p, 0.220f, 150f, 232f, 96f, 0.18f, 0.5f, RED);
            DrawShock(p, 0.345f, 210f, 206f, 150f, 0.26f, 0.6f, ORA);
            DrawShock(p, 0.545f, 200f, 332f, 196f, 0.30f, 0.55f, RED);
            DrawShock(p, U_LAND, LandX, LandY, 168f, 0.30f, 0.9f, ORA);
            // 落点爆燃（不透明橙红金焰爆色块，只在落点）
            float bq = (u - U_LAND) / 0.085f;
            if (bq > 0f && bq < 1f)
                DrawFireBurst(p, LandX, LandY - 6f, 68f + 30f * bq, bq, 1f - PxMath.Seg(bq, 0.72f, 0.95f), 0.72f);
        }

        private void DrawShow(PxPainter p, float u, float frame)
        {
            float t = _t;
            UpdateShake(t, u);

            // ===== 招式轨迹：蓄势 → 横向俯冲横贯画面 → 大弧盘绕 → 环场包场 → 旋升 → 高空俯冲砸落终结 → 碎裂 =====

            // 速度线：横向俯冲（水平右向）
            float sp1 = PxMath.Seg(u, 0.222f, 0.238f) * (1f - PxMath.Seg(u, 0.315f, 0.345f));
            if (sp1 > 0.02f)
                PxStick.SpeedLines(p, 200f + _shx, 224f + _shy, 1f, 0.03f, 320f, 130f, 20, 5, YEL, sp1 * 0.9f);
            // 旋升速度线（向上）
            float sp2 = PxMath.Seg(u, 0.632f, 0.652f) * (1f - PxMath.Seg(u, 0.715f, 0.742f));
            if (sp2 > 0.02f)
                PxStick.SpeedLines(p, 238f + _shx, 180f + _shy, -0.10f, -1f, 240f, 150f, 18, 13, YEL, sp2 * 0.85f);
            // 高空俯冲速度线（斜下右）
            float sp3 = PxMath.Seg(u, 0.728f, 0.744f) * (1f - PxMath.Seg(u, 0.795f, 0.812f));
            if (sp3 > 0.02f)
                PxStick.SpeedLines(p, 220f + _shx, 160f + _shy, 0.24f, 0.97f, 240f, 140f, 18, 19, HOT, sp3 * 0.9f);

            if (u >= 0.045f && u < 0.975f)
            {
                if (u < 0.205f)
                {
                    // ① 蓄势：火焰汇聚 → 盘卷显形 → hold → 压紧 squash hold
                    float inK = PxMath.Seg(u, 0.05f, 0.095f);
                    float sq = PxMath.Seg(u, 0.155f, 0.178f);
                    float sc = 0.86f + 0.14f * PxMath.OutBack(inK);
                    float sx = 1f + 0.12f * sq, sy = 1f - 0.14f * sq;
                    float cy = 256f + 9f * sq + (float)Math.Sin(t * 5f) * 1.2f;
                    DrawPose(p, P_COIL, 200f, cy, sx, sy, 0f, inK, 0f);
                }
                else if (u < 0.226f)
                {
                    // 盘卷 → 横向俯冲 Dash 过渡（4 帧）：Coil 拉伸旋转淡出 + Dash 横向拉伸入场
                    float k = PxMath.Seg(u, 0.205f, 0.226f);
                    float e = PxStick.EaseT(PxStick.Ease.Out, k);
                    DrawPose(p, P_COIL, 192f - 14f * e, 262f - 16f * e, 1.12f + 0.14f * e, 0.86f, -14f * e, 0.22f * (1f - e), 0f, true);
                    DrawPose(p, P_DASH, 96f + 16f * e, 236f - 6f * e, 1.16f - 0.06f * e, 0.90f + 0.04f * e, -30f + 8f * e, 0.55f + 0.45f * e, 0f);
                }
                else if (u < 0.322f)
                {
                    // ② 横向俯冲横贯画面：Dash 从左缘冲到右缘（微拱弧线），2 层橙红残影 + 水平速度线 + 月牙拖尾
                    float q = PxMath.Seg(u, 0.226f, 0.322f);
                    float cx = 96f + 206f * PxMath.OutQuad(q);
                    float cy = 236f - 44f * (float)Math.Sin(PI * q) - 6f * q;
                    float rot = -22f + 46f * q;
                    float sx = 1.10f, sy = 0.94f;
                    for (int g = 2; g >= 1; g--)
                        DrawPose(p, P_DASH, cx - g * 30f, cy + g * 4f, sx, sy, rot - g * 6f, 0.16f / g + 0.06f, 0f, true);
                    DrawPose(p, P_DASH, cx, cy, sx, sy, rot, 1f, 0f);
                    PxStick.Crescent(p, cx - 22f + _shx, cy + 4f + _shy, 118f, -0.9f, 0.9f, 13f, 0.95f, HOT, YEL, ORA, 0.85f, 3, 0.08f, 0.55f);
                    PxStick.Crescent(p, cx - 10f + _shx, cy + 8f + _shy, 84f, -0.7f, 0.9f, 9f, 0.9f, YEL, ORA, RED, 0.75f, 2, 0.09f, 0.5f);
                }
                else if (u < 0.344f)
                {
                    // 横贯 → 大弧盘绕 Apex 过渡（4 帧）
                    float k = PxMath.Seg(u, 0.322f, 0.344f);
                    float e = PxStick.EaseT(PxStick.Ease.Out, k);
                    DrawPose(p, P_DASH, 302f + 4f * e, 196f + 6f * e, 1.08f, 0.95f, 24f + 12f * e, 0.24f * (1f - e), 0f, true);
                    DrawPose(p, P_APEX, 288f - 10f * e, 200f + 2f * e, 1.06f - 0.06f * e, 1.06f - 0.06f * e, 14f * (1f - e), 0.55f + 0.45f * e, 0f);
                }
                else if (u < 0.512f)
                {
                    // ③ 大弧盘绕：Apex 绕场大弧扫一圈（右→上→左→下→中），旋转跟随，弧刃拖尾；末段定格 hold
                    float q = PxMath.Seg(u, 0.344f, 0.478f);
                    float hold = PxMath.Seg(u, 0.478f, 0.512f);
                    float ang = -0.52f * PI + 1.92f * PI * q;
                    float r = 74f + 12f * q;
                    float cx = 200f + (float)Math.Cos(ang) * r * 1.10f * (1f - 0.55f * hold);
                    float cy = 208f + (float)Math.Sin(ang) * r * 0.62f * (1f - 0.55f * hold);
                    float rot = (-24f + 62f * q) * (1f - 0.6f * hold);
                    float sc = 0.96f + 0.04f * hold;
                    if (q > 0.02f && hold < 0.4f)
                    {
                        for (int g = 2; g >= 1; g--)
                        {
                            float qg = Math.Max(0f, q - g * 0.055f);
                            float ag = -0.52f * PI + 1.92f * PI * qg;
                            DrawPose(p, P_APEX, 200f + (float)Math.Cos(ag) * r * 1.10f, 208f + (float)Math.Sin(ag) * r * 0.62f, sc, sc, -24f + 62f * qg, 0.15f / g + 0.06f, 0f, true);
                        }
                    }
                    DrawPose(p, P_APEX, cx, cy, sc, sc, rot, 1f, 0f);
                }
                else if (u < 0.532f)
                {
                    // 大弧盘绕 → 环场包场 Dash 过渡（4 帧）
                    float k = PxMath.Seg(u, 0.512f, 0.532f);
                    float e = PxStick.EaseT(PxStick.Ease.Out, k);
                    DrawPose(p, P_APEX, 198f - 26f * e, 210f - 8f * e, 0.94f, 0.94f, -18f * e, 0.22f * (1f - e), 0f, true);
                    DrawPose(p, P_DASH, 214f + 16f * e, 210f + 26f * e, 0.86f, 0.86f, 20f + 14f * e, 0.55f + 0.45f * e, 0f);
                }
                else if (u < 0.638f)
                {
                    // ④ 环场包场：Dash 缩小沿地面大 AOE 环疾走一圈圈出范围（同套暗红阵环同步扩出）
                    float q = PxMath.Seg(u, 0.532f, 0.622f);
                    float hold = PxMath.Seg(u, 0.622f, 0.638f);
                    float ang = -0.5f * PI + 1.85f * PI * q * 0.5f + 1.55f * PI * q;
                    float rx = 128f, ry = 44f;
                    float cx = 200f + (float)Math.Cos(ang) * rx;
                    float cy = 330f + (float)Math.Sin(ang) * ry - 16f;
                    float rot = 10f + 360f * q * 0.55f;
                    float sc = 0.62f;
                    if (q > 0.02f && hold < 0.4f)
                    {
                        for (int g = 2; g >= 1; g--)
                        {
                            float qg = Math.Max(0f, q - g * 0.05f);
                            float ag = -0.5f * PI + 1.85f * PI * qg * 0.5f + 1.55f * PI * qg;
                            DrawPose(p, P_DASH, 200f + (float)Math.Cos(ag) * rx, 330f + (float)Math.Sin(ag) * ry - 16f, sc, sc, 10f + 360f * qg * 0.55f, 0.15f / g + 0.06f, 0f, true);
                        }
                    }
                    DrawPose(p, P_DASH, cx, cy, sc, sc, rot, 1f, 0f);
                }
                else if (u < 0.652f)
                {
                    // 环场 → 旋升 过渡（3~4 帧）
                    float k = PxMath.Seg(u, 0.638f, 0.652f);
                    float e = PxStick.EaseT(PxStick.Ease.Out, k);
                    DrawPose(p, P_DASH, 265f - 14f * e, 252f - 36f * e, 0.78f + 0.14f * e, 0.78f + 0.14f * e, 24f - 20f * e, 0.22f * (1f - e), 0f, true);
                    DrawPose(p, P_DASH, 251f - 10f * e, 218f - 30f * e, 0.90f, 0.90f, 4f - 14f * e, 0.55f + 0.45f * e, 0f);
                }
                else if (u < 0.728f)
                {
                    // ⑤ 旋升：Dash 螺旋上升（自转 + S 摆动），拖影
                    float q = PxMath.Seg(u, 0.652f, 0.728f);
                    float cx = 244f - 26f * q + 16f * (float)Math.Sin(q * PI * 2f);
                    float cy = 214f - 128f * PxMath.OutQuad(q);
                    float rot = -10f - 150f * q;
                    float sc = 0.88f - 0.04f * q;
                    for (int g = 2; g >= 1; g--)
                    {
                        float qg = Math.Max(0f, q - g * 0.07f);
                        DrawPose(p, P_DASH, 244f - 26f * qg + 16f * (float)Math.Sin(qg * PI * 2f), 214f - 128f * PxMath.OutQuad(qg), sc, sc, -10f - 150f * qg, 0.15f / g + 0.06f, 0f, true);
                    }
                    DrawPose(p, P_DASH, cx, cy, sc, sc, rot, 1f, 0f);
                }
                else if (u < 0.742f)
                {
                    // 旋升 → 俯冲 Breath 过渡（3 帧）
                    float k = PxMath.Seg(u, 0.728f, 0.742f);
                    float e = PxStick.EaseT(PxStick.Ease.Out, k);
                    DrawPose(p, P_DASH, 220f - 6f * e, 88f - 4f * e, 0.84f, 0.84f, -160f - 10f * e, 0.22f * (1f - e), 0f, true);
                    DrawPose(p, P_BREATH, 148f + 8f * e, 96f - 6f * e, 0.86f + 0.04f * e, 0.86f + 0.04f * e, -22f + 8f * e, 0.55f + 0.45f * e, 0f);
                }
                else if (u < 0.806f)
                {
                    // 高空俯冲砸落：Breath 由高空斜向砸向落点（加速），拖影 + 斜向速度线
                    float q = PxMath.Seg(u, 0.742f, 0.800f);
                    float e = PxMath.InQuad(q);
                    float cx = 156f + 16f * e;
                    float cy = 90f + 184f * e;
                    float rot = -14f + 8f * e;
                    float sc = 0.90f + 0.16f * e;
                    for (int g = 2; g >= 1; g--)
                    {
                        float qg = Math.Max(0f, q - g * 0.075f);
                        float eg = PxMath.InQuad(qg);
                        DrawPose(p, P_BREATH, 156f + 16f * eg, 90f + 184f * eg, 0.90f + 0.16f * eg, 0.90f + 0.16f * eg, -14f + 8f * eg, 0.16f / g + 0.06f, 0f, true);
                    }
                    DrawPose(p, P_BREATH, cx, cy, sc, sc, rot, 1f, 0f);
                }
                else if (u < 0.878f)
                {
                    // 砸落定格 hold：Breath 落地咬合 + 落点火流扇形火墙（落点反馈）
                    float k = PxMath.Seg(u, 0.806f, 0.826f);
                    float settle = PxMath.Seg(u, 0.806f, 0.820f);
                    float sq = (1f - settle) * 0.0f;
                    float cx = 172f - 2f * k, cy = 274f + 3f * k + (float)Math.Sin(t * 22f) * 1.2f * (1f - k);
                    float sc = 1.06f + 0.02f * (float)Math.Sin(t * 9f);
                    DrawPose(p, P_BREATH, cx, cy, sc, sc, 2f, 1f, 0f);
                    float bp = PxMath.Seg(u, 0.812f, 0.842f) * (1f - PxMath.Seg(u, 0.858f, 0.878f));
                    if (bp > 0.01f) DrawBreath(p, _mouthX, _mouthY, t, bp, 1f, 40f);
                }
                else if (u < 0.892f)
                {
                    // 砸落 → 收势 Apex 过渡（3 帧）
                    float k = PxMath.Seg(u, 0.878f, 0.892f);
                    float e = PxStick.EaseT(PxStick.Ease.Out, k);
                    DrawPose(p, P_BREATH, 170f - 6f * e, 278f + 2f * e, 1.08f, 1.08f, 6f * e, 0.24f * (1f - e), 0f, true);
                    DrawPose(p, P_APEX, 202f, 210f, 0.92f + 0.08f * e, 0.92f + 0.08f * e, -8f * (1f - e), 0.55f + 0.45f * e, 0f);
                }
                else
                {
                    // ⑥ 收势松弛 → 碎裂余烬消散
                    float relax = PxMath.Seg(u, 0.892f, 0.915f);
                    float burn = PxMath.Seg(u, 0.902f, 0.965f);
                    float alpha = 1f - PxMath.Seg(u, 0.93f, 0.978f);
                    DrawPose(p, P_APEX, 202f, 208f + 8f * relax, 1.0f, 0.96f - 0.04f * relax, 0f, alpha, 0f, false, burn);
                }
            }

            // 落点反馈：白线冲击帧（只画在落点，不染龙身）
            DrawLandImpact(p, u, t);

            DrawSparks(p, LandX, LandY - 6f, u, U_LAND, 138f, 83, 1f);
            DrawSparks(p, 170f, 220f, u, 0.226f, 116f, 87, 0.8f);
            DrawEmbers(p, u, t, 202f, 214f);
        }
    }
}
