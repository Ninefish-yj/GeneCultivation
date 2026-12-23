using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 龙鳞·双壳（px-tech-longlin_shuangke）：赤鳞在身外叠成双层硬壳，前后两面护住皮肉，
    /// 火与锋芒落在壳上弹开，鳞未尽覆，也还不是龙。
    /// 自绘重做（赤橙 8 阶，228×150 / 3.2s / 30fps / 贴地）。
    /// 分镜：身外先长出内层赤鳞壳、再叠外层亮鳞壳（盾鳞沿弧形壳面逐片弹出，两层半径错开，亮边勾层次，
    /// 0.05–0.55s）→ 壳成后两次弹开：外缘实心短闪 + 碎火星/小碎片沿壳缘溅开（0.90s / 1.55s，不做白色星爆）
    /// → 壳层热辉脉动渐弱，鳞缝透红，火星余烬拖到最后一帧。全程实心落色，不用细线椭圆环、网点填充、白色星爆。
    /// </summary>
    public sealed class PxTechLonglinShuangke : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-longlin_shuangke", "龙鳞·双壳", 228, 150, 114, 124, 3.2f, 30, "ground");

        // 赤橙 8 阶（roster palette 由暗到亮）
        private static readonly uint C0 = PxColor.Hex("#100402");
        private static readonly uint C1 = PxColor.Hex("#35170A");
        private static readonly uint C2 = PxColor.Hex("#53240E");
        private static readonly uint C3 = PxColor.Hex("#924017");
        private static readonly uint C4 = PxColor.Hex("#D06122");
        private static readonly uint C5 = PxColor.Hex("#FF7E2E");
        private static readonly uint C6 = PxColor.Hex("#FFC08C");
        private static readonly uint C7 = PxColor.Hex("#FFE1C6");
        private static readonly uint[] Spark = { PxColor.Hex("#FFE1C6"), PxColor.Hex("#FFAF47"), PxColor.Hex("#FF7E2E"), PxColor.Hex("#DA581E") };

        private static readonly PxTechFamKit.Ramp BackRamp = new PxTechFamKit.Ramp(
            C1, C2, C3, C4, C6);
        private static readonly PxTechFamKit.Ramp FrontRamp = new PxTechFamKit.Ramp(
            C2, C3, C4, C5, C7);
        private static readonly PxTechFamKit.Ramp ColdRamp = new PxTechFamKit.Ramp(
            C1, C2, C3, C3, C4);

        private const float Cy = -40f;
        private const int InnerN = 8, OuterN = 10;
        private readonly int _seed = 8610;
        private float _t;

        public void Update(float dt) { _t += dt; }

        private float Form { get { return PxMath.OutCubic(PxMath.Seg(_t, 0f, 0.50f)); } }
        private float Pulse { get { return PxStick.Pulse(_t, 1.85f, 0.12f, 0.26f, 0.42f); } }
        private float DimBack { get { return PxMath.Smooth(2.40f, 2.75f, _t); } }
        private float DimFront { get { return PxMath.Smooth(2.70f, 3.05f, _t); } }
        private float Settle { get { return 1f - PxMath.Smooth(3.12f, 3.22f, _t); } }

        /// <summary>壳面上第 u∈[0,1] 片鳞的位置；layer 0 内层（小、深一阶），1 外层（大、亮一阶）。</summary>
        private void ShellPoint(int layer, float u, out float x, out float y)
        {
            float rx = layer == 0 ? 48f : 70f;
            float ry = layer == 0 ? 33f : 44f;
            float ang = (float)Math.PI * (1.18f + 0.64f * u);
            x = rx * (float)Math.Cos(ang);
            y = Cy + ry * (float)Math.Sin(ang);
        }

        // ======================= 背层：脚下压影 =======================

        public void DrawBack(PxPainter p)
        {
            float k = Form * Settle;
            if (_t < 0.04f || k <= 0.01f) return;
            if (k > 0.30f)
            {
                { float _ea = k; if (_ea > 0.18f) p.Ellipse(0f, 1f, 30f, 5.0f, C1, 1f); }
                { float _ea = k; if (_ea > 0.18f) p.Ellipse(0f, 1f, 18f, 3.0f, C2, 1f); }
            }
            // 壳内透出来的热辉
            p.Glow(0f, Cy, 40f, C4, 0.14f * k * (0.7f + 0.3f * Pulse));
        }

        // ======================= 前层 =======================

        public void Draw(PxPainter p)
        {
            float t = _t;
            if (t < 0.02f) return;
            float settle = Settle;
            if (settle <= 0.01f) return;
            float k = Form * settle;

            // 起手锚鳞：f0 即有一片实心亮鳞立在身侧，保证首帧不空
            if (t < 0.12f)
            {
                PxTechFamKit.Scale(p, 0f, Cy - 6f, 7.4f, 0f, FrontRamp, 1f);
                p.Dot(0f, Cy - 7f, C6, 1f);
            }
            DrawCore(p, k);
            DrawShell(p, 0, k, settle);
            DrawShell(p, 1, k, settle);
            DrawBounces(p, t);
            DrawEmbers(p, k, t);
        }

        /// <summary>壳护住的皮肉暗芯（小体量，不抢壳的亮部）。</summary>
        private void DrawCore(PxPainter p, float k)
        {
            if (k <= 0.02f) return;
            { float _ea = k; if (_ea > 0.18f) p.Ellipse(0f, Cy, 11f, 14f, C1, 1f); }
        }

        /// <summary>一层弧形鳞壳：鳞片沿壳面逐片弹出，尖端朝内；层间用粗脊线串出体量。</summary>
        private void DrawShell(PxPainter p, int layer, float k, float settle)
        {
            if (k < 0.12f) return;
            int n = layer == 0 ? InnerN : OuterN;
            float t0 = layer == 0 ? 0.00f : 0.18f;
            float dim = layer == 0 ? DimBack : DimFront;
            PxTechFamKit.Ramp ramp = dim > 0.05f ? ColdRamp : (layer == 0 ? BackRamp : FrontRamp);

            var px = new float[n];
            var py = new float[n];
            for (int i = 0; i < n; i++)
            {
                float u = (i + 0.5f) / n;
                ShellPoint(layer, u, out px[i], out py[i]);
                float pop = PxMath.Smooth(t0 + 0.03f * i, t0 + 0.18f + 0.03f * i, _t);
                if (pop <= 0.02f) continue;
                float aa = pop * (1f - 0.55f * dim) * settle;
                if (aa <= 0.02f) continue;
                // 尖端朝向壳心
                float dx = -px[i], dy = Cy - py[i];
                float tipAng = (float)Math.Atan2(dx, dy);
                float sz = (layer == 0 ? 7.4f : 9.0f) * (0.94f + 0.10f * pop);
                PxTechFamKit.Scale(p, px[i], py[i], sz, tipAng, ramp, aa);
                if (pop > 0.8f && Pulse > 0.35f && aa > 0.25f) p.Dot(px[i], py[i] - 1f, C6, 1f);
            }
            // 壳沿粗脊：相邻鳞片之间串一段厚脊线，显出壳的弧形体量
            for (int seg = 0; seg < n - 1; seg++)
            {
                float segK = PxMath.Smooth(t0 + 0.03f * seg, t0 + 0.18f + 0.03f * seg, _t);
                if (segK <= 0.02f) continue;
                uint ridge = layer == 0 ? C3 : C4;
                if (segK * (1f - 0.55f * dim) * settle > 0.25f)
                    PxStick.Seg(p, px[seg], py[seg], px[seg + 1], py[seg + 1], 2, ridge, 1f);
            }
        }

        /// <summary>两次弹开：壳缘实心短闪 + 碎火星/小碎片沿外缘溅开。</summary>
        private void DrawBounces(PxPainter p, float t)
        {
            Bounce(p, t, 0.90f, 0.20f);
            Bounce(p, t, 1.55f, 0.80f);
        }

        private void Bounce(PxPainter p, float t, float t0, float u)
        {
            float age = t - t0;
            if (age < 0f || age > 0.32f) return;
            ShellPoint(1, u, out float bx, out float by);
            float k = 1f - age / 0.32f;
            p.Circle(bx, by, 3.6f * k + 1.2f, C5, 1f);
            p.Circle(bx, by, 1.9f * k, C7, 1f);
            p.Glow(bx, by, 11f, C5, 0.30f * k);
            // 小碎片沿壳缘向外溅（棱角小块，实心落色，不做白星爆）
            PxStick.Shards(p, bx, by, age, 5, -0.4f, 2.4f, 30f, 66f, 110f, _seed + (u < 0.5f ? 41 : 53),
                2.8f, C4, C1, 1f, 0.9f, -1f, 0.55f);
            PxStick.Sparks(p, bx, by, t, t0, 0.40f, 7, -0.5f, 2.6f, 22f, 52f, 50f,
                _seed + (u < 0.5f ? 61 : 71), Spark, 1f, 1.3f, 0f);
        }

        /// <summary>壳面弹溅火星 + 缓慢上浮烬屑；贴地余烬点留到最后一帧。</summary>
        private void DrawEmbers(PxPainter p, float k, float t)
        {
            if (k < 0.05f) return;
            for (int i = 0; i < 7; i++)
            {
                float life = 0.9f + 0.5f * PxStick.H(_seed, i, 21);
                float cyc = PxMath.Fract(t * 0.9f / life + PxStick.H(_seed, i, 22));
                float bx = -28f + 56f * PxStick.H(_seed, i, 23);
                float x = bx + 6f * cyc + 2.5f * (float)Math.Sin(cyc * 8f + i);
                float y = -18f - 38f * cyc;
                PxEmberBrush.Ember(p, x, y, (1f - cyc) * k, 1.5f, Spark, 0.4f);
            }
            // 贴地余温点：最后一帧仍可见
            if (Settle > 0.03f)
            {
                for (int i = 0; i < 4; i++)
                {
                    float ex = -24f + 16f * i;
                    p.Dot(ex, 1f, C4, 1f);
                }
            }
        }
    }
}
