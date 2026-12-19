using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 压薪·Press the Fire（px-tech-yaxin）：WorldBox 单位逐帧动作重做。
    /// 动作母题：劈掌压火——火簇先直立，WorldBox 单位侧身把一只手刀高举过头顶；
    /// Snap 发力自上而下劈落（速度线 + 错位残影），掌落火顶白闪冲击定格（震屏），
    /// 火头肉眼可见压扁横铺、两侧挤出短须；随后掌稍抬，压扁亮堆维持，余烬散出、淡出。
    /// 关键姿态链：举手刀预备 → 劈落发力（Snap）→ 压火定格 hold → 松掌回弹 → 余韵消散。
    /// 136×104、原点 (34,92)、0.9s、30fps、贴地。
    /// </summary>
    public sealed class PxTechYaxin : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-yaxin", "压薪·Press the Fire", 136, 104, 34, 92, 0.9f, 30, "ground");

        private const float Dur = 0.90f;
        private const float TallEnd = 0.15f;   // 高簇直立 / 手刀高举
        private const float PressEnd = 0.45f;  // 压到最扁
        private const float HitAt = 0.30f;     // 掌落冲击时刻
        private const float Gone = 0.90f;
        private const float Cx = 44f;          // 火簇中心（局部）
        private const float FigX = 30f;         // WorldBox 单位站位（局部）

        private readonly uint[] _hot;
        private readonly uint[] _spark;
        private readonly uint _soot, _char, _ember, _press;
        private readonly int _seed;
        private float _t;

        // WorldBox 单位骨架关键姿态：u, hx, hy, lean, aL1, aL2, aR1, aR2, lL1, lL2, lR1, lR2, scale
        private static readonly float[] PoseKeys =
        {
            0.000f, FigX, -17f,  6f, -16f,  0f, 172f,  0f, -14f,  4f, 14f, -4f, 1.02f, // 手刀高举预备
            0.150f, FigX, -17f,  6f, -16f,  0f, 172f,  0f, -14f,  4f, 14f, -4f, 1.02f, // 预备 hold
            0.300f, FigX, -15f, -6f, -24f,  6f,  24f, -6f, -16f,  6f, 16f, -6f, 0.92f, // 劈落压火（squash）
            0.450f, FigX, -15f, -4f, -22f,  4f,  26f, -4f, -16f,  6f, 16f, -6f, 0.94f, // 压住 hold
            0.620f, FigX, -16f,  0f, -18f,  0f,  62f, -10f, -15f,  5f, 15f, -5f, 0.98f, // 松掌回弹
            1.000f, FigX, -16f,  2f, -18f,  0f,  20f,  0f, -14f,  4f, 14f, -4f, 1.00f,
        };

        public PxTechYaxin(uint[] palette = null, int seed = 7)
        {
            var pal = palette ?? new[]
            {
                PxColor.Hex("#FFF8E2"), PxColor.Hex("#FFE7A8"), PxColor.Hex("#FFC258"),
                PxColor.Hex("#FF9128"), PxColor.Hex("#D05711"), PxColor.Hex("#7E300B"),
                PxColor.Hex("#33110A")
            };
            _hot = PxColor.Fit(pal, 7);
            _spark = new[]
            {
                PxColor.Hex("#FFFBCC"), PxColor.Hex("#FFE07A"),
                PxColor.Hex("#FFA032"), PxColor.Hex("#E8601A")
            };
            _soot = PxColor.Hex("#33110A");
            _char = PxColor.Hex("#241006");
            _ember = PxColor.Hex("#D05711");
            _press = PxColor.Hex("#2A120A");
            _seed = seed * 17 + 9;
        }

        public void Update(float dt) { _t += dt; }

        private static uint HeatColor(uint[] hot, float heat)
        {
            if (heat < 0.30f) return PxColor.Mix(hot[6], hot[5], heat / 0.30f);
            if (heat < 0.60f) return PxColor.Mix(hot[5], hot[4], (heat - 0.30f) / 0.30f);
            if (heat < 0.86f) return PxColor.Mix(hot[4], hot[2], (heat - 0.60f) / 0.26f);
            return PxColor.Mix(hot[2], hot[0], (heat - 0.86f) / 0.14f);
        }

        // ======================= 背层：贴地炭痕 =======================

        public void DrawBack(PxPainter p)
        {
            float pressK = PxMath.Smooth(TallEnd, PressEnd, _t);
            float wf = 1f + 0.95f * pressK;
            PxCharBrush.Patch(p, Cx, 0.5f, 10f * wf, 1.9f, _seed + 13, _soot, _char, _ember,
                0.14f + 0.14f * (1f - pressK * 0.5f));
        }

        // ======================= 前层：劈掌压火 =======================

        public void Draw(PxPainter p)
        {
            float t = _t, u = t / Dur;
            float pressK = PxMath.Smooth(TallEnd, PressEnd, t);
            float hf = 1f - 0.80f * pressK;   // 高度压到 0.20
            float wf = 1f + 0.95f * pressK;  // 宽度铺到 1.95
            float fade = 1f - PxMath.Seg(t, PressEnd + 0.30f, Gone);
            if (fade <= 0.01f) return;

            PxStick.Shake(t, HitAt, 0.25f, 2.4f, _seed + 21, out float shx, out float shy);

            // 1) 火簇：直立 → 被压扁横铺
            DrawFireCluster(p, t, hf, wf, fade);

            // 2) 劈落速度线：手刀下行期间垂直速度线束
            if (t > TallEnd && t < HitAt + 0.06f)
            {
                PxStick.SpeedLines(p, Cx - 4f + shx, -18f + shy, 0f, 1f, 22f, 15f, 5,
                    _seed + 23, _hot[3], 0.55f * (1f - pressK) * fade);
            }

            // 3) 劈落残影：发力前后 2 个错位骨架淡影
            float sm = PxMath.Seg(u, 0.150f, 0.200f) * (1f - PxMath.Seg(u, 0.280f, 0.400f));
            if (sm > 0.01f)
                PxStick.Smear(p, u, 0.065f, 2, 0.50f, uu => DrawFigureLayer(p, uu, 0.80f * sm * fade, 0.50f, shx, shy));

            // 4) 主体骨架
            float heat = 0.30f + 0.60f * PxStick.Hit(t, HitAt, 0.04f, 0.30f);
            DrawFigureLayer(p, u, fade, heat, shx, shy);

            // 5) 下压压力线：一道自上而下压到火顶的横压痕
            float barY = -30f + 30f * pressK;
            float halfW = 10f * wf + 2f;
            p.Rect(Cx - halfW + shx, barY + shy, halfW * 2f, 1.6f, _press, 0.92f * fade);
            p.Line(Cx - halfW + shx, barY + 1.6f + shy, Cx + halfW + shx, barY + 1.6f + shy,
                _hot[3], 0.70f * pressK * fade);
            if (pressK > 0.2f)
            {
                p.Glow(Cx + shx, barY + 1.6f + shy, 5f, _hot[2], 0.30f * pressK * fade);
                p.Dot(Cx + shx, barY + 1.6f + shy, _hot[0], 0.90f * pressK * fade);
            }

            // 6) 命中定格白闪（掌落火顶）
            PxStick.Impact(p, Cx + shx, -12f + shy, t, HitAt, 18f, 0.85f,
                PxColor.White, _hot[2], _hot[1], _seed + 31, 9, 0.20f);

            // 7) 两侧挤出的短须：压扁时横向甩出
            if (pressK > 0.30f)
            {
                for (int i = 0; i < 4; i++)
                {
                    float side = i % 2 == 0 ? 1f : -1f;
                    float wy = -1.2f - (i / 2) * 1.4f;
                    float len = (2.6f + 2.4f * PxStick.H(_seed, i, 5)) * pressK;
                    float x0 = Cx + side * 9f * wf;
                    p.Line(x0, wy, x0 + side * len, wy, _hot[3], 0.55f * pressK * fade);
                    p.Dot(x0 + side * len, wy, _hot[2], 0.45f * pressK * fade);
                }
            }

            // 8) 压扁亮堆：压住后维持一摊矮宽亮堆（不熄灭）
            float pileK = PxMath.Smooth(PressEnd - 0.05f, PressEnd + 0.08f, t);
            if (pileK > 0f)
            {
                float hold = 1f - 0.25f * PxMath.Smooth(PressEnd, Gone, t);
                p.Ellipse(Cx, -1f, 11f * wf, 2.2f, _hot[4], 0.32f * pileK * hold * fade);
                p.Ellipse(Cx, -1.2f, 5.5f * wf, 1.3f, _hot[3], 0.26f * pileK * hold * fade);
                p.Glow(Cx, -2f, 5f, _hot[3], 0.18f * pileK * hold * fade);
            }

            // 9) 压出的余烬 + 收尾暖灰烟
            if (t > TallEnd)
            {
                for (int i = 0; i < 4; i++)
                {
                    float ex = Cx + (i - 1.5f) * 4f;
                    float age = t - TallEnd - 0.12f - 0.08f * i;
                    if (age < 0f || age > 0.45f) continue;
                    float k = 1f - age / 0.45f;
                    float lx, ly;
                    PxEmberBrush.Fly(ex, -2f, (i - 1.5f) * 6f, -14f, age, 2f, 10f, out lx, out ly);
                    PxEmberBrush.Ember(p, lx, ly, k, 1f, _spark, 2f);
                }
            }
            if (t > PressEnd)
            {
                float sk = 1f - PxMath.Smooth(PressEnd, Gone, t);
                float st = PxMath.Smooth(PressEnd + 0.1f, Gone, t);
                p.Dot(Cx + 6f, -8f - 4f * st, _char, 0.18f * sk);
                p.Dot(Cx + 8f, -11f - 4f * st, _char, 0.12f * sk);
            }
        }

        private void DrawFigureLayer(PxPainter p, float u, float alpha, float heat, float shx, float shy)
        {
            PxStick.Figure pose = PxStick.SamplePose(u, PoseKeys);
            pose.Hx += shx;
            pose.Hy += shy;
            uint body = HeatColor(_hot, heat);
            uint core = heat > 0.45f ? (heat > 0.82f ? _hot[0] : _hot[1]) : 0u;
            PxStick.DrawFigure(p, pose, body, core, alpha, 2);
        }

        /// <summary>直立高簇：六舌，居中高两侧渐矮；下压时火头向外倒、横向铺开。</summary>
        private void DrawFireCluster(PxPainter p, float t, float hf, float wf, float fade)
        {
            float pressK = PxMath.Smooth(TallEnd, PressEnd, t);
            float[] off = { -10f, -6f, -2f, 2f, 6f, 10f };
            for (int i = 0; i < off.Length; i++)
            {
                float u = (i + 0.5f) / off.Length;
                float tall = 21f + 11f * (1f - Math.Abs(u - 0.5f) * 1.8f);
                float h = tall * hf;
                if (h < 1.5f) continue;
                float outward = off[i] >= 0f ? 1f : -1f;
                float lean = off[i] * 0.010f + pressK * 0.85f * outward;
                PxFlameBrush.Tongue(p, Cx + off[i] * wf, 0.5f, h, 1.7f * wf, lean,
                    _seed + 100 + i, t, _hot, 1f);
            }
        }
    }
}
