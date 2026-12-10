using System.Collections.Generic;
using UnityEngine;

namespace Code.Combat.Fx
{
    public static class TimeFreezeFx
    {
        private const float Duration = 1.46f;
        private const int TickCount = 12;
        private const int GrainCount = 7;
        private const int MoteCount = 11;
        private const int RippleCount = 3;
        private const float NeckY = 2.10f;

        private sealed class Show
        {
            public Vector2 Pos;
            public float Age;
            public float Scale;
            public GameObject Root;
            public SpriteRenderer Spot;
            public SpriteRenderer Shadow;
            public SpriteRenderer Rim;
            public SpriteRenderer Glass;
            public SpriteRenderer Sand;
            public SpriteRenderer Pile;
            public SpriteRenderer Stream;
            public SpriteRenderer Flash;
            public SpriteRenderer[] Ticks;
            public SpriteRenderer[] Grains;
            public SpriteRenderer[] Motes;
            public SpriteRenderer[] Ripples;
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
            var go = UltimateFxHost.NewGroup("GeneTimeFreeze");
            pShow.Root = go;

            pShow.Spot = UltimateFxHost.Add(go, "spot", UltimateFxHost.OrderGround);
            pShow.Spot.sprite = Art.Spot;

            pShow.Shadow = UltimateFxHost.Add(go, "shadow", UltimateFxHost.OrderShadow);
            pShow.Shadow.sprite = Art.Soft;
            pShow.Shadow.color = new Color(0.10f, 0.27f, 0.31f, 1f);

            pShow.Ripples = new SpriteRenderer[RippleCount];
            for (int i = 0; i < RippleCount; i++)
            {
                pShow.Ripples[i] = UltimateFxHost.Add(go, "ripple" + i, UltimateFxHost.OrderGround);
                pShow.Ripples[i].sprite = Art.Ripple;
            }

            pShow.Rim = UltimateFxHost.Add(go, "rim", UltimateFxHost.OrderMid);
            pShow.Rim.sprite = Art.Rim;

            pShow.Glass = UltimateFxHost.Add(go, "glass", UltimateFxHost.OrderFront);
            pShow.Glass.sprite = Art.Glass;

            pShow.Sand = UltimateFxHost.Add(go, "sand", UltimateFxHost.OrderNear);
            pShow.Sand.sprite = Art.Sand;

            pShow.Pile = UltimateFxHost.Add(go, "pile", UltimateFxHost.OrderNear);
            pShow.Pile.sprite = Art.Pile;

            pShow.Stream = UltimateFxHost.Add(go, "stream", UltimateFxHost.OrderNear);
            pShow.Stream.sprite = Art.Stream;

            pShow.Ticks = new SpriteRenderer[TickCount];
            for (int i = 0; i < TickCount; i++)
            {
                bool front = (i & 1) == 0;
                pShow.Ticks[i] = UltimateFxHost.Add(go, "tick" + i,
                    front ? UltimateFxHost.OrderTop : UltimateFxHost.OrderMid);
                pShow.Ticks[i].sprite = Art.Tick;
            }

            pShow.Grains = new SpriteRenderer[GrainCount];
            for (int i = 0; i < GrainCount; i++)
            {
                pShow.Grains[i] = UltimateFxHost.Add(go, "grain" + i, UltimateFxHost.OrderNear);
                pShow.Grains[i].sprite = Art.Grain;
            }

            pShow.Motes = new SpriteRenderer[MoteCount];
            for (int i = 0; i < MoteCount; i++)
            {
                pShow.Motes[i] = UltimateFxHost.Add(go, "mote" + i,
                    i < 5 ? UltimateFxHost.OrderMid : UltimateFxHost.OrderFront);
                pShow.Motes[i].sprite = Art.Mote;
            }

            pShow.Flash = UltimateFxHost.Add(go, "flash", UltimateFxHost.OrderTop);
            pShow.Flash.sprite = Art.Flash;
            return true;
        }

        private static void HideAll(Show pShow)
        {
            UltimateFxHost.Hide(pShow.Spot);
            UltimateFxHost.Hide(pShow.Shadow);
            UltimateFxHost.Hide(pShow.Rim);
            UltimateFxHost.Hide(pShow.Glass);
            UltimateFxHost.Hide(pShow.Sand);
            UltimateFxHost.Hide(pShow.Pile);
            UltimateFxHost.Hide(pShow.Stream);
            UltimateFxHost.Hide(pShow.Flash);
            for (int i = 0; i < TickCount; i++) UltimateFxHost.Hide(pShow.Ticks[i]);
            for (int i = 0; i < GrainCount; i++) UltimateFxHost.Hide(pShow.Grains[i]);
            for (int i = 0; i < MoteCount; i++) UltimateFxHost.Hide(pShow.Motes[i]);
            for (int i = 0; i < RippleCount; i++) UltimateFxHost.Hide(pShow.Ripples[i]);
        }

        private static void Place(Show pShow)
        {
            float age = pShow.Age;
            float k = pShow.Scale;
            float d = Duration;
            Vector2 pos = pShow.Pos;

            float appear = UltimateFxHost.Smooth(Mathf.InverseLerp(0f, 0.16f * d, age));
            float rise = UltimateFxHost.Smooth(Mathf.InverseLerp(0.04f * d, 0.30f * d, age));
            float release = UltimateFxHost.Smooth(Mathf.InverseLerp(0.38f * d, 0.70f * d, age));
            float fade = 1f - UltimateFxHost.Smooth(Mathf.InverseLerp(0.80f * d, d, age));
            if (fade <= 0.004f)
            {
                HideAll(pShow);
                return;
            }

            float breathe = 0.9f + 0.1f * UltimateFxHost.Pulse(age, 0.7f);
            float hang = 0.42f * (1f - rise);
            Vector2 center = new Vector2(pos.x, pos.y + (NeckY - hang) * k);
            float grow = 0.88f + 0.12f * rise;

            // 地面：圆形光斑 + 暗影锚点
            float spotA = fade * (0.45f + 0.55f * appear) * 0.85f * breathe;
            UltimateFxHost.Place(pShow.Spot, pos, 5.0f * k, 1.9f * k, 0f, spotA);
            UltimateFxHost.Place(pShow.Shadow, pos + new Vector2(0f, 0.01f * k),
                3.4f * k, 1.25f * k, 0f, 0.40f * fade * appear);

            // 僵住的波纹：三圈半径递增、透明度递减，扩散到一半锁死
            for (int i = 0; i < RippleCount; i++)
            {
                float start = (0.26f + 0.04f * i) * d;
                float lockAt = (0.58f + 0.04f * i) * d;
                float p = UltimateFxHost.EaseOut(Mathf.Clamp01((age - start) / (lockAt - start)));
                if (age < start)
                {
                    UltimateFxHost.Hide(pShow.Ripples[i]);
                    continue;
                }
                float w = Mathf.Lerp(0.55f, 3.2f + 1.0f * i, p) * k;
                float a = fade * (0.62f - 0.17f * i) * Mathf.Clamp01((age - start) / (0.05f * d));
                if (a <= 0.004f)
                {
                    UltimateFxHost.Hide(pShow.Ripples[i]);
                    continue;
                }
                UltimateFxHost.Place(pShow.Ripples[i], pos, w, w * 0.46f, 0f, a);
            }

            // 外框刻度：椭圆环 + 前后两圈光点（前亮后暗）
            float rimT = 0.62f + 0.38f * release;
            UltimateFxHost.Place(pShow.Rim, center, 3.55f * k * rimT, 4.42f * k * rimT, 0f,
                0.50f * fade * appear * (0.82f + 0.18f * breathe));
            for (int i = 0; i < TickCount; i++)
            {
                bool front = (i & 1) == 0;
                float showAt = (0.09f + 0.008f * i) * d;
                float tIn = UltimateFxHost.Smooth(Mathf.InverseLerp(showAt, showAt + 0.10f * d, age));
                float flick = 0.62f + 0.38f * UltimateFxHost.Pulse(age + i * 0.11f, 1.1f);
                float ang = (i * 30f + 90f) * Mathf.Deg2Rad;
                float rx = (front ? 1.56f : 1.40f) * k * rimT;
                float ry = (front ? 1.96f : 1.80f) * k * rimT;
                Vector2 tp = center + new Vector2(Mathf.Cos(ang) * rx, Mathf.Sin(ang) * ry);
                float a = (front ? 0.95f : 0.40f) * fade * tIn * flick;
                float sz = (front ? 0.21f : 0.155f) * k * (0.9f + 0.1f * release);
                UltimateFxHost.Place(pShow.Ticks[i], tp, sz, sz, 0f, a);
            }

            // 沙漏主体：斜边亮边 + 半透明冷雾填充
            UltimateFxHost.Place(pShow.Glass, center, 2.0f * k * grow, 3.0f * k * grow, 0f,
                0.88f * fade * appear * breathe);

            // 上层沙堆随沙流下泄而沉降
            float drain = UltimateFxHost.Smooth(Mathf.InverseLerp(0.26f * d, 0.92f * d, age));
            float sandH = 0.96f * (1f - 0.70f * drain) * k * grow;
            UltimateFxHost.Place(pShow.Sand, center + new Vector2(0f, 0.01f * k),
                1.14f * k * grow, sandH, 0f, 0.95f * fade * appear);

            // 下层沙丘从薄到厚
            float pileGrow = UltimateFxHost.EaseOut(Mathf.InverseLerp(0.28f * d, 0.92f * d, age));
            UltimateFxHost.Place(pShow.Pile, center + new Vector2(0f, -1.13f * k),
                (0.45f + 0.55f * pileGrow) * k * grow, (0.10f + 0.42f * pileGrow) * k * grow, 0f,
                0.92f * fade * appear);

            // 极细竖直沙线：从颈口垂到沙丘
            float streamT = UltimateFxHost.EaseOut(Mathf.InverseLerp(0.20f * d, 0.44f * d, age));
            if (streamT <= 0.01f)
            {
                UltimateFxHost.Hide(pShow.Stream);
            }
            else
            {
                UltimateFxHost.Place(pShow.Stream, center + new Vector2(0f, 0.01f * k),
                    0.10f * k, 1.08f * k * streamT, 0f,
                    0.80f * fade * streamT * (0.85f + 0.15f * release));
            }

            // 少量下落颗粒：速度越来越慢，最后悬停
            for (int i = 0; i < GrainCount; i++)
            {
                float seed = UltimateFxHost.Hash01(i * 37 + 5);
                float start = (0.22f + 0.20f * seed) * d;
                float p = Mathf.Clamp01((age - start) / (0.94f * d - start));
                if (p <= 0f)
                {
                    UltimateFxHost.Hide(pShow.Grains[i]);
                    continue;
                }
                float e = UltimateFxHost.EaseOut(UltimateFxHost.EaseOut(p));
                float gy = center.y + Mathf.Lerp(-0.05f * k, -1.06f * k, e);
                float gx = pos.x + (UltimateFxHost.Hash01(i * 53 + 9) - 0.5f) * 0.11f * k
                    + Mathf.Sin(age * 2.1f + i * 1.3f) * 0.02f * k * (1f - e);
                float ga = fade * Mathf.Clamp01(p * 6f) * (1f - UltimateFxHost.Smooth(Mathf.InverseLerp(0.9f, 1f, p))) * 0.9f;
                float gs = (0.085f + 0.05f * UltimateFxHost.Hash01(i * 17 + 3)) * k;
                if (ga <= 0.004f)
                {
                    UltimateFxHost.Hide(pShow.Grains[i]);
                    continue;
                }
                UltimateFxHost.Place(pShow.Grains[i], new Vector2(gx, gy), gs, gs * 1.5f, 0f, ga);
            }

            // 凝滞瞬间的白核闪光
            float env = Mathf.Sin(Mathf.PI * Mathf.Clamp01(Mathf.InverseLerp(0.50f * d, 0.82f * d, age)));
            UltimateFxHost.Place(pShow.Flash, center,
                (0.55f + 0.85f * env) * k, (0.55f + 0.85f * env) * k,
                age * 24f, 0.85f * fade * env);

            // 悬空尘埃：先向外漂，越走越慢直至僵住
            for (int i = 0; i < MoteCount; i++)
            {
                bool far = i < 5;
                float u = UltimateFxHost.Hash01(i * 41 + 13);
                float v = UltimateFxHost.Hash01(i * 67 + 29);
                float w = UltimateFxHost.Hash01(i * 23 + 7);
                float start = (0.10f + 0.06f * w) * d;
                float p = Mathf.Clamp01((age - start) / (0.86f * d - start));
                if (p <= 0f)
                {
                    UltimateFxHost.Hide(pShow.Motes[i]);
                    continue;
                }
                float e = UltimateFxHost.Smooth(UltimateFxHost.Smooth(p));
                float mx = center.x + (u - 0.5f) * 3.2f * k * (far ? 0.9f : 1.1f)
                    + (u > 0.5f ? 1f : -1f) * 0.42f * k * e;
                float my = center.y + (v - 0.55f) * 3.0f * k * (far ? 0.86f : 1f)
                    + 0.45f * k * e;
                float ms = (far ? 0.09f + 0.04f * w : 0.15f + 0.08f * w) * k;
                float ma = fade * Mathf.Clamp01(p * 5f) * (far ? 0.34f : 0.66f)
                    * (0.85f - 0.25f * e);
                if (ma <= 0.004f)
                {
                    UltimateFxHost.Hide(pShow.Motes[i]);
                    continue;
                }
                UltimateFxHost.Place(pShow.Motes[i], new Vector2(mx, my), ms, ms, 0f, ma);
            }
        }

        private static void Trap(UltimateCanvas pC, float pCx, float pYBot, float pYTop,
            float pHalfBot, float pHalfTop, float pR, float pG, float pB, float pA)
        {
            int y0 = Mathf.FloorToInt(pYBot);
            int y1 = Mathf.CeilToInt(pYTop);
            for (int y = y0; y <= y1; y++)
            {
                float cy = y + 0.5f;
                float vert = Mathf.Clamp01(cy - pYBot + 0.5f) * Mathf.Clamp01(pYTop - cy + 0.5f);
                if (vert <= 0f) continue;
                float t = Mathf.Clamp01((cy - pYBot) / Mathf.Max(0.001f, pYTop - pYBot));
                float half = Mathf.Lerp(pHalfBot, pHalfTop, t);
                int x0 = Mathf.FloorToInt(pCx - half);
                int x1 = Mathf.CeilToInt(pCx + half);
                for (int x = x0; x <= x1; x++)
                {
                    float dx = Mathf.Abs(x + 0.5f - pCx);
                    float edge = Mathf.Clamp01(half - dx + 0.5f);
                    if (edge <= 0f) continue;
                    pC.Blend(x, y, pR, pG, pB, pA * edge * vert);
                }
            }
        }

        private static class Art
        {
            private static Sprite _glass;
            private static Sprite _sand;
            private static Sprite _pile;
            private static Sprite _stream;
            private static Sprite _grain;
            private static Sprite _tick;
            private static Sprite _rim;
            private static Sprite _spot;
            private static Sprite _ripple;
            private static Sprite _flash;
            private static Sprite _mote;
            private static Sprite _soft;

            internal static Sprite Glass
            {
                get
                {
                    if (_glass != null) return _glass;
                    var c = new UltimateCanvas(192, 288);
                    const float cx = 96f;

                    // 体积底：碗内明暗（上亮下暗），再压一层薄灰
                    c.Shade(cx, 202f, 50f, 50f, 0.95f, 0.28f, 0.07f);
                    c.Shade(cx, 76f, 50f, 46f, 0.95f, 0.30f, 0.07f);

                    // 半透明冰蓝填充：上碗宽口收颈、下碗细颈张开
                    Trap(c, cx, 148f, 254f, 9f, 57f, 0.70f, 0.86f, 0.81f, 0.24f);
                    Trap(c, cx, 34f, 140f, 57f, 9f, 0.70f, 0.86f, 0.81f, 0.21f);
                    Trap(c, cx, 138f, 150f, 9f, 9f, 0.70f, 0.86f, 0.81f, 0.22f);

                    // 冷雾与颈口辉光
                    c.Glow(cx, 146f, 30f, 0.80f, 0.94f, 0.90f, 0.22f);
                    c.Glow(cx, 210f, 48f, 0.62f, 0.86f, 0.82f, 0.16f);
                    c.Glow(cx, 70f, 48f, 0.62f, 0.86f, 0.82f, 0.13f);

                    // 颈口两道细亮横线
                    c.Line(cx - 9f, 144f, cx + 9f, 144f, 2.2f, 0.92f, 0.98f, 0.97f, 0.78f);
                    c.Line(cx - 9f, 141f, cx + 9f, 141f, 1.2f, 0.92f, 0.98f, 0.97f, 0.34f);

                    // 左右玻璃厚度亮边（左受光更亮，右偏暗）
                    c.Line(cx - 57f, 252f, cx - 10f, 148f, 3.6f, 0.92f, 0.98f, 0.97f, 0.95f);
                    c.Line(cx + 57f, 252f, cx + 10f, 148f, 3.6f, 0.92f, 0.98f, 0.97f, 0.56f);
                    c.Line(cx - 57f, 36f, cx - 10f, 140f, 3.6f, 0.92f, 0.98f, 0.97f, 0.88f);
                    c.Line(cx + 57f, 36f, cx + 10f, 140f, 3.6f, 0.92f, 0.98f, 0.97f, 0.50f);

                    // 内侧第二道薄边，表现玻璃壁厚
                    c.Line(cx - 52f, 246f, cx - 15f, 152f, 1.2f, 0.86f, 0.95f, 0.94f, 0.30f);
                    c.Line(cx + 52f, 246f, cx + 15f, 152f, 1.2f, 0.86f, 0.95f, 0.94f, 0.22f);
                    c.Line(cx - 52f, 42f, cx - 15f, 136f, 1.2f, 0.86f, 0.95f, 0.94f, 0.28f);
                    c.Line(cx + 52f, 42f, cx + 15f, 136f, 1.2f, 0.86f, 0.95f, 0.94f, 0.20f);

                    // 上下横档
                    c.Line(cx - 60f, 260f, cx + 60f, 260f, 4.6f, 0.88f, 0.96f, 0.95f, 0.92f);
                    c.Line(cx - 60f, 28f, cx + 60f, 28f, 4.6f, 0.88f, 0.96f, 0.95f, 0.86f);
                    c.Disc(cx - 60f, 260f, 2.8f, 2.8f, 1f, 1f, 1f, 0.92f);
                    c.Disc(cx + 60f, 260f, 2.8f, 2.8f, 1f, 1f, 1f, 0.92f);
                    c.Disc(cx - 60f, 28f, 2.8f, 2.8f, 1f, 1f, 1f, 0.86f);
                    c.Disc(cx + 60f, 28f, 2.8f, 2.8f, 1f, 1f, 1f, 0.86f);

                    // 玻璃斜向反光
                    c.Line(cx - 40f, 232f, cx - 21f, 190f, 1.4f, 1f, 1f, 1f, 0.24f);
                    c.Line(cx + 34f, 94f, cx + 19f, 130f, 1.1f, 1f, 1f, 1f, 0.15f);
                    _glass = c.ToSprite(0.5f, 0.5f);
                    return _glass;
                }
            }

            internal static Sprite Sand
            {
                get
                {
                    if (_sand != null) return _sand;
                    var c = new UltimateCanvas(112, 120);
                    const float cx = 56f;
                    for (int y = 2; y < 118; y++)
                    {
                        float t = Mathf.Clamp01((y - 2f) / 112f);
                        float half = Mathf.Lerp(6f, 37f, t);
                        float lum = 0.72f + 0.26f * t;
                        int x0 = Mathf.FloorToInt(cx - half - 1f);
                        int x1 = Mathf.CeilToInt(cx + half + 1f);
                        for (int x = x0; x <= x1; x++)
                        {
                            float dx = Mathf.Abs(x + 0.5f - cx);
                            float edge = Mathf.Clamp01(half - dx + 0.5f);
                            if (edge <= 0f) continue;
                            c.Blend(x, y, 0.86f * lum + 0.12f, 0.95f * lum + 0.04f,
                                0.95f * lum + 0.04f, 0.92f * edge);
                        }
                    }
                    c.Line(cx - 34f, 115f, cx + 34f, 115f, 2.2f, 1f, 1f, 1f, 0.9f);
                    c.Glow(cx, 108f, 26f, 0.92f, 0.99f, 0.99f, 0.30f);
                    for (int i = 0; i < 26; i++)
                    {
                        float u = UltimateFxHost.Hash01(i * 31 + 7);
                        float v = UltimateFxHost.Hash01(i * 17 + 3);
                        float px = cx + (u * 2f - 1f) * 32f * (0.35f + v * 0.65f);
                        float py = 12f + v * 96f;
                        c.Disc(px, py, 0.9f, 0.9f, 1f, 1f, 1f, 0.40f);
                    }
                    _sand = c.ToSprite(0.5f, 0f);
                    return _sand;
                }
            }

            internal static Sprite Pile
            {
                get
                {
                    if (_pile != null) return _pile;
                    var c = new UltimateCanvas(128, 64);
                    const float cx = 64f;
                    for (int y = 1; y < 54; y++)
                    {
                        float t = Mathf.Clamp01((y - 1f) / 52f);
                        float half = 48f * Mathf.Sqrt(Mathf.Max(0.0001f, 1f - t * t));
                        float lum = 0.70f + 0.28f * t;
                        int x0 = Mathf.FloorToInt(cx - half - 1f);
                        int x1 = Mathf.CeilToInt(cx + half + 1f);
                        for (int x = x0; x <= x1; x++)
                        {
                            float dx = Mathf.Abs(x + 0.5f - cx);
                            float edge = Mathf.Clamp01(half - dx + 0.5f);
                            if (edge <= 0f) continue;
                            c.Blend(x, y, 0.84f * lum + 0.13f, 0.94f * lum + 0.04f,
                                0.94f * lum + 0.04f, 0.94f * edge);
                        }
                    }
                    c.Line(cx - 20f, 47f, cx + 20f, 47f, 1.8f, 1f, 1f, 1f, 0.72f);
                    c.Glow(cx, 42f, 26f, 0.92f, 0.99f, 0.99f, 0.26f);
                    for (int i = 0; i < 12; i++)
                    {
                        float u = UltimateFxHost.Hash01(i * 29 + 11);
                        float v = UltimateFxHost.Hash01(i * 19 + 5);
                        c.Disc(cx + (u * 2f - 1f) * 34f, 4f + v * 38f, 0.8f, 0.8f,
                            1f, 1f, 1f, 0.34f);
                    }
                    _pile = c.ToSprite(0.5f, 0f);
                    return _pile;
                }
            }

            internal static Sprite Stream
            {
                get
                {
                    if (_stream != null) return _stream;
                    var c = new UltimateCanvas(16, 160);
                    const float cx = 8f;
                    for (int y = 0; y < 160; y++)
                    {
                        float t = y / 159f;
                        float ends = Mathf.Clamp01((160f - y) / 16f) * Mathf.Clamp01(y / 5f + 0.2f);
                        float half = 1.05f + 0.30f * Mathf.Sin(y * 0.31f);
                        float a = (0.74f - 0.22f * t) * ends;
                        for (int x = 0; x < 16; x++)
                        {
                            float dx = Mathf.Abs(x + 0.5f - cx);
                            float edge = Mathf.Clamp01(half - dx + 0.5f);
                            if (edge <= 0f) continue;
                            c.Blend(x, y, 0.97f, 1f, 0.99f, a * edge);
                        }
                    }
                    for (int i = 0; i < 7; i++)
                    {
                        c.Disc(cx, 10f + i * 21f, 1.5f, 2.3f, 1f, 1f, 1f, 0.45f);
                    }
                    _stream = c.ToSprite(0.5f, 1f);
                    return _stream;
                }
            }

            internal static Sprite Grain
            {
                get
                {
                    if (_grain != null) return _grain;
                    var c = new UltimateCanvas(16, 16);
                    c.Glow(8f, 8f, 6.4f, 0.80f, 0.94f, 0.90f, 0.55f);
                    c.Disc(8f, 8f, 2.2f, 3.0f, 0.98f, 1f, 0.99f, 0.92f);
                    c.Disc(8f, 7f, 0.9f, 1.2f, 1f, 1f, 1f, 0.95f);
                    _grain = c.ToSprite(0.5f, 0.5f);
                    return _grain;
                }
            }

            internal static Sprite Tick
            {
                get
                {
                    if (_tick != null) return _tick;
                    var c = new UltimateCanvas(20, 20);
                    c.Glow(10f, 10f, 9f, 0.72f, 0.90f, 0.85f, 0.55f);
                    c.Star(10f, 10f, 8.4f, 4, 2.2f, 1f, 1f, 1f, 0.45f);
                    c.Ring(10f, 10f, 5.2f, 1.2f, 0.95f, 1f, 0.99f, 0.40f);
                    c.Disc(10f, 10f, 2.2f, 2.2f, 1f, 1f, 1f, 0.95f);
                    _tick = c.ToSprite(0.5f, 0.5f);
                    return _tick;
                }
            }

            internal static Sprite Rim
            {
                get
                {
                    if (_rim != null) return _rim;
                    var c = new UltimateCanvas(280, 340);
                    const float cx = 140f;
                    const float cy = 170f;
                    const float rx = 120f;
                    const float ry = 148f;
                    for (int y = 0; y < 340; y++)
                    {
                        for (int x = 0; x < 280; x++)
                        {
                            float dx = (x + 0.5f - cx) / rx;
                            float dy = (y + 0.5f - cy) / ry;
                            float dist = Mathf.Sqrt(dx * dx + dy * dy);
                            float band = 1f - Mathf.Abs(dist - 1f) / 0.030f;
                            if (band <= 0f) continue;
                            float lit = 0.58f + 0.42f * Mathf.Clamp01((1f - dy) * 0.5f);
                            c.Blend(x, y, 0.74f, 0.92f, 0.88f, band * band * 0.68f * lit);
                        }
                    }
                    for (int i = 0; i < 12; i++)
                    {
                        float a0 = i * 30f * Mathf.Deg2Rad;
                        for (int s = 0; s < 5; s++)
                        {
                            float a = a0 + (s * 2.2f) * Mathf.Deg2Rad;
                            c.Disc(cx + Mathf.Cos(a) * (rx - 9f), cy + Mathf.Sin(a) * (ry - 11f),
                                1.2f, 1.2f, 0.90f, 0.98f, 0.96f, 0.26f);
                        }
                    }
                    _rim = c.ToSprite(0.5f, 0.5f);
                    return _rim;
                }
            }

            internal static Sprite Spot
            {
                get
                {
                    if (_spot != null) return _spot;
                    var c = new UltimateCanvas(256, 128);
                    const float cx = 128f;
                    const float cy = 64f;
                    c.Glow(cx, cy, 118f, 0.70f, 0.88f, 0.84f, 0.30f);
                    c.Ring(cx, cy, 96f, 7f, 0.78f, 0.94f, 0.90f, 0.85f);
                    c.Ring(cx, cy, 78f, 2.6f, 0.95f, 1f, 1f, 0.55f);
                    c.Disc(cx, cy, 34f, 34f, 0.85f, 0.97f, 0.96f, 0.10f);
                    for (int i = 0; i < 16; i++)
                    {
                        float a = i * 22.5f * Mathf.Deg2Rad;
                        c.Disc(cx + Mathf.Cos(a) * 96f, cy + Mathf.Sin(a) * 96f,
                            1.6f, 1.6f, 1f, 1f, 1f, 0.70f);
                    }
                    _spot = c.ToSprite(0.5f, 0.5f);
                    return _spot;
                }
            }

            internal static Sprite Ripple
            {
                get
                {
                    if (_ripple != null) return _ripple;
                    var c = new UltimateCanvas(256, 256);
                    const float cx = 128f;
                    const float cy = 128f;
                    c.Ring(cx, cy, 104f, 5f, 0.72f, 0.90f, 0.88f, 0.55f);
                    c.Ring(cx, cy, 98f, 1.8f, 0.95f, 1f, 1f, 0.30f);
                    for (int i = 0; i < 6; i++)
                    {
                        c.Arc(cx, cy, 104f, 5.4f, i * 60f + 8f, 40f, 0.95f, 1f, 1f, 0.55f);
                    }
                    for (int i = 0; i < 12; i++)
                    {
                        float a = i * 30f * Mathf.Deg2Rad;
                        float cos = Mathf.Cos(a);
                        float sin = Mathf.Sin(a);
                        c.Line(cx + cos * 94f, cy + sin * 94f, cx + cos * 113f,
                            cy + sin * 113f, 1.3f, 0.90f, 0.98f, 0.96f, 0.34f);
                    }
                    _ripple = c.ToSprite(0.5f, 0.5f);
                    return _ripple;
                }
            }

            internal static Sprite Flash
            {
                get
                {
                    if (_flash != null) return _flash;
                    var c = new UltimateCanvas(96, 96);
                    c.Glow(48f, 48f, 46f, 0.78f, 0.92f, 0.90f, 0.55f);
                    c.Star(48f, 48f, 40f, 6, 7f, 1f, 1f, 1f, 0.75f);
                    c.Ring(48f, 48f, 22f, 2f, 0.95f, 1f, 1f, 0.50f);
                    c.Disc(48f, 48f, 7f, 7f, 1f, 1f, 1f, 0.95f);
                    _flash = c.ToSprite(0.5f, 0.5f);
                    return _flash;
                }
            }

            internal static Sprite Mote
            {
                get
                {
                    if (_mote != null) return _mote;
                    var c = new UltimateCanvas(20, 20);
                    c.Glow(10f, 10f, 9f, 0.78f, 0.93f, 0.90f, 0.50f);
                    c.Disc(10f, 10f, 1.6f, 1.6f, 1f, 1f, 1f, 0.85f);
                    _mote = c.ToSprite(0.5f, 0.5f);
                    return _mote;
                }
            }

            internal static Sprite Soft
            {
                get
                {
                    if (_soft != null) return _soft;
                    var c = new UltimateCanvas(128, 64);
                    for (int y = 0; y < 64; y++)
                    {
                        for (int x = 0; x < 128; x++)
                        {
                            float dx = (x + 0.5f - 64f) / 60f;
                            float dy = (y + 0.5f - 32f) / 28f;
                            float d2 = dx * dx + dy * dy;
                            if (d2 >= 1f) continue;
                            float fall = 1f - d2;
                            c.Blend(x, y, 1f, 1f, 1f, fall * fall * 0.90f);
                        }
                    }
                    _soft = c.ToSprite(0.5f, 0.5f);
                    return _soft;
                }
            }

            internal static void Clear()
            {
                _glass = null;
                _sand = null;
                _pile = null;
                _stream = null;
                _grain = null;
                _tick = null;
                _rim = null;
                _spot = null;
                _ripple = null;
                _flash = null;
                _mote = null;
                _soft = null;
            }
        }
    }
}
