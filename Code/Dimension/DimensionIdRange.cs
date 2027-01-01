using System;

namespace Code.Dimension
{
    internal sealed class DimensionIdRange
    {
        private readonly long _offset;
        internal long Next { get; private set; }

        internal DimensionIdRange(long next, long incoming)
        {
            if (next < 1 || incoming < 1) throw new ArgumentOutOfRangeException("地图编号计数器必须为正数");
            _offset = next - 1;
            Next = checked(_offset + incoming);
        }

        internal long Map(long id)
        {
            if (id <= 0) return id;
            long mapped = checked(id + _offset);
            Next = Math.Max(Next, checked(mapped + 1));
            return mapped;
        }
    }
}
