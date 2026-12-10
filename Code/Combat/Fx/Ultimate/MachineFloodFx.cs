using System.Collections.Generic;
using UnityEngine;

namespace Code.Combat.Fx
{
    public static class MachineFloodFx
    {
        private const float Duration = 1.45f;
        private const float PathLen = 5.8f;
        private const float ImpactX = 3.95f;

        private const int FarCount = 9;
        private const int MidCount = 9;
        private const int ShardCount = FarCount + MidCount + 9;
        private const int MidFrom = FarCount;
        private const int NearFrom = FarCount + MidCount;
        private const int TrailCount = ShardCount - NearFrom;
        private const int RibbonCount = 3;
        private const int GearCount = 6;
        private const int GearNearFrom = 3;
        private const int SparkCount = 18;
        private const int SpotCount = 3;

        private static readonly List<Show> _shows = new List<Show>(2);

        private sealed class Show
        {
            public Vector2 Pos;
            public float Age;
            public float Scale;
            public Color Accent;
            public GameObject Root;
            public SpriteRenderer Shadow;
            public SpriteRenderer[] Spots;
            public SpriteRenderer RingGround;
            public SpriteRenderer RingImpact;
            public SpriteRenderer[] Shards;
            public Vector3[] ShardSeed;
            public SpriteRenderer[] Trails;
            public SpriteRenderer[] Ribbons;
            public SpriteRenderer[] Gears;
            public Vector2[] GearSeed;
            public SpriteRenderer[] Sparks;
            public Vector4[] SparkSeed;
            public SpriteRenderer Burst;
            public SpriteRenderer Core;
        }

        public static void Play(Vector2 pPos, Color pColor, int pTier)
        {
            var show = new Show
            {
                Pos = pPos,
                Age = 0f,
                Scale = UltimateFxHost.ScaleForTier(pTier),
                Accent = Color.Lerp(new Color(1f, 0.541f, 0.239f), pColor, 0.22f)
            };
            if (!Build(show)) return;
            _shows.Add(show);
        }

        public static void Tick(float pDt)
        {
            for (int i = _shows.Count - 1; i >= 0; i--)
            {
                Show s = _shows[i];
                s.Age += pDt;
                if (s.Age >= Duration)
                {
                    UltimateFxHost.Kill(s.Root);
                    _shows.RemoveAt(i);
                    continue;
                }
                Place(s);
            }
        }

        public static void Clear()
        {
            for (int i = 0; i < _shows.Count; i++) UltimateFxHost.Kill(_shows[i].Root);
            _shows.Clear();
            Art.Clear();
        }

        public static int LiveCount { get { return _shows.Count; } }

        private static bool Build(Show pShow)
        {
            var go = UltimateFxHost.NewGroup("GeneMachineFlood");
            pShow.Root = go;

            pShow.Shadow = UltimateFxHost.Add(go, "shadow", UltimateFxHost.OrderShadow);
            pShow.Shadow.sprite = Art.GroundSpot;
            pShow.Shadow.color = new Color(0.02f, 0.02f, 0.03f, 1f);

            pShow.Spots = new SpriteRenderer[SpotCount];
            for (int i = 0; i < SpotCount; i++)
            {
                pShow.Spots[i] = UltimateFxHost.Add(go, "spot" + i, UltimateFxHost.OrderGround);
                pShow.Spots[i].sprite = Art.GroundSpot;
                pShow.Spots[i].color = new Color(0.72f, 0.80f, 0.90f, 1f);
            }

            pShow.RingGround = UltimateFxHost.Add(go, "ringGround", UltimateFxHost.OrderGround);
            pShow.RingGround.sprite = Art.GroundRing;
            pShow.RingGround.color = new Color(0.74f, 0.82f, 0.92f, 1f);

            pShow.RingImpact = UltimateFxHost.Add(go, "ringImpact", UltimateFxHost.OrderGround);
            pShow.RingImpact.sprite = Art.GroundRing;
            pShow.RingImpact.color = new Color(1f, 0.86f, 0.70f, 1f);

            pShow.Shards = new SpriteRenderer[ShardCount];
            pShow.ShardSeed = new Vector3[ShardCount];
            for (int i = 0; i < ShardCount; i++)
            {
                bool far = i < MidFrom;
                bool near = i >= NearFrom;
                pShow.Shards[i] = UltimateFxHost.Add(go, "shard" + i,
                    near ? UltimateFxHost.OrderNear : UltimateFxHost.OrderMid);
                pShow.Shards[i].sprite = far ? Art.Chip : Art.Shard;
                pShow.Shards[i].color = far
                    ? new Color(0.52f, 0.57f, 0.66f, 1f)
                    : (near ? Color.white : new Color(0.78f, 0.82f, 0.89f, 1f));
                pShow.ShardSeed[i] = new Vector3(
                    UltimateFxHost.Hash01(i * 73 + 13),
                    UltimateFxHost.Hash01(i * 29 + 5),
                    0.86f + UltimateFxHost.Hash01(i * 57 + 31) * 0.42f);
            }

            pShow.Trails = new SpriteRenderer[TrailCount];
            for (int i = 0; i < TrailCount; i++)
            {
                pShow.Trails[i] = UltimateFxHost.Add(go, "trail" + i, UltimateFxHost.OrderNear);
                pShow.Trails[i].sprite = Art.Streak;
                pShow.Trails[i].color = new Color(1f, 0.96f, 0.90f, 1f);
            }

            pShow.Ribbons = new SpriteRenderer[RibbonCount];
            for (int i = 0; i < RibbonCount; i++)
            {
                pShow.Ribbons[i] = UltimateFxHost.Add(go, "ribbon" + i, UltimateFxHost.OrderMid);
                pShow.Ribbons[i].sprite = Art.Streak;
                pShow.Ribbons[i].color = new Color(0.74f, 0.82f, 0.92f, 1f);
            }

            pShow.Gears = new SpriteRenderer[GearCount];
            pShow.GearSeed = new Vector2[GearCount];
            for (int i = 0; i < GearCount; i++)
            {
                bool near = i >= GearNearFrom;
                pShow.Gears[i] = UltimateFxHost.Add(go, "gear" + i,
                    near ? UltimateFxHost.OrderNear : UltimateFxHost.OrderMid);
                pShow.Gears[i].sprite = near ? Art.GearBig : Art.GearSmall;
                pShow.Gears[i].color = near
                    ? Color.white
                    : new Color(0.46f, 0.51f, 0.60f, 1f);
                pShow.GearSeed[i] = new Vector2(
                    UltimateFxHost.Hash01(i * 61 + 17),
                    UltimateFxHost.Hash01(i * 43 + 9));
            }

            pShow.Sparks = new SpriteRenderer[SparkCount];
            pShow.SparkSeed = new Vector4[SparkCount];
            for (int i = 0; i < SparkCount; i++)
            {
                pShow.Sparks[i] = UltimateFxHost.Add(go, "spark" + i, UltimateFxHost.OrderNear);
                pShow.Sparks[i].sprite = Art.Spark;
                pShow.Sparks[i].color = Color.Lerp(pShow.Accent,
                    new Color(1f, 0.94f, 0.80f, 1f), UltimateFxHost.Hash01(i * 11 + 3) * 0.45f);
                pShow.SparkSeed[i] = new Vector4(
                    0.52f + UltimateFxHost.Hash01(i * 23 + 5) * 0.46f,
                    0.28f + UltimateFxHost.Hash01(i * 41 + 17) * 0.38f,
                    1.2f + UltimateFxHost.Hash01(i * 67 + 1) * 3.8f,
                    (UltimateFxHost.Hash01(i * 91 + 29) - 0.28f) * 4.0f);
            }

            pShow.Burst = UltimateFxHost.Add(go, "burst", UltimateFxHost.OrderFront);
            pShow.Burst.sprite = Art.Burst;
            pShow.Burst.color = new Color(1f, 0.95f, 0.88f, 1f);

            pShow.Core = UltimateFxHost.Add(go, "core", UltimateFxHost.OrderTop);
            pShow.Core.sprite = Art.Burst;
            pShow.Core.color = Color.white;
            return true;
        }

        private static void Place(Show pShow)
        {
            float age = pShow.Age;
            float k = pShow.Scale;
            Vector2 pos = pShow.Pos;
            float fade = 1f - UltimateFxHost.Smooth(Mathf.InverseLerp(Duration * 0.80f, Duration, age));

            PlaceGround(pShow, age, k, pos, fade);
            PlaceRibbons(pShow, age, k, pos, fade);
            PlaceFlood(pShow, age, k, pos, fade);
            PlaceGears(pShow, age, k, pos, fade);
            PlaceSparks(pShow, age, k, pos, fade);
            PlaceImpact(pShow, age, k, pos, fade);
        }

        private static void PlaceGround(Show pShow, float pAge, float pK, Vector2 pPos, float pFade)
        {
            float flood = UltimateFxHost.Smooth(Mathf.InverseLerp(0.10f, 0.34f, pAge));
            float pulse = UltimateFxHost.Pulse(pAge, 2.1f);

            Put(pShow.Shadow, pPos + new Vector2(0f, 0.04f * pK),
                4.4f * pK, 1.85f * pK, 0f, pFade * 0.58f);

            for (int i = 0; i < SpotCount; i++)
            {
                float off = Mathf.Repeat(i * 1.8f + pAge * 2.9f, 5.4f) - 0.5f;
                float a = pFade * flood * (0.20f + 0.28f * pulse
                    + 0.16f * UltimateFxHost.Hash01(i * 31 + 7));
                Put(pShow.Spots[i], pPos + new Vector2(off * pK, 0.01f),
                    2.3f * pK, 0.95f * pK, 0f, a);
            }

            float rg = UltimateFxHost.EaseOut(Mathf.InverseLerp(0.24f, 0.98f, pAge));
            float rgW = Mathf.Lerp(1.1f, 6.4f, rg) * pK;
            Put(pShow.RingGround, pPos, rgW, rgW * 0.46f, 0f,
                pFade * flood * (1f - rg) * 0.78f);

            float ri = UltimateFxHost.EaseOut(Mathf.InverseLerp(0.60f, 1.20f, pAge));
            float riW = Mathf.Lerp(0.6f, 5.0f, ri) * pK;
            Put(pShow.RingImpact, pPos + new Vector2(ImpactX * pK, 0f),
                riW, riW * 0.44f, 0f, pFade * (1f - ri) * 0.85f);
        }

        private static void PlaceRibbons(Show pShow, float pAge, float pK, Vector2 pPos, float pFade)
        {
            float flowIn = UltimateFxHost.Smooth(Mathf.InverseLerp(0.06f, 0.28f, pAge));
            float settle = UltimateFxHost.Smooth(Mathf.InverseLerp(1.05f, 1.34f, pAge));
            for (int i = 0; i < RibbonCount; i++)
            {
                float ph = i * 1.9f;
                float x = pPos.x + (0.10f + i * 1.55f) * pK;
                float y = pPos.y + (0.80f + Mathf.Sin(pAge * 3.1f + ph) * 0.22f) * pK
                    - settle * 1.0f * pK;
                float rot = Mathf.Cos(pAge * 2.4f + ph) * 9f;
                float a = pFade * flowIn * (0.24f + 0.10f * UltimateFxHost.Pulse(pAge, 2.6f))
                    * (1f - settle);
                Put(pShow.Ribbons[i], new Vector2(x, y),
                    2.6f * pK, 0.34f * pK, rot, a);
            }
        }

        private static void PlaceFlood(Show pShow, float pAge, float pK, Vector2 pPos, float pFade)
        {
            float spinUp = 1f - UltimateFxHost.Smooth(Mathf.InverseLerp(0.12f, 0.38f, pAge));
            float flowIn = UltimateFxHost.Smooth(Mathf.InverseLerp(0.03f, 0.24f, pAge));
            float settle = UltimateFxHost.Smooth(Mathf.InverseLerp(1.08f, 1.42f, pAge));
            float dist = Mathf.Max(0f, Mathf.Min(pAge, 1.08f) - 0.24f) * 7.6f;

            for (int i = 0; i < ShardCount; i++)
            {
                bool far = i < MidFrom;
                bool near = i >= NearFrom;
                Vector3 seed = pShow.ShardSeed[i];
                float p = seed.x + dist / PathLen * seed.z;
                p -= Mathf.Floor(p);

                float x = pPos.x - 1.1f * pK + p * PathLen * pK
                    + settle * (seed.x - 0.5f) * 1.4f * pK;
                float radius = (far ? 0.30f : (near ? 0.72f : 0.52f)) * pK;
                float ang = p * Mathf.PI * 5.2f + seed.y * 6.283f + pAge * 2.1f;
                float y = pPos.y + 0.78f * pK + Mathf.Sin(ang) * radius;
                float depth = Mathf.Cos(ang);
                y = Mathf.Max(y - settle * (1.0f + seed.y * 1.5f) * pK,
                    pPos.y + (0.08f + seed.y * 0.30f) * pK);

                float oAng = i * 2.13f + pAge * 3.2f;
                float oRad = (0.95f + seed.x * 0.85f) * pK;
                Vector2 orbit = pPos + new Vector2(Mathf.Cos(oAng) * oRad,
                    0.55f * pK + Mathf.Sin(oAng) * oRad * 0.62f);
                Vector2 flow = new Vector2(x, y);
                Vector2 at = Vector2.Lerp(flow, orbit, spinUp);

                float edge = Mathf.Clamp01(Mathf.Min(p, 1f - p) / 0.07f);
                edge = Mathf.Lerp(1f, edge, 1f - spinUp);
                float a = pFade * flowIn * edge * (0.78f + 0.22f * depth);
                float size = (far ? 0.32f : (near ? 0.78f : 0.54f)) * (1f + 0.20f * depth) * pK;
                float rot = pAge * (150f + seed.y * 280f) * (near ? 1.2f : 1f) + i * 37f + p * 110f;

                Put(pShow.Shards[i], at, size * 1.42f, size * 0.78f, rot, a);

                if (!near) continue;
                int t = i - NearFrom;
                Put(pShow.Trails[t], at + new Vector2(-0.54f * pK, Mathf.Cos(ang) * 0.05f),
                    1.65f * pK, 0.32f * pK, 0f, a * 0.5f);
            }
        }

        private static void PlaceGears(Show pShow, float pAge, float pK, Vector2 pPos, float pFade)
        {
            float seen = UltimateFxHost.Smooth(Mathf.InverseLerp(0.02f, 0.22f, pAge));
            float launch = UltimateFxHost.Smooth(Mathf.InverseLerp(0.40f, 0.60f, pAge));
            float drop = UltimateFxHost.EaseIn(Mathf.InverseLerp(1.10f, 1.40f, pAge));

            for (int i = 0; i < GearCount; i++)
            {
                bool near = i >= GearNearFrom;
                Vector2 seed = pShow.GearSeed[i];
                float ang = i * 1.13f + seed.y * 0.9f
                    + pAge * (2.4f + seed.x * 1.8f) * (near ? 1.15f : 0.82f);
                float rad = Mathf.Lerp(2.45f, 1.55f, UltimateFxHost.Smooth(Mathf.InverseLerp(0f, 0.46f, pAge)))
                    * (0.78f + seed.x * 0.50f) * (near ? 1.05f : 0.82f) * pK;
                Vector2 orbit = pPos + new Vector2(Mathf.Cos(ang) * rad,
                    0.66f * pK + Mathf.Sin(ang) * rad * 0.60f);

                float prog = UltimateFxHost.Smooth(
                    Mathf.InverseLerp(0.44f + seed.x * 0.26f, 1.02f + seed.y * 0.28f, pAge));
                Vector2 fly = new Vector2(
                    pPos.x - 0.6f * pK + prog * (PathLen + 0.6f) * pK,
                    pPos.y + (0.76f + (seed.y - 0.5f) * 0.95f) * pK
                        + Mathf.Sin(pAge * 7.5f + i * 1.7f) * 0.30f * pK);
                Vector2 at = Vector2.Lerp(orbit, fly, launch);
                at.y = Mathf.Max(at.y - drop * (2.1f + seed.y * 1.7f) * pK, pPos.y + 0.12f * pK);

                float size = (near ? 1.02f : 0.70f) * (0.86f + seed.x * 0.26f) * pK;
                float rot = pAge * (195f + seed.y * 250f) * (near ? 1.05f : 0.72f)
                    + i * 53f + drop * 210f;
                float a = pFade * seen * (near ? 1f : 0.60f) * (1f - drop * 0.85f);

                Put(pShow.Gears[i], at, size, size, rot, a);
            }
        }

        private static void PlaceSparks(Show pShow, float pAge, float pK, Vector2 pPos, float pFade)
        {
            for (int i = 0; i < SparkCount; i++)
            {
                Vector4 seed = pShow.SparkSeed[i];
                float u = (pAge - seed.x) / seed.y;
                if (u <= 0f || u >= 1f)
                {
                    UltimateFxHost.Hide(pShow.Sparks[i]);
                    continue;
                }
                Vector2 origin = pPos + new Vector2(
                    (-0.5f + UltimateFxHost.Hash01(i * 17 + 9) * 5.2f) * pK,
                    (0.52f + UltimateFxHost.Hash01(i * 31 + 3) * 0.95f) * pK);
                Vector2 v = new Vector2(seed.z, seed.w);
                Vector2 at = origin + v * u * pK;
                at.y -= 2.4f * u * u * pK;
                at.y = Mathf.Max(at.y, pPos.y + 0.05f);

                float rot = Mathf.Atan2(v.y - 4.8f * u, v.x) * Mathf.Rad2Deg;
                float size = (0.24f + 0.16f * UltimateFxHost.Hash01(i * 13 + 21)) * pK;
                float a = pFade * (1f - u) * (1f - u) * 1.15f;
                Put(pShow.Sparks[i], at, size * 2.3f * (1f - u * 0.35f),
                    size * 0.95f * (1f - u * 0.35f), rot, a);
            }
        }

        private static void PlaceImpact(Show pShow, float pAge, float pK, Vector2 pPos, float pFade)
        {
            Vector2 tip = pPos + new Vector2(ImpactX * pK, 0.86f * pK);
            float hit = UltimateFxHost.Smooth(Mathf.InverseLerp(0.56f, 0.68f, pAge));
            float bt = Mathf.Clamp01(Mathf.InverseLerp(0.58f, 1.08f, pAge));
            float a = pFade * hit * (1f - bt) * (1f - bt);
            float sz = Mathf.Lerp(1.1f, 3.5f, hit) * pK
                * (1f + 0.22f * UltimateFxHost.Pulse(pAge, 3.4f));

            Put(pShow.Burst, tip, sz, sz, pAge * 34f, a * 0.95f);
            float ca = pFade * hit * (1f - bt) * 1.05f;
            Put(pShow.Core, tip, 1.15f * pK, 1.15f * pK, -pAge * 52f, ca);
        }

        private static void Put(SpriteRenderer pSr, Vector2 pPos, float pW, float pH,
            float pRot, float pAlpha)
        {
            if (pAlpha <= 0.004f)
            {
                UltimateFxHost.Hide(pSr);
                return;
            }
            UltimateFxHost.Place(pSr, pPos, pW, pH, pRot, pAlpha);
        }

        private static class Art
        {
            private static Sprite _shard;
            private static Sprite _chip;
            private static Sprite _gearBig;
            private static Sprite _gearSmall;
            private static Sprite _spark;
            private static Sprite _streak;
            private static Sprite _groundSpot;
            private static Sprite _groundRing;
            private static Sprite _burst;

            internal static Sprite Shard
            {
                get
                {
                    if (_shard != null) return _shard;
                    var c = new UltimateCanvas(96, 96);
                    var a = new Vector2(8f, 44f);
                    var b = new Vector2(40f, 13f);
                    var d = new Vector2(88f, 52f);
                    var e = new Vector2(52f, 83f);
                    FillTri(c, a, b, d, 0.11f, 0.13f, 0.17f, 0.28f, 0.32f, 0.39f, 13f, 52f);
                    FillTri(c, a, d, e, 0.50f, 0.55f, 0.62f, 0.82f, 0.85f, 0.90f, 44f, 83f);
                    c.Line(a.x, a.y, d.x, d.y, 1.6f, 0.90f, 0.93f, 0.97f, 0.5f);
                    c.Line(a.x, a.y, e.x, e.y, 3.4f, 0.86f, 0.90f, 0.95f, 0.92f);
                    c.Line(e.x, e.y, d.x, d.y, 3.0f, 1f, 1f, 1f, 0.95f);
                    c.Line(a.x, a.y, e.x, e.y, 1.2f, 1f, 1f, 1f, 0.55f);
                    c.Line(a.x, a.y, b.x, b.y, 3.4f, 0.07f, 0.08f, 0.10f, 0.95f);
                    c.Line(b.x, b.y, d.x, d.y, 3.0f, 0.07f, 0.08f, 0.10f, 0.90f);
                    c.Glow(71f, 61f, 16f, 1f, 1f, 1f, 0.48f);
                    c.Disc(71f, 61f, 4.6f, 4.6f, 1f, 1f, 1f, 0.98f);
                    c.Disc(58f, 70f, 2.4f, 2.4f, 1f, 1f, 1f, 0.78f);
                    _shard = c.ToSprite(0.5f, 0.5f);
                    return _shard;
                }
            }

            internal static Sprite Chip
            {
                get
                {
                    if (_chip != null) return _chip;
                    var c = new UltimateCanvas(32, 32);
                    var a = new Vector2(3f, 15f);
                    var b = new Vector2(14f, 6f);
                    var d = new Vector2(29f, 18f);
                    var e = new Vector2(17f, 27f);
                    FillTri(c, a, b, d, 0.10f, 0.12f, 0.16f, 0.30f, 0.34f, 0.41f, 6f, 18f);
                    FillTri(c, a, d, e, 0.54f, 0.59f, 0.66f, 0.84f, 0.87f, 0.92f, 15f, 27f);
                    c.Line(a.x, a.y, e.x, e.y, 1.8f, 1f, 1f, 1f, 0.85f);
                    c.Line(e.x, e.y, d.x, d.y, 1.6f, 1f, 1f, 1f, 0.9f);
                    c.Line(a.x, a.y, b.x, b.y, 1.8f, 0.06f, 0.07f, 0.09f, 0.9f);
                    c.Line(b.x, b.y, d.x, d.y, 1.6f, 0.06f, 0.07f, 0.09f, 0.85f);
                    c.Disc(23f, 19f, 1.9f, 1.9f, 1f, 1f, 1f, 0.98f);
                    _chip = c.ToSprite(0.5f, 0.5f);
                    return _chip;
                }
            }

            internal static Sprite GearBig
            {
                get
                {
                    if (_gearBig != null) return _gearBig;
                    var c = new UltimateCanvas(128, 128);
                    BuildGear(c, 64f, 64f, 43f, 58f, 15f, 12);
                    _gearBig = c.ToSprite(0.5f, 0.5f);
                    return _gearBig;
                }
            }

            internal static Sprite GearSmall
            {
                get
                {
                    if (_gearSmall != null) return _gearSmall;
                    var c = new UltimateCanvas(112, 112);
                    BuildGear(c, 56f, 56f, 37f, 51f, 12f, 9);
                    _gearSmall = c.ToSprite(0.5f, 0.5f);
                    return _gearSmall;
                }
            }

            internal static Sprite Spark
            {
                get
                {
                    if (_spark != null) return _spark;
                    var c = new UltimateCanvas(48, 24);
                    c.Line(2f, 12f, 30f, 12f, 1.4f, 1f, 0.38f, 0.14f, 0.40f);
                    c.Line(6f, 12f, 32f, 12f, 2.4f, 1f, 0.52f, 0.20f, 0.55f);
                    c.Line(14f, 12f, 36f, 12f, 3.2f, 1f, 0.64f, 0.30f, 0.62f);
                    c.Glow(34f, 12f, 13f, 1f, 0.62f, 0.26f, 0.85f);
                    c.Disc(34f, 12f, 4.2f, 4.2f, 1f, 0.88f, 0.62f, 0.95f);
                    c.Disc(34f, 12f, 2.0f, 2.0f, 1f, 1f, 1f, 1f);
                    _spark = c.ToSprite(0.5f, 0.5f);
                    return _spark;
                }
            }

            internal static Sprite Streak
            {
                get
                {
                    if (_streak != null) return _streak;
                    var c = new UltimateCanvas(128, 16);
                    for (int x = 0; x < 128; x++)
                    {
                        float t = x / 127f;
                        float along = Mathf.Pow(t, 2.2f);
                        for (int y = 0; y < 16; y++)
                        {
                            float dy = Mathf.Abs(y + 0.5f - 8f) / 8f;
                            if (dy >= 1f) continue;
                            float cross = Mathf.Pow(1f - dy, 1.5f);
                            float hot = Mathf.Clamp01(1f - dy * 1.7f);
                            c.Blend(x, y, Mathf.Lerp(0.55f, 1f, hot), Mathf.Lerp(0.60f, 1f, hot),
                                Mathf.Lerp(0.68f, 1f, hot), along * cross * 0.9f);
                        }
                    }
                    c.Line(58f, 8f, 126f, 8f, 2.2f, 1f, 1f, 1f, 0.55f);
                    c.Glow(122f, 8f, 7f, 1f, 1f, 1f, 0.75f);
                    _streak = c.ToSprite(0.5f, 0.5f);
                    return _streak;
                }
            }

            internal static Sprite GroundSpot
            {
                get
                {
                    if (_groundSpot != null) return _groundSpot;
                    var c = new UltimateCanvas(128, 64);
                    for (int y = 0; y < 64; y++)
                    {
                        for (int x = 0; x < 128; x++)
                        {
                            float dx = (x + 0.5f - 64f) / 61f;
                            float dy = (y + 0.5f - 32f) / 30f;
                            float d = Mathf.Sqrt(dx * dx + dy * dy);
                            if (d >= 1f) continue;
                            float a = Mathf.Pow(1f - d, 2.4f) * 0.80f;
                            float band = Mathf.Clamp01(1f - Mathf.Abs(dy) * 2.2f);
                            c.Blend(x, y, 0.62f + 0.38f * band, 0.70f + 0.30f * band,
                                0.80f + 0.20f * band, a * (0.55f + 0.45f * band));
                        }
                    }
                    c.Line(12f, 32f, 116f, 32f, 5f, 1f, 1f, 1f, 0.30f);
                    c.Line(26f, 32f, 102f, 32f, 1.8f, 1f, 1f, 1f, 0.55f);
                    _groundSpot = c.ToSprite(0.5f, 0.5f);
                    return _groundSpot;
                }
            }

            internal static Sprite GroundRing
            {
                get
                {
                    if (_groundRing != null) return _groundRing;
                    var c = new UltimateCanvas(192, 192);
                    c.Glow(96f, 96f, 74f, 0.58f, 0.68f, 0.84f, 0.22f);
                    c.Ring(96f, 96f, 84f, 8f, 0.80f, 0.86f, 0.94f, 0.88f);
                    c.Ring(96f, 96f, 71f, 3f, 1f, 1f, 1f, 0.50f);
                    for (int i = 0; i < 16; i++)
                    {
                        float a = i * Mathf.PI * 2f / 16f;
                        float ca = Mathf.Cos(a);
                        float sa = Mathf.Sin(a);
                        c.Line(96f + ca * 83f, 96f + sa * 83f, 96f + ca * 93f, 96f + sa * 93f,
                            5.5f, 0.84f, 0.90f, 0.97f, 0.80f);
                    }
                    _groundRing = c.ToSprite(0.5f, 0.5f);
                    return _groundRing;
                }
            }

            internal static Sprite Burst
            {
                get
                {
                    if (_burst != null) return _burst;
                    var c = new UltimateCanvas(160, 160);
                    c.Glow(80f, 80f, 78f, 1f, 0.84f, 0.58f, 0.50f);
                    c.Glow(80f, 80f, 42f, 1f, 1f, 1f, 0.72f);
                    c.Star(80f, 80f, 74f, 8, 12f, 1f, 1f, 1f, 0.80f);
                    c.Ring(80f, 80f, 36f, 5f, 1f, 0.62f, 0.30f, 0.80f);
                    c.Disc(80f, 80f, 11f, 11f, 1f, 1f, 1f, 1f);
                    _burst = c.ToSprite(0.5f, 0.5f);
                    return _burst;
                }
            }

            private static void BuildGear(UltimateCanvas pC, float pCx, float pCy,
                float pIn, float pOut, float pHub, int pTeeth)
            {
                float sector = Mathf.PI * 2f / pTeeth;
                float halfTooth = sector * 0.30f;
                int x0 = Mathf.FloorToInt(pCx - pOut - 1f);
                int x1 = Mathf.CeilToInt(pCx + pOut + 1f);
                int y0 = Mathf.FloorToInt(pCy - pOut - 1f);
                int y1 = Mathf.CeilToInt(pCy + pOut + 1f);
                for (int y = y0; y <= y1; y++)
                {
                    for (int x = x0; x <= x1; x++)
                    {
                        float dx = x + 0.5f - pCx;
                        float dy = y + 0.5f - pCy;
                        float r = Mathf.Sqrt(dx * dx + dy * dy);
                        if (r > pOut) continue;
                        float cov;
                        if (r <= pIn)
                        {
                            cov = 1f;
                        }
                        else
                        {
                            float ang = Mathf.Atan2(dy, dx);
                            float m = ang - Mathf.Floor(ang / sector) * sector;
                            float da = Mathf.Min(m, sector - m);
                            cov = Mathf.Clamp01((halfTooth - da) * r * 0.75f)
                                * Mathf.Clamp01((pOut - r) * 1.6f);
                        }
                        if (cov <= 0.01f) continue;
                        float nx = dx / Mathf.Max(1f, r);
                        float ny = dy / Mathf.Max(1f, r);
                        float lit = Mathf.Clamp01(0.50f + 0.52f * (ny * 0.86f - nx * 0.52f));
                        float cr, cg, cb;
                        if (lit < 0.5f)
                        {
                            float t = lit * 2f;
                            cr = Mathf.Lerp(0.10f, 0.43f, t);
                            cg = Mathf.Lerp(0.11f, 0.48f, t);
                            cb = Mathf.Lerp(0.14f, 0.54f, t);
                        }
                        else
                        {
                            float t = (lit - 0.5f) * 2f;
                            cr = Mathf.Lerp(0.43f, 0.96f, t);
                            cg = Mathf.Lerp(0.48f, 0.97f, t);
                            cb = Mathf.Lerp(0.54f, 1f, t);
                        }
                        pC.Blend(x, y, cr, cg, cb, cov);
                    }
                }

                pC.Disc(pCx, pCy, pHub, pHub, 0.05f, 0.06f, 0.08f, 1f);
                pC.Ring(pCx, pCy, pHub + 2.8f, 3.2f, 0.90f, 0.93f, 0.97f, 0.92f);
                for (int i = 0; i < 4; i++)
                {
                    float a = i * 1.5708f + 0.62f;
                    float hx = pCx + Mathf.Cos(a) * (pHub + (pIn - pHub) * 0.52f);
                    float hy = pCy + Mathf.Sin(a) * (pHub + (pIn - pHub) * 0.52f);
                    pC.Disc(hx, hy, 5.4f, 5.4f, 0.05f, 0.06f, 0.08f, 1f);
                    pC.Arc(hx, hy, 5.2f, 2.2f, 20f, 150f, 1f, 1f, 1f, 0.55f);
                }
                pC.Arc(pCx, pCy, pIn - 1.5f, 3.4f, 116f, 142f, 1f, 1f, 1f, 0.80f);
                pC.Arc(pCx, pCy, pIn - 1.5f, 3.0f, -64f, 118f, 0.07f, 0.08f, 0.10f, 0.75f);
                for (int i = 0; i < pTeeth; i++)
                {
                    float a = i * sector + sector * 0.5f;
                    float ca = Mathf.Cos(a);
                    float sa = Mathf.Sin(a);
                    pC.Line(pCx + ca * (pIn + 2f), pCy + sa * (pIn + 2f),
                        pCx + ca * (pOut - 3f), pCy + sa * (pOut - 3f),
                        1.8f, 1f, 1f, 1f, 0.55f);
                }
                pC.Glow(pCx - pIn * 0.55f, pCy + pIn * 0.55f, pIn * 0.52f, 1f, 1f, 1f, 0.26f);
            }

            private static bool InTri(float pX, float pY, Vector2 pA, Vector2 pB, Vector2 pD)
            {
                float d1 = (pX - pB.x) * (pA.y - pB.y) - (pA.x - pB.x) * (pY - pB.y);
                float d2 = (pX - pD.x) * (pB.y - pD.y) - (pB.x - pD.x) * (pY - pD.y);
                float d3 = (pX - pA.x) * (pD.y - pA.y) - (pD.x - pA.x) * (pY - pA.y);
                bool hasNeg = d1 < 0f || d2 < 0f || d3 < 0f;
                bool hasPos = d1 > 0f || d2 > 0f || d3 > 0f;
                return !(hasNeg && hasPos);
            }

            private static void FillTri(UltimateCanvas pC, Vector2 pA, Vector2 pB, Vector2 pD,
                float pR0, float pG0, float pB0, float pR1, float pG1, float pB1,
                float pY0, float pY1)
            {
                int x0 = Mathf.FloorToInt(Mathf.Min(pA.x, Mathf.Min(pB.x, pD.x))) - 1;
                int x1 = Mathf.CeilToInt(Mathf.Max(pA.x, Mathf.Max(pB.x, pD.x))) + 1;
                int y0 = Mathf.FloorToInt(Mathf.Min(pA.y, Mathf.Min(pB.y, pD.y))) - 1;
                int y1 = Mathf.CeilToInt(Mathf.Max(pA.y, Mathf.Max(pB.y, pD.y))) + 1;
                for (int y = y0; y <= y1; y++)
                {
                    for (int x = x0; x <= x1; x++)
                    {
                        int hits = 0;
                        if (InTri(x + 0.25f, y + 0.25f, pA, pB, pD)) hits++;
                        if (InTri(x + 0.75f, y + 0.25f, pA, pB, pD)) hits++;
                        if (InTri(x + 0.25f, y + 0.75f, pA, pB, pD)) hits++;
                        if (InTri(x + 0.75f, y + 0.75f, pA, pB, pD)) hits++;
                        if (hits == 0) continue;
                        float t = Mathf.Clamp01(Mathf.InverseLerp(pY0, pY1, y + 0.5f));
                        pC.Blend(x, y,
                            Mathf.Lerp(pR0, pR1, t), Mathf.Lerp(pG0, pG1, t),
                            Mathf.Lerp(pB0, pB1, t), hits * 0.25f);
                    }
                }
            }

            internal static void Clear()
            {
                _shard = null;
                _chip = null;
                _gearBig = null;
                _gearSmall = null;
                _spark = null;
                _streak = null;
                _groundSpot = null;
                _groundRing = null;
                _burst = null;
            }
        }
    }
}
