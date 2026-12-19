using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 燎原·Prairie Wildfire（px-tech-liaoyuan）：WorldBox 单位逐帧动作重做。
    /// 动作母题：弹跳火种链式蔓延——WorldBox 单位蹲身拢火（预备）→ 甩臂上抛把一粒火种送出（发力：stretch，
    /// 2~3 层错位残影）→ 火种沿短弧一跳一落地，落地即燃：每蹦一次砸出一圈贴地环 + 火星迸散，
    /// 前后两路火舌沿地皮继续爬（链式蔓延）→ 首落地白闪定格（Impact 冲击帧 + 震屏 + 放射环扫）
    /// → 火面连片成熟、高舌低抖 → 塌成炭床与余烬，收尾淡出。
    /// 现象保留：一股火线贴地铺开，逐点火点分头爬，几息之间整片地面烧成一片火面；
    /// 底床是连片暗红余烬面，火舌高低不齐，最外缘是朝外推的亮火线。
    /// 256×100、原点 (128,86)、时长 4.0s、30fps、贴地单发。
    /// </summary>
    public sealed class PxTechLiaoyuan : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta("px-tech-liaoyuan", "燎原·Prairie Wildfire",
            256, 100, 128, 86, 4.0f, 30, "ground");

        private const float Dur = 4.0f;
        private const float Release = 0.30f;   // 火种离手
        private const float RunEnd = 1.70f;   // 链式爬完
        private const float Full = 3.20f;      // 火面成熟
        private const float Gone = 4.00f;

        // 四次蹦跳落点：x 与落地时刻（前一跳从上个落点/手心抛物线飞出）
        private struct Hop
        {
            public float X, T0, T1, Arch;
            public int Seed;
        }

        private struct Ember
        {
            public float X0, Y0, Vx, Vy, B0, Life;
        }

        private readonly uint[] _hot;
        private readonly uint[] _spark;
        private readonly uint _soot, _charCol, _emberCol, _bed;
        private readonly Hop[] _hops;
        private readonly List<Ember> _embers = new List<Ember>();
        private readonly int _seed;
        private float _t;

        // WorldBox 单位骨架关键姿态：u, hx, hy, lean, aL1, aL2, aR1, aR2, lL1, lL2, lR1, lR2, scale
        private static readonly float[] PoseKeys =
        {
            0.000f,  0f, -10f,  8f, -35f, -60f, 30f,  75f, -28f, 30f, 28f, -30f, 0.92f, // 蹲身拢火
            0.160f,  0f,  -9f, 12f, -30f, -66f, 25f,  62f, -30f, 33f, 30f, -33f, 0.88f, // 蓄势压低（squash）
            0.280f,  6f, -12f, 22f, -55f, -15f, 80f, -20f, -34f, 22f, 36f, -20f, 1.10f, // 甩臂上抛（stretch）
            0.400f,  8f, -13f, 16f, -45f, -12f, 60f, -10f, -30f, 18f, 32f, -16f, 1.04f, // 随势前送
            0.660f,  4f, -14f,  6f, -35f, -12f, 35f,  12f, -18f, 10f, 18f, -10f, 1.00f, // 注视落点
            0.880f,  2f, -15f,  2f, -25f,  -8f, 25f,   8f, -14f,  8f, 14f,  -8f, 1.00f, // 回稳垂臂
            1.000f,  2f, -15f,  2f, -22f,  -6f, 22f,   6f, -14f,  8f, 14f,  -8f, 1.00f,
        };

        // 体温（0 灰 → 1 白热）：蓄势渐热 → 抛送发力到顶 → 冷却回灰
        private static readonly float[] HeatKeys =
        {
            0.000f, 0.10f, 0.160f, 0.30f, 0.280f, 0.85f, 0.400f, 0.70f,
            0.660f, 0.40f, 0.880f, 0.16f, 1.000f, 0.04f
        };

        private static readonly float[] AlphaKeys =
        {
            0.000f, 0.30f, 0.160f, 0.60f, 0.280f, 0.95f, 0.660f, 0.85f,
            0.880f, 0.55f, 0.950f, 0.20f, 1.000f, 0.00f
        };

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
            _seed = seed * 23 + 5;

            var r = new PxMath.Rng(seed * 23 + 5);

            // 弹跳链：手心里一点 → 四次落地，弧高一次比一次低
            _hops = new Hop[4];
            float prevX = 0f, prevT = Release;
            for (int i = 0; i < _hops.Length; i++)
            {
                float x = 20f + i * 22f + r.Range(-2.5f, 2.5f);
                float t1 = prevT + 0.26f + 0.06f * (3 - i) + r.Range(-0.02f, 0.02f);
                _hops[i] = new Hop
                {
                    X = x,
                    T0 = prevT,
                    T1 = t1,
                    Arch = 17f - i * 1.6f + r.Range(-1f, 1f),
                    Seed = r.Int(0, 90000)
                };
                prevX = x;
                prevT = t1;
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
                    B0 = 0.30f + 0.20f + 1.50f * (i / 25f),
                    Life = rr.Range(0.5f, 1.0f)
                });
            }
        }

        public void Update(float dt) { _t += dt; }

        private static uint HeatColor(uint[] hot, float heat)
        {
            if (heat < 0.30f) return PxColor.Mix(hot[6], hot[5], heat / 0.30f);
            if (heat < 0.60f) return PxColor.Mix(hot[5], hot[4], (heat - 0.30f) / 0.30f);
            if (heat < 0.86f) return PxColor.Mix(hot[4], hot[2], (heat - 0.60f) / 0.26f);
            return PxColor.Mix(hot[2], hot[0], (heat - 0.86f) / 0.14f);
        }

        /// <summary>火种当前位置（离手前在手心，蹦跳段走抛物线，末段被落点吸收）。</summary>
        private void SeedAt(float t, out float x, out float y)
        {
            if (t <= Release) { x = 0f; y = -14f; return; }
            for (int i = 0; i < _hops.Length; i++)
            {
                Hop h = _hops[i];
                if (t <= h.T1)
                {
                    float u = PxMath.Clamp((t - h.T0) / Math.Max(1e-3f, h.T1 - h.T0));
                    float prev = i == 0 ? 0f : _hops[i - 1].X;
                    x = PxMath.Lerp(prev, h.X, u);
                    y = -h.Arch * (float)Math.Sin(PxMath.PI * u);
                    return;
                }
            }
            x = _hops[_hops.Length - 1].X;
            y = -1f;
        }

        /// <summary>已烧到的最右前沿（链式爬进）。</summary>
        private float FrontAt(float t)
        {
            float f = 0f;
            foreach (var h in _hops)
            {
                if (t >= h.T1) f = Math.Max(f, h.X);
            }
            return f;
        }

        // ======================= 背层：连片炭床、沿链炭斑 =======================

        public void DrawBack(PxPainter p)
        {
            if (_t < Release - 0.04f) return;
            float front = FrontAt(_t);
            float settle = 1f - PxMath.Smooth(Full, Gone, _t) * 0.5f;

            // 沿链条铺连片炭床：每 5px 一摊，宽随远离起点变宽，读成"烧开的一片"
            for (float x = -6f; x <= front; x += 5f)
            {
                float q = PxMath.Clamp(x / 96f);
                PxCharBrush.Patch(p, x, 0f, 5f + 6f * q, 1.8f, (int)(x * 13f),
                    _soot, _charCol, _emberCol, 0.55f * settle);
            }

            // 各落点压不规则炭斑，越到末梢越宽
            foreach (var h in _hops)
            {
                if (_t < h.T1) continue;
                float age = _t - h.T1;
                float heat = PxMath.Clamp(1f - age / 1.40f) * settle;
                PxCharBrush.Patch(p, h.X, 0f, 7f + 3f * heat, 2.2f, h.Seed,
                    _soot, _charCol, _emberCol, heat);
            }
        }

        // ======================= 前层：骨架、火种、链式火线、余烬 =======================

        public void Draw(PxPainter p)
        {
            float t = _t, u = t / Dur;
            float heat = PxStick.Key(u, PxStick.Ease.InOut, HeatKeys);
            float alpha = PxStick.Key(u, PxStick.Ease.InOut, AlphaKeys);

            PxStick.Shake(t, _hops[0].T1, 0.30f, 2.4f, _seed + 21, out float shx, out float shy);

            float sx, sy;
            SeedAt(t, out sx, out sy);

            // —— 火种本体：白芯 + 暖光，飞行段带细热丝尾迹 ——
            if (t > Release && t < _hops[_hops.Length - 1].T1 + 0.10f)
            {
                float px, py;
                SeedAt(t - 0.05f, out px, out py);
                p.Line(px, py, sx, sy, _hot[2], 0.55f);
                p.Line(px, py, sx, sy, _hot[1], 0.35f);
                p.Glow(sx, sy, 5.5f, _hot[2], 0.42f);
                p.Dot(sx, sy, _hot[0], 0.97f);
                p.Dot(sx + 0.8f, sy + 0.6f, _hot[1], 0.75f);
            }

            // —— 每次落地：贴地环 + 迸散火星 + 落点火簇；首落地给白闪冲击帧 ——
            for (int i = 0; i < _hops.Length; i++)
            {
                Hop h = _hops[i];
                float age = t - h.T1;
                if (age < -0.02f || age > 0.70f) continue;

                // 贴地冲击波环（主环 + 延迟残环）
                float q = PxMath.Seg(age, 0f, 0.45f);
                float e = PxMath.OutCubic(q);
                float rx = 6f + 22f * e;
                float ringA = (float)Math.Pow(1f - q, 1.2f);
                PxStick.Ring(p, h.X, -1f, rx, rx * 0.30f, i == 0 ? 2.4f : 1.6f,
                    q < 0.4f ? _hot[1] : _hot[3], ringA, 0f, 0f, 0);

                // 迸散火星（贴地两侧甩出）
                PxStick.Sparks(p, h.X, -1f, t, h.T1, 0.55f, i == 0 ? 14 : 8,
                    -2.60f, -0.55f, 30f, 110f, 240f, _seed + 41 + i, _spark, 1f, 1.4f, -1f);

                // 落点火簇：三舌并起，高低错开
                float lift = PxMath.Clamp(age / 0.12f) * PxMath.Clamp(1f - (age - 0.55f) / 0.45f);
                if (lift > 0.05f)
                {
                    for (int k = 0; k < 3; k++)
                    {
                        float off = (k - 1) * 2.6f;
                        float hh = (7f + 6f * PxStick.H(h.Seed, k, 3)) * lift;
                        PxFlameBrush.Tongue(p, h.X + off, -0.5f, hh, 2.1f,
                            (k - 1) * 0.18f, h.Seed + k * 13, t, _hot, k == 1 ? 1f : 0.5f);
                    }
                }

                // 前后两路火舌沿地皮继续爬（链式蔓延）
                CrawlRunner(p, t, h.X, h.Seed, +1f, age, h.Seed + 101);
                CrawlRunner(p, t, h.X, h.Seed, -1f, age, h.Seed + 201);
            }

            // 首落地白闪定格（Impact 冲击帧 + 放射）
            PxStick.Impact(p, _hops[0].X + shx, -10f + shy, t, _hops[0].T1, 26f, 0.70f,
                PxColor.White, _hot[2], _hot[1], _seed + 31, 9, 0.22f);

            // 成熟火面：已烧片区零散蹿起高舌，高低不齐
            float front = FrontAt(t);
            if (t > RunEnd)
            {
                float live = 1f - PxMath.Smooth(Full, Gone, t);
                for (int i = 0; i < 14; i++)
                {
                    float bx = -4f + 92f * PxMath.Rand(31, i, 5);
                    if (bx > front - 2f) continue;
                    float flick = 0.7f + 0.3f * PxMath.Noise(t * 5.4f + i * 2.1f, 51 + i);
                    float hh = (6f + 8f * PxMath.Rand(31, i, 3)) * flick * live;
                    if (hh < 2f) continue;
                    PxFlameBrush.Tongue(p, bx, 0f, hh, 2.4f, 0.3f, 211 + i * 13, t, _hot, 1f);
                }
            }

            // —— 发力段姿态残影（smear）：抛送前后 2~3 个错位骨架淡影 ——
            float sm = PxMath.Seg(u, 0.170f, 0.230f) * (1f - PxMath.Seg(u, 0.400f, 0.520f));
            if (sm > 0.01f)
                PxStick.Smear(p, u, 0.075f, 3, 0.50f, uu => DrawFigureLayer(p, uu, 0.9f * sm, heat * 0.85f + 0.12f, shx, shy));

            // 主体骨架
            if (alpha > 0.01f) DrawFigureLayer(p, u, alpha, heat, shx, shy);

            // 余韵：被风带偏的烬屑，逐颗变暗
            foreach (var e in _embers)
            {
                float age = t - e.B0;
                if (age < 0f || age > e.Life) continue;
                float k = 1f - age / e.Life;
                float x, y;
                PxEmberBrush.Fly(e.X0, e.Y0, e.Vx, e.Vy, age, 9f, -8f, out x, out y);
                PxEmberBrush.Ember(p, x, y, k, 1f + 0.6f * k, _spark, 3.5f);
            }
        }

        /// <summary>一路链式爬火：自落点朝 dir 方向沿地皮一节节推进，端头带小舌。</summary>
        private void CrawlRunner(PxPainter p, float t, float cx, int seed, float dir, float age, int salt)
        {
            if (age < 0f || age > 1.10f) return;
            float grow = PxMath.OutQuad(PxMath.Seg(age, 0f, 0.55f));
            float len = (dir > 0f ? 22f : 14f) * grow;
            if (len < 2f) return;
            float k = PxMath.Clamp(1f - (age - 0.55f) / 0.50f);
            float tx = Math.Min(116f, cx + dir * len);
            // 沿地面的细亮火线
            p.Line(cx, -0.5f, tx, -0.5f, _hot[3], 0.65f * k);
            p.Line(cx, -1.2f, tx, -1.2f, _hot[4], 0.40f * k);
            // 端头小舌
            float hh = (4f + 4f * PxStick.H(seed, salt, 5)) * k;
            if (hh > 1.6f)
                PxFlameBrush.Tongue(p, tx, -0.5f, hh, 1.7f, dir * 0.35f, salt, t, _hot, 0.4f);
        }

        /// <summary>画一层骨架（heat 定色：灰 → 暗红 → 橙 → 白热）。</summary>
        private void DrawFigureLayer(PxPainter p, float uu, float alpha, float h, float shx, float shy)
        {
            PxStick.Figure pose = PxStick.SamplePose(uu, PoseKeys);
            pose.Hx += shx;
            pose.Hy += shy;
            uint body = HeatColor(_hot, h);
            uint core = h > 0.45f ? (h > 0.82f ? _hot[0] : _hot[1]) : 0u;
            PxStick.DrawFigure(p, pose, body, core, alpha, 2);
            if (h > 0.50f)
                p.Glow(pose.Hx, pose.Hy - 6f * pose.Scale, 12f * pose.Scale, _hot[2], 0.20f * alpha);
        }
    }
}
