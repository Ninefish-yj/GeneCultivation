using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 焚风刃·Gust Lash（px-tech-fengren）：回旋风刃特效。
    /// 刃势母题：一记侧甩甩出回旋风刃沿上弧飞出 → 刃尖命中定格（白闪冲击帧 + 横向风丝 + 火星）
    /// → 风刃沿下弧绕回手侧 → 余韵消散。单位本身姿态由 ActorPosture 姿态控制器驱动，本特效只画风刃月牙、风丝、冲击环、火星等纯特效形状。
    /// 128×96、原点 (36,84)、1.0s、30fps、贴地。
    /// </summary>
    public sealed class PxTechFengren : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta("px-tech-fengren", "焚风刃·Gust Lash",
            128, 96, 36, 84, 1f, 30, "ground");

        private const float PrepEnd = 0.16f;
        private const float FlickEnd = 0.30f;
        private const float ImpactAt = 0.34f;
        private const float ReturnEnd = 0.64f;
        private const float TailEnd = 0.82f;

        // 挥刃枢轴（出手手侧，局部坐标）
        private const float Px = 4f, Py = -24f;

        private readonly uint[] _hot;
        private readonly uint[] _spark;
        private readonly int _seed;
        private float _t;

        public PxTechFengren(uint[] palette = null, int seed = 7)
        {
            var pal = palette ?? new[]
            {
                PxColor.White, PxColor.Hex("#FFE4C4"), PxColor.Hex("#FFA04A"),
                PxColor.Hex("#E85526"), PxColor.Hex("#B83218"), PxColor.Hex("#6E1610"),
                PxColor.Hex("#240A06")
            };
            _hot = PxColor.Fit(pal, 7);
            _spark = new[]
            {
                PxColor.Hex("#FFF3A6"), PxColor.Hex("#FFE26B"),
                PxColor.Hex("#FF8A2A"), PxColor.Hex("#F2561D")
            };
            _seed = seed * 37 + 11;
        }

        public void Update(float dt) { _t += dt; }

        public void DrawBack(PxPainter p)
        {
            // 背层留空：风刃全在前层表达
        }

        public void Draw(PxPainter p)
        {
            float t = _t;

            PxStick.Shake(t, ImpactAt, 0.22f, 2.4f, _seed + 21, out float shx, out float shy);

            // 1) 回旋风刃：上弧甩出 → 下弧绕回
            DrawBlade(p, t, shx, shy);

            // 2) 命中定格白闪（刃尖）
            PxStick.Impact(p, 26f + shx, -32f + shy, t, ImpactAt, 20f, 0.90f, _hot[0], _hot[2],
                _hot[1], _seed + 31, 9, 0.20f);

            // 3) 落点横向风丝 + 火星
            DrawHitStreaks(p, t, shx, shy);
            PxStick.Sparks(p, 26f, -32f, t, ImpactAt, 0.55f, 16, -2.40f, -0.60f, 30f, 90f, 150f,
                _seed + 41, _spark, 1f, 1.3f, 0f);

            // 4) 收尾残留烬点，不出现全空帧
            if (t > TailEnd - 0.08f)
                p.Dot(6f, -6f, _hot[3], 0.60f);
        }

        /// <summary>
        /// 回旋风刃：甩出段沿上弧（-2.00→-0.35 弧度）半径 7→26；
        /// 绕回段沿下弧（0.55→2.05 弧度）半径 24→7，逐段收淡。
        /// </summary>
        private void DrawBlade(PxPainter p, float t, float shx, float shy)
        {
            float cx = Px + shx, cy = Py + shy;

            // 甩出：上弧月牙，带 2 道拖影
            float outAge = t - PrepEnd;
            if (outAge >= 0f && outAge < 0.24f)
            {
                float q = PxMath.Seg(outAge, 0f, 0.16f);
                float r = 7f + 19f * PxMath.OutQuad(q);
                float a1 = -2.00f + 1.65f * q;
                float w = 5f * (0.35f + 0.65f * q);
                float a = 0.95f * (1f - PxMath.Seg(outAge, 0.18f, 0.24f));
                PxStick.Crescent(p, cx, cy, r, -2.00f, a1, w, 1f, _hot[0], _hot[2], _hot[4],
                    a, 2, 0.11f, 0.52f);
            }

            // 绕回：下弧月牙，半径收缩，逐段散掉
            float retAge = t - 0.40f;
            if (retAge >= 0f && retAge < 0.24f)
            {
                float q2 = PxMath.Seg(retAge, 0f, 0.20f);
                float r2 = 24f - 17f * PxMath.OutQuad(q2);
                float a0 = 0.55f;
                float a1 = 2.05f - 0.55f * q2;
                float a = 0.80f * (1f - PxMath.Seg(q2, 0.65f, 1f));
                PxStick.Crescent(p, cx, cy, r2, a0, a1, 4f * (1f - 0.4f * q2), 1f, _hot[1], _hot[3],
                    _hot[5], a, 1, 0.12f, 0.55f);
            }
        }

        /// <summary>落点横向风丝：向两侧短扇开，不做放射星爆。</summary>
        private void DrawHitStreaks(PxPainter p, float t, float shx, float shy)
        {
            float age = t - ImpactAt;
            if (age < 0f || age > 0.22f) return;
            float k = 1f - age / 0.22f;
            float hx = 26f + shx, hy = -32f + shy;
            int fan = (int)Math.Round(5f * k) + 1;
            for (int i = 0; i < fan; i++)
            {
                float a2 = (i - (fan - 1) * 0.5f) * 0.17f;
                float ln = 6f + 7f * k;
                p.Line(hx, hy, hx + ln * (float)Math.Cos(a2), hy + ln * (float)Math.Sin(a2),
                    i == fan / 2 ? _hot[0] : _hot[2], k);
            }
        }
    }
}
