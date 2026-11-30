using UnityEngine;

namespace Code.Combat.Fx
{
    internal sealed class DragonSerpentInstance
    {
        public int Id;
        public Actor AnchorActor;
        public Vector2 AnchorPoint;
        public Color BodyColor;
        public Color HeadColor;
        public float Age;
        public float Life;

        public readonly int Segments;
        public float Turns;
        public float BaseRadius;
        public float SpinSpeed;
        public float WaveSpeed;
        public float Flatten;

        public CombatFxParticle[] Body;
        public CombatFxParticle Head;
        public CombatFxParticle[] Mane;
        public readonly Vector2[] Nodes;

        public DragonSerpentInstance(int segments)
        {
            Segments = Mathf.Max(6, segments);
            Nodes = new Vector2[Segments];
            Body = new CombatFxParticle[Segments - 1];
            Mane = new CombatFxParticle[3];
        }

        public void ComputeNodes(Vector2 anchor)
        {
            float phase = Age * SpinSpeed;
            float wave = Age * WaveSpeed;
            for (int i = 0; i < Segments; i++)
            {
                float u = (float)i / (Segments - 1);
                float r = BaseRadius * (0.30f + 0.70f * u);
                float theta = phase + u * Turns * Mathf.PI * 2f;
                float wobble = Mathf.Sin(u * 4f * Mathf.PI - wave) * 0.06f * u;
                Nodes[i] = anchor + new Vector2(
                    r * Mathf.Cos(theta),
                    r * Mathf.Sin(theta) * Flatten + wobble);
            }
        }

        public float K => Life > 0f ? Mathf.Clamp01(Age / Life) : 1f;

        public float Envelope => Mathf.Min(Mathf.Clamp01(K / 0.2f), Mathf.Clamp01((1f - K) / 0.25f));
    }
}
