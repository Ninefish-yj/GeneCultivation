using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 凤鸣·弦缠（tq_fengming_xianchan）：sprite_115「凤鸣」控制技（Hex / Chain）。
    ///
    /// roster 硬约束：2.3s / 30fps / 69 帧，锚点 Target。
    /// phenomenon：弦音般的热线蛇形绕上对方周身，一声接一声缠紧，人被鸣音扣住心神，一时怔住动作迟滞。
    /// 色板（8 阶暗→亮，只允许板内色）：#100402 #351205 #531A05 #922F07 #D04508 #FF5406 #FFAE7B #FFD9BE。
    ///
    /// 母题是「声」：以同心音环 / 音波弧 + 凤影一掠为形；弦缠 = 多道细弦（横向焰带 / 拖尾厚焰）
    /// 交错缠住目标周身，冲击环 逐道收紧，胸口白热心核（白热芯）节律胀缩，旋转弧光 旋出音波弧。
    /// 复用共享帧书 phoenix_flight（480×270 / 90 帧 / 512 色浅有损真彩·直通色），取 f14–f58 段
    /// 缩到 0.80–0.88 倍作凤影；不新建 .pxb、不增常驻内存。
    ///
    /// 四段（fxspec stageWindows）：
    ///   ① 起手 0–0.42s    鸣音聚弦：细弦端点 / 火星自四周向胸口收拢，亮心一跳
    ///   ② 缠紧 0.42–1.50s 多道热线蛇形交错绕上周身，凤影自身侧一掠（phoenix f14–f46）
    ///   ③ 勒扣 1.50–1.95s 弦焰收紧勒住，音环向心压成白热，光核节律胀缩（HitTime 1.55 / BlastAt 1.47）
    ///   ④ 余韵 1.95–2.30s 弦焰渐暗，余烬与薄烟散开
    /// </summary>
    public sealed class PxTechFengmingXianchan : IPxEffect
    {
        public const int CanvasW = 480;
        public const int CanvasH = 270;
        public const float Cx = 240f;
        public const float Cy = 166f;
        public const float GroundY = 238f;
        public const float Duration = 2.3f;
        public const int Fps = 30;
        /// <summary>缠紧勒扣、心神被扣住（伤害 / 控制结算点）。</summary>
        public const float HitTime = 1.55f;
        /// <summary>音环向心压白热的起爆时刻（命中前 0.08s 压到峰值）。</summary>
        public const float BlastAt = 1.47f;

        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-fengming_xianchan", "凤鸣·弦缠", CanvasW, CanvasH,
            (int)Cx, (int)GroundY, Duration, Fps, "ground");

        public static readonly PxArchetype Archetype = PxArchetype.DomainAura;

        private const float WindEnd = 0.42f;    // ① 起手 0–0.42s
        private const float BodyStart = 0.45f;   // ② 主体（凤影/缠弦）自 f13 起成形（T1 跃升边界）
        private const float BindEnd = 1.50f;     // ② 缠紧 0.44–1.50s
        private const float ClampEnd = 1.95f;   // ③ 勒扣 1.50–1.95s（④ 余韵 1.95–2.30s）
        private const int BookFrames = 90;

        /// <summary>本条 8 阶色板（roster palette 原序；索引帧按此上色）。</summary>
        private static readonly uint[] Pal =
        {
            PxColor.Hex("#100402"), PxColor.Hex("#351205"), PxColor.Hex("#531A05"), PxColor.Hex("#922F07"),
            PxColor.Hex("#D04508"), PxColor.Hex("#FF5406"), PxColor.Hex("#FFAE7B"), PxColor.Hex("#FFD9BE"),
        };

        /// <summary>色板内降阶查表：索引 i → Pal[map[i]]（烟 / 余烬 / 地皮压暗）。</summary>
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

        // 真彩（RGBA4444）整段帧书：颜色已烘进帧里，走 PxFrameBook.Blit 直通色通路（palette=null）。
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

        /// <summary>火星粒 第 6 帧是竖白条（放大像白块），火星 / 余烬一律绕开：0..1 → 0,1,2,3,4,5,7,8。</summary>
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

            // 贴地焦痕：勒扣后留下，随余韵渐冷
            if (t > BlastAt)
            {
                float sc = PxMath.Seg(t, BlastAt, BlastAt + 0.18f);
                float cool = 1f - 0.45f * PxMath.Seg(t, BlastAt + 0.50f, Duration);
                float a = 0.80f * sc * cool;
                PxProc.ScorchPatch(p,  0.15f, Cx, GroundY, 0.86f, 0.78f, a, PalGround);
            }

            // 地面余烬一排（勒扣后出现，沿地渐冷）
            if (t > BlastAt + 0.12f)
            {
                float e = PxMath.Smooth(BlastAt + 0.12f, BlastAt + 0.40f, t)
                          * (1f - 0.80f * PxMath.Seg(t, 2.10f, Duration));
                for (int i = 0; i < 4; i++)
                {
                    float sa = _Frac(i * 0.6180339f + 0.23f);
                    float sd = _Frac(i * 0.7548776f + 0.41f);
                    float x = Cx - 100f + 200f * sa;
                    float pulse = 0.70f + 0.30f * (float)Math.Sin(t * 7f + i * 1.9f);
                    PxProc.EmberGrain(p,  EmberU(sa * 0.8f), x, GroundY - 4f - 4f * sd,
                                     0.30f + 0.12f * sd, 0.30f + 0.12f * sd, 0.74f * e * pulse, PalEmber);
                }
            }

            // 余韵薄烟自地升起
            if (t > ClampEnd)
            {
                for (int i = 0; i < 1; i++)
                {
                    float born = ClampEnd + 0.12f * i;
                    float age = (t - born) / 0.62f;
                    if (age <= 0f || age >= 1f) continue;
                    float x = Cx + (i - 1f) * 44f + 10f * (float)Math.Sin(age * 5f + i);
                    float y = GroundY - 12f - 20f * age - 5f * i;
                    float a = 0.52f * (float)Math.Sin(Math.PI * Math.Min(1f, age * 1.04f));
                    PxProc.SmokePuff(p,  0.08f + 0.50f * age, x, y,
                                     0.38f + 0.22f * age, 0.26f + 0.16f * age, a, PalSmoke);
                }
            }
        }

        // ───────────────────────── 主层（Draw）─────────────────────────

        public void Draw(PxPainter p)
        {
            float t = _t;
            DrawWindup(p, t);
            DrawPhoenix(p, t);
            DrawBind(p, t);
            DrawClamp(p, t);
            DrawAfter(p, t);
        }

        /// <summary>① 起手：火星 / 细弦端点向心收拢 + 亮心一跳 + 小音环（刻意压暗，供 T1 主体跃升）。</summary>
        private void DrawWindup(PxPainter p, float t)
        {
            if (t > BodyStart + 0.02f) return;
            float a = 1f - PxMath.Seg(t, 0.34f, BodyStart);
            if (a <= 0.003f) return;
            float u = PxMath.Seg(t, 0f, 0.38f);

            for (int i = 0; i < 4; i++)
            {
                float sa = _Frac(i * 0.6180339f + 0.17f);
                float sd = _Frac(i * 0.381966f + 0.53f);
                float ang = sa * 6.2831853f;
                float r = 26f + 52f * sd * (1f - PxMath.OutQuad(u));
                float px = Cx + (float)Math.Cos(ang) * r * 1.25f;
                float py = Cy + (float)Math.Sin(ang) * r * 0.66f;
                float tw = 0.72f + 0.28f * (float)Math.Sin(t * 26f + i * 2.3f);
                PxProc.EmberGrain(p,  EmberU(sa), px, py,
                                 0.28f + 0.16f * sd, 0.28f + 0.16f * sd, (0.18f + 0.26f * u) * tw * a, PalEmber);
            }

            float beat = 0.5f + 0.5f * (float)Math.Sin(t * 18f);
            float wa = PxMath.Seg(t, 0f, 0.16f) * a;
            float ws = 0.16f + 0.12f * u + 0.04f * beat;
            PxProc.WhiteCore(p,  0.08f + 0.10f * u, Cx, Cy - 2f,
                             ws, ws, 0.38f * wa * (0.85f + 0.15f * beat), Pal);
            PxProc.ShockRing(p,  0.5f, Cx, Cy, 0.30f + 0.22f * u, 0.30f + 0.14f * u, 0.26f * wa, PalGround);
        }

        /// <summary>凤影：整段只贴一本 phoenix_flight（单槽解码），缠紧段 f14–f46 展翼，勒扣前段 f46–f58 下压渐隐。</summary>
        private void DrawPhoenix(PxPainter p, float t)
        {
            if (t < BodyStart || t > BindEnd + 0.28f) return;
            PxFrameBook book = Book();
            if (book == null || !book.Ready) return;

            int fi;
            float s, alpha;
            if (t <= BindEnd)
            {
                float bu = PxMath.Seg(t, BodyStart, BindEnd);
                fi = 14 + (int)Math.Round(32f * bu);
                s = 0.92f;
                alpha = 0.92f;
            }
            else
            {
                float cu = PxMath.Seg(t, BindEnd, BindEnd + 0.28f);
                fi = 46 + (int)Math.Round(12f * cu);
                s = 0.88f;
                alpha = 0.60f * (1f - cu);
            }
            if (fi > book.Count - 1) fi = book.Count - 1;
            book.Blit(p, fi, 0f, 0f, Cx - 240f * s, 135f - 135f * s, s, s, alpha);
        }

        /// <summary>② 缠紧：两道明亮缠弦交叉缠住凤影 + 外层错相音环扩散。</summary>
        private void DrawBind(PxPainter p, float t)
        {
            if (t < BodyStart || t > BindEnd + 0.03f) return;
            float bu = PxMath.Seg(t, BodyStart, BindEnd);

            // 两道缠弦：横向焰带 / 拖尾厚焰 交替，明亮横斜交叉绕 torso 错相蛇动
            for (int i = 0; i < 2; i++)
            {
                float sa = _Frac(i * 0.6180339f + 0.11f);
                float off = (i - 0.5f) * 30f;
                float phase = t * 6.2831853f * (0.8f + 0.2f * sa) + i * 1.7f;
                float y = Cy + off + (float)Math.Sin(phase) * 3.0f;
                float sx = 0.82f + 0.26f * bu;
                float sy = 0.30f + 0.06f * sa;
                float alpha = 0.86f * (0.72f + 0.28f * (float)Math.Sin(phase * 0.5f))
                               * (1f - 0.22f * PxMath.Seg(t, BindEnd - 0.20f, BindEnd));
                if (i % 2 == 0)
                    PxProc.FlameRibbon(p,  0.5f, Cx + 152f * sx, y, sx, sy, alpha, Pal);
                else
                    PxProc.StreakTail(p,  0.5f, Cx + 102f * sx, y, sx, sy, alpha * 0.92f, Pal);
            }

            // 外层错相音环扩散（亮阶、alpha 0.85）
            for (int i = 0; i < 1; i++)
            {
                float kk = (t - BodyStart - i * 0.14f) / 0.70f;
                if (kk <= 0f || kk >= 1f) continue;
                float rx = 0.55f + 1.20f * PxMath.OutCubic(kk);
                PxProc.ShockRing(p,  0.5f, Cx, Cy, rx, rx * 0.52f,
                                 0.85f * (1f - PxMath.Seg(kk, 0.45f, 1f)), Pal);
            }
        }

        /// <summary>③ 勒扣：白热核闪爆 + 亮音环 + 白热外晕，缠弦勒紧（不铺大块爆焰）。</summary>
        private void DrawClamp(PxPainter p, float t)
        {
            if (t < BindEnd - 0.02f || t > ClampEnd + 0.03f) return;
            float cu = PxMath.Seg(t, BindEnd, ClampEnd);

            // 白热闪一记：主白热核 + 软一圈外晕（命中帧兜住火体提亮覆盖）
            float wk = (t - BlastAt) / 0.17f;
            if (wk > 0f && wk < 1f)
            {
                float wg = 0.74f + 0.34f * PxMath.OutCubic(wk);
                PxProc.WhiteCore(p,  0.03f + 0.19f * wk, Cx, Cy - 2f,
                                 wg, wg * 0.92f, 1f, Pal);
                PxProc.WhiteCore(p,  0.10f + 0.22f * wk, Cx, Cy - 6f,
                                 wg * 1.75f, wg * 1.35f, 0.72f * (1f - PxMath.Seg(wk, 0.55f, 1f)), Pal);
            }

            // 贴地暖焰带左右推开铺底（命中帧补覆盖，手绘焰带非几何块）
            float rk = (t - BlastAt) / 0.30f;
            if (rk > 0f && rk < 1f)
            {
                PxProc.FlameRibbon(p,  0.5f, 474f, GroundY - 5f,
                                 0.70f + 0.80f * PxMath.OutCubic(rk), 0.26f + 0.20f * PxMath.OutCubic(rk),
                                 0.80f * (1f - PxMath.Seg(rk, 0.40f, 1f)), Pal);
            }

            // 亮音环一圈向心压收（亮阶、alpha 0.85）
            for (int i = 0; i < 2; i++)
            {
                float kk = (t - BindEnd - i * 0.10f) / 0.42f;
                if (kk <= 0f || kk >= 1f) continue;
                float rx = 1.05f - 0.28f * PxMath.OutCubic(kk) - i * 0.12f;
                PxProc.ShockRing(p,  0.5f, Cx, Cy, rx, rx * 0.52f,
                                 0.85f * (1f - PxMath.Seg(kk, 0.50f, 1f)), Pal);
            }

            // 胸口白热心核节律胀缩
            float beat = 0.5f + 0.5f * (float)Math.Sin(t * 14f);
            float ws = 0.50f + 0.08f * cu + 0.06f * beat;
            PxProc.WhiteCore(p,  0.06f + 0.12f * cu, Cx, Cy - 2f,
                             ws, ws, 0.95f * (0.80f + 0.20f * beat), Pal);

            // 缠弦勒紧（明亮压向胸口）
            for (int i = 0; i < 2; i++)
            {
                float sa = _Frac(i * 0.6180339f + 0.11f);
                float off = (i - 0.5f) * 28f;
                float phase = t * 6.2831853f * (0.9f + 0.2f * sa) + i * 1.7f;
                float y = Cy + off + (float)Math.Sin(phase) * 2f;
                float sx = 0.72f + 0.16f * cu;
                float alpha = 0.80f * (1f - 0.32f * cu);
                if (i % 2 == 0)
                    PxProc.FlameRibbon(p,  0.5f, Cx + 152f * sx, y, sx, 0.20f, alpha, Pal);
                else
                    PxProc.StreakTail(p,  0.5f, Cx + 102f * sx, y, sx, 0.20f, alpha * 0.92f, Pal);
            }
        }

        /// <summary>④ 余韵：残弦压暗 + 飘散余烬。</summary>
        private void DrawAfter(PxPainter p, float t)
        {
            if (t < ClampEnd) return;
            float au = PxMath.Seg(t, ClampEnd, Duration);

            for (int i = 0; i < 2; i++)
            {
                float y = Cy + (i - 0.5f) * 28f;
                const float sx = 0.58f;
                PxProc.FlameRibbon(p,  0.5f, Cx + 152f * sx, y, sx, 0.16f, 0.22f * (1f - au), PalGround);
            }

            for (int i = 0; i < 4; i++)
            {
                float sa = _Frac(i * 0.6180339f + 0.33f);
                float sd = _Frac(i * 0.381966f + 0.77f);
                float born = ClampEnd + 0.30f * sa;
                float age = (t - born) / 0.55f;
                if (age <= 0f || age >= 1f) continue;
                float px = Cx - 90f + 180f * sa + 24f * (sa - 0.5f) * age;
                float py = Cy - 10f - (24f + 36f * sd) * PxMath.OutQuad(age);
                PxProc.EmberGrain(p,  EmberU(sa), px, py,
                                 0.28f + 0.18f * sd, 0.28f + 0.18f * sd, 0.82f * (1f - age), PalEmber);
            }
        }
    }
}
