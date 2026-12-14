using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 余烬折壳·Ember Shell（px-tech-yujin）：一块棱角实体焦板从左肩斜盖到右腰，替人接住这一击——
    /// 板有厚度（上沿受光一线、下沿压 2px 暗断面），受击处一道折裂纹、缝里透暗红；
    /// 整片板以铰点向外翻折、脱开、坠落，落地裂成 2–3 块带棱角的残片慢慢冷却。
    /// 板外沿露出人形暗影，看得出板是盖在身上的，不是把人包起来；不画圆/椭圆/闭合包裹、
    /// 不画盾形、不画网格、不画蓝膜、不画六边形。148×104、原点 (40,88)、1.1s 一次性、30fps、贴地。
    /// </summary>
    public sealed class PxTechYujin : IPxEffect
    {
        public const int FrameW = 148;
        public const int FrameH = 104;
        public const int FrameOx = 40;
        public const int FrameOy = 88;
        public const float Duration = 1.1f;
        public const int Fps = 30;

        public static readonly PxEffectMeta Meta = new PxEffectMeta("px-tech-yujin", "余烬折壳·Ember Shell",
            FrameW, FrameH, FrameOx, FrameOy, Duration, Fps, "ground");

        private const float RiseEnd = 0.12f;
        private const float HitEnd = 0.24f;
        private const float DetachEnd = 0.58f;
        private const float LandEnd = 0.80f;
        private const float Gone = 1.05f;
        private const int Seed = 331;

        // 躯干轮廓半宽表：脚底 0 → 头顶 -34，壳板后露出的人形暗影
        private static readonly float[][] Body =
        {
            new[] { 0f, 6.4f }, new[] { -2f, 6.8f }, new[] { -6f, 6.2f }, new[] { -10f, 5.6f },
            new[] { -14f, 5.6f }, new[] { -19f, 6.6f }, new[] { -24f, 9.0f }, new[] { -28f, 10.6f },
            new[] { -30f, 4.6f }, new[] { -32f, 4.4f }, new[] { -34f, 3.4f }
        };

        private static float BodyHalf(float y)
        {
            if (y >= 0f) return Body[0][1];
            if (y <= -34f) return Body[Body.Length - 1][1];
            for (int i = 1; i < Body.Length; i++)
                if (y >= Body[i][0])
                    return PxMath.Lerp(Body[i][1], Body[i - 1][1],
                        (y - Body[i][0]) / (Body[i - 1][0] - Body[i][0]));
            return Body[Body.Length - 1][1];
        }

        // 铰点（局部）：板从左肩这个点翻折出去
        private static readonly float[] Hinge = { -7f, -13f };

        // 壳板局部顶点：不规则七边形，斜盖上身一侧，不是径向椭圆
        private static readonly float[][] PlateV =
        {
            new[] { -7f, -13f }, new[] { 9f, -11f }, new[] { 14f, -2f },
            new[] { 11f, 9f }, new[] { 1f, 14f }, new[] { -8f, 10f }, new[] { -10f, 0f }
        };

        // 落地残片：各自小四边形 + 落点 + 倾角 + 半径
        private static readonly float[][] Shards =
        {
            new[] { -6f, 0.0f, 4.2f }, new[] { 3f, 0.15f, 3.6f }, new[] { 9f, -0.1f, 3.0f }
        };

        private readonly float[][] _specks;
        private readonly List<float[]> _crack;
        private readonly List<float[]> _fork;
        private readonly uint[] _s;
        private readonly uint[] _emb;
        private readonly PxMath.Rng _r;
        private float _t;

        public PxTechYujin(uint[] palette = null, int seed = 7)
        {
            _s = PxColor.Fit(palette ?? new[]
            {
                PxColor.Hex("#17120F"), PxColor.Hex("#3A2C24"), PxColor.Hex("#654B3D"),
                PxColor.Hex("#8F6B52"), PxColor.Hex("#BC9270"), PxColor.Hex("#E4C49C")
            }, 6);
            _emb = new[] { PxColor.Hex("#FF8A2A"), PxColor.Hex("#FFC06A"), PxColor.White };
            _r = new PxMath.Rng(seed);

            // 壳面零星烬火点
            _specks = new float[4][];
            for (int i = 0; i < 4; i++)
            {
                _specks[i] = new[]
                {
                    _r.Range(-6f, 10f), _r.Range(-8f, 10f), _r.Range(0f, PxMath.TAU)
                };
            }

            // 受击折裂纹：自右肩落点斜向左下撕开，中段挂一条短分叉
            _crack = new List<float[]> { new[] { 8f, -4f } };
            float x = 8f, y = -4f;
            for (int i = 0; i < 3; i++)
            {
                x -= _r.Range(2.6f, 3.4f);
                y += _r.Range(2.4f, 3.4f);
                _crack.Add(new[] { x, y });
            }
            _fork = new List<float[]>();
            var mid = _crack[1];
            float fx = mid[0], fy = mid[1];
            for (int i = 0; i < 2; i++)
            {
                fx += _r.Range(1.6f, 2.4f);
                fy += _r.Range(1.4f, 2.2f);
                _fork.Add(new[] { fx, fy });
            }
        }

        public void Update(float dt)
        {
            _t += dt;
        }

        /// <summary>板当前变换：升起→铰点外翻→坠落贴地。</summary>
        private void PlateTransform(out float dx, out float dy, out float th, out float sc)
        {
            dx = dy = 0f;
            sc = 0.85f + 0.15f * PxMath.Smooth(0f, RiseEnd, _t);
            th = 0f;
            if (_t > RiseEnd)
            {
                float u = PxMath.Clamp((_t - RiseEnd) / (DetachEnd - RiseEnd));
                float k = PxMath.OutCubic(u);
                th = 0.55f * k;
                dx = 6f * k;
                dy = 5f * k;
            }
            if (_t > DetachEnd)
            {
                float v = PxMath.Clamp((_t - DetachEnd) / (LandEnd - DetachEnd));
                float f = PxMath.OutQuad(v);
                dx += 3f * f;
                dy += 14f * f;
                th += 0.15f * f;
            }
        }

        /// <summary>局部坐标绕铰点变换到世界。</summary>
        private void Map(float lx, float ly, float dx, float dy, float th, float sc,
            out float wx, out float wy)
        {
            float cs = (float)Math.Cos(th), sn = (float)Math.Sin(th);
            float hx = Hinge[0] * sc, hy = Hinge[1] * sc;
            float rx = (lx * sc - hx), ry = (ly * sc - hy);
            wx = dx + hx + rx * cs - ry * sn;
            wy = dy + hy + rx * sn + ry * cs;
        }

        private bool Inside(float px, float py, float dx, float dy, float th, float sc)
        {
            float cs = (float)Math.Cos(-th), sn = (float)Math.Sin(-th);
            float lx = (px - dx) / sc, ly = (py - dy) / sc;
            float hx = Hinge[0] * sc, hy = Hinge[1] * sc;
            float rx = lx - hx, ry = ly - hy;
            float qx = rx * cs - ry * sn + hx;
            float qy = rx * sn + ry * cs + hy;
            bool inside = false;
            for (int i = 0, j = PlateV.Length - 1; i < PlateV.Length; j = i++)
            {
                float xi = PlateV[i][0], yi = PlateV[i][1];
                float xj = PlateV[j][0], yj = PlateV[j][1];
                if ((yi > qy) != (yj > qy) && qx < (xj - xi) * (qy - yi) / (yj - yi) + xi)
                    inside = !inside;
            }
            return inside;
        }

        /// <summary>壳板后露出的人形暗影：近黑暗红，只留轮廓，不抢板。</summary>
        private void DrawBodyShadow(PxPainter p)
        {
            float fade = 1f - PxMath.Smooth(LandEnd, Gone, _t);
            if (fade <= 0f) return;
            uint body = PxColor.Hex("#24120A");
            for (int ny = -34; ny <= 0; ny++)
            {
                float hw = BodyHalf(ny);
                for (int px = (int)-hw; px <= (int)hw; px++)
                {
                    if (Math.Abs(px) > hw) continue;
                    if (ny > -12 && Math.Abs(px) < 1.5f) continue;
                    float edge = Math.Abs(px) / hw;
                    p.Blend(px, ny, body, (0.42f + 0.18f * edge) * fade);
                }
            }
        }

        public void DrawBack(PxPainter p)
        {
            DrawBodyShadow(p);

            // 板的厚度暗断面：整体下移 2px 的深色多边形，前面板叠上去读成厚度
            if (_t < LandEnd)
            {
                float dx, dy, th, sc;
                PlateTransform(out dx, out dy, out th, out sc);
                float fade = 1f - PxMath.Smooth(LandEnd, Gone, _t);
                for (int i = 0; i < PlateV.Length; i++)
                {
                    var a = PlateV[i]; var b = PlateV[(i + 1) % PlateV.Length];
                    Map(a[0], a[1] + 2f, dx, dy, th, sc, out float ax, out float ay);
                    Map(b[0], b[1] + 2f, dx, dy, th, sc, out float bx, out float by);
                    p.Line(ax, ay, bx, by, _s[0], 0.9f * fade);
                }
            }
        }

        private void DrawPlate(PxPainter p)
        {
            if (_t >= LandEnd) return;
            float dx, dy, th, sc;
            PlateTransform(out dx, out dy, out th, out sc);
            float fade = 1f - PxMath.Smooth(LandEnd, Gone, _t);

            // 面：遍历包围盒，噪声咬出焦板斑驳；左上受光、右下压暗
            for (int py = -20; py <= 18; py++)
                for (int px = -14; px <= 18; px++)
                {
                    if (!Inside(px, py, dx, dy, th, sc)) continue;
                    float n = PxMath.Noise(px * 0.31f + Seed, (int)(py * 0.27f));
                    if (n < 0.18f) continue; // 焦面斑驳留孔，压密度
                    float lit = -(px - 2f) * 0.5f - (py - 2f) * 0.6f;
                    uint col;
                    if (lit > 0.5f || n > 0.72f) col = _s[4];
                    else if (lit > 0f || n > 0.4f) col = _s[3];
                    else col = _s[2];
                    p.Blend(px, py, col, 0.62f * fade);
                }

            // 外沿：深色断口一圈
            for (int i = 0; i < PlateV.Length; i++)
            {
                var a = PlateV[i]; var b = PlateV[(i + 1) % PlateV.Length];
                Map(a[0], a[1], dx, dy, th, sc, out float ax, out float ay);
                Map(b[0], b[1], dx, dy, th, sc, out float bx, out float by);
                p.Line(ax, ay, bx, by, _s[0], 0.95f * fade);
            }
            // 上沿受光一线：顶边两条边
            for (int i = 0; i < 2; i++)
            {
                var a = PlateV[i]; var b = PlateV[i + 1];
                Map(a[0], a[1], dx, dy, th, sc, out float ax, out float ay);
                Map(b[0], b[1], dx, dy, th, sc, out float bx, out float by);
                p.Line(ax, ay, bx, by, _s[4], 0.8f * fade);
            }

            // 折裂纹：暗褐底裂一层，暖烬芯一层；缝里透暗红
            float reach = PxMath.Clamp((_t - RiseEnd) / (HitEnd - RiseEnd));
            DrawPath(p, _crack, reach, fade, dx, dy, th, sc);
            if (reach > 0.4f) DrawPath(p, _fork, reach * 0.7f, fade * 0.8f, dx, dy, th, sc);

            // 壳面烬火点，受击后按相位明灭；脱壳时随壳一起变冷
            foreach (var sp in _specks)
            {
                float blink = 0.5f + 0.5f * (float)Math.Sin(_t * 6f + sp[2]);
                float k = blink * fade * (1f - PxMath.Smooth(DetachEnd, LandEnd, _t) * 0.6f);
                if (k <= 0.03f) continue;
                Map(sp[0], sp[1], dx, dy, th, sc, out float wx, out float wy);
                p.Dot(wx, wy, _emb[0], k);
                if (blink > 0.7f) p.Glow(wx, wy, 3f, _emb[0], 0.25f * k);
            }

            // 那一击：落点一颗热星，只在受击瞬间亮
            if (_t < RiseEnd + 0.04f)
                p.Px(5f, -17f, _emb[2]);
            else if (_t < HitEnd)
                p.Glow(5f + dx, -17f + dy, 7f, _emb[1], 0.5f * fade);
        }

        private void DrawPath(PxPainter p, List<float[]> pts, float reach, float k,
            float dx, float dy, float th, float sc)
        {
            int upto = Math.Min(pts.Count - 1, (int)Math.Ceiling(reach * pts.Count));
            for (int i = 1; i <= upto; i++)
            {
                var p0 = pts[i - 1]; var p1 = pts[i];
                Map(p0[0], p0[1], dx, dy, th, sc, out float ax, out float ay);
                Map(p1[0], p1[1], dx, dy, th, sc, out float bx, out float by);
                p.Line(ax, ay, bx, by, _s[0], 0.9f * k);
                uint core = _t < HitEnd ? _emb[2] : _emb[1];
                p.Line(ax, ay, bx, by, core, k * (1f - i / (float)pts.Count * 0.4f));
                if (i % 3 == 0) p.Glow(bx, by, 5f, _emb[0], 0.3f * k);
            }
        }

        /// <summary>落地残片：2–3 块带棱角的小焦板，贴地慢慢冷却，余烬渐灭。</summary>
        private void DrawShards(PxPainter p)
        {
            if (_t < LandEnd) return;
            float fade = 1f - PxMath.Smooth(LandEnd, Gone, _t);
            if (fade <= 0f) return;
            for (int i = 0; i < Shards.Length; i++)
            {
                float sx = Shards[i][0], rot = Shards[i][1], sr = Shards[i][2];
                float cs = (float)Math.Cos(rot), sn = (float)Math.Sin(rot);
                // 小四边形局部点
                float[][] q =
                {
                    new[] { -sr, -sr * 0.5f }, new[] { sr * 0.7f, -sr * 0.6f },
                    new[] { sr, sr * 0.4f }, new[] { -sr * 0.6f, sr * 0.6f }
                };
                foreach (var pt in q)
                {
                    float rx = pt[0] * cs - pt[1] * sn;
                    float ry = pt[0] * sn + pt[1] * cs;
                    p.Px(sx + rx, -0.5f + ry, _s[1]);
                }
                // 残片暗边 + 一点将熄的烬
                p.Shade(sx - sr - 1f, -sr - 1f, sx + sr + 1f, sr + 1f, (x, y, o) =>
                {
                    float d = (float)Math.Sqrt((x - sx) * (x - sx) + (y + 0.5f) * (y + 0.5f));
                    if (d > sr) return;
                    o.C = d > sr - 0.5f ? _s[0] : _s[2];
                    o.A = 0.9f * fade;
                });
                if (fade > 0.4f)
                    PxEmberBrush.Ember(p, sx, -1f, 0.5f * fade, 0.8f, _emb, 0f);
            }
        }

        public void Draw(PxPainter p)
        {
            DrawPlate(p);
            DrawShards(p);
        }
    }
}
