// ============================================================
// 文件: CodexVariant.cs
// 职责: 超能「演法变体」的只读数据模型（同一境界下并列的多种用法）。
// 说明: 变体只描述怎么演、适合什么情境、走哪条路线与表现族；
//       不定义独立伤害/代价/格挡，数值仍由条目与子系统持有（方案 12.3/12.7）。
// ============================================================

namespace Code.Realm.AbilityCodex
{
    /// <summary>演法定位：决定姿态路线与表现族的大方向。</summary>
    public enum CodexVariantRole
    {
        Strike,   // 攻击
        Guard,    // 自保
        Move,     // 遁走
        Support,  // 辅助
        Control,  // 控制
        Summon,   // 召唤
    }

    /// <summary>变体可用情境；None = 常驻可用。按位组合，供玩法/AI 选招参考。</summary>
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

    /// <summary>姿态路线；Inherit = 沿用条目主形态，None = 原地施法。</summary>
    public enum CodexVariantRoute
    {
        Inherit,
        None,
        Line,
        Arc,
        Blink,
        Orbit,
    }

    /// <summary>弹道取向；Inherit = 沿用条目/规格。与 Code.Combat.Fx.BallisticKind 语义一一对应。</summary>
    public enum CodexVariantBallistic
    {
        Inherit,
        Straight,
        Homing,
        Arc,
        Curve,
    }

    /// <summary>连招衔接窗口；与 Code.Combat.Moves.LinkState 语义一一对应（Realm 侧保持零依赖）。</summary>
    public enum CodexVariantLink
    {
        None,
        Launched,
        Down,
        Stunned,
        Grabbed,
    }

    /// <summary>一条演法变体。EntryId + VariantId 唯一，静态注册，只读派生，不入存档。</summary>
    public sealed class CodexVariant
    {
        public readonly string EntryId;
        public readonly string VariantId;

        public readonly string Name;
        public readonly string Desc;

        public readonly CodexVariantRole Role;

        /// <summary>覆盖条目 Pattern；null = 沿用条目主形态。</summary>
        public readonly AbilityFxPattern? Pattern;

        /// <summary>覆盖条目 EffectKind；null = 沿用条目主形态。</summary>
        public readonly AbilityEffectKind? EffectKind;

        public readonly CodexVariantRoute Route;

        /// <summary>表现族取向键（对应 SeriesStyle 族）；空 = 走系别兜底。</summary>
        public readonly string FxFamily;

        public readonly CodexVariantBallistic Ballistic;

        public readonly CodexVariantCondition Condition;

        public readonly CodexVariantLink LinkIn;
        public readonly CodexVariantLink LinkOut;

        /// <summary>解锁段位门槛；0 = 一段即可用（口径同 AbilityCodexStages 的 1~3）。</summary>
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

        /// <summary>该变体在指定段位是否已达解锁门槛。段位按 1~3 夹取。</summary>
        public bool UsableAt(int pStage)
        {
            int stage = pStage < 1 ? 1 : (pStage > 3 ? 3 : pStage);
            int gate = TargetTier < 1 ? 1 : TargetTier;
            return stage >= gate;
        }

        /// <summary>情境是否命中：常驻变体恒真，否则要求与当前情境有交集。</summary>
        public bool Matches(CodexVariantCondition pContext)
        {
            if (Condition == CodexVariantCondition.None) return true;
            return (Condition & pContext) != 0;
        }
    }
}
