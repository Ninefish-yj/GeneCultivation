using System.Collections.Generic;
using UnityEngine;

namespace Code.Combat.Fx
{
    /// <summary>
    /// 空间撕裂：指尖黑点 → 玻璃细裂纹 → 竖向黑缝撑开 → 拉长见星云 → 两端收口 → 紫雾星屑。
    /// 配色：纯黑 #0B0614 / 紫 #8A4DFF / 淡紫 #D9C7FF / 白 #FFFFFF。
    /// </summary>
    public static class SpaceTearFx
    {
        private const float Duration = 1.34f;
        private const int StarCount = 6;
        private const int NearCount = 6;
        private const int FarCount = 6;
        private const int DustCount = 6;
        private const float SlitAspect = 3f; // 黑缝贴图 128x384，宽向需乘 3 才等宽

        private sealed class Show
        {
            public Vector2 Pos;
            public float Age;
            public float Scale;
            public GameObject Root;
            public SpriteRenderer Tip;
            public SpriteRenderer CrackA;
            public SpriteRenderer CrackB;
            public SpriteRenderer GroundA;
            public SpriteRenderer GroundB;
            public SpriteRenderer Slit;
            public SpriteRenderer Rim;
            public SpriteRenderer NebA;
            public SpriteRenderer NebB;
            public SpriteRenderer Flare;
            public SpriteRenderer MistA;
            public SpriteRenderer MistB;
            public SpriteRenderer[] Stars;
            public SpriteRenderer[] Near;
            public SpriteRenderer[] Far;
            public SpriteRenderer[] Dust;
            public Vector2[] StarSeed;
            public Vector4[] NearSeed;
            public Vector4[] FarSeed;
            public Vector2[] DustSeed;
        }

        private static readonly List<Show> _shows = new List<Show>(2);

        public static void Play(Vector2 pPos, Color pColor, int pTier)
        {
            var show = new Show
            {
                Pos = pPos,
                Age = 0f,
                Scale = pTier >= 11 ? 1.18f : (pTier >= 8 ? 1.09f : 1f)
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
            var go = UltimateFxHost.NewGroup("GeneSpaceTear");
            pShow.Root = go;

            // 地面层：贴地紫光投影
            pShow.GroundA = UltimateFxHost.Add(go, "groundA", UltimateFxHost.OrderGround);
            pShow.GroundA.sprite = Art.Ground;
            pShow.GroundB = UltimateFxHost.Add(go, "groundB", UltimateFxHost.OrderGround);
            pShow.GroundB.sprite = Art.Ground;

            // 远景碎片（在黑缝之后，制造纵深）
            pShow.Far = new SpriteRenderer[FarCount];
            pShow.FarSeed = new Vector4[FarCount];
            for (int i = 0; i < FarCount; i++)
            {
                pShow.Far[i] = UltimateFxHost.Add(go, "far" + i, UltimateFxHost.OrderShadow);
                pShow.Far[i].sprite = Art.ShardB;
                pShow.FarSeed[i] = new Vector4(
                    i % 2 == 0 ? 1f : -1f,
                    UltimateFxHost.Hash01(i * 71 + 5) * 2f - 1f,
                    UltimateFxHost.Hash01(i * 37 + 13),
                    UltimateFxHost.Hash01(i * 97 + 29) < 0.5f ? -1f : 1f);
            }

            // 黑缝本体
            pShow.Slit = UltimateFxHost.Add(go, "slit", UltimateFxHost.OrderMid);
            pShow.Slit.sprite = Art.Slit;

            // 近景裂纹 / 星点 / 星云
            pShow.CrackA = UltimateFxHost.Add(go, "crackA", UltimateFxHost.OrderNear);
            pShow.CrackA.sprite = Art.Crack;
            pShow.CrackB = UltimateFxHost.Add(go, "crackB", UltimateFxHost.OrderShadow);
            pShow.CrackB.sprite = Art.Crack;
            pShow.NebA = UltimateFxHost.Add(go, "nebA", UltimateFxHost.OrderNear);
            pShow.NebA.sprite = Art.Nebula;
            pShow.NebB = UltimateFxHost.Add(go, "nebB", UltimateFxHost.OrderNear);
            pShow.NebB.sprite = Art.Nebula;

            pShow.Stars = new SpriteRenderer[StarCount];
            pShow.StarSeed = new Vector2[StarCount];
            for (int i = 0; i < StarCount; i++)
            {
                pShow.Stars[i] = UltimateFxHost.Add(go, "star" + i, UltimateFxHost.OrderNear);
                pShow.Stars[i].sprite = Art.Star;
                pShow.StarSeed[i] = new Vector2(
                    UltimateFxHost.Hash01(i * 53 + 3) * 2f - 1f,
                    UltimateFxHost.Hash01(i * 17 + 41) * 2f - 1f);
            }

            // 缝口高光 + 白色闪光（最顶层）
            pShow.Rim = UltimateFxHost.Add(go, "rim", UltimateFxHost.OrderFront);
            pShow.Rim.sprite = Art.Rim;
            pShow.Flare = UltimateFxHost.Add(go, "flare", UltimateFxHost.OrderTop);
            pShow.Flare.sprite = Art.Flare;

            // 近景碎片（压在缝口之上）
            pShow.Near = new SpriteRenderer[NearCount];
            pShow.NearSeed = new Vector4[NearCount];
            for (int i = 0; i < NearCount; i++)
            {
                pShow.Near[i] = UltimateFxHost.Add(go, "near" + i, UltimateFxHost.OrderTop);
                pShow.Near[i].sprite = Art.ShardA;
                pShow.NearSeed[i] = new Vector4(
                    i % 2 == 0 ? -1f : 1f,
                    UltimateFxHost.Hash01(i * 43 + 19) * 2f - 1f,
                    UltimateFxHost.Hash01(i * 61 + 7),
                    UltimateFxHost.Hash01(i * 89 + 31) < 0.5f ? -1f : 1f);
            }

            pShow.Tip = UltimateFxHost.Add(go, "tip", UltimateFxHost.OrderTop);
            pShow.Tip.sprite = Art.Tip;

            pShow.MistA = UltimateFxHost.Add(go, "mistA", UltimateFxHost.OrderMid);
            pShow.MistA.sprite = Art.Mist;
            pShow.MistB = UltimateFxHost.Add(go, "mistB", UltimateFxHost.OrderGround);
            pShow.MistB.sprite = Art.Mist;

            pShow.Dust = new SpriteRenderer[DustCount];
            pShow.DustSeed = new Vector2[DustCount];
            for (int i = 0; i < DustCount; i++)
            {
                pShow.Dust[i] = UltimateFxHost.Add(go, "dust" + i, UltimateFxHost.OrderNear);
                pShow.Dust[i].sprite = Art.Star;
                pShow.DustSeed[i] = new Vector2(
                    UltimateFxHost.Hash01(i * 29 + 11) * 2f - 1f,
                    UltimateFxHost.Hash01(i * 67 + 23) * 2f - 1f);
            }
            return true;
        }

        private static void Place(Show pShow)
        {
            float age = pShow.Age;
            float k = pShow.Scale;
            Vector2 p = pShow.Pos;

            float end = 1f - UltimateFxHost.Smooth(Mathf.InverseLerp(Duration - 0.10f, Duration, age));
            if (end <= 0.002f)
            {
                HideAll(pShow);
                return;
            }

            // 四段节奏：起手 0.18 / 蓄力至 0.52 / 释放至 0.96 / 收口至 1.18
            float gather = UltimateFxHost.Smooth(Mathf.InverseLerp(0.02f, 0.20f, age));
            float open = UltimateFxHost.Smooth(Mathf.InverseLerp(0.18f, 0.52f, age));
            float stretch = UltimateFxHost.Smooth(Mathf.InverseLerp(0.52f, 0.96f, age));
            float close = UltimateFxHost.Smooth(Mathf.InverseLerp(0.98f, 1.18f, age));
            float pulse = UltimateFxHost.Pulse(age, 2.6f);

            float h01 = open * (1f - close);
            float w01 = Mathf.Lerp(0.45f, 1f, stretch) * (1f - close * 0.55f);
            float slitW = 1.55f * k * w01;
            float slitH = 5.9f * k * h01;

            // 起手：指尖纯黑点（黑核 + 紫白描边）
            float tipA = gather * (1f - open * 0.92f) * end * (0.75f + 0.25f * pulse);
            float tipS = (0.72f + 0.42f * gather) * k;
            Put(pShow.Tip, p, tipS, tipS, age * 40f, tipA);

            // 起手：玻璃状细裂纹，两层纵深
            float crackA = gather * (1f - open * 0.9f) * end;
            float crackS = (1.1f + 2.7f * gather) * k;
            Put(pShow.CrackA, p, crackS, crackS, age * 9f, crackA * 0.9f);
            Put(pShow.CrackB, p, crackS * 1.55f, crackS * 1.55f, 24f - age * 6f, crackA * 0.45f);

            // 贴地紫光投影 + 外扩光环（两种速度）
            float gT = Mathf.Clamp01(open * 0.8f + gather * 0.2f);
            float gw = (4.4f + 2.8f * stretch) * k * (0.55f + 0.45f * gT);
            float ga = end * (0.22f + 0.55f * gT) * (1f - close * 0.7f);
            Put(pShow.GroundA, p, gw, gw * 0.40f, age * 12f, ga);
            float ringT = UltimateFxHost.EaseOut(Mathf.InverseLerp(0.30f, 1.06f, age));
            float gw2 = (4.8f + 5.4f * ringT) * k;
            float ga2 = end * (1f - ringT) * 0.42f * (1f - close);
            Put(pShow.GroundB, p, gw2, gw2 * 0.40f, -age * 18f, ga2);

            // 黑缝本体：内部纯黑不透背景，开合全靠缩放
            float coreA = end * Mathf.Clamp01(h01 * 14f);
            Put(pShow.Slit, p, slitW, slitH * 1.04f, 0f, coreA);

            // 缝口：只描边缘的高光 + 窄条暗紫内壁（厚度感）
            float rimA = end * Mathf.Clamp01(h01 * 5f) * (0.55f + 0.45f * pulse);
            Put(pShow.Rim, p, slitW, slitH * 1.04f, 0f, rimA * 0.95f);

            // 缝内：紫色星云两层（上浮 / 下沉，速度不同）
            float neb = UltimateFxHost.Smooth(Mathf.InverseLerp(0.44f, 0.64f, age)) * (1f - close) * end;
            Put(pShow.NebA, p + new Vector2(0f, Mathf.Sin(age * 1.9f) * 0.26f * k),
                slitW * 0.86f, slitH * 0.62f, age * 16f, neb * 0.9f * (0.8f + 0.2f * pulse));
            Put(pShow.NebB, p + new Vector2(Mathf.Sin(age * 1.3f) * 0.18f * k, -0.16f * k),
                slitW * 0.70f, slitH * 0.34f, -age * 30f, neb * 0.60f);

            // 缝内缓慢流动的星点
            float starGate = Mathf.Clamp01(h01 * 3f) * neb;
            for (int i = 0; i < StarCount; i++)
            {
                Vector2 sd = pShow.StarSeed[i];
                float tw = 0.45f + 0.55f * (0.5f + 0.5f * Mathf.Sin(age * 4.2f + i * 2.1f));
                float sx = sd.x * slitW * 0.26f;
                float sy = sd.y * slitH * 0.30f + Mathf.Sin(age * 0.9f + i * 1.3f) * 0.10f * k;
                float ss = (0.15f + 0.10f * UltimateFxHost.Hash01(i * 19 + 4)) * k;
                Put(pShow.Stars[i], p + new Vector2(sx, sy), ss, ss,
                    age * 30f + i * 41f, starGate * tw * 0.95f);
            }

            // 释放瞬间：竖向白光（只闪一瞬）
            float fl = UltimateFxHost.Smooth(Mathf.InverseLerp(0.50f, 0.60f, age))
                * (1f - UltimateFxHost.Smooth(Mathf.InverseLerp(0.68f, 0.84f, age))) * end;
            Put(pShow.Flare, p, slitW * 2.4f, slitH * 1.06f, 0f, fl * 0.85f);

            // 玻璃碎片：近景大而亮，远景小而暗，收口时内缩
            float outT = UltimateFxHost.Smooth(Mathf.InverseLerp(0.24f, 0.78f, age));
            float retract = UltimateFxHost.Smooth(Mathf.InverseLerp(1.00f, 1.18f, age));
            float travel = outT * (1f - retract * 0.9f);

            for (int i = 0; i < NearCount; i++)
            {
                Vector4 n = pShow.NearSeed[i];
                float dist = (0.30f + n.z * 1.85f) * travel;
                float ex = n.x * (0.26f + dist) * k;
                float ey = n.y * (0.55f + 1.30f * travel) * k;
                float sz = (0.52f + 0.34f * n.z) * k * (0.60f + 0.50f * outT);
                float rot = n.w * (age * 46f + i * 33f);
                float sa = outT * end * (1f - retract * 0.78f) * 0.95f;
                Put(pShow.Near[i], p + new Vector2(ex, ey), sz, sz, rot, sa);
            }

            for (int i = 0; i < FarCount; i++)
            {
                Vector4 n = pShow.FarSeed[i];
                float dist = (0.45f + n.z * 2.40f) * travel * 0.62f;
                float ex = n.x * (0.30f + dist) * k;
                float ey = n.y * (0.70f + 1.70f * travel) * k;
                float sz = (0.26f + 0.18f * n.z) * k * (0.60f + 0.40f * outT);
                float rot = n.w * (age * 30f + i * 27f);
                float sa = outT * end * (1f - retract * 0.82f) * 0.48f;
                Put(pShow.Far[i], p + new Vector2(ex, ey), sz, sz, rot, sa);
            }

            // 余韵：紫雾 + 少量星屑
            float mistT = UltimateFxHost.Smooth(Mathf.InverseLerp(0.86f, 1.10f, age));
            float mistOut = 1f - UltimateFxHost.Smooth(Mathf.InverseLerp(1.20f, Duration, age));
            Put(pShow.MistA, p + new Vector2((-0.45f + age * 0.14f) * k, 0.30f * k),
                (1.9f + 1.1f * mistT) * k, (1.4f + 0.9f * mistT) * k,
                Mathf.Sin(age * 1.2f) * 9f, mistT * mistOut * 0.55f);
            Put(pShow.MistB, p + new Vector2((0.42f - age * 0.11f) * k, -0.18f * k),
                (2.2f + 1.3f * mistT) * k, (1.1f + 0.6f * mistT) * k,
                -Mathf.Sin(age * 0.9f) * 7f, mistT * mistOut * 0.38f);

            float dustT = UltimateFxHost.Smooth(Mathf.InverseLerp(1.02f, 1.20f, age));
            for (int i = 0; i < DustCount; i++)
            {
                Vector2 dd = pShow.DustSeed[i];
                float tw = 0.55f + 0.45f * Mathf.Sin(age * 6.5f + i * 2.3f);
                float rise = dustT * (0.35f + 0.95f * UltimateFxHost.Hash01(i * 31 + 6)) * k;
                float ds = (0.10f + 0.07f * UltimateFxHost.Hash01(i * 23 + 8)) * k;
                Put(pShow.Dust[i],
                    p + new Vector2(dd.x * (1.1f + 2.6f * dustT) * k, dd.y * 1.5f * k + rise),
                    ds, ds, age * 50f + i * 30f, dustT * tw * end * 0.9f);
            }
        }

        private static void Put(SpriteRenderer pSr, Vector2 pPos, float pW, float pH, float pRot, float pA)
        {
            if (pA <= 0.004f || pW <= 0.001f || pH <= 0.001f)
            {
                UltimateFxHost.Hide(pSr);
                return;
            }
            UltimateFxHost.Place(pSr, pPos, pW, pH, pRot, pA);
        }

        private static void HideAll(Show pShow)
        {
            UltimateFxHost.Hide(pShow.Tip);
            UltimateFxHost.Hide(pShow.CrackA);
            UltimateFxHost.Hide(pShow.CrackB);
            UltimateFxHost.Hide(pShow.GroundA);
            UltimateFxHost.Hide(pShow.GroundB);
            UltimateFxHost.Hide(pShow.Slit);
            UltimateFxHost.Hide(pShow.Rim);
            UltimateFxHost.Hide(pShow.NebA);
            UltimateFxHost.Hide(pShow.NebB);
            UltimateFxHost.Hide(pShow.Flare);
            UltimateFxHost.Hide(pShow.MistA);
            UltimateFxHost.Hide(pShow.MistB);
            for (int i = 0; i < StarCount; i++) UltimateFxHost.Hide(pShow.Stars[i]);
            for (int i = 0; i < NearCount; i++) UltimateFxHost.Hide(pShow.Near[i]);
            for (int i = 0; i < FarCount; i++) UltimateFxHost.Hide(pShow.Far[i]);
            for (int i = 0; i < DustCount; i++) UltimateFxHost.Hide(pShow.Dust[i]);
        }

        private static class Art
        {
            private static Sprite _slit;
            private static Sprite _rim;
            private static Sprite _crack;
            private static Sprite _shardA;
            private static Sprite _shardB;
            private static Sprite _nebula;
            private static Sprite _star;
            private static Sprite _mist;
            private static Sprite _ground;
            private static Sprite _tip;
            private static Sprite _flare;

            // 黑缝芯：不透明纯黑，边缘 1px 抗锯齿
            internal static Sprite Slit
            {
                get
                {
                    if (_slit != null) return _slit;
                    var c = new UltimateCanvas(128, 384);
                    for (int y = 0; y < 384; y++)
                    {
                        float t = (y + 0.5f) / 384f;
                        float half = 54f * Mathf.Pow(Mathf.Sin(t * Mathf.PI), 0.62f);
                        if (half < 0.6f) continue;
                        for (int x = 0; x < 128; x++)
                        {
                            float d = Mathf.Abs(x + 0.5f - 64f);
                            if (d > half) continue;
                            c.Blend(x, y, 0.043f, 0.024f, 0.078f, Mathf.Clamp01((half - d) / 1.1f));
                        }
                    }
                    _slit = c.ToSprite(0.5f, 0.5f);
                    return _slit;
                }
            }

            // 缝口：外侧紫光渗出 + 3px 紫白描边 + 内侧窄条暗紫内壁
            internal static Sprite Rim
            {
                get
                {
                    if (_rim != null) return _rim;
                    var c = new UltimateCanvas(128, 384);
                    for (int y = 0; y < 384; y++)
                    {
                        float t = (y + 0.5f) / 384f;
                        float half = 54f * Mathf.Pow(Mathf.Sin(t * Mathf.PI), 0.62f);
                        if (half < 1f) continue;
                        for (int x = 0; x < 128; x++)
                        {
                            float d = Mathf.Abs(x + 0.5f - 64f);
                            if (d > half + 16f) continue;
                            if (d >= half)
                            {
                                float o = 1f - (d - half) / 16f;
                                c.Blend(x, y, 0.54f, 0.30f, 1f, 0.52f * o * o);
                            }
                            else
                            {
                                float inner = half - d;
                                if (inner < 2.8f)
                                {
                                    float e = Mathf.Clamp01(1f - Mathf.Abs(inner - 0.9f) / 1.9f);
                                    c.Blend(x, y, Mathf.Lerp(0.85f, 1f, e),
                                        Mathf.Lerp(0.78f, 1f, e), 1f, 0.95f * e);
                                }
                                else if (inner < 9.5f)
                                {
                                    float w = 1f - (inner - 2.8f) / 6.7f;
                                    c.Blend(x, y, 0.24f, 0.11f, 0.42f, 0.30f + 0.55f * w);
                                }
                            }
                        }
                    }
                    _rim = c.ToSprite(0.5f, 0.5f);
                    return _rim;
                }
            }

            // 玻璃状细裂纹：从中心放射的折线，外圈淡紫光
            internal static Sprite Crack
            {
                get
                {
                    if (_crack != null) return _crack;
                    var c = new UltimateCanvas(256, 256);
                    c.Glow(128f, 128f, 96f, 0.54f, 0.30f, 1f, 0.20f);
                    for (int i = 0; i < 9; i++)
                    {
                        float ang = i * (Mathf.PI * 2f / 9f) + UltimateFxHost.Hash01(i * 17 + 3) * 0.55f;
                        float len = 46f + UltimateFxHost.Hash01(i * 41 + 7) * 66f;
                        float px = 128f;
                        float py = 128f;
                        float pr = 8f + UltimateFxHost.Hash01(i * 29 + 5) * 6f;
                        for (int j = 0; j < 4; j++)
                        {
                            float f = (j + 1) / 4f;
                            ang += (UltimateFxHost.Hash01(i * 97 + j * 13 + 11) - 0.5f) * 0.55f;
                            float rr = pr + (len - pr) * f;
                            float nx = 128f + Mathf.Cos(ang) * rr;
                            float ny = 128f + Mathf.Sin(ang) * rr;
                            float wd = Mathf.Lerp(2.2f, 0.7f, f);
                            float al = Mathf.Lerp(0.9f, 0.15f, f);
                            c.Line(px, py, nx, ny, wd, 0.85f, 0.78f, 1f, al);
                            c.Line(px, py, nx, ny, wd * 2.6f, 0.54f, 0.30f, 1f, al * 0.26f);
                            px = nx;
                            py = ny;
                        }
                        if (i % 2 == 0)
                        {
                            float rr2 = pr + (len - pr) * 0.55f;
                            float bx = 128f + Mathf.Cos(ang) * rr2;
                            float by = 128f + Mathf.Sin(ang) * rr2;
                            float ba = ang + (UltimateFxHost.Hash01(i * 7 + 2) - 0.5f) * 1.6f;
                            c.Line(bx, by, bx + Mathf.Cos(ba) * 22f, by + Mathf.Sin(ba) * 22f,
                                0.9f, 0.85f, 0.78f, 1f, 0.35f);
                        }
                    }
                    c.Disc(128f, 128f, 9f, 9f, 0.043f, 0.024f, 0.078f, 0.85f);
                    _crack = c.ToSprite(0.5f, 0.5f);
                    return _crack;
                }
            }

            // 近景碎片：四边形玻璃，带紫白边高光
            internal static Sprite ShardA
            {
                get
                {
                    if (_shardA != null) return _shardA;
                    var c = new UltimateCanvas(64, 64);
                    Vector2[] q = {
                        new Vector2(9f, 11f), new Vector2(55f, 7f),
                        new Vector2(49f, 57f), new Vector2(15f, 49f)
                    };
                    for (int y = 0; y < 64; y++)
                    {
                        float g = Mathf.InverseLerp(4f, 60f, y);
                        for (int x = 0; x < 64; x++)
                        {
                            if (!InQuad(q, x + 0.5f, y + 0.5f)) continue;
                            c.Blend(x, y, Mathf.Lerp(0.16f, 0.44f, g),
                                Mathf.Lerp(0.09f, 0.26f, g), Mathf.Lerp(0.30f, 0.76f, g),
                                0.42f + 0.22f * g);
                        }
                    }
                    for (int i = 0; i < 4; i++)
                    {
                        int j = (i + 1) % 4;
                        c.Line(q[i].x, q[i].y, q[j].x, q[j].y, 2.1f, 0.85f, 0.78f, 1f, 0.9f);
                    }
                    c.Line(q[3].x, q[3].y, q[1].x, q[1].y, 1.1f, 1f, 1f, 1f, 0.30f);
                    c.Glow(32f, 32f, 22f, 0.54f, 0.30f, 1f, 0.16f);
                    _shardA = c.ToSprite(0.5f, 0.5f);
                    return _shardA;
                }
            }

            // 远景碎片：窄四边形，更暗更薄
            internal static Sprite ShardB
            {
                get
                {
                    if (_shardB != null) return _shardB;
                    var c = new UltimateCanvas(64, 64);
                    Vector2[] q = {
                        new Vector2(10f, 14f), new Vector2(54f, 20f),
                        new Vector2(44f, 50f), new Vector2(16f, 54f)
                    };
                    for (int y = 0; y < 64; y++)
                    {
                        float g = Mathf.InverseLerp(8f, 58f, y);
                        for (int x = 0; x < 64; x++)
                        {
                            if (!InQuad(q, x + 0.5f, y + 0.5f)) continue;
                            c.Blend(x, y, Mathf.Lerp(0.12f, 0.30f, g),
                                Mathf.Lerp(0.07f, 0.18f, g), Mathf.Lerp(0.24f, 0.52f, g),
                                0.30f + 0.16f * g);
                        }
                    }
                    for (int i = 0; i < 4; i++)
                    {
                        int j = (i + 1) % 4;
                        c.Line(q[i].x, q[i].y, q[j].x, q[j].y, 1.5f, 0.78f, 0.70f, 1f, 0.55f);
                    }
                    _shardB = c.ToSprite(0.5f, 0.5f);
                    return _shardB;
                }
            }

            // 紫色星云：多层柔光 + 两条旋臂
            internal static Sprite Nebula
            {
                get
                {
                    if (_nebula != null) return _nebula;
                    var c = new UltimateCanvas(96, 96);
                    for (int i = 0; i < 12; i++)
                    {
                        float a = i * 0.72f + UltimateFxHost.Hash01(i * 11 + 2) * 0.8f;
                        float rr = 8f + UltimateFxHost.Hash01(i * 13 + 1) * 24f;
                        float px = 48f + Mathf.Cos(a) * rr * 0.9f;
                        float py = 48f + Mathf.Sin(a) * rr * 0.75f;
                        float rad = 10f + UltimateFxHost.Hash01(i * 7 + 3) * 14f;
                        float h = UltimateFxHost.Hash01(i * 5 + 2);
                        c.Glow(px, py, rad, Mathf.Lerp(0.42f, 0.60f, h),
                            Mathf.Lerp(0.18f, 0.36f, h), 1f,
                            0.15f + 0.10f * UltimateFxHost.Hash01(i * 3 + 9));
                    }
                    c.Arc(48f, 48f, 26f, 5f, 20f, 150f, 0.62f, 0.38f, 1f, 0.22f);
                    c.Arc(48f, 48f, 18f, 4f, 200f, 120f, 0.85f, 0.72f, 1f, 0.18f);
                    c.Glow(48f, 48f, 30f, 0.62f, 0.42f, 1f, 0.16f);
                    _nebula = c.ToSprite(0.5f, 0.5f);
                    return _nebula;
                }
            }

            internal static Sprite Star
            {
                get
                {
                    if (_star != null) return _star;
                    var c = new UltimateCanvas(24, 24);
                    c.Glow(12f, 12f, 11f, 0.85f, 0.78f, 1f, 0.80f);
                    c.Line(12f, 2f, 12f, 22f, 1.1f, 0.54f, 0.30f, 1f, 0.35f);
                    c.Line(2f, 12f, 22f, 12f, 1.1f, 0.54f, 0.30f, 1f, 0.35f);
                    c.Disc(12f, 12f, 1.7f, 1.7f, 1f, 1f, 1f, 1f);
                    _star = c.ToSprite(0.5f, 0.5f);
                    return _star;
                }
            }

            internal static Sprite Mist
            {
                get
                {
                    if (_mist != null) return _mist;
                    var c = new UltimateCanvas(128, 64);
                    c.Disc(64f, 30f, 54f, 12f, 0.54f, 0.30f, 1f, 0.10f);
                    for (int i = 0; i < 10; i++)
                    {
                        float x = 14f + UltimateFxHost.Hash01(i * 19 + 5) * 100f;
                        float y = 22f + UltimateFxHost.Hash01(i * 31 + 7) * 22f;
                        float r = 8f + UltimateFxHost.Hash01(i * 43 + 3) * 14f;
                        c.Glow(x, y, r, 0.54f, 0.30f, 1f, 0.16f);
                    }
                    _mist = c.ToSprite(0.5f, 0.5f);
                    return _mist;
                }
            }

            // 贴地投影：紫光椭圆 + 一圈亮环（摆位时压扁到 0.4）
            internal static Sprite Ground
            {
                get
                {
                    if (_ground != null) return _ground;
                    var c = new UltimateCanvas(256, 256);
                    c.Glow(128f, 128f, 118f, 0.54f, 0.30f, 1f, 0.26f);
                    c.Glow(128f, 128f, 72f, 0.62f, 0.42f, 1f, 0.18f);
                    c.Ring(128f, 128f, 98f, 8f, 0.85f, 0.78f, 1f, 0.50f);
                    c.Ring(128f, 128f, 110f, 3f, 0.54f, 0.30f, 1f, 0.32f);
                    _ground = c.ToSprite(0.5f, 0.5f);
                    return _ground;
                }
            }

            // 起手黑点：纯黑核 + 紫白细描边 + 外侧紫光
            internal static Sprite Tip
            {
                get
                {
                    if (_tip != null) return _tip;
                    var c = new UltimateCanvas(64, 64);
                    c.Glow(32f, 32f, 30f, 0.54f, 0.30f, 1f, 0.55f);
                    c.Disc(32f, 32f, 12.5f, 12.5f, 0.043f, 0.024f, 0.078f, 1f);
                    c.Ring(32f, 32f, 13.6f, 2.2f, 0.85f, 0.78f, 1f, 0.90f);
                    c.Arc(32f, 32f, 15.4f, 2f, 40f, 70f, 1f, 1f, 1f, 0.70f);
                    c.Arc(32f, 32f, 15.4f, 2f, 210f, 55f, 0.85f, 0.78f, 1f, 0.50f);
                    _tip = c.ToSprite(0.5f, 0.5f);
                    return _tip;
                }
            }

            // 释放闪光：竖向白芯光条
            internal static Sprite Flare
            {
                get
                {
                    if (_flare != null) return _flare;
                    var c = new UltimateCanvas(96, 96);
                    for (int y = 0; y < 96; y++)
                    {
                        float t = (y + 0.5f) / 96f;
                        float body = Mathf.Pow(Mathf.Sin(t * Mathf.PI), 0.75f);
                        float half = 4.5f * body + 1f;
                        for (int x = 0; x < 96; x++)
                        {
                            float dx = Mathf.Abs(x + 0.5f - 48f);
                            if (dx > half) continue;
                            float a = 1f - dx / half;
                            c.Blend(x, y, 1f - 0.10f * a, 1f - 0.22f * a, 1f, a * a * body * 0.95f);
                        }
                    }
                    c.Glow(48f, 48f, 34f, 0.85f, 0.75f, 1f, 0.24f);
                    _flare = c.ToSprite(0.5f, 0.5f);
                    return _flare;
                }
            }

            private static float Cross(float pAx, float pAy, float pBx, float pBy)
            {
                return pAx * pBy - pAy * pBx;
            }

            private static bool InQuad(Vector2[] pQ, float pX, float pY)
            {
                float s0 = Cross(pQ[1].x - pQ[0].x, pQ[1].y - pQ[0].y, pX - pQ[0].x, pY - pQ[0].y);
                float s1 = Cross(pQ[2].x - pQ[1].x, pQ[2].y - pQ[1].y, pX - pQ[1].x, pY - pQ[1].y);
                float s2 = Cross(pQ[3].x - pQ[2].x, pQ[3].y - pQ[2].y, pX - pQ[2].x, pY - pQ[2].y);
                float s3 = Cross(pQ[0].x - pQ[3].x, pQ[0].y - pQ[3].y, pX - pQ[3].x, pY - pQ[3].y);
                bool pos = s0 >= 0f && s1 >= 0f && s2 >= 0f && s3 >= 0f;
                bool neg = s0 <= 0f && s1 <= 0f && s2 <= 0f && s3 <= 0f;
                return pos || neg;
            }

            internal static void Clear()
            {
                _slit = null;
                _rim = null;
                _crack = null;
                _shardA = null;
                _shardB = null;
                _nebula = null;
                _star = null;
                _mist = null;
                _ground = null;
                _tip = null;
                _flare = null;
            }
        }
    }
}
