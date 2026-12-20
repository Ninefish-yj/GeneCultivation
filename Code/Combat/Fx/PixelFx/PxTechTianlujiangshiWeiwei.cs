using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 天炉降世·为薪（tq_tianlujiangshi_weiwei）：SS 阶「天炉降世」技巧 · 专属意象特效。
    /// 意象：一尊青铜巨炉（顶钮、炉盖、圆腹、双耳、三足，腹面有火窗与回纹）自天顶云涡里加速压下，
    /// 三足落地砸出冲击环与尘烟石板；随后炉火齐燃——盖缝喷火舌、火窗炽白、壁缝熔金、炉底一圈火舌，
    /// 最后炉身再沉一分、火势慢下、顶冒烟柱、炉体暗红余热。
    /// 分镜：天顶云涡聚火/地面阵纹预热 → 巨炉压下 → 落炉「炉崩」命中 → 炉火齐燃 → 余热余烟。
    /// 不使用通用星爆；命中形态是落炉冲击（贴地椭圆环 + 尘烟 + 短裂 + 暖芯圆闪）。
    /// </summary>
    public sealed class PxTechTianlujiangshiWeiwei : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-tianlujiangshi_weiwei", "天炉降世·为薪", 252, 166, 126, 138, 3.4f, 30, "ground");

        private float _t;

        // 炉火三层色 + 炉体青铜三层色
        private static readonly uint C_Hi = PxColor.Hex("#FFF4D0");
        private static readonly uint C_Gold = PxColor.Hex("#FFC24A");
        private static readonly uint C_Bright = PxColor.Hex("#FF8A2A");
        private static readonly uint C_Body = PxColor.Hex("#E8461E");
        private static readonly uint C_DarkR = PxColor.Hex("#961E10");
        private static readonly uint C_Edge = PxColor.Hex("#2E120C");
        private static readonly uint C_Bronze = PxColor.Hex("#6E3A20");
        private static readonly uint C_BronzeH = PxColor.Hex("#A8602E");
        private static readonly uint C_BronzeD = PxColor.Hex("#40200F");
        private static readonly uint C_Char = PxColor.Hex("#2A120C");
        private static readonly uint C_Dust = PxColor.Hex("#9A7A62");
        private static readonly uint C_Smoke = PxColor.Hex("#8A6A58");
        private static readonly uint C_Cloud = PxColor.Hex("#5E2E1E");

        private const float TAppear = 0.50f, TLand = 1.15f;      // 压下起点 / 落炉
        private const float TFire0 = 1.50f, TFire1 = 2.20f;      // 炉火齐燃
        private const float TCalm = 2.55f;                        // 火势转缓
        private const float BellyY = -56f;                        // 炉腹中心

        public void Update(float dt) { _t += dt; }

        // 炉体下落位移（落地为 0）
        private static float FallY(float t)
        {
            if (t < TAppear) return -36f;
            if (t >= TLand) return 0f;
            float u = PxMath.Seg(t, TAppear, TLand);
            return -36f * (1f - PxMath.InQuad(u));
        }

        // 炉火强度：起炉 → 齐燃 → 落回余火
        private static float Heat(float t)
        {
            float up = PxMath.Smooth(TFire0, TFire1, t);
            float down = 1f - 0.62f * PxMath.Smooth(TCalm, 3.05f, t);
            return up * down;
        }

        public void DrawBack(PxPainter p)
        {
            float t = _t;
            float fade = PxArtBrush.FadeTail(t, 3.4f, 0.40f);
            PxArtBrush.GroundShadow(p, 42f, 10f, C_Char, 0.38f * fade);

            // 预热阵纹：炉未落时先亮，落地震散后保留一圈炉阵
            float arrK = PxMath.Smooth(0.04f, 0.30f, t) * fade;
            if (arrK > 0.02f)
            {
                float warm = 0.45f + 0.35f * PxMath.Seg(t, 0.1f, TLand) + 0.25f * Heat(t);
                PxArtBrush.GroundArray(p, 0f, -3f, 56f, 13.5f, 16, t * 0.25f, C_DarkR, C_Body, 1.4f, Math.Min(1f, 0.50f * arrK * warm));
                PxStick.Ring(p, 0f, -3f, 42f, 10f, 1.2f, C_BronzeH, 0.54f * arrK, 1.0f, -t * 0.5f, 0);
                PxStick.Ring(p, 0f, -3f, 31f, 7.4f, 1.1f, C_Bright, 0.52f * arrK * Heat(t), 0.8f, t * 0.9f, 0);
            }
            // 落地前：地面三足影（三条腿的影子由小变大）
            if (t < TLand + 0.04f)
            {
                float sh = PxMath.Smooth(0.12f, TLand, t) * fade;
                if (sh > 0.02f)
                {
                    for (int i = 0; i < 3; i++)
                    {
                        float lx = i == 0 ? -24f : i == 1 ? 24f : 0f;
                        p.Ellipse(lx, -1f, 7f + 4f * sh, 2.6f + 1.4f * sh, C_Char, 0.55f * sh);
                    }
                    // 三足之间的落点圆盘影
                    p.Ellipse(0f, -3f, 25f * sh + 8f, 7.5f * sh + 2.5f, C_Char, 0.28f * sh);
                }
            }
            // 炉底余热烤红的地面（齐燃后）
            float scorch = PxMath.Smooth(TLand + 0.05f, TLand + 0.30f, t) * fade;
            if (scorch > 0.02f)
            {
                float h = 0.45f + 0.55f * Heat(t);
                p.Ellipse(0f, -1f, 36f, 9f, C_DarkR, 0.30f * scorch * h);
                p.Ellipse(0f, -1f, 26f, 6.5f, C_Body, 0.20f * scorch * h * (0.75f + 0.25f * (float)Math.Sin(t * 5f)));
            }
            // 落炉贴地冲击环（两圈外扩）
            float ia = t - TLand;
            if (ia > 0f && ia < 0.72f)
            {
                for (int i = 0; i < 2; i++)
                {
                    float q = (ia - i * 0.08f) / 0.52f;
                    if (q <= 0f || q >= 1f) continue;
                    float rx = 24f + 76f * PxStick.EaseT(PxStick.Ease.Out, q);
                    float ry = 6f + 19f * PxStick.EaseT(PxStick.Ease.Out, q);
                    uint col = i == 0 ? (q < 0.25f ? C_Hi : C_Bright) : C_Body;
                    PxStick.Ring(p, 0f, -3f, rx, ry, 3.4f - 1.6f * q, col, 0.86f * (1f - q) * fade);
                }
            }
        }

        public void Draw(PxPainter p)
        {
            float t = _t;
            if (t < 0.02f) return;
            float fade = PxArtBrush.FadeTail(t, 3.4f, 0.40f);
            DrawVortex(p, t, fade);
            float fy = FallY(t);
            float sink = 3.2f * PxMath.Smooth(TCalm, TCalm + 0.45f, t);   // 余火时炉身再沉一分
            float k = fade * PxMath.Smooth(TAppear - 0.02f, TAppear + 0.05f, t);
            float heat = Heat(t);
            if (t > TAppear - 0.02f)
            {
                DrawFurnace(p, 0f, fy + sink, t, heat, k);
                DrawFurnaceFire(p, 0f, fy + sink, t, heat, fade);
            }
            DrawImpactFx(p, t, fade);
            DrawAmbient(p, t, fade);
        }

        // ---------- 1. 天顶云涡（蓄势：涡旋火核，炉未到先压云） ----------
        private void DrawVortex(PxPainter p, float t, float fade)
        {
            float vk = PxMath.Smooth(0.02f, 0.18f, t) * (1f - PxMath.Smooth(TLand - 0.12f, TLand + 0.18f, t));
            if (vk <= 0.02f) return;
            float vy = -113f;
            // 三圈暖暗云涡（旋转椭圆环，越往下越收）
            for (int i = 0; i < 3; i++)
            {
                float r = 22f + 12f * i + 3f * (float)Math.Sin(t * 3f + i);
                float a = 0.42f - 0.08f * i;
                PxStick.Ring(p, 0f, vy, r + 14f, r * 0.30f, 4.5f - i, C_Cloud, a * vk * fade, 1.4f, t * (1.2f + 0.4f * i) * (i % 2 == 0 ? 1f : -1f), 0);
                PxStick.Ring(p, 0f, vy, r + 6f, r * 0.24f, 2.0f, C_DarkR, 0.42f * vk * fade, 0.9f, -t * 1.6f, 0);
            }
            // 涡心火核
            float cr = 6f + 5f * PxMath.Seg(t, 0.05f, TAppear) + 1.2f * (float)Math.Sin(t * 20f);
            PxArtBrush.Bloom(p, 0f, vy, cr, C_DarkR, C_Body, C_Hi, 0.88f * vk * fade);
            // 涡旋火丝（被吸进涡心）
            for (int i = 0; i < 12; i++)
            {
                float a = PxMath.TAU * i / 12f + t * 3.2f;
                float rr = 38f - 24f * PxMath.Fract(t * 1.6f + i * 0.21f);
                float x = (float)Math.Cos(a) * rr, y = vy + (float)Math.Sin(a) * rr * 0.30f;
                p.Dot(x, y, i % 2 == 0 ? C_Bright : C_Body, 0.85f * vk * fade);
            }
            // 涡心向下的预热火线（指向落点）
            float beam = PxMath.Seg(t, 0.10f, TAppear) * (1f - PxMath.Seg(t, TLand - 0.24f, TLand - 0.02f));
            if (beam > 0.02f)
            {
                p.GlowLine(0f, vy + 6f, 0f, -30f, 8f, C_Body, 0.12f * beam * vk * fade);
                p.Line(0f, vy + 6f, 0f, -34f, C_DarkR, 0.42f * beam * vk * fade);
            }
        }

        // ---------- 2. 青铜巨炉本体（整体按 FS 缩放，保证覆盖率不越界） ----------
        private const float FS = 0.82f;

        private void DrawFurnace(PxPainter p, float ox, float oy, float t, float heat, float k)
        {
            float by = oy + BellyY * FS;
            float hot = 0.25f + 0.75f * heat;
            Func<float, float> X = u => ox + u * FS;
            Func<float, float> Y = v => oy + v * FS;
            Func<float, float> B = b => by + b * FS;
            Func<float, float> R = r => r * FS;

            // 2a. 三足（左、右、中；梯形脚 + 蹄形脚掌）
            for (int side = -1; side <= 1; side += 2)
            {
                float tx0 = side * 21f, tx1 = side * 25f;
                p.Poly(new[]
                {
                    new[] { X(tx0 - 6f), B(20f) }, new[] { X(tx0 + 6f), B(20f) },
                    new[] { X(tx1 + 4f), Y(-3f) }, new[] { X(tx1 - 5f), Y(-3f) },
                }, C_Edge, 0.96f * k);
                p.Poly(new[]
                {
                    new[] { X(tx0 - 4.4f), B(20f) }, new[] { X(tx0 + 3.6f), B(20f) },
                    new[] { X(tx1 + 2.2f), Y(-4f) }, new[] { X(tx1 - 3.6f), Y(-4f) },
                }, side < 0 ? C_BronzeH : C_Bronze, 0.96f * k);
                // 脚掌（外撇）
                p.Poly(new[]
                {
                    new[] { X(tx1 - 6f), Y(-5f) }, new[] { X(tx1 + 6f), Y(-5f) },
                    new[] { X(tx1 + 9f), Y(-1f) }, new[] { X(tx1 - 8f), Y(-1f) },
                }, C_Edge, 0.96f * k);
                p.Line(X(tx1 - 6f), Y(-2.4f), X(tx1 + 7f), Y(-2.4f), C_BronzeH, 0.85f * k);
                // 腿上受火光的亮边（面向炉心一侧）
                p.Line(X(tx0 - side * 5f), B(18f), X(tx1 - side * 4.2f), Y(-5f), PxColor.Mix(C_BronzeH, C_Bright, 0.45f * hot), 0.9f * k);
            }
            // 中足（在前，最短最粗）
            p.Poly(new[]
            {
                new[] { X(-6.5f), B(22f) }, new[] { X(6.5f), B(22f) },
                new[] { X(5f), Y(-2f) }, new[] { X(-5f), Y(-2f) },
            }, C_Edge, 0.96f * k);
            p.Poly(new[]
            {
                new[] { X(-4.6f), B(21f) }, new[] { X(4.6f), B(21f) },
                new[] { X(3.2f), Y(-3f) }, new[] { X(-3.2f), Y(-3f) },
            }, C_Bronze, 0.96f * k);
            p.Rect(X(-9f), Y(-5f), R(18f), R(4f), C_Edge, 0.96f * k);
            p.Line(X(-6f), Y(-2.6f), X(6f), Y(-2.6f), C_BronzeH, 0.85f * k);
            p.Line(X(-4.2f), B(18f), X(-3f), Y(-4f), PxColor.Mix(C_BronzeH, C_Bright, 0.5f * hot), 0.9f * k);

            // 2b. 双耳（炉腹两侧的立耳）
            for (int side = -1; side <= 1; side += 2)
            {
                float ex = side * 33f;
                p.Rect(X(ex - 4.5f), B(-30f), R(9f), R(21f), C_Edge, 0.96f * k);
                p.Rect(X(ex - 3f), B(-28.6f), R(6f), R(18.2f), side < 0 ? C_BronzeH : C_Bronze, 0.96f * k);
                p.Rect(X(ex - 1.5f), B(-24.5f), R(3f), R(9f), C_Char, 0.9f * k);
                p.Line(X(ex - 3f), B(-28f), X(ex - 3f), B(-11f), C_BronzeH, 0.85f * k);
                p.Line(X(ex + side * 3f), B(-26f), X(ex + side * 3f), B(-12f), PxColor.Mix(C_Bronze, C_Bright, 0.35f * hot), 0.85f * k);
            }

            // 2c. 炉腹（圆腹，三层色：暗边 / 青铜体 / 左侧高光）
            p.Ellipse(X(0f), by, R(33f), R(28.5f), C_Edge, 0.97f * k);
            p.Ellipse(X(0f), by, R(30.6f), R(26f), C_Bronze, 0.98f * k);
            p.Ellipse(X(-5f), B(-3f), R(24f), R(21f), PxColor.Mix(C_Bronze, C_BronzeH, 0.7f), 0.94f * k);
            p.Ellipse(X(-10f), B(-7f), R(13f), R(12f), C_BronzeH, 0.82f * k);
            p.Ellipse(X(-13f), B(-10f), R(5.5f), R(6f), PxColor.Mix(C_BronzeH, C_Gold, 0.5f), 0.72f * k);
            // 炉腹暗部（右下）
            p.Ellipse(X(12f), B(9f), R(16f), R(13f), C_BronzeD, 0.80f * k);
            // 回纹带：腹面三道弧形回纹（暗线 + 受火亮沿）
            for (int i = 0; i < 3; i++)
            {
                float yy = 12f + i * 4.2f;
                float hw = 24f - i * 5f;
                PxStick.Arc(p, X(0f), B(yy - 22f), R(34f), 0.55f, 2.59f, C_BronzeD, 0.85f * k, 0.85f, 1.6f);
                for (int j = -2; j <= 2; j++)
                {
                    float fx = j * hw * 0.42f;
                    float fy = yy + 6f * (1f - (j * j) * 0.12f);
                    p.Line(X(fx - 2.2f), B(fy), X(fx + 2.2f), B(fy), C_BronzeD, 0.85f * k);
                    p.Line(X(fx), B(fy), X(fx), B(fy - 2.6f), PxColor.Mix(C_BronzeH, C_Bright, 0.3f * hot), 0.8f * k);
                }
            }
            // 熔金壁缝：炉腹正中一道竖缝 + 两道环形缝（随 heat 由暗红到熔金）
            uint seam = PxColor.Mix(C_DarkR, C_Gold, PxMath.Clamp(heat * 1.15f));
            uint seamHi = PxColor.Mix(C_Body, C_Hi, PxMath.Clamp(heat * 1.2f - 0.1f));
            p.Line(X(0f), B(-26f), X(0f), B(26f), C_BronzeD, 0.85f * k);
            p.Line(X(0f), B(-22f), X(0f), B(24f), seam, (0.45f + 0.5f * heat) * k);
            if (heat > 0.25f) p.GlowLine(X(0f), B(-20f), X(0f), B(22f), 4.4f, C_Bright, 0.20f * heat * k);
            PxStick.Arc(p, X(0f), by, R(27f), 0.35f, 2.79f, seam, (0.5f + 0.45f * heat) * k, 0.92f, 1.4f);
            PxStick.Arc(p, X(0f), by, R(20f), 3.45f, 5.95f, seam, (0.45f + 0.45f * heat) * k, 0.92f, 1.2f);
            if (heat > 0.35f)
                PxStick.Arc(p, X(0f), by, R(27f), 0.35f, 2.79f, seamHi, 0.85f * heat * k, 0.92f, 1f);

            // 2d. 腹面火窗：拱形炉窗（框 / 炽白窗心 / 十字窗棂）
            float wy = -6f;
            p.Rect(X(-9f), B(wy - 8f), R(18f), R(17f), C_Edge, 0.96f * k);
            p.Ellipse(X(0f), B(wy - 8f), R(9f), R(5.2f), C_Edge, 0.96f * k);
            uint winC = PxColor.Mix(C_DarkR, C_Hi, PxMath.Clamp(heat * 1.1f));
            uint winM = PxColor.Mix(C_Body, C_Gold, heat);
            p.Rect(X(-7f), B(wy - 7f), R(14f), R(14.6f), winM, (0.55f + 0.42f * heat) * k);
            p.Ellipse(X(0f), B(wy - 7f), R(7f), R(4.2f), winM, (0.55f + 0.42f * heat) * k);
            if (heat > 0.12f)
            {
                p.Rect(X(-4f), B(wy - 5f), R(8f), R(10.6f), winC, (0.55f + 0.42f * heat) * k);
                p.Ellipse(X(0f), B(wy - 5f), R(4f), R(2.6f), winC, (0.55f + 0.42f * heat) * k);
                p.Glow(X(0f), B(wy + 1f), 16f + 7f * heat, C_Bright, 0.28f * heat * k);
            }
            p.Rect(X(-1f), B(wy - 7f), R(2f), R(15f), C_BronzeD, 0.92f * k);
            p.Rect(X(-7f), B(wy + 1f), R(14f), R(2f), C_BronzeD, 0.92f * k);
            if (heat > 0.3f)
                PxArtBrush.Flame(p, X(0f), B(wy + 2f), R(9f) * heat + 2f * (float)Math.Sin(t * 13f), 5.5f, 1.2f, 1.0f, t, 41, C_Body, C_Bright, C_Hi, 0.78f * heat * k);

            // 2e. 炉盖（梯形收顶）+ 盖沿 + 顶钮
            p.Ellipse(X(0f), B(-26f), R(32f), R(8.2f), C_Edge, 0.96f * k);
            p.Ellipse(X(0f), B(-26.4f), R(29.6f), R(6.4f), C_BronzeH, 0.92f * k);
            p.Ellipse(X(0f), B(-27.2f), R(25f), R(4.4f), C_Bronze, 0.9f * k);
            float ly0 = -29f, ly1 = -44f;
            p.Poly(new[]
            {
                new[] { X(-30f), B(ly0) }, new[] { X(30f), B(ly0) }, new[] { X(20f), B(ly1) }, new[] { X(-20f), B(ly1) },
            }, C_Edge, 0.96f * k);
            p.Poly(new[]
            {
                new[] { X(-27.6f), B(ly0 - 1f) }, new[] { X(27.6f), B(ly0 - 1f) }, new[] { X(18f), B(ly1 + 1f) }, new[] { X(-18f), B(ly1 + 1f) },
            }, C_Bronze, 0.97f * k);
            p.Poly(new[]
            {
                new[] { X(-24f), B(ly0 - 2f) }, new[] { X(-6f), B(ly0 - 2f) }, new[] { X(-5f), B(ly1 + 2f) }, new[] { X(-15f), B(ly1 + 2f) },
            }, C_BronzeH, 0.85f * k);
            p.Poly(new[]
            {
                new[] { X(16f), B(ly0 - 2f) }, new[] { X(26f), B(ly0 - 2f) }, new[] { X(17f), B(ly1 + 2f) }, new[] { X(12f), B(ly1 + 2f) },
            }, C_BronzeD, 0.82f * k);
            for (int i = 0; i < 3; i++)
            {
                float yy = ly0 - 4f - i * 4f;
                float hw = 26f - i * 3.4f;
                p.Line(X(-hw), B(yy), X(hw), B(yy - 1.4f), C_BronzeD, 0.75f * k);
                p.Line(X(-hw + 2f), B(yy - 1.2f), X(hw - 2f), B(yy - 2.6f), PxColor.Mix(C_BronzeH, C_Bright, 0.25f * heat), 0.55f * k);
            }
            p.Ellipse(X(0f), B(ly1), R(20.5f), R(5.2f), C_Edge, 0.96f * k);
            p.Ellipse(X(0f), B(ly1 - 0.6f), R(18f), R(3.8f), C_BronzeH, 0.92f * k);
            p.Rect(X(-3f), B(ly1 - 10f), R(6f), R(9.5f), C_Edge, 0.96f * k);
            p.Rect(X(-1.8f), B(ly1 - 9f), R(3.8f), R(8f), C_Bronze, 0.96f * k);
            p.Circle(X(0f), B(ly1 - 13f), R(5.6f), C_Edge, 0.96f * k);
            p.Circle(X(0f), B(ly1 - 13f), R(4.4f), C_BronzeH, 0.96f * k);
            p.Circle(X(-1.2f), B(ly1 - 14.2f), R(2.2f), PxColor.Mix(C_BronzeH, C_Gold, 0.55f), 0.9f * k);
            p.Dot(X(-1.8f), B(ly1 - 15f), C_Hi, 0.85f * k);
            if (heat > 0.2f) p.Glow(X(0f), B(ly1 - 10f), 11f, C_Body, 0.20f * heat * k);
        }

        // ---------- 3. 炉火：盖缝喷焰 / 炉底火圈 / 螺旋余烬 ----------
        private void DrawFurnaceFire(PxPainter p, float ox, float oy, float t, float heat, float fade)
        {
            if (heat <= 0.02f) return;
            float by = oy + BellyY * FS;
            float k = heat * fade;
            Func<float, float> X = u => ox + u * FS;

            // 3a. 盖缝喷出的火舌（沿盖沿一排向上喷）
            float ly0b = oy + (-29f) * FS;
            for (int i = 0; i < 7; i++)
            {
                float fx = X(-24f + i * 8f);
                float ph = 0.72f + 0.28f * (float)Math.Sin(t * 11f + i * 1.7f);
                float h = (17f + 12f * PxStick.H(45, i, 1) + 4f * (float)Math.Sin(t * 9f + i * 2.1f)) * ph * (0.35f + 0.65f * heat);
                PxArtBrush.Flame(p, fx, ly0b + 1f, h, 8.5f, (fx - ox) * 0.10f, 1.8f, t, 45 + i, C_Body, C_Bright, C_Hi, 0.88f * k);
            }
            // 3b. 炉底火圈（三足周围一圈向外舔出的火舌）
            for (int i = 0; i < 10; i++)
            {
                float a = PxMath.TAU * i / 10f + t * 0.6f;
                float rx = (36f + 6f * (float)Math.Sin(t * 4f + i)) * FS;
                float x = ox + (float)Math.Cos(a) * rx;
                float y = oy - 2f + (float)Math.Sin(a) * 7.5f;
                float h = (19f + 11f * PxStick.H(47, i, 1) + 3f * (float)Math.Sin(t * 10f + i)) * (0.35f + 0.65f * heat);
                float w = 8.5f + 2.5f * PxStick.H(47, i, 2);
                float lean = (float)Math.Cos(a) * 6f;
                PxArtBrush.Flame(p, x, y, h, w, lean, 1.6f, t, 47 + i, C_DarkR, C_Body, C_Gold, 0.88f * k * (0.8f + 0.2f * (float)Math.Sin(a)));
            }
            // 3c. 炉身周围上升的火星（螺旋上升）
            for (int i = 0; i < 14; i++)
            {
                float per = 0.8f + 0.5f * PxStick.H(49, i, 1);
                float ph = PxMath.Fract(t / per + PxStick.H(49, i, 2));
                if (ph < 0.05f) continue;
                float u = (ph - 0.05f) / 0.95f;
                float a = PxStick.H(49, i, 3) * PxMath.TAU + u * 4.2f;
                float rr = 26f + 22f * PxStick.H(49, i, 4) + 10f * u;
                float x = ox + (float)Math.Cos(a) * rr;
                float y = oy - 8f - 92f * u + 8f * (float)Math.Sin(a);
                float ek = (1f - u) * (1f - 0.3f * u) * k;
                p.Dot(x, y, u < 0.3f ? C_Hi : u < 0.65f ? C_Gold : C_Bright, PxMath.Clamp(ek * 1.2f, 0f, 1f));
                if (u < 0.35f) p.Glow(x, y, 3.0f, C_Body, 0.18f * ek);
            }
            // 3d. 炽热炉体整体的红热光晕
            p.Glow(ox, by + 4f, 40f, C_Body, 0.18f * k);
        }

        // ---------- 4. 落炉命中：圆盘暖闪 + 尘烟团 + 短裂 + 石板 ----------
        private void DrawImpactFx(PxPainter p, float t, float fade)
        {
            float ia = t - TLand;
            if (ia < 0f) return;
            // 圆盘暖闪（非星爆）
            if (ia < 0.22f)
            {
                float q = ia / 0.22f;
                PxArtBrush.Bloom(p, 0f, -4f, 26f * (1f - q) + 6f, C_DarkR, C_Bright, C_Hi, (1f - q) * 0.82f * fade);
            }
            // 尘烟团：沿地面一圈向外滚出的暖灰土烟（6 团）
            if (ia < 0.85f)
            {
                for (int i = 0; i < 6; i++)
                {
                    float a = -2.9f + 2.5f * i / 5f;
                    float sp = 26f + 22f * PxStick.H(61, i, 1);
                    float x = (float)Math.Cos(a) * sp * ia * 1.6f;
                    float y = -4f + (float)Math.Sin(a) * sp * ia * 0.55f - 10f * (float)Math.Sin(Math.PI * Math.Min(1f, ia / 0.65f));
                    float u = PxMath.Clamp(ia / 0.85f);
                    float rr = 5f + 9f * u;
                    float dk = (1f - u) * (1f - u * 0.3f) * fade;
                    p.Circle(x, y, rr, C_Dust, 0.42f * dk);
                    p.Circle(x - rr * 0.25f, y - rr * 0.25f, rr * 0.66f, PxColor.Hex("#B89880"), 0.40f * dk);
                    p.Circle(x + rr * 0.2f, y + rr * 0.2f, rr * 0.46f, C_BronzeD, 0.30f * dk);
                }
            }
            // 落地短裂：从炉底向外 5 条短裂纹（暗沟 + 熔芯）
            float ck = PxMath.Seg(ia, 0f, 0.14f) * (1f - PxMath.Smooth(0.9f, 1.6f, ia)) * fade;
            if (ck > 0.02f)
            {
                for (int i = 0; i < 5; i++)
                {
                    float a = 0.55f + i * 1.24f + 0.16f * (PxStick.H(63, i, 1) - 0.5f);
                    float px = (float)Math.Cos(a) * 38f, py = (float)Math.Sin(a) * 38f * 0.34f - 3f;
                    for (int j = 1; j <= 4; j++)
                    {
                        float u0 = j / 5f, u1 = (j + 1) / 5f;
                        float jx = (PxStick.H(63, i, 10 + j) - 0.5f) * 8f;
                        float qx = (float)Math.Cos(a + 0.18f * jx / 8f) * (38f + 30f * u1), qy = (float)Math.Sin(a + 0.18f * jx / 8f) * (38f + 30f * u1) * 0.34f - 3f + jx * 0.4f;
                        float nx = (float)Math.Cos(a + 0.18f * jx / 8f) * (38f + 30f * u0), ny = (float)Math.Sin(a + 0.18f * jx / 8f) * (38f + 30f * u0) * 0.34f - 3f;
                        PxStick.Seg(p, nx, ny, qx, qy, 3, C_Char, 0.92f * ck);
                        PxStick.Seg(p, nx, ny, qx, qy, 1, ia < 0.5f ? C_Gold : C_Body, (0.45f + 0.5f * (1f - PxMath.Seg(ia, 0.5f, 1.1f))) * ck);
                        px = qx; py = qy;
                    }
                }
            }
            // 被砸飞的碎石（8 块，小三角，抛物线回落）
            for (int i = 0; i < 8; i++)
            {
                float a = 0.4f + i * 0.8f + 0.2f * PxStick.H(65, i, 1);
                float sp = 42f + 34f * PxStick.H(65, i, 2);
                float vx = (float)Math.Cos(a) * sp, vy0 = -(34f + 26f * PxStick.H(65, i, 3));
                float ag = ia - 0.012f * i;
                if (ag <= 0f) continue;
                float x = vx * ag, y = -5f + vy0 * ag + 135f * ag * ag;
                if (y > -2f) continue;
                float sk = (1f - PxMath.Seg(ag, 0.50f, 0.78f)) * fade;
                if (sk <= 0.03f) continue;
                float rot = ag * 10f + i;
                float sz = 3.2f + 2.3f * PxStick.H(65, i, 4);
                p.Poly(new[]
                {
                    new[] { x + (float)Math.Cos(rot) * sz, y + (float)Math.Sin(rot) * sz },
                    new[] { x + (float)Math.Cos(rot + 2.2f) * sz * 0.8f, y + (float)Math.Sin(rot + 2.2f) * sz * 0.8f },
                    new[] { x + (float)Math.Cos(rot + 4.1f) * sz * 0.7f, y + (float)Math.Sin(rot + 4.1f) * sz * 0.7f },
                }, i % 2 == 0 ? C_Bronze : C_BronzeD, 0.95f * sk);
                p.Dot(x - 0.4f, y - 0.4f, C_BronzeH, 0.85f * sk);
            }
        }

        // ---------- 5. 余韵：炉顶烟柱 / 余烬 / 炉温渐暗 ----------
        private void DrawAmbient(PxPainter p, float t, float fade)
        {
            float oy = FallY(t) + 3.2f * PxMath.Smooth(TCalm, TCalm + 0.45f, t);
            float ly1 = oy + BellyY - 44f;
            if (t < TLand + 0.12f) return;
            // 炉顶烟柱：落地后开始冒，余火期最粗
            float sk = PxMath.Smooth(TLand + 0.10f, TLand + 0.45f, t) * fade;
            if (sk > 0.02f)
            {
                for (int i = 0; i < 4; i++)
                {
                    float per = 1.15f + 0.3f * i;
                    float ph = PxMath.Fract((t - TLand - 0.10f) / per + i * 0.21f);
                    if (ph < 0.05f) continue;
                    float u = (ph - 0.05f) / 0.95f;
                    float x = -6f + i * 4f + 7f * (float)Math.Sin(u * 4.8f + i * 1.3f);
                    PxArtBrush.Smoke(p, x, ly1 + 1f, u, (0.80f + 0.25f * PxMath.Smooth(TCalm, TCalm + 0.2f, t)) * sk, 71 + i, C_Smoke, 20f + 3f * i);
                }
            }
            // 余火期飘散的余烬（越到后面越少）
            float ek0 = PxMath.Smooth(TCalm - 0.25f, TCalm + 0.15f, t) * fade;
            if (ek0 > 0.02f)
            {
                for (int i = 0; i < 14; i++)
                {
                    float per = 0.95f + 0.5f * PxStick.H(81, i, 1);
                    float ph = PxMath.Fract((t - TCalm + 0.25f) / per + PxStick.H(81, i, 2));
                    if (ph < 0.05f || ph > 0.95f) continue;
                    float u = (ph - 0.05f) / 0.90f;
                    float x = -40f + 80f * PxStick.H(81, i, 3) + 6f * (float)Math.Sin(u * 5f + i * 1.4f);
                    float y = -8f - 80f * u - 6f * PxStick.H(81, i, 4);
                    float ek = (1f - u) * ek0 * (1f - PxMath.Smooth(0.82f, 1f, u));
                    if (ek <= 0.04f) continue;
                    p.Dot(x, y, u < 0.3f ? C_Hi : u < 0.65f ? C_Gold : C_Body, PxMath.Clamp(ek * 1.25f, 0f, 1f));
                    if (u < 0.4f) p.Glow(x, y, 3.2f, C_Body, 0.16f * ek);
                }
            }
        }
    }
}