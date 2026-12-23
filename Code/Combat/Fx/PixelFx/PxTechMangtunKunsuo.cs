using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 蟒吞·困锁（px-tech-mangtun_kunsuo）：腹内闷热层层压下，被困者手脚被锁在原地，越想往外闯，四周的热墙收得越紧。
    /// 自绘重做（暗红橙 8 阶，204×136 / 2.8s / 30fps / 贴地）。
    /// 分镜：起手左 / 右 / 后三面厚实火墙合围（实心火舌 + 鳞纹砖块，起手即现）→ 两段向内挤压收拢
    /// （半宽 50→41→31，后墙 -34→-27→-19），顶上压下一层热顶 → 笼心实心闷热团 + 短压弧与挣扎火星，
    /// 命中拍 1.45s 挤紧一记 → 尾段压暗、余烬上浮。全程实心落色，不用细线椭圆环、网点填充、白色星爆。
    /// </summary>
    public sealed class PxTechMangtunKunsuo : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-mangtun_kunsuo", "蟒吞·困锁", 204, 136, 102, 112, 2.8f, 30, "ground");

        private static readonly uint C0 = PxColor.Hex("#100402");
        private static readonly uint C1 = PxColor.Hex("#330C04");
        private static readonly uint C2 = PxColor.Hex("#4E0F04");
        private static readonly uint C3 = PxColor.Hex("#891A05");
        private static readonly uint C4 = PxColor.Hex("#C12304");
        private static readonly uint C5 = PxColor.Hex("#E82000");
        private static readonly uint C6 = PxColor.Hex("#F59979");
        private static readonly uint C7 = PxColor.Hex("#FACEBD");
        private static readonly uint[] Spark =
        {
            PxColor.Hex("#FACEBD"), PxColor.Hex("#F48030"), PxColor.Hex("#E82000"), PxColor.Hex("#CE2907")
        };

        private const float Cy = -13f;
        private readonly int _seed = 7016;
        private float _t;

        public void Update(float dt) { _t += dt; }

        /// <summary>起手墙火舌升起（砖体 f0 即在）。</summary>
        private float Rise { get { return PxMath.Smooth(0.02f, 0.24f, _t); } }
        /// <summary>第一段收紧 0.30→1.05。</summary>
        private float S1 { get { return PxMath.Seg(_t, 0.30f, 1.05f); } }
        /// <summary>第二段收紧 1.05→1.85。</summary>
        private float S2 { get { return PxMath.Seg(_t, 1.05f, 1.85f); } }
        /// <summary>热顶压下进度。</summary>
        private float RoofK { get { return PxMath.Smooth(1.05f, 1.32f, _t); } }
        /// <summary>尾段收束（留 0.18 底量，保证末帧仍有可见像素）。</summary>
        private float Settle { get { return Math.Max(0.18f, 1f - PxMath.Smooth(2.15f, 2.78f, _t)); } }
        /// <summary>命中挤紧拍（两记：1.45 / 1.85）。</summary>
        private float Hit { get { return Math.Max(PxStick.Hit(_t, 1.45f, 0.05f, 0.22f), PxStick.Hit(_t, 1.85f, 0.05f, 0.20f)); } }

        /// <summary>当前墙半宽。</summary>
        private float Wx { get { return 53f - 9f * S1 - 10f * S2; } }
        /// <summary>后墙纵深（y 坐标，越收越靠近中心）。</summary>
        private float By { get { return -34f + 7f * S1 + 8f * S2; } }
        /// <summary>热顶下压到的高度。</summary>
        private float RoofY { get { return -48f + 11f * S2; } }

        public void DrawBack(PxPainter p)
        {
            if (_t < 0.02f || Settle <= 0.02f) return;
            p.Ellipse(0f, 1f, Wx + 6f, 6.5f, C1, 1f);
            p.Ellipse(0f, 0.6f, Wx * 0.62f, 3.6f, C2, 1f);
            p.Glow(0f, Cy, 30f, C4, 0.14f * Settle);
        }

        public void Draw(PxPainter p)
        {
            float t = _t;
            if (t < 0.02f || Settle <= 0.02f) return;
            DrawBackWall(p, t);
            DrawSideWalls(p, t);
            DrawRoof(p);
            DrawCore(p, t);
            DrawEmbers(p, t);
        }

        /// <summary>一块鳞纹砖：暗描边 + 砖面 + 上沿亮脊。</summary>
        private static void Brick(PxPainter p, float cx, float cy, float w, float h, uint edge, uint face, uint top, float a)
        {
            p.Rect(cx - w * 0.5f, cy - h * 0.5f, w, h, edge, a);
            p.Rect(cx - w * 0.5f + 1f, cy - h * 0.5f + 1f, w - 2f, h - 2f, face, a);
            p.Line(cx - w * 0.5f + 1f, cy - h * 0.5f + 1.6f, cx + w * 0.5f - 1f, cy - h * 0.5f + 1.6f, top, a);
        }

        /// <summary>后墙：横铺三排砖 + 顶上一排向内舔的火舌。</summary>
        private void DrawBackWall(PxPainter p, float t)
        {
            float wx = Wx, by = By;
            bool dim = Settle < 0.55f;
            uint face = dim ? C2 : C3;
            uint top = dim ? C3 : C4;
            float fk = Rise * Settle;
            for (int r = 0; r < 3; r++)
            {
                float byy = by + 5f - r * 7f;
                int cols = (int)Math.Floor(2f * wx / 11f);
                for (int j = 0; j <= cols; j++)
                {
                    float bx = -wx + 5.5f + j * 11f + (r & 1) * 5.5f;
                    if (bx > wx - 4f) continue;
                    Brick(p, bx, byy, 10f, 6f, C1, face, top, 1f);
                }
            }
            // 后墙顶沿火舌
            int n = 13;
            for (int i = 0; i < n; i++)
            {
                float bx = -wx + 4f + (2f * wx - 8f) * i / (n - 1);
                float flick = 0.72f + 0.56f * (0.5f + 0.5f * (float)Math.Sin(t * 13f + i * 1.7f));
                float h = (15f + 6f * PxStick.H(_seed, i, 3)) * flick;
                float lean = (bx > 0f ? -1f : 1f) * 1.5f;
                PxTechFamKit.SolidFlame(p, bx, by - 10f, h, 6f, lean, 1f, t + i * 0.11f,
                    _seed + 20 + i, C2, C4, C6, fk);
            }
        }

        /// <summary>左右两面侧墙：砖沿纵深叠排，火舌朝笼心内倾。</summary>
        private void DrawSideWalls(PxPainter p, float t)
        {
            float wx = Wx, by = By;
            bool dim = Settle < 0.55f;
            uint face = dim ? C2 : C3;
            uint top = dim ? C3 : C4;
            float fk = Rise * Settle;
            for (int s = -1; s <= 1; s += 2)
            {
                for (int r = 0; r < 4; r++)
                {
                    float sy = by + 4f - r * 7.5f;
                    if (sy > -2f) continue;
                    Brick(p, s * wx, sy, 8f, 7f, C1, face, top, 1f);
                }
                // 侧墙顶沿火舌（朝笼心倾）
                for (int i = 0; i < 4; i++)
                {
                    float sy = by + 2f - i * 7.5f;
                    float flick = 0.72f + 0.56f * (0.5f + 0.5f * (float)Math.Sin(t * 13f + i * 1.5f + s));
                    float h = (13f + 5f * PxStick.H(_seed, i + (s > 0 ? 20 : 0), 7)) * flick;
                    PxTechFamKit.SolidFlame(p, s * wx, sy, h, 5.5f, -s * 3.2f, 1f, t + i * 0.13f,
                        _seed + 40 + i + (s > 0 ? 10 : 0), C2, C4, C6, fk);
                }
            }
        }

        /// <summary>热顶：第二段收紧后从顶上压下的一层厚热板，底面一道热脊。</summary>
        private void DrawRoof(PxPainter p)
        {
            if (RoofK <= 0.02f) return;
            float wx = Wx, ry = RoofY;
            int cols = (int)Math.Floor(2f * wx / 11f);
            for (int j = 0; j <= cols; j++)
            {
                float bx = -wx + 5.5f + j * 11f;
                if (bx > wx - 4f) continue;
                Brick(p, bx, ry, 10f, 6f, C1, C3, C4, 1f);
            }
            p.Line(-wx + 2f, ry + 3.5f, wx - 2f, ry + 3.5f, C5, 1f);
            // 热顶向下压的两道短舌
            float fk = Rise * Settle;
            PxTechFamKit.SolidFlame(p, -wx * 0.4f, ry + 4f, 10f, 5f, 0f, 0.8f, _t, _seed + 60, C3, C5, C6, fk);
            PxTechFamKit.SolidFlame(p, wx * 0.4f, ry + 4f, 10f, 5f, 0f, 0.8f, _t, _seed + 61, C3, C5, C6, fk);
        }

        /// <summary>笼心闷热团：实心暗红斑底 + 亮核 + 两缕向内压的短舌 + 两枚锁楔。</summary>
        private void DrawCore(PxPainter p, float t)
        {
            float k = Settle;
            bool dim = k < 0.55f;
            float hit = Hit;
            float coreR = 6f + 2.5f * hit;
            p.Ellipse(0f, Cy, 13f, 8.5f, dim ? C1 : C2, 1f);
            p.Circle(0f, Cy, coreR + 1.2f, dim ? C2 : C3, 1f);
            p.Circle(0f, Cy, coreR * 0.72f, dim ? C3 : C4, 1f);
            if (coreR > 2.6f) p.Circle(-0.6f, Cy - 0.8f, coreR * 0.38f, dim ? C4 : C6, 1f);
            if (hit > 0.1f) p.Dot(-0.8f, Cy - 1.2f, C7, 1f);
            // 两缕向内压的短舌
            for (int s = -1; s <= 1; s += 2)
            {
                PxTechFamKit.SolidFlame(p, s * 5.5f, Cy + 3f, 11f, 4.5f, -s * 2.4f, 0.8f, t,
                    _seed + 70 + (s > 0 ? 1 : 0), C3, C5, C6, k);
            }
            // 两枚钉住手脚的锁楔
            for (int s = -1; s <= 1; s += 2)
            {
                var wedge = new[]
                {
                    new[] { s * 9f - 3.6f, Cy + 6f }, new[] { s * 9f + 3.6f, Cy + 6f },
                    new[] { s * 9f, Cy + 10.5f }
                };
                p.Poly(wedge, dim ? C2 : C3, 1f);
                var inner = new[]
                {
                    new[] { s * 9f - 1.8f, Cy + 6.6f }, new[] { s * 9f + 1.8f, Cy + 6.6f },
                    new[] { s * 9f, Cy + 9.2f }
                };
                p.Poly(inner, dim ? C3 : C5, 1f);
            }
            // 挣扎火星：两记命中拍向两侧挤溅
            PxStick.Sparks(p, 0f, Cy, t, 1.45f, 0.50f, 8, -2.6f, 0.6f, 22f, 60f, 20f,
                _seed + 80, Spark, 1f, 1.4f, 0f);
            PxStick.Sparks(p, 0f, Cy, t, 1.85f, 0.46f, 7, -2.6f, 0.6f, 20f, 56f, 20f,
                _seed + 81, Spark, 1f, 1.4f, 0f);
        }

        /// <summary>笼内打转的烬屑：沿两壁缓缓上浮，尾段渐暗；壁面余烬逐帧明灭。</summary>
        private void DrawEmbers(PxPainter p, float t)
        {
            float k = Settle;
            if (k < 0.25f) return;
            for (int i = 0; i < 8; i++)
            {
                float cyc = PxMath.Fract(t * 0.7f + i * 0.13f);
                float ex = -Wx + 4f + (2f * Wx - 8f) * PxStick.H(_seed, i, 11);
                float ey = -4f - 28f * cyc;
                PxEmberBrush.Ember(p, ex, ey, (1f - cyc) * k, 1.4f, Spark, 0.1f);
            }
            // 壁面余烬：逐帧明灭的小火点
            for (int i = 0; i < 10; i++)
            {
                float tw = (float)Math.Sin(t * 14f + i * 2.2f);
                if (tw < 0.35f) continue;
                float ex = -Wx + 3f + (2f * Wx - 6f) * PxStick.H(_seed, i, 13);
                float ey = By + 2f - 22f * PxStick.H(_seed, i, 15);
                p.Dot(ex, ey, tw > 0.75f ? C6 : C4, 1f);
            }
        }
    }
}
