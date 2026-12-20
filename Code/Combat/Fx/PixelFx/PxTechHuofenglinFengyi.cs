using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 火凤临·凤翼（tq_huofenglin_fengyi）：A 阶「火凤临」技巧 · 专属意象特效。
    /// 意象：一对完整焰翅自背后对称展开——翼骨三段（根→肘→腕→尖）亮线，7 根长飞羽扇形排开、5 根覆羽压在上层；
    /// 凤身水滴形、凤首昂起带三根冠羽与金喙，三条带翎眼的长尾羽呈扇形垂落。
    /// 分镜：中心聚核 → 焰翅展开/凤身成形 → 扇翼下压（贴地热浪环 + 飘落火羽 + 地面焦阵）→ 悬停轻扇、余烬淡出。
    /// 不使用通用星爆；扇翼拍是贴地椭圆热浪环 + 圆盘暖闪。
    /// </summary>
    public sealed class PxTechHuofenglinFengyi : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-huofenglin_fengyi", "火凤临·凤翼", 228, 150, 114, 124, 3.0f, 30, "ground");

        private float _t;

        private static readonly uint C_Hi = PxColor.Hex("#FFEFC0");
        private static readonly uint C_Gold = PxColor.Hex("#FFC83E");
        private static readonly uint C_Bright = PxColor.Hex("#FF8A2A");
        private static readonly uint C_Body = PxColor.Hex("#EE4A1C");
        private static readonly uint C_DarkR = PxColor.Hex("#A82212");
        private static readonly uint C_Edge = PxColor.Hex("#64140A");
        private static readonly uint C_Char = PxColor.Hex("#3A140C");
        private static readonly uint C_Smoke = PxColor.Hex("#8A6A58");

        private const float RoostY = -66f;                  // 凤身中心
        private const float TCore0 = 0.02f, TCore1 = 0.42f; // 聚核
        private const float TWing0 = 0.28f, TWing1 = 1.02f; // 展翼
        private const float TBody0 = 0.46f, TBody1 = 0.92f; // 凤身成形
        private const float TFlap = 1.22f;                  // 扇翼拍

        public void Update(float dt) { _t += dt; }

        private static float Hover(float t)
        {
            float baseY = 0f;
            if (t > TWing1 - 0.1f) baseY += 2.2f * (float)Math.Sin((t - TWing1) * 3.0f);
            baseY += 4.5f * PxStick.Pulse(t, TFlap - 0.05f, 0.08f, 0.10f, 0.26f);
            return baseY;
        }

        public void DrawBack(PxPainter p)
        {
            float t = _t;
            float fade = PxArtBrush.FadeTail(t, 3.0f, 0.34f);
            PxArtBrush.GroundShadow(p, 32f, 7f, C_Char, 0.36f * fade);

            // 展翼：地面渐渐亮起的大阵纹（凤翼投影）
            float arrK = PxMath.Smooth(TWing0 + 0.10f, TWing1, t) * fade;
            if (arrK > 0.02f)
            {
                float wake = 1f - PxMath.Smooth(1.7f, 2.1f, t);
                PxArtBrush.GroundArray(p, 0f, 0.5f, 47f, 10.5f, 12, t * 0.22f, C_DarkR, C_Body, 1.2f, 0.50f * arrK);
                if (wake > 0.02f)
                    PxArtBrush.GroundArray(p, 0f, 0.5f, 30f, 6.5f, 8, -t * 0.35f, C_Bright, C_Gold, 1.0f, 0.48f * arrK * wake);
            }
            // 扇翼拍：贴地椭圆热浪环（2 圈外扩，圆环无刺）
            float fa = t - TFlap;
            if (fa > 0f && fa < 0.75f)
            {
                for (int i = 0; i < 2; i++)
                {
                    float q = (fa - i * 0.10f) / 0.58f;
                    if (q <= 0f || q >= 1f) continue;
                    float rx = 18f + 50f * PxStick.EaseT(PxStick.Ease.Out, q);
                    float ry = 4f + 10f * PxStick.EaseT(PxStick.Ease.Out, q);
                    uint col = i == 0 ? (q < 0.3f ? C_Hi : C_Bright) : C_Body;
                    PxStick.Ring(p, 0f, 0.5f, rx, ry, 2.2f - 1.0f * q, col, 0.82f * (1f - q) * fade);
                }
            }
            // 地面焦红（扇翼后翼下地皮被烤红）
            float scorch = PxMath.Smooth(TFlap, TFlap + 0.22f, t) * fade;
            if (scorch > 0.02f)
            {
                float cool = 1f - 0.55f * PxMath.Smooth(TFlap + 0.4f, 2.4f, t);
                p.Ellipse(0f, 1f, 34f, 7.5f, C_DarkR, 0.28f * scorch * cool);
                p.Ellipse(0f, 0.4f, 22f, 4.6f, C_Body, 0.16f * scorch * cool * (0.75f + 0.25f * (float)Math.Sin(t * 4f)));
            }
        }

        public void Draw(PxPainter p)
        {
            float t = _t;
            if (t < 0.02f) return;
            float fade = PxArtBrush.FadeTail(t, 3.0f, 0.34f);
            float hy = Hover(t);
            DrawCore(p, t, fade);
            DrawWings(p, t, fade, hy);
            DrawBody(p, t, fade, hy);
            DrawFlapFx(p, t, fade);
        }

        // ---------- 1. 中心聚核（蓄势：热流弧向内收） ----------
        private void DrawCore(PxPainter p, float t, float fade)
        {
            float g = PxMath.Smooth(TCore0, TCore1, t) * (1f - PxMath.Smooth(TWing0 + 0.35f, TWing1, t));
            if (g <= 0.02f) return;
            for (int i = 0; i < 10; i++)
            {
                float a = PxMath.TAU * i / 10f + t * 1.4f;
                float u = PxMath.Fract(t * 1.5f + i * 0.17f);
                float r = 44f * (1f - u) * (0.7f + 0.3f * g);
                float x = (float)Math.Cos(a) * r, y = RoostY + (float)Math.Sin(a) * r * 0.85f;
                p.Dot(x, y, u < 0.45f ? C_Hi : C_Gold, 0.9f * g * fade);
                float a2 = a - 0.22f;
                float r2 = r + 5f;
                p.Line(x, y, (float)Math.Cos(a2) * r2, RoostY + (float)Math.Sin(a2) * r2 * 0.85f, C_Bright, 0.62f * g * fade);
            }
            float r0 = 4f + 7f * g + 1.0f * (float)Math.Sin(t * 18f);
            PxArtBrush.Bloom(p, 0f, RoostY, r0, C_DarkR, C_Body, C_Hi, 0.82f * g * fade);
        }

        // ---------- 2. 双翼：覆羽 + 飞羽 + 翼骨 ----------
        private static void Joint(int sf, float o, float hy, out float x, out float y)
        {
            // sf=0 根 / 1 肘 / 2 腕 / 3 尖（右翼），o=展开度；折叠时缩在凤背后上方
            float[] fx = { 6f, 12f, 15f, 14f }, fy = { -70f, -85f, -96f, -100f };
            float[] sx = { 6f, 26f, 41f, 77f }, sy = { -72f, -89f, -95f, -78f };
            x = PxMath.Lerp(fx[sf], sx[sf], o);
            y = PxMath.Lerp(fy[sf], sy[sf], o) + hy;
            if (sf >= 2) y += 3f * (float)Math.Sin(o * Math.PI);
        }

        private void DrawWings(PxPainter p, float t, float fade, float hy)
        {
            if (t < TWing0) return;
            float o = PxStick.EaseT(PxStick.Ease.Out, PxMath.Seg(t, TWing0, TWing1));
            float flap = PxStick.Pulse(t, TFlap, 0.09f, 0.14f, 0.30f);
            float hoverFlap = 0.10f * (float)Math.Sin((t - TWing1) * 3.0f) * PxMath.Seg(t, TWing1, TWing1 + 0.2f);
            float wingK = PxMath.Smooth(TWing0, TWing0 + 0.12f, t) * fade;

            for (int side = -1; side <= 1; side += 2)
            {
                float rx, ry, ex, ey, wx, wy, tx, ty;
                Joint(0, o, hy, out rx, out ry); Joint(1, o, hy, out ex, out ey);
                Joint(2, o, hy, out wx, out wy); Joint(3, o, hy, out tx, out ty);
                // 扇翼：腕部整体下压、尖端向外展开
                float press = flap * 0.30f + hoverFlap;
                float wx2 = wx + (tx - wx) * 0.25f * press;
                float wy2 = wy + 9f * press;
                float tx2 = tx + 5f * flap;
                float ty2 = ty + 22f * press;
                float ex2 = ex + 3f * press, ey2 = ey + 5f * press;

                // 2a. 覆羽（5 根，沿肘→腕，短羽压在上层）
                for (int i = 0; i < 3; i++)
                {
                    float u = i / 2f;
                    float g = PxMath.Clamp((o - 0.10f * u) / 0.72f);
                    if (g <= 0.02f) continue;
                    float bx = PxMath.Lerp(ex2, wx2, u) * side;
                    float by = PxMath.Lerp(ey2, wy2, u) + 1f;
                    float baseAng = -0.70f + 0.64f * u + 0.30f * press;
                    float ang = side > 0 ? baseAng : (float)Math.PI - baseAng;
                    float len = (10f + 6f * u) * g;
                    uint tip = i >= 1 ? C_Bright : C_Body;
                    PxArtBrush.Feather(p, bx, by, ang, len, 1.5f, side * (-2.0f + 1.0f * u), C_DarkR, C_Body, tip, C_DarkR, 0.96f * wingK);
                }
                // 2b. 主飞羽（7 根，沿腕→尖扇形排开，长而尖）
                for (int i = 0; i < 6; i++)
                {
                    float u = i / 5f;
                    float g = PxMath.Clamp((o - 0.16f * u) / 0.70f);
                    if (g <= 0.02f) continue;
                    float bx = PxMath.Lerp(wx2, tx2, u * 0.90f) * side;
                    float by = PxMath.Lerp(wy2, ty2, u * 0.90f) + 0.5f;
                    float baseAng = -0.46f + 1.02f * u + 0.34f * press;
                    float ang = side > 0 ? baseAng : (float)Math.PI - baseAng;
                    float len = (26f + 6f * (float)Math.Sin(u * Math.PI * 0.9f)) * g;
                    float curve = side * (-5.0f + 2.6f * u);
                    if (flap > 0.05f)
                        PxStick.Fade(p, 0.36f * flap, () =>
                            PxArtBrush.Feather(p, bx, by + 4f, ang - side * 0.10f, len, 1.5f, curve, C_DarkR, C_Body, C_Bright, C_DarkR, 0.95f * wingK));
                    uint mid = i == 0 ? C_Bright : C_Body;
                    uint tip = (i == 0 || i == 5) ? C_Gold : C_Bright;
                    uint shaft = i == 2 ? C_Gold : C_DarkR;
                    PxArtBrush.Feather(p, bx, by, ang, len, 1.6f, curve, C_DarkR, mid, tip, shaft, 1f * wingK);
                }
                // 2c. 翼骨亮线：根→肘→腕→尖（发光描边，骨节处亮珠）
                float bk = o * wingK;
                if (bk > 0.02f)
                {
                    PxStick.Fade(p, bk, () =>
                    {
                        float[] bxs = { rx * side, ex2 * side, wx2 * side, tx2 * side };
                        float[] bys = { ry, ey2, wy2, ty2 };
                        for (int i = 0; i < 3; i++)
                        {
                            p.GlowLine(bxs[i], bys[i], bxs[i + 1], bys[i + 1], 2.8f, C_Body, 0.18f);
                            p.Line(bxs[i], bys[i], bxs[i + 1], bys[i + 1], C_Bright, 0.98f);
                            p.Line(bxs[i], bys[i] - 1f, bxs[i + 1], bys[i + 1] - 1f, C_Gold, 0.72f);
                        }
                        for (int i = 1; i < 3; i++)
                        {
                            p.Circle(bxs[i], bys[i], 2.4f, C_Edge, 0.95f);
                            p.Circle(bxs[i], bys[i], 1.6f, C_Gold, 1f);
                            p.Dot(bxs[i] - 0.4f, bys[i] - 0.5f, C_Hi, 1f);
                        }
                    });
                }
            }
        }

        // ---------- 3. 凤身 / 凤首 / 冠羽 / 尾羽 ----------
        private void DrawBody(PxPainter p, float t, float fade, float hy)
        {
            float b = PxMath.Clamp((t - TBody0) / (TBody1 - TBody0));
            if (b <= 0.01f) return;
            float g = PxStick.EaseT(PxStick.Ease.OutBack, b);
            float k = fade * PxMath.Smooth(0f, 0.35f, b);
            float cy = RoostY + hy;

            PxStick.Fade(p, k, () =>
            {
                // 3a. 三条长尾羽（扇形垂落，带翎眼），先画在身后
                float tailG = PxStick.EaseT(PxStick.Ease.Out, PxMath.Seg(t, TBody0 + 0.12f, TBody1 + 0.34f));
                if (tailG > 0.02f)
                {
                    float sway = 2.4f * (float)Math.Sin(t * 2.4f);
                    // 凤首朝右，尾羽向身后（左下）拖成一束流动的焰尾，不等长不平行
                    float[] tAng = { 1.92f, 2.28f, 2.66f };
                    float[] tLen = { 24f, 34f, 28f };
                    float[] tCur = { 7f + sway, -6f + sway, 8f + sway };
                    for (int i = 0; i < 3; i++)
                    {
                        float len = tLen[i] * tailG;
                        float bx = -2f, by = cy + 12f;
                        PxArtBrush.Feather(p, bx, by, tAng[i], len, 2.2f, tCur[i], C_DarkR, C_Body, C_Bright, C_Body, 0.96f);
                        // 尾羽尖的翎眼（小椭圆，顺着羽向，别做成圆脚）
                        if (tailG > 0.62f)
                        {
                            float dxE = (float)Math.Cos(tAng[i]), dyE = (float)Math.Sin(tAng[i]);
                            float nx = -dyE, ny = dxE;
                            float bend = tCur[i];
                            float exx = bx + dxE * len * 0.80f + nx * bend, eyy = by + dyE * len * 0.80f + ny * bend;
                            p.Circle(exx, eyy, 2.3f, C_Edge, 0.92f);
                            p.Ellipse(exx, eyy, 1.9f, 1.4f, C_Gold, 0.98f);
                            p.Dot(exx, eyy, C_Body, 1f);
                            p.Dot(exx - 0.4f, eyy - 0.5f, C_Hi, 1f);
                            p.Glow(exx, eyy, 4f, C_Gold, 0.14f);
                        }
                    }
                }

                // 3b. 凤身：水滴形三层色（左亮右暗）
                float bw = 8.5f * g, bh = 16.5f * g;
                p.Ellipse(0f, cy, bw + 1.2f, bh + 1.2f, C_Edge, 0.96f);
                p.Ellipse(0f, cy, bw, bh, C_DarkR, 0.98f);
                p.Ellipse(-1.0f, cy - 0.8f, bw * 0.84f, bh * 0.92f, C_Body, 0.98f);
                p.Ellipse(-2.2f, cy - 2.6f, bw * 0.56f, bh * 0.68f, C_Bright, 0.95f);
                p.Ellipse(-2.8f, cy - 4.2f, bw * 0.30f, bh * 0.42f, C_Gold, 0.9f);
                p.Ellipse(-2.6f, cy - 3.6f, bw * 0.15f, bh * 0.20f, C_Hi, 0.85f);
                // 胸腹羽纹：三道弧线
                for (int i = 0; i < 3; i++)
                {
                    float yy = cy + 2f + i * 4.6f;
                    p.Line(-bw * 0.55f, yy, bw * 0.15f, yy + 1.4f, C_DarkR, 0.6f);
                    p.Line(-bw * 0.38f, yy + 1.4f, bw * 0.34f, yy + 2.6f, C_Gold, 0.42f);
                }
                p.Glow(0f, cy - 2f, 16f, C_Body, 0.14f);

                // 3c. 颈 + 头：自身上端昂起，凤首朝右
                float nk = PxMath.Smooth(0.55f, 1f, b);
                if (nk > 0.02f)
                {
                    float hx = 3f + 0.8f * (float)Math.Sin(t * 2.2f), hyy = cy - 31f * nk + 1.2f * (float)Math.Sin(t * 2.0f);
                    float[] nx = { 0f, -0.4f, 0.4f, 1.8f, hx };
                    float[] ny = { cy - 11f, cy - 17f, cy - 23f, cy - 28f, hyy };
                    for (int i = 0; i < nx.Length - 1; i++)
                    {
                        float tl = PxMath.Lerp(5.2f, 3.8f, i / 3f);
                        for (int th = -2; th <= 2; th++)
                        {
                            if (Math.Abs(th) == 2) continue;
                            float off = th * tl * 0.36f;
                            p.Line(nx[i] + off * 0.35f, ny[i] + off, nx[i + 1] + off * 0.35f, ny[i + 1] + off,
                                th == -1 ? C_Edge : th == 1 ? C_DarkR : C_Body, 0.97f);
                        }
                        p.Line(nx[i] - 0.6f, ny[i], nx[i + 1] - 0.6f, ny[i + 1], C_Bright, 0.9f);
                    }
                    // 头（圆润水滴，面向右）
                    float hx2 = hx + 1.0f, hy2 = hyy - 1.2f;
                    p.Circle(hx2, hy2, 6.6f, C_Edge, 0.97f);
                    p.Circle(hx2, hy2, 5.6f, C_DarkR, 0.98f);
                    p.Circle(hx2 - 0.5f, hy2 - 0.7f, 4.6f, C_Body, 0.98f);
                    p.Circle(hx2 - 0.9f, hy2 - 1.4f, 3.0f, C_Bright, 0.95f);
                    p.Circle(hx2 - 1.2f, hy2 - 1.8f, 1.5f, C_Gold, 0.95f);
                    // 金喙（向右下钩）
                    p.Poly(new[] { new[] { hx2 + 4.2f, hy2 - 1.8f }, new[] { hx2 + 13.5f, hy2 + 0.8f }, new[] { hx2 + 4.4f, hy2 + 2.2f } }, C_Edge, 0.96f);
                    p.Poly(new[] { new[] { hx2 + 4.6f, hy2 - 1.0f }, new[] { hx2 + 12.0f, hy2 + 0.7f }, new[] { hx2 + 4.6f, hy2 + 1.4f } }, C_Gold, 1f);
                    p.Line(hx2 + 5.2f, hy2 - 0.3f, hx2 + 10.6f, hy2 + 0.5f, C_Hi, 0.85f);
                    // 凤眼（金圈黑瞳 + 白眼点）
                    float exx = hx2 + 1.5f, eyy = hy2 - 1.9f;
                    p.Circle(exx, eyy, 1.9f, C_Edge, 0.95f);
                    p.Circle(exx, eyy, 1.3f, C_Gold, 1f);
                    p.Dot(exx + 0.2f, eyy, C_Edge, 0.95f);
                    p.Dot(exx - 0.3f, eyy - 0.5f, C_Hi, 0.95f);
                    // 三根冠羽（向上后掠，短而细）
                    float[] cAng = { -1.95f, -1.62f, -1.30f };
                    float[] cLen = { 10f, 13f, 10f };
                    for (int i = 0; i < 3; i++)
                    {
                        PxArtBrush.Feather(p, hx2 - 1.2f, hy2 - 5.0f, cAng[i], cLen[i] * nk, 1.7f, -1.8f + i * 0.5f, C_DarkR, C_Body, C_Gold, C_Bright, 0.96f);
                        p.Dot(hx2 - 1.2f + (float)Math.Cos(cAng[i]) * cLen[i] * nk, hy2 - 5.0f + (float)Math.Sin(cAng[i]) * cLen[i] * nk, C_Hi, 0.9f);
                    }
                    // 颊后一撮短羽
                    PxArtBrush.Feather(p, hx2 - 4.6f, hy2 + 0.8f, 2.75f, 9f * nk, 1.8f, 1.4f, C_DarkR, C_Body, C_Bright, C_Bright, 0.9f);
                    p.Glow(hx2, hy2, 10f, C_Bright, 0.16f);
                }
            });
        }

        // ---------- 4. 扇翼拍：飘落火羽 + 下压气浪线 + 余烬 + 暖闪 ----------
        private void DrawFlapFx(PxPainter p, float t, float fade)
        {
            float fa = t - TFlap;
            // 扇翼瞬间的圆盘暖闪（非星爆，无刺）
            if (fa > -0.02f && fa < 0.22f)
            {
                float q = Math.Max(0f, fa) / 0.22f;
                PxArtBrush.Bloom(p, 0f, RoostY - 6f, 15f * (1f - q) + 5f, C_DarkR, C_Body, C_Hi, (1f - q) * 0.42f * fade);
            }
            // 翼下下压气浪线（从翼缘向下压的短直线，不是放射星爆）
            float pk = PxMath.Seg(fa, 0f, 0.08f) * (1f - PxMath.Seg(fa, 0.20f, 0.42f));
            if (pk > 0.02f)
            {
                for (int i = 0; i < 8; i++)
                {
                    float u = i / 7f;
                    float x = -64f + 128f * u;
                    float arch = 12f * (float)Math.Sin(u * Math.PI);
                    float y0 = -40f + arch + 6f * (1f - (float)Math.Sin(u * Math.PI));
                    float len = 14f + 7f * (float)Math.Sin(u * Math.PI);
                    p.Line(x, y0, x + (u - 0.5f) * 6f, y0 + len * (0.4f + 0.6f * pk), u % 3 == 0 ? C_Hi : C_Bright, 0.6f * pk * fade);
                }
            }
            // 扇翼后飘落的火羽（9 根，旋转下落）
            if (fa > 0.02f)
            {
                for (int i = 0; i < 7; i++)
                {
                    float a0 = 0.02f + 0.06f * i;
                    float ag = fa - a0;
                    if (ag <= 0f) continue;
                    float life = 1.05f + 0.30f * PxStick.H(71, i, 1);
                    if (ag > life) continue;
                    float u = ag / life;
                    float x0 = -66f + 132f * PxStick.H(71, i, 2);
                    float x = x0 + 12f * (float)Math.Sin(ag * 4.2f + i * 1.4f) + (x0 < 0 ? -1 : 1) * 9f * ag;
                    float y = -48f - 8f * PxStick.H(71, i, 3) + 66f * u + 8f * u * u;
                    if (y > 16f) y = 16f;
                    float lk = (1f - PxMath.Smooth(0.62f, 1f, u)) * fade;
                    if (lk <= 0.03f) continue;
                    float ang = 1.57f + 0.9f * (float)Math.Sin(ag * 5.2f + i * 1.1f);
                    float len = 8f + 3.5f * PxStick.H(71, i, 4);
                    uint tip = u < 0.45f ? C_Gold : C_Body;
                    PxArtBrush.Feather(p, x, y, ang, len, 1.7f, 1.4f * (float)Math.Sin(ag * 6f + i), C_DarkR, C_Body, tip, C_Bright, 0.94f * lk);
                    if (u < 0.5f) { p.Dot(x + 0.8f, y - 0.6f, C_Hi, 0.8f * lk); }
                }
            }
            // 悬停余烬（持续上升的小火星与灰烟丝）
            float emK = PxMath.Smooth(TWing1 - 0.2f, TWing1 + 0.1f, t) * fade;
            if (emK > 0.02f)
            {
                for (int i = 0; i < 12; i++)
                {
                    float per = 0.85f + 0.45f * PxStick.H(73, i, 1);
                    float ph = PxMath.Fract(t / per + PxStick.H(73, i, 2));
                    if (ph < 0.06f) continue;
                    float u = (ph - 0.06f) / 0.94f;
                    float x0 = -64f + 128f * PxStick.H(73, i, 3);
                    float x = x0 + 5f * (float)Math.Sin(u * 5.5f + i * 1.2f);
                    float y = -10f - 88f * u;
                    float ek = (1f - u) * (1f - u * 0.35f) * emK;
                    uint col = u < 0.3f ? C_Hi : u < 0.65f ? C_Gold : C_Bright;
                    p.Dot(x, y, col, PxMath.Clamp(ek * 1.25f, 0f, 1f));
                }
                // 两缕翼缘烟丝
                for (int i = 0; i < 2; i++)
                {
                    float ph = PxMath.Fract((t - TFlap) / 1.2f + i * 0.47f);
                    if (t > TFlap && ph > 0.04f && ph < 0.92f)
                        PxArtBrush.Smoke(p, -30f + i * 60f, -8f, (ph - 0.04f) / 0.88f, 0.7f * emK, 77 + i, C_Smoke, 30f);
                }
            }
        }
    }
}