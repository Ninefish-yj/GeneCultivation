using System;
using System.Collections.Generic;

namespace Code.Dimension
{
    internal static class DimensionScenePlacement
    {
        // 原版候选数组一次只投放一个单位。先核对本图亚种和绘制条件，再用本图编号抽取，
        // 不消耗主图随机数，也不在尝试候选时分配单位编号。
        internal static T Choose<T>(string single, string[] candidates, int seed, long nextId,
            Func<string, T> profile) where T : class
        {
            if (candidates == null || candidates.Length == 0) return profile(single);
            var valid = new List<T>(candidates.Length);
            foreach (string id in candidates)
            {
                T choice = profile(id);
                if (choice != null) valid.Add(choice);
            }
            if (valid.Count == 0) return null;
            int localSeed = unchecked(seed ^ (int)nextId ^ (int)(nextId >> 32));
            return valid[new Random(localSeed).Next(valid.Count)];
        }

        // 按住连投时只从中心格扩到本图正交相邻格。中心是水、建筑或入口时禁止借道。
        internal static int? Landing(DimensionLiveGrid grid, int x, int y, bool repeat,
            HashSet<int> occupied, Func<int, int, bool> editable)
        {
            if (!grid.CanStand(x, y) || !editable(x, y)) return null;
            int origin = x + y * grid.Width;
            if (!occupied.Contains(origin)) return origin;
            if (!repeat) return null;
            foreach (int cell in DimensionAnimalRules.Neighbors(x, y, grid.Width, grid.Height))
            {
                int px = cell % grid.Width, py = cell / grid.Width;
                if (!occupied.Contains(cell) && grid.CanStand(px, py) && editable(px, py)) return cell;
            }
            return null;
        }
    }
}
