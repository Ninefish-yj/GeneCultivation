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
            if (u > 0.15f && u < 0.225f) { PxStick.Shake(t, 0.15f * 6f, 0.45f, 1.6f, 3, out dx, out dy); _shx += dx; _shy += dy; }
            if (u > 0.272f && u < 0.345f) { PxStick.Shake(t, 0.272f * 6f, 0.28f, 4.5f, 11, out dx, out dy); _shx += dx; _shy += dy; }
            if (u > 0.425f && u < 0.53f) { PxStick.Shake(t, 0.425f * 6f, 0.40f, 5f, 23, out dx, out dy); _shx += dx; _shy += dy; }
            if (u > 0.578f && u < 0.64f) { PxStick.Shake(t, 0.578f * 6f, 0.26f, 4.5f, 37, out dx, out dy); _shx += dx; _shy += dy; }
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

        // ---------- 细线法阵（实线环 + 刻度 + 小篆纹，暗红低饱和，无点阵无大圆） ----------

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

        private void DrawArray(PxPainter p, float cx, float cy, float rx, float ry, float a, float spin, bool bright)
        {
            if (a <= 0.02f) return;
            uint c1 = bright ? PxColor.Rgb(190, 64, 34) : PxColor.Rgb(118, 30, 24);
            uint c2 = bright ? PxColor.Rgb(232, 116, 40) : PxColor.Rgb(146, 42, 28);
            int n = 96;
            DrawArcPx(p, cx, cy, rx, ry, 0f, PxStick.Tau, c1, n);
            DrawArcPx(p, cx, cy, rx * 0.82f, ry * 0.82f, 0f, PxStick.Tau, c1, n);
            DrawArcPx(p, cx, cy, rx * 0.50f, ry * 0.50f, spin, spin + PxStick.Tau, c2, n);
            DrawArcPx(p, cx, cy, rx * 0.42f, ry * 0.42f, -spin, -spin + PxStick.Tau, c1, 48);
            // 刻度
            for (int i = 0; i < 24; i++)
            {
                float ang = PxStick.Tau * i / 24f + spin;
                float c = (float)Math.Cos(ang), s = (float)Math.Sin(ang);
                float r0 = i % 3 == 0 ? 0.70f : 0.86f;
                p.Line(cx + c * rx * r0, cy + s * ry * r0, cx + c * rx * 0.985f, cy + s * ry * 0.985f, i % 3 == 0 ? c2 : c1, 1f);
            }
            // 小篆纹（8 枚 4×5 像素印章式小纹，沿阵环分布）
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
            float env = PxMath.Seg(u, 0.0f, 0.04f) * (1f - PxMath.Seg(u, 0.20f, 0.255f));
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
                    // 逆向抵消行波摆动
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
            DrawFanWall(p, mouthX + _shx + (float)Math.Cos(dir) * reach, mouthY + _shy + (float)Math.Sin(dir) * reach, dir, t, alpha);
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
            DrawFireCloud(p, fx + (float)Math.Cos(dir) * 16f, fy + (float)Math.Sin(dir) * 16f, 38f, 1f, alpha * 0.95f, 0f, 0.85f);
        }

        // ---------- 爆燃火云（色块火团：扁平不规则焰团，不是红球串） ----------

        private void DrawFireCloud(PxPainter p, float cx, float cy, float r, float age, float alpha, float hotK, float flat)
        {
            if (alpha <= 0.01f || r < 1f) return;
            int n = 22;
            for (int layer = 0; layer < 4; layer++)
            {
                for (int i = 0; i < n; i++)
                {
                    float ang = PxStick.H(51, i, 1) * PxStick.Tau;
                    float rad = r * (0.10f + 0.82f * PxStick.H(51, i, 2)) * (0.5f + 0.5f * age);
                    float br = r * (0.16f + 0.20f * PxStick.H(51, i, 3)) * (1.05f - 0.30f * age);
                    float x = cx + (float)Math.Cos(ang) * rad + (layer * 0.6f);
                    float y = cy + (float)Math.Sin(ang) * rad * flat;
                    if (layer == 0) p.Disc(x, y, br * 1.08f, PxColor.Mix(DKR, RED, 0.55f), alpha);
                    else if (layer == 1) p.Disc(x - br * 0.10f, y - br * 0.10f, br * 0.80f, PxColor.Mix(RED, ORA, 0.35f + hotK * 0.3f), alpha);
                    else if (layer == 2) p.Disc(x - br * 0.16f, y - br * 0.16f, br * 0.52f, PxColor.Mix(ORA, HOT, hotK * 0.45f), alpha);
                    else if (br > 5f) p.Disc(x - br * 0.20f, y - br * 0.20f, br * 0.26f, PxColor.Mix(YEL, WHT, hotK), alpha);
                }
            }
        }

        // ---------- 冲击波细环 / 火星余烬 ----------

        private void DrawShock(PxPainter p, float u0, float cx, float cy, float r1, float dur, float maxA, uint col)
        {
            float u = PxMath.Clamp(_t / Duration);
            float q = (u - u0) / dur;
            if (q <= 0f || q >= 1f) return;
            float r = 26f + (r1 - 26f) * PxMath.OutCubic(q);
            float a = maxA * (1f - q) * (1f - q);
            PxStick.Ring(p, cx + _shx, cy + _shy, r, r * 0.62f, 1.6f + (1f - q), PxColor.Mix(col, WHT, 0.35f), a);
            PxStick.Ring(p, cx + _shx, cy + _shy, r * 0.86f, r * 0.86f * 0.62f, 1.2f, YEL, a * 0.75f);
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

        private void DrawBackShow(PxPainter p, float u, float frame)
        {
            float t = _t;
            float arr = PxMath.Seg(u, 0.0f, 0.045f) * (1f - PxMath.Seg(u, 0.875f, 0.985f));
            if (arr > 0.02f)
            {
                bool bright = u > 0.425f && u < 0.62f;
                DrawArray(p, 200f, 368f, 112f, 21f, arr, t * 0.35f, bright);
            }
            DrawSwirl(p, 200f, 278f, t, u);
            DrawShock(p, 0.428f, 214f, 206f, 172f, 0.30f, 0.95f, ORA);
            DrawShock(p, 0.280f, 220f, 224f, 128f, 0.20f, 0.6f, RED);
            DrawShock(p, 0.580f, 292f, 266f, 132f, 0.28f, 0.9f, ORA);
            float bq = (u - 0.43f) / 0.125f;
            if (bq > 0f && bq < 1f)
                DrawFireCloud(p, 218f, 200f, 72f + 22f * bq, bq, (1f - PxMath.Seg(bq, 0.5f, 1f)) * 0.95f, FlashK(frame), 0.95f);
        }

        private void DrawShow(PxPainter p, float u, float frame)
        {
            float t = _t;
            UpdateShake(t, u);
            float hotK = FlashK(frame);

            // 速度线（弹射 / 冲顶）
            float sp = PxMath.Seg(u, 0.268f, 0.288f) * (1f - PxMath.Seg(u, 0.365f, 0.40f));
            if (sp > 0.02f)
                PxStick.SpeedLines(p, 200f + _shx, 226f + _shy, 0.62f, -0.78f, 300f, 210f, 20, 5, YEL, sp * 0.9f);

            // 月牙焰刃（弹射拖尾）
            float cr = PxMath.Seg(u, 0.272f, 0.29f) * (1f - PxMath.Seg(u, 0.36f, 0.398f));
            if (cr > 0.03f)
            {
                float sweep = PxMath.Seg(u, 0.275f, 0.36f);
                float a0 = -2.0f + sweep * 1.2f;
                PxStick.Crescent(p, 198f + _shx, 220f + _shy, 128f, a0, a0 + 1.2f, 15f, 0.92f, WHT, YEL, ORA, cr * 0.95f, 3, 0.09f, 0.55f);
                PxStick.Crescent(p, 176f + _shx, 250f + _shy, 96f, a0 + 0.55f, a0 + 1.45f, 10f, 0.86f, HOT, ORA, RED, cr * 0.8f, 2, 0.10f, 0.5f);
            }

            // ===== 姿态时间轴 =====
            if (u >= 0.045f && u < 0.945f)
            {
                if (u < 0.222f)
                {
                    // 盘卷蓄势：显形 → hold → 压紧 squash hold → 微抬
                    float inK = PxMath.Seg(u, 0.05f, 0.10f);
                    float sq = PxMath.Seg(u, 0.155f, 0.18f);
                    float lift = PxMath.Seg(u, 0.205f, 0.222f);
                    float sc = 0.84f + 0.16f * PxMath.OutBack(inK);
                    float sx = 1f + 0.13f * sq, sy = 1f - 0.15f * sq;
                    float cy = 256f + 9f * sq - 11f * lift + (float)Math.Sin(t * 5f) * 1.2f;
                    float cx = 200f;
                    float rot = -9f * lift;
                    DrawPose(p, P_COIL, cx, cy, sx, sy, rot, inK, hotK);
                }
                else if (u < 0.272f)
                {
                    // 昂首：硬切 Apex 姿态（头高抬）+ 小冲击帧
                    float k = PxMath.Seg(u, 0.222f, 0.238f);
                    float sc = 0.92f + 0.10f * PxMath.OutBack(k);
                    float jit = (float)Math.Sin(t * 26f) * 1.5f * (1f - PxMath.Seg(u, 0.24f, 0.26f));
                    DrawPose(p, P_APEX, 200f + jit, 236f, sc, sc, -5f * (1f - k), 1f, hotK);
                }
                else if (u < 0.374f)
                {
                    // 弹射冲刺：Dash 姿态沿右上方向两段跳切 + 残影 + 拉伸
                    bool seg2 = u >= 0.312f;
                    bool seg3 = u >= 0.342f;
                    float cx = seg3 ? 236f : seg2 ? 236f : 200f + 36f * PxMath.OutQuad(PxMath.Seg(u, 0.272f, 0.312f));
                    float cy = seg3 ? 168f : seg2 ? 190f : 232f - 42f * PxMath.OutQuad(PxMath.Seg(u, 0.272f, 0.312f));
                    float rot = seg3 ? -16f : seg2 ? 4f : -6f;
                    float sx = seg3 ? 1.10f : 1.06f, sy = 0.97f;
                    float sc = seg3 ? 0.94f : 1.0f;
                    // 多段残影（身后错位橙红剪影）
                    for (int g = 2; g >= 1; g--)
                    {
                        float lag = g * (seg3 ? 17f : 19f);
                        DrawPose(p, P_DASH, cx - 0.55f * lag, cy + 0.83f * lag, sx, sy, rot, 0.30f / g + 0.10f, 0f, true);
                    }
                    DrawPose(p, P_DASH, cx, cy, sx, sy, rot, 1f, hotK * 0.6f);
                }
                else if (u < 0.52f)
                {
                    // 顶点盘踞：Apex 硬切 → 压紧 hold → 炸开（放大 + 白闪）
                    float sq = PxMath.Seg(u, 0.395f, 0.415f) * (1f - PxMath.Seg(u, 0.432f, 0.442f));
                    float burst = PxMath.Seg(u, 0.435f, 0.452f);
                    float settle = PxMath.Seg(u, 0.475f, 0.52f);
                    float sc = 1.0f + 0.015f * (float)Math.Sin(t * 4f) + 0.10f * PxMath.OutBack(burst) - 0.09f * settle;
                    float sx = 1f + 0.08f * sq, sy = 1f - 0.12f * sq;
                    float cy = 206f + 6f * sq - 4f * burst + 6f * settle;
                    float cx = 204f + 10f * burst - 4f * settle;
                    DrawPose(p, P_APEX, cx, cy, sx, sy, 6f * burst, 1f, hotK);
                }
                else if (u < 0.578f)
                {
                    // 后弓蓄息：Apex 收紧后拉（口微张蓄力）hold
                    float k = PxMath.Seg(u, 0.52f, 0.545f);
                    float sc = 1.0f - 0.07f * PxMath.OutQuad(k) + 0.012f * (float)Math.Sin(t * 30f) * k;
                    DrawPose(p, P_APEX, 198f - 8f * k, 206f + 3f * k, 0.96f, 1.0f, -5f * k, 1f, 0.15f + 0.3f * k);
                }
                else if (u < 0.80f)
                {
                    // 喷息：Breath 姿态硬切前探（放大冲前）→ hold + 火流 + 火墙
                    float snap = PxMath.Seg(u, 0.578f, 0.598f);
                    float push = PxMath.OutBack(snap);
                    float back = PxMath.Seg(u, 0.748f, 0.80f);
                    float cx = 154f + 12f * push - 4f * back;
                    float cy = 202f - 6f * push + 3f * back + (float)Math.Sin(t * 9f) * 1.2f;
                    float sc = 0.98f + 0.09f * push - 0.05f * back;
                    // 前一姿态（后弓 Apex）1~2 帧残影
                    if (u < 0.60f)
                    {
                        DrawPose(p, P_APEX, 150f, 204f, 0.96f, 1.0f, -5f, 0.5f * (1f - snap), 0f, true);
                    }
                    DrawPose(p, P_BREATH, cx, cy, sc, sc, 2f * push, 1f, hotK * 0.5f);
                    float bp = PxMath.Seg(u, 0.585f, 0.635f) * (1f - PxMath.Seg(u, 0.748f, 0.782f));
                    if (bp > 0.01f)
                    {
                        PxStick.SpeedLines(p, _mouthX + 34f, _mouthY + 30f, 0.72f, 0.69f, 140f, 96f, 10, 17, HOT, bp * 0.8f);
                        DrawBreath(p, _mouthX, _mouthY, t, bp, 1f, 42f);
                    }
                    DrawSparks(p, _mouthX + 34f, _mouthY + 30f, u, 0.585f, 96f, 71, 0.9f);
                }
                else
                {
                    // 收势：Apex 松弛 → 碎裂消散
                    float relax = PxMath.Seg(u, 0.80f, 0.845f);
                    float burn = PxMath.Seg(u, 0.85f, 0.94f);
                    float alpha = 1f - PxMath.Seg(u, 0.88f, 0.942f);
                    float sc = 1.0f - 0.05f * relax;
                    DrawPose(p, P_APEX, 204f, 206f + 8f * relax, 1.0f, 0.96f - 0.04f * relax, 0f, alpha, 0f, false, burn, 0.1f * relax);
                }
            }

            // 冲击帧（白闪锯齿爆 + 放射线）
            PxStick.Impact(p, 238f + _shx, 150f + _shy, t, 42f / 30f, 34f, 1f, WHT, YEL, HOT, 61, 8, 0.14f);
            PxStick.Impact(p, 244f + _shx, 186f + _shy, t, 49f / 30f, 40f, 1f, WHT, YEL, ORA, 62, 9, 0.15f);
            PxStick.Impact(p, 214f + _shx, 202f + _shy, t, 77f / 30f, 122f, 1f, WHT, HOT, YEL, 63, 12, 0.26f);
            PxStick.Impact(p, 286f + _shx, 264f + _shy, t, 104f / 30f, 60f, 0.95f, WHT, HOT, YEL, 64, 11, 0.22f);

            DrawSparks(p, 214f, 202f, u, 0.435f, 150f, 83, 1f);
            DrawSparks(p, 244f, 186f, u, 0.275f, 110f, 87, 0.8f);
            DrawEmbers(p, u, t, 204f, 210f);
        }
    }
}
