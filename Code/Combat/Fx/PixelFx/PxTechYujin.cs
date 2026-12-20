using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 余烬折壳·Ember Shell（px-tech-yujin）：纯特效层。
    /// 母题：一块斜置护板斜着挡下，格挡震裂 → 折裂 → 被抛飞。
    /// 保留特效：折裂护板两瓣与裂纹、受击白闪与冲击环、火星、落地残片烬火。
    /// 单位本身姿态由 ActorPosture 姿态控制器直接驱动，本层不再自绘单位剪影。
    /// 148×104、原点 (40,88)、1.1s、30fps、贴地。
    /// </summary>
    public sealed class PxTechYujin : IPxEffect
    {
        public const int FrameW = 148;
        public const int FrameH = 104;
        public const int FrameOx = 40;
        public const int FrameOy = 88;
        public const float Duration = 1.1f;
        public const int Fps = 30;

        public static readonly PxEffectMeta Meta = new PxEffectMeta("px-tech-yujin", "余烬折壳·Ember Shell",
            FrameW, FrameH, FrameOx, FrameOy, Duration, Fps, "ground");

        private const float Dur = 1.10f;
        private const float HitAt = 0.24f;     // 受击拍
        private const float SplitEnd = 0.36f;  // 裂纹走满
        private const float DetachEnd = 0.55f; // 两瓣外翻脱开
        private const float LandEnd = 0.80f;   // 残片落地
        private const float Gone = 1.05f;

        // 板心（局部）
        private static readonly float[] BoardC = { 6f, -19f };
        private const float BoardRot = 0.50f;

        // 板未折前的四角（板轴局部），裂纹把板分成上/下两瓣
        private static readonly float[][] SlabTop =
        {
            new[] { -15f, -5.5f }, new[] { -5f, -5.5f }, new[] { 7f, 5.5f }, new[] { -15f, 5.5f }
        };
        private static readonly float[][] SlabBot =
        {
            new[] { -5f, -5.5f }, new[] { 15f, -5.5f }, new[] { 15f, 5.5f }, new[] { 7f, 5.5f }
        };

        private readonly uint[] _s;
        private readonly uint[] _emb;
        private readonly uint _white;
        private readonly int _seed;
        private float _t;

        public PxTechYujin(uint[] palette = null, int seed = 7)
        {
            _s = PxColor.Fit(palette ?? new[]
            {
                PxColor.Hex("#17120F"), PxColor.Hex("#3A2C24"), PxColor.Hex("#654B3D"),
                PxColor.Hex("#8F6B52"), PxColor.Hex("#BC9270"), PxColor.Hex("#E4C49C")
            }, 6);
            _emb = new[]
            {
                PxColor.Hex("#FF8A2A"), PxColor.Hex("#FFC06A"), PxColor.White
            };
            _white = PxColor.White;
            _seed = seed * 13 + 7;
        }

        public void Update(float dt) { _t += dt; }

        // ======================= 背层：脚下灼痕 =======================

        public void DrawBack(PxPainter p)
        {
            float cool = 1f - PxMath.Seg(LandEnd, Gone, _t);
            PxCharBrush.Patch(p, 0f, -1f, 13f, 2.2f, _seed + 3, _s[0], _s[1], _s[3],
                0.10f + 0.16f * cool);
        }

        // ======================= 前层：折板 + 冲击定格 =======================

        public void Draw(PxPainter p)
        {
            float t = _t;

            PxStick.Shake(t, HitAt, 0.28f, 2.4f, _seed + 21, out float shx, out float shy);

            // 护板（受击前在中央；受击后折裂外翻；脱开后抛飞落地）
            DrawBoard(p, t, shx, shy);

            // 受击定格白闪 + 冲击环 + 火星
            PxStick.Impact(p, BoardC[0] + shx, BoardC[1] + shy, t, HitAt, 14f, 0.88f,
                _white, _emb[0], _emb[1], _seed + 31, 9, 0.18f);
            DrawShockRing(p, t, shx, shy);
            PxStick.Sparks(p, BoardC[0] + shx, BoardC[1] + shy, t, HitAt, 0.50f, 14,
                -2.50f, 0.50f, 26f, 80f, 260f, _seed + 41, _emb, 1f, 1.4f, -1f);

            // 落地残片余烬
            DrawLandedShards(p, t);
        }

        // ======================= 护板 =======================

        /// <summary>板变换：整板 → 裂纹走满 → 两瓣外翻 → 抛飞。</summary>
        private void BoardTransform(out float topDx, out float topDy, out float topRot,
            out float botDx, out float botDy, out float botRot)
        {
            topDx = botDx = BoardC[0];
            topDy = botDy = BoardC[1];
            topRot = botRot = BoardRot;

            if (_t < HitAt) return;

            if (_t < DetachEnd)
            {
                // 外翻脱开：上瓣向左上翻，下瓣向右下翻
                float k = PxMath.OutCubic(PxMath.Seg(_t, SplitEnd, DetachEnd));
                topDx = BoardC[0] - 5f * k; topDy = BoardC[1] - 4f * k; topRot = BoardRot - 0.55f * k;
                botDx = BoardC[0] + 6f * k; botDy = BoardC[1] + 4f * k; botRot = BoardRot + 0.50f * k;
                return;
            }

            // 抛飞：弹道（重力），落地后由残片层接管
            float ag = _t - DetachEnd;
            // 上瓣
            topDx = BoardC[0] - 5f - 14f * ag;
            topDy = BoardC[1] - 4f - 10f * ag + 80f * ag * ag;
            topRot = BoardRot - 0.55f - 4.0f * ag;
            // 下瓣
            botDx = BoardC[0] + 6f + 26f * ag;
            botDy = BoardC[1] + 4f - 4f * ag + 80f * ag * ag;
            botRot = BoardRot + 0.50f + 3.0f * ag;
        }

        private static void MapPt(float lx, float ly, float dx, float dy, float rot, out float wx, out float wy)
        {
            float cs = (float)Math.Cos(rot), sn = (float)Math.Sin(rot);
            wx = dx + lx * cs - ly * sn;
            wy = dy + lx * sn + ly * cs;
        }

        private void DrawBoard(PxPainter p, float t, float shx, float shy)
        {
            if (t >= LandEnd) return;

            BoardTransform(out float tDx, out float tDy, out float tRot, out float bDx, out float bDy, out float bRot);

            // 整板阶段：裂纹尚未走满时画整块；受击后按两瓣分别画
            bool whole = t < SplitEnd;
            float crackReach = PxMath.Clamp((t - HitAt) / (SplitEnd - HitAt));
            float fade = 1f - PxMath.Smooth(LandEnd - 0.12f, Gone, t);

            if (whole)
            {
                DrawSlab(p, SlabTop, tDx, tDy, tRot, fade, true);
                DrawSlab(p, SlabBot, bDx, bDy, bRot, fade, false);
                DrawCrack(p, tDx, tDy, tRot, crackReach, fade);
            }
            else
            {
                DrawSlab(p, SlabTop, tDx, tDy, tRot, fade, true);
                DrawSlab(p, SlabBot, bDx, bDy, bRot, fade, false);
                // 裂面孔缝透烬
                DrawSplitGlow(p, tDx, tDy, tRot, bDx, bDy, bRot, fade);
            }
        }

        /// <summary>画一瓣板：斑驳焦面 + 深色断口 + 上沿受光线。</summary>
        private void DrawSlab(PxPainter p, float[][] pts, float dx, float dy, float rot, float fade, bool top)
        {
            var world = new float[pts.Length][];
            for (int i = 0; i < pts.Length; i++)
            {
                MapPt(pts[i][0], pts[i][1], dx, dy, rot, out float wx, out float wy);
                world[i] = new[] { wx, wy };
            }
            // 面：噪声咬出焦面斑驳
            float x0 = world[0][0], x1 = x0, y0 = world[0][1], y1 = y0;
            foreach (var q in world)
            {
                if (q[0] < x0) x0 = q[0]; if (q[0] > x1) x1 = q[0];
                if (q[1] < y0) y0 = q[1]; if (q[1] > y1) y1 = q[1];
            }
            for (float py = y0 - 1f; py <= y1 + 1f; py += 1f)
                for (float px = x0 - 1f; px <= x1 + 1f; px += 1f)
                {
                    if (!PolyHit(world, px, py)) continue;
                    float n = PxStick.H(_seed, (int)(px * 3.1f), (int)(py * 3.3f));
                    if (n < 0.10f) continue;
                    uint col = n > 0.66f ? _s[4] : n > 0.36f ? _s[3] : _s[2];
                    p.Blend(px, py, col, 0.82f * fade);
                }
            // 断口一圈
            for (int i = 0; i < world.Length; i++)
            {
                var a = world[i]; var b = world[(i + 1) % world.Length];
                p.Line(a[0], a[1], b[0], b[1], _s[0], 0.95f * fade);
            }
            // 上沿受光一线
            var e0 = world[0]; var e1 = world[top ? 1 : 3];
            p.Line(e0[0], e0[1], e1[0], e1[1], _s[4], 0.75f * fade);
        }

        private static bool PolyHit(float[][] pts, float x, float y)
        {
            bool inside = false;
            for (int i = 0, j = pts.Length - 1; i < pts.Length; j = i++)
            {
                float xi = pts[i][0], yi = pts[i][1], xj = pts[j][0], yj = pts[j][1];
                if ((yi > y) != (yj > y) && x < (xj - xi) * (y - yi) / (yj - yi) + xi)
                    inside = !inside;
            }
            return inside;
        }

        /// <summary>受击裂纹：自板右上斜向左下撕开，缝里透暗红。</summary>
        private void DrawCrack(PxPainter p, float dx, float dy, float rot, float reach, float fade)
        {
            var a = new[] { -5f, -4.5f };
            var b = new[] { 7f, 4.5f };
            MapPt(a[0], a[1], dx, dy, rot, out float ax, out float ay);
            MapPt(b[0], b[1], dx, dy, rot, out float bx, out float by);
            if (reach <= 0.01f) return;
            float ex = PxMath.Lerp(ax, bx, reach), ey = PxMath.Lerp(ay, by, reach);
            p.Line(ax, ay, ex, ey, _s[0], 0.90f * fade);
            uint core = _t < HitAt + 0.08f ? _emb[2] : _emb[1];
            p.Line(ax, ay, ex, ey, core, 0.85f * fade * (1f - reach * 0.3f));
            if (reach > 0.5f)
                p.Glow(bx, by, 4f, _emb[0], 0.30f * fade);
        }

        /// <summary>外翻后两瓣之间的裂面孔缝透出烬光。</summary>
        private void DrawSplitGlow(PxPainter p, float tDx, float tDy, float tRot, float bDx, float bDy, float bRot, float fade)
        {
            MapPt(1f, 0f, tDx, tDy, tRot, out float tx, out float ty);
            MapPt(1f, 0f, bDx, bDy, bRot, out float bx, out float by);
            float mx = (tx + bx) * 0.5f, my = (ty + by) * 0.5f;
            p.Glow(mx, my, 5f, _emb[0], 0.30f * fade);
            p.Dot(mx, my, _emb[1], 0.80f * fade);
        }

        /// <summary>落地残片：两块带棱角的小焦板贴地冷却，烬火渐灭。</summary>
        private void DrawLandedShards(PxPainter p, float t)
        {
            if (t < LandEnd) return;
            float fade = 1f - PxMath.Smooth(LandEnd, Gone, t);
            if (fade <= 0.01f) return;
            float[][] spots =
            {
                new[] { 14f, -0.6f, -0.20f, 5.0f },
                new[] { 27f, -0.6f, 0.16f, 4.2f }
            };
            for (int i = 0; i < spots.Length; i++)
            {
                float sx = spots[i][0], sy = spots[i][1], rot = spots[i][2], sr = spots[i][3];
                float cs = (float)Math.Cos(rot), sn = (float)Math.Sin(rot);
                float[][] q =
                {
                    new[] { -sr, -sr * 0.5f }, new[] { sr * 0.7f, -sr * 0.6f },
                    new[] { sr, sr * 0.4f }, new[] { -sr * 0.6f, sr * 0.6f }
                };
                foreach (var pt in q)
                {
                    float rx = pt[0] * cs - pt[1] * sn;
                    float ry = pt[0] * sn + pt[1] * cs;
                    p.Px(sx + rx, sy + ry, _s[1]);
                }
                p.Dot(sx, sy, _s[2], 0.85f * fade);
                if (fade > 0.35f)
                    PxEmberBrush.Ember(p, sx, sy - 1f, 0.5f * fade, 0.8f, _emb, 0f);
            }
        }

        /// <summary>受击冲击环：贴地大环外扩 + 一道延迟残环。</summary>
        private void DrawShockRing(PxPainter p, float t, float shx, float shy)
        {
            float age = t - HitAt;
            if (age < 0f || age > 0.50f) return;
            float q = PxMath.Seg(age, 0f, 0.45f);
            if (q >= 1f) return;
            float e = PxMath.OutCubic(q);
            float rx = 6f + 22f * e;
            float a = (float)Math.Pow(1f - q, 1.2f);
            uint c1 = q < 0.35f ? _emb[1] : _s[3];
            PxStick.Ring(p, BoardC[0] + shx, BoardC[1] + shy, rx, rx * 0.32f, 3.2f - 1.8f * q, c1, a, 0f, 0f, 0);

            float q2 = PxMath.Seg(age - 0.07f, 0f, 0.45f);
            if (q2 > 0f && q2 < 1f)
            {
                float e2 = PxMath.OutCubic(q2);
                float rx2 = 6f + 22f * e2;
                PxStick.Ring(p, BoardC[0] + shx, BoardC[1] + shy, rx2, rx2 * 0.32f, 1.6f, _s[4],
                    0.50f * (float)Math.Pow(1f - q2, 1.3f), 0.18f, 0.08f, 0);
            }
        }
    }
}
