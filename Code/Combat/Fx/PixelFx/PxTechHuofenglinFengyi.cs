using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 火凤临·凤翼（px-tech-huofenglin_fengyi）v4「背后焰翅」视频帧书版（tq_huofenglin_fengyi）。
    ///
    /// roster 定义（硬约束）：3.0s / 30fps / 90 帧，Field；phenomenon「一对完整焰翅自身后展开，
    /// 凤翼张起托着人浮在半空，热浪压地，翼下所过之处只剩焦红」。
    /// 色板（8 阶，只允许板内色）：#100402 #351206 #531B07 #92300B #D0480F #FF5810 #FFBC8F #FFE7D2。
    ///
    /// 用户 2026-12-22 三次纠偏：不是一只独立的凤凰在画面上横飞过去，而是——燃烧的火焰翅膀长在
    /// 单位身后/背上扇动，把单位托着浮空/升空移动；翼下/所经之处地面沿途燃烧起焦红（「翼下所过
    /// 之处只剩焦红」），热浪压地。帧书画风锁死 slash8/⑦ 龙口（扁平手绘粗笔触像素火焰、暗红→橙黄
    /// 同系色板、干净利落的焰带/火星，无写实3D/水彩/光晕/奇幻插画）。
    ///
    /// 管线（tools/pxfx_book/build_phoenix_wing_books.py）：
    ///   image_gen 4 张关键姿态（展翅2 HdBnjWcH58 / 升空2 HMyQLJLQqO / 压地2 pZrsru6VgU / 悬停2 0uZkKq66yz，
    ///   带 slash8 抽帧作画风参考）→ image_to_video 5s（JXCoxyZsk4）→ 抽 121 帧 → 暖色抠火（黑底仅
    ///   生成用临时画布，非火焰像素 alpha=0 透明；帧书只有纯火焰双翼、中心留空给真实单位叠加，无人物
    ///   剪影）→ 480×270 重排 90 帧 → 真彩帧书 phoenix_flight.pxb（锚 0,0 / 整画布 1:1 直通色）。
    ///   帧书本身是「背后小火翼半展蓄势 → 双翼左右大展托举升空 → 扇动 → 低位大展下扇压地 + 热浪焰带
    ///   + 沿途焦红烙痕 → 再扇 → 半收翼悬停 + 余烬带」整段真实手绘动画（门禁 T6）；本类补层：起手向心火星
    ///   与背心亮心、命中叠层（翼下压地热浪/贴地冲击环×2/横向焦红焰带/白热爆闪/下压火星）、
    ///   地面沿途焦红烙痕与余烬带、余韵薄烟与飘散火星。
    ///
    /// 帧号 ↔ 时刻：渲染器第 i 帧（0 基）时刻 t=(i+1)/fps；帧书第 i 帧在渲染器第 i 帧播出。
    ///
    /// 四段（fxspec stageWindows）：
    ///   ① 起手 0–0.45s (f0–f13)     背后焰翅半展蓄势、向上浮起（帧书 f0–f13 小火翼半展上移），向心火星
    ///   ② 展翼 0.45–1.55s (f14–f46) 焰翅自背后左右大展、上移托举 + 扇动（T1 发力跃升 f14/f13 ≈ 1.8×）
    ///   ③ 下压 1.55–2.30s (f47–f68) 双翼低位大展下扇压地 + 翼下热浪焰带 + 沿途焦红烙痕（HitTime 1.70，
    ///                                BlastAt 1.62；叠层压地冲击环/横向焰带/白热闪/下压火星）
    ///   ④ 余韵 2.30–3.00s (f69–f89) 再扇 → 收翼半收悬停 + 地面余烬带渐冷，薄烟升起、火星上飘
    /// </summary>
    public sealed class PxTechHuofenglinFengyi : IPxEffect
    {
        public const int CanvasW = 480;
        public const int CanvasH = 270;
        public const float CenterX = 240f;
        public const float GroundY = 240f;
        public const float Duration = 3.0f;
        public const int Fps = 30;
        /// <summary>下扇热浪压地/焦红烙痕成形（伤害结算点）。</summary>
        public const float HitTime = 1.70f;
        /// <summary>翼下压地热浪与爆闪开始时刻（命中前 0.08s）。</summary>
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
        // 单位身后/背心位置（起手向心火星与亮心汇聚点；单位站在画布中下、焰翅在其身后展开）
        private const float OrbX = 240f;
        private const float OrbY = 182f;

        /// <summary>本条 8 阶色板（roster palette 原序；通用火件按此上色）。</summary>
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
            // 翼下/沿途焦红：「凤翼张起…翼下所过之处只剩焦红」。自下压起燃、沿地铺开（中心 + 左右沿途），
            // 余韵保持暗红焦痕渐冷（不是消失）。
            float sc = PxMath.Seg(t, OpenEnd, OpenEnd + 0.20f);
            if (sc > 0f)
            {
                float cool = 1f - 0.38f * PxMath.Seg(t, 2.15f, Duration);
                float a = 0.90f * sc * cool;
                float grow = 0.84f + 0.30f * PxMath.OutCubic(sc);
                // 左右沿途焦痕带：随下压向两侧推开（"沿途"）
                float spread = PxMath.OutCubic(PxMath.Seg(t, OpenEnd, OpenEnd + 0.75f));
                PxProc.ScorchPatch(p,  0.15f, CenterX, GroundY - 1f, 1.12f * grow, 0.86f, a, PalGround);
                PxProc.ScorchPatch(p,  0.52f, CenterX - 66f - 46f * spread, GroundY - 2f,
                                 0.72f * grow, 0.72f, a * 0.86f, PalGround);
                PxProc.ScorchPatch(p,  0.86f, CenterX + 66f + 46f * spread, GroundY - 2f,
                                 0.72f * grow, 0.72f, a * 0.86f, PalGround);
            }
            // 地面余烬带（命中后出现、沿地横向铺开，余韵保持暗红微光）
            if (t > BlastAt + 0.08f)
            {
                float e = PxMath.Smooth(BlastAt + 0.08f, BlastAt + 0.40f, t) * (1f - 0.55f * PxMath.Seg(t, 2.55f, Duration));
                for (int i = 0; i < 15; i++)
                {
                    float sa = _Frac(i * 0.6180339f + 0.23f);
                    float sd = _Frac(i * 0.7548776f + 0.41f);
                    float x = 96f + 288f * sa;
                    float y = GroundY - 4f - 5f * sd;
                    float pulse = 0.70f + 0.30f * (float)Math.Sin(t * 7f + i * 1.9f);
                    PxProc.EmberGrain(p,  EmberU(sa * 0.8f), x, y,
                                     0.34f + 0.12f * sd, 0.30f + 0.10f * sd, 0.80f * e * pulse, PalEmber);
                }
            }
        }

        // ───────────────────────── 主层（Draw）─────────────────────────

        public void Draw(PxPainter p)
        {
            float t = _t;
            DrawWindup(p, t);
            DrawWings(p, t);
            DrawGroundBurn(p, t);
            DrawPress(p, t);
            // 命中拍白热十字爆闪（1.70–1.84s，火柴人风短促爆闪）
            if (t >= HitTime && t < HitTime + 0.14f)
            {
                float fu = (t - HitTime) / 0.14f;
                PxMixedDraw.HitCross(p, CenterX, GroundY - 34f, fu, 1f, 1f, Pal);
            }
            DrawAfter(p, t);
        }

        /// <summary>① 起手：背后焰翅半展蓄势、向背心收束火星 + 亮心跳（帧书 f0–f13 小火翼半展上移已带）。</summary>
        private void DrawWindup(PxPainter p, float t)
        {
            if (t > WindEnd + 0.02f) return;
            float a = 1f - PxMath.Seg(t, WindEnd - 0.08f, WindEnd + 0.02f);
            if (a <= 0.01f) return;
            float u = PxMath.Seg(t, 0f, WindEnd - 0.02f);
            for (int i = 0; i < 8; i++)
            {
                float sa = _Frac(i * 0.6180339f + 0.17f);
                float sd = _Frac(i * 0.381966f + 0.53f);
                float ang = sa * 6.2831853f;
                float r = 34f + 70f * sd * (1f - PxMath.OutQuad(u));
                float px = OrbX + (float)Math.Cos(ang) * r * 1.25f;
                float py = OrbY + (float)Math.Sin(ang) * r * 0.62f;
                float tw = 0.72f + 0.28f * (float)Math.Sin(t * 26f + i * 2.3f);
                PxProc.EmberGrain(p,  EmberU(sa), px, py, 0.28f + 0.16f * sd, 0.28f + 0.16f * sd,
                                 (0.34f + 0.50f * u) * tw * a, PalEmber);
            }
            float beat = 0.5f + 0.5f * (float)Math.Sin(t * 18f);
            float wa = PxMath.Seg(t, 0f, 0.16f) * a;
            float ws = 0.16f + 0.12f * u + 0.03f * beat;
            PxProc.WhiteCore(p,  0.08f + 0.10f * u, OrbX, OrbY - 2f,
                             ws, ws * 0.90f, 0.58f * wa * (0.85f + 0.15f * beat), Pal);
        }

        /// <summary>②③④ 焰翅本体：整段连续动画帧书 phoenix_flight 逐帧播放（480×270 全画布 1:1，锚 0,0）。</summary>
        private void DrawWings(PxPainter p, float t)
        {
            float fade = 1f - PxMath.Seg(t, 2.86f, 2.985f);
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

        /// <summary>
        /// ③④ 沿途焦红燃烧痕（BlastAt 起持续到余韵）：下压后翼下所经之地沿地面燃起一圈低焰带——
        /// 贴地横向焰带两层（亮焰+压暗底焰）+ 沿地散落焰舌，随余韵渐弱但保持暗红微光（"翼下所过之处只剩焦红"）。
        /// </summary>
        private void DrawGroundBurn(PxPainter p, float t)
        {
            if (t < BlastAt) return;
            float on = PxMath.Seg(t, BlastAt, BlastAt + 0.22f) * (1f - 0.52f * PxMath.Seg(t, 2.62f, 2.98f));
            if (on <= 0.01f) return;
            float flick = 0.82f + 0.18f * (float)Math.Sin(t * 19f);
            float sx = 1.34f + 0.10f * (float)Math.Sin(t * 11f + 0.5f);
            PxProc.FlameRibbon(p,  0.5f, CenterX + 152f * sx, GroundY - 6f,
                             sx, 0.36f + 0.04f * flick, 0.64f * on * flick, Pal);
            PxProc.FlameRibbon(p,  0.5f, CenterX + 152f * (sx * 0.86f), GroundY - 23f,
                             sx * 0.86f, 0.26f, 0.48f * on * (1.15f - 0.5f * flick), PalGround);
            for (int i = 0; i < 9; i++)
            {
                float sa = _Frac(i * 0.6180339f + 0.13f);
                float sd = _Frac(i * 0.7548776f + 0.37f);
                float x = 88f + 304f * sa;
                float pulse = 0.72f + 0.28f * (float)Math.Sin(t * 13f + i * 1.9f);
                float sc = 0.30f + 0.16f * sd;
                PxProc.FlameTongue(p,  0.5f, x, GroundY - 4f,
                                 sc * 1.08f, sc * 0.76f, 0.78f * on * pulse, i % 3 == 0 ? Pal : PalGround);
            }
        }

        /// <summary>
        /// ③ 下压命中段（BlastAt 起）：双翼低位下扇压地——贴地冲击环 ×2 + 贴地横掠热浪带 ×2 +
        /// 翼下压地爆焰与白热闪 + 下压火星；主焰翅/烙痕留给帧书自身，叠层保证命中帧读得出"热浪压地"。
        /// </summary>
        private void DrawPress(PxPainter p, float t)
        {
            if (t < BlastAt) return;

            // 命中瞬间：一小记贴地白热芯闪（收得紧，不用大块 爆闪焰团 / 大面积白晕，保持 slash8 粗笔触焰色）
            float wk = (t - BlastAt) / 0.22f;
            if (wk > 0f && wk < 1f)
            {
                float wg = 0.60f + 0.24f * PxMath.OutCubic(wk);
                PxProc.WhiteCore(p,  0.03f + 0.19f * wk, CenterX, GroundY - 34f,
                                 wg * 0.62f, wg * 0.44f, 0.95f, Pal);
                PxProc.WhiteCore(p,  0.10f + 0.22f * wk, CenterX, GroundY - 34f,
                                 wg * 1.20f, wg * 0.84f, 0.72f * (1f - PxMath.Seg(wk, 0.55f, 1f)), Pal);
            }

            // 贴地冲击环两圈（热浪压地沿地面外扩）
            for (int i = 0; i < 2; i++)
            {
                float kk = (t - BlastAt - i * 0.10f) / 0.56f;
                if (kk <= 0f || kk >= 1f) continue;
                float rx = 0.94f + 1.66f * PxMath.OutCubic(kk);
                PxProc.ShockRing(p,  0.5f, CenterX, GroundY - 5f + i * 3f, rx, rx * 0.56f,
                                 0.95f * (1f - PxMath.Seg(kk, 0.46f, 1f)), i == 0 ? Pal : PalGround);
            }

            // 贴地横掠热浪（厚焰带压扁拉宽，自翼下向左右推开；竖直层面自地面向上叠三层）
            float rk = (t - BlastAt) / 0.56f;
            if (rk > 0f && rk < 1f)
            {
                float rs = PxMath.OutCubic(rk);
                float sx = 1.30f + 0.40f * rs;
                float fade = 1f - PxMath.Seg(rk, 0.42f, 1f);
                PxProc.FlameRibbon(p,  0.5f, CenterX + 152f * sx, GroundY - 6f,
                                 sx, 0.52f + 0.18f * rs, 0.96f * fade, Pal);
                PxProc.FlameRibbon(p,  0.5f, CenterX + 152f * (sx * 0.92f), GroundY - 28f,
                                 sx * 0.92f, 0.42f + 0.14f * rs, 0.90f * fade, Pal);
                PxProc.FlameRibbon(p,  0.5f, CenterX + 152f * (sx * 0.78f), GroundY - 48f,
                                 sx * 0.78f, 0.32f, 0.78f * fade, PalGround);
            }

            // 翼下压地火舌：沿地横排 + 上一排，加左右翼下大簇焰舌（"热浪压地"的手绘粗笔触火浪）
            float dk = (t - BlastAt) / 0.62f;
            if (dk > 0f && dk < 1f)
            {
                float ds = PxMath.OutCubic(dk);
                float da = 0.92f * (1f - PxMath.Seg(dk, 0.46f, 1f));
                for (int i = 0; i < 14; i++)
                {
                    float sa = i / 13f;
                    float sd = _Frac(i * 0.7548776f + 0.27f);
                    float x = 28f + 424f * sa;
                    float flick = 0.82f + 0.18f * (float)Math.Sin(t * 17f + i * 2.1f);
                    float sc = (0.44f + 0.22f * sd) * (0.80f + 0.20f * ds);
                    PxProc.FlameTongue(p,  0.5f, x, GroundY - 2f,
                                     sc * 1.18f, sc * 0.84f, da * flick, i % 3 == 0 ? Pal : PalGround);
                    if (i % 2 == 0)
                    {
                        PxProc.FlameTongue(p,  0.5f, x + 12f, GroundY - 34f,
                                         sc * 0.96f, sc * 0.72f, 0.88f * da * (1.2f - 0.4f * flick),
                                         i % 4 == 0 ? Pal : PalGround);
                    }
                }
                // 翼间中央腾起的粗笔触火舌（热浪自翼下向上顶，填翼间空位但不吞掉双翼轮廓）
                for (int i = 0; i < 7; i++)
                {
                    float ox = (i - 3) * 28f;
                    float sd = _Frac(i * 0.7548776f + 0.61f);
                    float sc = (0.74f + 0.16f * sd) * (0.84f + 0.16f * ds);
                    float fl = 0.84f + 0.16f * (float)Math.Sin(t * 15f + i * 2.4f);
                    PxProc.FlameTongue(p,  0.5f, CenterX + ox, GroundY - 26f,
                                     sc * 0.98f, sc, 0.92f * da * fl, i == 3 ? Pal : PalGround);
                }
                for (int s2 = 0; s2 < 2; s2++)
                {
                    float dir = s2 == 0 ? -1f : 1f;
                    float bx = CenterX + dir * (102f + 28f * ds);
                    float sc = 0.74f + 0.20f * ds;
                    PxProc.FlameTongue(p,  0.5f, bx, GroundY - 18f,
                                     sc * 1.04f, sc * 0.88f, da, Pal);
                    PxProc.FlameTongue(p,  0.5f, bx + dir * 52f, GroundY - 12f,
                                     sc * 0.72f, sc * 0.64f, 0.86f * da, PalGround);
                }
            }

            // 下压外溅火星（沿地向外 + 少量上抛）
            for (int i = 0; i < 26; i++)
            {
                float sa = _Frac(i * 0.6180339f + 0.07f);
                float sd = _Frac(i * 0.381966f + 0.31f);
                float born = BlastAt + 0.24f * sd;
                float age = (t - born) / 0.58f;
                if (age <= 0f || age >= 1f) continue;
                float dir = sa < 0.5f ? -1f : 1f;
                float reach = 110f + 118f * sd;
                float px = CenterX + dir * PxMath.OutCubic(age) * reach;
                float py = GroundY - 10f - (8f + 42f * sd) * PxMath.OutQuad(age) - 10f * sa;
                PxProc.EmberGrain(p,  EmberU(sa), px, py, 0.30f + 0.22f * sd, 0.30f + 0.22f * sd,
                                 0.92f * (1f - age), PalEmber);
            }
        }

        /// <summary>④ 余韵：薄烟自地升起、火星飘散（帧书 f69–f89 再扇→半收悬停 + 余烬带，淡出由 DrawWings 播）。</summary>
        private void DrawAfter(PxPainter p, float t)
        {
            if (t < 2.02f) return;
            for (int i = 0; i < 4; i++)
            {
                float born = 2.02f + 0.16f * i;
                float age = (t - born) / 0.80f;
                if (age <= 0f || age >= 1f) continue;
                float k2 = PxMath.Seg(age, 0f, 0.70f);
                float x = CenterX + (i - 1.5f) * 48f + 14f * (float)Math.Sin(age * 5f + i * 1.7f);
                float y = GroundY - 10f - 26f * age - 6f * i;
                float a = 0.55f * (float)Math.Sin(Math.PI * Math.Min(1f, age * 1.04f));
                PxProc.SmokePuff(p,  0.08f + 0.55f * k2, x, y, 0.40f + 0.24f * age, 0.28f + 0.18f * age, a, PalSmoke);
            }
            // 飘散火星（自地面余烬带上升 + 侧漂）
            for (int i = 0; i < 18; i++)
            {
                float sa = _Frac(i * 0.6180339f + 0.33f);
                float sd = _Frac(i * 0.381966f + 0.77f);
                float born = 1.96f + 0.62f * sa;
                float age = (t - born) / 0.68f;
                if (age <= 0f || age >= 1f) continue;
                float px = CenterX - 108f + 216f * sa + 26f * (sa - 0.5f) * age;
                float py = GroundY - 12f - (30f + 42f * sd) * PxMath.OutQuad(age);
                PxProc.EmberGrain(p,  EmberU(sa), px, py, 0.30f + 0.20f * sd, 0.30f + 0.20f * sd,
                                 0.88f * (1f - age), PalEmber);
            }
        }
    }
}