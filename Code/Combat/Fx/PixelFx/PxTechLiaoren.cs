using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 燎刃·Blazing Slash（px-tech-liaoren）：近身单体。一道赤热刃口贴着目标划过去，刃路一瞬转白热，
    /// 目标身上留一道焦黑割线；刃走过后空气里留短促的火线残迹，迅速冷却成暗红再散。
    /// 时序：起手压刃（刃口在身侧压紧成短痕）→ 一刀挥出（刃头白热、刃尾橙红收边）→
    /// 刃路残迹火线冷却变暗，身上焦线保留到收尾。不做拖尾光带，不做月牙剑气。
    /// 造型全部自绘：刃路为一条近直的斜向窄带，火舌走 PxFlameBrush，烬屑火星走 PxEmberBrush。
    /// 136×104、原点 (44,92)、0.75s 一次性、30fps、贴地。
    /// </summary>
    public sealed class PxTechLiaoren : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta("px-tech-liaoren", "燎刃·Blazing Slash",
            136, 104, 44, 92, 0.75f, 30, "ground");

        private const float Windup = 0.08f;   // 起手压刃
        private const float Sweep = 0.16f;    // 挥出
        private const float Hold = 0.06f;      // 刃头停住一瞬
        private const float Trail = 0.24f;     // 残迹火线冷却时长

        private sealed class Node
        {
            public float X, Y, U; // 位置 + 沿刃路 0..1 进度
        }

        private readonly uint[] _hot;
        private readonly uint _char, _ember, _rimDark, _rimHot;
        private readonly uint[] _spark;
        private readonly List<Node> _path = new List<Node>();
        private readonly PxMath.Rng _rng;
        private readonly PxParticles _ps;
        private float _t;
        private bool _hit;

        public PxTechLiaoren() : this(null, 3) { }

        public PxTechLiaoren(uint[] palette, int seed)
        {
            var pal = palette ?? new[]
            {
                PxColor.White, PxColor.Hex("#FFE8C0"), PxColor.Hex("#FFB05A"),
                PxColor.Hex("#FF7A2A"), PxColor.Hex("#C83E12"), PxColor.Hex("#8F2B10"),
                PxColor.Hex("#3A1008")
            };
            _hot = PxColor.Fit(pal, 7);
            _char = PxColor.Hex("#33160A");
            _ember = PxColor.Hex("#B03A10");
            _rimDark = PxColor.Hex("#6E1610");
            _rimHot = PxColor.Hex("#B02418");
            _spark = new[]
            {
                PxColor.Hex("#FFF3A6"), PxColor.Hex("#FFE26B"),
                PxColor.Hex("#FF8A2A"), PxColor.Hex("#F2561D")
            };
            _rng = new PxMath.Rng(seed);
            _ps = new PxParticles(seed, x => 0f, _spark);

            // 刃路：近身一刀从肩侧斜划到腰侧，一条略带折角的近直线窄带
            BuildPath(new[]
            {
                new[] { -8f, -47f }, new[] { 2f, -34f }, new[] { 18f, -22f }
            });
        }

        private void BuildPath(float[][] pts)
        {
            float total = 0f;
            for (int i = 1; i < pts.Length; i++)
            {
                float dx = pts[i][0] - pts[i - 1][0], dy = pts[i][1] - pts[i - 1][1];
                total += (float)Math.Sqrt(dx * dx + dy * dy);
            }
            float acc = 0f;
            for (int i = 0; i < pts.Length; i++)
            {
                if (i > 0)
                {
                    float dx = pts[i][0] - pts[i - 1][0], dy = pts[i][1] - pts[i - 1][1];
                    acc += (float)Math.Sqrt(dx * dx + dy * dy);
                }
                var n = new Node { X = pts[i][0], Y = pts[i][1], U = total <= 0f ? 0f : acc / total };
                _path.Add(n);
            }
        }

        /// <summary>刃路上进度 u 处的点位（线性插值）。</summary>
        private void PathAt(float u, out float x, out float y)
        {
            u = PxMath.Clamp(u);
            for (int i = 1; i < _path.Count; i++)
            {
                var a = _path[i - 1]; var b = _path[i];
                if (u <= b.U || i == _path.Count - 1)
                {
                    float q = b.U <= a.U ? 0f : (u - a.U) / (b.U - a.U);
                    x = a.X + (b.X - a.X) * q;
                    y = a.Y + (b.Y - a.Y) * q;
                    return;
                }
            }
            x = _path[0].X; y = _path[0].Y;
        }

        public void Update(float dt)
        {
            _t += dt;
            if (!_hit && _t >= Windup + Sweep * 0.65f)
            {
                _hit = true;
                PathAt(0.6f, out float hx, out float hy);
                // 命中一击：沿刃路向外扇出火星，几点余烬贴着刃路飘起
                for (int i = 0; i < 12; i++)
                {
                    float a = _rng.Range(-1.1f, 1.1f) + 0.6f;
                    float sp = _rng.Range(130f, 300f);
                    _ps.Spawn(PxKind.Spark, hx + _rng.Range(-4f, 4f), hy + _rng.Range(-3f, 3f),
                        (float)Math.Cos(a) * sp, (float)Math.Sin(a) * sp - 30f,
                        _rng.Range(0.12f, 0.3f));
                }
                for (int i = 0; i < 9; i++)
                {
                    PathAt(_rng.Range(0.15f, 0.9f), out float ex, out float ey);
                    _ps.Spawn(PxKind.Mote, ex, ey, _rng.Range(-14f, 18f), -_rng.Range(10f, 30f),
                        _rng.Range(0.35f, 0.60f), _rng.Chance(0.5f) ? _hot[4] : _hot[3], 0.6f);
                }
            }
            _ps.Update(dt);
        }

        public void DrawBack(PxPainter p) { }

        public void Draw(PxPainter p)
        {
            // 起手压刃：身侧一道压紧的短热痕，两三根并排细线，随时间收淡
            if (_t < Windup + 0.04f)
            {
                float k = PxMath.Clamp(1f - _t / (Windup + 0.04f));
                PathAt(0.08f, out float sx, out float sy);
                for (int i = 0; i < 3; i++)
                {
                    float off = (i - 1) * 1.3f;
                    p.Line(sx - 5f, sy + off, sx + 3f, sy + off - 0.8f,
                        i == 0 ? _hot[1] : i == 1 ? _hot[2] : _hot[3], 0.55f + 0.45f * k);
                }
                p.Glow(sx, sy, 7f, _hot[3], 0.4f * k);
            }

            float u = PxMath.Clamp((_t - Windup) / Sweep);
            float head = PxMath.OutExpo(u);
            float tail = PxMath.Smooth(Sweep + Hold, Sweep + Hold + Trail, _t);
            float age = PxMath.Clamp(_t / (Sweep + Hold + Trail));

            if (_t >= Windup && head > tail + 0.01f)
            {
                // 刃头到刃尾的活动刃口：前白热、中暖橙、后缘暗红收边
                for (float pr = tail; pr <= head; pr += 0.025f)
                {
                    PathAt(pr, out float x, out float y);
                    float q = head <= tail ? 1f : (pr - tail) / (head - tail);
                    uint core = q >= 0.72f ? _hot[0] : q >= 0.42f ? _hot[1] : q >= 0.18f ? _hot[2] : _hot[3];
                    uint edge = q >= 0.72f ? _hot[1] : q >= 0.42f ? _hot[2] : q >= 0.18f ? _hot[3] : _hot[4];
                    DrawEdge(p, x, y, core, edge, 1f);
                }

                // 刃身后的空气残迹火线：一条连续细线，前段暖橙、后段暗红；
                // 冷却时后端逐帧缩短，长度缓变，不画成断续点串。
                float resK = 1f - PxMath.Smooth(Sweep + Hold, Sweep + Hold + Trail + 0.2f, _t);
                if (resK > 0f)
                {
                    float resStart = tail;
                    float resEnd = head;
                    if (resEnd - resStart > 0.02f)
                    {
                        float rx0 = 0f, ry0 = 0f;
                        bool hasPrev = false;
                        for (float pr = resStart; pr <= resEnd + 0.001f; pr += 0.025f)
                        {
                            PathAt(pr, out float x, out float y);
                            uint col = pr >= 0.5f ? _hot[3] : _hot[4];
                            if (hasPrev) p.Line(rx0, ry0, x, y, col, 0.85f * resK);
                            rx0 = x; ry0 = y; hasPrev = true;
                        }
                    }
                }

                // 刃头舔出的小火舌：只在挥出段，顺着刃路倾角
                if (u < 1f)
                {
                    PathAt(head, out float hx, out float hy);
                    float h = 5.5f + 3.0f * PxMath.Noise(_t * 8.1f, 51);
                    PxFlameBrush.Tongue(p, hx, hy, h, 2.6f, 0.55f, 301, _t, _hot, 0f);
                }
            }

            // 身上焦黑割线：命中后一直保留，两侧 1px 余热红边描出轮廓，
            // 内侧随余热散出几粒余烬；黑底上也能读出一道烧黑的割线。
            if (_hit)
            {
                float scorchAge = _t - (Windup + Sweep * 0.65f);
                float emberK = PxMath.Clamp(1f - scorchAge / 0.45f);
                for (float pr = 0.22f; pr <= 0.86f; pr += 0.05f)
                {
                    PathAt(pr, out float x, out float y);
                    p.Dot(x, y, _char, 0.95f);
                    p.Dot(x + 0.6f, y + 0.5f, _char, 0.8f);
                    p.Dot(x - 0.6f, y - 0.5f, _char, 0.75f);
                    p.Dot(x, y - 1f, _rimDark, 0.8f);
                    p.Dot(x, y + 1f, _rimDark, 0.8f);
                    p.Dot(x + 0.6f, y - 0.5f, _rimHot, 0.35f + 0.3f * emberK);
                    p.Dot(x - 0.6f, y + 0.5f, _rimHot, 0.35f + 0.3f * emberK);
                    p.Dot(x, y - 1f, _rimHot, 0.4f + 0.35f * emberK);
                    p.Dot(x, y + 1f, _rimHot, 0.4f + 0.35f * emberK);
                    if (PxMath.Noise(pr * 20f, 77) > 0.45f)
                        p.Dot(x, y, _ember, 0.4f + 0.25f * emberK);
                }
            }

            // 命中点一簇白热亮点开合，随即收住，不画放射星芒
            if (_hit)
            {
                float g = _t - (Windup + Sweep * 0.65f);
                if (g < 0.16f)
                {
                    PathAt(0.6f, out float hx, out float hy);
                    float k = PxMath.OutBack(Math.Min(1f, g / 0.04f)) * (1f - g / 0.16f);
                    p.Px(hx, hy, _hot[0]);
                    p.Dot(hx - 1f, hy, _hot[1], k);
                    p.Dot(hx + 1f, hy, _hot[1], k);
                    p.Dot(hx, hy - 1f, _hot[1], k);
                    p.Dot(hx, hy + 1f, _hot[2], k);
                    p.Glow(hx, hy, 6f, _hot[2], 0.30f * k);
                }
            }

            _ps.Draw(p);
        }

        /// <summary>刃口一笔：芯线 + 上下左右 1px 收边，沿刃路法线铺开。</summary>
        private void DrawEdge(PxPainter p, float x, float y, uint core, uint edge, float a)
        {
            p.Dot(x, y, core, a);
            p.Dot(x, y + 1f, edge, a * 0.85f);
            p.Dot(x, y - 1f, edge, a * 0.85f);
            p.Dot(x + 0.5f, y, edge, a * 0.7f);
            p.Dot(x - 0.5f, y, edge, a * 0.7f);
            p.Dot(x + 1f, y, edge, a * 0.45f);
            p.Dot(x - 1f, y, edge, a * 0.45f);
        }
    }
}
