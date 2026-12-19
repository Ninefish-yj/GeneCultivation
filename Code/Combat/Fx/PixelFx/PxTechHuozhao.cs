using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 焚天火沼·Ember Mire（px-tech-huozhao）：WorldBox 单位逐帧动作重做。
    /// 动作母题：重重一脚踩裂地面，裂缝里涌出一片火沼。
    /// 关键姿态链：立身（预备）→ 提膝高抬、后仰张臂平衡（蓄势 squash）→ 重脚跺下（发力 stretch：
    /// 腿蹬直、身体前压）→ 着地定格（Impact 白闪 + 震屏 + 贴地冲击环 + 火星碎石）→ 收腿回稳，
    /// 火沼翻卷呼吸、外缘低舌快舔，塌冷余烬消散（余韵）。
    /// 184×104、原点 (92,86)、时长 2.5s、30fps、贴地单发。
    /// </summary>
    public sealed class PxTechHuozhao : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta("px-tech-huozhao", "焚天火沼·Ember Mire",
            184, 104, 92, 86, 2.5f, 30, "ground");

        private const float Dur = 2.5f;
        private const float Charge = 0.25f;   // 提膝蓄势
        private const float Stomp = 0.50f;    // 跺下撞击
        private const float Spread = 0.45f;   // 火沼铺开
        private const float Fall = 1.90f;     // 塌冷起
        private const float Gone = 2.50f;
        private const float Rx = 48f;
        private const float Ry = 20f;
        private const float Sy = 0.38f;

        private struct Tongue
        {
            public float A, X, Y, H, W, Phase;
            public int Seed;
            public int Tier;   // 0 里层高舌 / 1 过渡亮纹 / 2 外缘低舌
        }

        private struct Ember
        {
            public float X0, Y0, Vx, Vy, B0, Life;
        }

        // WorldBox 单位骨架关键姿态：u, hx, hy, lean, aL1, aL2, aR1, aR2, lL1, lL2, lR1, lR2, scale
        private static readonly float[] PoseKeys =
        {
            0.000f,  0f, -16f,  0f, -16f,  0f,  16f,  0f, -12f,  0f, 12f,  0f, 1.00f, // 立身
            0.070f,  0f, -16f, -4f, -30f,  0f,  30f,  0f, -12f,  0f, 82f, 55f, 0.94f, // 提膝起步
            0.150f,  0f, -16f,-10f, -60f, -8f,  60f,  8f, -14f,  4f, 88f, 50f, 0.90f, // 抬腿到顶后仰
            0.210f,  2f, -16f, 10f, -55f,  0f,  50f, 16f, -20f,  6f, 20f,  0f, 1.08f, // 跺下发力
            0.270f,  0f, -16f,  6f, -70f,  6f,  70f,  6f, -24f,  8f, 24f, -8f, 1.02f, // 着地定格
            0.500f,  0f, -16f,  2f, -24f,  0f,  24f,  0f, -14f,  4f, 14f, -4f, 0.98f, // 收腿回稳
            1.000f,  0f, -16f,  0f, -16f,  0f,  16f,  0f, -12f,  0f, 12f,  0f, 1.00f,
        };

        private static readonly float[] HeatKeys =
        {
            0.000f, 0.10f, 0.150f, 0.30f, 0.210f, 1.00f, 0.270f, 0.80f,
            0.500f, 0.25f, 1.000f, 0.06f
        };

        private static readonly float[] AlphaKeys =
        {
            0.000f, 0.85f, 0.270f, 0.95f, 0.800f, 0.55f, 0.950f, 0.22f, 1.000f, 0.07f
        };

        private readonly uint[] _hot;
        private readonly uint[] _spark;
        private readonly uint _soot, _charCol, _emberCol;
        private readonly List<Tongue> _tongues = new List<Tongue>();
        private readonly List<Ember> _embers = new List<Ember>();
        private readonly int _seed;
        private float _t;

        public PxTechHuozhao(uint[] palette = null, int seed = 7)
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
            _spark = new[]
            {
                PxColor.Hex("#FFF3A6"), PxColor.Hex("#FFE26B"),
                PxColor.Hex("#FF8A2A"), PxColor.Hex("#F2561D")
            };
            _seed = seed * 19 + 7;

            var r = new PxMath.Rng(seed * 19 + 7);

            // 里层：池心 4 簇高舌，慢呼吸
            for (int i = 0; i < 4; i++)
            {
                float a = (i / 4f) * PxMath.TAU + r.Range(-0.4f, 0.4f);
                float q = r.Range(0.15f, 0.45f);
                _tongues.Add(new Tongue
                {
                    A = a,
                    X = (float)Math.Cos(a) * Rx * q,
                    Y = (float)Math.Sin(a) * Ry * Sy * r.Range(0.3f, 1f),
                    H = r.Range(14f, 20f),
                    W = r.Range(2.8f, 3.8f),
                    Phase = r.Range(0f, PxMath.TAU),
                    Seed = r.Int(0, 90000),
                    Tier = 0
                });
            }
            // 过渡层：中层翻卷亮纹短舌
            for (int i = 0; i < 8; i++)
            {
                float a = (i / 8f) * PxMath.TAU + r.Range(-0.2f, 0.2f);
                float q = r.Range(0.55f, 0.75f);
                _tongues.Add(new Tongue
                {
                    A = a,
                    X = (float)Math.Cos(a) * Rx * q,
                    Y = (float)Math.Sin(a) * Ry * Sy,
                    H = r.Range(5f, 8f),
                    W = r.Range(2.2f, 2.8f),
                    Phase = r.Range(0f, PxMath.TAU),
                    Seed = r.Int(0, 90000),
                    Tier = 1
                });
            }
            // 外层：池缘一圈低舌，快速舔动
            for (int i = 0; i < 16; i++)
            {
                float a = (i / 16f) * PxMath.TAU + r.Range(-0.14f, 0.14f);
                float q = r.Range(0.85f, 1f);
                _tongues.Add(new Tongue
                {
                    A = a,
                    X = (float)Math.Cos(a) * Rx * q,
                    Y = (float)Math.Sin(a) * Ry * Sy,
                    H = r.Range(4f, 7f),
                    W = r.Range(2.0f, 2.8f),
                    Phase = r.Range(0f, PxMath.TAU),
                    Seed = r.Int(0, 90000),
                    Tier = 2
                });
            }

            for (int i = 0; i < 10; i++)
            {
                var rr = new PxMath.Rng(seed * 29 + i * 5);
                _embers.Add(new Ember
                {
                    X0 = rr.Range(-16f, 16f),
                    Y0 = -rr.Range(0f, 3f),
                    Vx = rr.Range(-12f, 12f),
                    Vy = -rr.Range(20f, 44f),
                    B0 = Charge + 0.25f + 1.3f * (i / 9f),
                    Life = rr.Range(0.45f, 0.85f)
                });
            }
        }

        private static float Active(float t)
        {
            if (t < Charge) return 0f;
            float open = PxMath.OutCubic(PxMath.Clamp((t - Charge) / Spread));
            float fade = 1f - PxMath.Smooth(Fall, Gone, t);
            return open * fade;
        }

        public void Update(float dt) { _t += dt; }

        private static uint HeatColor(uint[] hot, float heat)
        {
            if (heat < 0.30f) return PxColor.Mix(hot[6], hot[5], heat / 0.30f);
            if (heat < 0.60f) return PxColor.Mix(hot[5], hot[4], (heat - 0.30f) / 0.30f);
            if (heat < 0.86f) return PxColor.Mix(hot[4], hot[2], (heat - 0.60f) / 0.26f);
            return PxColor.Mix(hot[2], hot[0], (heat - 0.86f) / 0.14f);
        }

        // ======================= 背层：焦土池底、放射裂缝、后半圈低舌 =======================

        public void DrawBack(PxPainter p)
        {
            float t = _t;
            if (t < Charge)
            {
                float k = t / Charge;
                // 首帧即有一层暗红底光 + 弱火星，不留空帧
                p.Glow(0f, -2f, 10f, _hot[4], 0.12f + 0.18f * k);
                p.Dot(0f, -1f, _hot[3], 0.4f);
                if (k > 0.25f)
                    PxCharBrush.Cracks(p, 0f, 0f, Rx * 0.7f, Ry * Sy, 91, _emberCol, 5, 0.35f * k);
                return;
            }
            float active = Active(t);
            if (active <= 0.01f) return;

            // 瓣状池底：几摊错位炭斑叠成不规则池子，明暗斑交错
            PxCharBrush.Patch(p, -6f, 1f, Rx * 0.72f, Ry * Sy * 1.5f, 313,
                _soot, _charCol, _emberCol, 0.7f * active);
            PxCharBrush.Patch(p, 8f, -1f, Rx * 0.62f, Ry * Sy * 1.3f, 419,
                _soot, _charCol, _emberCol, 0.6f * active);

            // 放射裂缝：池心向外 5 条不规则裂纹，缝里透亮暗红
            PxCharBrush.Cracks(p, 0f, 0f, Rx * 0.92f, Ry * Sy, 91, _hot[4], 5, 0.85f * active);
            PxCharBrush.Cracks(p, 4f, 1f, Rx * 0.6f, Ry * Sy, 137, _hot[4], 3, 0.7f * active);

            foreach (var s in _tongues)
            {
                if (s.Tier != 2) continue;
                if (Math.Sin(s.A) >= 0f) continue;
                DrawTongue(p, s, active);
            }
        }

        // ======================= 前层：WorldBox 单位 + 冲击定格 + 火沼 =======================

        public void Draw(PxPainter p)
        {
            float t = _t, u = t / Dur;
            float heat = PxStick.Key(u, PxStick.Ease.InOut, HeatKeys);
            float alpha = PxStick.Key(u, PxStick.Ease.InOut, AlphaKeys);

            PxStick.Shake(t, Stomp, 0.22f, 2.4f, _seed + 21, out float shx, out float shy);

            // 1) 跺下途中的姿态错位残影（3 道淡影）
            float sm = PxMath.Seg(u, 0.150f, 0.200f) * (1f - PxMath.Seg(u, 0.270f, 0.360f));
            if (sm > 0.01f)
                PxStick.Smear(p, u, 0.070f, 3, 0.50f, uu => DrawFigureLayer(p, uu, 0.9f * sm, heat * 0.85f + 0.12f, shx, shy));

            // 2) 主体骨架
            if (alpha > 0.01f) DrawFigureLayer(p, u, alpha, heat, shx, shy);

            // 3) 跺地冲击定格（白闪 + 贴地环 + 放射火星）
            PxStick.Impact(p, 4f + shx, -3f + shy, t, Stomp, 20f, 0.80f,
                _hot[0], _hot[2], _hot[1], _seed + 31, 9, 0.22f);
            DrawShockRing(p, t, shx, shy);
            PxStick.Sparks(p, 4f, -3f, t, Stomp + 0.04f, 0.60f, 22,
                -2.80f, -0.30f, 40f, 130f, 260f, _seed + 41, _spark, 1f, 1.3f, -1f);
            PxStick.Shards(p, 4f, -2f, t - Stomp, 8, -2.6f, -0.5f, 30f, 80f, 320f,
                _seed + 51, 1.8f, _charCol, _soot, 1f, 1f, -1f, 0.55f);

            // 4) 火沼：过渡亮纹、里层高舌、前半圈外缘低舌、烬屑
            if (t >= Charge)
            {
                float active = Active(t);
                if (active > 0.01f)
                {
                    // 沼面翻卷亮纹：里层慢转的斑 + 中层快碎火
                    for (int i = 0; i < 22; i++)
                    {
                        float a = (i / 22f) * PxMath.TAU + t * (i % 2 == 0 ? 0.5f : 1.6f);
                        float rr = Rx * (0.25f + 0.6f * PxMath.Rand(i, 9, 3));
                        float x = (float)Math.Cos(a) * rr;
                        float y = (float)Math.Sin(a) * Ry * Sy * 0.8f;
                        float h = 0.5f + 0.5f * PxMath.Noise(t * 6.1f + i, 7);
                        p.Dot(x, y, h > 0.6f ? _hot[4] : _hot[3], 0.55f * active * h);
                        if (h > 0.72f) p.Dot(x + 1f, y, _hot[2], 0.35f * active);
                    }

                    foreach (var s in _tongues)
                    {
                        if (s.Tier != 2) continue;
                        if (Math.Sin(s.A) < 0f) continue;
                        DrawTongue(p, s, active);
                    }
                    foreach (var s in _tongues)
                    {
                        if (s.Tier != 1) continue;
                        DrawTongue(p, s, active);
                    }
                    foreach (var s in _tongues)
                    {
                        if (s.Tier != 0) continue;
                        DrawTongue(p, s, active);
                    }
                    PxFireLib.FloorLight(p, 0f, -2f, Rx * 0.9f, Ry, _hot[3], 0.26f * active);
                }

                // 烬屑：从沼面蹦起，上浮后被风带偏
                foreach (var e in _embers)
                {
                    float age = t - e.B0;
                    if (age < 0f || age > e.Life) continue;
                    float k = 1f - age / e.Life;
                    float x, y;
                    PxEmberBrush.Fly(e.X0, e.Y0, e.Vx, e.Vy, age, 8f, -10f, out x, out y);
                    PxEmberBrush.Ember(p, x, y, k, 1f + 0.6f * k, _spark, 3f);
                }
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
                p.Glow(pose.Hx, pose.Hy - 6f * pose.Scale, 9f * pose.Scale, _hot[2], 0.20f * alpha);
        }

        /// <summary>跺地冲击环：贴地大环外扩 + 延迟残环。</summary>
        private void DrawShockRing(PxPainter p, float t, float shx, float shy)
        {
            float age = t - Stomp;
            if (age < 0f) return;
            float q = PxMath.Seg(age, 0f, 0.45f);
            if (q >= 1f) return;
            float e = PxMath.OutCubic(q);
            float rx = 10f + 44f * e;
            float ry = rx * 0.26f;
            float a = (float)Math.Pow(1f - q, 1.25f);
            uint c1 = q < 0.35f ? _hot[0] : q < 0.65f ? _hot[1] : _hot[3];
            PxStick.Ring(p, 4f + shx, -3f + shy, rx, ry, 3.5f - 2.2f * q, c1, a, 0f, 0f, 0);

            float q2 = PxMath.Seg(age - 0.06f, 0f, 0.45f);
            if (q2 > 0f && q2 < 1f)
            {
                float e2 = PxMath.OutCubic(q2);
                float rx2 = 10f + 44f * e2;
                PxStick.Ring(p, 4f + shx, -3f + shy, rx2, rx2 * 0.26f, 1.8f - 0.8f * q2, _hot[3],
                    0.55f * (float)Math.Pow(1f - q2, 1.4f), 0.18f, 0.08f, 0);
            }
        }

        /// <summary>
        /// 一簇沼火：里层慢呼吸涨收，过渡层中频翻卷，外缘快频抖动；起势快冒、末段随 active 收住。
        /// </summary>
        private void DrawTongue(PxPainter p, Tongue s, float active)
        {
            float rise = PxMath.OutBack(PxMath.Clamp((_t - Charge) / 0.12f), 2f);
            float beat = s.Tier == 0
                ? 0.78f + 0.22f * (float)Math.Sin(_t * (PxMath.TAU / 1.3f) + s.Phase)
                : s.Tier == 1
                    ? 0.72f + 0.28f * PxMath.Noise(_t * 5.5f + s.Phase, s.Seed)
                    : 0.70f + 0.30f * PxMath.Noise(_t * 9f + s.Phase, s.Seed);
            float h = s.H * rise * active * beat;
            if (h < 1.6f) return;
            PxFlameBrush.Tongue(p, s.X, s.Y, h, s.W, 0.15f, s.Seed, _t, _hot, s.Tier == 0 ? 1.5f : 1f);
        }
    }
}
