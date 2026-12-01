using System.Collections.Generic;

namespace Code.Realm.AbilityCodex
{
    /// <summary>
    /// 一个流派下的单个技能。机制复用现有 AbilityEffectKind（AbilityKit/AbilityShift/SummonEngine），
    /// 特效复用现有 AbilityFxPattern（AbilityCodexFx），故只需承载"语义 + 特效选型"。
    /// </summary>
    public sealed class CodexSkill
    {
        public readonly string Name;
        public readonly string Desc;
        public readonly AbilityEffectKind EffectKind;
        public readonly AbilityFxPattern Pattern;
        public readonly string Art;
        public readonly string SecondaryArt;
        public readonly uint Rgb;
        public readonly float Power;
        public readonly float Radius;
        public readonly string StatusId;
        public readonly int TargetTier;

        public CodexSkill(string pName, string pDesc,
            AbilityEffectKind pEffectKind, AbilityFxPattern pPattern,
            string pArt, string pSecondaryArt, uint pRgb,
            float pPower, float pRadius, string pStatusId, int pTargetTier)
        {
            Name = pName;
            Desc = pDesc;
            EffectKind = pEffectKind;
            Pattern = pPattern;
            Art = pArt;
            SecondaryArt = pSecondaryArt;
            Rgb = pRgb;
            Power = pPower;
            Radius = pRadius;
            StatusId = pStatusId;
            TargetTier = pTargetTier;
        }
    }

    /// <summary>
    /// 使用流派。每个超能含 3 个流派：本源（主攻/原语义）、变式（互补/控场）、奥义（终结/爆发）。
    /// 每个流派 3 个技能，对应 3 个境界阶段（TargetTier 递增解锁）。
    /// </summary>
    public sealed class CodexSchool
    {
        public readonly string Name;
        public readonly string Style;
        public readonly CodexSkill[] Skills;

        public CodexSchool(string pName, string pStyle,
            CodexSkill pS1, CodexSkill pS2, CodexSkill pS3)
        {
            Name = pName;
            Style = pStyle;
            Skills = new[] { pS1, pS2, pS3 };
        }

        public CodexSkill SkillAt(int pIndex)
        {
            int i = pIndex;
            if (i < 0) i = 0;
            if (i >= Skills.Length) i = Skills.Length - 1;
            return Skills[i];
        }
    }

    /// <summary>
    /// 一个超能（子系统）的流派集：3 个使用流派。
    /// </summary>
    public sealed class CodexSchoolSet
    {
        public readonly string EntryId;
        public readonly CodexSchool[] Schools;

        public CodexSchoolSet(string pEntryId, CodexSchool pOrigin, CodexSchool pVariant, CodexSchool pUltimate)
        {
            EntryId = pEntryId;
            Schools = new[] { pOrigin, pVariant, pUltimate };
        }

        public CodexSchool SchoolAt(int pIndex)
        {
            int i = pIndex;
            if (i < 0) i = 0;
            if (i >= Schools.Length) i = Schools.Length - 1;
            return Schools[i];
        }
    }

    /// <summary>
    /// 396 个超能的流派集注册表。
    /// </summary>
    public static class AbilityCodexSchools
    {
        private static readonly Dictionary<string, CodexSchoolSet> _byId =
            new Dictionary<string, CodexSchoolSet>(396);
        private static readonly CodexSchoolSet[] _all;

        static AbilityCodexSchools()
        {
            _all = Concat(
                AbilityCodexSchoolData.Element, AbilityCodexSchoolData.Beast, AbilityCodexSchoolData.Body,
                AbilityCodexSchoolData.Perception, AbilityCodexSchoolData.Mind, AbilityCodexSchoolData.Space,
                AbilityCodexSchoolData.Time, AbilityCodexSchoolData.Life, AbilityCodexSchoolData.Death,
                AbilityCodexSchoolData.Fate, AbilityCodexSchoolData.Machine, AbilityCodexSchoolData.Concept);
            for (int i = 0; i < _all.Length; i++)
                if (_all[i] != null) _byId[_all[i].EntryId] = _all[i];
        }

        public static int Count => _all.Length;
        public static IReadOnlyList<CodexSchoolSet> All => _all;

        public static bool TryGet(string pEntryId, out CodexSchoolSet pSet)
        {
            if (string.IsNullOrEmpty(pEntryId))
            {
                pSet = null;
                return false;
            }
            return _byId.TryGetValue(pEntryId, out pSet);
        }

        public static CodexSchoolSet Of(string pEntryId)
        {
            CodexSchoolSet set;
            return TryGet(pEntryId, out set) ? set : null;
        }

        public static CodexSchoolSet Of(AbilityCodexEntry pEntry)
        {
            return pEntry != null ? Of(pEntry.Id) : null;
        }

        private static CodexSchoolSet[] Concat(params CodexSchoolSet[][] pParts)
        {
            int total = 0;
            for (int i = 0; i < pParts.Length; i++) total += pParts[i].Length;
            var result = new CodexSchoolSet[total];
            int k = 0;
            for (int i = 0; i < pParts.Length; i++)
                for (int j = 0; j < pParts[i].Length; j++)
                    result[k++] = pParts[i][j];
            return result;
        }
    }
}
