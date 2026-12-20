using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 养火环·Kindling Ward（px-tech-yanghuo）：纯特效形状层。
    /// 三拍呼吸涨缩的脚下火簇、呼气贴地暖环、呼气拍上窜火星、贴地炭烬床与余温光；
    /// 单位本身姿态由 ActorPosture 姿态控制器驱动，本层不再绘制自绘单位剪影。
    /// 128×128、原点 (64,112)、3.0s、30fps、贴地。
    /// </summary>
    public sealed class PxTechYanghuo : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta("px-tech-yanghuo", "养火环·Kindling Ward",
            128, 128, 64, 112, 3f, 30, "ground");

        private const float Dur = 3f;

        // 三轮呼吸的吸气起点（秒）：吸气 0.28 → 呼气 0.30 → 歇 0.30
        private static readonly float[] BreathT0 = { 0.10f, 0.95f, 1.80f };
        private const float Inhale = 0.28f, ExhRise = 0.10f, ExhHold = 0.12f, ExhFall = 0.30f;

        private readonly uint[] _hot;
        private readonly uint[] _spark;
        private readonly uint _soot, _char, _ember;
        private readonly int _seed;
        private float _t;

        public PxTechYanghuo(uint[] palette = null, int seed = 7)
        {
            var pal = palette ?? new[]
            {
                PxColor.Hex("#FFF4E6"), PxColor.Hex("#FBE0B8"), PxColor.Hex("#F2A95C"),
                PxColor.Hex("#D97A33"), PxColor.Hex("#9A4A1E"), PxColor.Hex("#5C2A12"),
                PxColor.Hex("#2A140C")
            };
            _hot = PxColor.Fit(pal, 7);
            _soot = PxColor.Hex("#3A241C");
            _char = PxColor.Hex("#190C07");
            _ember = PxColor.Hex("#C2531F");
            _spark = new[]
            {
                PxColor.Hex("#FFF3A6"), PxColor.Hex("#FFE26B"),
                PxColor.Hex("#FF9A3A"), PxColor.Hex("#E06A22")
            };
            _seed = seed * 29 + 5;
        }

        public void Update(float dt) { _t += dt; }

        /// <summary>当前呼气涨缩包络（三拍取最大）：0 收缩 → 1 涨满。</summary>
        private float Beat()
        {
            float b = 0f;
            foreach (float t0 in BreathT0)
            {
                b = Math.Max(b, PxStick.Pulse(_t, t0 + Inhale, ExhRise, ExhHold, ExhFall));
            }
            return b;
        }

        /// <summary>全局淡出：末 ~10% 收到接近空。</summary>
        private float FadeK()
        {
            return 1f - PxMath.Seg(_t, 0.88f, Dur);
        }

        // ======================= 背层：炭烬床与贴地余温 =======================

        public void DrawBack(PxPainter p)
        {
            float b = Beat();
            float k = FadeK();
            PxCharBrush.Patch(p, 0f, 0.5f, 15f + 3f * b, 2.2f, _seed + 3, _soot, _char, _ember,
                0.10f + 0.28f * b);
            PxFireLib.FloorLight(p, 0f, -1f, 24f + 4f * b, 6.5f, _ember, (0.16f + 0.12f * b) * k);
        }

        // ======================= 前层：火簇 + 呼吸环 + 火星 =======================

        public void Draw(PxPainter p)
        {
            float t = _t;
            float b = Beat();
            float k = FadeK();
            if (k <= 0.01f) return;

            // 1) 脚下火簇：随呼气一拍涨缩，吸气时缩到几乎只剩暗核
            DrawFireCluster(p, t, b, k);

            // 2) 呼吸贴地环：每拍呼气胀出一圈淡暖环
            DrawBreathRing(p, t, b, k);

            // 3) 呼气拍火星上窜
            foreach (float t0 in BreathT0)
            {
                PxStick.Sparks(p, 0f, -2f, t, t0 + Inhale + 0.04f, 0.55f, 7,
                    -2.60f, -0.55f, 30f, 92f, 150f, _seed + 11, _spark, 1f, 1.3f, -1f);
            }
        }

        /// <summary>脚下五簇矮火舌：高度/宽度跟呼吸拍。</summary>
        private void DrawFireCluster(PxPainter p, float t, float b, float k)
        {
            float[] off = { -10f, -5f, 0f, 5f, 10f };
            float[] vh = { 0.78f, 0.95f, 1.10f, 0.95f, 0.78f };
            for (int i = 0; i < off.Length; i++)
            {
                float h = (4.5f + 7.5f * b) * vh[i];
                if (h < 1.8f) continue;
                float lean = off[i] * 0.012f + PxStick.HS(_seed, i, 3) * 0.10f;
                PxFlameBrush.Tongue(p, off[i], 0.5f, h, 2.1f + 1.4f * b, lean, _seed + 100 + i, t, _hot, 1f);
            }
            // 中央暗热核：吸气时只余一点暗红
            p.Glow(0f, -2f, 8f + 4f * b, _hot[3], (0.10f + 0.16f * b) * k);
            if (b > 0.55f) p.Dot(0f, -2f, _hot[1], 0.55f * b * k);
        }

        /// <summary>呼气拍贴地暖环：胀出一圈后收没，左右两轮错位。</summary>
        private void DrawBreathRing(PxPainter p, float t, float b, float k)
        {
            if (b <= 0.02f) return;
            float rx = 13f + 7f * b;
            PxStick.Ring(p, 0f, -1f, rx, rx * 0.30f, 1.4f, _hot[3], 0.55f * b * k, 0.22f, t * 0.8f, 0);
            PxStick.Ring(p, 0f, -1f, rx + 4f, (rx + 4f) * 0.30f, 1f, _hot[4], 0.30f * b * k, 0f, 0f, 0);
        }
    }
}
