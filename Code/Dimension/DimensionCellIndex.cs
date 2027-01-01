using System;

namespace Code.Dimension
{
    /// <summary>
    /// 按本地格号升序取第 k 个成员。每 64 格使用一个位图和一个树状数组计数，
    /// 插入、移除、查询均为 O(log 格数)，不分配逐格节点，结果与插入顺序无关。
    /// </summary>
    internal sealed class DimensionCellIndex
    {
        private readonly int _capacity;
        private readonly ulong[] _words;
        private readonly int[] _tree;
        private readonly int _firstStep;
        internal int Count { get; private set; }

        internal DimensionCellIndex(int capacity)
        {
            if (capacity <= 0) throw new ArgumentOutOfRangeException(nameof(capacity));
            _capacity = capacity;
            int blocks = (capacity - 1) / 64 + 1;
            _words = new ulong[blocks];
            _tree = new int[blocks + 1];
            _firstStep = 1;
            while (_firstStep <= blocks / 2) _firstStep <<= 1;
        }

        internal void Set(int cell, bool present)
        {
            if (cell < 0 || cell >= _capacity) throw new ArgumentOutOfRangeException(nameof(cell));
            int block = cell / 64;
            ulong mask = 1UL << (cell % 64);
            if (((_words[block] & mask) != 0) == present) return;
            _words[block] ^= mask;
            int delta = present ? 1 : -1;
            Count += delta;
            for (int i = block + 1; i < _tree.Length; i += i & -i)
                _tree[i] += delta;
        }

        internal int At(int rank)
        {
            if (rank < 0 || rank >= Count) throw new ArgumentOutOfRangeException(nameof(rank));
            // 找出成员总数不超过 rank 的最长整块前缀，剩余排名只需在一块中查找。
            int block = 0;
            for (int step = _firstStep; step > 0; step >>= 1)
            {
                int next = block + step;
                if (next >= _tree.Length || _tree[next] > rank) continue;
                rank -= _tree[next];
                block = next;
            }
            ulong bits = _words[block];
            for (int offset = 0; bits != 0; bits >>= 1, offset++)
                if ((bits & 1UL) != 0 && rank-- == 0) return block * 64 + offset;
            throw new InvalidOperationException("维度格索引计数与位图不一致");
        }
    }
}
