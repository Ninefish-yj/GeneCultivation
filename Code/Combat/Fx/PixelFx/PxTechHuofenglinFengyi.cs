using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 火凤临·凤翼（px-tech-huofenglin_fengyi）v3 兽形·连续动画版（tq_huofenglin_fengyi）。
    ///
    /// roster 定义（硬约束）：3.0s / 30fps / 90 帧，Field；phenomenon「一对完整焰翅自身后展开，
    /// 凤翼张起托着人浮在半空，热浪压地，翼下所过之处只剩焦红」。
    /// 色板（8 阶，只允许板内色）：#100402 #351206 #531B07 #92300B #D0480F #FF5810 #FFBC8F #FFE7D2。
    ///
    /// v3 管线与 ⑦ 龙口同源（tools/pxfx_book/build_phoenix_books.py）：
    ///   image_gen 4 张关键姿态 → image_to_video 5s 连续动画 → 抽帧 → fire_alpha 暖色抠火 →
    ///   RGBA4444 真彩帧书 → phoenix_flight.pxb（480×270 / 90 帧 / 锚 0,0 / 整画布 1:1 贴）。
    ///   （2026-12-22 用户裁决「放开一点体积」：帧书 8 阶索引 → RGBA4444 真彩，保手绘火焰的细腻色阶。）
    ///   帧书本身是「收翼蓄势 → 展翼上扬 → 扇翼下压 + 贴地火浪 → 回弹再扇 → 收势滑翔余烬」整段连续动作
    ///   （相邻帧主体形状中位形变 δ≈0.19，门禁 T6），本类只补层：起手收束火星、命中叠层
    ///   （爆焰 / 白热芯 / 冲击环 / 贴地横掠热浪 / 焦红地皮 / 余烬 / 薄烟）。
    ///
    /// 帧号 ↔ 时刻：渲染器第 i 帧（0 基）时刻 t=(i+1)/fps；帧书第 i 帧在渲染器第 i 帧播出。
    ///
    /// 四段（fxspec stageWindows）：
    ///   ① 起手 0–0.45s (f0–f13)    火凤收翼团成火球蓄势（帧书 f0–f13 滚动火球 + 长焰尾），向心火星收束
    ///   ② 展翼 0.45–1.55s (f14–f46) 焰翅自火球炸开、上扬展翼（T1 发力跃升 f14/f13 ≈ 1.6×）
    ///   ③ 下压 1.55–2.30s (f47–f68) 扇翼下压：帧书贴地火浪扫过 + 叠层爆焰/冲击环/焦红（HitTime 1.70，BlastAt 1.62）
    ///   ④ 余韵 2.30–3.00s (f69–f89) 回弹再扬 → 收翼滑翔，薄烟与飘散火星，地皮渐冷
    /// </summary>
    public sealed class PxTechHuofenglinFengyi : IPxEffect
    {
        public const int CanvasW = 480;
        public const int CanvasH = 270;
        public const float CenterX = 240f;
        public const float GroundY = 240f;
        public const float Duration = 3.0f;
        public const int Fps = 30;
        /// <summary>凤翼下压热浪触地（伤害结算点）。</summary>
        public const float HitTime = 1.70f;
        /// <summary>翼下爆焰开始时刻（命中前 0.08s 压到峰值）。</summary>
        public const float BlastAt = 1.62f;

        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-huofenglin_fengyi", "火凤临·凤翼", CanvasW, CanvasH,
            (int)CenterX, (int)GroundY, Duration, Fps, "ground");

        public static readonly PxArchetype Archetype = PxArchetype.DomainAura;

        // 四段边界（帧号：0.45s→f13/14，1.55s→f46，2.30s→f68）
        private const float WindEnd = 0.45f;    // f0–f13
        private const float OpenEnd = 1.55f;    // f14–f46
        private const float PressEnd = 2.30f;   // f47–f68
        private const int BookFrames = 90;
        // 帧书起手火球亮心（源帧 n0–n6 实测亮核 (252,172)→(264,191) 沿右下小幅移动）
        private const float OrbX = 258f;
        private const float OrbY = 180f;

        /// <summary>本条 8 阶色板（roster palette 原序；索引帧按此上色）。</summary>
        private static readonly uint[] Pal =
        {
            PxColor.Hex("#100402"), PxColor.Hex("#351206"), PxColor.Hex("#531B07"), PxColor.Hex("#92300B"),
            PxColor.Hex("#D0480F"), PxColor.Hex("#FF5810"), PxColor.Hex("#FFBC8F"), PxColor.Hex("#FFE7D2"),
        };

        /// <summary>色板内降阶查表：索引 i → Pal[map[i]]（烟压暗、余烬压成暗红橙、地皮压到低阶）。</summary>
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

        // 真彩（RGBA4444）整段帧书：颜色已烘进帧里，直接走 PxFrameBook.Blit 直通色通路（palette=null），
        // 不再经 PxFireAtlas 的索引上色（索引通路会把 R 通道当色板序号查表，色相会错）。
        private static PxFrameBook _book;
        private static bool _bookChecked;

        private static PxFrameBook Book()
        {
            if (!_bookChecked)
            {
                _book = PxFrameBook.Get(PxFireAtlas.PhoenixFlight);
                _bookChecked = true;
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

        /// <summary>ember_grain 第 6 帧是竖白条（放大像白块），火星/余烬一律绕开它：0..1 → 0,1,2,3,4,5,7,8。</summary>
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
            // 翼下焦红：命中后出现、整片铺开、余韵渐冷（"翼下所过之处只剩焦红"）
            float sc = PxMath.Seg(t, BlastAt, BlastAt + 0.20f);
            if (sc > 0f)
            {
                float cool = 1f - 0.45f * PxMath.Seg(t, BlastAt + 0.55f, Duration);
                float a = 0.88f * sc * cool;
                float grow = 0.82f + 0.24f * PxMath.OutCubic(sc);
                PxFireAtlas.Blit(p, PxFireAtlas.ScorchPatch, 0.15f, CenterX, GroundY, grow, grow, a, PalGround);
                PxFireAtlas.Blit(p, PxFireAtlas.ScorchPatch, 0.50f, CenterX - 100f, GroundY - 1f, 0.64f * grow, 0.72f, a * 0.82f, PalGround);
                PxFireAtlas.Blit(p, PxFireAtlas.ScorchPatch, 0.85f, CenterX + 100f, GroundY - 1f, 0.64f * grow, 0.72f, a * 0.82f, PalGround);
            }
            // 地面余烬一排（命中后出现，沿地渐冷）
            if (t > BlastAt + 0.15f)
            {
                float e = PxMath.Smooth(BlastAt + 0.15f, BlastAt + 0.45f, t) * (1f - 0.8f * PxMath.Seg(t, 2.45f, Duration));
                for (int i = 0; i < 11; i++)
                {
                    float sa = _Frac(i * 0.6180339f + 0.23f);
                    float sd = _Frac(i * 0.7548776f + 0.41f);
                    float x = 128f + 224f * sa;
                    float pulse = 0.70f + 0.30f * (float)Math.Sin(t * 7f + i * 1.9f);
                    PxFireAtlas.Blit(p, PxFireAtlas.EmberGrain, EmberU(sa * 0.8f), x, GroundY - 4f - 4f * sd,
                                     0.32f + 0.12f * sd, 0.32f + 0.12f * sd, 0.78f * e * pulse, PalEmber);
                }
            }
        }

        // ───────────────────────── 主层（Draw）─────────────────────────

        public void Draw(PxPainter p)
        {
            float t = _t;
            DrawWindup(p, t);
            DrawPhoenix(p, t);
            DrawPress(p, t);
            DrawAfter(p, t);
        }

        /// <summary>① 起手：火球（帧书 f0–f13 已在画）+ 向心收束火星 + 亮心白热心跳。</summary>
        private void DrawWindup(PxPainter p, float t)
        {
            if (t > WindEnd + 0.02f) return;
            float a = 1f - PxMath.Seg(t, 0.36f, 0.46f);
            if (a <= 0.01f) return;
            float u = PxMath.Seg(t, 0f, 0.42f);
            for (int i = 0; i < 7; i++)
            {
                float sa = _Frac(i * 0.6180339f + 0.17f);
                float sd = _Frac(i * 0.381966f + 0.53f);
                float ang = sa * 6.2831853f;
                float r = 30f + 62f * sd * (1f - PxMath.OutQuad(u));
                float px = OrbX + (float)Math.Cos(ang) * r * 1.25f;
                float py = OrbY + (float)Math.Sin(ang) * r * 0.66f;
                float tw = 0.72f + 0.28f * (float)Math.Sin(t * 26f + i * 2.3f);
                PxFireAtlas.Blit(p, PxFireAtlas.EmberGrain, EmberU(sa), px, py, 0.30f + 0.18f * sd, 0.30f + 0.18f * sd,
                                 (0.36f + 0.56f * u) * tw * a, PalEmber);
            }
            float beat = 0.5f + 0.5f * (float)Math.Sin(t * 18f);
            float wa = PxMath.Seg(t, 0f, 0.16f) * a;
            float ws = 0.20f + 0.16f * u + 0.04f * beat;
            PxFireAtlas.Blit(p, PxFireAtlas.WhiteCore, 0.08f + 0.10f * u, OrbX, OrbY - 2f,
                             ws, ws, 0.62f * wa * (0.85f + 0.15f * beat), Pal);
        }

        /// <summary>②③④ 火凤本体：整段连续动画帧书 phoenix_flight 逐帧播放（480×270 全画布 1:1，锚 0,0）。</summary>
        private void DrawPhoenix(PxPainter p, float t)
        {
            float fade = 1f - PxMath.Seg(t, 2.56f, 2.98f);
            if (fade <= 0.004f) return;
            int fi = (int)Math.Floor(t * Fps - 1e-4f);
            if (fi < 0) fi = 0;
            if (fi > BookFrames - 1) fi = BookFrames - 1;
            PxFrameBook book = Book();
            if (book != null && book.Ready)
            {
                if (fi > book.Count - 1) fi = book.Count - 1;
                book.Blit(p, fi, 0f, 0f, 0f, 0f, 1f, 1f, fade);
            }
        }

        /// <summary>③ 下压命中段：贴地冲击环 ×2 + 贴地横掠热浪 + 命中白热闪 + 外溅火星（主爆层留给帧书自身的压地火浪）。</summary>
        private void DrawPress(PxPainter p, float t)
        {
            if (t < BlastAt) return;
            // 贴地冲击环两圈
            for (int i = 0; i < 2; i++)
            {
                float kk = (t - BlastAt - i * 0.10f) / 0.52f;
                if (kk <= 0f || kk >= 1f) continue;
                float rx = 0.50f + 1.34f * PxMath.OutCubic(kk);
                PxFireAtlas.Blit(p, PxFireAtlas.ShockRing, 0.5f, CenterX, GroundY - 4f + i * 3f, rx, rx * 0.52f,
                                 0.92f * (1f - PxMath.Seg(kk, 0.45f, 1f)), i == 0 ? Pal : PalGround);
            }
            // 地面横掠热浪（厚焰带压扁拉宽，自中向右左推开）
            float rk = (t - BlastAt) / 0.52f;
            if (rk > 0f && rk < 1f)
            {
                float rs = PxMath.OutCubic(rk);
                PxFireAtlas.Blit(p, PxFireAtlas.FlameRibbon, 0.5f, 474f, GroundY - 5f, 0.60f + 0.92f * rs, 0.26f + 0.30f * rs,
                                 0.88f * (1f - PxMath.Seg(rk, 0.35f, 1f)), Pal);
                float rk2 = (t - BlastAt - 0.08f) / 0.46f;
                if (rk2 > 0f && rk2 < 1f)
                {
                    float rs2 = PxMath.OutCubic(rk2);
                    PxFireAtlas.Blit(p, PxFireAtlas.FlameRibbon, 0.5f, 474f, GroundY - 22f, 0.40f + 0.62f * rs2, 0.20f + 0.22f * rs2,
                                     0.66f * (1f - PxMath.Seg(rk2, 0.35f, 1f)), PalGround);
                }
            }
            // 命中瞬间白热闪：白热星头两帧在落点不透明短促炸亮（~0.16s 硬切，只闪一记，不铺大块爆焰盖住帧书手绘火体）
            float wk = (t - BlastAt) / 0.17f;
            if (wk > 0f && wk < 1f)
            {
                float wg = 0.66f + 0.34f * PxMath.OutCubic(wk);
                PxFireAtlas.Blit(p, PxFireAtlas.WhiteCore, 0.03f + 0.19f * wk, CenterX + 6f, GroundY - 40f, wg, wg * 0.92f, 1f, Pal);
                // 白热外晕：软一圈的亮芯，命中帧兜住火体提亮后的覆盖（V5 hit_dens）
                PxFireAtlas.Blit(p, PxFireAtlas.WhiteCore, 0.10f + 0.22f * wk, CenterX + 6f, GroundY - 46f, wg * 1.55f, wg * 1.30f,
                                 0.72f * (1f - PxMath.Seg(wk, 0.55f, 1f)), Pal);
            }
            // 热浪外溅火星（沿地向外 + 少量上抛）
            for (int i = 0; i < 26; i++)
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
                PxFireAtlas.Blit(p, PxFireAtlas.EmberGrain, EmberU(sa), px, py, 0.30f + 0.24f * sd, 0.30f + 0.24f * sd,
                                 0.92f * (1f - age), PalEmber);
            }
        }

        /// <summary>④ 余韵：薄烟自地升起、火星飘散（帧书 f69–f89 收势滑翔 + 淡出由 DrawPhoenix 播）。</summary>
        private void DrawAfter(PxPainter p, float t)
        {
            if (t < 1.95f) return;
            for (int i = 0; i < 4; i++)
            {
                float born = 1.95f + 0.17f * i;
                float age = (t - born) / 0.86f;
                if (age <= 0f || age >= 1f) continue;
                float k2 = PxMath.Seg(age, 0f, 0.70f);
                float x = CenterX + (i - 1.5f) * 46f + 14f * (float)Math.Sin(age * 5f + i * 1.7f);
                float y = GroundY - 10f - 24f * age - 6f * i;
                float a = 0.60f * (float)Math.Sin(Math.PI * Math.Min(1f, age * 1.04f));
                PxFireAtlas.Blit(p, PxFireAtlas.SmokePuff, 0.08f + 0.55f * k2, x, y, 0.40f + 0.24f * age, 0.28f + 0.18f * age, a, PalSmoke);
            }
            // 飘散火星（上升 + 侧漂）
            for (int i = 0; i < 16; i++)
            {
                float sa = _Frac(i * 0.6180339f + 0.33f);
                float sd = _Frac(i * 0.381966f + 0.77f);
                float born = 1.88f + 0.62f * sa;
                float age = (t - born) / 0.68f;
                if (age <= 0f || age >= 1f) continue;
                float px = CenterX - 100f + 200f * sa + 26f * (sa - 0.5f) * age;
                float py = GroundY - 12f - (30f + 42f * sd) * PxMath.OutQuad(age);
                PxFireAtlas.Blit(p, PxFireAtlas.EmberGrain, EmberU(sa), px, py, 0.30f + 0.20f * sd, 0.30f + 0.20f * sd,
                                 0.88f * (1f - age), PalEmber);
            }
        }
    }
}