using System.Collections.Generic;
using UnityEngine;

namespace Code.Combat.Fx
{
    public static class HolyJudgmentFx
    {
        private const float Duration = 1.25f;
        private const int MoteCount = 14;

        private sealed class Show
        {
            public Vector2 Pos;
            public float Age;
            public float Scale;
            public GameObject Root;
            public SpriteRenderer Beam;
            public SpriteRenderer Core;
            public SpriteRenderer Cloud;
            public SpriteRenderer RingA;
            public SpriteRenderer RingB;
            public SpriteRenderer[] Motes;
            public Vector2[] MoteSeed;
        }

        private static readonly List<Show> _shows = new List<Show>(2);

        public static void Play(Vector2 pPos, Color pColor, int pTier)
        {
            var show = new Show
            {
                Pos = pPos,
                Age = 0f,
                Scale = pTier >= 11 ? 1.16f : 1f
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
            var go = UltimateFxHost.NewGroup("GeneHolyJudgment");
            pShow.Root = go;

            pShow.Beam = UltimateFxHost.Add(go, "beam", UltimateFxHost.OrderFront);
            pShow.Beam.sprite = Art.Beam;

            pShow.Core = UltimateFxHost.Add(go, "core", UltimateFxHost.OrderTop);
            pShow.Core.sprite = Art.Core;

            pShow.Cloud = UltimateFxHost.Add(go, "cloud", UltimateFxHost.OrderMid);
            pShow.Cloud.sprite = Art.Cloud;

            pShow.RingA = UltimateFxHost.Add(go, "ringA", UltimateFxHost.OrderGround);
            pShow.RingA.sprite = Art.Ring;

            pShow.RingB = UltimateFxHost.Add(go, "ringB", UltimateFxHost.OrderGround);
            pShow.RingB.sprite = Art.Ring;

            pShow.Motes = new SpriteRenderer[MoteCount];
            pShow.MoteSeed = new Vector2[MoteCount];
            for (int i = 0; i < MoteCount; i++)
            {
                pShow.Motes[i] = UltimateFxHost.Add(go, "mote" + i, UltimateFxHost.OrderNear);
                pShow.Motes[i].sprite = Art.Mote;
                float u = UltimateFxHost.Hash01(i * 37 + 11);
                float v = UltimateFxHost.Hash01(i * 71 + 29);
                pShow.MoteSeed[i] = new Vector2(u * 2f - 1f, 0.35f + v * 0.9f);
            }
            return true;
        }

        private static void Place(Show pShow)
        {
            float age = pShow.Age;
            float k = pShow.Scale;
            Vector2 pos = pShow.Pos;

            float strike = UltimateFxHost.Smooth(Mathf.InverseLerp(0.10f, 0.34f, age));
            float fade = 1f - UltimateFxHost.Smooth(Mathf.InverseLerp(0.92f, Duration, age));
            float thin = UltimateFxHost.Smooth(Mathf.InverseLerp(0.94f, Duration, age));

            float beamW = Mathf.Lerp(0.22f, 3.35f, strike) * (1f - thin * 0.78f) * k;
            float beamH = 15f * k;
            float beamA = fade * (0.35f + 0.65f * strike);
            if (beamA <= 0.004f)
            {
                UltimateFxHost.Hide(pShow.Beam);
                UltimateFxHost.Hide(pShow.Core);
                UltimateFxHost.Hide(pShow.Cloud);
                UltimateFxHost.Hide(pShow.RingA);
                UltimateFxHost.Hide(pShow.RingB);
                for (int i = 0; i < MoteCount; i++) UltimateFxHost.Hide(pShow.Motes[i]);
                return;
            }

            UltimateFxHost.Place(pShow.Beam, pos, beamW, beamH, 0f, beamA * 0.85f);
            UltimateFxHost.Place(pShow.Core, pos + new Vector2(0f, beamH * 0.5f),
                beamW * 0.24f, beamH, 0f, beamA);
            UltimateFxHost.Place(pShow.Cloud, pos + new Vector2(0f, beamH - 0.5f * k),
                7.5f * k * (0.55f + 0.45f * strike), 2.2f * k, 0f, beamA * 0.55f);

            float ringT = UltimateFxHost.EaseOut(Mathf.InverseLerp(0.58f, 1.02f, age));
            float ringA = fade * (1f - ringT) * 0.95f;
            float ringR = Mathf.Lerp(1.2f, 10.5f, ringT) * k;
            UltimateFxHost.Place(pShow.RingA, pos, ringR * 2f, ringR * 0.52f, 0f, ringA);
            float ringT2 = UltimateFxHost.EaseOut(Mathf.InverseLerp(0.66f, 1.12f, age));
            float ringA2 = fade * (1f - ringT2) * 0.7f;
            float ringR2 = Mathf.Lerp(0.8f, 7.2f, ringT2) * k;
            UltimateFxHost.Place(pShow.RingB, pos, ringR2 * 2f, ringR2 * 0.46f, 0f, ringA2);

            for (int i = 0; i < MoteCount; i++)
            {
                float delay = 0.16f * UltimateFxHost.Hash01(i * 53 + 7);
                float life = Mathf.Clamp01((age - delay) / Mathf.Max(0.001f, Duration - delay));
                if (life <= 0f)
                {
                    UltimateFxHost.Hide(pShow.Motes[i]);
                    continue;
                }
                Vector2 seed = pShow.MoteSeed[i];
                float rise = 1.2f + life * (5.2f + seed.y * 2.4f);
                float drift = seed.x * (0.5f + life * 1.9f);
                float wob = Mathf.Sin(age * 7.1f + i * 1.7f) * 0.22f;
                float moteA = (1f - life) * fade;
                float size = (0.16f + 0.1f * UltimateFxHost.Hash01(i * 13 + 3)) * k;
                UltimateFxHost.Place(pShow.Motes[i],
                    pos + new Vector2(drift + wob, rise), size, size * 1.7f,
                    age * 60f + i * 24f, moteA);
            }
        }

        private static class Art
        {
            private static Sprite _beam;
            private static Sprite _core;
            private static Sprite _cloud;
            private static Sprite _ring;
            private static Sprite _mote;

            internal static Sprite Beam
            {
                get
                {
                    if (_beam != null) return _beam;
                    var c = new UltimateCanvas(128, 512);
                    for (int y = 0; y < 512; y++)
                    {
                        float t = y / 511f;
                        float body = Mathf.Sin(t * Mathf.PI) * 0.55f + 0.45f;
                        float half = 26f + 22f * Mathf.Sin(t * Mathf.PI);
                        for (int x = 0; x < 128; x++)
                        {
                            float dx = Mathf.Abs(x + 0.5f - 64f);
                            if (dx > half) continue;
                            float core = Mathf.Clamp01(1f - dx / (half * 0.34f));
                            float outer = Mathf.Clamp01(1f - dx / half);
                            c.Blend(x, y,
                                1f, 0.78f + 0.2f * core, 0.34f + 0.62f * core,
                                (outer * 0.42f + core * 0.55f) * body);
                        }
                    }
                    c.Glow(64f, 250f, 112f, 1f, 0.92f, 0.62f, 0.34f);
                    _beam = c.ToSprite(0.5f, 0f);
                    return _beam;
                }
            }

            internal static Sprite Core
            {
                get
                {
                    if (_core != null) return _core;
                    var c = new UltimateCanvas(48, 512);
                    for (int y = 0; y < 512; y++)
                    {
                        float t = y / 511f;
                        float body = Mathf.Sin(t * Mathf.PI);
                        for (int x = 0; x < 48; x++)
                        {
                            float dx = Mathf.Abs(x + 0.5f - 24f) / 24f;
                            float a = Mathf.Clamp01(1f - dx) * body;
                            c.Blend(x, y, 1f, 1f, 1f, a * a * 0.95f);
                        }
                    }
                    _core = c.ToSprite(0.5f, 0f);
                    return _core;
                }
            }

            internal static Sprite Cloud
            {
                get
                {
                    if (_cloud != null) return _cloud;
                    var c = new UltimateCanvas(256, 96);
                    c.Disc(128f, 74f, 118f, 20f, 0.16f, 0.14f, 0.12f, 0.72f);
                    for (int i = 0; i < 18; i++)
                    {
                        float u = UltimateFxHost.Hash01(i * 19 + 5);
                        float x = 20f + u * 216f;
                        float r = 8f + UltimateFxHost.Hash01(i * 31 + 9) * 15f;
                        c.Glow(x, 66f + (u - 0.5f) * 12f, r, 0.22f, 0.19f, 0.16f, 0.5f);
                    }
                    c.Ring(128f, 62f, 96f, 5f, 1f, 0.88f, 0.55f, 0.7f);
                    _cloud = c.ToSprite(0.5f, 0.5f);
                    return _cloud;
                }
            }

            internal static Sprite Ring
            {
                get
                {
                    if (_ring != null) return _ring;
                    var c = new UltimateCanvas(256, 256);
                    c.Ring(128f, 128f, 104f, 7f, 1f, 0.82f, 0.42f, 0.95f);
                    c.Ring(128f, 128f, 96f, 2.4f, 1f, 0.95f, 0.72f, 0.7f);
                    c.Glow(128f, 128f, 120f, 1f, 0.74f, 0.36f, 0.16f);
                    _ring = c.ToSprite(0.5f, 0.5f);
                    return _ring;
                }
            }

            internal static Sprite Mote
            {
                get
                {
                    if (_mote != null) return _mote;
                    var c = new UltimateCanvas(32, 64);
                    c.Glow(16f, 32f, 14f, 1f, 0.94f, 0.72f, 0.85f);
                    c.Disc(16f, 32f, 4.2f, 11f, 1f, 1f, 1f, 0.95f);
                    c.Line(16f, 14f, 16f, 50f, 1.6f, 1f, 0.9f, 0.6f, 0.5f);
                    _mote = c.ToSprite(0.5f, 0.5f);
                    return _mote;
                }
            }

            internal static void Clear()
            {
                _beam = null;
                _core = null;
                _cloud = null;
                _ring = null;
                _mote = null;
            }
        }
    }
}
