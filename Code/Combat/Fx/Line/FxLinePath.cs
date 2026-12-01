using System.Collections.Generic;
using UnityEngine;

namespace Code.Combat.Fx
{
    /// <summary>
    /// 线条点序列纯几何描述：只承载端点、方向、侧偏、分段点列等数值，不持有图元、不触池、
    /// 不提交顶点（无 LineRenderer / Mesh / 自定义顶点）。渲染仍走既有 CombatFxCore.Spawn /
    /// SpawnArt 池内 Sprite 拉伸/旋转贴图；本结构仅把 AbilityCodexFx 三处内联连线几何
    /// （Beam / Chain / Slash）抽成可复核的数据层。
    /// </summary>
    public readonly struct FxLinePath
    {
        private readonly Vector2[] _points;
        private readonly float _sideOffset;

        /// <summary>起点（已含调用方锚点口径，例如 Beam/Chain 的 +0.25y 抬升）。</summary>
        public Vector2 From { get; }

        /// <summary>终点（命中/落点位置）。</summary>
        public Vector2 To { get; }

        /// <summary>单位方向；退化段为 Vector2.zero。</summary>
        public Vector2 Dir { get; }

        /// <summary>方向左侧法向（(-dir.y, dir.x)）；退化段为 Vector2.zero。</summary>
        public Vector2 Side { get; }

        /// <summary>起点到终点的距离；退化段保持原始 magnitude，不另清零。</summary>
        public float Length { get; }

        /// <summary>线段中点。</summary>
        public Vector2 Mid { get; }

        /// <summary>方向角（Atan2 Deg，未做 -90 矩形转正），对齐既有 Chain segAng 口径。</summary>
        public float Angle { get; }

        /// <summary>分段数；直线为 1，链电为 count。</summary>
        public int SegmentCount { get; }

        /// <summary>点列：直线含两端点；链电含 count+1 个等距 Lerp 锚点。</summary>
        public IReadOnlyList<Vector2> Points => _points;

        /// <summary>点列长度（锚点数 = SegmentCount + 1）。</summary>
        public int Count => _points == null ? 0 : _points.Length;

        /// <summary>单段侧偏幅值（Chain 既有 side × ±1 × pS1 × 0.12f 口径中的幅值）。</summary>
        public float SideOffset => _sideOffset;

        /// <summary>退化标记：长度不足既有守卫阈值 0.05f，消费方回落 Burst。</summary>
        public bool IsDegenerate => Length < 0.05f;

        private FxLinePath(Vector2 from, Vector2 to, Vector2 dir, Vector2 side, float length,
            Vector2 mid, float angle, int segmentCount, Vector2[] points, float sideOffset)
        {
            From = from;
            To = to;
            Dir = dir;
            Side = side;
            Length = length;
            Mid = mid;
            Angle = angle;
            SegmentCount = segmentCount;
            _points = points;
            _sideOffset = sideOffset;
        }

        /// <summary>
        /// 两点直线：dir / side / length / mid / angle 由端点派生。dist &lt; 0.05f 视为退化，
        /// Dir/Side/Angle 置零、点列只含两端点，由消费方按既有守卫回落 Burst。
        /// </summary>
        public static FxLinePath Straight(Vector2 from, Vector2 to)
        {
            Vector2 delta = to - from;
            float dist = delta.magnitude;
            Vector2 mid = (from + to) * 0.5f;
            if (dist < 0.05f)
            {
                return new FxLinePath(from, to, Vector2.zero, Vector2.zero, dist, mid,
                    0f, 0, new[] { from, to }, 0f);
            }

            Vector2 dir = delta / dist;
            Vector2 side = new Vector2(-dir.y, dir.x);
            float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
            return new FxLinePath(from, to, dir, side, dist, mid, angle, 1,
                new[] { from, to }, 0f);
        }

        /// <summary>
        /// count 段等距 Lerp 点列 + 左右交错侧偏。sideOffset 为单段侧偏幅值（调用方按既有口径
        /// 传入 pS1 * 0.12f）；交错符号按段序号奇偶交替：偶数段 +1、奇数段 -1，相位与既有 Chain
        /// 电弧交错抖动一致。count 经 Max(1, count) 兜底。
        /// </summary>
        public static FxLinePath ChainSegments(Vector2 from, Vector2 to, int count, float sideOffset)
        {
            count = Mathf.Max(1, count);
            Vector2 delta = to - from;
            float dist = delta.magnitude;
            Vector2 mid = (from + to) * 0.5f;
            if (dist < 0.05f)
            {
                return new FxLinePath(from, to, Vector2.zero, Vector2.zero, dist, mid,
                    0f, count, new[] { from, to }, sideOffset);
            }

            Vector2 dir = delta / dist;
            Vector2 side = new Vector2(-dir.y, dir.x);
            float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
            Vector2[] points = new Vector2[count + 1];
            for (int i = 0; i <= count; i++)
            {
                points[i] = Vector2.Lerp(from, to, i / (float)count);
            }
            return new FxLinePath(from, to, dir, side, dist, mid, angle,
                count, points, sideOffset);
        }

        /// <summary>段端点 a→b 的方向角（Atan2 Deg，无 -90 矩形转正偏移），对齐既有 segAng 口径。</summary>
        public static float SegmentAngle(Vector2 a, Vector2 b)
        {
            Vector2 seg = b - a;
            return Mathf.Atan2(seg.y, seg.x) * Mathf.Rad2Deg;
        }

        /// <summary>第 index 段起点（锚点 index）。</summary>
        public Vector2 SegmentA(int index) => _points[index];

        /// <summary>第 index 段终点（锚点 index+1）。</summary>
        public Vector2 SegmentB(int index) => _points[index + 1];

        /// <summary>
        /// 段中点：基础中点 + 侧偏方向 × 交错符号 × SideOffset；符号与既有 Chain 一致，
        /// 偶数段 +side、奇数段 -side。
        /// </summary>
        public Vector2 SegmentMid(int index)
        {
            Vector2 a = _points[index];
            Vector2 b = _points[index + 1];
            float sway = (index & 1) == 0 ? 1f : -1f;
            return (a + b) * 0.5f + Side * sway * _sideOffset;
        }

        /// <summary>第 index 段方向角，等价于 SegmentAngle(SegmentA(index), SegmentB(index))。</summary>
        public float SegmentAngleAt(int index) => SegmentAngle(_points[index], _points[index + 1]);

        /// <summary>拉伸矩形朝向角：方向角再转正 -90，对齐既有 Beam 白矩形 / YRatio 旋入口径。</summary>
        public float RectAngle => Angle - 90f;
    }
}
