using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 心火燃血·Heartfire（px-tech-xinhuo）：Boon·自身增益。
    /// 现象：施法者躯干被一层不规则暗红雾包住，血一样的热流丝从躯干中段向外放射，
    /// lub 一拍整团外扩、流丝拉长、体表浮出亮红白热斑，dub 一拍收回暗红；顶上一缕极淡热浪在抖。
    /// 只画"人身上在烧"这一件事：不画心形、不画任何闭合轮廓、不做笼框与立柱。
    /// 112×100、原点 (56,88)、2.4s、30fps、贴地。
    /// </summary>
    public sealed class PxTechXinhuo : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta("px-tech-xinhuo", "心火燃血·Heartfire",
            112, 100, 56, 88, 2.4f, 30, "ground");

        private const float Duration = 2.4f;

        // 躯干：脚底原点往上 36px，中腰在 -18
        private const float TorsoTop = -40f;
        private const float TorsoMid = -18f;
        private const float TorsoW = 14f;     // 名义半宽（含外扩留白）

        // 体廓半宽表：脚底 0 → 头顶 -40，逐段给半宽，读出"一个人"而不是一团
        private static readonly float[][] Body =
        {
            new[] { 0f, 6.4f }, new[] { -2f, 6.8f }, new[] { -6f, 6.2f }, new[] { -10f, 5.6f },
            new[] { -14f, 5.6f }, new[] { -19f, 6.6f }, new[] { -24f, 9.0f }, new[] { -28f, 10.6f },
            new[] { -30f, 4.6f }, new[] { -32f, 4.4f }, new[] { -33.5f, 6.2f }, new[] { -38f, 6.2f },
            new[] { -40f, 3.4f }
        };

        /// <summary>给定高度取体廓半宽（线性插值）。</summary>
        private static float BodyHalf(float y)
        {
            if (y >= 0f) return Body[0][1];
            if (y <= TorsoTop) return Body[Body.Length - 1][1];
            for (int i = 1; i < Body.Length; i++)
            {
                if (y >= Body[i][0])
                {
                    float t = (y - Body[i][0]) / (Body[i - 1][0] - Body[i][0]);
                    return PxMath.Lerp(Body[i][1], Body[i - 1][1], t);
                }
            }
            return Body[Body.Length - 1][1];
        }

        // [拍点, 强度, 是否重拍(lub)]：lub 0.10/1.30，dub 0.30/1.50
        private static readonly float[][] Beats =
        {
            new[] { 0.10f, 1f, 1f }, new[] { 0.30f, 0.55f, 0f },
            new[] { 1.30f, 1f, 1f }, new[] { 1.50f, 0.55f, 0f }
        };

        private readonly uint[] _hot;
        private readonly uint[] _spark;
        private readonly float[][] _fil;
        private readonly float[][] _embers;
        private readonly float[][] _spots;
        private const int seedGround = 907;
        private float _t;

        public PxTechXinhuo() : this(null, 35) { }

        public PxTechXinhuo(uint[] palette = null, int seed = 7)
        {
            var pal = palette ?? new[]
            {
                PxColor.Hex("#160403"), PxColor.Hex("#3E0A06"), PxColor.Hex("#7A140C"),
                PxColor.Hex("#B02415"), PxColor.Hex("#D93A1E"), PxColor.Hex("#FF7A3A"),
                PxColor.Hex("#FFC79A"), PxColor.White
            };
            // hot-first：0 白热 → 末位近黑
            _hot = PxColor.HotFirst(PxColor.Fit(pal, 8));
            _spark = new[]
            {
                PxColor.Hex("#FFF3A6"), PxColor.Hex("#FFE26B"),
                PxColor.Hex("#FF8A2A"), PxColor.Hex("#F2561D")
            };

            var r = new PxMath.Rng(seed * 41 + 13);

            // 9 条热流丝：少数几条从体表贴着往外抽，先向上挑再往回收，像血被烧得翻出来
            _fil = new float[9][];
            float[] sides = { 1f, -1f, 1f, 1f, -1f, -1f, 1f, -1f, 1f };
            for (int i = 0; i < 9; i++)
            {
                float side = sides[i];
                float x0 = side * r.Range(4f, 9.5f);
                float y0 = TorsoMid + r.Range(-8f, 3f);
                float tilt = (30f + 26f * r.Next()) * (float)Math.PI / 180f;
                float ang = side > 0f ? tilt : (float)Math.PI - tilt;
                _fil[i] = new[]
                {
                    x0, y0, ang,
                    r.Range(4f, 8.5f),     // 基础长
                    r.Range(0.3f, 1f),     // 相位
                    r.Range(0.8f, 1.3f),   // 中段抬起的弧度
                    r.Range(0.5f, 1f)      // 这条丝自己的亮度权重
                };
            }

            // 5 颗烬屑：全程上飘，被风带偏
            _embers = new float[5][];
            for (int i = 0; i < 5; i++)
                _embers[i] = new[]
                {
                    r.Range(-9f, 9f), r.Range(0f, Duration),
                    r.Range(9f, 20f), r.Range(-4.5f, 4.5f)
                };

            // 4 处白热斑：重拍时在躯干表面浮出来
            _spots = new float[4][];
            for (int i = 0; i < 4; i++)
                _spots[i] = new[]
                {
                    r.Range(-8f, 8f), r.Range(-30f, -8f), r.Range(0.8f, 1.2f)
                };
        }

        public void Update(float dt)
        {
            _t += dt;
        }

        /// <summary>两拍搏动包络：up 重拍、light 轻拍、h 为当前最强重拍（快涨 0.055s 慢落 0.24s）。</summary>
        private void Beat(out float up, out float light, out float h)
        {
            up = 0f;
            light = 0f;
            h = 0f;
            foreach (var b in Beats)
            {
                float age = _t - b[0];
                if (age < 0f) continue;
                float env = age < 0.055f ? PxMath.Smooth(0f, 0.055f, age) : 1f - PxMath.Smooth(0.055f, 0.24f, age);
                env = Math.Max(0f, env) * b[1];
                if (b[2] > 0.5f) { up += env; h = Math.Max(h, env); }
                else light += env;
            }
            up = PxMath.Clamp(up);
            light = PxMath.Clamp(light);
            h = PxMath.Clamp(h);
        }

        public void DrawBack(PxPainter p)
        {
            float up, light, h;
            Beat(out up, out light, out h);

            // 体表外扩的暗红光：整团随拍鼓一下，不做环、不做轮廓
            float g = 0.055f + 0.075f * h + 0.03f * light;
            p.Glow(0f, TorsoMid, 19f + 5f * h, _hot[3], g);
            p.Glow(0f, TorsoMid + 4f, 12f + 3f * h, _hot[4], g * 0.9f);
        }

        public void Draw(PxPainter p)
        {
            float up, light, h;
            Beat(out up, out light, out h);

            // 脚底：一小摊贴地余烬，把"烧"钉在脚下（不铺大炭床）
            PxCharBrush.Patch(p, 0f, -1f, 7.5f, 1.6f, 313, _hot[7], _hot[7], _hot[5],
                0.10f + 0.16f * h);
            for (int i = 0; i < 7; i++)
            {
                float bx = -7f + 15f * PxMath.Rand(seedGround, i, 3);
                float by = -0.4f + 1.5f * PxMath.Rand(seedGround, i, 5);
                float k = (0.22f + 0.55f * PxMath.Noise(_t * 3.1f + i * 1.7f, 71 + i)) * (0.5f + 0.5f * h);
                PxEmberBrush.Ember(p, bx, by, k, 0.8f, _spark, 0f);
            }

            DrawMist(p, up, light, h);
            DrawLicks(p, up, light, h);
            DrawFilaments(p, up, light, h);
            DrawSpots(p, up, h);
            DrawCrest(p, h);
            DrawEmbers(p);
        }

        /// <summary>
        /// 躯干暗红雾：按到中轴的归一距离取密度，边界半径被角度噪声撕碎，
        /// 内部再乘一层随时间向上翻卷的噪声，所以永远是不规则的一团，不是圆也不是柱。
        /// </summary>
        private void DrawMist(PxPainter p, float up, float light, float h)
        {
            float swarm = 1f + 0.18f * up + 0.08f * light;   // lub 外扩 1.18×
            float heat = PxMath.Clamp(0.08f + 0.55f * up + 0.30f * h + 0.18f * light);

            int y0 = (int)Math.Floor(TorsoTop - 3f), y1 = 1;
            int x0 = -18, x1 = 18;

            for (int py = y0; py <= y1; py++)
            {
                float hw = BodyHalf(py) * swarm;
                if (hw < 1f) continue;
                for (int px = x0; px <= x1; px++)
                {
                    // 腿间 2px 缝：下摆读成两条腿，不是一根柱子
                    if (py > -13 && Math.Abs(px) < 1.5f) continue;
                    float u = px / hw;
                    if (Math.Abs(u) > 1.35f) continue;
                    // 体廓外面一层忽宽忽窄的毛边
                    float edge = 1f + 0.32f * (PxMath.Noise(py * 0.42f + _t * 1.1f, 907) - 0.5f) * 2f
                                    + 0.14f * (PxMath.Noise(px * 0.55f - _t * 1.9f, 331) - 0.5f) * 2f;
                    float rr = Math.Abs(u) / Math.Max(0.5f, edge);
                    if (rr > 1.02f) continue;

                    // 内部翻卷：噪声只做轻扰，主体要连成一片，读的是"人形的一团火"
                    float n1 = PxMath.Fbm(px * 0.26f, py * 0.26f - _t * 2.6f, 17, 3);
                    float n2 = PxMath.Noise2(px * 0.55f + _t * 1.4f, py * 0.42f - _t * 4.1f, 53);
                    float body = 1f - rr * rr;
                    // 两头压淡，最亮处留在胸腔
                    float capLo = PxMath.Clamp((py + 5f) / 6f);
                    float capHi = PxMath.Clamp((py - TorsoTop) / 6f);
                    float dens = body * (0.80f + 0.26f * n1) * (0.84f + 0.20f * n2)
                                 * (0.70f + 0.30f * Math.Min(capLo, capHi));
                    if (dens < 0.10f) continue;

                    // 中心偏橙、体侧偏红、最外一圈暗红；整体随拍再提亮
                    float bv = (1f - rr * 0.78f) * (0.58f + 0.42f * dens) + 0.22f * heat;
                    int idx = bv > 0.88f ? 1 : bv > 0.72f ? 2 : bv > 0.54f ? 3 : 4;
                    if (rr > 0.70f) idx += 1;
                    if (rr > 0.90f) idx += 1;
                    idx = Math.Max(0, Math.Min(_hot.Length - 1, idx));
                    float alpha = Math.Min(0.97f, 0.55f + 0.55f * dens);
                    p.Blend(px, py, _hot[idx], alpha);
                }
            }
        }

        /// <summary>体廓外缘舔上来的 7 簇小火：头顶、双肩、胸侧、腰侧、脚踝，随拍长高。</summary>
        private void DrawLicks(PxPainter p, float up, float light, float h)
        {
            float grow = 0.75f + 0.55f * up + 0.20f * light;
            float[][] at =
            {
                new[] { 0f, TorsoTop - 0.5f, -0.28f, 12.0f },    // 头顶主焰
                new[] { 2.8f, TorsoTop + 1.0f, 0.60f, 8.0f },
                new[] { -2.6f, TorsoTop + 1.2f, -0.60f, 7.4f },
                new[] { 5.4f, -33f, 0.45f, 9.0f },               // 头肩之间
                new[] { -5.2f, -33f, -0.45f, 8.6f },
                new[] { 8.8f, -27.5f, 0.60f, 13.0f },            // 双肩主焰
                new[] { -8.6f, -27.5f, -0.60f, 12.4f },
                new[] { 10.2f, -24f, 0.80f, 9.0f },              // 臂外
                new[] { -10.0f, -24f, -0.80f, 8.6f },
                new[] { 7.6f, -19f, 0.45f, 7.0f },               // 胸侧
                new[] { -7.4f, -19f, -0.45f, 6.6f },
                new[] { 4.9f, -7f, 0.26f, 5.2f },                // 腿侧
                new[] { -4.7f, -6f, -0.26f, 4.8f }
            };
            float growL = 0.80f + 0.45f * up + 0.16f * light;
            for (int i = 0; i < at.Length; i++)
            {
                var a = at[i];
                float flick = 0.85f + 0.30f * PxMath.Noise(_t * 6.7f + i * 2.3f, 611 + i);
                float hh = a[3] * growL * flick * (0.85f + 0.25f * h);
                float ww = 2.0f + 0.7f * PxMath.Rand(733, i, 5);
                PxFlameBrush.Tongue(p, a[0], a[1], hh, ww, a[2], 500 + i, _t, _hot,
                    0.6f + 0.6f * PxMath.Rand(733, i, 9));
            }
        }

        /// <summary>9 条短热流丝：从体表往外抽出、向上挑、末端收敛，随拍拉长变亮。</summary>
        private void DrawFilaments(PxPainter p, float up, float light, float h)
        {
            float grow = 1f + 0.55f * up + 0.20f * light;
            float heat = PxMath.Clamp(0.20f + 0.65f * up + 0.35f * light);

            for (int i = 0; i < _fil.Length; i++)
            {
                var f = _fil[i];
                float x0 = f[0], y0 = f[1];
                float w0 = f[6];
                float ang = f[2] + 0.14f * (float)Math.Sin(_t * 6.3f + f[4] * 6f);
                float len = f[3] * grow * (0.72f + 0.28f * w0);
                float bow = f[5];

                // 三段：贴体暗 → 中段向上挑（最亮）→ 末梢往下收，读的是"翻出来又凉下去"
                float xa = x0 + (float)Math.Cos(ang) * len * 0.34f;
                float ya = y0 - (float)Math.Sin(ang) * len * 0.34f * bow;
                float xb = xa + (float)Math.Cos(ang - 0.22f) * len * 0.34f;
                float yb = ya - (float)Math.Sin(ang - 0.22f) * len * 0.34f * bow;
                float xc = xb + (float)Math.Cos(ang + 0.24f) * len * 0.32f;
                float yc = yb + (float)Math.Sin(ang + 0.24f) * len * 0.20f;

                uint ca = _hot[2], cb = _hot[3], cc = _hot[4];
                if (heat > 0.70f) { ca = _hot[1]; cb = _hot[2]; }
                p.Line(x0, y0, xa, ya, ca, (0.60f + 0.30f * w0) * (0.60f + 0.40f * heat));
                p.Line(xa, ya, xb, yb, cb, (0.55f + 0.35f * w0) * (0.60f + 0.40f * heat));
                p.Line(xb, yb, xc, yc, cc, (0.35f + 0.30f * w0) * (0.55f + 0.45f * heat));
                if (heat > 0.45f) p.Glow(xb, yb, 2.1f, cb, 0.18f * heat * w0);
                if (i % 3 == 0)
                    PxFlameBrush.Tongue(p, xc, yc, 2.4f + 3.4f * heat, 1.1f + 0.5f * w0,
                        0.35f * (x0 > 0f ? 1f : -1f), 900 + i, _t, _hot, 0f);
            }
        }

        /// <summary>重拍时体表浮出的亮红/白热斑，只活一小会儿。</summary>
        private void DrawSpots(PxPainter p, float up, float h)
        {
            if (h <= 0.05f) return;
            for (int i = 0; i < _spots.Length; i++)
            {
                var s = _spots[i];
                float k = PxMath.Clamp((h - 0.05f) / 0.75f) * Math.Min(1f, s[2]);
                if (k <= 0.02f) continue;
                float x = s[0], y = s[1];
                p.Glow(x, y, 3.0f + 1.6f * k, _hot[3], 0.26f * k);
                p.Px(x, y, _hot[k > 0.62f ? 0 : 1]);
                if (k > 0.75f) p.Px(x + 1f, y, _hot[2]);
            }
        }

        /// <summary>顶端一缕极淡热浪：只有 1–2px 的抖动点，左右摆，不做蒸汽柱。</summary>
        private void DrawCrest(PxPainter p, float h)
        {
            float y = TorsoTop - 2f;
            float a = 0.26f + 0.22f * h;
            for (int i = -3; i <= 3; i++)
            {
                float wob = (float)Math.Sin(_t * 7.4f + i * 1.7f) * 0.9f;
                float yy = y - Math.Abs(i) * 0.7f + wob;
                float aa = a * (1f - Math.Abs(i) / 4.2f);
                if (aa <= 0.02f) continue;
                p.Blend(i * 1.5f + wob * 0.8f, yy, _hot[5], aa);
            }
        }

        private void DrawEmbers(PxPainter p)
        {
            for (int i = 0; i < _embers.Length; i++)
            {
                var e = _embers[i];
                float age = PxMath.Wrap(_t + e[1], Duration);
                float life = 1.5f;
                if (age > life) continue;
                float k = 1f - age / life;
                float x = e[0] + e[3] * age * 0.7f;
                float y = TorsoMid + 2f - e[2] * age;
                PxEmberBrush.Ember(p, x, y, k, 1f, _spark, e[3] * 0.5f);
            }
        }
    }
}