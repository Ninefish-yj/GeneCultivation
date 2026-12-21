using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 炎龙降·龙口（tq_yanlongjiang_longkou）：sprite_122「炎龙降」终结技 · ⑦「一斩成龙」实机样板。
    /// 演出逻辑对齐验收样片（slash8）：施法者同节拍挥斩 → 刀弧前端窜出火龙 → 龙身化作刀气长带沿劈斩方向直扑目标 →
    /// 命中帧咬合炸开（红橙黄白爆焰 + 冲击波 + 火星余烬 + 受击震退）→ 余烬收尾。
    /// 运行时走 PxStage.PlayAimed / PxTechniqueDirection：画布原点 = 施法者脚下，x 正向 = 挥击方向（朝左由宿主镜像），
    /// 每帧由宿主写回真实目标距离（1 格 = 32px）；无目标时飞满 MaxAimPx 末端炸开，绝不空中自消散。
    /// 伤害结算由 TechniqueCaster 延迟到 HitTime（0.80s）命中帧，与爆炸/受击姿态同一拍。
    /// 分镜（1.95s / 30fps ≈ 59 帧，画布 320×180 符合扩展技巧 ≤320 宽规格）：
    ///   0.00–0.24 蓄势：脚下火环阵纹亮起 + 聚焰向刀柄汇拢 + 刀身火线点燃；
    ///   0.24–0.34 挥击：弯月斩弧自后上方劈向前下方（smear 残影 + 速度线 + 白闪）；
    ///   0.34–0.80 火龙飞行：龙首自刀弧前端窜出，焰带龙身 = 刀气拉出的长带（行波焰舌/碎火星/拖尾残影），一路锁定目标；
    ///   0.80–1.10 命中：龙口咬合 + 红橙黄白四层爆焰 + 冲击波环 + 放射火舌 + 火星碎屑 + 地面焦痕；
    ///   1.10–1.95 余烬：龙躯自尾向头散成火屑，烟丝袅起，焦痕与余烬缓缓熄灭。
    /// （旧程序图元低档回退版，仅在 .pxb 手绘帧书缺失时启用；新默认版见同名主类。）
    /// </summary>
    public sealed class PxTechYanlongjiangLongkouLegacy : IPxEffect, IPxAimEffect
    {
        public const int CanvasW = 320;
        public const int CanvasH = 180;
        public const float OriginX = 64f;
        public const float OriginY = 150f;      // 画布地面线（原点在施法者脚下）
        public const float Duration = 1.95f;
        public const int Fps = 30;
        public const float HitTime = 0.80f;
        public const float MaxAimPx = 192f;     // 最大射程 6.5 格（1 格 = 32px）
        public const float DefaultAimPx = 112f; // 离线渲染/无宿主时的默认目标距离 4 格

        public static readonly PxEffectMeta LegacyMeta = new PxEffectMeta(
            "px-tech-yanlongjiang_longkou", "炎龙降·龙口", CanvasW, CanvasH,
            (int)OriginX, (int)OriginY, Duration, Fps, "ground");

        /// <summary>离线渲染 GIF 时置真：叠加火柴人施法者/靶子剪影便于核对节奏；实机恒 false（真单位在场）。</summary>
        public static bool PreviewDummies;

        // —— 色板：墨红描边 / 深红暗部 / 赤红主色 / 橙焰 / 琥珀亮 / 亮黄高光 / 白热芯 / 余烬灰 ——
        private static readonly uint C_Ink = PxColor.Hex("#2A0704");
        private static readonly uint C_Deep = PxColor.Hex("#6E1006");
        private static readonly uint C_Dark = PxColor.Hex("#A61B08");
        private static readonly uint C_Red = PxColor.Hex("#D9360E");
        private static readonly uint C_Orange = PxColor.Hex("#FF6A12");
        private static readonly uint C_Amber = PxColor.Hex("#FFA326");
        private static readonly uint C_Yellow = PxColor.Hex("#FFD93A");
        private static readonly uint C_Hot = PxColor.Hex("#FFF2A8");
        private static readonly uint C_White = PxColor.Hex("#FFFBE6");
        private static readonly uint C_Ash = PxColor.Hex("#8A6046");
        private static readonly uint C_Smoke = PxColor.Hex("#5C4034");
        private static readonly uint C_Char = PxColor.Hex("#2E160E");
        private static readonly uint C_Figure = PxColor.Hex("#17110F");

        private const float T_WindEnd = 0.24f;
        private const float T_Launch = 0.34f;
        private const float T_Hit = HitTime;
        private const float T_End = Duration;

        private float _t;
        private float _aimX = DefaultAimPx;
        private float _aimY;      // 目标相对施法者脚下的高低差（世界向上为正，画布 y 负为向上）
        private bool _hasTarget;

        public void SetAim(float pDistPx, float pDyPx, bool pHasTarget)
        {
            _aimX = PxMath.Clamp(pDistPx, 40f, MaxAimPx);
            _aimY = PxMath.Clamp(pDyPx, -48f, 48f);
            _hasTarget = pHasTarget;
        }

        public void Update(float dt) { _t += dt; }

        // ---------- 公共曲线 ----------
        private float HitX { get { return _aimX; } }
        private float HitY { get { return -30f - _aimY; } } // 目标胸腹命中高度

        /// <summary>龙首轨迹：起自刀弧前端 (46,-38)，按飞行进度插值到目标命中点（略上拱）。</summary>
        private void HeadAt(float pT, out float pX, out float pY)
        {
            float u = PxMath.Clamp((pT - T_Launch) / (T_Hit - T_Launch));
            float e = PxMath.OutCubic(u);
            float x0 = 44f, y0 = -38f;
            pX = PxMath.Lerp(x0, HitX, e);
            float arc = 15f * (float)Math.Sin(Math.PI * u);
            pY = PxMath.Lerp(y0, HitY, PxMath.InOutQuad(u)) - arc * (1f - 0.30f * u);
        }

        // =====================================================================
        // 背层：地面焦痕 / 火环阵纹 / 影子（先铺底，命中后留灼痕）
        // =====================================================================
        public void DrawBack(PxPainter p)
        {
            float t = _t;
            if (t <= 0.001f) return;
            float fade = PxArtBrush.FadeTail(t, T_End, 0.30f);

            // 施法者脚下暖影（全程给落点参照）
            p.Ellipse(0f, 2f, 22f, 5.2f, C_Char, 0.34f * fade);
            p.Ellipse(0f, 2f, 13f, 3.2f, C_Deep, 0.30f * fade);

            // 蓄势火环阵纹：0~0.42s 由暗转亮再被挥剑震散
            float ringK = PxMath.Smooth(0.02f, 0.20f, t) * (1f - PxMath.Smooth(0.30f, 0.46f, t));
            if (ringK > 0.02f)
            {
                float rr = 1f + 0.12f * (1f - ringK);
                PxArtBrush.GroundArray(p, 0f, 2f, 30f * rr, 7.2f * rr, 12, t * 1.6f, C_Orange, C_Yellow, 1.6f, 0.72f * ringK);
                p.Ellipse(0f, 2f, 18f * rr, 4.2f * rr, C_Amber, 0.22f * ringK);
                p.Glow(0f, -4f, 30f, C_Dark, 0.26f * ringK);
            }

            // 命中后地面焦痕 + 余烬红光（留到结束）
            float age = t - T_Hit;
            if (age > 0f)
            {
                float k = PxMath.Smooth(0f, 0.08f, age) * fade;
                float rx = Mathf_Min(34f, HitX * 0.42f + 12f);
                p.Ellipse(HitX, 1.5f, rx, rx * 0.30f, C_Char, 0.60f * k);
                p.Ellipse(HitX, 1.0f, rx * 0.70f, rx * 0.21f, C_Deep, 0.50f * k);
                p.Ellipse(HitX, 0.8f, rx * 0.42f, rx * 0.13f, C_Dark, 0.42f * (0.4f + 0.6f * (1f - PxMath.Seg(age, 0.2f, 1.0f))) * k);
                // 焦土裂纹
                for (int i = 0; i < 6; i++)
                {
                    float a = -0.9f + i * 0.36f + PxStick.HS(71, i) * 0.12f;
                    float c0 = (float)Math.Cos(a * 0.85f), s0 = (float)Math.Sin(a) * 0.30f;
                    p.Line(HitX + c0 * rx * 0.22f, 1.2f + s0 * rx * 0.22f,
                        HitX + c0 * rx * 0.86f, 1.2f + s0 * rx * 0.86f, C_Ink, 0.55f * k);
                }
            }
        }

        private static float Mathf_Min(float a, float b) { return a < b ? a : b; }

        // =====================================================================
        // 前层：蓄势 → 挥击 → 火龙飞行 → 命中爆炸 → 余烬消散
        // =====================================================================
        public void Draw(PxPainter p)
        {
            float t = _t;
            if (t <= 0.001f) return;
            float fade = PxArtBrush.FadeTail(t, T_End, 0.30f);

            if (PreviewDummies) DrawPreviewDummies(p, t, fade);

            DrawCharge(p, t, fade);
            DrawSwing(p, t, fade);
            if (t >= 0.30f && t < T_Hit) DrawDragonFlight(p, t);
            if (t >= T_Hit - 0.02f) DrawImpactAndAftermath(p, t, fade);
            DrawAmbientEmbers(p, t, fade);
        }

        // ---------- 1. 蓄势：聚焰 + 刀身火线 ----------
        private void DrawCharge(PxPainter p, float t, float fade)
        {
            float k = PxMath.Smooth(0.01f, 0.16f, t) * (1f - PxMath.Smooth(T_Launch, T_Launch + 0.08f, t));
            if (k <= 0.02f) return;

            // 刀位（施法者前伸的手）：聚焰涡流向刀柄/刀尖收拢
            float bx = 16f, by = -40f;
            for (int i = 0; i < 14; i++)
            {
                float ph = PxStick.H(i, 11) * 6.283f;
                float orb = 26f + 8f * PxStick.H(i, 17);
                float ang = ph + t * (9f + 3f * PxStick.H(i, 23));
                float pull = PxMath.Seg(t, 0.02f + 0.012f * (i % 5), T_WindEnd);
                float rr = orb * (1f - 0.78f * pull);
                float px = bx + (float)Math.Cos(ang) * rr;
                float py = by + 8f + (float)Math.Sin(ang) * rr * 0.62f;
                uint col = i % 3 == 0 ? C_Hot : i % 3 == 1 ? C_Yellow : C_Orange;
                p.Dot(px, py, col, (0.55f + 0.40f * pull) * k);
                if (i % 4 == 0) p.Glow(px, py, 3.5f, C_Orange, 0.20f * k);
            }

            // 脚下向刀柄上升的火星
            for (int i = 0; i < 8; i++)
            {
                float u = PxMath.Fract(t * 1.3f + i * 0.17f);
                float sx = -14f + 30f * PxStick.H(i, 31);
                float sy = 0f - u * 40f;
                p.Dot(sx + (1f - u) * 8f, sy, i % 2 == 0 ? C_Amber : C_Orange, 0.75f * k * (1f - 0.5f * u));
            }

            // 刀身火线（挥击前越来越亮）：绕刀位的月牙弧火，从后上方蓄到前上方
            float charge = PxMath.Smooth(0.06f, T_WindEnd, t) * k;
            if (charge > 0.02f)
            {
                float bx2 = 15f, by2 = -34f;
                float a0 = -2.35f, a1 = -0.55f;
                float r = 34f + 6f * charge;
                p.Glow(bx2, by2, 15f + 12f * charge, C_Orange, 0.34f * charge);
                PxStick.Crescent(p, bx2, by2, r, a0, a1, 7.5f + 3.5f * charge, 0.78f,
                    C_Hot, C_Orange, C_Dark, 0.85f * charge, 2, 0.12f, 0.5f);
                PxStick.Crescent(p, bx2, by2 + 2f, r - 6f, a0 + 0.25f, a1 - 0.15f, 4.2f + 2f * charge, 0.74f,
                    C_White, C_Yellow, C_Red, 0.75f * charge);
                float tx2 = bx2 + (float)Math.Cos(a1 - 0.2f) * (r - 2f);
                float ty2 = by2 + (float)Math.Sin(a1 - 0.2f) * (r - 2f) * 0.78f;
                p.Glow(tx2, ty2, 7f + 5f * charge, C_Hot, 0.60f * charge);
                p.Circle(tx2, ty2, 1.8f + 1.4f * charge, C_White, 0.95f * charge);
            }
        }

        // ---------- 2. 挥击：弯月斩弧 + smear 残影 + 速度线 + 白闪 ----------
        private void DrawSwing(PxPainter p, float t, float fade)
        {
            if (t < T_WindEnd || t > 0.86f) return;
            float age = t - T_WindEnd;
            float grow = PxMath.Seg(t, T_WindEnd, T_Launch);
            float outK = 1f - PxMath.Smooth(T_Hit - 0.10f, T_Hit + 0.06f, t);
            float k = outK * fade;
            if (k <= 0.02f) return;

            // 弧心在施法者身前，半径 ~42px；从头顶后上方(-2.35rad) 劈到身前下方(0.55rad)
            float cx = 5f, cy = -32f, R = 42f;
            float a0 = -2.35f, a1 = PxMath.Lerp(-2.35f, 0.62f, PxMath.OutCubic(grow));
            // 月牙弧刃（多层 + smear 残影）
            PxStick.Crescent(p, cx, cy, R + 3.5f, a0, a1, 12f, 0.86f, C_Yellow, C_Orange, C_Ink, 0.90f * k, 5, 0.11f, 0.52f);
            PxStick.Crescent(p, cx, cy, R, a0, a1, 11f, 0.86f, C_Hot, C_Red, C_Dark, 0.98f * k, 4, 0.10f, 0.5f);
            PxStick.Crescent(p, cx, cy, R - 3f, a0 + 0.1f, a1 - 0.06f, 7f, 0.86f, C_White, C_Yellow, C_Orange, 0.95f * k, 3, 0.09f, 0.48f);
            PxStick.Crescent(p, cx, cy, R - 6f, a0 + 0.28f, a1 - 0.14f, 3.6f, 0.86f, C_White, C_Hot, C_Amber, 0.92f * k, 2, 0.08f, 0.45f);
            // 弧端亮点（刀尖发力点）
            float tx = cx + (float)Math.Cos(a1) * (R - 2f);
            float ty = cy + (float)Math.Sin(a1) * (R - 2f) * 0.86f;
            p.Glow(tx, ty, 16f, C_Orange, 0.60f * k);
            p.Circle(tx, ty, 3.6f, C_Hot, 0.95f * k);
            p.Circle(tx, ty, 1.9f, C_White, k);

            // 速度线：沿刀弧切向射出
            float slK = PxMath.Seg(t, T_Launch - 0.05f, T_Launch) * (1f - PxMath.Smooth(0.55f, 0.78f, t));
            if (slK > 0.02f)
            {
                PxStick.SpeedLines(p, 26f, -34f, 1f, 0.12f, 74f, 30f, 8, 97, C_Amber, 0.55f * slK);
                PxStick.SpeedLines(p, 12f, -52f, 1f, -0.10f, 64f, 26f, 5, 131, C_Orange, 0.45f * slK);
            }

            // 发力白闪帧（0.32~0.38s）：刀尖/弧前爆一点白hot
            float flash = PxStick.Hit(t, T_Launch - 0.015f, 0.020f, 0.10f);
            if (flash > 0.02f)
            {
                p.Glow(tx + 8f, ty - 2f, 26f, C_Yellow, 0.55f * flash);
                p.Circle(tx + 10f, ty - 2f, 6.5f * flash + 1f, C_Hot, 0.85f * flash);
                p.Circle(tx + 10f, ty - 2f, 3.0f * flash + 0.5f, C_White, 0.95f * flash);
                PxStick.Rays(p, tx + 10f, ty - 2f, 6f, 28f + 10f * flash, 8, -1.2f, 1.2f, 151, C_Yellow, 0.55f * flash, 1f, 0.25f);
            }
        }

        private static float Mathf_Max(float a, float b) { return a > b ? a : b; }

        // ---------- 3. 火龙飞行：龙首 + 刀气长带龙身 + 焰舌 + 火星 + 拖尾残影 ----------
        private void DrawDragonFlight(PxPainter p, float t)
        {
            float uFly = PxMath.Clamp((t - T_Launch) / (T_Hit - T_Launch));
            float hx, hy;
            HeadAt(t, out hx, out hy);
            float headAng = HeadAngle(t);

            // 龙身脊线：沿龙首轨迹回溯（u 后退 0.92），尾端从刀弧拉出 => 龙身就是刀气拉出的长带
            const int N = 24;
            float[] sx = new float[N + 1];
            float[] sy = new float[N + 1];
            float[] sw = new float[N + 1];
            float bodyLen = PxMath.Clamp(0.28f + 0.85f * PxMath.OutQuad(uFly), 0f, 1f);
            float lag = 0.95f * bodyLen;
            for (int i = 0; i <= N; i++)
            {
                float s = i / (float)N;
                float tt = t - s * lag * (T_Hit - T_Launch);
                if (tt < T_Launch) tt = T_Launch;
                float x, y;
                HeadAt(tt, out x, out y);
                // 行波摆动：越靠尾越明显，整条龙身呈流动 S 形
                y += (float)Math.Sin(s * 7.0f - t * 20f) * 5.2f * s;
                x += (float)Math.Sin(s * 4.3f + t * 12f) * 2.1f * s;
                sx[i] = x; sy[i] = y;
                // 粗细：颈粗 → 身中段饱满 → 尾尖收成焰丝
                float prof = (float)Math.Sin(Math.PI * PxMath.Clamp(0.10f + s * 0.88f));
                sw[i] = 1.0f + 12.5f * (float)Math.Pow(prof, 0.68f) * (s < 0.14f ? 1.16f : 1f);
            }

            // 拖尾残影（速度感）：整条龙身后方叠两层渐弱高光带
            for (int g = 3; g >= 1; g--)
            {
                float ox = -g * 5.0f, oy = g * 1.0f;
                for (int i = N - 1; i >= 1; i -= 2)
                {
                    float k = (1f - i / (float)N) * 0.26f / g;
                    p.Line(sx[i] + ox, sy[i] + oy, sx[Math.Max(0, i - 2)] + ox, sy[Math.Max(0, i - 2)] + oy,
                        g == 1 ? C_Orange : g == 2 ? C_Red : C_Dark, k);
                }
            }

            // 龙身五层：墨红描边 → 深红 → 赤红 → 橙焰 → 亮黄/白热芯
            for (int pass = 0; pass < 5; pass++)
            {
                uint col = pass == 0 ? C_Ink : pass == 1 ? C_Dark : pass == 2 ? C_Red : pass == 3 ? C_Orange : C_Yellow;
                float mul = pass == 0 ? 1f : pass == 1 ? 0.86f : pass == 2 ? 0.70f : pass == 3 ? 0.50f : 0.27f;
                float oy = pass == 0 ? 0f : pass <= 2 ? 0f : pass == 3 ? -1.0f : -1.8f;
                for (int i = 0; i < N; i++)
                {
                    float w0 = sw[i] * mul, w1 = sw[i + 1] * mul;
                    float x0 = sx[i], y0 = sy[i] + oy, x1 = sx[i + 1], y1 = sy[i + 1] + oy;
                    int layers = Math.Max(1, (int)((w0 + w1) * 0.5f));
                    for (int l = 0; l < layers; l++)
                    {
                        float off = (l - (layers - 1) * 0.5f) * 1.0f;
                        p.Line(x0, y0 + off, x1, y1 + off, col, pass == 0 ? 0.90f : (pass == 4 ? 0.85f : 0.95f));
                    }
                }
            }
            // 白热芯线（靠头部更亮更长）
            for (int i = 0; i < N * 2 / 3; i++)
            {
                float k = 1f - i / (float)(N * 2 / 3);
                p.Line(sx[i], sy[i] - 2.2f, sx[i + 1], sy[i + 1] - 2.2f, C_Hot, 0.92f * k);
                p.Line(sx[i], sy[i] - 1.4f, sx[i + 1], sy[i + 1] - 1.4f, C_White, 0.72f * k * k);
            }

            // 背脊焰舌：沿身每 2 节向上/向后舔出，越靠尾越长（行波摆动）
            for (int i = 2; i < N - 1; i += 2)
            {
                float s = i / (float)N;
                float h = (11f + 10f * s) * (0.74f + 0.36f * (float)Math.Sin(t * 23f + i * 1.7f));
                PxArtBrush.Flame(p, sx[i], sy[i] - sw[i] * 0.42f, h, 5.4f + 3.0f * s, -5f - 4f * s,
                    2.8f, t, 40 + i, C_Dark, C_Orange, C_Yellow, 0.90f);
            }
            // 腹侧倒刺焰片（朝下略后掠，红橙两笔）
            for (int i = 3; i < N - 1; i += 3)
            {
                float s = i / (float)N;
                float bx = sx[i], by = sy[i] + sw[i] * 0.40f;
                float len = 4.0f + 4.5f * s;
                p.Line(bx, by, bx - len * 0.9f, by + len * 0.72f + 1.6f * (float)Math.Sin(t * 18f + i), C_Dark, 0.86f);
                p.Line(bx, by, bx - len * 0.62f, by + len * 0.50f, C_Orange, 0.88f);
                p.Line(bx, by, bx - len * 0.30f, by + len * 0.26f, C_Yellow, 0.80f);
            }
            // 尾端三股收尾焰丝（龙尾散成火丝）
            {
                float tx0 = sx[N], ty0 = sy[N];
                for (int i = 0; i < 3; i++)
                {
                    float ang = 2.55f + i * 0.42f + 0.18f * (float)Math.Sin(t * 17f + i);
                    float ln = 14f + 7f * PxStick.H(i, 301);
                    PxArtBrush.Flame(p, tx0 + (float)Math.Cos(ang) * ln * 0.5f, ty0 + 2f + (float)Math.Sin(ang) * ln * 0.24f,
                        ln, 5.0f, -5f, 2.2f, t, 310 + i, C_Dark, C_Orange, C_Yellow, 0.85f);
                }
            }

            // 龙首（咬合前微张；本体在 DrawHead 里画）
            DrawDragonHead(p, hx, hy, headAng, t);

            // 尾端散落的火星/碎屑
            float tailX = sx[N], tailY = sy[N];
            for (int i = 0; i < 12; i++)
            {
                float age = PxMath.Fract(t * 1.9f + i * 0.13f);
                float vx = -12f - 26f * PxStick.H(i, 51);
                float vy = -14f + 24f * PxStick.H(i, 53);
                float px = tailX + vx * age;
                float py = tailY + vy * age + 10f * age * age;
                uint col = i % 3 == 0 ? C_Hot : i % 3 == 1 ? C_Yellow : C_Orange;
                p.Dot(px, py, col, 0.85f * (1f - age));
                if (i % 4 == 0) p.Dot(px - 0.8f, py + 0.6f, C_Dark, 0.5f * (1f - age));
            }
            // 龙首周围飞散的火屑速度线
            for (int i = 0; i < 6; i++)
            {
                float yy = hy + PxStick.HS(i, 61) * 12f;
                float len = 10f + 14f * PxStick.H(i, 67);
                p.Line(hx - 18f - len, yy, hx - 18f, yy, i % 2 == 0 ? C_Amber : C_Orange, 0.55f);
            }
        }

        private float HeadAngle(float pT)
        {
            float x0, y0, x1, y1;
            HeadAt(Mathf_Max(T_Launch, pT - 0.03f), out x0, out y0);
            HeadAt(pT, out x1, out y1);
            float dx = x1 - x0, dy = y1 - y0;
            if (Math.Abs(dx) < 0.001f && Math.Abs(dy) < 0.001f) return 0f;
            return (float)Math.Atan2(dy, dx);
        }

        /// <summary>龙首：楔形吻部 + 上颚/下颚（命中前张开咬合）+ 后掠双角 + 鬃焰 + 龙眼 + 獠牙 + 长须。</summary>
        private void DrawDragonHead(PxPainter p, float pX, float pY, float pAng, float pT)
        {
            float ca = (float)Math.Cos(pAng), sa = (float)Math.Sin(pAng);
            float open = 0.55f + 0.45f * (float)Math.Sin(pT * 26f);
            float jaw = open;

            // 局部点 → 画布
            Func<float, float, float[]> Tf = (lx, ly) =>
            {
                float rx = lx * ca - ly * sa + pX;
                float ry = lx * sa + ly * ca + pY;
                return new[] { rx, ry };
            };
            Func<float[], float, float, uint, float, float, bool> PolyAt = (pts, scale, _unused, col, alpha, _u2) =>
            {
                int n = pts.Length / 2;
                var arr = new float[n][];
                for (int i = 0; i < n; i++)
                {
                    float lx = pts[i * 2] * scale, ly = pts[i * 2 + 1] * scale;
                    float rx = lx * ca - ly * sa + pX;
                    float ry = lx * sa + ly * ca + pY;
                    arr[i] = new[] { rx, ry };
                }
                p.Poly(arr, col, alpha);
                return true;
            };

            // 后掠龙角（两根，深红→橙渐变折线）
            float[] horn1 = { -4f, -10f, -16f, -25f, -31f, -28f, -22f, -21f, -8f, -7f };
            float[] horn2 = { -8f, -6f, -25f, -17f, -35f, -17f, -26f, -11f, -11f, -3f };
            PolyAt(horn1, 1.15f, 0f, C_Ink, 1f, 0f);
            PolyAt(horn2, 1.15f, 0f, C_Ink, 1f, 0f);
            PolyAt(horn1, 0.86f, 0f, C_Dark, 1f, 0f);
            PolyAt(horn2, 0.86f, 0f, C_Dark, 1f, 0f);
            PolyAt(horn1, 0.40f, 0f, C_Orange, 0.95f, 0f);
            PolyAt(horn2, 0.40f, 0f, C_Orange, 0.95f, 0f);
            // 鬃焰（颈后三簇）
            PxArtBrush.Flame(p, pX - 8f * ca, pY - 3f, 15f, 6.5f, -9f, 2f, pT, 211, C_Dark, C_Orange, C_Yellow, 0.85f);
            PxArtBrush.Flame(p, pX - 12f * ca, pY + 4f, 12f, 5.5f, -8f, 2f, pT, 217, C_Dark, C_Red, C_Amber, 0.80f);

            // 上颚（主头轮廓）：吻尖朝 +x
            float[] upper = { -10f, -8f, 0f, -11f, 10f, -8f, 20f, -4f, 22f, 0f, 18f, 3f, 8f, 3f, -1f, 4f, -10f, 5f };
            const float HS = 1.26f; // 龙首整体放大倍数，保证小屏也能看清吻/角/颚/眼
            PolyAt(upper, 1.16f * HS, 0f, C_Ink, 1f, 0f);
            PolyAt(upper, 1.0f * HS, 0f, C_Red, 1f, 0f);
            PolyAt(new float[] { -4f, -6f, 4f, -8f, 13f, -5f, 18f, -2f, 8f, -1f, -2f, -1f }, HS, 0f, C_Orange, 1f, 0f);
            PolyAt(new float[] { 0f, -4f, 8f, -5f, 14f, -2.5f, 6f, -1.5f }, HS, 0f, C_Yellow, 1f, 0f);
            PolyAt(new float[] { 4f, -3f, 9f, -3.6f, 12f, -2f, 6f, -1.6f }, HS, 0f, C_Hot, 1f, 0f);

            // 下颚：绕颚铰点 (-2, 3) 下张（open 越大张越开），命中前咬合
            float ja = 0.12f + 0.48f * jaw;
            float jc = (float)Math.Cos(ja), js = (float)Math.Sin(ja);
            float[] lower0 = { -4f, 2f, 8f, 2f, 18f, 4f, 16f, 9f, 6f, 10f, -4f, 8f };
            const float LS = HS;
            var lowerA = new float[6][];
            var lowerB = new float[6][];
            var lowerC = new float[6][];
            for (int i = 0; i < 6; i++)
            {
                float lx = lower0[i * 2] * LS, ly = lower0[i * 2 + 1] * LS;
                float jx = lx * jc + ly * js - 2f * LS, jy = -lx * js + ly * jc + 3f * LS;
                float rx = jx * ca - jy * sa + pX, ry = jx * sa + jy * ca + pY;
                lowerA[i] = new[] { rx, ry };
                lowerB[i] = new[] { rx + 0.6f, ry + 0.5f };
                lowerC[i] = new[] { rx, ry };
            }
            p.Poly(lowerA, C_Ink, 1f);
            // 内缩一圈的下颚主体（赤红→橙）
            var lowerInner = new float[6][];
            for (int i = 0; i < 6; i++) lowerInner[i] = new[] { pX + (lowerA[i][0] - pX) * 0.84f, pY + (lowerA[i][1] - pY) * 0.84f + 0.8f };
            p.Poly(lowerInner, C_Red, 1f);
            // 下颚暖芯（小一号近似）
            var lowerHot = new float[6][];
            for (int i = 0; i < 6; i++)
            {
                lowerHot[i] = new[] { pX + (lowerA[i][0] - pX) * 0.70f, pY + (lowerA[i][1] - pY) * 0.70f + 2.5f };
            }
            p.Poly(lowerHot, C_Orange, 1f);

            // 口腔火芯（上下颚之间的亮团，张口越大越亮）
            float[] mouth = Tf(11f * HS, 4f * HS);
            float mouthR = 3.6f + 3.0f * jaw;
            p.Glow(mouth[0], mouth[1], mouthR * 2.6f, C_Orange, 0.55f);
            p.Circle(mouth[0], mouth[1], mouthR, C_Yellow, 0.95f);
            p.Circle(mouth[0] + 0.8f, mouth[1], mouthR * 0.55f, C_White, 0.95f);

            // 獠牙（上颚三颗、下颚两颗，白热）
            float[][] fangUp = { Tf(10f * HS, 2.4f * HS), Tf(15f * HS, 1.4f * HS), Tf(18.5f * HS, 0.4f * HS) };
            for (int i = 0; i < fangUp.Length; i++)
            {
                float[] f = fangUp[i];
                p.Line(f[0], f[1], f[0] + (ca * 1.4f), f[1] + sa * 1.4f + 2.8f, C_White, 0.95f);
            }
            float[] fl = Tf(12f * HS, (6.5f + 3f * jaw) * HS);
            p.Line(fl[0], fl[1], fl[0] + ca * 1.2f, fl[1] + sa * 1.2f - 2.4f, C_Hot, 0.92f);

            // 龙眼：金白眼 + 赤瞳竖芯，稍靠上颚
            float[] eye = Tf(7.0f * HS, -4.2f * HS);
            p.Circle(eye[0], eye[1], 3.0f, C_Ink, 1f);
            p.Circle(eye[0], eye[1], 2.3f, C_Yellow, 1f);
            p.Circle(eye[0] + ca * 0.5f, eye[1] + sa * 0.5f, 1.2f, C_White, 1f);
            p.Dot(eye[0] + 0.4f, eye[1], C_Red, 1f);

            // 龙须 / 鼻息：自吻端向两侧飘出的细焰丝
            for (int i = 0; i < 4; i++)
            {
                float[] w0 = Tf((20f - i * 1.5f) * HS, (-1f + i * 1.2f) * HS);
                float wl = 10f + i * 4f;
                float wob = (float)Math.Sin(pT * 18f + i * 1.3f) * 2.4f;
                p.Line(w0[0], w0[1], w0[0] - wl * 0.72f, w0[1] + wl * 0.30f + wob, i % 2 == 0 ? C_Hot : C_Yellow, 0.80f);
            }
            // 吻端鼻息火星
            float[] nose = Tf(23f * HS, 0.5f * HS);
            p.Glow(nose[0], nose[1], 8f, C_Orange, 0.45f);
            for (int i = 0; i < 3; i++)
                p.Dot(nose[0] + 3f + i * 2.2f, nose[1] - 1f + i * 1.1f, C_Yellow, 0.75f);
        }

        // ---------- 4. 命中爆炸 + 余烬收尾 ----------
        private void DrawImpactAndAftermath(PxPainter p, float t, float fade)
        {
            float age = t - T_Hit;
            if (age < -0.02f) return;
            float cx = HitX, cy = HitY;
            float hk = PxMath.Clamp(age / 0.55f); // 爆点进度

            // 命中瞬间：龙首在此咬合/炸开（前 0.10s 仍有龙首残影向前顶出）
            if (age < 0.12f)
            {
                float k = 1f - age / 0.12f;
                float bite = PxMath.Smooth(0f, 0.05f, age);
                float ox = 8f * (1f - k) * 3f;
                DrawDragonHead(p, cx - 2f + ox, cy, 0.18f * (1f - bite), t);
            }

            if (age >= 0f)
            {
                // ① 白热冲击帧（0~0.06s）：爆心白闪 + 放射白hot尖刺
                float flash = PxStick.Hit(age, 0f, 0.012f, 0.075f);
                if (flash > 0.02f)
                {
                    p.Glow(cx, cy, 46f, C_Hot, 0.65f * flash);
                    p.Circle(cx, cy, 19f * flash + 3f, C_Hot, 1f);
                    p.Circle(cx, cy, 10f * flash + 1.5f, C_White, 1f);
                    PxStick.Rays(p, cx, cy, 8f, 42f + 16f * flash, 12, 0f, 6.283f, 331, C_White, 0.75f * flash, 1f, 0.22f);
                }

                // ② 红橙黄白四层爆焰（0~0.40s 先涨后收）
                float grow = PxMath.OutCubic(PxMath.Seg(age, 0f, 0.12f));
                float shrink = 1f - PxMath.Seg(age, 0.13f, 0.44f);
                float r = 36f * grow * shrink;
                if (r > 0.8f)
                {
                    p.Glow(cx, cy, r * 2.2f, C_Orange, 0.42f * shrink);
                    // 不规则爆焰云瓣（6 瓣，不是规则星爆）
                    for (int i = 0; i < 6; i++)
                    {
                        float a = i * 1.047f + 0.35f + PxStick.HS(13, i) * 0.3f;
                        float rr = r * (0.62f + 0.28f * PxStick.H(i, 19));
                        float px = cx + (float)Math.Cos(a) * r * 0.46f;
                        float py = cy + (float)Math.Sin(a) * r * 0.44f;
                        p.Circle(px, py, rr * 0.62f, C_Dark, 1f);
                        p.Circle(px - 0.5f, py - 0.6f, rr * 0.46f, C_Red, 1f);
                        p.Circle(px - 0.8f, py - 1.0f, rr * 0.30f, C_Orange, 1f);
                        if (rr > 9f) p.Circle(px - 1f, py - 1.4f, rr * 0.15f, C_Yellow, 1f);
                    }
                    p.Circle(cx, cy, r * 0.50f, C_Orange, 1f);
                    p.Circle(cx - 0.6f, cy - 0.8f, r * 0.34f, C_Yellow, 1f);
                    if (r > 6f) p.Circle(cx - 0.8f, cy - 1.0f, r * 0.19f, C_Hot, 1f);
                    if (r > 11f) p.Circle(cx - 0.8f, cy - 1.2f, r * 0.095f, C_White, 1f);
                }

                // ③ 放射火舌尖刺（12 根，前 0.28s 外射）
                float spikeK = PxMath.Seg(age, 0.01f, 0.05f) * (1f - PxMath.Seg(age, 0.12f, 0.30f));
                if (spikeK > 0.02f)
                {
                    for (int i = 0; i < 12; i++)
                    {
                        float a = i * 0.5236f + PxStick.HS(23, i) * 0.18f;
                        float r0 = 8f + 12f * PxMath.Seg(age, 0f, 0.10f);
                        float r1 = r0 + (16f + 18f * PxStick.H(i, 29)) * PxMath.Seg(age, 0f, 0.08f);
                        float ca = (float)Math.Cos(a), sa = (float)Math.Sin(a);
                        p.Line(cx + ca * r0, cy + sa * r0 * 0.9f, cx + ca * r1, cy + sa * r1 * 0.9f, C_Red, 0.85f * spikeK);
                        p.Line(cx + ca * r0, cy + sa * r0 * 0.9f, cx + ca * (r0 + (r1 - r0) * 0.7f), cy + sa * (r0 + (r1 - r0) * 0.7f) * 0.9f, C_Orange, 0.90f * spikeK);
                        p.Line(cx + ca * r0, cy + sa * r0 * 0.9f, cx + ca * (r0 + (r1 - r0) * 0.4f), cy + sa * (r0 + (r1 - r0) * 0.4f) * 0.9f, C_Hot, 0.90f * spikeK);
                    }
                }

                // ④ 冲击波环：地面椭圆环 + 横向气浪弧，0~0.45s 扩散淡出
                float ringK = PxMath.Seg(age, 0f, 0.04f) * (1f - PxMath.Seg(age, 0.16f, 0.46f));
                if (ringK > 0.02f)
                {
                    float q = PxMath.OutCubic(PxMath.Seg(age, 0f, 0.42f));
                    float rx = 14f + 48f * q;
                    PxStick.Ring(p, cx, 1f, rx, rx * 0.30f, 2.4f, C_Yellow, 0.72f * ringK, 0f, 0f, 0);
                    PxStick.Ring(p, cx, 1f, rx * 0.72f, rx * 0.22f, 1.8f, C_Orange, 0.62f * ringK, 0f, 0f, 0);
                    PxStick.Ring(p, cx, cy, rx * 0.82f, rx * 0.62f, 2.0f, C_Hot, 0.55f * ringK, 0f, 0f, 0);
                    PxStick.Ring(p, cx, cy, rx * 0.55f, rx * 0.42f, 1.4f, C_White, 0.45f * ringK, 0f, 0f, 0);
                    // 横向气浪弧（左右两撇）
                    PxStick.Arc(p, cx - rx * 0.4f, cy, rx * 0.9f, -0.75f, 0.75f, C_Amber, 0.50f * ringK, 1.6f);
                    PxStick.Arc(p, cx + rx * 0.4f, cy, rx * 0.9f, 2.39f, 3.89f, C_Amber, 0.50f * ringK, 1.6f);
                }

                // ⑤ 爆点火星/碎屑四射（0~0.75s）
                for (int i = 0; i < 34; i++)
                {
                    float life = 0.34f + 0.42f * PxStick.H(i, 101);
                    float fa = age / life;
                    if (fa <= 0f || fa >= 1f) continue;
                    float ang = PxStick.H(i, 103) * 6.283f;
                    float spd = 34f + 66f * PxStick.H(i, 107);
                    float px = cx + (float)Math.Cos(ang) * spd * fa;
                    float py = cy + (float)Math.Sin(ang) * spd * fa * 0.82f + 42f * fa * fa;
                    uint col = i % 4 == 0 ? C_White : i % 4 == 1 ? C_Yellow : i % 4 == 2 ? C_Orange : C_Red;
                    float a = (1f - fa) * (1f - fa);
                    p.Dot(px, py, col, 0.95f * a);
                    if (i % 3 == 0)
                    {
                        p.Line(px, py, px - (float)Math.Cos(ang) * 4.5f, py - (float)Math.Sin(ang) * 3.4f, col, 0.55f * a);
                        p.Dot(px - 1f, py + 0.8f, C_Dark, 0.45f * a);
                    }
                }

                // ⑥ 烟团（0.08s 后从爆点腾起，慢散）
                float smokeAge = PxMath.Seg(age, 0.08f, 0.95f);
                if (smokeAge > 0.01f && smokeAge < 1f)
                {
                    float sk = (1f - smokeAge) * (1f - smokeAge * 0.2f) * fade;
                    for (int i = 0; i < 7; i++)
                    {
                        float a = PxStick.H(i, 113) * 6.283f;
                        float rad = 8f + 22f * smokeAge * (0.5f + 0.5f * PxStick.H(i, 127));
                        float px = cx + (float)Math.Cos(a) * rad;
                        float py = cy - 2f + (float)Math.Sin(a) * rad * 0.55f - 24f * smokeAge;
                        float rr = 6f + 10f * smokeAge + 4f * PxStick.H(i, 131);
                        uint c = i % 3 == 0 ? C_Char : i % 3 == 1 ? C_Smoke : C_Ash;
                        p.Disc(px, py, rr, c, 0.42f * sk);
                        p.Disc(px - 1.2f, py - 1.2f, rr * 0.62f, C_Ash, 0.26f * sk);
                        // 烟团内部残留的火芯（早段亮）
                        if (smokeAge < 0.55f)
                            p.Disc(px + 1f, py + 2f, rr * 0.42f, C_Red, 0.80f * sk * (1f - smokeAge / 0.55f));
                        if (smokeAge < 0.30f)
                            p.Disc(px + 1.4f, py + 2.6f, rr * 0.22f, C_Orange, 0.85f * sk * (1f - smokeAge / 0.30f));
                    }
                    // 上升烟丝
                    for (int i = 0; i < 4; i++)
                    {
                        float u = PxMath.Fract(age * 0.45f + i * 0.27f);
                        PxArtBrush.Smoke(p, cx + (i - 1.5f) * 10f, cy - 6f, u, 0.58f * fade, 140 + i, C_Smoke, 30f);
                    }
                }

                // ⑦ 龙躯余烬收束：命中后 0.05~0.45s 龙身自尾向头碎成焰屑（用与飞行同轨迹的残段）
                if (age > 0.02f && age < 0.48f)
                {
                    float dk = 1f - PxMath.Seg(age, 0.20f, 0.48f);
                    float remain = 1f - PxMath.Seg(age, 0.02f, 0.30f);
                    float hx, hy;
                    HeadAt(T_Hit - 0.01f, out hx, out hy);
                    for (int i = 0; i < 14; i++)
                    {
                        float s = (i + 0.5f) / 14f;
                        if (s > remain * 1.15f) continue;
                        float tt = T_Hit - 0.01f - s * 0.46f * 0.62f;
                        float x, y;
                        HeadAt(tt, out x, out y);
                        float jx = PxStick.HS(i, 151) * 4f * (1f - remain + 0.2f);
                        float jy = -12f * age - 6f * PxStick.H(i, 157) * age;
                        p.Dot(x + jx, y + jy + (float)Math.Sin(age * 19f + i) * 2f, i % 3 == 0 ? C_Hot : i % 3 == 1 ? C_Yellow : C_Orange, 0.85f * dk);
                        if (i % 2 == 0) p.Dot(x + jx - 2f, y + jy + 1.5f, C_Dark, 0.55f * dk);
                    }
                    // 几枚上升火屑
                    for (int i = 0; i < 10; i++)
                    {
                        float a = PxStick.H(i, 163) * 6.283f;
                        float rr = 6f + 18f * PxStick.H(i, 167) * age * 2f;
                        float px = cx + (float)Math.Cos(a) * rr;
                        float py = cy - 18f * age - 10f * PxStick.H(i, 173) * age;
                        p.Dot(px, py, i % 2 == 0 ? C_Amber : C_Orange, 0.80f * dk);
                    }
                }
            }

            // ⑧ 余韵地火：爆点底部一圈残焰与灰烬飘落（0.5s~结束）
            float tailK = PxMath.Smooth(0.10f, 0.40f, age) * fade;
            if (tailK > 0.02f)
            {
                for (int i = 0; i < 5; i++)
                {
                    float fx = cx + (i - 2) * 7.5f + PxStick.HS(i, 181) * 2f;
                    float fh = (5f + 4f * PxStick.H(i, 191)) * (0.7f + 0.4f * (float)Math.Sin(t * 9f + i * 1.6f)) * tailK;
                    PxArtBrush.Flame(p, fx, 1.5f, fh, 5.0f, -1.5f, 1.2f, t, 200 + i, C_Deep, C_Red, C_Orange, 0.85f * tailK);
                }
                // 灰烬飘落
                for (int i = 0; i < 10; i++)
                {
                    float life = 0.7f + 0.45f * PxStick.H(i, 197);
                    float u = PxMath.Fract(age / life + PxStick.H(i, 199));
                    float ax = cx + (PxStick.HS(i, 211) * 26f) + (float)Math.Sin(t * 2.1f + i) * 3f;
                    float ay = cy - 18f + u * 34f;
                    p.Dot(ax, ay, i % 3 == 0 ? C_Ash : i % 3 == 1 ? C_Smoke : C_Orange, 0.62f * tailK * (1f - u * 0.6f));
                    if (i % 4 == 0) p.Line(ax, ay, ax - 1.6f, ay - 1.4f, C_Char, 0.55f * tailK);
                }
                // 中心余晖
                p.Glow(cx, cy, 24f, C_Orange, 0.20f * tailK * (1f - PxMath.Seg(age, 0.6f, 1.2f)));
                p.Ellipse(cx, 1.5f, 16f, 4f, C_Deep, 0.30f * tailK);
            }
        }

        // ---------- 环境火星 ----------
        private void DrawAmbientEmbers(PxPainter p, float t, float fade)
        {
            float k = PxMath.Smooth(0.02f, 0.12f, t) * fade;
            if (k <= 0.02f) return;
            for (int i = 0; i < 10; i++)
            {
                float speed = 0.35f + 0.35f * PxStick.H(i, 223);
                float u = PxMath.Fract(t * speed + PxStick.H(i, 227));
                float bx = -8f + 46f * PxStick.H(i, 229) + (float)Math.Sin(u * 7f + i) * 4f;
                float by = 2f - u * 46f - 18f * PxMath.Seg(t, T_Hit, T_Hit + 0.3f) * 0;
                float a = k * (1f - u) * 0.70f;
                p.Dot(bx, by, i % 2 == 0 ? C_Orange : C_Amber, a);
                if (i % 3 == 0) p.Dot(bx + 0.8f, by + 0.8f, C_Red, a * 0.7f);
            }
        }

        // =====================================================================
        // 离线预览用：火柴人施法者 + 靶子剪影（仅在 PreviewDummies 时绘制，不进实机）
        // =====================================================================
        private void DrawPreviewDummies(PxPainter p, float t, float fade)
        {
            // 施法者：沉身蓄势 → 0.34s 前倾劈出 → 收势
            float wind = PxMath.Smooth(0.02f, T_WindEnd, t) * (1f - PxMath.Smooth(T_WindEnd, T_Launch, t));
            float swing = PxMath.Smooth(T_WindEnd, T_Launch, t) * (1f - PxMath.Smooth(0.55f, 0.95f, t));
            float lean = 8f * wind + 26f * swing;
            float cx = 0f;
            uint col = C_Figure;
            // 头
            p.Circle(cx - 2f + lean * 0.25f, -47f, 5.2f, col, 1f);
            // 躯干
            p.Line(cx + lean * 0.10f, -41f, cx, -22f, col, 0.92f);
            p.Line(cx + lean * 0.14f, -40f, cx + 0.5f, -22f, col, 0.92f);
            // 双腿（弓步）
            p.Line(cx, -22f, cx - 9f - 3f * wind, -1f, col, 0.92f);
            p.Line(cx, -22f, cx + 10f + 5f * swing, -1f, col, 0.92f);
            p.Line(cx - 1f, -22f, cx - 10f - 3f * wind, -1f, col, 0.92f);
            p.Line(cx + 1f, -22f, cx + 11f + 5f * swing, -1f, col, 0.92f);
            // 持剑手臂 + 刀光：蓄势后拉上举 → 挥下前伸
            float hx = cx + 10f + 16f * swing - 12f * wind;
            float hy = -34f - 12f * wind - 12f * swing;
            p.Line(cx + lean * 0.15f, -37f, hx, hy, col, 0.92f);
            p.Line(cx + lean * 0.15f - 1f, -36f, hx, hy, col, 0.92f);
            // 长剑
            float sa = PxMath.Lerp(-2.35f, 0.65f, PxMath.Smooth(T_WindEnd, T_Launch, t));
            float sx2 = hx + (float)Math.Cos(sa) * 26f, sy2 = hy + (float)Math.Sin(sa) * 26f;
            p.Line(hx, hy, sx2, sy2, C_Ink, 0.95f);
            p.Line(hx, hy, sx2, sy2, t > T_Launch ? C_Orange : C_Char, 0.85f);
            if (t >= T_WindEnd && t < T_Hit + 0.1f)
                p.Line(hx, hy, hx + (float)Math.Cos(sa) * 17f, hy + (float)Math.Sin(sa) * 17f, C_Yellow, 0.85f * (1f - PxMath.Seg(t, T_Hit - 0.1f, T_Hit + 0.1f)));

            // 靶子剪影：命中帧被震退 + 白闪描边
            float hitAge = t - T_Hit;
            float recoil = hitAge > 0f ? 14f * PxMath.OutCubic(PxMath.Seg(hitAge, 0f, 0.22f)) : 0f;
            float tx = HitX + recoil;
            float ty = 0f;
            uint tc = C_Figure;
            p.Circle(tx + 1f, ty - 45f, 5.2f, tc, 1f);
            p.Line(tx, ty - 40f, tx, ty - 21f, tc, 0.92f);
            p.Line(tx + 1f, ty - 40f, tx + 1f, ty - 21f, tc, 0.92f);
            p.Line(tx, ty - 21f, tx - 6f, ty - 1f, tc, 0.92f);
            p.Line(tx, ty - 21f, tx + 7f, ty - 1f, tc, 0.92f);
            p.Line(tx - 1f, ty - 21f, tx - 7f, ty - 1f, tc, 0.92f);
            p.Line(tx + 1f, ty - 21f, tx + 8f, ty - 1f, tc, 0.92f);
            p.Line(tx - 5f, ty - 35f, tx - 13f, ty - 29f, tc, 0.92f);
            p.Line(tx + 5f, ty - 35f, tx + 12f, ty - 30f, tc, 0.92f);
            if (hitAge > 0f && hitAge < 0.16f)
            {
                float hk = 1f - hitAge / 0.16f;
                p.Line(tx - 4f, ty - 47f, tx + 6f, ty - 3f, C_White, 0.70f * hk);
                p.Line(tx + 7f, ty - 46f, tx - 4f, ty - 2f, C_Yellow, 0.60f * hk);
            }
        }
    }
}
