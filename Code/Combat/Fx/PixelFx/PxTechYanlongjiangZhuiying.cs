using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 炎龙降·坠影（tq_yanlongjiang_zhuiying）：Ranged / Projectile#5，1.6s / 30fps / 48 帧，锚=Target。
    /// roster 现象：「一道赤红长影自高处垂落，快直砸向目标，龙身未至，先把地上影子烫得缩了一圈。」
    ///
    /// 实现分镜（四段）：
    ///   ① 蓄影 0–0.26s (f0–7)    高空龙影凝聚：少量向心火星（压暗，留 T1 跃升）；
    ///   ② 俯冲 0.26–1.10s (f8–32) 整条飞龙自画面上方沿近竖直轨压向目标落点（上→下位移，不绕圈）；
    ///   ③ 压影 1.02–1.60s (f31–47) 落点接 longkou_blast 手绘爆焰帧书（白热放射星爆/火球团/烟团余烬）；
    ///   ④ 余烬段保留地面细小余烬与飘散火星。
    ///
    /// 兽形：longkou_flight（480×270 / 43 帧，整条飞龙，直通色整画布贴）；
    /// 爆点：longkou_blast（480×270 / 15 帧，手绘爆焰帧书，按 BlastAx/BlastAy 锚定缩放贴到落点，椭圆软遮罩收边）。
    /// 不再叠加程序化 ShockRing / BlastBurst / WhiteCore / FlameTongue / ScorchPatch 等粗糙图元。
    /// 定向契约：SetAim 写回目标距离；无目标飞满射程末端炸开。
    /// </summary>
    public sealed class PxTechYanlongjiangZhuiying : IPxEffect, IPxAimEffect
    {
        public const int CanvasW = 480;
        public const int CanvasH = 270;
        public const float GroundY = 240f;
        public const float Duration = 1.6f;
        public const int Fps = 30;
        public const float HitTime = 1.10f;
        public const float BlastAt = 1.02f;
        public const float WindEnd = 0.26f;
        public const float EmberStart = 1.30f;
        public const float MaxAimPx = 248f;
        public const float DefaultAimPx = 176f;
        private const float BookAx = 100f, BookAy = 232f;
        private const float BlastAx = 353f, BlastAy = 177f;
        private const float BlastScale = 0.75f;
        private const float BlastYOffset = 36f;
        private const float BlastClipRx = 92f;
        private const float BlastClipRy = 66f;

        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-yanlongjiang_zhuiying", "炎龙降·坠影", CanvasW, CanvasH,
            240, 240, Duration, Fps, "ground");

        private static readonly uint[] Pal =
        {
            PxColor.Hex("#100402"), PxColor.Hex("#350E06"), PxColor.Hex("#531307"), PxColor.Hex("#92220B"),
            PxColor.Hex("#D0300F"), PxColor.Hex("#FF3410"), PxColor.Hex("#FFB08F"), PxColor.Hex("#FFE2D2"),
        };

        private static uint[] Shade(params int[] pMap)
        {
            uint[] a = new uint[pMap.Length];
            for (int i = 0; i < pMap.Length; i++)
            {
                int k = pMap[i] < 0 ? 0 : (pMap[i] > 7 ? 7 : pMap[i]);
                a[i] = Pal[k];
            }
            return a;
        }

        private static readonly uint[] PalEmber = Shade(0, 0, 0, 0, 1, 2, 3, 4);

        private static PxFrameBook _flight, _blast;
        private static bool _checked;
        private static void EnsureBooks()
        {
            if (_checked) return;
            _flight = PxFrameBook.Get(PxFireAtlas.DragonFlight);
            _blast = PxFrameBook.Get("longkou_blast");
            _checked = _flight != null && _flight.Ready && _blast != null && _blast.Ready;
        }

        private float _t;
        private float _aimX = DefaultAimPx;
        private float _aimY;
        private bool _hasTarget;

        public void SetAim(float pDistPx, float pDyPx, bool pHasTarget)
        {
            _aimX = PxMath.Clamp(pDistPx, 40f, MaxAimPx);
            _aimY = PxMath.Clamp(pDyPx, -48f, 48f);
            _hasTarget = pHasTarget;
        }

        public void Update(float dt)
        {
            EnsureBooks();
            _t += dt;
            if (_t > Duration + 0.05f) _t = Duration + 0.05f;
        }

        private static float Frac(float v) { return v - (float)Math.Floor(v); }

        private static float EmberU(float pSel)
        {
            int k = (int)(pSel * 8f);
            if (k < 0) k = 0;
            if (k > 7) k = 7;
            if (k >= 6) k += 1;
            return (k + 0.5f) / 9f;
        }

        private float HitX { get { return 240f + (_aimX - DefaultAimPx); } }

        public void DrawBack(PxPainter p)
        {
            EnsureBooks();
            float t = _t;
            float fade = 1f - PxMath.Smooth(Duration - 0.16f, Duration, t);
            float cx = HitX;
            float cy = GroundY - _aimY;

            // 只保留地面细小余烬（命中后出现，沿地渐冷）；焦痕底板/压影环等粗糙图元不画。
            if (t > HitTime + 0.15f)
            {
                float e = PxMath.Smooth(HitTime + 0.15f, HitTime + 0.45f, t) * (1f - 0.8f * PxMath.Seg(t, 2.10f, Duration));
                for (int i = 0; i < 6; i++)
                {
                    float sa = Frac(i * 0.6180339f + 0.23f);
                    float sd = Frac(i * 0.7548776f + 0.41f);
                    float ex = cx - 70f + 140f * sa;
                    float pulse = 0.70f + 0.30f * (float)Math.Sin(t * 7f + i * 1.9f);
                    PxProc.EmberGrain(p,  EmberU(sa * 0.8f), ex, cy - 4f - 4f * sd,
                                     0.30f + 0.12f * sd, 0.30f + 0.12f * sd, 0.74f * e * pulse, PalEmber);
                }
            }
        }

        public void Draw(PxPainter p)
        {
            EnsureBooks();
            float t = _t;
            if (t <= 0.001f) return;
            float fade = 1f - PxMath.Smooth(Duration - 0.16f, Duration, t);
            float cx = HitX;

            // ① 蓄影：高空凝聚 + 向心火星（压暗，留 T1 跃升；不画圆形白热芯）
            if (t < WindEnd)
            {
                float u = PxMath.Seg(t, 0f, WindEnd);
                for (int i = 0; i < 4; i++)
                {
                    float sa = Frac(i * 0.6180339f + 0.17f);
                    float sd = Frac(i * 0.381966f + 0.53f);
                    float ang = sa * 6.2831853f;
                    float r = 26f + 52f * sd * (1f - PxMath.OutQuad(u));
                    float px = 150f + (float)Math.Cos(ang) * r * 1.20f;
                    float py = 56f + (float)Math.Sin(ang) * r * 0.62f;
                    PxProc.EmberGrain(p,  EmberU(sa), px, py, 0.24f, 0.24f,
                                     0.20f * u, PalEmber);
                }
            }

            // ② 俯冲：飞龙自高空沿近竖直轨压向落点（上→下），水平仅小幅扫向目标（纯帧书，无程序化叠层）
            if (t >= WindEnd && t < HitTime)
            {
                float u = PxMath.Seg(t, WindEnd, HitTime);
                float ease = PxMath.OutCubic(u);
                int fi;
                if (_flight != null && _flight.Ready)
                {
                    fi = 10 + (int)Math.Floor(u * 32f);
                    if (fi > _flight.Count - 1) fi = _flight.Count - 1;
                }
                else fi = 0;
                float k = 0.96f + 0.16f * u;
                float alpha = 1f - PxMath.Smooth(HitTime, HitTime + 0.10f, t);
                // 高空起手偏左上，俯冲到落点；y 自 70 压到地面
                float dx = cx - 96f * (1f - ease);
                float dy = 70f + (GroundY - 70f) * ease - _aimY;
                if (_flight != null && _flight.Ready)
                {
                    _flight.Blit(p, fi, BookAx, BookAy, dx, dy, k, k, alpha);
                }
            }

            // ③ 压影：落点接 longkou_blast 手绘爆焰帧书（0.58s 播完 15 帧，含星爆/火球/烟团/余烬）
            if (t >= BlastAt)
            {
                if (_blast != null && _blast.Ready)
                {
                    int bi = (int)Math.Floor(PxMath.Seg(t, BlastAt, Duration) * _blast.Count);
                    if (bi < 0) bi = 0;
                    if (bi > _blast.Count - 1) bi = _blast.Count - 1;
                    float bx = cx;
                    float by = GroundY - BlastYOffset - _aimY;
                    _blast.BlitSoftEllipse(p, bi, BlastAx, BlastAy, bx, by, BlastScale, BlastScale, fade,
                                           bx, by, BlastClipRx, BlastClipRy);
                }
                // 外溅火星（细小火星粒）
                for (int i = 0; i < 12; i++)
                {
                    float sa = Frac(i * 0.6180339f + 0.07f);
                    float sd = Frac(i * 0.381966f + 0.31f);
                    float born = BlastAt + 0.30f * sd;
                    float age = (t - born) / 0.58f;
                    if (age <= 0f || age >= 1f) continue;
                    float dir = sa < 0.5f ? -1f : 1f;
                    float reach = 90f + 100f * sd;
                    float px = cx + dir * PxMath.OutCubic(age) * reach;
                    float py = GroundY - 10f - (8f + 38f * sd) * PxMath.OutQuad(age);
                    PxProc.EmberGrain(p,  EmberU(sa), px, py, 0.28f + 0.22f * sd, 0.28f + 0.22f * sd,
                                     0.88f * (1f - age), PalEmber);
                }
            }

            // ④ 余韵飘散火星（烟雾团不再用程序化圆团补画）
            if (t > EmberStart)
            {
                for (int i = 0; i < 8; i++)
                {
                    float sa = Frac(i * 0.6180339f + 0.19f);
                    float sd = Frac(i * 0.381966f + 0.63f);
                    float age = (t - EmberStart) / 0.60f;
                    if (age <= 0f || age >= 1f) continue;
                    float x = cx - 60f + 120f * sa + 14f * (sa - 0.5f) * age;
                    float y = GroundY - 16f - (24f + 36f * sd) * PxMath.OutQuad(age) - _aimY;
                    PxProc.EmberGrain(p,  EmberU(sa), x, y, 0.22f + 0.18f * sd, 0.22f + 0.18f * sd,
                                     0.72f * (1f - age), PalEmber);
                }
            }
        }
    }
}
