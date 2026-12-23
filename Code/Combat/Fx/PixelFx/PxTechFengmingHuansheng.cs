using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 凤鸣·环声（tq_fengming_huansheng）：sprite_115「凤鸣」特征技（Hex / Roar）。
    ///
    /// roster 硬约束：2.8s / 30fps / 84 帧，锚点 Target。
    /// phenomenon：一声凤鸣环形荡开，声不震耳，周围人的勇气像被火舔过一样瘪下去，抬手都慢了一线。
    /// 色板（8 阶暗→亮，只允许板内色）：#100402 #351508 #53200A #923811 #D05518 #FF6C1E #FFB985 #FFDEC3。
    ///
    /// 母题是「声」：一圈圈同心震环错相荡开（冲击环 多层扩散），音波弧（旋转弧光）随环旋出，
    /// 凤影一掠衬后（phoenix_flight f14–f58 半透明直通色）；胸口白热心核（白热芯）节律胀缩，
    /// 命中白热核闪爆（白热芯 主核 + 外晕 + 广同心环）兜住体量，余烬随环外散、薄烟升起。
    /// 复用共享帧书 phoenix_flight（480×270 / 90 帧 / 512 色真彩·直通色）；不新建 .pxb、不增常驻内存。
    ///
    /// 四段（fxspec stageWindows）：
    ///   ① 蓄鸣 0–0.42s    亮心聚音，火星向心收拢，小音环一跳（刻意压暗，供 T1 跃升）
    ///   ② 环荡 0.42–1.50s 多层错相震环一圈圈向外荡开，音弧旋出，凤影一掠，火星随环外散
    ///   ③ 压胆 1.50–1.95s 环势压到最广，白热心核白热最盛，一记暖爆兜住（HitTime 1.55 / BlastAt 1.47）
    ///   ④ 余韵 1.95–2.80s 环声渐散，薄烟与飘散余烬
    /// </summary>
    public sealed class PxTechFengmingHuansheng : IPxEffect
    {
        public const int CanvasW = 480;
        public const int CanvasH = 270;
        public const float Cx = 240f;
        public const float Cy = 166f;
        public const float GroundY = 238f;
        public const float Duration = 2.8f;
        public const int Fps = 30;
        /// <summary>环声压下、怯意结算（伤害 / 减益结算点）。</summary>
        public const float HitTime = 1.55f;
        /// <summary>环势压到最广的起爆时刻（命中前 0.08s）。</summary>
        public const float BlastAt = 1.47f;

        private const float WindEnd = 0.42f;
        private const float BodyStart = 0.45f;
        private const float WaveEnd = 1.50f;
        private const float PressEnd = 1.95f;
        private const int BookFrames = 90;

        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-fengming_huansheng", "凤鸣·环声", CanvasW, CanvasH,
            (int)Cx, (int)GroundY, Duration, Fps, "ground");

        public static readonly PxArchetype Archetype = PxArchetype.DomainAura;

        /// <summary>本条 8 阶色板（roster palette 原序；索引帧按此上色）。</summary>
        private static readonly uint[] Pal =
        {
            PxColor.Hex("#100402"), PxColor.Hex("#351508"), PxColor.Hex("#53200A"), PxColor.Hex("#923811"),
            PxColor.Hex("#D05518"), PxColor.Hex("#FF6C1E"), PxColor.Hex("#FFB985"), PxColor.Hex("#FFDEC3"),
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

            // 贴地焦痕：起爆后留下，随余韵渐冷
            if (t > BlastAt)
            {
                float sc = PxMath.Seg(t, BlastAt, BlastAt + 0.18f);
                float cool = 1f - 0.45f * PxMath.Seg(t, BlastAt + 0.50f, Duration);
                PxProc.ScorchPatch(p,  0.15f, Cx, GroundY, 0.86f, 0.78f, 0.80f * sc * cool, PalGround);
            }

            // 地面余烬一排（起爆后出现，沿地渐冷）
            if (t > HitTime + 0.12f)
            {
                float e = PxMath.Smooth(HitTime + 0.12f, HitTime + 0.40f, t)
                          * (1f - 0.80f * PxMath.Seg(t, 2.30f, Duration));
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
            if (t > PressEnd)
            {
                for (int i = 0; i < 2; i++)
                {
                    float born = PressEnd + 0.12f * i;
                    float age = (t - born) / 0.62f;
                    if (age <= 0f || age >= 1f) continue;
                    float x = Cx + (i - 0.5f) * 44f + 10f * (float)Math.Sin(age * 5f + i);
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
            DrawWave(p, t);
            DrawPress(p, t);
            DrawAfter(p, t);
        }

        /// <summary>① 蓄鸣：火星向心收拢 + 亮心一跳 + 小音环（刻意压暗，供 T1 跃升）。</summary>
        private void DrawWindup(PxPainter p, float t)
        {
            if (t > BodyStart + 0.02f) return;
            float a = 1f - PxMath.Seg(t, 0.30f, BodyStart);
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

        /// <summary>凤影：整段只贴一本 phoenix_flight（单槽解码），环荡段 f14–f46 展翼，压胆段 f46–f58 下压渐隐。</summary>
        private void DrawPhoenix(PxPainter p, float t)
        {
            if (t < BodyStart || t > PressEnd + 0.28f) return;
            PxFrameBook book = Book();
            if (book == null || !book.Ready) return;

            int fi;
            float s, alpha;
            if (t <= WaveEnd)
            {
                float bu = PxMath.Seg(t, BodyStart, WaveEnd);
                fi = 16 + (int)Math.Round(30f * bu);
                s = 0.80f;
                alpha = 0.78f;
            }
            else
            {
                float cu = PxMath.Seg(t, WaveEnd, PressEnd + 0.28f);
                fi = 46 + (int)Math.Round(12f * cu);
                s = 0.82f;
                alpha = 0.58f * (1f - cu);
            }
            if (fi > book.Count - 1) fi = book.Count - 1;
            book.Blit(p, fi, 0f, 0f, Cx - 240f * s, 135f - 135f * s, s, s, alpha);
        }

        /// <summary>② 环荡：五道错相震环向外扩散 + 音弧旋开 + 火星随环外散 + 脉心渐亮。</summary>
        private void DrawWave(PxPainter p, float t)
        {
            if (t < BodyStart || t > WaveEnd + 0.03f) return;
            float wu = PxMath.Seg(t, BodyStart, WaveEnd);

            // 三道错相大同心声环层层外荡（画幅级、亮阶、alpha 0.82）
            for (int i = 0; i < 3; i++)
            {
                float kk = (t - BodyStart - i * 0.18f) / 0.85f;
                if (kk <= 0f || kk >= 1f) continue;
                float rx = 1.70f + 0.50f * PxMath.OutCubic(kk);
                PxProc.ShockRing(p,  0.5f, Cx, Cy, rx, rx * 0.52f,
                                 0.82f * (1f - PxMath.Seg(kk, 0.45f, 1f)), Pal);
            }

            // 火星随环向外散
            for (int i = 0; i < 4; i++)
            {
                float sa = _Frac(i * 0.6180339f + 0.31f);
                float sd = _Frac(i * 0.381966f + 0.71f);
                float born = BodyStart + 0.50f * sa;
                float age = (t - born) / 0.62f;
                if (age <= 0f || age >= 1f) continue;
                float ang = sa * 6.2831853f;
                float reach = (26f + 70f * sd) * PxMath.OutCubic(age);
                float px = Cx + (float)Math.Cos(ang) * reach * 1.20f;
                float py = Cy + (float)Math.Sin(ang) * reach * 0.66f;
                PxProc.EmberGrain(p,  EmberU(sa), px, py,
                                 0.28f + 0.18f * sd, 0.28f + 0.18f * sd, 0.80f * (1f - age), PalEmber);
            }

            // 脉心渐亮
            float beat = 0.5f + 0.5f * (float)Math.Sin(t * 12f);
            float ws = 0.24f + 0.16f * wu + 0.05f * beat;
            PxProc.WhiteCore(p,  0.08f + 0.12f * wu, Cx, Cy - 2f,
                             ws, ws, 0.80f * (0.75f + 0.25f * beat), Pal);
        }

        /// <summary>③ 压胆：白热核闪爆 + 广同心环压到最外 + 外溅火星（不铺大块爆焰）。</summary>
        private void DrawPress(PxPainter p, float t)
        {
            if (t < WaveEnd - 0.02f || t > PressEnd + 0.03f) return;
            float pu = PxMath.Seg(t, WaveEnd, PressEnd);

            // 白热闪一记：主白热核 + 软一圈外晕
            float wk = (t - BlastAt) / 0.17f;
            if (wk > 0f && wk < 1f)
            {
                float wg = 0.70f + 0.34f * PxMath.OutCubic(wk);
                PxProc.WhiteCore(p,  0.03f + 0.19f * wk, Cx, Cy - 2f,
                                 wg, wg * 0.92f, 1f, Pal);
                PxProc.WhiteCore(p,  0.10f + 0.22f * wk, Cx, Cy - 6f,
                                 wg * 1.75f, wg * 1.35f, 0.72f * (1f - PxMath.Seg(wk, 0.55f, 1f)), Pal);
            }

            // 一圈错相广环压到最外（亮阶、alpha 0.82）
            {
                float kk = (t - WaveEnd) / 0.44f;
                if (kk > 0f && kk < 1f)
                {
                    float rx = 1.80f + 0.40f * PxMath.OutCubic(kk);
                    PxProc.ShockRing(p,  0.5f, Cx, Cy, rx, rx * 0.52f,
                                     0.82f * (1f - PxMath.Seg(kk, 0.50f, 1f)), Pal);
                }
            }

            // 侧火舌托起环势
            for (int i = 0; i < 1; i++)
            {
                float dir = i == 0 ? -1f : 1f;
                PxProc.FlameTongue(p,  0.3f, Cx + dir * 88f, Cy + 26f,
                                 0.58f, 0.66f, 0.58f * (1f - 0.25f * pu), Pal);
            }

            // 胸口白热心核节律胀缩
            float beat = 0.5f + 0.5f * (float)Math.Sin(t * 14f);
            float ws = 0.54f + 0.08f * pu + 0.06f * beat;
            PxProc.WhiteCore(p,  0.06f + 0.12f * pu, Cx, Cy - 2f,
                             ws, ws, 0.98f * (0.80f + 0.20f * beat), Pal);

            // 外溅火星
            for (int i = 0; i < 4; i++)
            {
                float sa = _Frac(i * 0.6180339f + 0.07f);
                float sd = _Frac(i * 0.381966f + 0.31f);
                float born = BlastAt + 0.26f * sd;
                float age = (t - born) / 0.52f;
                if (age <= 0f || age >= 1f) continue;
                float dir = sa < 0.5f ? -1f : 1f;
                float reach = 80f + 90f * sd;
                float px = Cx + dir * PxMath.OutCubic(age) * reach;
                float py = Cy - (8f + 38f * sd) * PxMath.OutQuad(age);
                PxProc.EmberGrain(p,  EmberU(sa), px, py,
                                 0.28f + 0.20f * sd, 0.28f + 0.20f * sd, 0.86f * (1f - age), PalEmber);
            }
        }

        /// <summary>④ 余韵：飘散余烬。</summary>
        private void DrawAfter(PxPainter p, float t)
        {
            if (t < PressEnd) return;

            for (int i = 0; i < 3; i++)
            {
                float sa = _Frac(i * 0.6180339f + 0.33f);
                float sd = _Frac(i * 0.381966f + 0.77f);
                float born = PressEnd + 0.30f * sa;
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
