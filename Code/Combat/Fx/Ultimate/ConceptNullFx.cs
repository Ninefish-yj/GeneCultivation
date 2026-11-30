using System.Collections.Generic;
using UnityEngine;

namespace Code.Combat.Fx
{
    /// <summary>
    /// 概念湮灭：白色选中框浮出 → 框内抽色、像素块上浮错位 → 整体缩成黑点 + 一次白闪 → 噪点扩散。
    /// 配色：白 #FFFFFF / 浅灰 #F2F2F2 / 中灰 #9A9A9A / 深灰 #4D4D4D，全程低饱和。
    /// </summary>
    public static class ConceptNullFx
    {
        private const float Duration = 1.36f;
        private const float TCharge = 0.20f;
        private const float TRelease = 0.54f;
        private const float TRest = 1.09f;
        private const float TFlash = 0.99f;

        private const int NearBlocks = 8;
        private const int FarBlocks = 10;
        private const int NearNoise = 7;
        private const int FarNoise = 6;

        private const float Light = 0.949f; // #F2F2F2
        private const float Mid = 0.604f;   // #9A9A9A
        private const float Dark = 0.302f;  // #4D4D4D

        private sealed class Show
        {
            public Vector2 Pos;
            public Color Tint;
            public float Age;
            public float Scale;
            public GameObject Root;
            public SpriteRenderer Ground;
            public SpriteRenderer GroundRing;
            public SpriteRenderer Wash;
            public SpriteRenderer Scan;
            public SpriteRenderer Streak;
            public SpriteRenderer Halo;
            public SpriteRenderer Core;
            public SpriteRenderer Flash;
            public SpriteRenderer[] Edge;
            public SpriteRenderer[] Corner;
            public SpriteRenderer[] Near;
            public SpriteRenderer[] Far;
            public SpriteRenderer[] NoiseN;
            public SpriteRenderer[] NoiseF;
            public Vector4[] NearSeed;
            public Vector4[] FarSeed;
            public Vector4[] NoiseNSeed;
            public Vector4[] NoiseFSeed;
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
            // 只取一丝色相：线框仍以白灰为主，避免高饱和破坏「概念」的冷感
            show.Tint = Color.Lerp(Color.white, pColor, 0.07f);
            show.Tint.a = 1f;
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
            var go = UltimateFxHost.NewGroup("GeneConceptNull");
            pShow.Root = go;
            Color tint = pShow.Tint;

            // 地面层：方形暗影框（压扁 0.42）+ 外扩灰环，给塌缩一个落地锚点
            pShow.Ground = UltimateFxHost.Add(go, "groundFrame", UltimateFxHost.OrderGround);
            pShow.Ground.sprite = Art.GroundSquare;
            pShow.GroundRing = UltimateFxHost.Add(go, "groundRing", UltimateFxHost.OrderGround);
            pShow.GroundRing.sprite = Art.Halo;
            pShow.GroundRing.color = new Color(0.40f, 0.40f, 0.42f, 1f);

            // 抽色灰罩与扫描条
            pShow.Wash = UltimateFxHost.Add(go, "wash", UltimateFxHost.OrderShadow);
            pShow.Wash.sprite = Art.Wash;
            pShow.Scan = UltimateFxHost.Add(go, "scan", UltimateFxHost.OrderNear);
            pShow.Scan.sprite = Art.Scan;

            // 后层像素块：暗灰、个头小、上升慢
            pShow.Far = new SpriteRenderer[FarBlocks];
            pShow.FarSeed = new Vector4[FarBlocks];
            for (int i = 0; i < FarBlocks; i++)
            {
                pShow.Far[i] = UltimateFxHost.Add(go, "far" + i, UltimateFxHost.OrderMid);
                pShow.Far[i].sprite = i % 2 == 0 ? Art.BlockFarL : Art.BlockFarS;
                pShow.FarSeed[i] = new Vector4(
                    UltimateFxHost.Hash01(i * 41 + 7) * 2f - 1f,
                    UltimateFxHost.Hash01(i * 67 + 19),
                    UltimateFxHost.Hash01(i * 89 + 5),
                    UltimateFxHost.Hash01(i * 23 + 31));
            }

            // 塌缩层：内收光环 / 径向拉线 / 黑点 / 单次白闪
            pShow.Streak = UltimateFxHost.Add(go, "streak", UltimateFxHost.OrderMid);
            pShow.Streak.sprite = Art.Streak;
            pShow.Streak.color = new Color(0.55f, 0.55f, 0.57f, 1f);
            pShow.Halo = UltimateFxHost.Add(go, "halo", UltimateFxHost.OrderFront);
            pShow.Halo.sprite = Art.Halo;
            pShow.Halo.color = new Color(0.88f, 0.88f, 0.90f, 1f);
            pShow.Core = UltimateFxHost.Add(go, "core", UltimateFxHost.OrderFront);
            pShow.Core.sprite = Art.Core;
            pShow.Flash = UltimateFxHost.Add(go, "flash", UltimateFxHost.OrderTop + 1);
            pShow.Flash.sprite = Art.Flash;

            // 前层像素块：浅灰、个头大、上升快，压在线框之下
            pShow.Near = new SpriteRenderer[NearBlocks];
            pShow.NearSeed = new Vector4[NearBlocks];
            for (int i = 0; i < NearBlocks; i++)
            {
                pShow.Near[i] = UltimateFxHost.Add(go, "near" + i, UltimateFxHost.OrderNear);
                pShow.Near[i].sprite = i % 3 == 0 ? Art.BlockNearL : Art.BlockNearS;
                pShow.NearSeed[i] = new Vector4(
                    UltimateFxHost.Hash01(i * 53 + 11) * 2f - 1f,
                    UltimateFxHost.Hash01(i * 71 + 3),
                    UltimateFxHost.Hash01(i * 97 + 17),
                    UltimateFxHost.Hash01(i * 29 + 43));
            }

            // 选中框：四角标（粗）+ 四边线（细）
            pShow.Edge = new SpriteRenderer[4];
            pShow.Corner = new SpriteRenderer[4];
            for (int i = 0; i < 4; i++)
            {
                pShow.Edge[i] = UltimateFxHost.Add(go, "edge" + i, UltimateFxHost.OrderTop);
                pShow.Edge[i].sprite = Art.FrameEdge;
                pShow.Edge[i].color = tint;
                pShow.Corner[i] = UltimateFxHost.Add(go, "corner" + i, UltimateFxHost.OrderTop);
                pShow.Corner[i].sprite = Art.FrameCorner;
                pShow.Corner[i].color = tint;
            }

            // 余韵噪点：近层浅灰在 Top，远层中灰在 Mid
            pShow.NoiseN = new SpriteRenderer[NearNoise];
            pShow.NoiseNSeed = new Vector4[NearNoise];
            for (int i = 0; i < NearNoise; i++)
            {
                pShow.NoiseN[i] = UltimateFxHost.Add(go, "noiseN" + i, UltimateFxHost.OrderTop);
                pShow.NoiseN[i].sprite = Art.Noise;
                pShow.NoiseNSeed[i] = MakeNoiseSeed(i * 3 + 1);
            }
            pShow.NoiseF = new SpriteRenderer[FarNoise];
            pShow.NoiseFSeed = new Vector4[FarNoise];
            for (int i = 0; i < FarNoise; i++)
            {
                pShow.NoiseF[i] = UltimateFxHost.Add(go, "noiseF" + i, UltimateFxHost.OrderMid);
                pShow.NoiseF[i].sprite = Art.Noise;
                pShow.NoiseF[i].color = new Color(Mid, Mid, Mid, 1f);
                pShow.NoiseFSeed[i] = MakeNoiseSeed(i * 3 + 200);
            }
            return true;
        }

        private static Vector4 MakeNoiseSeed(int pIndex)
        {
            return new Vector4(
                UltimateFxHost.Hash01(pIndex * 37 + 5),
                UltimateFxHost.Hash01(pIndex * 59 + 13),
                UltimateFxHost.Hash01(pIndex * 83 + 23),
                UltimateFxHost.Hash01(pIndex * 101 + 41));
        }

        private static void Place(Show pShow)
        {
            float age = pShow.Age;
            float k = pShow.Scale;
            Vector2 center = pShow.Pos + new Vector2(0f, 0.86f * k);

            float sel = UltimateFxHost.Smooth(Mathf.InverseLerp(0.01f, 0.19f, age));
            float drain = UltimateFxHost.Smooth(Mathf.InverseLerp(TCharge, 0.51f, age));
            float pull = UltimateFxHost.EaseIn(Mathf.InverseLerp(TRelease + 0.04f, 0.97f, age));
            float gone = UltimateFxHost.Smooth(Mathf.InverseLerp(TRest, 1.27f, age));
            float flash = FlashAt(age);
            float settle = 1f - UltimateFxHost.Smooth(Mathf.InverseLerp(1.02f, 1.17f, age));
            float half = Mathf.Lerp(1.20f, 3.35f, UltimateFxHost.EaseOut(sel)) * k * (1f - 0.86f * pull);

            PlaceGround(pShow, sel, pull, gone);
            PlaceFrame(pShow, center, half, age, sel, drain, settle, flash);
            PlaceDrain(pShow, center, half, age, drain, pull, gone);
            PlaceBlocks(pShow, center, half, age, pull, gone);
            PlaceCollapse(pShow, center, age, k, flash, settle);
            PlaceNoise(pShow, center, age, k);
        }

        private static void PlaceGround(Show pShow, float pSel, float pPull, float pGone)
        {
            float w = 5.6f * pShow.Scale * (1f - 0.52f * pPull);
            float a = 0.82f * pSel * (1f - pGone);
            UltimateFxHost.Place(pShow.Ground, pShow.Pos, w, w * 0.42f, 0f, a);

            // 贴地灰环向外扩，与中心内收光环反向运动
            float rt = UltimateFxHost.EaseOut(Mathf.InverseLerp(0.50f, 1.10f, pShow.Age));
            float rw = Mathf.Lerp(1.7f, 7.6f, rt) * pShow.Scale;
            UltimateFxHost.Place(pShow.GroundRing, pShow.Pos, rw, rw * 0.40f, 0f,
                (1f - rt) * 0.46f * pSel);
        }

        private static void PlaceFrame(Show pShow, Vector2 pCenter, float pHalf, float pAge,
            float pSel, float pDrain, float pSettle, float pFlash)
        {
            float frameA = pSel * (0.92f - 0.44f * pDrain) * pSettle + pFlash * 1.15f;
            if (pSel <= 0.001f)
            {
                for (int i = 0; i < 4; i++)
                {
                    UltimateFxHost.Hide(pShow.Edge[i]);
                    UltimateFxHost.Hide(pShow.Corner[i]);
                }
                return;
            }

            // 框线必须自身有厚度：0.05 世界单位在 20px/格 下只有 1 像素，等于看不见。
            float th = Mathf.Min(0.34f, pHalf * 0.11f) * pShow.Scale;
            float ew = pHalf * 2f + th * 2f;
            for (int i = 0; i < 4; i++)
            {
                float delay = 0.015f * i;
                float on = UltimateFxHost.Smooth(Mathf.InverseLerp(delay, delay + 0.10f, pAge));
                float a = frameA * on * (i < 2 ? 0.92f : 0.80f);
                Vector2 p = pCenter;
                float rot = 0f;
                if (i == 0) p.y += pHalf;
                else if (i == 1) p.y -= pHalf;
                else if (i == 2) p.x -= pHalf;
                else p.x += pHalf;
                if (i >= 2) rot = 90f;
                UltimateFxHost.Place(pShow.Edge[i], p, ew, th, rot, a);
            }

            float cs = Mathf.Min(0.46f, pHalf * 0.55f) * pShow.Scale * (1f + 0.18f * pFlash);
            float ch = pHalf + 0.01f;
            for (int i = 0; i < 4; i++)
            {
                float on = UltimateFxHost.Smooth(Mathf.InverseLerp(0.045f + i * 0.022f, 0.15f + i * 0.022f, pAge));
                float ca = frameA * on * (0.90f + 0.10f * UltimateFxHost.Pulse(pAge, 6f + i));
                float sx = (i == 0 || i == 3) ? 1f : -1f;
                float sy = i < 2 ? 1f : -1f;
                float rot = i * 90f;
                UltimateFxHost.Place(pShow.Corner[i],
                    new Vector2(pCenter.x + sx * ch, pCenter.y + sy * ch), cs, cs, rot, ca);
            }
        }

        private static void PlaceDrain(Show pShow, Vector2 pCenter, float pHalf, float pAge,
            float pDrain, float pPull, float pGone)
        {
            float w = pHalf * 1.90f;
            UltimateFxHost.Place(pShow.Wash, pCenter, w, w, 0f, 0.90f * pDrain * (1f - pGone));

            float st = Mathf.InverseLerp(0.24f, 0.615f, pAge);
            if (st <= 0f || st >= 1f || pPull >= 0.92f)
            {
                UltimateFxHost.Hide(pShow.Scan);
                return;
            }
            float y = pCenter.y - pHalf * 0.96f + pHalf * 1.92f * st;
            UltimateFxHost.Place(pShow.Scan, new Vector2(pCenter.x, y), pHalf * 1.9f,
                0.32f * pShow.Scale, 0f, Mathf.Sin(st * Mathf.PI) * 0.82f * (1f - 0.6f * pPull));
        }

        private static void PlaceBlocks(Show pShow, Vector2 pCenter, float pHalf, float pAge,
            float pPull, float pGone)
        {
            float k = pShow.Scale;
            for (int i = 0; i < NearBlocks; i++)
            {
                Vector4 sd = pShow.NearSeed[i];
                float appear = UltimateFxHost.Smooth(
                    Mathf.InverseLerp(0.22f + sd.w * 0.10f, 0.40f + sd.w * 0.10f, pAge));
                float rise = UltimateFxHost.EaseOut(
                    Mathf.InverseLerp(0.24f + sd.w * 0.12f, 0.74f, pAge));
                float a = appear * (0.96f - 0.34f * pPull) * (1f - pGone);
                if (a <= 0.01f)
                {
                    UltimateFxHost.Hide(pShow.Near[i]);
                    continue;
                }
                Vector2 p = pCenter + new Vector2(
                    sd.x * pHalf * 0.74f + Mathf.Sin(pAge * 6.2f + i * 1.9f) * 0.06f,
                    (sd.y - 0.5f) * pHalf * 1.58f + rise * (0.55f + sd.w * 0.95f) * k);
                p = Vector2.Lerp(p, pCenter, pPull);
                p.x = Mathf.Round(p.x * 14f) / 14f;
                p.y = Mathf.Round(p.y * 14f) / 14f;
                float size = (0.14f + sd.z * 0.16f) * k * (1f - 0.88f * pPull);
                size = Mathf.Round(size * 20f) / 20f;
                UltimateFxHost.Place(pShow.Near[i], p, size, size, 0f, a);
            }

            for (int i = 0; i < FarBlocks; i++)
            {
                Vector4 sd = pShow.FarSeed[i];
                float appear = UltimateFxHost.Smooth(
                    Mathf.InverseLerp(0.24f + sd.w * 0.12f, 0.44f + sd.w * 0.12f, pAge));
                float rise = UltimateFxHost.EaseOut(
                    Mathf.InverseLerp(0.26f + sd.w * 0.14f, 0.80f, pAge));
                float a = appear * 0.70f * (1f - 0.58f * pPull) * (1f - pGone);
                if (a <= 0.01f)
                {
                    UltimateFxHost.Hide(pShow.Far[i]);
                    continue;
                }
                Vector2 p = pCenter + new Vector2(
                    sd.x * pHalf * 0.90f - Mathf.Sin(pAge * 4.1f + i * 2.3f) * 0.05f,
                    (sd.y - 0.5f) * pHalf * 1.90f + rise * (0.30f + sd.w * 0.55f) * k);
                p = Vector2.Lerp(p, pCenter, pPull);
                p.x = Mathf.Round(p.x * 12f) / 12f;
                p.y = Mathf.Round(p.y * 12f) / 12f;
                float size = (0.09f + sd.z * 0.10f) * k * (1f - 0.90f * pPull);
                size = Mathf.Round(size * 20f) / 20f;
                UltimateFxHost.Place(pShow.Far[i], p, size, size, 0f, a);
            }
        }

        private static void PlaceCollapse(Show pShow, Vector2 pCenter, float pAge, float pK,
            float pFlash, float pSettle)
        {
            // 内收光环：半径一路缩小，同时缓慢自转，制造吸力
            float present = UltimateFxHost.Smooth(Mathf.InverseLerp(0.50f, 0.60f, pAge)) * pSettle;
            float ht = UltimateFxHost.EaseIn(Mathf.InverseLerp(0.54f, 1.00f, pAge));
            float hr = Mathf.Lerp(3.10f, 0.40f, ht) * pK;
            float ha = (0.20f + 0.58f * ht) * present + pFlash * 0.90f;
            if (ha <= 0.005f) UltimateFxHost.Hide(pShow.Halo);
            else UltimateFxHost.Place(pShow.Halo, pCenter, hr * 2f, hr * 2f, pAge * 34f, ha);

            // 径向拉线：从外向中心收，与光环反向自转
            float st = Mathf.InverseLerp(0.56f, 1.02f, pAge);
            if (st <= 0f || st >= 1f)
            {
                UltimateFxHost.Hide(pShow.Streak);
            }
            else
            {
                float sr = Mathf.Lerp(3.30f, 0.50f, UltimateFxHost.EaseIn(st)) * pK;
                UltimateFxHost.Place(pShow.Streak, pCenter, sr * 2f, sr * 2f,
                    pAge * -26f, Mathf.Sin(st * Mathf.PI) * 0.66f);
            }

            // 黑点：先胀到满，再在闪后湮灭
            float coreIn = UltimateFxHost.Smooth(Mathf.InverseLerp(0.78f, 0.97f, pAge));
            float coreOut = 1f - UltimateFxHost.Smooth(Mathf.InverseLerp(1.01f, 1.10f, pAge));
            float ca = coreIn * coreOut;
            if (ca <= 0.005f) UltimateFxHost.Hide(pShow.Core);
            else
            {
                float cs = Mathf.Lerp(0.16f, 1.00f, coreIn) * pK;
                UltimateFxHost.Place(pShow.Core, pCenter, cs, cs, 0f, ca);
            }

            // 唯一一次纯白闪，峰值在塌缩点
            if (pFlash <= 0.002f) UltimateFxHost.Hide(pShow.Flash);
            else UltimateFxHost.Place(pShow.Flash, pCenter, 6.2f * pK, 6.2f * pK, 0f, pFlash);
        }

        private static void PlaceNoise(Show pShow, Vector2 pCenter, float pAge, float pK)
        {
            float t = Mathf.InverseLerp(1.02f, Duration, pAge);
            float spread = UltimateFxHost.EaseOut(t);
            float alive = (1f - t) * Mathf.Clamp01(t * 12f);

            for (int i = 0; i < NearNoise; i++)
            {
                Vector4 sd = pShow.NoiseNSeed[i];
                if (alive <= 0.01f)
                {
                    UltimateFxHost.Hide(pShow.NoiseN[i]);
                    continue;
                }
                float ang = sd.x * Mathf.PI * 2f;
                Vector2 dir = new Vector2(Mathf.Cos(ang), Mathf.Sin(ang) * 0.62f);
                float r = (0.20f + spread * (1.20f + sd.y * 2.00f)) * pK;
                Vector2 p = pCenter + dir * r;
                p.x += Mathf.Sin(pAge * 8f + i * 1.3f) * 0.04f;
                float size = (0.05f + sd.z * 0.09f) * pK * (0.55f + 0.45f * alive);
                size = Mathf.Round(size * 24f) / 24f;
                UltimateFxHost.Place(pShow.NoiseN[i], p, size, size, 0f, alive * 0.85f);
            }

            for (int i = 0; i < FarNoise; i++)
            {
                Vector4 sd = pShow.NoiseFSeed[i];
                if (alive <= 0.01f)
                {
                    UltimateFxHost.Hide(pShow.NoiseF[i]);
                    continue;
                }
                float ang = sd.x * Mathf.PI * 2f + 0.4f;
                Vector2 dir = new Vector2(Mathf.Cos(ang), Mathf.Sin(ang) * 0.58f);
                float r = (0.16f + spread * (0.75f + sd.y * 1.35f)) * pK;
                Vector2 p = pCenter + dir * r;
                float size = (0.04f + sd.z * 0.06f) * pK * (0.6f + 0.4f * alive);
                UltimateFxHost.Place(pShow.NoiseF[i], p, size, size, 0f, alive * 0.46f);
            }
        }

        private static float FlashAt(float pAge)
        {
            float d = Mathf.Abs(pAge - TFlash) / 0.07f;
            if (d >= 1f) return 0f;
            float f = 1f - d;
            return f * f;
        }

        private static class Art
        {
            private static Sprite _groundSquare;
            private static Sprite _frameEdge;
            private static Sprite _frameCorner;
            private static Sprite _wash;
            private static Sprite _scan;
            private static Sprite _blockNearL;
            private static Sprite _blockNearS;
            private static Sprite _blockFarL;
            private static Sprite _blockFarS;
            private static Sprite _core;
            private static Sprite _halo;
            private static Sprite _streak;
            private static Sprite _flash;
            private static Sprite _noise;

            private static void Rect(UltimateCanvas pC, int pX0, int pY0, int pX1, int pY1,
                float pR, float pG, float pB, float pA)
            {
                for (int y = pY0; y <= pY1; y++)
                {
                    for (int x = pX0; x <= pX1; x++) pC.Blend(x, y, pR, pG, pB, pA);
                }
            }

            /// <summary>方形暗影框：软阴影底 + 硬边方框 + 四角加重。</summary>
            internal static Sprite GroundSquare
            {
                get
                {
                    if (_groundSquare != null) return _groundSquare;
                    var c = new UltimateCanvas(256, 256);
                    for (int y = 0; y < 256; y++)
                    {
                        for (int x = 0; x < 256; x++)
                        {
                            float ax = Mathf.Abs(x + 0.5f - 128f);
                            float ay = Mathf.Abs(y + 0.5f - 128f);
                            float sq = Mathf.Max(ax, ay);
                            if (sq > 118f) continue;
                            float a = 0.34f * (1f - (sq / 118f) * (sq / 118f));
                            if (sq >= 106f && sq <= 110f) a += 0.34f;
                            else if (sq > 110f) a *= 0.55f;
                            if ((Mathf.Abs(ax - 108f) < 13f && Mathf.Abs(ay - 108f) < 3.2f)
                                || (Mathf.Abs(ay - 108f) < 13f && Mathf.Abs(ax - 108f) < 3.2f))
                                a += 0.28f;
                            c.Blend(x, y, 0.055f, 0.055f, 0.070f, a);
                        }
                    }
                    _groundSquare = c.ToSprite(0.5f, 0.5f);
                    return _groundSquare;
                }
            }

            /// <summary>四边细线：2px 白核 + 两侧灰肩。</summary>
            internal static Sprite FrameEdge
            {
                get
                {
                    if (_frameEdge != null) return _frameEdge;
                    var c = new UltimateCanvas(256, 8);
                    for (int x = 0; x < 256; x++)
                    {
                        float e = Mathf.Clamp01(Mathf.Min(x, 255 - x) / 5f);
                        c.Blend(x, 3, 1f, 1f, 1f, 0.95f * e);
                        c.Blend(x, 4, 1f, 1f, 1f, 0.95f * e);
                        c.Blend(x, 2, Light, Light, Light, 0.38f * e);
                        c.Blend(x, 5, Light, Light, Light, 0.38f * e);
                    }
                    _frameEdge = c.ToSprite(0.5f, 0.5f);
                    return _frameEdge;
                }
            }

            /// <summary>四角标：粗 L 臂 + 高光芯 + 内侧点标，明显比边线重。</summary>
            internal static Sprite FrameCorner
            {
                get
                {
                    if (_frameCorner != null) return _frameCorner;
                    var c = new UltimateCanvas(96, 96);
                    Rect(c, 46, 84, 92, 92, 1f, 1f, 1f, 1f);
                    Rect(c, 84, 46, 92, 92, 1f, 1f, 1f, 1f);
                    Rect(c, 46, 84, 92, 86, Mid, Mid, Mid, 0.72f);
                    Rect(c, 84, 46, 86, 92, Mid, Mid, Mid, 0.82f);
                    Rect(c, 50, 89, 87, 91, 1f, 1f, 1f, 1f);
                    Rect(c, 89, 50, 91, 87, 1f, 1f, 1f, 1f);
                    Rect(c, 39, 88, 45, 90, 1f, 1f, 1f, 0.85f);
                    Rect(c, 88, 39, 90, 45, 1f, 1f, 1f, 0.85f);
                    Rect(c, 54, 77, 59, 82, 1f, 1f, 1f, 0.9f);
                    _frameCorner = c.ToSprite(23f / 24f, 23f / 24f);
                    return _frameCorner;
                }
            }

            /// <summary>抽色灰罩：8px 棋盘抖动 + 上淡下浓。</summary>
            internal static Sprite Wash
            {
                get
                {
                    if (_wash != null) return _wash;
                    var c = new UltimateCanvas(256, 256);
                    for (int y = 8; y < 248; y++)
                    {
                        for (int x = 8; x < 248; x++)
                        {
                            float edge = Mathf.Clamp01(
                                Mathf.Min(Mathf.Min(x - 8, 247 - x), Mathf.Min(y - 8, 247 - y)) / 9f);
                            int cell = ((x >> 3) + (y >> 3) * 5) & 3;
                            float a = 0.17f + (cell == 1 ? 0.05f : 0f) + (cell == 2 ? 0.03f : 0f);
                            a *= edge * (0.78f + 0.42f * (1f - y / 255f));
                            float g = 0.60f + (cell == 3 ? 0.03f : 0f);
                            c.Blend(x, y, g, g, g + 0.01f, a);
                        }
                    }
                    _wash = c.ToSprite(0.5f, 0.5f);
                    return _wash;
                }
            }

            /// <summary>抽色扫描条：一条硬白线带灰肩。</summary>
            internal static Sprite Scan
            {
                get
                {
                    if (_scan != null) return _scan;
                    var c = new UltimateCanvas(256, 20);
                    for (int x = 0; x < 256; x++)
                    {
                        float e = Mathf.Clamp01(Mathf.Min(x, 255 - x) / 12f);
                        c.Blend(x, 9, 1f, 1f, 1f, 0.92f * e);
                        c.Blend(x, 10, 1f, 1f, 1f, 0.92f * e);
                        c.Blend(x, 8, Light, Light, Light, 0.34f * e);
                        c.Blend(x, 11, Light, Light, Light, 0.34f * e);
                        c.Blend(x, 7, Mid, Mid, Mid, 0.16f * e);
                        c.Blend(x, 12, Mid, Mid, Mid, 0.16f * e);
                    }
                    _scan = c.ToSprite(0.5f, 0.5f);
                    return _scan;
                }
            }

            /// <summary>通用像素块：实体 + 顶部高光 + 底部/右侧暗边，边缘全硬无羽化。</summary>
            private static Sprite Block(int pSize, float pBody, float pTop, float pBottom, float pSide)
            {
                var c = new UltimateCanvas(pSize, pSize);
                int m = Mathf.Max(1, pSize / 16);
                int e = Mathf.Max(1, pSize / 8);
                int hi = pSize - 1 - m;
                Rect(c, m, m, hi, hi, pBody, pBody, pBody, 1f);
                Rect(c, m, hi - e, hi, hi, pTop, pTop, pTop, 1f);
                Rect(c, m, m, hi, m + e, pBottom, pBottom, pBottom, 1f);
                Rect(c, hi - e, m, hi, hi, pSide, pSide, pSide, 0.92f);
                return c.ToSprite(0.5f, 0.5f);
            }

            internal static Sprite BlockNearL
            {
                get
                {
                    if (_blockNearL != null) return _blockNearL;
                    _blockNearL = Block(40, Light, 1f, 0.42f, Mid);
                    return _blockNearL;
                }
            }

            internal static Sprite BlockNearS
            {
                get
                {
                    if (_blockNearS != null) return _blockNearS;
                    _blockNearS = Block(22, Light, 1f, 0.40f, Mid);
                    return _blockNearS;
                }
            }

            internal static Sprite BlockFarL
            {
                get
                {
                    if (_blockFarL != null) return _blockFarL;
                    _blockFarL = Block(26, Dark, 0.44f, 0.18f, 0.23f);
                    return _blockFarL;
                }
            }

            internal static Sprite BlockFarS
            {
                get
                {
                    if (_blockFarS != null) return _blockFarS;
                    _blockFarS = Block(12, Dark, 0.43f, 0.16f, 0.20f);
                    return _blockFarS;
                }
            }

            /// <summary>黑点：纯黑核 + 一圈细亮边 + 外侧暗晕。</summary>
            internal static Sprite Core
            {
                get
                {
                    if (_core != null) return _core;
                    var c = new UltimateCanvas(96, 96);
                    for (int y = 0; y < 96; y++)
                    {
                        for (int x = 0; x < 96; x++)
                        {
                            float dx = x + 0.5f - 48f;
                            float dy = y + 0.5f - 48f;
                            float d = Mathf.Sqrt(dx * dx + dy * dy);
                            if (d < 21f) c.Blend(x, y, 0f, 0f, 0f, 1f);
                            else if (d < 23.5f) c.Blend(x, y, 0.05f, 0.05f, 0.06f, 1f);
                            else if (d < 25.5f) c.Blend(x, y, 0.82f, 0.82f, 0.84f, 0.72f);
                            else if (d < 47f)
                            {
                                float t = 1f - (d - 25.5f) / 21.5f;
                                c.Blend(x, y, 0.02f, 0.02f, 0.03f, 0.50f * t * t);
                            }
                        }
                    }
                    _core = c.ToSprite(0.5f, 0.5f);
                    return _core;
                }
            }

            /// <summary>内收光环：细主环 + 内衬 + 四段加重弧。</summary>
            internal static Sprite Halo
            {
                get
                {
                    if (_halo != null) return _halo;
                    var c = new UltimateCanvas(192, 192);
                    c.Ring(96f, 96f, 84f, 2.6f, 1f, 1f, 1f, 0.85f);
                    c.Ring(96f, 96f, 77f, 1.3f, 0.82f, 0.82f, 0.84f, 0.45f);
                    for (int i = 0; i < 4; i++)
                        c.Arc(96f, 96f, 85f, 5.2f, i * 90f + 12f, 24f, 1f, 1f, 1f, 0.9f);
                    _halo = c.ToSprite(0.5f, 0.5f);
                    return _halo;
                }
            }

            /// <summary>径向细线：由外向内收的吸力条纹。</summary>
            internal static Sprite Streak
            {
                get
                {
                    if (_streak != null) return _streak;
                    var c = new UltimateCanvas(128, 128);
                    for (int i = 0; i < 22; i++)
                    {
                        float ang = i * (Mathf.PI * 2f / 22f)
                            + UltimateFxHost.Hash01(i * 13 + 1) * 0.16f;
                        float r0 = 22f + UltimateFxHost.Hash01(i * 7 + 3) * 8f;
                        float r1 = 56f + UltimateFxHost.Hash01(i * 11 + 5) * 6f;
                        float g = 0.42f + 0.40f * UltimateFxHost.Hash01(i * 17 + 9);
                        float ca = Mathf.Cos(ang);
                        float sa = Mathf.Sin(ang);
                        c.Line(64f + ca * r0, 64f + sa * r0, 64f + ca * r1, 64f + sa * r1,
                            1.3f, g, g, g, 0.72f);
                    }
                    _streak = c.ToSprite(0.5f, 0.5f);
                    return _streak;
                }
            }

            /// <summary>塌缩白闪：柔光 + 过曝核 + 四芒，只此一份、只闪一次。</summary>
            internal static Sprite Flash
            {
                get
                {
                    if (_flash != null) return _flash;
                    var c = new UltimateCanvas(256, 256);
                    c.Glow(128f, 128f, 127f, 1f, 1f, 1f, 0.42f);
                    c.Disc(128f, 128f, 30f, 30f, 1f, 1f, 1f, 0.95f);
                    c.Star(128f, 128f, 96f, 4, 18f, 1f, 1f, 1f, 0.46f);
                    _flash = c.ToSprite(0.5f, 0.5f);
                    return _flash;
                }
            }

            /// <summary>噪点：若干硬边 1~3px 小方块散布。</summary>
            internal static Sprite Noise
            {
                get
                {
                    if (_noise != null) return _noise;
                    var c = new UltimateCanvas(32, 32);
                    for (int i = 0; i < 16; i++)
                    {
                        int x = 2 + (int)(UltimateFxHost.Hash01(i * 29 + 3) * 27f);
                        int y = 2 + (int)(UltimateFxHost.Hash01(i * 41 + 11) * 27f);
                        int w = UltimateFxHost.Hash01(i * 53 + 7) < 0.5f ? 1 : 2;
                        int h = UltimateFxHost.Hash01(i * 67 + 13) < 0.5f ? 1 : 2;
                        float g = 0.55f + 0.45f * UltimateFxHost.Hash01(i * 79 + 17);
                        Rect(c, x, y, x + w, y + h, g, g, g, 0.95f);
                    }
                    _noise = c.ToSprite(0.5f, 0.5f);
                    return _noise;
                }
            }

            internal static void Clear()
            {
                _groundSquare = null; _frameEdge = null; _frameCorner = null; _wash = null;
                _scan = null; _blockNearL = null; _blockNearS = null; _blockFarL = null;
                _blockFarS = null; _core = null; _halo = null; _streak = null;
                _flash = null; _noise = null;
            }
        }
    }
}
