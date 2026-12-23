using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 火凤临·封柱（px-tech-huofenglin_fengzhu）兽形·火阵牢笼版（tq_huofenglin_fengzhu）。
    ///
    /// roster 定义（硬约束）：Hex / 控制技；2.6s / 30fps / 78 帧；母题 Cage#0；
    /// 「火柱自地面四柱拔起顶环合拢，把来敌困在火阵当中，热浪上下封死，一时挣不出这片火圈。」
    /// 色板（8 阶，只允许板内色，暗→亮）：
    /// #100402 #351004 #531604 #922805 #D03904 #FF4200 #FFB589 #FFE4D0。
    ///
    /// 素材复用（不建新书）：共享常驻帧书 phoenix_flight（480×270 / 90 帧 / 512 色浅有损真彩），
    /// 必须走 <c>PxFrameBook.Blit</c> 直通色通路（palette=null）；本条只取 f0–13 收翼火球段，
    /// 缩 0.34 倍悬在火阵中央作「人形火光」，合环后淡出。通用火图元走
    /// 辅层由 <c>PxProc</c> 用本条 8 阶色板程序化自绘：
    /// 粗笔触焰舌 四柱窄柱身（下/中/上三段错缝叠接 + 白芯脊柱）、冲击环 顶环/底环、
    /// 爆闪焰团 合环爆焰、白热芯 阵心白热、横向焰带 柱间热浪、火星粒 火星、
    /// 地面焦痕 柱脚焦痕、薄烟 薄烟。
    ///
    /// 造型要点（A 门返工）：四柱窄而直立（宽约 30px，x≈110/197/283/370，中间留出困住的空），
    /// 不做 4×3 同图元阵列铺贴；四柱错时 0.075s 拔起；顶环 + 贴地底环把上下封成笼；困阵段
    /// 柱身火舌各自相位腾动、柱间热浪、飞溅火星、柱脚烟，最后**逐根熄落**（外柱先熄、内柱后熄，
    /// 柱高自顶往下缩），不做四柱整体一起变淡。
    ///
    /// 四段（fxspec stageWindows）：
    ///   ① 聚火 0.00–0.40s (f0–f11) 四柱底火点向心聚拢，中央凤影收翼成火球蓄势
    ///   ② 拔柱 0.40–1.20s (f12–f35) 四柱错时自地面 OutCubic 长高，焰舌错缝叠高、白芯上冲
    ///   ③ 合环 1.20–2.00s (f36–f59) 顶环收拢压下、底环推开，阵心爆焰白热一闪（HitTime 1.35 / BlastAt 1.28）
    ///   ④ 困阵 2.00–2.60s (f60–f77) 柱身相位腾动 + 热浪火星柱脚烟，外柱先熄、内柱后熄，余烬上飘
    ///
    /// 帧号 ↔ 时刻：渲染器第 i 帧（0 基）时刻 t=(i+1)/fps；帧书第 i 帧在渲染器第 i 帧播出。
    /// </summary>
    public sealed class PxTechHuofenglinFengzhu : IPxEffect
    {
        public const int CanvasW = 480;
        public const int CanvasH = 270;
        public const float CenterX = 240f;
        public const float GroundY = 240f;
        public const float Duration = 2.6f;
        public const int Fps = 30;
        /// <summary>顶环合拢、中心火阵封死（控制结算点）。</summary>
        public const float HitTime = 1.35f;
        /// <summary>合环爆焰开始时刻（命中前 0.07s 压到峰值）。</summary>
        public const float BlastAt = 1.28f;

        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-huofenglin_fengzhu", "火凤临·封柱", CanvasW, CanvasH,
            (int)CenterX, (int)GroundY, Duration, Fps, "ground");

        public static readonly PxArchetype Archetype = PxArchetype.DomainAura;

        // 四段边界（帧号：0.40s→f12，1.20s→f36，2.00s→f60）
        private const float GatherEnd = 0.40f;
        private const float RiseEnd = 1.20f;
        private const float CloseEnd = 2.00f;
        private const int BookFrames = 90;

        // 四柱站位：左右各两柱，中间留出「困住」的空（197–283 约 86px）
        private static readonly float[] PillarX = { 110f, 197f, 283f, 370f };
        /// <summary>柱身通高（像素，自地面量起）。</summary>
        private const float PillarH = 148f;
        /// <summary>单柱拔起时长（秒）。</summary>
        private const float PillarRise = 0.62f;
        /// <summary>四柱错时间隔（秒）。</summary>
        private const float PillarStagger = 0.075f;

        /// <summary>本条 8 阶色板（roster palette 原序；索引帧按此上色）。</summary>
        private static readonly uint[] Pal =
        {
            PxColor.Hex("#100402"), PxColor.Hex("#351004"), PxColor.Hex("#531604"), PxColor.Hex("#922805"),
            PxColor.Hex("#D03904"), PxColor.Hex("#FF4200"), PxColor.Hex("#FFB589"), PxColor.Hex("#FFE4D0"),
        };

        /// <summary>色板内降阶查表：烟压暗、余烬压成暗红橙、柱身/地皮压到低阶。</summary>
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
            // 柱脚焦痕：拔柱后出现，四块连片，余韵渐冷（保留板内阶，只压透明度）
            float sc = PxMath.Seg(t, GatherEnd + 0.10f, GatherEnd + 0.30f);
            if (sc > 0f)
            {
                float cool = 1f - 0.40f * PxMath.Seg(t, CloseEnd, Duration);
                float a = 0.78f * sc * cool;
                for (int i = 0; i < 4; i++)
                {
                    PxProc.ScorchPatch(p,  0.15f + 0.22f * i, PillarX[i], GroundY - 1f,
                                     0.50f, 0.62f, a, PalGround);
                }
                PxProc.ScorchPatch(p,  0.50f, CenterX, GroundY, 0.78f, 0.70f, a * 0.85f, PalGround);
            }
            // 柱间贴地热浪（困阵段压在柱身后层）：细长焰带横在笼内，低透明度不抢柱身
            if (t > GatherEnd)
            {
                float rk = PxMath.Seg(t, GatherEnd, CloseEnd);
                float fade = 1f - PxMath.Seg(t, CloseEnd + 0.10f, Duration);
                PxProc.FlameRibbon(p,  0.5f, CenterX + 10f, GroundY - 22f,
                                 0.70f + 0.36f * rk, 0.24f, 0.40f * rk * fade, Pal);
            }
            // 地面余烬一排（合环之后出现，沿地渐冷）
            if (t > BlastAt + 0.10f)
            {
                float e = PxMath.Smooth(BlastAt + 0.10f, BlastAt + 0.40f, t) * (1f - 0.8f * PxMath.Seg(t, 2.25f, Duration));
                for (int i = 0; i < 8; i++)
                {
                    float sa = _Frac(i * 0.6180339f + 0.21f);
                    float sd = _Frac(i * 0.7548776f + 0.43f);
                    float x = 112f + 256f * sa;
                    float pulse = 0.70f + 0.30f * (float)Math.Sin(t * 7f + i * 1.9f);
                    PxProc.EmberGrain(p,  EmberU(sa * 0.8f), x, GroundY - 4f - 4f * sd,
                                     0.28f + 0.12f * sd, 0.28f + 0.12f * sd, 0.72f * e * pulse, PalEmber);
                }
            }
        }

        // ───────────────────────── 主层（Draw）─────────────────────────

        public void Draw(PxPainter p)
        {
            float t = _t;
            DrawGather(p, t);
            DrawPillars(p, t);
            DrawClose(p, t);
            DrawAfter(p, t);
        }

        /// <summary>① 聚火：中央凤影收翼火球（帧书 f0–13 缩 0.34）+ 四柱底火点向心聚拢。</summary>
        private void DrawGather(PxPainter p, float t)
        {
            if (t > RiseEnd + 0.02f) return;
            // 中央凤影：聚火/拔柱段悬在阵心，合环后淡出（起手压暗，留 T1 跃升空间）
            float fade = 1f - PxMath.Seg(t, BlastAt - 0.08f, BlastAt + 0.18f);
            if (fade > 0.004f)
            {
                PxFrameBook book = Book();
                if (book != null && book.Ready)
                {
                    int fi = (int)Math.Floor(PxMath.Seg(t, 0f, GatherEnd) * 13f);
                    if (fi < 0) fi = 0;
                    if (fi > book.Count - 1) fi = book.Count - 1;
                    book.Blit(p, fi, 0f, 0f, 154f, 158f, 0.34f, 0.34f, 0.26f * fade);
                }
            }
            // 四柱底火点：向心聚拢的小焰舌 + 火星（起手体量刻意压暗，给②拔柱留出 T1 跃升空间）
            float u = PxMath.Seg(t, 0f, GatherEnd);
            for (int i = 0; i < 4; i++)
            {
                float bx = PillarX[i];
                float by = GroundY - 4f;
                PxProc.FlameTongue(p,  0.5f, bx, by, 0.15f + 0.06f * u, 0.24f + 0.12f * u,
                                 0.20f * (0.4f + 0.6f * u), PalGround);
                float sa = _Frac(i * 0.6180339f + 0.11f);
                PxProc.EmberGrain(p,  EmberU(sa), bx + (sa - 0.5f) * 30f, by - 12f - 8f * u,
                                 0.20f, 0.20f, 0.18f * u, PalEmber);
            }
        }

        /// <summary>
        /// ②/④ 四柱窄柱身：错时拔起（OutCubic 长高）→ 合环/困阵相位腾动 → 逐根熄落。
        /// 外柱(i=0,3) 先熄、内柱(i=1,2) 后熄；熄落时柱高自顶往下缩，不做整体同淡。
        /// </summary>
        private void DrawPillars(PxPainter p, float t)
        {
            if (t < GatherEnd - 0.001f) return;
            for (int i = 0; i < PillarX.Length; i++)
            {
                float born = GatherEnd + i * PillarStagger;
                if (t < born) continue;
                // 拔起进度（OutCubic，开局带 45% 起身高，避免首帧过空压垮 T1）
                float rise = PxMath.Seg(t, born, born + PillarRise);
                float ease = 0.45f + 0.55f * PxMath.OutCubic(rise);
                // 熄落进度：外柱 2.20s 起，内柱 2.36s 起；前段保持燃烧，末段快速逐根熄落
                float extStart = CloseEnd + ((i == 0 || i == 3) ? 0.20f : 0.36f);
                float ext = PxMath.Seg(t, extStart, extStart + 0.30f);
                float remain = 1f - ext;
                // 柱身当前通高：拔起长到 PillarH，熄落自顶往下缩
                float h = PillarH * ease * remain;
                // 熄落时柱脚留一层低亮底火（不降阶，只压透明度），避免尾段全空
                float baseFloor = 0.38f * (1f - rise);
                if (h <= 2f && remain <= 0.05f) continue;

                float x = PillarX[i];
                // 相位腾动：每柱独立频率/相位，柱高与焰舌透明度 ±10% 呼吸
                float ph = i * 1.713f;
                float flick = 0.92f + 0.08f * (float)Math.Sin(t * 11f + ph);
                float bob = 3f * (float)Math.Sin(t * 9f + ph);
                // 中/上段水平错缝方向（相邻柱反向），避免叠成一面直墙
                float off = (i % 2 == 0 ? -6f : 6f);

                // 下段主焰舌（锚底中，自地面往上长；最宽最厚，柱身主体）
                float hb = 0.55f * h;
                PxProc.FlameTongue(p,  0.5f, x, GroundY + bob,
                                 0.50f, hb / 112f, (0.90f * remain + baseFloor) * flick, Pal);
                // 中段叠焰舌（随柱高抬升，错缝偏出）
                float hm = 0.40f * h;
                PxProc.FlameTongue(p,  0.5f, x + off, GroundY - 0.55f * h + bob,
                                 0.38f, hm / 112f, 0.76f * remain, Pal);
                // 上段叠焰舌（柱顶窜出，反向偏出，随熄落先短）
                float ht = 0.30f * h;
                PxProc.FlameTongue(p,  0.5f, x - off, GroundY - 0.82f * h + bob,
                                 0.28f, ht / 112f, 0.58f * remain * rise, Pal);
                // 白芯脊柱：贴柱身中线的细亮核，撑起「直立火柱」的轮廓
                float hs = 0.52f * h;
                PxProc.WhiteCore(p,  0.20f + 0.30f * rise, x, GroundY - 0.45f * h,
                                 0.10f, hs / 238f, 0.28f * remain * rise, Pal);
                // 柱顶窜出的火星（拔柱/合环段；困阵熄落后不再冒新火星）
                if (t < CloseEnd + 0.10f)
                {
                    float sa = _Frac(i * 0.37f + 0.13f);
                    float py = GroundY - h - 6f - 18f * sa * rise;
                    PxProc.EmberGrain(p,  EmberU(sa), x + (sa - 0.5f) * 26f, py,
                                     0.22f + 0.10f * sa, 0.22f + 0.10f * sa, 0.55f * rise, PalEmber);
                }
            }
        }

        /// <summary>③ 合环：顶环收拢压下 + 贴地底环推开 + 阵心爆焰/白热星。</summary>
        private void DrawClose(PxPainter p, float t)
        {
            if (t < BlastAt - 0.10f) return;
            // 顶环：自宽向柱距收拢（冲击环 压扁成横环，压在柱顶一线），上下封死的「顶笼」
            float rk = PxMath.Seg(t, BlastAt - 0.10f, BlastAt + 0.30f);
            if (rk > 0f && rk < 1f)
            {
                float rx = 1.05f - 0.28f * PxMath.OutCubic(rk);
                PxProc.ShockRing(p,  0.5f, CenterX, 96f, rx, 0.40f,
                                 0.80f * (1f - PxMath.Seg(rk, 0.55f, 1f)), Pal);
            }
            // 贴地底环两圈（自阵心推开，压在柱脚一线），上下封死的「底笼」
            for (int i = 0; i < 2; i++)
            {
                float kk = (t - BlastAt - i * 0.10f) / 0.50f;
                if (kk <= 0f || kk >= 1f) continue;
                float rx = 0.50f + 1.30f * PxMath.OutCubic(kk);
                PxProc.ShockRing(p,  0.5f, CenterX, GroundY - 4f + i * 3f, rx, rx * 0.52f,
                                 0.84f * (1f - PxMath.Seg(kk, 0.45f, 1f)), i == 0 ? Pal : PalGround);
            }
            // 命中爆焰：阵心圆火球炸开，主团 + 偏上副团叠厚
            float bk = (t - BlastAt) / 0.26f;
            if (bk > 0f && bk < 1f)
            {
                float bg = 0.96f + 0.28f * PxMath.OutCubic(bk);
                PxProc.BlastBurst(p,  PxMath.Seg(bk, 0f, 0.5f), CenterX, 150f,
                                 bg, bg, 1f * (1f - PxMath.Seg(bk, 0.55f, 1f)), Pal);
                PxProc.BlastBurst(p,  PxMath.Seg(bk + 0.16f, 0f, 0.5f), CenterX, 172f,
                                 bg * 0.74f, bg * 0.74f, 0.78f * (1f - PxMath.Seg(bk, 0.50f, 1f)), PalGround);
            }
            // 中心白热闪：短促炸亮
            float wk = (t - BlastAt) / 0.18f;
            if (wk > 0f && wk < 1f)
            {
                float wg = 0.80f + 0.28f * PxMath.OutCubic(wk);
                PxProc.WhiteCore(p,  0.03f + 0.19f * wk, CenterX, 142f, wg, wg * 0.92f, 1f, Pal);
                PxProc.WhiteCore(p,  0.10f + 0.22f * wk, CenterX, 136f, wg * 1.70f, wg * 1.40f,
                                 0.78f * (1f - PxMath.Seg(wk, 0.55f, 1f)), Pal);
            }
        }

        /// <summary>④ 困阵余韵：薄烟自柱间升起、余烬上飘（柱身腾动/熄落由 DrawPillars 维持）。</summary>
        private void DrawAfter(PxPainter p, float t)
        {
            if (t < CloseEnd - 0.30f) return;
            {
                float bu = PxMath.Seg(t, CloseEnd - 0.30f, Duration);
                PxMixedDraw.TailBed(p, CenterX, GroundY - 60f, GroundY, bu, 1f - 0.22f * bu, Pal, PalSmoke);
            }
            if (t < CloseEnd) return;
            for (int i = 0; i < 3; i++)
            {
                float born = CloseEnd + 0.14f * i;
                float age = (t - born) / 0.78f;
                if (age <= 0f || age >= 1f) continue;
                float k2 = PxMath.Seg(age, 0f, 0.70f);
                float x = CenterX + (i - 1f) * 60f + 12f * (float)Math.Sin(age * 5f + i * 1.7f);
                float y = GroundY - 30f - 24f * age - 6f * i;
                float a = 0.52f * (float)Math.Sin(Math.PI * Math.Min(1f, age * 1.04f));
                PxProc.SmokePuff(p,  0.08f + 0.55f * k2, x, y, 0.38f + 0.22f * age, 0.26f + 0.16f * age, a, PalSmoke);
            }
            for (int i = 0; i < 10; i++)
            {
                float sa = _Frac(i * 0.6180339f + 0.33f);
                float sd = _Frac(i * 0.381966f + 0.77f);
                float born = CloseEnd - 0.06f + 0.55f * sa;
                float age = (t - born) / 0.66f;
                if (age <= 0f || age >= 1f) continue;
                float px = CenterX - 130f + 260f * sa + 22f * (sa - 0.5f) * age;
                float py = GroundY - 20f - (30f + 44f * sd) * PxMath.OutQuad(age);
                PxProc.EmberGrain(p,  EmberU(sa), px, py, 0.26f + 0.16f * sd, 0.26f + 0.16f * sd,
                                 0.92f * (1f - age), PalEmber);
            }
        }
    }
}
