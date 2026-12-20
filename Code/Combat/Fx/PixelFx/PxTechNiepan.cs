using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 涅槃归位·Nirvana Rebirth（px-tech-niepan）：纯特效层。
    /// 保留特效：背层焰雾裂纹、收拢旋流与蓄势环、头顶上挑火弧、反冲外扩火环、爆裂白闪与冲击环、胸口火核、爆焰火星碎屑、旋升余烬。
    /// 单位本身姿态由 ActorPosture 姿态控制器直接驱动，本层不再自绘单位剪影。
    /// 192×160、原点 (96,140)、4.8s、30fps、贴地单发。
    /// </summary>
    public sealed class PxTechNiepan : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta("px-tech-niepan", "涅槃归位·Nirvana Rebirth",
            192, 160, 96, 140, 4.8f, 30, "ground");

        private const float Dur = 4.8f;
        private const float GatherAt = 0.30f, GatherEnd = 1.78f;
        private const float BurstAt = 2.68f;
        private const float GoneAt = 4.15f;

        private readonly uint[] _hot;
        private readonly uint[] _spark;
        private readonly uint _white;
        private readonly int _seed;
        private float _t;

        public PxTechNiepan(uint[] palette = null, int seed = 5)
        {
            // hot-first：0 白热 → 末位炭灰
            _hot = palette ?? new[]
            {
                PxColor.Hex("#FFF6DC"), PxColor.Hex("#FFE6B0"), PxColor.Hex("#FFC470"),
                PxColor.Hex("#F09030"), PxColor.Hex("#C05818"), PxColor.Hex("#6E3416"),
                PxColor.Hex("#24120C")
            };
            _spark = new[]
            {
                PxColor.Hex("#FFF3A6"), PxColor.Hex("#FFE26B"),
                PxColor.Hex("#FF8A2A"), PxColor.Hex("#F2561D")
            };
            _white = PxColor.White;
            _seed = seed * 13 + 7;
        }

        public void Update(float dt) { _t += dt; }

        // ======================= 背层：灰堆、内卷灰流、贴地火环 =======================

        public void DrawBack(PxPainter p)
        {
            float t = _t;
            float burn = PxStick.Hit(t, BurstAt, 0.033f, 0.42f);
            float fadeEnd = 1f - PxMath.Seg(t, GoneAt, Dur);

            // 贴地灰堆/灼痕：前段是灰堆，爆发后被烧成向外摊开的焦面
            float spread = PxMath.OutQuad(PxMath.Seg(t, BurstAt, BurstAt + 0.45f));
            float rx = 19f + 27f * spread;
            float ry = 5.2f + 3.2f * spread;
            PxCharBrush.Patch(p, 0f, -2f, rx, ry, _seed + 3, _hot[6], _hot[5], _hot[3], 0.10f + 0.62f * burn);
            if (burn > 0.05f)
                PxCharBrush.Cracks(p, 0f, -2f, rx * 0.85f, ry * 0.85f, _seed + 9, _hot[3], 7, 0.75f * burn * fadeEnd);

            DrawSwirl(p, t);
            DrawChargeRing(p, t);
            DrawShockRing(p, t);
        }

        /// <summary>灰烬内卷：每颗沿螺旋加速收向胸口，亮头带短淡尾。</summary>
        private void DrawSwirl(PxPainter p, float t)
        {
            if (t < GatherAt - 0.06f) return;
            float env = PxMath.Seg(t, GatherAt, GatherAt + 0.18f) * (1f - PxMath.Seg(t, GatherEnd - 0.14f, GatherEnd + 0.10f));
            if (env <= 0.01f) return;
            float prog = PxMath.Seg(t, GatherAt, GatherEnd);
            const int N = 46;
            for (int i = 0; i < N; i++)
            {
                float ph = PxStick.H(_seed, i, 1);
                float cyc = prog * (1.30f + 0.55f * PxStick.H(_seed, i, 2)) + ph;
                float q = cyc - (float)Math.Floor(cyc);
                float ang0 = PxStick.H(_seed, i, 3) * PxStick.Tau;
                float r0 = 24f + 62f * PxStick.H(_seed, i, 4);
                float spin = (PxStick.H(_seed, i, 5) > 0.5f ? 1f : -1f) * (0.5f + 0.7f * PxStick.H(_seed, i, 6));
                float size = 0.7f + 0.7f * PxStick.H(_seed, i, 7);

                // 头部（加速内卷：半径按 (1-q)^2 收，角度随 q 转）
                float e = 1f - q;
                float rr = r0 * e * e;
                float ang = ang0 + spin * q * 1.6f;
                float x = (float)Math.Cos(ang) * rr;
                float y = -14f + (float)Math.Sin(ang) * rr * 0.48f - 4f * q;

                // 尾部（错开 0.06 进度，带出速度尾）
                float q2 = Math.Max(0f, q - 0.06f);
                float e2 = 1f - q2;
                float rr2 = r0 * e2 * e2;
                float ang2 = ang0 + spin * q2 * 1.6f;
                float x2 = (float)Math.Cos(ang2) * rr2;
                float y2 = -14f + (float)Math.Sin(ang2) * rr2 * 0.48f - 4f * q2;

                uint c = q > 0.74f ? _hot[1] : q > 0.42f ? _hot[2] : _hot[3];
                float k = env * (0.35f + 0.65f * q);
                p.Line(x2, y2, x, y, c, k);
                p.Dot(x, y, c, Math.Min(1f, k + 0.15f));
                if (q > 0.72f) p.Glow(x, y, 2.0f * size, _hot[1], 0.22f * env);
            }
        }

        /// <summary>蓄势贴地小环：聚火时贴着脚下一胀一缩（预备节拍）。</summary>
        private void DrawChargeRing(PxPainter p, float t)
        {
            float a = PxMath.Seg(t, 0.42f, 0.70f) * (1f - PxMath.Seg(t, BurstAt - 0.12f, BurstAt + 0.02f));
            if (a <= 0.01f) return;
            float pulse = 0.5f + 0.5f * (float)Math.Sin(PxStick.Tau * 2.4f * (t - 0.42f));
            float rx = 16f + 6f * pulse;
            PxStick.Ring(p, 0f, -14f, rx, rx * 0.30f, 1.6f, _hot[3], 0.75f * a, 0.25f, t * 1.4f, 0);
            PxStick.Ring(p, 0f, -14f, rx + 4f, (rx + 4f) * 0.30f, 1f, _hot[4], 0.45f * a, 0f, 0f, 0);
        }

        /// <summary>爆发冲击波：贴地大环 OutCubic 外扩 + 一道延迟残环（smear）+ 贴地放射线。</summary>
        private void DrawShockRing(PxPainter p, float t)
        {
            float age = t - BurstAt;
            if (age < 0f) return;
            float q = PxMath.Seg(age, 0f, 0.52f);
            if (q >= 1f) return;
            float e = PxMath.OutCubic(q);
            float rx = 12f + 74f * e;
            float ry = rx * 0.30f;
            float a = (float)Math.Pow(1f - q, 1.25f);

            // 主环（厚、白热 → 橙红）
            uint c1 = q < 0.35f ? _hot[0] : q < 0.65f ? _hot[1] : _hot[3];
            PxStick.Ring(p, 0f, -14f, rx, ry, 4.5f - 3.0f * q, c1, a, 0f, 0f, 0);

            // 延迟残环（smear：落后 0.07s）
            float q2 = PxMath.Seg(age - 0.07f, 0f, 0.52f);
            if (q2 > 0f && q2 < 1f)
            {
                float e2 = PxMath.OutCubic(q2);
                float rx2 = 12f + 74f * e2;
                PxStick.Ring(p, 0f, -14f, rx2, rx2 * 0.30f, 2.2f - 1.0f * q2, _hot[3],
                    0.55f * (float)Math.Pow(1f - q2, 1.4f), 0.18f, 0.08f, 0);
            }

            // 外扩火花线（贴地放射）
            if (q < 0.5f)
                PxStick.Rays(p, 0f, -14f, rx * 0.92f, rx * 1.22f + 12f, 12, 0f, PxStick.Tau, _seed + 5, _hot[2],
                    0.8f * (1f - q * 2f), 0.30f, 0.35f);
        }

        // ======================= 前层：爆发定格 + 余韵 =======================

        public void Draw(PxPainter p)
        {
            float t = _t;

            PxStick.Shake(t, BurstAt, 0.30f, 2.6f, _seed + 21, out float shx, out float shy);

            // 1) 头顶上挑火弧（爆发瞬间从左侧甩过头顶到右侧，带 2 道拖影）
            DrawOverheadSlash(p, t, shx, shy);

            // 2) 命中定格白闪（burst 起 0.24s）
            PxStick.Impact(p, shx, -18f + shy, t, BurstAt, 32f, 0.92f, _white, _hot[2], _hot[1], _seed + 31, 10, 0.21f);

            // 5) 胸火（蓄势/爆发时胸口一团亮核）
            float core = PxMath.Seg(t, 1.85f, 2.55f) * (1f - PxMath.Seg(t, BurstAt + 0.15f, BurstAt + 0.65f));
            if (core > 0.02f)
            {
                float beat = 0.72f + 0.28f * (float)Math.Sin(PxStick.Tau * 3.2f * t);
                p.Glow(shx, -21f + shy, 10f + 5f * core * beat, _hot[2], 0.42f * core * beat);
                p.Dot(shx, -21f + shy, _hot[0], Math.Min(1f, 0.85f * core * beat));
            }

            // 6) 爆发：环形矮火舌（复燃）+ 火星 + 灰渣碎片
            DrawBurstFire(p, t);
            PxStick.Sparks(p, 0f, -16f, t, BurstAt, 0.85f, 30, -3.05f, -0.10f, 55f, 190f, 300f, _seed + 41, _spark, 1f, 1.4f, -1f);
            PxStick.Shards(p, 0f, -12f, t - BurstAt, 11, -2.75f, -0.40f, 42f, 110f, 340f, _seed + 51, 2.3f,
                _hot[5], _hot[6], 1f, 1f, -1f, 0.62f);

            // 7) 余韵：旋升余烬
            DrawRisingEmbers(p, t);
        }

        /// <summary>爆发瞬间头顶上挑火弧：月牙从左侧 2.80rad 扫到 6.72rad（经头顶到右侧），带拖影。</summary>
        private void DrawOverheadSlash(PxPainter p, float t, float shx, float shy)
        {
            float age = t - BurstAt;
            if (age < -0.07f) return;
            float fade = 1f - PxMath.Seg(age, 0.16f, 0.62f);
            if (fade <= 0.01f) return;
            float sweep = PxStick.EaseT(PxStick.Ease.Out, PxMath.Seg(age + 0.07f, 0f, 0.17f));
            float head = PxMath.Lerp(2.80f, 6.72f, sweep);
            PxStick.Crescent(p, shx, -18f + shy, 29f, 2.80f, head, 11f * (0.30f + 0.70f * sweep), 1f, _hot[0], _hot[2], _hot[4],
                fade, 2, 0.12f, 0.52f);
        }

        /// <summary>爆发后贴着冲击环边缘点起一圈矮火舌（复燃），0.5s 内塌回余烬。</summary>
        private void DrawBurstFire(PxPainter p, float t)
        {
            float age = t - BurstAt - 0.06f;
            if (age < 0f) return;
            float k = PxStick.Pulse(t, BurstAt + 0.06f, 0.10f, 0.12f, 0.55f);
            if (k <= 0.02f) return;
            const int N = 12;
            for (int i = 0; i < N; i++)
            {
                float ang = PxStick.Tau * i / N + 0.21f;
                float rr = 60f + 14f * PxMath.OutQuad(PxMath.Seg(age, 0f, 0.45f));
                float x = (float)Math.Cos(ang) * rr;
                float y = -14f + (float)Math.Sin(ang) * rr * 0.30f;
                float h = (5f + 9f * PxStick.H(_seed, i, 5)) * k;
                PxFlameBrush.Tongue(p, x, y, h, 1.5f, 0.25f * (float)Math.Cos(ang) + 0.2f, _seed + 300 + i, t, _hot, 0.35f);
            }
        }

        /// <summary>余韵：从贴地环面旋升的余烬，收尾淡出。</summary>
        private void DrawRisingEmbers(PxPainter p, float t)
        {
            if (t < BurstAt) return;
            float fadeEnd = 1f - PxMath.Seg(t, GoneAt + 0.25f, Dur);
            if (fadeEnd <= 0.01f) return;
            const int N = 30;
            for (int i = 0; i < N; i++)
            {
                float life = 0.85f + 0.75f * PxStick.H(_seed, i, 21);
                float delay = 0.92f * PxStick.H(_seed, i, 22);
                float a = t - BurstAt - delay;
                if (a <= 0f) continue;
                float cyc = (a % life) / life;
                float k = (1f - cyc) * fadeEnd;
                if (k <= 0.03f) continue;
                float ang = PxStick.H(_seed, i, 23) * PxStick.Tau;
                float r0 = 8f + 52f * PxStick.H(_seed, i, 24);
                float x = (float)Math.Cos(ang) * r0 * (0.55f + 0.45f * cyc) + 6f * (float)Math.Sin(cyc * 7f + i);
                float y = -12f - (26f + 56f * PxStick.H(_seed, i, 25)) * cyc;
                PxEmberBrush.Ember(p, x, y, k, 1.0f + 0.6f * PxStick.H(_seed, i, 26), _spark, 0.5f);
            }
        }
    }
}