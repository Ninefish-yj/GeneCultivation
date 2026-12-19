using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 火龙特效（v2）的龙首部分：头骨/长吻/下颌剪影与火色分层、张开的口腔与喉光、上下尖牙、
    /// 分叉鹿角、凸眉骨与金目、鼻息、颊须与两条长须。由 PxFireDragon 主文件调用，共享其姿态与色阶状态。
    /// </summary>
    public sealed partial class PxFireDragon
    {
        // ---- 龙首 ----

        private void DrawHead(PxPainter p, PxFireLib.NoiseFn n, float u, float life)
        {
            float hx = _hx, hy = _hy;
            float breath = _breathK;
            float kf = 0.60f + 0.40f * life;
            float flick = 0.94f + 0.06f * (float)Math.Sin(Tau * u * 5f);

            // 1) 头骨 + 上颌剪影：团块先统一铺暗色外轮廓，保证深底上头部轮廓可读
            float[][] masses =
            {
                new[] { 6f, -4f, 19.5f }, new[] { 15f, -9f, 15f }, new[] { -8f, 0f, 14.5f },
                new[] { -22f, -1f, 11.5f }, new[] { -32f, -1f, 8.8f }, new[] { -39f, 0f, 6.6f }, new[] { -43f, -2f, 3.6f }
            };
            for (int i = 0; i < masses.Length; i++)
            {
                p.Solid(hx + masses[i][0], hy + masses[i][1], masses[i][2] * kf + 2.6f, _outline);
            }
            for (int i = 0; i < JawFrac.Length; i++)
            {
                JawPoint(hx, hy, JawFrac[i], out float jx, out float jy);
                p.Solid(jx, jy, JawRad[i] * kf + 2.6f, _outline);
                p.Solid(Lerp(hx - 6f, jx, 0.5f), Lerp(hy + 9f, jy, 0.5f), 9.4f * kf + 2.6f, _outline);
            }

            // 3) 上颌填充：暗红基体 → 橙红 → 额顶亮金
            for (int i = 0; i < masses.Length; i++)
            {
                p.Solid(hx + masses[i][0], hy + masses[i][1], masses[i][2] * kf * flick, _hot[7]);
            }
            p.Solid(hx + 5f, hy - 7f, 16.5f * kf, _hot[5]);
            p.Solid(hx + 13f, hy - 11f, 11.5f * kf, _hot[5]);
            p.Solid(hx - 10f, hy - 4f, 10.5f * kf, _hot[5]);
            p.Solid(hx - 23f, hy - 3f, 8.0f * kf, _hot[5]);
            p.Solid(hx - 33f, hy - 3f, 5.6f * kf, _hot[5]);
            p.Solid(hx - 39f, hy - 3f, 3.6f * kf, _hot[5]);
            p.Solid(hx + 4f, hy - 12f, 10f * kf, _hot[4]);
            p.Solid(hx + 12f, hy - 14f, 6.5f * kf, _hot[4]);
            p.Solid(hx - 12f, hy - 8f, 6.5f * kf, _hot[4]);
            p.Solid(hx - 24f, hy - 5f, 4.6f * kf, _hot[4]);
            p.Solid(hx - 33f, hy - 5f, 2.8f * kf, _hot[4]);
            // 额顶金纹
            p.Line(hx - 2f, hy - 15f, hx + 12f, hy - 18f, _hot[2]);
            p.Line(hx - 2f, hy - 13f, hx + 10f, hy - 15.6f, _hot[3]);
            p.Px(hx - 2f, hy - 15f, _hot[0]);
            p.Line(hx - 27f, hy - 6f, hx - 15f, hy - 9f, _hot[2]);
            p.Px(hx - 27f, hy - 6f, _hot[1]);
            // 上唇亮边（沿上颌下缘的金线，勾勒嘴形）
            for (float sx = -42f; sx <= -12f; sx += 2f)
            {
                float ly = hy + 4.6f + Math.Max(0f, (sx + 30f) * 0.06f);
                p.Px(hx + sx, ly, _hot[1]);
            }

            // 2) 口腔暗腔（先刻出张开的口裂：从铰点到上唇下缘与下颌上缘之间）
            {
                JawPoint(hx, hy, 1f, out float tipx, out float tipy);
                p.Poly(new[]
                {
                    new[] { hx - 5f, hy + 7f }, new[] { hx - 42f, hy + 4.0f },
                    new[] { tipx - 1f, tipy - 2.5f }, new[] { hx - 14f, hy + 10f }
                }, _cavity);
                if (breath > 0.02f)
                {
                    JawPoint(hx, hy, 0.55f, out float tx2, out float ty2);
                    p.Disc(Lerp(hx - 22f, tx2, 0.4f), Lerp(hy + 8.5f, ty2 - 3f, 0.4f) + 1.5f, 5.2f + 2.6f * breath, _hot[3], 0.92f * breath);
                    p.Disc(Lerp(hx - 22f, tx2, 0.4f), Lerp(hy + 8.5f, ty2 - 3f, 0.4f) + 1.5f, 3.0f + 1.8f * breath, _hot[0], 0.95f * breath);
                }
                else
                {
                    p.Disc(hx - 20f, hy + 8f, 3.6f, _hot[6], 0.75f);
                }
            }

            // 4) 下颌填充
            for (int i = 0; i < JawFrac.Length; i++)
            {
                JawPoint(hx, hy, JawFrac[i], out float jx, out float jy);
                p.Solid(jx, jy, JawRad[i] * kf * flick, _hot[7]);
                p.Solid(Lerp(hx - 6f, jx, 0.5f), Lerp(hy + 9f, jy, 0.5f), 9.4f * kf * flick, _hot[7]);
            }
            for (int i = 0; i < JawFrac.Length; i++)
            {
                JawPoint(hx, hy, JawFrac[i], out float jx, out float jy);
                p.Solid(jx + 0.3f, jy + 1.4f, Math.Max(1f, JawRad[i] * kf * 0.72f), _hot[5]);
            }
            {
                JawPoint(hx, hy, 0.85f, out float jx, out float jy);
                p.Solid(jx + 0.5f, jy + 1.2f, 2.8f * kf, _hot[4]);
                p.Solid(jx, jy + 2.6f, 1.5f * kf, _hot[2]);
            }

            // 5) 牙齿：上颌向下尖牙、下颌向上尖牙（白热尖）
            DrawFang(p, hx - 39f, hy + 4.2f, 0f, 1f, 8.0f * life);
            DrawFang(p, hx - 31f, hy + 4.6f, 0f, 1f, 5.4f * life);
            DrawFang(p, hx - 24f, hy + 4.6f, 0f, 1f, 4.6f * life);
            DrawFang(p, hx - 17f, hy + 4.8f, 0f, 1f, 4.2f * life);
            DrawFang(p, hx - 11f, hy + 5.2f, 0f, 1f, 3.6f * life);
            {
                float sa = (float)Math.Sin(_jawAng);
                for (int i = 0; i < 3; i++)
                {
                    float f = 0.40f + i * 0.21f;
                    JawPoint(hx, hy, f, out float jx, out float jy);
                    float h = (i == 0 ? 7.6f : i == 1 ? 5.2f : 4.2f) * life;
                    DrawFang(p, jx - 1f, jy - JawRad[Math.Min(3, (int)(f * 4f))] * kf + 1.8f, -0.18f, -1f, h);
                }
                // 下颌颏部火须
                JawPoint(hx, hy, 0.78f, out float bx, out float by);
                PxFireLib.FlameBlade(p, bx, by + 3.5f, sa * 0.75f + 0.25f, 0.80f, 12f * life, 2.6f, 3f, n, _seed + 270, _hot, PxFireLib.Layers, 0.4f, 0.9f);
                JawPoint(hx, hy, 0.55f, out float bx2, out float by2);
                PxFireLib.FlameBlade(p, bx2, by2 + 5.0f, sa * 0.6f + 0.4f, 0.82f, 9f * life, 2.2f, 2f, n, _seed + 271, _hot, PxFireLib.Layers, 0.4f, 0.9f);
            }

            // 6) 鼻端：上翘鼻头、鼻息小焰
            p.Solid(hx - 43f, hy - 4f, 4.0f * kf, _outline);
            p.Solid(hx - 43f, hy - 4f, 3.0f * kf, _hot[5]);
            p.Solid(hx - 43.5f, hy - 5f, 1.8f * kf, _hot[3]);
            p.Px(hx - 44f, hy - 2.6f, _outline);
            p.Px(hx - 45f, hy - 3f, _outline);
            if (life > 0.35f)
            {
                PxFireLib.FlameTongue(p, hx - 44f, hy - 5.5f, 8f * life, 2.0f, -3.2f, n, _seed + 280, _hot, PxFireLib.Layers, 0.35f, 0.8f);
                p.Px(hx - 48.5f + (float)Math.Sin(Tau * u * 3f) * 1.2f, hy - 11f - 2f * (float)Math.Sin(Tau * u * 5f), _hot[1]);
            }

            // 7) 龙角：分叉鹿角形双角
            DrawAntler(p, hx + 3f, hy - 16f, hx + 8f, hy - 31f, hx + 19f, hy - 45f, hx + 3f, hy - 46f, hx + 25f, hy - 39f, true);
            DrawAntler(p, hx + 13f, hy - 15f, hx + 21f, hy - 27f, hx + 34f, hy - 37f, hx + 20f, hy - 39f, hx + 39f, hy - 28f, false);

            // 8) 眉骨 + 金目
            for (float t = 0f; t <= 1f; t += 0.08f)
            {
                float bx = Lerp(hx - 17f, hx + 3f, t), by = Lerp(hy - 11.5f, hy - 14.5f, t);
                p.Solid(bx, by, 2.4f, _outline);
            }
            for (float t = 0f; t <= 1f; t += 0.08f)
            {
                float bx = Lerp(hx - 16f, hx + 2f, t), by = Lerp(hy - 11.2f, hy - 14.0f, t) - 0.3f;
                p.Solid(bx, by, 1.5f, t > 0.6f ? _hot[1] : _hot[2]);
            }
            p.Solid(hx - 17f, hy - 11f, 1.6f, _hot[0]);
            p.Ellipse(hx - 8f, hy - 5.4f, 5.4f, 4.2f, _outline);
            p.Ellipse(hx - 8f, hy - 5.2f, 4.1f, 3.0f, _hot[2]);
            p.Solid(hx - 8f, hy - 5.0f, 2.4f, _hot[1]);
            p.Ellipse(hx - 8.6f, hy - 5.0f, 1.1f, 2.3f, _outline);
            p.Px(hx - 7.4f, hy - 6.6f, _hot[0]);
            p.Line(hx - 12.5f, hy - 6.6f, hx - 9.5f, hy - 6.0f, _hot[0]);
            p.Px(hx - 2.5f, hy - 5.8f, _hot[3]);
            p.Glow(hx - 8f, hy - 5.2f, 9f, _hot[1], 0.30f * life);

            // 9) 颊须（颊后向右侧飞出的短鬃）
            for (int i = 0; i < 3; i++)
            {
                float ang = -0.05f + i * 0.38f;
                float len = (11f - i * 2f) * (0.5f + 0.5f * life);
                PxFireLib.FlameBlade(p, hx - 1f + i * 2f, hy + 3f + i * 4f, (float)Math.Cos(ang), (float)Math.Sin(ang) * 0.7f, len, 2.6f, 2.4f, n, _seed + 290 + i, _hot, PxFireLib.Layers, 0.4f, 0.9f);
            }

            // 10) 两条长须：自鼻端向前飘出，一上一下
            DrawWhisker(p, hx - 41f, hy - 1.5f, -1f, u, life, true);
            DrawWhisker(p, hx - 39f, hy + 3.5f, 1f, u, life, false);
        }

        private void JawPoint(float hx, float hy, float frac, out float x, out float y)
        {
            float hxj = hx - 4f, hyj = hy + 9f;
            float dx = -31f * frac;
            float ca = (float)Math.Cos(_jawAng), sa = (float)Math.Sin(_jawAng);
            x = hxj + dx * ca;
            y = hyj - dx * sa;
        }

        /// <summary>尖牙：三角形暗边 + 亮白内芯。</summary>
        private void DrawFang(PxPainter p, float x, float y, float dx, float dy, float h)
        {
            if (h < 1.2f) return;
            float l = (float)Math.Sqrt(dx * dx + dy * dy);
            if (l < 0.001f) { dx = 0f; dy = 1f; l = 1f; }
            float ux = dx / l, uy = dy / l;
            float px = -uy, py = ux;
            float w = Math.Max(1.3f, h * 0.30f);
            float tx = x + ux * h, ty = y + uy * h;
            p.Poly(new[] { new[] { x - px * w, y - py * w }, new[] { tx, ty }, new[] { x + px * w, y + py * w } }, _outline);
            p.Solid(tx, ty, 1.2f, _outline);
            float wx = w * 0.60f;
            p.Poly(new[] { new[] { x - px * wx, y - py * wx }, new[] { x + ux * h * 0.86f, y + uy * h * 0.86f }, new[] { x + px * wx, y + py * wx } }, _hot[1]);
            p.Line(x, y, x + ux * h * 0.72f, y + uy * h * 0.72f, _hot[0]);
            p.Px(tx - ux * 0.8f, ty - uy * 0.8f, _hot[0]);
        }

        /// <summary>分叉鹿角：主梁根→中→尖，中段与尖端各长支叉；暗边+橙金主体+亮金脊线。</summary>
        private void DrawAntler(PxPainter p, float x0, float y0, float x1, float y1, float x2, float y2, float b1x, float b1y, float b2x, float b2y, bool bright)
        {
            uint low = _hot[7];
            uint main = bright ? _hot[4] : _hot[5];
            uint hi = bright ? _hot[1] : _hot[2];
            DrawBone(p, x0, y0, x1, y1, 5.0f, 3.4f);
            DrawBone(p, x1, y1, x2, y2, 3.6f, 2.4f);
            DrawBone(p, x1, y1, b1x, b1y, 3.2f, 2.2f);
            DrawBone(p, x2, y2, b2x, b2y, 2.6f, 1.8f);
            DrawBoneFill(p, x0, y0, x1, y1, 3.4f, low, main, hi);
            DrawBoneFill(p, x1, y1, x2, y2, 2.4f, low, main, hi);
            DrawBoneFill(p, x1, y1, b1x, b1y, 2.2f, low, main, hi);
            DrawBoneFill(p, x2, y2, b2x, b2y, 1.8f, low, main, hi);
            p.Solid(x2, y2, 1.2f, _hot[0]);
            p.Solid(b1x, b1y, 1.1f, _hot[0]);
            p.Solid(b2x, b2y, 1.0f, _hot[0]);
        }

        private void DrawBone(PxPainter p, float x0, float y0, float x1, float y1, float w, float rim)
        {
            float dx = x1 - x0, dy = y1 - y0;
            float len = (float)Math.Sqrt(dx * dx + dy * dy);
            int steps = Math.Max(2, (int)Math.Ceiling(len * 1.35f));
            for (int i = 0; i <= steps; i++)
            {
                float t = i / (float)steps;
                p.Solid(x0 + dx * t, y0 + dy * t, w * 0.5f + rim, _outline);
            }
        }

        private void DrawBoneFill(PxPainter p, float x0, float y0, float x1, float y1, float w, uint low, uint main, uint hi)
        {
            float dx = x1 - x0, dy = y1 - y0;
            float len = (float)Math.Sqrt(dx * dx + dy * dy);
            int steps = Math.Max(2, (int)Math.Ceiling(len * 1.35f));
            for (int i = 0; i <= steps; i++)
            {
                float t = i / (float)steps;
                p.Solid(x0 + dx * t, y0 + dy * t, w * 0.5f, low);
            }
            for (int i = 0; i <= steps; i++)
            {
                float t = i / (float)steps;
                float x = x0 + dx * t, y = y0 + dy * t;
                p.Solid(x, y - 0.45f, w * 0.34f, main);
                if (i % 2 == 0) p.Px(x, y - w * 0.26f, hi);
                if (i % 5 == 2) p.Px(x, y, hi);
            }
        }

        /// <summary>长须：从鼻端飘向左侧的长弧线，上须向上卷、下须向下垂；靠根亮、末端细暗。</summary>
        private void DrawWhisker(PxPainter p, float x0, float y0, float dirY, float u, float life, bool upper)
        {
            float len = (44f + (upper ? 4f : 0f)) * (0.55f + 0.45f * life);
            float wave = (float)Math.Sin(Tau * (u * 1.6f + (upper ? 0f : 0.35f)));
            float[] xs = new float[29];
            float[] ys = new float[29];
            for (int i = 0; i <= 28; i++)
            {
                float t = i / 28f;
                xs[i] = x0 - t * len;
                ys[i] = y0 + dirY * (t * t * (upper ? 15f : 19f)) * 0.75f + (float)Math.Sin(t * 4.6f + wave * 2.2f) * 2.6f * t;
            }
            for (int i = 0; i <= 28; i++)
            {
                p.Solid(xs[i], ys[i] + 1.1f, 1.5f - 0.8f * i / 28f, _outline);
            }
            for (int i = 0; i <= 28; i++)
            {
                float t = i / 28f;
                uint c = t > 0.78f ? _hot[5] : (i % 4 == 0 ? _hot[0] : _hot[1]);
                p.Solid(xs[i], ys[i], 1.15f - 0.7f * t, c);
            }
            p.Px(x0 - 1.5f, y0, _hot[0]);
            p.Px(x0 - 3f, y0 + dirY * 0.5f, _hot[1]);
        }
    }
}
