using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 焰翅·翅掠（px-tech-yanchi_chilve）：两扇焰翅尖往前一掠，划出一道下劈火弧，热锋扫过身前，借热风一带，人已滑出数步。
    /// 自绘重做（暖橙 8 阶，228×150 / 1.6s / 30fps / 贴地，命中拍 0.45s）。
    /// 分镜：起手左右两扇焰翅逐根高展（多层实心火羽）→ 翅尖前掠：一道从上到下的下劈宽火弧横扫画幅大半
    /// （火弧自身位移推进，弧上跟随焰舌）→ 弧扫到末端爆一记实心热锋 + 短焰芒与火星 → 热风带掀起的短火舌、
    /// 热浪条与余烬拖到最后一帧。全程实心落色，不用细线椭圆环、网点填充、白色星爆。
    /// </summary>
    public sealed class PxTechYanchiChilve : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-yanchi_chilve", "焰翅·翅掠", 228, 150, 114, 124, 1.6f, 30, "ground");

        private static readonly uint C0 = PxColor.Hex("#100402");
        private static readonly uint C1 = PxColor.Hex("#351507");
        private static readonly uint C2 = PxColor.Hex("#532009");
        private static readonly uint C3 = PxColor.Hex("#92390E");
        private static readonly uint C4 = PxColor.Hex("#D05614");
        private static readonly uint C5 = PxColor.Hex("#FF6E18");
        private static readonly uint C6 = PxColor.Hex("#FFB983");
        private static readonly uint C7 = PxColor.Hex("#FFDEC2");
        private static readonly uint[] Spark =
        {
            PxColor.Hex("#FFDEC2"), PxColor.Hex("#FFA73C"), PxColor.Hex("#FF6E18"), PxColor.Hex("#DA5013")
        };

        private static readonly PxTechFamKit.Ramp BandHot = new PxTechFamKit.Ramp(C0, C2, C3, C5, C7);
        private static readonly PxTechFamKit.Ramp BandCold = new PxTechFamKit.Ramp(C1, C1, C2, C3, C4);

        private const float RootX = 0f, RootY = -56f;
        private static readonly float[] WingAng = { -1.25f, -0.90f, -0.55f, -0.25f };
        private static readonly float[] WingLen = { 30f, 36f, 38f, 30f };
        private readonly int _seed = 7955;
        private float _t;

        public void Update(float dt) { _t += dt; }

        private float Spread { get { return PxMath.Smooth(0.02f, 0.22f, _t); } }
        private float Sweep { get { return PxMath.Seg(_t, 0.22f, 0.45f); } }
        /// <summary>火弧推进进度 0..1。</summary>
        private float ArcK { get { return PxMath.Seg(_t, 0.26f, 0.45f); } }
        private float Settle { get { return Math.Max(0.22f, 1f - PxMath.Smooth(1.05f, 1.55f, _t)); } }
        private float Hit { get { return PxStick.Hit(_t, 0.45f, 0.05f, 0.20f); } }

        public void DrawBack(PxPainter p)
        {
            if (_t < 0.02f || Settle <= 0.02f) return;
            p.Ellipse(0f, 1f, 28f, 5f, C1, 1f);
            p.Glow(0f, RootY, 26f, C4, 0.14f * Settle);
        }

        public void Draw(PxPainter p)
        {
            float t = _t;
            if (t < 0.02f || Settle <= 0.02f) return;
            bool dim = Settle < 0.55f;
            DrawWings(p, t, dim);
            DrawSlash(p, t, dim);
            DrawWind(p, t, dim);
            DrawEmbers(p, t);
        }

        /// <summary>单根弯羽：沿脊线铺渐细实心羽片 + 亮羽轴 + 羽尖焰舌。</summary>
        private static void Feather(PxPainter p, float x0, float y0, float ang, float len, float wid,
            float t, int seed, uint cOut, uint cMid, uint cCore, float k)
        {
            if (k <= 0.02f || len < 2f) return;
            float cs = (float)Math.Cos(ang), sn = (float)Math.Sin(ang);
            int steps = Math.Max(6, (int)len);
            for (int i = 0; i <= steps; i++)
            {
                float u = i / (float)steps;
                float x = x0 + cs * len * u, y = y0 + sn * len * u;
                float w = Math.Max(0.6f, wid * (1f - u) * k);
                p.Circle(x, y, w, cOut, 1f);
            }
            p.Line(x0, y0, x0 + cs * len, y0 + sn * len, cMid, 1f);
            p.Line(x0 + cs * len * 0.3f, y0 + sn * len * 0.3f, x0 + cs * len, y0 + sn * len, cCore, 1f);
            float tx = x0 + cs * len, ty = y0 + sn * len;
            PxTechFamKit.SolidFlame(p, tx, ty, 6f * k, 3.5f, cs * 2f, 0.5f, t, seed, cMid, cCore, cCore, k);
        }

        /// <summary>左右两扇焰翅：逐根高展成上仰扇形，前掠时下压；尾段收拢为余羽。</summary>
        private void DrawWings(PxPainter p, float t, bool dim)
        {
            float spread = Spread, sweep = Sweep;
            // 尾段翅体收拢系数
            float fold = t > 0.45f ? Math.Max(0.35f, 1f - 0.5f * PxMath.Seg(t, 0.45f, 0.85f)) : 1f;
            uint fOut = dim ? C2 : C3, fMid = dim ? C4 : C5, fCore = dim ? C6 : C7;
            for (int s = -1; s <= 1; s += 2)
            {
                for (int i = 0; i < WingAng.Length; i++)
                {
                    if (spread < i / (float)WingAng.Length) continue;
                    float a = WingAng[i];
                    float dir = s > 0 ? a : (float)Math.PI - a;
                    float sw = 0.50f * sweep;
                    dir += s > 0 ? sw : -sw;
                    float L = WingLen[i] * (0.85f + 0.15f * spread) * fold;
                    float k = 0.7f + 0.3f * spread;
                    Feather(p, RootX + s * 2f, RootY, dir, L, 4.5f, t,
                        _seed + 10 + i * 5 + (s > 0 ? 0 : 20), fOut, fMid, fCore, k);
                }
            }
            // 翅根一团托羽的实心火团
            p.Circle(0f, RootY, 6f, dim ? C2 : C3, 1f);
            p.Circle(-1f, RootY - 1f, 3.4f, dim ? C3 : C5, 1f);
        }

        /// <summary>下劈火弧：Serpent 弧带 + 跟随焰舌；末端实心热锋 + 短焰芒。</summary>
        private void DrawSlash(PxPainter p, float t, bool dim)
        {
            float ak = ArcK;
            if (ak <= 0.02f) return;
            PxTechFamKit.Ramp ramp = dim ? BandCold : BandHot;
            // 弧带：沿路径推进到 ak（实心落色，尾段换暗阶不衰减 alpha）
            PxTechFamKit.Serpent(p, ArcPath, 0f, ak, 6.6f, 5.4f, ramp, 1f, 0f, 6f, 0f, 0);
            // 弧上跟随焰舌
            int tongues = 11;
            uint tOut = dim ? C2 : C3, tMid = dim ? C4 : C5, tCore = dim ? C5 : C6;
            for (int i = 0; i < tongues; i++)
            {
                float u = (i + 0.5f) / tongues;
                if (u > ak) break;
                float bx, by; ArcPath(u, out bx, out by);
                float h = 10f + 5f * PxStick.H(_seed, i, 3);
                PxTechFamKit.SolidFlame(p, bx, by, h, 4.6f, 2f * (u - 0.5f), 0.9f, t + i * 0.09f,
                    _seed + 40 + i, tOut, tMid, tCore, 1f);
            }
            // 末端热锋（尾段压暗阶）
            if (ak >= 0.85f)
            {
                float ex, ey; ArcPath(1f, out ex, out ey);
                float hit = Hit;
                uint cA = dim ? C3 : C4, cB = dim ? C4 : C5, cC = dim ? C5 : C6;
                p.Circle(ex, ey, 7f + 3f * hit, cA, 1f);
                p.Circle(ex, ey, 4.2f + 2f * hit, cB, 1f);
                p.Circle(ex, ey, 2f * hit, cC, 1f);
                if (hit > 0.1f) p.Dot(ex, ey, C7, 1f);
                // 五根短焰芒（实心短舌，不炸星爆）
                for (int i = 0; i < 5; i++)
                {
                    float ang = -0.9f + 1.8f * i / 4f;
                    float cs = (float)Math.Cos(ang), sn = (float)Math.Sin(ang);
                    float len = 8f + 5f * hit;
                    p.Line(ex + cs * 4f, ey + sn * 4f, ex + cs * len, ey + sn * len, cA, 1f);
                    p.Dot(ex + cs * len, ey + sn * len, cC, 1f);
                }
                PxStick.Sparks(p, ex, ey, t, 0.45f, 0.55f, 9, -0.9f, 0.9f, 26f, 60f, -10f,
                    _seed + 55, Spark, 1f, 1.5f, 0f);
            }
        }

        /// <summary>热风：四道斜下热浪条，前掠后向身前一带，拖到尾段。</summary>
        private void DrawWind(PxPainter p, float t, bool dim)
        {
            if (t < 0.35f || Settle < 0.15f) return;
            uint cA = dim ? C3 : C4, cB = dim ? C2 : C3, cC = dim ? C5 : C6;
            for (int i = 0; i < 4; i++)
            {
                float yy = -34f + i * 8f;
                float len = 26f + 8f * i;
                float xx = -6f + 4f * i;
                p.Line(xx, yy, xx + len, yy + 10f, cA, 1f);
                p.Line(xx + 6f, yy - 2f, xx + len * 0.7f, yy + 6f, cB, 1f);
                p.Dot(xx + len, yy + 10f, cC, 1f);
            }
        }

        /// <summary>热锋溅出的火星 + 羽尖掉落的烬屑。</summary>
        private void DrawEmbers(PxPainter p, float t)
        {
            if (Settle < 0.18f) return;
            for (int i = 0; i < 7; i++)
            {
                float life = 0.8f + 0.5f * PxStick.H(_seed, i, 21);
                float cyc = PxMath.Fract(t * 0.9f / life + PxStick.H(_seed, i, 22));
                float bx = -28f + 56f * PxStick.H(_seed, i, 23);
                float x = bx + 6f * cyc + 2.5f * (float)Math.Sin(cyc * 8f + i);
                float y = -10f - 30f * cyc;
                PxEmberBrush.Ember(p, x, y, (1f - cyc) * Settle, 1.4f, Spark, 0.2f);
            }
        }

        /// <summary>下劈弧路径：u∈[0,1] 自左上扫到右下，中段微微下拱。</summary>
        private static void ArcPath(float u, out float x, out float y)
        {
            x = -70f + 140f * u;
            y = -58f + 52f * u - 8f * (float)Math.Sin(Math.PI * u);
        }
    }
}
