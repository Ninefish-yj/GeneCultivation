using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 火蛇·蹿咬（tq_huoshe_cuanyao）：B 阶「火蛇」技巧 · 专属意象特效。
    /// 意象：前臂上的火蛇纹路发亮，一条 S 形游走的火蛇从臂膀蹿出，圆节蛇身、亮脊线、鳞点、暗红描边，
    /// 三角蛇头张颚露毒牙、吐分叉信子，前探一咬后缩回纹路里。
    /// 分镜：臂膀蛇纹蓄亮 → 火蛇沿 S 线蹿出 → 咬合「牙咬爆」（齿痕弧环 + 楔形咬痕 + 鳞屑）→ 缩回皮里/余烟。
    /// 不使用通用星爆；命中形态是牙咬爆（上下齿痕弧 + 咬点楔印 + 暖芯圆闪）。
    /// </summary>
    public sealed class PxTechHuosheCuanyao : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-huoshe_cuanyao", "火蛇·蹿咬", 204, 136, 102, 112, 1.6f, 30, "ground");

        private float _t;

        private static readonly uint C_Hi = PxColor.Hex("#FFF0C4");
        private static readonly uint C_Gold = PxColor.Hex("#FFC24A");
        private static readonly uint C_Bright = PxColor.Hex("#FF8A2A");
        private static readonly uint C_Body = PxColor.Hex("#E8461E");
        private static readonly uint C_DarkR = PxColor.Hex("#9A1E10");
        private static readonly uint C_Edge = PxColor.Hex("#5A120A");
        private static readonly uint C_Arm = PxColor.Hex("#8A4A30");
        private static readonly uint C_ArmD = PxColor.Hex("#5E2E1E");
        private static readonly uint C_ArmH = PxColor.Hex("#B06A44");
        private static readonly uint C_Char = PxColor.Hex("#3A140C");
        private static readonly uint C_Smoke = PxColor.Hex("#8A6A58");

        private const float TOut0 = 0.22f, TOut1 = 0.62f;     // 蹿出
        private const float THit = 0.70f;                      // 咬合
        private const float TBack0 = 0.88f, TBack1 = 1.34f;   // 缩回

        public void Update(float dt) { _t += dt; }

        // S 形蛇道：s=0 在臂膀出蛇口，s=1 在咬点
        private static void Path(float s, out float x, out float y)
        {
            x = -58f + 98f * s;
            y = -22f - 16f * s - 13.5f * (float)Math.Sin(PxMath.TAU * s);
        }

        // 咬点位置（s=1）
        private static float BiteX { get { float x, y; Path(1f, out x, out y); return x + 5f; } }
        private static float BiteY { get { float x, y; Path(1f, out x, out y); return y; } }

        public void DrawBack(PxPainter p)
        {
            float t = _t;
            float fade = PxArtBrush.FadeTail(t, 1.6f, 0.24f);
            GroundSh(p, 36f, 9f, C_Char, 0.50f * fade);
            // 臂下暖影
            float ak = PxMath.Smooth(0f, 0.12f, t) * (1f - PxMath.Smooth(1.18f, 1.50f, t));
            if (ak > 0.02f) p.Ellipse(-56f, 0.5f, 22f, 5f, C_DarkR, G(0.16f * ak * fade));
            // 命中后咬点下方的焦灼痕 + 余火
            float age = t - THit;
            if (age > 0f)
            {
                float k = PxMath.Seg(age, 0f, 0.14f) * fade;
                p.Ellipse(BiteX - 2f, 1f, 16f, 4.6f, C_Char, G(0.46f * k));
                p.Ellipse(BiteX - 2f, 0.6f, 11f, 3.2f, C_DarkR, G(0.36f * k));
                // 焦痕上的余烬点
                for (int i = 0; i < 4; i++)
                {
                    float ek = k * (0.5f + 0.5f * (float)Math.Sin(t * 6f + i * 1.8f));
                    p.Dot(BiteX - 8f + i * 4.5f, 0.2f + (i % 2) * 0.8f, C_Bright, G(0.8f * ek));
                }
            }
        }

        public void Draw(PxPainter p)
        {
            float t = _t;
            if (t < 0.02f) return;
            float fade = PxArtBrush.FadeTail(t, 1.6f, 0.24f);
            DrawArm(p, t, fade);
            DrawSnake(p, t, fade);
            DrawJawBurst(p, t, fade);
            DrawAfter(p, t, fade);
        }

        // ---------- 1. 前臂 + 蛇纹（蓄势） ----------
        private void DrawArm(PxPainter p, float t, float fade)
        {
            float k = PxMath.Smooth(0f, 0.10f, t) * fade * (1f - PxMath.Smooth(1.30f, 1.55f, t) * 0.7f);
            if (k <= 0.02f) return;
            Gate(k, () =>
            {
                // 前臂：圆头长条（左粗右细），暖棕肤色三层
                p.Rect(-76f, -31f, 36f, 18f, C_Edge, G(0.9f));
                p.Rect(-75f, -30f, 34f, 16f, C_ArmD);
                p.Rect(-75f, -30f, 34f, 6f, C_Arm);
                p.Rect(-74f, -29f, 30f, 2.4f, C_ArmH, G(0.85f));
                p.Circle(-40f, -22f, 8.4f, C_Edge, G(0.95f));
                p.Circle(-40f, -22f, 7.2f, C_ArmD);
                p.Circle(-40f, -24.2f, 4.0f, C_Arm, G(0.95f));
                // 出蛇口（臂右端一道暗红裂口，随蹿出发亮）
                float mouthK = PxMath.Smooth(0.10f, 0.26f, t) * (1f - PxMath.Smooth(1.20f, 1.44f, t));
                p.Ellipse(-44f, -22f, 3.2f, 7.4f, C_Edge, G(0.95f));
                if (mouthK > 0.02f)
                {
                    p.Ellipse(-44f, -22f, 2.0f, 5.6f, C_Body, G(0.9f * mouthK));
                    p.Ellipse(-44.4f, -22f, 1.0f, 3.2f, C_Gold, G(0.9f * mouthK));
                    p.Glow(-42f, -22f, 14f, C_Bright, 0.34f * mouthK);
                }
                // 臂上火蛇纹：蜿蜒的暗红纹路由暗到亮（蓄势时逐段点亮）
                float lit = PxMath.Smooth(0.03f, 0.22f, t);
                for (int i = 0; i < 14; i++)
                {
                    float u = i / 13f;
                    float x = -72f + 26f * u;
                    float y = -24f + 4.2f * (float)Math.Sin(u * 12f + 0.6f);
                    float lk = PxMath.Clamp((lit - u * 0.55f) / 0.35f);
                    if (lk <= 0.02f) continue;
                    p.Circle(x, y, 1.7f, C_DarkR, G(0.85f * lk));
                    p.Dot(x - 0.3f, y - 0.5f, C_Bright, G(0.9f * lk));
                    if (i % 4 == 0) p.Dot(x, y, C_Hi, G(0.8f * lk));
                }
                // 蓄势：出蛇口前冒一撮红火星
                if (t < TOut0 + 0.06f)
                {
                    float pk = PxMath.Seg(t, 0.10f, TOut0);
                    p.Glow(-46f, -22f, 10f + 8f * pk, C_Body, 0.30f * pk);
                }
            });
        }

        // ---------- 2. 火蛇本体（蹿出 / 咬合 / 缩回） ----------
        private void DrawSnake(PxPainter p, float t, float fade)
        {
            float headS;
            float grow0 = 0f;      // 尾端起点 s
            if (t < TOut0) return;
            if (t < TOut1)
            {
                headS = PxStick.EaseT(PxStick.Ease.Out, PxMath.Seg(t, TOut0, TOut1));
                grow0 = 0f;
            }
            else if (t < TBack0)
            {
                headS = 1f;
                grow0 = 0f;
            }
            else if (t < TBack1)
            {
                float r = PxStick.EaseT(PxStick.Ease.In, PxMath.Seg(t, TBack0, TBack1));
                headS = 1f - r;
                grow0 = 0f;
                if (headS <= 0.02f) return;
            }
            else return;

            // 咬合相关
            float snap = PxMath.Seg(t, 0.60f, 0.68f) * (1f - PxMath.Seg(t, 0.84f, 0.94f));  // 0→1 张口蓄咬 → 闭
            float jawOpen = snap < 1f && t < 0.68f ? PxMath.Clamp(snap * 1.4f) : 0f;
            // 0.62~0.70 张颚到最大；0.68 闭颚；0.84 后重新微张缩回
            if (t >= 0.68f && t < 0.84f) jawOpen = 0f;
            if (t >= 0.84f && t < TBack1) jawOpen = 0.35f * PxMath.Seg(t, 0.84f, 0.94f);
            float lunge = 5.5f * PxStick.Pulse(t, 0.64f, 0.05f, 0.04f, 0.14f);
            float k = fade;

            // 残影（头身后 2 层）
            if (t < TBack0 && headS > 0.10f)
            {
                for (int g = 2; g >= 1; g--)
                {
                    float gs = headS - 0.075f * g;
                    if (gs <= 0.02f) continue;
                    float hx, hy; Path(gs, out hx, out hy);
                    Gate(k * (g == 1 ? 0.42f : 0.22f), () =>
                    {
                        p.Circle(hx + lunge * 0.6f, hy, 5.4f, C_Body, G(0.9f));
                        p.Circle(hx + lunge * 0.2f - 4f, hy - 1.5f * g, 4.2f, C_DarkR, G(0.9f));
                    });
                }
            }

            // 蛇身圆节：从 grow0 到尾端=headS，节距约 0.022
            float segLen = 0.024f;
            int n = Math.Max(2, (int)((headS - grow0) / segLen));
            for (int i = 0; i <= n; i++)
            {
                float s = grow0 + (headS - grow0) * i / n;
                float x, y; Path(s, out x, out y);
                float wn = (float)Math.Sin((t * 1.8f - s * 7.5f) * 3.14f);       // 游动摆尾
                float wig = 1.8f * wn * (1f - s * 0.55f);
                float nx, ny2; Path(Math.Min(1f, s + 0.01f), out nx, out ny2);    // 切线
                float tx = nx - x, ty = ny2 - y;
                float tl = (float)Math.Sqrt(tx * tx + ty * ty);
                if (tl < 1e-4f) { tx = 1f; ty = 0f; tl = 1f; }
                tx /= tl; ty /= tl;
                float ox = -ty * wig, oy = tx * wig;
                float bx = x + ox, by = y + oy;
                // 粗细：尾（s 小）细 → 头前（s≈1）粗
                float r = 2.0f + 3.2f * PxMath.Smooth(0.05f, 0.80f, s);
                // 暗红描边
                p.Circle(bx, by, r + 1.05f, C_Edge, G(0.95f * k));
                p.Circle(bx, by, r, C_Body, G(0.98f * k));
                // 腹部暗色（下侧）
                p.Ellipse(bx, by + r * 0.48f, r * 0.82f, r * 0.46f, C_DarkR, G(0.85f * k));
                // 背脊亮线（上侧偏法线）
                p.Ellipse(bx - ty * r * 0.52f * 0.5f, by - r * 0.42f, r * 0.62f, r * 0.34f, C_Bright, G(0.95f * k));
                // 鳞片亮点
                if (i % 2 == 0 && r > 2.4f)
                {
                    p.Dot(bx - r * 0.30f, by - r * 0.55f, C_Gold, G(0.95f * k));
                    if (i % 4 == 0) p.Dot(bx + r * 0.15f, by - r * 0.78f, C_Hi, G(0.9f * k));
                }
            }
            // 沿脊光晕（几处采样点 Glow，连成一条热蛇轮廓）
            for (int i = 0; i <= 6; i++)
            {
                float s = grow0 + (headS - grow0) * (0.12f + 0.85f * i / 6f);
                float x, y; Path(s, out x, out y);
                p.Glow(x, y - 1.5f, 9f, C_Body, 0.22f * k * (0.5f + 0.5f * s));
            }

            // ---- 蛇头 ----
            float hxs, hys; Path(headS, out hxs, out hys);
            float px2, py2; Path(Math.Max(0f, headS - 0.05f), out px2, out py2);
            float dx = hxs - px2, dy = hys - py2;
            float dl = (float)Math.Sqrt(dx * dx + dy * dy);
            if (dl < 1e-4f) { dx = 1f; dy = 0f; dl = 1f; }
            dx /= dl; dy /= dl;
            float hx2 = hxs + dx * lunge, hy2 = hys + dy * lunge;
            DrawHead(p, hx2, hy2, dx, dy, jawOpen, t, k, headS);
        }

        // 蛇头：三角头 + 上下颚（可张）+ 毒牙 + 分叉信子 + 竖瞳眼
        private void DrawHead(PxPainter p, float x, float y, float dx, float dy, float jawOpen, float t, float k, float headS)
        {
            float nx = -dy, ny = dx;
            float headK = PxMath.Smooth(0.04f, 0.16f, headS);
            if (headK <= 0.02f) return;
            float jk = k * headK;
            // 上下颚方向夹角（张口）
            float ja = 0.10f + 0.52f * jawOpen;
            float ux = dx * (float)Math.Cos(-ja) - dy * (float)Math.Sin(-ja);
            float uy = dx * (float)Math.Sin(-ja) + dy * (float)Math.Cos(-ja);
            float lx2 = dx * (float)Math.Cos(ja) - dy * (float)Math.Sin(ja);
            float ly2 = dx * (float)Math.Sin(ja) + dy * (float)Math.Cos(ja);

            // 张开时的口腔（暗红 → 亮红）
            if (jawOpen > 0.05f)
            {
                float mx = x + dx * 7f, my = y + dy * 7f;
                p.Poly(new[]
                {
                    new[] { x + nx * 3.6f, y + ny * 3.6f },
                    new[] { x - nx * 3.6f, y - ny * 3.6f },
                    new[] { mx + (ux * 13f - lx2 * 13f) * 0.42f, my + (uy * 13f - ly2 * 13f) * 0.42f },
                }, C_DarkR, G(0.95f * jk));
                p.Poly(new[]
                {
                    new[] { x + nx * 3.0f, y + ny * 3.0f },
                    new[] { x - nx * 3.0f, y - ny * 3.0f },
                    new[] { mx + (ux - lx2) * 4.4f, my + (uy - ly2) * 4.4f },
                }, C_Body, G(0.9f * jk));
            }

            // 上颚三角（深色描边 + 橙体 + 亮脊）
            float[] ubL = { x + nx * 6.2f, y + ny * 6.2f };
            float[] ubR = { x - nx * 6.2f, y - ny * 6.2f };
            float[] uTip = { x + ux * 15.5f, y + uy * 15.5f };
            p.Poly(new[] { ubL, ubR, uTip }, C_Edge, G(0.95f * jk));
            p.Poly(new[]
            {
                new[] { x + nx * 4.9f + dx * -1.5f, y + ny * 4.9f + dy * -1.5f },
                new[] { x - nx * 4.9f + dx * -1.5f, y - ny * 4.9f + dy * -1.5f },
                new[] { x + ux * 13.4f - nx * 0.8f, y + uy * 13.4f - ny * 0.8f },
            }, C_Body, G(0.98f * jk));
            p.Line(x + nx * 2.4f, y + ny * 2.4f, x + ux * 12f, y + uy * 12f, C_Bright, G(0.95f * jk));
            p.Line(x + nx * 3.4f + dx * -1.5f, y + ny * 3.4f + dy * -1.5f, x + ux * 10f, y + uy * 10f, C_Gold, G(0.8f * jk));
            p.Dot(x + ux * 8f - nx * 1.2f, y + uy * 8f - ny * 1.2f, C_Hi, G(0.9f * jk));

            // 下颚三角
            float[] lTip = { x + lx2 * 12.8f, y + ly2 * 12.8f };
            p.Poly(new[]
            {
                new[] { x + nx * 4.4f + dx * -3.5f, y + ny * 4.4f + dy * -3.5f },
                new[] { x - nx * 4.4f + dx * -3.5f, y - ny * 4.4f + dy * -3.5f },
                lTip,
            }, C_DarkR, G(0.95f * jk));
            p.Line(x + dx * -2f, y + dy * -2f, x + lx2 * 10.8f, y + ly2 * 10.8f, C_Body, G(0.9f * jk));

            // 毒牙：上颚两枚尖牙 + 下颚两枚小牙（白金亮尖）
            for (int side = -1; side <= 1; side += 2)
            {
                float bx = x + ux * 11.5f + nx * 2.2f * side, by = y + uy * 11.5f + ny * 2.2f * side;
                float fdx = ux * 0.6f + nx * 0.35f * side + lx2 * 0.45f, fdy = uy * 0.6f + ny * 0.35f * side + ly2 * 0.45f;
                p.Line(bx, by, bx + fdx * 5.5f, by + fdy * 5.5f, C_Hi, G(0.95f * jk));
                p.Line(bx + 0.7f, by, bx + fdx * 5f + 0.7f, by + fdy * 5f, C_Gold, G(0.8f * jk));
                float lx3 = x + lx2 * 9.5f + nx * 1.8f * side, ly3 = y + ly2 * 9.5f + ny * 1.8f * side;
                p.Line(lx3, ly3, lx3 + (ux * 0.3f - nx * 0.2f * side + lx2 * 0.4f) * 3.2f, ly3 + (uy * 0.3f - ny * 0.2f * side + ly2 * 0.4f) * 3.2f, C_Hi, G(0.85f * jk));
            }

            // 竖瞳眼（上颚侧面）
            float ex = x + dx * 3.2f + nx * 2.6f, ey = y + dy * 3.2f + ny * 2.6f;
            p.Circle(ex, ey, 2.0f, C_Edge, G(0.95f * jk));
            p.Circle(ex, ey, 1.35f, C_Gold, G(1f * jk));
            p.Dot(ex, ey, C_Hi, G(0.95f * jk));
            p.Line(ex - dx * 1.0f, ey - dy * 1.0f, ex + dx * 1.0f, ey + dy * 1.0f, C_Edge, G(0.9f * jk));

            // 分叉信子（闭颚或微张时吐出，摆动）
            if (jawOpen < 0.30f)
            {
                float tl = 7.5f + 2.8f * (float)Math.Sin(t * 26f);
                float fx = x + dx * 14.5f + lx2 * 0.32f * 13f, fy = y + dy * 14.5f + ly2 * 0.32f * 13f;
                float fwx = fx + dx * tl + nx * 0.6f * (float)Math.Sin(t * 20f);
                float fwy = fy + dy * tl + ny * 0.6f * (float)Math.Sin(t * 20f);
                p.Line(fx, fy, fwx, fwy, C_Body, G(0.9f * jk));
                p.Line(fwx, fwy, fwx + dx * 3.4f + nx * 2.3f, fwy + dy * 3.4f + ny * 2.3f, C_Body, G(0.88f * jk));
                p.Line(fwx, fwy, fwx + dx * 3.4f - nx * 2.3f, fwy + dy * 3.4f - ny * 2.3f, C_DarkR, G(0.9f * jk));
                p.Dot(fx, fy, C_Hi, G(0.8f * jk));
            }
            p.Glow(x + dx * 5f, y + dy * 5f, 15f, C_Body, 0.28f * jk);
        }

        // ---------- 3. 牙咬爆命中（上下齿痕弧环 + 楔形咬痕 + 鳞屑 + 暖芯） ----------
        private void DrawJawBurst(PxPainter p, float t, float fade)
        {
            float age = t - THit;
            if (age < 0f) return;
            float k = fade;
            float cx = BiteX, cy = BiteY;

            // 暖芯圆闪
            if (age < 0.18f)
            {
                float q = age / 0.18f;
                BloomS(p, cx, cy, 12.5f * (1f - q) + 3f, C_DarkR, C_Body, C_Hi, (1f - q) * 0.95f * k);
            }
            // 上下颚齿痕弧（两条对称弧环随时间外扩合拢）
            if (age < 0.36f)
            {
                float q = age / 0.36f;
                float r = 10f + 22f * PxStick.EaseT(PxStick.Ease.Out, q);
                float ak = (1f - q) * k;
                PxStick.Arc(p, cx, cy, r, -1.15f, -0.35f, q < 0.3f ? C_Hi : C_Gold, G(0.95f * ak), 0.82f, 2.6f - 1.2f * q);
                PxStick.Arc(p, cx, cy, r, 0.35f, 1.15f, q < 0.3f ? C_Hi : C_Gold, G(0.95f * ak), 0.82f, 2.6f - 1.2f * q);
                // 弧上两对毒牙龈（+ 方向）
                for (int s = -1; s <= 1; s += 2)
                {
                    float a0 = s * 0.42f, a1 = s * 1.05f;
                    p.Line(cx + (float)Math.Cos(a0) * r, cy + (float)Math.Sin(a0) * r * 0.82f,
                        cx + (float)Math.Cos(a0) * (r + 3.4f), cy + (float)Math.Sin(a0) * (r + 3.4f) * 0.82f, C_Hi, G(0.9f * ak));
                    p.Line(cx + (float)Math.Cos(a1) * r, cy + (float)Math.Sin(a1) * r * 0.82f,
                        cx + (float)Math.Cos(a1) * (r + 3f), cy + (float)Math.Sin(a1) * (r + 3f) * 0.82f, C_Hi, G(0.85f * ak));
                }
            }
            // 楔形咬痕：环周 10 枚向内尖的三角牙印，飞散一圈
            float wk = PxMath.Seg(age, 0f, 0.06f) * (1f - PxMath.Seg(age, 0.24f, 0.50f)) * k;
            if (wk > 0.02f)
            {
                for (int i = 0; i < 10; i++)
                {
                    float a = -2.8f + PxMath.TAU * i / 10f + 0.10f * PxStick.H(91, i, 1);
                    float ca = (float)Math.Cos(a), sa = (float)Math.Sin(a) * 0.88f;
                    float r0 = 15f + 13f * PxStick.EaseT(PxStick.Ease.Out, PxMath.Seg(age, 0f, 0.16f)) + (i % 2) * 3f;
                    float r1 = r0 + 7.5f + (i % 3) * 1.8f;
                    float tx = -sa * 2.1f, ty = ca * 2.1f;     // 切向半宽
                    uint col = i % 3 == 0 ? C_Hi : i % 3 == 1 ? C_Gold : C_Bright;
                    p.Poly(new[]
                    {
                        new[] { cx + ca * r0, cy + sa * r0 },
                        new[] { cx + ca * r1 + tx, cy + sa * r1 + ty },
                        new[] { cx + ca * r1 - tx, cy + sa * r1 - ty },
                    }, col, G(0.92f * wk));
                }
            }
            // 细冲击圈（椭圆，略扁）
            if (age < 0.30f)
            {
                float q = age / 0.30f;
                float rx = 15f + 30f * PxStick.EaseT(PxStick.Ease.Snap, q);
                PxStick.Ring(p, cx, cy, rx, rx * 0.86f, 1.5f, C_Gold, G(0.72f * (1f - q) * k));
            }
            // 鳞屑碎片（8 枚菱形小鳞片，旋转飞散落地消失）
            for (int i = 0; i < 8; i++)
            {
                float a = -2.9f + 2.5f * (i / 7f) + 0.2f * PxStick.H(93, i, 2);
                float sp = 34f + 42f * PxStick.H(93, i, 3);
                float ag = age - 0.01f * i;
                if (ag <= 0f) continue;
                float x = cx + (float)Math.Cos(a) * sp * ag;
                float y = cy + (float)Math.Sin(a) * sp * ag + 95f * ag * ag;
                float sk = 1f - PxMath.Seg(ag, 0.34f, 0.58f);
                if (sk <= 0.03f) continue;
                float rot = ag * (8f + 5f * PxStick.H(93, i, 4)) + i;
                float dw = 2.6f + (i % 2) * 1.1f;
                float rx = (float)Math.Cos(rot) * dw, ry = (float)Math.Sin(rot) * dw;
                float ex2 = -(float)Math.Sin(rot) * dw * 0.55f, ey2 = (float)Math.Cos(rot) * dw * 0.55f;
                p.Poly(new[]
                {
                    new[] { x + rx, y + ry }, new[] { x + ex2, y + ey2 },
                    new[] { x - rx, y - ry }, new[] { x - ex2, y - ey2 },
                }, i % 2 == 0 ? C_Body : C_DarkR, G(0.95f * sk * k));
                p.Dot(x - 0.4f, y - 0.5f, i % 2 == 0 ? C_Gold : C_Bright, G(0.9f * sk * k));
            }
            // 咬点火星
            PxStick.Sparks(p, cx, cy, t, THit + 0.01f, 0.44f, 14, -2.9f, 0.3f, 34f, 92f, 130f, 95,
                new[] { C_Hi, C_Gold, C_Body }, 1f, 1.4f);
        }

        // ---------- 4. 缩回后的余韵（烟丝 + 残火） ----------
        private void DrawAfter(PxPainter p, float t, float fade)
        {
            float age = t - THit;
            if (age <= 0.10f) return;
            // 咬点余烟两缕
            for (int i = 0; i < 2; i++)
            {
                float a0 = 0.14f + i * 0.18f;
                float u = (age - a0) / 0.66f;
                if (u <= 0f || u >= 1f) continue;
                SmokeS(p, BiteX - 4f + i * 8f, -3f, u, 0.8f * fade, 101 + i, C_Smoke, 15f + i * 2f);
            }
            // 缩回途中蛇尾拖出的一串火星
            if (t >= TBack0 && t < TBack1 + 0.10f)
            {
                for (int i = 0; i < 6; i++)
                {
                    float s = PxMath.Fract(i * 0.21f + t * 1.4f);
                    float x, y; Path(s, out x, out y);
                    float ek = (1f - PxMath.Seg(t, TBack1 - 0.06f, TBack1 + 0.12f)) * fade;
                    p.Dot(x + 2.4f * (float)Math.Sin(t * 9f + i), y + 2.0f * (float)Math.Cos(t * 8f + i * 1.7f), i % 2 == 0 ? C_Gold : C_Bright, G(0.85f * ek));
                }
            }
        }
    
        // ======================= dither 收口：实心落色辅助 =======================
        // alpha 只作可见性闸门：≥0.10 一跳实心（1f），杜绝 4×4 Bayer 棋盘网点；语义/画法保持原样。
        private static float G(float a) { return a > 0.10f ? 1f : 0f; }

        private static void Gate(float k, Action draw) { if (k > 0.10f) draw(); }

        private static void GroundSh(PxPainter p, float rx, float ry, uint col, float k)
        {
            if (k > 0.10f) p.Ellipse(0f, 1f, rx, ry, col, 1f);
        }

        private static void GroundAr(PxPainter p, float cx, float cy, float rx, float ry, int ticks, float rot,
            uint ringCol, uint tickCol, float thick, float k)
        {
            if (k <= 0.10f || rx < 2f || ry < 1f) return;
            PxStick.Ring(p, cx, cy, rx, ry, thick, ringCol, 1f, 0f, 0f, 0);
            for (int i = 0; i < ticks; i++)
            {
                float a = rot + PxMath.TAU * i / ticks;
                float cs = (float)Math.Cos(a), sn = (float)Math.Sin(a);
                p.Line(cx + cs * rx * 0.78f, cy + sn * ry * 0.78f, cx + cs * rx * 0.98f, cy + sn * ry * 0.98f, tickCol, 1f);
            }
        }

        private static void BloomS(PxPainter p, float x, float y, float r, uint cOut, uint cMid, uint cCore, float k)
        {
            if (r < 0.8f || k <= 0.10f) return;
            p.Circle(x, y, r, cOut, 1f);
            p.Circle(x, y, r * 0.72f, cMid, 1f);
            if (r > 2.2f) p.Circle(x, y, r * 0.44f, cCore, 1f);
            p.Glow(x, y, r * 1.9f, cMid, 0.32f * k);
        }

        private static void SmokeS(PxPainter p, float x, float y, float age, float k, int seed, uint col, float height = 14f)
        {
            if (k <= 0.10f || age < 0f || age > 1f) return;
            float rise = height * age;
            float sway = (PxMath.Noise(age * 3.1f, seed) - 0.5f) * 4.2f;
            const int Steps = 6;
            for (int s = 0; s <= Steps; s++)
            {
                float u = s / (float)Steps;
                float sy = y - rise * u;
                float sx = x + sway * u + (PxMath.Noise(u * 4.2f, seed + s) - 0.5f) * 1.8f * u;
                p.Circle(sx, sy, 0.8f, col, 1f);
                if (u > 0.4f) p.Dot(sx + 1.2f, sy - 0.5f, col, 1f);
            }
        }

    }
}