using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 熔骨横扫·图集版 v4（px-tech-hengsao_atlas）：B1「武器斩击」原型的跨类样板。
    ///
    /// roster 定义（硬约束）：1.5s / 30fps / 45 帧，Melee；四段 stages
    ///   起手「热量聚到抬起的刃上」→ 主体「宽弧横扫扫过，弧面占主帧，沿途崩出暖褐/熔橙碎块」
    ///   → 收束「弧刃压暗，碎屑沿弧溅落，仅少量薄烟尾迹」→ 余韵「余烬从切口升起，沿地散掉」。
    /// 色板（7 阶，只允许板内色）：#2B0E06 #6E1F0C #B03A12 #E85A1E #FF8A3C #FFC490 #FFF0DC。
    ///
    /// v4 返工要点（v3 目检为"肉串厚板 / 白块 / 无弧刃扫过感"）：
    ///   ① 弧刃不再把 5 段 326px 切片硬叠成一根"肉串"：<c>arc_rot</c> 的 9 帧本就是一笔完整的
    ///      旋转挥斩（-52°→+52°），v4 把它当**一支在转的刃**播：主体 0→8 帧扫完（f8→f20 左右），
    ///      锚点沿上扬横掠线从左扫到右，命中点正好落在画面中段（HitTime 0.55s ≈ 第 5 帧，近水平）。
    ///   ② 体量靠"刃 + 底焰 + 残影扇面"三层真手绘切片叠加：底焰放大 1.36× 压暗垫厚，
    ///      拖尾 2 帧残影做运动扇面，当前帧刃最亮——层与层彼此错开，读得出"一刃扫过"。
    ///   ③ 命中帧 = 刃锋上的 <c>blast_burst</c> 圆火球 + <c>white_core</c> 白热芯 + 逆溅火星 + 碎块。
    ///   ④ 每件只占自己那段色阶（烟 0–2、底焰 1–4、主体 2–6、白热芯 4–7、火星 4–7）。
    /// </summary>
    public sealed class PxTechHengsaoAtlas : IPxEffect
    {
        public const int CanvasW = 480;
        public const int CanvasH = 270;
        public const float OriginX = 72f;
        public const float OriginY = 232f;
        public const float Duration = 1.5f;
        public const int Fps = 30;
        /// <summary>弧刃扫到画面中段（伤害结算点）。</summary>
        public const float HitTime = 0.55f;

        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-hengsao_atlas", "熔骨横扫·图集版", CanvasW, CanvasH,
            (int)OriginX, (int)OriginY, Duration, Fps, "ground");

        public static readonly PxArchetype Archetype = PxArchetype.WeaponSlash;

        /// <summary>本条 7 阶色板（roster palette 原序；索引帧按此上色）。</summary>
        private static readonly uint[] Pal =
        {
            PxColor.Hex("#2B0E06"), PxColor.Hex("#6E1F0C"), PxColor.Hex("#B03A12"),
            PxColor.Hex("#E85A1E"), PxColor.Hex("#FF8A3C"), PxColor.Hex("#FFC490"),
            PxColor.Hex("#FFF0DC"),
        };

        /// <summary>
        /// 同一 7 阶色板的「压暗查表」：索引 i → Pal[map[i]]，颜色仍全部出自 roster 色板。
        /// 用来把烟（原图 1–3 阶）压到 0–1 阶深褐、把余烬（原图 4–7 阶白热）压成暗红橙、
        /// 把地火舌的白色尖压成橙焰——避免"烟比火亮 / 余烬发白"。
        /// </summary>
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

        // 四段边界（照定义覆盖默认轨）
        private const float WindEnd = 0.27f;    // 起手 0–0.27s（f0–f7）
        private const float MainEnd = 0.90f;    // 主体 0.27–0.90s（f8–f26）
        private const float SettleEnd = 1.20f;  // 收束 0.90–1.20s（f27–f35）
        // 余韵 1.20–1.50s（f36–f44）

        /// <summary>主体内"扫程"占比：前 68% 把刃从 0 帧转到 8 帧，后 32% 压刃收势。</summary>
        private const float SweepEnd = 0.68f;
        /// <summary>刃锚点起止（施法者右前方 → 画面中右，横掠并略微上扬）。</summary>
        private const float StartX = 148f, StartY = 160f;
        private const float EndX = 214f, EndY = 136f;

        private float _t;

        public void Update(float dt)
        {
            _t += dt;
            if (_t > Duration + 0.05f) _t = Duration + 0.05f;
        }

        /// <summary>刃帧（0..8）→ arc_rot 的帧占比（每帧 13°，-52°→+52°）。</summary>
        private static float U8(float pFrame)
        {
            if (pFrame < 0f) pFrame = 0f;
            if (pFrame > 8f) pFrame = 8f;
            return PxFireAtlas.ArcU(-52f + 13f * pFrame);
        }

        /// <summary>
        /// ember_grain 的 9 帧里第 6 帧是一竖道白条（放大后像"白块"，v3 目检判丑的根源之一），
        /// 火星/余烬一律绕开它取帧：选择器 0..1 → 0,1,2,3,4,5,7,8。
        /// </summary>
        private static float EmberU(float pSel)
        {
            int k = (int)(pSel * 8f);
            if (k < 0) k = 0;
            if (k > 7) k = 7;
            if (k >= 6) k += 1;
            return (k + 0.5f) / 9f;
        }

        /// <summary>主体进度 u∈[0,1] → 弧刃帧号（0..8）与锚点位置（线性扫程，前段已加速完毕）。</summary>
        private static void BladePose(float pU, out float pFrame, out float pX, out float pY, out float pFade)
        {
            float s = pU >= SweepEnd ? 1f : pU / SweepEnd;
            float e = s * (2f - s) * 0.55f + s * 0.45f;       // 轻微 ease-out：出刃快、落刃稳
            pFrame = 8f * e;
            pX = StartX + (EndX - StartX) * e;
            pY = StartY + (EndY - StartY) * e;
            pFade = pU <= SweepEnd ? 1f : 1f - 0.50f * PxMath.Seg(pU, SweepEnd, 1f);
        }

        /// <summary>刃锋上的"热点"（白热芯/爆心跟着刃走）：锚点沿刃宽方向偏出去的一段。</summary>
        private static void HotSpot(float pFrame, float pX, float pY, out float pOutX, out float pOutY)
        {
            float th = (-52f + 13f * pFrame) * 0.017453292f;   // 刃的倾角
            float r = 52f;
            pOutX = pX + (float)Math.Cos(th) * r;
            pOutY = pY - (float)Math.Sin(th) * r * 0.72f;   // 屏幕 y 向下：刃上扬时热点在上方
        }

        public void DrawBack(PxPainter p)
        {
            float t = _t;
            if (t <= 0.001f) return;

            // 背层①：贴地灼痕（从收束起留在地面，沿横扫路径慢慢灭）
            if (t >= MainEnd - 0.10f)
            {
                float u = PxMath.Seg(t, MainEnd - 0.10f, Duration);
                float a = 0.70f * (1f - 0.55f * u);
                PxFireAtlas.Blit(p, PxFireAtlas.ScorchPatch, u * 0.5f, 232f, OriginY + 2f,
                                 0.92f, 0.80f, a, Pal);
                PxFireAtlas.Blit(p, PxFireAtlas.ScorchPatch, 0.2f + u * 0.4f, 320f, OriginY + 3f,
                                 0.52f, 0.66f, a * 0.85f, Pal);
            }

            // 背层②：薄烟尾迹（定义把烟归在"收束"：从收束起只冒 3 团暖褐薄烟，随刃尾处往右后方拖散）
            if (t > MainEnd - 0.06f && t < 1.44f)
            {
                float su = PxMath.Seg(t, MainEnd - 0.06f, 1.44f);
                for (int i = 0; i < 2; i++)
                {
                    float k = i * 0.55f;
                    float age = su - k * 0.30f;
                    if (age < 0f) continue;
                    float a = 0.46f * PxMath.Seg(age, 0f, 0.10f) * (1f - PxMath.Seg(age, 0.22f, 0.70f));
                    if (a <= 0.01f) continue;
                    float u2 = PxMath.Seg(age, 0f, 0.70f);
                    float x = 178f + 170f * k + 30f * u2;
                    float y = 140f - 8f * k - 24f * u2;
                    PxFireAtlas.Blit(p, PxFireAtlas.SmokePuff, 0.10f + 0.55f * u2, x, y,
                                     0.64f + 0.24f * u2, 0.50f + 0.18f * u2, a * 1.40f, PalSmoke);
                }
            }
        }

        public void Draw(PxPainter p)
        {
            float t = _t;
            if (t <= 0.001f) return;
            DrawWindup(p, t);
            DrawSweep(p, t);
            DrawGroundFire(p, t);
            DrawBlast(p, t);
            DrawSettle(p, t);
            DrawAfterglow(p, t);
        }

        /// <summary>起手：热量聚到抬起的刃上——白热芯 + 两簇火舌包刃，末段刃形（frame 0）淡入。</summary>
        private void DrawWindup(PxPainter p, float t)
        {
            if (t >= WindEnd) return;
            float u = PxMath.Seg(t, 0f, WindEnd);
            float k = PxMath.OutQuad(u);

            float hx, hy;
            HotSpot(0f, StartX, StartY, out hx, out hy);
            float px = hx - 26f * (1f - k);
            float py = hy + 26f * (1f - k);
            PxFireAtlas.Blit(p, PxFireAtlas.WhiteCore, 0.08f + 0.26f * u, px, py,
                             0.30f + 0.30f * k, 0.28f + 0.26f * k, 0.50f + 0.42f * k, Pal);
            PxFireAtlas.Blit(p, PxFireAtlas.FlameTongue, 0f, px - 10f, py + 26f,
                             0.52f + 0.28f * k, 0.48f + 0.26f * k, 0.72f * k, Pal);
            PxFireAtlas.Blit(p, PxFireAtlas.FlameTongue, 0f, px + 22f, py + 30f,
                             0.38f + 0.22f * k, 0.34f + 0.20f * k, 0.56f * k, Pal);

            // 末段：刃口拉出两三粒被吸过去的火星
            for (int i = 0; i < 4; i++)
            {
                float sa = _Frac(i * 0.6180339f + 0.31f);
                float g = PxMath.Seg(u, 0.35f + 0.2f * sa, 1f);
                if (g <= 0f) continue;
                float ang = 2.2f + 2.0f * sa;
                float d = 46f * (1f - g);
                PxFireAtlas.Blit(p, PxFireAtlas.EmberGrain, EmberU(sa), px + (float)Math.Cos(ang) * d,
                                 py - 8f + (float)Math.Sin(ang) * d * 0.6f, 0.42f, 0.42f, 0.85f * g, Pal);
            }
        }

        /// <summary>
        /// 主体：宽弧横扫。一柄在转的真手绘弧刃（arc_rot 0→8 帧）沿上扬横掠线扫过，
        /// 底下垫放大压暗的底焰、身后拖两帧残影成扇面；刃锋过处崩碎块、甩火星。
        /// </summary>
        private void DrawSweep(PxPainter p, float t)
        {
            if (t < WindEnd || t >= MainEnd) return;
            float u = PxMath.Seg(t, WindEnd, MainEnd);
            float frame, x, y, fade;
            BladePose(u, out frame, out x, out y, out fade);
            float a = fade;
            // 命中窗口前后把刃胀大一圈（挥到最盛处），收势段再收回去
            float swell = 1f + 0.14f * (float)Math.Sin(Math.PI * PxMath.Seg(u, 0.20f, 0.84f));
            float bs = swell * (1f - 0.06f * PxMath.Seg(u, SweepEnd, 1f));

            // ① 底焰 + 残影合一：帧号滞后 0.8 帧、略放大压暗、下沉 11px → 既是"上一笔"又是垫厚
            PxFireAtlas.Blit(p, PxFireAtlas.ArcRot, U8(frame - 0.8f), x - 7f, y + 11f,
                             1.16f * bs, 0.94f * bs, 0.64f * a, Pal);

            // ② 主体刃：当前帧最亮
            PxFireAtlas.Blit(p, PxFireAtlas.ArcRot, U8(frame), x, y,
                             1.08f * bs, 0.90f * bs, 0.96f * a, Pal);

            // ④ 白热芯：沿刃锋热点点一颗（随刃走，帧号只取白热放射的 0–4 帧）
            float hx, hy;
            HotSpot(frame, x, y, out hx, out hy);
            PxFireAtlas.Blit(p, PxFireAtlas.WhiteCore, 0.06f + 0.40f * u, hx, hy,
                             0.52f * bs, 0.46f * bs, 0.72f * a, Pal);

            // ⑤ 沿途崩出的熔橙碎块（暖褐焦块 + 熔橙粒）：从刃扫过的那一点向外甩、受重力落下
            const int C = 10;
            for (int i = 0; i < C; i++)
            {
                float sa = _Frac(i * 0.6180339f + 0.17f);
                float sd = _Frac(i * 0.381966f + 0.53f);
                float born = 0.04f + 0.58f * sa;
                float life = 0.30f + 0.26f * sd;
                float age = u - born;
                if (age < 0f || age > life) continue;
                float k = age / life;
                float bf, bx, by, bfd;
                BladePose(born, out bf, out bx, out by, out bfd);
                float ang = -2.5f + 5.0f * sd;
                float dist = (34f + 90f * sa) * PxMath.OutQuad(k);
                float px = bx + (float)Math.Cos(ang) * dist;
                float py = by + (float)Math.Sin(ang) * dist * 0.70f + 58f * k * k;
                float sc = 0.16f + 0.14f * sd;
                float al = 1f - PxMath.Seg(k, 0.72f, 1f);
                PxFireAtlas.Blit(p, PxFireAtlas.ScorchPatch, 0.1f, px, py, sc, sc * 0.80f, 0.95f * al, Pal);
                if (k < 0.66f)
                {
                    PxFireAtlas.Blit(p, PxFireAtlas.EmberGrain, EmberU(sa), px, py - 3f,
                                     0.30f + 0.24f * sd, 0.30f + 0.24f * sd,
                                     0.95f * (1f - k / 0.66f), Pal);
                }
            }

            // ⑥ 刃后甩出的细火星（沿扫程拖一条火星尾）
            const int S = 9;
            for (int i = 0; i < S; i++)
            {
                float sa = _Frac(i * 0.7548776f + 0.29f);
                float sd = _Frac(i * 0.4142136f + 0.71f);
                float born = 0.02f + 0.50f * sa;
                float age = u - born;
                if (age < 0f || age > 0.26f) continue;
                float k = age / 0.26f;
                float bf, bx, by, bfd;
                BladePose(born, out bf, out bx, out by, out bfd);
                float side = i % 2 == 0 ? 1f : -1f;
                float px = bx + side * (30f + 58f * sa) * PxMath.OutQuad(k);
                float py = by + (sd - 0.5f) * 76f * k - 12f * k;
                PxFireAtlas.Blit(p, PxFireAtlas.EmberGrain, EmberU(sa), px, py,
                                 0.28f + 0.22f * sd, 0.28f + 0.22f * sd, 0.90f * (1f - k), Pal);
            }
        }

        /// <summary>
        /// 地火：刃锋扫过的地面沿切口舔起三簇火舌（命中时刻点着、收束段舔一会儿、余韵前灭）。
        /// 单帧火舌靠相位错开的明暗/伸缩读出"在烧"，不换造型。
        /// </summary>
        private void DrawGroundFire(PxPainter p, float t)
        {
            const float On = 0.50f;
            const float Off = 1.22f;
            if (t < On || t >= Off) return;
            float u = PxMath.Seg(t, On, Off);
            for (int i = 0; i < 3; i++)
            {
                float born = On + 0.045f * i;
                float age = t - born;
                if (age < 0f) continue;
                float grow = PxMath.Seg(age, 0f, 0.12f);
                float die = 1f - PxMath.Seg(u, 0.72f, 1f);
                float ph = t * 21f + i * 2.1f;
                float flick = 0.80f + 0.20f * (float)Math.Sin(ph);
                float sy = (0.48f + 0.10f * i) * (0.80f + 0.20f * grow) * (0.90f + 0.10f * (float)Math.Sin(ph * 1.7f));
                float sx = 0.56f + 0.08f * i + 0.06f * (float)Math.Cos(ph * 1.3f);
                float a = 0.86f * grow * die * flick;
                if (a <= 0.01f) continue;
                float x = 190f + 56f * i - 6f * i * u;
                PxFireAtlas.Blit(p, PxFireAtlas.FlameTongue, 0f, x, OriginY + 2f, sx, sy, a, PalGround);
            }
        }

        /// <summary>
        /// 命中帧：刃锋扫过命中点（HitTime 0.55s）时炸开圆火球 + 白热芯 + 一圈逆溅火星与碎块。
        /// </summary>
        private void DrawBlast(PxPainter p, float t)
        {
            const float BlastAt = 0.47f;
            const float BlastLen = 0.27f;
            float age = t - BlastAt;
            if (age < 0f || age > BlastLen) return;

            float k = age / BlastLen;
            // 命中点取命中时刻刃的热点
            float hu = PxMath.Seg(HitTime, WindEnd, MainEnd);
            float hf, hx0, hy0, hfd;
            BladePose(hu, out hf, out hx0, out hy0, out hfd);
            float x, y;
            HotSpot(hf, hx0, hy0, out x, out y);
            x += 22f;
            y += 4f;

            // 冲击环（shock_ring）：命中点向外扩的一圈弧浪，垫在爆焰外层
            float rx = 0.86f + 1.26f * PxMath.OutCubic(k);
            float ra = 0.88f * (1f - PxMath.Seg(k, 0.45f, 1f));
            if (ra > 0.02f)
            {
                PxFireAtlas.Blit(p, PxFireAtlas.ShockRing, 0f, x - 8f, y + 16f,
                                 rx, rx * 0.72f, ra, Pal);
            }

            // 主体火球：先胀后收，前段最亮（只取 blast_burst 前 3 帧的火红尖刺团，后几帧偏灰不用）
            float grow = 0.66f + 0.70f * PxMath.OutCubic(Math.Min(1f, k * 2.0f));
            float shrink = 1f - 0.32f * PxMath.Seg(k, 0.42f, 1f);
            float fade = 1f - PxMath.Seg(k, 0.40f, 1f);
            PxFireAtlas.Blit(p, PxFireAtlas.BlastBurst, k * 0.40f, x, y - 4f,
                             grow * shrink, grow * shrink * 0.94f, 0.92f * fade, Pal);
            // 沿刃向两侧各补一团小爆（弧面被扫到的那一段整体炸开，而不是一个点）
            float sFade = fade * (1f - PxMath.Seg(k, 0.40f, 0.85f));
            if (sFade > 0.02f)
            {
                PxFireAtlas.Blit(p, PxFireAtlas.BlastBurst, 0.10f + k * 0.30f, x - 70f, y + 8f,
                                 grow * 0.66f, grow * 0.62f, 0.86f * sFade, Pal);
                PxFireAtlas.Blit(p, PxFireAtlas.BlastBurst, 0.05f + k * 0.35f, x + 64f, y - 8f,
                                 grow * 0.62f, grow * 0.58f, 0.84f * sFade, Pal);
            }
            if (k < 0.50f)
            {
                // 白热核垫在爆焰后面：取 white_core 第 2–3 帧（最饱满的白热放射星，不透明率 46%），
                // 后 4 帧是团状白斑不用（会读成灰白碎渣）
                float w = 1f - PxMath.Seg(k, 0f, 0.50f);
                PxFireAtlas.Blit(p, PxFireAtlas.WhiteCore, 0.26f + 0.30f * k, x, y - 6f,
                                 0.50f + 0.26f * grow, 0.46f + 0.24f * grow, 0.80f * w, Pal);
            }

            // 逆溅火星：从命中点向外甩一圈
            const int N = 14;
            for (int i = 0; i < N; i++)
            {
                float sa = _Frac(i * 0.6180339f + 0.07f);
                float sd = _Frac(i * 0.381966f + 0.61f);
                float ang = -3.0f + 6.0f * sa;
                float dist = (46f + 116f * sd) * PxMath.OutCubic(k);
                float px = x + (float)Math.Cos(ang) * dist;
                float py = y + (float)Math.Sin(ang) * dist * 0.72f + 44f * k * k;
                float a = 0.95f * (1f - k);
                if (a <= 0.02f) continue;
                PxFireAtlas.Blit(p, PxFireAtlas.EmberGrain, EmberU(sa), px, py,
                                 0.30f + 0.24f * sd, 0.30f + 0.24f * sd, a, Pal);
            }

            // 崩出的大块（焦褐块 + 熔橙点）
            for (int i = 0; i < 6; i++)
            {
                float sa = _Frac(i * 0.7548776f + 0.23f);
                float ang = -1.3f + 2.6f * sa;
                float dist = (30f + 78f * sa) * PxMath.OutCubic(k);
                float px = x + (float)Math.Cos(ang) * dist;
                float py = y + (float)Math.Sin(ang) * dist * 0.62f + 40f * k * k;
                float sc = 0.22f + 0.16f * sa;
                PxFireAtlas.Blit(p, PxFireAtlas.ScorchPatch, 0.2f, px, py, sc, sc * 0.80f,
                                 0.92f * (1f - k), Pal);
            }
        }

        /// <summary>收束：弧刃压暗（刃形后退并缩、只留淡影），碎屑沿弧溅落，少量薄烟。</summary>
        private void DrawSettle(PxPainter p, float t)
        {
            if (t < MainEnd || t >= SettleEnd) return;
            float u = PxMath.Seg(t, MainEnd, SettleEnd);

            // 残刃：最终帧（frame 8）压暗、略缩、微微下落
            float a = 0.50f * (1f - 0.90f * u);
            if (a > 0.01f)
            {
                float sc = 1.12f - 0.12f * u;
                PxFireAtlas.Blit(p, PxFireAtlas.ArcRot, U8(8f), EndX - 4f, EndY + 10f + 6f * u,
                                 sc * 1.16f, sc * 0.96f, a, Pal);
                PxFireAtlas.Blit(p, PxFireAtlas.ArcRot, U8(6f), StartX + 36f, StartY - 26f + 12f * u,
                                 sc * 0.70f, sc * 0.64f, a * 0.80f, Pal);
            }

            // 碎屑沿弧溅落：从扫过的弧线上三处往下掉
            const int N = 10;
            for (int i = 0; i < N; i++)
            {
                float sa = _Frac(i * 0.6180339f + 0.41f);
                float sd = _Frac(i * 0.381966f + 0.67f);
                float bf, bx, by, bfd;
                BladePose(sa * SweepEnd, out bf, out bx, out by, out bfd);
                float fall = PxMath.OutQuad(PxMath.Seg(u, sa * 0.35f, 1f));
                float x = bx + (sd - 0.5f) * 70f;
                float y = by + (52f + 46f * sd) * fall;
                float sc = 0.14f + 0.08f * sd;
                PxFireAtlas.Blit(p, PxFireAtlas.ScorchPatch, 0.5f, x, y, sc, sc * 0.78f,
                                 0.80f * (1f - 0.40f * fall), Pal);
                if (fall > 0.15f && fall < 0.92f)
                {
                    PxFireAtlas.Blit(p, PxFireAtlas.EmberGrain, EmberU(sa), x + 3f, y - 5f, 0.30f, 0.30f,
                                     0.80f * (1f - fall), PalEmber);
                }
            }
        }

        /// <summary>余韵：余烬从切口（横扫路径）升起，沿地散掉。</summary>
        private void DrawAfterglow(PxPainter p, float t)
        {
            if (t < SettleEnd) return;
            float u = PxMath.Seg(t, SettleEnd, Duration);

            const int N = 18;
            for (int i = 0; i < N; i++)
            {
                float sa = _Frac(i * 0.6180339f + 0.11f);
                float sd = _Frac(i * 0.381966f + 0.83f);
                float born = 0.04f + 0.50f * sa;
                float age = PxMath.Seg(u, born, 1f);
                if (age <= 0f) continue;
                float rise = 26f * PxMath.OutQuad(age);
                float drift = 26f * age;
                float x = 136f + 230f * sa + drift;
                float y = OriginY - 6f - rise - 8f * sd;
                float a = 0.88f * (1f - age);
                if (a <= 0.02f) continue;
                PxFireAtlas.Blit(p, PxFireAtlas.EmberGrain, EmberU(sa), x, y,
                                 0.34f + 0.26f * sd, 0.34f + 0.26f * sd, a, PalEmber);
            }

            // 地面余烬：沿横扫路径散落的一排暗红点
            for (int i = 0; i < 12; i++)
            {
                float sa = _Frac(i * 0.7548776f + 0.37f);
                float sd = _Frac(i * 0.569840f + 0.19f);
                float x = 132f + 226f * sa;
                PxFireAtlas.Blit(p, PxFireAtlas.EmberGrain, EmberU(sa * 0.8f), x, OriginY - 2f - 4f * sd,
                                 0.32f + 0.10f * sd, 0.32f + 0.10f * sd, 0.72f * (1f - 0.85f * u) * (0.6f + 0.4f * sa), PalEmber);
            }
        }

        /// <summary>确定性伪随机：只取小数部分，全程不使用 Random / Unity API。</summary>
        private static float _Frac(float v)
        {
            return v - (float)Math.Floor(v);
        }
    }
}