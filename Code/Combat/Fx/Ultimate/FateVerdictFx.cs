using System.Collections.Generic;
using UnityEngine;

namespace Code.Combat.Fx
{
    public static class FateVerdictFx
    {
        // 起手15% → 蓄力25% → 释放40% → 余韵20%
        private const float Duration = 1.36f;
        private const int LineCount = 8;
        private const int DustCount = 10;
        private const int EmberCount = 7;
        private const int ShardCount = 10;

        private sealed class Show
        {
            public Vector2 Pos;
            public float Age;
            public float Scale;
            public GameObject Root;
            public SpriteRenderer Shadow;
            public SpriteRenderer Maw;
            public SpriteRenderer Halo;
            public SpriteRenderer BalGhost;
            public SpriteRenderer Bal;
            public SpriteRenderer GearGhostA;
            public SpriteRenderer GearGhostB;
            public SpriteRenderer GearA;
            public SpriteRenderer GearB;
            public SpriteRenderer WaveA;
            public SpriteRenderer WaveB;
            public SpriteRenderer Star;
            public SpriteRenderer Trail;
            public SpriteRenderer Flash;
            public SpriteRenderer[] Lines;
            public SpriteRenderer[] Dust;
            public SpriteRenderer[] Ember;
            public SpriteRenderer[] Shards;
            public Vector2[] Seed;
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

        private static SpriteRenderer Part(GameObject pGroup, string pName, int pOrder, Sprite pSprite)
        {
            SpriteRenderer sr = UltimateFxHost.Add(pGroup, pName, pOrder);
            sr.sprite = pSprite;
            return sr;
        }

        private static bool Build(Show pShow)
        {
            var go = UltimateFxHost.NewGroup("GeneFateVerdict");
            pShow.Root = go;

            pShow.Shadow = Part(go, "balShadow", UltimateFxHost.OrderGround, Art.Shadow);
            pShow.Halo = Part(go, "halo", UltimateFxHost.OrderGround, Art.Ring);
            pShow.Maw = Part(go, "maw", UltimateFxHost.OrderShadow, Art.Maw);

            pShow.GearGhostA = Part(go, "gearGhostA", UltimateFxHost.OrderMid, Art.GearGhost);
            pShow.GearGhostB = Part(go, "gearGhostB", UltimateFxHost.OrderMid, Art.GearGhost);
            pShow.BalGhost = Part(go, "balGhost", UltimateFxHost.OrderMid, Art.BalanceGhost);

            pShow.GearA = Part(go, "gearA", UltimateFxHost.OrderNear, Art.Gear);
            pShow.GearB = Part(go, "gearB", UltimateFxHost.OrderNear, Art.Gear);
            pShow.Bal = Part(go, "balance", UltimateFxHost.OrderNear, Art.Balance);

            pShow.Trail = Part(go, "starTrail", UltimateFxHost.OrderFront, Art.Star);
            pShow.WaveA = Part(go, "waveA", UltimateFxHost.OrderFront, Art.Ring);
            pShow.WaveB = Part(go, "waveB", UltimateFxHost.OrderFront, Art.Ring);

            pShow.Star = Part(go, "star", UltimateFxHost.OrderTop, Art.Star);
            pShow.Flash = Part(go, "flash", UltimateFxHost.OrderTop, Art.Impact);

            pShow.Lines = new SpriteRenderer[LineCount];
            for (int i = 0; i < LineCount; i++)
                pShow.Lines[i] = Part(go, "cause" + i, UltimateFxHost.OrderFront, Art.CausalLine);

            pShow.Seed = new Vector2[DustCount + EmberCount + ShardCount];

            pShow.Dust = new SpriteRenderer[DustCount];
            for (int i = 0; i < DustCount; i++)
            {
                SpriteRenderer sr = Part(go, "dust" + i, UltimateFxHost.OrderNear, Art.Mote);
                sr.color = new Color(0.96f, 0.90f, 0.66f, 1f); // 米金 #F5E6A8
                pShow.Dust[i] = sr;
                pShow.Seed[i] = new Vector2(UltimateFxHost.Hash01(i * 23 + 5) * 2f - 1f,
                    0.3f + UltimateFxHost.Hash01(i * 47 + 11) * 0.7f);
            }

            pShow.Ember = new SpriteRenderer[EmberCount];
            for (int i = 0; i < EmberCount; i++)
            {
                SpriteRenderer sr = Part(go, "ember" + i, UltimateFxHost.OrderMid, Art.Mote);
                sr.color = new Color(1f, 0.23f, 0.23f, 1f); // 因果红 #FF3B3B
                pShow.Ember[i] = sr;
                int si = DustCount + i;
                pShow.Seed[si] = new Vector2(UltimateFxHost.Hash01(i * 61 + 19) * 2f - 1f,
                    0.2f + UltimateFxHost.Hash01(i * 83 + 29) * 0.8f);
            }

            pShow.Shards = new SpriteRenderer[ShardCount];
            for (int i = 0; i < ShardCount; i++)
            {
                pShow.Shards[i] = Part(go, "shard" + i, UltimateFxHost.OrderTop, Art.Shard);
                int si = DustCount + EmberCount + i;
                pShow.Seed[si] = new Vector2(UltimateFxHost.Hash01(i * 71 + 3) * 360f,
                    0.5f + UltimateFxHost.Hash01(i * 37 + 17) * 0.9f);
            }
            return true;
        }

        private static void Place(Show pShow)
        {
            float age = pShow.Age;
            float k = pShow.Scale;
            Vector2 pos = pShow.Pos;

            float rise = UltimateFxHost.Smooth(Mathf.InverseLerp(0f, 0.18f, age));
            float lockT = UltimateFxHost.Smooth(Mathf.InverseLerp(0.05f, 0.58f, age));
            float shatter = UltimateFxHost.Smooth(Mathf.InverseLerp(1.08f, 1.28f, age));
            float mawOpen = UltimateFxHost.Smooth(Mathf.InverseLerp(0.50f, 0.64f, age));
            float mawClose = UltimateFxHost.Smooth(Mathf.InverseLerp(1.02f, 1.24f, age));

            // ── 起手：天平与齿轮虚影，缓慢对位 ──
            float sway = Mathf.Sin(age * 2.2f) * Mathf.Lerp(4.6f, 1.1f, lockT);
            float balRot = Mathf.Lerp(-11f, 0f, lockT) + sway;
            float balScale = Mathf.Lerp(1.26f, 1f, lockT) * k;
            Vector2 balPos = pos + new Vector2(0.03f * Mathf.Sin(age * 1.4f),
                2.58f + 0.09f * Mathf.Sin(age * 1.9f));
            float balA = rise * (1f - shatter);
            UltimateFxHost.Place(pShow.Bal, balPos, 2.95f * balScale, 2.95f * balScale,
                balRot, balA);
            UltimateFxHost.Place(pShow.BalGhost, balPos + new Vector2(0.05f, 0.06f),
                3.40f * balScale, 3.40f * balScale, balRot * 0.86f - 3f, balA * 0.36f);

            float spin = age * 46f;
            float gScale = Mathf.Lerp(1.20f, 1f, lockT) * k;
            Vector2 gPos = pos + new Vector2(0f, 2.66f);
            float gA = rise * (1f - shatter);
            UltimateFxHost.Place(pShow.GearA, gPos, 2.94f * gScale, 2.94f * gScale,
                spin, gA * 0.95f);
            UltimateFxHost.Place(pShow.GearGhostA, gPos, 3.38f * gScale, 3.38f * gScale,
                -spin * 0.6f, gA * 0.30f);
            UltimateFxHost.Place(pShow.GearB, pos + new Vector2(1.24f, 1.58f),
                1.18f * gScale, 1.18f * gScale, -spin * 1.7f + 18f, gA * 0.85f);
            UltimateFxHost.Place(pShow.GearGhostB, pos + new Vector2(-1.20f, 1.74f),
                1.46f * gScale, 1.46f * gScale, spin * 1.2f, gA * 0.26f);

            // 悬空天平的贴地投影（锚点）
            UltimateFxHost.Place(pShow.Shadow, pos + new Vector2(0f, 0.02f),
                2.62f * k, 1.02f * k, 0f, 0.58f * rise * (1f - shatter));

            // ── 蓄力：因果线从四周绷紧汇聚 ──
            float knot = UltimateFxHost.Smooth(Mathf.InverseLerp(0.16f, 0.54f, age));
            float lineA = Mathf.Clamp01(Mathf.InverseLerp(0.14f, 0.24f, age))
                * (1f - Mathf.Clamp01(Mathf.InverseLerp(0.70f, 0.86f, age)));
            Vector2 hub = pos + new Vector2(0f, 0.96f);
            for (int i = 0; i < LineCount; i++)
            {
                float h1 = UltimateFxHost.Hash01(i * 31 + 7);
                float h2 = UltimateFxHost.Hash01(i * 57 + 13);
                float ang = (i * (360f / LineCount) + 18f + h1 * 15f) * Mathf.Deg2Rad;
                float len = Mathf.Lerp(5.2f + h2 * 2.3f, 0.44f, knot) * k;
                float vib = Mathf.Sin(age * 41f + i * 2.1f) * 0.05f * (1f - knot * 0.35f);
                float px = -Mathf.Sin(ang);
                float py = Mathf.Cos(ang);
                var from = new Vector2(
                    hub.x + Mathf.Cos(ang) * len + px * vib,
                    hub.y + Mathf.Sin(ang) * len * 0.62f + py * vib);
                float rot = Mathf.Atan2(hub.y - from.y, hub.x - from.x) * Mathf.Rad2Deg;
                float w = Vector2.Distance(from, hub) + 0.06f;
                float a = lineA * (0.60f + 0.40f * UltimateFxHost.Pulse(age * 5.5f + h1, 1.4f));
                UltimateFxHost.Place(pShow.Lines[i], from, w, 0.20f * k, rot, a);
            }

            // ── 释放：黑色因果口 ──
            float mawS = Mathf.Lerp(0.12f, 1f, mawOpen) * (1f - mawClose * 0.96f);
            float mawA = mawOpen * (1f - mawClose);
            if (mawA <= 0.004f)
            {
                UltimateFxHost.Hide(pShow.Maw);
            }
            else
            {
                UltimateFxHost.Place(pShow.Maw, pos + new Vector2(0f, 0.16f),
                    3.52f * k * mawS, 1.52f * k * mawS, 0f, mawA);
            }

            // ── 释放：坠落裁决星（拖尾 + 落地光环） ──
            if (age >= 0.42f && age < 0.625f)
            {
                float pre = Mathf.InverseLerp(0.42f, 0.50f, age);
                float drop = UltimateFxHost.EaseIn(Mathf.Clamp01(Mathf.InverseLerp(0.50f, 0.62f, age)));
                float y = Mathf.Lerp(9.6f, 0.14f, drop);
                float w = 0.90f * Mathf.Lerp(0.45f, 1f, pre) * k;
                float h = Mathf.Lerp(3.0f, 4.5f, pre) * k;
                UltimateFxHost.Place(pShow.Star, pos + new Vector2(0f, y), w, h, 0f, 1f);
                UltimateFxHost.Place(pShow.Trail, pos + new Vector2(0f, y + 0.5f),
                    w * 1.6f, h * 1.55f, 0f, 0.20f * pre);
            }
            else
            {
                UltimateFxHost.Hide(pShow.Star);
                UltimateFxHost.Hide(pShow.Trail);
            }

            // ── 释放：落地闪光 + 金红冲击波 ──
            float flash = Mathf.InverseLerp(0.62f, 0.82f, age);
            if (flash > 0f && flash < 1f)
            {
                float fs = Mathf.Lerp(1.3f, 3.4f, UltimateFxHost.EaseOut(flash)) * k;
                UltimateFxHost.Place(pShow.Flash, pos + new Vector2(0f, 0.34f),
                    fs, fs * 0.52f, 0f, (1f - flash) * (1f - flash) * 0.96f);
            }
            else
            {
                UltimateFxHost.Hide(pShow.Flash);
            }

            float halo = UltimateFxHost.EaseOut(Mathf.InverseLerp(0.62f, 0.96f, age));
            if (halo > 0f)
            {
                float hr = Mathf.Lerp(0.4f, 3.3f, halo) * k;
                UltimateFxHost.Place(pShow.Halo, pos + new Vector2(0f, 0.10f),
                    hr * 2f, hr * 0.84f, 0f, (1f - halo) * 0.9f);
            }
            else
            {
                UltimateFxHost.Hide(pShow.Halo);
            }

            float w1 = UltimateFxHost.EaseOut(Mathf.InverseLerp(0.64f, 1.02f, age));
            UltimateFxHost.Place(pShow.WaveA, pos + new Vector2(0f, 0.52f),
                Mathf.Lerp(0.7f, 6.4f, w1) * 2f * k, Mathf.Lerp(0.7f, 6.4f, w1) * 0.92f * k,
                0f, (1f - w1) * 0.88f);

            float w2 = UltimateFxHost.EaseOut(Mathf.InverseLerp(0.70f, 1.10f, age));
            UltimateFxHost.Place(pShow.WaveB, pos + new Vector2(0f, 0.42f),
                Mathf.Lerp(0.5f, 4.4f, w2) * 2f * k, Mathf.Lerp(0.5f, 4.4f, w2) * 0.86f * k,
                0f, (1f - w2) * 0.66f);

            // ── 余韵：金尘（近/亮/快）与红色余烬（远/暗/慢） ──
            for (int i = 0; i < DustCount; i++)
            {
                float d0 = 0.96f + 0.10f * UltimateFxHost.Hash01(i * 17 + 5);
                float life = Mathf.Clamp01((age - d0) / Mathf.Max(0.001f, Duration - d0));
                if (life <= 0f)
                {
                    UltimateFxHost.Hide(pShow.Dust[i]);
                    continue;
                }
                Vector2 sd = pShow.Seed[i];
                float ly = 0.12f + life * (2.6f + sd.y * 1.8f);
                float lx = sd.x * (0.25f + life * 0.85f) + Mathf.Sin(age * 5.1f + i * 1.9f) * 0.10f;
                float size = (0.20f + 0.10f * sd.y) * k;
                UltimateFxHost.Place(pShow.Dust[i], pos + new Vector2(lx, ly),
                    size, size, age * 40f + i * 30f,
                    (1f - life) * (1f - life) * 0.95f);
            }

            for (int i = 0; i < EmberCount; i++)
            {
                float d0 = 0.82f + 0.12f * UltimateFxHost.Hash01(i * 29 + 9);
                float life = Mathf.Clamp01((age - d0) / Mathf.Max(0.001f, Duration - d0));
                if (life <= 0f)
                {
                    UltimateFxHost.Hide(pShow.Ember[i]);
                    continue;
                }
                Vector2 sd = pShow.Seed[DustCount + i];
                float ly = 0.10f + life * (1.7f + sd.y * 1.1f);
                float lx = sd.x * (0.2f + life * 0.55f) + Mathf.Sin(age * 3.2f + i * 2.7f) * 0.08f;
                float size = (0.11f + 0.05f * sd.y) * k;
                UltimateFxHost.Place(pShow.Ember[i], pos + new Vector2(lx, ly),
                    size, size, -age * 26f - i * 17f, (1f - life) * 0.72f);
            }

            // ── 收尾：齿轮虚影碎成线条淡出 ──
            for (int i = 0; i < ShardCount; i++)
            {
                if (shatter <= 0f || shatter >= 1f)
                {
                    UltimateFxHost.Hide(pShow.Shards[i]);
                    continue;
                }
                Vector2 sd = pShow.Seed[DustCount + EmberCount + i];
                float ang = sd.x * Mathf.Deg2Rad;
                float dist = (0.2f + shatter * (1.7f + sd.y * 1.9f)) * k;
                Vector2 c0 = pos + new Vector2(0f, 2.66f);
                var p0 = new Vector2(c0.x + Mathf.Cos(ang) * dist, c0.y + Mathf.Sin(ang) * dist);
                float len = 0.62f * k * (1f - 0.3f * shatter);
                UltimateFxHost.Place(pShow.Shards[i], p0, len, 0.11f * k,
                    sd.x + shatter * 150f, (1f - shatter) * 0.92f);
            }
        }

        private static class Art
        {
            private static Sprite _balance;
            private static Sprite _balanceGhost;
            private static Sprite _gear;
            private static Sprite _gearGhost;
            private static Sprite _causalLine;
            private static Sprite _maw;
            private static Sprite _star;
            private static Sprite _ring;
            private static Sprite _impact;
            private static Sprite _mote;
            private static Sprite _shard;
            private static Sprite _shadow;

            // 黑金线框：黑描边 + 暗金正线 + 细高光；ghost 为后层暗金虚影
            private static void Wire(UltimateCanvas c, float x0, float y0, float x1, float y1,
                float w, float a, bool pGhost)
            {
                if (pGhost)
                {
                    c.Line(x0, y0, x1, y1, w * 3.2f, 0.95f, 0.76f, 0.36f, a * 0.20f);
                    c.Line(x0, y0, x1, y1, w, 1f, 0.92f, 0.66f, a * 0.55f);
                    return;
                }
                c.Line(x0, y0, x1, y1, w + 2.6f, 0.02f, 0.02f, 0.02f, a);
                c.Line(x0, y0, x1, y1, w, 0.79f, 0.62f, 0.14f, a);
                c.Line(x0, y0, x1, y1, w * 0.34f, 1f, 0.96f, 0.74f, a * 0.70f);
            }

            private static void WireArc(UltimateCanvas c, float cx, float cy, float r, float th,
                float pStart, float pSweep, float a, bool pGhost)
            {
                if (pGhost)
                {
                    c.Arc(cx, cy, r, th * 3f, pStart, pSweep, 0.95f, 0.76f, 0.36f, a * 0.22f);
                    c.Arc(cx, cy, r, th, pStart, pSweep, 1f, 0.92f, 0.66f, a * 0.60f);
                    return;
                }
                c.Arc(cx, cy, r, th + 2.6f, pStart, pSweep, 0.02f, 0.02f, 0.02f, a);
                c.Arc(cx, cy, r, th, pStart, pSweep, 0.79f, 0.62f, 0.14f, a);
                c.Arc(cx, cy, r, th * 0.34f, pStart, pSweep, 1f, 0.96f, 0.74f, a * 0.70f);
            }

            private static void BuildBalance(UltimateCanvas c, bool pGhost)
            {
                const float cx = 128f;
                Wire(c, cx, 52f, cx, 196f, 7.5f, 1f, pGhost);       // 立柱
                Wire(c, 94f, 52f, 162f, 52f, 9f, 1f, pGhost);        // 底座
                Wire(c, 34f, 196f, 222f, 196f, 8f, 1f, pGhost);      // 横梁
                Wire(c, cx, 196f, cx, 227f, 5f, 1f, pGhost);         // 顶饰
                Wire(c, cx, 227f, cx - 10f, 212f, 3f, 0.9f, pGhost);
                Wire(c, cx, 227f, cx + 10f, 212f, 3f, 0.9f, pGhost);
                Wire(c, cx, 196f, cx, 169f, 3f, 0.65f, pGhost);      // 指针
                float px0 = 44f;
                float px1 = 212f;
                for (int i = 0; i < 2; i++)
                {
                    float x = i == 0 ? px0 : px1;
                    Wire(c, x, 196f, x - 19f, 151f, 3f, 0.9f, pGhost);   // 吊链
                    Wire(c, x, 196f, x + 19f, 151f, 3f, 0.9f, pGhost);
                    Wire(c, x - 19f, 151f, x + 19f, 151f, 3.4f, 0.85f, pGhost);
                    WireArc(c, x, 151f, 19f, 4.2f, 180f, 180f, 1f, pGhost); // 盘底
                    WireArc(c, x, 151f, 12f, 2.2f, 190f, 160f, 0.5f, pGhost);
                }
                if (pGhost)
                {
                    c.Glow(cx, 196f, 104f, 1f, 0.86f, 0.50f, 0.20f);
                    c.Glow(px0, 152f, 46f, 1f, 0.82f, 0.44f, 0.24f);
                    c.Glow(px1, 152f, 46f, 1f, 0.82f, 0.44f, 0.24f);
                }
            }

            private static void BuildGear(UltimateCanvas c, bool pGhost)
            {
                const float cx = 128f;
                const float cy = 128f;
                const int teeth = 12;
                const float rootR = 84f;
                const float tipR = 112f;
                const float hw = 4.6f;
                float seg = 360f / teeth;
                for (int i = 0; i < teeth; i++)
                {
                    float a0 = i * seg + 16f;
                    float xa = cx + Mathf.Cos((a0 - hw) * Mathf.Deg2Rad) * rootR;
                    float ya = cy + Mathf.Sin((a0 - hw) * Mathf.Deg2Rad) * rootR;
                    float xb = cx + Mathf.Cos((a0 - hw * 0.55f) * Mathf.Deg2Rad) * tipR;
                    float yb = cy + Mathf.Sin((a0 - hw * 0.55f) * Mathf.Deg2Rad) * tipR;
                    float xc = cx + Mathf.Cos((a0 + hw * 0.55f) * Mathf.Deg2Rad) * tipR;
                    float yc = cy + Mathf.Sin((a0 + hw * 0.55f) * Mathf.Deg2Rad) * tipR;
                    float xd = cx + Mathf.Cos((a0 + hw) * Mathf.Deg2Rad) * rootR;
                    float yd = cy + Mathf.Sin((a0 + hw) * Mathf.Deg2Rad) * rootR;
                    Wire(c, xa, ya, xb, yb, 5.2f, 1f, pGhost);   // 齿左腰
                    Wire(c, xb, yb, xc, yc, 5.2f, 1f, pGhost);   // 齿顶
                    Wire(c, xc, yc, xd, yd, 5.2f, 1f, pGhost);   // 齿右腰
                    WireArc(c, cx, cy, rootR, 6f, a0 + hw + 1.2f, seg - 2f * hw - 2.4f, 1f, pGhost);
                }
                WireArc(c, cx, cy, 70f, 5f, 0f, 360f, 0.95f, pGhost);
                WireArc(c, cx, cy, 61f, 2.4f, 0f, 360f, 0.55f, pGhost);
                for (int i = 0; i < 6; i++)
                {
                    float a = (i * 60f + 8f) * Mathf.Deg2Rad;
                    Wire(c, cx + Mathf.Cos(a) * 24f, cy + Mathf.Sin(a) * 24f,
                        cx + Mathf.Cos(a) * 56f, cy + Mathf.Sin(a) * 56f, 4f, 0.85f, pGhost);
                }
                WireArc(c, cx, cy, 26f, 6f, 0f, 360f, 1f, pGhost);   // 轮毂
                WireArc(c, cx, cy, 12f, 4f, 0f, 360f, 0.9f, pGhost);
                c.Disc(cx, cy, 7f, 7f, pGhost ? 1f : 0.86f, pGhost ? 0.86f : 0.68f,
                    pGhost ? 0.42f : 0.16f, 0.95f);
                if (pGhost) c.Glow(cx, cy, 122f, 1f, 0.82f, 0.42f, 0.20f);
            }

            internal static Sprite Balance
            {
                get
                {
                    if (_balance != null) return _balance;
                    var c = new UltimateCanvas(256, 256);
                    BuildBalance(c, false);
                    _balance = c.ToSprite(0.5f, 0.5f);
                    return _balance;
                }
            }

            internal static Sprite BalanceGhost
            {
                get
                {
                    if (_balanceGhost != null) return _balanceGhost;
                    var c = new UltimateCanvas(256, 256);
                    BuildBalance(c, true);
                    _balanceGhost = c.ToSprite(0.5f, 0.5f);
                    return _balanceGhost;
                }
            }

            internal static Sprite Gear
            {
                get
                {
                    if (_gear != null) return _gear;
                    var c = new UltimateCanvas(256, 256);
                    BuildGear(c, false);
                    _gear = c.ToSprite(0.5f, 0.5f);
                    return _gear;
                }
            }

            internal static Sprite GearGhost
            {
                get
                {
                    if (_gearGhost != null) return _gearGhost;
                    var c = new UltimateCanvas(256, 256);
                    BuildGear(c, true);
                    _gearGhost = c.ToSprite(0.5f, 0.5f);
                    return _gearGhost;
                }
            }

            // 因果线：细而硬，折线段构成细小锯齿
            internal static Sprite CausalLine
            {
                get
                {
                    if (_causalLine != null) return _causalLine;
                    var c = new UltimateCanvas(256, 24);
                    float px = 2f;
                    float py = 12f;
                    int step = 0;
                    while (px < 252f)
                    {
                        float seg = 9f + UltimateFxHost.Hash01(step * 13 + 3) * 8f;
                        float amp = (step % 2 == 0 ? 1f : -1f)
                            * (3.4f + UltimateFxHost.Hash01(step * 29 + 7) * 2.4f);
                        float nx = Mathf.Min(253f, px + seg);
                        float ny = Mathf.Clamp(12f + amp, 3f, 21f);
                        Jag(c, px, py, nx, ny);
                        px = nx;
                        py = ny;
                        step++;
                    }
                    c.Glow(8f, 12f, 9f, 1f, 0.36f, 0.36f, 0.60f);
                    c.Glow(248f, 12f, 8f, 1f, 0.52f, 0.52f, 0.50f);
                    _causalLine = c.ToSprite(0f, 0.5f);
                    return _causalLine;
                }
            }

            private static void Jag(UltimateCanvas c, float x0, float y0, float x1, float y1)
            {
                c.Line(x0, y0, x1, y1, 7.0f, 0.20f, 0.02f, 0.02f, 0.50f);  // 暗红硬边
                c.Line(x0, y0, x1, y1, 3.2f, 0.74f, 0.10f, 0.10f, 0.95f);  // 主体
                c.Line(x0, y0, x1, y1, 1.5f, 1f, 0.42f, 0.36f, 1f);         // 亮芯
            }

            // 黑色因果口：纯黑内核 + 锯齿边 + 放射裂
            internal static Sprite Maw
            {
                get
                {
                    if (_maw != null) return _maw;
                    var c = new UltimateCanvas(256, 160);
                    const float cx = 128f;
                    const float cy = 80f;
                    const float rx = 90f;
                    const float ry = 34f;
                    c.Shade(cx, cy, rx, ry, 0f, 0f, 1f);
                    for (int i = 0; i < 24; i++)
                    {
                        float a = i * (Mathf.PI * 2f / 24f);
                        float jag = 1.02f + UltimateFxHost.Hash01(i * 41 + 9) * 0.22f;
                        float x1 = cx + Mathf.Cos(a) * rx * 0.98f;
                        float y1 = cy + Mathf.Sin(a) * ry * 1.02f;
                        float x2 = cx + Mathf.Cos(a + 0.05f) * rx * jag;
                        float y2 = cy + Mathf.Sin(a + 0.05f) * ry * jag * 1.28f;
                        c.Line(x1, y1, x2, y2, 6f, 0f, 0f, 0f, 1f);
                    }
                    for (int i = 0; i < 8; i++)
                    {
                        float a = i * (Mathf.PI * 2f / 8f) + 0.35f;
                        float x1 = cx + Mathf.Cos(a) * rx * 0.9f;
                        float y1 = cy + Mathf.Sin(a) * ry * 0.9f;
                        float x2 = cx + Mathf.Cos(a) * rx * 1.55f;
                        float y2 = cy + Mathf.Sin(a) * ry * 1.9f;
                        c.Line(x1, y1, x2, y2, 4.4f, 0f, 0f, 0f, 1f);
                        c.Line(x1, y1, x2, y2, 1.6f, 0.55f, 0.06f, 0.06f, 0.55f);
                    }
                    for (int i = 0; i < 32; i++)
                    {
                        float a0 = i * (Mathf.PI * 2f / 32f);
                        float a1 = a0 + Mathf.PI * 2f / 32f * 1.05f;
                        c.Line(cx + Mathf.Cos(a0) * rx * 1.05f, cy + Mathf.Sin(a0) * ry * 1.12f,
                            cx + Mathf.Cos(a1) * rx * 1.05f, cy + Mathf.Sin(a1) * ry * 1.12f,
                            1.8f, 1f, 0.23f, 0.23f, 0.45f);
                    }
                    _maw = c.ToSprite(0.5f, 0.5f);
                    return _maw;
                }
            }

            // 裁决坠星：底部亮核 + 长拖尾 + 体积球
            internal static Sprite Star
            {
                get
                {
                    if (_star != null) return _star;
                    var c = new UltimateCanvas(160, 320);
                    const float hx = 80f;
                    const float hy = 30f;
                    c.Glow(hx, hy + 16f, 78f, 1f, 0.22f, 0.18f, 0.30f);
                    for (int y = 22; y < 316; y++)
                    {
                        float t = (y - 22f) / 292f;
                        float half = 26f * Mathf.Pow(1f - t, 1.6f) + 2.2f;
                        for (int x = 0; x < 160; x++)
                        {
                            float dx = Mathf.Abs(x + 0.5f - hx);
                            if (dx > half) continue;
                            float core = Mathf.Clamp01(1f - dx / (half * 0.45f + 0.6f));
                            float a = (1f - t) * (1f - t) * 0.85f;
                            c.Blend(x, y, 1f, 0.86f - 0.24f * t, 0.44f - 0.24f * t,
                                a * (0.35f + 0.65f * core));
                        }
                    }
                    c.Shade(hx, hy + 6f, 30f, 30f, 0.52f, 0.02f, 1f);
                    c.Glow(hx, hy + 4f, 48f, 1f, 0.72f, 0.24f, 0.85f);
                    c.Glow(hx, hy, 30f, 1f, 0.95f, 0.62f, 1f);
                    c.Disc(hx, hy + 2f, 13f, 13f, 1f, 1f, 1f, 1f);
                    c.Disc(hx, hy + 2f, 7f, 7f, 1f, 1f, 1f, 1f);
                    c.Star(hx, hy + 2f, 66f, 8, 14f, 1f, 0.95f, 0.72f, 0.75f);
                    _star = c.ToSprite(0.5f, 0f);
                    return _star;
                }
            }

            // 金红冲击环
            internal static Sprite Ring
            {
                get
                {
                    if (_ring != null) return _ring;
                    var c = new UltimateCanvas(256, 256);
                    c.Glow(128f, 128f, 118f, 1f, 0.55f, 0.20f, 0.16f);
                    c.Ring(128f, 128f, 100f, 13f, 1f, 0.78f, 0.30f, 0.95f);
                    c.Ring(128f, 128f, 100f, 5f, 1f, 0.95f, 0.70f, 0.95f);
                    c.Ring(128f, 128f, 84f, 4.2f, 1f, 0.30f, 0.26f, 0.85f);
                    c.Ring(128f, 128f, 74f, 2.2f, 1f, 0.45f, 0.35f, 0.50f);
                    for (int i = 0; i < 16; i++)
                    {
                        float a = (i * 22.5f + 6f) * Mathf.Deg2Rad;
                        float r1 = 104f + UltimateFxHost.Hash01(i * 19 + 3) * 6f;
                        float r2 = r1 + 6f + UltimateFxHost.Hash01(i * 33 + 11) * 12f;
                        c.Line(128f + Mathf.Cos(a) * r1, 128f + Mathf.Sin(a) * r1,
                            128f + Mathf.Cos(a) * r2, 128f + Mathf.Sin(a) * r2,
                            1.6f, 1f, 0.86f, 0.52f, 0.40f);
                    }
                    _ring = c.ToSprite(0.5f, 0.5f);
                    return _ring;
                }
            }

            // 落地爆闪：白核 + 金星芒 + 柔光
            internal static Sprite Impact
            {
                get
                {
                    if (_impact != null) return _impact;
                    var c = new UltimateCanvas(256, 256);
                    c.Glow(128f, 128f, 126f, 1f, 0.52f, 0.20f, 0.34f);
                    c.Star(128f, 128f, 124f, 10, 22f, 1f, 0.92f, 0.62f, 0.85f);
                    c.Glow(128f, 128f, 78f, 1f, 0.90f, 0.60f, 0.92f);
                    c.Disc(128f, 128f, 30f, 30f, 1f, 0.98f, 0.86f, 1f);
                    c.Disc(128f, 128f, 15f, 15f, 1f, 1f, 1f, 1f);
                    _impact = c.ToSprite(0.5f, 0.5f);
                    return _impact;
                }
            }

            // 金尘/余烬（白色贴图，靠 SpriteRenderer.color 染色）
            internal static Sprite Mote
            {
                get
                {
                    if (_mote != null) return _mote;
                    var c = new UltimateCanvas(32, 32);
                    c.Glow(16f, 16f, 15f, 1f, 1f, 1f, 0.95f);
                    c.Disc(16f, 16f, 5.5f, 5.5f, 1f, 1f, 1f, 1f);
                    c.Disc(16f, 16f, 3f, 3f, 1f, 1f, 1f, 1f);
                    _mote = c.ToSprite(0.5f, 0.5f);
                    return _mote;
                }
            }

            // 齿轮碎片：细长金线
            internal static Sprite Shard
            {
                get
                {
                    if (_shard != null) return _shard;
                    var c = new UltimateCanvas(96, 12);
                    c.Line(4f, 6f, 92f, 6f, 7f, 0.05f, 0.04f, 0.02f, 0.90f);
                    c.Line(4f, 6f, 92f, 6f, 3.4f, 0.85f, 0.68f, 0.18f, 1f);
                    c.Line(10f, 6f, 88f, 6f, 1.2f, 1f, 0.94f, 0.66f, 0.90f);
                    c.Glow(90f, 6f, 7f, 1f, 0.90f, 0.55f, 0.80f);
                    _shard = c.ToSprite(0.5f, 0.5f);
                    return _shard;
                }
            }

            // 悬空天平的地面投影（软黑椭圆）
            internal static Sprite Shadow
            {
                get
                {
                    if (_shadow != null) return _shadow;
                    var c = new UltimateCanvas(192, 80);
                    for (int i = 0; i < 10; i++)
                    {
                        float t = i / 9f;
                        float f = 1f - t * 0.72f;
                        c.Disc(96f, 40f, 88f * f, 32f * f, 0f, 0f, 0f, 0.12f);
                    }
                    _shadow = c.ToSprite(0.5f, 0.5f);
                    return _shadow;
                }
            }

            internal static void Clear()
            {
                _balance = null;
                _balanceGhost = null;
                _gear = null;
                _gearGhost = null;
                _causalLine = null;
                _maw = null;
                _star = null;
                _ring = null;
                _impact = null;
                _mote = null;
                _shard = null;
                _shadow = null;
            }
        }
    }
}
