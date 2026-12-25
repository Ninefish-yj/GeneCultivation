using System;
using Code.Dimension;
using Code.Realm.AbilityCodex;
using UnityEngine;

namespace Code.UI
{
    /// <summary>
    /// 维度空间图标缓存：节点图标 = 空间主人主超能的专属维度空间图标 ui/dimension_icons/&lt;entryId&gt;。
    /// 加载走 <see cref="GeneIconCache.GetUiIcon"/>（与能力/基因图标同一 Sprite 缓存路径，未命中结果也在其内缓存）。
    /// 兜底顺序：dimension_icons → ui/ability_icons/&lt;entryId&gt;（仅兜底）→ ui/ds_dimension_space（未知/无主超能时的旧图标）。
    /// </summary>
    public static class DimensionIconCache
    {
        /// <summary>按空间节点取图标：主人主超能 id 优先，无主遗迹沿用存档里的原主人超能 id。</summary>
        public static Sprite Get(UnitDimensionSpace pSpace)
        {
            string entryId = "";
            try { entryId = DimensionRealmManager.GetSpaceIconEntryId(pSpace); }
            catch (Exception e) { Code.Core.Safe.Report("DimensionIconCache", e); }
            return GetByEntry(entryId);
        }

        /// <summary>按单位（单位面板/详情页）取维度空间图标：该单位主超能对应的维度空间图标。</summary>
        public static Sprite GetByActor(Actor pActor)
        {
            string entryId = null;
            try { entryId = AbilityCodexIdentity.GetId(pActor); }
            catch (Exception e) { Code.Core.Safe.Report("DimensionIconCache", e); }
            return GetByEntry(entryId);
        }

        /// <summary>按超能 entryId 取维度空间图标，带两级兜底。</summary>
        public static Sprite GetByEntry(string pEntryId)
        {
            if (!string.IsNullOrEmpty(pEntryId))
            {
                try
                {
                    string path = DimensionIconDb.GetPath(pEntryId);
                    if (!string.IsNullOrEmpty(path))
                    {
                        Sprite sp = GeneIconCache.GetUiIcon(path);
                        if (sp != null) return sp;
                    }
                    Sprite fallbackAbility = AbilityIconCache.Get(pEntryId);
                    if (fallbackAbility != null) return fallbackAbility;
                }
                catch (Exception e) { Code.Core.Safe.Report("DimensionIconCache", e); }
            }
            try { return GeneIconCache.GetUiIcon(DimensionIconDb.FallbackRel); }
            catch (Exception e) { Code.Core.Safe.Report("DimensionIconCache", e); return null; }
        }
    }
}