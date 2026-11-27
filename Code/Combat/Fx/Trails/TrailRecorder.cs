// ============================================================
// 文件: Code/Combat/Fx/Trails/TrailRecorder.cs
// 职责: 刀光拖尾锚点环形缓冲。记录最近 N 个采样点（位置 + 时刻），按从旧到新供渲染器取段。
// 说明: 纯数据结构，不建 GameObject、不碰渲染；线段图元由 TrailSystem 生成并走 CombatFxCore 池。
// ============================================================
using System.Collections.Generic;
using UnityEngine;

namespace Code.Combat.Fx
{
    /// <summary>轨迹锚点环形缓冲（固定容量，无逐帧 GC）。</summary>
    internal sealed class TrailRecorder
    {
        private readonly Vector2[] _pos;
        private readonly float[] _time;
        private int _head;      // 下一个写入位置
        private int _count;

        public TrailRecorder(int pCapacity)
        {
            int cap = Mathf.Max(2, pCapacity);
            _pos = new Vector2[cap];
            _time = new float[cap];
        }

        public int Capacity => _pos.Length;
        public int Count => _count;

        /// <summary>记录一个锚点。</summary>
        public void Sample(Vector2 pPos, float pNow)
        {
            _pos[_head] = pPos;
            _time[_head] = pNow;
            _head = (_head + 1) % _pos.Length;
            if (_count < _pos.Length) _count++;
        }

        /// <summary>取从旧到新的有序点序列（写入 pOut，不清空调用方列表）。</summary>
        public void GetOrdered(List<Vector2> pOut)
        {
            pOut.Clear();
            if (_count == 0) return;
            // 最旧点下标 = head - count（模容量）
            int oldest = (_head - _count + _pos.Length) % _pos.Length;
            for (int i = 0; i < _count; i++)
            {
                pOut.Add(_pos[(oldest + i) % _pos.Length]);
            }
        }

        /// <summary>取最近一个点；无点返回 false。</summary>
        public bool TryGetLatest(out Vector2 pPos)
        {
            if (_count == 0) { pPos = Vector2.zero; return false; }
            int idx = (_head - 1 + _pos.Length) % _pos.Length;
            pPos = _pos[idx];
            return true;
        }

        public void Clear()
        {
            _head = 0;
            _count = 0;
        }
    }
}
