using System.Collections.Generic;
using UnityEngine;

namespace Code.Combat.Fx
{
    public static class ElementDoomFx
    {
        private const float Duration = 1.5f;
        private const int OrbCount = 4;
        private const int TrailCount = 4;
        private const int ShardCount = 24;
        private const int MoteCount = 16;

        // 火 #FF7A2F / 冰 #7FE3FF / 雷 #B388FF / 土 #D8A45C
        private static readonly Color Fire = new Color(1f, 0.478f, 0.184f, 1f);
        private static readonly Color Ice = new Color(0.498f, 0.890f, 1f, 1f);
        private static readonly Color Thunder = new Color(0.702f, 0.533f, 1f, 1f);
        private static readonly Color Earth = new Color(0.847f, 0.643f, 0.361f, 1f);
        private static readonly Color[] Elem = { Fire, Ice, Thunder, Earth };
        // 余韵上浮顺序：火 → 雷 → 冰 → 土
        private static readonly int[] RiseOrder = { 0, 2, 1, 3 };

        private sealed class Show
        {
            public Vector2 Pos;
            public float Age;
            public float Scale;
            public GameObject Root;
            public SpriteRenderer Shadow;
            public SpriteRenderer RingOuter;
            public SpriteRenderer RingInner;
            public SpriteRenderer Spiral;
            public SpriteRenderer CollapseLine;
            public SpriteRenderer CollapseCore;
            public SpriteRenderer BeamEdge;
            public SpriteRenderer BeamCore;
            public SpriteRenderer BeamTip;
            public SpriteRenderer Flash;
            public SpriteRenderer[] Orb;
            public SpriteRenderer[] Trail;
            public SpriteRenderer[] BeamSeg;
            public SpriteRenderer[] Shard;
            public Vector3[] ShardSeed;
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
            var go = UltimateFxHost.NewGroup("GeneElementDoom");
            pShow.Root = go;

            pShow.Shadow = UltimateFxHost.Add(go, "shadow", UltimateFxHost.OrderShadow);
            pShow.Shadow.sprite = Art.Shadow;

            pShow.RingOuter = UltimateFxHost.Add(go, "ringOuter", UltimateFxHost.OrderGround);
            pShow.RingOuter.sprite = Art.RingFour;

            pShow.RingInner = UltimateFxHost.Add(go, "ringInner", UltimateFxHost.OrderGround);
            pShow.RingInner.sprite = Art.RingSolo;
            pShow.RingInner.color = new Color(0.76f, 0.92f, 1f, 1f);

            pShow.Spiral = UltimateFxHost.Add(go, "spiral", UltimateFxHost.OrderMid);
            pShow.Spiral.sprite = Art.Spiral;

            pShow.Orb = new SpriteRenderer[OrbCount];
            pShow.Trail = new SpriteRenderer[OrbCount * TrailCount];
            for (int i = 0; i < OrbCount; i++)
            {
                pShow.Orb[i] = UltimateFxHost.Add(go, "orb" + i, UltimateFxHost.OrderNear);
                pShow.Orb[i].sprite = Art.Orb;
            }
            for (int i = 0; i < pShow.Trail.Length; i++)
            {
                pShow.Trail[i] = UltimateFxHost.Add(go, "trail" + i, UltimateFxHost.OrderMid);
                pShow.Trail[i].sprite = Art.Trail;
            }

            pShow.CollapseLine = UltimateFxHost.Add(go, "cLine", UltimateFxHost.OrderTop);
            pShow.CollapseLine.sprite = Art.Needle;
            pShow.CollapseCore = UltimateFxHost.Add(go, "cCore", UltimateFxHost.OrderTop);
            pShow.CollapseCore.sprite = Art.Star;

            pShow.BeamEdge = UltimateFxHost.Add(go, "bEdge", UltimateFxHost.OrderNear);
            pShow.BeamEdge.sprite = Art.BeamGlow;
            pShow.BeamEdge.color = new Color(0.05f, 0.04f, 0.09f, 1f);

            pShow.BeamSeg = new SpriteRenderer[4];
            for (int i = 0; i < 4; i++)
            {
                pShow.BeamSeg[i] = UltimateFxHost.Add(go, "bSeg" + i, UltimateFxHost.OrderFront);
                pShow.BeamSeg[i].sprite = Art.BeamGlow;
                pShow.BeamSeg[i].color = Elem[i];
            }

            pShow.BeamCore = UltimateFxHost.Add(go, "bCore", UltimateFxHost.OrderTop);
            pShow.BeamCore.sprite = Art.BeamCore;

            pShow.BeamTip = UltimateFxHost.Add(go, "bTip", UltimateFxHost.OrderTop);
            pShow.BeamTip.sprite = Art.Star;
            pShow.Flash = UltimateFxHost.Add(go, "flash", UltimateFxHost.OrderTop);
            pShow.Flash.sprite = Art.Star;

            pShow.Shard = new SpriteRenderer[ShardCount];
            pShow.ShardSeed = new Vector3[ShardCount];
            for (int i = 0; i < ShardCount; i++)
            {
                int type = i / 6;
                float depth = UltimateFxHost.Hash01(i * 29 + 7);
                bool near = depth > 0.5f;
                pShow.Shard[i] = UltimateFxHost.Add(go, "shard" + i,
                    near ? UltimateFxHost.OrderTop : UltimateFxHost.OrderFront);
                pShow.Shard[i].sprite = Art.Shard(type);
                float dim = 0.68f + 0.32f * depth;
                pShow.Shard[i].color = new Color(dim, dim, dim, 1f);
                pShow.ShardSeed[i] = new Vector3(
                    UltimateFxHost.Hash01(i * 47 + 13) * 2f - 1f,
                    depth,
                    UltimateFxHost.Hash01(i * 61 + 19) * 360f);
            }

            pShow.Mote = new SpriteRenderer[MoteCount];
            pShow.MoteSeed = new Vector2[MoteCount];
            for (int i = 0; i < MoteCount; i++)
            {
                int elem = i / 4;
                float depth = UltimateFxHost.Hash01(i * 41 + 23);
                pShow.Mote[i] = UltimateFxHost.Add(go, "mote" + i,
                    depth > 0.5f ? UltimateFxHost.OrderTop : UltimateFxHost.OrderFront);
                pShow.Mote[i].sprite = Art.Mote;
                Color col = Elem[elem];
                float dim = 0.7f + 0.3f * depth;
                pShow.Mote[i].color = new Color(col.r * dim, col.g * dim, col.b * dim, 1f);
                pShow.MoteSeed[i] = new Vector2(
                    UltimateFxHost.Hash01(i * 53 + 17) * 2f - 1f, depth);
            }
            return true;
        }

        private static void Place(Show pShow)
        {
            float age = pShow.Age;
            float k = pShow.Scale;
            Vector2 pos = pShow.Pos;

            float appear = UltimateFxHost.Smooth(Mathf.InverseLerp(0f, 0.08f, age));
            float endFade = 1f - UltimateFxHost.Smooth(Mathf.InverseLerp(1.32f, Duration, age));
            float collapseT = UltimateFxHost.Smooth(Mathf.InverseLerp(0.225f, 0.585f, age));
            float orbFade = 1f - UltimateFxHost.Smooth(Mathf.InverseLerp(0.40f, 0.60f, age));
            float beamGrow = UltimateFxHost.EaseOut(Mathf.InverseLerp(0.60f, 0.70f, age));
            float beamFade = 1f - UltimateFxHost.Smooth(Mathf.InverseLerp(1.16f, 1.30f, age));
            float headY = 16f * k * beamGrow;

            // ── 地面层：投影 + 四色环 + 反向内环 ──
            float groundT = UltimateFxHost.EaseOut(Mathf.InverseLerp(0f, 0.5f, age));
            float groundA = (0.5f + 0.5f * groundT) * endFade;
            float ringR = Mathf.Lerp(1.9f, 4.5f, UltimateFxHost.Smooth(Mathf.InverseLerp(0f, 1f, age))) * k;
            UltimateFxHost.Place(pShow.Shadow, pos + new Vector2(0f, -0.04f * k),
                3.7f * k, 1.3f * k, 0f, 0.42f * groundA);
            UltimateFxHost.Place(pShow.RingOuter, pos, ringR * 2f, ringR * 0.84f,
                age * 66f, groundA * 0.92f);
            float ringR2 = Mathf.Lerp(1.25f, 3.15f,
                UltimateFxHost.Smooth(Mathf.InverseLerp(0.05f, 1.05f, age))) * k;
            UltimateFxHost.Place(pShow.RingInner, pos, ringR2 * 2f, ringR2 * 0.8f,
                -age * 112f, groundA * 0.5f);

            // ── 起手段：四球公转 + 每球 4 段拖尾 ──
            float orbR = Mathf.Lerp(1.6f, 0.04f, collapseT) * k;
            float spin = 120f * age + 620f * collapseT * collapseT;
            float pulse = 0.86f + 0.14f * UltimateFxHost.Pulse(age, 4.5f);
            float orbA = appear * orbFade;
            for (int i = 0; i < OrbCount; i++)
            {
                Color col = Elem[i];
                float ang = (46f + i * 90f + spin) * Mathf.Deg2Rad;
                float ca = Mathf.Cos(ang);
                float sa = Mathf.Sin(ang);
                float front = 0.5f + 0.5f * sa;
                float dim = 0.6f + 0.4f * front;
                Vector2 op = pos + new Vector2(ca * orbR, sa * orbR * 0.72f);

                pShow.Orb[i].color = new Color(col.r * dim, col.g * dim, col.b * dim, 1f);
                pShow.Orb[i].sortingOrder = sa < 0f
                    ? UltimateFxHost.OrderMid : UltimateFxHost.OrderNear;
                float osize = (0.58f + 0.24f * front) * (1f - 0.42f * collapseT) * k;
                UltimateFxHost.Place(pShow.Orb[i], op, osize, osize, 0f, orbA * pulse);

                for (int j = 0; j < TrailCount; j++)
                {
                    int idx = i * TrailCount + j;
                    float lag = (j + 1) * 21f + 4f;
                    float ta2 = ang - lag * Mathf.Deg2Rad;
                    Vector2 tp = pos + new Vector2(
                        Mathf.Cos(ta2) * orbR, Mathf.Sin(ta2) * orbR * 0.72f);
                    float len = Mathf.Max(0.05f, orbR * (0.52f - 0.085f * j));
                    pShow.Trail[idx].color = new Color(col.r * dim, col.g * dim, col.b * dim, 1f);
                    UltimateFxHost.Place(pShow.Trail[idx], tp, len,
                        (0.19f - 0.028f * j) * k,
                        ta2 * Mathf.Rad2Deg - 90f,
                        orbA * (0.55f - 0.11f * j) * pulse);
                }
            }

            // ── 坍缩段：白热细线 + 中心核 + 四色螺旋 ──
            float colA = UltimateFxHost.Smooth(Mathf.InverseLerp(0.30f, 0.50f, age))
                * (1f - UltimateFxHost.Smooth(Mathf.InverseLerp(0.58f, 0.67f, age)));
            if (colA > 0.002f)
            {
                float lineH = Mathf.Lerp(1.4f, 3.6f, collapseT) * k;
                UltimateFxHost.Place(pShow.CollapseLine, pos,
                    (0.16f + 0.12f * collapseT) * k, lineH, 0f, colA);
                float cs = (0.9f + 1.5f * collapseT) * k;
                UltimateFxHost.Place(pShow.CollapseCore, pos, cs, cs, age * 240f, colA * 0.85f);
            }
            else
            {
                UltimateFxHost.Hide(pShow.CollapseLine);
                UltimateFxHost.Hide(pShow.CollapseCore);
            }

            float spT = Mathf.InverseLerp(0.235f, 0.60f, age);
            float spA = UltimateFxHost.Smooth(spT)
                * (1f - UltimateFxHost.Smooth(Mathf.InverseLerp(0.55f, 0.63f, age)));
            if (spA > 0.002f)
            {
                float spSize = (1.6f + 3.4f * UltimateFxHost.EaseOut(spT)) * k;
                UltimateFxHost.Place(pShow.Spiral, pos, spSize, spSize,
                    -age * 200f, spA * 0.88f);
            }
            else UltimateFxHost.Hide(pShow.Spiral);

            // ── 释放段：暗边 + 四色外发光 + 白核三层光束 ──
            if (beamFade > 0.002f && beamGrow > 0.002f)
            {
                float beamW = (2.15f + 0.24f * UltimateFxHost.Pulse(age, 6f)) * k;
                UltimateFxHost.Place(pShow.BeamEdge, pos, beamW + 0.85f * k, headY,
                    0f, beamFade * 0.6f);

                float segH = headY * 0.30f;
                for (int i = 0; i < 4; i++)
                {
                    UltimateFxHost.Place(pShow.BeamSeg[i],
                        pos + new Vector2(0f, headY * i * 0.233f),
                        beamW, segH, 0f, beamFade * 0.66f);
                }

                UltimateFxHost.Place(pShow.BeamCore, pos,
                    (0.26f + 0.05f * UltimateFxHost.Pulse(age, 7f)) * k, headY,
                    0f, beamFade * 0.95f);

                float tipA = beamFade
                    * (1f - UltimateFxHost.Smooth(Mathf.InverseLerp(0.55f, 1f, beamGrow))) * 0.9f;
                float tipS = (0.9f + 0.6f * UltimateFxHost.Pulse(age, 9f)) * k;
                UltimateFxHost.Place(pShow.BeamTip, pos + new Vector2(0f, headY),
                    tipS, tipS, age * 280f, tipA);
            }
            else
            {
                UltimateFxHost.Hide(pShow.BeamEdge);
                UltimateFxHost.Hide(pShow.BeamCore);
                UltimateFxHost.Hide(pShow.BeamTip);
                for (int i = 0; i < 4; i++) UltimateFxHost.Hide(pShow.BeamSeg[i]);
            }

            // ── 释放瞬间的掌心白闪 ──
            float flashT = Mathf.InverseLerp(0.575f, 0.75f, age);
            if (flashT > 0f && flashT < 1f)
            {
                float fs = (1.2f + 2.8f * flashT) * k;
                UltimateFxHost.Place(pShow.Flash, pos, fs, fs, flashT * 140f,
                    Mathf.Sin(flashT * Mathf.PI) * 0.95f);
            }
            else UltimateFxHost.Hide(pShow.Flash);

            // ── 沿途四种碎片：火尖片/冰菱形/雷折线/土方块 ──
            for (int i = 0; i < ShardCount; i++)
            {
                int type = i / 6;
                int sub = i % 6;
                Vector3 seed = pShow.ShardSeed[i];
                float depth = seed.y;
                float spawn = 0.625f + type * 0.10f + sub * 0.021f
                    + UltimateFxHost.Hash01(i * 17 + 3) * 0.025f;
                float life = (age - spawn) / 0.30f;
                if (life <= 0f || life >= 1f)
                {
                    UltimateFxHost.Hide(pShow.Shard[i]);
                    continue;
                }
                float outT = UltimateFxHost.EaseOut(life);
                float vy;
                float drop = 0f;
                if (type == 0) vy = 1.9f + 1.4f * depth;
                else if (type == 1) vy = 0.5f * depth;
                else if (type == 2) vy = 1.2f + 0.6f * depth;
                else { vy = -0.4f; drop = -2.4f * life * life; }

                Vector2 origin = pos + new Vector2(0f,
                    headY * (0.14f + 0.62f * (type / 3f) + 0.045f * sub));
                Vector2 p = origin
                    + new Vector2(seed.x * (1.9f + 2.6f * depth) * outT, vy * life)
                    + new Vector2(0f, drop);
                float size = (0.36f + 0.42f * depth) * k
                    * (0.7f + 0.55f * outT) * (1f - 0.55f * life * life);
                float a = (1f - life) * (1f - life) * 0.98f;
                if (type == 2) a *= 0.55f + 0.45f * Mathf.Abs(Mathf.Sin(life * 24f));
                float rot = seed.z + age * (110f + 260f * depth) * (type == 3 ? 0.25f : 1f);
                UltimateFxHost.Place(pShow.Shard[i], p, size, size, rot, a);
            }

            // ── 余韵段：断成四色粒子，火→雷→冰→土 依次上浮 ──
            for (int i = 0; i < MoteCount; i++)
            {
                int elem = i / 4;
                int sub = i % 4;
                int seq = RiseOrder[elem];
                Vector2 seed = pShow.MoteSeed[i];
                float t0 = 1.10f + seq * 0.052f + sub * 0.011f;
                float life = (age - t0) / 0.30f;
                if (life <= 0f || life >= 1f)
                {
                    UltimateFxHost.Hide(pShow.Mote[i]);
                    continue;
                }
                float rise = 0.8f + life * (3.2f + 2.4f * seed.y);
                Vector2 p = pos + new Vector2(seed.x * (0.4f + 1.5f * life), rise);
                float size = (0.13f + 0.11f * seed.y) * k * (1f - 0.35f * life);
                float a = (1f - UltimateFxHost.Smooth(life)) * 0.9f * endFade;
                UltimateFxHost.Place(pShow.Mote[i], p, size, size * 1.8f,
                    life * 120f + i * 19f, a);
            }
        }

        private static class Art
        {
            private static Sprite _orb;
            private static Sprite _trail;
            private static Sprite _spiral;
            private static Sprite _needle;
            private static Sprite _star;
            private static Sprite _ringFour;
            private static Sprite _ringSolo;
            private static Sprite _shadow;
            private static Sprite _beamGlow;
            private static Sprite _beamCore;
            private static Sprite _mote;
            private static Sprite _fireShard;
            private static Sprite _iceShard;
            private static Sprite _boltShard;
            private static Sprite _earthShard;

            internal static Sprite Orb
            {
                get
                {
                    if (_orb != null) return _orb;
                    var c = new UltimateCanvas(96, 96);
                    c.Shade(48f, 48f, 40f, 40f, 1f, 0.16f, 0.95f);
                    c.Glow(35f, 63f, 27f, 1f, 1f, 1f, 0.9f);
                    c.Glow(57f, 33f, 16f, 1f, 1f, 1f, 0.2f);
                    c.Ring(48f, 48f, 39f, 3.2f, 0.05f, 0.04f, 0.09f, 0.6f);
                    c.Ring(48f, 48f, 35.5f, 1.2f, 1f, 1f, 1f, 0.14f);
                    _orb = c.ToSprite(0.5f, 0.5f);
                    return _orb;
                }
            }

            internal static Sprite Trail
            {
                get
                {
                    if (_trail != null) return _trail;
                    var c = new UltimateCanvas(128, 24);
                    for (int i = 0; i < 20; i++)
                    {
                        float t = i / 19f;
                        float w = 7f * (1f - t) + 0.7f;
                        float x0 = 5f + 116f * t;
                        float x1 = 5f + 116f * Mathf.Min(1f, t + 0.07f);
                        c.Line(x0, 12f, x1, 12f, w, 1f, 1f, 1f, (1f - t) * 0.85f + 0.1f);
                    }
                    c.Glow(16f, 12f, 11f, 1f, 1f, 1f, 0.35f);
                    _trail = c.ToSprite(0f, 0.5f);
                    return _trail;
                }
            }

            internal static Sprite Spiral
            {
                get
                {
                    if (_spiral != null) return _spiral;
                    var c = new UltimateCanvas(256, 256);
                    for (int a = 0; a < 4; a++)
                    {
                        Color col = Elem[a];
                        float prevX = 0f;
                        float prevY = 0f;
                        for (int i = 0; i <= 22; i++)
                        {
                            float t = i / 22f;
                            float ang = (a * 90f + 18f + t * 300f) * Mathf.Deg2Rad;
                            float r = 16f + 100f * t;
                            float x = 128f + Mathf.Cos(ang) * r;
                            float y = 128f + Mathf.Sin(ang) * r;
                            if (i > 0)
                            {
                                c.Line(prevX, prevY, x, y, 3.4f * (1f - 0.45f * t),
                                    col.r, col.g, col.b, 0.85f);
                            }
                            if (i == 22)
                            {
                                c.Glow(x, y, 13f + 6f * t, col.r, col.g, col.b, 0.55f);
                            }
                            prevX = x;
                            prevY = y;
                        }
                    }
                    c.Glow(128f, 128f, 30f, 1f, 1f, 1f, 0.65f);
                    _spiral = c.ToSprite(0.5f, 0.5f);
                    return _spiral;
                }
            }

            internal static Sprite Needle
            {
                get
                {
                    if (_needle != null) return _needle;
                    var c = new UltimateCanvas(32, 256);
                    for (int y = 0; y < 256; y++)
                    {
                        float t = y / 255f;
                        float body = Mathf.Pow(Mathf.Sin(t * Mathf.PI), 0.7f);
                        float half = 3.2f + 2.6f * Mathf.Sin(t * Mathf.PI);
                        for (int x = 0; x < 32; x++)
                        {
                            float dx = Mathf.Abs(x + 0.5f - 16f);
                            if (dx > half) continue;
                            float a = 1f - dx / half;
                            c.Blend(x, y, 1f, 1f, 1f, a * a * body);
                        }
                    }
                    _needle = c.ToSprite(0.5f, 0.5f);
                    return _needle;
                }
            }

            internal static Sprite Star
            {
                get
                {
                    if (_star != null) return _star;
                    var c = new UltimateCanvas(128, 128);
                    c.Glow(64f, 64f, 60f, 1f, 1f, 1f, 0.9f);
                    c.Star(64f, 64f, 54f, 4, 8f, 1f, 1f, 1f, 0.85f);
                    c.Disc(64f, 64f, 7f, 7f, 1f, 1f, 1f, 1f);
                    _star = c.ToSprite(0.5f, 0.5f);
                    return _star;
                }
            }

            internal static Sprite RingFour
            {
                get
                {
                    if (_ringFour != null) return _ringFour;
                    var c = new UltimateCanvas(256, 256);
                    for (int a = 0; a < 4; a++)
                    {
                        Color col = Elem[a];
                        float start = a * 90f + 6f;
                        c.Arc(128f, 128f, 102f, 9f, start, 72f,
                            col.r, col.g, col.b, 0.95f);
                        c.Arc(128f, 128f, 111f, 2.6f, start + 4f, 64f,
                            col.r, col.g, col.b, 0.55f);
                    }
                    c.Ring(128f, 128f, 88f, 2f, 1f, 1f, 1f, 0.14f);
                    _ringFour = c.ToSprite(0.5f, 0.5f);
                    return _ringFour;
                }
            }

            internal static Sprite RingSolo
            {
                get
                {
                    if (_ringSolo != null) return _ringSolo;
                    var c = new UltimateCanvas(256, 256);
                    c.Ring(128f, 128f, 104f, 5f, 1f, 1f, 1f, 0.9f);
                    for (int i = 0; i < 12; i++)
                    {
                        c.Arc(128f, 128f, 96f, 2f, i * 30f, 14f, 1f, 1f, 1f, 0.5f);
                    }
                    _ringSolo = c.ToSprite(0.5f, 0.5f);
                    return _ringSolo;
                }
            }

            internal static Sprite Shadow
            {
                get
                {
                    if (_shadow != null) return _shadow;
                    var c = new UltimateCanvas(128, 64);
                    c.Glow(64f, 32f, 62f, 0f, 0f, 0f, 0.5f);
                    c.Disc(64f, 32f, 54f, 22f, 0f, 0f, 0f, 0.3f);
                    _shadow = c.ToSprite(0.5f, 0.5f);
                    return _shadow;
                }
            }

            internal static Sprite BeamGlow
            {
                get
                {
                    if (_beamGlow != null) return _beamGlow;
                    var c = new UltimateCanvas(128, 512);
                    for (int y = 0; y < 512; y++)
                    {
                        float t = y / 511f;
                        // 柱体必须从地面起亮：旧版 sin(t*PI) 在 t=0 处归零，光柱像悬在半空。
                        float fade = Mathf.Clamp01(t * 9f);
                        float body = (0.42f + 0.58f * fade) * (1f - 0.32f * t);
                        float half = 36f + 18f * Mathf.Sin(t * Mathf.PI);
                        for (int x = 0; x < 128; x++)
                        {
                            float dx = Mathf.Abs(x + 0.5f - 64f);
                            if (dx > half) continue;
                            float outer = 1f - dx / half;
                            float core = Mathf.Clamp01(1f - dx / (half * 0.55f));
                            // 平缓的横向衰减：outer^2 在 1/4 宽度处就衰减到 0.1，
                            // 四色柱体因此只剩一条细芯，看起来像激光笔而不是天灾光柱。
                            c.Blend(x, y, 1f, 1f, 1f,
                                (Mathf.Pow(outer, 1.15f) * 0.60f + core * 0.34f) * body);
                        }
                    }
                    _beamGlow = c.ToSprite(0.5f, 0f);
                    return _beamGlow;
                }
            }

            internal static Sprite BeamCore
            {
                get
                {
                    if (_beamCore != null) return _beamCore;
                    var c = new UltimateCanvas(48, 512);
                    for (int y = 0; y < 512; y++)
                    {
                        float tc = y / 511f;
                        float body = (0.30f + 0.70f * Mathf.Clamp01(tc * 10f)) * (1f - 0.38f * tc);
                        for (int x = 0; x < 48; x++)
                        {
                            float dx = Mathf.Abs(x + 0.5f - 24f) / 24f;
                            float a = Mathf.Clamp01(1f - dx);
                            c.Blend(x, y, 1f, 1f, 1f, a * a * body * 0.95f);
                        }
                    }
                    _beamCore = c.ToSprite(0.5f, 0f);
                    return _beamCore;
                }
            }

            internal static Sprite Mote
            {
                get
                {
                    if (_mote != null) return _mote;
                    var c = new UltimateCanvas(32, 64);
                    c.Glow(16f, 32f, 15f, 1f, 1f, 1f, 0.9f);
                    c.Disc(16f, 32f, 4f, 11f, 1f, 1f, 1f, 0.85f);
                    c.Line(16f, 16f, 16f, 48f, 1.2f, 1f, 1f, 1f, 0.4f);
                    _mote = c.ToSprite(0.5f, 0.5f);
                    return _mote;
                }
            }

            internal static Sprite Shard(int pType)
            {
                if (pType == 0) return FireShard;
                if (pType == 1) return IceShard;
                if (pType == 2) return BoltShard;
                return EarthShard;
            }

            internal static Sprite FireShard
            {
                get
                {
                    if (_fireShard != null) return _fireShard;
                    var c = new UltimateCanvas(72, 72);
                    for (int i = 0; i <= 14; i++)
                    {
                        float t = i / 14f;
                        float x = 10f + 50f * t;
                        float y = 62f - 52f * t;
                        float w = 15f * (1f - t) + 0.6f;
                        c.Line(x, y, x + 7f, y - 7f, w,
                            1f, 0.66f - 0.26f * t, 0.24f - 0.12f * t, 0.92f);
                    }
                    c.Line(12f, 64f, 64f, 10f, 1.6f, 0.42f, 0.10f, 0.02f, 0.45f);
                    c.Line(22f, 54f, 56f, 18f, 3f, 1f, 0.90f, 0.62f, 0.55f);
                    c.Glow(63f, 9f, 10f, 1f, 0.95f, 0.75f, 0.9f);
                    _fireShard = c.ToSprite(0.5f, 0.5f);
                    return _fireShard;
                }
            }

            internal static Sprite IceShard
            {
                get
                {
                    if (_iceShard != null) return _iceShard;
                    var c = new UltimateCanvas(80, 80);
                    for (int y = 0; y < 80; y++)
                    {
                        float dy = (y + 0.5f - 40f) / 34f;
                        float lift = Mathf.Clamp01(dy * 0.5f + 0.5f);
                        for (int x = 0; x < 80; x++)
                        {
                            float dx = (x + 0.5f - 40f) / 27f;
                            float d = Mathf.Abs(dx) + Mathf.Abs(dy);
                            if (d >= 1f) continue;
                            c.Blend(x, y,
                                0.35f + 0.45f * lift, 0.75f + 0.22f * lift, 1f,
                                (1f - d) * 0.8f);
                        }
                    }
                    c.Line(40f, 7f, 73f, 40f, 1.8f, 0.05f, 0.24f, 0.4f, 0.55f);
                    c.Line(73f, 40f, 40f, 73f, 1.8f, 0.05f, 0.24f, 0.4f, 0.55f);
                    c.Line(40f, 73f, 7f, 40f, 1.8f, 0.05f, 0.24f, 0.4f, 0.55f);
                    c.Line(7f, 40f, 40f, 7f, 1.8f, 0.05f, 0.24f, 0.4f, 0.55f);
                    c.Line(40f, 14f, 40f, 40f, 1.6f, 1f, 1f, 1f, 0.65f);
                    c.Line(40f, 40f, 62f, 40f, 1.1f, 1f, 1f, 1f, 0.42f);
                    _iceShard = c.ToSprite(0.5f, 0.5f);
                    return _iceShard;
                }
            }

            internal static Sprite BoltShard
            {
                get
                {
                    if (_boltShard != null) return _boltShard;
                    var c = new UltimateCanvas(112, 56);
                    DrawBolt(c, 6f, 0.32f, 0.14f, 0.58f, 0.5f);
                    DrawBolt(c, 2.8f, 0.78f, 0.64f, 1f, 0.95f);
                    DrawBolt(c, 1.2f, 1f, 0.96f, 1f, 0.9f);
                    c.Glow(46f, 14f, 11f, 0.85f, 0.74f, 1f, 0.6f);
                    c.Glow(8f, 30f, 8f, 0.85f, 0.74f, 1f, 0.5f);
                    _boltShard = c.ToSprite(0.5f, 0.5f);
                    return _boltShard;
                }
            }

            internal static Sprite EarthShard
            {
                get
                {
                    if (_earthShard != null) return _earthShard;
                    var c = new UltimateCanvas(72, 72);
                    for (int y = 12; y < 60; y++)
                    {
                        float v = (y - 12f) / 47f;
                        float shade = 0.45f + 0.55f * v;
                        for (int x = 12; x < 60; x++)
                        {
                            c.Blend(x, y, 0.88f * shade, 0.66f * shade,
                                0.36f * shade, 0.95f);
                        }
                    }
                    c.Line(13f, 58f, 59f, 58f, 2.2f, 1f, 0.85f, 0.55f, 0.8f);
                    c.Line(12f, 12f, 60f, 12f, 2f, 0.28f, 0.16f, 0.06f, 0.7f);
                    c.Line(12f, 12f, 12f, 60f, 2f, 0.28f, 0.16f, 0.06f, 0.55f);
                    c.Line(60f, 12f, 60f, 60f, 2f, 0.24f, 0.13f, 0.05f, 0.55f);
                    c.Line(30f, 52f, 36f, 38f, 1.4f, 0.36f, 0.22f, 0.08f, 0.7f);
                    c.Line(36f, 38f, 30f, 24f, 1.4f, 0.36f, 0.22f, 0.08f, 0.7f);
                    c.Glow(22f, 50f, 12f, 1f, 0.78f, 0.42f, 0.25f);
                    _earthShard = c.ToSprite(0.5f, 0.5f);
                    return _earthShard;
                }
            }

            private static void DrawBolt(UltimateCanvas pC, float pW,
                float pR, float pG, float pB, float pA)
            {
                pC.Line(8f, 30f, 26f, 44f, pW, pR, pG, pB, pA);
                pC.Line(26f, 44f, 46f, 14f, pW, pR, pG, pB, pA);
                pC.Line(46f, 14f, 64f, 42f, pW, pR, pG, pB, pA);
                pC.Line(64f, 42f, 86f, 16f, pW, pR, pG, pB, pA);
                pC.Line(86f, 16f, 104f, 32f, pW, pR, pG, pB, pA);
            }

            internal static void Clear()
            {
                _orb = null;
                _trail = null;
                _spiral = null;
                _needle = null;
                _star = null;
                _ringFour = null;
                _ringSolo = null;
                _shadow = null;
                _beamGlow = null;
                _beamCore = null;
                _mote = null;
                _fireShard = null;
                _iceShard = null;
                _boltShard = null;
                _earthShard = null;
            }
        }
    }
}
