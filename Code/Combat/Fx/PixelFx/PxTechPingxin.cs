using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 平心·Still Heart（px-tech-pingxin）：WorldBox 单位逐帧动作重做。
    /// 母题：一团红光被压瘪、收成一条细线。
    /// 关键姿态链：拢手站立（预备：胸口红光团两拍搏动、雾环向内收拢）
    /// → 沉身蓄势（squash 压低、双臂内收）→ 发力压瘪（2~3 帧 Snap：双手下压、球身纵向塌扁，
    /// 内缩冲击环 + 白闪小定格 + 轻震屏）→ 收拢成短细红核（hold）→ 松手回弹（OutBack 回稳）
    /// → 红光化为一条横向平静暗红细带，余温淡尽（余韵淡出）。
    /// 动作方向与「上挑」类特效区分：本式全程内收、下压、横向收束，无外扩爆点。
    /// 104×96、原点 (52,84)、2.0s、30fps、贴地。
    /// </summary>
    public sealed class PxTechPingxin : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta("px-tech-pingxin", "平心·Still Heart",
            104, 96, 52, 84, 2.0f, 30, "ground");

        private const float Dur = 2.00f;
        private const float Deflate = 0.50f;   // 开始瘪身
        private const float Gather = 1.05f;    // 收成短细核
        private const float Band = 1.50f;      // 化为横向细带
        private const float Gone = 2.00f;
        private const float CrushAt = 0.53f;   // 压瘪发力拍
        private const float Cy = -19f;         // 胸火团中心（局部 y）

        private readonly uint[] _hot;
        private readonly uint _soot;
        private readonly uint _white;
        private readonly int _seed;
        private float _t;

        // WorldBox 单位骨架关键姿态：u, hx, hy, lean, aL1, aL2, aR1, aR2, lL1, lL2, lR1, lR2, scale
        private static readonly float[] PoseKeys =
        {
            0.000f, 0f, -14f, 5f, -44f, -36f, 44f, 36f, -8f, 8f, 8f, -8f, 1.00f, // 站立拢手
            0.100f, 0f, -15f, 4f, -50f, -32f, 50f, 32f, -8f, 8f, 8f, -8f, 1.03f, // 第一拍涨
            0.260f, 0f, -12f, -3f, -34f, -66f, 34f, 66f, -10f, 12f, 10f, -12f, 0.94f, // 第二拍后收
            0.400f, 0f, -10f, 7f, -36f, -76f, 36f, 76f, -10f, 12f, 10f, -12f, 0.88f, // 蓄势下压
            0.530f, 0f, -10f, 8f, -22f, -96f, 22f, -96f, -10f, 12f, 10f, -12f, 0.88f, // 发力压瘪
            0.600f, 0f, -11f, 6f, -24f, -88f, 24f, -88f, -10f, 12f, 10f, -12f, 0.90f, // 压紧定格
            0.750f, 0f, -13f, 3f, -30f, -60f, 30f, -60f, -8f, 10f, 8f, -10f, 0.97f, // 收束 hold
            0.840f, 0f, -14f, 2f, -34f, -18f, 34f, 18f, -7f, 8f, 7f, -8f, 1.02f,   // 回弹
            1.000f, 0f, -14f, 3f, -30f, -10f, 30f, 10f, -7f, 7f, 7f, -7f, 0.98f,   // 垂手静立
        };

        // 体温（0 灰 → 1 白热）：搏动渐热 → 压瘪到顶 → 冷却回暗
        private static readonly float[] HeatKeys =
        {
            0.000f, 0.25f, 0.100f, 0.35f, 0.260f, 0.50f, 0.400f, 0.62f,
            0.530f, 0.95f, 0.600f, 0.90f, 0.750f, 0.55f, 0.840f, 0.30f, 1.000f, 0.05f
        };

        private static readonly float[] AlphaKeys =
        {
            0.000f, 0.55f, 0.100f, 0.85f, 0.530f, 1.00f, 0.750f, 0.92f,
            0.900f, 0.55f, 1.000f, 0.00f
        };

        public PxTechPingxin(uint[] palette = null, int seed = 7)
        {
            var pal = palette ?? new[]
            {
                PxColor.Hex("#FFE6E0"), PxColor.Hex("#FFB0A0"), PxColor.Hex("#FF6A5A"),
                PxColor.Hex("#E8301E"), PxColor.Hex("#A81A12"), PxColor.Hex("#6A0F0A"),
                PxColor.Hex("#2A0605")
            };
            _hot = PxColor.Fit(pal, 7);
            _soot = PxColor.Hex("#3A1008");
            _white = PxColor.White;
            _seed = seed * 17 + 5;
        }

        public void Update(float dt) { _t += dt; }

        private static uint HeatColor(uint[] hot, float heat)
        {
            if (heat < 0.30f) return PxColor.Mix(hot[6], hot[5], heat / 0.30f);
            if (heat < 0.60f) return PxColor.Mix(hot[5], hot[4], (heat - 0.30f) / 0.30f);
            if (heat < 0.86f) return PxColor.Mix(hot[4], hot[2], (heat - 0.60f) / 0.26f);
            return PxColor.Mix(hot[2], hot[0], (heat - 0.86f) / 0.14f);
        }

        // ======================= 背层：地面余温 + 内收雾环 =======================

        public void DrawBack(PxPainter p)
        {
            // 脚下淡暗红灼痕，随余韵渐冷
            float cool = 1f - PxMath.Seg(Band, Gone, _t);
            PxCharBrush.Patch(p, 0f, -1f, 6f, 1.4f, 217, _soot, _soot, _hot[5],
                0.08f + 0.10f * cool);

            DrawMistRing(p, _t);
        }

        /// <summary>绕身热雾：自外往里塌，比火团先一步收束。</summary>
        private void DrawMistRing(PxPainter p, float t)
        {
            if (t > Gather + 0.05f) return;
            float u = PxMath.Smooth(0.22f, Gather, t);
            float r = PxMath.Lerp(17f, 7f, u);
            float mistK = 0.30f * PxMath.Smooth(0f, 0.18f, t)
                * (1f - PxMath.Smooth(Gather, Band, t));
            if (mistK <= 0.02f) return;

            p.Disc(0f, Cy, r, _hot[5], mistK * 0.55f);
            for (int i = 0; i < 14; i++)
            {
                float ang = PxStick.Tau * i / 14f + PxStick.H(_seed, i, 1) * 0.5f;
                float rr = r * (0.85f + 0.27f * PxStick.H(_seed, i, 2));
                float wob = (float)Math.Sin(t * 3.1f + PxStick.H(_seed, i, 3) * PxStick.Tau) * 0.8f;
                p.Dot((float)Math.Cos(ang) * rr + wob, Cy + (float)Math.Sin(ang) * rr * 0.62f,
                    _hot[4], mistK * 0.95f);
            }
        }

        // ======================= 前层：骨架 + 火团瘪收 + 细带余韵 =======================

        public void Draw(PxPainter p)
        {
            float t = _t, u = t / Dur;
            float heat = PxStick.Key(u, PxStick.Ease.InOut, HeatKeys);
            float alpha = PxStick.Key(u, PxStick.Ease.InOut, AlphaKeys);

            PxStick.Shake(t, CrushAt, 0.20f, 1.4f, _seed + 21, out float shx, out float shy);

            // 姿态残影（smear）：压瘪发力段 2~3 个错位骨架淡影
            float sm = PxMath.Seg(u, 0.460f, 0.520f) * (1f - PxMath.Seg(u, 0.600f, 0.700f));
            if (sm > 0.01f)
                PxStick.Smear(p, u, 0.070f, 3, 0.50f, uu => DrawFigureLayer(p, uu, 0.85f * sm, heat * 0.85f + 0.12f, shx, shy));

            if (alpha > 0.01f) DrawFigureLayer(p, u, alpha, heat, shx, shy);

            DrawOrb(p, t, shx, shy);

            // 内缩冲击环（瘪收瞬间：环径向内塌，不外扩）
            DrawImplodeRing(p, t, shx, shy);

            // 压瘪瞬间小冲击白闪
            PxStick.Impact(p, shx, Cy + shy, t, CrushAt, 11f, 0.85f, _white, _hot[2], _hot[1],
                _seed + 31, 8, 0.14f);

            DrawSettlingEmbers(p, t);
        }

        /// <summary>画一层骨架（heat 定色：灰 → 暗红 → 橙 → 白热）。</summary>
        private void DrawFigureLayer(PxPainter p, float u, float alpha, float heat, float shx, float shy)
        {
            PxStick.Figure pose = PxStick.SamplePose(u, PoseKeys);
            pose.Hx += shx;
            pose.Hy += shy;
            uint body = HeatColor(_hot, heat);
            uint core = heat > 0.45f ? (heat > 0.82f ? _hot[0] : _hot[1]) : 0u;
            PxStick.DrawFigure(p, pose, body, core, alpha, 2);
            if (heat > 0.50f)
                p.Glow(pose.Hx, pose.Hy - 6f * pose.Scale, 12f * pose.Scale, _hot[2], 0.20f * alpha);
        }

        /// <summary>
        /// 胸火团：两拍搏动 → 纵向瘪塌 → 收成短细核 → 横向暗红细带。
        /// 半径逐点扰动、不保持正圆；瘪下时漏出暗红丝。
        /// </summary>
        private void DrawOrb(PxPainter p, float t, float shx, float shy)
        {
            // —— 余韵细带（1.50 后）——
            float bandK = PxMath.Smooth(Band, Band + 0.15f, t)
                * (1f - PxMath.Smooth(Gone - 0.30f, Gone, t));
            if (bandK > 0.02f)
            {
                p.Glow(shx, Cy + 2f + shy, 5.5f, _hot[5], 0.14f * bandK);
                p.Line(shx - 4.5f, Cy + 2f + shy, shx + 4.5f, Cy + 2f + shy, _hot[4], 0.80f * bandK);
                p.Line(shx - 3.5f, Cy + 3f + shy, shx + 3.5f, Cy + 3f + shy, _hot[5], 0.55f * bandK);
                p.Px(shx - 2f, Cy + 2f + shy, _hot[3]);
                p.Px(shx + 2.5f, Cy + 2f + shy, _hot[3]);
            }

            // —— 火团本体（1.50 前）——
            float ballK = PxMath.Smooth(0f, 0.12f, t) * (1f - PxMath.Smooth(Gather, Band, t));
            if (ballK <= 0.02f || t >= Band) return;

            float beat1 = PxMath.Bump(t, 0.12f, 0.50f);
            float beat2 = PxMath.Bump(t, 0.58f, 0.95f);
            float pulse = Math.Max(beat1, beat2);
            float def = PxMath.Smooth(Deflate, Gather, t);
            float rx = PxMath.Lerp(7.5f, 3.0f, def);
            float ry = PxMath.Lerp(8.5f, 1.5f, def);
            float swell = 1f + 0.12f * pulse;

            p.Disc(shx, Cy + shy, rx * 0.72f * swell, _hot[4], 0.30f * ballK);
            p.Glow(shx, Cy + shy, rx * 0.6f * swell, _hot[3], 0.18f * ballK);

            // 边缘一圈：亮暗环交替（搏动纹理），左侧凹陷 + 噪声扰动
            for (int i = 0; i < 24; i++)
            {
                float a = (i / 24f) * PxStick.Tau;
                float dent = (float)Math.Cos(a) < -0.4f ? 0.78f : 1f;
                float rr = rx * swell * dent * (1f + 0.16f * PxMath.Noise(a * 3f + 5f, 31));
                float ex = shx + (float)Math.Cos(a) * rr;
                float ey = Cy + shy + (float)Math.Sin(a) * ry * swell;
                bool bright = (PxMath.Hash(i, 711) & 1) == 0;
                p.Dot(ex, ey, bright ? _hot[1] : _hot[5], 0.85f * ballK);
                p.Dot(shx + (ex - shx) * 0.86f, Cy + shy + (ey - Cy - shy) * 0.86f, _hot[2], 0.50f * ballK);
            }
            p.Px(shx, Cy + shy, _hot[2]);

            // 瘪下时漏出的两缕暗红丝
            if (def > 0.25f)
            {
                for (int i = 0; i < 2; i++)
                {
                    float sx = i == 0 ? -1f : 1f;
                    float x0 = shx + sx * 5f, y0 = Cy - 1f + shy;
                    float x1 = shx + sx * (7f + PxStick.H(_seed, i, 5) * 2f),
                          y1 = Cy + PxStick.HS(_seed, i, 6) * 3f + shy;
                    float x2 = shx + sx * (8f + PxStick.H(_seed, i, 7) * 2f),
                          y2 = Cy + PxStick.HS(_seed, i, 8) * 4f + shy;
                    p.Line(x0, y0, x1, y1, _hot[5], 0.70f * ballK * def);
                    p.Line(x1, y1, x2, y2, _hot[5], 0.55f * ballK * def);
                }
            }
        }

        /// <summary>内缩环：瘪收段由 30px 向内塌到 5px，暖色残环错拍一道。</summary>
        private void DrawImplodeRing(PxPainter p, float t, float shx, float shy)
        {
            float age = t - Deflate;
            if (age < 0f || age > 0.62f) return;
            float q = PxMath.Seg(age, 0f, 0.55f);
            if (q >= 1f) return;
            float e = 1f - PxMath.OutCubic(q);
            float rx = 30f * e + 5f * (1f - e);
            float a = (float)Math.Pow(1f - q, 1.2f);
            PxStick.Ring(p, shx, Cy + shy, rx, rx * 0.30f, 2.2f - 1.2f * q,
                q < 0.35f ? _hot[3] : _hot[5], a, 0.22f, 0f, 0);

            float q2 = PxMath.Seg(age - 0.07f, 0f, 0.55f);
            if (q2 > 0f && q2 < 1f)
            {
                float e2 = 1f - PxMath.OutCubic(q2);
                float rx2 = 30f * e2 + 5f * (1f - e2);
                PxStick.Ring(p, shx, Cy + shy, rx2, rx2 * 0.30f, 1.4f, _hot[4],
                    0.45f * (float)Math.Pow(1f - q2, 1.4f), 0.18f, 0.08f, 0);
            }
        }

        /// <summary>余韵：压瘪后几点暗红余烬缓缓沉落，收尾淡出。</summary>
        private void DrawSettlingEmbers(PxPainter p, float t)
        {
            if (t < CrushAt) return;
            float k = Math.Max(0.06f, 1f - PxMath.Seg(Band + 0.05f, Gone, t));
            for (int i = 0; i < 3; i++)
            {
                float age = t - CrushAt - 0.08f * i;
                if (age <= 0f) continue;
                float x = (i - 1) * 5f + PxStick.HS(_seed, i, 11) * 2f;
                float y = -2f - 6f * (1f - age) + age * 3f;
                p.Dot(x, y, _hot[5], 0.55f * k);
                if (age < 0.35f) p.Dot(x, y - 1f, _hot[3], 0.40f * k);
            }
        }
    }
}
