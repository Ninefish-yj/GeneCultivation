using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 龙息·热障（tq_longxi_rezhang）：sprite_119「龙息」·「热汽在身前立成一道热屏障，滚烫的雾墙慢慢压过去，来敌脚步被热汽拖滞」。
    /// 自绘重做（暖橙红 8 阶，228×150 / 2.6s / 30fps / 贴地）。
    /// 分镜：身前一排火柱自地面拔起并排成墙（0–0.30s）→ 墙顶火舌向前翻卷成火冠、整面雾墙带体量慢慢向前压
    /// （0.30–1.75s，墙底贴地拖出一道压痕）→ 墙脚热汽把来敌脚步拖住：向前拖曳的热弧与拖走的火星
    /// → 收束：墙体变薄压矮、火舌缩回地面，余烬散落。全程实心绘制，不用细线椭圆环、不用网点填充、不用白色星爆。
    /// </summary>
    public sealed class PxTechLongxiRezhang : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-longxi_rezhang", "龙息·热障", 228, 150, 114, 124, 2.6f, 30, "ground");

        private const float TForm = 0.30f;                     // 立墙完成
        private const float TPush0 = 0.30f, TPush1 = 1.75f;    // 慢慢前压
        private const float TGone0 = 1.80f, TGone1 = 2.63f;    // 收束（延到整段末尾）

        // 暖橙红 8 阶（roster palette 由暗到亮）
        private static readonly uint C0 = PxColor.Hex("#100402");
        private static readonly uint C1 = PxColor.Hex("#351206");
        private static readonly uint C2 = PxColor.Hex("#531B07");
        private static readonly uint C3 = PxColor.Hex("#92300A");
        private static readonly uint C4 = PxColor.Hex("#D0460C");
        private static readonly uint C5 = PxColor.Hex("#FF560C");
        private static readonly uint C6 = PxColor.Hex("#FFAF7E");
        private static readonly uint C7 = PxColor.Hex("#FFD9BF");
        private static readonly uint[] Spark = { PxColor.Hex("#FFD9BF"), PxColor.Hex("#FF9B36"), PxColor.Hex("#FF560C"), PxColor.Hex("#DA440D") };

        private const int Cols = 8;
        private const float WallHalf = 42f;
        private const float WallH = 64f;
        private readonly int _seed = 8742;
        private float _t;

        public void Update(float dt) { _t += dt; }

        private float Rise { get { return PxMath.OutCubic(PxMath.Seg(_t, 0f, TForm)); } }
        private float Push { get { return PxMath.Smooth(TPush0, TPush1, _t); } }
        private float Settle { get { return 1f - PxMath.Smooth(TGone0, TGone1, _t); } }
        private float Cx { get { return 6f + 28f * Push; } }

        /// <summary>墙面高度轮廓：中间高、两翼略低（一堵立起来的墙）。</summary>
        private static float Prof(float u) { return 0.70f + 0.30f * (float)Math.Sin(Math.PI * PxMath.Clamp(u)); }

        // ======================= 背层：贴地压痕与热光 =======================

        public void DrawBack(PxPainter p)
        {
            float t = _t;
            float rise = Rise, settle = Settle;
            if (t < 0.02f || settle <= 0.22f) return;
            float cx = Cx;
            // 墙后拖出的一条压痕（被墙推着走的地面焦痕）：从起点一路铺到当前墙心
            float x0 = 6f - WallHalf * 0.82f, x1 = cx + WallHalf * 0.82f;
            float w = (x1 - x0);
            if (w > 4f)
            {
                p.Ellipse((x0 + x1) * 0.5f, 1f, w * 0.5f, 5.2f, C1, 1f);
                p.Ellipse((x0 + x1) * 0.5f, 1f, w * 0.42f, 3.2f, C2, 1f);
            }
            // 墙脚一路滚烫的地光
            p.Glow(cx, -2f, 46f, C4, 0.30f * rise * settle);
            if (rise > 0.22f)
            {
                p.Ellipse(cx, 0.5f, WallHalf * 0.96f, 4.6f, C3, 1f);
                p.Ellipse(cx, 0f, WallHalf * 0.78f, 2.8f, C4, 1f);
            }
            if (t > TPush0 + 0.15f)
                PxCharBrush.Patch(p, x0 + 10f, 1f, 14f, 3.2f, _seed + 7, C1, C0, C3, 0.30f * rise * settle);
        }

        // ======================= 前层：雾墙 + 墙顶火冠 + 拖滞热弧 =======================

        public void Draw(PxPainter p)
        {
            float t = _t;
            float rise = Rise, settle = Settle;
            if (t < 0.02f || rise <= 0.01f) return;
            float cx = Cx;
            float k = rise * settle;

            if (settle > 0.01f)
            {
                DrawWallBody(p, cx, k, t);
                DrawColumns(p, cx, k, t);
                DrawCrest(p, cx, k, t);
                DrawDrag(p, cx, k, t);
            }
            DrawEmbers(p, cx, k, t);
            DrawTailResidual(p, cx, t);
        }

        /// <summary>墙的实心体量：三层不规则剪影（暗烟体 → 橙体 → 亮心），顶缘是按列起伏的火脊。</summary>
        private void DrawWallBody(PxPainter p, float cx, float k, float t)
        {
            const int N = 16;
            float hMax = WallH * k;
            for (int pass = 0; pass < 3; pass++)
            {
                float wk = pass == 0 ? 1f : pass == 1 ? 0.80f : 0.56f;
                float hk = pass == 0 ? 1f : pass == 1 ? 0.82f : 0.60f;
                uint col = pass == 0 ? C2 : pass == 1 ? C4 : C5;
                var pts = new float[N * 2 + 2][];
                for (int i = 0; i <= N; i++)
                {
                    float u = i / (float)N;
                    float x = cx + (-WallHalf + 2f * WallHalf * u) * wk;
                    float boil = 0.90f + 0.10f * (float)Math.Sin(t * 8.2f + i * 1.31f);
                    float h = hMax * Prof(u) * hk * boil;
                    pts[i] = new[] { x, -h };
                }
                for (int i = N; i >= 0; i--)
                {
                    float u = i / (float)N;
                    pts[N + 1 + (N - i)] = new[] { cx + (-WallHalf + 2f * WallHalf * u) * wk, 1f };
                }
                p.Poly(pts, col, 1f);
            }
            // 墙体上滚沸的亮斑（不规则短横亮纹，显出"滚烫的雾墙"在翻）
            for (int i = 0; i < 9; i++)
            {
                float u = (i + 0.5f) / 9f;
                float bx = cx + (-WallHalf + 2f * WallHalf * u) * 0.74f;
                float cyc = PxMath.Fract(t * 0.9f + i * 0.27f);
                float by = -hMax * Prof(u) * (0.12f + 0.62f * cyc);
                float len = 4.5f + 3.5f * PxStick.H(_seed, i, 3);
                p.Line(bx - len, by, bx + len, by, cyc < 0.5f ? C6 : C5, 1f);
                if (i % 2 == 0) p.Dot(bx + 1f, by - 1f, C7, 1f);
            }
        }

        /// <summary>八根并排的火柱：宽身后焰 + 中亮焰 + 细白芯，底齐地面、顶参差。</summary>
        private void DrawColumns(PxPainter p, float cx, float k, float t)
        {
            float hMax = WallH * k;
            for (int i = 0; i < Cols; i++)
            {
                float u = (i + 0.5f) / Cols;
                float x = cx + (-WallHalf + 2f * WallHalf * u);
                float boil = 1f + 0.10f * (float)Math.Sin(t * 7.4f + i * 1.9f) + 0.05f * PxStick.HS(_seed, i, 5);
                float h = hMax * Prof(u) * boil;
                if (h < 3f) continue;
                float w = 15f + 2f * PxStick.H(_seed, i, 7);
                float lean = 2.0f * (float)Math.Sin(t * 5.6f + i * 1.3f);
                PxTechFamKit.SolidFlame(p, x, 0.5f, h, w, lean, 2.6f, t + i * 0.13f, _seed + 20 + i * 5, C3, C5, C6, 1f);
                PxTechFamKit.SolidFlame(p, x + 0.8f, 0.5f, h * 0.72f, w * 0.58f, lean + 1.2f, 2.0f, t + i * 0.17f, _seed + 60 + i * 5, C4, C5, C7, 1f);
            }
        }

        /// <summary>墙顶火冠：五根火舌从墙脊向前翻卷（尖端朝右弯，像压过去的滚烫浪头）。</summary>
        private void DrawCrest(PxPainter p, float cx, float k, float t)
        {
            float hMax = WallH * k;
            for (int i = 0; i < 5; i++)
            {
                float u = 0.30f + 0.45f * (i / 4f);
                float bx = cx + (-WallHalf + 2f * WallHalf * u);
                float by = -hMax * Prof(u) * 0.88f;
                float h = (17f + 5f * (float)Math.Sin(t * 9.3f + i * 1.6f)) * k;
                if (h < 3f) continue;
                float lean = 10f + 5f * (float)Math.Sin(t * 7.1f + i * 1.1f) + i * 1.4f;
                PxTechFamKit.SolidFlame(p, bx, by + h * 0.32f, h, 11.5f, lean, 1.8f, t + i * 0.21f, _seed + 100 + i * 7, C4, C5, C7, 1f);
            }
            // 冠顶再甩两缕细火丝
            for (int i = 0; i < 2; i++)
            {
                float bx = cx + 8f + i * 16f, by = -hMax * 0.94f;
                float len = 10f + 4f * (float)Math.Sin(t * 10f + i * 2.2f);
                p.Line(bx, by, bx + len, by - 4f - 2f * i, i == 0 ? C6 : C5, 1f);
                p.Dot(bx + len + 1f, by - 5f - 2f * i, C7, 1f);
            }
        }

        /// <summary>拖滞：墙前脚下向前拖曳的热弧 + 被热汽拖着走的碎步火星。</summary>
        private void DrawDrag(PxPainter p, float cx, float k, float t)
        {
            float fx = cx + WallHalf * 0.94f;
            for (int j = 0; j < 2; j++)
            {
                float cyc = PxMath.Fract(t * 0.85f + j * 0.45f);
                float r0 = 8f + 18f * cyc;
                float a0 = -1.15f + 0.12f * j, a1 = 0.35f - 0.15f * j;
                if (k > 0.20f)
                    PxStick.Arc(p, fx - 4f, -3f, r0, a0, a1, cyc < 0.5f ? C4 : C3, 1f, 0.42f, 2.0f * (1f - 0.6f * cyc) * k);
            }
            for (int i = 0; i < 4; i++)
            {
                float cyc = PxMath.Fract(t * 1.1f + i * 0.25f);
                float px0 = fx + 2f + 22f * cyc + i * 2f;
                float py0 = -1.5f - 4f * (1f - cyc) * (i % 2 == 0 ? 1f : 0.5f);
                float len = 6f + 4f * PxStick.H(_seed, i, 41);
                p.Line(px0 - len, py0 + 1f, px0, py0, i % 2 == 0 ? C5 : C4, 1f);
                p.Dot(px0, py0, C7, 1f);
            }
            PxStick.Sparks(p, fx - 2f, -3f, t, 0.42f, 0.55f, 5, -0.85f, -0.20f, 24f, 58f, 20f, _seed + 11, Spark, 1f, 1.6f, 0f);
        }

        /// <summary>尾段墙脚余温：收束后留几粒实心暗红余烬，不随 k 归零。</summary>
        private void DrawTailResidual(PxPainter p, float cx, float t)
        {
            if (t < TGone0) return;
            float tw = 0.55f + 0.45f * (float)Math.Sin(t * 14f);
            p.Dot(cx - 18f, -1f, tw > 0.6f ? C4 : C3, 1f);
            p.Dot(cx + 10f, 0f, C3, 1f);
            p.Dot(cx + 26f, -2f, C2, 1f);
        }

        /// <summary>墙顶升腾的余烬。</summary>
        private void DrawEmbers(PxPainter p, float cx, float k, float t)
        {
            if (t < TForm || k < 0.3f) return;
            for (int i = 0; i < 7; i++)
            {
                float life = 0.9f + 0.5f * PxStick.H(_seed, i, 21);
                float cyc = PxMath.Fract(t * 0.9f / life + PxStick.H(_seed, i, 22));
                float bx = cx + (-WallHalf * 0.8f + WallHalf * 1.6f * PxStick.H(_seed, i, 23));
                float x = bx + 8f * cyc + 3f * (float)Math.Sin(cyc * 8f + i);
                float y = -WallH * k * 0.86f - 40f * cyc;
                PxEmberBrush.Ember(p, x, y, (1f - cyc) * k, 1.4f + 0.6f * PxStick.H(_seed, i, 26), Spark, 0.5f);
            }
        }
    }
}