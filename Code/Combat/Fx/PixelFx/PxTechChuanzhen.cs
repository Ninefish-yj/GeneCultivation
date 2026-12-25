using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 穿线·Threading Line（px-tech-chuanzhen）：纯特效形状层。
    /// 水针离手后不断线，一线细水穿中数人，沿途每个节点身上各亮起一颗小水珠，像串在同一根水线上；单位姿态由 ActorPosture 驱动。
    /// 176×96、原点 (88,46)、1.4s、30fps、落点锚点。
    /// </summary>
    public sealed class PxTechChuanzhen : IPxEffect
    {
        public const int FrameW = 176;
        public const int FrameH = 96;
        public const int FrameOx = 88;
        public const int FrameOy = 46;
        public const float Duration = 1.40f;
        public const int Fps = 30;

        public static readonly PxEffectMeta Meta = new PxEffectMeta("px-tech-chuanzhen", "穿线·Threading Line",
            FrameW, FrameH, FrameOx, FrameOy, Duration, Fps, "target");

        private static readonly uint[] LawRamp =
        {
            PxColor.Hex("#051226"), PxColor.Hex("#0A2548"), PxColor.Hex("#123F70"), PxColor.Hex("#1E5F9C"),
            PxColor.Hex("#3484C4"), PxColor.Hex("#63ACE0"), PxColor.Hex("#B0DCF5"), PxColor.White
        };

        private const float ExtendEnd = 0.60f;
        private const float FadeStart = 1.00f;

        private static readonly float[,] Node =
        {
            { -40f, 0f }, { 0f, -4f }, { 38f, 2f }
        };

        private readonly uint[] _c;
        private readonly int _seed;
        private float _t;

        public PxTechChuanzhen() : this(null, 79) { }

        public PxTechChuanzhen(uint[] palette = null, int seed = 79)
        {
            _c = PxColor.Fit(palette ?? LawRamp, 8);
            _seed = seed * 23 + 9;
        }

        public void Update(float dt) { _t += dt; }

        public void DrawBack(PxPainter p)
        {
            float fade = 1f - PxMath.Smooth(FadeStart, Duration, _t);
            if (fade <= 0.02f) return;
            // 串过的水线：一道暗蓝细线留在节点之间
            p.Line(Node[0, 0], Node[0, 1], Node[2, 0], Node[2, 1], _c[1], 0.22f * fade);
        }

        public void Draw(PxPainter p)
        {
            float fade = 1f - PxMath.Smooth(FadeStart, Duration, _t);
            if (fade <= 0.02f)
            {
                p.Dot(Node[1, 0], Node[1, 1], _c[5], 0.45f);
                return;
            }

            // 线身从 N1 逐段穿到 N3：两段连线按时间先后脚长出
            float u1 = PxMath.Smooth(0.15f, 0.38f, _t);
            float u2 = PxMath.Smooth(0.38f, ExtendEnd, _t);
            DrawSegment(p, 0, 1, u1, fade);
            DrawSegment(p, 1, 2, u2, fade);

            // 每个被穿中的节点亮一颗水珠，随线走
            for (int i = 0; i < 3; i++)
            {
                float start = i == 0 ? 0.15f : (i == 1 ? 0.38f : ExtendEnd);
                float on = PxMath.Smooth(start, start + 0.12f, _t);
                if (on <= 0.02f) continue;
                float x = Node[i, 0], y = Node[i, 1];
                PxWaterLib.Bead(p, x, y, 0f, 0f, 3, _c, on * fade);
                p.Glow(x, y, 4f, _c[4], 0.18f * on * fade);
                // 节点小溅星
                if (on > 0.1f)
                {
                    PxStick.Impact(p, x, y, _t, start + 0.02f, 6f, 0.5f,
                        PxColor.White, _c[4], _c[3], _seed + 10 * i, 5, 0.14f);
                }
            }
        }

        private void DrawSegment(PxPainter p, int a, int b, float u, float fade)
        {
            if (u <= 0.02f) return;
            float x0 = Node[a, 0], y0 = Node[a, 1];
            float x1 = Node[b, 0], y1 = Node[b, 1];
            float ex = x0 + (x1 - x0) * u;
            float ey = y0 + (y1 - y0) * u;
            // 三层线身：外缘暗蓝 → 亮蓝 → 白芯
            p.GlowLine(x0, y0, ex, ey, 2f, _c[3], 0.20f * fade);
            p.Line(x0, y0 + 1f, ex, ey + 1f, _c[2], 0.70f * fade);
            p.Line(x0, y0, ex, ey, _c[4], 0.82f * fade);
            p.Line(x0, y0 - 0.5f, ex, ey - 0.5f, _c[7], 0.85f * fade);
        }
    }
}
