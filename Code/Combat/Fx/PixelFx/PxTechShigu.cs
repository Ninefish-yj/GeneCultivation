using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 蚀骨·Marrow Seep（px-tech-shigu）：纯特效形状层。
    /// 蚀雾分成数缕，像藤蔓一样从一个人身上跳到另一个人身上，被缠上的节点各冒一团灰蓝雾团、骨头发酸；单位姿态由 ActorPosture 驱动。
    /// 176×104、原点 (88,60)、1.6s、30fps、落点锚点。
    /// </summary>
    public sealed class PxTechShigu : IPxEffect
    {
        public const int FrameW = 176;
        public const int FrameH = 104;
        public const int FrameOx = 88;
        public const int FrameOy = 60;
        public const float Duration = 1.60f;
        public const int Fps = 30;

        public static readonly PxEffectMeta Meta = new PxEffectMeta("px-tech-shigu", "蚀骨·Marrow Seep",
            FrameW, FrameH, FrameOx, FrameOy, Duration, Fps, "target");

        private static readonly uint[] LawRamp =
        {
            PxColor.Hex("#080E1B"), PxColor.Hex("#0F1D36"), PxColor.Hex("#182F55"), PxColor.Hex("#264878"),
            PxColor.Hex("#3A679E"), PxColor.Hex("#5E8DC4"), PxColor.Hex("#A6C8E8"), PxColor.White
        };

        private const float Hop1 = 0.15f;
        private const float Hop2 = 0.45f;
        private const float FadeStart = 1.20f;

        private static readonly float[,] Node =
        {
            { 0f, -8f }, { -32f, 2f }, { 30f, 4f }
        };

        private readonly uint[] _c;
        private readonly int _seed;
        private float _t;

        public PxTechShigu() : this(null, 61) { }

        public PxTechShigu(uint[] palette = null, int seed = 61)
        {
            _c = PxColor.Fit(palette ?? LawRamp, 8);
            _seed = seed * 19 + 7;
        }

        public void Update(float dt) { _t += dt; }

        public void DrawBack(PxPainter p)
        {
            float fade = 1f - PxMath.Smooth(FadeStart, Duration, _t);
            if (fade <= 0.02f) return;
            // 缠过的节点留一小团湿痕
            for (int i = 0; i < 3; i++)
            {
                float on = NodeOn(i);
                if (on <= 0f) continue;
                p.Disc(Node[i, 0], Node[i, 1] + 1f, 5f, _c[1], 0.22f * fade * on);
            }
        }

        private float NodeOn(int i)
        {
            float start = i == 0 ? 0.02f : (i == 1 ? Hop1 : Hop2);
            return PxMath.Smooth(start, start + 0.15f, _t);
        }

        public void Draw(PxPainter p)
        {
            float fade = 1f - PxMath.Smooth(FadeStart, Duration, _t);
            if (fade <= 0.02f)
            {
                p.Dot(Node[0, 0], Node[0, 1], _c[5], 0.45f);
                return;
            }

            // 连锁雾缕：A→B、B→C 先后脚连过去，连线是断续的湿线
            DrawStrand(p, 0, 1, Hop1, fade);
            DrawStrand(p, 1, 2, Hop2, fade);

            // 每个节点一团蚀雾，附住后慢慢鼓胀、垂出两缕酸丝
            for (int i = 0; i < 3; i++)
            {
                float on = NodeOn(i);
                if (on <= 0.02f) continue;
                float x = Node[i, 0], y = Node[i, 1];
                p.Disc(x, y, 5.5f * on, _c[2], 0.30f * on * fade);
                p.Disc(x, y - 1.5f, 3.5f * on, _c[4], 0.28f * on * fade);
                p.Glow(x, y, 7f, _c[4], 0.16f * on * fade);
                p.Dot(x, y, _c[6], 0.70f * on * fade);

                // 节点垂丝：两缕短曲雾丝往下挑
                for (int s = 0; s < 2; s++)
                {
                    float wob = 2f * PxMath.Noise(_t * 2.2f + i * 1.7f + s, _seed + 31 + s);
                    p.Line(x + (s == 0 ? -2f : 2f), y + 2f, x + (s == 0 ? -2f : 2f) + wob, y + 2f + 4f * on,
                        _c[4], 0.36f * on * fade);
                }
            }
        }

        private void DrawStrand(PxPainter p, int a, int b, float at, float fade)
        {
            float age = _t - at;
            if (age < 0f || age > 0.9f) return;
            float k = (1f - age / 0.9f) * fade;
            float x0 = Node[a, 0], y0 = Node[a, 1];
            float x1 = Node[b, 0], y1 = Node[b, 1];
            // 断续湿线：节点间几段短亮线
            for (int d = 0; d < 4; d++)
            {
                float u0 = d / 4f, u1 = (d + 0.55f) / 4f;
                p.Line(x0 + (x1 - x0) * u0, y0 + (y1 - y0) * u0,
                    x0 + (x1 - x0) * u1, y0 + (y1 - y0) * u1,
                    _c[5], 0.50f * k);
            }
            // 连线中段飘一点残雾
            float mx = (x0 + x1) * 0.5f, my = (y0 + y1) * 0.5f;
            p.Disc(mx, my, 2.5f, _c[3], 0.22f * k);
        }
    }
}
