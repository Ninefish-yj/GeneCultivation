using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 血沸·Blood Boil（px-tech-xuefei）：Boon·自身增益·二阶 · WorldBox 单位逐帧动作重做。
    /// 动作母题：血泡鼓胀破裂——血泡鼓胀到极限 → 猛然破裂四溅。
    /// 关键姿态链：立身微僵（起手）→ 胸腹血泡逐处渗出、身体被泡顶得微后仰（鼓胀）
    /// → 泡胀到极限定格（蓄力顶点）→ 猛然破裂：白闪冲击帧 + 碎片血滴四溅 + 震屏（hold 2~4 帧）
    /// → 泡破身体回缩回稳、红点残留（缓冲回弹）→ 红雾热气上飘、烬屑散去（余韵淡出）。
    /// 112×100、原点 (56,88)、2.0s、30fps、贴地。
    /// </summary>
    public sealed class PxTechXuefei : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta("px-tech-xuefei", "血沸·Blood Boil",
            112, 100, 56, 88, 2.0f, 30, "ground");

        private const float Rise = 0.16f;
        private const float Burst = 1.12f;
        private const float Gone = 2.00f;

        private struct Boil
        {
            public float X, Y, R, T0, Ph;
        }

        private readonly uint[] _hot;
        private readonly uint[] _spark;
        private readonly uint _soot;
        private readonly Boil[] _boils;
        private readonly int _seed;
        private float _t;

        // WorldBox 单位骨架关键姿态：u, hx, hy, lean, aL1, aL2, aR1, aR2, lL1, lL2, lR1, lR2, scale
        private static readonly float[] PoseKeys =
        {
            0.000f, 0f, -15f,  2f, -20f,  -6f,  20f,   6f, -10f, 10f, 10f, -10f, 0.98f, // 起手微僵
            0.080f, 0f, -15f,  4f, -30f, -12f,  30f,  12f, -10f, 10f, 10f, -10f, 1.00f, // 渗出
            0.300f, 0f, -15f, -6f, -44f, -22f,  44f,  22f, -12f, 12f, 12f, -12f, 1.05f, // 鼓胀中
            0.500f, 0f, -15f, -8f, -50f, -26f,  50f,  26f, -12f, 12f, 12f, -12f, 1.08f, // 泡胀极限
            0.560f, 0f, -14f,  2f, -62f, -18f,  62f, -18f, -16f, 16f, 16f, -16f, 0.96f, // 破裂瞬间
            0.660f, 0f, -15f,  2f, -26f,  -8f,  26f,   8f, -10f, 10f, 10f, -10f, 0.98f, // 回稳
            0.820f, 0f, -15f,  3f, -22f,  -6f,  22f,   6f, -10f, 10f, 10f, -10f, 0.98f, // 余韵垂手
            1.000f, 0f, -15f,  3f, -22f,  -6f,  22f,   6f, -10f, 10f, 10f, -10f, 0.96f,
        };

        // 体温（0 灰 → 1 白热）
        private static readonly float[] HeatKeys =
        {
            0.000f, 0.08f, 0.080f, 0.25f, 0.300f, 0.45f, 0.500f, 0.72f, 0.560f, 0.95f,
            0.660f, 0.35f, 0.820f, 0.12f, 1.000f, 0.02f
        };

        private static readonly float[] AlphaKeys =
        {
            0.000f, 0.25f, 0.080f, 0.80f, 0.500f, 1.00f, 0.660f, 0.85f,
            0.850f, 0.40f, 1.000f, 0.00f
        };

        public PxTechXuefei(uint[] palette = null, int seed = 7)
        {
            var pal = palette ?? new[]
            {
                PxColor.Hex("#FFE6E0"), PxColor.Hex("#FFB0A0"), PxColor.Hex("#FF6A5A"),
                PxColor.Hex("#E8301E"), PxColor.Hex("#A81A12"), PxColor.Hex("#6A0F0A"),
                PxColor.Hex("#2A0605")
            };
            _hot = PxColor.Fit(pal, 7);
            _spark = new[]
            {
                PxColor.Hex("#FFD8CE"), PxColor.Hex("#FF9A86"),
                PxColor.Hex("#F05030"), PxColor.Hex("#B02414")
            };
            _soot = PxColor.Hex("#3A1008");
            _seed = seed * 17 + 3;

            // 五处血泡：错开高度、左右不对称，不排成对称两点
            _boils = new Boil[5];
            for (int i = 0; i < _boils.Length; i++)
            {
                float x = i switch { 0 => -13.0f, 1 => 11.0f, 2 => -3.0f, 3 => 14.0f, _ => -14.5f };
                float y = i switch { 0 => -24f, 1 => -27f, 2 => -14f, 3 => -10f, _ => -5f };
                _boils[i] = new Boil
                {
                    X = x + (PxStick.HS(_seed, i, 1) * 1.2f),
                    Y = y + (PxStick.HS(_seed, i, 2) * 1.5f),
                    R = 2.5f + 0.9f * PxStick.H(_seed, i, 3),
                    T0 = 0.06f + i * 0.08f,
                    Ph = PxStick.H(_seed, i, 4) * PxMath.TAU
                };
            }
        }

        public void Update(float dt) { _t += dt; }

        /// <summary>整段包络：慢起手，后期血泡破掉、热气散去。</summary>
        private float Envelope()
        {
            float rise = PxMath.Smooth(0f, Rise, _t);
            float fade = 1f - PxMath.Smooth(Gone - 0.35f, Gone, _t);
            return rise * fade;
        }

        private static uint HeatColor(uint[] hot, float heat)
        {
            if (heat < 0.30f) return PxColor.Mix(hot[6], hot[5], heat / 0.30f);
            if (heat < 0.60f) return PxColor.Mix(hot[5], hot[4], (heat - 0.30f) / 0.30f);
            if (heat < 0.86f) return PxColor.Mix(hot[4], hot[2], (heat - 0.60f) / 0.26f);
            return PxColor.Mix(hot[2], hot[0], (heat - 0.86f) / 0.14f);
        }

        // ======================= 背层：贴地余温 =======================

        public void DrawBack(PxPainter p)
        {
            // 贴地一小片暗红余温，不铺大炭床
            PxCharBrush.Patch(p, 0f, -1f, 7.5f, 1.6f, 313, _soot, _soot, _hot[4],
                0.10f + 0.14f * Envelope());
        }

        // ======================= 前层：骨架 + 血泡 + 破裂四溅 =======================

        public void Draw(PxPainter p)
        {
            float t = _t, u = t / Gone;
            float env = Envelope();
            if (env <= 0.02f) return;

            float heat = PxStick.Key(u, PxStick.Ease.InOut, HeatKeys);
            float alpha = PxStick.Key(u, PxStick.Ease.InOut, AlphaKeys);

            // 破裂瞬间震屏 2.5px
            PxStick.Shake(t, Burst, 0.25f, 2.5f, _seed + 21, out float shx, out float shy);

            // 胸腹红雾（背在骨架后）
            DrawMist(p, t, env);

            // 姿态残影（smear）：破裂发力段留 2~3 个错位骨架淡影
            float sm = PxMath.Seg(u, 0.500f, 0.540f) * (1f - PxMath.Seg(u, 0.580f, 0.680f));
            if (sm > 0.01f)
                PxStick.Smear(p, u, 0.065f, 3, 0.50f,
                    uu => DrawFigureLayer(p, uu, 0.85f * sm, heat * 0.85f + 0.12f, shx, shy));

            // 主体骨架
            if (alpha > 0.01f) DrawFigureLayer(p, u, alpha, heat, shx, shy);

            // 血泡：逐处渗出、鼓胀，内亮外暗，抖动不规整
            DrawBoils(p, t, env);

            // 破裂瞬间：白闪冲击定格 + 碎片血滴四溅
            PxStick.Impact(p, shx, -18f + shy, t, Burst, 20f, 0.90f,
                PxColor.White, _hot[2], _hot[1], _seed + 31, 9, 0.22f);
            PxStick.Shards(p, shx, -18f + shy, t - Burst, 10, 0f, PxStick.Tau, 26f, 70f,
                200f, _seed + 41, 2.0f, _hot[3], _hot[5], 1f, 1f, 6f, 0.60f);
            PxStick.Sparks(p, shx, -18f + shy, t, Burst, 0.60f, 16, 0f, PxStick.Tau,
                34f, 100f, 220f, _seed + 51, _spark, 1f, 1.2f, 6f);

            // 泡破残留：暗红点 + 热气上飘 + 烬屑
            DrawResidue(p, t, env);
            DrawWisp(p, t, env);
            DrawEmbers(p, t);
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
                p.Glow(pose.Hx, pose.Hy - 6f * pose.Scale, 12f * pose.Scale, _hot[2], 0.20f * alpha);
        }

        /// <summary>胸腹一团软红雾：内密外疏，不做环、不勾轮廓。</summary>
        private void DrawMist(PxPainter p, float t, float env)
        {
            float mistK = env * (1f - PxMath.Smooth(Burst, 1.65f, t));
            if (mistK <= 0.02f) return;
            p.Glow(0f, -16f, 15f, _hot[4], 0.11f * mistK);
            const int N = 12;
            for (int i = 0; i < N; i++)
            {
                float a = PxStick.Tau * i / N + PxStick.HS(_seed, i, 11) * 0.25f;
                float rr = (0.78f + 0.28f * PxStick.H(_seed, i, 12));
                float wob = (float)Math.Sin(t * 3.3f + PxStick.H(_seed, i, 13) * PxStick.Tau) * 0.9f;
                float mx = (float)Math.Cos(a) * 20.5f * rr + wob;
                float my = -16f + (float)Math.Sin(a) * 15f * rr;
                p.Dot(mx, my, _hot[5], 0.45f * mistK);
            }
        }

        /// <summary>五处血泡：鼓胀成 4–7px 鼓包，内亮红、边缘暗，抖动不规整。</summary>
        private void DrawBoils(PxPainter p, float t, float env)
        {
            for (int i = 0; i < _boils.Length; i++)
            {
                var b = _boils[i];
                float swell = PxMath.Smooth(b.T0, b.T0 + 0.34f, t);
                float burst = PxMath.Smooth(Burst, 1.55f, t);
                float k = env * swell * (1f - 0.72f * burst);
                if (k <= 0.03f) continue;

                float wobX = 0.6f * (float)Math.Sin(t * 5.7f + b.Ph);
                float wobY = 0.5f * (float)Math.Cos(t * 4.9f + b.Ph);
                float bx = b.X + wobX;
                float by = b.Y + wobY;
                float rad = b.R * (0.68f + 0.32f * swell);

                // 暗边一圈鼓包轮廓点（断续、抖动，不连成体廓）
                for (int j = 0; j < 7; j++)
                {
                    float a = (j / 7f) * PxStick.Tau + b.Ph;
                    p.Dot(bx + (float)Math.Cos(a) * rad, by + (float)Math.Sin(a) * rad,
                        _hot[5], 0.70f * k);
                }
                p.Disc(bx, by, rad * 0.78f, _hot[4], 0.66f * k);
                p.Glow(bx, by, rad * 0.50f, _hot[3], 0.26f * k);
                if (k > 0.45f) p.Px(bx, by, _hot[2]);
                if (k > 0.75f) p.Px(bx + 1f, by - 1f, _hot[1]);
            }
        }

        /// <summary>泡破留下的暗红点，几缕红雾与热气上飘。</summary>
        private void DrawResidue(PxPainter p, float t, float env)
        {
            if (t <= Burst) return;
            float rest = (1f - PxMath.Smooth(Burst, 1.75f, t)) * env;
            if (rest <= 0.03f) return;
            for (int i = 0; i < _boils.Length; i++)
            {
                var b = _boils[i];
                p.Dot(b.X, b.Y, _hot[5], 0.6f * rest);
                p.Dot(b.X + 0.8f, b.Y - 0.6f, _hot[4], 0.4f * rest);
            }
        }

        /// <summary>三缕细热浪自胸腹上飘。</summary>
        private void DrawWisp(PxPainter p, float t, float env)
        {
            for (int i = 0; i < 3; i++)
            {
                float wx = -6f + i * 6f;
                PxBrushBlood.HeatWisp(p, wx, -10f, env * 0.8f, 400 + i, t, _spark, 0f);
            }
        }

        /// <summary>三颗错峰上飘烬屑。</summary>
        private void DrawEmbers(PxPainter p, float t)
        {
            for (int i = 0; i < 3; i++)
            {
                float t0 = 0.85f + i * 0.32f;
                float age = t - t0;
                if (age < 0f) continue;
                float k = PxMath.Clamp(1f - age / 0.55f);
                if (k <= 0.02f) continue;
                float x = -6f + 12f * PxStick.H(_seed, i, 17);
                float vx = (PxStick.H(_seed, i, 18) - 0.5f) * 6f;
                float vy = -(10f + 8f * PxStick.H(_seed, i, 19));
                PxEmberBrush.Fly(x, -4f, vx, vy, age, 2f, 10f, out float lx, out float ly);
                PxEmberBrush.Ember(p, lx, ly, k, 0.9f, _spark, 1f);
            }
        }
    }
}
