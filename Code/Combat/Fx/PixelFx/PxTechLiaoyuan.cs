using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 燎原·Prairie Wildfire（px-tech-liaoyuan）：Field·大面积铺开。
    /// 现象：一股火线贴地铺开，前端分出多股继续分头爬，几息之间整片地面烧成一片火面；
    /// 底床是连片连通的暗红余烬面，火舌高低 4–18px，局部并成火墙、局部只剩低抖，
    /// 最外缘是朝外推的亮火线。构图散、多中心、非直线条，不是一条向前推的单前锋。
    /// 造型全部自绘：爬行火舌走 <see cref="PxFlameBrush"/>，炭痕走 <see cref="PxCharBrush"/>，
    /// 烬屑走 <see cref="PxEmberBrush"/>；不借用任何上游特效几何。
    /// 256×100、原点 (128,86)、时长 4.0s、30fps、贴地单发。
    /// </summary>
    public sealed class PxTechLiaoyuan : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta("px-tech-liaoyuan", "燎原·Prairie Wildfire",
            256, 100, 128, 86, 4.0f, 30, "ground");

        private const float Ignite = 0.08f;
        private const float CrawlEnd = 1.70f;
        private const float Full = 3.20f;
        private const float Gone = 4.00f;
        private const float Reach = 104f;
        private const float Sy = 0.42f;

        private struct Runner
        {
            public float A, L, T0, RunDur;
            public int Seed;
        }

        private struct Cluster
        {
            public int Runner;
            public float U, Ox, Oy;
            public int Seed;
            public bool Tall;
        }

        private struct Ember
        {
            public float X0, Y0, Vx, Vy, B0, Life;
        }

        private readonly uint[] _hot;
        private readonly uint _soot, _charCol, _emberCol, _bed;
        private readonly uint[] _spark;
        private readonly List<Runner> _runners = new List<Runner>();
        private readonly List<Cluster> _clusters = new List<Cluster>();
        private readonly List<Ember> _embers = new List<Ember>();
        private float _t;

        public PxTechLiaoyuan(uint[] palette = null, int seed = 7)
        {
            var pal = palette ?? new[]
            {
                PxColor.White, PxColor.Hex("#FFE8C0"), PxColor.Hex("#FFB05A"),
                PxColor.Hex("#FF7A2A"), PxColor.Hex("#C83E12"), PxColor.Hex("#8F2B10"),
                PxColor.Hex("#3A1008")
            };
            _hot = PxColor.Fit(pal, 7);
            _soot = PxColor.Hex("#2A1A12");
            _charCol = PxColor.Hex("#170B06");
            _emberCol = PxColor.Hex("#B03A10");
            _bed = PxColor.Hex("#4A1809");
            _spark = new[]
            {
                PxColor.Hex("#FFF3A6"), PxColor.Hex("#FFE26B"),
                PxColor.Hex("#FF8A2A"), PxColor.Hex("#F2561D")
            };

            var r = new PxMath.Rng(seed * 23 + 5);

            // 主火线：10 股从落点向四面八方分头爬，角度/速度/长短都错开
            const int Main = 10;
            for (int i = 0; i < Main; i++)
            {
                float a = (i / (float)Main) * PxMath.TAU + r.Range(-0.18f, 0.18f);
                _runners.Add(new Runner
                {
                    A = a,
                    L = r.Range(72f, Reach),
                    T0 = Ignite + r.Range(0f, 0.16f),
                    RunDur = r.Range(0.95f, 1.25f),
                    Seed = r.Int(0, 90000)
                });
            }
            // 分叉：每条主火爬到五六成时再甩出一股偏支，延迟起步
            for (int i = 0; i < Main; i++)
            {
                var m = _runners[i];
                float side = i % 2 == 0 ? 1f : -1f;
                _runners.Add(new Runner
                {
                    A = m.A + side * r.Range(0.32f, 0.60f),
                    L = m.L * r.Range(0.5f, 0.7f),
                    T0 = m.T0 + 0.30f + r.Range(0f, 0.14f),
                    RunDur = r.Range(0.85f, 1.1f),
                    Seed = r.Int(0, 90000)
                });
            }

            // 火簇锚点：每股线路沿途三簇，泊松散布；里段偏高舌并墙，外段偏低抖
            for (int ri = 0; ri < _runners.Count; ri++)
            {
                for (int k = 0; k < 3; k++)
                {
                    float u = 0.30f + 0.28f * k;
                    _clusters.Add(new Cluster
                    {
                        Runner = ri,
                        U = u,
                        Ox = r.Range(-2.5f, 2.5f),
                        Oy = r.Range(-2f, 2f),
                        Seed = r.Int(0, 90000),
                        Tall = k == 0
                    });
                }
            }

            // 爬行途中陆续被风卷出的烬屑
            for (int i = 0; i < 26; i++)
            {
                var rr = new PxMath.Rng(seed * 41 + i * 11);
                _embers.Add(new Ember
                {
                    X0 = rr.Range(-8f, 8f),
                    Y0 = -rr.Range(0f, 3f),
                    Vx = rr.Range(2f, 18f),
                    Vy = -rr.Range(14f, 34f),
                    B0 = Ignite + 0.2f + 1.5f * (i / 25f),
                    Life = rr.Range(0.5f, 1.0f)
                });
            }
        }

        public void Update(float dt)
        {
            _t += dt;
        }

        /// <summary>某股火线当前端头位置。</summary>
        private void Head(Runner r, out float x, out float y)
        {
            float d = r.L * PxMath.OutQuad(PxMath.Clamp((_t - r.T0) / r.RunDur));
            x = (float)Math.Cos(r.A) * d;
            y = (float)Math.Sin(r.A) * d * Sy;
            float wob = (PxMath.Noise(_t * 1.7f, r.Seed) - 0.5f) * 3f;
            x += -(float)Math.Sin(r.A) * wob;
            y += (float)Math.Cos(r.A) * wob * Sy;
        }

        /// <summary>点到某股线路（原点→端头）的最近距离。</summary>
        private float DistToPath(float px, float py, Runner r)
        {
            float hx, hy;
            Head(r, out hx, out hy);
            float vx = hx, vy = hy;
            float len2 = vx * vx + vy * vy;
            if (len2 < 0.01f) return (float)Math.Sqrt(px * px + py * py);
            float along = Math.Max(0f, Math.Min(1f, (px * vx + py * vy) / len2));
            float cx = along * vx, cy = along * vy;
            float dx = px - cx, dy = py - cy;
            return (float)Math.Sqrt(dx * dx + dy * dy);
        }

        /// <summary>该点是否已被火烧到；同时返回最近一股火线的距离。</summary>
        private bool Ignited(float px, float py, out float near)
        {
            near = 999f;
            foreach (var r in _runners)
                near = Math.Min(near, DistToPath(px, py, r));
            return near < 3.2f;
        }

        /// <summary>背层：连片暗红余烬底床 + 沿线路炭斑。</summary>
        public void DrawBack(PxPainter p)
        {
            if (_t < Ignite) return;
            float settle = 1f - PxMath.Smooth(Full, Gone, _t) * 0.5f;

            // 连片余烬面：烧到的地面整片压暗红床色，相邻处互相连通，不是点阵
            for (int y = -26; y <= 6; y += 2)
            {
                for (int x = -108; x <= 108; x += 2)
                {
                    float near;
                    if (!Ignited(x, y, out near)) continue;
                    float h = PxMath.Rand(x, y, 713);
                    float heat = PxMath.Clamp(1f - near / 3.2f) * settle;
                    p.Blend(x, y, h < 0.5f ? _bed : _soot, 0.5f * heat);
                    if (h > 0.86f) p.Px(x, y, _emberCol);
                }
            }

            // 沿每股线路压不规则炭斑，越到末梢越宽
            foreach (var r in _runners)
            {
                float hx, hy;
                Head(r, out hx, out hy);
                float d = (float)Math.Sqrt(hx * hx + hy * hy);
                if (d < 4f) continue;
                for (float u = 0.15f; u <= 1f; u += 0.18f)
                {
                    PxCharBrush.Patch(p, hx * u, hy * u, 5f + 2.5f * u, 1.7f,
                        r.Seed + (int)(u * 97), _soot, _charCol, _emberCol, 0.55f * settle);
                }
            }
        }

        /// <summary>前层：朝外推的火线头、连片火簇、零散高舌、被风带偏的烬屑。</summary>
        public void Draw(PxPainter p)
        {
            // 起手：落点一点亮，随即被各路火线接管
            if (_t < Ignite + 0.16f)
            {
                float k = PxMath.Clamp(1f - _t / (Ignite + 0.16f));
                p.Glow(0f, -1f, 7f + 8f * (1f - k), _hot[3], 0.5f * k);
                p.Dot(0f, -1f, _hot[0], 0.9f * k);
            }

            float live = 1f - PxMath.Smooth(Full, Gone, _t);

            // 朝外推的火线头：亮边主舌 + 分叉，读成"火头还在往前爬"
            if (_t > Ignite - 0.02f && _t < CrawlEnd + 0.3f)
            {
                foreach (var r in _runners)
                {
                    float hx, hy;
                    Head(r, out hx, out hy);
                    float d = (float)Math.Sqrt(hx * hx + hy * hy);
                    if (d < 4f) continue;
                    float lean = (float)Math.Cos(r.A) * 0.55f;
                    float hh = 9f + 6f * (0.5f + 0.5f * PxMath.Noise(_t * 7.7f, r.Seed));
                    PxFlameBrush.Tongue(p, hx, hy, hh, 2.4f, lean, r.Seed, _t, _hot, 1.5f);
                    p.Glow(hx, hy - 2f, 9f, _hot[3], 0.22f);
                }
            }

            // 连片火簇：每簇 2–3 根舌根并在一起，里段高舌并墙、外段低抖；位置泊松散布
            float lift = PxMath.Smooth(1.1f, 1.8f, _t) * live;
            foreach (var c in _clusters)
            {
                var r = _runners[c.Runner];
                float hx, hy;
                Head(r, out hx, out hy);
                float ax = hx * c.U + c.Ox;
                float ay = hy * c.U + c.Oy;
                float near;
                if (!Ignited(ax, ay, out near)) continue;

                for (int k = 0; k < 3; k++)
                {
                    float ox = (k - 1) * 2.1f;
                    float h = c.Tall
                        ? 11f + 7f * PxMath.Rand(c.Seed, k, 3)
                        : 4f + 4f * PxMath.Rand(c.Seed, k, 5);
                    h *= lift * (0.85f + 0.15f * PxMath.Noise(_t * 5.1f + k, c.Seed));
                    if (h < 1.6f) continue;
                    PxFlameBrush.Tongue(p, ax + ox, ay, h, 2.3f, 0.2f, c.Seed + k * 13, _t, _hot, 0.5f);
                }
            }

            // 整片火面零散蹿起的高舌，高低不齐
            if (_t > 1.4f)
            {
                for (int i = 0; i < 14; i++)
                {
                    float bx = -96f + 192f * PxMath.Rand(31, i, 5);
                    float by = -20f + 24f * PxMath.Rand(31, i, 9);
                    float near;
                    if (!Ignited(bx, by, out near)) continue;
                    float flick = 0.7f + 0.3f * PxMath.Noise(_t * 5.4f + i * 2.1f, 51 + i);
                    float h = (6f + 8f * PxMath.Rand(31, i, 3)) * flick * live;
                    if (h < 2f) continue;
                    PxFlameBrush.Tongue(p, bx, by, h, 2.6f, 0.3f, 211 + i * 13, _t, _hot, 1f);
                }
            }

            // 烬屑：被风向右带偏，逐颗变暗
            foreach (var e in _embers)
            {
                float age = _t - e.B0;
                if (age < 0f || age > e.Life) continue;
                float k = 1f - age / e.Life;
                float x, y;
                PxEmberBrush.Fly(e.X0, e.Y0, e.Vx, e.Vy, age, 9f, -8f, out x, out y);
                PxEmberBrush.Ember(p, x, y, k, 1f + 0.6f * k, _spark, 3.5f);
            }
        }
    }
}
