using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 附蚀·Clinging Corrosion（px-tech-fushi）：纯特效形状层。
    /// 一团蚀雾牢牢附在目标背心不散，湿冷顺着脊背往下渗，几缕雾丝缓缓垂落、打转；单位姿态由 ActorPosture 驱动。
    /// 132×104、原点 (66,62)、1.8s、30fps、落点锚点。
    /// </summary>
    public sealed class PxTechFushi : IPxEffect
    {
        public const int FrameW = 132;
        public const int FrameH = 104;
        public const int FrameOx = 66;
        public const int FrameOy = 62;
        public const float Duration = 1.80f;
        public const int Fps = 30;

        public static readonly PxEffectMeta Meta = new PxEffectMeta("px-tech-fushi", "附蚀·Clinging Corrosion",
            FrameW, FrameH, FrameOx, FrameOy, Duration, Fps, "target");

        private static readonly uint[] LawRamp =
        {
            PxColor.Hex("#080E1B"), PxColor.Hex("#0F1D36"), PxColor.Hex("#182F55"), PxColor.Hex("#264878"),
            PxColor.Hex("#3A679E"), PxColor.Hex("#5E8DC4"), PxColor.Hex("#A6C8E8"), PxColor.White
        };

        private const float GatherEnd = 0.22f;
        private const float HoldEnd = 1.40f;
        private const float BX = 0f, BY = -10f;

        private readonly uint[] _c;
        private readonly PxWaterLib.Mist _mist = new PxWaterLib.Mist();
        private readonly PxMath.Rng _r;
        private readonly int _seed;
        private float _t;

        public PxTechFushi() : this(null, 53) { }

        public PxTechFushi(uint[] palette = null, int seed = 53)
        {
            _c = PxColor.Fit(palette ?? LawRamp, 8);
            _r = new PxMath.Rng(seed * 11 + 7);
            _seed = seed * 17 + 9;

            // 雾团分几缕贴上背身，收拢成一团
            for (int i = 0; i < 10; i++)
            {
                float ang = _r.Range(0f, (float)Math.PI * 2f);
                float vx = (float)Math.Cos(ang) * _r.Range(8f, 20f);
                float vy = (float)Math.Sin(ang) * _r.Range(4f, 10f) - 3f;
                _mist.Add(BX, BY, vx, vy, 3f, _r.Range(7f, 11f),
                    _r.Range(1.0f, 1.4f), _r.Next() < 0.5f ? _c[3] : _c[4],
                    0.26f + 0.05f * _r.Next(), delay: 0.05f + i * 0.02f);
            }
        }

        public void Update(float dt)
        {
            _t += dt;
            _mist.Update(dt);
        }

        public void DrawBack(PxPainter p)
        {
            float fade = 1f - PxMath.Smooth(HoldEnd, Duration, _t);
            if (fade <= 0.02f) return;
            // 附在背心的湿痕：暗蓝一团，随雾团贴住
            p.Disc(BX, BY + 2f, 8f, _c[1], 0.24f * fade);
        }

        public void Draw(PxPainter p)
        {
            float fade = 1f - PxMath.Smooth(HoldEnd, Duration, _t);
            if (fade <= 0.02f)
            {
                p.Dot(BX, BY, _c[5], 0.45f);
                return;
            }

            // 雾团整体缓慢漂动，贴背不散
            float drift = PxMath.Noise(_t * 1.6f, _seed + 21) * 3f;
            _mist.Draw(p, _c[5]);

            // 团心轮廓：一层软边亮帽，附住后一直留着
            p.Disc(BX + drift * 0.4f, BY - 1.5f, 6f, _c[3], 0.30f * fade);
            p.Glow(BX + drift * 0.4f, BY, 9f, _c[4], 0.16f * fade);

            // 渗冷垂丝：从团底往下挑出几缕短雾丝，缓缓打转
            for (int i = 0; i < 5; i++)
            {
                float age = _t - (0.35f + i * 0.18f);
                if (age < 0f || age > 1.1f) continue;
                float k = 1f - age / 1.1f;
                float sx = BX + PxStick.HS(_seed, i, 41) * 7f;
                float wob = 2.2f * PxMath.Noise(_t * 2.2f + i * 1.7f, _seed + 42);
                p.Line(sx, BY + 3f, sx + wob, BY + 3f + 6f * k, _c[4], 0.40f * k * fade);
            }

            // 浮泡：雾里几粒小泡贴着团身打转
            for (int i = 0; i < 5; i++)
            {
                float age = _t - (0.30f + i * 0.14f);
                if (age < 0f || age > 0.9f) continue;
                float k = 1f - age / 0.9f;
                float bx = BX + PxStick.HS(_seed, i, 51) * 8f;
                float by = BY - 1f - 6f * age + PxStick.HS(_seed, i, 52) * 2f;
                p.Circle(bx, by, 1.1f, _c[5], 0.50f * k * fade);
                p.Dot(bx - 0.3f, by - 0.3f, PxColor.White, 0.50f * k * fade);
            }
        }
    }
}
