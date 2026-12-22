using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 火凤临·凤翼（px-tech-huofenglin_fengyi）兽形图元版 v2（tq_huofenglin_fengyi）。
    ///
    /// roster 定义（硬约束）：3.0s / 30fps / 90 帧，Field；phenomenon「一对完整焰翅自身后展开，
    /// 凤翼张起托着人浮在半空，热浪压地，翼下所过之处只剩焦红」。
    /// 色板（8 阶，只允许板内色）：#100402 #351206 #531B07 #92300B #D0480F #FF5810 #FFBC8F #FFE7D2。
    ///
    /// 四段（fxspec stageWindows）：
    ///   ① 起手 0–0.45s   身后一点白热核聚拢，三簇焰舌自下舔起，火星向心收束
    ///   ② 展翼 0.45–1.55s 一对真手绘焰翅自背后左右展开（翼根在背，凤首昂起、尾羽垂落、胸腹火团成形）
    ///   ③ 下压 1.55–2.30s 凤翼一振下压：贴地冲击环 + 地面横掠热浪 + 翼下三团爆焰 + 焦红地皮（HitTime 1.70）
    ///   ④ 余韵 2.30–3.00s 火凤收翼上浮，薄烟自地升起、火星飘散、地面余烬渐冷
    ///
    /// 形状全部来自共享手绘图元：phoenix_wings（一对焰翅同帧，扇动 5 姿态）/ phoenix_head / phoenix_tail /
    /// white_core / comet_orb / flame_tongue / flame_ribbon / blast_burst / shock_ring /
    /// smoke_puff / ember_grain / scorch_patch。本类只做：选帧、定标、位移、上色（含降阶查表）。
    /// </summary>
    public sealed class PxTechHuofenglinFengyi : IPxEffect
    {
        public const int CanvasW = 480;
        public const int CanvasH = 270;
        public const float CenterX = 240f;
        public const float GroundY = 236f;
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

        // 四段边界
        private const float WindEnd = 0.45f;    // f0–f13
        private const float OpenEnd = 1.55f;    // f14–f46
        private const float PressEnd = 2.30f;   // f47–f68
        private const float WingStart = 0.47f;  // 焰翅自背后冒头（渲染器帧 i 的时刻是 (i+1)/fps：f14→0.50s，f13→0.467s 仍是纯起手）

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
        private static readonly uint[] PalGround = Shade(0, 0, 0, 1, 2, 3, 4, 5);
        private static readonly uint[] PalBeast = Shade(0, 1, 2, 3, 4, 5, 6, 7);   // 凤/龙等兽形图元：整体提一阶，缩小后不发闷

        private float _t;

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

        /// <summary>凤身中心（悬停浮沉 + 展翼抬升 + 下压反冲上浮）。</summary>
        private static float BodyY(float t)
        {
            float y = 158f;
            y -= 10f * PxMath.Smooth(0.45f, 1.20f, t);
            y += 3f * PxMath.Bump(t, 1.50f, 1.86f);        // 扇翼下压身体一沉
            y -= 8f * PxMath.Smooth(1.66f, 2.10f, t);       // 反冲上浮
            y -= 4f * PxMath.Smooth(2.40f, 2.95f, t);
            y += 2.4f * (float)Math.Sin(t * 2.6f) * PxMath.Seg(t, 0.5f, 1.0f);
            return y;
        }

        /// <summary>
        /// 焰翅姿态：帧 0..4 = 右翼（+18°→-18°，越往后翼尖越低），左右镜像帧 5..9。
        /// 展翼（0.42→0.95s）：从近竖直举翼扫到平展；之后缓扇；1.30→1.66s 狠狠下压到帧 4.25（命中）；
        /// 1.66→2.05s 回弹；2.05s 后轻扇、收翼、淡出。
        /// </summary>
        private static void WingPose(float t, out float pFrame, out float pScale, out float pAlpha)
        {
            float k = PxMath.Seg(t, WingStart, 0.95f);
            pFrame = 2.9f * k;
            pScale = 0.20f + 0.40f * PxMath.OutCubic(k);
            pAlpha = PxMath.Seg(t, WingStart, WingStart + 0.018f);
            if (t >= 0.95f)
            {
                pFrame = 2.9f + 0.75f * (float)Math.Sin((t - 0.95f) * 8.976f);
                if (t >= 1.30f && t < 1.66f)
                {
                    pFrame = 2.9f + 1.30f * PxMath.OutQuad(PxMath.Seg(t, 1.30f, 1.66f));
                }
                else if (t >= 1.66f && t < 2.05f)
                {
                    pFrame = 4.20f - 1.90f * PxMath.OutCubic(PxMath.Seg(t, 1.66f, 2.05f));
                }
                else if (t >= 2.05f)
                {
                    pFrame = 2.30f + 0.80f * (float)Math.Sin((t - 2.05f) * 7.854f);
                }
            }
            pScale += 0.06f * PxMath.Bump(t, 1.50f, 1.98f);
            pScale -= 0.12f * PxMath.Seg(t, 2.40f, 2.95f);
            pAlpha *= 1f - PxMath.Seg(t, 2.55f, 2.95f);
        }

        // ───────────────────────── 地面层（DrawBack）─────────────────────────

        public void DrawBack(PxPainter p)
        {
            float t = _t;
            // 翼下焦红：命中后出现、整片铺开、余韵渐冷
            float sc = PxMath.Seg(t, BlastAt, BlastAt + 0.20f);
            if (sc > 0f)
            {
                float cool = 1f - 0.45f * PxMath.Seg(t, BlastAt + 0.55f, Duration);
                float a = 0.86f * sc * cool;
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
                    PxFireAtlas.Blit(p, PxFireAtlas.EmberGrain, EmberU(sa * 0.8f), x, GroundY - 2f - 4f * sd,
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

        /// <summary>① 起手：白热核聚拢 + 三簇焰舌 + 向心火星；末尾快速交接给展翼。</summary>
        private void DrawWindup(PxPainter p, float t)
        {
            if (t > 0.72f) return;
            float u = PxMath.Seg(t, 0f, WindEnd);
            float a = 1f - PxMath.Seg(t, 0.50f, 0.70f);
            if (a <= 0.01f) return;
            PxFireAtlas.Blit(p, PxFireAtlas.WhiteCore, 0.06f + 0.26f * u, CenterX, 150f,
                             0.18f + 0.18f * u, 0.18f + 0.18f * u, (0.60f + 0.34f * u) * a, Pal);
            for (int i = 0; i < 3; i++)
            {
                float k = PxMath.Seg(u, i * 0.14f, 0.58f + i * 0.14f);
                if (k <= 0f) continue;
                float fx = CenterX + (i - 1) * (20f + 10f * u);
                float flick = 0.85f + 0.15f * (float)Math.Sin(t * 23f + i * 2.1f);
                PxFireAtlas.Blit(p, PxFireAtlas.FlameTongue, 0.5f, fx, 172f + i * 3f,
                                 0.36f + 0.18f * k, (0.34f + 0.24f * k) * flick, 0.84f * k * a, Pal);
            }
            for (int i = 0; i < 5; i++)
            {
                float sa = _Frac(i * 0.618f + 0.21f);
                float sd = _Frac(i * 0.3819f + 0.63f);
                float ang = sa * 6.2831853f;
                float r = 72f * (1f - u) + 12f;
                float px = CenterX + (float)Math.Cos(ang) * r * 1.15f;
                float py = 150f + (float)Math.Sin(ang) * r * 0.62f;
                PxFireAtlas.Blit(p, PxFireAtlas.EmberGrain, EmberU(sa), px, py, 0.28f + 0.16f * sd, 0.28f + 0.16f * sd,
                                 (0.50f + 0.45f * u) * a, PalEmber);
            }
        }

        /// <summary>②③ 火凤本体：双翼（后）→ 尾羽 → 胸腹火团 → 凤首 → 胸核白热；起手末"羽爆"闪光。</summary>
        private void DrawPhoenix(PxPainter p, float t)
        {
            if (t < WingStart) return;
            float bx = CenterX + 3f * (float)Math.Sin(t * 1.3f);
            float by = BodyY(t);
            float rootY = by + 18f;

            WingPose(t, out float fpos, out float ws, out float wa);
            float vanish = 1f - PxMath.Seg(t, 2.55f, 2.96f);
            if (wa > 0.01f)
            {
                int fi = (int)Math.Round(fpos);
                if (fi < 0) fi = 0;
                if (fi > 4) fi = 4;
                float wuP = (fi + 0.5f) / 5f;           // 帧 0..4：一对焰翅同帧（左镜像+右）
                // 翼根底焰：压暗的火舌垫在翼下，给翅膀"从火里长出来"的厚度
                float ba = 0.86f * PxMath.Seg(t, WingStart + 0.07f, WingStart + 0.16f) * vanish;
                if (ba > 0.01f)
                {
                    float fl = 0.88f + 0.12f * (float)Math.Sin(t * 21f);
                    float fxs = 0.50f + 0.55f * ws;
                    float fys = (0.42f + 0.34f * ws) * fl;
                    PxFireAtlas.Blit(p, PxFireAtlas.FlameTongue, 0.5f, bx + 54f + 60f * ws, rootY + 10f, fxs, fys, ba * 0.80f, PalGround);
                    PxFireAtlas.Blit(p, PxFireAtlas.FlameTongue, 0.5f, bx - 54f - 60f * ws, rootY + 10f, fxs, fys, ba * 0.80f, PalGround);
                }
                PxFireAtlas.Blit(p, PxFireAtlas.PhoenixWings, wuP, bx, rootY, ws, ws, wa, PalBeast);
            }

            // 尾羽：自胸下垂落，左右轻摆（3 姿态）
            float tApp = PxMath.Seg(t, 0.78f, 1.10f);
            if (tApp > 0.01f)
            {
                float tk = PxMath.OutCubic(tApp);
                float tsc = 0.26f + 0.14f * tk;
                float ty = by + 8f + 14f * (1f - tk);
                int tfi = (int)Math.Round(1f + 0.95f * (float)Math.Sin(t * 3.6f + 0.4f));
                if (tfi < 0) tfi = 0;
                if (tfi > 2) tfi = 2;
                PxFireAtlas.Blit(p, PxFireAtlas.PhoenixTail, (tfi + 0.5f) / 3f, bx, ty, tsc, tsc, 0.93f * tApp * vanish, PalBeast);
            }

            // 胸腹火团（凤身）+ 胸核白热
            float bApp = PxMath.Seg(t, 0.55f, 0.95f) * vanish;
            if (bApp > 0.01f)
            {
                float pulse = 0.93f + 0.07f * (float)Math.Sin(t * 9f);
                PxFireAtlas.Blit(p, PxFireAtlas.CometOrb, 0.5f, bx, by + 8f, 0.44f * pulse, 0.48f * pulse, 0.92f * bApp, Pal);
                PxFireAtlas.Blit(p, PxFireAtlas.WhiteCore, 0.20f, bx, by + 6f, 0.26f, 0.30f, 0.66f * bApp, Pal);
            }

            // 凤首：自胸后昂起，压翼时仰首清啸（帧 1→0/2 轻摆）
            float hApp = PxMath.Seg(t, 0.74f, 1.00f);
            if (hApp > 0.01f)
            {
                float hk = PxMath.OutCubic(hApp);
                float hx = bx + 1f;
                float hy = by - 20f + 26f * (1f - hk);
                float hsel = t < 1.30f ? 1f : (t < 2.20f ? 1f + 0.95f * (float)Math.Sin((t - 1.30f) * 7.0f) : 0.8f);
                int hfi = (int)Math.Round(hsel);
                if (hfi < 0) hfi = 0;
                if (hfi > 2) hfi = 2;
                PxFireAtlas.Blit(p, PxFireAtlas.PhoenixHead, (hfi + 0.5f) / 3f, hx, hy, 0.68f, 0.68f, 0.96f * hApp * vanish, PalBeast);
            }

            // "羽爆"：展翼瞬间背后的白热闪光（T1 发力跃升点）
            float pop = 1f - PxMath.Seg(t, WingStart, WingStart + 0.23f);
            if (pop > 0.01f)
            {
                PxFireAtlas.Blit(p, PxFireAtlas.WhiteCore, 0.10f + 0.16f * (1f - pop), bx, by + 2f,
                                 0.42f + 0.34f * pop, 0.44f + 0.34f * pop, 0.90f * pop, Pal);
            }
        }

        /// <summary>③ 下压命中段：冲击环 ×2 + 地面横掠热浪 + 翼下三团爆焰 + 白热星 + 外溅火星。</summary>
        private void DrawPress(PxPainter p, float t)
        {
            if (t < BlastAt) return;
            // 贴地冲击环两圈
            for (int i = 0; i < 2; i++)
            {
                float kk = (t - BlastAt - i * 0.10f) / 0.52f;
                if (kk <= 0f || kk >= 1f) continue;
                float rx = 0.36f + 1.30f * PxMath.OutCubic(kk);
                PxFireAtlas.Blit(p, PxFireAtlas.ShockRing, 0.5f, CenterX, 224f + i * 3f, rx, rx * 0.52f,
                                 0.92f * (1f - PxMath.Seg(kk, 0.45f, 1f)), i == 0 ? Pal : PalGround);
            }
            // 地面横掠热浪（厚焰带压扁拉宽，自中向右左推开）
            float rk = (t - BlastAt) / 0.52f;
            if (rk > 0f && rk < 1f)
            {
                float rs = PxMath.OutCubic(rk);
                PxFireAtlas.Blit(p, PxFireAtlas.FlameRibbon, 0.5f, 474f, 231f, 0.60f + 0.92f * rs, 0.26f + 0.30f * rs,
                                 0.88f * (1f - PxMath.Seg(rk, 0.35f, 1f)), Pal);
                float rk2 = (t - BlastAt - 0.08f) / 0.46f;
                if (rk2 > 0f && rk2 < 1f)
                {
                    float rs2 = PxMath.OutCubic(rk2);
                    PxFireAtlas.Blit(p, PxFireAtlas.FlameRibbon, 0.5f, 474f, 214f, 0.40f + 0.62f * rs2, 0.20f + 0.22f * rs2,
                                     0.66f * (1f - PxMath.Seg(rk2, 0.35f, 1f)), PalGround);
                }
            }
            // 翼下三团爆焰（主爆 + 两侧）
            float bk = (t - BlastAt) / 0.44f;
            if (bk >= 0f && bk < 1f)
            {
                float grow = 0.66f + 0.54f * PxMath.OutCubic(Math.Min(1f, bk * 2.2f));
                float fade = 1f - PxMath.Seg(bk, 0.42f, 1f);
                PxFireAtlas.Blit(p, PxFireAtlas.BlastBurst, bk * 0.50f, CenterX, 210f, grow, grow * 0.92f, 0.95f * fade, Pal);
                float sfade = fade * (1f - PxMath.Seg(bk, 0.38f, 0.85f));
                PxFireAtlas.Blit(p, PxFireAtlas.BlastBurst, 0.08f + bk * 0.42f, CenterX - 84f, 222f, grow * 0.66f, grow * 0.62f, 0.86f * sfade, Pal);
                PxFireAtlas.Blit(p, PxFireAtlas.BlastBurst, 0.12f + bk * 0.42f, CenterX + 86f, 222f, grow * 0.62f, grow * 0.58f, 0.86f * sfade, Pal);
            }
            // 白热星（压到峰值的那一瞬）
            float wk = (t - BlastAt) / 0.40f;
            if (wk > 0f && wk < 1f)
            {
                float wg = 0.55f + 0.62f * PxMath.OutCubic(Math.Min(1f, wk * 2.0f));
                PxFireAtlas.Blit(p, PxFireAtlas.WhiteCore, 0.30f + 0.26f * wk, CenterX, 190f, wg, wg * 0.94f,
                                 0.90f * (1f - PxMath.Seg(wk, 0.38f, 1f)), Pal);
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
                float py = 226f - (8f + 44f * sd) * PxMath.OutQuad(age) - 10f * sa;
                PxFireAtlas.Blit(p, PxFireAtlas.EmberGrain, EmberU(sa), px, py, 0.30f + 0.24f * sd, 0.30f + 0.24f * sd,
                                 0.92f * (1f - age), PalEmber);
            }
        }

        /// <summary>④ 余韵：薄烟自地升起、火星飘散；火凤收翼上浮（收翼变量在 WingPose 里）。</summary>
        private void DrawAfter(PxPainter p, float t)
        {
            if (t < 1.95f) return;
            // 薄烟 4 团
            for (int i = 0; i < 4; i++)
            {
                float born = 1.95f + 0.17f * i;
                float age = (t - born) / 0.86f;
                if (age <= 0f || age >= 1f) continue;
                float k2 = PxMath.Seg(age, 0f, 0.70f);
                float x = CenterX + (i - 1.5f) * 46f + 14f * (float)Math.Sin(age * 5f + i * 1.7f);
                float y = 226f - 24f * age - 6f * i;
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
                float py = 224f - (30f + 42f * sd) * PxMath.OutQuad(age);
                PxFireAtlas.Blit(p, PxFireAtlas.EmberGrain, EmberU(sa), px, py, 0.30f + 0.20f * sd, 0.30f + 0.20f * sd,
                                 0.88f * (1f - age), PalEmber);
            }
        }
    }
}