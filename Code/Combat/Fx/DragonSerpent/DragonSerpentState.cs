using UnityEngine;

namespace Code.Combat.Fx
{
    /// <summary>
    /// 光龙状态快照：不可变配置 + 运行态 + 纯几何派生。
    /// 不含任何 CombatFxParticle 渲染句柄（句柄归 <see cref="DragonSerpentRig"/>）。
    /// </summary>
    internal sealed class DragonSerpentState
    {
        // 不可变配置：构造时定，运行期不变。
        public readonly int Segments;
        public readonly float Turns;
        public readonly float BaseRadius;
        public readonly float SpinSpeed;
        public readonly float WaveSpeed;
        public readonly float Flatten;
        public readonly float Life;
        public readonly Color BodyColor;
        public readonly Color HeadColor;

        // 运行态。
        public float Age;
        public Actor AnchorActor;
        public Vector2 AnchorPoint;

        // 纯几何节点缓存。
        public readonly Vector2[] Nodes;

        public DragonSerpentState(int segments, float turns, float baseRadius, float spinSpeed,
            float waveSpeed, float flatten, float life, Color bodyColor, Color headColor)
        {
            Segments = Mathf.Max(6, segments);
            Turns = turns;
            BaseRadius = baseRadius;
            SpinSpeed = spinSpeed;
            WaveSpeed = waveSpeed;
            Flatten = flatten;
            Life = Mathf.Max(0.5f, life);
            BodyColor = bodyColor;
            HeadColor = headColor;
            Nodes = new Vector2[Segments];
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
