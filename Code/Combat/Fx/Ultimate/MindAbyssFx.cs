using System.Collections.Generic;
using UnityEngine;

namespace Code.Combat.Fx
{
    public static class MindAbyssFx
    {
        private const float Duration = 1.4f;
        private const int TentacleCount = 8;
        private const int MoteCount = 16;
        private const int NearFrom = 4;      // 索引 >= 4 为前排（更亮更粗）
        private const int NearMoteFrom = 8;  // 索引 >= 8 为近处粒子

        private static readonly List<Show> _shows = new List<Show>(2);

        private sealed class Show
        {
            public Vector2 Pos;
            public float Age;
            public float Scale;
            public GameObject Root;
            public SpriteRenderer Shadow;
            public SpriteRenderer Halo;
            public SpriteRenderer Pit;
            public SpriteRenderer SwirlA;
            public SpriteRenderer SwirlB;
            public SpriteRenderer Crest;
            public SpriteRenderer[] Tentacles;
            public SpriteRenderer[] Motes;
            public Vector2[] MoteSeed;
        }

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
            var go = UltimateFxHost.NewGroup("GeneMindAbyss");
            pShow.Root = go;

            pShow.Shadow = UltimateFxHost.Add(go, "shadow", UltimateFxHost.OrderGround);
            pShow.Shadow.sprite = Art.Shadow;
            pShow.Shadow.color = Color.white;

            pShow.Halo = UltimateFxHost.Add(go, "halo", UltimateFxHost.OrderGround);
            pShow.Halo.sprite = Art.Halo;
            pShow.Halo.color = new Color(0.357f, 0.247f, 0.658f, 1f);

            pShow.Pit = UltimateFxHost.Add(go, "pit", UltimateFxHost.OrderShadow);
            pShow.Pit.sprite = Art.Pit;
            pShow.Pit.color = Color.white;

            pShow.SwirlA = UltimateFxHost.Add(go, "swirlA", UltimateFxHost.OrderMid);
            pShow.SwirlA.sprite = Art.SwirlA;
            pShow.SwirlA.color = new Color(1f, 0.96f, 1f, 1f);

            pShow.SwirlB = UltimateFxHost.Add(go, "swirlB", UltimateFxHost.OrderMid);
            pShow.SwirlB.sprite = Art.SwirlB;
            pShow.SwirlB.color = new Color(0.82f, 0.82f, 0.94f, 1f);

            pShow.Crest = UltimateFxHost.Add(go, "crest", UltimateFxHost.OrderMid);
            pShow.Crest.sprite = Art.Crest;
            pShow.Crest.color = new Color(0.55f, 0.42f, 0.92f, 1f);

            pShow.Tentacles = new SpriteRenderer[TentacleCount];
            for (int i = 0; i < TentacleCount; i++)
            {
                bool near = i >= NearFrom;
                pShow.Tentacles[i] = UltimateFxHost.Add(go, "tent" + i,
                    near ? UltimateFxHost.OrderNear : UltimateFxHost.OrderMid);
                pShow.Tentacles[i].sprite = near ? Art.Tentacle : Art.TentacleThin;
                pShow.Tentacles[i].color = near
                    ? new Color(1f, 1f, 1f, 1f)
                    : new Color(0.56f, 0.56f, 0.72f, 1f);
            }

            pShow.Motes = new SpriteRenderer[MoteCount];
            pShow.MoteSeed = new Vector2[MoteCount];
            for (int i = 0; i < MoteCount; i++)
            {
                bool near = i >= NearMoteFrom;
                pShow.Motes[i] = UltimateFxHost.Add(go, "mote" + i,
                    near ? UltimateFxHost.OrderNear : UltimateFxHost.OrderMid);
                pShow.Motes[i].sprite = Art.Mote;
                pShow.Motes[i].color = near
                    ? new Color(0.72f, 0.52f, 1f, 1f)
                    : new Color(0.52f, 0.36f, 0.80f, 1f);
                pShow.MoteSeed[i] = new Vector2(
                    UltimateFxHost.Hash01(i * 41 + 7),
                    UltimateFxHost.Hash01(i * 67 + 19));
            }
            return true;
        }

        private static void Place(Show pShow)
        {
            float age = pShow.Age;
            float k = pShow.Scale;
            Vector2 pos = pShow.Pos;

            float open = UltimateFxHost.Smooth(Mathf.InverseLerp(0f, 0.34f, age));
            float fade = 1f - UltimateFxHost.Smooth(Mathf.InverseLerp(Duration * 0.84f, Duration, age));
            float sink = UltimateFxHost.Smooth(Mathf.InverseLerp(Duration * 0.84f, Duration, age));
            float opening = open * (1f - sink * 0.9f);

            if (opening <= 0.01f)
            {
                HideAll(pShow);
                return;
            }

            float pitW = 6.1f * k * Mathf.Lerp(0.34f, 1f, open) * (1f - sink * 0.42f);
            float pitH = pitW * 0.45f;
            float pulse = UltimateFxHost.Pulse(age, 0.7f);

            // 地面暗影：让深口稳稳压在地上
            UltimateFxHost.Place(pShow.Shadow, pos + new Vector2(0f, -pitH * 0.05f),
                pitW * 1.42f, pitH * 1.55f, 0f, fade * 0.9f);

            // 幽蓝外晕（贴地、压扁）
            UltimateFxHost.Place(pShow.Halo, pos,
                pitW * 1.16f, pitH * 1.16f, 0f,
                fade * opening * (0.34f + 0.26f * pulse));

            // 深口本体：中心纯黑、完全不透明
            UltimateFxHost.Place(pShow.Pit, pos, pitW, pitH, 0f, fade);

            // 冷光边缘，缓慢呼吸
            UltimateFxHost.Place(pShow.Crest, pos,
                pitW * (1.01f + 0.03f * pulse), pitH * (1.01f + 0.03f * pulse),
                0f, fade * opening * (0.42f + 0.38f * pulse));

            // 旋涡：两组反向转，制造纵深
            float spinA = age * 17f;
            float spinB = -age * 11.5f;
            UltimateFxHost.Place(pShow.SwirlA, pos,
                pitW * 0.86f, pitH * 0.86f, spinA,
                fade * opening * (0.50f + 0.18f * UltimateFxHost.Pulse(age, 0.9f)));
            UltimateFxHost.Place(pShow.SwirlB, pos,
                pitW * 0.70f, pitH * 0.70f, spinB,
                fade * opening * (0.42f + 0.16f * UltimateFxHost.Pulse(age, 1.3f)));

            for (int i = 0; i < TentacleCount; i++)
            {
                PlaceTentacle(pShow, i, age, k, pos, pitW, pitH, fade, opening);
            }

            for (int i = 0; i < MoteCount; i++)
            {
                PlaceMote(pShow, i, age, k, pos, pitH, fade);
            }
        }

        private static void PlaceTentacle(Show pShow, int pIndex, float pAge, float pK,
            Vector2 pPos, float pW, float pH, float pFade, float pOpening)
        {
            bool near = pIndex >= NearFrom;
            float h1 = UltimateFxHost.Hash01(pIndex * 91 + 7);
            float h2 = UltimateFxHost.Hash01(pIndex * 57 + 23);
            float h3 = UltimateFxHost.Hash01(pIndex * 33 + 5);

            // 触须从口沿上半圈伸出，向上/向外探
            float baseAng = 12f + (pIndex % NearFrom) * 52f + (near ? 10f : 0f);
            float angDeg = baseAng + (h1 - 0.5f) * 16f;
            float rad = angDeg * Mathf.Deg2Rad;

            float edgeX = Mathf.Cos(rad) * (pW * 0.30f);
            float edgeY = Mathf.Sin(rad) * (pH * 0.30f);

            float t0 = 0.14f + 0.32f * h2;
            float t1 = t0 + 0.52f + 0.34f * h3;
            float et = Mathf.Clamp01((pAge - t0) / Mathf.Max(0.001f, t1 - t0));
            float env = Mathf.Sin(et * Mathf.PI); // 0 → 1 → 0：伸出又缩回

            if (env <= 0.02f || pOpening <= 0.01f)
            {
                UltimateFxHost.Hide(pShow.Tentacles[pIndex]);
                return;
            }

            float reach = env * (near ? 1f : 0.74f) * (0.85f + 0.35f * h1);
            // 反向摆动：与旋涡转向相反，形成前后错动
            float sway = Mathf.Sin(pAge * 6.2f + pIndex * 1.7f) * 11f * env
                + Mathf.Sin(pAge * 2.3f + pIndex) * 5f;
            float rot = angDeg - 90f - sway;

            float lenWorld = (near ? 2.9f : 2.25f) * pK * reach;
            float alpha = pFade * pOpening * env * (near ? 1f : 0.82f);

            Vector2 basePos = pPos + new Vector2(edgeX, edgeY);
            // 宽高传同一个数 => 贴图等比缩放，旋转时不变形
            UltimateFxHost.Place(pShow.Tentacles[pIndex], basePos,
                lenWorld, lenWorld, rot, alpha);
        }

        private static void PlaceMote(Show pShow, int pIndex, float pAge, float pK,
            Vector2 pPos, float pH, float pFade)
        {
            bool near = pIndex >= NearMoteFrom;
            Vector2 seed = pShow.MoteSeed[pIndex];
            float h3 = UltimateFxHost.Hash01(pIndex * 29 + 13);

            float delay = 0.08f + 0.62f * seed.x;
            float fallDur = near ? (0.5f + 0.18f * h3) : (0.78f + 0.24f * h3);
            float t = (pAge - delay) / Mathf.Max(0.001f, fallDur);
            if (t <= 0f || t >= 1f)
            {
                UltimateFxHost.Hide(pShow.Motes[pIndex]);
                return;
            }

            float appear = UltimateFxHost.Smooth(Mathf.Clamp01(t * 6f));
            float vanish = 1f - UltimateFxHost.Smooth(Mathf.Clamp01((t - 0.66f) / 0.34f));
            float alpha = pFade * appear * vanish * (near ? 1f : 0.7f);

            // 从高处向下坠入深渊，而不是上浮
            float startY = pH * 0.5f + (near ? 3.6f : 2.9f) + seed.y * 1.6f;
            float endY = pH * 0.06f;
            float drop = UltimateFxHost.EaseIn(t);
            float y = Mathf.Lerp(startY, endY, drop);

            float spread = (seed.y * 2f - 1f) * (near ? 2.5f : 1.8f);
            float x = spread * (1f - drop) + Mathf.Sin(pAge * 7f + pIndex * 1.3f) * 0.1f * (1f - t);

            float size = (near ? 0.24f : 0.16f) * pK * (0.8f + 0.45f * seed.x);
            UltimateFxHost.Place(pShow.Motes[pIndex], pPos + new Vector2(x, y),
                size, size * 1.9f, 0f, alpha);
        }

        private static void HideAll(Show pShow)
        {
            UltimateFxHost.Hide(pShow.Shadow);
            UltimateFxHost.Hide(pShow.Halo);
            UltimateFxHost.Hide(pShow.Pit);
            UltimateFxHost.Hide(pShow.SwirlA);
            UltimateFxHost.Hide(pShow.SwirlB);
            UltimateFxHost.Hide(pShow.Crest);
            for (int i = 0; i < TentacleCount; i++) UltimateFxHost.Hide(pShow.Tentacles[i]);
            for (int i = 0; i < MoteCount; i++) UltimateFxHost.Hide(pShow.Motes[i]);
        }

        private static class Art
        {
            private static Sprite _shadow;
            private static Sprite _halo;
            private static Sprite _pit;
            private static Sprite _swirlA;
            private static Sprite _swirlB;
            private static Sprite _crest;
            private static Sprite _tentacle;
            private static Sprite _tentacleThin;
            private static Sprite _mote;

            // 深渊黑紫 #3A1A5C
            private const float PR = 0.227f;
            private const float PG = 0.102f;
            private const float PB = 0.361f;
            // 幽蓝 #5B3FA8
            private const float BR = 0.357f;
            private const float BG = 0.247f;
            private const float BB = 0.658f;

            internal static Sprite Shadow
            {
                get
                {
                    if (_shadow != null) return _shadow;
                    var c = new UltimateCanvas(256, 256);
                    // Shade 打底：暗影也有上亮下暗的体积，而非纯平涂
                    c.Shade(128f, 132f, 116f, 110f, 0.20f, 0f, 0.55f);
                    for (int y = 0; y < 256; y++)
                    {
                        for (int x = 0; x < 256; x++)
                        {
                            float dx = (x + 0.5f - 128f) / 126f;
                            float dy = (y + 0.5f - 128f) / 126f;
                            float d = Mathf.Sqrt(dx * dx + dy * dy);
                            if (d >= 1f) continue;
                            float a = (1f - d) * (1f - d) * 0.62f;
                            c.Blend(x, y, 0.02f, 0.01f, 0.03f, a);
                        }
                    }
                    _shadow = c.ToSprite(0.5f, 0.5f);
                    return _shadow;
                }
            }

            internal static Sprite Halo
            {
                get
                {
                    if (_halo != null) return _halo;
                    var c = new UltimateCanvas(512, 512);
                    c.Glow(256f, 256f, 252f, 1f, 1f, 1f, 0.55f);
                    c.Ring(256f, 256f, 236f, 9f, 1f, 1f, 1f, 0.45f);
                    _halo = c.ToSprite(0.5f, 0.5f);
                    return _halo;
                }
            }

            internal static Sprite Pit
            {
                get
                {
                    if (_pit != null) return _pit;
                    var c = new UltimateCanvas(512, 512);

                    // 外层暗紫柔光
                    c.Glow(256f, 256f, 256f, PR, PG, PB, 0.7f);

                    // 井壁：多层椭圆由外向内逐层加深，做体积渐变
                    c.Disc(256f, 256f, 236f, 236f, 0.150f, 0.060f, 0.250f, 0.97f);
                    c.Disc(256f, 256f, 214f, 214f, 0.120f, 0.048f, 0.205f, 0.98f);
                    c.Disc(256f, 256f, 190f, 190f, 0.092f, 0.036f, 0.160f, 1f);
                    c.Disc(256f, 256f, 164f, 164f, 0.062f, 0.023f, 0.110f, 1f);
                    c.Disc(256f, 256f, 136f, 136f, 0.036f, 0.012f, 0.066f, 1f);
                    c.Disc(256f, 256f, 106f, 106f, 0.014f, 0.004f, 0.026f, 1f);
                    // 中心纯黑，alpha=1，绝不透底
                    c.Disc(256f, 256f, 78f, 78f, 0f, 0f, 0f, 1f);

                    // 井壁圈层刻痕（叠在渐变上）
                    c.Ring(256f, 256f, 202f, 6f, 0.30f, 0.14f, 0.46f, 0.55f);
                    c.Ring(256f, 256f, 150f, 5f, 0.24f, 0.10f, 0.38f, 0.42f);

                    // 内沿亮紫 + 幽蓝冷边
                    c.Ring(256f, 256f, 228f, 9f, 0.42f, 0.20f, 0.62f, 0.9f);
                    c.Ring(256f, 256f, 234f, 3f, BR, BG, BB, 0.6f);

                    for (int i = 0; i < 6; i++)
                    {
                        c.Arc(256f, 256f, 219f, 7f, i * 60f + 12f, 30f,
                            0.52f, 0.28f, 0.78f, 0.45f);
                    }

                    _pit = c.ToSprite(0.5f, 0.5f);
                    return _pit;
                }
            }

            internal static Sprite SwirlA
            {
                get
                {
                    if (_swirlA != null) return _swirlA;
                    var c = new UltimateCanvas(384, 384);
                    c.Arc(192f, 192f, 158f, 11f, 10f, 112f, 0.46f, 0.27f, 0.72f, 0.82f);
                    c.Arc(192f, 192f, 120f, 9f, 150f, 100f, 0.42f, 0.24f, 0.66f, 0.72f);
                    c.Arc(192f, 192f, 84f, 7f, 250f, 84f, 0.38f, 0.21f, 0.60f, 0.62f);
                    c.Arc(192f, 192f, 52f, 5f, 322f, 120f, 0.34f, 0.18f, 0.54f, 0.55f);
                    _swirlA = c.ToSprite(0.5f, 0.5f);
                    return _swirlA;
                }
            }

            internal static Sprite SwirlB
            {
                get
                {
                    if (_swirlB != null) return _swirlB;
                    var c = new UltimateCanvas(384, 384);
                    c.Arc(192f, 192f, 170f, 9f, 72f, 92f, 0.36f, 0.20f, 0.58f, 0.62f);
                    c.Arc(192f, 192f, 138f, 8f, 200f, 108f, 0.33f, 0.17f, 0.52f, 0.55f);
                    c.Arc(192f, 192f, 100f, 6f, 284f, 88f, 0.30f, 0.15f, 0.47f, 0.5f);
                    _swirlB = c.ToSprite(0.5f, 0.5f);
                    return _swirlB;
                }
            }

            internal static Sprite Crest
            {
                get
                {
                    if (_crest != null) return _crest;
                    var c = new UltimateCanvas(512, 512);
                    c.Ring(256f, 256f, 231f, 4f, 1f, 1f, 1f, 0.85f);
                    for (int i = 0; i < 12; i++)
                    {
                        c.Arc(256f, 256f, 231f, 7f, i * 30f, 12f, 1f, 1f, 1f, 0.8f);
                    }
                    _crest = c.ToSprite(0.5f, 0.5f);
                    return _crest;
                }
            }

            internal static Sprite Tentacle
            {
                get
                {
                    if (_tentacle != null) return _tentacle;
                    _tentacle = MakeTentacle(96, 1f);
                    return _tentacle;
                }
            }

            internal static Sprite TentacleThin
            {
                get
                {
                    if (_tentacleThin != null) return _tentacleThin;
                    _tentacleThin = MakeTentacle(64, 0.62f);
                    return _tentacleThin;
                }
            }

            // 多段 Line 连成折线，逐段渐细；pScale 控制整体粗细（用于后批更细）
            internal static Sprite MakeTentacle(int pWidth, float pScale)
            {
                var c = new UltimateCanvas(pWidth, 320);
                float cx = pWidth * 0.5f;
                float[] xs = { 0f, 1f, 7f, -7f, 9f, -2f, 4f };
                float[] ys = { 4f, 58f, 110f, 162f, 214f, 264f, 314f };
                float[] wd = { 19f, 16f, 13f, 10f, 7.5f, 5f, 2.4f };

                for (int seg = 0; seg < 6; seg++)
                {
                    float ax = cx + xs[seg] * pScale;
                    float ay = ys[seg];
                    float bx = cx + xs[seg + 1] * pScale;
                    float by = ys[seg + 1];
                    for (int sub = 0; sub < 4; sub++)
                    {
                        float t0 = sub * 0.25f;
                        float t1 = (sub + 1) * 0.25f;
                        float px0 = Mathf.Lerp(ax, bx, t0);
                        float py0 = Mathf.Lerp(ay, by, t0);
                        float px1 = Mathf.Lerp(ax, bx, t1);
                        float py1 = Mathf.Lerp(ay, by, t1);
                        float w = Mathf.Lerp(wd[seg], wd[seg + 1], (t0 + t1) * 0.5f) * pScale;

                        c.Line(px0, py0, px1, py1, w * 2.0f, 0.16f, 0.07f, 0.26f, 0.28f);
                        c.Line(px0, py0, px1, py1, w, 0.50f, 0.30f, 0.76f, 0.96f);
                        c.Line(px0, py0, px1, py1, w * 0.42f, 0.80f, 0.62f, 0.98f, 0.85f);
                    }
                }

                c.Disc(cx, 8f, 14f * pScale, 9f * pScale, 0.30f, 0.15f, 0.46f, 0.9f);
                c.Glow(cx, 312f, 10f * pScale, 0.85f, 0.68f, 1f, 0.9f);
                return c.ToSprite(0.5f, 0f);
            }

            internal static Sprite Mote
            {
                get
                {
                    if (_mote != null) return _mote;
                    var c = new UltimateCanvas(32, 64);
                    c.Glow(16f, 32f, 15f, 0.62f, 0.40f, 0.92f, 0.85f);
                    c.Disc(16f, 32f, 5.5f, 8.5f, 0.74f, 0.54f, 1f, 0.98f);
                    c.Line(16f, 30f, 16f, 56f, 2.2f, 0.48f, 0.28f, 0.74f, 0.5f);
                    c.Disc(16f, 32f, 3f, 4f, 1f, 0.94f, 1f, 0.95f);
                    _mote = c.ToSprite(0.5f, 0.5f);
                    return _mote;
                }
            }

            internal static void Clear()
            {
                _shadow = null;
                _halo = null;
                _pit = null;
                _swirlA = null;
                _swirlB = null;
                _crest = null;
                _tentacle = null;
                _tentacleThin = null;
                _mote = null;
            }
        }
    }
}
