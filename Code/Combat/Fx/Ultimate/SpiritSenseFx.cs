using System.Collections.Generic;
using UnityEngine;

namespace Code.Combat.Fx
{
    /// <summary>神识洞天：神识自脚下铺开成界，界内敌影显形，三环异向缓转、边界呼吸。</summary>
    public static class SpiritSenseFx
    {
        private const float Duration = 1.45f;
        private const int GhostMax = 5;
        private const int MoteCount = 14;
        private const float Squash = 0.5f;
        private const float RingFill = 1.16f;   // 贴图主带只占半宽的 ~86%，乘回来让环带真正落在标称半径

        private sealed class Show
        {
            public Vector2 Pos;
            public float Age;
            public float Scale;
            public int GhostCount;
            public GameObject Root;

            public SpriteRenderer Core;
            public SpriteRenderer Pillar;
            public SpriteRenderer RingIn;
            public SpriteRenderer RingMid;
            public SpriteRenderer RingOut;
            public SpriteRenderer HaloIn;
            public SpriteRenderer HaloMid;
            public SpriteRenderer HaloOut;

            public SpriteRenderer[] Body;
            public SpriteRenderer[] Blot;
            public Vector2[] GhostSeed;
            public float[] GhostDelay;
            public float[] GhostLife;
            public float[] GhostTall;

            public SpriteRenderer[] Mote;
            public Vector2[] MoteSeed;
        }

        private static readonly List<Show> _shows = new List<Show>(2);

        public static void Play(Vector2 pPos, Color pColor, int pTier)
        {
            var show = new Show
            {
                Pos = pPos,
                Age = 0f,
                Scale = UltimateFxHost.ScaleForTier(pTier)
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
            var go = UltimateFxHost.NewGroup("GeneSpiritSense");
            pShow.Root = go;

            pShow.Core = UltimateFxHost.Add(go, "core", UltimateFxHost.OrderGround);
            pShow.Core.sprite = Art.Core;

            pShow.RingIn = AddFlat(go, "ringIn", UltimateFxHost.OrderGround);
            pShow.RingIn.sprite = Art.RuneRing;
            pShow.RingIn.color = new Color(0.96f, 1f, 1f, 1f);

            pShow.HaloIn = AddFlat(go, "haloIn", UltimateFxHost.OrderGround);
            pShow.HaloIn.sprite = Art.Halo;

            pShow.RingMid = AddFlat(go, "ringMid", UltimateFxHost.OrderNear);
            pShow.RingMid.sprite = Art.RuneRing;
            pShow.RingMid.color = new Color(0.80f, 0.97f, 1f, 1f);

            pShow.HaloMid = AddFlat(go, "haloMid", UltimateFxHost.OrderNear);
            pShow.HaloMid.sprite = Art.Halo;

            pShow.RingOut = AddFlat(go, "ringOut", UltimateFxHost.OrderFront);
            pShow.RingOut.sprite = Art.RuneRing;
            pShow.RingOut.color = new Color(0.62f, 0.86f, 1f, 1f);

            pShow.HaloOut = AddFlat(go, "haloOut", UltimateFxHost.OrderFront);
            pShow.HaloOut.sprite = Art.Halo;

            pShow.Pillar = UltimateFxHost.Add(go, "pillar", UltimateFxHost.OrderFront);
            pShow.Pillar.sprite = Art.Pillar;
            pShow.Pillar.color = new Color(0.84f, 0.98f, 1f, 1f);

            int seed = (int)(pShow.Pos.x * 97f) ^ (int)(pShow.Pos.y * 53f) ^ 0x5EED;
            int count = 3 + (int)(UltimateFxHost.Hash01(seed) * 2.99f);
            if (count > GhostMax) count = GhostMax;
            pShow.GhostCount = count;

            pShow.Body = new SpriteRenderer[GhostMax];
            pShow.Blot = new SpriteRenderer[GhostMax];
            pShow.GhostSeed = new Vector2[GhostMax];
            pShow.GhostDelay = new float[GhostMax];
            pShow.GhostLife = new float[GhostMax];
            pShow.GhostTall = new float[GhostMax];
            for (int i = 0; i < GhostMax; i++)
            {
                pShow.Blot[i] = UltimateFxHost.Add(go, "blot" + i, UltimateFxHost.OrderShadow);
                pShow.Blot[i].sprite = Art.Blot;
                pShow.Body[i] = UltimateFxHost.Add(go, "ghost" + i, UltimateFxHost.OrderNear);
                pShow.Body[i].sprite = Art.Ghost;
                pShow.Body[i].color = new Color(0.72f, 0.96f, 1f, 1f);

                float u0 = UltimateFxHost.Hash01(i * 97 + 13 + seed);
                float u1 = UltimateFxHost.Hash01(i * 57 + 41);
                float u2 = UltimateFxHost.Hash01(i * 31 + 7);
                float u3 = UltimateFxHost.Hash01(i * 83 + 23);
                pShow.GhostSeed[i] = new Vector2(u0 * 6.283f, 0.30f + 0.55f * u1);
                pShow.GhostDelay[i] = 0.20f + 0.42f * u2;
                pShow.GhostLife[i] = 0.48f + 0.30f * u3;
                pShow.GhostTall[i] = 1.15f + 0.55f * UltimateFxHost.Hash01(i * 19 + 61);
            }

            pShow.Mote = new SpriteRenderer[MoteCount];
            pShow.MoteSeed = new Vector2[MoteCount];
            for (int i = 0; i < MoteCount; i++)
            {
                pShow.Mote[i] = UltimateFxHost.Add(go, "mote" + i, UltimateFxHost.OrderMid);
                pShow.Mote[i].sprite = Art.Spark;
                pShow.Mote[i].color = new Color(0.74f, 0.95f, 1f, 1f);
                float u = UltimateFxHost.Hash01(i * 43 + 17);
                float v = UltimateFxHost.Hash01(i * 67 + 29);
                pShow.MoteSeed[i] = new Vector2(u * 6.283f, 0.22f + 0.72f * v);
            }
            return true;
        }

        /// <summary>在压扁枢轴下建一片渲染体：先自转再整体压扁，得到斜俯视的旋转盘面。</summary>
        private static SpriteRenderer AddFlat(GameObject pGroup, string pName, int pOrder)
        {
            var pivot = new GameObject(pName + "Pivot");
            pivot.transform.SetParent(pGroup.transform, false);
            pivot.transform.localScale = new Vector3(1f, Squash, 1f);
            return UltimateFxHost.Add(pivot, pName, pOrder);
        }

        private static void PlaceFlat(SpriteRenderer pSr, Vector2 pPos, float pRadius, float pRot, float pAlpha)
        {
            if (pAlpha <= 0.004f)
            {
                UltimateFxHost.Hide(pSr);
                return;
            }
            UltimateFxHost.Place(pSr, pPos, pRadius * RingFill * 2f, pRadius * RingFill * 2f, pRot, pAlpha);
        }

        private static void Place(Show pShow)
        {
            float age = pShow.Age;
            float k = pShow.Scale;
            Vector2 pos = pShow.Pos;
            float end = 1f - UltimateFxHost.Smooth(Mathf.InverseLerp(Duration * 0.82f, Duration, age));
            if (end <= 0.004f)
            {
                HideAll(pShow);
                return;
            }
            float breathe = UltimateFxHost.Pulse(age, 1.15f);

            float eIn = UltimateFxHost.EaseOut(Mathf.InverseLerp(0.04f, 0.58f, age));
            float eMid = UltimateFxHost.EaseOut(Mathf.InverseLerp(0.10f, 0.80f, age));
            float eOut = UltimateFxHost.EaseOut(Mathf.InverseLerp(0.16f, 1.02f, age));

            float rIn = Mathf.Lerp(1.0f, 3.5f, eIn) * k * (1f + 0.030f * breathe);
            float rMid = Mathf.Lerp(1.4f, 6.6f, eMid) * k * (1f + 0.035f * breathe);
            float rOut = Mathf.Lerp(1.8f, 10.0f, eOut) * k * (1f + 0.040f * breathe);

            float aIn = end * Mathf.Clamp01(eIn * 2.0f) * (0.62f + 0.30f * breathe);
            float aMid = end * Mathf.Clamp01(eMid * 1.9f) * (0.48f + 0.36f * breathe);
            float aOut = end * Mathf.Clamp01(eOut * 1.7f) * (0.40f + 0.44f * breathe);

            Vector2 pIn = pos + new Vector2(0f, 0.02f);
            Vector2 pMid = pos + new Vector2(0f, 0.10f);
            Vector2 pOut = pos + new Vector2(0f, 0.18f);

            // 三层环分置 Ground / Near / Front，逐层抬升并反向旋转
            PlaceFlat(pShow.RingIn, pIn, rIn, -age * 118f, aIn);
            PlaceFlat(pShow.RingMid, pMid, rMid, age * 74f, aMid);
            PlaceFlat(pShow.RingOut, pOut, rOut, -age * 41f, aOut);

            // 外柔光：内亮外暗的第二重叠加，随呼吸明显涨落
            PlaceFlat(pShow.HaloIn, pIn, rIn * 1.10f, -age * 118f, aIn * (0.22f + 0.30f * breathe));
            PlaceFlat(pShow.HaloMid, pMid, rMid * 1.08f, age * 74f, aMid * (0.20f + 0.30f * breathe));
            PlaceFlat(pShow.HaloOut, pOut, rOut * 1.06f, -age * 41f, aOut * (0.18f + 0.42f * breathe));

            float pIn2 = UltimateFxHost.Smooth(Mathf.InverseLerp(0.03f, 0.30f, age));
            float coreA = end * pIn2 * (0.52f + 0.26f * breathe) * (0.55f + 0.45f * eOut);
            float coreW = 2.9f * k * (1f + 0.05f * breathe);
            UltimateFxHost.Place(pShow.Core, pos, coreW, coreW * Squash, 0f, coreA);

            float pillarA = end * pIn2 * (0.10f + 0.07f * breathe);
            if (pillarA <= 0.004f) UltimateFxHost.Hide(pShow.Pillar);
            else UltimateFxHost.Place(pShow.Pillar, pos, 0.80f * k, 8.6f * k, 0f, pillarA);

            PlaceGhosts(pShow, age, end, k, pos, rOut);
            PlaceMotes(pShow, age, end, k, pos, rOut, eOut);
        }

        private static void PlaceGhosts(Show pShow, float pAge, float pEnd, float pK, Vector2 pPos, float pR)
        {
            for (int i = 0; i < GhostMax; i++)
            {
                if (i >= pShow.GhostCount)
                {
                    UltimateFxHost.Hide(pShow.Body[i]);
                    UltimateFxHost.Hide(pShow.Blot[i]);
                    continue;
                }
                float life = (pAge - pShow.GhostDelay[i]) / Mathf.Max(0.001f, pShow.GhostLife[i]);
                if (life <= 0f || life >= 1f)
                {
                    UltimateFxHost.Hide(pShow.Body[i]);
                    UltimateFxHost.Hide(pShow.Blot[i]);
                    continue;
                }
                float fade = Mathf.Sin(life * Mathf.PI);
                float ghostA = fade * 0.74f * pEnd;
                float h = pShow.GhostTall[i] * pK;

                Vector2 seed = pShow.GhostSeed[i];
                float ang = seed.x + pAge * 0.22f;
                float rad = seed.y * pR * 0.92f;
                Vector2 foot = pPos + new Vector2(
                    Mathf.Cos(ang) * rad,
                    Mathf.Sin(ang) * rad * Squash + 0.02f);
                foot.x += Mathf.Sin(pAge * 3.1f + i * 1.9f) * 0.05f;

                float bw = h * 0.55f;
                UltimateFxHost.Place(pShow.Blot[i], foot, bw, bw * 0.42f, 0f, ghostA * 0.62f);
                UltimateFxHost.Place(pShow.Body[i], foot, h / 2.6f, h, 0f, ghostA);
            }
        }

        private static void PlaceMotes(Show pShow, float pAge, float pEnd, float pK,
            Vector2 pPos, float pR, float pOut)
        {
            float gate = Mathf.Clamp01(pOut * 1.6f);
            for (int i = 0; i < MoteCount; i++)
            {
                float ma = pEnd * gate * 0.55f
                    * (0.35f + 0.65f * UltimateFxHost.Pulse(pAge + i * 0.37f, 0.9f));
                if (ma <= 0.004f)
                {
                    UltimateFxHost.Hide(pShow.Mote[i]);
                    continue;
                }
                Vector2 seed = pShow.MoteSeed[i];
                float ang = seed.x - pAge * (0.28f + 0.10f * (i % 3));
                float rr = pR * seed.y;
                float rise = 0.12f + 0.40f * seed.y + Mathf.Sin(pAge * 4.5f + i * 1.3f) * 0.10f;
                Vector2 mp = pPos + new Vector2(
                    Mathf.Cos(ang) * rr,
                    Mathf.Sin(ang) * rr * Squash + rise);
                float ms = (0.11f + 0.09f * UltimateFxHost.Hash01(i * 29 + 5)) * pK;
                UltimateFxHost.Place(pShow.Mote[i], mp, ms, ms,
                    pAge * 40f + i * 31f, ma);
            }
        }

        private static void HideAll(Show pShow)
        {
            UltimateFxHost.Hide(pShow.Core);
            UltimateFxHost.Hide(pShow.Pillar);
            UltimateFxHost.Hide(pShow.RingIn);
            UltimateFxHost.Hide(pShow.RingMid);
            UltimateFxHost.Hide(pShow.RingOut);
            UltimateFxHost.Hide(pShow.HaloIn);
            UltimateFxHost.Hide(pShow.HaloMid);
            UltimateFxHost.Hide(pShow.HaloOut);
            for (int i = 0; i < GhostMax; i++)
            {
                UltimateFxHost.Hide(pShow.Body[i]);
                UltimateFxHost.Hide(pShow.Blot[i]);
            }
            for (int i = 0; i < MoteCount; i++) UltimateFxHost.Hide(pShow.Mote[i]);
        }

        private static class Art
        {
            private static Sprite _rune;
            private static Sprite _halo;
            private static Sprite _pillar;
            private static Sprite _ghost;
            private static Sprite _blot;
            private static Sprite _spark;
            private static Sprite _core;

            /// <summary>刻度符文环：12 段断续主带 + 36 枚外刻痕，由内向外逐层压暗。</summary>
            internal static Sprite RuneRing
            {
                get
                {
                    if (_rune != null) return _rune;
                    var c = new UltimateCanvas(512, 512);
                    const float cx = 256f;
                    const float cy = 256f;
                    // 内缘亮线 + 三层宽弧叠出「内亮外暗」，全部按 12 段断开，不作实心圈
                    for (int seg = 0; seg < 12; seg++)
                    {
                        float start = seg * 30f + 2f;
                        c.Arc(cx, cy, 181f, 3.4f, start, 25f, 0.86f, 0.99f, 1f, 0.80f);
                        c.Arc(cx, cy, 194f, 18f, start, 25f, 0.498f, 0.890f, 1f, 0.58f);
                        c.Arc(cx, cy, 202f, 16f, start, 25f, 0.470f, 0.870f, 1f, 0.30f);
                        c.Arc(cx, cy, 210f, 14f, start, 25f, 0.440f, 0.850f, 1f, 0.15f);
                        c.Arc(cx, cy, 217f, 10f, start, 25f, 0.410f, 0.830f, 1f, 0.07f);
                    }
                    for (int i = 0; i < 36; i++)
                    {
                        float ang = i * 10f * Mathf.Deg2Rad;
                        bool major = (i % 3) == 0;
                        float r0 = 226f;
                        float r1 = major ? 246f : 236f;
                        c.Line(cx + Mathf.Cos(ang) * r0, cy + Mathf.Sin(ang) * r0,
                            cx + Mathf.Cos(ang) * r1, cy + Mathf.Sin(ang) * r1,
                            major ? 2.6f : 1.6f, 0.70f, 0.95f, 1f, major ? 0.95f : 0.55f);
                    }
                    for (int i = 0; i < 24; i++)
                    {
                        float ang = (i * 15f + 7.5f) * Mathf.Deg2Rad;
                        c.Line(cx + Mathf.Cos(ang) * 160f, cy + Mathf.Sin(ang) * 160f,
                            cx + Mathf.Cos(ang) * 172f, cy + Mathf.Sin(ang) * 172f,
                            1.5f, 0.52f, 0.84f, 1f, 0.42f);
                    }
                    _rune = c.ToSprite(0.5f, 0.5f);
                    return _rune;
                }
            }

            /// <summary>环外柔光：多重宽 Ring 叠出内亮外暗的衰减。</summary>
            internal static Sprite Halo
            {
                get
                {
                    if (_halo != null) return _halo;
                    var c = new UltimateCanvas(512, 512);
                    c.Ring(256f, 256f, 202f, 8f, 0.55f, 0.92f, 1f, 0.22f);
                    c.Ring(256f, 256f, 202f, 26f, 0.52f, 0.90f, 1f, 0.10f);
                    c.Ring(256f, 256f, 202f, 58f, 0.48f, 0.88f, 1f, 0.050f);
                    c.Ring(256f, 256f, 202f, 102f, 0.44f, 0.86f, 1f, 0.022f);
                    _halo = c.ToSprite(0.5f, 0.5f);
                    return _halo;
                }
            }

            /// <summary>极淡竖直光柱：标记施法者站位。</summary>
            internal static Sprite Pillar
            {
                get
                {
                    if (_pillar != null) return _pillar;
                    var c = new UltimateCanvas(64, 512);
                    for (int y = 0; y < 512; y++)
                    {
                        float t = y / 511f;
                        float body = Mathf.Sin(t * Mathf.PI) * 0.65f + 0.35f * (1f - t);
                        float half = 4f + 10f * Mathf.Sin(t * Mathf.PI);
                        for (int x = 0; x < 64; x++)
                        {
                            float dx = Mathf.Abs(x + 0.5f - 32f);
                            if (dx > half) continue;
                            float core = Mathf.Clamp01(1f - dx / (half * 0.42f));
                            float outer = Mathf.Clamp01(1f - dx / half);
                            c.Blend(x, y, 0.60f + 0.40f * core, 0.93f, 1f,
                                (outer * 0.30f + core * 0.42f) * body);
                        }
                    }
                    c.Glow(32f, 300f, 58f, 0.70f, 0.96f, 1f, 0.18f);
                    _pillar = c.ToSprite(0.5f, 0f);
                    return _pillar;
                }
            }

            /// <summary>半透明敌影：竖直人形，高宽比约 2.6。</summary>
            internal static Sprite Ghost
            {
                get
                {
                    if (_ghost != null) return _ghost;
                    var c = new UltimateCanvas(96, 256);
                    c.Glow(48f, 150f, 52f, 0.42f, 0.86f, 1f, 0.16f);
                    c.Disc(48f, 212f, 15f, 18f, 0.04f, 0.16f, 0.22f, 0.80f);
                    c.Line(48f, 196f, 48f, 186f, 12f, 0.04f, 0.16f, 0.22f, 0.72f);
                    c.Disc(48f, 158f, 29f, 36f, 0.04f, 0.15f, 0.21f, 0.78f);
                    c.Disc(48f, 120f, 22f, 22f, 0.04f, 0.15f, 0.21f, 0.72f);
                    c.Line(40f, 112f, 34f, 32f, 14f, 0.03f, 0.13f, 0.19f, 0.68f);
                    c.Line(56f, 112f, 62f, 32f, 14f, 0.03f, 0.13f, 0.19f, 0.68f);
                    c.Line(23f, 176f, 14f, 108f, 11f, 0.03f, 0.13f, 0.19f, 0.62f);
                    c.Line(73f, 176f, 82f, 108f, 11f, 0.03f, 0.13f, 0.19f, 0.62f);
                    c.Line(33f, 178f, 27f, 128f, 1.6f, 0.62f, 0.96f, 1f, 0.45f);
                    c.Line(63f, 178f, 69f, 128f, 1.6f, 0.62f, 0.96f, 1f, 0.45f);
                    c.Glow(48f, 212f, 13f, 0.72f, 0.98f, 1f, 0.38f);
                    _ghost = c.ToSprite(0.5f, 0f);
                    return _ghost;
                }
            }

            /// <summary>敌影贴地投影：柔和椭圆。</summary>
            internal static Sprite Blot
            {
                get
                {
                    if (_blot != null) return _blot;
                    var c = new UltimateCanvas(128, 64);
                    c.Disc(64f, 30f, 56f, 20f, 0.01f, 0.03f, 0.05f, 0.30f);
                    c.Disc(64f, 30f, 40f, 14f, 0.01f, 0.03f, 0.05f, 0.24f);
                    c.Disc(64f, 30f, 24f, 9f, 0.00f, 0.02f, 0.04f, 0.22f);
                    _blot = c.ToSprite(0.5f, 0.5f);
                    return _blot;
                }
            }

            /// <summary>界内灵尘。</summary>
            internal static Sprite Spark
            {
                get
                {
                    if (_spark != null) return _spark;
                    var c = new UltimateCanvas(32, 32);
                    c.Glow(16f, 16f, 15f, 0.58f, 0.92f, 1f, 0.85f);
                    c.Line(16f, 7f, 16f, 25f, 1.2f, 0.86f, 0.99f, 1f, 0.55f);
                    c.Line(7f, 16f, 25f, 16f, 1.2f, 0.86f, 0.99f, 1f, 0.55f);
                    _spark = c.ToSprite(0.5f, 0.5f);
                    return _spark;
                }
            }

            /// <summary>中心神识核：地面呼吸光斑。</summary>
            internal static Sprite Core
            {
                get
                {
                    if (_core != null) return _core;
                    var c = new UltimateCanvas(128, 128);
                    c.Glow(64f, 64f, 60f, 0.42f, 0.84f, 1f, 0.55f);
                    c.Disc(64f, 64f, 30f, 30f, 0.70f, 0.95f, 1f, 0.52f);
                    c.Disc(64f, 64f, 14f, 14f, 0.95f, 1f, 1f, 0.70f);
                    c.Ring(64f, 64f, 38f, 3f, 0.85f, 0.98f, 1f, 0.50f);
                    _core = c.ToSprite(0.5f, 0.5f);
                    return _core;
                }
            }

            internal static void Clear()
            {
                _rune = null;
                _halo = null;
                _pillar = null;
                _ghost = null;
                _blot = null;
                _spark = null;
                _core = null;
            }
        }
    }
}
