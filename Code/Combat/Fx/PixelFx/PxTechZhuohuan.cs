using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 灼环·Scorch Ring（px-tech-zhuohuan）——「共享底座帧书 + 专属手绘关键帧 + 程序化运动」三层素材样板（索引底座帧书唯一在役条目）。
    ///
    /// roster 定义（硬约束）：Field · tier3 · 3.9s / 30fps / 117 帧；9 阶暖色板
    ///   #2A140C #5C2A12 #9A4A1E #D97A33 #F2A95C #FBE0B8 #FFE26B #FFF4E6 #FFFFFF。
    /// 四段 stages（stageWindows 见 fxspec）：
    ///   ① 起手 0–0.50s (f0–f14)   脚下一点白闪，炭火暗下
    ///   ② 主体 0.50–1.53s (f15–f45) 火环沿地面前锋奔涌向外扩张成环（f45 = HitTime：环锋推到最大圈）
    ///   ③ 收束 1.53–3.30s (f46–f98) 环锋扫过留下贴地灼痕，环体压暗
    ///   ④ 余韵 3.30–3.90s (f99–f116) 环散成几点暖烬，贴地灭掉
    ///
    /// 三层素材：
    ///   底座：base_ring_wave（索引帧书，60 槽 4bit 索引 + 4bit alpha；480×270 / 锚 0,0）
    ///         槽 k ← 源视频第 2k 帧（贴地火环外推→成环→压暗→余烬整段手绘动画）。
    ///         帧里只存「色板序号」，运行时用本条 9 阶色板现查现上色（BlitIndexed）→ 一套底座多家复用。
    ///   专属：kf_zhuohuan（索引帧书 3 帧）——起手火苗 / 环锋灼痕 / 余烬弧，三条关键姿态只给灼环。
    ///   程序：白闪 / 冲击环 / 贴地灼痕 / 径向火星 / 薄烟（PxProc，0 字节）。
    ///
    /// 时间轴（底座槽 ← 输出帧）：
    ///   起手 f0–f14 不播底座（白闪 + 起手关键帧 + 向心火星）；
    ///   主体 f15–f45 逐帧 1:1 播底座槽 6→36（每帧换姿 → 剪影持续形变，T6 由整段手绘动画承担）；
    ///   收束 f46–f98 底座槽 37→58（降速铺开：环压暗→余烬弧），命中关键帧 1.50–2.60s 叠在环锋上；
    ///   余韵 f99–f116 底座停在末槽淡出 + 余烬关键帧 + 上飘火星 + 薄烟。
    /// </summary>
    public sealed class PxTechZhuohuan : IPxEffect
    {
        public const int CanvasW = 480;
        public const int CanvasH = 270;
        public const float OriginX = 240f;
        public const float OriginY = 240f;
        public const float Duration = 3.9f;
        public const int Fps = 30;
        /// <summary>环锋推到最大圈、扫过落点结算命中（f45 ≈ 1.53s）。</summary>
        public const float HitTime = 1.53f;
        /// <summary>命中起爆 / 环锋白热闪起点（命中前 0.03s）。</summary>
        public const float BlastAt = 1.50f;

        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-zhuohuan", "灼环·环浪版", CanvasW, CanvasH,
            (int)OriginX, (int)OriginY, Duration, Fps, "ground");

        public static readonly PxArchetype Archetype = PxArchetype.DomainAura;

        private const float WindEnd = 0.50f;     // 起手止（f15 起为主体）
        private const float SettleEnd = 3.30f;   // 收束止（f99 起为余韵）
        private const int LastFrame = 116;
        private const int BaseSlotMax = 58;      // 底座帧书有效末槽（59 槽为空）

        // 专属关键帧在 kf_zhuohuan 里的槽号
        private const int KfStart = 0;   // 起手火苗
        private const int KfMark = 1;    // 环锋灼痕（白热环 + 高扬焰舌）
        private const int KfEmber = 2;   // 余烬弧圈

        /// <summary>本条 9 阶色板（roster palette 原序，暗→亮）。</summary>
        private static readonly uint[] Pal =
        {
            PxColor.Hex("#2A140C"), PxColor.Hex("#5C2A12"), PxColor.Hex("#9A4A1E"),
            PxColor.Hex("#D97A33"), PxColor.Hex("#F2A95C"), PxColor.Hex("#FBE0B8"),
            PxColor.Hex("#FFE26B"), PxColor.Hex("#FFF4E6"), PxColor.Hex("#FFFFFF"),
        };

        private static uint[] Shade(params int[] pMap)
        {
            uint[] a = new uint[pMap.Length];
            for (int i = 0; i < pMap.Length; i++)
            {
                int k = pMap[i] < 0 ? 0 : (pMap[i] > 8 ? 8 : pMap[i]);
                a[i] = Pal[k];
            }
            return a;
        }

        private static readonly uint[] PalSmoke = Shade(0, 0, 0, 1, 1, 2, 2, 3);
        private static readonly uint[] PalEmber = Shade(0, 0, 1, 2, 3, 4, 5, 6);
        private static readonly uint[] PalChar = Shade(0, 0, 0, 0, 1, 1, 1, 2);
        private static readonly uint[] PalGround = Shade(0, 0, 0, 1, 2, 3, 4, 5);

        // 底座帧书 base_ring_wave 逐槽的环椭圆几何（rx / cy / ry；由帧书包围盒实测，槽 ← 源第 2k 帧）。
        private static readonly float[] SlotRx =
        {
            8, 10, 16, 36, 50, 64, 76, 94, 116, 134, 144, 158, 160, 168, 172, 180, 188, 222, 227, 228,
            228, 228, 228, 228, 228, 228, 228, 228, 228, 228, 228, 228, 228, 228, 228, 228, 228, 228,
            207, 207, 207, 207, 207, 207, 207, 206, 205, 200, 188, 146, 147, 148, 148, 148, 148, 150,
            150, 151, 152, 0,
        };
        private static readonly float[] SlotCy =
        {
            199, 200, 200, 200, 199, 200, 200, 198, 198, 202, 206, 208, 208, 209, 210, 210, 212, 210, 211, 216,
            210, 210, 210, 210, 210, 210, 210, 210, 210, 210, 210, 210, 210, 210, 210, 210, 210, 204,
            206, 207, 207, 192, 191, 190, 190, 206, 205, 196, 192, 176, 175, 174, 173, 172, 172, 180,
            180, 176, 176, 210,
        };
        private static readonly float[] SlotRy =
        {
            4, 4, 4, 8, 10, 11, 16, 20, 26, 26, 24, 24, 26, 28, 30, 30, 32, 48, 54, 54,
            58, 58, 58, 58, 58, 58, 58, 58, 58, 58, 58, 58, 58, 58, 58, 58, 58, 54,
            30, 30, 30, 46, 46, 48, 48, 31, 32, 42, 44, 32, 32, 34, 34, 34, 34, 26,
            27, 30, 32, 4,
        };

        private float _t;

        // 帧书走 PxFireAtlas.Get（内部按名缓存）：本类不另存静态引用，后续帧书按需加载/淘汰时不被特效类钉住。
        private static PxFrameBook BaseBook()
        {
            return PxFireAtlas.Get(PxFireAtlas.ZhuohuanRingWave);
        }

        private static PxFrameBook KfBook()
        {
            return PxFireAtlas.Get(PxFireAtlas.ZhuohuanKeyframes);
        }

        public void Update(float dt)
        {
            _t += dt;
            if (_t > Duration + 0.05f) _t = Duration + 0.05f;
        }

        /// <summary>渲染帧号：第 i 帧 Update 后 _t=(i+1)/30 → 取 0..116。</summary>
        private int FrameIdx()
        {
            int f = (int)Math.Floor(_t * Fps - 1e-4f);
            if (f < 0) f = 0;
            if (f > LastFrame) f = LastFrame;
            return f;
        }

        /// <summary>
        /// 输出帧 → 底座槽：起手不播；主体 f15–f45 逐帧 1:1 走槽 6→36（每帧换姿）；
        /// 收束 f46–f98 槽 37→58（降速铺开）；余韵停在末槽（由 alpha 淡出）。
        /// </summary>
        private static int BaseSlot(int pF)
        {
            if (pF < 15) return -1;
            if (pF <= 45) return 6 + (pF - 15);
            if (pF <= 98) return 37 + (int)Math.Round((pF - 46) * 21.0 / 52.0);
            return BaseSlotMax;
        }

        // ───────────────────────── 地面层（DrawBack）─────────────────────────

        public void DrawBack(PxPainter p)
        {
            float t = _t;
            int f = FrameIdx();

            // 贴地灼痕：环锋推过的地面被烧黑（环内焦土 + 环带烙痕），随外推渐显、余韵渐冷但留在原地
            float sc = PxMath.Seg(t, 0.56f, 1.76f);
            if (sc > 0f)
            {
                float cool = 1f - 0.30f * PxMath.Seg(t, 3.05f, Duration);
                float a = 0.90f * sc * cool;
                float grow = 0.45f + 0.66f * PxMath.OutCubic(sc);
                // 环内焦土（中心大片烧黑）
                PxProc.ScorchPatch(p, 0.17f, 240f, 240f, 1.30f * grow, 1.05f * grow, a, PalChar);
                // 环带上/下沿焦块（随环长大在外圈补两圈烙痕）
                PxProc.ScorchPatch(p, 0.43f, 240f - 84f * grow, 243f, 0.50f * grow, 0.62f, a * 0.82f, PalChar);
                PxProc.ScorchPatch(p, 0.71f, 240f + 84f * grow, 243f, 0.50f * grow, 0.62f, a * 0.82f, PalChar);
            }

            // 环带烙痕：命中（环锋扫到底）后环压成暗红焦环，烙在贴地
            float burnT = PxMath.Seg(t, BlastAt + 0.02f, BlastAt + 0.46f);
            if (burnT > 0f)
            {
                float a = 0.92f * burnT * (1f - 0.38f * PxMath.Seg(t, 3.0f, Duration));
                PxProc.ShockRing(p, 0.37f, 240f, 208f, 1.62f, 1.02f, a, PalChar);
                PxProc.ShockRing(p, 0.63f, 240f, 210f, 1.44f, 0.92f, a * 0.55f, PalChar);
            }

            // 贴地余烬：收束后沿焦环落下一圈暗红余烬，余韵渐冷熄灭
            if (t > 2.10f)
            {
                float e = PxMath.Smooth(2.10f, 2.60f, t) * (1f - 0.80f * PxMath.Seg(t, 3.20f, Duration));
                for (int i = 0; i < 16; i++)
                {
                    float sa = PxMath.Fract(i * 0.6180339f + 0.23f);
                    float sd = PxMath.Fract(i * 0.7548776f + 0.47f);
                    float ang = sa * 6.2831853f;
                    float x = 240f + (float)Math.Cos(ang) * (96f + 108f * sd) * 1.0f;
                    float y = 240f - 3f + 5f * (float)Math.Sin(ang);
                    float pulse = 0.68f + 0.32f * (float)Math.Sin(t * 9f + i * 1.9f);
                    PxProc.EmberGrain(p, sa * 7.3f + 0.2f, x, y,
                                      0.26f + 0.12f * sd, 0.24f + 0.10f * sd, 0.80f * e * pulse, PalEmber);
                }
            }
        }

        // ───────────────────────── 主层（Draw）─────────────────────────

        public void Draw(PxPainter p)
        {
            float t = _t;
            int f = FrameIdx();
            DrawWindup(p, t);
            DrawRingBody(p, f, t);
            DrawHit(p, t);
            DrawKeyframes(p, f, t);
            DrawAfter(p, t);
        }

        /// <summary>① 起手：脚下一点白闪 + 向心火星聚拢（炭火暗下，等主体火环起势）。</summary>
        private void DrawWindup(PxPainter p, float t)
        {
            if (t > WindEnd + 0.02f) return;

            // 脚下白闪：一小记白热芯点闪，迅速收掉
            float a = 1f - PxMath.Seg(t, 0.09f, 0.33f);
            if (a > 0.01f)
            {
                float u = PxMath.Seg(t, 0f, 0.09f);
                float ws = 0.10f + 0.13f * PxMath.OutCubic(u);
                PxProc.WhiteCore(p, 0.05f + 0.30f * u, 240f, 212f, ws, ws * 0.60f, 0.92f * a, Pal);
            }

            // 起手炭火余种：火苗暗下后留一点火种（f12–f14 过渡，整段不夹空帧）
            if (t > 0.40f)
            {
                float ea = 1f - PxMath.Seg(t, 0.46f, 0.60f);
                if (ea > 0.004f)
                {
                    PxProc.WhiteCore(p, 0.31f, 240f, 222f, 0.085f, 0.052f, ea, Pal);
                }
            }

            // 向心火星：从四周地面聚到脚下（0.03 → 0.46s）
            for (int i = 0; i < 8; i++)
            {
                float sa = PxMath.Fract(i * 0.6180339f + 0.19f);
                float sd = PxMath.Fract(i * 0.381966f + 0.41f);
                float u = PxMath.Seg(t, 0.03f + 0.03f * sd, 0.40f + 0.05f * sd);
                if (u <= 0f || u >= 1f) continue;
                float ang = sa * 6.2831853f;
                float r = 54f + 46f * sd;
                float k = 1f - PxMath.OutQuad(u);
                float px = 240f + (float)Math.Cos(ang) * r * k;
                float py = 212f + (float)Math.Sin(ang) * r * 0.42f * k - 5f * (1f - k);
                PxProc.EmberGrain(p, sa * 5.1f + 0.3f, px, py,
                                  0.22f + 0.10f * sd, 0.22f + 0.10f * sd,
                                  0.86f * (1f - 0.30f * u), PalEmber);
            }
        }

        /// <summary>②–④ 环体底座：索引帧书 base_ring_wave 逐槽播放，按本条 9 阶色板现查现上色。</summary>
        private void DrawRingBody(PxPainter p, int f, float t)
        {
            int slot = BaseSlot(f);
            if (slot < 0) return;
            float fade = 1f - PxMath.Seg(t, 3.12f, 3.44f);
            if (fade <= 0.004f) return;
            PxFrameBook bk = BaseBook();
            if (bk == null || !bk.Ready) return;
            if (slot > bk.Count - 1) slot = bk.Count - 1;
            bk.BlitIndexed(p, slot, 0f, 0f, 0f, 0f, 1f, 1f, Pal, fade);
        }

        /// <summary>
        /// ②→③ 命中：环锋扫到最大圈的白热闪 + 双层环状冲击环 + 径向甩火星。
        /// </summary>
        private void DrawHit(PxPainter p, float t)
        {
            if (t < BlastAt) return;

            // 命中白热闪（白热芯 + 扁外晕）
            float wk = (t - BlastAt) / 0.30f;
            if (wk > 0f && wk < 1f)
            {
                float wg = 0.58f + 0.32f * PxMath.OutCubic(wk);
                PxProc.WhiteCore(p, 0.03f + 0.13f * wk, 240f, 206f,
                                 wg * 0.50f, wg * 0.30f,
                                 0.97f * (1f - PxMath.Seg(wk, 0.55f, 1f)), Pal);
            }

            // 双层环状冲击环：自环锋向外再掠一圈（贴地扁椭圆）
            for (int i = 0; i < 2; i++)
            {
                float kk = (t - BlastAt - i * 0.07f) / 0.52f;
                if (kk <= 0f || kk >= 1f) continue;
                float sx = 1.70f + 0.55f * PxMath.OutCubic(kk);
                float sy = sx * 0.63f;
                PxProc.ShockRing(p, 0.5f, 240f, 208f + i * 3f, sx, sy,
                                 0.95f * (1f - PxMath.Seg(kk, 0.42f, 1f)), i == 0 ? Pal : PalGround);
            }

            // 径向外溅火星
            for (int i = 0; i < 22; i++)
            {
                float sa = PxMath.Fract(i * 0.6180339f + 0.07f);
                float sd = PxMath.Fract(i * 0.381966f + 0.31f);
                float born = BlastAt + 0.10f * sd;
                float age = (t - born) / 0.50f;
                if (age <= 0f || age >= 1f) continue;
                float ang = sa * 6.2831853f;
                float reach = 1.0f + 0.36f * sd * PxMath.OutCubic(age);
                float px = 240f + (float)Math.Cos(ang) * 226f * reach;
                float py = 208f + (float)Math.Sin(ang) * 58f * reach - 18f * age;
                PxProc.EmberGrain(p, sa * 4.7f + 0.1f, px, py,
                                  0.28f + 0.16f * sd, 0.28f + 0.16f * sd,
                                  0.92f * (1f - age), PalEmber);
            }
        }

        /// <summary>
        /// 专属关键帧三张（kf_zhuohuan 索引帧书，按本条色板现查现上色）：
        ///   起手火苗（起势）/ 环锋灼痕（命中～收束压在环上）/ 余烬弧（余韵残环）。
        /// </summary>
        private void DrawKeyframes(PxPainter p, int f, float t)
        {
            PxFrameBook kf = KfBook();
            if (kf == null || !kf.Ready) return;

            // ① 起手火苗：脚下炭火苗由小到大亮起，主体火环到来前压暗收掉
            if (t < 0.52f)
            {
                float a = PxMath.Smooth(0.02f, 0.14f, t) * (1f - PxMath.Seg(t, 0.28f, 0.43f));
                if (a > 0.01f)
                {
                    float sc = 0.52f + 0.28f * PxMath.OutQuad(PxMath.Seg(t, 0f, 0.46f));
                    kf.BlitIndexed(p, KfStart, 234f, 205f, 240f, 232f, sc, sc, Pal, a);
                }
            }

            // ② 环锋灼痕：命中瞬间压上环锋烈焰（白热环 + 高扬焰舌），收束前半段渐收
            float am = PxMath.Smooth(BlastAt - 0.04f, BlastAt + 0.05f, t) * (1f - PxMath.Seg(t, 2.02f, 2.62f));
            if (am > 0.01f)
            {
                float sc = 1.56f + 0.08f * PxMath.OutCubic(PxMath.Seg(t, BlastAt, BlastAt + 0.45f));
                kf.BlitIndexed(p, KfMark, 243.5f, 190f, 240f, 210f, sc, sc, Pal, am);
            }

            // ③ 余烬弧：环散成断续余烬弧圈，贴地渐灭
            if (t >= 2.70f)
            {
                float ae = PxMath.Smooth(2.70f, 2.95f, t) * (1f - PxMath.Seg(t, 3.70f, 3.90f));
                if (ae > 0.01f)
                {
                    float sc = 0.92f + 0.06f * PxMath.Seg(t, 2.70f, 3.90f);
                    kf.BlitIndexed(p, KfEmber, 251f, 200f, 240f, 204f, sc, sc, Pal, ae);
                }
            }
        }

        /// <summary>④ 余韵：环上余烬上升飘散 + 沿环薄烟（关键帧余烬弧 + 地面余烬配合收尾）。</summary>
        private void DrawAfter(PxPainter p, float t)
        {
            if (t < 2.55f) return;

            // 薄烟：收束后半段从焦环上浮起几团暗烟
            for (int i = 0; i < 5; i++)
            {
                float born = 2.55f + 0.19f * i;
                float age = (t - born) / 0.62f;
                if (age <= 0f || age >= 1f) continue;
                float ang = i * 1.26f + 0.5f;
                float x = 240f + (float)Math.Cos(ang) * 128f + 10f * (float)Math.Sin(age * 5f + i * 1.7f);
                float y = 202f + (float)Math.Sin(ang) * 38f - 26f * age;
                float a = 0.46f * (float)Math.Sin(Math.PI * Math.Min(1f, age * 1.03f));
                PxProc.SmokePuff(p, 0.08f + 0.55f * age, x, y,
                                 0.42f + 0.24f * age, 0.32f + 0.16f * age, a, PalSmoke);
            }

            // 上升余烬：从环带上飘起几点暖烬，贴地灭掉（最后一帧仍有零星余烬）
            for (int i = 0; i < 18; i++)
            {
                float sa = PxMath.Fract(i * 0.6180339f + 0.33f);
                float sd = PxMath.Fract(i * 0.381966f + 0.77f);
                float born = 2.62f + 0.62f * sa + 0.22f * sd;
                float age = (t - born) / (0.52f + 0.25f * sd);
                if (age <= 0f || age >= 1f) continue;
                float ang = sa * 6.2831853f + 0.4f;
                float px = 240f + (float)Math.Cos(ang) * (150f + 26f * age);
                float py = 202f + (float)Math.Sin(ang) * 34f - (12f + 34f * sd) * PxMath.OutQuad(age);
                PxProc.EmberGrain(p, sa * 6.1f + 0.7f, px, py,
                                  0.24f + 0.14f * sd, 0.24f + 0.14f * sd,
                                  0.86f * (1f - age), PalEmber);
            }
        }
    }
}