using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 烛泪·弹泪（tq_zhulei_danlei）：F 阶「烛泪」普攻起手 · 专属意象特效。
    /// 意象：一截燃烧的短烛顶上凝出一滴滚烫蜡泪，拉丝弹出、划弧飞落，砸成一摊蜡饼与飞溅蜡珠，
    /// 留粘灼痕与一缕白烟。分镜：烛焰蓄泪 → 拉丝弹泪 → 蜡泪命中溅花 → 蜡饼冷却/烟袅余韵。
    /// 不使用通用星爆；命中形态是蜡花飞溅（圆盘暖芯 + 蜡珠瓣 + 糖浆环）。
    /// </summary>
    public sealed class PxTechZhuleiDanlei : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-zhulei_danlei", "烛泪·弹泪", 180, 124, 90, 102, 1.5f, 30, "ground");

        private float _t;

        // 三层蜡色：高光 / 蜜蜡中色 / 焦橙暗部
        private static readonly uint C_Hi = PxColor.Hex("#FFF6D8");
        private static readonly uint C_Wax = PxColor.Hex("#FFD070");
        private static readonly uint C_Mid = PxColor.Hex("#FFC24A");
        private static readonly uint C_Dep = PxColor.Hex("#E8862A");
        private static readonly uint C_Dark = PxColor.Hex("#B4501A");
        private static readonly uint C_Char = PxColor.Hex("#4A200C");
        private static readonly uint C_Smoke = PxColor.Hex("#8A6A50");

        private const float CandleX = -48f;
        private const float TearX = -43.2f, TearY = -30.6f;   // 烛口凝泪处
        private const float HitX = 34f, HitY = -3f;
        private const float TLaunch = 0.44f, TFly = 0.34f;
        private const float THit = TLaunch + TFly;            // 0.78s

        public void Update(float dt) { _t += dt; }

        private static float PosX(float u) { return PxMath.Lerp(TearX, HitX, u); }
        private static float PosY(float u) { return PxMath.Lerp(TearY, HitY, u) - 33f * (float)Math.Sin(Math.PI * u); }

        public void DrawBack(PxPainter p)
        {
            float t = _t;
            float fade = PxArtBrush.FadeTail(t, 1.5f, 0.22f);
            // 贴地暗影 + 烛下暖影
            PxArtBrush.GroundShadow(p, 32f, 8f, C_Char, 0.50f * fade);
            float lit = PxArtBrush.FadeTail(t, 1.45f, 0.55f) * PxMath.Smooth(0f, 0.18f, t);
            p.Ellipse(CandleX, 0.5f, 12f, 3f, C_Char, 0.50f * fade);
            // 烛火照地的一圈暖光（烛灭后收）
            float candleLight = 1f - PxMath.Smooth(0.95f, 1.22f, t);
            if (candleLight > 0.02f)
            {
                p.Ellipse(CandleX, 0f, 21f, 5.5f, C_Dep, 0.15f * candleLight * fade);
                p.Glow(CandleX, -6f, 26f, C_Dep, 0.18f * candleLight);
            }
            // 命中后地上的粘灼痕（焦圈 + 暗红蜡泊底）
            float hitAge = t - THit;
            if (hitAge > 0f)
            {
                float k = PxMath.Seg(hitAge, 0f, 0.16f) * fade;
                p.Ellipse(HitX, 1f, 15f, 4.4f, C_Char, 0.42f * k);
                p.Ellipse(HitX, 0.6f, 11f, 3.0f, C_Dark, 0.34f * k);
            }
        }

        public void Draw(PxPainter p)
        {
            float t = _t;
            if (t < 0.02f) return;
            float fade = PxArtBrush.FadeTail(t, 1.5f, 0.22f);

            DrawCandle(p, t, fade);
            DrawTearFlight(p, t, fade);
            DrawSplat(p, t, fade);
            DrawAmbient(p, t, fade);
        }

        // ---------- 1. 短烛 + 烛焰（蓄势：凝泪） ----------
        private void DrawCandle(PxPainter p, float t, float fade)
        {
            float appear = PxMath.Smooth(0f, 0.10f, t);
            float bodyK = (1f - PxMath.Smooth(1.08f, 1.40f, t)) * appear;
            if (bodyK > 0.02f)
            {
                PxStick.Fade(p, bodyK * fade, () =>
                {
                    // 烛身（白蜡短柱，右侧暗面/左侧高光）
                    p.Rect(CandleX - 5f, -30f, 10f, 30f, C_Hi);
                    p.Rect(CandleX + 1f, -30f, 4f, 30f, PxColor.Hex("#E8C088"));
                    p.Rect(CandleX + 3.4f, -30f, 1.6f, 30f, PxColor.Hex("#C89458"));
                    p.Line(CandleX - 5f, -30f, CandleX - 5f, 0f, C_Dark);
                    p.Line(CandleX + 4.6f, -30f, CandleX + 4.6f, 0f, C_Char);
                    // 顶口熔池
                    p.Ellipse(CandleX, -30f, 5f, 1.8f, C_Wax);
                    p.Ellipse(CandleX - 0.6f, -30.2f, 3.4f, 1.1f, C_Hi);
                    // 烛侧凝蜡垂痕
                    p.Rect(CandleX - 4f, -29f, 1.8f, 8f, C_Hi);
                    p.Rect(CandleX - 4f, -22f, 1.8f, 2f, C_Wax);
                    p.Rect(CandleX + 1.4f, -29f, 1.6f, 5f, C_Wax);
                    // 烛芯
                    p.Line(CandleX, -30f, CandleX, -35f, PxColor.Hex("#5A2E14"));
                });
            }

            // 烛焰：先稳后缩，1.0s 后熄灭留烟
            float flK = PxMath.Smooth(0.02f, 0.12f, t) * (1f - PxMath.Smooth(0.92f, 1.16f, t));
            if (flK > 0.02f)
            {
                float h = 14f + 2.2f * (float)Math.Sin(t * 9.3f) + 3.0f * PxStick.Pulse(t, 0.18f, 0.14f, 0.16f, 0.28f); // 凝泪时火焰鼓起
                float w = 8.2f;
                PxStick.Fade(p, fade, () =>
                {
                    p.Glow(CandleX, -40f, 20f, C_Dep, 0.30f * flK);
                    PxArtBrush.Flame(p, CandleX, -34.5f, h, w, 0f, 1.3f, t, 17, C_Dep, C_Mid, C_Hi, flK);
                    p.Dot(CandleX, -36f, PxColor.Hex("#FFFDF0"), flK);
                });
            }
            // 熄灭后的烛芯余烟
            float outAge = t - 1.08f;
            if (outAge > 0f && outAge < 0.42f)
            {
                float u = outAge / 0.42f;
                PxArtBrush.Smoke(p, CandleX, -36f, u, 0.85f * (1f - u * 0.5f), 31, C_Smoke, 15f);
            }

            // 蜡泪在烛口慢慢鼓起
            float sw = PxMath.Smooth(0.05f, 0.40f, t) * (1f - PxMath.Smooth(TLaunch, TLaunch + 0.04f, t));
            if (sw > 0.01f)
            {
                float r = 3.5f * sw + 0.35f * (float)Math.Sin(t * 22f);
                PxStick.Fade(p, fade, () =>
                {
                    p.Circle(TearX, TearY + 1.2f, r + 0.9f, C_Dark, 0.85f);
                    p.Circle(TearX, TearY + 1f, r, C_Mid, 0.96f);
                    p.Circle(TearX - 0.5f, TearY + 0.6f, r * 0.66f, C_Wax, 1f);
                    p.Dot(TearX - 1f, TearY - 0.2f - sw * 0.6f, C_Hi, 1f);
                    p.Glow(TearX, TearY, 8f, C_Dep, 0.32f * sw);
                });
            }
        }

        // ---------- 2. 弹泪飞行（拉丝拖尾 + 残影） ----------
        private void DrawTearFlight(PxPainter p, float t, float fade)
        {
            float u = (t - TLaunch) / TFly;
            if (u < 0f)
            {
                // 临射的预兆：烛瓣拉尖，一线细丝绷紧
                float ch = PxMath.Seg(t, TLaunch - 0.08f, TLaunch);
                if (ch > 0.02f)
                {
                    float px = PosX(0f), py = PosY(0f);
                    p.Line(px, py, px + 8f * ch, py - 2f * ch, C_Hi, 0.7f * ch * fade);
                    p.Glow(px + 6f * ch, py - 1.5f * ch, 5f, C_Mid, 0.4f * ch);
                }
                return;
            }
            if (u > 1f) return;

            float k = fade;
            float hx = PosX(u), hy = PosY(u);
            // 速度方向（用于拉长泪滴与拖尾）
            float du = 0.02f;
            float u0 = Math.Max(0f, u - du), u1 = Math.Min(1f, u + du);
            float vx = PosX(u1) - PosX(u0), vy = PosY(u1) - PosY(u0);
            float vl = (float)Math.Sqrt(vx * vx + vy * vy);
            if (vl < 1e-3f) { vx = 1f; vy = 0f; vl = 1f; }
            vx /= vl; vy /= vl;

            // 拉丝：从烛口到泪滴的细糖丝（前半程绷得最明显，随飞随断）
            float strand = 1f - PxMath.Smooth(0.45f, 0.92f, u);
            if (strand > 0.03f)
            {
                for (int i = 0; i <= 16; i++)
                {
                    float s = i / 16f;
                    float su = u * s;
                    float sx = PosX(su), sy = PosY(su);
                    float wob = (float)Math.Sin(s * 18f + t * 30f) * 0.7f * (1f - s);
                    p.Dot(sx, sy + wob, i % 4 == 0 ? C_Hi : C_Wax, strand * (0.35f + 0.5f * s) * k);
                }
            }
            // 残影泪滴（渐小渐淡）
            for (int g = 3; g >= 1; g--)
            {
                float gu = u - g * 0.055f;
                if (gu < 0f) continue;
                uint gc = g == 1 ? C_Dep : C_Dark;
                PxStick.Fade(p, k * (0.5f / g), () =>
                {
                    p.Circle(PosX(gu), PosY(gu), 3.2f - g * 0.45f, gc, 0.9f);
                });
            }
            // 泪滴本体：外层暗橙描边 + 蜜蜡体 + 高光 + 尖尾
            PxStick.Fade(p, k, () =>
            {
                float r = 3.5f + 0.5f * (float)Math.Sin(u * Math.PI); // 中段拉长略大
                // 尖尾（朝向速度反方向）
                float tl = 8.5f;
                float px = -vy, py = vx;
                p.Poly(new[]
                {
                    new[] { hx + px * r * 0.95f, hy + py * r * 0.95f },
                    new[] { hx - px * r * 0.95f, hy - py * r * 0.95f },
                    new[] { hx - vx * tl, hy - vy * tl },
                }, C_Dep, 0.95f);
                p.Poly(new[]
                {
                    new[] { hx + px * r * 0.62f, hy + py * r * 0.62f },
                    new[] { hx - px * r * 0.62f, hy - py * r * 0.62f },
                    new[] { hx - vx * tl * 0.64f, hy - vy * tl * 0.64f },
                }, C_Mid, 1f);
                // 圆头泪身
                p.Circle(hx, hy, r + 0.9f, C_Dark, 0.9f);
                p.Circle(hx, hy, r, C_Dep, 1f);
                p.Circle(hx - vx * 0.6f, hy - vy * 0.6f, r * 0.74f, C_Mid, 1f);
                p.Circle(hx - vx * 1.0f, hy - vy * 1.0f, r * 0.48f, C_Wax, 1f);
                p.Circle(hx - vx * 1.2f - 0.6f, hy - vy * 1.2f - 0.8f, r * 0.24f, C_Hi, 1f);
                p.Glow(hx, hy, r * 2.6f, C_Mid, 0.34f);
                // 泪面热光小闪点（1px）
                p.Dot(hx + 0.8f, hy - 1.2f, C_Hi, 0.9f);
            });

            // 沿途甩落的小蜡珠（抛物线掉到地面成蜡点）
            float[] dropU = { 0.16f, 0.34f, 0.52f, 0.70f };
            for (int i = 0; i < dropU.Length; i++)
            {
                float du0 = dropU[i];
                if (u <= du0) continue;
                float age = (u - du0) * TFly;
                float bx = PosX(du0), by = PosY(du0);
                float vx0 = 18f + 10f * i, vy0 = -22f + 6f * i;
                float wx = bx + vx0 * age, wy = by + vy0 * age + 0.5f * 150f * age * age;
                if (wy > 0f) { wy = 0f; wx = bx + vx0 * Math.Min(age, 0.30f); }
                float dk = 1f - PxMath.Seg(age, 0.24f, 0.42f);
                if (dk <= 0.03f) continue;
                p.Dot(wx, wy, C_Dep, dk * k);
                if (wy < -1f) { p.Dot(wx, wy - 0.6f, C_Mid, 0.9f * dk * k); p.Dot(wx, wy - 1.6f, C_Dark, 0.5f * dk * k); }
                else { p.Ellipse(wx, wy, 2.2f, 0.8f, C_Mid, 0.6f * dk * k); }
            }
        }

        // ---------- 3. 命中溅花：蜡饼 + 蜡珠瓣 + 粘灼痕 ----------
        private void DrawSplat(PxPainter p, float t, float fade)
        {
            float age = t - THit;
            if (age < 0f) return;
            float k = fade;

            // 命中白热开花（圆融暖芯，非星爆）
            if (age < 0.16f)
            {
                float q = age / 0.16f;
                float r = 12f * (1f - q) + 3f;
                PxArtBrush.Bloom(p, HitX, HitY, r, C_Dep, C_Wax, C_Hi, (1f - q) * 0.95f * k);
            }

            // 溅开的蜡花糖浆环（贴地椭圆环）
            if (age < 0.34f)
            {
                float q = age / 0.34f;
                float rx = 5f + 17f * PxStick.EaseT(PxStick.Ease.Out, q);
                float ry = 1.4f + 3.8f * PxStick.EaseT(PxStick.Ease.Out, q);
                PxStick.Ring(p, HitX, -0.5f, rx, ry, 2.6f - 1.4f * q, q < 0.35f ? C_Hi : C_Mid, 0.85f * (1f - q) * k);
                PxStick.Ring(p, HitX, -0.5f, rx * 0.72f, ry * 0.72f, 1.6f, C_Dep, 0.7f * (1f - q) * k);
            }

            // 蜡饼：砸落后摊开，慢慢冷却变暗
            float grow = PxStick.EaseT(PxStick.Ease.OutBack, PxMath.Seg(age, 0f, 0.16f));
            float cool = 1f - PxMath.Smooth(0.22f, 0.70f, age);
            float rxP = 12.5f * grow + 1.2f * (float)Math.Sin(t * 2.4f) * (0.4f + 0.6f * cool);
            float ryP = 3.7f * grow;
            if (rxP > 1f)
            {
                uint body = cool > 0.5f ? C_Mid : C_Dep;
                uint rim = cool > 0.5f ? C_Dark : PxColor.Hex("#9A4418");
                p.Ellipse(HitX, -0.5f, rxP + 1.4f, ryP + 0.9f, rim, 0.92f * k);
                p.Ellipse(HitX, -1f, rxP, ryP, body, 0.96f * k);
                p.Ellipse(HitX - 1.2f, -1.6f, rxP * 0.72f, ryP * 0.62f, cool > 0.4f ? C_Wax : C_Mid, 0.9f * k);
                p.Ellipse(HitX - 2.4f, -2f, rxP * 0.36f, ryP * 0.34f, C_Hi, (0.55f + 0.45f * cool) * k);
                // 蜡面流纹：几道弧形高光
                p.Line(HitX - rxP * 0.55f, -1.2f, HitX + rxP * 0.2f, -1.6f, C_Hi, 0.55f * k);
                p.Line(HitX - rxP * 0.2f, -0.6f, HitX + rxP * 0.55f, -1.0f, C_Dark, 0.5f * k);
                // 冷却后蜡面余温亮点
                if (cool > 0.05f) p.Glow(HitX, -2f, rxP * 1.4f, C_Dep, 0.22f * cool * k);
            }

            // 飞溅蜡珠瓣：7 颗带拉丝的小泪滴向斜上方甩出再落回
            for (int i = 0; i < 7; i++)
            {
                float ang = -2.72f + 2.30f * ((i * 5 + 2) % 7) / 7f;
                float sp = 26f + 34f * PxStick.H(7, i, 3);
                float vx = (float)Math.Cos(ang) * sp;
                float vy = (float)Math.Sin(ang) * sp;
                float a = age;
                float px = HitX + vx * a;
                float py = HitY - 2f + vy * a + 0.5f * 170f * a * a;
                bool onGround = py > -0.5f;
                if (onGround) py = -0.5f;
                float lk = 1f - PxMath.Seg(age, 0.30f, 0.62f);
                if (lk <= 0.03f) continue;
                if (!onGround)
                {
                    // 拉丝小滴：短尾 + 亮头
                    p.Line(px - vx * 0.035f, py - vy * 0.035f, px, py, C_Dep, 0.8f * lk * k);
                    p.Circle(px, py, 1.5f, C_Mid, 0.95f * lk * k);
                    p.Dot(px - 0.4f, py - 0.5f, C_Hi, lk * k);
                }
                else
                {
                    // 落地成小蜡点
                    p.Ellipse(px, py, 2.2f, 0.9f, C_Dep, 0.85f * lk * k);
                    p.Dot(px - 0.4f, py - 0.4f, C_Mid, 0.9f * lk * k);
                }
            }

            // 粘灼痕：贴地暗红焦印 + 几粒嵌入地面的余烬
            float scorch = PxMath.Seg(age, 0.03f, 0.22f) * (1f - PxMath.Seg(age, 0.95f, 1.25f));
            if (scorch > 0.02f)
            {
                for (int i = 0; i < 5; i++)
                {
                    float dx = (i - 2) * 2.8f;
                    float ex = HitX + dx;
                    float ey = -0.2f + (i % 2) * 0.8f;
                    float ek = scorch * (0.55f + 0.45f * (float)Math.Sin(t * 5.5f + i * 1.7f));
                    p.Dot(ex, ey, C_Hi, ek * k);
                    p.Glow(ex, ey, 2.4f, C_Dep, 0.22f * ek * k);
                }
            }

            // 白烟三缕（命中后升起，越往上越淡）
            for (int i = 0; i < 3; i++)
            {
                float a0 = 0.10f + i * 0.14f;
                float u = (age - a0) / 0.72f;
                if (u <= 0f || u >= 1f) continue;
                float sx = HitX - 5f + i * 5f;
                PxArtBrush.Smoke(p, sx, -2f, u, 0.9f * k, 51 + i, C_Smoke, 17f + i * 2f);
            }
        }

        // ---------- 4. 余韵余烬 ----------
        private void DrawAmbient(PxPainter p, float t, float fade)
        {
            // 蜡滴飞行中与命中后飘起的细火星
            int n = 8;
            for (int i = 0; i < n; i++)
            {
                float t0 = THit + 0.02f + i * 0.055f;
                float age = t - t0;
                if (age <= 0f || age > 0.62f) continue;
                float u = age / 0.62f;
                float ph = PxStick.H(23, i, 4);
                float x0 = HitX + (ph - 0.5f) * 20f;
                float y0 = -2f - 2f * PxStick.H(23, i, 5);
                float px = x0 + (ph - 0.5f) * 10f * u + 2.2f * (float)Math.Sin(t * 5f + i * 2.1f);
                float py = y0 - (12f + 16f * PxStick.H(23, i, 6)) * u;
                float ek = (1f - u) * (1f - u);
                if (ek <= 0.04f) continue;
                uint col = ek > 0.5f ? C_Hi : ek > 0.22f ? C_Mid : C_Dep;
                p.Dot(px, py, col, ek * fade);
                if (ek > 0.4f) p.Glow(px, py, 2.6f, C_Dep, 0.26f * ek * fade);
            }
            // 烛口偶尔滑落的一粒小蜡星
            if (t > 0.30f && t < 0.95f)
            {
                float a = (t - 0.30f);
                float px = CandleX + 2.5f + 2f * a, py = -31f + 20f * a * a + 7f * a;
                if (py < 0f && ((int)(t * 30f) % 3 != 0)) p.Dot(px, py, C_Wax, 0.8f * fade);
            }
        }
    }
}