using System.Collections.Generic;
using UnityEngine;

namespace Code.Combat.Fx
{
    internal sealed class TrailRecorder
    {
        private readonly Vector2[] _pos;
        private readonly float[] _time;
        private int _head;
        private int _count;

        public TrailRecorder(int pCapacity)
        {
            int cap = Mathf.Max(2, pCapacity);
            _pos = new Vector2[cap];
            _time = new float[cap];
        }

        public int Capacity => _pos.Length;
        public int Count => _count;

        public void Sample(Vector2 pPos, float pNow)
        {
            _pos[_head] = pPos;
            _time[_head] = pNow;
            _head = (_head + 1) % _pos.Length;
            if (_count < _pos.Length) _count++;
        }

        public void GetOrdered(List<Vector2> pOut)
        {
            pOut.Clear();
            if (_count == 0) return;
            int oldest = (_head - _count + _pos.Length) % _pos.Length;
            for (int i = 0; i < _count; i++)
            {
                pOut.Add(_pos[(oldest + i) % _pos.Length]);
            }
        }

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
