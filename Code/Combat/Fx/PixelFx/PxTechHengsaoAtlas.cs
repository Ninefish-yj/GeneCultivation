using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 熔骨横扫·环形斩（px-tech-hengsao）v5 视频帧书版（tq_hengsao）。
    ///
    /// roster 定义（硬约束）：1.5s / 30fps / 45 帧，Melee；四段 stages
    ///   起手「热量聚到抬起的刃上」→ 主体「宽弧横扫扫过…」→ 收束「弧刃压暗…」→ 余韵「余烬从切口升起，沿地散掉」。
    /// （2026-12-22 用户三次纠偏：表现不对——应是红色刀光环绕单位一圈斩击周围敌人（以施法单位为中心
    ///   旋绕/环扫），刀光命中后再附加火焰灼烧/火伤，不是从身前扫出一道宽弧+碎块崩飞；以用户纠偏语义为准。）
    /// 色板（7 阶，只允许板内色）：#2B0E06 #6E1F0C #B03A12 #E85A1E #FF8A3C #FFC490 #FFF0DC。
    ///
    /// 画风锁死 slash8/⑦龙口（扁平手绘粗笔触像素火焰、暗红→橙黄同系色板、干净利落的焰带/刃光/火星）：
    ///   image_gen 4 张关键姿态（起刃 gLsArE9KXY / 环斩 xAtbnhkkgY / 附火 qAyCOVWDnG / 余烬 6Lhpzd67OP，
    ///   带 slash8 抽帧参考图）→ image_to_video 5s（M0j8Y73yD5）→ 抽 121 帧 → 暖色抠火（纯黑底仅生成用
    ///   临时画布，非火焰像素 alpha=0 透明）→ 480×270 重排 45 帧 → 真彩帧书 hengsao_ring.pxb（锚 0,0）。
    ///   帧书本身是「刃锋沿环旋绕 → 环成完整赤红环形刃光 + 两侧附火 → 环暗成余烬弧圈」整段手绘动画；
    ///   本类只补层：起手向心火星/刃点亮心、命中白热闪与环上内外双圈附着焰舌、环状冲击环、
    ///   地面焦痕与环形余烬、余韵薄烟。
    ///
    /// 锚点：以施法单位为中心（PxTechniqueTable tq_hengsao 为 Self，meta 锚 (240,240) 对齐单位脚下），
    ///   环心位于画布中部 (240,136)，整圈环绕施法者。
    ///
    /// 四段（fxspec stageWindows）：
    ///   ① 起手 0–0.267s (f0–f7)    热量聚到抬起的刃上：细弧绕身蓄势（帧书 f0–f7 缩放起势），向心火星
    ///   ② 环斩 0.267–0.667s (f8–f20) 红色刀光以单位为中心绕一圈：刃锋沿椭圆环旋转 → 环闭合（T1 f8/f7 发力跃升；
    ///                                源动画三步一换姿，T6 剪影形变中位 δ≈0.41）
    ///   ③ 命中灼烧/收束 0.667–1.20s (f21–f35) 完整赤红环形刃光+两侧附火 → 命中（HitTime 0.80s ≈ f24，BlastAt 0.73s 起爆）
    ///                                后沿环附着火焰灼烧、焰舌依次点亮 → 环压暗成暗红熔橙火焰环；地面焦痕/余烬留在地面
    ///   ④ 余韵 1.20–1.50s (f36–f44) 焰环压暗 → 褪成断续暗红余烬弧圈 + 上升火星，薄烟散掉
    /// </summary>
    public sealed class PxTechHengsaoAtlas : IPxEffect
    {
        public const int CanvasW = 480;
        public const int CanvasH = 270;
        public const float OriginX = 240f;
        public const float OriginY = 240f;
        public const float Duration = 1.5f;
        public const int Fps = 30;
        /// <summary>环形刀光闭合命中周围敌人并引燃附火（伤害结算点，f24 ≈ 0.80s）。</summary>
        public const float HitTime = 0.80f;
        /// <summary>环斩命中起爆/附火开始时刻（命中前 0.07s）。</summary>
        public const float BlastAt = 0.73f;

        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-hengsao", "熔骨横扫·图集版", CanvasW, CanvasH,
            (int)OriginX, (int)OriginY, Duration, Fps, "ground");

        public static readonly PxArchetype Archetype = PxArchetype.WeaponSlash;

        private const float WindEnd = 0.2667f;   // 起手 f0–f7
        private const float MainEnd = 0.6667f;   // 环斩 f8–f20（刃锋绕环旋转→环成）
        private const float SettleEnd = 1.20f;   // 命中灼烧/收束 f21–f35
        private const int BookFrames = 45;

        // 帧书环形刃光在 480×270 画布上的椭圆几何（源 n16..n32 实测：x 26..449，y 38..228）
        private const float RingCx = 240f;
        private const float RingCy = 136f;
        private const float RingRx = 158f;
        private const float RingRy = 68f;
        // 起手刃点（单位右前上方，热量聚到抬起的刃上）
        private const float EdgeX = 286f;
        private const float EdgeY = 172f;

        /// <summary>本条 7 阶色板（roster palette 原序）。</summary>
        private static readonly uint[] Pal =
        {
            PxColor.Hex("#2B0E06"), PxColor.Hex("#6E1F0C"), PxColor.Hex("#B03A12"),
            PxColor.Hex("#E85A1E"), PxColor.Hex("#FF8A3C"), PxColor.Hex("#FFC490"),
            PxColor.Hex("#FFF0DC"),
        };

        private static uint[] Shade(params int[] pMap)
        {
            uint[] a = new uint[pMap.Length];
            for (int i = 0; i < pMap.Length; i++)
            {
                int k = pMap[i] < 0 ? 0 : (pMap[i] > 6 ? 6 : pMap[i]);
                a[i] = Pal[k];
            }
            return a;
        }

        private static readonly uint[] PalSmoke = Shade(0, 0, 0, 1, 2, 3, 4, 5);
        private static readonly uint[] PalEmber = Shade(0, 0, 0, 0, 1, 2, 3, 4);
        private static readonly uint[] PalGround = Shade(0, 0, 0, 1, 2, 3, 4, 5);

        private float _t;

        private static PxFrameBook _book;
        private static bool _bookChecked;

        private static PxFrameBook Book()
        {
            if (!_bookChecked)
            {
                _book = PxFrameBook.Get(PxFireAtlas.HengsaoRing);
                _bookChecked = _book != null && _book.Ready;
            }
            return _book;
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
            // 刀光命中后地面焦痕：环下焦红沿地铺开、余韵渐冷（自单位脚下向四周）
            float sc = PxMath.Seg(t, BlastAt + 0.04f, BlastAt + 0.26f);
            if (sc > 0f)
            {
                float cool = 1f - 0.45f * PxMath.Seg(t, 1.02f, Duration);
                float a = 0.86f * sc * cool;
                float grow = 0.86f + 0.20f * PxMath.OutCubic(sc);
                PxProc.ScorchPatch(p,  0.15f, OriginX, OriginY - 1f, 1.02f * grow, 0.78f, a, PalGround);
                PxProc.ScorchPatch(p,  0.50f, OriginX - 104f, OriginY - 2f, 0.58f * grow, 0.62f, a * 0.80f, PalGround);
                PxProc.ScorchPatch(p,  0.85f, OriginX + 104f, OriginY - 2f, 0.58f * grow, 0.62f, a * 0.80f, PalGround);
            }
            // 地面环形余烬：命中后沿环落地一圈暗红余烬，随余韵渐冷
            if (t > BlastAt + 0.10f)
            {
                float e = PxMath.Smooth(BlastAt + 0.10f, BlastAt + 0.38f, t) * (1f - 0.72f * PxMath.Seg(t, 1.10f, Duration));
                for (int i = 0; i < 14; i++)
                {
                    float sa = _Frac(i * 0.6180339f + 0.21f);
                    float sd = _Frac(i * 0.7548776f + 0.43f);
                    float ang = sa * 6.2831853f;
                    float x = RingCx + (float)Math.Cos(ang) * (88f + 74f * sd);
                    float y = OriginY - 4f - 4f * (0.5f + 0.5f * (float)Math.Sin(ang));
                    float pulse = 0.70f + 0.30f * (float)Math.Sin(t * 8f + i * 1.9f);
                    PxProc.EmberGrain(p,  EmberU(sa), x, y,
                                     0.30f + 0.12f * sd, 0.26f + 0.10f * sd, 0.80f * e * pulse, PalEmber);
                }
            }
        }

        // ───────────────────────── 主层（Draw）─────────────────────────

        public void Draw(PxPainter p)
        {
            float t = _t;
            DrawWindup(p, t);
            DrawRing(p, t);
            DrawHit(p, t);
            DrawAfter(p, t);
        }

        /// <summary>① 起手：热量聚到抬起的刃上——向刃点收束的细火星 + 刃点亮心跳（帧书 f0–f7 小弧绕身蓄势）。</summary>
        private void DrawWindup(PxPainter p, float t)
        {
            if (t > WindEnd + 0.03f) return;
            float a = 1f - PxMath.Seg(t, WindEnd - 0.06f, WindEnd + 0.03f);
            if (a <= 0.01f) return;
            float u = PxMath.Seg(t, 0f, WindEnd);
            for (int i = 0; i < 7; i++)
            {
                float sa = _Frac(i * 0.6180339f + 0.17f);
                float sd = _Frac(i * 0.381966f + 0.53f);
                float ang = sa * 6.2831853f + 0.4f;
                float r = 26f + 42f * sd * (1f - PxMath.OutQuad(u));
                float px = EdgeX + (float)Math.Cos(ang) * r * 1.35f;
                float py = EdgeY + (float)Math.Sin(ang) * r * 0.72f;
                float tw = 0.72f + 0.28f * (float)Math.Sin(t * 28f + i * 2.3f);
                PxProc.EmberGrain(p,  EmberU(sa), px, py, 0.26f + 0.14f * sd, 0.26f + 0.14f * sd,
                                 (0.34f + 0.52f * u) * tw * a, PalEmber);
            }
            float beat = 0.5f + 0.5f * (float)Math.Sin(t * 22f);
            float wa = PxMath.Seg(t, 0f, 0.12f) * a;
            float ws = 0.14f + 0.12f * u + 0.03f * beat;
            PxProc.WhiteCore(p,  0.08f + 0.10f * u, EdgeX, EdgeY,
                             ws, ws * 0.72f, 0.58f * wa * (0.85f + 0.15f * beat), Pal);
        }

        /// <summary>②③④ 环形刀光本体：整段连续动画帧书 hengsao_ring 逐帧播放（480×270 全画布 1:1，锚 0,0）。</summary>
        private void DrawRing(PxPainter p, float t)
        {
            float fade = 1f - PxMath.Seg(t, 1.40f, 1.49f);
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
        /// ② 命中附火段（BlastAt 起）：刃光闭合命中后沿环附着火焰灼烧——沿椭圆环内外双圈焰舌随环扫依次点亮、
        /// 命中白热闪（白热芯+扁椭圆白热外晕）+ 环状冲击环 + 径向火星；火焰由亮橙渐压到暗红余烬。
        /// 不用 爆闪焰团 碎块状爆焰，保持 slash8 干净粗笔触焰带画风。
        /// </summary>
        private void DrawHit(PxPainter p, float t)
        {
            if (t < BlastAt) return;

            // 命中瞬间白热闪（白热芯 + 扁椭圆白热外晕）：覆盖由白热晕 + 环上双层焰舌兜住（V5）
            float wk = (t - BlastAt) / 0.24f;
            if (wk > 0f && wk < 1f)
            {
                float wg = 0.60f + 0.22f * PxMath.OutCubic(wk);
                // 一小记白热芯点闪（收得很紧：只点亮环心一点，不做大块白斑/米白花瓣状爆焰）
                PxProc.WhiteCore(p,  0.03f + 0.17f * wk, RingCx, RingCy,
                                 wg * 0.20f, wg * 0.14f, 0.96f, Pal);
            }

            // 环状冲击环（水平椭圆，自环心向外扩一圈，强化"环绕一圈"的读感）
            for (int i = 0; i < 2; i++)
            {
                float kk = (t - BlastAt - i * 0.08f) / 0.44f;
                if (kk <= 0f || kk >= 1f) continue;
                float rx = 1.08f + 1.62f * PxMath.OutCubic(kk);
                PxProc.ShockRing(p,  0.5f, RingCx, RingCy + 6f + i * 4f, rx, rx * 0.62f,
                                 0.96f * (1f - PxMath.Seg(kk, 0.46f, 1f)), i == 0 ? Pal : PalGround);
            }

            // 沿环附着的焰舌：刃光过后点着的一圈火（外/中/内三圈错位焰舌随环扫依次点亮，
            // 收束段压暗，余韵前熄灭）——命中帧的大面积覆盖由这圈粗笔触焰舌承担，不用碎块状爆焰
            float burn = 1f - PxMath.Seg(t, 1.12f, 1.38f);
            if (burn > 0.01f)
            {
                for (int i = 0; i < 18; i++)
                {
                    float sa = i / 18f;
                    float ang = sa * 6.2831853f + 0.22f;
                    // 点亮时刻沿环错开（命中起 0.16s 内绕一圈点着）
                    float lit = PxMath.Seg(t, BlastAt + 0.16f * sa, BlastAt + 0.16f * sa + 0.09f);
                    if (lit <= 0.01f) continue;
                    float flick = 0.78f + 0.22f * (float)Math.Sin(t * 23f + i * 2.1f);
                    float grow = 0.74f + 0.26f * PxMath.OutCubic(lit);
                    float sc = (0.45f + 0.16f * _Frac(i * 0.618f + 0.3f)) * grow;
                    // 四圈错位焰舌沿椭圆环铺开（外沿→内侧逐圈收小），随环扫依次点亮，粗笔触火舌咬住刃光
                    for (int ring = 0; ring < 4; ring++)
                    {
                        float rf = 1.04f - ring * 0.095f;
                        float off = 0.11f * ring;
                        float a2 = ang + off;
                        float px = RingCx + (float)Math.Cos(a2) * RingRx * rf;
                        float py = RingCy + (float)Math.Sin(a2) * RingRy * (rf + 0.02f);
                        float rs = sc * (1.08f - ring * 0.10f);
                        float al = (0.94f - ring * 0.10f) * lit * burn * (ring % 2 == 0 ? flick : (1.16f - 0.30f * flick));
                        PxProc.FlameTongue(p,  0.5f, px, py + 6f * grow,
                                         rs * 1.08f, rs * 0.86f, al, (i + ring) % 3 == 0 ? Pal : PalGround);
                    }
                }
            }

            // 径向外溅火星（沿环向外甩出 + 略微上飘）
            for (int i = 0; i < 20; i++)
            {
                float sa = _Frac(i * 0.6180339f + 0.07f);
                float sd = _Frac(i * 0.381966f + 0.31f);
                float born = BlastAt + 0.10f * sd;
                float age = (t - born) / 0.46f;
                if (age <= 0f || age >= 1f) continue;
                float ang = sa * 6.2831853f;
                float reach = 1.02f + 0.42f * sd * PxMath.OutCubic(age);
                float px = RingCx + (float)Math.Cos(ang) * RingRx * reach;
                float py = RingCy + (float)Math.Sin(ang) * RingRy * reach - 16f * age;
                PxProc.EmberGrain(p,  EmberU(sa), px, py, 0.28f + 0.18f * sd, 0.28f + 0.18f * sd,
                                 0.92f * (1f - age), PalEmber);
            }
        }

        /// <summary>④ 余韵：环上余烬上升飘散 + 少量薄烟（帧书 f36–f44 暗红余烬弧圈 + 淡出由 DrawRing 播）。</summary>
        private void DrawAfter(PxPainter p, float t)
        {
            if (t < 1.02f) return;
            for (int i = 0; i < 4; i++)
            {
                float born = 1.02f + 0.09f * i;
                float age = (t - born) / 0.40f;
                if (age <= 0f || age >= 1f) continue;
                float k2 = PxMath.Seg(age, 0f, 0.70f);
                float ang = i * 1.57f + 0.6f;
                float x = RingCx + (float)Math.Cos(ang) * 104f + 12f * (float)Math.Sin(age * 5f + i * 1.7f);
                float y = RingCy + (float)Math.Sin(ang) * 40f - 12f * age;
                float a = 0.42f * (float)Math.Sin(Math.PI * Math.Min(1f, age * 1.04f));
                PxProc.SmokePuff(p,  0.08f + 0.55f * k2, x, y, 0.36f + 0.20f * age, 0.26f + 0.14f * age, a, PalSmoke);
            }
            for (int i = 0; i < 14; i++)
            {
                float sa = _Frac(i * 0.6180339f + 0.33f);
                float sd = _Frac(i * 0.381966f + 0.77f);
                float born = 1.00f + 0.26f * sa;
                float age = (t - born) / 0.34f;
                if (age <= 0f || age >= 1f) continue;
                float ang = sa * 6.2831853f;
                float px = RingCx + (float)Math.Cos(ang) * (RingRx * 0.92f + 14f * age);
                float py = RingCy + (float)Math.Sin(ang) * (RingRy * 0.92f) - (18f + 30f * sd) * PxMath.OutQuad(age);
                PxProc.EmberGrain(p,  EmberU(sa), px, py, 0.26f + 0.16f * sd, 0.26f + 0.16f * sd,
                                 0.86f * (1f - age), PalEmber);
            }
        }
    }
}