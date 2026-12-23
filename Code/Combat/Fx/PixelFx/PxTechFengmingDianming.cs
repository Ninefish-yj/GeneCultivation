using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 凤鸣·点鸣（tq_fengming_dianming）：sprite_115「凤鸣」普攻起手（Ranged / Roar）。
    ///
    /// roster 硬约束：1.7s / 30fps / 51 帧，锚点 Target。
    /// phenomenon：喉中自鸣一声清越短啸，像指尖弹了一下弦，音波荡开，挨近的人心头先怯了半分。
    /// 色板（8 阶暗→亮，只允许板内色）：#100402 #351306 #531C07 #92330A #D04C0D #FF5E0E #FFB37F #FFDBC0。
    ///
    /// 母题是「声」：一点聚音成弹射向目标（流星火核 / 白热芯 沿弧飞射，拖尾厚焰 拖尾），
    /// 落点白热闪爆（白热芯 主核 + 外晕 + 错相亮炸环 冲击环），旋转弧光 音波弧随弹体旋开；小半透凤影衬后。
    /// 复用共享帧书 phoenix_flight（480×270 / 90 帧 / 512 色真彩·直通色）；不新建 .pxb、不增常驻内存。
    ///
    /// 定向契约同坠影：SetAim 写回目标距离；无目标飞满射程末端炸开。
    ///
    /// 四段（fxspec stageWindows）：
    ///   ① 蓄鸣 0–0.30s    源侧亮心聚音，火星向心收拢，小音环一跳
    ///   ② 弹射 0.30–1.10s 聚音成点沿弧飞向目标，拖尾 + 音弧旋开，凤影一掠
    ///   ③ 炸鸣 1.10–1.30s 命中爆焰炸环 + 白热闪一记，火星外溅（HitTime 1.10 / BlastAt 1.02）
    ///   ④ 余音 1.30–1.70s 音环渐散，薄烟与飘散余烬
    /// </summary>
    public sealed class PxTechFengmingDianming : IPxEffect, IPxAimEffect
    {
        public const int CanvasW = 480;
        public const int CanvasH = 270;
        public const float Cx = 240f;
        public const float GroundY = 238f;
        public const float Duration = 1.7f;
        public const int Fps = 30;
        /// <summary>清越短啸命中、怯意结算（伤害结算点）。</summary>
        public const float HitTime = 1.10f;
        /// <summary>聚音压到最盛的起爆时刻（命中前 0.08s）。</summary>
        public const float BlastAt = 1.02f;

        private const float WindEnd = 0.34f;
        private const float BodyStart = 0.34f;
        private const float HitEnd = 1.30f;
        private const float MaxAimPx = 248f;
        private const float DefaultAimPx = 176f;
        private const float SourceX = 108f;
        private const int BookFrames = 90;

        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-fengming_dianming", "凤鸣·点鸣", CanvasW, CanvasH,
            (int)Cx, (int)GroundY, Duration, Fps, "ground");

        public static readonly PxArchetype Archetype = PxArchetype.ProjectileSummon;

        /// <summary>本条 8 阶色板（roster palette 原序；索引帧按此上色）。</summary>
        private static readonly uint[] Pal =
        {
            PxColor.Hex("#100402"), PxColor.Hex("#351306"), PxColor.Hex("#531C07"), PxColor.Hex("#92330A"),
            PxColor.Hex("#D04C0D"), PxColor.Hex("#FF5E0E"), PxColor.Hex("#FFB37F"), PxColor.Hex("#FFDBC0"),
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

        private float _t;
        private float _aimX = DefaultAimPx;
        private float _aimY;
        private bool _hasTarget;

        private static PxFrameBook _book;
        private static bool _bookChecked;

        private static PxFrameBook Book()
        {
            if (!_bookChecked)
            {
                _book = PxFrameBook.Get(PxFireAtlas.PhoenixFlight);
                _bookChecked = _book != null && _book.Ready;
            }
            return _book;
        }

        public void SetAim(float pDistPx, float pDyPx, bool pHasTarget)
        {
            _aimX = PxMath.Clamp(pDistPx, 40f, MaxAimPx);
            _aimY = PxMath.Clamp(pDyPx, -48f, 48f);
            _hasTarget = pHasTarget;
        }

        public void Update(float dt)
        {
            _t += dt;
            if (_t > Duration + 0.05f) _t = Duration + 0.05f;
        }

        private static float _Frac(float v)
        {
            return v - (float)Math.Floor(v);
        }

        /// <summary>火星粒 第 6 帧是竖白条（放大像白块），火星 / 余烬一律绕开：0..1 → 0,1,2,3,4,5,7,8。</summary>
        private static float EmberU(float pSel)
        {
            int k = (int)(pSel * 8f);
            if (k < 0) k = 0;
            if (k > 7) k = 7;
            if (k >= 6) k += 1;
            return (k + 0.5f) / 9f;
        }

        private float HitX { get { return 240f + (_aimX - DefaultAimPx); } }

        // ───────────────────────── 地面层（DrawBack）─────────────────────────

        public void DrawBack(PxPainter p)
        {
            float t = _t;
            float cx = HitX;
            float cy = GroundY - _aimY;

            // 命中后贴地焦痕渐冷
            if (t > BlastAt)
            {
                float sc = PxMath.Seg(t, BlastAt, BlastAt + 0.18f);
                float cool = 1f - 0.45f * PxMath.Seg(t, BlastAt + 0.50f, Duration);
                PxProc.ScorchPatch(p,  0.15f, cx, cy, 0.80f, 0.72f, 0.72f * sc * cool, PalGround);
            }

            // 地面余烬一排（命中后出现，沿地渐冷）
            if (t > HitTime + 0.12f)
            {
                float e = PxMath.Smooth(HitTime + 0.12f, HitTime + 0.40f, t)
                          * (1f - 0.80f * PxMath.Seg(t, 1.50f, Duration));
                for (int i = 0; i < 4; i++)
                {
                    float sa = _Frac(i * 0.6180339f + 0.23f);
                    float sd = _Frac(i * 0.7548776f + 0.41f);
                    float x = cx - 90f + 180f * sa;
                    float pulse = 0.70f + 0.30f * (float)Math.Sin(t * 7f + i * 1.9f);
                    PxProc.EmberGrain(p,  EmberU(sa * 0.8f), x, cy - 4f - 4f * sd,
                                     0.30f + 0.12f * sd, 0.30f + 0.12f * sd, 0.74f * e * pulse, PalEmber);
                }
            }

            // 余音薄烟自地升起
            if (t > HitEnd)
            {
                for (int i = 0; i < 2; i++)
                {
                    float born = HitEnd + 0.12f * i;
                    float age = (t - born) / 0.58f;
                    if (age <= 0f || age >= 1f) continue;
                    float x = cx + (i - 0.5f) * 40f + 10f * (float)Math.Sin(age * 5f + i);
                    float y = GroundY - 12f - 20f * age - 5f * i;
                    float a = 0.50f * (float)Math.Sin(Math.PI * Math.Min(1f, age * 1.04f));
                    PxProc.SmokePuff(p,  0.08f + 0.50f * age, x, y,
                                     0.36f + 0.22f * age, 0.25f + 0.16f * age, a, PalSmoke);
                }
            }
        }

        // ───────────────────────── 主层（Draw）─────────────────────────

        public void Draw(PxPainter p)
        {
            float t = _t;
            DrawWindup(p, t);
            DrawFlight(p, t);
            DrawImpact(p, t);
        }

        /// <summary>① 蓄鸣：火星向心收拢 + 亮心一跳 + 小音环（刻意压暗，供 T1 跃升）。</summary>
        private void DrawWindup(PxPainter p, float t)
        {
            if (t > BodyStart + 0.03f) return;
            float a = 1f - PxMath.Seg(t, 0.18f, WindEnd);
            if (a <= 0.003f) return;
            float u = PxMath.Seg(t, 0f, 0.28f);

            for (int i = 0; i < 6; i++)
            {
                float sa = _Frac(i * 0.6180339f + 0.17f);
                float sd = _Frac(i * 0.381966f + 0.53f);
                float ang = sa * 6.2831853f;
                float r = 24f + 44f * sd * (1f - PxMath.OutQuad(u));
                float px = SourceX + (float)Math.Cos(ang) * r * 1.15f;
                float py = GroundY - 60f + (float)Math.Sin(ang) * r * 0.62f;
                float tw = 0.72f + 0.28f * (float)Math.Sin(t * 26f + i * 2.3f);
                PxProc.EmberGrain(p,  EmberU(sa), px, py,
                                 0.32f + 0.18f * sd, 0.32f + 0.18f * sd, (0.24f + 0.30f * u) * tw * a, PalEmber);
            }

            float beat = 0.5f + 0.5f * (float)Math.Sin(t * 18f);
            float wa = PxMath.Seg(t, 0f, 0.16f) * a;
            float ws = 0.22f + 0.14f * u + 0.04f * beat;
            PxProc.WhiteCore(p,  0.08f + 0.10f * u, SourceX, GroundY - 62f,
                             ws, ws, 0.46f * wa * (0.85f + 0.15f * beat), Pal);
            PxProc.ShockRing(p,  0.5f, SourceX, GroundY - 60f,
                             0.36f + 0.24f * u, 0.36f + 0.16f * u, 0.34f * wa, PalGround);
        }

        /// <summary>② 弹射：聚音成点沿弧飞射 + 拖尾 + 音弧旋开 + 小半透凤影一掠衬后。</summary>
        private void DrawFlight(PxPainter p, float t)
        {
            if (t < BodyStart || t > HitTime + 0.03f) return;
            float u = PxMath.Seg(t, BodyStart, HitTime);
            float ease = PxMath.OutCubic(u);

            // 弹体沿弧：自源侧掠向目标点，中段微微抬升
            float orbX = SourceX + (HitX - SourceX) * ease;
            float orbY = GroundY - 62f - 26f * (float)Math.Sin(Math.PI * u) - _aimY;

            // 小半透凤影衬在弹体后（小缩放低透明，不做主体、不压弹体质心），直通色
            PxFrameBook book = Book();
            if (book != null && book.Ready)
            {
                int fi = 14 + (int)Math.Round(32f * u);
                if (fi > book.Count - 1) fi = book.Count - 1;
                float s = 0.60f;
                float fa = 0.50f * (1f - PxMath.Seg(u, 0.72f, 1f));
                float fx = orbX - 120f * s + (orbX - Cx) * 0.25f;
                book.Blit(p, fi, 0f, 0f, fx, 135f - 135f * s, s, s, fa);
            }

            // 聚音弹体头（小流星滴，流星火核 不放大）+ 白热心核（凤影不入飞行段，以免整画布剪影压住弹体质心）
            float os = 0.42f + 0.08f * u;
            PxProc.CometOrb(p,  0.2f, orbX, orbY, os, os, 0.84f, Pal);
            float ws = 0.28f + 0.12f * u;
            PxProc.WhiteCore(p,  0.06f + 0.14f * u, orbX, orbY,
                             ws, ws, 0.86f, Pal);

            // 厚尾焰带（横向焰带）拖在弹体左后侧，加宽加长补覆盖
            float ribSx = 1.30f + 0.18f * u;
            PxProc.FlameRibbon(p,  0.5f, orbX - 152f * ribSx, orbY + 4f,
                             ribSx, 0.62f, 0.70f * (1f - 0.20f * u), Pal);

            // 弹体尾焰拖尾（拖尾厚焰 锚右端中线，拖在弹体左后侧，加宽）
            float tailSx = 1.05f + 0.16f * u;
            PxProc.StreakTail(p,  0.5f, orbX - 8f * tailSx, orbY,
                             tailSx, 0.48f, 0.70f * (1f - 0.20f * u), Pal);

            // 一道错相音环荡开
            {
                float kk = (t - BodyStart) / 0.55f;
                if (kk > 0f && kk < 1f)
                {
                    float rx = 0.60f + 0.70f * PxMath.OutCubic(kk);
                    PxProc.ShockRing(p,  0.5f, orbX, orbY, rx, rx * 0.55f,
                                     0.50f * (1f - PxMath.Seg(kk, 0.45f, 1f)), Pal);
                }
            }

            // 沿路尾随火星
            for (int i = 0; i < 8; i++)
            {
                float sa = _Frac(i * 0.6180339f + 0.21f);
                float sd = _Frac(i * 0.381966f + 0.61f);
                float ex = orbX - (24f + 90f * sa);
                float ey = orbY + (sd - 0.5f) * 28f;
                PxProc.EmberGrain(p,  EmberU(sa), ex, ey,
                                 0.30f + 0.16f * sd, 0.30f + 0.16f * sd, 0.60f * (1f - 0.5f * u), PalEmber);
            }

            // 弹体侧火舌上扬拖带
            PxProc.FlameTongue(p,  0.3f, orbX - 34f, orbY + 10f,
                             0.58f, 0.66f, 0.52f * (1f - 0.25f * u), Pal);
        }

        /// <summary>③④ 炸鸣：落点白热闪爆 + 亮炸环 + 外晕 + 火星外溅（不铺大块爆焰）。</summary>
        private void DrawImpact(PxPainter p, float t)
        {
            if (t < BlastAt - 0.05f) return;
            float cx = HitX;
            float cy = GroundY - 30f - _aimY;
            float tail = 1f - PxMath.Smooth(Duration - 0.16f, Duration, t);
            float a = tail;
            if (t >= HitEnd) a *= 1f - 0.35f * PxMath.Seg(t, HitEnd, Duration);

            // 凤影余势半透明压在落点后（f46–f58 收翼段，缩小衬后，直通色）
            PxFrameBook book = Book();
            if (book != null && book.Ready)
            {
                int fi = 46 + (int)Math.Round(12f * PxMath.Seg(t, BlastAt, HitEnd));
                if (fi > book.Count - 1) fi = book.Count - 1;
                float alpha = 0.56f * (1f - PxMath.Seg(t, HitEnd - 0.10f, HitEnd));
                book.Blit(p, fi, 0f, 0f, Cx - 240f * 0.80f, 135f - 135f * 0.80f, 0.80f, 0.80f, alpha);
            }

            // 落点贴地暖焰带左右推开铺底（双道对称，手绘焰带，非几何块）
            float rk = (t - BlastAt) / 0.30f;
            if (rk > 0f && rk < 1f)
            {
                float rib = 0.62f + 0.50f * PxMath.OutCubic(rk);
                float ra = 0.72f * (1f - PxMath.Seg(rk, 0.40f, 1f)) * a;
                PxProc.FlameRibbon(p,  0.5f, cx + 152f * rib, GroundY - 5f, rib, 0.32f, ra, Pal);
                PxProc.FlameRibbon(p,  0.5f, cx - 152f * rib, GroundY - 5f, rib, 0.32f, ra, PalGround);
            }

            // 白热闪一记：主白热核 + 软一圈外晕
            float wk = (t - BlastAt) / 0.17f;
            if (wk > 0f && wk < 1f)
            {
                float wg = 0.80f + 0.34f * PxMath.OutCubic(wk);
                PxProc.WhiteCore(p,  0.03f + 0.19f * wk, cx, cy - 4f,
                                 wg * 1.22f, wg * 1.10f, 1f * a, Pal);
                PxProc.WhiteCore(p,  0.10f + 0.22f * wk, cx, cy - 8f,
                                 wg * 1.78f, wg * 1.42f, 0.74f * (1f - PxMath.Seg(wk, 0.55f, 1f)) * a, Pal);
            }

            // 两圈错相亮炸环荡开
            for (int i = 0; i < 2; i++)
            {
                float kk = (t - BlastAt - i * 0.12f) / 0.44f;
                if (kk <= 0f || kk >= 1f) continue;
                float rx = 0.90f + 0.85f * PxMath.OutCubic(kk);
                PxProc.ShockRing(p,  0.5f, cx, cy, rx, rx * 0.52f,
                                 0.82f * (1f - PxMath.Seg(kk, 0.50f, 1f)) * a, Pal);
            }

            // 外溅火星
            for (int i = 0; i < 6; i++)
            {
                float sa = _Frac(i * 0.6180339f + 0.07f);
                float sd = _Frac(i * 0.381966f + 0.31f);
                float born = BlastAt + 0.26f * sd;
                float age = (t - born) / 0.52f;
                if (age <= 0f || age >= 1f) continue;
                float dir = sa < 0.5f ? -1f : 1f;
                float reach = 70f + 90f * sd;
                float px = cx + dir * PxMath.OutCubic(age) * reach;
                float py = GroundY - 10f - (8f + 34f * sd) * PxMath.OutQuad(age) - _aimY;
                PxProc.EmberGrain(p,  EmberU(sa), px, py,
                                 0.28f + 0.20f * sd, 0.28f + 0.20f * sd, 0.86f * (1f - age) * a, PalEmber);
            }

            // 余韵段块面（地面余火焦床 + 薄烟）：撑住余韵段覆盖
            if (t >= HitEnd)
            {
                float bu = PxMath.Seg(t, HitEnd, Duration);
                PxMixedDraw.TailBed(p, cx, cy, GroundY, bu, (1f - 0.30f * bu) * tail, Pal, PalSmoke);
            }
        }
    }
}
