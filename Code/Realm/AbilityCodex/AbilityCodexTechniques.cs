
using System.Collections.Generic;

namespace Code.Realm.AbilityCodex
{
    /// <summary>
    /// 396 个超能的技巧子集注册表（技巧层，平行于 A 套 <see cref="AbilityCodexSchools"/>，互不替代）。
    /// 12 系数据数组 concat 入字典；缺条目/空槽/空技能全链空安全返回 null。
    /// </summary>
    public static class AbilityCodexTechniques
    {
        private static readonly Dictionary<string, CodexTechniqueSet> _byId =
            new Dictionary<string, CodexTechniqueSet>(396);
        private static readonly CodexTechniqueSet[] _all;

        static AbilityCodexTechniques()
        {
            _all = Concat(
                AbilityCodexTechniqueData.Element, AbilityCodexTechniqueData.Beast, AbilityCodexTechniqueData.Body,
                AbilityCodexTechniqueData.Perception, AbilityCodexTechniqueData.Mind, AbilityCodexTechniqueData.Space,
                AbilityCodexTechniqueData.Time, AbilityCodexTechniqueData.Life, AbilityCodexTechniqueData.Death,
                AbilityCodexTechniqueData.Fate, AbilityCodexTechniqueData.Machine, AbilityCodexTechniqueData.Concept);
            for (int i = 0; i < _all.Length; i++)
                if (_all[i] != null && !string.IsNullOrEmpty(_all[i].EntryId))
                    _byId[_all[i].EntryId] = _all[i];
        }

        public static int Count { get { return _all.Length; } }
        public static IReadOnlyList<CodexTechniqueSet> All { get { return _all; } }

        public static bool TryGet(string pEntryId, out CodexTechniqueSet pSet)
        {
            if (string.IsNullOrEmpty(pEntryId))
            {
                pSet = null;
                return false;
            }
            return _byId.TryGetValue(pEntryId, out pSet);
        }

        public static CodexTechniqueSet Of(string pEntryId)
        {
            CodexTechniqueSet set;
            return TryGet(pEntryId, out set) ? set : null;
        }

        public static CodexTechniqueSet Of(AbilityCodexEntry pEntry)
        {
            return pEntry != null ? Of(pEntry.Id) : null;
        }

        public static CodexTechniqueSlot SlotAt(string pEntryId, TechniqueId pTechnique)
        {
            CodexTechniqueSet set = Of(pEntryId);
            return set == null ? null : set.SlotAt(pTechnique);
        }

        public static CodexSkill SkillAt(string pEntryId, TechniqueId pTechnique, int pStageOrder)
        {
            CodexTechniqueSlot slot = SlotAt(pEntryId, pTechnique);
            return slot == null ? null : slot.SkillAt(pStageOrder);
        }

        private static CodexTechniqueSet[] Concat(params CodexTechniqueSet[][] pParts)
        {
            int total = 0;
            for (int i = 0; i < pParts.Length; i++)
                if (pParts[i] != null) total += pParts[i].Length;
            var result = new CodexTechniqueSet[total];
            int k = 0;
            for (int i = 0; i < pParts.Length; i++)
            {
                if (pParts[i] == null) continue;
                for (int j = 0; j < pParts[i].Length; j++)
                    result[k++] = pParts[i][j];
            }
            return result;
        }
    }
}
