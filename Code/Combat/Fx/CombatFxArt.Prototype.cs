using System;
using System.Collections.Generic;
using UnityEngine;

namespace Code.Combat.Fx
{
    public enum GlyphShape
    {
        Flame = 0,
        IceCrystal = 1,
        Bolt = 2,
        WindEdge = 3,
        Wave = 4,
        Rock = 5,
        MetalEdge = 6,
        HolyRay = 7,
        ShadowArc = 8,
        BloodDrop = 9,
        BoneScythe = 10,
        Heart = 11,
        Eye = 12,
        Claw = 13,
        Hourglass = 14,
        Moon = 15,
        Toxic = 16,
        Vapor = 17,
        Chain = 18,
        Wing = 19,
        Star = 20,
        Sigil = 21,
        Ripple = 22,
        Shield = 23,
        Vine = 24,
        Prism = 25,
        Dragon = 26,
        Count = 27
    }

    internal static partial class CombatFxArt
    {

        private static float GlyphDragonAt(int x, int y, int w, int h, int seed)
        {
            float cx = (w - 1) * 0.5f, cy = (h - 1) * 0.5f;
            float a = 0f;
            a = Mathf.Max(a, SegGlow(x, y, cx - 18f, cy + 4f, cx - 5f, cy - 12f, 4.5f));
            a = Mathf.Max(a, SegGlow(x, y, cx - 5f, cy - 12f, cx + 3f, cy - 21f, 4.5f));
            a = Mathf.Max(a, SegGlow(x, y, cx + 3f, cy - 21f, cx + 15f, cy + 2f, 4f));
            a = Mathf.Max(a, SegGlow(x, y, cx + 15f, cy + 2f, cx - 15f, cy + 6f, 3.5f));
            a = Mathf.Max(a, SegGlow(x, y, cx - 2f, cy - 19f, cx - 10f, cy - 28f, 2.5f));
            a = Mathf.Max(a, SegGlow(x, y, cx + 5f, cy - 20f, cx - 3f, cy - 30f, 2.5f));
            int mane = 3 + (seed % 2);
            for (int i = 0; i < mane; i++)
            {
                float ex = cx + 18f + i * 4f, ey = cy - 2f - i * 7f;
                a = Mathf.Max(a, SegGlow(x, y, cx + 13f, cy - 2f, ex, ey, 2.2f));
            }
            a = Mathf.Max(a, SegGlow(x, y, cx - 9f, cy - 2f, cx - 5f, cy - 2f, 1.6f));
            a = Mathf.Max(a, SegGlow(x, y, cx - 13f, cy + 5f, cx - 11f, cy + 12f, 1.8f));
            return Mathf.Clamp01(a);
        }

        private static float DecoLayer(int x, int y, int w, int h, int seed)
        {
            float cx = (w - 1) * 0.5f, cy = (h - 1) * 0.5f;
            int style = seed % 3;
            float a = 0f;
            if (style == 0)
            {
                for (int i = 0; i < 8; i++)
                {
                    float ang = i * Mathf.PI * 2f / 8f + (seed % 7) * 0.11f;
                    float bx = cx + Mathf.Cos(ang) * 16f, by = cy + Mathf.Sin(ang) * 16f;
                    float ex = cx + Mathf.Cos(ang) * 25f, ey = cy + Mathf.Sin(ang) * 25f;
                    a = Mathf.Max(a, SegGlow(x, y, bx, by, ex, ey, 1.6f));
                }
            }
            else if (style == 1)
            {
                a = Mathf.Max(a, SegGlow(x, y, cx - 24f, cy - 24f, cx - 13f, cy - 13f, 2.2f));
                a = Mathf.Max(a, SegGlow(x, y, cx + 13f, cy + 13f, cx + 24f, cy + 24f, 2.2f));
                a = Mathf.Max(a, SegGlow(x, y, cx + 24f, cy - 24f, cx + 13f, cy - 13f, 2.2f));
                a = Mathf.Max(a, SegGlow(x, y, cx - 13f, cy + 13f, cx - 24f, cy + 24f, 2.2f));
            }
            else
            {
                for (int i = 0; i < 6; i++)
                {
                    if (Hash(x, y, seed + i * 13, 0.4f) < 0.5f) continue;
                    float ang = i * Mathf.PI * 2f / 6f;
                    float px = cx + Mathf.Cos(ang) * 23f, py = cy + Mathf.Sin(ang) * 23f;
                    a = Mathf.Max(a, SegGlow(x, y, px, py - 2f, px, py + 2f, 1.8f));
                }
            }
            return a;
        }

        private static float GlyphMain(int x, int y, int w, int h, GlyphShape shape, int seed)
        {
            float baseA = GlyphMainBase(x, y, w, h, shape, seed);
            return Mathf.Clamp01(baseA + RuneDecoAt(x, y, w, h, seed ^ ((int)shape * 37)) * 0.5f);
        }

        private static float RuneDecoAt(int x, int y, int w, int h, int seed)
        {
            float cx = (w - 1) * 0.5f, cy = (h - 1) * 0.5f;
            float dx = x - cx, dy = y - cy;
            float dist = Mathf.Sqrt(dx * dx + dy * dy);
            float r = (w - 1) * 0.5f;
            int style = Mathf.Abs(seed) % 3;
            float a = 0f;
            if (style == 0)
            {
                float ringR = r * 0.84f;
                if (Mathf.Abs(dist - ringR) < 1.6f)
                {
                    float ang = Mathf.Atan2(dy, dx);
                    float step = Mathf.PI * 2f / 8f;
                    float k = ang / step;
                    float kf = k - Mathf.Floor(k);
                    float edge = 1f - Mathf.Abs(dist - ringR) / 1.6f;
                    if (Mathf.Min(kf, 1f - kf) * step < 0.22f) a = Mathf.Max(a, edge);
                    else a = Mathf.Max(a, edge * 0.35f);
                }
                for (int i = 0; i < 4; i++)
                {
                    float ang = i * Mathf.PI / 2f + 0.35f;
                    float ex = cx + Mathf.Cos(ang) * r * 0.9f, ey = cy + Mathf.Sin(ang) * r * 0.9f;
                    a = Mathf.Max(a, SegGlow(x, y, cx, cy, ex, ey, 1.1f) * 0.5f);
                }
            }
            else if (style == 1)
            {
                if (Mathf.Abs(dist - r * 0.86f) < 1.2f)
                    a = Mathf.Max(a, 1f - Mathf.Abs(dist - r * 0.86f) / 1.2f);
                float R = r * 0.6f;
                for (int i = 0; i < 3; i++)
                {
                    float ang = i * Mathf.PI * 2f / 3f + 0.1f;
                    float ex1 = cx + Mathf.Cos(ang) * R, ey1 = cy + Mathf.Sin(ang) * R;
                    float ex2 = cx + Mathf.Cos(ang + Mathf.PI) * R, ey2 = cy + Mathf.Sin(ang + Mathf.PI) * R;
                    a = Mathf.Max(a, SegGlow(x, y, ex1, ey1, ex2, ey2, 1.0f) * 0.45f);
                }
            }
            else
            {
                if (Mathf.Abs(dist - r * 0.8f) < 1.3f)
                    a = Mathf.Max(a, 1f - Mathf.Abs(dist - r * 0.8f) / 1.3f);
                if (Mathf.Abs(dist - r * 0.48f) < 1.0f)
                    a = Mathf.Max(a, (1f - Mathf.Abs(dist - r * 0.48f) / 1.0f) * 0.5f);
                for (int i = 0; i < 4; i++)
                {
                    float ang = i * Mathf.PI / 2f + Mathf.PI / 4f;
                    float ex = cx + Mathf.Cos(ang) * r * 0.8f, ey = cy + Mathf.Sin(ang) * r * 0.8f;
                    a = Mathf.Max(a, SegGlow(x, y, cx, cy, ex, ey, 0.9f) * 0.4f);
                }
                if (dist < 2.5f) a = Mathf.Max(a, 0.5f);
            }
            return Mathf.Clamp01(a);
        }

        private const int GlyphShapeCount = (int)GlyphShape.Count;

        private static GlyphShape NormalizeShape(GlyphShape shape, GlyphShape fallback)
        {
            int v = (int)shape;
            if (v >= 0 && v < GlyphShapeCount) return shape;
            Code.Core.DSDebug.Verbose("[CombatFxArt] 图元形态越界: " + v + " → " + fallback);
            return fallback;
        }

        private static GlyphShape? NormalizeSubShape(GlyphShape? shape)
        {
            if (!shape.HasValue) return null;
            int v = (int)shape.Value;
            if (v >= 0 && v < GlyphShapeCount) return shape;
            Code.Core.DSDebug.Verbose("[CombatFxArt] 副形态越界: " + v + " → 无");
            return null;
        }

        private static float GlyphMainBase(int x, int y, int w, int h, GlyphShape shape, int seed)
        {
            switch (shape)
            {
                case GlyphShape.Flame: return GlyphFlameAt(x, y, w, h, seed);
                case GlyphShape.IceCrystal: return GlyphIceCrystalAt(x, y, w, h, seed);
                case GlyphShape.Bolt: return GlyphBoltAt(x, y, w, h, seed);
                case GlyphShape.WindEdge: return GlyphWindEdgeAt(x, y, w, h, seed);
                case GlyphShape.Wave: return GlyphWaveAt(x, y, w, h, seed);
                case GlyphShape.Rock: return GlyphRockAt(x, y, w, h, seed);
                case GlyphShape.MetalEdge: return GlyphMetalEdgeAt(x, y, w, h, seed);
                case GlyphShape.HolyRay: return GlyphHolyRayAt(x, y, w, h, seed);
                case GlyphShape.ShadowArc: return GlyphShadowArcAt(x, y, w, h, seed);
                case GlyphShape.BloodDrop: return GlyphBloodDropAt(x, y, w, h, seed);
                case GlyphShape.BoneScythe: return GlyphBoneScytheAt(x, y, w, h, seed);
                case GlyphShape.Heart: return GlyphHeartAt(x, y, w, h, seed);
                case GlyphShape.Eye: return GlyphEyeAt(x, y, w, h, seed);
                case GlyphShape.Claw: return GlyphClawAt(x, y, w, h, seed);
                case GlyphShape.Hourglass: return GlyphHourglassAt(x, y, w, h, seed);
                case GlyphShape.Moon: return GlyphMoonAt(x, y, w, h, seed);
                case GlyphShape.Toxic: return GlyphToxicAt(x, y, w, h, seed);
                case GlyphShape.Vapor: return GlyphVaporAt(x, y, w, h, seed);
                case GlyphShape.Chain: return GlyphChainAt(x, y, w, h, seed);
                case GlyphShape.Wing: return GlyphWingAt(x, y, w, h, seed);
                case GlyphShape.Star: return GlyphStarAt(x, y, w, h, seed);
                case GlyphShape.Sigil: return GlyphSigilAt(x, y, w, h, seed);
                case GlyphShape.Ripple: return GlyphRippleAt(x, y, w, h, seed);
                case GlyphShape.Shield: return GlyphShieldAt(x, y, w, h, seed);
                case GlyphShape.Vine: return GlyphVineAt(x, y, w, h, seed);
                case GlyphShape.Prism: return GlyphPrismAt(x, y, w, h, seed);
                case GlyphShape.Dragon: return GlyphDragonAt(x, y, w, h, seed);
                default: return GlyphStarAt(x, y, w, h, seed);
            }
        }

        private static float GlyphSub(int x, int y, int w, int h, GlyphShape shape, int seed)
        {
            return GlyphMain(x, y, w, h, shape, seed + 31);
        }

        private const int ProtoSize = 128;
        private const int ProtoFrameCount = 5;
        private const long ProtoCacheBudget = 64L * 1024 * 1024;

        private static readonly Dictionary<string, Sprite[]> _prototypeFrameCache = new Dictionary<string, Sprite[]>();
        private static readonly Dictionary<string, Texture2D> _prototypeFrameTex = new Dictionary<string, Texture2D>();
        private static readonly Queue<string> _prototypeFrameOrder = new Queue<string>();
        private static long _prototypeFrameBytes;

        internal static Sprite[] MakePrototypeFrames(int idHash, GlyphShape mainShape, GlyphShape? subShape, int tier)
        {
            try
            {
                EnsureInit();
                int visualSeed = idHash & 1;
                mainShape = NormalizeShape(mainShape, GlyphShape.Star);
                subShape = NormalizeSubShape(subShape);
                int tierBoost = tier >= 7 ? 1 : 0;
                int subKey = subShape.HasValue ? (int)subShape.Value : -1;
                string cacheKey = visualSeed + "|" + (int)mainShape + "|" + subKey + "|" + tierBoost;
                if (_prototypeFrameCache.TryGetValue(cacheKey, out var cached)) return cached;

                const int S = ProtoSize;
                float[] baseA = new float[S * S];
                for (int y = 0; y < S; y++)
                {
                    for (int x = 0; x < S; x++)
                    {
                        float a = GlyphMain(x, y, S, S, mainShape, visualSeed);
                        if (subShape.HasValue)
                            a = Mathf.Max(a, GlyphSub(x, y, S, S, subShape.Value, visualSeed) * 0.55f);
                        a = Mathf.Max(a, DecoLayer(x, y, S, S, visualSeed) * 0.5f);
                        if (tierBoost != 0) a = Mathf.Clamp01(a * 1.15f);
                        baseA[y * S + x] = a;
                    }
                }
                var tex = new Texture2D(S, S * ProtoFrameCount, TextureFormat.RGBA32, false)
                {
                    filterMode = FilterMode.Point,
                    wrapMode = TextureWrapMode.Clamp,
                    hideFlags = HideFlags.HideAndDontSave
                };
                var px = new Color32[S * S * ProtoFrameCount];
                for (int f = 0; f < ProtoFrameCount; f++)
                {
                    float k = f / (float)(ProtoFrameCount - 1);
                    float scale = k < 0.5f
                        ? Mathf.Lerp(0.62f, 1.0f, k * 2f)
                        : Mathf.Lerp(1.0f, 1.22f, (k - 0.5f) * 2f);
                    float alphaMul = k < 0.5f
                        ? Mathf.Lerp(0.55f, 1f, k * 2f)
                        : Mathf.Lerp(1f, 0.15f, (k - 0.5f) * 2f);
                    float jitter = k >= 0.5f ? (k - 0.5f) * 2f : 0f;
                    EvolveFrameInto(px, baseA, S, f, scale, alphaMul, jitter, visualSeed, f);
                }
                tex.SetPixels32(px);
                tex.Apply(false, false);

                var result = new Sprite[ProtoFrameCount];
                for (int f = 0; f < ProtoFrameCount; f++)
                    result[f] = Sprite.Create(tex, new Rect(0f, f * S, S, S),
                        new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect);

                _prototypeFrameCache[cacheKey] = result;
                _prototypeFrameTex[cacheKey] = tex;
                _prototypeFrameOrder.Enqueue(cacheKey);
                _prototypeFrameBytes += (long)S * S * ProtoFrameCount * 4;
                TrimPrototypeCache();
                return result;
            }
            catch (Exception e)
            {
                Code.Core.DSDebug.Verbose("[CombatFxArt] PrototypeFrames: " + e.Message);
                return null;
            }
        }

        private static void TrimPrototypeCache()
        {
            if (_prototypeFrameBytes <= ProtoCacheBudget) return;
            int guard = _prototypeFrameOrder.Count;
            while (_prototypeFrameBytes > ProtoCacheBudget && guard-- > 0 && _prototypeFrameOrder.Count > 0)
            {
                string key = _prototypeFrameOrder.Dequeue();
                if (!_prototypeFrameCache.TryGetValue(key, out var frames)) continue;
                if (CombatFxCore.IsFramesLive(frames))
                {
                    _prototypeFrameOrder.Enqueue(key);
                    continue;
                }
                _prototypeFrameCache.Remove(key);
                if (_prototypeFrameTex.TryGetValue(key, out var tex))
                {
                    _prototypeFrameTex.Remove(key);
                    if (tex != null) UnityEngine.Object.Destroy(tex);
                }
                _prototypeFrameBytes -= (long)ProtoSize * ProtoSize * ProtoFrameCount * 4;
            }
        }

        private static void EvolveFrameInto(Color32[] dst, float[] baseA, int S, int frameOffset,
            float scale, float alphaMul, float jitter, int seed, int frame)
        {
            int dstBase = frameOffset * S * S;
            float cx = S * 0.5f, cy = S * 0.5f;
            for (int y = 0; y < S; y++)
            {
                for (int x = 0; x < S; x++)
                {
                    float u = (x - cx) / scale + cx;
                    float v = (y - cy) / scale + cy;
                    int sx = (int)u, sy = (int)v;
                    float a = 0f;
                    if (sx >= 0 && sy >= 0 && sx < S && sy < S) a = baseA[sy * S + sx];
                    if (jitter > 0f && a > 0f)
                    {
                        float dist = Mathf.Sqrt((x - cx) * (x - cx) + (y - cy) * (y - cy)) / (S * 0.5f);
                        float th = jitter * (0.35f + dist * 0.65f);
                        if (FrameHash(x, y, frame, seed) < th) a = 0f;
                        else a *= (1f - jitter * 0.5f);
                    }
                    a = Mathf.Clamp01(a * alphaMul);
                    dst[dstBase + y * S + x] = ShadePixel(x, y, S, S, a);
                }
            }
        }

        private static float FrameHash(int x, int y, int f, int seed)
        {
            unchecked
            {
                int h = seed * 374761393 + x * 668265263 + y * (-2048144777) + f * (-1028477379);
                h = (h ^ (h >> 13)) * 1274126177;
                h = h ^ (h >> 16);
                return (h & 0x7fffffff) % 997 / 997f;
            }
        }
    }
}
