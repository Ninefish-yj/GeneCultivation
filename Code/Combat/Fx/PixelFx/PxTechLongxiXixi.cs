using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 龙息·息雾（px-tech-longxi_xixi）：长息缓缓罩下一片滚烫雾池，热汽贴着地皮铺开，
    /// 雾中之人衣甲渐烫，火气慢慢舔上皮肉。自绘重做（暖橙 8 阶，228×150 / 3.0s / 30fps / 贴地）。
    /// 分镜：一小团烫雾核先凝出（0–0.4s）→ 雾池贴地向外铺开：贴地实心环带逐圈外扩 + 多团实心降阶
    /// 烟团叠成两条不规则云带（外深内亮，不用网点/薄线椭圆）→ 雾面逐渐钻出一簇簇低矮实心火舌，
    /// 随节拍此起彼伏、越舔越旺；两次「渐烫」亮斑脉冲 → 尾段雾团收矮转暗、火舌缩回，余烬收尾。
    /// 全程实心笔触（a=1 整阶跳变），不用细线椭圆环、不用棋盘网点、不用白色星爆。
    /// </summary>
    public sealed class PxTechLongxiXixi : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-longxi_xixi", "龙息·息雾", 228, 150, 114, 124, 3f, 30, "ground");

        // 暖橙 8 阶（roster palette 由暗到亮）
        private static readonly uint C0 = PxColor.Hex("#100402");
        private static readonly uint C1 = PxColor.Hex("#351508");
        private static readonly uint C2 = PxColor.Hex("#53200B");
        private static readonly uint C3 = PxColor.Hex("#923812");
        private static readonly uint C4 = PxColor.Hex("#D05519");
        private static readonly uint C5 = PxColor.Hex("#FF6C20");
        private static readonly uint C6 = PxColor.Hex("#FFB986");
        private static readonly uint C7 = PxColor.Hex("#FFDEC3");
        private static readonly uint[] Spark =
        {
            PxColor.Hex("#FFDEC3"), PxColor.Hex("#FFA640"), PxColor.Hex("#FF6C20"), PxColor.Hex("#DA4F17")
        };

        private const int Blobs = 22;
        private const int Tongues = 9;
        private readonly int _seed = 8630;
        private float _t;

        public void Update(float dt) { _t += dt; }

        private float Spread { get { return PxMath.Smooth(0.15f, 1.20f, _t); } }
        /// <summary>火舌越舔越旺：0.4s 起渐起，1.8s 到最旺。</summary>
        private float Warmup { get { return PxMath.Smooth(0.40f, 1.80f, _t); } }
        /// <summary>主体包络：2.25s 起回落，末段留一点雾底不淡空。</summary>
        private float Tail { get { return 1f - 0.86f * PxMath.Smooth(2.25f, 2.82f, _t); } }

        // ======================= 背层：池底贴地环带与压痕 =======================

        public void DrawBack(PxPainter p)
        {
            if (_t < 0.03f) return;
            float spread = Spread;
            // 贴地压痕（起手就有一点，不随 spread 收空）
            p.Ellipse(0f, 2f, 14f + 26f * spread, 4.0f, C1, 1f);
            if (spread < 0.03f || Tail < 0.02f) return;
            // 三圈贴地实心环带逐圈外扩（雾池向外铺开的前沿）
            for (int j = 0; j < 3; j++)
            {
                float age = _t - 0.35f - j * 0.28f;
                if (age <= 0f) continue;
                float q = PxMath.OutCubic(PxMath.Seg(age, 0f, 0.55f));
                if (q <= 0.02f) continue;
                float rx = 14f + 56f * q;
                float ry = 5f + 10f * q;
                uint mid = q < 0.5f ? C4 : C3;
                uint hot = q < 0.5f ? C6 : C4;
                PxTechFamKit.GroundBand(p, 0f, -4f, rx, ry, 0.72f, C2, mid, hot, 1f);
            }
        }

        // ======================= 前层 =======================

        public void Draw(PxPainter p)
        {
            float t = _t;
            if (t < 0.02f) return;
            float k = Spread * Tail;

            DrawCore(p, k);
            if (k < 0.03f) return;

            DrawFogBlobs(p, k, t);
            DrawTongues(p, k, t);
            DrawHotSpots(p, k);
            DrawSteam(p, k, t);
            DrawEmbers(p, t);
        }

        /// <summary>起小亮雾核：三层实心圆（起手即有一点，随 spread 长大）。</summary>
        private void DrawCore(PxPainter p, float k)
        {
            float g = 0.35f + 0.65f * Spread;
            p.Circle(0f, -10f, 7.5f * g, C3, 1f);
            p.Circle(0f, -10f, 4.6f * g, C4, 1f);
            p.Circle(0f, -10f, 2.3f * g, C6, 1f);
        }

        /// <summary>雾池：实心暖雾团叠成三条不规则水平云带（贴地一条、中层一条、上层一条），外深内亮。</summary>
        private void DrawFogBlobs(PxPainter p, float k, float t)
        {
            for (int i = 0; i < Blobs; i++)
            {
                float hx = PxStick.H(_seed, i, 3);
                float x = -66f + 132f * hx;
                int band = i % 3;
                float y = band == 0 ? -7f : band == 1 ? -14f : -4f;
                y += 2.0f * (float)Math.Sin(t * 2.6f + i * 1.7f);
                float r = (4.4f + 3.4f * PxStick.H(_seed, i, 5)) * k;
                if (r < 1.2f) continue;
                p.Circle(x, y, r, C3, 1f);
                p.Circle(x + r * 0.30f, y - r * 0.30f, r * 0.60f, C4, 1f);
                if (hx > 0.55f) p.Circle(x - r * 0.40f, y + r * 0.20f, r * 0.45f, C2, 1f);
            }
        }

        /// <summary>雾面火舌：9 簇低矮实心火舌随节拍此起彼伏，随 Warmup 越舔越旺。</summary>
        private void DrawTongues(PxPainter p, float k, float t)
        {
            float warm = 0.55f + 0.45f * Warmup;
            for (int i = 0; i < Tongues; i++)
            {
                float u = i / (Tongues - 1);
                float x = -54f + 108f * u;
                float ph = PxMath.Fract(t * 0.85f + i * 0.27f);
                float pulse = 0.5f + 0.5f * (float)Math.Sin(t * 6.5f + i * 1.9f);
                float h = (9f + 12f * PxStick.H(_seed, i, 7)) * (0.45f + 0.55f * ph) * warm * k;
                if (h < 2.5f) continue;
                float w = 5.0f + 1.4f * pulse;
                float lean = (u - 0.5f) * 3.0f;
                PxTechFamKit.SolidFlame(p, x, -4f, h, w, lean, 0.9f, t + i * 0.14f,
                    _seed + 30 + i * 5, C3, C5, C6, 1f);
            }
        }

        /// <summary>两次渐烫亮斑脉冲：雾面两处实心亮点。</summary>
        private void DrawHotSpots(PxPainter p, float k)
        {
            float p1 = PxStick.Pulse(_t, 0.90f, 0.12f, 0.20f, 0.40f);
            float p2 = PxStick.Pulse(_t, 1.80f, 0.12f, 0.20f, 0.40f);
            if (p1 > 0.2f)
            {
                p.Dot(-22f, -10f, C7, 1f);
                p.Dot(-20f, -12f, C6, 1f);
                p.Glow(-22f, -10f, 10f, C5, 0.22f * p1);
            }
            if (p2 > 0.2f)
            {
                p.Dot(24f, -9f, C7, 1f);
                p.Dot(26f, -11f, C6, 1f);
                p.Glow(24f, -9f, 10f, C5, 0.22f * p2);
            }
        }

        /// <summary>池面上方缓缓升腾的热汽小团（实心厚块，不用半透明烟团）。</summary>
        private void DrawSteam(PxPainter p, float k, float t)
        {
            for (int i = 0; i < 5; i++)
            {
                float life = 1.1f + 0.5f * PxStick.H(_seed, i, 41);
                float cyc = PxMath.Fract(t * 0.55f / life + PxStick.H(_seed, i, 42));
                float x = -30f + 60f * PxStick.H(_seed, i, 43) + 6f * cyc;
                float y = -14f - 46f * cyc;
                float r = (3.2f + 1.8f * PxStick.H(_seed, i, 44)) * (1f - 0.4f * cyc) * k;
                if (r < 1.0f) continue;
                p.Circle(x, y, r, C2, 1f);
                p.Circle(x + r * 0.25f, y - r * 0.25f, r * 0.55f, C3, 1f);
            }
        }

        /// <summary>上升火星与余烬。</summary>
        private void DrawEmbers(PxPainter p, float t)
        {
            if (t < 0.30f) return;
            for (int i = 0; i < 8; i++)
            {
                float life = 0.9f + 0.5f * PxStick.H(_seed, i, 21);
                float cyc = PxMath.Fract(t * 0.9f / life + PxStick.H(_seed, i, 22));
                float bx = -60f + 120f * PxStick.H(_seed, i, 23);
                float x = bx + 6f * cyc;
                float y = -6f - 58f * cyc;
                PxEmberBrush.Ember(p, x, y, (1f - cyc), 1.4f + 0.6f * PxStick.H(_seed, i, 26), Spark, 0.4f);
            }
            PxStick.Sparks(p, 0f, -8f, t, 0.90f, 0.45f, 7, -2.8f, -0.2f, 26f, 60f, 34f,
                _seed + 41, Spark, 1f, 1.3f, 0f);
        }
    }
}
