// ============================================================
// 文件: DragonSerpent/DragonSerpentInstance.cs
// 职责: 一条程序化样条光龙的运行状态与几何计算。身体节点沿一条俯视椭圆盘旋
//       样条排布，身体线段 / 头部光球 / 鬃毛细丝由编排器每帧按节点位姿重定位。
// 边界: 纯数据与几何，不建 GameObject；图元走 CombatFxCore 对象池，不依赖手绘帧书。
// ============================================================
using UnityEngine;

namespace Code.Combat.Fx
{
    /// <summary>一段运行中的程序化光龙。</summary>
    internal sealed class DragonSerpentInstance
    {
        public int Id;
        public Actor AnchorActor;        // 非空：跟随单位；null：固定锚点
        public Vector2 AnchorPoint;
        public Color BodyColor;
        public Color HeadColor;
        public float Age;
        public float Life;

        public readonly int Segments;     // 身体节点数（含头节点）
        public float Turns;               // 盘旋圈数
        public float BaseRadius;          // 最大盘旋半径（格）
        public float SpinSpeed;           // 整体旋转角速度（弧度/秒）
        public float WaveSpeed;           // 身体波浪沿长身传播速度
        public float Flatten;             // 椭圆压扁系数（俯视感，1=圆）

        public CombatFxParticle[] Body;   // 身体线段粒子（Segments - 1）
        public CombatFxParticle Head;     // 头部光球
        public CombatFxParticle[] Mane;    // 头部后掠鬃毛细丝
        public readonly Vector2[] Nodes;  // 复用节点缓冲（世界坐标）

        public DragonSerpentInstance(int segments)
        {
            Segments = Mathf.Max(6, segments);
            Nodes = new Vector2[Segments];
            Body = new CombatFxParticle[Segments - 1];
            Mane = new CombatFxParticle[3];
        }

        /// <summary>按当前年龄重算样条节点（世界坐标，锚点已在外部跟随更新）。</summary>
        public void ComputeNodes(Vector2 anchor)
        {
            float phase = Age * SpinSpeed;
            float wave = Age * WaveSpeed;
            for (int i = 0; i < Segments; i++)
            {
                // u=0 尾，u=1 头；头端半径舒展、尾端收束成线
                float u = (float)i / (Segments - 1);
                float r = BaseRadius * (0.30f + 0.70f * u);
                float theta = phase + u * Turns * Mathf.PI * 2f;
                // 沿长身传播的纵向轻摆，避免静止椭圆看起来像贴图
                float wobble = Mathf.Sin(u * 4f * Mathf.PI - wave) * 0.06f * u;
                Nodes[i] = anchor + new Vector2(
                    r * Mathf.Cos(theta),
                    r * Mathf.Sin(theta) * Flatten + wobble);
            }
        }

        /// <summary>生命进度 0..1。</summary>
        public float K => Life > 0f ? Mathf.Clamp01(Age / Life) : 1f;

        /// <summary>整体可见度包络：起手缓入、收尾缓出（供底色透明度调制）。</summary>
        public float Envelope => Mathf.Min(Mathf.Clamp01(K / 0.2f), Mathf.Clamp01((1f - K) / 0.25f));
    }
}
