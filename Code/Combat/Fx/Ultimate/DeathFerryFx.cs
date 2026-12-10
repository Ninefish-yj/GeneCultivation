using System.Collections.Generic;
using UnityEngine;

namespace Code.Combat.Fx
{
    /// <summary>
    /// 黄泉引：巨型镰锋横斩撕开黄泉裂隙，灰白雾气渗出、衰老灰烬自目标剥落下沉，末段弧光断裂成粒子。
    /// 贴图全部程序化烘焙并静态缓存。
    /// </summary>
    public static class DeathFerryFx
    {
        private const float Duration = 1.45f;

        private const int GhostCount = 3;
        private const int MistNearCount = 5;
        private const int MistFarCount = 4;
        private const int AshNearCount = 7;
        private const int AshFarCount = 6;
        private const int ShardCount = 10;

        // 镰刃贴图几何（画布 512 x 192，圆心基线 y=96）
        private const float ArcCanvasW = 512f;
        private const float ArcCanvasH = 192f;
        private const float ArcMidY = 96f;
        private const float ArcBaseY = 84f;
        private const float ArcSag = 40f;

        private sealed class Show
        {
            public Vector2 Pos;
            public float Age;
            public float Scale;
            public GameObject Root;
            public SpriteRenderer BladeEdge;
            public SpriteRenderer BladeBody;
            public SpriteRenderer BladeBack;
            public SpriteRenderer[] Ghosts;
            public SpriteRenderer Fissure;
            public SpriteRenderer FissureGlow;
            public SpriteRenderer Shadow;
            public SpriteRenderer RingA;
            public SpriteRenderer RingB;
            public SpriteRenderer[] MistNear;
            public SpriteRenderer[] MistFar;
            public Vector3[] MistNearSeed;
            public Vector3[] MistFarSeed;
            public SpriteRenderer[] AshNear;
            public SpriteRenderer[] AshFar;
            public Vector4[] AshNearSeed;
            public Vector4[] AshFarSeed;
            public SpriteRenderer[] Shards;
            public float[] ShardT;
            public float[] ShardSeed;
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

        // ---------- 构建 ----------

        private static bool Build(Show pShow)
        {
            var go = UltimateFxHost.NewGroup("GeneDeathFerry");
            pShow.Root = go;

            pShow.Shadow = UltimateFxHost.Add(go, "shadow", UltimateFxHost.OrderGround);
            pShow.Shadow.sprite = Art.Shadow;

            pShow.FissureGlow = UltimateFxHost.Add(go, "fissureGlow", UltimateFxHost.OrderGround);
            pShow.FissureGlow.sprite = Art.FissureGlow;

            pShow.Fissure = UltimateFxHost.Add(go, "fissure", UltimateFxHost.OrderShadow);
            pShow.Fissure.sprite = Art.Fissure;

            pShow.RingA = UltimateFxHost.Add(go, "ringA", UltimateFxHost.OrderShadow);
            pShow.RingA.sprite = Art.Ring;

            pShow.RingB = UltimateFxHost.Add(go, "ringB", UltimateFxHost.OrderShadow);
            pShow.RingB.sprite = Art.Ring;

            pShow.BladeBack = UltimateFxHost.Add(go, "bladeBack", UltimateFxHost.OrderNear);
            pShow.BladeBack.sprite = Art.BladeBack;

            pShow.BladeBody = UltimateFxHost.Add(go, "bladeBody", UltimateFxHost.OrderFront);
            pShow.BladeBody.sprite = Art.BladeBody;

            pShow.BladeEdge = UltimateFxHost.Add(go, "bladeEdge", UltimateFxHost.OrderTop);
            pShow.BladeEdge.sprite = Art.BladeEdge;

            pShow.Ghosts = new SpriteRenderer[GhostCount];
            for (int i = 0; i < GhostCount; i++)
            {
                pShow.Ghosts[i] = UltimateFxHost.Add(go, "ghost" + i, UltimateFxHost.OrderNear);
                pShow.Ghosts[i].sprite = Art.BladeBody;
            }

            pShow.MistNear = new SpriteRenderer[MistNearCount];
            pShow.MistNearSeed = new Vector3[MistNearCount];
            for (int i = 0; i < MistNearCount; i++)
            {
                pShow.MistNear[i] = UltimateFxHost.Add(go, "mistN" + i, UltimateFxHost.OrderNear);
                pShow.MistNear[i].sprite = Art.Mist;
                pShow.MistNearSeed[i] = new Vector3(
                    UltimateFxHost.Hash01(i * 17 + 3) * 2f - 1f,
                    0.58f + 0.12f * UltimateFxHost.Hash01(i * 29 + 5),
                    UltimateFxHost.Hash01(i * 41 + 7));
            }

            pShow.MistFar = new SpriteRenderer[MistFarCount];
            pShow.MistFarSeed = new Vector3[MistFarCount];
            for (int i = 0; i < MistFarCount; i++)
            {
                pShow.MistFar[i] = UltimateFxHost.Add(go, "mistF" + i, UltimateFxHost.OrderMid);
                pShow.MistFar[i].sprite = Art.Mist;
                pShow.MistFarSeed[i] = new Vector3(
                    UltimateFxHost.Hash01(i * 23 + 9) * 2f - 1f,
                    0.66f + 0.16f * UltimateFxHost.Hash01(i * 37 + 13),
                    UltimateFxHost.Hash01(i * 53 + 19));
            }

            pShow.AshNear = new SpriteRenderer[AshNearCount];
            pShow.AshNearSeed = new Vector4[AshNearCount];
            for (int i = 0; i < AshNearCount; i++)
            {
                pShow.AshNear[i] = UltimateFxHost.Add(go, "ashN" + i, UltimateFxHost.OrderNear);
                pShow.AshNear[i].sprite = Art.Ash;
                pShow.AshNearSeed[i] = new Vector4(
                    (UltimateFxHost.Hash01(i * 13 + 2) * 2f - 1f) * 1.8f,
                    0.65f + 2.1f * UltimateFxHost.Hash01(i * 31 + 9),
                    0.62f + 0.34f * UltimateFxHost.Hash01(i * 7 + 1),
                    (UltimateFxHost.Hash01(i * 71 + 6) * 2f - 1f));
            }

            pShow.AshFar = new SpriteRenderer[AshFarCount];
            pShow.AshFarSeed = new Vector4[AshFarCount];
            for (int i = 0; i < AshFarCount; i++)
            {
                pShow.AshFar[i] = UltimateFxHost.Add(go, "ashF" + i, UltimateFxHost.OrderMid);
                pShow.AshFar[i].sprite = Art.Ash;
                pShow.AshFarSeed[i] = new Vector4(
                    (UltimateFxHost.Hash01(i * 19 + 5) * 2f - 1f) * 2.4f,
                    0.55f + 2.4f * UltimateFxHost.Hash01(i * 43 + 11),
                    0.70f + 0.40f * UltimateFxHost.Hash01(i * 11 + 3),
                    (UltimateFxHost.Hash01(i * 61 + 8) * 2f - 1f));
            }

            pShow.Shards = new SpriteRenderer[ShardCount];
            pShow.ShardT = new float[ShardCount];
            pShow.ShardSeed = new float[ShardCount];
            for (int i = 0; i < ShardCount; i++)
            {
                pShow.Shards[i] = UltimateFxHost.Add(go, "shard" + i, UltimateFxHost.OrderTop);
                pShow.Shards[i].sprite = Art.Shard;
                pShow.ShardT[i] = 0.05f + 0.90f * UltimateFxHost.Hash01(i * 23 + 6);
                pShow.ShardSeed[i] = 0.35f + 0.65f * UltimateFxHost.Hash01(i * 47 + 12);
            }
            return true;
        }

        // ---------- 逐帧排布 ----------

        private static void Place(Show pShow)
        {
            float age = pShow.Age;
            Vector2 pos = pShow.Pos;
            float k = pShow.Scale;

            float fade = 1f - UltimateFxHost.Smooth(Mathf.InverseLerp(1.16f, Duration, age));
            float sweepT = UltimateFxHost.Smooth(Mathf.InverseLerp(0.04f, 1.02f, age));
            float bright = UltimateFxHost.Smooth(Mathf.InverseLerp(0.16f, 0.90f, age));
            float arcIn = UltimateFxHost.Smooth(Mathf.InverseLerp(0f, 0.24f, age));
            float arcOut = 1f - UltimateFxHost.Smooth(Mathf.InverseLerp(1.08f, 1.32f, age));
            float arcA = arcIn * arcOut * (0.28f + 0.72f * bright);

            PlaceBlade(pShow, pos, k, sweepT, bright, arcA);
            PlaceFissure(pShow, pos, k, age, fade);

            float openT = UltimateFxHost.Smooth(Mathf.InverseLerp(0.56f, 0.88f, age));

            float shadowW = 6.2f * k * (0.70f + 0.30f * openT);
            UltimateFxHost.Place(pShow.Shadow, pos + new Vector2(0f, -0.06f * k),
                shadowW, shadowW * 0.42f, 0f, (0.20f + 0.38f * openT) * fade);

            float rT = UltimateFxHost.EaseOut(Mathf.InverseLerp(0.52f, 1.06f, age));
            float rR = Mathf.Lerp(0.9f, 8.2f, rT) * k;
            UltimateFxHost.Place(pShow.RingA, pos, rR * 2f, rR * 0.88f, 0f,
                (1f - rT) * openT * 0.82f * fade);
            float rT2 = UltimateFxHost.EaseOut(Mathf.InverseLerp(0.64f, 1.16f, age));
            float rR2 = Mathf.Lerp(0.6f, 6.4f, rT2) * k;
            UltimateFxHost.Place(pShow.RingB, pos, rR2 * 2f, rR2 * 0.84f, 0f,
                (1f - rT2) * openT * 0.58f * fade);

            PlaceMist(pShow, pos, k, age, fade);
            PlaceAsh(pShow, pos, k, age, fade);
            PlaceShards(pShow, pos, k, age);
        }

        private static void PlaceBlade(Show pShow, Vector2 pPos, float pK,
            float pSweep, float pBright, float pArcA)
        {
            Vector2 arcPos = pPos + new Vector2(Mathf.Lerp(-3.7f, 2.4f, pSweep) * pK, 0.55f * pK);
            float arcRot = Mathf.Lerp(-21f, -8f, pSweep);
            float arcW = 9.0f * pK * (0.90f + 0.10f * pBright);
            float arcH = arcW * (ArcCanvasH / ArcCanvasW);

            if (pArcA <= 0.004f)
            {
                UltimateFxHost.Hide(pShow.BladeEdge);
                UltimateFxHost.Hide(pShow.BladeBody);
                UltimateFxHost.Hide(pShow.BladeBack);
                for (int i = 0; i < GhostCount; i++) UltimateFxHost.Hide(pShow.Ghosts[i]);
                return;
            }

            UltimateFxHost.Place(pShow.BladeBack, arcPos + new Vector2(0f, -0.035f * pK),
                arcW, arcH, arcRot, pArcA * 0.92f);
            UltimateFxHost.Place(pShow.BladeBody, arcPos, arcW, arcH, arcRot, pArcA * 0.86f);
            UltimateFxHost.Place(pShow.BladeEdge, arcPos + new Vector2(0f, 0.045f * pK),
                arcW, arcH, arcRot, pArcA * 0.99f);

            for (int i = 0; i < GhostCount; i++)
            {
                float ga = pArcA * (0.36f - 0.075f * i) * (0.35f + 0.65f * pBright);
                if (ga <= 0.004f)
                {
                    UltimateFxHost.Hide(pShow.Ghosts[i]);
                    continue;
                }
                Vector2 gp = arcPos + new Vector2(-(0.66f + 0.50f * i) * pK, -0.08f * (i + 1) * pK);
                float gw = arcW * (0.96f - 0.05f * i);
                UltimateFxHost.Place(pShow.Ghosts[i], gp, gw, gw * (ArcCanvasH / ArcCanvasW),
                    arcRot - (i + 1) * 2.4f, ga);
            }
        }

        private static void PlaceFissure(Show pShow, Vector2 pPos, float pK, float pAge, float pFade)
        {
            float openT = UltimateFxHost.Smooth(Mathf.InverseLerp(0.56f, 0.88f, pAge));
            float closeT = 1f - UltimateFxHost.Smooth(Mathf.InverseLerp(1.14f, 1.42f, pAge));
            float fissA = openT * closeT;
            float fissW = Mathf.Lerp(1.8f, 8.6f, UltimateFxHost.EaseOut(openT)) * pK;

            if (fissA <= 0.004f)
            {
                UltimateFxHost.Hide(pShow.Fissure);
                UltimateFxHost.Hide(pShow.FissureGlow);
                return;
            }

            float pulse = 0.86f + 0.14f * UltimateFxHost.Pulse(pAge, 3.4f);
            UltimateFxHost.Place(pShow.Fissure, pPos + new Vector2(0.15f * pK, -0.02f * pK),
                fissW, fissW * 0.20f, 0f, fissA * 0.98f * pulse);

            float glowW = fissW * 1.22f;
            UltimateFxHost.Place(pShow.FissureGlow, pPos + new Vector2(0.15f * pK, -0.02f * pK),
                glowW, glowW * 0.281f, 0f, fissA * 0.74f * pulse * pFade);
        }

        private static void PlaceMist(Show pShow, Vector2 pPos, float pK, float pAge, float pFade)
        {
            float mistFade = 1f - UltimateFxHost.Smooth(Mathf.InverseLerp(1.14f, Duration, pAge));
            for (int i = 0; i < MistNearCount; i++)
            {
                Vector3 sd = pShow.MistNearSeed[i];
                if (pAge < sd.y)
                {
                    UltimateFxHost.Hide(pShow.MistNear[i]);
                    continue;
                }
                float p = Mathf.Clamp01((pAge - sd.y) / Mathf.Max(0.15f, Duration - sd.y));
                float rise = UltimateFxHost.EaseOut(p) * (1.5f + 1.4f * sd.z);
                float drift = sd.x * (0.35f + p * 1.25f);
                float w = (0.85f + p * 1.15f) * (0.80f + 0.55f * sd.z) * pK;
                float a = mistFade * Mathf.Sin(Mathf.Min(1f, p * 1.05f) * Mathf.PI) * 0.55f;
                UltimateFxHost.Place(pShow.MistNear[i],
                    pPos + new Vector2(drift * pK, (0.18f + rise) * pK),
                    w, w * 0.62f, sd.x * 26f + p * 14f, a);
            }

            for (int i = 0; i < MistFarCount; i++)
            {
                Vector3 sd = pShow.MistFarSeed[i];
                if (pAge < sd.y)
                {
                    UltimateFxHost.Hide(pShow.MistFar[i]);
                    continue;
                }
                float p = Mathf.Clamp01((pAge - sd.y) / Mathf.Max(0.15f, Duration - sd.y));
                float rise = UltimateFxHost.EaseOut(p) * (1.0f + 0.9f * sd.z);
                float drift = sd.x * (0.25f + p * 0.85f);
                float w = (0.55f + p * 0.60f) * (0.75f + 0.45f * sd.z) * pK;
                float a = mistFade * Mathf.Sin(Mathf.Min(1f, p * 1.05f) * Mathf.PI) * 0.34f;
                UltimateFxHost.Place(pShow.MistFar[i],
                    pPos + new Vector2(drift * pK, (0.12f + rise) * pK),
                    w, w * 0.58f, -sd.x * 18f - p * 10f, a * (0.6f + 0.4f * pFade));
            }
        }

        private static void PlaceAsh(Show pShow, Vector2 pPos, float pK, float pAge, float pFade)
        {
            float ashFade = 1f - UltimateFxHost.Smooth(Mathf.InverseLerp(1.12f, Duration, pAge));

            for (int i = 0; i < AshNearCount; i++)
            {
                Vector4 sd = pShow.AshNearSeed[i];
                float p = pAge - sd.z;
                if (p <= 0f)
                {
                    UltimateFxHost.Hide(pShow.AshNear[i]);
                    continue;
                }
                float dir = (i & 1) == 0 ? 1f : -1f;
                float lift = UltimateFxHost.EaseOut(Mathf.Clamp01(p / 0.28f));
                float fall = Mathf.Max(0f, p - 0.30f);
                float x = sd.x + dir * (p * 0.55f + 0.28f * fall);
                float y = sd.y + 0.40f * lift - fall * (1.05f + 0.15f * (i & 3));
                float sh = UltimateFxHost.Hash01(i * 97 + 13);
                float size = (0.30f + 0.16f * sh) * pK;
                float a = ashFade * Mathf.Clamp01(p / 0.12f)
                    * (1f - Mathf.Clamp01((p - 0.45f) / 0.85f)) * (0.55f + 0.40f * sh);
                UltimateFxHost.Place(pShow.AshNear[i], pPos + new Vector2(x, y) * pK,
                    size, size * 1.25f, p * 250f * sd.w + i * 41f, a);
            }

            for (int i = 0; i < AshFarCount; i++)
            {
                Vector4 sd = pShow.AshFarSeed[i];
                float p = pAge - sd.z;
                if (p <= 0f)
                {
                    UltimateFxHost.Hide(pShow.AshFar[i]);
                    continue;
                }
                float dir = (i & 1) == 0 ? -1f : 1f;
                float lift = UltimateFxHost.EaseOut(Mathf.Clamp01(p / 0.32f));
                float fall = Mathf.Max(0f, p - 0.36f);
                float x = sd.x + dir * (p * 0.36f + 0.16f * fall);
                float y = sd.y + 0.28f * lift - fall * 0.72f;
                float sh = UltimateFxHost.Hash01(i * 83 + 7);
                float size = (0.15f + 0.09f * sh) * pK;
                float a = ashFade * Mathf.Clamp01(p / 0.16f)
                    * (1f - Mathf.Clamp01((p - 0.55f) / 0.80f)) * (0.30f + 0.22f * sh);
                UltimateFxHost.Place(pShow.AshFar[i], pPos + new Vector2(x, y) * pK,
                    size, size * 1.25f, -p * 170f * sd.w + i * 57f, a * pFade);
            }
        }

        private static void PlaceShards(Show pShow, Vector2 pPos, float pK, float pAge)
        {
            float dt = pAge - 1.02f;
            if (dt <= 0f)
            {
                for (int i = 0; i < ShardCount; i++) UltimateFxHost.Hide(pShow.Shards[i]);
                return;
            }
            float p = Mathf.Clamp01(dt / 0.40f);
            float arcW = 9.0f * pK;
            Vector2 baseP = pPos + new Vector2(2.4f * pK, 0.55f * pK);
            for (int i = 0; i < ShardCount; i++)
            {
                float t = pShow.ShardT[i];
                float sd = pShow.ShardSeed[i];
                Vector2 lp = Rot(ArcLocal(t, arcW), -8f);
                Vector2 drift = new Vector2(0.45f + 0.95f * sd, (sd - 0.5f) * 0.55f);
                Vector2 sp = baseP + lp + drift * (p * 1.5f * pK) + new Vector2(0f, -0.9f * p * p * pK);
                float sw = (0.16f + 0.14f * sd) * pK * (1f - 0.45f * p);
                float sa = (1f - p) * (0.45f + 0.50f * sd);
                UltimateFxHost.Place(pShow.Shards[i], sp, sw, sw * 1.6f,
                    pAge * 260f * sd + i * 33f, sa);
            }
        }

        // ---------- 几何辅助 ----------

        private static float ArcCenterY(float pT)
        {
            return ArcBaseY + ArcSag * Mathf.Sin(pT * Mathf.PI);
        }

        private static float ArcHalf(float pT)
        {
            float s = Mathf.Sin(pT * Mathf.PI);
            return 5.5f + 17f * Mathf.Pow(Mathf.Max(0f, s), 0.85f);
        }

        private static Vector2 ArcLocal(float pT, float pW)
        {
            return new Vector2((pT - 0.5f) * pW, (ArcCenterY(pT) - ArcMidY) * (pW / ArcCanvasW));
        }

        private static Vector2 Rot(Vector2 pV, float pDeg)
        {
            float r = pDeg * Mathf.Deg2Rad;
            float c = Mathf.Cos(r);
            float s = Mathf.Sin(r);
            return new Vector2(pV.x * c - pV.y * s, pV.x * s + pV.y * c);
        }

        // ---------- 贴图 ----------

        private static class Art
        {
            private static Sprite _edge;
            private static Sprite _body;
            private static Sprite _back;
            private static Sprite _fissure;
            private static Sprite _fissureGlow;
            private static Sprite _shadow;
            private static Sprite _ring;
            private static Sprite _mist;
            private static Sprite _ash;
            private static Sprite _shard;

            internal static Sprite BladeEdge
            {
                get
                {
                    if (_edge != null) return _edge;
                    _edge = BakeBlade(0);
                    return _edge;
                }
            }

            internal static Sprite BladeBody
            {
                get
                {
                    if (_body != null) return _body;
                    _body = BakeBlade(1);
                    return _body;
                }
            }

            internal static Sprite BladeBack
            {
                get
                {
                    if (_back != null) return _back;
                    _back = BakeBlade(2);
                    return _back;
                }
            }

            // pLayer: 0=刃口白 1=刃身灰 2=刃背暗
            private static Sprite BakeBlade(int pLayer)
            {
                var c = new UltimateCanvas(512, 192);
                for (int x = 0; x < 512; x++)
                {
                    float t = (x + 0.5f) / 512f;
                    float s = Mathf.Sin(t * Mathf.PI);
                    if (s <= 0.002f) continue;
                    float yc = ArcCenterY(t);
                    float half = ArcHalf(t);
                    float bright = Mathf.Pow(s, 1.35f);
                    int yA = Mathf.FloorToInt(yc - half * 1.30f);
                    int yB = Mathf.CeilToInt(yc + half * 1.15f);
                    for (int y = yA; y <= yB; y++)
                    {
                        float dy = y + 0.5f - yc;
                        if (pLayer == 0)
                        {
                            float d = Mathf.Abs(dy - half * 0.74f);
                            float w = Mathf.Max(1.2f, half * 0.21f);
                            if (d > w) continue;
                            float a = (1f - d / w) * bright * 0.97f;
                            c.Blend(x, y, 0.94f, 1f, 0.97f, a);
                        }
                        else if (pLayer == 1)
                        {
                            float ad = Mathf.Abs(dy);
                            if (ad > half) continue;
                            float q = 1f - ad / half;
                            // 钢面提亮：原 0.70/0.79/0.75 在暗地面上读成一块黑，看不出是刀身。
                            float a = Mathf.Pow(q, 0.62f) * bright * 0.90f;
                            float tint = 0.10f * Mathf.Clamp01(dy / half + 0.5f);
                            float spec = Mathf.Exp(-Mathf.Pow((dy / half - 0.34f) / 0.26f, 2f));
                            c.Blend(x, y, 0.86f + tint + spec * 0.14f, 0.90f + tint + spec * 0.10f,
                                0.90f + tint - spec * 0.02f, a);
                        }
                        else
                        {
                            float lo = -half * 1.22f;
                            float hi = -half * 0.10f;
                            if (dy < lo || dy > hi) continue;
                            float u = (dy - lo) / Mathf.Max(0.001f, hi - lo);
                            float a = Mathf.Sin(u * Mathf.PI) * bright * 0.92f;
                            c.Blend(x, y, 0.06f, 0.10f, 0.09f, a);
                        }
                    }
                }
                return c.ToSprite(0.5f, 0.5f);
            }

            internal static Sprite Fissure
            {
                get
                {
                    if (_fissure != null) return _fissure;
                    var c = new UltimateCanvas(512, 112);
                    for (int x = 0; x < 512; x++)
                    {
                        float t = (x + 0.5f) / 512f;
                        float s = Mathf.Sin(t * Mathf.PI);
                        if (s <= 0.002f) continue;
                        float ends = Mathf.Clamp01(Mathf.Min(t, 1f - t) / 0.055f);
                        float wob = Mathf.Sin(x * 0.23f + 1.7f);
                        float jag = 0.90f + 0.07f * wob * wob
                            + 0.05f * UltimateFxHost.Hash01(x * 5 + 3);
                        float halfH = 38f * Mathf.Pow(s, 0.80f) * jag * (0.30f + 0.70f * ends);
                        if (halfH < 0.8f) continue;
                        int yA = Mathf.FloorToInt(56f - halfH * 1.30f);
                        int yB = Mathf.CeilToInt(56f + halfH * 1.30f);
                        for (int y = yA; y <= yB; y++)
                        {
                            float ad = Mathf.Abs(y + 0.5f - 56f);
                            float e = ad / halfH;
                            if (e < 0.72f)
                            {
                                float a = 0.97f * Mathf.Clamp01((0.72f - e) / 0.08f + 0.62f);
                                c.Blend(x, y, 0.017f, 0.028f, 0.024f, a);
                            }
                            else if (e < 1f)
                            {
                                float q = (e - 0.72f) / 0.28f;
                                c.Blend(x, y,
                                    Mathf.Lerp(0.02f, 0.50f, q * q),
                                    Mathf.Lerp(0.05f, 0.85f, q * q),
                                    Mathf.Lerp(0.04f, 0.69f, q * q),
                                    0.90f - 0.34f * q);
                            }
                            if (e > 0.86f && e < 1.01f)
                            {
                                float a = Mathf.Clamp01(1f - Mathf.Abs(e - 0.93f) / 0.07f) * 0.72f;
                                c.Blend(x, y, 0.62f, 0.96f, 0.82f, a);
                            }
                            if (e >= 1f && e < 1.22f)
                            {
                                float q = (e - 1f) / 0.22f;
                                c.Blend(x, y, 0.44f, 0.80f, 0.63f, Mathf.Pow(1f - q, 2.2f) * 0.42f);
                            }
                        }
                    }
                    _fissure = c.ToSprite(0.5f, 0.5f);
                    return _fissure;
                }
            }

            internal static Sprite FissureGlow
            {
                get
                {
                    if (_fissureGlow != null) return _fissureGlow;
                    var c = new UltimateCanvas(512, 144);
                    for (int y = 0; y < 144; y++)
                    {
                        float ey = (y + 0.5f - 72f) / 72f;
                        for (int x = 0; x < 512; x++)
                        {
                            float ex = (x + 0.5f - 256f) / 256f;
                            float d = Mathf.Sqrt(ex * ex + ey * ey);
                            if (d >= 1f) continue;
                            float a = Mathf.Pow(1f - d, 3f) * 0.55f;
                            c.Blend(x, y, 0.40f, 0.78f, 0.62f, a);
                        }
                    }
                    _fissureGlow = c.ToSprite(0.5f, 0.5f);
                    return _fissureGlow;
                }
            }

            internal static Sprite Shadow
            {
                get
                {
                    if (_shadow != null) return _shadow;
                    var c = new UltimateCanvas(256, 128);
                    c.Shade(128f, 64f, 120f, 58f, 0.13f, 0.02f, 0.50f);
                    c.Disc(128f, 58f, 96f, 34f, 0.10f, 0.22f, 0.17f, 0.30f);
                    _shadow = c.ToSprite(0.5f, 0.5f);
                    return _shadow;
                }
            }

            internal static Sprite Ring
            {
                get
                {
                    if (_ring != null) return _ring;
                    var c = new UltimateCanvas(256, 256);
                    c.Ring(128f, 128f, 104f, 6f, 0.50f, 0.85f, 0.69f, 0.92f);
                    c.Ring(128f, 128f, 94f, 2f, 0.80f, 0.99f, 0.89f, 0.70f);
                    c.Glow(128f, 128f, 120f, 0.24f, 0.58f, 0.44f, 0.20f);
                    _ring = c.ToSprite(0.5f, 0.5f);
                    return _ring;
                }
            }

            internal static Sprite Mist
            {
                get
                {
                    if (_mist != null) return _mist;
                    var c = new UltimateCanvas(256, 160);
                    c.Glow(128f, 80f, 86f, 0.80f, 0.86f, 0.83f, 0.16f);
                    for (int i = 0; i < 12; i++)
                    {
                        float u = UltimateFxHost.Hash01(i * 23 + 5);
                        float v = UltimateFxHost.Hash01(i * 41 + 9);
                        float x = 46f + u * 164f;
                        float y = 56f + v * 56f;
                        float r = 22f + UltimateFxHost.Hash01(i * 13 + 7) * 36f;
                        c.Glow(x, y, r, 0.76f, 0.83f, 0.80f,
                            0.16f + 0.12f * UltimateFxHost.Hash01(i * 7 + 3));
                    }
                    c.Disc(128f, 80f, 72f, 40f, 0.88f, 0.92f, 0.90f, 0.05f);
                    _mist = c.ToSprite(0.5f, 0.5f);
                    return _mist;
                }
            }

            internal static Sprite Ash
            {
                get
                {
                    if (_ash != null) return _ash;
                    var c = new UltimateCanvas(48, 48);
                    c.Glow(24f, 24f, 21f, 0.76f, 0.83f, 0.79f, 0.55f);
                    c.Disc(24f, 23f, 7f, 9.5f, 0.84f, 0.88f, 0.86f, 0.85f);
                    c.Disc(23f, 22f, 3.2f, 4.6f, 0.98f, 1f, 0.99f, 0.90f);
                    c.Line(15f, 33f, 23f, 26f, 1.5f, 0.50f, 0.58f, 0.54f, 0.65f);
                    c.Disc(30f, 16f, 2.4f, 2.4f, 0.30f, 0.38f, 0.34f, 0.70f);
                    _ash = c.ToSprite(0.5f, 0.5f);
                    return _ash;
                }
            }

            internal static Sprite Shard
            {
                get
                {
                    if (_shard != null) return _shard;
                    var c = new UltimateCanvas(24, 24);
                    c.Glow(12f, 12f, 10.5f, 0.82f, 0.94f, 0.88f, 0.75f);
                    c.Line(4f, 19f, 20f, 6f, 2f, 1f, 1f, 1f, 0.95f);
                    c.Line(8f, 21f, 17f, 11f, 0.9f, 0.58f, 0.86f, 0.72f, 0.65f);
                    _shard = c.ToSprite(0.5f, 0.5f);
                    return _shard;
                }
            }

            internal static void Clear()
            {
                _edge = null;
                _body = null;
                _back = null;
                _fissure = null;
                _fissureGlow = null;
                _shadow = null;
                _ring = null;
                _mist = null;
                _ash = null;
                _shard = null;
            }
        }
    }
}
