
using System.Collections.Generic;
using UnityEngine;

namespace Code.Combat.Fx
{
    internal static class RealmHaloArt
    {
        private const int Size = 160;

        private static readonly Dictionary<int, Sprite> _cache = new Dictionary<int, Sprite>(8);

        internal static Sprite Get(int pTier, int pLayer)
        {
            int tierIdx = pTier >= 13 ? 2 : (pTier >= 12 ? 1 : 0);
            int layer = pLayer;
            if (layer < 0) layer = 0;
            int maxLayer = tierIdx;
            if (layer > maxLayer) layer = maxLayer;
            int key = tierIdx * 4 + layer;
            Sprite s;
            if (_cache.TryGetValue(key, out s) && s != null) return s;
            s = Build(tierIdx, layer);
            _cache[key] = s;
            return s;
        }


        private static Sprite Build(int pTierIdx, int pLayer)
        {
            Texture2D tex = new Texture2D(Size, Size, TextureFormat.RGBA32, false);
            tex.filterMode = FilterMode.Bilinear;
            tex.wrapMode = TextureWrapMode.Clamp;
            Color32[] px = new Color32[Size * Size];
            Color32 clear = new Color32(255, 255, 255, 0);
            for (int i = 0; i < px.Length; i++) px[i] = clear;

            float half = Size * 0.5f;
            float aa = 1.35f / half;
            for (int y = 0; y < Size; y++)
            {
                for (int x = 0; x < Size; x++)
                {
                    float dx = (x - half + 0.5f) / half;
                    float dy = (y - half + 0.5f) / half;
                    float d = Mathf.Sqrt(dx * dx + dy * dy);
                    if (d > 0.995f) continue;
                    float ang = Mathf.Atan2(dy, dx);
                    float a;
                    if (pTierIdx == 0) a = HaloGod(d, ang, aa);
                    else if (pTierIdx == 1) a = pLayer == 0 ? HaloTrueCore(d, ang, aa) : HaloTrueOuter(d, ang, aa);
                    else a = pLayer == 0 ? HaloOverCore(d, ang, aa) : (pLayer == 1 ? HaloOverMid(d, ang, aa) : HaloOverOuter(d, ang, aa));
                    if (a <= 0.003f) continue;
                    px[y * Size + x] = new Color32(255, 255, 255, (byte)(Mathf.Clamp01(a) * 255f));
                }
            }
            tex.SetPixels32(px);
            tex.Apply(false, false);
            return Sprite.Create(tex, new Rect(0f, 0f, Size, Size), new Vector2(0.5f, 0.5f), Size, 0, SpriteMeshType.FullRect);
        }


        private static float HaloGod(float d, float ang, float aa)
        {
            float a = 0f;
            a = Mathf.Max(a, Ring(d, 0.945f, aa * 1.4f) * 0.85f);
            a = Mathf.Max(a, Ticks(ang, d, 32, 0.858f, 0.925f, 0.0090f, aa) * 0.9f);
            a = Mathf.Max(a, Ring(d, 0.822f, aa * 1.9f));
            a = Mathf.Max(a, Nodes(d, ang, 4, 0.731f, 0.042f, aa, 0f) * 0.95f);
            a = Mathf.Max(a, Ring(d, 0.640f, aa * 1.5f) * 0.9f);
            a = Mathf.Max(a, Polygon(d, ang, 4, 0.575f, aa * 1.7f, Mathf.PI * 0.25f) * 0.82f);
            a = Mathf.Max(a, Ring(d, 0.300f, aa * 1.4f) * 0.7f);
            a = Mathf.Max(a, Ring(d, 0.120f, aa * 1.2f) * 0.45f);
            return a;
        }

        private static float HaloTrueCore(float d, float ang, float aa)
        {
            float a = 0f;
            a = Mathf.Max(a, Ring(d, 0.900f, aa * 1.6f));
            a = Mathf.Max(a, Ring(d, 0.760f, aa * 1.5f) * 0.85f);
            a = Mathf.Max(a, Polygon(d, ang, 6, 0.620f, aa * 1.7f, 0f) * 0.82f);
            a = Mathf.Max(a, Nodes(d, ang, 8, 0.830f, 0.040f, aa, 0.15f));
            a = Mathf.Max(a, Ring(d, 0.430f, aa * 1.4f) * 0.7f);
            a = Mathf.Max(a, Ring(d, 0.200f, aa * 1.2f) * 0.45f);
            return a;
        }

        private static float HaloTrueOuter(float d, float ang, float aa)
        {
            float a = 0f;
            a = Mathf.Max(a, Ring(d, 0.965f, aa * 1.3f) * 0.8f);
            a = Mathf.Max(a, RuneBand(ang, d, 24, 0.795f, 0.905f, 0.30f) * 0.95f);
            a = Mathf.Max(a, Ring(d, 0.775f, aa * 1.3f) * 0.7f);
            a = Mathf.Max(a, Spokes(ang, d, 8, 0.660f, 0.760f, 0.0060f, aa) * 0.6f);
            a = Mathf.Max(a, Chevrons(d, ang, 6, 0.700f, 0.042f, aa, 0.35f) * 0.9f);
            return a;
        }

        private static float HaloOverCore(float d, float ang, float aa)
        {
            float a = 0f;
            a = Mathf.Max(a, Star6Ang(d, ang, 0.660f, aa * 1.5f));
            a = Mathf.Max(a, Ring(d, 0.720f, aa * 1.4f) * 0.8f);
            a = Mathf.Max(a, Ring(d, 0.300f, aa * 1.5f) * 0.9f);
            a = Mathf.Max(a, Ring(d, 0.140f, aa * 1.3f) * 0.6f);
            return a;
        }

        private static float HaloOverMid(float d, float ang, float aa)
        {
            float a = 0f;
            a = Mathf.Max(a, Ring(d, 0.930f, aa * 1.5f) * 0.9f);
            a = Mathf.Max(a, Ticks(ang, d, 48, 0.842f, 0.905f, 0.0060f, aa) * 0.8f);
            a = Mathf.Max(a, Ticks(ang, d, 24, 0.790f, 0.836f, 0.011f, aa) * 0.95f);
            a = Mathf.Max(a, Ring(d, 0.760f, aa * 1.3f) * 0.65f);
            return a;
        }

        private static float HaloOverOuter(float d, float ang, float aa)
        {
            float a = 0f;
            a = Mathf.Max(a, Ring(d, 0.975f, aa * 1.2f) * 0.7f);
            a = Mathf.Max(a, RuneBand(ang, d, 32, 0.870f, 0.950f, 0.26f) * 0.85f);
            a = Mathf.Max(a, Nodes(d, ang, 8, 0.812f, 0.034f, aa, 0f) * 0.9f);
            return a;
        }


        private static float Ring(float d, float r, float w)
        {
            float x = Mathf.Abs(d - r);
            return 1f - Mathf.SmoothStep(w * 0.45f, w, x);
        }

        private static float Ticks(float ang, float d, int count, float rIn, float rOut, float halfW, float aa)
        {
            if (d < rIn || d > rOut) return 0f;
            float cell = Mathf.PI * 2f / count;
            float rel = Mathf.Repeat(ang + cell * 0.5f, cell) - cell * 0.5f;
            float lateral = Mathf.Abs(rel) * Mathf.Max(0.4f, d);
            float lateralA = 1f - Mathf.SmoothStep(halfW * 0.5f, halfW, lateral);
            float endA = Mathf.SmoothStep(0f, aa * 0.9f, Mathf.Min(d - rIn, rOut - d));
            return lateralA * endA;
        }

        private static float Spokes(float ang, float d, int count, float rIn, float rOut, float halfW, float aa)
        {
            return Ticks(ang, d, count, rIn, rOut, halfW, aa);
        }

        private static float Nodes(float d, float ang, int count, float r, float half, float aa, float rotRad)
        {
            float cell = Mathf.PI * 2f / count;
            float idxF = Mathf.Floor((ang - rotRad) / cell + 0.5f);
            float rel = ang - rotRad - idxF * cell;
            float u = d - r;
            float v = rel * r;
            float m = Mathf.Abs(u) + Mathf.Abs(v);
            return 1f - Mathf.SmoothStep(half * 0.55f, half, m);
        }

        private static float Chevrons(float d, float ang, int count, float r, float size, float aa, float rotRad)
        {
            float cell = Mathf.PI * 2f / count;
            float idxF = Mathf.Floor((ang - rotRad) / cell + 0.5f);
            float rel = ang - rotRad - idxF * cell;
            float u = d - r;
            if (Mathf.Abs(u) > size * 1.8f || Mathf.Abs(rel * r) > size * 1.8f) return 0f;
            float v = rel * r;
            float w = Mathf.Max(0.0045f, aa * 1.1f);
            float a = Segment(u, v, -size * 0.55f, -size, 0f, size, w);
            a = Mathf.Max(a, Segment(u, v, 0f, size, size * 0.55f, -size, w));
            return a;
        }

        private static float RuneBand(float ang, float d, int count, float rIn, float rOut, float fill)
        {
            if (d < rIn || d > rOut) return 0f;
            float cell = Mathf.PI * 2f / count;
            float idxF = Mathf.Floor(ang / cell + 0.5f);
            int idx = ((int)idxF % count + count) % count;
            float rel = ang - idxF * cell;
            float lateral = Mathf.Abs(rel) * d;
            float span = cell * d * 0.5f * fill;
            if (lateral > span) return 0f;
            float endFade = 1f - Mathf.SmoothStep(span * 0.72f, span, lateral);

            int bars = 2 + (int)(Hash(idx) * 2f);
            float a = 0f;
            for (int i = 0; i < bars; i++)
            {
                float h1 = Hash(idx * 37 + i * 11);
                float h2 = Hash(idx * 7 + i * 5);
                float rr = Mathf.Lerp(rIn, rOut, (i + 1f) / (bars + 1f)) + (h2 - 0.5f) * (rOut - rIn) * 0.18f;
                float halfLen = Mathf.Lerp(0.010f, 0.022f, Hash(idx * 13 + i * 3));
                float w = Mathf.Lerp(0.004f, 0.0058f, h1);
                float band = 1f - Mathf.SmoothStep(w * 0.5f, w, Mathf.Abs(d - rr));
                float lenA = 1f - Mathf.SmoothStep(halfLen * 0.55f, halfLen, Mathf.Abs(rel * d));
                a = Mathf.Max(a, band * lenA);
            }
            return a * endFade;
        }

        private static float Polygon(float d, float ang, int sides, float r, float w, float rotRad)
        {
            float cell = Mathf.PI * 2f / sides;
            float rel = Mathf.Repeat(ang - rotRad + cell * 0.5f, cell) - cell * 0.5f;
            if (Mathf.Abs(rel) > cell * 0.5f * 1.05f) return 0f;
            float apothem = r * Mathf.Cos(cell * 0.5f);
            float perp = d * Mathf.Cos(rel);
            float dist = Mathf.Abs(perp - apothem);
            return 1f - Mathf.SmoothStep(w * 0.45f, w, dist);
        }

        private static float Star6Ang(float d, float ang, float r, float w)
        {
            float a = 0f;
            const float spacing = Mathf.PI * 2f / 3f;
            for (int t = 0; t < 2; t++)
            {
                float rot = t * (Mathf.PI / 3f);
                float rel = Mathf.Repeat(ang - rot + spacing * 0.5f, spacing) - spacing * 0.5f;
                float perp = d * Mathf.Cos(rel);
                if (d > r * 1.04f) continue;
                float dist = Mathf.Abs(perp - r * 0.5f);
                a = Mathf.Max(a, 1f - Mathf.SmoothStep(w * 0.45f, w, dist));
            }
            return a;
        }

        private static float Segment(float px, float py, float ax, float ay, float bx, float by, float w)
        {
            float vx = bx - ax, vy = by - ay;
            float wx = px - ax, wy = py - ay;
            float len2 = vx * vx + vy * vy;
            float t = len2 > 1e-6f ? Mathf.Clamp01((wx * vx + wy * vy) / len2) : 0f;
            float dx = wx - vx * t, dy = wy - vy * t;
            float dist = Mathf.Sqrt(dx * dx + dy * dy);
            return 1f - Mathf.SmoothStep(w * 0.45f, w, dist);
        }

        private static float Hash(int n)
        {
            unchecked
            {
                uint h = (uint)n * 2654435761u;
                h ^= h >> 15;
                h *= 2246822519u;
                h ^= h >> 13;
                return (h & 0xFFFFFF) / 16777215f;
            }
        }
    }
}
