
namespace Code.Realm.AbilityCodex
{
    public enum CodexVariantRole
    {
        Strike,
        Guard,
        Move,
        Support,
        Control,
        Summon,
    }

    [System.Flags]
    public enum CodexVariantCondition
    {
        None = 0,
        Melee = 1,
        Ranged = 2,
        Area = 4,
        LowHealth = 8,
        Combo = 16,
    }

    public enum CodexVariantRoute
    {
        Inherit,
        None,
        Line,
        Arc,
        Blink,
        Orbit,
    }

    public enum CodexVariantBallistic
    {
        Inherit,
        Straight,
        Homing,
        Arc,
        Curve,
    }

    public enum CodexVariantLink
    {
        None,
        Launched,
        Down,
        Stunned,
        Grabbed,
    }

    public sealed class CodexVariant
    {
        public readonly string EntryId;
        public readonly string VariantId;

        public readonly string Name;
        public readonly string Desc;

        public readonly CodexVariantRole Role;

        public readonly AbilityFxPattern? Pattern;

        public readonly AbilityEffectKind? EffectKind;

        public readonly CodexVariantRoute Route;

        public readonly string FxFamily;

        public readonly CodexVariantBallistic Ballistic;

        public readonly CodexVariantCondition Condition;

        public readonly CodexVariantLink LinkIn;
        public readonly CodexVariantLink LinkOut;

        public readonly int TargetTier;

        public CodexVariant(
            string pEntryId, string pVariantId, string pName, string pDesc,
            CodexVariantRole pRole,
            CodexVariantRoute pRoute, string pFxFamily,
            CodexVariantCondition pCondition = CodexVariantCondition.None,
            AbilityFxPattern? pPattern = null,
            AbilityEffectKind? pEffectKind = null,
            CodexVariantBallistic pBallistic = CodexVariantBallistic.Inherit,
            CodexVariantLink pLinkIn = CodexVariantLink.None,
            CodexVariantLink pLinkOut = CodexVariantLink.None,
            int pTargetTier = 0)
        {
            EntryId = pEntryId;
            VariantId = pVariantId;
            Name = pName;
            Desc = pDesc;
            Role = pRole;
            Route = pRoute;
            FxFamily = pFxFamily;
            Condition = pCondition;
            Pattern = pPattern;
            EffectKind = pEffectKind;
            Ballistic = pBallistic;
            LinkIn = pLinkIn;
            LinkOut = pLinkOut;
            TargetTier = pTargetTier;
        }

        public bool UsableAt(int pStage)
        {
            int stage = pStage < 1 ? 1 : (pStage > 3 ? 3 : pStage);
            int gate = TargetTier < 1 ? 1 : TargetTier;
            return stage >= gate;
        }

        public bool Matches(CodexVariantCondition pContext)
        {
            if (Condition == CodexVariantCondition.None) return true;
            return (Condition & pContext) != 0;
        }
    }
}
