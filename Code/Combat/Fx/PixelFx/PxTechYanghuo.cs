using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 养火环·Kindling Ward（px-tech-yanghuo）：九律·薪火「脚下一圈温养环火，每节拍向外舔一圈小火舌」。
    /// 自绘重做（暖橙 7 阶，128×128 / 3.0s / 30fps / 贴地）。
    /// 分镜：起手脚下暗炭红点沿环逐段点亮 → 主体：一圈烧红的贴地环火 + 环上十六根低矮火舌随三拍呼吸明灭，
    /// 每一拍从环上向外「舔」出一圈外扩小火焰波（根落在环外面、尖端朝外），并甩出火星；中间偶发一记爆响火星
    /// → 收束：炭床压暗、环退成暗红、火舌缩到贴脚喘息 → 余韵：环上几点暗红火烬随拍逐一熄灭。
    /// </summary>
    public sealed class PxTechYanghuo : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta("px-tech-yanghuo", "养火环·Kindling Ward",
            128, 128, 64, 112, 3f, 30, "ground");

        private const float Dur = 3f;
        private const float RingX = 0f, RingY = -4f;
        private const float RingRx = 30f, RingRy = 10f;

        // 三拍呼气起点（秒）：每拍先 0.12s 蓄缩、再 0.30s 向外舔出一圈火舌
        private static readonly float[] Beats = { 0.30f, 1.20f, 2.10f };
        private const float BeatSpan = 0.52f;
        private const float PopAt = 1.42f;          // 偶发爆响火星

        // 暖橙 7 阶（roster palette 由暗到亮）
        private static readonly uint C0 = PxColor.Hex("#2A140C");
        private static readonly uint C1 = PxColor.Hex("#5C2A12");
        private static readonly uint C2 = PxColor.Hex("#9A4A1E");
        private static readonly uint C3 = PxColor.Hex("#D97A33");
        private static readonly uint C4 = PxColor.Hex("#F2A95C");
        private static readonly uint C5 = PxColor.Hex("#FBE0B8");
        private static readonly uint C6 = PxColor.Hex("#FFF4E6");
        private static readonly uint[] Spark = { PxColor.Hex("#FFF4E6"), PxColor.Hex("#FBE0B8"), PxColor.Hex("#F2A95C"), PxColor.Hex("#D97A33") };

        private const int Tongues = 16;
        private readonly int _seed;
        private float _t;

        public PxTechYanghuo(uint[] palette = null, int seed = 7) { _seed = seed * 29 + 5; }

        public void Update(float dt) { _t += dt; }

        /// <summary>当前拍包络 0..1：每拍 0.10s 冲起、0.10s 保持、余下 0.32s 回落。</summary>
        private float Beat()
        {
            float b = 0f;
            for (int k = 0; k < Beats.Length; k++)
            {
                float a = _t - Beats[k];
                if (a <= 0f) continue;
                float e = a < 0.10f ? PxMath.Smooth(0f, 0.10f, a)
                    : a < 0.20f ? 1f : 1f - PxMath.Smooth(0.20f, BeatSpan, a);
                if (e > b) b = e;
            }
            return b;
        }

        /// <summary>起手点亮进度 0..1（0.05→0.55s 沿环顺时针绕一圈）。</summary>
        private float Lit() { return PxMath.Smooth(0.05f, 0.55f, _t); }

        /// <summary>收束余温 0..1：2.45s 起从 1 降到 0.15（炭床压暗、余火贴脚）。</summary>
        private float Settle() { return 1f - 0.85f * PxMath.Smooth(2.45f, 2.80f, _t); }

        private static float WrapN(float a) { while (a < 0f) a += PxMath.TAU; while (a >= PxMath.TAU) a -= PxMath.TAU; return a; }

        // ======================= 背层：炭床与贴地暖光 =======================

        public void DrawBack(PxPainter p)
        {
            float t = _t;
            float lit = Lit();
            float b = Beat();
            float settle = Settle();
            if (t < 0.04f) return;
            // 烧红的炭床：余热随呼吸明灭（收束后压暗）
            PxCharBrush.Patch(p, RingX, RingY, RingRx * (0.92f + 0.08f * b), RingRy * 1.02f, _seed + 3, C1, C0, C3,
                (0.14f + 0.42f * b) * settle * lit);
            p.Glow(RingX, RingY, 34f + 8f * b, C3, (0.14f + 0.14f * b) * settle * lit);
        }

        // ======================= 前层：环火 + 外舔火舌 + 火星 =======================

        public void Draw(PxPainter p)
        {
            float t = _t;
            if (t < 0.02f) return;
            float lit = Lit();
            float b = Beat();
            float settle = Settle();

            // 1) 贴地环带：起手沿环顺时针逐段点亮；之后随拍明灭、收束退成暗红
            DrawRing(p, t, lit, b, settle);

            // 2) 环上十六根低矮火舌：明灭随拍，收束后缩成贴脚喘息的小火
            DrawRingFlames(p, t, lit, b, settle);

            // 3) 每拍向外「舔」出的一圈小火舌：根在环外、尖朝环外，逐圈推出去
            DrawLickRings(p, t, lit, settle);

            // 4) 每拍甩火星 + 偶发爆响火星
            for (int k = 0; k < Beats.Length; k++)
            {
                PxStick.Sparks(p, RingX, RingY - 2f, t, Beats[k] + 0.05f, 0.46f, 6, -2.9f, -0.25f, 26f, 68f, 70f,
                    _seed + 20 + k, Spark, 1f, 1.5f, -1f);
            }
            DrawPop(p, t);

            // 5) 余韵：环上四点暗红火烬在 2.70~2.98s 逐一熄灭
            DrawDyingEmbers(p, t);

            // 6) 最末淡出：最后 0.08s 整体压暗收空
            if (t > Dur - 0.10f)
            {
                float q = PxMath.Seg(t, Dur - 0.10f, Dur);
                // 用硬切：只留几粒余烬（由 DrawDyingEmbers 负责），环和火舌随 settle 已压到很暗
                if (q > 0.6f) { /* 环火已由 settle 压暗，无需额外处理 */ }
            }
        }

        /// <summary>贴地环带：起手逐段点亮（Lit&lt;1 时按弧长截断），随拍加粗增亮，收束后退成暗红。</summary>
        private void DrawRing(PxPainter p, float t, float lit, float b, float settle)
        {
            float rx = RingRx * (0.97f + 0.045f * b), ry = RingRy * (0.97f + 0.045f * b);
            uint mid = b > 0.35f ? C4 : C3;
            uint hot = b > 0.35f ? C6 : C5;
            if (settle < 0.6f)
            {
                // 收束后：暗红环（颜色换暗一阶）
                mid = C2;
                hot = C3;
                if (settle < 0.25f) { mid = C1; hot = C2; }
            }
            if (lit < 1f)
            {
                // 起手：从右侧起沿环顺时针亮起（y 向下坐标系，角度增大为顺时针），弧长按 lit 推进
                float a0 = 0.3f;
                float span = PxMath.Clamp(lit) * PxMath.TAU;
                if (span > 0.02f)
                    PxTechFamKit.GroundBandArc(p, RingX, RingY, rx, ry, 0.80f, C2, C3, C5, 1f, a0, a0 + span);
                // 亮起的「火点」：弧段上等距 3 颗
                for (int i = 0; i < 4; i++)
                {
                    float a = a0 + span * (i / 4f);
                    p.Dot(RingX + (float)Math.Cos(a) * rx, RingY + (float)Math.Sin(a) * ry, C6, 1f);
                }
                return;
            }
            PxTechFamKit.GroundBand(p, RingX, RingY, rx, ry, 0.80f, C2, mid, hot, 1f);
            // 环上再点一圈 20 粒烧红火点（随拍闪）
            for (int i = 0; i < 20; i++)
            {
                float a = PxMath.TAU * i / 20f + 0.1f;
                float tw = 0.55f + 0.45f * (float)Math.Sin(t * 9f + i * 1.3f);
                bool on = (i % 2 == 0) || b > 0.5f;
                if (!on) continue;
                p.Dot(RingX + (float)Math.Cos(a) * rx, RingY + (float)Math.Sin(a) * ry, tw > 0.72f ? C5 : C4, 1f);
            }
        }

        /// <summary>环上的十六根低矮火舌：节拍起时腾起、拍落后收回；收束后缩成贴脚的小火。</summary>
        private void DrawRingFlames(PxPainter p, float t, float lit, float b, float settle)
        {
            int shown = (int)Math.Ceiling(Tongues * lit);
            for (int i = 0; i < shown; i++)
            {
                float ang = 0.3f + PxMath.TAU * i / Tongues;
                float cs = (float)Math.Cos(ang), sn = (float)Math.Sin(ang);
                float rx = RingRx * 0.98f, ry = RingRy * 0.98f;
                float fx = RingX + cs * rx, fy = RingY + sn * ry;
                float jitter = PxStick.HS(_seed, i, 3) * 0.14f;
                // 高度：常态低矮（4.5px），拍起腾到 10~14px；收束后 3~4px 喘息
                float baseH = 4.2f + 1.4f * PxStick.H(_seed, i, 5);
                float hiH = 9.5f + 5.5f * PxStick.H(_seed, i, 7);
                float h = baseH + (hiH - baseH) * b;
                // 偶发爆响：PopAt 时正前方三根格外蹿高
                float pop = PxStick.Pulse(t, PopAt, 0.05f, 0.04f, 0.22f);
                if (i == 3 || i == 4 || i == 5) h += 7f * pop;
                h *= settle;
                float flick = 0.86f + 0.14f * (float)Math.Sin(t * 13f + i * 1.9f);
                h *= flick;
                float w = 3.4f + 1.2f * b;
                // 尖端向外倾（环上火舌向外舔）+ 随拍外倾更明显
                float lean = cs * (1.2f + 2.2f * b + jitter);
                PxTechFamKit.SolidFlame(p, fx, fy, h, w, lean, 0.9f, t + i * 0.11f, _seed + 50 + i * 3, C2, C4, C6, 1f);
            }
        }

        /// <summary>每拍向外舔的一圈小火舌：一圈 16 根，根从环外扩出去（rx 30→46），尖端一律朝外，高度随外扩回落。</summary>
        private void DrawLickRings(PxPainter p, float t, float lit, float settle)
        {
            if (lit < 0.6f) return;
            for (int k = 0; k < Beats.Length; k++)
            {
                float age = t - Beats[k] - 0.06f;
                if (age < 0f || age > 0.46f) continue;
                float q = age / 0.46f;
                float e = PxMath.OutQuad(q);
                float rx = RingRx + 17f * e, ry = RingRy + 6.5f * e;
                float h = (18f - 12f * q) * (0.72f + 0.28f * PxMath.OutQuad(PxMath.Clamp(q * 4f))) * settle;
                if (h < 1.5f) continue;
                for (int i = 0; i < Tongues; i++)
                {
                    float ang = 0.3f + PxMath.TAU * (i + 0.5f) / Tongues;
                    float cs = (float)Math.Cos(ang), sn = (float)Math.Sin(ang);
                    float fx = RingX + cs * rx, fy = RingY + sn * ry;
                    float hh = h * (0.78f + 0.40f * PxStick.H(_seed, i, 11));
                    float lean = cs * (6.5f + 3.5f * PxStick.H(_seed, i, 13)) * (0.5f + 0.5f * q);
                    uint cOut = q < 0.55f ? C3 : C2;
                    uint cMid = q < 0.55f ? C5 : C4;
                    uint cCore = q < 0.5f ? C6 : C5;
                    PxTechFamKit.SolidFlame(p, fx, fy, hh, 4.6f - 1.2f * q, lean, 1.1f, t + i * 0.09f, _seed + 100 + i + k * 20,
                        cOut, cMid, cCore, 1f);
                }
                // 环波前沿：一圈薄贴地亮边随舌根外扩
                PxTechFamKit.GroundBand(p, RingX, RingY, rx + 1f, ry + 1f, 0.86f, C2, q < 0.5f ? C4 : C3, q < 0.5f ? C5 : C4, 1f);
            }
        }

        /// <summary>偶发爆响火星：环正前方一小团亮核 + 扇形火星（一次性，很短）。</summary>
        private void DrawPop(PxPainter p, float t)
        {
            float age = t - PopAt;
            if (age < 0f || age > 0.32f) return;
            float k = 1f - age / 0.32f;
            float px0 = RingX + 14f, py0 = RingY + 3f;
            if (age < 0.09f)
            {
                float e = 1f - age / 0.09f;
                p.Circle(px0, py0, 2f + 3.5f * e, C5, 1f);
                p.Circle(px0, py0, 1f + 1.8f * e, C6, 1f);
            }
            p.Glow(px0, py0, 12f, C4, 0.42f * k);
            for (int i = 0; i < 4; i++)
            {
                float ang = -2.5f + i * 0.42f;
                float d0 = 3f + 12f * (1f - k), d1 = 6f + 18f * (1f - k);
                p.Line(px0 + (float)Math.Cos(ang) * d0, py0 + (float)Math.Sin(ang) * d0,
                    px0 + (float)Math.Cos(ang) * d1, py0 + (float)Math.Sin(ang) * d1, i % 2 == 0 ? C5 : C4, 1f);
            }
        }

        /// <summary>余韵：环上四点暗红火烬，从 2.70s 起每隔 0.07s 灭一点。</summary>
        private void DrawDyingEmbers(PxPainter p, float t)
        {
            if (t < 2.62f) return;
            float[] angs = { 0.5f, 1.9f, 3.3f, 4.8f };
            for (int i = 0; i < 4; i++)
            {
                float dieAt = 2.72f + i * 0.065f;
                if (t >= dieAt) continue;
                float a = angs[i];
                float tw = 0.55f + 0.45f * (float)Math.Sin(t * 11f + i * 2.1f);
                float px0 = RingX + (float)Math.Cos(a) * RingRx * 0.96f, py0 = RingY + (float)Math.Sin(a) * RingRy * 0.96f;
                p.Dot(px0, py0, (i & 1) == 0 ? C3 : C2, 1f);
                if (tw > 0.72f) p.Dot(px0, py0 - 1f, C4, 1f);
                p.Glow(px0, py0, 4f, C3, 0.20f * tw);
            }
        }
    }
}