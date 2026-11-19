// ============================================================
// 图鉴多技能数据模型（v0.50.2）
// 与 AbilityCodexEntry 解耦：一条超能 = 一段（初始）+ 二段 + 三段。
// 数据源为 AbilityCodexSkillData.*（由 AbilitySystemDesign 映射表生成）。
// ============================================================

using System.Collections.Generic;

namespace Code.Realm.AbilityCodex
{
    /// <summary>一个进阶形态。一段即觉醒时的初始形态。</summary>
    public sealed class CodexSkillStage
    {
        public readonly int Order;          // 1~3
        public readonly string Name;
        public readonly string Desc;
        public readonly int Offset;         // 相对基础超能的进化偏移（0~2）
        public readonly int TargetTier;     // 该段对应的超能阶（1~6）
        public readonly string TierName;    // F~S 级
        public readonly string RealmGate;   // 境界门槛（显示文本）
        public readonly string YearsGate;   // 觉醒年数门槛（显示文本）
        public readonly int RealmMin;       // 境界门槛（数值）
        public readonly int YearsMin;       // 觉醒年数门槛（数值）
        public readonly bool Capped;        // 是否为该超能的封顶段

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

    /// <summary>一条超能的完整技能组：三段形态 + 被动/触发/连携/机制读数。</summary>
    public sealed class CodexSkillSet
    {
        public readonly string EntryId;     // 关联键：AbilityCodexEntry.Id
        public readonly int Number;         // 1~396
        public readonly int QualityTier;    // 图鉴品质阶
        public readonly string TierName;
        public readonly CodexSkillStage[] Stages;   // 固定 3 段，按 Order 升序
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

        /// <summary>按段号取形态（1~3，越界自动夹取）。</summary>
        public CodexSkillStage StageAt(int pOrder)
        {
            int i = pOrder - 1;
            if (i < 0) i = 0;
            if (i >= Stages.Length) i = Stages.Length - 1;
            return Stages[i];
        }

        /// <summary>按角色境界阶取当前可达的最高形态（TargetTier ≤ 境界阶）。</summary>
        public CodexSkillStage StageForTier(int pTier)
        {
            CodexSkillStage best = Stages[0];
            for (int i = 0; i < Stages.Length; i++)
                if (Stages[i].TargetTier <= pTier) best = Stages[i];
            return best;
        }

        /// <summary>该超能是否还有未达成的进阶段。</summary>
        public bool HasNextStage(int pCurrentOrder) => pCurrentOrder < Stages.Length;
    }

    /// <summary>独立多技能表：以图鉴条目 id 为键，不依赖 AbilityCodexEntry 的生命周期。</summary>
    public static class AbilityCodexSkills
    {
        private static readonly Dictionary<string, CodexSkillSet> _byId =
            new Dictionary<string, CodexSkillSet>(396);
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

        /// <summary>取第 N 段名称；数据缺失时回退条目本名。</summary>
        public static string NameOf(AbilityCodexEntry pEntry, int pOrder)
        {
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
