using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 风口·Gust Mouth（px-tech-fengkou）：张掌风口内吸特效。
    /// 现象母题：气流与火星被吸向胸口风口——四周流线向风口收、火星螺旋卷进；张掌瞬间白闪定格 + 小震屏 + 外扩冲击环，
    /// 内吸 hold 段一圈一圈往里收，收尾余尘落定、风口淡出。
    /// 单位本身姿态由 ActorPosture 姿态控制器驱动，本特效只画内吸流线、风口环、螺旋火星、冲击环、贴地淡痕等纯特效形状。
    /// 220×104、原点 (60,80)、2.2s、30fps、贴地。
    /// </summary>
    public sealed class PxTechFengkou : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-fengkou", "风口·Gust Mouth", 220, 104, 60, 80, 2.2f, 30, "ground");

        private const float Dur = 2.2f;
        private const float Form = 0.30f;      // 蓄势起
        private const float SnapAt = 0.52f;    // 张掌发力拍点
        private const float HoldEnd = 1.18f;   // 内吸定格结束
        private const float FocusY = -16f;
        private const float Rout = 56f;

        private readonly uint[] _hot;
        private readonly uint[] _spark;
        private readonly int _seed;
        private float _t;

        public PxTechFengkou(uint[] palette = null, int seed = 7)
        {
            var pal = palette ?? new[]
            {
                PxColor.Hex("#FFFFFF"), PxColor.Hex("#FFEBC8"), PxColor.Hex("#FFC078"),
                PxColor.Hex("#FF8A38"), PxColor.Hex("#C24E16"), PxColor.Hex("#7A2C0E"),
                PxColor.Hex("#2E1209")
            };
            _hot = PxColor.Fit(pal, 7);
            _spark = new[] { _hot[0], _hot[2], _hot[3], _hot[5] };
            _seed = seed * 19 + 5;
        }

        public void Update(float dt) { _t += dt; }

        /// <summary>内吸强度：蓄势渐起，张掌到顶，收臂后回落。</summary>
        private float SuckEnv()
        {
            return PxMath.Seg(_t, Form, Form + 0.10f) * (1f - PxMath.Seg(_t, HoldEnd, HoldEnd + 0.35f));
        }

        public void DrawBack(PxPainter p)
        {
            float suck = SuckEnv();
            float env = 1f - PxMath.Seg(_t, HoldEnd + 0.35f, Dur);

            // 脚下贴地淡痕
            GroundPatch(p, 0f, 17f, 3.4f, _seed + 3, _hot[6], _hot[5], 0.16f + 0.30f * suck);

            // 两侧背层流线：远端往风口方向弯收（淡、细）
            const int N = 14;
            for (int i = 0; i < N; i++)
            {
                float ang = PxStick.Tau * i / N + PxStick.HS(_seed, i, 1) * 0.14f;
                float ox = (float)Math.Cos(ang) * Rout;
                float oy = FocusY + (float)Math.Sin(ang) * Rout * 0.45f;
                float rr = Rout * (1f - 0.70f * PxMath.Seg(_t, Form, SnapAt) * suck);
                float ix = (float)Math.Cos(ang) * rr;
                float iy = FocusY + (float)Math.Sin(ang) * rr * 0.45f;
                p.Line(ox, oy, ix, iy, _hot[3], 0.22f * suck * env);
            }

            // 中央空心风口环：只围一圈被拉弯的流线，中心不填色
            float pulse = 0.5f + 0.5f * (float)Math.Sin(PxStick.Tau * 3.0f * _t);
            float rx = 11f + 3f * pulse;
            PxStick.Ring(p, 0f, FocusY, rx, rx * 0.55f, 1.4f, _hot[3], 0.65f * suck * env, 0.18f, 0.2f, 0);
            // 内吸缩环：hold 段一圈一圈往里收
            float inner = 1f - PxMath.Seg(_t, SnapAt, HoldEnd);
            if (inner > 0.02f)
                PxStick.Ring(p, 0f, FocusY, 16f * inner + 6f, (16f * inner + 6f) * 0.55f, 1f,
                    _hot[4], 0.45f * suck * env, 0f, 0f, 0);
        }

        public void Draw(PxPainter p)
        {
            float t = _t;
            float suck = SuckEnv();
            float env = 1f - PxMath.Seg(t, HoldEnd + 0.35f, Dur);

            PxStick.Shake(t, SnapAt, 0.22f, 2.4f, _seed + 21, out float shx, out float shy);

            // 1) 内吸流线（前层：近端亮头）
            DrawInflow(p, suck, env, shx, shy);

            // 2) 张掌定格白闪冲击帧
            PxStick.Impact(p, shx, FocusY + shy, t, SnapAt, 21f, 0.92f, _hot[0], _hot[2], _hot[1],
                _seed + 31, 9, 0.22f);

            // 3) 冲击外扩环
            float age = t - SnapAt;
            if (age > 0f && age < 0.55f)
            {
                float q = PxMath.Seg(age, 0f, 0.55f);
                float e = PxMath.OutCubic(q);
                PxStick.Ring(p, shx, FocusY + shy, 10f + 44f * e, (10f + 44f * e) * 0.30f,
                    2.5f - 1.6f * q, q < 0.35f ? _hot[1] : _hot[3], (float)Math.Pow(1f - q, 1.2f), 0f, 0f, 0);
            }

            // 4) 被吸向胸口的火星/尘点（螺旋卷进）
            DrawInspiraling(p, suck, env);
        }

        /// <summary>四周流线：外沿往风口收，近端一段亮头。</summary>
        private void DrawInflow(PxPainter p, float suck, float env, float shx, float shy)
        {
            if (suck <= 0.02f) return;
            const int N = 14;
            float prog = PxMath.Seg(_t, Form, SnapAt);
            for (int i = 0; i < N; i++)
            {
                float ang = PxStick.Tau * i / N + PxStick.HS(_seed, i, 3) * 0.14f;
                float ox = (float)Math.Cos(ang) * Rout;
                float oy = FocusY + (float)Math.Sin(ang) * Rout * 0.45f;
                float rr = Rout * (1f - 0.78f * prog * suck);
                float ix = (float)Math.Cos(ang) * rr;
                float iy = FocusY + (float)Math.Sin(ang) * rr * 0.45f;
                p.Line(ox, oy, ix, iy, _hot[3], 0.34f * suck * env);
                // 近端亮头
                float hx = (float)Math.Cos(ang) * rr * 0.72f;
                float hy = FocusY + (float)Math.Sin(ang) * rr * 0.72f * 0.45f;
                p.Line(ix, iy, hx, hy, _hot[2], 0.55f * suck * env);
                // 掌心两点热光（张掌后）
                if (i < 2)
                {
                    float side = i == 0 ? -1f : 1f;
                    p.Dot(shx + side * 22f, FocusY - 4f + shy, _hot[1], 0.55f * suck * env);
                }
            }
        }

        /// <summary>火星/尘点螺旋卷向胸口：越近越亮，收尾落回地面。</summary>
        private void DrawInspiraling(PxPainter p, float suck, float env)
        {
            const int N = 18;
            float prog = PxMath.Seg(_t, Form, SnapAt);
            for (int i = 0; i < N; i++)
            {
                float ang0 = PxStick.H(_seed, i, 11) * PxStick.Tau;
                float rad0 = 16f + 30f * PxStick.H(_seed, i, 12);
                float spin = PxStick.H(_seed, i, 13) > 0.5f ? 1f : -1f;
                float size = 0.8f + 0.7f * PxStick.H(_seed, i, 14);
                float age = Math.Max(0f, _t - Form);
                float ang = ang0 + spin * 2.2f * age;
                float rad = rad0 * (1f - 0.72f * prog * suck);
                float x = (float)Math.Cos(ang) * rad;
                float y = FocusY + (float)Math.Sin(ang) * rad * 0.50f;
                float k = suck * (1f - rad / rad0) * env;
                if (k <= 0.03f) continue;
                uint c = k > 0.55f ? _hot[1] : k > 0.30f ? _hot[2] : _hot[3];
                p.Dot(x, y, c, Math.Min(1f, k + 0.15f));
                if (k > 0.5f) p.Glow(x, y, 2.0f * size, _hot[1], 0.22f * k);
            }
        }

        /// <summary>贴地一摊淡痕：压扁椭圆网格混合，不出实心块。</summary>
        private void GroundPatch(PxPainter p, float cx, float rx, float ry, int seed,
            uint colDark, uint colMid, float alpha)
        {
            if (alpha <= 0.02f) return;
            for (int gy = -(int)Math.Ceiling(ry); gy <= (int)Math.Ceiling(ry); gy++)
            {
                for (int gx = -(int)Math.Ceiling(rx); gx <= (int)Math.Ceiling(rx); gx++)
                {
                    float dx = gx / rx, dy = gy / Math.Max(0.8f, ry);
                    if (dx * dx + dy * dy > 1f) continue;
                    float jitter = 1f + 0.3f * (PxStick.H(seed, gx, gy) - 0.5f);
                    p.Blend(cx + gx, gy, PxColor.Mix(colDark, colMid, 0.5f), alpha * jitter * 0.5f);
                }
            }
        }
    }
}
