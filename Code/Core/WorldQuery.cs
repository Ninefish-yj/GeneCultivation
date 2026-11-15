// ============================================================
// 文件: Code/Core/WorldQuery.cs
// 职责: 世界查询的安全封装。
// 背景: 原版 Finder.getUnitsFromChunk 是 **yield iterator**，直接 foreach 它等于
//       遍历原版单位容器的实时视图；循环体里任何"打死/移除单位"都会触发
//       InvalidOperationException: Collection was modified（实测已刷屏 667 次）。
// 做法: 先物化成 List 快照再遍历，调用方写法不变。
// ============================================================

using System.Collections.Generic;

namespace Code.Core
{
    public static class WorldQuery
    {
        /// <summary>取周围单位的安全快照（物化，遍历期间死亡不会破坏迭代）</summary>
        public static List<Actor> SnapshotNearby(WorldTile pTile, int pChunkRadius, float pTileRadius = 0f, bool pRandom = false)
        {
            var result = new List<Actor>();
            if (pTile == null) return result;
            try
            {
                foreach (Actor a in Finder.getUnitsFromChunk(pTile, pChunkRadius, pTileRadius, pRandom))   // v0.47.57：修自我递归（原批量替换把这里也换成了自己）
                {
                    if (a != null) result.Add(a);
                }
            }
            catch (System.Exception) { }
            return result;
        }
    }
}
