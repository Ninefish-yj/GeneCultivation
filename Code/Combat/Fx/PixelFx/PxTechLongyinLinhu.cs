using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 龙吟·鳞护（px-tech-longyin_linhu）：长吟反过来护住自身，鳞甲般的暖片叠在身外，
    /// 闻声而退的冲击，一时近不得身。
    /// 自绘重做（暖橙红 8 阶，228×150 / 2.6s / 30fps / 贴地）。
    /// 分镜：起手一声长吟鼓荡（身周热辉一涨、两道下行声浪弧，0–0.15s）→ 鳞甲暖片一圈圈叠在身外成护罩
    /// （三圈错落鳞壳，逐圈增加，0.05–0.55s）→ 同时一圈圈厚重手绘声浪冲击环被往外推：厚实、带断口毛边的
    /// 实心环带 + 沿环小焰，把靠近的锋芒/火点震退，外圈散出被推开的火星与短弧 → 鳞护渐暗、余烬收尾。
    /// 全程实心落色，不用薄线椭圆环、不用网点填充、不用白色星爆。
    /// </summary>
    public sealed class PxTechLongyinLinhu : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-longyin_linhu", "龙吟·鳞护", 228, 150, 114, 124, 2.6f, 30, "ground");

        private static readonly uint C0 = PxColor.Hex("#100402");
        private static readonly uint C1 = PxColor.Hex("#351509");
        private static readonly uint C2 = PxColor.Hex("#531F0D");
        private static readonly uint C3 = PxColor.Hex("#923816");
        private static readonly uint C4 = PxColor.Hex("#D05420");
        private static readonly uint C5 = PxColor.Hex("#FF6A2A");
        private static readonly uint C6 = PxColor.Hex("#FFB88A");
        private static readonly uint C7 = PxColor.Hex("#FFDDC5");
        private static readonly uint[] Spark =
        {
            PxColor.Hex("#FFDDC5"), PxColor.Hex("#FFA545"), PxColor.Hex("#FF6A2A"), PxColor.Hex("#DA4E1C")
        };

        private static readonly PxTechFamKit.Ramp ScaleRamp = new PxTechFamKit.Ramp(C1, C2, C3, C4, C6);
        private static readonly PxTechFamKit.Ramp ScaleHot = new PxTechFamKit.Ramp(C2, C3, C4, C5, C7);

        private const float Cy = -34f;
        private const int Rings = 3, PerRing = 8;
        private readonly int _seed = 8868;
        private float _t;

        public void Update(float dt) { _t += dt; }

        private float Pop { get { return PxMath.OutCubic(PxMath.Seg(_t, 0.05f, 0.55f)); } }
        private float Settle { get { return 1f - PxMath.Smooth(1.95f, 2.68f, _t); } }

        /// <summary>第 ring 圈护罩鳞的位置（错落三圈，半径逐圈加大）。</summary>
        private void ShellPoint(int ring, float u, out float x, out float y)
        {
            float rx = 28f + 11f * ring;
            float ry = rx * 0.82f;
            float ang = (float)Math.PI * (1.18f + 0.64f * u);
            x = rx * (float)Math.Cos(ang);
            y = Cy + ry * (float)Math.Sin(ang);
        }

        // ======================= 背层：压影与热辉 =======================

        public void DrawBack(PxPainter p)
        {
            float k = Pop * Settle;
            if (_t < 0.04f || k <= 0.02f) return;
            { float _ea = k; if (_ea > 0.18f) p.Ellipse(0f, 1f, 32f, 5.0f, C1, 1f); }
            p.Glow(0f, Cy, 34f, C4, 0.16f * k);
        }

        // ======================= 前层 =======================

        public void Draw(PxPainter p)
        {
            float t = _t;
            if (t < 0.02f) return;
            float settle = Settle;
            if (settle <= 0.01f) return;

            DrawChant(p, t);
            DrawShell(p, settle, t);
            DrawWaveRings(p, settle, t);
            DrawRepel(p, t);
            DrawEmbers(p, settle, t);
        }

        /// <summary>起手长吟鼓荡：身周热辉一涨 + 两道向下压的声浪弧。</summary>
        private void DrawChant(PxPainter p, float t)
        {
            if (t > 0.30f) return;
            float q = PxMath.Seg(t, 0f, 0.15f);
            p.Glow(0f, Cy, 26f + 18f * q, C5, 0.22f * q);
            for (int j = 0; j < 2; j++)
            {
                float yy = Cy - 30f + 18f * q + j * 10f;
                float r = 26f + 8f * j;
                PxStick.Arc(p, 0f, yy, r, 0.16f * (float)Math.PI, 0.84f * (float)Math.PI,
                    j == 0 ? C6 : C5, 1f, 0.30f, 2.2f * (1f - 0.4f * q));
                PxStick.Arc(p, 0f, yy - 2f, r, 0.22f * (float)Math.PI, 0.78f * (float)Math.PI,
                    C3, 1f, 0.30f, 1.6f * (1f - 0.4f * q));
            }
        }

        /// <summary>三圈错落鳞壳：自内而外逐圈叠出，刚叠上的一圈更亮。</summary>
        private void DrawShell(PxPainter p, float settle, float t)
        {
            if (settle < 0.25f) return;
            float pop = Pop;
            for (int ring = 0; ring < Rings; ring++)
            {
                float ringT0 = 0.05f + 0.16f * ring;
                float ringPop = PxMath.Smooth(ringT0, ringT0 + 0.22f, t);
                if (ringPop <= 0.02f) continue;
                for (int i = 0; i < PerRing; i++)
                {
                    float u = (i + 0.5f) / PerRing;
                    ShellPoint(ring, u, out float x, out float y);
                    float scalePop = PxMath.Smooth(ringT0 + 0.02f * i, ringT0 + 0.18f + 0.02f * i, t);
                    if (scalePop <= 0.02f) continue;
                    float dx = -x, dy = Cy - y;
                    float tipAng = (float)Math.Atan2(dx, dy);
                    float sz = (6.6f + 1.4f * ring) * (0.94f + 0.10f * scalePop);
                    bool hot = ringPop > 0.8f;
                    PxTechFamKit.Scale(p, x, y, sz, tipAng, hot ? ScaleHot : ScaleRamp,
                        scalePop * ringPop * settle);
                }
            }
            // 壳内暗暖身块，把鳞甲锚在身上
            if (pop > 0.2f)
                { float _ea = pop*settle; if (_ea > 0.18f) p.Ellipse(0f, Cy, 15f, 19f, C1, 1f); }
        }

        /// <summary>厚重声浪冲击环：三道错相外推的实心厚环带，留一道断口，沿环排短焰。</summary>
        private void DrawWaveRings(PxPainter p, float settle, float t)
        {
            for (int j = 0; j < 3; j++)
            {
                float t0 = 0.30f + 0.16f * j;
                float age = t - t0;
                if (age < 0f || age > 0.50f) continue;
                float q = PxMath.OutCubic(PxMath.Seg(age, 0f, 0.34f));
                float rx = 20f + 56f * q;
                float ry = rx * 0.30f;
                uint mid = q < 0.5f ? C5 : C4;
                uint hot = q < 0.5f ? C7 : C6;
                float aa = (1f - 0.5f * q) * settle;
                // 两段弧拼成带断口的厚环（断口朝右前方）
                PxTechFamKit.GroundBandArc(p, 0f, 0f, rx, ry, 0.72f, C2, mid, hot, aa,
                    0.18f * (float)Math.PI, 0.82f * (float)Math.PI);
                PxTechFamKit.GroundBandArc(p, 0f, 0f, rx, ry, 0.72f, C2, mid, hot, aa,
                    1.18f * (float)Math.PI, 1.82f * (float)Math.PI);
                // 沿环短焰
                for (int i = 0; i < 5; i++)
                {
                    float ang = (float)Math.PI * (0.30f + 0.40f * i / 4f);
                    float fx = rx * (float)Math.Cos(ang);
                    float fy = ry * (float)Math.Sin(ang);
                    float h = (7f + 3f * PxStick.H(_seed, j * 9 + i, 3)) * q * settle;
                    if (h < 2.5f) continue;
                    PxTechFamKit.SolidFlame(p, fx, fy, h, 4.6f, 0f, 0.8f, t + i * 0.1f,
                        _seed + 30 + j * 9 + i, C3, C5, C6, aa);
                }
            }
        }

        /// <summary>闻声而退：外圈被推开的火星与短弧，向外散出。</summary>
        private void DrawRepel(PxPainter p, float t)
        {
            if (t < 0.35f) return;
            PxStick.Sparks(p, 0f, Cy - 4f, t, 0.35f, 0.60f, 12, -0.2f, 2.8f, 20f, 52f, 60f,
                _seed + 50, Spark, 1f, 1.4f, 0f);
            // 两道被推出去的短弧
            for (int j = 0; j < 2; j++)
            {
                float cyc = PxMath.Fract((t - 0.35f) * 1.4f + j * 0.5f);
                if (cyc < 0.05f || cyc > 0.85f) continue;
                float rr = 24f + 44f * cyc;
                PxStick.Arc(p, 0f, 0f, rr, 0.30f * (float)Math.PI, 0.70f * (float)Math.PI,
                    j == 0 ? C5 : C4, 1f, 0.30f, 2.0f * (1f - 0.5f * cyc));
            }
        }

        /// <summary>壳面弹溅火星 + 上浮烬屑；贴地余温点留到最后一帧。</summary>
        private void DrawEmbers(PxPainter p, float settle, float t)
        {
            float k = Pop * settle;
            if (k > 0.05f)
            {
                for (int i = 0; i < 8; i++)
                {
                    float life = 0.9f + 0.5f * PxStick.H(_seed, i, 31);
                    float cyc = PxMath.Fract(t * 0.85f / life + PxStick.H(_seed, i, 32));
                    float bx = -30f + 60f * PxStick.H(_seed, i, 33);
                    float x = bx + 4f * cyc;
                    float y = -4f - 40f * cyc;
                    PxEmberBrush.Ember(p, x, y, (1f - cyc) * k, 1.5f, Spark, 0.3f);
                }
            }
            if (Settle > 0.01f)
            {
                for (int i = 0; i < 5; i++)
                {
                    float ex = -28f + 14f * i;
                    p.Dot(ex, 1f, C4, 1f);
                }
            }
        }
    }
}
