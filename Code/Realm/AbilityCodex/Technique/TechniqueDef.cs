using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>
    /// 单条招式（技巧）。与超能分离：超能是修炼途径，招式是以途径为前置、可主动施放的成型手段。
    /// 结算与演出复用既有管线——<see cref="ToEntry"/> 生成一次性目录条目，交给
    /// <see cref="AbilityKit"/> 结算与 <see cref="Code.Combat.Fx.PxTechniqueFx"/> 像素演出，不复制第二套。
    /// </summary>
    public sealed class TechniqueDef
    {
        public readonly string Id;
        public readonly string NameZh;
        public readonly string NameEn;
        public readonly string DescZh;
        public readonly TechniqueId Kind;

        /// <summary>前置途径条目 id（如 sprite_001）。没有这条途径就放不出。</summary>
        public readonly string RequireEntryId;
        /// <summary>境界门槛（1~13）。低于此阶只显示不可用。</summary>
        public readonly int RequireRealmTier;

        public readonly AbilityCostKind CostKind;
        public readonly float CostValue;
        /// <summary>怒气代价（0 = 不消耗怒气）。独立于气血/寿数等代价，施放时由 RageSystem 扣减。</summary>
        public readonly float RageCost;
        public readonly AbilityEffectKind EffectKind;
        public readonly AbilityFxPattern Pattern;

        public readonly string Art;
        public readonly string SecondaryArt;
        public readonly uint Rgb;
        public readonly float Power;
        public readonly float Radius;
        public readonly float Duration;
        public readonly string StatusId;
        public readonly float StatusDuration;
        public readonly float Cooldown;
        /// <summary>承载伤害曲线用的阶位（影响 DamageOf 的基数）。</summary>
        public readonly int Tier;
        /// <summary>所属超能系列：按 RequireEntryId 指向的超能条目解析（不再硬编码 Element），决定地形/状态派生元素。</summary>
        public readonly AbilitySeries Series;
        private readonly string _chainId;

        public TechniqueDef(
            string pId, string pNameZh, string pNameEn, string pDescZh,
            TechniqueId pKind, string pRequireEntryId, int pRequireRealmTier,
            AbilityCostKind pCostKind, float pCostValue,
            AbilityEffectKind pEffectKind, AbilityFxPattern pPattern,
            string pArt, string pSecondaryArt, uint pRgb,
            float pPower, float pRadius, float pDuration,
            string pStatusId, float pStatusDuration, float pCooldown, int pTier,
            float pRageCost = 0f)
        {
            Id = pId;
            NameZh = pNameZh;
            NameEn = pNameEn;
            DescZh = pDescZh;
            Kind = pKind;
            RequireEntryId = pRequireEntryId;
            RequireRealmTier = pRequireRealmTier;
            CostKind = pCostKind;
            CostValue = pCostValue;
            RageCost = pRageCost;
            EffectKind = pEffectKind;
            Pattern = pPattern;
            Art = pArt;
            SecondaryArt = pSecondaryArt;
            Rgb = pRgb;
            Power = pPower;
            Radius = pRadius;
            Duration = pDuration;
            StatusId = pStatusId;
            StatusDuration = pStatusDuration;
            Cooldown = pCooldown;
            Tier = pTier;
            AbilityCodexEntry source = AbilityCodexDb.Get(pRequireEntryId);
            if (source == null)
                throw new System.InvalidOperationException("Missing ability " + pRequireEntryId + " for technique " + pId);
            Series = source.Series;
            _chainId = source.ChainId;
        }

        internal string CostText
        {
            get
            {
                switch (CostKind)
                {
                    case AbilityCostKind.None: return "无";
                    case AbilityCostKind.Health:
                    case AbilityCostKind.Blood: return "气血 " + Mathf.RoundToInt(CostValue * 100f) + "%";
                    case AbilityCostKind.BodyHeat: return "体温";
                    case AbilityCostKind.Lifespan: return "寿数";
                    case AbilityCostKind.Environment: return "环境";
                    case AbilityCostKind.Soul: return "魂";
                    default: return CostKind.ToString();
                }
            }
        }

        /// <summary>怒气代价文案（无怒气代价返回空串）；与气血等代价并列展示。</summary>
        internal string RageCostText
        {
            get { return RageCost > 0f ? "怒气 " + Mathf.RoundToInt(RageCost) : string.Empty; }
        }

        /// <summary>非中文界面的怒气代价文案；无代价返回空串。</summary>
        internal string RageCostTextEn
        {
            get { return RageCost > 0f ? "Rage " + Mathf.RoundToInt(RageCost) : string.Empty; }
        }

        /// <summary>非中文界面使用的英文代价文案；与 <see cref="CostText"/> 数值一致。</summary>
        internal string CostTextEn
        {
            get
            {
                switch (CostKind)
                {
                    case AbilityCostKind.None: return "None";
                    case AbilityCostKind.Health:
                    case AbilityCostKind.Blood: return "HP " + Mathf.RoundToInt(CostValue * 100f) + "%";
                    case AbilityCostKind.BodyHeat: return "Body heat";
                    case AbilityCostKind.Lifespan: return "Lifespan";
                    case AbilityCostKind.Environment: return "Environment";
                    case AbilityCostKind.Soul: return "Soul";
                    default: return CostKind.ToString();
                }
            }
        }

        /// <summary>生成一次性目录条目供既有结算与演出复用；不注册进 AbilityCodexDb。</summary>
        internal AbilityCodexEntry ToEntry()
        {
            return new AbilityCodexEntry(
                Id, NameZh, NameEn, Series, Tier,
                CostKind, CostValue, EffectKind, Pattern,
                Art, SecondaryArt, Rgb,
                Power, Radius, Duration, StatusId, StatusDuration, false,
                DescZh, string.Empty, CostText, string.Empty, string.Empty,
                pChainId: _chainId);
        }
    }
}
