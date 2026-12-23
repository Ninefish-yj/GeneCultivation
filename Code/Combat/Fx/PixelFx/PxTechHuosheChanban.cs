using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 火蛇·缠绊（tq_huoshe_chanban）：Hex 变化技。
    /// 火蛇纹路贴地一缠，绊住对方腿脚，缠得不算紧，却烫得人不敢低头去挣开。
    /// 自绘重做（暖橙 8 阶，204×136 / 2.1s / 30fps / 贴地）。
    /// 分镜：火蛇贴地自左窜出 → 绕脚位盘两圈贴地椭圆螺旋（节环 + 脊亮 + 蛇头亮眼焰冠）
    /// → 两下收紧脉冲（环缩、身亮、挤火星）→ 松一圈散成余烬。
    /// 全程实心落色，不用细线椭圆环、网点填充、白色星爆。
    /// </summary>
    public sealed class PxTechHuosheChanban : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-huoshe_chanban", "火蛇·缠绊", 204, 136, 102, 112, 2.1f, 30, "ground");

        private static readonly uint C0 = PxColor.Hex("#100402");
        private static readonly uint C1 = PxColor.Hex("#331306");
        private static readonly uint C2 = PxColor.Hex("#4E1C07");
        private static readonly uint C3 = PxColor.Hex("#89310B");
        private static readonly uint C4 = PxColor.Hex("#C1490F");
        private static readonly uint C5 = PxColor.Hex("#E85A10");
        private static readonly uint C6 = PxColor.Hex("#F5B17F");
        private static readonly uint C7 = PxColor.Hex("#FADAC0");
        private static readonly uint[] Spark = {
            PxColor.Hex("#FADAC0"), PxColor.Hex("#F49D38"), PxColor.Hex("#E85A10"), PxColor.Hex("#CE460F") };

        private static readonly PxTechFamKit.Ramp Body = new PxTechFamKit.Ramp(C0, C2, C3, C5, C7);

        private const float Cx = 8f, Cy = -8f;
        private const float TCoil1 = 0.34f, TCoil2 = 0.85f;
        private const float TLoose0 = 1.62f, TLoose1 = 2.05f;
        private readonly int _seed = 6436;
        private float _t;

        public void Update(float dt) { _t += dt; }

        private float Loose { get { return PxMath.Smooth(TLoose0, TLoose1, _t); } }
        private float Pulse1 { get { return PxStick.Pulse(_t, 1.02f, 0.12f, 0.16f, 0.22f); } }
        private float Pulse2 { get { return PxStick.Pulse(_t, 1.50f, 0.12f, 0.16f, 0.22f); } }
        private float Tighten { get { return 1f - 0.15f * (Pulse1 + Pulse2); } }

        private void Path(float s, out float x, out float y, float coilR, float loose)
        {
            if (s < 0.22f)
            {
                float u = s / 0.22f;
                x = -78f + 86f * u;
                y = -5f - 3f * u;
                return;
            }
            float u2 = (s - 0.22f) / 0.78f;
            float th = u2 * 4f * (float)Math.PI;
            float r = coilR * (1f - 0.42f * u2) * (1f + loose);
            x = Cx + r * (float)Math.Cos(th);
            y = Cy + r * 0.42f * (float)Math.Sin(th);
        }

        public void DrawBack(PxPainter p)
        {
            float t = _t;
            if (t < 0.02f) return;
            float k = 1f - 0.6f * Loose;
            { float _ea = k; if (_ea > 0.18f) p.Ellipse(Cx, 1f, 30f, 5.4f, C1, 1f); }
            { float _ea = k; if (_ea > 0.18f) p.Ellipse(Cx, 0.6f, 20f, 3.2f, C2, 1f); }
            PxTechFamKit.GroundBand(p, Cx, Cy + 1f, 25f * Tighten, 8.5f * Tighten, 0.72f, C1, C3, C4, 1f);
            p.Glow(Cx, Cy, 28f, C4, 0.16f * k);
        }

        public void Draw(PxPainter p)
        {
            float t = _t;
            if (t < 0.02f) return;
            float loose = Loose;
            float k = 1f - 0.72f * loose;
            if (k <= 0.04f) return;

            float headS;
            if (t < TCoil1) headS = 0.28f * PxMath.OutCubic(PxMath.Seg(t, 0f, TCoil1));
            else if (t < TCoil2) headS = 0.28f + 0.72f * PxMath.OutCubic(PxMath.Seg(t, TCoil1, TCoil2));
            else headS = 1f;

            float coilR = 24f * Tighten;
            PxTechFamKit.Serpent(p, (float s, out float x, out float y) => Path(s, out x, out y, coilR, loose),
                0f, headS, 3.2f, 4.6f, Body, 1f, 0f, 9f, 0f, 10);

            // 蛇头：亮眼 + 焰冠
            if (headS > 0.1f)
            {
                float hx, hy; Path(headS, out hx, out hy, coilR, loose);
                float bx, by; Path(Math.Max(0f, headS - 0.03f), out bx, out by, coilR, loose);
                float dx = hx - bx, dy = hy - by;
                float dl = (float)Math.Sqrt(dx * dx + dy * dy);
                if (dl < 1e-4f) { dx = 1f; dy = 0f; dl = 1f; }
                dx /= dl; dy /= dl;
                float nx = -dy, ny = dx;
                p.Circle(hx, hy, 5.0f, C0, 1f);
                p.Circle(hx, hy, 4.2f, C4, 1f);
                p.Dot(hx + nx * 1.6f, hy + ny * 1.6f - 1f, C7, 1f);
                p.Dot(hx + nx * 1.6f, hy + ny * 1.6f - 1f, C0, 0.8f);
                PxTechFamKit.SolidFlame(p, hx, hy - 2f, 18f * k, 7f, dx * 3f, 1.2f, t, _seed + 1, C3, C5, C7, 1f);
                p.Glow(hx, hy, 13f, C5, 0.26f * k);
            }

            // 沿盘身点缀的火舌
            for (int i = 0; i < 6; i++)
            {
                float s = 0.30f + 0.62f * i / 5f;
                if (s > headS) break;
                float sx, sy; Path(s, out sx, out sy, coilR, loose);
                float h = (9f + 3f * (float)Math.Sin(t * 9f + i * 1.7f)) * k;
                if (h < 2.5f) continue;
                PxTechFamKit.SolidFlame(p, sx, sy, h, 5.5f, 1.4f * (float)Math.Sin(t * 6f + i), 1f, t + i * 0.13f,
                    _seed + 20 + i, C3, C5, C6, 1f);
            }

            // 收紧脉冲：挤火星
            PxStick.Sparks(p, Cx, Cy - 2f, t, 1.02f, 0.5f, 9, -2.6f, 0.6f, 30f, 80f, 120f, _seed + 40, Spark, 1f, 1.5f, 0f);
            PxStick.Sparks(p, Cx, Cy - 2f, t, 1.50f, 0.5f, 9, -2.6f, 0.6f, 30f, 80f, 120f, _seed + 41, Spark, 1f, 1.5f, 0f);

            // 尾段余烬上散
            if (loose > 0.05f)
            {
                for (int i = 0; i < 8; i++)
                {
                    float cyc = PxMath.Fract(t * 0.9f + i * 0.17f);
                    float ex = Cx - 22f + 44f * PxStick.H(_seed, i, 3);
                    float ey = Cy - 6f - 46f * cyc;
                    PxEmberBrush.Ember(p, ex, ey, (1f - cyc) * k, 1.4f, Spark, 0.3f);
                }
            }
        }
    }
}
