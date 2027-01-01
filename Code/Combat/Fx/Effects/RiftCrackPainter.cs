using System;

namespace Code.Combat.Fx
{
    /// <summary>
    /// 虚空裂隙程序化画像：把参照裂隙轮廓的竖向撕裂算法（竖向狭长纺锤、近黑内腔、青白细边、
    /// 中央淡蓝光缝、内部微星）画进 RGBA 像素缓冲。纯计算、不依赖 UnityEngine；
    /// 贴图与 Sprite 封装由 <see cref="RiftCrackFrames"/> 负责。
    /// </summary>
    internal static class RiftCrackPainter
    {
        internal const int Width = 128;
        internal const int Height = 288;
        internal const int PixelBytes = Width * Height * 4;

        private const int Segments = 44;
        private const float HalfHeight = 126f;
        private const float HalfWidth = 37f;
        private const float Seed = 1.7f;
        private const float Phase = 0.4f;
        private const float Tilt = -0.02f;
        private const int StarCount = 22;

        // 参照定稿裂隙的竖向纺锤轮廓（上宽下收、三段不规则鼓起，最大半宽约 0.53）：
        // 让裂隙像一道撕开的狭长伤口，而不是平滑的叶片或锯齿轮廓。
        private static readonly float[] Silhouette =
        {
            0.04f, 0.10f, 0.15f, 0.17f, 0.21f, 0.26f, 0.33f, 0.42f, 0.46f, 0.45f,
            0.42f, 0.47f, 0.53f, 0.49f, 0.41f, 0.35f, 0.40f, 0.48f, 0.46f, 0.41f,
            0.40f, 0.35f, 0.34f, 0.31f, 0.28f, 0.24f, 0.20f, 0.14f, 0.05f
        };

        private struct Star
        {
            internal float X;
            internal float Y;
            internal float Size;
            internal float Twinkle;
        }

        private static readonly Star[] Stars = BuildStars();

        /// <summary>渲染单帧：t 为演出时间（驱动边缘闪烁与微星呼吸），open 为展开程度 0..1，alpha 为整体透明度。</summary>
        internal static void Render(byte[] pOut, float t, float open, float alpha)
        {
            if (pOut == null || pOut.Length < PixelBytes) return;
            Array.Clear(pOut, 0, PixelBytes);
            if (alpha <= 0.0005f || open <= 0.0005f) return;

            float cx = Width * 0.5f;
            float cy = Height * 0.5f;
            float scaleY = Lerp(0.45f, 1f, open);
            float hh = HalfHeight * scaleY;
            float topY = cy - hh;
            float botY = cy + hh;

            float[] left = new float[Segments + 1];
            float[] right = new float[Segments + 1];
            float[] axis = new float[Segments + 1];
            BuildShape(left, right, axis, cx, hh, open, t);

            float sway = (float)Math.Sin(t * 3.1f + Phase) * 1.6f;
            float pulse = 0.5f + 0.5f * (float)Math.Sin(t * 2.1f + Phase);
            float seamW = 1.8f + 0.55f * (float)Math.Sin(t * 8.4f + Phase);
            float[] work = new float[Width * Height * 4];

            for (int row = 0; row < Height; row++)
            {
                float py = row + 0.5f;
                bool inSpan = py >= topY && py <= botY;
                float u = 0f, lx = 0f, rx = 0f, seamX = cx;
                if (inSpan)
                {
                    u = (py - topY) / (botY - topY);
                    float fi = u * Segments;
                    int i0 = (int)fi;
                    if (i0 >= Segments) i0 = Segments - 1;
                    float f = fi - i0;
                    lx = Lerp(left[i0], left[i0 + 1], f);
                    rx = Lerp(right[i0], right[i0 + 1], f);
                    float ax = Lerp(axis[i0], axis[i0 + 1], f);
                    seamX = ax + sway * 4f * u * (1f - u);
                }

                for (int x = 0; x < Width; x++)
                {
                    float px = x + 0.5f;
                    bool inside = false;
                    float edgeDist = 0f;
                    float outDist;

                    if (inSpan)
                    {
                        if (px >= lx && px <= rx)
                        {
                            inside = true;
                            edgeDist = Math.Min(px - lx, rx - px);
                            outDist = 0f;
                        }
                        else
                        {
                            outDist = px < lx ? lx - px : px - rx;
                        }
                    }
                    else
                    {
                        float tipX = py < topY ? axis[0] : axis[Segments];
                        float tipY = py < topY ? topY : botY;
                        float dx = px - tipX, dy = py - tipY;
                        outDist = (float)Math.Sqrt(dx * dx + dy * dy);
                    }

                    int idx = (row * Width + x) * 4;
                    if (inside)
                    {
                        // 近黑内腔：加深并带一点暗紫，压出吞光的重量感
                        Over(work, idx, 2f / 255f, 1f / 255f, 8f / 255f, alpha * 0.985f);

                        // 边缘内侧的暗蓝紫内壁，让裂隙有向内的纵深
                        float innerRim = Math.Max(0f, 1f - edgeDist / 8f);
                        AddLight(work, idx, 28f / 255f, 46f / 255f, 104f / 255f, alpha * 0.18f * innerRim);
                        AddLight(work, idx, 46f / 255f, 18f / 255f, 88f / 255f, alpha * 0.10f * innerRim * pulse);

                        // 光缝周围的内辉光（范围拉宽、亮度抬高）
                        float dSeam = Math.Abs(px - seamX);
                        float wide = Math.Max(0f, 1f - dSeam / 14f);
                        wide *= wide;
                        AddLight(work, idx, 58f / 255f, 132f / 255f, 210f / 255f, alpha * 0.16f * wide);
                        float narrow = Math.Max(0f, 1f - dSeam / 4.5f);
                        AddLight(work, idx, 150f / 255f, 215f / 255f, 250f / 255f, alpha * 0.28f * narrow);

                        // 中央发光细缝（随呼吸变粗变亮）
                        float seamA = SeamAlpha(u) * (0.82f + 0.18f * pulse);
                        float core = Math.Max(0f, 1f - dSeam / (seamW * 0.5f + 0.5f));
                        float seamGlow = Math.Max(0f, 1f - dSeam / 5.5f);
                        AddLight(work, idx, 112f / 255f, 196f / 255f, 255f / 255f, alpha * seamA * seamGlow * 0.42f);
                        AddLight(work, idx, 235f / 255f, 251f / 255f, 255f / 255f, alpha * seamA * core * 0.95f);

                        // 边缘内辉光与青白细亮边（加宽加厚，像被撕开的冷光）
                        float edgeGlow = Math.Max(0f, 1f - edgeDist / 5.5f);
                        edgeGlow *= edgeGlow;
                        AddLight(work, idx, 120f / 255f, 205f / 255f, 255f / 255f, alpha * 0.56f * edgeGlow);
                        float crisp = Math.Max(0f, 1f - edgeDist / 2.3f);
                        Over(work, idx, 230f / 255f, 251f / 255f, 255f / 255f, alpha * 0.98f * crisp);
                    }
                    else
                    {
                        // 1) 外层暗墨烟霭：向外翻卷的墨紫阴影，给裂隙压场分量
                        float ang = (float)Math.Atan2(py - cy, px - cx);
                        float wisp = 0.55f + 0.45f * (float)Math.Sin(py * 0.085f + t * 0.9f + Math.Sin(px * 0.14f + ang) * 2.2f);
                        float grain = Hash((float)Math.Floor(py / 3f) * 3.7f + (float)Math.Floor(px / 4f) * 9.3f);
                        float auraReach = (14f + 10f * wisp) * (0.72f + 0.4f * grain) * Lerp(0.55f, 1f, open);
                        if (outDist < auraReach)
                        {
                            float q = 1f - outDist / auraReach;
                            float aura = alpha * 0.62f * (float)Math.Pow(q, 1.7f);
                            Over(work, idx, 9f / 255f, 6f / 255f, 20f / 255f, aura);
                            Over(work, idx, 26f / 255f, 12f / 255f, 46f / 255f, aura * 0.55f * q);
                        }
                        // 2) 冷色外晕：由内向外从青白过渡到蓝紫
                        const float haloReach = 13f;
                        if (outDist < haloReach)
                        {
                            float halo = alpha * 0.58f * (float)Math.Exp(-outDist / 4.0f);
                            halo *= Math.Max(0f, 1f - outDist / haloReach);
                            Over(work, idx, 62f / 255f, 132f / 255f, 232f / 255f, halo);
                            Over(work, idx, 92f / 255f, 44f / 255f, 168f / 255f, halo * 0.35f);
                        }
                        // 3) 紧贴裂口的冷白锐边外溢
                        if (outDist < 5f)
                        {
                            float hot = alpha * 0.62f * (float)Math.Exp(-outDist / 1.9f) * (1f - outDist / 5f);
                            Over(work, idx, 168f / 255f, 232f / 255f, 255f / 255f, hot);
                        }
                    }
                }
            }

            DrawBranches(work, axis, left, right, topY, botY, open, t, alpha);
            DrawStars(work, cx, cy, topY, botY, hh, left, right, t, alpha);
            DrawSeamPinpoints(work, cx, topY, botY, hh, sway, t, alpha);
            WriteBytes(work, pOut);
        }

        /// <summary>主裂口两侧甩出的次级裂纹：焦墨裂丝 + 冷光刃边，随呼吸延伸，拉出撕裂的张力。</summary>
        private static void DrawBranches(float[] work, float[] axis, float[] left, float[] right,
            float topY, float botY, float open, float t, float alpha)
        {
            float[] us = { 0.20f, 0.34f, 0.48f, 0.63f, 0.78f, 0.88f };
            for (int b = 0; b < us.Length; b++)
            {
                float u = us[b];
                int i0 = Math.Min(Segments - 1, (int)(u * Segments));
                float f = u * Segments - i0;
                bool toRight = (b & 1) == 0;
                float ex = toRight ? Lerp(right[i0], right[i0 + 1], f) : Lerp(left[i0], left[i0 + 1], f);
                float ey = topY + u * (botY - topY);
                float pulse = 0.7f + 0.3f * (float)Math.Sin(t * 2.6f + b * 1.7f + Phase);
                float len = (12f + 18f * Hash(b * 13.1f + 4.3f)) * open * pulse;
                float dirX = toRight ? 1f : -1f;
                float dirY = (Hash(b * 7.9f + 1.7f) - 0.5f) * 0.7f;
                float px = ex, py = ey;
                int steps = Math.Max(4, (int)len);
                for (int s = 0; s < steps; s++)
                {
                    float q = s / (float)steps;
                    float nx = dirX * (1f - q * 0.55f);
                    float ny = dirY + (float)Math.Sin(q * 11f + b * 2.3f + t * 3f) * 0.45f;
                    px += nx * 1.1f;
                    py += ny * 0.85f;
                    float thick = Math.Max(0.55f, 2.2f * (1f - q * 0.85f));
                    float aInk = alpha * 0.92f * (0.45f + 0.55f * (1f - q));
                    PlotDisc(work, px, py, thick, 4f / 255f, 3f / 255f, 10f / 255f, aInk);
                    // 裂丝外侧冷光边
                    PlotDisc(work, px, py - thick * 0.85f, 0.7f, 150f / 255f, 224f / 255f, 255f / 255f, aInk * 0.42f);
                    if (s % 5 == 0)
                    {
                        AddLightAt(work, px, py, 90f / 255f, 150f / 255f, 255f / 255f, alpha * 0.18f);
                    }
                }
            }
        }

        private static void PlotDisc(float[] work, float px, float py, float r,
            float sr, float sg, float sb, float sa)
        {
            int ir = (int)Math.Ceiling(r);
            int ix = (int)Math.Floor(px);
            int iy = (int)Math.Floor(py);
            float r2 = r * r;
            for (int dy = -ir; dy <= ir; dy++)
            {
                int y = iy + dy;
                if (y < 0 || y >= Height) continue;
                for (int dx = -ir; dx <= ir; dx++)
                {
                    float ox = ix + dx + 0.5f - px;
                    float oy = y + 0.5f - py;
                    if (ox * ox + oy * oy > r2) continue;
                    int x = ix + dx;
                    if (x < 0 || x >= Width) continue;
                    Over(work, (y * Width + x) * 4, sr, sg, sb, sa);
                }
            }
        }

        private static void AddLightAt(float[] work, float px, float py,
            float sr, float sg, float sb, float amount)
        {
            int ix = (int)Math.Floor(px), iy = (int)Math.Floor(py);
            for (int dy = -2; dy <= 2; dy++)
            {
                int y = iy + dy;
                if (y < 0 || y >= Height) continue;
                for (int dx = -2; dx <= 2; dx++)
                {
                    int x = ix + dx;
                    if (x < 0 || x >= Width) continue;
                    int idx = (y * Width + x) * 4;
                    // 只给已有像素加光，不把透明外圈点亮
                    float da = work[idx + 3];
                    if (da <= 0.02f) continue;
                    float fall = Math.Max(0f, 1f - (float)Math.Sqrt(dx * dx + dy * dy) / 2.8f);
                    AddLight(work, idx, sr, sg, sb, amount * fall * da);
                }
            }
        }

        private static void BuildShape(float[] left, float[] right, float[] axis, float cx, float hh, float open, float t)
        {
            float widthScale = Lerp(0.2f, 1f, open);
            for (int i = 0; i <= Segments; i++)
            {
                float u = i / (float)Segments;
                float axisX = cx + Tilt * (hh * (1f - 2f * u))
                                   + HalfWidth * 0.08f * (float)Math.Sin(u * 9.5f + Seed + Phase)
                                   + 0.5f * (float)Math.Sin(u * 23f + Seed * 2.3f);
                axis[i] = axisX;

                float baseHalf = SampleSilhouette(u) * HalfWidth;
                // 缓慢的整体呼吸脉动，保留撕裂体量，不做逐段尖刺抖动
                float breathe = 1f + 0.072f * (float)Math.Sin(t * 2.1f + u * 6.7f + Phase)
                                   + 0.030f * (float)Math.Sin(t * 5.3f + u * 15.1f);
                // 细小的棱面错位，模拟碎晶边缘而不是平滑曲线
                float jitL = 0.055f * HalfWidth * (Hash(Seed * 11.3f + i * 4.7f) - 0.5f);
                float jitR = 0.055f * HalfWidth * (Hash(Seed * 17.9f + i * 5.3f + 20f) - 0.5f);
                float asym = 1f + 0.035f * (float)Math.Sin(u * 11.3f + Seed * 1.9f);
                float wl = (baseHalf * asym + jitL) * breathe * widthScale;
                float wr = (baseHalf / asym + jitR) * breathe * widthScale;

                left[i] = axisX - wl;
                right[i] = axisX + wr;
            }
        }

        private static float SampleSilhouette(float u)
        {
            if (u <= 0f) return Silhouette[0];
            int last = Silhouette.Length - 1;
            if (u >= 1f) return Silhouette[last];
            float fi = u * last;
            int i0 = (int)fi;
            if (i0 >= last) i0 = last - 1;
            return Lerp(Silhouette[i0], Silhouette[i0 + 1], fi - i0);
        }

        private static void DrawStars(float[] work, float cx, float cy, float topY, float botY, float hh,
            float[] left, float[] right, float t, float alpha)
        {
            for (int i = 0; i < Stars.Length; i++)
            {
                Star s = Stars[i];
                float sx = cx + s.X * HalfWidth;
                float sy = cy + s.Y * hh * 0.92f;
                if (sy <= topY || sy >= botY) continue;

                float u = (sy - topY) / (botY - topY);
                float fi = u * Segments;
                int i0 = (int)fi;
                if (i0 >= Segments) i0 = Segments - 1;
                float f = fi - i0;
                float lx = Lerp(left[i0], left[i0 + 1], f);
                float rx = Lerp(right[i0], right[i0 + 1], f);
                if (sx <= lx + 0.6f || sx >= rx - 0.6f) continue;

                float tw = 0.35f + 0.65f * (float)Math.Pow(0.5 + 0.5 * Math.Sin(t * 2.4f + s.Twinkle), 1.5);
                float bright = s.Size > 2.0f ? 1f : 0.75f;
                float size = Math.Max(1f, s.Size * 0.75f);
                float sa = alpha * tw * bright * 0.75f;
                int x0 = (int)Math.Floor(sx - size * 0.5f);
                int x1 = (int)Math.Ceiling(sx + size * 0.5f) - 1;
                int y0 = (int)Math.Floor(sy - size * 0.5f);
                int y1 = (int)Math.Ceiling(sy + size * 0.5f) - 1;
                for (int py = y0; py <= y1; py++)
                {
                    if (py < 0 || py >= Height) continue;
                    for (int px = x0; px <= x1; px++)
                    {
                        if (px < 0 || px >= Width) continue;
                        int idx = (py * Width + px) * 4;
                        Over(work, idx, 232f / 255f, 248f / 255f, 255f / 255f, sa);
                    }
                }
            }
        }

        private static void DrawSeamPinpoints(float[] work, float cx, float topY, float botY, float hh,
            float sway, float t, float alpha)
        {
            float span = botY - topY;
            for (int i = 0; i < 5; i++)
            {
                float u = ((i * 0.17f + Phase * 0.13f) % 0.86f) + 0.07f;
                float py = topY + u * span;
                float ax = cx + Tilt * (hh * (1f - 2f * u)) + sway * 4f * u * (1f - u);
                float px = ax + (Hash(Seed + i * 7.7f) - 0.5f) * 2.2f;
                float tw = 0.4f + 0.6f * (float)Math.Pow(0.5 + 0.5 * Math.Sin(t * 3.7f + i * 2.1f + Phase), 2);
                float sa = alpha * tw * 0.9f;
                for (int dy = -1; dy <= 1; dy++)
                {
                    for (int dx = -1; dx <= 1; dx++)
                    {
                        int ix = (int)Math.Floor(px) + dx;
                        int iy = (int)Math.Floor(py) + dy;
                        if (ix < 0 || ix >= Width || iy < 0 || iy >= Height) continue;
                        int idx = (iy * Width + ix) * 4;
                        Over(work, idx, 245f / 255f, 253f / 255f, 255f / 255f, sa);
                    }
                }
            }
        }

        private static void WriteBytes(float[] work, byte[] pOut)
        {
            for (int i = 0; i < work.Length; i += 4)
            {
                pOut[i] = (byte)(Clamp01(work[i]) * 255f + 0.5f);
                pOut[i + 1] = (byte)(Clamp01(work[i + 1]) * 255f + 0.5f);
                pOut[i + 2] = (byte)(Clamp01(work[i + 2]) * 255f + 0.5f);
                pOut[i + 3] = (byte)(Clamp01(work[i + 3]) * 255f + 0.5f);
            }
        }

        private static Star[] BuildStars()
        {
            var stars = new Star[StarCount];
            for (int i = 0; i < StarCount; i++)
            {
                stars[i] = new Star
                {
                    X = (Hash(i * 3.17f + 1.3f) * 2f - 1f) * 0.58f,
                    Y = (Hash(i * 5.71f + 2.1f) * 2f - 1f) * 0.86f,
                    Size = 0.8f + Hash(i * 7.31f + 4.7f) * 1.7f,
                    Twinkle = Hash(i * 9.13f + 8.9f) * 6.283185f
                };
            }
            return stars;
        }

        private static float SeamAlpha(float u)
        {
            if (u <= 0.12f) return 0.6f * Smooth(u / 0.12f);
            if (u <= 0.55f) return Lerp(0.6f, 0.82f, Smooth((u - 0.12f) / 0.43f));
            if (u <= 0.90f) return Lerp(0.82f, 0.55f, Smooth((u - 0.55f) / 0.35f));
            return Lerp(0.55f, 0f, Smooth((u - 0.90f) / 0.10f));
        }

        private static void Over(float[] work, int idx, float sr, float sg, float sb, float sa)
        {
            if (sa <= 0f) return;
            float da = work[idx + 3];
            float outA = sa + da * (1f - sa);
            if (outA <= 1e-6f)
            {
                work[idx] = work[idx + 1] = work[idx + 2] = work[idx + 3] = 0f;
                return;
            }
            float inv = 1f / outA;
            work[idx] = (sr * sa + work[idx] * da * (1f - sa)) * inv;
            work[idx + 1] = (sg * sa + work[idx + 1] * da * (1f - sa)) * inv;
            work[idx + 2] = (sb * sa + work[idx + 2] * da * (1f - sa)) * inv;
            work[idx + 3] = outA;
        }

        private static void AddLight(float[] work, int idx, float sr, float sg, float sb, float amount)
        {
            if (amount <= 0f) return;
            work[idx] = Math.Min(1f, work[idx] + sr * amount);
            work[idx + 1] = Math.Min(1f, work[idx + 1] + sg * amount);
            work[idx + 2] = Math.Min(1f, work[idx + 2] + sb * amount);
        }

        private static float Hash(float n)
        {
            double s = Math.Sin(n * 127.1 + 311.7) * 43758.5453;
            return (float)(s - Math.Floor(s));
        }

        private static float Clamp(float v, float a, float b) => v < a ? a : (v > b ? b : v);
        private static float Clamp01(float v) => v < 0f ? 0f : (v > 1f ? 1f : v);
        private static float Lerp(float a, float b, float u) => a + (b - a) * u;
        private static float Smooth(float u)
        {
            u = Clamp01(u);
            return u * u * (3f - 2f * u);
        }
    }
}
