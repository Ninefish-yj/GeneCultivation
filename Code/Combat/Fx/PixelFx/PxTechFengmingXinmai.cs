using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 凤鸣·心脉（tq_fengming_xinmai）：sprite_115「凤鸣」护体技（Boon / BuffAura）。
    ///
    /// roster 硬约束：2.8s / 30fps / 84 帧，锚点 Self。
    /// phenomenon：凤鸣落处心脉随节拍轻拍，热意顺着血脉涌上来，胆气随之振起，声散之后羽翼仍在身后。
    /// 色板（8 阶暗→亮，只允许板内色）：#100402 #351407 #531E09 #92360E #D05113 #FF6616 #FFB682 #FFDCC1。
    ///
    /// 母题是「声」：胸口一点脉动光核向外扩散暖脉（白热芯 + 错相 冲击环 节律荡开），
    /// 凤影自身后展翼一振（phoenix_flight f14–f58 半透明衬后），音波弧（旋转弧光）随脉旋开。
    /// 复用共享帧书 phoenix_flight（480×270 / 90 帧 / 512 色真彩·直通色）；不新建 .pxb、不增常驻内存。
    ///
    /// 四段（fxspec stageWindows）：
    ///   ① 起手 0–0.50s    胸口光核随节拍轻拍，小环一荡一荡，火星向心收拢
    ///   ② 涌脉 0.50–1.70s 暖脉向外扩散，多层错相震环一圈圈荡开，火星沿血脉上涌
    ///   ③ 振起 1.70–2.30s 胆气振起，身后凤影展翼，光核最亮，两侧火舌托起（HitTime 1.70 / BlastAt 1.62）
    ///   ④ 余韵 2.30–2.80s 声散，羽翼余势渐隐，薄烟与飘散余烬
    /// </summary>
    public sealed class PxTechFengmingXinmai : IPxEffect
    {
        public const int CanvasW = 480;
        public const int CanvasH = 270;
        public const float Cx = 240f;
        public const float Cy = 170f;
        public const float GroundY = 238f;
        public const float Duration = 2.8f;
        public const int Fps = 30;
        /// <summary>胆气振起、护体脉势成形（增益结算点）。</summary>
        public const float HitTime = 1.70f;
        /// <summary>暖脉压到最盛的起爆时刻（命中前 0.08s）。</summary>
        public const float BlastAt = 1.62f;

        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-fengming_xinmai", "凤鸣·心脉", CanvasW, CanvasH,
            (int)Cx, (int)GroundY, Duration, Fps, "ground");

        public static readonly PxArchetype Archetype = PxArchetype.DomainAura;

        private const float WindEnd = 0.42f;
        private const float BodyStart = 0.435f; // 主体自 f13 起成形（T1 跃升边界）
        private const float SurgeEnd = 1.70f;
        private const float RiseEnd = 2.30f;
        private const int BookFrames = 90;
        private const float PhoStart = 1.20f;
        private const float PhoEnd = 2.30f;

        /// <summary>本条 8 阶色板（roster palette 原序；索引帧按此上色）。</summary>
        private static readonly uint[] Pal =
        {
            PxColor.Hex("#100402"), PxColor.Hex("#351407"), PxColor.Hex("#531E09"), PxColor.Hex("#92360E"),
            PxColor.Hex("#D05113"), PxColor.Hex("#FF6616"), PxColor.Hex("#FFB682"), PxColor.Hex("#FFDCC1"),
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

            // 余韵薄烟自地升起
            if (t > RiseEnd)
            {
                for (int i = 0; i < 1; i++)
                {
                    float born = RiseEnd + 0.10f * i;
                    float age = (t - born) / 0.62f;
                    if (age <= 0f || age >= 1f) continue;
                    float x = Cx + 10f * (float)Math.Sin(age * 5f + i);
                    float y = GroundY - 12f - 20f * age;
                    float a = 0.50f * (float)Math.Sin(Math.PI * Math.Min(1f, age * 1.04f));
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
            DrawSurge(p, t);
            DrawRise(p, t);
            DrawAfter(p, t);
        }

        /// <summary>① 起手：火星向心收拢 + 亮心轻拍 + 小环（刻意压暗，供 T1 跃升）。</summary>
        private void DrawWindup(PxPainter p, float t)
        {
            if (t > BodyStart + 0.05f) return;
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

            float beat = 0.5f + 0.5f * (float)Math.Sin(t * 16f);
            float wa = PxMath.Seg(t, 0f, 0.16f) * a;
            float ws = 0.16f + 0.12f * u + 0.04f * beat;
            PxProc.WhiteCore(p,  0.08f + 0.10f * u, Cx, Cy - 2f,
                             ws, ws, 0.38f * wa * (0.85f + 0.15f * beat), Pal);
            PxProc.ShockRing(p,  0.5f, Cx, Cy, 0.30f + 0.22f * u, 0.30f + 0.14f * u, 0.26f * wa, PalGround);
        }

        /// <summary>凤影：身后展翼一振（phoenix f14–f58 半透明衬后），余韵渐隐。</summary>
        private void DrawPhoenix(PxPainter p, float t)
        {
            if (t < PhoStart || t > RiseEnd + 0.25f) return;
            PxFrameBook book = Book();
            if (book == null || !book.Ready) return;

            float pu = PxMath.Seg(t, PhoStart, PhoEnd);
            int fi = 18 + (int)Math.Round(38f * pu);
            if (fi > book.Count - 1) fi = book.Count - 1;
            float s = 0.92f;
            float alpha = 0.92f * (1f - PxMath.Seg(t, PhoEnd, RiseEnd + 0.25f));
            book.Blit(p, fi, 0f, 0f, Cx - 240f * s, 135f - 135f * s, s, s, alpha);
        }

        /// <summary>② 涌脉：四道错相暖环荡开 + 火星上涌 + 脉心渐亮 + 音弧旋开。</summary>
        private void DrawSurge(PxPainter p, float t)
        {
            if (t < BodyStart || t > SurgeEnd + 0.03f) return;
            float su = PxMath.Seg(t, BodyStart, SurgeEnd);

            // 四道错相同心脉环一拍一拍向外荡开（亮阶、alpha 0.82）
            for (int i = 0; i < 4; i++)
            {
                float kk = (t - BodyStart - i * 0.16f) / 0.85f;
                if (kk <= 0f || kk >= 1f) continue;
                float rx = 0.62f + 1.32f * PxMath.OutCubic(kk);
                PxProc.ShockRing(p,  0.5f, Cx, Cy, rx, rx * 0.55f,
                                 0.82f * (1f - PxMath.Seg(kk, 0.45f, 1f)), Pal);
            }

            // 火星沿血脉上涌
            for (int i = 0; i < 6; i++)
            {
                float sa = _Frac(i * 0.6180339f + 0.31f);
                float sd = _Frac(i * 0.381966f + 0.71f);
                float born = BodyStart + 0.55f * sa;
                float age = (t - born) / 0.62f;
                if (age <= 0f || age >= 1f) continue;
                float px = Cx - 90f + 180f * sa + 24f * (sa - 0.5f) * age;
                float py = Cy + 22f - (28f + 42f * sd) * PxMath.OutQuad(age);
                PxProc.EmberGrain(p,  EmberU(sa), px, py,
                                 0.30f + 0.18f * sd, 0.30f + 0.18f * sd, 0.82f * (1f - age), PalEmber);
            }

            // 脉心渐亮
            float beat = 0.5f + 0.5f * (float)Math.Sin(t * 12f);
            float ws = 0.30f + 0.18f * su + 0.05f * beat;
            PxProc.WhiteCore(p,  0.08f + 0.12f * su, Cx, Cy - 2f,
                             ws, ws, 0.85f * (0.75f + 0.25f * beat), Pal);

            // 一道音弧随脉旋开
            {
                float deg = -40f + 80f * ((t * 0.8f) % 1f);
                PxProc.ArcRot(p,  PxFireAtlas.ArcU(deg), Cx, Cy, 0.95f, 0.95f,
                                 0.55f * (1f - PxMath.Seg(su, 0.70f, 1f)), PalGround);
            }
        }

        /// <summary>③ 振起：脉心白热强脉动 + 两侧火舌托起 + 亮同心环 + 上涌火星（不铺大块爆焰）。</summary>
        private void DrawRise(PxPainter p, float t)
        {
            if (t < SurgeEnd - 0.02f || t > RiseEnd + 0.03f) return;
            float ru = PxMath.Seg(t, SurgeEnd, RiseEnd);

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

            // 两侧火舌托起（每侧三道错落，加大补命中覆盖）
            for (int i = 0; i < 6; i++)
            {
                float dir = i < 3 ? -1f : 1f;
                float x = Cx + dir * (76f + 26f * (i % 3));
                float sx = 0.72f + 0.18f * ru;
                PxProc.FlameTongue(p,  0.3f, x, Cy + 26f, sx, 0.86f,
                                 0.78f * (1f - 0.25f * ru), Pal);
            }

            // 脉心白热最盛（强脉动）
            float beat = 0.5f + 0.5f * (float)Math.Sin(t * 12f);
            float ws = 0.58f + 0.10f * ru + 0.08f * beat;
            PxProc.WhiteCore(p,  0.06f + 0.12f * ru, Cx, Cy - 2f,
                             ws, ws, 0.98f * (0.82f + 0.18f * beat), Pal);

            // 残留亮同心环两圈错相
            for (int i = 0; i < 2; i++)
            {
                float kk = (t - SurgeEnd - i * 0.16f) / 0.50f;
                if (kk <= 0f || kk >= 1f) continue;
                float rx = 1.12f - 0.26f * PxMath.OutCubic(kk);
                PxProc.ShockRing(p,  0.5f, Cx, Cy, rx, rx * 0.55f,
                                 0.82f * (1f - PxMath.Seg(kk, 0.50f, 1f)), Pal);
            }

            // 振起段火星上涌
            for (int i = 0; i < 6; i++)
            {
                float sa = _Frac(i * 0.6180339f + 0.51f);
                float sd = _Frac(i * 0.381966f + 0.17f);
                float born = SurgeEnd + 0.40f * sa;
                float age = (t - born) / 0.50f;
                if (age <= 0f || age >= 1f) continue;
                float px = Cx - 80f + 160f * sa;
                float py = Cy + 24f - (24f + 38f * sd) * PxMath.OutQuad(age);
                PxProc.EmberGrain(p,  EmberU(sa), px, py,
                                 0.30f + 0.18f * sd, 0.30f + 0.18f * sd, 0.80f * (1f - age), PalEmber);
            }
        }

        /// <summary>④ 余韵：飘散余烬。</summary>
        private void DrawAfter(PxPainter p, float t)
        {
            if (t < RiseEnd) return;
            {
                float bu = PxMath.Seg(t, RiseEnd, Duration);
                PxMixedDraw.TailBed(p, Cx, Cy, GroundY, bu, 1f - 0.30f * bu, Pal, PalSmoke);
            }

            for (int i = 0; i < 4; i++)
            {
                float sa = _Frac(i * 0.6180339f + 0.33f);
                float sd = _Frac(i * 0.381966f + 0.77f);
                float born = RiseEnd + 0.30f * sa;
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
