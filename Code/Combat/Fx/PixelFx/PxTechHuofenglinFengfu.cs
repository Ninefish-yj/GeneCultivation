using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 火凤临·凤俯（px-tech-huofenglin_fengfu）兽形·俯冲坠地版（tq_huofenglin_fengfu）。
    ///
    /// roster 定义（硬约束）：Field / 终结技；3.4s / 30fps / 102 帧；母题 Corona#5；
    /// 「人形火光缓缓自半空俯压下来，如浴火之凤落向地面，热浪压得整片地皮发焦，落地时只余一片赤红。」
    /// 色板（8 阶，只允许板内色，暗→亮）：
    /// #100402 #351205 #531906 #922D08 #D04209 #FF5008 #FFBA8C #FFE6D1。
    ///
    /// 素材复用（不建新书）：共享常驻帧书 phoenix_flight（480×270 / 90 帧 / 512 色浅有损真彩），
    /// 必须走 <c>PxFrameBook.Blit</c> 直通色通路（palette=null）。分段取帧：
    ///   f14–26 展翼上扬（浮空悬停）→ f47–68 下压扇风（俯冲坠地，天然合身）→ f64–68 站立拍地 →
    ///   f69–89 收势余烬（淡出）。辅层由 <c>PxProc</c> 用本条 8 阶色板程序化自绘：
    /// 爆闪焰团 拍地爆焰、白热芯 白热核、冲击环 贴地双环、横向焰带 贴地横掠热浪、
    /// 地面焦痕 焦红地皮、火星粒 火星、薄烟 薄烟。
    ///
    /// 四段（fxspec stageWindows）：
    ///   ① 浮空 0.00–0.60s (f0–f17) 人形火光悬在半空，火星向心聚拢、亮心心跳
    ///   ② 俯压 0.60–1.90s (f18–f56) 凤自高空加速俯压下坠，白核随之下沉，地皮渐焦
    ///   ③ 拍地 1.90–2.50s (f57–f74) 落地爆焰/白热闪/双冲击环/贴地热浪推开，焦红铺开（HitTime 1.95 / BlastAt 1.88）
    ///   ④ 余烬 2.50–3.40s (f75–f101) 收势余烬淡出，薄烟升起、火星飘散，地皮渐冷
    ///
    /// 帧号 ↔ 时刻：渲染器第 i 帧（0 基）时刻 t=(i+1)/fps；帧书第 i 帧在渲染器第 i 帧播出。
    /// </summary>
    public sealed class PxTechHuofenglinFengfu : IPxEffect
    {
        public const int CanvasW = 480;
        public const int CanvasH = 270;
        public const float CenterX = 240f;
        public const float GroundY = 240f;
        public const float Duration = 3.4f;
        public const int Fps = 30;
        /// <summary>凤身拍触地面（伤害结算点）。</summary>
        public const float HitTime = 1.95f;
        /// <summary>拍地爆焰开始时刻（命中前 0.07s 压到峰值）。</summary>
        public const float BlastAt = 1.88f;

        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-huofenglin_fengfu", "火凤临·凤俯", CanvasW, CanvasH,
            (int)CenterX, (int)GroundY, Duration, Fps, "ground");

        public static readonly PxArchetype Archetype = PxArchetype.DomainAura;

        // 四段边界（帧号：0.60s→f18，1.90s→f57，2.50s→f75）
        private const float HoverEnd = 0.60f;
        private const float DiveEnd = 1.90f;
        private const float SettleEnd = 2.50f;
        private const int BookFrames = 90;

        /// <summary>本条 8 阶色板（roster palette 原序；索引帧按此上色）。</summary>
        private static readonly uint[] Pal =
        {
            PxColor.Hex("#100402"), PxColor.Hex("#351205"), PxColor.Hex("#531906"), PxColor.Hex("#922D08"),
            PxColor.Hex("#D04209"), PxColor.Hex("#FF5008"), PxColor.Hex("#FFBA8C"), PxColor.Hex("#FFE6D1"),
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
            // 焦红地皮：俯压中段渐起，拍地后整片铺开，余韵渐冷（"热浪压得整片地皮发焦"）
            float sc = PxMath.Seg(t, 1.30f, BlastAt + 0.15f);
            if (sc > 0f)
            {
                float cool = 1f - 0.45f * PxMath.Seg(t, SettleEnd, Duration);
                float a = 0.88f * sc * cool;
                float grow = 0.72f + 0.30f * PxMath.OutCubic(sc);
                PxProc.ScorchPatch(p,  0.15f, CenterX, GroundY, grow, grow, a, PalGround);
                PxProc.ScorchPatch(p,  0.50f, CenterX - 112f, GroundY - 1f, 0.62f * grow, 0.72f, a * 0.82f, PalGround);
                PxProc.ScorchPatch(p,  0.85f, CenterX + 112f, GroundY - 1f, 0.62f * grow, 0.72f, a * 0.82f, PalGround);
            }
            // 地面余烬一排（拍地后出现，沿地渐冷）
            if (t > BlastAt + 0.15f)
            {
                float e = PxMath.Smooth(BlastAt + 0.15f, BlastAt + 0.45f, t) * (1f - 0.8f * PxMath.Seg(t, 3.10f, Duration));
                for (int i = 0; i < 11; i++)
                {
                    float sa = _Frac(i * 0.6180339f + 0.23f);
                    float sd = _Frac(i * 0.7548776f + 0.41f);
                    float x = 128f + 224f * sa;
                    float pulse = 0.70f + 0.30f * (float)Math.Sin(t * 7f + i * 1.9f);
                    PxProc.EmberGrain(p,  EmberU(sa * 0.8f), x, GroundY - 4f - 4f * sd,
                                     0.30f + 0.12f * sd, 0.30f + 0.12f * sd, 0.78f * e * pulse, PalEmber);
                }
            }
        }

        // ───────────────────────── 主层（Draw）─────────────────────────

        public void Draw(PxPainter p)
        {
            float t = _t;
            DrawPhoenix(p, t);
            DrawHover(p, t);
            DrawDiveTrail(p, t);
            DrawImpact(p, t);
            // 命中拍白热十字爆闪（1.95–2.07s，火柴人风短促爆闪）
            if (t >= HitTime && t < HitTime + 0.12f)
            {
                float fu = (t - HitTime) / 0.12f;
                PxMixedDraw.HitCross(p, CenterX, GroundY - 52f, fu, 1f, 1f, Pal);
            }
            DrawAfter(p, t);
        }

        /// <summary>凤身本体：按四段切帧书帧段，缩放/位移/淡出随节拍走。返回当前帧书锚点与比例，供叠层对齐。</summary>
        private void DrawPhoenix(PxPainter p, float t)
        {
            PxFrameBook book = Book();
            if (book == null || !book.Ready) return;
            int fi;
            float scale;
            float dstX, dstY;
            float fade;

            if (t < HoverEnd)
            {
                // ① 浮空：展翼上扬段悬在半空（起手体量压小压暗，给②俯压留出 T1/T2 跃升空间）
                float u = PxMath.Seg(t, 0f, HoverEnd);
                fi = 14 + (int)Math.Floor(u * 12f);
                scale = 0.64f;
                dstX = CenterX - scale * 240f;
                dstY = 40f;
                fade = 0.80f;
            }
            else if (t < DiveEnd)
            {
                // ② 俯压：下压扇风段，自高空加速坠向地面
                float u = PxMath.Seg(t, HoverEnd, DiveEnd);
                fi = 47 + (int)Math.Floor(u * 21f);
                scale = 0.85f + 0.20f * u;
                dstX = CenterX - scale * 240f;
                dstY = 56f + (GroundY - 34f - 56f) * PxMath.InQuad(u);
                fade = 1f;
            }
            else if (t < SettleEnd)
            {
                // ③ 拍地：站立拍地段
                float u = PxMath.Seg(t, DiveEnd, SettleEnd);
                fi = 64 + (int)Math.Floor(u * 4f);
                scale = 1.02f;
                dstX = CenterX - scale * 240f;
                dstY = GroundY - 40f;
                fade = 1f - PxMath.Seg(t, SettleEnd - 0.10f, SettleEnd + 0.04f);
            }
            else
            {
                // ④ 余烬：收势余烬段淡出
                float u = PxMath.Seg(t, SettleEnd, Duration);
                fi = 69 + (int)Math.Floor(u * 20f);
                scale = 1.02f;
                dstX = CenterX - scale * 240f;
                dstY = GroundY - 40f;
                fade = 1f - PxMath.Seg(t, SettleEnd + 0.40f, Duration);
            }

            if (fi < 0) fi = 0;
            if (fi > book.Count - 1) fi = book.Count - 1;
            if (fade <= 0.004f) return;
            book.Blit(p, fi, 0f, 0f, dstX, dstY, scale, scale, fade);
        }

        /// <summary>① 浮空段：向心收束火星 + 亮心白热心跳（跟随凤身胸口位置）。</summary>
        private void DrawHover(PxPainter p, float t)
        {
            if (t >= HoverEnd) return;
            float u = PxMath.Seg(t, 0f, HoverEnd);
            float chestX = CenterX;
            float chestY = 40f + 0.64f * 270f * 0.55f;
            for (int i = 0; i < 7; i++)
            {
                float sa = _Frac(i * 0.6180339f + 0.17f);
                float sd = _Frac(i * 0.381966f + 0.53f);
                float ang = sa * 6.2831853f;
                float r = 26f + 56f * sd * (1f - PxMath.OutQuad(u));
                float px = chestX + (float)Math.Cos(ang) * r * 1.20f;
                float py = chestY + (float)Math.Sin(ang) * r * 0.66f;
                float tw = 0.72f + 0.28f * (float)Math.Sin(t * 26f + i * 2.3f);
                PxProc.EmberGrain(p,  EmberU(sa), px, py, 0.28f + 0.16f * sd, 0.28f + 0.16f * sd,
                                 (0.34f + 0.50f * u) * tw, PalEmber);
            }
            // 身下悬着火球（流星火核）托住浮空体量
            PxProc.CometOrb(p,  0.5f, chestX, chestY + 34f, 0.50f, 0.50f, 0.45f, PalGround);
            float beat = 0.5f + 0.5f * (float)Math.Sin(t * 18f);
            float wa = PxMath.Seg(t, 0f, 0.16f);
            float ws = 0.20f + 0.14f * u + 0.04f * beat;
            PxProc.WhiteCore(p,  0.08f + 0.10f * u, chestX, chestY - 2f,
                             ws, ws, 0.60f * wa * (0.85f + 0.15f * beat), Pal);
        }

        /// <summary>② 俯压拖尾：凤身下坠途中压出的贴地焰带 + 尾随飘落的火星，避免中段空档。</summary>
        private void DrawDiveTrail(PxPainter p, float t)
        {
            if (t < HoverEnd || t > DiveEnd) return;
            float u = PxMath.Seg(t, HoverEnd, DiveEnd);
            // 身下贴地焰带（随俯压渐宽渐亮）
            PxProc.FlameRibbon(p,  0.5f, 470f, GroundY - 6f, 0.50f + 0.50f * u, 0.22f + 0.16f * u,
                             0.42f * u, PalGround);
            // 尾随飘落火星
            for (int i = 0; i < 5; i++)
            {
                float sa = _Frac(i * 0.6180339f + 0.29f);
                float sd = _Frac(i * 0.381966f + 0.61f);
                float px = CenterX - 70f + 140f * sa;
                float py = GroundY - 30f * sd - 10f * u - 12f * (1f - sd);
                PxProc.EmberGrain(p,  EmberU(sa), px, py, 0.24f + 0.14f * sd, 0.24f + 0.14f * sd,
                                 0.55f * u * (0.6f + 0.4f * sd), PalEmber);
            }
        }

        /// <summary>③ 拍地命中段：爆焰圆火球 + 白热星头 + 贴地双冲击环 + 贴地横掠热浪 + 外溅火星。</summary>
        private void DrawImpact(PxPainter p, float t)
        {
            if (t < BlastAt - 0.06f) return;
            // 命中爆焰：阵心圆火球炸开，主团 + 偏上副团叠厚
            float bk = (t - BlastAt) / 0.28f;
            if (bk > 0f && bk < 1f)
            {
                float bg = 1.00f + 0.18f * PxMath.OutCubic(bk);
                PxProc.BlastBurst(p,  PxMath.Seg(bk, 0f, 0.5f), CenterX, GroundY - 52f,
                                 bg, bg, 1f * (1f - PxMath.Seg(bk, 0.55f, 1f)), Pal);
                PxProc.BlastBurst(p,  PxMath.Seg(bk + 0.16f, 0f, 0.5f), CenterX - 22f, GroundY - 68f,
                                 bg * 0.74f, bg * 0.74f, 0.80f * (1f - PxMath.Seg(bk, 0.50f, 1f)), PalGround);
                PxProc.BlastBurst(p,  PxMath.Seg(bk + 0.30f, 0f, 0.5f), CenterX + 24f, GroundY - 60f,
                                 bg * 0.62f, bg * 0.62f, 0.66f * (1f - PxMath.Seg(bk, 0.50f, 1f)), PalGround);
            }
            // 落点两侧窜起的地火舌
            float tk = (t - BlastAt) / 0.30f;
            if (tk > 0f && tk < 1f)
            {
                float ta = 0.70f * (1f - PxMath.Seg(tk, 0.50f, 1f));
                PxProc.FlameTongue(p,  0.5f, CenterX - 70f, GroundY, 0.50f, 0.80f, ta, Pal);
                PxProc.FlameTongue(p,  0.5f, CenterX + 70f, GroundY, 0.50f, 0.80f, ta, Pal);
            }
            // 贴地冲击环两圈
            for (int i = 0; i < 2; i++)
            {
                float kk = (t - BlastAt - i * 0.10f) / 0.52f;
                if (kk <= 0f || kk >= 1f) continue;
                float rx = 0.50f + 1.34f * PxMath.OutCubic(kk);
                PxProc.ShockRing(p,  0.5f, CenterX, GroundY - 4f + i * 3f, rx, rx * 0.52f,
                                 0.90f * (1f - PxMath.Seg(kk, 0.45f, 1f)), i == 0 ? Pal : PalGround);
            }
            // 贴地横掠热浪（厚焰带压扁拉宽，自中向两侧推开）
            float rk = (t - BlastAt) / 0.50f;
            if (rk > 0f && rk < 1f)
            {
                float rs = PxMath.OutCubic(rk);
                PxProc.FlameRibbon(p,  0.5f, 474f, GroundY - 5f, 0.60f + 0.92f * rs, 0.26f + 0.30f * rs,
                                 0.88f * (1f - PxMath.Seg(rk, 0.35f, 1f)), Pal);
                float rk2 = (t - BlastAt - 0.08f) / 0.44f;
                if (rk2 > 0f && rk2 < 1f)
                {
                    float rs2 = PxMath.OutCubic(rk2);
                    PxProc.FlameRibbon(p,  0.5f, 474f, GroundY - 24f, 0.40f + 0.62f * rs2, 0.20f + 0.22f * rs2,
                                     0.64f * (1f - PxMath.Seg(rk2, 0.35f, 1f)), PalGround);
                }
            }
            // 命中瞬间白热闪：白热星头两帧在落点短促炸亮
            float wk = (t - BlastAt) / 0.18f;
            if (wk > 0f && wk < 1f)
            {
                float wg = 0.78f + 0.22f * PxMath.OutCubic(wk);
                PxProc.WhiteCore(p,  0.03f + 0.19f * wk, CenterX + 6f, GroundY - 44f, wg, wg * 0.92f, 1f, Pal);
                PxProc.WhiteCore(p,  0.10f + 0.22f * wk, CenterX + 6f, GroundY - 50f, wg * 1.65f, wg * 1.36f,
                                 0.76f * (1f - PxMath.Seg(wk, 0.55f, 1f)), Pal);
            }
            // 热浪外溅火星（沿地向外 + 少量上抛）
            for (int i = 0; i < 22; i++)
            {
                float sa = _Frac(i * 0.6180339f + 0.07f);
                float sd = _Frac(i * 0.381966f + 0.31f);
                float born = BlastAt + 0.26f * sd;
                float age = (t - born) / 0.58f;
                if (age <= 0f || age >= 1f) continue;
                float dir = sa < 0.5f ? -1f : 1f;
                float reach = 120f + 130f * sd;
                float px = CenterX + dir * PxMath.OutCubic(age) * reach;
                float py = GroundY - 10f - (8f + 44f * sd) * PxMath.OutQuad(age) - 10f * sa;
                PxProc.EmberGrain(p,  EmberU(sa), px, py, 0.30f + 0.24f * sd, 0.30f + 0.24f * sd,
                                 0.92f * (1f - age), PalEmber);
            }
        }

        /// <summary>④ 余韵：贴地残火带 + 薄烟自地升起、飘散火星（帧书收势段淡出由 DrawPhoenix 播）。</summary>
        private void DrawAfter(PxPainter p, float t)
        {
            if (t < SettleEnd) return;
            {
                float bu = PxMath.Seg(t, SettleEnd, Duration);
                PxMixedDraw.TailBed(p, CenterX, GroundY - 60f, GroundY, bu, 1f - 0.25f * bu, Pal, PalSmoke);
            }
            // 贴地残火带：余韵全程压住地面一层，避免尾段全空（保留板内亮阶，只压透明度）
            float band = 1f - PxMath.Seg(t, Duration - 0.30f, Duration);
            PxProc.CometOrb(p,  0.5f, CenterX, GroundY - 30f, 0.58f, 0.58f, 0.50f * band, PalGround);
            PxProc.FlameRibbon(p,  0.5f, 470f, GroundY - 6f, 1.15f, 0.30f, 0.56f * band, Pal);
            PxProc.FlameRibbon(p,  0.5f, 10f, GroundY - 10f, 0.55f, 0.24f, 0.34f * band, Pal);
            PxProc.FlameTongue(p,  0.5f, CenterX - 120f, GroundY, 0.36f, 0.55f, 0.40f * band, Pal);
            PxProc.FlameTongue(p,  0.5f, CenterX - 60f, GroundY, 0.38f, 0.62f, 0.44f * band, Pal);
            PxProc.FlameTongue(p,  0.5f, CenterX + 60f, GroundY, 0.38f, 0.62f, 0.44f * band, Pal);
            PxProc.FlameTongue(p,  0.5f, CenterX + 120f, GroundY, 0.36f, 0.55f, 0.40f * band, Pal);
            for (int i = 0; i < 4; i++)
            {
                float born = SettleEnd + 0.17f * i;
                float age = (t - born) / 0.86f;
                if (age <= 0f || age >= 1f) continue;
                float k2 = PxMath.Seg(age, 0f, 0.70f);
                float x = CenterX + (i - 1.5f) * 46f + 14f * (float)Math.Sin(age * 5f + i * 1.7f);
                float y = GroundY - 10f - 24f * age - 6f * i;
                float a = 0.60f * (float)Math.Sin(Math.PI * Math.Min(1f, age * 1.04f));
                PxProc.SmokePuff(p,  0.08f + 0.55f * k2, x, y, 0.40f + 0.24f * age, 0.28f + 0.18f * age, a, PalSmoke);
            }
            for (int i = 0; i < 16; i++)
            {
                float sa = _Frac(i * 0.6180339f + 0.33f);
                float sd = _Frac(i * 0.381966f + 0.77f);
                float born = SettleEnd - 0.06f + 0.62f * sa;
                float age = (t - born) / 0.68f;
                if (age <= 0f || age >= 1f) continue;
                float px = CenterX - 100f + 200f * sa + 26f * (sa - 0.5f) * age;
                float py = GroundY - 12f - (30f + 42f * sd) * PxMath.OutQuad(age);
                PxProc.EmberGrain(p,  EmberU(sa), px, py, 0.30f + 0.20f * sd, 0.30f + 0.20f * sd,
                                 0.88f * (1f - age), PalEmber);
            }
        }
    }
}
