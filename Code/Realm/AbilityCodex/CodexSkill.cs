namespace Code.Realm.AbilityCodex
{
    /// <summary>
    /// 单个技能记录。机制复用现有 AbilityEffectKind（AbilityKit/AbilityShift/SummonEngine），
    /// 特效复用现有 AbilityFxPattern（AbilityCodexFx），故只需承载"语义 + 特效选型"。
    /// 由技巧槽 <see cref="CodexTechniqueSlot"/> 直接持有，作为主动施法的字段覆盖来源。
    /// 领域展开信封归领域层独立载体（CodexDomainRecord），不挂技巧槽。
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
}
