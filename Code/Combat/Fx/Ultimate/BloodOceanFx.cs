using System.Collections.Generic;
using UnityEngine;

namespace Code.Combat.Fx
{
    // 血海无涯：血泊铺地 → 三层血浪依次立起 → 砸落飞溅见骨 → 回缩留痕冒蒸汽。
    // 血浪用「亮面 + 暗面 + 交界高光」三段垂直渐变表现厚度，三层分别压 Mid/Near/Front。
    public static class BloodOceanFx
    {
        private const float Duration = 1.25f;

        private const int WaveCount = 3;
        private const int DropNearCount = 7;
        private const int DropFarCount = 6;
        private const int BoneCount = 3;
        private const int GhostCount = 2;
        private const int SteamCount = 4;
        private const int BubbleCount = 6;

        private sealed class Show
        {
            public Vector2 Pos;
            public float Age;
            public float Scale;
            public GameObject Root;
            public SpriteRenderer Pool;
            public SpriteRenderer Stain;
            public SpriteRenderer Ripple;
            public SpriteRenderer[] Waves;
            public SpriteRenderer[] DropsNear;
            public SpriteRenderer[] DropsFar;
            public SpriteRenderer[] Bones;
            public SpriteRenderer[] Ghosts;
            public SpriteRenderer[] Steam;
            public SpriteRenderer[] Bubbles;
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
            var go = UltimateFxHost.NewGroup("GeneBloodOcean");
            pShow.Root = go;

            // 地面层
            pShow.Pool = UltimateFxHost.Add(go, "pool", UltimateFxHost.OrderGround);
            pShow.Pool.sprite = Art.Pool;

            pShow.Stain = UltimateFxHost.Add(go, "stain", UltimateFxHost.OrderGround);
            pShow.Stain.sprite = Art.Stain;

            pShow.Ripple = UltimateFxHost.Add(go, "ripple", UltimateFxHost.OrderShadow);
            pShow.Ripple.sprite = Art.Ripple;

            // 三层血浪：远 / 中 / 近，前后遮挡
            pShow.Waves = new SpriteRenderer[WaveCount];
            int[] orders = { UltimateFxHost.OrderMid, UltimateFxHost.OrderNear, UltimateFxHost.OrderFront };
            for (int i = 0; i < WaveCount; i++)
            {
                pShow.Waves[i] = UltimateFxHost.Add(go, "wave" + i, orders[i]);
                pShow.Waves[i].sprite = Art.Wave;
            }

            // 两档飞溅血滴：近大远小
            pShow.DropsNear = new SpriteRenderer[DropNearCount];
            for (int i = 0; i < DropNearCount; i++)
            {
                pShow.DropsNear[i] = UltimateFxHost.Add(go, "dropN" + i, UltimateFxHost.OrderFront);
                pShow.DropsNear[i].sprite = Art.Drop;
            }
            pShow.DropsFar = new SpriteRenderer[DropFarCount];
            for (int i = 0; i < DropFarCount; i++)
            {
                pShow.DropsFar[i] = UltimateFxHost.Add(go, "dropF" + i, UltimateFxHost.OrderNear);
                pShow.DropsFar[i].sprite = Art.Drop;
            }

            // 浪中白骨（顶层白闪）与残影（主体层）
            pShow.Bones = new SpriteRenderer[BoneCount];
            for (int i = 0; i < BoneCount; i++)
            {
                pShow.Bones[i] = UltimateFxHost.Add(go, "bone" + i, UltimateFxHost.OrderTop);
                pShow.Bones[i].sprite = Art.Bone;
            }
            pShow.Ghosts = new SpriteRenderer[GhostCount];
            for (int i = 0; i < GhostCount; i++)
            {
                pShow.Ghosts[i] = UltimateFxHost.Add(go, "ghost" + i, UltimateFxHost.OrderNear);
                pShow.Ghosts[i].sprite = Art.Ghost;
            }

            // 余韵蒸汽
            pShow.Steam = new SpriteRenderer[SteamCount];
            for (int i = 0; i < SteamCount; i++)
            {
                pShow.Steam[i] = UltimateFxHost.Add(go, "steam" + i, UltimateFxHost.OrderMid);
                pShow.Steam[i].sprite = Art.Steam;
            }

            // 血泊表面气泡
            pShow.Bubbles = new SpriteRenderer[BubbleCount];
            for (int i = 0; i < BubbleCount; i++)
            {
                pShow.Bubbles[i] = UltimateFxHost.Add(go, "bubble" + i, UltimateFxHost.OrderGround);
                pShow.Bubbles[i].sprite = Art.Bubble;
            }

            return true;
        }

        private static void Place(Show s)
        {
            float age = s.Age;
            float k = s.Scale;
            float fade = 1f - UltimateFxHost.Smooth(Mathf.InverseLerp(1.16f, Duration, age));

            PlacePool(s, age, k, fade);
            PlaceWaves(s, age, k, fade);
            PlaceDrops(s, age, k, fade, true);
            PlaceDrops(s, age, k, fade, false);
            PlaceBones(s, age, k, fade);
            PlaceGhosts(s, age, k, fade);
            PlaceSteam(s, age, k, fade);
            PlaceBubbles(s, age, k, fade);
        }

        private static void PlacePool(Show s, float pAge, float k, float pFade)
        {
            float spread = UltimateFxHost.EaseOut(Mathf.InverseLerp(0f, 0.20f, pAge));
            float retract = UltimateFxHost.Smooth(Mathf.InverseLerp(0.94f, 1.12f, pAge));
            float pw = (0.5f + 5.2f * spread) * k * (1f - 0.55f * retract);
            float a = pFade * UltimateFxHost.Smooth(Mathf.InverseLerp(0f, 0.10f, pAge))
                * (1f - UltimateFxHost.Smooth(Mathf.InverseLerp(0.98f, 1.16f, pAge)));
            // 压扁椭圆，h/w = 0.4
            UltimateFxHost.Place(s.Pool, s.Pos, pw, pw * 0.4f, 0f, a * 0.92f);

            // 冲击涟漪：向外扩散的压扁环
            if (pAge < 0.66f)
            {
                UltimateFxHost.Hide(s.Ripple);
            }
            else
            {
                float rt = UltimateFxHost.EaseOut(Mathf.InverseLerp(0.66f, 1.06f, pAge));
                float rw = (0.8f + 6.5f * rt) * k;
                UltimateFxHost.Place(s.Ripple, s.Pos, rw, rw * 0.42f, 0f, (1f - rt) * pFade * 0.5f);
            }

            // 回缩后留下的暗红湿痕
            float st = UltimateFxHost.Smooth(Mathf.InverseLerp(0.96f, 1.12f, pAge));
            if (st <= 0.01f)
            {
                UltimateFxHost.Hide(s.Stain);
            }
            else
            {
                float sw = (3.6f + 0.5f * st) * k;
                UltimateFxHost.Place(s.Stain, s.Pos, sw, sw * 0.44f, 0f, st * pFade * 0.72f);
            }
        }

        private static void PlaceWaves(Show s, float pAge, float k, float pFade)
        {
            for (int i = 0; i < WaveCount; i++)
            {
                SpriteRenderer sr = s.Waves[i];
                float riseStart = 0.24f + i * 0.075f;
                float rise = UltimateFxHost.Smooth(Mathf.InverseLerp(riseStart, riseStart + 0.22f, pAge));
                float crashStart = 0.68f + i * 0.02f;
                float fall = UltimateFxHost.EaseIn(Mathf.InverseLerp(crashStart, crashStart + 0.17f, pAge));
                float life = rise * (1f - fall);
                if (life <= 0.01f)
                {
                    UltimateFxHost.Hide(sr);
                    continue;
                }

                float offX = -3.4f + i * 3.4f;
                float baseW = 5.2f + i * 0.6f;
                float w = baseW * k * (0.55f + 0.45f * rise) * (1f + 0.18f * fall);
                float h = w * 0.62f * life;
                float alpha = pFade * (0.74f + i * 0.12f) * (0.6f + 0.4f * rise);
                float rot = -6f + i * 6f;
                // 浪头砸下落位小幅下压
                Vector2 wp = s.Pos + new Vector2(offX * k, -fall * 0.12f);
                UltimateFxHost.Place(sr, wp, w, h, rot, alpha);
            }
        }

        private static void PlaceDrops(Show s, float pAge, float k, float pFade, bool pNear)
        {
            int count = pNear ? DropNearCount : DropFarCount;
            SpriteRenderer[] arr = pNear ? s.DropsNear : s.DropsFar;
            float launchBase = pNear ? 0.70f : 0.67f;
            float lifeSpan = pNear ? 0.42f : 0.50f;
            float baseY = pNear ? 0.5f : 0.9f;

            for (int i = 0; i < count; i++)
            {
                SpriteRenderer sr = arr[i];
                float h1 = UltimateFxHost.Hash01(i * 37 + (pNear ? 101 : 211));
                float h2 = UltimateFxHost.Hash01(i * 53 + (pNear ? 17 : 97));
                float h3 = UltimateFxHost.Hash01(i * 71 + (pNear ? 5 : 311));
                float dt = pAge - (launchBase + h1 * 0.07f);
                if (dt < 0f || dt > lifeSpan)
                {
                    UltimateFxHost.Hide(sr);
                    continue;
                }

                float ang = (h2 - 0.5f) * 1.7f;
                float spd = pNear ? (3.2f + h3 * 3.2f) : (2.0f + h3 * 2.0f);
                float g = 8.5f;
                float vx = Mathf.Sin(ang) * spd;
                float vy = Mathf.Cos(ang) * spd;
                float x = s.Pos.x + (h3 - 0.5f) * 0.8f * k + vx * dt;
                float y = s.Pos.y + baseY + vy * dt - 0.5f * g * dt * dt;
                float u = dt / lifeSpan;
                float alpha = pFade * (1f - u * u) * (pNear ? 1f : 0.78f);
                // 两档尺寸：近档约为远档两倍
                float size = (pNear ? (0.30f + h1 * 0.16f) : (0.13f + h1 * 0.07f)) * k;
                float vyNow = vy - g * dt;
                float rot = -Mathf.Atan2(vx, vyNow) * Mathf.Rad2Deg;
                UltimateFxHost.Place(sr, new Vector2(x, y), size * 0.64f, size, rot, alpha);
            }
        }

        private static void PlaceBones(Show s, float pAge, float k, float pFade)
        {
            for (int i = 0; i < BoneCount; i++)
            {
                SpriteRenderer sr = s.Bones[i];
                float h1 = UltimateFxHost.Hash01(i * 29 + 7);
                float start = 0.72f + i * 0.03f;
                float on = UltimateFxHost.Smooth(Mathf.InverseLerp(start, start + 0.05f, pAge))
                    * (1f - UltimateFxHost.Smooth(Mathf.InverseLerp(start + 0.09f, start + 0.20f, pAge)));
                if (on <= 0.01f)
                {
                    UltimateFxHost.Hide(sr);
                    continue;
                }
                float x = s.Pos.x + (h1 - 0.5f) * 2.4f * k;
                float y = s.Pos.y + 1.1f + h1 * 1.2f * k + (pAge - start) * 0.6f;
                float size = (0.85f + h1 * 0.5f) * k;
                float rot = (h1 - 0.5f) * 40f + pAge * 20f;
                UltimateFxHost.Place(sr, new Vector2(x, y), size, size, rot, on * pFade * 0.95f);
            }
        }

        private static void PlaceGhosts(Show s, float pAge, float k, float pFade)
        {
            for (int i = 0; i < GhostCount; i++)
            {
                SpriteRenderer sr = s.Ghosts[i];
                float h1 = UltimateFxHost.Hash01(i * 41 + 3);
                float on = UltimateFxHost.Smooth(Mathf.InverseLerp(0.60f, 0.74f, pAge))
                    * (1f - UltimateFxHost.Smooth(Mathf.InverseLerp(0.86f, 0.98f, pAge)));
                if (on <= 0.01f)
                {
                    UltimateFxHost.Hide(sr);
                    continue;
                }
                float x = s.Pos.x + (h1 * 2f - 1f) * 2.0f * k;
                float y = s.Pos.y + 1.2f + on * 0.5f + i * 0.3f;
                float sz = (2.0f + h1 * 0.8f) * k;
                float rot = Mathf.Sin(pAge * 3f + i) * 4f;
                UltimateFxHost.Place(sr, new Vector2(x, y), sz * 0.72f, sz, rot, on * pFade * 0.42f);
            }
        }

        private static void PlaceSteam(Show s, float pAge, float k, float pFade)
        {
            for (int i = 0; i < SteamCount; i++)
            {
                SpriteRenderer sr = s.Steam[i];
                float h1 = UltimateFxHost.Hash01(i * 61 + 9);
                float start = 1.0f + h1 * 0.08f;
                if (pAge < start)
                {
                    UltimateFxHost.Hide(sr);
                    continue;
                }
                float u = Mathf.Clamp01((pAge - start) / Mathf.Max(0.001f, Duration - start));
                float x = s.Pos.x + (h1 * 2f - 1f) * 2.2f * k;
                float y = s.Pos.y + 0.1f + u * 1.6f;
                float sz = (0.8f + u * 1.6f) * k;
                float alpha = Mathf.Sin(u * Mathf.PI) * 0.45f * pFade;
                UltimateFxHost.Place(sr, new Vector2(x, y), sz, sz, h1 * 20f, alpha);
            }
        }

        private static void PlaceBubbles(Show s, float pAge, float k, float pFade)
        {
            float spread = UltimateFxHost.EaseOut(Mathf.InverseLerp(0f, 0.20f, pAge));
            for (int i = 0; i < BubbleCount; i++)
            {
                SpriteRenderer sr = s.Bubbles[i];
                if (pAge > 0.9f || spread < 0.25f)
                {
                    UltimateFxHost.Hide(sr);
                    continue;
                }
                float h1 = UltimateFxHost.Hash01(i * 23 + 11);
                float h2 = UltimateFxHost.Hash01(i * 47 + 19);
                float h3 = UltimateFxHost.Hash01(i * 13 + 5);
                float period = 0.28f + h3 * 0.22f;
                float phase = Mathf.Repeat((pAge + h1 * period) / period, 1f);
                float bx = s.Pos.x + (h1 * 2f - 1f) * 2.2f * k * spread;
                float by = s.Pos.y + (h2 * 2f - 1f) * 0.7f * k * spread + phase * 0.25f;
                float sz = (0.14f + h3 * 0.10f) * k * (0.7f + 0.5f * phase);
                float alpha = (1f - phase) * (1f - phase) * 0.7f * pFade;
                // 气泡压扁贴合斜俯视血泊
                UltimateFxHost.Place(sr, new Vector2(bx, by), sz, sz * 0.62f, 0f, alpha);
            }
        }

        private static class Art
        {
            // 调色：暗血红 / 血红 / 亮红 / 淡粉高光
            private const float Dr = 0.227f, Dg = 0.020f, Db = 0.031f;
            private const float Mr = 0.549f, Mg = 0.059f, Mb = 0.102f;
            private const float Br = 1.000f, Bg = 0.180f, Bb = 0.263f;
            private const float Pr = 1.000f, Pg = 0.827f, Pb = 0.839f;

            private static Sprite _pool;
            private static Sprite _wave;
            private static Sprite _drop;
            private static Sprite _bone;
            private static Sprite _ghost;
            private static Sprite _steam;
            private static Sprite _stain;
            private static Sprite _ripple;
            private static Sprite _bubble;

            internal static Sprite Pool
            {
                get
                {
                    if (_pool != null) return _pool;
                    var c = new UltimateCanvas(256, 104);
                    float cx = 128f, cy = 52f, rx = 120f, ry = 44f;
                    for (int y = 0; y < 104; y++)
                    {
                        for (int x = 0; x < 256; x++)
                        {
                            float dx = (x + 0.5f - cx) / rx;
                            float dy = (y + 0.5f - cy) / ry;
                            float dn = Mathf.Sqrt(dx * dx + dy * dy);
                            if (dn >= 1f) continue;
                            float v = Mathf.Clamp01(0.5f - dy * 0.5f);
                            float t = UltimateFxHost.Smooth(v);
                            float r = Mathf.Lerp(Dr, Mr, t);
                            float g = Mathf.Lerp(Dg, Mg, t);
                            float b = Mathf.Lerp(Db, Mb, t);
                            float band = 0.5f + 0.5f * Mathf.Sin(dn * 11f);
                            float kk = 0.84f + 0.16f * band;
                            float edge = 1f - UltimateFxHost.Smooth(Mathf.InverseLerp(0.55f, 1f, dn));
                            c.Blend(x, y, r * kk, g * kk, b * kk, edge * 0.92f);
                        }
                    }
                    // 暗红反光
                    c.Glow(96f, 62f, 54f, 0.85f, 0.18f, 0.22f, 0.26f);
                    c.Glow(160f, 56f, 40f, 0.72f, 0.13f, 0.17f, 0.20f);
                    // 表面气泡（静态）
                    for (int i = 0; i < 14; i++)
                    {
                        float u = UltimateFxHost.Hash01(i * 31 + 3);
                        float w = UltimateFxHost.Hash01(i * 57 + 9);
                        float bx = cx + (u - 0.5f) * rx * 1.5f;
                        float by = cy + (w - 0.5f) * ry * 1.3f;
                        float rr = 2.2f + UltimateFxHost.Hash01(i * 17 + 5) * 3.6f;
                        c.Ring(bx, by, rr, 1.4f, 0.86f, 0.20f, 0.24f, 0.7f);
                        c.Disc(bx - rr * 0.3f, by + rr * 0.3f, rr * 0.35f, rr * 0.35f, 1f, 0.88f, 0.88f, 0.55f);
                    }
                    _pool = c.ToSprite(0.5f, 0.5f);
                    return _pool;
                }
            }

            internal static Sprite Wave
            {
                get
                {
                    if (_wave != null) return _wave;
                    // 浪体是一卷「水带」而非实心丘：上缘是浪脊，下缘是翻卷的浪腹。
                    // 三层并排时能透过浪腹之间的缝隙看到后面，才读得出层叠关系。
                    var c = new UltimateCanvas(256, 224);
                    var top = new float[256];
                    var bot = new float[256];
                    for (int x = 0; x < 256; x++)
                    {
                        float u = (x + 0.5f) / 256f;
                        float hump = Mathf.Pow(Mathf.Sin(u * Mathf.PI), 0.55f);
                        float und = Mathf.Sin(u * Mathf.PI * 3f + 0.9f) * 10f;
                        float h = 76f + 134f * hump + und;
                        if (h > 214f) h = 214f;
                        if (h < 60f) h = 60f;
                        top[x] = h;
                        bot[x] = h - (32f + 74f * hump);
                    }
                    for (int x = 0; x < 256; x++)
                    {
                        float u = (x + 0.5f) / 256f;
                        float side = Mathf.Clamp01(Mathf.Min(u, 1f - u) / 0.055f);
                        float th = top[x] - bot[x];
                        for (int y = (int)bot[x]; y <= (int)top[x]; y++)
                        {
                            float v = Mathf.Clamp01((y + 0.5f - bot[x]) / th);   // 0 浪腹 → 1 浪脊
                            float r, g, b;
                            if (v < 0.62f)
                            {
                                float t = UltimateFxHost.Smooth(v / 0.62f);
                                r = Mathf.Lerp(Dr * 0.72f, Mr, t);
                                g = Mathf.Lerp(Dg * 0.72f, Mg, t);
                                b = Mathf.Lerp(Db * 0.72f, Mb, t);
                            }
                            else
                            {
                                float t = UltimateFxHost.Smooth((v - 0.62f) / 0.38f);
                                r = Mathf.Lerp(Mr, Br, t);
                                g = Mathf.Lerp(Mg, Bg, t);
                                b = Mathf.Lerp(Mb, Bb, t);
                            }
                            // 浪脊白边：卷起的水膜被光照透
                            float rim = UltimateFxHost.Smooth(Mathf.InverseLerp(0.80f, 0.99f, v));
                            r = Mathf.Lerp(r, Pr, rim * 0.86f);
                            g = Mathf.Lerp(g, Pg, rim * 0.74f);
                            b = Mathf.Lerp(b, Pb, rim * 0.76f);
                            // 浪腹底缘透光，避免下沿变成黑边
                            float under = UltimateFxHost.Smooth(Mathf.InverseLerp(0.18f, 0f, v));
                            r = Mathf.Lerp(r, Br * 0.52f, under * 0.38f);
                            g = Mathf.Lerp(g, Bg * 0.52f, under * 0.32f);
                            b = Mathf.Lerp(b, Bb * 0.52f, under * 0.32f);
                            // 纵向流纹 + 左暗右亮的体积光
                            float streak = 0.5f + 0.5f * Mathf.Sin(u * 46f + v * 3.4f);
                            float kk = 0.90f + 0.16f * streak;
                            float lx = 0.72f + 0.54f * u;
                            float edgeV = Mathf.Clamp01(Mathf.Min(v, 1f - v) * th * 0.5f);
                            float a = side * Mathf.Min(1f, edgeV) * 0.96f;
                            c.Blend(x, y, r * kk * lx, g * kk * lx, b * kk * lx, a);
                        }
                        // 浪脊飞沫
                        if (u > 0.16f && u < 0.84f)
                        {
                            float sp = UltimateFxHost.Hash01(x * 13 + 7);
                            if (sp > 0.87f)
                            {
                                float rr = 1.1f + sp * 2.4f;
                                c.Disc(x, top[x] + rr * 0.9f, rr, rr * 0.85f, Pr, Pg, Pb, 0.55f);
                            }
                        }
                    }
                    // 浪脊柔光，强化体积
                    for (int i = 0; i < 9; i++)
                    {
                        float u2 = 0.12f + 0.76f * UltimateFxHost.Hash01(i * 23 + 5);
                        int px = (int)(u2 * 255f);
                        float rr2 = 15f + 16f * UltimateFxHost.Hash01(i * 41 + 3);
                        c.Glow(px, top[px] - 7f, rr2, Br, Bg, Bb, 0.20f);
                    }
                    _wave = c.ToSprite(0.5f, 0f);
                    return _wave;
                }
            }

            internal static Sprite Drop
            {
                get
                {
                    if (_drop != null) return _drop;
                    var c = new UltimateCanvas(30, 46);
                    for (int y = 0; y < 46; y++)
                    {
                        float t = (y + 0.5f) / 46f;
                        float half = 8.5f * Mathf.Pow(Mathf.Sin(Mathf.PI * Mathf.Clamp01(t)), 0.5f);
                        if (half < 0.6f) continue;
                        for (int x = 0; x < 30; x++)
                        {
                            float ddx = x + 0.5f - 15f;
                            if (Mathf.Abs(ddx) > half) continue;
                            float nx = ddx / half;
                            float shade = 1f - nx * nx * 0.4f;
                            float r, g, b;
                            if (t < 0.5f)
                            {
                                float m = UltimateFxHost.Smooth(t / 0.5f);
                                r = Mathf.Lerp(Dr, Mr, m);
                                g = Mathf.Lerp(Dg, Mg, m);
                                b = Mathf.Lerp(Db, Mb, m);
                            }
                            else
                            {
                                float m = UltimateFxHost.Smooth((t - 0.5f) / 0.5f);
                                r = Mathf.Lerp(Mr, Br, m);
                                g = Mathf.Lerp(Mg, Bg, m);
                                b = Mathf.Lerp(Mb, Bb, m);
                            }
                            float edge = Mathf.Clamp01((half - Mathf.Abs(ddx)) / 1.4f);
                            c.Blend(x, y, r * shade, g * shade, b * shade, edge * 0.97f);
                        }
                    }
                    c.Glow(11f, 30f, 5f, 1f, 0.9f, 0.9f, 0.8f);
                    c.Disc(11f, 31f, 1.7f, 3f, 1f, 0.95f, 0.95f, 0.9f);
                    _drop = c.ToSprite(0.5f, 0.5f);
                    return _drop;
                }
            }

            internal static Sprite Bone
            {
                get
                {
                    if (_bone != null) return _bone;
                    var c = new UltimateCanvas(64, 64);
                    c.Glow(32f, 36f, 24f, 0.90f, 0.85f, 0.80f, 0.24f);
                    c.Disc(32f, 38f, 15f, 14f, 0.92f, 0.90f, 0.86f, 0.96f);
                    c.Disc(32f, 25f, 10f, 8f, 0.90f, 0.88f, 0.84f, 0.95f);
                    c.Disc(24f, 30f, 5f, 3.5f, 0.95f, 0.93f, 0.88f, 0.9f);
                    c.Disc(40f, 30f, 5f, 3.5f, 0.95f, 0.93f, 0.88f, 0.9f);
                    // 眼窝与鼻腔
                    c.Disc(25f, 40f, 4.6f, 5f, 0.10f, 0.03f, 0.04f, 0.96f);
                    c.Disc(39f, 40f, 4.6f, 5f, 0.10f, 0.03f, 0.04f, 0.96f);
                    c.Disc(32f, 31f, 2.4f, 3f, 0.12f, 0.04f, 0.05f, 0.9f);
                    // 牙缝
                    for (int i = 0; i < 4; i++)
                        c.Line(26f + i * 4f, 20f, 26f + i * 4f, 15f, 0.8f, 0.15f, 0.06f, 0.07f, 0.6f);
                    // 轮廓暗边
                    c.Ring(32f, 37f, 15f, 1.8f, 0.10f, 0.03f, 0.04f, 0.45f);
                    _bone = c.ToSprite(0.5f, 0.5f);
                    return _bone;
                }
            }

            internal static Sprite Ghost
            {
                get
                {
                    if (_ghost != null) return _ghost;
                    var c = new UltimateCanvas(88, 120);
                    for (int y = 0; y < 120; y++)
                    {
                        for (int x = 0; x < 88; x++)
                        {
                            float px = x + 0.5f;
                            float py = y + 0.5f;
                            float hx = (px - 44f) / 17f;
                            float hy = (py - 90f) / 19f;
                            float bdx = (px - 44f) / 22f;
                            float bdy = (py - 46f) / 38f;
                            float hd = hx * hx + hy * hy;
                            float bd = bdx * bdx + bdy * bdy;
                            float m = 0f;
                            if (hd < 1f) m = Mathf.Max(m, 1f - hd);
                            if (bd < 1f) m = Mathf.Max(m, 1f - bd);
                            if (m <= 0f) continue;
                            m = Mathf.Sqrt(Mathf.Clamp01(m));
                            float vert = Mathf.Clamp01((py - 6f) / 50f);
                            float mask = m * (0.35f + 0.65f * vert);
                            float headness = Mathf.Clamp01(1f - Mathf.Abs(py - 90f) / 40f);
                            float r = Mathf.Lerp(0.18f, 0.42f, headness);
                            float g = Mathf.Lerp(0.02f, 0.06f, headness);
                            float b = Mathf.Lerp(0.03f, 0.09f, headness);
                            c.Blend(x, y, r, g, b, mask * 0.55f);
                        }
                    }
                    // 边缘红光与双眼
                    c.Glow(44f, 90f, 22f, 0.62f, 0.08f, 0.12f, 0.24f);
                    c.Glow(37f, 93f, 5f, 1f, 0.32f, 0.34f, 0.5f);
                    c.Glow(51f, 93f, 5f, 1f, 0.32f, 0.34f, 0.5f);
                    _ghost = c.ToSprite(0.5f, 0.5f);
                    return _ghost;
                }
            }

            internal static Sprite Steam
            {
                get
                {
                    if (_steam != null) return _steam;
                    var c = new UltimateCanvas(128, 128);
                    c.Glow(64f, 64f, 62f, 1f, 0.85f, 0.86f, 0.30f);
                    c.Glow(52f, 58f, 34f, 1f, 0.88f, 0.89f, 0.28f);
                    c.Glow(78f, 70f, 30f, 1f, 0.90f, 0.90f, 0.25f);
                    c.Glow(64f, 80f, 26f, 1f, 0.92f, 0.92f, 0.22f);
                    c.Glow(64f, 54f, 40f, 0.95f, 0.80f, 0.82f, 0.18f);
                    _steam = c.ToSprite(0.5f, 0.5f);
                    return _steam;
                }
            }

            internal static Sprite Stain
            {
                get
                {
                    if (_stain != null) return _stain;
                    var c = new UltimateCanvas(256, 112);
                    float cx = 128f, cy = 56f;
                    c.Disc(cx, cy, 108f, 42f, Dr, Dg, Db, 0.30f);
                    for (int i = 0; i < 12; i++)
                    {
                        float u = UltimateFxHost.Hash01(i * 37 + 6);
                        float w = UltimateFxHost.Hash01(i * 59 + 13);
                        float r = UltimateFxHost.Hash01(i * 23 + 2);
                        float bx = cx + (u - 0.5f) * 180f;
                        float by = cy + (w - 0.5f) * 68f;
                        float rr = 16f + r * 30f;
                        c.Disc(bx, by, rr, rr * 0.45f, Dr, Dg, Db, 0.34f);
                    }
                    // 湿痕边缘的暗红反光
                    c.Glow(96f, 64f, 60f, 0.42f, 0.08f, 0.11f, 0.20f);
                    c.Arc(cx, cy, 92f, 3f, 20f, 140f, Mr, Mg, Mb, 0.22f);
                    c.Arc(cx, cy, 70f, 2f, 200f, 120f, 0.36f, 0.06f, 0.09f, 0.18f);
                    _stain = c.ToSprite(0.5f, 0.5f);
                    return _stain;
                }
            }

            internal static Sprite Ripple
            {
                get
                {
                    if (_ripple != null) return _ripple;
                    var c = new UltimateCanvas(128, 128);
                    c.Ring(64f, 64f, 52f, 5f, 1f, 0.25f, 0.31f, 0.9f);
                    c.Ring(64f, 64f, 46f, 2.2f, Pr, Pg, Pb, 0.6f);
                    c.Ring(64f, 64f, 60f, 1.5f, 1f, 0.4f, 0.45f, 0.4f);
                    c.Glow(64f, 64f, 60f, 0.8f, 0.12f, 0.18f, 0.24f);
                    _ripple = c.ToSprite(0.5f, 0.5f);
                    return _ripple;
                }
            }

            internal static Sprite Bubble
            {
                get
                {
                    if (_bubble != null) return _bubble;
                    var c = new UltimateCanvas(40, 40);
                    c.Ring(20f, 20f, 12f, 2.6f, 0.95f, 0.30f, 0.34f, 0.9f);
                    c.Ring(20f, 20f, 12f, 1.0f, 1f, 0.6f, 0.62f, 0.45f);
                    c.Disc(16.5f, 24f, 4.5f, 3.5f, 1f, 0.90f, 0.90f, 0.75f);
                    c.Disc(23f, 15f, 2.5f, 2f, 0.6f, 0.08f, 0.12f, 0.5f);
                    _bubble = c.ToSprite(0.5f, 0.5f);
                    return _bubble;
                }
            }

            internal static void Clear()
            {
                _pool = null;
                _wave = null;
                _drop = null;
                _bone = null;
                _ghost = null;
                _steam = null;
                _stain = null;
                _ripple = null;
                _bubble = null;
            }
        }
    }
}
