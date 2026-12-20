using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 血沸·Blood Boil（px-tech-xuefei）：Boon·自身增益·二阶 · 纯特效层。
    /// 母题：血泡鼓胀破裂——血泡鼓胀到极限 → 猛然破裂四溅。
    /// 保留特效：胸腹红雾、五处血泡、破裂白闪、碎片血滴与火星、暗红点残留、热气与烬屑。
    /// 单位本身姿态由 ActorPosture 姿态控制器直接驱动，本层不再自绘单位剪影。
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

        // ======================= 背层：贴地余温 =======================

        public void DrawBack(PxPainter p)
        {
            // 贴地一小片暗红余温，不铺大炭床
            PxCharBrush.Patch(p, 0f, -1f, 7.5f, 1.6f, 313, _soot, _soot, _hot[4],
                0.10f + 0.14f * Envelope());
        }

        // ======================= 前层：血泡 + 破裂四溅 =======================

        public void Draw(PxPainter p)
        {
            float t = _t;
            float env = Envelope();
            if (env <= 0.02f) return;

            // 破裂瞬间震屏 2.5px
            PxStick.Shake(t, Burst, 0.25f, 2.5f, _seed + 21, out float shx, out float shy);

            // 胸腹红雾
            DrawMist(p, t, env);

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
