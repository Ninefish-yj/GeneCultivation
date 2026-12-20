using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 灰生·Ash Born（px-tech-huisheng）：纯特效层。
    /// 母题保留：烧伤痂壳合拢收口，四周光点向中心汇聚，愈合回生。
    /// 保留特效：背层灰斑与向内收拢环、汇聚光粒、愈核脉动暖光、回升光点与余烬。
    /// 单位本身姿态由 ActorPosture 姿态控制器直接驱动，本层不再自绘单位剪影。
    /// 104×104、原点 (52,88)、2.2s、30fps、贴地自身。
    /// </summary>
    public sealed class PxTechHuisheng : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-huisheng", "灰生·Ash Born", 104, 104, 52, 88, 2.2f, 30, "ground");

        private const float Dur = 2.20f;
        private const float GatherAt = 0.28f;   // 光点开始汇向胸口
        private const float CloseAt = 0.92f;    // 痂壳合拢 / 定格冲击
        private const float HoldEnd = 1.42f;
        private const float GoneAt = 2.02f;

        private const float CX = 0f;
        private const float CY = -16f;

        private struct Grain
        {
            public float Ang, R0;
            public int Seed;
        }

        private readonly uint[] _hot;
        private readonly uint[] _spark;
        private readonly uint _char, _soot, _ember;
        private readonly Grain[] _grains;
        private readonly int _seed;
        private float _t;

        public PxTechHuisheng(uint[] palette = null, int seed = 7)
        {
            var pal = palette ?? new[]
            {
                PxColor.Hex("#FFFFFF"), PxColor.Hex("#FFF4D0"), PxColor.Hex("#FFD98A"),
                PxColor.Hex("#FFB04A"), PxColor.Hex("#F07418"), PxColor.Hex("#A83A0C"),
                PxColor.Hex("#320C05")
            };
            _hot = PxColor.Fit(pal, 7);
            _spark = new[]
            {
                PxColor.Hex("#FFFFFF"), PxColor.Hex("#FFE9A8"),
                PxColor.Hex("#FFB868"), PxColor.Hex("#D0641A")
            };
            _char = PxColor.Hex("#320C05");
            _soot = PxColor.Hex("#3A1E12");
            _ember = PxColor.Hex("#A83A0C");
            _seed = seed * 17 + 3;

            var r = new PxMath.Rng(_seed);
            // 汇心亮粒：八颗，沿各自角度从痂缘往胸口收
            _grains = new Grain[8];
            for (int i = 0; i < _grains.Length; i++)
            {
                _grains[i] = new Grain
                {
                    Ang = (i / 8f) * PxMath.TAU + r.Range(-0.25f, 0.25f),
                    R0 = 24f + 6f * r.Next(),
                    Seed = r.Int(0, 9000)
                };
            }
        }

        public void Update(float dt) { _t += dt; }

        // ======================= 背层：暗影、痂壳、内收环 =======================

        public void DrawBack(PxPainter p)
        {
            float close = PxMath.Smooth(GatherAt, CloseAt, _t);
            float dim = PxMath.Smooth(CloseAt, GoneAt, _t);
            float form = PxMath.Smooth(0f, 0.30f, _t);

            // 贴地暗影
            p.Ellipse(CX, 1f, 10f, 1.6f, _soot, 0.30f);

            // 痂壳：不规则焦黑椭圆，随合拢由大收小，末段转哑光暗痂
            float rx = 15f * (1f - 0.60f * close);
            float ry = 6f * (1f - 0.50f * close);
            PxCharBrush.Patch(p, CX, CY, rx, ry, _seed + 3, _soot, _char, _ember,
                0.10f + 0.20f * close);
            if (form > 0.1f)
                PxCharBrush.Cracks(p, CX, CY, rx * 0.8f, ry * 0.8f, _seed + 9, _ember, 5,
                    0.55f * form * (1f - dim));

            // 内收冲击波环：由外向胸口收拢（愈合收口，不外扩）
            DrawInwardRing(p, _t, close, dim);
        }

        /// <summary>收拢环：半径随 close 从 30 收到 8，两道延迟残环。</summary>
        private void DrawInwardRing(PxPainter p, float t, float close, float dim)
        {
            if (close <= 0.01f || dim >= 0.99f) return;
            float a = (1f - dim) * 0.85f;
            float rx = 30f * (1f - 0.72f * close);
            PxStick.Ring(p, CX, CY, rx, rx * 0.34f, 1.6f, _hot[3], 0.70f * a, 0.22f, t * 1.2f, 0);

            float close2 = PxMath.Seg(t - 0.07f, GatherAt, CloseAt);
            if (close2 > 0f && close2 < 1f)
            {
                float rx2 = 30f * (1f - 0.72f * close2);
                PxStick.Ring(p, CX, CY, rx2, rx2 * 0.34f, 1f, _hot[4],
                    0.40f * (1f - close2) * a, 0f, 0.06f, 0);
            }
        }

        // ======================= 前层：汇心光点、愈核、定格 =======================

        public void Draw(PxPainter p)
        {
            float t = _t;

            PxStick.Shake(t, CloseAt, 0.26f, 1.8f, _seed + 21, out float shx, out float shy);

            // 1) 四周光点汇向胸口
            DrawGatherGrains(p, t, shx, shy);

            // 2) 合拢定格白闪（胸口冲击帧）
            PxStick.Impact(p, CX + shx, CY - 2f + shy, t, CloseAt, 20f, 0.90f,
                PxColor.White, _hot[2], _hot[1], _seed + 31, 8, 0.18f);

            // 5) 胸口愈核：合拢后一团亮核脉动，末段冷成暗红
            DrawHealCore(p, t, shx, shy);

            // 6) 合拢瞬间火星轻溅
            PxStick.Sparks(p, CX, CY, t, CloseAt, 0.55f, 14, -2.4f, -0.7f, 18f, 42f, 260f,
                _seed + 41, _spark, 1f, 1.4f, -1f);

            // 7) 余韵：缓升余烬
            DrawRisingEmbers(p, t);
        }


        /// <summary>光点汇心：每颗沿角度加速收向胸口，亮头带短淡尾。</summary>
        private void DrawGatherGrains(PxPainter p, float t, float shx, float shy)
        {
            if (t < GatherAt - 0.05f) return;
            float env = PxMath.Seg(t, GatherAt, GatherAt + 0.16f) * (1f - PxMath.Seg(t, CloseAt - 0.12f, CloseAt + 0.08f));
            if (env <= 0.01f) return;
            float q = PxMath.Seg(t, GatherAt, CloseAt);
            const int N = 8;
            for (int i = 0; i < N; i++)
            {
                Grain g = _grains[i];
                float e = 1f - q;
                float rr = g.R0 * e * e;
                float ang = g.Ang;
                float x = CX + (float)Math.Cos(ang) * rr + shx;
                float y = CY + (float)Math.Sin(ang) * rr * 0.55f + shy;

                // 尾部（错开 0.06 进度，带出速度尾）
                float q2 = Math.Max(0f, q - 0.06f);
                float e2 = 1f - q2;
                float rr2 = g.R0 * e2 * e2;
                float x2 = CX + (float)Math.Cos(ang) * rr2 + shx;
                float y2 = CY + (float)Math.Sin(ang) * rr2 * 0.55f + shy;

                uint c = q > 0.74f ? _hot[1] : q > 0.42f ? _hot[2] : _hot[3];
                float k = env * (0.35f + 0.65f * q);
                p.Line(x2, y2, x, y, c, k);
                p.Dot(x, y, c, Math.Min(1f, k + 0.15f));
                if (q > 0.72f) p.Glow(x, y, 2.0f, _hot[1], 0.22f * env);
            }
        }

        /// <summary>愈核：合拢后胸口亮核一胀一缩脉动，收尾冷成暗红余温。</summary>
        private void DrawHealCore(PxPainter p, float t, float shx, float shy)
        {
            float grow = PxMath.Seg(t, CloseAt - 0.10f, CloseAt + 0.18f);
            if (grow <= 0.01f) return;
            float dim = PxMath.Smooth(HoldEnd, GoneAt, t);
            float k = grow * (1f - dim);
            if (k <= 0.02f) return;
            float beat = 0.72f + 0.28f * (float)Math.Sin(PxStick.Tau * 3.0f * t);
            float r = 5f + 3.5f * grow * beat;
            p.Glow(CX + shx, CY + shy, r + 4f, _hot[3], 0.30f * k * beat);
            uint spot = PxColor.Mix(_hot[1], _ember, dim);
            p.Dot(CX + shx, CY + shy, spot, Math.Min(1f, 0.9f * k));
            if (grow > 0.5f) p.Dot(CX + shx, CY + shy, _hot[0], 0.6f * k);
        }

        /// <summary>余韵：从胸口缓升的余烬，收尾淡出。</summary>
        private void DrawRisingEmbers(PxPainter p, float t)
        {
            if (t < HoldEnd) return;
            float fadeEnd = 1f - PxMath.Seg(t, GoneAt, Dur);
            if (fadeEnd <= 0.01f) return;
            const int N = 18;
            for (int i = 0; i < N; i++)
            {
                float life = 0.85f + 0.75f * PxStick.H(_seed, i, 21);
                float delay = 0.92f * PxStick.H(_seed, i, 22);
                float a = t - HoldEnd - delay;
                if (a <= 0f) continue;
                float cyc = (a % life) / life;
                float k = (1f - cyc) * fadeEnd;
                if (k <= 0.03f) continue;
                float ang = PxStick.H(_seed, i, 23) * PxStick.Tau;
                float r0 = 6f + 20f * PxStick.H(_seed, i, 24);
                float x = CX + (float)Math.Cos(ang) * r0 * (0.55f + 0.45f * cyc) + 5f * (float)Math.Sin(cyc * 7f + i);
                float y = CY - (20f + 40f * PxStick.H(_seed, i, 25)) * cyc;
                PxEmberBrush.Ember(p, x, y, k, 1.0f + 0.6f * PxStick.H(_seed, i, 26), _spark, 0.5f);
            }
        }
    }
}
