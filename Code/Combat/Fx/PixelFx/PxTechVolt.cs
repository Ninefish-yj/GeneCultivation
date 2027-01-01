using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>扩展雷系技巧的单层像素演出。轮廓表达效果类型，变体改变路径、展开角度、分叉与节奏。</summary>
    internal sealed class PxTechVolt : IPxEffect
    {
        private enum Shape { Slash, Dart, Beam, Wave, Chain, Burst, Mark, Bind, Guard, Step, Storm, Fissure, Summon }
        private const float Duration = 1.6f;
        private const float Tau = 6.2831853f;
        private readonly Shape _shape;
        private readonly int _variant, _seed;
        private readonly PxMath.Rng _rng;
        private float _time;

        internal static void Register(Action<PxEffectMeta, Func<IPxEffect>> add)
        {
            foreach (Shape shape in Enum.GetValues(typeof(Shape)))
            {
                for (int i = 0; i < 5; i++)
                {
                    int variant = i;
                    string id = "px-tech-volt-" + shape + "-" + variant;
                    string anchor = shape == Shape.Guard || shape == Shape.Step ? "self" :
                        shape == Shape.Storm || shape == Shape.Fissure ? "ground" : "target";
                    add(new PxEffectMeta(id, shape + " " + (variant + 1), 204, 136, 102, 112, Duration, 30, anchor),
                        () => new PxTechVolt(shape, variant));
                }
            }
        }

        private PxTechVolt(Shape shape, int variant)
        {
            _shape = shape;
            _variant = variant;
            _seed = 1 + (int)shape * 101 + variant * 13;
            _rng = new PxMath.Rng(_seed);
        }

        public void Update(float dt) { _time = Math.Min(Duration, _time + dt); }

        public void DrawBack(PxPainter p)
        {
            float k = PxTechThunder.Env(_time, Duration, 0.1f, 0.6f);
            if (k <= 0.02f) return;
            if (_shape == Shape.Storm || _shape == Shape.Summon)
            {
                _rng.Reset(_seed);
                PxTechThunder.Cloud(p, _rng, _time, 0f, -83f, 34f + 4f * _variant, k, _shape == Shape.Storm);
            }
            if (_shape == Shape.Fissure || _shape == Shape.Storm)
            {
                _rng.Reset(_seed);
                PxTechThunder.GroundVeins(p, _rng, _time, 39f + 5f * _variant, k, 5 + _variant);
            }
        }

        private void Arc(PxPainter p, float x, float y, float tx, float ty, float k, bool main = false)
        {
            PxTechThunder.Bolt(p, _rng, x, y, tx, ty, k, main ? 0.35f : 0.13f, 1f, main);
        }

        private static void Node(PxPainter p, float x, float y, float k)
        {
            p.Glow(x, y, 7f, PxTechThunder.Volt[4], k * 0.5f);
            p.Disc(x, y, 2f, PxTechThunder.Volt[7], k);
        }

        public void Draw(PxPainter p)
        {
            float k = PxTechThunder.Env(_time, Duration, 0.09f, 0.62f);
            if (k <= 0.02f) return;
            // 每秒刷新 12 次闪电细节，主轮廓按实际动画时间连续推进。
            _rng.Reset(_seed + (int)(_time * 12f));
            float grow = PxMath.OutCubic(PxMath.Seg(_time, 0f, 0.46f));
            float reach = 28f + _variant * 4f;
            int count = 3 + _variant;
            float phase = _time * 3.4f + _variant * 0.8f;
            switch (_shape)
            {
                case Shape.Slash:
                    // 斜切的短刃与滞后刀背。
                    float slope = (_variant % 2 == 0 ? 1 : -1) * (0.32f + _variant * 0.05f);
                    float end = reach * (2f * grow - 1f);
                    Arc(p, -reach, -20f - reach * slope, end, -20f + end * slope, k, true);
                    Arc(p, -reach * 0.7f, -15f - reach * slope, end, -20f + end * slope, k * 0.7f);
                    Node(p, end, -20f + end * slope, k);
                    break;
                case Shape.Dart:
                    float nose = -62f * (1f - grow);
                    for (int i = 0; i < 2 + _variant % 3; i++)
                        Arc(p, nose - 26f, -29f + 8f * i, nose, -16f, k, i == 0);
                    Node(p, nose, -16f, k);
                    PxTechThunder.HitBurst(p, _rng, _time - 0.28f, 0f, -16f, reach * 0.5f, k);
                    break;
                case Shape.Beam:
                    float y = -18f - _variant * 8f;
                    p.GlowLine(-78f, y, 0f, -16f, 4f, PxTechThunder.Volt[4], k * 0.5f);
                    Arc(p, -78f, y, 0f, -16f, k, true);
                    Arc(p, -78f, y - 6f, 0f, -16f, k * 0.6f);
                    Node(p, 0f, -16f, k);
                    break;
                case Shape.Wave:
                    for (int i = 0; i < 3; i++)
                    {
                        float x = (grow - 0.5f) * reach - i * 13f;
                        Arc(p, x - 12f, -reach, x, -16f, k, i == 0);
                        Arc(p, x, -16f, x - 12f, 0f, k);
                    }
                    break;
                case Shape.Chain:
                    float lastX = -reach, lastY = -16f;
                    for (int i = 1; i <= count; i++)
                    {
                        float x = reach * (2f * i / count - 1f);
                        float h = -17f + (float)Math.Sin(phase + i * 2f) * 11f;
                        Arc(p, lastX, lastY, x, h, k);
                        Node(p, x, h, k);
                        lastX = x;
                        lastY = h;
                    }
                    break;
                case Shape.Guard:
                    PxTechThunder.BodyArcs(p, _rng, _time, 32f, reach * 0.48f, k, count, true, phase);
                    for (int side = -1; side <= 1; side += 2)
                        Arc(p, side * reach * 0.5f, -5f, side * 5f, -39f, k);
                    break;
                case Shape.Step:
                    for (int i = 0; i < count; i++)
                        Arc(p, -reach - i * 5f, -3f - i * 4f, 4f, -2f - i * 3f, k, i == 0);
                    break;
                case Shape.Bind:
                    for (int i = 0; i < count; i++)
                    {
                        float x = (i - (count - 1) * 0.5f) * 7f;
                        Arc(p, x, 0f, x * 0.75f, -36f * grow, k);
                    }
                    Arc(p, -20f, -25f, 20f, -7f, k, true);
                    break;
                case Shape.Mark:
                case Shape.Burst:
                case Shape.Fissure:
                    DrawSpokes(p, count, phase, reach * grow, k);
                    break;
                case Shape.Summon:
                case Shape.Storm:
                    for (int i = 0; i < count; i++)
                    {
                        float x = reach * (2f * i / (count - 1) - 1f);
                        float pulse = 0.55f + 0.45f * (float)Math.Sin(phase * 3f + i * 2f);
                        float tx = _shape == Shape.Summon ? x * (1f - grow) : x;
                        Arc(p, x, -69f, tx, -3f, k * pulse, i == count / 2);
                        Node(p, tx, -3f, k * pulse);
                    }
                    break;
            }
        }

        private void DrawSpokes(PxPainter p, int count, float phase, float radius, float k)
        {
            bool ground = _shape == Shape.Fissure;
            float cy = ground ? -2f : -21f;
            for (int i = 0; i < count; i++)
            {
                float angle = phase * 0.4f + Tau * i / count;
                float x = radius * (float)Math.Cos(angle);
                float y = radius * (float)Math.Sin(angle) * (ground ? 0.22f : 0.68f);
                if (_shape == Shape.Mark)
                {
                    float next = angle + Tau / count;
                    Arc(p, x, cy + y, radius * (float)Math.Cos(next), cy + radius * 0.68f * (float)Math.Sin(next), k);
                    Node(p, x, cy + y, k);
                }
                else Arc(p, 0f, cy, x, cy + y, k, i == 0);
            }
            if (_shape == Shape.Burst) PxTechThunder.HitBurst(p, _rng, _time, 0f, cy, radius, k);
        }
    }
}
