using System.Collections.Generic;
using UnityEngine;

namespace Code.Combat.Fx
{
    public static class LifeBloomFx
    {
        private const float Duration = 1.50f;
        private const int InnerCount = 3;
        private const int OuterCount = 4;
        private const int ThornCount = 11;
        private const int MoteNearCount = 9;
        private const int MoteFarCount = 9;

        // 生命绿 / 暖金 / 荆棘深绿
        private const float LfR = 0.420f, LfG = 0.890f, LfB = 0.541f;
        private const float GdR = 1.000f, GdG = 0.914f, GdB = 0.659f;
        private const float DkR = 0.122f, DkG = 0.302f, DkB = 0.180f;

        private sealed class Show
        {
            public Vector2 Pos;
            public float Age;
            public float Scale;
            public GameObject Root;

            public SpriteRenderer Shadow;
            public SpriteRenderer RingOuter;
            public SpriteRenderer RingInner;
            public SpriteRenderer Spot;

            public SpriteRenderer[] Thorns;
            public float[] ThornAng;
            public float[] ThornDelay;
            public Vector3[] ThornSeed;

            public SpriteRenderer[] PetalIn;
            public SpriteRenderer[] PetalOut;
            public float[] AngIn;
            public float[] AngOut;
            public float[] DelayIn;
            public float[] DelayOut;

            public SpriteRenderer Beam;
            public SpriteRenderer Core;
            public SpriteRenderer Tip;

            public SpriteRenderer[] MotesNear;
            public SpriteRenderer[] MotesFar;
            public Vector3[] MoteSeedNear;
            public Vector3[] MoteSeedFar;
        }

        private static readonly List<Show> _shows = new List<Show>(2);
        private static readonly float[] _innerBase = { 90f, 210f, 330f };
        private static readonly float[] _outerBase = { 22f, 112f, 202f, 292f };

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
            var go = UltimateFxHost.NewGroup("GeneLifeBloom");
            pShow.Root = go;

            pShow.Shadow = UltimateFxHost.Add(go, "shadow", UltimateFxHost.OrderGround);
            pShow.Shadow.sprite = Art.Shadow;

            pShow.RingOuter = UltimateFxHost.Add(go, "ringOuter", UltimateFxHost.OrderGround + 1);
            pShow.RingOuter.sprite = Art.RingOuter;

            pShow.RingInner = UltimateFxHost.Add(go, "ringInner", UltimateFxHost.OrderGround + 2);
            pShow.RingInner.sprite = Art.RingInner;

            pShow.Spot = UltimateFxHost.Add(go, "spot", UltimateFxHost.OrderGround + 3);
            pShow.Spot.sprite = Art.Spot;

            pShow.Thorns = new SpriteRenderer[ThornCount];
            pShow.ThornAng = new float[ThornCount];
            pShow.ThornDelay = new float[ThornCount];
            pShow.ThornSeed = new Vector3[ThornCount];
            for (int i = 0; i < ThornCount; i++)
            {
                pShow.Thorns[i] = UltimateFxHost.Add(go, "thorn" + i, UltimateFxHost.OrderShadow);
                pShow.Thorns[i].sprite = Art.Thorn;
                float u = UltimateFxHost.Hash01(i * 41 + 5);
                float v = UltimateFxHost.Hash01(i * 67 + 13);
                pShow.ThornAng[i] = i * (360f / ThornCount) + 9f + (u - 0.5f) * 10f;
                pShow.ThornDelay[i] = 0.20f + v * 0.22f;
                pShow.ThornSeed[i] = new Vector3(u, v, UltimateFxHost.Hash01(i * 97 + 31));
            }

            pShow.PetalIn = new SpriteRenderer[InnerCount];
            pShow.AngIn = new float[InnerCount];
            pShow.DelayIn = new float[InnerCount];
            for (int i = 0; i < InnerCount; i++)
            {
                pShow.PetalIn[i] = UltimateFxHost.Add(go, "petalIn" + i, UltimateFxHost.OrderNear);
                pShow.PetalIn[i].sprite = Art.Petal;
                pShow.AngIn[i] = _innerBase[i] + (UltimateFxHost.Hash01(i * 23 + 7) - 0.5f) * 8f;
                pShow.DelayIn[i] = 0.03f + UltimateFxHost.Hash01(i * 53 + 17) * 0.09f;
            }

            pShow.PetalOut = new SpriteRenderer[OuterCount];
            pShow.AngOut = new float[OuterCount];
            pShow.DelayOut = new float[OuterCount];
            for (int i = 0; i < OuterCount; i++)
            {
                pShow.PetalOut[i] = UltimateFxHost.Add(go, "petalOut" + i, UltimateFxHost.OrderMid);
                pShow.PetalOut[i].sprite = Art.Petal;
                pShow.AngOut[i] = _outerBase[i] + (UltimateFxHost.Hash01(i * 29 + 3) - 0.5f) * 9f;
                pShow.DelayOut[i] = 0.09f + UltimateFxHost.Hash01(i * 71 + 19) * 0.13f;
            }

            pShow.Beam = UltimateFxHost.Add(go, "beam", UltimateFxHost.OrderFront);
            pShow.Beam.sprite = Art.Beam;

            pShow.Core = UltimateFxHost.Add(go, "core", UltimateFxHost.OrderTop);
            pShow.Core.sprite = Art.Core;

            pShow.Tip = UltimateFxHost.Add(go, "tip", UltimateFxHost.OrderTop);
            pShow.Tip.sprite = Art.Tip;

            pShow.MotesNear = new SpriteRenderer[MoteNearCount];
            pShow.MoteSeedNear = new Vector3[MoteNearCount];
            for (int i = 0; i < MoteNearCount; i++)
            {
                pShow.MotesNear[i] = UltimateFxHost.Add(go, "moteN" + i, UltimateFxHost.OrderNear);
                pShow.MotesNear[i].sprite = Art.Mote;
                pShow.MoteSeedNear[i] = Seed(i * 37 + 101);
            }

            pShow.MotesFar = new SpriteRenderer[MoteFarCount];
            pShow.MoteSeedFar = new Vector3[MoteFarCount];
            for (int i = 0; i < MoteFarCount; i++)
            {
                pShow.MotesFar[i] = UltimateFxHost.Add(go, "moteF" + i, UltimateFxHost.OrderMid);
                pShow.MotesFar[i].sprite = Art.Mote;
                pShow.MoteSeedFar[i] = Seed(i * 59 + 211);
            }
            return true;
        }

        private static Vector3 Seed(int pValue)
        {
            return new Vector3(
                UltimateFxHost.Hash01(pValue),
                UltimateFxHost.Hash01(pValue * 7 + 3),
                UltimateFxHost.Hash01(pValue * 13 + 11));
        }

        private static void Place(Show s)
        {
            float age = s.Age;
            float k = s.Scale;
            Vector2 pos = s.Pos;

            float grow = UltimateFxHost.Smooth(Mathf.InverseLerp(0.02f, 0.50f, age));
            float surge = UltimateFxHost.Smooth(Mathf.InverseLerp(0.36f, 0.76f, age));
            float fade = 1f - UltimateFxHost.Smooth(Mathf.InverseLerp(1.08f, Duration, age));
            float tail = UltimateFxHost.Smooth(Mathf.InverseLerp(0.96f, Duration, age));

            if (fade <= 0.004f)
            {
                HideAll(s);
                return;
            }

            // ——— 地面层：落影 + 法阵双环（反向转） + 贴地光斑 ———
            float shW = 3.1f * k * (0.45f + 0.55f * grow);
            UltimateFxHost.Place(s.Shadow, pos, shW, shW * 0.42f, 0f, fade * 0.60f * grow);

            float ringA = fade * 0.88f * (0.35f + 0.65f * grow);
            float rOut = (1.45f + 2.35f * grow + 0.45f * surge) * k;
            UltimateFxHost.Place(s.RingOuter, pos, rOut * 2f, rOut * 2f * 0.44f, age * 14f, ringA);
            float rIn = (1.05f + 1.55f * grow + 0.30f * surge) * k;
            UltimateFxHost.Place(s.RingInner, pos, rIn * 2f, rIn * 2f * 0.44f, -age * 24f, ringA * 0.78f);

            float spotR = (1.00f + 1.90f * grow) * k;
            float spotA = fade * (0.28f + 0.58f * surge) * (0.78f + 0.22f * UltimateFxHost.Pulse(age, 0.85f));
            UltimateFxHost.Place(s.Spot, pos, spotR * 2f, spotR * 2f * 0.46f, age * 5f, spotA);

            // ——— 荆棘暗影：外圈三角锥短刺，斜向外反噬 ———
            for (int i = 0; i < ThornCount; i++)
            {
                SpriteRenderer sr = s.Thorns[i];
                float d0 = s.ThornDelay[i];
                float o = UltimateFxHost.Smooth(Mathf.InverseLerp(d0, d0 + 0.34f, age));
                if (o <= 0.002f)
                {
                    UltimateFxHost.Hide(sr);
                    continue;
                }
                Vector3 sd = s.ThornSeed[i];
                float ang = (s.ThornAng[i] + age * 3.2f) * Mathf.Deg2Rad;
                float ca = Mathf.Cos(ang);
                float sa = Mathf.Sin(ang);
                float rad = (2.45f + 1.15f * o) * k * (0.88f + sd.z * 0.24f);
                float len = (0.55f + 0.50f * o) * k * (0.85f + sd.x * 0.45f);
                float wid = len * (0.40f + sd.y * 0.10f);
                len *= Mathf.Lerp(0.55f, 1f, Mathf.Abs(sa));
                float dir = Mathf.Atan2(sa * 0.46f, ca) * Mathf.Rad2Deg - 90f + (sd.y - 0.5f) * 16f;
                Vector2 tp = pos + new Vector2(ca * rad, sa * rad * 0.46f);
                float ta = fade * 0.72f * o * (0.55f + 0.45f * (1f - o * 0.4f));
                UltimateFxHost.Place(sr, tp, wid, len, dir, ta);
            }

            // ——— 外圈叶瓣：4 片，暗，逆时针 ———
            for (int i = 0; i < OuterCount; i++)
            {
                float o = UltimateFxHost.Smooth(Mathf.InverseLerp(s.DelayOut[i], s.DelayOut[i] + 0.36f, age));
                if (o <= 0.002f)
                {
                    UltimateFxHost.Hide(s.PetalOut[i]);
                    continue;
                }
                float ang = (s.AngOut[i] - age * 17f) * Mathf.Deg2Rad;
                float ca = Mathf.Cos(ang);
                float sa = Mathf.Sin(ang);
                float rad = (0.62f + 1.10f * o) * k;
                float len = (1.35f + 2.45f * o) * k;
                float wid = (0.62f + 0.88f * o) * k;
                len *= Mathf.Lerp(0.66f, 1f, Mathf.Abs(sa));
                float dir = Mathf.Atan2(sa * 0.46f, ca) * Mathf.Rad2Deg - 90f;
                Vector2 pp = pos + new Vector2(ca * rad, sa * rad * 0.46f);
                float pa = o * fade * (1f - tail * 0.8f) * 0.62f;
                UltimateFxHost.Place(s.PetalOut[i], pp, wid, len, dir, pa);
            }

            // ——— 内圈叶瓣：3 片，亮，顺时针 ———
            for (int i = 0; i < InnerCount; i++)
            {
                float o = UltimateFxHost.Smooth(Mathf.InverseLerp(s.DelayIn[i], s.DelayIn[i] + 0.32f, age));
                if (o <= 0.002f)
                {
                    UltimateFxHost.Hide(s.PetalIn[i]);
                    continue;
                }
                float ang = (s.AngIn[i] + age * 25f) * Mathf.Deg2Rad;
                float ca = Mathf.Cos(ang);
                float sa = Mathf.Sin(ang);
                float rad = (0.42f + 0.82f * o) * k;
                float len = (1.10f + 2.10f * o) * k;
                float wid = (0.52f + 0.78f * o) * k;
                len *= Mathf.Lerp(0.64f, 1f, Mathf.Abs(sa));
                float dir = Mathf.Atan2(sa * 0.46f, ca) * Mathf.Rad2Deg - 90f;
                Vector2 pp = pos + new Vector2(ca * rad, sa * rad * 0.46f);
                float pa = o * fade * (1f - tail * 0.8f) * 0.95f;
                UltimateFxHost.Place(s.PetalIn[i], pp, wid, len, dir, pa);
            }

            // ——— 中心光柱：细而柔，核过曝 ———
            float beamOn = UltimateFxHost.Smooth(Mathf.InverseLerp(0.14f, 0.46f, age));
            float bw = (0.40f + 0.26f * surge) * k * (0.55f + 0.45f * beamOn);
            float bh = (3.45f + 2.75f * surge) * k;
            float ba = fade * beamOn * (0.84f + 0.16f * UltimateFxHost.Pulse(age, 0.7f));
            UltimateFxHost.Place(s.Beam, pos, bw, bh, 0f, ba * 0.95f);
            UltimateFxHost.Place(s.Core, pos, bw * 0.46f, bh * 0.97f, 0f, ba * 0.92f);
            float tipA = ba * 0.55f;
            UltimateFxHost.Place(s.Tip, pos + new Vector2(0f, bh * 0.98f),
                1.05f * k, 1.05f * k, age * 46f, tipA);

            // ——— 绿色光点：近层大亮快 / 远层小暗慢 ———
            for (int i = 0; i < MoteNearCount; i++)
            {
                Mote(s.MotesNear[i], s.MoteSeedNear[i], pos, k, age, fade, i, true);
            }
            for (int i = 0; i < MoteFarCount; i++)
            {
                Mote(s.MotesFar[i], s.MoteSeedFar[i], pos, k, age, fade, i, false);
            }
        }

        private static void Mote(SpriteRenderer pSr, Vector3 pSeed, Vector2 pPos, float pK,
            float pAge, float pFade, int pIndex, bool pNear)
        {
            float delay = (pNear ? 0.14f : 0.24f) + pSeed.x * 0.72f;
            float life = Mathf.Clamp01((pAge - delay) / (pNear ? 0.82f : 1.02f));
            if (life <= 0.002f)
            {
                UltimateFxHost.Hide(pSr);
                return;
            }
            float riseMax = pNear ? (2.6f + pSeed.z * 3.4f) : (2.0f + pSeed.z * 2.4f);
            float rise = 0.20f + life * riseMax;
            float ang = pSeed.y * Mathf.PI * 2f;
            float rad = (0.45f + pSeed.y * 1.85f) * (0.45f + 0.55f * life);
            float wob = Mathf.Sin(pAge * 5.2f + pIndex * 1.4f) * (pNear ? 0.16f : 0.10f);
            float x = Mathf.Cos(ang) * rad + wob;
            float y = Mathf.Sin(ang) * rad * 0.4f;
            float size = pNear ? (0.16f + pSeed.z * 0.11f) : (0.09f + pSeed.z * 0.06f);
            size *= pK;
            float a = (1f - life) * pFade * (pNear ? 0.90f : 0.55f);
            a *= Mathf.Clamp01(life * 6f);
            UltimateFxHost.Place(pSr, pPos + new Vector2(x, rise + y), size, size,
                pAge * (pNear ? 55f : 30f) + pIndex * 33f, a);
        }

        private static void HideAll(Show s)
        {
            UltimateFxHost.Hide(s.Shadow);
            UltimateFxHost.Hide(s.RingOuter);
            UltimateFxHost.Hide(s.RingInner);
            UltimateFxHost.Hide(s.Spot);
            UltimateFxHost.Hide(s.Beam);
            UltimateFxHost.Hide(s.Core);
            UltimateFxHost.Hide(s.Tip);
            for (int i = 0; i < ThornCount; i++) UltimateFxHost.Hide(s.Thorns[i]);
            for (int i = 0; i < InnerCount; i++) UltimateFxHost.Hide(s.PetalIn[i]);
            for (int i = 0; i < OuterCount; i++) UltimateFxHost.Hide(s.PetalOut[i]);
            for (int i = 0; i < MoteNearCount; i++) UltimateFxHost.Hide(s.MotesNear[i]);
            for (int i = 0; i < MoteFarCount; i++) UltimateFxHost.Hide(s.MotesFar[i]);
        }

        private static class Art
        {
            private static Sprite _petal;
            private static Sprite _thorn;
            private static Sprite _beam;
            private static Sprite _core;
            private static Sprite _tip;
            private static Sprite _spot;
            private static Sprite _ringOuter;
            private static Sprite _ringInner;
            private static Sprite _mote;
            private static Sprite _shadow;

            // 带中脉与叶缘暗边的尖椭圆叶瓣
            internal static Sprite Petal
            {
                get
                {
                    if (_petal != null) return _petal;
                    var c = new UltimateCanvas(96, 192);
                    for (int y = 0; y < 192; y++)
                    {
                        float t = y / 191f;
                        float taper = Taper(t);
                        float half = 1.6f + 41f * taper;
                        float cx = Center(t);
                        for (int x = 0; x < 96; x++)
                        {
                            float px = x + 0.5f;
                            float d = Mathf.Abs(px - cx) / half;
                            if (d >= 1f) continue;
                            float inside = 1f - d * d;
                            float a = Mathf.Pow(inside, 0.55f) * 0.74f;
                            a *= Mathf.Clamp01(0.30f + taper * 1.15f);
                            float lit = Mathf.Pow(1f - d, 1.5f);
                            float r = Mathf.Lerp(0.085f, LfR, lit);
                            float g = Mathf.Lerp(0.275f, LfG, lit);
                            float b = Mathf.Lerp(0.155f, LfB, lit);
                            float warm = Mathf.Clamp01((t - 0.42f) * 1.4f) * lit * 0.30f;
                            r += warm * 0.55f;
                            g += warm * 0.16f;
                            b -= warm * 0.06f;
                            if (d > 0.80f)
                            {
                                float rim = Mathf.Clamp01((d - 0.80f) / 0.20f);
                                r = Mathf.Lerp(r, 0.040f, rim * 0.85f);
                                g = Mathf.Lerp(g, 0.185f, rim * 0.85f);
                                b = Mathf.Lerp(b, 0.105f, rim * 0.85f);
                                a *= 1f - rim * 0.12f;
                            }
                            c.Blend(x, y, r, g, b, a);
                            float rib = 1.35f + 1.85f * (1f - t);
                            float dx = Mathf.Abs(px - cx);
                            if (dx < rib)
                            {
                                float ra = (1f - dx / rib) * 0.58f * Mathf.Clamp01(taper * 2.3f);
                                c.Blend(x, y, 0.985f, 0.935f, 0.680f, ra);
                            }
                        }
                    }
                    for (int i = 1; i <= 5; i++)
                    {
                        float t = i / 6.4f;
                        float taper = Taper(t);
                        float half = 1.6f + 41f * taper;
                        float cx = Center(t);
                        float y = t * 191f;
                        c.Line(cx, y - 5f, cx + half * 0.70f, y + 15f, 1f, 0.90f, 0.98f, 0.68f, 0.20f);
                        c.Line(cx, y - 5f, cx - half * 0.70f, y + 15f, 1f, 0.90f, 0.98f, 0.68f, 0.20f);
                    }
                    _petal = c.ToSprite(0.5f, 0.06f);
                    return _petal;
                }
            }

            private static float Taper(float pT)
            {
                return Mathf.Pow(Mathf.Sin(Mathf.PI * Mathf.Pow(pT, 0.72f)), 0.9f);
            }

            private static float Center(float pT)
            {
                return 48f + Mathf.Sin(pT * 2.6f + 0.4f) * 3.4f;
            }

            // 宽底尖顶的三角锥刺，带高光棱边
            internal static Sprite Thorn
            {
                get
                {
                    if (_thorn != null) return _thorn;
                    var c = new UltimateCanvas(72, 144);
                    for (int y = 0; y < 144; y++)
                    {
                        float t = y / 143f;
                        float half = 1.1f + 30.5f * Mathf.Pow(1f - t, 1.65f);
                        float cx = 36f + Mathf.Sin(t * 1.9f) * 4.5f;
                        for (int x = 0; x < 72; x++)
                        {
                            float px = x + 0.5f;
                            float d = Mathf.Abs(px - cx) / half;
                            if (d >= 1f) continue;
                            float shade = Mathf.Pow(1f - d, 0.6f);
                            float r = Mathf.Lerp(DkR * 0.45f, DkR * 1.35f, shade);
                            float g = Mathf.Lerp(DkG * 0.50f, DkG * 1.20f, shade);
                            float b = Mathf.Lerp(DkB * 0.55f, DkB * 1.15f, shade);
                            float litSide = Mathf.Clamp01((cx - px) / half) * shade;
                            r += litSide * 0.085f;
                            g += litSide * 0.225f;
                            b += litSide * 0.100f;
                            float a = (0.86f + 0.14f * shade) * (0.58f + 0.42f * (1f - t));
                            if (d > 0.86f)
                            {
                                float rim = (d - 0.86f) / 0.14f;
                                a *= 1f - rim * 0.55f;
                            }
                            c.Blend(x, y, r, g, b, a);
                        }
                    }
                    c.Line(35f, 8f, 31.5f, 112f, 1.7f, 0.40f, 0.76f, 0.45f, 0.55f);
                    c.Line(33.5f, 12f, 31f, 88f, 1.0f, 0.80f, 0.96f, 0.60f, 0.32f);
                    c.Disc(33f, 132f, 2.2f, 5.0f, 1f, 0.94f, 0.70f, 0.30f);
                    _thorn = c.ToSprite(0.5f, 0.03f);
                    return _thorn;
                }
            }

            // 细柔光柱：外暗边 + 中层生命绿 + 过曝白核
            internal static Sprite Beam
            {
                get
                {
                    if (_beam != null) return _beam;
                    var c = new UltimateCanvas(96, 384);
                    for (int y = 0; y < 384; y++)
                    {
                        float t = y / 383f;
                        float vert = Mathf.Pow(1f - t, 0.85f) * (0.55f + 0.45f * Mathf.Sin(Mathf.Min(1f, t * 6f) * Mathf.PI * 0.5f));
                        float half = 7f + 4.5f * Mathf.Sin(Mathf.Pow(t, 0.8f) * Mathf.PI);
                        for (int x = 0; x < 96; x++)
                        {
                            float dx = Mathf.Abs(x + 0.5f - 48f);
                            float out2 = Mathf.Clamp01(1f - dx / 34f);
                            if (out2 <= 0f) continue;
                            float core = Mathf.Clamp01(1f - dx / (half * 0.55f));
                            float mid = Mathf.Clamp01(1f - dx / (half * 1.75f));
                            c.Blend(x, y, 0.18f, 0.60f, 0.33f, out2 * out2 * 0.20f * vert);
                            if (mid > 0.002f) c.Blend(x, y, LfR, LfG, LfB, mid * mid * 0.34f * vert);
                            if (core > 0.002f) c.Blend(x, y, 1f, 0.98f, 0.85f, core * 0.60f * vert);
                        }
                    }
                    c.Glow(48f, 14f, 38f, 0.50f, 0.94f, 0.62f, 0.50f);
                    _beam = c.ToSprite(0.5f, 0f);
                    return _beam;
                }
            }

            internal static Sprite Core
            {
                get
                {
                    if (_core != null) return _core;
                    var c = new UltimateCanvas(48, 384);
                    for (int y = 0; y < 384; y++)
                    {
                        float t = y / 383f;
                        float vert = Mathf.Pow(1f - t, 0.70f);
                        float half = 6.5f + 3.2f * Mathf.Sin(Mathf.Pow(t, 0.85f) * Mathf.PI);
                        for (int x = 0; x < 48; x++)
                        {
                            float d = Mathf.Abs(x + 0.5f - 24f) / half;
                            if (d >= 1f) continue;
                            float a = Mathf.Pow(1f - d, 2.0f) * 0.92f * vert;
                            c.Blend(x, y, 0.88f, 1f, 0.90f, a);
                        }
                    }
                    _core = c.ToSprite(0.5f, 0f);
                    return _core;
                }
            }

            internal static Sprite Tip
            {
                get
                {
                    if (_tip != null) return _tip;
                    var c = new UltimateCanvas(64, 64);
                    c.Glow(32f, 32f, 30f, GdR, GdG, GdB, 0.55f);
                    c.Glow(32f, 32f, 16f, 1f, 0.96f, 0.78f, 0.85f);
                    c.Disc(32f, 32f, 4.0f, 4.0f, 1f, 1f, 0.94f, 0.95f);
                    c.Line(32f, 10f, 32f, 54f, 1.4f, GdR, GdG, GdB, 0.45f);
                    c.Line(10f, 32f, 54f, 32f, 1.4f, GdR, GdG, GdB, 0.45f);
                    _tip = c.ToSprite(0.5f, 0.5f);
                    return _tip;
                }
            }

            // 贴地光斑（放的时候压扁成椭圆）
            internal static Sprite Spot
            {
                get
                {
                    if (_spot != null) return _spot;
                    var c = new UltimateCanvas(256, 256);
                    c.Glow(128f, 128f, 126f, 0.22f, 0.66f, 0.36f, 0.55f);
                    c.Glow(128f, 128f, 84f, LfR, LfG, LfB, 0.50f);
                    c.Ring(128f, 128f, 102f, 6f, LfR, LfG, LfB, 0.85f);
                    c.Ring(128f, 128f, 92f, 2f, GdR, GdG, GdB, 0.40f);
                    c.Disc(128f, 128f, 42f, 42f, GdR, GdG, GdB, 0.55f);
                    c.Glow(128f, 128f, 46f, 1f, 0.96f, 0.74f, 0.55f);
                    c.Disc(128f, 128f, 12f, 12f, 1f, 1f, 0.92f, 0.90f);
                    _spot = c.ToSprite(0.5f, 0.5f);
                    return _spot;
                }
            }

            // 领域法阵外环：环间 12 段符文刻痕
            internal static Sprite RingOuter
            {
                get
                {
                    if (_ringOuter != null) return _ringOuter;
                    var c = new UltimateCanvas(256, 256);
                    c.Ring(128f, 128f, 106f, 7f, LfR, LfG, LfB, 0.90f);
                    c.Ring(128f, 128f, 95f, 2.2f, 0.62f, 1f, 0.76f, 0.55f);
                    c.Glow(128f, 128f, 120f, 0.26f, 0.70f, 0.40f, 0.22f);
                    for (int i = 0; i < 12; i++)
                    {
                        float a = i * 30f * Mathf.Deg2Rad;
                        float ca = Mathf.Cos(a);
                        float sa = Mathf.Sin(a);
                        float r0 = 78f;
                        float r1 = i % 3 == 0 ? 88f : 84f;
                        c.Line(128f + ca * r0, 128f + sa * r0,
                            128f + ca * r1, 128f + sa * r1, 3.2f, 0.74f, 1f, 0.80f, 0.85f);
                    }
                    for (int q = 0; q < 4; q++)
                    {
                        c.Arc(128f, 128f, 112f, 3f, q * 90f + 8f, 26f, GdR, GdG, GdB, 0.65f);
                    }
                    _ringOuter = c.ToSprite(0.5f, 0.5f);
                    return _ringOuter;
                }
            }

            // 领域法阵内环：细环 + 12 颗符文点
            internal static Sprite RingInner
            {
                get
                {
                    if (_ringInner != null) return _ringInner;
                    var c = new UltimateCanvas(256, 256);
                    c.Ring(128f, 128f, 72f, 3.4f, 0.80f, 1f, 0.82f, 0.85f);
                    c.Ring(128f, 128f, 60f, 1.6f, LfR, LfG, LfB, 0.55f);
                    for (int i = 0; i < 12; i++)
                    {
                        float a = (i * 30f + 15f) * Mathf.Deg2Rad;
                        float rr = i % 2 == 0 ? 72f : 64f;
                        c.Disc(128f + Mathf.Cos(a) * rr, 128f + Mathf.Sin(a) * rr,
                            i % 2 == 0 ? 4.2f : 2.8f, i % 2 == 0 ? 4.2f : 2.8f,
                            0.92f, 1f, 0.86f, 0.80f);
                    }
                    _ringInner = c.ToSprite(0.5f, 0.5f);
                    return _ringInner;
                }
            }

            internal static Sprite Mote
            {
                get
                {
                    if (_mote != null) return _mote;
                    var c = new UltimateCanvas(32, 32);
                    c.Glow(16f, 16f, 15f, 0.48f, 0.94f, 0.60f, 0.90f);
                    c.Glow(16f, 16f, 7f, 0.90f, 1f, 0.86f, 0.85f);
                    c.Disc(16f, 16f, 2.8f, 2.8f, 1f, 1f, 0.94f, 0.95f);
                    c.Line(9f, 16f, 23f, 16f, 1f, GdR, GdG, GdB, 0.35f);
                    _mote = c.ToSprite(0.5f, 0.5f);
                    return _mote;
                }
            }

            internal static Sprite Shadow
            {
                get
                {
                    if (_shadow != null) return _shadow;
                    var c = new UltimateCanvas(128, 128);
                    c.Glow(64f, 64f, 62f, 0.035f, 0.085f, 0.050f, 0.90f);
                    c.Glow(64f, 64f, 40f, 0.030f, 0.070f, 0.042f, 0.85f);
                    _shadow = c.ToSprite(0.5f, 0.5f);
                    return _shadow;
                }
            }

            internal static void Clear()
            {
                _petal = null;
                _thorn = null;
                _beam = null;
                _core = null;
                _tip = null;
                _spot = null;
                _ringOuter = null;
                _ringInner = null;
                _mote = null;
                _shadow = null;
            }
        }
    }
}
