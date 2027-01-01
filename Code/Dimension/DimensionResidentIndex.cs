using System.Collections.Generic;

namespace Code.Dimension
{
    /// <summary>居民归属只在名单变化后重新建立。遇到历史重复归属时沿用原遍历顺序。</summary>
    internal sealed class DimensionResidentIndex
    {
        private readonly Dictionary<long, UnitDimensionSpace> _hosts = new Dictionary<long, UnitDimensionSpace>();
        private bool _valid;

        internal void Invalidate()
        {
            if (!_valid) return;
            _hosts.Clear();
            _valid = false;
        }

        internal UnitDimensionSpace Host(Dictionary<long, UnitDimensionSpace> spaces, long actorId)
        {
            if (!_valid)
            {
                foreach (var space in spaces.Values)
                {
                    if (space.Residents == null) continue;
                    foreach (long id in space.Residents)
                        if (!_hosts.ContainsKey(id)) _hosts.Add(id, space);
                }
                _valid = true;
            }
            return _hosts.TryGetValue(actorId, out var result) ? result : null;
        }
    }
}
