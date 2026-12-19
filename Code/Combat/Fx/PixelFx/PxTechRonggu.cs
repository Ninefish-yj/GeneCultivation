using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 熔骨穿·Molten Pierce（px-tech-ronggu）：WorldBox 单位逐帧动作重做。
    /// 动作母题：收拳直刺贯穿——WorldBox 单位侧身收拳蓄力（压身、拳拉回腰侧），随即拧腰一拳直刺贯穿目标，
    /// 拳路一道灼白贯穿线；命中端白闪冲击定格 + 火星碎甲外崩，拳路余温收拢回弹，熔边熔滴余韵散尽。
    /// 关键姿态链：中立预备 → 收拳蓄力（squash）→ 拧腰直刺（stretch + 错位残影 + 贯穿线）
    /// → 贯穿定格（冲击帧 hold）→ 收拳回弹 → 余温淡出。
    /// 196×76、原点 (34,62)、0.75s 一次性、30fps、贴地。
    /// </summary>
    public sealed class PxTechRonggu : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta("px-tech-ronggu", "熔骨穿·Molten Pierce",
            196, 76, 34, 62, 0.75f, 30, "ground");

        private const float Dur = 0.75f;
        private const float ChargeEnd = 0.18f;  // 收拳蓄力结束
        private const float HitAt = 0.27f;      // 拳到目标、冲击定格
        private const float HoldEnd = 0.42f;    // 贯穿定格结束
        private const float RecoverEnd = 0.60f; // 回弹结束
        private const float Gone = 0.75f;

        // 目标点（局部坐标，地面 y=0）
        private const float Tx = 50f;
        private const float Ty = -22f;

        private readonly uint[] _hot;
        private readonly uint[] _spark;
        private readonly uint _char, _soot, _ember;
        private readonly int _seed;
        private float _t;

        // WorldBox 单位骨架关键姿态：u, hx, hy, lean, aL1, aL2, aR1, aR2, lL1, lL2, lR1, lR2, scale
        private static readonly float[] PoseKeys =
        {
            0.000f,  0f, -16f,  0f, -20f,  0f,  20f,  0f, -14f,  4f, 14f, -4f, 1.00f, // 中立预备
            0.200f, -2f, -13f,-10f, -34f,-18f, -14f, 74f, -24f, 10f, 24f,-10f, 0.90f, // 收拳蓄力（squash）
            0.360f, 12f, -15f, 12f, -50f, -6f,  86f,  2f, -30f,  6f, 28f,-16f, 1.12f, // 拧腰直刺（stretch）
            0.460f, 13f, -15f, 13f, -46f, -8f,  86f,  2f, -28f,  8f, 26f,-14f, 1.06f, // 贯穿定格
            0.700f,  2f, -16f,  2f, -26f, -6f,  40f, 40f, -16f,  6f, 16f, -6f, 0.96f, // 收拳回弹
            1.000f,  0f, -16f,  0f, -20f,  0f,  20f,  0f, -14f,  4f, 14f, -4f, 1.00f,
        };

        // 体温（0 灰 → 1 白热）
        private static readonly float[] HeatKeys =
        {
            0.000f, 0.10f, 0.200f, 0.30f, 0.360f, 1.00f, 0.460f, 0.85f,
            0.700f, 0.30f, 1.000f, 0.08f
        };

        private static readonly float[] AlphaKeys =
        {
            0.000f, 0.55f, 0.100f, 0.85f, 0.360f, 1.00f, 0.620f, 0.80f,
            0.850f, 0.35f, 1.000f, 0.00f
        };

        public PxTechRonggu() : this(null, 4) { }

        public PxTechRonggu(uint[] palette, int seed)
        {
            var pal = palette ?? new[]
            {
                PxColor.White, PxColor.Hex("#FFE8C0"), PxColor.Hex("#FFB05A"),
                PxColor.Hex("#FF7A2A"), PxColor.Hex("#C83E12"), PxColor.Hex("#8F2B10"),
                PxColor.Hex("#3A1008")
            };
            _hot = PxColor.Fit(pal, 7);
            _spark = new[]
            {
                PxColor.Hex("#FFF3A6"), PxColor.Hex("#FFE26B"),
                PxColor.Hex("#FF8A2A"), PxColor.Hex("#F2561D")
            };
            _char = PxColor.Hex("#1E0D06");
            _soot = PxColor.Hex("#3E2118");
            _ember = PxColor.Hex("#B03A10");
            _seed = seed * 13 + 7;
        }

        public void Update(float dt) { _t += dt; }

        private static uint HeatColor(uint[] hot, float heat)
        {
            if (heat < 0.30f) return PxColor.Mix(hot[6], hot[5], heat / 0.30f);
            if (heat < 0.60f) return PxColor.Mix(hot[5], hot[4], (heat - 0.30f) / 0.30f);
            if (heat < 0.86f) return PxColor.Mix(hot[4], hot[2], (heat - 0.60f) / 0.26f);
            return PxColor.Mix(hot[2], hot[0], (heat - 0.86f) / 0.14f);
        }

        // ======================= 背层：脚边焦痕 =======================

        public void DrawBack(PxPainter p)
        {
            float heat = PxMath.Clamp(1f - (_t - HitAt) / 0.45f);
            PxCharBrush.Patch(p, 0f, 0.6f, 10f, 1.6f, _seed + 3, _soot, _char, _ember, 0.10f + 0.30f * heat);
            if (_t >= HitAt)
                PxCharBrush.Patch(p, Tx, 0.6f, 9f, 1.8f, _seed + 9, _soot, _char, _ember, 0.30f * heat);
        }

        // ======================= 前层：直刺贯穿 =======================

        public void Draw(PxPainter p)
        {
            float t = _t, u = t / Dur;
            float heat = PxStick.Key(u, PxStick.Ease.InOut, HeatKeys);
            float alpha = PxStick.Key(u, PxStick.Ease.InOut, AlphaKeys);
            if (alpha <= 0.01f) return;

            PxStick.Shake(t, HitAt, 0.22f, 2.2f, _seed + 21, out float shx, out float shy);

            // 1) 贯穿灼白线：蓄力后拳路从身体贯到目标，命中后余温稍退
            DrawPierceLine(p, t, shx, shy, alpha);

            // 2) 目标块：命中前暗甲片，命中后熔蚀外翻
            DrawTarget(p, t, alpha);

            // 3) 直刺残影：发力前后 2 个错位淡骨架
            float sm = PxMath.Seg(u, 0.300f, 0.340f) * (1f - PxMath.Seg(u, 0.400f, 0.500f));
            if (sm > 0.01f)
                PxStick.Smear(p, u, 0.070f, 2, 0.50f, uu => DrawFigureLayer(p, uu, 0.85f * sm * alpha, heat * 0.85f + 0.12f, shx, shy));

            // 4) 主体骨架
            DrawFigureLayer(p, u, alpha, heat, shx, shy);

            // 5) 命中白闪冲击定格
            PxStick.Impact(p, Tx + shx, Ty + shy, t, HitAt, 16f, 0.92f, PxColor.White, _hot[2], _hot[1],
                _seed + 31, 9, 0.20f);

            // 6) 火星外崩 + 碎甲棱角块
            PxStick.Sparks(p, Tx + shx, Ty + shy, t, HitAt, 0.40f, 22, -0.95f, 0.95f, 60f, 210f, 300f,
                _seed + 41, _spark, 1f, 1.3f, -1f);
            PxStick.Shards(p, Tx, Ty, t - HitAt, 8, -0.20f, 2.60f, 42f, 105f, 330f, _seed + 51, 2.1f,
                _hot[4], _hot[6], 1f, 1f, -1f, 0.55f);

            // 7) 命中端下坠熔滴
            DrawMeltDrips(p, t, alpha);
        }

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

        /// <summary>贯穿灼白线：蓄力后沿拳路推进到目标，白热芯 + 橙红衬边，命中后稍收。</summary>
        private void DrawPierceLine(PxPainter p, float t, float shx, float shy, float alpha)
        {
            if (t < ChargeEnd || t > RecoverEnd) return;
            // 尖部推进：ChargeEnd→HitAt 贯到目标；HitAt 后保持，回弹段收回
            float tip;
            if (t <= HitAt)
            {
                float q = PxStick.EaseT(PxStick.Ease.Snap, PxMath.Seg(t, ChargeEnd, HitAt));
                tip = q;
            }
            else if (t <= HoldEnd)
            {
                tip = 1f;
            }
            else
            {
                tip = 1f - PxMath.Seg(t, HoldEnd, RecoverEnd);
            }
            if (tip <= 0.02f) return;

            float sx = 24f + shx, sy = -24f + shy;
            float ex = sx + (Tx - sx) * tip;
            float ey = sy + (Ty - sy) * tip;
            float a = alpha * (0.75f + 0.25f * PxMath.Seg(t, ChargeEnd, HitAt));

            // 衬边（橙红）
            p.Line(sx, sy + 1.2f, ex, ey + 1.2f, _hot[4], 0.55f * a);
            p.Line(sx, sy - 1.2f, ex, ey - 1.2f, _hot[4], 0.55f * a);
            // 芯线（橙→白热，越靠近目标越白）
            for (float q = 0f; q <= 1f; q += 0.06f)
            {
                float x = sx + (ex - sx) * q;
                float y = sy + (ey - sy) * q;
                uint c = q > 0.80f ? _hot[0] : q > 0.50f ? _hot[2] : _hot[3];
                p.Dot(x, y, c, a);
                if (q > 0.55f) p.Dot(x, y + 1f, _hot[3], 0.55f * a);
            }
            // 拳端亮核
            p.Dot(ex, ey, _hot[0], a);
            p.Glow(ex, ey, 5f, _hot[2], 0.30f * a);
        }

        /// <summary>目标甲块：命中前完整暗块；命中后熔蚀外翻，留熔亮缝。</summary>
        private void DrawTarget(PxPainter p, float t, float alpha)
        {
            float hitK = PxMath.Seg(t, HitAt - 0.02f, HitAt + 0.05f);
            if (hitK <= 0.01f)
            {
                // 未命中：暗甲块轮廓
                var intact = new[]
                {
                    new[] { Tx - 6f, -30f }, new[] { Tx + 6f, -30f },
                    new[] { Tx + 6f, 0f },   new[] { Tx - 6f, 0f }
                };
                p.Poly(intact, _soot, 0.85f * alpha);
                p.Line(Tx - 6f, -30f, Tx - 6f, 0f, _char, 0.8f * alpha);
                p.Line(Tx + 6f, -30f, Tx + 6f, 0f, _char, 0.8f * alpha);
                return;
            }

            float cool = 1f - PxMath.Seg(t, HoldEnd, Gone);
            float a = alpha * hitK * cool;
            // 熔蚀团：不规则暖芯 + 炭核
            p.Shade(Tx - 9f, Ty - 7f, Tx + 9f, Ty + 7f, (x, y, o) =>
            {
                float dx = (x - Tx) / 9f, dy = (y - Ty) / 7f;
                float ang = (float)Math.Atan2(dy, dx);
                float edge = 1f + 0.22f * (PxMath.Noise(ang * 2.3f + 3.1f, 61) - 0.5f) * 2f;
                float d = (float)Math.Sqrt(dx * dx + dy * dy);
                if (d > edge) return;
                float inner = 1f - d / edge;
                float n = PxMath.Noise(x * 0.30f + 7, (int)(y * 0.34f + 19));
                bool rim = inner < 0.38f && dy < 0.30f;
                if (rim) o.C = n > 0.45f ? _hot[2] : _hot[3];
                else if (inner < 0.14f) o.C = _char;
                else if (n > 0.52f) o.C = inner > 0.45f ? _hot[1] : _hot[2];
                else if (n > 0.32f) o.C = _hot[4];
                else o.C = PxColor.Mix(_char, _hot[5], 0.5f);
                o.A = a;
            });

            // 外翻甲片（左右各一块，朝熔团一边塌）
            DrawChunk(p, new[]
            {
                new[] { Tx - 11f, Ty - 1.5f }, new[] { Tx - 5f, Ty - 3.5f },
                new[] { Tx - 4f, Ty + 3.0f }, new[] { Tx - 8.5f, Ty + 3.5f }
            }, _hot[3], a);
            DrawChunk(p, new[]
            {
                new[] { Tx + 5f, Ty - 2.5f }, new[] { Tx + 11f, Ty - 1f },
                new[] { Tx + 9f, Ty + 3.5f }, new[] { Tx + 4f, Ty + 2.5f }
            }, _hot[4], a);
        }

        /// <summary>命中端下坠熔滴：竖条熔浆，头亮尾暗，滴头一颗亮红火珠。</summary>
        private void DrawMeltDrips(PxPainter p, float t, float alpha)
        {
            if (t < HitAt) return;
            float cool = 1f - PxMath.Seg(t, HoldEnd, Gone);
            if (cool <= 0.01f) return;
            const int N = 4;
            for (int i = 0; i < N; i++)
            {
                float off = -5.1f + i * 3.4f + PxStick.HS(_seed, i, 5) * 0.8f;
                float max = 4f + 2f * PxStick.H(_seed, i, 6);
                float b0 = HitAt + 0.03f + i * 0.025f;
                float age = t - b0;
                if (age < 0f) continue;
                float len = age < 0.28f ? max * PxMath.OutCubic(PxMath.Clamp(age / 0.28f)) : max;
                if (len < 0.4f) continue;
                float dx0 = Tx + off;
                for (float dd = 0f; dd <= len; dd += 0.5f)
                {
                    float q = dd / len;
                    uint c = q < 0.3f ? _hot[2] : q < 0.65f ? _hot[4] : _hot[5];
                    p.Dot(dx0, Ty + 3f + dd, c, alpha * cool * (1f - q * 0.25f));
                }
                p.Dot(dx0, Ty + 3f + len, _hot[3], alpha * cool);
                p.Dot(dx0, Ty + 3f + len - 0.5f, _hot[1], alpha * cool * 0.8f);
            }
        }

        /// <summary>一块内塌暗甲片：棱角多边形填暗褐色，内侧一条熔亮缝。</summary>
        private void DrawChunk(PxPainter p, float[][] pts, uint seam, float a)
        {
            p.Poly(pts, _char, 0.95f * a);
            for (int i = 0; i < pts.Length; i++)
            {
                var q = pts[i]; var b = pts[(i + 1) % pts.Length];
                p.Line(q[0], q[1], b[0], b[1], PxColor.Mix(_soot, _char, 0.5f), 0.8f * a);
            }
            p.Line(pts[1][0], pts[1][1], pts[2][0], pts[2][1], seam, 0.7f * a);
            p.Line(pts[0][0], pts[0][1], pts[1][0], pts[1][1], seam, 0.45f * a);
        }
    }
}
