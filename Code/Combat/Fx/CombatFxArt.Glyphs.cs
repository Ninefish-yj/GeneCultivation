using System;
using System.Collections.Generic;
using UnityEngine;

namespace Code.Combat.Fx
{
    internal static partial class CombatFxArt
    {

        private static float GlyphFlameAt(int x, int y, int w, int h, int seed)
        {
            float cx = (w - 1) * 0.5f, cy = (h - 1) * 0.5f;
            float bend = ((seed % 5) - 2) * 0.06f;
            float a = 0f;
            for (int i = -1; i <= 1; i++)
            {
                float fx = cx + i * 7f * ((seed + i) % 3 == 0 ? 0.5f : 1f);
                float tipX = fx + bend * 18f;
                float tipY = cy - 20f - ((seed + i) % 2) * 4f;
                float baseY = cy + 14f;
                float seg = SegDist(x, y, fx, baseY, tipX, tipY);
                float thick = 5.5f - i * 1.2f;
                if (seg < thick) a = Mathf.Max(a, (1f - seg / thick) * 0.95f);
            }
            return Mathf.Clamp01(a);
        }

        private static float GlyphIceCrystalAt(int x, int y, int w, int h, int seed)
        {
            float cx = (w - 1) * 0.5f, cy = (h - 1) * 0.5f;
            float a = 0f;
            float R = 22f + (seed % 3) * 2f;
            for (int i = 0; i < 6; i++)
            {
                float ang = i * Mathf.PI / 3f + ((seed % 2) * 0.05f);
                float ex = cx + Mathf.Cos(ang) * R, ey = cy + Mathf.Sin(ang) * R;
                a = Mathf.Max(a, SegGlow(x, y, cx, cy, ex, ey, 2.6f));
                float bx = cx + Mathf.Cos(ang) * R * 0.55f, by = cy + Mathf.Sin(ang) * R * 0.55f;
                float off = ang + Mathf.PI / 2f;
                float br = R * (0.3f + (seed % 4) * 0.06f);
                a = Mathf.Max(a, SegGlow(x, y, bx, by, bx + Mathf.Cos(off) * br, by + Mathf.Sin(off) * br, 1.8f));
                a = Mathf.Max(a, SegGlow(x, y, bx, by, bx - Mathf.Cos(off) * br, by - Mathf.Sin(off) * br, 1.8f));
            }
            return Mathf.Clamp01(a);
        }

        private static float GlyphBoltAt(int x, int y, int w, int h, int seed)
        {
            float cx = (w - 1) * 0.5f, cy = (h - 1) * 0.5f;
            int n = 3 + (seed % 3);
            float a = 0f;
            float px = cx - 10f, py = cy - 20f;
            float targetX = cx + 8f * (((seed / 3) % 2) == 0 ? -1f : 1f), targetY = cy + 22f;
            for (int i = 0; i <= n; i++)
            {
                float t = i / (float)n;
                float nx = px + (targetX - px) * t + (i > 0 && i < n ? Mathf.Sin(i * 9f + seed) * 6f : 0f);
                float ny = py + (targetY - py) * t;
                if (i > 0) a = Mathf.Max(a, SegGlow(x, y, px, py, nx, ny, 3.4f));
                px = nx; py = ny;
            }
            float sx = cx - 4f, sy = cy;
            a = Mathf.Max(a, SegGlow(x, y, sx, sy, sx - 12f, sy - 8f, 2.2f));
            return Mathf.Clamp01(a);
        }

        private static float GlyphWindEdgeAt(int x, int y, int w, int h, int seed)
        {
            float cx = (w - 1) * 0.5f, cy = (h - 1) * 0.5f;
            float a = 0f;
            float baseAng = (seed % 6) * 0.12f;
            for (int i = 0; i < 3; i++)
            {
                float ang = baseAng + i * Mathf.PI * 2f / 3f;
                float sx = cx + Mathf.Cos(ang) * 6f, sy = cy + Mathf.Sin(ang) * 6f;
                float ex = cx + Mathf.Cos(ang) * 24f, ey = cy + Mathf.Sin(ang) * 24f;
                a = Mathf.Max(a, SegGlow(x, y, sx, sy, ex, ey, 4f));
                float txa = ex + Mathf.Cos(ang + 0.5f) * 6f, tya = ey + Mathf.Sin(ang + 0.5f) * 6f;
                float txb = ex + Mathf.Cos(ang - 0.5f) * 6f, tyb = ey + Mathf.Sin(ang - 0.5f) * 6f;
                a = Mathf.Max(a, TriGlow(x, y, ex, ey, txa, tya, txb, tyb));
            }
            return Mathf.Clamp01(a);
        }

        private static float GlyphWaveAt(int x, int y, int w, int h, int seed)
        {
            float cx = (w - 1) * 0.5f, cy = (h - 1) * 0.5f;
            float a = 0f;
            int rings = 2 + (seed % 2);
            for (int i = 1; i <= rings; i++)
            {
                float r = 10f + i * 7f + (seed % 3);
                float d = Mathf.Sqrt((x - cx) * (x - cx) + (y - cy + 6f) * (y - cy + 6f));
                float edge = Mathf.Abs(d - r);
                if (edge < 2.2f) a = Mathf.Max(a, (1f - edge / 2.2f) * 0.8f);
            }
            float dx = cx - 8f + (seed % 3), dy = cy - 14f;
            float dDrop = Mathf.Sqrt((x - dx) * (x - dx) + (y - dy) * (y - dy));
            if (dDrop < 6f) a = Mathf.Max(a, 0.9f * (1f - dDrop / 6f * 0.4f));
            float seg2 = SegDist(x, y, dx, dy + 3f, dx + 4f, dy + 12f);
            if (seg2 < 3f) a = Mathf.Max(a, (1f - seg2 / 3f) * 0.8f);
            return Mathf.Clamp01(a);
        }

        private static float GlyphRockAt(int x, int y, int w, int h, int seed)
        {
            float cx = (w - 1) * 0.5f, cy = (h - 1) * 0.5f;
            float a = 0f;
            float skew = ((seed % 5) - 2) * 0.08f;
            float topX = cx + skew * 10f;
            float d1 = SegDist(x, y, topX, cy - 22f, cx - 18f, cy + 6f);
            float d2 = SegDist(x, y, topX, cy - 22f, cx + 18f, cy + 6f);
            float d3 = SegDist(x, y, cx - 18f, cy + 6f, cx + 8f, cy + 22f);
            float d4 = SegDist(x, y, cx + 18f, cy + 6f, cx - 8f, cy + 22f);
            float t = 3.2f;
            a = Mathf.Max(Mathf.Max(a, 1f - Mathf.Min(d1, d3) / t), 1f - Mathf.Min(d2, d4) / t);
            float cr = ((seed / 5) % 3) * 0.3f + 0.5f;
            a = Mathf.Max(a, SegGlow(x, y, cx - cr * 8f, cy - cr * 6f, cx + cr * 6f, cy + cr * 4f, 2f));
            return Mathf.Clamp01(a);
        }

        private static float GlyphMetalEdgeAt(int x, int y, int w, int h, int seed)
        {
            float cx = (w - 1) * 0.5f, cy = (h - 1) * 0.5f;
            float a = 0f;
            int dir = (seed % 2) == 0 ? 1 : -1;
            for (int i = 0; i <= 12; i++)
            {
                float t = i / 12f;
                float ang = -1.1f + t * 2.2f;
                float px1 = cx + Mathf.Cos(ang) * (14f + 6f * t) * dir, py1 = cy + Mathf.Sin(ang) * 14f - 6f * t;
                float px2 = cx + Mathf.Cos(-ang) * (14f + 6f * t) * dir, py2 = cy - Mathf.Sin(-ang) * 14f + 6f * t;
                if (i > 0)
                {
                    a = Mathf.Max(a, SegGlow(x, y, prev1x, prev1y, px1, py1, 3f));
                    a = Mathf.Max(a, SegGlow(x, y, prev2x, prev2y, px2, py2, 3f));
                }
                prev1x = px1; prev1y = py1; prev2x = px2; prev2y = py2;
            }
            return Mathf.Clamp01(a);
        }
        private static float prev1x, prev1y, prev2x, prev2y;

        private static float GlyphHolyRayAt(int x, int y, int w, int h, int seed)
        {
            float cx = (w - 1) * 0.5f, cy = (h - 1) * 0.5f;
            float a = 0f;
            int rays = 8 + (seed % 9);
            float R = 26f;
            float d = Mathf.Sqrt((x - cx) * (x - cx) + (y - cy) * (y - cy));
            if (d < 7f) a = Mathf.Max(a, 1f - d / 7f);
            for (int i = 0; i < rays; i++)
            {
                float ang = i * Mathf.PI * 2f / rays + ((seed % 4) * 0.07f);
                float ex = cx + Mathf.Cos(ang) * R, ey = cy + Mathf.Sin(ang) * R;
                a = Mathf.Max(a, SegGlow(x, y, cx, cy, ex, ey, 2.4f));
            }
            return Mathf.Clamp01(a);
        }

        private static float GlyphShadowArcAt(int x, int y, int w, int h, int seed)
        {
            float cx = (w - 1) * 0.5f, cy = (h - 1) * 0.5f;
            float a = 0f;
            for (int i = 0; i <= 20; i++)
            {
                float t = i / 20f;
                float ang = 0.3f + t * (Mathf.PI * 2f - 0.6f);
                float rx = 20f + (seed % 3) * 2f, ry = 12f + ((seed / 3) % 2) * 3f;
                float px = cx + Mathf.Cos(ang) * rx, py = cy + Mathf.Sin(ang) * ry;
                if (i > 0) a = Mathf.Max(a, SegGlow(x, y, prevArcX, prevArcY, px, py, 2.8f));
                prevArcX = px; prevArcY = py;
            }
            float dx = cx + ((seed % 5) - 2) * 2f, dy = cy;
            float dEye = Mathf.Sqrt((x - dx) * (x - dx) + ((y - dy) * 0.45f) * ((y - dy) * 0.45f));
            if (dEye < 6f) a = Mathf.Max(a, 0.95f * (1f - dEye / 6f * 0.3f));
            return Mathf.Clamp01(a);
        }
        private static float prevArcX, prevArcY;

        private static float GlyphBloodDropAt(int x, int y, int w, int h, int seed)
        {
            float cx = (w - 1) * 0.5f, cy = (h - 1) * 0.5f;
            float a = 0f;
            int drops = 2 + (seed % 2);
            for (int i = 0; i < drops; i++)
            {
                float dx = cx + (i == 0 ? 0f : ((seed % 3) - 1) * 14f);
                float dy = cy - (i == 0 ? 6f : -6f);
                float d = Mathf.Sqrt((x - dx) * (x - dx) + (y - dy) * (y - dy));
                if (d < 8f) a = Mathf.Max(a, 0.9f * (1f - d / 8f * 0.35f));
                float seg = SegDist(x, y, dx, dy + 2f, dx + 2f, dy + 13f);
                if (seg < 3f) a = Mathf.Max(a, (1f - seg / 3f) * 0.85f);
            }
            return Mathf.Clamp01(a);
        }

        private static float GlyphBoneScytheAt(int x, int y, int w, int h, int seed)
        {
            float cx = (w - 1) * 0.5f, cy = (h - 1) * 0.5f;
            float a = 0f;
            float bend = 0.15f + (seed % 4) * 0.05f;
            for (int i = 0; i <= 18; i++)
            {
                float t = i / 18f;
                float ang = Mathf.PI * (0.15f + t * 0.7f);
                float px = cx + Mathf.Cos(ang) * 22f, py = cy - 8f + Mathf.Sin(ang) * 20f;
                if (i > 0) a = Mathf.Max(a, SegGlow(x, y, prevSx, prevSy, px, py, 3.4f));
                prevSx = px; prevSy = py;
            }
            float hx1 = cx - 14f, hy1 = cy + 14f, hx2 = cx + 16f, hy2 = cy - 6f;
            a = Mathf.Max(a, SegGlow(x, y, hx1, hy1, hx2, hy2, 2.8f));
            return Mathf.Clamp01(a);
        }
        private static float prevSx, prevSy;

        private static float GlyphHeartAt(int x, int y, int w, int h, int seed)
        {
            float cx = (w - 1) * 0.5f, cy = (h - 1) * 0.5f;
            float a = 0f;
            float k = 0.8f + (seed % 3) * 0.1f;
            float nx = (x - cx) / 24f, ny = (y - cy) / 24f;
            float fx = Mathf.Abs(nx);
            float yy = ny * 1.15f - k * 0.35f * Mathf.Sqrt(fx);
            float curve = fx * fx + yy * yy;
            if (curve < 1.15f)
            {
                float inside = 1.15f - curve;
                if (inside > 0f && inside < 0.25f) a = Mathf.Max(a, inside / 0.25f);
                else if (inside >= 0.25f) a = Mathf.Max(a, 0.9f);
            }
            return Mathf.Clamp01(a);
        }

        private static float GlyphEyeAt(int x, int y, int w, int h, int seed)
        {
            float cx = (w - 1) * 0.5f, cy = (h - 1) * 0.5f;
            float a = 0f;
            float ex = (x - cx) / 20f, ey = (y - cy) / 12f;
            float d = ex * ex + ey * ey;
            if (d < 1f)
            {
                float ring = Mathf.Abs(d - 0.72f);
                if (ring < 0.14f) a = Mathf.Max(a, (0.14f - ring) / 0.14f);
                else if (d < 0.72f) a = Mathf.Max(a, 0.6f);
                else a = Mathf.Max(a, 0.15f);
            }
            float pox = cx + ((seed % 5) - 2) * 3f, poy = cy + ((seed / 5) % 3 - 1) * 3f;
            float pd = Mathf.Sqrt((x - pox) * (x - pox) + (y - poy) * (y - poy));
            if (pd < 5f) a = Mathf.Max(a, 0.95f * (1f - pd / 5f * 0.2f));
            return Mathf.Clamp01(a);
        }

        private static float GlyphClawAt(int x, int y, int w, int h, int seed)
        {
            float cx = (w - 1) * 0.5f, cy = (h - 1) * 0.5f;
            float a = 0f;
            float gap = 6f + (seed % 3) * 1.5f;
            for (int i = -1; i <= 1; i++)
            {
                float bx = cx + i * gap, by = cy + 16f;
                float ex = bx + (i * 3f) + ((seed % 2) * 2f), ey = cy - 14f - Mathf.Abs(i) * 3f;
                a = Mathf.Max(a, SegGlow(x, y, bx, by, ex, ey, 4f));
                a = Mathf.Max(a, TriGlow(x, y, ex, ey, ex + 5f, ey + 4f, ex - 3f, ey + 6f));
            }
            return Mathf.Clamp01(a);
        }

        private static float GlyphHourglassAt(int x, int y, int w, int h, int seed)
        {
            float cx = (w - 1) * 0.5f, cy = (h - 1) * 0.5f;
            float a = 0f;
            float topX = cx, topY = cy - 20f, botX = cx, botY = cy + 20f;
            a = Mathf.Max(a, SegGlow(x, y, topX, topY, cx - 14f, cy, 3f));
            a = Mathf.Max(a, SegGlow(x, y, topX, topY, cx + 14f, cy, 3f));
            a = Mathf.Max(a, SegGlow(x, y, cx - 14f, cy, botX, botY, 3f));
            a = Mathf.Max(a, SegGlow(x, y, cx + 14f, cy, botX, botY, 3f));
            float sandY = cy + 4f + (seed % 4) * 2f;
            for (int sy = (int)cy + 6; sy < (int)(cy + 18f); sy += 4)
            {
                float half = 14f * (sy - cy) / 20f;
                if (Mathf.Abs(y - sy) < 2f && Mathf.Abs(x - cx) < half) a = Mathf.Max(a, 0.5f);
            }
            return Mathf.Clamp01(a);
        }

        private static float GlyphMoonAt(int x, int y, int w, int h, int seed)
        {
            float cx = (w - 1) * 0.5f, cy = (h - 1) * 0.5f;
            float a = 0f;
            float bend = 10f + (seed % 3) * 2f;
            float dOut = Mathf.Sqrt((x - cx) * (x - cx) + (y - cy) * (y - cy));
            float innerCx = cx + bend, innerCy = cy;
            float dIn = Mathf.Sqrt((x - innerCx) * (x - innerCx) + (y - innerCy) * (y - innerCy));
            if (dOut < 20f && dIn > 12f)
            {
                float band = Mathf.Min(20f - dOut, dIn - 12f);
                if (band > 0f && band < 4f) a = Mathf.Max(a, band / 4f);
                else if (band >= 4f) a = Mathf.Max(a, 0.85f);
            }
            return Mathf.Clamp01(a);
        }

        private static float GlyphToxicAt(int x, int y, int w, int h, int seed)
        {
            float cx = (w - 1) * 0.5f, cy = (h - 1) * 0.5f;
            float a = 0f;
            float d = Mathf.Sqrt((x - cx) * (x - cx) + (y - cy) * (y - cy));
            if (d < 10f) a = Mathf.Max(a, 0.75f * (1f - d / 10f * 0.3f));
            int bubbles = 2 + (seed % 3);
            for (int i = 0; i < bubbles; i++)
            {
                float bx = cx + ((seed + i * 7) % 21) - 10f;
                float by = cy - 8f - ((seed + i * 13) % 16);
                float bd = Mathf.Sqrt((x - bx) * (x - bx) + (y - by) * (y - by));
                if (bd < 3.5f) a = Mathf.Max(a, 0.6f * (1f - bd / 3.5f));
            }
            return Mathf.Clamp01(a);
        }

        private static float GlyphVaporAt(int x, int y, int w, int h, int seed)
        {
            float cx = (w - 1) * 0.5f, cy = (h - 1) * 0.5f;
            float a = 0f;
            int blobs = 3 + (seed % 3);
            for (int i = 0; i < blobs; i++)
            {
                float bx = cx + ((seed + i * 11) % 25) - 12f;
                float by = cy + ((seed + i * 17) % 19) - 9f;
                float r = 7f + ((seed + i * 3) % 5);
                float d = Mathf.Sqrt((x - bx) * (x - bx) + (y - by) * (y - by));
                if (d < r) a = Mathf.Max(a, 0.4f * (1f - d / r));
            }
            return Mathf.Clamp01(a);
        }

        private static float GlyphChainAt(int x, int y, int w, int h, int seed)
        {
            float cx = (w - 1) * 0.5f, cy = (h - 1) * 0.5f;
            float a = 0f;
            float r = 10f + (seed % 3) * 2f;
            float d1 = Mathf.Sqrt((x - cx + r * 0.5f) * (x - cx + r * 0.5f) + (y - cy) * (y - cy));
            float d2 = Mathf.Sqrt((x - cx - r * 0.5f) * (x - cx - r * 0.5f) + (y - cy) * (y - cy));
            float w1 = Mathf.Abs(d1 - r);
            float w2 = Mathf.Abs(d2 - r);
            if (w1 < 2.6f) a = Mathf.Max(a, (1f - w1 / 2.6f) * 0.9f);
            if (w2 < 2.6f) a = Mathf.Max(a, (1f - w2 / 2.6f) * 0.9f);
            return Mathf.Clamp01(a);
        }

        private static float GlyphWingAt(int x, int y, int w, int h, int seed)
        {
            float cx = (w - 1) * 0.5f, cy = (h - 1) * 0.5f;
            float a = 0f;
            float span = 20f + (seed % 3) * 4f;
            for (int i = 0; i < 3; i++)
            {
                float y0 = cy - 6f + i * 6f;
                float x1 = cx - span, y1 = cy - 12f + i * 8f;
                a = Mathf.Max(a, SegGlow(x, y, cx - 2f, y0, x1, y1, 3f - i * 0.5f));
            }
            for (int i = 0; i < 3; i++)
            {
                float y0 = cy - 6f + i * 6f;
                float x1 = cx + span, y1 = cy - 12f + i * 8f;
                a = Mathf.Max(a, SegGlow(x, y, cx + 2f, y0, x1, y1, 3f - i * 0.5f));
            }
            return Mathf.Clamp01(a);
        }

        private static float GlyphStarAt(int x, int y, int w, int h, int seed)
        {
            float cx = (w - 1) * 0.5f, cy = (h - 1) * 0.5f;
            float a = 0f;
            float r = 22f;
            int pts = 5 + (seed % 2) * 2;
            float d = Mathf.Sqrt((x - cx) * (x - cx) + (y - cy) * (y - cy));
            if (d > r) return 0f;
            float theta = Mathf.Atan2(y - cy, x - cx) + Mathf.PI / 2f;
            float step = Mathf.PI * 2f / pts;
            float k = theta / step - Mathf.Floor(theta / step);
            float inSeg = Mathf.Min(k, 1f - k) * step;
            float halfStep = step * 0.5f;
            float inR = r * (0.62f + (seed % 4) * 0.03f);
            float edge = inR + (r - inR) * (inSeg / halfStep);
            if (d < edge) a = Mathf.Max(a, 0.9f);
            return Mathf.Clamp01(a);
        }

        private static float GlyphSigilAt(int x, int y, int w, int h, int seed)
        {
            float cx = (w - 1) * 0.5f, cy = (h - 1) * 0.5f;
            float a = 0f;
            float r = 22f;
            float d = Mathf.Sqrt((x - cx) * (x - cx) + (y - cy) * (y - cy));
            float edge = Mathf.Abs(d - r);
            if (edge < 3f) a = Mathf.Max(a, (1f - edge / 3f) * 0.9f);
            int glyphs = 4 + (seed % 4);
            for (int i = 0; i < glyphs; i++)
            {
                float ang = i * Mathf.PI * 2f / glyphs + (seed % 7) * 0.09f;
                float bx = cx + Mathf.Cos(ang) * (r - 7f), by = cy + Mathf.Sin(ang) * (r - 7f);
                float ex = cx + Mathf.Cos(ang) * (r - 2f), ey = cy + Mathf.Sin(ang) * (r - 2f);
                a = Mathf.Max(a, SegGlow(x, y, bx, by, ex, ey, 2.2f));
            }
            return Mathf.Clamp01(a);
        }

        private static float GlyphRippleAt(int x, int y, int w, int h, int seed)
        {
            float cx = (w - 1) * 0.5f, cy = (h - 1) * 0.5f;
            float a = 0f;
            float r1 = 15f, r2 = 15f + 8f + (seed % 3);
            float d = Mathf.Sqrt((x - cx) * (x - cx) + (y - cy) * (y - cy));
            float e1 = Mathf.Abs(d - r1), e2 = Mathf.Abs(d - r2);
            if (e1 < 2.6f) a = Mathf.Max(a, (1f - e1 / 2.6f) * 0.9f);
            if (e2 < 2.6f) a = Mathf.Max(a, (1f - e2 / 2.6f) * 0.7f);
            return Mathf.Clamp01(a);
        }

        private static float GlyphShieldAt(int x, int y, int w, int h, int seed)
        {
            float cx = (w - 1) * 0.5f, cy = (h - 1) * 0.5f;
            float a = 0f;
            float nx = (x - cx) / 22f, ny = (y - cy) / 24f;
            float d = nx * nx + ny * ny;
            if (d < 1.05f)
            {
                float band = Mathf.Abs(d - 0.8f);
                if (band < 0.2f) a = Mathf.Max(a, (0.2f - band) / 0.2f);
                else if (d < 0.8f) a = Mathf.Max(a, 0.25f);
            }
            float seg = SegDist(x, y, cx, cy - 20f, cx, cy + 20f);
            if (seg < 3f) a = Mathf.Max(a, (1f - seg / 3f) * 0.8f);
            return Mathf.Clamp01(a);
        }

        private static float GlyphVineAt(int x, int y, int w, int h, int seed)
        {
            float cx = (w - 1) * 0.5f, cy = (h - 1) * 0.5f;
            float a = 0f;
            float px = cx - 12f, py = cy + 18f;
            for (int i = 1; i <= 10; i++)
            {
                float t = i / 10f;
                float nx = cx - 12f + t * 24f + Mathf.Sin(t * 3f + seed) * 6f;
                float ny = cy + 18f - t * 30f + Mathf.Cos(t * 2f + seed) * 4f;
                a = Mathf.Max(a, SegGlow(x, y, px, py, nx, ny, 2.6f));
                px = nx; py = ny;
            }
            return Mathf.Clamp01(a);
        }

        private static float GlyphPrismAt(int x, int y, int w, int h, int seed)
        {
            float cx = (w - 1) * 0.5f, cy = (h - 1) * 0.5f;
            float a = 0f;
            float skew = ((seed % 5) - 2) * 0.1f;
            float tx = cx + skew * 8f;
            a = Mathf.Max(a, SegGlow(x, y, tx, cy - 22f, cx - 14f, cy + 16f, 3.2f));
            a = Mathf.Max(a, SegGlow(x, y, tx, cy - 22f, cx + 16f, cy + 12f, 3.2f));
            a = Mathf.Max(a, SegGlow(x, y, cx - 14f, cy + 16f, cx + 6f, cy + 22f, 3f));
            a = Mathf.Max(a, SegGlow(x, y, cx + 16f, cy + 12f, cx - 6f, cy + 22f, 3f));
            a = Mathf.Max(a, SegGlow(x, y, tx, cy - 22f, cx, cy, 1.8f));
            return Mathf.Clamp01(a);
        }

        private static float SegDist(float x, float y, float x1, float y1, float x2, float y2)
        {
            float dx = x2 - x1, dy = y2 - y1;
            float len2 = dx * dx + dy * dy;
            float t = len2 < 0.0001f ? 0f : Mathf.Clamp01(((x - x1) * dx + (y - y1) * dy) / len2);
            float px = x1 + dx * t, py = y1 + dy * t;
            return Mathf.Sqrt((x - px) * (x - px) + (y - py) * (y - py));
        }

        private static float SegGlow(float x, float y, float x1, float y1, float x2, float y2, float thick)
        {
            float d = SegDist(x, y, x1, y1, x2, y2);
            if (d > thick) return 0f;
            return Mathf.Clamp01(1f - d / thick);
        }

        private static float TriGlow(float x, float y, float ax, float ay, float bx, float by, float cx2, float cy2)
        {
            float d = Mathf.Min(
                SegDist(x, y, ax, ay, bx, by),
                Mathf.Min(SegDist(x, y, bx, by, cx2, cy2), SegDist(x, y, cx2, cy2, ax, ay)));
            float t = 4f;
            if (d > t) return 0f;
            return Mathf.Clamp01(1f - d / t);
        }

    }
}
