using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 其余 126 条超能 · 技巧像素特效母题库（第一册：通用层 + 斩/刺/投射/爆裂/护体/增益/场域）。
    /// 动作公式：蓄势预兆 → 发力大姿态 → 命中定帧/冲击 → 回弹余韵；只画特效形状，不画假单位剪影。
    /// 纯 PxPainter，无 UnityEngine 依赖；所有随机为确定性哈希。
    /// </summary>
    internal static partial class PxSkillKit
    {
        private const float Tau = PxMath.TAU;

        private static float HitT(PxSkillRecipe r) { return r.HitU * r.Dur; }

        private static float FadeTail(PxSkillRecipe r, float t, float tail)
        {
            return 1f - PxMath.Smooth(r.Dur - tail, r.Dur, t);
        }

        private static float FadeTail(PxSkillRecipe r, float t)
        {
            return FadeTail(r, t, Math.Min(0.45f, r.Dur * 0.34f));
        }

        /// <summary>通用命中闪：白热锯齿爆 + 暖色第二层 + 放射速度线。</summary>
        private static void HitBurst(PxPainter p, PxSkillRecipe r, float t, float x, float y, float size,
            float sy = 0.9f, float ttl = 0.22f)
        {
            PxStick.Impact(p, x, y, t, HitT(r), size, sy, r.Pal[0], r.Pal[2], r.Pal[1], r.Seed + 41, 9, ttl);
        }

        private static void SparkFan(PxPainter p, PxSkillRecipe r, float t, float x, float y,
            float a0, float a1, int n, float v0, float v1, float gy, float life, float sy = 1f)
        {
            // 火星下坠限gravity，避免落出画布底边（贴地锚点离底边仅 20 余像素）
            gy = Math.Min(gy, 90f);
            PxStick.Sparks(p, x, y, t, HitT(r), life, n, a0, a1, v0, v1, gy, r.Seed + 53, r.Spark, sy, 1.3f, -1f);
        }

        private static void ShardFan(PxPainter p, PxSkillRecipe r, float t, float x, float y,
            int n, float a0, float a1, float v0, float v1, float gy, float size, float life)
        {
            float age = t - HitT(r);
            if (age <= 0f || age > life + 0.1f) return;
            gy = Math.Min(gy, 100f); // 碎屑落点收在画布内
            PxStick.Shards(p, x, y, age, n, a0, a1, v0, v1, gy, r.Seed + 61, size,
                r.Pal[4], r.Pal[6], 1f, 1f, -1f, life);
        }

        /// <summary>通用余韵：暖灰薄烟 + 上飘余烬（Accent 1 烟多、2 余烬多、3 两者都有）。</summary>
        private static void Residue(PxPainter p, PxSkillRecipe r, float t, float cx, float cy, float spreadX, float k)
        {
            if (k <= 0.02f) return;
            float age = t - HitT(r);
            if (age < 0f) return;
            if (r.Accent == 1 || r.Accent == 3)
            {
                for (int i = 0; i < 3; i++)
                {
                    float sx = cx + (i - 1) * spreadX * 0.45f + 2f * (float)Math.Sin(age * 2.6f + r.Seed + i);
                    float sy = cy - 6f - 10f * age;
                    p.Blend(sx, sy, r.Pal[5], 0.22f * k);
                    if (k > 0.5f) p.Blend(sx + 1.5f, sy - 2.2f, r.Pal[5], 0.14f * k);
                }
            }
            if (r.Accent == 2 || r.Accent == 3)
            {
                for (int i = 0; i < 8; i++)
                {
                    float life = 0.7f + 0.6f * PxStick.H(r.Seed, i, 71);
                    float delay = 0.12f * PxStick.H(r.Seed, i, 72);
                    float a = age - delay;
                    if (a <= 0f) continue;
                    float cyc = PxMath.Wrap(a, life) / life;
                    float kk = (1f - cyc) * k;
                    if (kk <= 0.04f) continue;
                    float x = cx + PxStick.HS(r.Seed, i, 73) * spreadX * (0.3f + 0.5f * cyc);
                    float y = cy - (6f + 18f * PxStick.H(r.Seed, i, 74)) * cyc;
                    PxEmberBrush.Ember(p, x, y, kk, 1f, r.Spark, 0.4f);
                }
            }
        }

        // ======================= 入口 =======================

        public static void DrawBack(PxPainter p, PxSkillRecipe r, float t)
        {
            float fade = FadeTail(r, t);
            // 恒定贴地暗影（保证每帧都有落点参照，不夹空帧）
            float sr = Math.Max(7f, Math.Min(18f, r.Radius * 0.42f));
            p.Ellipse(0f, 2f, sr * 1.9f, sr * 0.70f, r.Pal[5], 0.36f * fade);
            p.Ellipse(0f, 1.5f, sr, 2.4f, r.Pal[7], 0.42f * fade);
            p.Ellipse(0f, 1.2f, sr * 0.6f, 1.5f, r.Pal[5], 0.30f * fade);

            switch (r.Motif)
            {
                case PxMotif.Field: BackField(p, r, t); break;
                case PxMotif.Cage: BackCage(p, r, t); break;
                case PxMotif.Burst: BackBurst(p, r, t); break;
                case PxMotif.Summon: BackSummon(p, r, t); break;
                case PxMotif.Projectile: BackProjectile(p, r, t); break;
                case PxMotif.Rain: BackRain(p, r, t); break;
                case PxMotif.Vortex: BackVortex(p, r, t); break;
            }
        }

        public static void Draw(PxPainter p, PxSkillRecipe r, float t)
        {
            switch (r.Motif)
            {
                case PxMotif.Slash: DrawSlash(p, r, t); break;
                case PxMotif.Thrust: DrawThrust(p, r, t); break;
                case PxMotif.Projectile: DrawProjectile(p, r, t); break;
                case PxMotif.Burst: DrawBurst(p, r, t); break;
                case PxMotif.Shield: DrawShield(p, r, t); break;
                case PxMotif.BuffAura: DrawBuffAura(p, r, t); break;
                case PxMotif.Field: DrawField(p, r, t); break;
                case PxMotif.Cage: DrawCage(p, r, t); break;
                case PxMotif.Chain: DrawChain(p, r, t); break;
                case PxMotif.Beam: DrawBeam(p, r, t); break;
                case PxMotif.Wave: DrawWave(p, r, t); break;
                case PxMotif.Dash: DrawDash(p, r, t); break;
                case PxMotif.Rain: DrawRain(p, r, t); break;
                case PxMotif.Heal: DrawHeal(p, r, t); break;
                case PxMotif.Mark: DrawMark(p, r, t); break;
                case PxMotif.Roar: DrawRoar(p, r, t); break;
                case PxMotif.Vortex: DrawVortex(p, r, t); break;
                case PxMotif.Summon: DrawSummon(p, r, t); break;
                case PxMotif.Wall: DrawWall(p, r, t); break;
                case PxMotif.Corona: DrawCorona(p, r, t); break;
            }
        }

        // ======================= 1. Slash 斩击 =======================

        private static void SlashArc(PxPainter p, PxSkillRecipe r, float t, float cx, float cy, float rad,
            float a0, float a1, float w, float st, float en, float fade, float sy = 1f)
        {
            if (t < st) return;
            float post = 0.24f;
            if (t > en + post) return;
            float sweep = PxStick.EaseT(PxStick.Ease.Out, PxMath.Seg(t, st, en));
            float head = PxMath.Lerp(a0, a1, sweep);
            float tail = 1f - PxMath.Seg(t, en, en + post);
            float ww = w * (0.4f + 0.6f * sweep);
            PxStick.Crescent(p, cx, cy, rad, a0, head, ww, sy, r.Pal[0], r.Pal[2], r.Pal[5],
                fade * tail, 2, 0.10f, 0.55f);
            // 刃头亮点
            float hx = cx + (float)Math.Cos(head) * rad;
            float hy = cy + (float)Math.Sin(head) * rad * sy;
            p.Glow(hx, hy, 4f, r.Pal[1], 0.45f * tail);
        }

        private static void DrawSlash(PxPainter p, PxSkillRecipe r, float t)
        {
            float hit = HitT(r);
            float fade = FadeTail(r, t);
            float R = r.Radius;
            float tilt = r.Tilt * PxStick.Deg;
            float cx = 0f, cy = -R * 0.62f;
            float st = Math.Max(0.03f, hit - 0.24f);

            PxStick.Shake(t, hit, 0.18f, 2.2f, r.Seed + 21, out float shx, out float shy);
            cx += shx; cy += shy;

            // 起手蓄势：刃口前聚一线冷光（不能太早消失，贯穿蓄势段）
            float ch = PxMath.Smooth(0f, st, t) * (1f - PxMath.Seg(t, hit - 0.04f, hit + 0.10f));
            if (ch > 0.02f)
            {
                float gx = cx - R * 0.55f * (float)Math.Cos(tilt);
                float gy = cy - R * 0.55f * (float)Math.Sin(tilt);
                p.Glow(gx, gy, 5f + 3f * ch, r.Pal[3], 0.35f * ch);
                PxStick.Rays(p, gx, gy, 4f, 10f + 4f * ch, 4, tilt + 2.6f, tilt + 3.7f, r.Seed + 5, r.Pal[2], 0.5f * ch, 1f, 0.3f);
            }

            switch (r.Variant)
            {
                case 0: // 横斩
                    SlashArc(p, r, t, cx, cy, R, -0.55f + tilt, 2.25f + tilt, R * 0.26f, st, hit, fade);
                    PxStick.SpeedLines(p, cx, cy, 1f, 0f, R * 0.85f, R * 0.55f, 7, r.Seed + 31, r.Pal[3], 0.65f * (1f - PxMath.Seg(t, hit, hit + 0.18f)));
                    break;
                case 1: // 上挑
                    SlashArc(p, r, t, cx, cy + R * 0.15f, R, 1.85f + tilt, -0.35f + tilt, R * 0.24f, st, hit, fade);
                    PxStick.SpeedLines(p, cx, cy, 0.45f, -1f, R * 0.8f, R * 0.45f, 6, r.Seed + 32, r.Pal[3], 0.62f * (1f - PxMath.Seg(t, hit, hit + 0.18f)));
                    break;
                case 2: // 下劈
                    SlashArc(p, r, t, cx + 4f, cy - R * 0.10f, R, -2.05f + tilt, 0.62f + tilt, R * 0.27f, st, hit, fade, 1.12f);
                    PxStick.SpeedLines(p, cx, cy, 0.25f, 1f, R * 0.9f, R * 0.4f, 6, r.Seed + 33, r.Pal[3], 0.62f * (1f - PxMath.Seg(t, hit, hit + 0.18f)));
                    break;
                case 3: // 双连斩：两拍先后扫过
                    SlashArc(p, r, t, cx, cy, R, -0.45f + tilt, 2.10f + tilt, R * 0.22f, st, hit - 0.08f, fade);
                    SlashArc(p, r, t, cx, cy + 2f, R * 0.92f, 2.20f + tilt, -0.30f + tilt, R * 0.22f, hit - 0.07f, hit + 0.04f, fade);
                    break;
                case 4: // 交叉 X 斩
                    SlashArc(p, r, t, cx, cy, R, -0.85f + tilt, 2.35f + tilt, R * 0.20f, st, hit, fade);
                    SlashArc(p, r, t, cx, cy, R, 1.95f + tilt, -0.55f + tilt, R * 0.20f, st + 0.035f, hit + 0.02f, fade);
                    break;
                default: // 回旋斩：整圈扫过 + 双影
                    SlashArc(p, r, t, cx, cy, R * 1.05f, -2.55f + tilt, 3.55f + tilt, R * 0.20f, st, hit, fade);
                    SlashArc(p, r, t, cx, cy + 3f, R * 0.78f, 3.4f + tilt, -2.4f + tilt, R * 0.18f, hit - 0.05f, hit + 0.05f, fade);
                    break;
            }

            float midA = r.Variant == 2 ? 0.9f : 1.1f;
            float px = cx + (float)Math.Cos(midA + tilt) * R * 0.72f;
            float py = cy + (float)Math.Sin(midA + tilt) * R * 0.72f;
            HitBurst(p, r, t, px, py, R * 0.42f, 0.82f, 0.20f);
            SparkFan(p, r, t, px, py, midA + tilt - 0.9f, midA + tilt + 0.9f, 14, 40f, 130f, 260f, 0.55f);

            // 斩过留下的焦痕（余韵）
            float age = t - hit;
            if (age > 0f && age < 0.6f)
            {
                float k = 1f - age / 0.6f;
                PxCharBrush.Cracks(p, cx, cy + R * 0.25f, R * 0.55f, R * 0.18f, r.Seed + 77, r.Pal[3], 4, k * 0.7f);
            }
            Residue(p, r, t, cx, cy, R * 0.9f, fade);
        }

        // ======================= 2. Thrust 突刺/贯穿 =======================

        private static void DrawThrust(PxPainter p, PxSkillRecipe r, float t)
        {
            float hit = HitT(r);
            float fade = FadeTail(r, t);
            float R = r.Radius;
            float y = -R * 0.48f;
            float x0 = -R * 0.95f, x1 = R * 0.10f;
            float tilt = r.Tilt * PxStick.Deg;
            float dy = (float)Math.Tan(tilt) * R;

            PxStick.Shake(t, hit, 0.18f, 2.4f, r.Seed + 21, out float shx, out float shy);
            y += shy;

            // 蓄势：刺点聚光
            float ch = PxMath.Smooth(0f, Math.Max(0.08f, hit - 0.12f), t) * (1f - PxMath.Seg(t, hit - 0.03f, hit + 0.12f));
            if (ch > 0.02f)
            {
                p.Glow(x0, y, 6f + 4f * ch, r.Pal[3], 0.35f * ch);
                PxStick.Rays(p, x0, y, 4f, 12f, 5, -0.5f, 0.5f, r.Seed + 6, r.Pal[2], 0.45f * ch, 1f, 0.3f);
            }

            // 突刺本体：从 x0 向 x1 瞬间贯穿
            float grow = PxStick.EaseT(PxStick.Ease.Snap, PxMath.Seg(t, Math.Max(0.05f, hit - 0.14f), hit));
            float fadeLine = 1f - PxMath.Seg(t, hit + 0.04f, hit + 0.24f);
            if (grow > 0.01f && fadeLine > 0.01f)
            {
                int lines = r.Variant == 1 || r.Variant == 5 ? 3 : r.Variant == 3 ? 2 : 1;
                float xe = PxMath.Lerp(x0, x1, grow);
                for (int i = 0; i < lines; i++)
                {
                    float oy = (i - (lines - 1) * 0.5f) * (R * 0.16f);
                    float ex = xe - Math.Abs(oy) * 0.4f;
                    p.Line(x0, y + oy, ex, y + oy + dy, r.Pal[4], 0.85f * fadeLine);
                    p.Line(x0, y + oy - 0.6f, ex, y + oy + dy - 0.6f, r.Pal[2], 0.95f * fadeLine);
                    p.Line(x0, y + oy + 0.6f, ex, y + oy + dy + 0.6f, r.Pal[2], 0.95f * fadeLine);
                    p.Line(x0, y + oy, ex, y + oy + dy, r.Pal[0], 0.9f * fadeLine);
                    p.GlowLine(x0, y + oy, ex, y + oy + dy, 3f, r.Pal[2], 0.30f * fadeLine);
                }
                // 速度线
                PxStick.SpeedLines(p, (x0 + xe) * 0.5f, y, 1f, (float)Math.Sin(tilt), canLength(R) * 0.9f, R * 0.55f / lines, 8,
                    r.Seed + 33 + (int)(grow * 10f), r.Pal[3], 0.6f * fadeLine);
                // 刺尖亮点
                p.Glow(xe, y + dy, 5f, r.Pal[1], 0.5f * fadeLine);
            }

            if (r.Variant == 2)
            {
                // 钻旋：沿刺线加旋转螺旋点
                float age = t - hit;
                if (age > -0.1f && age < 0.5f)
                {
                    float k = 1f - PxMath.Seg(t, hit + 0.05f, hit + 0.5f);
                    for (int i = 0; i < 12; i++)
                    {
                        float q = i / 11f;
                        float xx = PxMath.Lerp(x0, x1, q);
                        float yy = y + (float)Math.Sin(q * 18f + t * 16f) * R * 0.14f;
                        p.Dot(xx, yy, i % 2 == 0 ? r.Pal[2] : r.Pal[0], 0.7f * k);
                    }
                }
            }

            HitBurst(p, r, t, x1 + 2f, y + dy, R * (r.Variant == 3 ? 0.55f : 0.40f), 0.9f, 0.20f);
            if (r.Variant == 3)
                PxStick.Ring(p, x1, y + dy, R * 0.5f, R * 0.36f, 2f, r.Pal[2], 0.6f * PxMath.Seg(t, hit, hit + 0.35f) * (1f - PxMath.Seg(t, hit + 0.35f, hit + 0.5f)), 0f, 0f, 0);
            if (r.Variant == 4)
            {
                // 贯穿后迟一拍的内爆
                PxStick.Impact(p, x1 - R * 0.10f, y + dy, t, hit + 0.16f, R * 0.34f, 0.85f, r.Pal[0], r.Pal[2], r.Pal[1], r.Seed + 47, 8, 0.18f);
            }
            SparkFan(p, r, t, x1, y + dy, -0.55f + tilt, 0.75f + tilt, r.Variant == 3 ? 20 : 13, 35f, 130f, 240f, 0.55f);
            ShardFan(p, r, t, x1, y, 7, -0.7f, 0.9f, 30f, 80f, 300f, 2.0f, 0.5f);
            Residue(p, r, t, x1 * 0.6f, y, R * 0.8f, fade);
        }

        private static float canLength(float r) { return r; }

        // ======================= 3. Projectile 投射 =======================

        private static void BackProjectile(PxPainter p, PxSkillRecipe r, float t)
        {
            float age = t - HitT(r);
            if (age < 0f) return;
            float k = 1f - PxMath.Seg(t, HitT(r) + 0.1f, HitT(r) + 1.0f);
            if (k <= 0.02f) return;
            PxCharBrush.Patch(p, 0f, 0.5f, Math.Min(13f, r.Radius * 0.34f), 2.2f, r.Seed + 91, r.Pal[5], r.Pal[6], r.Pal[3], k * 0.7f);
        }

        private static void DrawProjectile(PxPainter p, PxSkillRecipe r, float t)
        {
            float hit = HitT(r);
            float fade = FadeTail(r, t);
            float R = r.Radius;
            float x0 = -R * 0.95f, y0 = -R * 0.62f;
            float x1 = 0f, y1 = -R * 0.36f;
            float t0 = Math.Max(0.04f, hit - 0.40f);

            // 弹道控制点（弧抛/平直/钩弧/天落）
            float cx, cy;
            if (r.Variant == 0) { cx = (x0 + x1) * 0.5f; cy = y0 - R * 0.85f; }
            else if (r.Variant == 4) { cx = (x0 + x1) * 0.5f + R * 0.55f; cy = y0 + R * 0.45f; }
            else if (r.Variant == 5) { x0 = -R * 0.15f; y0 = -R * 1.45f; cx = -R * 0.5f; cy = -R * 1.05f; }
            else { cx = (x0 + x1) * 0.5f; cy = (y0 + y1) * 0.5f - R * 0.10f; }

            float u = PxMath.Seg(t, t0, hit);
            float fadeTrail = 1f - PxMath.Seg(t, hit, hit + 0.20f);

            // 出手前手位亮一下
            float ch = PxMath.Smooth(0f, t0, t) * (1f - PxMath.Seg(t, hit - 0.03f, hit + 0.12f));
            if (ch > 0.02f)
            {
                p.Glow(x0, y0, 5f + 3f * ch, r.Pal[3], 0.4f * ch);
                PxStick.Sparks(p, x0, y0, t, 0.02f, 0.28f, 5, -0.9f, 0.9f, 14f, 36f, 120f, r.Seed + 7, r.Spark, 1f, 1.5f, -1f);
            }

            if (u > 0f && fadeTrail > 0.01f)
            {
                float headR = r.Variant == 2 ? R * 0.16f : r.Variant == 3 ? R * 0.10f : R * 0.12f;
                // 拖尾：反向采样 6 个点
                for (int i = 6; i >= 1; i--)
                {
                    float uu = Math.Max(0f, u - i * 0.045f);
                    float bx, by;
                    Bez(x0, y0, cx, cy, x1, y1, uu, out bx, out by);
                    float k = (1f - i / 7f) * fadeTrail;
                    p.Dot(bx, by, i < 3 ? r.Pal[1] : r.Pal[3], 0.8f * k);
                    p.Glow(bx, by, 2.6f, r.Pal[3], 0.22f * k);
                }
                float px, py;
                Bez(x0, y0, cx, cy, x1, y1, u, out px, out py);
                float jx = r.Variant == 3 ? PxStick.HS(r.Seed, (int)(t * 30f), 5) * R * 0.12f : 0f;
                if (r.Variant == 3)
                {
                    // 散弹：三颗错开
                    for (int i = -1; i <= 1; i++)
                    {
                        float ox2 = i * R * 0.16f, oy2 = i * R * 0.08f;
                        p.Glow(px + ox2, py + oy2, headR * 1.5f, r.Pal[2], 0.4f * fadeTrail);
                        p.Disc(px + ox2, py + oy2, headR * 0.8f, r.Pal[0], 0.95f * fadeTrail);
                    }
                }
                else
                {
                    p.Glow(px + jx, py, headR * 2.2f, r.Pal[2], 0.5f * fadeTrail);
                    p.Disc(px + jx, py, headR, r.Pal[0], 1f * fadeTrail);
                    p.Dot(px + jx, py, r.Pal[0], 1f);
                }
                // 弹道速度线
                PxStick.SpeedLines(p, px - headR * 2f, py, px - cx, py - cy, headR * 4.5f, headR * 2.2f, 5, r.Seed + 35, r.Pal[3], 0.55f * fadeTrail);
            }

            PxStick.Shake(t, hit, 0.16f, 2.0f, r.Seed + 21, out float shx, out float shy);
            HitBurst(p, r, t, x1 + shx, y1 + shy, R * 0.42f, 0.88f, 0.20f);
            SparkFan(p, r, t, x1, y1, -2.4f, 0.6f, 14, 35f, 120f, 260f, 0.55f);
            PxStick.Ring(p, x1, 0f, R * 0.42f, R * 0.16f, 2f, r.Pal[2],
                0.55f * (1f - PxMath.Seg(t, hit, hit + 0.32f)) * PxMath.Seg(t, hit, hit + 0.05f), 0f, 0f, 0);
            Residue(p, r, t, 0f, -4f, R * 0.7f, fade);
        }

        private static void Bez(float x0, float y0, float cx, float cy, float x1, float y1, float u, out float x, out float y)
        {
            float m = 1f - u;
            x = m * m * x0 + 2f * m * u * cx + u * u * x1;
            y = m * m * y0 + 2f * m * u * cy + u * u * y1;
        }

        // ======================= 4. Burst 爆裂 =======================

        private static void BackBurst(PxPainter p, PxSkillRecipe r, float t)
        {
            float hit = HitT(r);
            if (t < hit) return;
            float k = 1f - PxMath.Seg(t, hit + 0.15f, Math.Min(r.Dur, hit + 1.5f));
            if (k <= 0.02f) return;
            float rr = Math.Min(30f, r.Radius * 0.62f);
            PxCharBrush.Patch(p, 0f, 1f, rr, Math.Max(2.2f, rr * 0.20f), r.Seed + 91, r.Pal[5], r.Pal[6], r.Pal[3], k * 0.8f);
            if (r.Variant == 4)
                PxCharBrush.Cracks(p, 0f, 1f, rr * 1.6f, rr * 0.5f, r.Seed + 99, r.Pal[3], 5, k * 0.75f);
        }

        private static void DrawBurst(PxPainter p, PxSkillRecipe r, float t)
        {
            float hit = HitT(r);
            float fade = FadeTail(r, t);
            float R = r.Radius;
            float cy = r.Variant == 0 || r.Variant == 4 ? -R * 0.16f : -R * 0.72f;

            PxStick.Shake(t, hit, 0.24f, 2.8f, r.Seed + 21, out float shx, out float shy);

            // 蓄势：能量线向爆心聚拢
            float ch = PxMath.Smooth(0f, Math.Max(0.10f, hit - 0.12f), t) * (1f - PxMath.Seg(t, hit - 0.02f, hit + 0.08f));
            if (ch > 0.02f)
            {
                float q = PxMath.Seg(t, 0.02f, hit);
                PxStick.Ring(p, 0f, cy, R * (0.9f - 0.5f * q), R * (0.9f - 0.5f * q) * 0.72f, 1.5f, r.Pal[3], 0.55f * ch, 0f, 0f, 0);
                PxStick.Rays(p, 0f, cy, R * 0.35f, R * 0.85f, 8, 0f, Tau, r.Seed + 7, r.Pal[3], 0.45f * ch, 0.72f, 0.3f);
                p.Glow(0f, cy, 5f + 5f * q, r.Pal[2], 0.45f * ch);
            }

            if (r.Variant == 4)
            {
                // 地裂喷发：自地面向上喷的尖刺
                float age = t - hit;
                if (age > 0f && age < 0.55f)
                {
                    float q = age / 0.55f;
                    float k = 1f - q;
                    for (int i = 0; i < 9; i++)
                    {
                        float ang = (float)(-Math.PI) * (0.10f + 0.80f * i / 8f);
                        float len = R * (0.55f + 0.7f * PxStick.H(r.Seed, i, 9)) * (0.5f + 0.8f * q);
                        PxStick.Seg(p, 0f, 0f, (float)Math.Cos(ang) * len * 0.7f, (float)Math.Sin(ang) * len,
                            2, i % 2 == 0 ? r.Pal[1] : r.Pal[3], 0.9f * k);
                    }
                }
            }

            float hitX = 0f, hitY = cy;
            if (r.Variant == 3)
                PxStick.Impact(p, R * 0.28f + shx, cy + 2f + shy, t, hit + 0.15f, R * 0.42f, 0.88f, r.Pal[0], r.Pal[2], r.Pal[1], r.Seed + 49, 8, 0.20f);
            if (r.Variant == 5)
            {
                // 连环三点爆
                for (int i = 0; i < 3; i++)
                {
                    float bx = (i - 1) * R * 0.55f;
                    PxStick.Impact(p, bx, cy + 2f, t, hit + 0.085f * i, R * 0.34f, 0.88f, r.Pal[0], r.Pal[2], r.Pal[1], r.Seed + 43 + i * 7, 8, 0.20f);
                }
            }

            HitBurst(p, r, t, hitX + shx, hitY + shy, R * (r.Variant == 2 ? 0.50f : 0.46f), r.Variant == 0 || r.Variant == 4 ? 0.62f : 0.92f, 0.24f);
            SparkFan(p, r, t, hitX, hitY, 0f, Tau, r.Variant == 5 ? 26 : 20, 40f, 95f, 220f, 0.5f, r.Variant == 0 ? 0.55f : 1f);
            ShardFan(p, r, t, hitX, hitY, 10, -2.8f, -0.3f, 40f, 100f, 340f, 2.2f, 0.55f);

            // 冲击环
            float rq = PxMath.Seg(t, hit, hit + 0.42f);
            if (rq > 0f && rq < 1f)
            {
                float rx = R * (0.25f + 1.05f * rq);
                float ry = rx * (r.Variant == 0 || r.Variant == 4 ? 0.32f : 0.68f);
                ry = Math.Min(ry, r.H - r.Oy - 4f); // 地环纵向收在画布内
                PxStick.Ring(p, 0f, 0f, rx, ry, 2.4f - 1.2f * rq, r.Pal[2], 0.75f * (1f - rq), 0f, 0f, 0);
            }
            Residue(p, r, t, 0f, cy + 6f, R, fade);
        }

        // ======================= 5. Shield 护体 =======================

        private static void DrawShield(PxPainter p, PxSkillRecipe r, float t)
        {
            float hit = HitT(r);
            float R = r.Radius;
            float fade = FadeTail(r, t, Math.Min(0.5f, r.Dur * 0.28f));
            float appear = PxMath.Smooth(0f, Math.Min(0.35f, r.Dur * 0.22f), t);
            float pulse = 0.86f + 0.14f * (float)Math.Sin(t * 5.2f + r.Seed);
            float cy = -R * 0.42f;

            PxStick.Shake(t, hit, 0.20f, 2.0f, r.Seed + 21, out float shx, out float shy);

            // 呼吸暖光（保证全程有体量）
            p.Ellipse(0f, cy, R * 0.62f * pulse, R * 0.78f * pulse, r.Pal[4], 0.09f * appear * fade);
            p.Glow(0f, cy, R * 0.7f, r.Pal[3], 0.18f * appear * fade);

            switch (r.Variant)
            {
                case 0: // 泡罩
                    PxStick.Ring(p, 0f, 0f, R * pulse, R * 1.06f * pulse, 2.4f, r.Pal[2], 0.85f * appear * fade, 0f, 0f, -1);
                    PxStick.Ring(p, 0f, 0f, R * 0.72f * pulse, R * 0.76f * pulse, 1.6f, r.Pal[4], 0.55f * appear * fade, 0f, 0f, -1);
                    p.Glow(0f, cy, R * 0.4f, r.Pal[2], 0.25f * pulse * appear * fade);
                    break;
                case 1: // 鳞甲叠片
                    for (int i = 0; i < 3; i++)
                    {
                        float rr = R * (1f - i * 0.17f) * pulse;
                        PxStick.Ring(p, 0f, 0f, rr, rr * 1.04f, 2.2f, i == 0 ? r.Pal[1] : r.Pal[3],
                            0.8f * appear * fade, 0.34f, t * 0.6f * (i % 2 == 0 ? 1f : -1f), -1);
                    }
                    break;
                case 2: // 披风回旋
                    PxStick.Crescent(p, 0f, cy, R * 0.86f * pulse, 0.2f, 2.9f, R * 0.16f, 1.05f, r.Pal[1], r.Pal[2], r.Pal[5], 0.8f * appear * fade, 2, 0.14f, 0.55f);
                    PxStick.Crescent(p, 0f, cy, R * 0.86f * pulse, 3.3f, 6.0f, R * 0.14f, 1.05f, r.Pal[2], r.Pal[3], r.Pal[5], 0.7f * appear * fade, 2, 0.14f, 0.55f);
                    break;
                case 3: // 旋环屏障
                    PxStick.Ring(p, 0f, 0f, R * pulse, R * 0.42f * pulse, 2.8f, r.Pal[1], 0.85f * appear * fade, 0.16f, t * 1.6f, 0);
                    PxStick.Ring(p, 0f, -R * 0.45f, R * 0.82f * pulse, R * 0.78f * pulse, 1.8f, r.Pal[3], 0.6f * appear * fade, 0.22f, -t * 1.2f, 0);
                    break;
                case 4: // 双层壳
                    PxStick.Ring(p, 0f, 0f, R * pulse, R * 1.06f * pulse, 2.6f, r.Pal[1], 0.85f * appear * fade, 0f, 0f, -1);
                    PxStick.Ring(p, 0f, 0f, R * 0.84f * pulse, R * 0.88f * pulse, 2.0f, r.Pal[3], 0.7f * appear * fade, 0.2f, t, -1);
                    PxStick.Ring(p, 0f, 0f, R * 0.64f * pulse, R * 0.67f * pulse, 1.5f, r.Pal[4], 0.55f * appear * fade, 0.25f, -t, -1);
                    break;
                default: // 双翼收拢护体
                    PxStick.Crescent(p, 0f, cy, R * 0.86f * pulse, 2.35f, 3.95f, R * 0.20f, 1.06f, r.Pal[0], r.Pal[2], r.Pal[5], 0.85f * appear * fade, 2, 0.12f, 0.55f);
                    PxStick.Crescent(p, 0f, cy, R * 0.86f * pulse, -0.78f, 0.78f, R * 0.20f, 1.06f, r.Pal[0], r.Pal[2], r.Pal[5], 0.85f * appear * fade, 2, 0.12f, 0.55f);
                    break;
            }

            // 顶弧亮边，保证泡罩在暗底读得出来
            PxStick.Crescent(p, 0f, 0f, R * 0.99f * pulse, -2.72f, -0.42f, R * 0.10f, 0.93f,
                r.Pal[0], r.Pal[2], r.Pal[5], 0.8f * appear * fade, 1, 0.10f, 0.55f);

            // 受击波纹（hit 拍）
            float hq = PxMath.Seg(t, hit, hit + 0.38f);
            if (hq > 0f && hq < 1f)
            {
                PxStick.Ring(p, 0f, 0f, R * (0.45f + 0.65f * hq), R * (0.48f + 0.70f * hq), 2.2f, r.Pal[0],
                    0.8f * (1f - hq), 0f, 0f, -1);
                PxStick.Impact(p, 0f, cy, t, hit, R * 0.34f, 0.9f, r.Pal[0], r.Pal[2], r.Pal[1], r.Seed + 43, 8, 0.18f);
            }

            // 绕体金屑上浮
            for (int i = 0; i < 10; i++)
            {
                float ph = PxStick.H(r.Seed, i, 5);
                float cyc = PxMath.Wrap(t / Math.Max(0.8f, r.Dur * 0.7f) + ph, 1f);
                float kk = (1f - cyc) * appear * fade;
                if (kk <= 0.04f) continue;
                float ang = i * 0.63f + t * 0.9f;
                float rr = R * (0.55f + 0.35f * PxStick.H(r.Seed, i, 6));
                PxEmberBrush.Ember(p, (float)Math.Cos(ang) * rr, -cyc * R * 1.25f, kk, 1f, r.Spark, 0.3f);
            }
        }

        // ======================= 6. BuffAura 增益气场 =======================

        private static void DrawBuffAura(PxPainter p, PxSkillRecipe r, float t)
        {
            float hit = HitT(r);
            float R = r.Radius;
            float appear = PxMath.Smooth(0f, Math.Min(0.32f, r.Dur * 0.2f), t);
            float fade = FadeTail(r, t, Math.Min(0.55f, r.Dur * 0.3f));
            float pulse = 0.84f + 0.16f * (float)Math.Sin(t * 4.6f + r.Seed);
            float k = appear * fade;

            // 脚下脉冲环
            for (int i = 0; i < 2; i++)
            {
                float q = PxMath.Wrap(t / 0.9f + i * 0.5f, 1f);
                float rr = R * (0.35f + 0.65f * q);
                PxStick.Ring(p, 0f, 0f, rr, rr * 0.36f, 2f, i == 0 ? r.Pal[2] : r.Pal[3],
                    (1f - q) * 0.75f * k, 0.18f, 0f, 0);
            }
            p.Ellipse(0f, 0f, R * 0.55f, R * 0.18f, r.Pal[4], 0.28f * k);

            switch (r.Variant)
            {
                case 0: // 余烬升腾
                    p.Ellipse(0f, -R * 0.5f, R * 0.42f, R * 0.9f, r.Pal[5], 0.16f * k);
                    break;
                case 1: // 冠形光环
                    PxStick.Ring(p, 0f, -R * 1.05f, R * 0.42f, R * 0.14f, 2.4f, r.Pal[1], 0.85f * k * pulse, 0.20f, t * 0.8f, 0);
                    PxStick.Rays(p, 0f, -R * 1.05f, R * 0.25f, R * 0.62f, 8, (float)(-Math.PI), 0f, r.Seed + 9, r.Pal[2], 0.55f * k * pulse, 1f, 0.35f);
                    p.Glow(0f, -R * 1.05f, R * 0.30f, r.Pal[2], 0.35f * k);
                    break;
                case 2: // 心脉双拍
                    for (int i = 0; i < 3; i++)
                    {
                        float q = PxMath.Wrap(t / 0.7f + i / 3f, 1f);
                        PxStick.Ring(p, 0f, -R * 0.58f, R * (0.2f + 0.6f * q), R * (0.22f + 0.66f * q), 2.2f, r.Pal[2],
                            (1f - q) * 0.8f * k * pulse, 0f, 0f, 0);
                    }
                    p.Glow(0f, -R * 0.58f, R * 0.42f, r.Pal[1], 0.42f * k * pulse);
                    break;
                case 3: // 热浪竖纹
                    for (int i = 0; i < 5; i++)
                    {
                        float xx = (i - 2) * R * 0.16f;
                        float h = R * (0.7f + 0.5f * PxStick.H(r.Seed, i, 13));
                        float wob = (float)Math.Sin(t * 5f + i * 1.3f) * 3f;
                        p.Line(xx, 0f, xx + wob, -h, i % 2 == 0 ? r.Pal[2] : r.Pal[3], 0.42f * k * pulse);
                    }
                    break;
                case 4: // 篆环托升
                    PxStick.Ring(p, 0f, 0f, R * 0.75f, R * 0.28f, 2.4f, r.Pal[1], 0.8f * k, 0.14f, t * 1.1f, 0);
                    PxStick.Rays(p, 0f, -R * 0.2f, R * 0.2f, R * 0.85f, 10, (float)(-Math.PI), 0f, r.Seed + 11, r.Pal[3], 0.4f * k, 1f, 0.3f);
                    break;
                default: // 翼光
                    PxStick.Crescent(p, 0f, -R * 0.55f, R * 0.95f, 2.6f, 4.1f, R * 0.15f, 1.25f, r.Pal[0], r.Pal[2], r.Pal[5], 0.8f * k * pulse, 2, 0.1f, 0.5f);
                    PxStick.Crescent(p, 0f, -R * 0.55f, R * 0.95f, -0.96f, 0.54f, R * 0.15f, 1.25f, r.Pal[0], r.Pal[2], r.Pal[5], 0.8f * k * pulse, 2, 0.1f, 0.5f);
                    break;
            }

            // 命中拍亮闪
            PxStick.Impact(p, 0f, -R * 0.5f, t, hit, R * 0.30f, 1.0f, r.Pal[0], r.Pal[2], r.Pal[1], r.Seed + 41, 8, 0.18f);

            // 持续上浮余烬
            int n = 8 + (r.Count & 3);
            for (int i = 0; i < n; i++)
            {
                float cyc = PxMath.Wrap(t / (0.7f + 0.4f * PxStick.H(r.Seed, i, 5)) + PxStick.H(r.Seed, i, 6), 1f);
                float kk = (1f - cyc) * k;
                if (kk <= 0.04f) continue;
                float xx = PxStick.HS(r.Seed, i, 7) * R * 0.55f + (float)Math.Sin(t * 3f + i) * 2f;
                float yy = -R * 0.1f - cyc * R * 1.5f;
                PxEmberBrush.Ember(p, xx, yy, kk, 1f, r.Spark, 0.4f);
            }
        }

        // ======================= 7. Field 地面场域 =======================

        private static float FieldK(PxSkillRecipe r, float t)
        {
            float grow = PxMath.Smooth(0f, Math.Min(0.30f, r.Dur * 0.18f), t);
            float fall = 1f - PxMath.Smooth(r.Dur * 0.72f, r.Dur - 0.06f, t);
            return grow * fall;
        }

        private static void BackField(PxPainter p, PxSkillRecipe r, float t)
        {
            float k = FieldK(r, t);
            if (k <= 0.02f) return;
            float R = r.Radius;
            if (r.Variant == 1 || r.Variant == 4)
            {
                p.Ellipse(0f, 0.5f, R * k, R * 0.36f * k, r.Pal[5], 0.55f * k);
                p.Ellipse(0f, 0.5f, R * 0.68f * k, R * 0.24f * k, r.Pal[4], 0.45f * k);
            }
            PxCharBrush.Patch(p, 0f, 1f, R * 0.95f * k, R * 0.32f * k, r.Seed + 91, r.Pal[5], r.Pal[6], r.Pal[3], k * 0.8f);
            if (r.Variant == 5)
                PxCharBrush.Cracks(p, 0f, 1f, R * 1.0f * k, R * 0.36f * k, r.Seed + 99, r.Pal[3], 6, k * 0.85f);
        }

        private static void FieldFlames(PxPainter p, PxSkillRecipe r, float t, float k, float rx, float ry, int n)
        {
            for (int i = 0; i < n; i++)
            {
                float ang = Tau * (i + 0.25f) / n;
                float x = (float)Math.Cos(ang) * rx;
                float y = (float)Math.Sin(ang) * ry;
                float h = (7f + 9f * PxStick.H(r.Seed, i, 17)) * k * (0.85f + 0.3f * PxMath.Noise(t * 5f + i * 1.7f, r.Seed));
                if (h < 1.5f) continue;
                PxFlameBrush.Tongue(p, x, y + 1f, h, 1.9f + 1.0f * k, PxStick.HS(r.Seed, i, 18) * 0.4f,
                    r.Seed + i * 31, t, r.Pal, 0.8f);
            }
        }

        private static void DrawField(PxPainter p, PxSkillRecipe r, float t)
        {
            float R = r.Radius;
            float k = FieldK(r, t);
            if (k <= 0.02f) return;
            float hit = HitT(r);
            float grow = PxMath.Clamp(k / Math.Max(0.01f, r.Dur * 0.18f));
            float pulse = 0.88f + 0.12f * (float)Math.Sin(t * 4.4f + r.Seed);

            // 展开拍（前段快速撑开）：环从 0.3R 扩到 R
            float openQ = PxMath.Seg(t, 0f, Math.Min(0.30f, r.Dur * 0.18f));
            float rr = R * (0.3f + 0.7f * PxStick.EaseT(PxStick.Ease.Out, openQ));

            switch (r.Variant)
            {
                case 0: // 外环 + 沿环火舌
                    PxStick.Ring(p, 0f, 0f, rr, rr * 0.36f, 2.6f, r.Pal[2], 0.85f * k, 0.10f, t * 0.5f, 0);
                    PxStick.Ring(p, 0f, 0f, rr * 0.82f, rr * 0.30f, 1.6f, r.Pal[4], 0.6f * k, 0f, 0f, 0);
                    FieldFlames(p, r, t, k, rr * 0.92f, rr * 0.33f, 10 + (r.Count & 3));
                    break;
                case 1: // 火池
                    PxStick.Ring(p, 0f, 0f, rr, rr * 0.36f, 3f, r.Pal[1], 0.9f * k, 0f, 0f, 0);
                    FieldFlames(p, r, t, k, rr * 0.55f, rr * 0.20f, 8 + (r.Count & 3));
                    FieldFlames(p, r, t, k, rr * 0.88f, rr * 0.32f, 8);
                    break;
                case 2: // 三重环
                    for (int i = 0; i < 3; i++)
                    {
                        float q = PxMath.Wrap(t / 1.4f + i / 3f, 1f);
                        float qr = R * (0.28f + 0.72f * q) * pulse;
                        PxStick.Ring(p, 0f, 0f, qr, qr * 0.36f, 2.2f, i == 0 ? r.Pal[1] : r.Pal[3],
                            (1f - q) * 0.75f * k, 0.16f, i * 1.1f, 0);
                    }
                    FieldFlames(p, r, t, k, rr * 0.80f, rr * 0.29f, 7);
                    break;
                case 3: // 旋涡场
                    for (int arm = 0; arm < 5; arm++)
                    {
                        for (int j = 0; j < 9; j++)
                        {
                            float q = j / 8f;
                            float ang = arm * Tau / 5f + q * 2.4f + t * 1.5f;
                            float r2 = rr * (0.15f + 0.8f * q);
                            p.Dot((float)Math.Cos(ang) * r2, (float)Math.Sin(ang) * r2 * 0.36f,
                                q > 0.6f ? r.Pal[2] : r.Pal[3], 0.75f * k);
                        }
                    }
                    PxStick.Ring(p, 0f, 0f, rr, rr * 0.36f, 2f, r.Pal[3], 0.6f * k, 0.2f, -t, 0);
                    FieldFlames(p, r, t, k, rr * 0.86f, rr * 0.31f, 6);
                    break;
                case 4: // 三层叠场
                    for (int i = 0; i < 3; i++)
                    {
                        float ph = 0.5f + 0.5f * (float)Math.Sin(t * 4.2f - i * 0.9f);
                        PxStick.Ring(p, 0f, 0f, rr * (1f - i * 0.20f), rr * (1f - i * 0.20f) * 0.36f, 2.4f - i * 0.4f,
                            i == 0 ? r.Pal[1] : r.Pal[3], (0.45f + 0.45f * ph) * k, 0.12f, i * 0.7f + t * 0.4f, 0);
                    }
                    FieldFlames(p, r, t, k, rr * 0.42f, rr * 0.15f, 5);
                    break;
                default: // 裂网 + 喷口
                    PxStick.Ring(p, 0f, 0f, rr, rr * 0.36f, 2.6f, r.Pal[2], 0.8f * k, 0f, 0f, 0);
                    for (int i = 0; i < 6 + (r.Count & 1); i++)
                    {
                        float ang = Tau * (i + 0.5f) / 6f;
                        float x = (float)Math.Cos(ang) * rr * 0.72f;
                        float y = (float)Math.Sin(ang) * rr * 0.26f;
                        float h = (9f + 13f * PxStick.H(r.Seed, i, 21)) * k * (0.7f + 0.5f * PxMath.Noise(t * 6f + i, r.Seed));
                        PxFlameBrush.Tongue(p, x, y, h, 2.3f, PxStick.HS(r.Seed, i, 22) * 0.3f, r.Seed + 41 + i * 13, t, r.Pal, 1f);
                    }
                    break;
            }

            // 持续火星/余烬
            for (int i = 0; i < 10; i++)
            {
                float cyc = PxMath.Wrap(t / (0.8f + 0.5f * PxStick.H(r.Seed, i, 31)) + PxStick.H(r.Seed, i, 32), 1f);
                float kk = (1f - cyc) * k;
                if (kk <= 0.04f) continue;
                float ang = Tau * PxStick.H(r.Seed, i, 33);
                float rad = rr * (0.2f + 0.7f * PxStick.H(r.Seed, i, 34));
                PxEmberBrush.Ember(p, (float)Math.Cos(ang) * rad, (float)Math.Sin(ang) * rad * 0.36f - cyc * 14f,
                    kk, 1f, r.Spark, 0.3f);
            }

            // 命中拍中心闪
            PxStick.Impact(p, 0f, 0f, t, hit, R * 0.30f, 0.45f, r.Pal[0], r.Pal[2], r.Pal[1], r.Seed + 43, 8, 0.18f);
        }
    }
}