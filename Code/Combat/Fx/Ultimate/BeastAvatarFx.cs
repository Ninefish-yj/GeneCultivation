using System.Collections.Generic;
using UnityEngine;

namespace Code.Combat.Fx
{
    public static class BeastAvatarFx
    {
        private const float Duration = 1.45f;
        private const int MoteCount = 16;

        private sealed class Show
        {
            public Vector2 Pos;
            public float Age;
            public float Scale;
            public GameObject Root;
            public SpriteRenderer Body;
            public SpriteRenderer Paw;
            public SpriteRenderer Eyes;
            public SpriteRenderer Fangs;
            public SpriteRenderer Shadow;
            public SpriteRenderer Crater;
            public SpriteRenderer Ring;
            public SpriteRenderer RingInner;
            public SpriteRenderer Flash;
            public SpriteRenderer[] Motes;
            public Vector2[] MoteSeed;
            public float[] MoteDepth;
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
            var go = UltimateFxHost.NewGroup("GeneBeastAvatar");
            pShow.Root = go;

            pShow.Shadow = UltimateFxHost.Add(go, "shadow", UltimateFxHost.OrderShadow);
            pShow.Shadow.sprite = Art.Shadow;

            pShow.Crater = UltimateFxHost.Add(go, "crater", UltimateFxHost.OrderGround);
            pShow.Crater.sprite = Art.Crater;

            pShow.Body = UltimateFxHost.Add(go, "beastBody", UltimateFxHost.OrderMid);
            pShow.Body.sprite = Art.Body;

            pShow.Paw = UltimateFxHost.Add(go, "beastPaw", UltimateFxHost.OrderNear);
            pShow.Paw.sprite = Art.Paw;

            pShow.Ring = UltimateFxHost.Add(go, "impactRing", UltimateFxHost.OrderShadow);
            pShow.Ring.sprite = Art.Ring;

            pShow.RingInner = UltimateFxHost.Add(go, "impactRingInner", UltimateFxHost.OrderGround);
            pShow.RingInner.sprite = Art.Ring;

            pShow.Flash = UltimateFxHost.Add(go, "impactFlash", UltimateFxHost.OrderFront);
            pShow.Flash.sprite = Art.Flash;

            pShow.Eyes = UltimateFxHost.Add(go, "beastEyes", UltimateFxHost.OrderTop);
            pShow.Eyes.sprite = Art.Eyes;

            pShow.Fangs = UltimateFxHost.Add(go, "beastFangs", UltimateFxHost.OrderTop);
            pShow.Fangs.sprite = Art.Fangs;

            pShow.Motes = new SpriteRenderer[MoteCount];
            pShow.MoteSeed = new Vector2[MoteCount];
            pShow.MoteDepth = new float[MoteCount];
            for (int i = 0; i < MoteCount; i++)
            {
                pShow.Motes[i] = UltimateFxHost.Add(go, "mote" + i, UltimateFxHost.OrderNear);
                pShow.Motes[i].sprite = Art.Mote;
                float u = UltimateFxHost.Hash01(i * 43 + 17);
                float v = UltimateFxHost.Hash01(i * 79 + 31);
                pShow.MoteSeed[i] = new Vector2(u, v);
                pShow.MoteDepth[i] = i < MoteCount / 2 ? 1f : 0f;
            }
            return true;
        }

        private static Vector2 Offset(float pPx, float pPy, float pSx, float pSy, float pRotDeg)
        {
            float dx = (pPx - 160f) * pSx;
            float dy = (pPy - 128f) * pSy;
            float r = pRotDeg * Mathf.Deg2Rad;
            float cs = Mathf.Cos(r);
            float sn = Mathf.Sin(r);
            return new Vector2(dx * cs - dy * sn, dx * sn + dy * cs);
        }

        private static void Place(Show s)
        {
            float age = s.Age;
            float k = s.Scale;
            Vector2 pos = s.Pos;

            float appear = UltimateFxHost.Smooth(Mathf.InverseLerp(0.02f, 0.22f, age));
            float reveal = UltimateFxHost.Smooth(Mathf.InverseLerp(0.20f, 0.55f, age));
            float lunge = UltimateFxHost.Smooth(Mathf.InverseLerp(0.55f, 0.86f, age));
            float slam = UltimateFxHost.Smooth(Mathf.InverseLerp(0.78f, 0.98f, age));
            float burst = Mathf.Clamp01((age - 1.10f) / 0.35f);
            float fade = 1f - UltimateFxHost.Smooth(Mathf.InverseLerp(1.28f, Duration, age));
            float eyeIn = UltimateFxHost.Smooth(Mathf.InverseLerp(0.02f, 0.10f, age));
            float fangIn = UltimateFxHost.Smooth(Mathf.InverseLerp(0.05f, 0.16f, age));

            float bodyW = (4.35f + 0.55f * reveal + 0.30f * lunge) * k;
            float bodyH = bodyW * 0.8f;
            float sx = bodyW / 320f;
            float sy = bodyH / 256f;

            float rot = 6f * reveal * (1f - lunge) - 13f * slam;

            Vector2 bodyPos = pos + new Vector2(
                Mathf.Lerp(-1.55f, 1.05f, lunge) * k,
                (Mathf.Lerp(1.62f, 1.40f, slam) + Mathf.Sin(lunge * Mathf.PI) * 0.42f) * k);

            float bodyA = fade * Mathf.Clamp01(0.15f * appear + 0.86f * reveal) * (1f - burst * 0.92f);

            if (bodyA > 0.004f)
            {
                UltimateFxHost.Place(s.Body, bodyPos, bodyW, bodyH, rot, bodyA);
                Vector2 pawOff = Offset(266f, 65f, sx, sy, rot);
                UltimateFxHost.Place(s.Paw, bodyPos + pawOff, 120f * sx, 126f * sy,
                    rot - 7f * slam, Mathf.Min(1f, bodyA * 1.08f));
            }
            else
            {
                UltimateFxHost.Hide(s.Body);
                UltimateFxHost.Hide(s.Paw);
            }

            float eyeA = fade * eyeIn * (0.72f + 0.28f * UltimateFxHost.Pulse(age, 3.4f)) * (1f - burst);
            if (eyeA > 0.004f)
            {
                Vector2 eyeOff = Offset(302f, 150f, sx, sy, rot);
                UltimateFxHost.Place(s.Eyes, bodyPos + eyeOff, 96f * sx, 48f * sy, rot, eyeA);
            }
            else
            {
                UltimateFxHost.Hide(s.Eyes);
            }

            float fangA = fade * fangIn * (0.88f + 0.12f * UltimateFxHost.Pulse(age, 2.2f)) * (1f - burst);
            if (fangA > 0.004f)
            {
                Vector2 fangOff = Offset(306f, 138f, sx, sy, rot);
                UltimateFxHost.Place(s.Fangs, bodyPos + fangOff, 64f * sx, 56f * sy, rot, fangA);
            }
            else
            {
                UltimateFxHost.Hide(s.Fangs);
            }

            float shadowW = (2.9f + 1.5f * reveal) * k;
            float shadowA = fade * (0.30f + 0.34f * reveal) * (0.55f + 0.45f * slam);
            UltimateFxHost.Place(s.Shadow,
                pos + new Vector2(Mathf.Lerp(-1.35f, 0.95f, lunge) * k, 0.02f),
                shadowW, shadowW * 0.42f, rot * 0.4f, shadowA);

            Vector2 land = pos + new Vector2(1.05f * k, 0.02f);

            float craterA = UltimateFxHost.Smooth(Mathf.InverseLerp(0.80f, 0.92f, age)) * fade;
            if (craterA > 0.004f)
            {
                UltimateFxHost.Place(s.Crater, land, 4.7f * k, 1.95f * k, 0f, craterA * 0.95f);
            }
            else
            {
                UltimateFxHost.Hide(s.Crater);
            }

            float ringOn = Mathf.InverseLerp(0.81f, 0.86f, age);
            float ringT = UltimateFxHost.EaseOut(Mathf.InverseLerp(0.82f, 1.22f, age));
            float ringA = fade * ringOn * (1f - ringT) * 0.95f;
            float ringR = Mathf.Lerp(1f, 9.4f, ringT) * k;
            if (ringA > 0.004f)
            {
                UltimateFxHost.Place(s.Ring, land, ringR * 2f, ringR * 0.84f, 0f, ringA);
                float ringT2 = UltimateFxHost.EaseOut(Mathf.InverseLerp(0.86f, 1.16f, age));
                float ringA2 = fade * ringOn * (1f - ringT2) * 0.7f;
                float ringR2 = Mathf.Lerp(0.6f, 5.6f, ringT2) * k;
                UltimateFxHost.Place(s.RingInner, land, ringR2 * 2f, ringR2 * 0.7f,
                    -ringT2 * 52f, ringA2);
            }
            else
            {
                UltimateFxHost.Hide(s.Ring);
                UltimateFxHost.Hide(s.RingInner);
            }

            float flashA = Mathf.Clamp01(1f - Mathf.Abs(age - 0.91f) / 0.17f) * fade;
            if (flashA > 0.006f)
            {
                UltimateFxHost.Place(s.Flash, land + new Vector2(0f, 0.62f * k),
                    3.3f * k, 2.0f * k, age * 34f, flashA * 0.85f);
            }
            else
            {
                UltimateFxHost.Hide(s.Flash);
            }

            Vector2 origin = Vector2.Lerp(land, bodyPos, 0.30f);
            for (int i = 0; i < MoteCount; i++)
            {
                float delay = 0.07f * UltimateFxHost.Hash01(i * 61 + 5);
                float life = Mathf.Clamp01((age - 1.10f - delay) / 0.36f);
                if (life <= 0f)
                {
                    UltimateFxHost.Hide(s.Motes[i]);
                    continue;
                }
                float depth = s.MoteDepth[i];
                Vector2 seed = s.MoteSeed[i];
                float ang = seed.x * Mathf.PI * 2f;
                float rad = 0.12f + life * (1.7f + 1.3f * depth);
                float rise = life * (1.6f + 0.9f * depth) - life * life * (2.1f + depth);
                if (rise < 0.04f) rise = 0.04f;
                Vector2 p = origin + new Vector2(
                    Mathf.Cos(ang) * rad + seed.y * 0.3f,
                    rise * (0.6f + seed.y * 0.7f));
                float size = (0.13f + 0.11f * depth) * (1f - life * 0.45f) * k;
                float moteA = (1f - life) * fade * (0.62f + 0.33f * depth);
                UltimateFxHost.Place(s.Motes[i], p, size, size,
                    ang * 57.3f + life * 130f, moteA);
            }
        }

        private static class Art
        {
            private const float RedR = 0.549f;
            private const float RedG = 0.059f;
            private const float RedB = 0.102f;
            private const float DarkV = 0.039f;
            private const float GoldR = 0.788f;
            private const float GoldG = 0.635f;
            private const float GoldB = 0.153f;
            private const int MaxCross = 72;

            private static readonly float[] Cross = new float[MaxCross];

            private static readonly float[] BodyPts =
            {
                322f, 140f, 316f, 152f, 298f, 160f, 290f, 170f, 282f, 204f, 268f, 172f,
                250f, 184f, 226f, 196f, 186f, 184f, 146f, 172f, 104f, 162f, 66f, 152f,
                38f, 188f, 14f, 216f, 28f, 198f, 50f, 170f, 56f, 150f,
                50f, 132f, 48f, 106f, 38f, 74f, 32f, 46f, 36f, 10f, 78f, 10f, 84f, 34f,
                82f, 58f, 96f, 86f, 122f, 94f, 158f, 96f, 198f, 90f, 230f, 96f, 252f, 104f,
                268f, 112f, 282f, 126f, 310f, 130f, 318f, 132f
            };

            private static readonly float[] PawPts =
            {
                26f, 118f, 68f, 118f, 70f, 94f, 62f, 72f, 74f, 46f, 90f, 22f,
                104f, 10f, 108f, 5f, 56f, 5f, 46f, 18f, 38f, 46f, 32f, 80f, 28f, 102f
            };

            private static readonly float[] PawRim =
            {
                26f, 118f, 28f, 102f, 32f, 80f, 38f, 46f, 46f, 18f, 56f, 5f,
                108f, 5f, 104f, 10f, 90f, 22f, 74f, 46f, 62f, 72f, 70f, 94f, 68f, 118f
            };

            private static Sprite _body;
            private static Sprite _paw;
            private static Sprite _eyes;
            private static Sprite _fangs;
            private static Sprite _shadow;
            private static Sprite _crater;
            private static Sprite _ring;
            private static Sprite _flash;
            private static Sprite _mote;

            private static void FillPoly(UltimateCanvas pC, float[] pPts, float pAlpha, float pYOff,
                float pTopFade)
            {
                int n = pPts.Length / 2;
                int w = pC.Width;
                int h = pC.Height;
                for (int y = 0; y < h; y++)
                {
                    float yy = y + 0.5f;
                    int cnt = 0;
                    for (int i = 0; i < n; i++)
                    {
                        int j = i + 1 == n ? 0 : i + 1;
                        float y0 = pPts[i * 2 + 1];
                        float y1 = pPts[j * 2 + 1];
                        if ((y0 <= yy && yy < y1) || (y1 <= yy && yy < y0))
                        {
                            float x0 = pPts[i * 2];
                            float x1 = pPts[j * 2];
                            if (cnt >= MaxCross) break;
                            Cross[cnt++] = x0 + (x1 - x0) * ((yy - y0) / (y1 - y0));
                        }
                    }
                    if (cnt < 2) continue;
                    for (int a = 1; a < cnt; a++)
                    {
                        float v = Cross[a];
                        int b = a - 1;
                        while (b >= 0 && Cross[b] > v)
                        {
                            Cross[b + 1] = Cross[b];
                            b--;
                        }
                        Cross[b + 1] = v;
                    }
                    float t = Mathf.Clamp01(((y + pYOff) - 4f) / 226f);
                    t = Mathf.Pow(t, 2.4f);
                    float cr = Mathf.Lerp(DarkV, RedR, t);
                    float cg = Mathf.Lerp(DarkV, RedG, t);
                    float cb = Mathf.Lerp(DarkV, RedB, t);
                    float rowA = pAlpha;
                    if (pTopFade > 0f) rowA *= Mathf.Clamp01((pTopFade - y) / 16f);
                    if (rowA <= 0.004f) continue;
                    for (int a = 0; a + 1 < cnt; a += 2)
                    {
                        int xa = Mathf.CeilToInt(Cross[a] - 0.5f);
                        int xb = Mathf.FloorToInt(Cross[a + 1] - 0.5f);
                        if (xa < 0) xa = 0;
                        if (xb > w - 1) xb = w - 1;
                        for (int x = xa; x <= xb; x++) pC.Blend(x, y, cr, cg, cb, rowA);
                    }
                }
            }

            private static void RimPoly(UltimateCanvas pC, float[] pPts, float pWidth,
                float pPhase, bool pClosed, float pYFade)
            {
                int n = pPts.Length / 2;
                int last = pClosed ? n : n - 1;
                float acc = 0f;
                for (int i = 0; i < last; i++)
                {
                    int j = (i + 1) % n;
                    float x0 = pPts[i * 2];
                    float y0 = pPts[i * 2 + 1];
                    float x1 = pPts[j * 2];
                    float y1 = pPts[j * 2 + 1];
                    float len = Mathf.Sqrt((x1 - x0) * (x1 - x0) + (y1 - y0) * (y1 - y0));
                    if (len < 0.01f) continue;
                    int seg = 3;
                    for (int s = 0; s < seg; s++)
                    {
                        float t0 = s / (float)seg;
                        float t1 = (s + 1) / (float)seg;
                        float mx0 = x0 + (x1 - x0) * t0;
                        float my0 = y0 + (y1 - y0) * t0;
                        float mx1 = x0 + (x1 - x0) * t1;
                        float my1 = y0 + (y1 - y0) * t1;
                        float flow = 0.5f + 0.5f * Mathf.Sin((acc + len * t0) * 0.10f + pPhase);
                        float a = 0.40f + 0.55f * flow;
                        if (pYFade > 0f)
                        {
                            float fadeT = Mathf.Clamp01((pYFade - Mathf.Max(my0, my1)) / 26f);
                            a *= fadeT;
                        }
                        if (a <= 0.01f) continue;
                        pC.Line(mx0, my0, mx1, my1, pWidth * 4.2f, 0.68f, 0.05f, 0.08f, a * 0.20f);
                        pC.Line(mx0, my0, mx1, my1, pWidth * 2.0f, 0.95f, 0.22f, 0.24f, a * 0.42f);
                        pC.Line(mx0, my0, mx1, my1, pWidth, 1f, 0.66f, 0.58f, a * 0.88f);
                    }
                    acc += len;
                }
            }

            internal static Sprite Body
            {
                get
                {
                    if (_body != null) return _body;
                    var c = new UltimateCanvas(320, 256);

                    FillPoly(c, BodyPts, 1f, 0f, 0f);

                    c.Shade(156f, 130f, 76f, 26f, 0.18f, 0.02f, 0.16f);
                    c.Line(72f, 168f, 208f, 184f, 30f, 0.78f, 0.11f, 0.15f, 0.16f);
                    c.Line(116f, 92f, 206f, 96f, 12f, 0.012f, 0.012f, 0.012f, 0.38f);
                    c.Line(240f, 132f, 266f, 150f, 18f, 0.72f, 0.10f, 0.13f, 0.10f);

                    c.Glow(198f, 182f, 42f, 0.95f, 0.16f, 0.18f, 0.10f);
                    c.Glow(146f, 150f, 30f, 0.85f, 0.12f, 0.14f, 0.08f);
                    c.Disc(310f, 136f, 13f, 6f, 0.015f, 0.012f, 0.012f, 0.94f);
                    c.Line(300f, 128f, 316f, 130f, 2.2f, 0.72f, 0.50f, 0.14f, 0.45f);

                    RimPoly(c, BodyPts, 2.2f, 0f, true, 0f);

                    c.Line(250f, 176f, 240f, 206f, 3.4f, GoldR, GoldG, GoldB, 0.85f);
                    c.Line(272f, 180f, 268f, 208f, 2.8f, GoldR, GoldG, GoldB, 0.68f);

                    _body = c.ToSprite(0.5f, 0.5f);
                    return _body;
                }
            }

            internal static Sprite Paw
            {
                get
                {
                    if (_paw != null) return _paw;
                    var c = new UltimateCanvas(120, 126);

                    FillPoly(c, PawPts, 1f, 4f, 96f);
                    c.Line(44f, 92f, 68f, 86f, 20f, 0.70f, 0.11f, 0.14f, 0.14f);

                    RimPoly(c, PawRim, 2.0f, 0.6f, false, 92f);

                    c.Line(96f, 11f, 108f, 6f, 2.8f, GoldR, GoldG, GoldB, 0.9f);
                    c.Line(84f, 9f, 96f, 4f, 2.4f, GoldR, GoldG, GoldB, 0.80f);
                    c.Line(72f, 8f, 82f, 4f, 2.2f, GoldR, GoldG, GoldB, 0.70f);

                    _paw = c.ToSprite(0.5f, 0.5f);
                    return _paw;
                }
            }

            internal static Sprite Eyes
            {
                get
                {
                    if (_eyes != null) return _eyes;
                    var c = new UltimateCanvas(96, 48);
                    c.Glow(36f, 22f, 22f, 0.85f, 0.05f, 0.08f, 0.45f);
                    c.Glow(52f, 20f, 22f, 0.85f, 0.05f, 0.08f, 0.45f);
                    Eye(c, 36f, 22f, 1f);
                    Eye(c, 52f, 20f, 0.92f);
                    _eyes = c.ToSprite(0.5f, 0.5f);
                    return _eyes;
                }
            }

            private static void Eye(UltimateCanvas pC, float pX, float pY, float pScale)
            {
                pC.Glow(pX, pY, 8.5f * pScale, 1f, 0.06f, 0.08f, 0.95f);
                pC.Glow(pX, pY, 4.6f * pScale, 1f, 0.30f, 0.16f, 0.90f);
                pC.Line(pX - 4.6f * pScale, pY - 1.7f * pScale,
                    pX + 4.6f * pScale, pY + 1.7f * pScale,
                    4.2f * pScale, 1f, 0.40f, 0.28f, 1f);
                pC.Line(pX - 3.4f * pScale, pY - 1.2f * pScale,
                    pX + 3.4f * pScale, pY + 1.2f * pScale,
                    1.7f * pScale, 1f, 0.98f, 0.92f, 1f);
                pC.Star(pX, pY, 6.5f * pScale, 4, 1.5f, 1f, 0.60f, 0.48f, 0.50f);
            }

            internal static Sprite Fangs
            {
                get
                {
                    if (_fangs != null) return _fangs;
                    var c = new UltimateCanvas(64, 56);
                    c.Glow(32f, 30f, 26f, 0.85f, 0.08f, 0.10f, 0.28f);
                    Fang(c, 27f, 34f, 18f, 3.4f);
                    Fang(c, 37f, 33f, 19f, 3.0f);
                    Fang(c, 32f, 20f, 26f, 2.2f);
                    Fang(c, 42f, 20f, 25f, 1.9f);
                    _fangs = c.ToSprite(0.5f, 0.5f);
                    return _fangs;
                }
            }

            private static void Fang(UltimateCanvas pC, float pX, float pFrom, float pTo, float pW)
            {
                int steps = 8;
                for (int i = 0; i < steps; i++)
                {
                    float t0 = i / (float)steps;
                    float t1 = (i + 1) / (float)steps;
                    float w = Mathf.Lerp(pW, 0.7f, t0);
                    pC.Line(pX, Mathf.Lerp(pFrom, pTo, t0), pX, Mathf.Lerp(pFrom, pTo, t1),
                        w, 1f, 1f, 0.96f, 0.95f);
                }
                pC.Glow(pX, (pFrom + pTo) * 0.5f, pW * 3.4f, 1f, 0.94f, 0.86f, 0.40f);
            }

            internal static Sprite Shadow
            {
                get
                {
                    if (_shadow != null) return _shadow;
                    var c = new UltimateCanvas(256, 128);
                    c.Disc(128f, 64f, 120f, 56f, 0f, 0f, 0f, 0.28f);
                    c.Disc(128f, 64f, 98f, 45f, 0f, 0f, 0f, 0.34f);
                    c.Disc(128f, 64f, 66f, 29f, 0f, 0f, 0f, 0.40f);
                    c.Disc(128f, 64f, 34f, 15f, 0.02f, 0f, 0.01f, 0.34f);
                    _shadow = c.ToSprite(0.5f, 0.5f);
                    return _shadow;
                }
            }

            internal static Sprite Crater
            {
                get
                {
                    if (_crater != null) return _crater;
                    var c = new UltimateCanvas(256, 256);
                    c.Disc(128f, 128f, 121f, 121f, 0.17f, 0.13f, 0.11f, 0.55f);
                    c.Disc(128f, 128f, 101f, 101f, 0.06f, 0.05f, 0.05f, 0.82f);
                    c.Disc(128f, 128f, 77f, 77f, 0.012f, 0.012f, 0.012f, 0.98f);
                    c.Ring(128f, 128f, 96f, 13f, 0.30f, 0.16f, 0.11f, 0.85f);
                    c.Ring(128f, 128f, 105f, 4f, 0.62f, 0.08f, 0.12f, 0.85f);
                    c.Ring(128f, 128f, 71f, 3f, 0.38f, 0.05f, 0.07f, 0.60f);
                    for (int i = 0; i < 12; i++)
                    {
                        float u = UltimateFxHost.Hash01(i * 29 + 3);
                        float ang = (i / 12f) * Mathf.PI * 2f + u * 0.24f;
                        float r0 = 96f + u * 8f;
                        float r1 = 112f + u * 12f;
                        c.Line(128f + Mathf.Cos(ang) * r0, 128f + Mathf.Sin(ang) * r0,
                            128f + Mathf.Cos(ang) * r1, 128f + Mathf.Sin(ang) * r1,
                            1.8f + u * 1.6f, 0.03f, 0.02f, 0.02f, 0.85f);
                    }
                    c.Glow(128f, 128f, 58f, 0.55f, 0.06f, 0.09f, 0.35f);
                    _crater = c.ToSprite(0.5f, 0.5f);
                    return _crater;
                }
            }

            internal static Sprite Ring
            {
                get
                {
                    if (_ring != null) return _ring;
                    var c = new UltimateCanvas(256, 256);
                    c.Glow(128f, 128f, 124f, 0.50f, 0.05f, 0.06f, 0.34f);
                    c.Ring(128f, 128f, 108f, 15f, 0.85f, 0.14f, 0.12f, 0.95f);
                    c.Ring(128f, 128f, 96f, 4f, 1f, 0.55f, 0.35f, 0.85f);
                    c.Ring(128f, 128f, 117f, 3f, 0.62f, 0.06f, 0.10f, 0.70f);
                    for (int i = 0; i < 10; i++)
                    {
                        float ang = (i / 10f) * Mathf.PI * 2f;
                        c.Line(128f + Mathf.Cos(ang) * 100f, 128f + Mathf.Sin(ang) * 100f,
                            128f + Mathf.Cos(ang) * 120f, 128f + Mathf.Sin(ang) * 120f,
                            2.2f, 1f, 0.40f, 0.30f, 0.60f);
                    }
                    _ring = c.ToSprite(0.5f, 0.5f);
                    return _ring;
                }
            }

            internal static Sprite Flash
            {
                get
                {
                    if (_flash != null) return _flash;
                    var c = new UltimateCanvas(128, 128);
                    c.Glow(64f, 64f, 63f, 1f, 0.32f, 0.24f, 0.92f);
                    c.Glow(64f, 64f, 35f, 1f, 0.86f, 0.62f, 0.95f);
                    c.Disc(64f, 64f, 16f, 16f, 1f, 1f, 1f, 1f);
                    c.Star(64f, 64f, 60f, 8, 10f, 1f, 0.70f, 0.46f, 0.70f);
                    _flash = c.ToSprite(0.5f, 0.5f);
                    return _flash;
                }
            }

            internal static Sprite Mote
            {
                get
                {
                    if (_mote != null) return _mote;
                    var c = new UltimateCanvas(32, 32);
                    c.Glow(16f, 16f, 14f, 0.90f, 0.10f, 0.12f, 0.85f);
                    c.Disc(16f, 16f, 4f, 5.5f, 1f, 0.62f, 0.55f, 0.95f);
                    c.Line(16f, 26f, 16f, 6f, 2.2f, 1f, 0.45f, 0.40f, 0.50f);
                    _mote = c.ToSprite(0.5f, 0.5f);
                    return _mote;
                }
            }

            internal static void Clear()
            {
                _body = null;
                _paw = null;
                _eyes = null;
                _fangs = null;
                _shadow = null;
                _crater = null;
                _ring = null;
                _flash = null;
                _mote = null;
            }
        }
    }
}
