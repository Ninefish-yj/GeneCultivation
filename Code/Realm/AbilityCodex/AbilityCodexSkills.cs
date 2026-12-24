
using System.Collections.Generic;

namespace Code.Realm.AbilityCodex
{
    public sealed class CodexSkillStage
    {
        public readonly int Order;
        public readonly string Name;
        public readonly string Desc;
        public readonly int Offset;
        public readonly int TargetTier;
        public readonly string TierName;
        public readonly string RealmGate;
        public readonly string YearsGate;
        public readonly int RealmMin;
        public readonly int YearsMin;
        public readonly bool Capped;

        public CodexSkillStage(int pOrder, string pName, string pDesc, int pOffset, int pTargetTier,
            string pTierName, string pRealmGate, string pYearsGate,
            int pRealmMin, int pYearsMin, bool pCapped)
        {
            Order = pOrder;
            Name = pName;
            Desc = pDesc;
            Offset = pOffset;
            TargetTier = pTargetTier;
            TierName = pTierName;
            RealmGate = pRealmGate;
            YearsGate = pYearsGate;
            RealmMin = pRealmMin;
            YearsMin = pYearsMin;
            Capped = pCapped;
        }
    }

    public sealed class CodexSkillSet
    {
        public readonly string EntryId;
        public readonly int Number;
        public readonly int QualityTier;
        public readonly string TierName;
        public readonly CodexSkillStage[] Stages;
        public readonly string Passive;
        public readonly string PassiveDesc;
        public readonly string Trigger;
        public readonly string Combo;
        public readonly string ComboDesc;
        public readonly string MechanismRead;

        public CodexSkillSet(string pEntryId, int pNumber, int pQualityTier, string pTierName,
            CodexSkillStage pStage1, CodexSkillStage pStage2, CodexSkillStage pStage3,
            string pPassive, string pPassiveDesc, string pTrigger,
            string pCombo, string pComboDesc, string pMechanismRead)
        {
            EntryId = pEntryId;
            Number = pNumber;
            QualityTier = pQualityTier;
            TierName = pTierName;
            Stages = new[] { pStage1, pStage2, pStage3 };
            Passive = pPassive;
            PassiveDesc = pPassiveDesc;
            Trigger = pTrigger;
            Combo = pCombo;
            ComboDesc = pComboDesc;
            MechanismRead = pMechanismRead;
        }

        public CodexSkillStage StageAt(int pOrder)
        {
            int i = pOrder - 1;
            if (i < 0) i = 0;
            if (i >= Stages.Length) i = Stages.Length - 1;
            return Stages[i];
        }

        public CodexSkillStage StageForTier(int pTier)
        {
            CodexSkillStage best = Stages[0];
            for (int i = 0; i < Stages.Length; i++)
                if (Stages[i].TargetTier <= pTier) best = Stages[i];
            return best;
        }

        public bool HasNextStage(int pCurrentOrder) => pCurrentOrder < Stages.Length;
    }

    public static class AbilityCodexSkills
    {
        private static readonly Dictionary<string, CodexSkillSet> _byId =
            new Dictionary<string, CodexSkillSet>();
        private static readonly CodexSkillSet[] _all;

        static AbilityCodexSkills()
        {
            _all = Concat(
                AbilityCodexSkillData.Element, AbilityCodexSkillData.Beast, AbilityCodexSkillData.Body,
                AbilityCodexSkillData.Perception, AbilityCodexSkillData.Mind, AbilityCodexSkillData.Space,
                AbilityCodexSkillData.Time, AbilityCodexSkillData.Life, AbilityCodexSkillData.Death,
                AbilityCodexSkillData.Fate, AbilityCodexSkillData.Machine, AbilityCodexSkillData.Concept);
            for (int i = 0; i < _all.Length; i++)
                if (_all[i] != null) _byId[_all[i].EntryId] = _all[i];
        }

        public static int Count => _all.Length;
        public static IReadOnlyList<CodexSkillSet> All => _all;

        public static bool TryGet(string pEntryId, out CodexSkillSet pSet)
        {
            if (string.IsNullOrEmpty(pEntryId))
            {
                pSet = null;
                return false;
            }
            return _byId.TryGetValue(pEntryId, out pSet);
        }

        public static CodexSkillSet Of(string pEntryId)
        {
            CodexSkillSet set;
            return TryGet(pEntryId, out set) ? set : null;
        }

        public static CodexSkillSet Of(AbilityCodexEntry pEntry)
        {
            return pEntry != null ? Of(pEntry.Id) : null;
        }

        public static string NameOf(AbilityCodexEntry pEntry, int pOrder)
        {
            if (Code.UI.UILocalization.IsEnglishUI && pEntry != null && !string.IsNullOrEmpty(pEntry.NameEn))
                return pEntry.NameEn;
            CodexSkillSet set = Of(pEntry);
            if (set != null) return set.StageAt(pOrder).Name;
            return pEntry != null ? pEntry.Name : string.Empty;
        }

        private static CodexSkillSet[] Concat(params CodexSkillSet[][] pParts)
        {
            int total = 0;
            for (int i = 0; i < pParts.Length; i++) total += pParts[i].Length;
            var result = new CodexSkillSet[total];
            int k = 0;
            for (int i = 0; i < pParts.Length; i++)
                for (int j = 0; j < pParts[i].Length; j++)
                    result[k++] = pParts[i][j];
            return result;
        }
    }
}
