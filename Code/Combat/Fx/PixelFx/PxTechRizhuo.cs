using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 日灼·Sun Scorch（px-tech-rizhuo）：WorldBox 单位逐帧动作重做。
    /// 动作母题：双手上举蓄一团光，随后下压，一道光柱从顶直压下来。
    /// 关键姿态链：立身（预备）→ 双手上举过头托光、仰身蓄势 → 猛然下压（发力 stretch：双臂压落身前、
    /// 身体前压）→ 落点撞击定格（Impact 白闪 + 震屏 + 贴地环扫 + 溅火星 + 暖灰烟）→ 光柱收回高处，
    /// 落点留炭痕余烬（余韵）。光柱竖直，不画斜劈、不做横扫弧。
    /// 120×140、原点 (60,118)、1.2s、30fps、贴地单发。
    /// </summary>
    public sealed class PxTechRizhuo : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-rizhuo", "日灼·Sun Scorch", 120, 140, 60, 118, 1.2f, 30, "ground");

        private const float Dur = 1.20f;
        private const float Charge = 0.18f;   // 空中聚亮点
        private const float Land = 0.50f;     // 光柱压到落点
        private const float FlashEnd = 0.72f; // 落点发白冒烟
        private const float RecedeEnd = 1.00f;
        private const float Gone = 1.20f;

        private const float Sy = -104f;       // 空中亮点高度（局部 y，向上为负）
        private const float Gy = 0f;

        private struct Puff
        {
            public float X0, B0, Life, Seed;
        }

        // WorldBox 单位骨架关键姿态：u, hx, hy, lean, aL1, aL2, aR1, aR2, lL1, lL2, lR1, lR2, scale
        private static readonly float[] PoseKeys =
        {
            0.000f,  0f, -16f,  0f, -16f,  0f,  16f,  0f, -12f,  0f, 12f,  0f, 1.00f, // 立身
            0.070f,  0f, -16f, -2f, -70f,  0f,  70f,  0f, -12f,  0f, 12f,  0f, 0.98f, // 双手上举起步
            0.150f,  0f, -16f, -6f, -165f,-8f, 165f,  8f, -14f,  4f, 14f, -4f, 0.96f, // 托光仰身
            0.260f,  0f, -16f, 10f, -30f,  0f,  30f, 20f, -18f,  6f, 18f, -6f, 0.92f, // 下压收势
            0.340f,  0f, -16f,  8f, -20f,  6f,  24f, 22f, -20f,  6f, 20f, -6f, 1.05f, // 下压定格
            0.550f,  0f, -16f,  2f, -20f,  0f,  20f,  0f, -13f,  3f, 13f, -3f, 0.98f, // 回稳
            1.000f,  0f, -16f,  0f, -16f,  0f,  16f,  0f, -12f,  0f, 12f,  0f, 1.00f,
        };

        private static readonly float[] HeatKeys =
        {
            0.000f, 0.10f, 0.150f, 0.45f, 0.260f, 1.00f, 0.340f, 0.85f,
            0.550f, 0.25f, 1.000f, 0.06f
        };

        private static readonly float[] AlphaKeys =
        {
            0.000f, 0.85f, 0.340f, 0.95f, 0.800f, 0.55f, 0.950f, 0.22f, 1.000f, 0.07f
        };

        private readonly uint[] _hot;
        private readonly uint[] _spark;
        private readonly uint _soot, _char, _ember, _smoke;
        private readonly Puff[] _puffs;
        private readonly float[] _sparkDx;
        private readonly int _seed;
        private float _t;

        public PxTechRizhuo(uint[] palette = null, int seed = 7)
        {
            var pal = palette ?? new[]
            {
                PxColor.Hex("#FFFFFF"), PxColor.Hex("#FFFBE0"), PxColor.Hex("#FFE8A0"),
                PxColor.Hex("#FFC070"), PxColor.Hex("#FF8A38"), PxColor.Hex("#C04010"),
                PxColor.Hex("#3A0F06")
            };
            _hot = PxColor.Fit(pal, 7);
            _spark = new[]
            {
                PxColor.Hex("#FFFFFF"), PxColor.Hex("#FFECC0"),
                PxColor.Hex("#FFC070"), PxColor.Hex("#E06A18")
            };
            _soot = PxColor.Hex("#3E2118");
            _char = PxColor.Hex("#1E0D06");
            _ember = PxColor.Hex("#B03A10");
            _smoke = PxColor.Hex("#6B5A50");

            var r = new PxMath.Rng(seed * 17 + 3);

            // 落点翻起的烟团：错开起手，往上飘
            _puffs = new Puff[4];
            for (int i = 0; i < _puffs.Length; i++)
            {
                _puffs[i] = new Puff
                {
                    X0 = r.Range(-3.5f, 3.5f),
                    B0 = Land + 0.03f + 0.07f * i,
                    Life = r.Range(0.55f, 0.85f),
                    Seed = r.Int(0, 9000)
                };
            }

            // 命中溅出的火星：沿地皮两侧散
            _sparkDx = new float[6];
            for (int i = 0; i < _sparkDx.Length; i++)
                _sparkDx[i] = (i - 2.5f) * r.Range(3.5f, 5.5f);

            _seed = seed * 17 + 3;
        }

        /// <summary>光柱下端当前高度：下压 → 贴地 → 收回高处。</summary>
        private float BeamBottom()
        {
            if (_t < Charge) return Sy;
            if (_t < Land)
            {
                float u = PxMath.Clamp((_t - Charge) / (Land - Charge));
                return Sy + (Gy - Sy) * PxMath.OutQuad(u);
            }
            if (_t < FlashEnd) return Gy;
            if (_t < RecedeEnd)
            {
                float u = PxMath.Clamp((_t - FlashEnd) / (RecedeEnd - FlashEnd));
                return Gy + (Sy - Gy) * PxMath.InQuad(u);
            }
            return Sy;
        }

        public void Update(float dt) { _t += dt; }

        private static uint HeatColor(uint[] hot, float heat)
        {
            if (heat < 0.30f) return PxColor.Mix(hot[6], hot[5], heat / 0.30f);
            if (heat < 0.60f) return PxColor.Mix(hot[5], hot[4], (heat - 0.30f) / 0.30f);
            if (heat < 0.86f) return PxColor.Mix(hot[4], hot[2], (heat - 0.60f) / 0.26f);
            return PxColor.Mix(hot[2], hot[0], (heat - 0.86f) / 0.14f);
        }

        // ======================= 背层：落点炭痕与地上暗影 =======================

        public void DrawBack(PxPainter p)
        {
            p.Ellipse(0f, 1f, 8f, 1.8f, _soot, 0.28f);

            if (_t > Land)
            {
                float age = _t - Land;
                float grow = PxMath.Clamp(age / 0.25f);
                float heat = PxMath.Clamp(1f - age / 0.70f);
                PxCharBrush.Patch(p, 0f, 0.5f, 6f + 4f * PxMath.OutQuad(grow), 2.1f, 913,
                    _soot, _char, _ember, heat);
            }
        }

        // ======================= 前层：WorldBox 单位 + 光柱 + 命中定格 + 余韵 =======================

        public void Draw(PxPainter p)
        {
            float t = _t, u = t / Dur;
            float heat = PxStick.Key(u, PxStick.Ease.InOut, HeatKeys);
            float alpha = PxStick.Key(u, PxStick.Ease.InOut, AlphaKeys);

            PxStick.Shake(t, Land, 0.16f, 2.0f, _seed + 21, out float shx, out float shy);

            // 1) 下压途中的姿态错位残影（3 道淡影）
            float sm = PxMath.Seg(u, 0.150f, 0.250f) * (1f - PxMath.Seg(u, 0.340f, 0.440f));
            if (sm > 0.01f)
                PxStick.Smear(p, u, 0.070f, 3, 0.50f, uu => DrawFigureLayer(p, uu, 0.9f * sm, heat * 0.85f + 0.12f, shx, shy));

            // 2) 主体骨架
            if (alpha > 0.01f) DrawFigureLayer(p, u, alpha, heat, shx, shy);

            // 3) 蓄光亮点（起手聚光）与竖直光柱
            DrawOrbAndBeam(p, t, shx, shy);

            // 4) 落点命中定格白闪 + 贴地环扫 + 溅出火星
            PxStick.Impact(p, shx, 0f + shy, t, Land, 14f, 0.80f,
                _hot[0], _hot[2], _hot[1], _seed + 31, 9, 0.20f);
            DrawGroundRing(p, t, shx, shy);

            if (t >= Land - 0.02f && t < FlashEnd + 0.06f)
            {
                float age = t - Land;
                float k = PxMath.Clamp(1f - age / 0.22f);
                p.Glow(0f, 0.5f, 4f + 11f * PxMath.OutQuad(PxMath.Clamp(age / 0.10f)),
                    _hot[1], 0.55f * k);
                p.Dot(0f, 0.5f, _hot[0], k);
                for (int i = 0; i < _sparkDx.Length; i++)
                {
                    float sx = _sparkDx[i];
                    float vx = Math.Sign(sx) * (20f + 10f * PxMath.Rand(51, i, 3));
                    float lx, ly;
                    PxEmberBrush.Fly(sx * 0.2f, 0.5f, vx, -6f, Math.Max(0f, age - 0.02f), 0f, 16f,
                        out lx, out ly);
                    PxEmberBrush.Spark(p, lx, ly, vx, -6f, k, _spark);
                }
            }

            // 5) 烟团：落点翻起的暖灰烟，往上飘、左右摆，不发青
            for (int i = 0; i < _puffs.Length; i++)
            {
                Puff pf = _puffs[i];
                float age = t - pf.B0;
                if (age < 0f || age > pf.Life) continue;
                float k = 1f - age / pf.Life;
                float rise = 9f * age;
                float sway = 1.4f * (float)Math.Sin(age * 4.6f + pf.Seed);
                float px = pf.X0 + sway;
                float py = 1.5f - rise;
                float a = 0.30f * k;
                p.Blend(px, py, _smoke, a);
                p.Blend(px + 0.8f, py - 1.4f, _smoke, a * 0.7f);
                if (k > 0.45f) p.Blend(px - 0.8f, py - 2.4f, _smoke, a * 0.55f);
            }

            // 6) 余韵：落点几点暗红余烬，随时间暗下去
            if (t > FlashEnd)
            {
                float k = PxMath.Clamp(1f - (t - FlashEnd) / 0.40f);
                p.Dot(-3f, 0.5f, _ember, 0.50f * k);
                p.Dot(3.5f, 0.5f, _hot[5], 0.42f * k);
                p.Dot(1.5f, 1.2f, _ember, 0.35f * k);
            }
        }

        /// <summary>画一层骨架（heat 定色：灰 → 暗红 → 橙 → 白热）。</summary>
        private void DrawFigureLayer(PxPainter p, float u, float alpha, float heat, float shx, float shy)
        {
            PxStick.Figure pose = PxStick.SamplePose(u, PoseKeys);
            pose.Hx += shx;
            pose.Hy += shy;
            uint body = HeatColor(_hot, heat);
            uint core = heat > 0.45f ? (heat > 0.82f ? _hot[0] : _hot[1]) : 0u;
            PxStick.DrawFigure(p, pose, body, core, alpha, 2);
            if (heat > 0.50f)
                p.Glow(pose.Hx, pose.Hy - 6f * pose.Scale, 8f * pose.Scale, _hot[2], 0.20f * alpha);
        }

        /// <summary>起手聚光亮点 + 竖直光柱：核心 1px 白热，两侧一圈暖光晕。</summary>
        private void DrawOrbAndBeam(PxPainter p, float t, float shx, float shy)
        {
            float yB = BeamBottom();
            bool beamAlive = t > Charge && t < RecedeEnd;

            // 起手：空中聚起白亮点，外圈由散到收
            if (t <= Charge + 0.04f)
            {
                float u = PxMath.Clamp(t / Charge);
                float rad = 7f - 4.5f * PxMath.InQuad(u);
                float k = 0.35f + 0.65f * u;
                p.Glow(shx, Sy, rad * 2.2f, _hot[3], 0.34f * k);
                p.Circle(shx, Sy, rad, _hot[4], 0.5f * k);
                p.Dot(shx, Sy, _hot[0], 0.95f * k);
            }

            if (beamAlive)
            {
                int yTop = (int)Math.Ceiling(Sy);
                int yBot = (int)Math.Floor(yB);
                for (int y = yTop; y <= yBot; y++)
                {
                    float u = (y - Sy) / (Gy - Sy);              // 0 高处 → 1 落点
                    uint core = u > 0.12f ? _hot[0] : _hot[1];
                    p.Px(shx, y, core);
                    // 两侧光晕只在峰值段铺，避免把光柱糊成宽柱
                    float haloK = 0.42f * (1f - 0.30f * u);
                    p.Dot(shx - 1f, y, _hot[3], haloK);
                    p.Dot(shx + 1f, y, _hot[3], haloK);
                    if (u < 0.25f) p.Dot(shx - 2f, y, _hot[4], 0.20f);
                    if (u < 0.25f) p.Dot(shx + 2f, y, _hot[4], 0.20f);
                }

                // 下压的端头：一颗亮芯压在最下端
                p.Glow(shx, yB, 4.5f, _hot[2], 0.40f);
                p.Dot(shx, yB, _hot[0], 0.95f);

                // 高处亮点的光始终托着光柱
                p.Glow(shx, Sy, 7f, _hot[1], 0.30f);
            }
            else if (t > RecedeEnd)
            {
                // 收尾：高处亮点暗下去，只剩落点余温
                float k = PxMath.Clamp(1f - (t - RecedeEnd) / 0.20f);
                p.Dot(shx, Sy, _hot[2], 0.4f * k);
            }
        }

        /// <summary>落点贴地环扫：两道椭圆环外扩消散。</summary>
        private void DrawGroundRing(PxPainter p, float t, float shx, float shy)
        {
            float age = t - Land;
            if (age < 0f) return;
            float q = PxMath.Seg(age, 0f, 0.30f);
            if (q >= 1f) return;
            float e = PxMath.OutCubic(q);
            float rx = 3f + 13f * e;
            float ry = rx * 0.32f;
            float a = (float)Math.Pow(1f - q, 1.3f);
            p.Ellipse(shx, 0.5f + shy, rx, ry, _hot[2], 0.50f * a);
            p.Ellipse(shx, 0.5f + shy, rx * 0.6f, ry * 0.6f, _hot[4], 0.28f * a);
        }
    }
}
