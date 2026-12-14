using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 流矢·Warmth Dart（px-tech-liushi）：一点赤热火星离手直线飞出，尾后拖一条极细热丝，
    /// 砸在落点先亮一下再炸出一小簇火星。飞行体小而快，不是火球；落点两拍——先亮后炸。
    /// 136×56、原点 (112,28)、1.2s 单发、30fps。
    /// </summary>
    public sealed class PxTechLiushi : IPxEffect
    {
        public const int FrameW = 136;
        public const int FrameH = 56;
        public const int FrameOx = 112;
        public const int FrameOy = 28;
        public const float Duration = 1.2f;
        public const int Fps = 30;

        public static readonly PxEffectMeta Meta = new PxEffectMeta("px-tech-liushi", "流矢·Warmth Dart",
            FrameW, FrameH, FrameOx, FrameOy, Duration, Fps, "dark");

        private const float Detach = 0.05f;
        private const float LandAt = 0.60f;
        private const float Speed = 62f;
        private const float LX = -34f, LY = -6f;

        private struct Spark
        {
            public float A, Sp, B0, Life, Seed;
        }

        private struct Ember
        {
            public float X0, Y0, Vx, Vy, B0, Life, Ph;
        }

        private readonly uint[] _hot;
        private readonly uint[] _spark;
        private readonly List<Spark> _sparks = new List<Spark>();
        private readonly List<Ember> _embers = new List<Ember>();
        private readonly PxMath.Rng _r;
        private float _t;

        public PxTechLiushi() : this(null, 5) { }

        public PxTechLiushi(uint[] palette = null, int seed = 5)
        {
            _hot = palette ?? new[]
            {
                PxColor.Hex("#FFF3D8"), PxColor.Hex("#FFE8B8"), PxColor.Hex("#FFC06A"),
                PxColor.Hex("#FF8A3A"), PxColor.Hex("#E85A1A"), PxColor.Hex("#8F2B10"),
                PxColor.Hex("#3A1008")
            };
            _spark = new[] { _hot[0], _hot[2], _hot[3], _hot[5] };
            _r = new PxMath.Rng(seed);

            // 落点炸出的小簇火星：先在落点亮一下，再径向散开
            for (int i = 0; i < 24; i++)
            {
                float a = -(float)Math.PI / 2f + _r.Range(-1.25f, 1.25f);
                _sparks.Add(new Spark
                {
                    A = a, Sp = _r.Range(30f, 95f),
                    B0 = LandAt + 0.08f, Life = _r.Range(0.30f, 0.55f),
                    Seed = _r.Int(0, 100000)
                });
            }
            // 身后甩下的余烬：边冷边坠
            for (int i = 0; i < 12; i++)
                _embers.Add(new Ember
                {
                    X0 = -_r.Range(4f, 26f), Y0 = LY + _r.Range(-2f, 2f),
                    Vx = _r.Range(-10f, 10f), Vy = _r.Range(-14f, 6f),
                    B0 = Detach + _r.Range(0.1f, 0.45f), Life = _r.Range(0.45f, 0.75f),
                    Ph = _r.Range(0f, PxMath.TAU)
                });
        }

        public void Update(float dt)
        {
            _t += dt;
        }

        private void HeadPos(float age, out float x, out float y)
        {
            x = -Speed * age;
            y = LY + (float)Math.Sin(age * 9f) * 0.8f;
        }

        public void DrawBack(PxPainter p)
        {
            // 落点将燃未燃的一点余光，飞行段就有，不黑屏
            if (_t < LandAt)
            {
                float k = 1f - PxMath.Smooth(Detach, LandAt, _t);
                p.Glow(LX, LY, 5f, _hot[3], 0.12f * k);
            }
        }

        public void Draw(PxPainter p)
        {
            // 飞行段：一点赤热火星 + 一条极细热丝
            if (_t < LandAt)
            {
                float age = Math.Max(0f, _t - Detach);
                HeadPos(age, out float hx, out float hy);
                float launch = 0.18f + 0.82f * PxMath.Smooth(0f, Detach, _t);
                float trail = 11f * (0.7f + 0.3f * PxMath.Noise(_t * 8f, 7));
                p.Line(hx + trail, hy, hx, hy, _hot[5], 0.55f * launch);
                p.Line(hx + trail * 0.55f, hy, hx, hy, _hot[3], 0.85f * launch);
                // 热丝上缀几颗断续余烬
                for (int i = 1; i <= 3; i++)
                {
                    float bx = hx + trail * (i / 3f);
                    if (PxMath.Rand(i, 7, 5) > 0.45f)
                        p.Dot(bx, hy + (PxMath.Rand(i, 3, 5) - 0.5f) * 1.4f,
                            _hot[3], 0.6f * launch * (1f - i / 4f));
                }
                p.Glow(hx, hy, 5f, _hot[2], 0.30f * launch);
                p.Px(hx, hy, _hot[0]);
                p.Dot(hx - 1f, hy, _hot[2], 0.8f);
            }

            // 落点第一拍：白热亮一下
            if (_t >= LandAt - 0.03f && _t < LandAt + 0.10f)
            {
                float k = 1f - PxMath.Smooth(LandAt - 0.03f, LandAt + 0.10f, _t);
                p.Glow(LX, LY, 10f * k + 3f, _hot[2], 0.50f * k);
                p.Circle(LX, LY, 3.2f * k + 1f, _hot[1]);
                p.Px(LX, LY, _hot[0]);
            }

            // 落点第二拍：小簇火星径向散开
            foreach (var s in _sparks)
            {
                float age = _t - s.B0;
                if (age < 0f || age > s.Life) continue;
                float k = 1f - age / s.Life;
                float x = LX + (float)Math.Cos(s.A) * s.Sp * age;
                float y = LY + (float)Math.Sin(s.A) * s.Sp * age;
                PxEmberBrush.Spark(p, x, y, (float)Math.Cos(s.A) * s.Sp,
                    (float)Math.Sin(s.A) * s.Sp, k, _spark);
            }

            // 身后余烬：渐冷下坠
            foreach (var e in _embers)
            {
                float age = _t - e.B0;
                if (age < 0f || age > e.Life) continue;
                float k = 1f - age / e.Life;
                float x, y;
                PxEmberBrush.Fly(e.X0, e.Y0, e.Vx, e.Vy, age, 2f, 18f, out x, out y);
                PxEmberBrush.Ember(p, x, y, k, 0.9f, _spark, 1f);
            }
        }
    }
}
