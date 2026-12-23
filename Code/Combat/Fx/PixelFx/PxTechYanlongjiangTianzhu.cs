using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 炎龙降·天柱（px-tech-yanlongjiang_tianzhu）视频帧书版（tq_yanlongjiang_tianzhu）——上冲版。
    ///
    /// roster 定义（硬约束）：2.8s / 30fps / 84 帧，Field；phenomenon「炎龙化作一根赤红天柱压下，
    /// 龙鳞龙息一并收束，所过之处万物被碾成温热的灰」。
    /// （2026-12-22 用户二次纠偏：动作方向以纠偏为准——龙口从单位所在位置拔地往上冲、赤红火柱自下而上冲天。）
    /// 色板（8 阶）：#100402 #350C04 #531004 #921C05 #D02504 #FF2400 #FFAB89 #FFE0D0。
    ///
    /// 动作语义（用户 2026-12-22 二次纠偏）：不是龙从天而降/压下，而是斩龙时那种「龙口（龙首/龙嘴）
    /// 从单位所在位置拔地往上冲，冲势带起赤红火柱自下而上冲天，主导整个动作；命中与爆闪随上冲/柱体成形发生」。
    ///
    /// 管线与「火凤临·凤翼 v3」/ ⑦ 龙口同源（tools/pxfx_book/build_tianzhu_books.py）：
    ///   image_gen 4 张关键姿态（龙口拔地昂起 / 龙口带火柱上冲 / 柱成顶爆闪 / 余烬收势）→
    ///   image_to_video 5s 连续动画 → 抽帧 → fire_alpha 暖色抠火 → 480×270 重排 84 帧 →
    ///   浅有损真彩帧书 tianzhu_pillar.pxb（84 帧 / 锚 0,0 / 整画布 1:1 直通色贴）。
    ///   帧书本身是「龙口自脚下地面拔地昂起 → 龙首昂冲带动赤红火柱自下而上窜升、龙身缠柱上旋 →
    ///   柱顶炸开爆闪与火焰冲击环、柱底贴地火环外扩 → 柱散成漫天余烬」整段真实手绘动画（门禁 T6）。
    ///   本类只补层：起手自地面上升的火星与脚底亮心跳、柱成爆闪叠层（柱顶白热闪 / 贴地冲击环 /
    ///   贴地横掠热浪 / 冲天外溅火星）、地面焦红与余烬、余韵薄烟与飘散火星。
    ///
    /// 帧号 ↔ 时刻：渲染器第 i 帧（0 基）时刻 t=(i+1)/fps；帧书第 i 帧在渲染器第 i 帧播出。
    ///
    /// 四段（fxspec stageWindows）：
    ///   ① 起势 0–0.433s (f0–f12)     龙口自单位脚下地面拔地昂起（帧书 f0–f12 自地面由小到大），火星自地面上升
    ///   ② 上冲 0.433–1.55s (f13–f45) 龙首昂冲带动赤红火柱自下而上窜升（T1 发力跃升 f13/f12 ≈ 1.8×）
    ///   ③ 柱成爆闪 1.55–2.30s (f46–f68) 火柱贯通冲天、柱顶炸开爆闪与火焰冲击环；叠层柱顶白热闪/贴地冲击环/
    ///                                 横掠热浪/冲天火星（HitTime 1.77，BlastAt 1.70；帧书 f52←源 n50 爆闪峰值）
    ///   ④ 余烬 2.30–2.80s (f69–f83)  天柱碎裂成漫天余烬（帧书四帧叠化 + 余烬渐暗），薄烟升起、火星飘散
    /// </summary>
    public sealed class PxTechYanlongjiangTianzhu : IPxEffect
    {
        public const int CanvasW = 480;
        public const int CanvasH = 270;
        public const float CenterX = 240f;
        public const float GroundY = 240f;
        public const float Duration = 2.8f;
        public const int Fps = 30;
        /// <summary>柱成爆闪命中（伤害结算/命中点：火柱冲顶成形、柱顶爆闪）。</summary>
        public const float HitTime = 1.77f;
        /// <summary>柱顶起爆开始时刻（命中前 0.07s 起闪；帧书 f50←源 n46 柱顶起爆、f52←n48 爆闪峰值）。</summary>
        public const float BlastAt = 1.70f;

        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-yanlongjiang_tianzhu", "炎龙降·天柱", CanvasW, CanvasH,
            (int)CenterX, (int)GroundY, Duration, Fps, "ground");

        public static readonly PxArchetype Archetype = PxArchetype.DomainAura;

        // 四段边界（帧号：0.4333s→f13，1.55s→f46，2.30s→f69）
        private const float WindEnd = 0.4333f;  // f0–f12
        private const float SurgeEnd = 1.55f;   // f13–f45
        private const float BurnEnd = 2.30f;    // f46–f68
        private const int BookFrames = 84;
        // 起手龙口拔地昂起的脚底原点（与 meta 锚点同点：单位脚下）
        private const float OrbX = 240f;
        private const float OrbY = 224f;
        // 柱顶爆闪亮核在 480×270 画布的实测位置（新画风视频源 n50 柱顶爆闪中心 ≈ (195,43)→画布 (240,46)）
        private const float BlastX = 240f;
        private const float BlastY = 46f;

        /// <summary>本条 8 阶色板（roster palette 原序；通用火件按此上色）。</summary>
        private static readonly uint[] Pal =
        {
            PxColor.Hex("#100402"), PxColor.Hex("#350C04"), PxColor.Hex("#531004"), PxColor.Hex("#921C05"),
            PxColor.Hex("#D02504"), PxColor.Hex("#FF2400"), PxColor.Hex("#FFAB89"), PxColor.Hex("#FFE0D0"),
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
                _book = PxFrameBook.Get(PxFireAtlas.TianzhuPillar);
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
            // 柱成后地面焦红：自柱底火环向外铺开、余韵渐冷（「所过之处万物被碾成温热的灰」）
            float sc = PxMath.Seg(t, BlastAt, BlastAt + 0.20f);
            if (sc > 0f)
            {
                float cool = 1f - 0.45f * PxMath.Seg(t, BlastAt + 0.55f, Duration);
                float a = 0.88f * sc * cool;
                float grow = 0.82f + 0.24f * PxMath.OutCubic(sc);
                PxProc.ScorchPatch(p,  0.15f, CenterX, GroundY - 1f, grow, grow, a, PalGround);
                PxProc.ScorchPatch(p,  0.50f, CenterX - 104f, GroundY - 1f, 0.66f * grow, 0.72f, a * 0.82f, PalGround);
                PxProc.ScorchPatch(p,  0.85f, CenterX + 104f, GroundY - 1f, 0.66f * grow, 0.72f, a * 0.82f, PalGround);
            }
            // 地面余烬一排（柱成后出现，沿地渐冷）
            if (t > BlastAt + 0.15f)
            {
                float e = PxMath.Smooth(BlastAt + 0.15f, BlastAt + 0.45f, t) * (1f - 0.8f * PxMath.Seg(t, 2.45f, Duration));
                for (int i = 0; i < 12; i++)
                {
                    float sa = _Frac(i * 0.6180339f + 0.23f);
                    float sd = _Frac(i * 0.7548776f + 0.41f);
                    float x = 124f + 232f * sa;
                    float pulse = 0.70f + 0.30f * (float)Math.Sin(t * 7f + i * 1.9f);
                    PxProc.EmberGrain(p,  EmberU(sa * 0.8f), x, GroundY - 4f - 4f * sd,
                                     0.32f + 0.12f * sd, 0.32f + 0.12f * sd, 0.78f * e * pulse, PalEmber);
                }
            }
        }

        // ───────────────────────── 主层（Draw）─────────────────────────

        public void Draw(PxPainter p)
        {
            float t = _t;
            DrawWindup(p, t);
            DrawPillar(p, t);
            DrawPillarFlames(p, t);
            DrawBlast(p, t);
            DrawAfter(p, t);
        }

        /// <summary>① 起势：龙口自单位脚下地面拔地昂起——自地面向上升腾的火星 + 脚底亮心跳（帧书 f0–f12 已带由小到大）。</summary>
        private void DrawWindup(PxPainter p, float t)
        {
            if (t > WindEnd + 0.03f) return;
            float a = 1f - PxMath.Seg(t, WindEnd - 0.06f, WindEnd + 0.03f);
            if (a <= 0.01f) return;
            float u = PxMath.Seg(t, 0f, WindEnd);
            for (int i = 0; i < 10; i++)
            {
                float sa = _Frac(i * 0.6180339f + 0.17f);
                float sd = _Frac(i * 0.381966f + 0.53f);
                float rise = _Frac(u * 0.9f + sd);                  // 0→1 自地面向上窜，循环
                float px = OrbX + (sa - 0.5f) * 120f * (0.55f + 0.45f * rise);
                float py = OrbY + 2f - rise * (70f + 60f * sd);
                float tw = 0.72f + 0.28f * (float)Math.Sin(t * 26f + i * 2.3f);
                float fade = (float)Math.Sin(Math.PI * Math.Min(1f, rise * 1.04f));
                PxProc.EmberGrain(p,  EmberU(sa), px, py, 0.30f + 0.18f * sd, 0.30f + 0.18f * sd,
                                 (0.42f + 0.48f * u) * tw * fade * a, PalEmber);
            }
            float beat = 0.5f + 0.5f * (float)Math.Sin(t * 18f);
            float wa = PxMath.Seg(t, 0f, 0.14f) * a;
            float ws = 0.20f + 0.16f * u + 0.04f * beat;
            PxProc.WhiteCore(p,  0.08f + 0.10f * u, OrbX, OrbY - 6f,
                             ws, ws * 0.72f, 0.55f * wa * (0.85f + 0.15f * beat), Pal);
        }

        /// <summary>②③④ 炎龙天柱本体：整段连续动画帧书 tianzhu_pillar 逐帧播放（480×270 全画布 1:1，锚 0,0）。</summary>
        private void DrawPillar(PxPainter p, float t)
        {
            float fade = 1f - PxMath.Seg(t, 2.52f, 2.79f);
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
        /// ②③ 柱身焰舌层：火柱自下而上冲天时，沿柱身（下/中/上三层）自地面向上窜的竖向焰舌，
        /// 强化「自下而上」的冲势与柱体赤红火焰体量；柱成爆闪时最盛，余烬段渐弱。
        /// </summary>
        private void DrawPillarFlames(PxPainter p, float t)
        {
            float grow = PxMath.Seg(t, WindEnd, 0.86f);
            float fade = 1f - PxMath.Seg(t, 2.16f, 2.64f);
            float s = grow * fade;
            if (s <= 0.01f) return;
            for (int i = 0; i < 5; i++)
            {
                float sd = _Frac(i * 0.7548776f + 0.47f);
                float sway = 5f * (float)Math.Sin(t * 9f + i * 1.7f);
                float x = CenterX + (i - 2) * 15f + sway;
                float baseY = i < 2 ? GroundY - 4f : (i < 4 ? GroundY - 92f : GroundY - 152f);
                float flick = 0.78f + 0.22f * (float)Math.Sin(t * 21f + i * 1.3f);
                float sy = (1.00f + 0.72f * sd) * (0.55f + 0.45f * grow);
                float sx = 0.34f + 0.15f * sd;
                PxProc.FlameTongue(p,  0.5f, x, baseY, sx, sy,
                                 0.60f * s * flick, i % 2 == 0 ? Pal : PalGround);
            }
            // 柱顶旋绕星芒（火柴人风放射星爆刺：逐帧快转角 → 主体段剪影持续形变）
            if (t >= WindEnd && t < SurgeEnd + 0.12f)
            {
                float su = PxMath.Seg(t, WindEnd, SurgeEnd);
                float sa = 1f - PxMath.Seg(t, SurgeEnd, SurgeEnd + 0.12f);
                PxMixedDraw.Star(p, CenterX, 100f, 56f + 80f * su, 9, 0.6f + 8.0f * su, 0.9f + su * 1.3f, Pal, 0.74f * sa);
            }
        }

        /// <summary>③ 柱成爆闪命中段：柱顶爆焰/白热闪 + 贴地冲击环 ×2 + 贴地横掠热浪 + 冲天外溅火星（柱顶爆闪/火环主体留给帧书自身）。</summary>
        private void DrawBlast(PxPainter p, float t)
        {
            if (t < BlastAt) return;
            // 贴地冲击环两圈（火柱自地面拔起冲顶的反推冲击沿地面外扩）
            for (int i = 0; i < 2; i++)
            {
                float kk = (t - BlastAt - i * 0.10f) / 0.52f;
                if (kk <= 0f || kk >= 1f) continue;
                float rx = 0.82f + 1.62f * PxMath.OutCubic(kk);
                PxProc.ShockRing(p,  0.5f, CenterX, GroundY - 5f + i * 3f, rx, rx * 0.56f,
                                 0.95f * (1f - PxMath.Seg(kk, 0.45f, 1f)), i == 0 ? Pal : PalGround);
            }
            // 贴地横掠热浪（厚焰带压扁拉宽，自柱底向两侧推开）
            float rk = (t - BlastAt) / 0.50f;
            if (rk > 0f && rk < 1f)
            {
                float rs = PxMath.OutCubic(rk);
                float sx = 1.02f + 0.66f * rs;
                PxProc.FlameRibbon(p,  0.5f, CenterX + 152f * sx, GroundY - 7f, sx, 0.36f + 0.22f * rs,
                                 0.92f * (1f - PxMath.Seg(rk, 0.38f, 1f)), Pal);
                float rk2 = (t - BlastAt - 0.07f) / 0.46f;
                if (rk2 > 0f && rk2 < 1f)
                {
                    float sx2 = 0.78f + 0.50f * PxMath.OutCubic(rk2);
                    PxProc.FlameRibbon(p,  0.5f, CenterX + 152f * sx2, GroundY - 23f, sx2, 0.28f + 0.18f * rk2,
                                     0.72f * (1f - PxMath.Seg(rk2, 0.38f, 1f)), PalGround);
                }
            }
            // 柱顶爆闪：手绘火焰冲击环 + 横掠火焰带 + 沿顶横排粗笔触焰舌在柱顶炸开（~0.44s），
            // 内嵌一小记白热芯短促炸亮（~0.24s）——不用大块 爆闪焰团，保持 slash8 干净粗笔触焰色
            float bk = (t - BlastAt) / 0.44f;
            if (bk > 0f && bk < 1f)
            {
                float bs = PxMath.OutCubic(bk);
                float rx = 0.90f + 1.06f * bs;
                PxProc.ShockRing(p,  0.5f, BlastX, BlastY + 6f, rx * 1.14f, rx * 0.54f,
                                 0.95f * (1f - PxMath.Seg(bk, 0.45f, 1f)), Pal);
                float sx = 0.74f + 0.66f * bs;
                PxProc.FlameRibbon(p,  0.5f, BlastX + 152f * sx, BlastY + 4f, sx, 0.46f + 0.20f * bs,
                                 0.92f * (1f - PxMath.Seg(bk, 0.42f, 1f)), Pal);
                // 柱顶横排焰舌（自爆心沿顶向两侧窜起的粗笔触火舌）
                float bfade = 1f - PxMath.Seg(bk, 0.42f, 1f);
                for (int i = 0; i < 12; i++)
                {
                    float sa = i / 11f;
                    float sd = _Frac(i * 0.7548776f + 0.21f);
                    float x = BlastX - 142f + 284f * sa + 6f * (float)Math.Sin(t * 17f + i * 1.7f);
                    float y = BlastY + 26f + 10f * (float)Math.Sin(i * 2.1f + t * 7f);
                    float flick = 0.78f + 0.22f * (float)Math.Sin(t * 24f + i * 2.3f);
                    float sc = (0.35f + 0.18f * sd) * (0.70f + 0.30f * PxMath.OutCubic(bk));
                    PxProc.FlameTongue(p,  0.5f, x, y,
                                     sc * 1.08f, sc * 0.92f, 0.90f * bfade * flick, i % 2 == 0 ? Pal : PalGround);
                }
            }
            float wk = (t - BlastAt) / 0.24f;
            if (wk > 0f && wk < 1f)
            {
                float wg = 0.66f + 0.30f * PxMath.OutCubic(wk);
                PxProc.WhiteCore(p,  0.03f + 0.19f * wk, BlastX, BlastY + 2f,
                                 wg * 0.74f, wg * 0.60f, 0.96f, Pal);
                PxProc.WhiteCore(p,  0.10f + 0.22f * wk, BlastX, BlastY + 2f,
                                 wg * 1.30f, wg * 0.94f, 0.70f * (1f - PxMath.Seg(wk, 0.55f, 1f)), Pal);
            }
            // 冲天外溅火星：自地面与柱身向两侧上方抛射（与上冲方向同向）
            for (int i = 0; i < 28; i++)
            {
                float sa = _Frac(i * 0.6180339f + 0.07f);
                float sd = _Frac(i * 0.381966f + 0.31f);
                float born = BlastAt + 0.24f * sd;
                float age = (t - born) / 0.62f;
                if (age <= 0f || age >= 1f) continue;
                float dir = sa < 0.5f ? -1f : 1f;
                float reach = 70f + 110f * sd;
                float px = CenterX + dir * PxMath.OutCubic(age) * reach;
                float py = GroundY - 30f - 40f * sd - (52f + 118f * sd) * PxMath.OutQuad(age);
                PxProc.EmberGrain(p,  EmberU(sa), px, py, 0.30f + 0.24f * sd, 0.30f + 0.24f * sd,
                                 0.92f * (1f - age), PalEmber);
            }
        }

        /// <summary>④ 余烬：薄烟自地升起、火星上飘（帧书 f69–f83 柱散成灰 + 淡出由 DrawPillar 播）。</summary>
        private void DrawAfter(PxPainter p, float t)
        {
            if (t < 2.06f) return;
            {
                float bu = PxMath.Seg(t, 2.06f, Duration);
                PxMixedDraw.TailBed(p, CenterX, GroundY - 70f, GroundY, bu, 1f - 0.30f * bu, Pal, PalSmoke);
            }
            // 余烬段地面残焰：沿柱底地面散落的低焰舌，随余韵渐冷
            float gb = 1f - 0.62f * PxMath.Seg(t, 2.20f, Duration);
            for (int i = 0; i < 7; i++)
            {
                float sa = _Frac(i * 0.6180339f + 0.13f);
                float sd = _Frac(i * 0.7548776f + 0.37f);
                float x = 128f + 224f * sa;
                float pulse = 0.70f + 0.30f * (float)Math.Sin(t * 13f + i * 1.9f);
                float sc = 0.24f + 0.14f * sd;
                PxProc.FlameTongue(p,  0.5f, x, GroundY - 4f,
                                 sc * 1.02f, sc * 0.74f, 0.74f * gb * pulse, i % 3 == 0 ? Pal : PalGround);
            }
            for (int i = 0; i < 4; i++)
            {
                float born = 2.10f + 0.15f * i;
                float age = (t - born) / 0.72f;
                if (age <= 0f || age >= 1f) continue;
                float k2 = PxMath.Seg(age, 0f, 0.70f);
                float x = CenterX + (i - 1.5f) * 44f + 14f * (float)Math.Sin(age * 5f + i * 1.7f);
                float y = GroundY - 14f - 26f * age - 6f * i;
                float a = 0.56f * (float)Math.Sin(Math.PI * Math.Min(1f, age * 1.04f));
                PxProc.SmokePuff(p,  0.08f + 0.55f * k2, x, y, 0.38f + 0.22f * age, 0.26f + 0.16f * age, a, PalSmoke);
            }
            // 飘散火星（上升 + 侧漂）
            for (int i = 0; i < 18; i++)
            {
                float sa = _Frac(i * 0.6180339f + 0.33f);
                float sd = _Frac(i * 0.381966f + 0.77f);
                float born = 2.14f + 0.42f * sa;
                float age = (t - born) / 0.56f;
                if (age <= 0f || age >= 1f) continue;
                float px = CenterX - 104f + 208f * sa + 26f * (sa - 0.5f) * age;
                float py = GroundY - 16f - (30f + 44f * sd) * PxMath.OutQuad(age);
                PxProc.EmberGrain(p,  EmberU(sa), px, py, 0.30f + 0.20f * sd, 0.30f + 0.20f * sd,
                                 0.88f * (1f - age), PalEmber);
            }
        }
    }
}