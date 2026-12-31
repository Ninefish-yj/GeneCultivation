using System;
using Code.Dimension;
using UnityEngine;

namespace Code.UI
{
    /// <summary>
    /// 维度空间通用图标缓存：空间图标只按「阶段 + 状态」从 ui/dimension_icons/ 的 12 张通用图里取唯一一张。
    /// 与主人主超能 entryId 无关、不按能力图标选图；加载走唯一 GeneIconCache.GetUiIcon 路径，
    /// 未登记/资源缺失显式 DSDebug.Error 并抛异常，没有回退链或占位图。
    /// </summary>
    public static class DimensionIconCache
    {
        /// <summary>按空间取图标：阶段 + 状态直接映射唯一通用图。</summary>
        public static Sprite Get(UnitDimensionSpace pSpace)
        {
            if (pSpace == null) throw new ArgumentNullException(nameof(pSpace));
            string name = DimensionIconDb.ResolveIconName(pSpace);
            string rel = DimensionIconDb.GetPathByName(name);
            if (string.IsNullOrEmpty(rel))
            {
                Code.Core.DSDebug.Error("[DimensionIconCache] 维度空间通用图标未登记: '" + name + "'");
                throw new InvalidOperationException("DimensionIconCache: 未登记的通用图标 '" + name + "'");
            }
            Sprite sp = GeneIconCache.GetUiIcon(rel);
            if (sp == null)
            {
                Code.Core.DSDebug.Error("[DimensionIconCache] 维度空间通用图标资源缺失: " + rel + ".png（阶段+状态唯一映射，无回退）");
                throw new InvalidOperationException("DimensionIconCache: 通用图标资源缺失 " + rel + ".png");
            }
            return sp;
        }
    }
}
