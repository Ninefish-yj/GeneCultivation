using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 炎龙降·坠影（tq_yanlongjiang_zhuiying）：Ranged / Projectile#5，1.6s / 30fps / 48 帧，锚=Target。
    /// roster 现象：「一道赤红长影自高处垂落，快直砸向目标，龙身未至，先把地上影子烫得缩了一圈。」
    ///
    /// 实现分镜（四段）：
    ///   ① 蓄影 0–0.22s (f0–6)    高空龙影凝聚：细焰 + 亮心白热心跳 + 向心火星（压暗，留 T1 跃升）；
    ///   ② 俯冲 0.22–1.02s (f7–30) 整条飞龙自画面上方沿近竖直轨压向目标落点（上→下位移，不绕圈），
    ///                              地面先烫出一圈缩影焦痕 + 半圈预热压影环；
    ///   ③ 压影 1.02–1.30s (f31–39) 落点自组爆点：爆焰团 + 双层白热闪 + 贴地双震环外扩 + 上冲焰舌（HitTime 1.10，BlastAt 1.02）；
    ///   ④ 余烬 1.30–1.60s (f40–47) 薄烟升起、火星落地滑散、地皮渐冷。
    ///
    /// 兽形：longkou_flight（480×270 / 43 帧，整条飞龙，直通色整画布贴）；
    /// 通用火件自组爆点：爆闪焰团 / 白热芯 / 冲击环 / 粗笔触焰舌 / 火星粒 / 薄烟 / 地面焦痕。
    /// 不使用 longkou_blast 整幅书（缩放/偏移会露矩形裁切边）。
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

        private static readonly uint[] PalSmoke = Shade(0, 0, 1, 1, 2, 3, 4, 5);
        private static readonly uint[] PalEmber = Shade(0, 0, 0, 0, 1, 2, 3, 4);
        private static readonly uint[] PalGround = Shade(0, 0, 0, 0, 1, 2, 3, 4);

        private static PxFrameBook _flight;
        private static bool _checked;
        private static void EnsureBooks()
        {
            if (_checked) return;
            _flight = PxFrameBook.Get(PxFireAtlas.DragonFlight);
            _checked = _flight != null && _flight.Ready;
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

            // 龙身未至：地上影子先烫得缩一圈（预热焦痕 + 半圈压影环）
            if (t < HitTime)
            {
                float u = PxMath.Seg(t, 0.22f, HitTime);
                float grow = 0.55f + 0.45f * PxMath.OutCubic(u);
                p.Ellipse(cx, cy + 1.5f, 40f * grow, 10f * grow, PalGround[0], 0.50f * u * fade);
                PxProc.ScorchPatch(p,  0.30f, cx, cy, 0.70f * grow, 0.70f, 0.42f * u * fade, PalGround);
            }
            // 命中后焦痕留到结束
            float age = t - HitTime;
            if (age > 0f)
            {
                float k = PxMath.Smooth(0f, 0.10f, age) * fade;
                p.Ellipse(cx, cy + 1.5f, 46f, 12f, PalGround[0], 0.58f * k);
                PxProc.ScorchPatch(p,  0.55f, cx, cy, 0.86f, 0.86f, 0.50f * k, PalGround);
            }
            // 地面余烬一排（命中后出现，沿地渐冷）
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

            // ① 蓄影：高空凝聚 + 向心火星 + 亮心跳（压暗，留 T1 跃升）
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
                PxProc.WhiteCore(p,  0.08f, 150f, 52f,
                                 0.14f, 0.14f, 0.12f * u, PalGround);
            }

            // ② 俯冲：飞龙自高空沿近竖直轨压向落点（上→下），水平仅小幅扫向目标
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
                // 坠身压焰：落点一道贴地焰舌补体量
                PxProc.FlameTongue(p,  0.40f, cx, GroundY,
                                 0.60f, 0.34f + 0.30f * u, 0.50f * alpha * fade, PalGround);
                // 坠地拖影：贴地半圈冲击环随下压渐扩
                if (u > 0.55f)
                {
                    float kr = PxMath.Seg(u, 0.55f, 1f);
                    PxProc.ShockRing(p,  0.5f, cx, GroundY - 3f,
                                     0.50f + 0.62f * kr, 0.50f + 0.30f * kr, 0.55f * kr * alpha, PalGround);
                }
            }

            // ③ 压影：落点自组爆点（爆焰团 + 双层白热闪 + 双震环 + 上冲焰舌）
            if (t >= HitTime)
            {
                float a = fade;
                float bk = PxMath.Seg(t, BlastAt, BlastAt + 0.26f);
                if (bk > 0f)
                {
                    float bg = 1.18f + 0.34f * PxMath.OutCubic(bk);
                    PxProc.BlastBurst(p,  0.10f + 0.30f * bk, cx, GroundY - 30f - _aimY,
                                     bg, bg, 0.96f * (1f - PxMath.Seg(bk, 0.60f, 1f)) * a, Pal);
                }
                float wk = (t - BlastAt) / 0.17f;
                if (wk > 0f && wk < 1f)
                {
                    float wg = 0.86f + 0.34f * PxMath.OutCubic(wk);
                    PxProc.WhiteCore(p,  0.03f + 0.19f * wk, cx, GroundY - 40f - _aimY,
                                     wg * 1.42f, wg * 1.28f, 1f * a, Pal);
                    PxProc.WhiteCore(p,  0.10f + 0.22f * wk, cx, GroundY - 46f - _aimY,
                                     wg * 1.66f, wg * 1.40f, 0.66f * (1f - PxMath.Seg(wk, 0.55f, 1f)) * a, Pal);
                }
                // 贴地双震环外扩
                for (int i = 0; i < 2; i++)
                {
                    float kr = (t - BlastAt - i * 0.08f) / 0.50f;
                    if (kr <= 0f || kr >= 1f) continue;
                    float rx = 0.50f + 1.20f * PxMath.OutCubic(kr);
                    PxProc.ShockRing(p,  0.5f, cx, GroundY - 4f + i * 3f,
                                     rx, rx * 0.52f, 0.84f * (1f - PxMath.Seg(kr, 0.45f, 1f)) * a, i == 0 ? Pal : PalGround);
                }
                // 上冲焰舌
                for (int i = 0; i < 3; i++)
                {
                    float ox = (i - 1f) * 30f;
                    float ph = PxMath.Seg(t, BlastAt + 0.02f * i, BlastAt + 0.20f);
                    PxProc.FlameTongue(p,  0.20f + 0.16f * i, cx + ox, GroundY,
                                     0.55f, 0.44f + 0.22f * (1f - bk), 0.74f * ph * a, i % 2 == 0 ? Pal : PalGround);
                }
                // 外溅火星
                for (int i = 0; i < 10; i++)
                {
                    float sa = Frac(i * 0.6180339f + 0.07f);
                    float sd = Frac(i * 0.381966f + 0.31f);
                    float born = BlastAt + 0.26f * sd;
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

            // ④ 余韵薄烟
            if (t > EmberStart)
            {
                for (int i = 0; i < 3; i++)
                {
                    float born = EmberStart + 0.12f * i;
                    float age = (t - born) / 0.60f;
                    if (age <= 0f || age >= 1f) continue;
                    float x = cx + (i - 1f) * 34f + 10f * (float)Math.Sin(age * 5f + i);
                    float y = GroundY - 12f - 20f * age - 5f * i;
                    float a = 0.50f * (float)Math.Sin(Math.PI * Math.Min(1f, age * 1.04f));
                    PxProc.SmokePuff(p,  0.08f + 0.55f * age, x, y,
                                     0.34f + 0.20f * age, 0.24f + 0.16f * age, a, PalSmoke);
                }
            }
        }
    }
}
