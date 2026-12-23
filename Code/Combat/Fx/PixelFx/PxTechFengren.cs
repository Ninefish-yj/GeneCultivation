using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 焚风刃·Gust Lash（px-tech-fengren）：回旋风刃特效。
    /// 刃势母题：一记侧甩甩出回旋风刃沿上弧飞出 → 刃尖命中定格（白闪冲击帧 + 横向风丝 + 火星）
    /// → 风刃沿下弧绕回手侧 → 余韵消散。单位本身姿态由 ActorPosture 姿态控制器驱动，本特效只画风刃月牙、风丝、冲击环、火星等纯特效形状。
    /// 128×96、原点 (36,84)、1.0s、30fps、贴地。
    /// </summary>
    public sealed class PxTechFengren : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta("px-tech-fengren", "焚风刃·Gust Lash",
            128, 96, 36, 84, 1f, 30, "ground");

        private const float PrepEnd = 0.16f;
        private const float FlickEnd = 0.30f;
        private const float ImpactAt = 0.34f;
        private const float ReturnEnd = 0.64f;
        private const float TailEnd = 0.82f;

        // 挥刃枢轴（出手手侧，局部坐标）
        private const float Px = 4f, Py = -24f;

        private readonly uint[] _hot;
        private readonly uint[] _spark;
        private readonly int _seed;
        private float _t;

        public PxTechFengren(uint[] palette = null, int seed = 7)
        {
            var pal = palette ?? new[]
            {
                PxColor.White, PxColor.Hex("#FFE4C4"), PxColor.Hex("#FFA04A"),
                PxColor.Hex("#E85526"), PxColor.Hex("#B83218"), PxColor.Hex("#6E1610"),
                PxColor.Hex("#240A06")
            };
            _hot = PxColor.Fit(pal, 7);
            _spark = new[]
            {
                PxColor.Hex("#FFF3A6"), PxColor.Hex("#FFE26B"),
                PxColor.Hex("#FF8A2A"), PxColor.Hex("#F2561D")
            };
            _seed = seed * 37 + 11;
        }

        public void Update(float dt) { _t += dt; }

        public void DrawBack(PxPainter p)
        {
            // 贴地风涡影：随刃势起落，第一帧起就垫住画面
            float k = _t < ImpactAt ? 0.55f + 0.45f * PxMath.Seg(_t, 0f, ImpactAt)
                : 1f - 0.25f * PxMath.Seg(_t, TailEnd, 1f);
            p.Ellipse(4f, 1.5f, 20f * k, 4.0f * k, _hot[6], 1f);
            p.Ellipse(4f, 1.5f, 13f * k, 2.5f * k, _hot[5], 1f);
        }

        public void Draw(PxPainter p)
        {
            float t = _t;

            PxStick.Shake(t, ImpactAt, 0.22f, 2.4f, _seed + 21, out float shx, out float shy);

            // 0) 起手凝刃（0–0.16s）：掌侧回旋聚风，第一帧起就有像素
            DrawPrep(p, t);

            // 1) 回旋风刃：上弧甩出 → 下弧绕回
            DrawBlade(p, t, shx, shy);

            // 2) 命中定格实心热核 + 短热浪芒（不做白色尖角星爆）
            DrawImpact(p, t, shx, shy);

            // 3) 落点横向风丝 + 火星
            DrawHitStreaks(p, t, shx, shy);
            PxStick.Sparks(p, 26f, -32f, t, ImpactAt, 0.52f, 20, -2.40f, -0.60f, 34f, 96f, 150f,
                _seed + 41, _spark, 1f, 1.4f, 0f);

            // 4) 收束：刃痕压暗 + 沿弧溅落的火星
            DrawAfterGlow(p, t);

            // 5) 余韵：一缕暖烟拖散 + 余烬（到末帧）
            DrawTailSmoke(p, t);
        }

        /// <summary>起手凝刃：掌侧一小段回旋热弧越转越实，配聚风点与绕转火星。</summary>
        private void DrawPrep(PxPainter p, float t)
        {
            if (t > PrepEnd + 0.05f) return;
            float k = PxMath.Seg(t, 0f, PrepEnd);
            float r = 8f + 5f * k;
            float spin = -1.0f + 1.4f * t;
            PxStick.Arc(p, Px, Py, r, spin - 0.9f, spin + 0.9f, _hot[2], 1f, 1f, 3f);
            PxStick.Arc(p, Px, Py, r - 1.7f, spin - 0.75f, spin + 0.8f, _hot[1], 1f, 1f, 2f);
            PxStick.Arc(p, Px, Py, r - 3.1f, spin - 0.5f, spin + 0.55f, _hot[0], 1f, 1f, 1f);
            p.Circle(Px + 4f, Py - 2f, 2.6f, _hot[3], 1f);
            p.Circle(Px + 4f, Py - 2f, 1.5f, _hot[1], 1f);
            p.Dot(Px + 3.4f, Py - 2.6f, _hot[0], 1f);
            for (int i = 0; i < 10; i++)
            {
                float ang = PxStick.H(_seed, i, 61) * PxStick.Tau + t * 9f;
                float rr = 9f + 6f * PxStick.H(_seed, i, 62);
                p.Dot(Px + (float)Math.Cos(ang) * rr, Py + (float)Math.Sin(ang) * rr * 0.62f,
                    i % 2 == 0 ? _hot[3] : _hot[2], 1f);
            }
        }

        /// <summary>
        /// 回旋风刃：甩出段沿上弧（-2.00→-0.35 弧度）半径 8→28；绕回段沿下弧（0.50→2.10 弧度）半径 25→8。
        /// 刃身加厚、带外缘高光与内缘暗拖，弯出去的风尾多甩几粒余烬。
        /// </summary>
        private void DrawBlade(PxPainter p, float t, float shx, float shy)
        {
            float cx = Px + shx, cy = Py + shy;

            // 甩出：上弧月牙，带 2 道拖影
            float outAge = t - PrepEnd;
            if (outAge >= 0f && outAge < 0.26f)
            {
                float q = PxMath.Seg(outAge, 0f, 0.18f);
                float r = 8f + 20f * PxMath.OutQuad(q);
                float a1 = -2.00f + 1.65f * q;
                float w = 9f * (0.45f + 0.55f * q);
                PxStick.Crescent(p, cx, cy, r, -2.00f, a1, w, 1f, _hot[0], _hot[2], _hot[4], 1f, 2, 0.12f, 0.56f);
                if (w > 3f)
                {
                    // 外缘亮边 + 内缘暗拖，让刃身更厚实
                    PxStick.Crescent(p, cx, cy, r + 2.2f, -2.00f, a1, 2.2f, 1f, _hot[1], _hot[2], _hot[3], 1f, 1, 0.10f, 0.50f);
                    PxStick.Crescent(p, cx, cy, r - w * 0.5f, -2.00f, a1, 2.6f, 1f, _hot[3], _hot[4], _hot[5], 1f, 0, 0f, 0.50f);
                }
                for (int i = 0; i < 9; i++)
                {
                    float u = PxStick.H(_seed, i, 71);
                    float ang = -2.00f + (a1 + 2.00f) * u;
                    float rr = r - 3f - 4f * PxStick.H(_seed, i, 72);
                    p.Dot(cx + (float)Math.Cos(ang) * rr, cy + (float)Math.Sin(ang) * rr,
                        i % 3 == 0 ? _hot[0] : _hot[3], 1f);
                }
            }

            // 绕回：下弧月牙，半径收缩，逐段散掉
            float retAge = t - 0.40f;
            if (retAge >= 0f && retAge < 0.30f)
            {
                float q2 = PxMath.Seg(retAge, 0f, 0.26f);
                float r2 = 25f - 17f * PxMath.OutQuad(q2);
                float a0 = 0.50f;
                float a1 = 2.10f - 0.55f * q2;
                float w2 = 8f * (1f - 0.35f * q2);
                PxStick.Crescent(p, cx, cy, r2, a0, a1, w2, 1f, _hot[1], _hot[3], _hot[5], 1f, 2, 0.12f, 0.58f);
                PxStick.Crescent(p, cx, cy, r2 + 2f, a0, a1, 2.0f, 1f, _hot[2], _hot[3], _hot[4], 1f, 0, 0f, 0.50f);
            }
        }

        /// <summary>命中定格：实心热核 + 短热浪芒 + 外扩热浪环（暖色实心，不做白星爆）。</summary>
        private void DrawImpact(PxPainter p, float t, float shx, float shy)
        {
            float age = t - ImpactAt;
            if (age < 0f || age > 0.24f) return;
            float q = PxMath.Seg(age, 0f, 0.24f);
            float hx = 26f + shx, hy = -32f + shy;
            float rr = 7f + 8f * PxMath.OutQuad(q);
            if (q < 0.78f)
            {
                p.Circle(hx, hy, rr * 0.60f, _hot[2], 1f);
                p.Circle(hx, hy, rr * 0.34f, _hot[0], 1f);
            }
            const int n = 10;
            for (int i = 0; i < n; i++)
            {
                float ang = PxStick.Tau * i / n + 0.2f * PxStick.H(_seed, i, 81);
                float cs = (float)Math.Cos(ang), sn = (float)Math.Sin(ang);
                float r0 = rr * 0.72f;
                float r1 = rr * (0.98f + 0.22f * PxStick.H(_seed, i, 82));
                PxStick.Seg(p, hx + cs * r0, hy + sn * r0, hx + cs * r1, hy + sn * r1, 1,
                    i % 3 == 0 ? _hot[1] : _hot[2], 1f);
            }
            if (q < 0.72f)
                PxStick.Ring(p, hx, hy, 8f + 17f * q, 8f + 17f * q, 1.8f, _hot[3], 1f, 0f, 0f, 0);
        }

        /// <summary>落点横向风丝：向两侧短扇开，不做放射星爆。</summary>
        private void DrawHitStreaks(PxPainter p, float t, float shx, float shy)
        {
            float age = t - ImpactAt;
            if (age < 0f || age > 0.24f) return;
            float k = 1f - age / 0.24f;
            float hx = 26f + shx, hy = -32f + shy;
            int fan = (int)Math.Round(5f * k) + 2;
            for (int i = 0; i < fan; i++)
            {
                float a2 = (i - (fan - 1) * 0.5f) * 0.17f;
                float ln = 7f + 9f * k;
                uint col = i == fan / 2 ? _hot[0] : _hot[2];
                p.Line(hx, hy, hx + ln * (float)Math.Cos(a2), hy + ln * (float)Math.Sin(a2), col, 1f);
                p.Line(hx, hy + 1.2f, hx + ln * 0.7f * (float)Math.Cos(a2), hy + 1.2f + ln * 0.7f * (float)Math.Sin(a2), _hot[3], 1f);
            }
        }

        /// <summary>收束：刃痕沿整段扫弧压暗成残痕，弧沿滑落零星火星。</summary>
        private void DrawAfterGlow(PxPainter p, float t)
        {
            if (t < 0.52f) return;
            float dim = PxMath.Seg(t, 0.52f, 0.88f);
            uint cOut = dim < 0.5f ? _hot[4] : _hot[5];
            uint cIn = dim < 0.5f ? _hot[3] : _hot[4];
            uint cCore = dim < 0.5f ? _hot[2] : _hot[3];
            const float a0 = -2.00f, a1 = 0.95f, rr = 22f;
            PxStick.Arc(p, Px + 2f, Py, rr, a0, a1, cOut, 1f, 1f, 4f);
            PxStick.Arc(p, Px + 2f, Py, rr - 2.4f, a0 + 0.10f, a1 - 0.10f, cIn, 1f, 1f, 2.4f);
            PxStick.Arc(p, Px + 2f, Py, rr - 4.6f, a0 + 0.25f, a1 - 0.25f, cCore, 1f, 1f, 1.4f);
            for (int i = 0; i < 12; i++)
            {
                float h0 = PxStick.H(_seed + 7, i, 91);
                float ang = a0 + (a1 - a0) * h0;
                float fall = PxMath.Fract(t * 0.9f + h0 * 3f);
                float rx2 = rr + 2f + 8f * fall;
                float ex = Px + 2f + (float)Math.Cos(ang) * rx2;
                float ey = Py + (float)Math.Sin(ang) * rx2 * 0.82f + 4f * fall * fall + 6f * dim;
                if (ey > 2f) continue;
                p.Dot(ex, ey, i % 3 == 0 ? _hot[1] : _hot[3], 1f);
                if (i % 4 == 0) p.Dot(ex - 0.8f, ey - 0.8f, _hot[4], 1f);
            }
        }

        /// <summary>余韵：一缕暖烟斜拖散开 + 余烬点，末帧仍在。</summary>
        private void DrawTailSmoke(PxPainter p, float t)
        {
            if (t < 0.58f) return;
            float drift = PxMath.Seg(t, 0.58f, 1.0f);
            float grow = PxMath.Seg(t, 0.58f, 0.80f);
            if (grow <= 0.05f) return;
            int n = 6 + (int)Math.Round(8f * grow);
            for (int i = 0; i < n; i++)
            {
                float u = i / 13f;
                float x = 6f + 26f * u * (0.35f + 0.65f * drift) + 2.2f * (float)Math.Sin(u * 9f + t * 5f);
                float y = -8f - 32f * u * (0.40f + 0.60f * drift);
                p.Circle(x, y, 1.2f + 1.2f * u, u < 0.4f ? _hot[3] : _hot[4], 1f);
                p.Dot(x + 0.9f, y - 0.5f, _hot[3], 1f);
                if (i % 2 == 0) p.Dot(x + 1.4f, y - 0.9f, _hot[2], 1f);
                if (i % 5 == 0) p.Dot(x - 1.2f, y + 0.8f, _hot[1], 1f);
            }
            // 烟尾余烬
            for (int i = 0; i < 6; i++)
            {
                float hx2 = PxStick.H(_seed + 13, i, 95);
                float hy2 = PxStick.H(_seed + 13, i, 96);
                float fx = 4f + 26f * hx2 * (0.4f + 0.6f * drift);
                float fy = -6f - 22f * hy2 - 8f * drift;
                p.Dot(fx, fy, i % 2 == 0 ? _hot[2] : _hot[3], 1f);
            }
        }
    }
}
