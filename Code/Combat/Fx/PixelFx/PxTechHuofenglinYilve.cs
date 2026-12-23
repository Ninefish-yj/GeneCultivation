using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 火凤临·翼掠（px-tech-huofenglin_yilve）兽形·横掠版（tq_huofenglin_yilve）。
    ///
    /// roster 定义（硬约束）：Ranged / 普攻起手；1.8s / 30fps / 54 帧；母题 Slash#5；
    /// 「焰翅回掠划出一道回旋火弧，热风贴着地皮扫过，所过之处焦痕一线，人形火光已压到近前。」
    /// 色板（8 阶，只允许板内色，暗→亮）：
    /// #100402 #351104 #531804 #922B05 #D03E04 #FF4A00 #FFB889 #FFE5D0。
    ///
    /// 素材复用（不建新书）：共享常驻帧书 phoenix_flight（480×270 / 90 帧 / 512 色浅有损真彩），
    /// 必须走 <c>PxFrameBook.Blit</c> 直通色通路（palette=null）。
    /// 本条只取两段：f0–13 收翼火球（起手蓄势）、f14–46 展翼上扬（横掠主体），
    /// 缩放 0.55–0.62 倍并横向平移，表现「焰翅回掠」；通用 12 件火图元走
    /// 辅层由 <c>PxProc</c> 用本条 8 阶色板程序化自绘：
    /// 旋转弧光 回旋火弧、拖尾厚焰 掠击拖尾、横向焰带 贴地热风、地面焦痕 焦痕一线、
    /// 白热芯 掠击白热闪、火星粒 火星、薄烟 薄烟。
    ///
    /// 四段（fxspec stageWindows）：
    ///   ① 蓄势 0.00–0.30s (f0–f8)   凤影收翼团成火球伏在左侧，向心火星收束、亮心心跳
    ///   ② 翼掠 0.30–1.15s (f9–f34)  焰翅自左向右回掠，回旋火弧带头、焰尾拖后，主体质心横移
    ///   ③ 贴地扫 1.15–1.50s (f35–f44) 热风贴地推扫、焦痕一线铺开，掠过中点白热一闪（HitTime 1.10 / BlastAt 1.03）
    ///   ④ 余烬 1.50–1.80s (f45–f53) 地面余烬渐冷、薄烟升起，火光压到近前未散
    ///
    /// 帧号 ↔ 时刻：渲染器第 i 帧（0 基）时刻 t=(i+1)/fps；帧书第 i 帧在渲染器第 i 帧播出。
    /// </summary>
    public sealed class PxTechHuofenglinYilve : IPxEffect
    {
        public const int CanvasW = 480;
        public const int CanvasH = 270;
        public const float CenterX = 240f;
        public const float GroundY = 240f;
        public const float Duration = 1.8f;
        public const int Fps = 30;
        /// <summary>焰翅掠到近前、贴地热风触地（伤害结算点）。</summary>
        public const float HitTime = 1.10f;
        /// <summary>掠击白热闪开始时刻（命中前 0.07s 压到峰值）。</summary>
        public const float BlastAt = 1.03f;

        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-huofenglin_yilve", "火凤临·翼掠", CanvasW, CanvasH,
            (int)CenterX, (int)GroundY, Duration, Fps, "ground");

        public static readonly PxArchetype Archetype = PxArchetype.ProjectileSummon;

        // 四段边界（帧号：0.30s→f9，1.15s→f35，1.50s→f45）
        private const float WindEnd = 0.30f;
        private const float SweepEnd = 1.15f;
        private const float GroundEnd = 1.50f;
        private const int BookFrames = 90;

        /// <summary>本条 8 阶色板（roster palette 原序；索引帧按此上色）。</summary>
        private static readonly uint[] Pal =
        {
            PxColor.Hex("#100402"), PxColor.Hex("#351104"), PxColor.Hex("#531804"), PxColor.Hex("#922B05"),
            PxColor.Hex("#D03E04"), PxColor.Hex("#FF4A00"), PxColor.Hex("#FFB889"), PxColor.Hex("#FFE5D0"),
        };

        /// <summary>色板内降阶查表：烟压暗、余烬压成暗红橙、地皮压到低阶。</summary>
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

        // 真彩（RGBA4444）整段帧书：颜色已烘进帧里，直接走 PxFrameBook.Blit 直通色通路（palette=null）。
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

        public void Update(float dt)
        {
            _t += dt;
            if (_t > Duration + 0.05f) _t = Duration + 0.05f;
        }

        /// <summary>确定性伪随机：只取小数部分，全程不使用 Random / Unity API。</summary>
        private static float _Frac(float v)
        {
            return v - (float)Math.Floor(v);
        }

        /// <summary>火星粒 第 6 帧是竖白条（放大像白块），火星/余烬一律绕开它：0..1 → 0,1,2,3,4,5,7,8。</summary>
        private static float EmberU(float pSel)
        {
            int k = (int)(pSel * 8f);
            if (k < 0) k = 0;
            if (k > 7) k = 7;
            if (k >= 6) k += 1;
            return (k + 0.5f) / 9f;
        }

        // ───────────────────────── 地面层（DrawBack）─────────────────────────

        public void DrawBack(PxPainter p)
        {
            float t = _t;
            // 掠过之后焦痕一线铺开、余韵渐冷（"所过之处焦痕一线"）
            float sc = PxMath.Seg(t, BlastAt, BlastAt + 0.18f);
            if (sc > 0f)
            {
                float cool = 1f - 0.45f * PxMath.Seg(t, GroundEnd, Duration);
                float a = 0.85f * sc * cool;
                float grow = 0.78f + 0.26f * PxMath.OutCubic(sc);
                PxProc.ScorchPatch(p,  0.15f, CenterX, GroundY, grow, grow, a, PalGround);
                PxProc.ScorchPatch(p,  0.50f, CenterX - 108f, GroundY - 1f, 0.60f * grow, 0.70f, a * 0.80f, PalGround);
                PxProc.ScorchPatch(p,  0.85f, CenterX + 108f, GroundY - 1f, 0.60f * grow, 0.70f, a * 0.80f, PalGround);
            }
            // 地面余烬一排（掠过之后出现，沿地渐冷）
            if (t > BlastAt + 0.12f)
            {
                float e = PxMath.Smooth(BlastAt + 0.12f, BlastAt + 0.40f, t) * (1f - 0.8f * PxMath.Seg(t, 1.55f, Duration));
                for (int i = 0; i < 10; i++)
                {
                    float sa = _Frac(i * 0.6180339f + 0.19f);
                    float sd = _Frac(i * 0.7548776f + 0.37f);
                    float x = 116f + 232f * sa;
                    float pulse = 0.70f + 0.30f * (float)Math.Sin(t * 7f + i * 1.9f);
                    PxProc.EmberGrain(p,  EmberU(sa * 0.8f), x, GroundY - 4f - 4f * sd,
                                     0.30f + 0.12f * sd, 0.30f + 0.12f * sd, 0.76f * e * pulse, PalEmber);
                }
            }
        }

        // ───────────────────────── 主层（Draw）─────────────────────────

        public void Draw(PxPainter p)
        {
            float t = _t;
            DrawWindup(p, t);
            DrawSweep(p, t);
            DrawGroundSweep(p, t);
            // 命中拍白热十字爆闪（1.10–1.22s，火柴人风短促爆闪）
            if (t >= HitTime && t < HitTime + 0.12f)
            {
                float fu = (t - HitTime) / 0.12f;
                PxMixedDraw.HitCross(p, CenterX + 20f, GroundY - 48f, fu, 1f, 1f, Pal);
            }
            DrawAfter(p, t);
        }

        /// <summary>① 蓄势：帧书 f0–13 收翼火球伏在左侧 + 向心收束火星 + 亮心白热心跳。</summary>
        private void DrawWindup(PxPainter p, float t)
        {
            if (t > WindEnd + 0.001f) return;
            float a = 1f - PxMath.Seg(t, 0.24f, 0.32f);
            if (a <= 0.01f) return;
            float u = PxMath.Seg(t, 0f, 0.28f);
            PxFrameBook book = Book();
            if (book != null && book.Ready)
            {
                int fi = (int)Math.Floor(u * 13f);
                if (fi < 0) fi = 0;
                if (fi > book.Count - 1) fi = book.Count - 1;
                // 起手体量刻意压小压暗，给②翼掠留出 T1 跃升空间
                book.Blit(p, fi, 0f, 0f, 48f, 146f, 0.30f, 0.30f, (0.18f + 0.10f * u) * a);
            }
            float orbX = 48f + 0.30f * 480f * 0.42f;
            float orbY = 146f + 0.30f * 270f * 0.55f;
            for (int i = 0; i < 4; i++)
            {
                float sa = _Frac(i * 0.6180339f + 0.17f);
                float sd = _Frac(i * 0.381966f + 0.53f);
                float ang = sa * 6.2831853f;
                float r = 18f + 36f * sd * (1f - PxMath.OutQuad(u));
                float px = orbX + (float)Math.Cos(ang) * r * 1.20f;
                float py = orbY + (float)Math.Sin(ang) * r * 0.66f;
                float tw = 0.72f + 0.28f * (float)Math.Sin(t * 26f + i * 1.7f);
                PxProc.EmberGrain(p,  EmberU(sa), px, py, 0.22f + 0.12f * sd, 0.22f + 0.12f * sd,
                                 (0.14f + 0.20f * u) * tw * a, PalEmber);
            }
            float beat = 0.5f + 0.5f * (float)Math.Sin(t * 18f);
            float wa = PxMath.Seg(t, 0f, 0.14f) * a;
            float ws = 0.10f + 0.08f * u + 0.02f * beat;
            PxProc.WhiteCore(p,  0.08f + 0.10f * u, orbX, orbY - 2f,
                             ws, ws, 0.30f * wa * (0.85f + 0.15f * beat), Pal);
        }

        /// <summary>② 翼掠：帧书 f14–46 展翼段自左向右回掠，回旋火弧带头、焰尾拖后。</summary>
        private void DrawSweep(PxPainter p, float t)
        {
            if (t < WindEnd + 0.001f || t > SweepEnd + 0.04f) return;
            float seg = PxMath.Seg(t, WindEnd, SweepEnd);
            float ease = PxMath.OutCubic(seg);
            // 凤影横移：左侧伏位 → 右侧近前；轻微上下起伏。
            // 缩比 0.74、整体左移，保证展翼时双翼尖完整落在 480 画布内（A7 防裁）。
            float sx = 0.74f;
            float dstX = -24f + 176f * ease;
            float dstY = 96f - 20f * (float)Math.Sin(seg * (float)Math.PI);
            float fade = 1f - PxMath.Seg(t, SweepEnd - 0.06f, SweepEnd + 0.04f);
            PxFrameBook book = Book();
            int fi = 14 + (int)Math.Floor(seg * 32f);
            if (book != null && book.Ready)
            {
                if (fi < 0) fi = 0;
                if (fi > book.Count - 1) fi = book.Count - 1;
                book.Blit(p, fi, 0f, 0f, dstX, dstY, sx, sx, fade);
            }
            // 回旋火弧：弧角随掠程 -52°→+52°，贴在凤翼前缘
            float headX = dstX + sx * 480f * 0.50f;
            float headY = dstY + sx * 270f * 0.42f;
            float deg = -52f + 104f * ease;
            PxProc.ArcRot(p,  PxFireAtlas.ArcU(deg), headX, headY,
                             0.55f, 0.55f, 0.86f * fade, Pal);
            // 掠击拖尾：自翼后缘甩出的厚焰尾
            PxProc.StreakTail(p,  0.5f, headX - 44f, headY + 6f,
                             0.82f, 0.82f, 0.66f * fade, PalGround);
            // 掠程中外溅火星
            for (int i = 0; i < 6; i++)
            {
                float sa = _Frac(i * 0.6180339f + 0.07f);
                float sd = _Frac(i * 0.381966f + 0.31f);
                float px = dstX + 60f + 180f * sa * ease;
                float py = headY - 10f + 26f * sd * (float)Math.Sin(seg * (float)Math.PI);
                PxProc.EmberGrain(p,  EmberU(sa), px, py, 0.26f + 0.18f * sd, 0.26f + 0.18f * sd,
                                 0.70f * (1f - 0.4f * sa) * fade, PalEmber);
            }
        }

        /// <summary>③ 贴地扫：热风贴地推扫两层焰带 + 命中爆焰/白热星/双冲击环。</summary>
        private void DrawGroundSweep(PxPainter p, float t)
        {
            if (t < BlastAt) return;
            // 贴地横掠热浪（厚焰带压扁拉宽，自中向右左推开），尾段保持一层不熄
            float rk = (t - BlastAt) / 0.52f;
            if (rk > 0f && rk < 1f)
            {
                float rs = PxMath.OutCubic(rk);
                PxProc.FlameRibbon(p,  0.5f, 474f, GroundY - 5f, 0.66f + 0.96f * rs, 0.28f + 0.32f * rs,
                                 0.90f * (1f - PxMath.Seg(rk, 0.40f, 1f)), Pal);
                float rk2 = (t - BlastAt - 0.08f) / 0.44f;
                if (rk2 > 0f && rk2 < 1f)
                {
                    float rs2 = PxMath.OutCubic(rk2);
                    PxProc.FlameRibbon(p,  0.5f, 474f, GroundY - 24f, 0.44f + 0.66f * rs2, 0.22f + 0.24f * rs2,
                                     0.66f * (1f - PxMath.Seg(rk2, 0.38f, 1f)), PalGround);
                }
            }
            // 命中爆焰：圆火球在掠路中点炸开（6 帧循环，0.26s 内盛），主团 + 偏上副团叠厚
            float bk = (t - BlastAt) / 0.26f;
            if (bk > 0f && bk < 1f)
            {
                float bg = 0.86f + 0.28f * PxMath.OutCubic(bk);
                PxProc.BlastBurst(p,  PxMath.Seg(bk, 0f, 0.5f), CenterX + 20f, GroundY - 52f,
                                 bg, bg, 1f * (1f - PxMath.Seg(bk, 0.55f, 1f)), Pal);
                PxProc.BlastBurst(p,  PxMath.Seg(bk + 0.16f, 0f, 0.5f), CenterX - 18f, GroundY - 66f,
                                 bg * 0.74f, bg * 0.74f, 0.80f * (1f - PxMath.Seg(bk, 0.50f, 1f)), PalGround);
            }
            // 贴地冲击环两圈
            for (int i = 0; i < 2; i++)
            {
                float kk = (t - BlastAt - i * 0.10f) / 0.48f;
                if (kk <= 0f || kk >= 1f) continue;
                float rx = 0.50f + 1.24f * PxMath.OutCubic(kk);
                PxProc.ShockRing(p,  0.5f, CenterX + 20f, GroundY - 4f + i * 3f, rx, rx * 0.52f,
                                 0.88f * (1f - PxMath.Seg(kk, 0.45f, 1f)), i == 0 ? Pal : PalGround);
            }
            // 掠过瞬间白热闪：白热星头两帧在掠路中点短促炸亮
            float wk = (t - BlastAt) / 0.18f;
            if (wk > 0f && wk < 1f)
            {
                float wg = 0.70f + 0.30f * PxMath.OutCubic(wk);
                PxProc.WhiteCore(p,  0.03f + 0.19f * wk, CenterX + 20f, GroundY - 44f, wg, wg * 0.92f, 1f, Pal);
                PxProc.WhiteCore(p,  0.10f + 0.22f * wk, CenterX + 20f, GroundY - 50f, wg * 1.60f, wg * 1.32f,
                                 0.74f * (1f - PxMath.Seg(wk, 0.55f, 1f)), Pal);
            }
        }

        /// <summary>④ 余韵：薄烟自地升起、飘散火星（凤影已在②末淡出）。</summary>
        private void DrawAfter(PxPainter p, float t)
        {
            if (t < GroundEnd) return;
            for (int i = 0; i < 3; i++)
            {
                float born = GroundEnd + 0.12f * i;
                float age = (t - born) / 0.72f;
                if (age <= 0f || age >= 1f) continue;
                float k2 = PxMath.Seg(age, 0f, 0.70f);
                float x = CenterX + (i - 1f) * 52f + 12f * (float)Math.Sin(age * 5f + i * 1.7f);
                float y = GroundY - 10f - 22f * age - 5f * i;
                float a = 0.56f * (float)Math.Sin(Math.PI * Math.Min(1f, age * 1.04f));
                PxProc.SmokePuff(p,  0.08f + 0.55f * k2, x, y, 0.38f + 0.22f * age, 0.26f + 0.16f * age, a, PalSmoke);
            }
            for (int i = 0; i < 12; i++)
            {
                float sa = _Frac(i * 0.6180339f + 0.33f);
                float sd = _Frac(i * 0.381966f + 0.77f);
                float born = GroundEnd - 0.06f + 0.50f * sa;
                float age = (t - born) / 0.62f;
                if (age <= 0f || age >= 1f) continue;
                float px = CenterX - 110f + 220f * sa + 24f * (sa - 0.5f) * age;
                float py = GroundY - 12f - (26f + 38f * sd) * PxMath.OutQuad(age);
                PxProc.EmberGrain(p,  EmberU(sa), px, py, 0.28f + 0.18f * sd, 0.28f + 0.18f * sd,
                                 0.84f * (1f - age), PalEmber);
            }
        }
    }
}
