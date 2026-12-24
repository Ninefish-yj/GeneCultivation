namespace Code.Realm.AbilityCodex
{
    /// <summary>
    /// 一条技巧的纯数据行：只放名册里的字段，不引用 Unity、不碰 Actor。
    /// 好处是名册能在无引擎的单元测试里直接跑校验（条数、归属、clamp、状态白名单），
    /// 由 <see cref="TechniqueDb"/> 在运行时映射成可施放的 <see cref="TechniqueDef"/>。
    /// </summary>
    public readonly struct TechniqueRow
    {
        public readonly string Id;
        public readonly string NameZh;
        public readonly string NameEn;
        public readonly string DescZh;

        public readonly TechniqueId Kind;
        /// <summary>前置途径条目 id（如 sprite_001）。</summary>
        public readonly string RequireEntryId;
        /// <summary>境界门槛（1~13）。</summary>
        public readonly int RequireRealmTier;
        /// <summary>承载伤害曲线的阶位（1~6）。</summary>
        public readonly int Tier;

        public readonly AbilityCostKind CostKind;
        public readonly float CostValue;

        public readonly AbilityEffectKind EffectKind;
        public readonly AbilityFxPattern Pattern;

        public readonly string Art;
        public readonly string SecondaryArt;
        public readonly uint Rgb;

        public readonly float Power;
        public readonly float Radius;
        public readonly float Duration;
        /// <summary>施加的状态 id；无状态为 null。</summary>
        public readonly string StatusId;
        public readonly float StatusDuration;
        public readonly float Cooldown;

        public TechniqueRow(
            string pId, string pNameZh, string pNameEn, string pDescZh,
            TechniqueId pKind, string pRequireEntryId, int pRequireRealmTier, int pTier,
            AbilityCostKind pCostKind, float pCostValue,
            AbilityEffectKind pEffectKind, AbilityFxPattern pPattern,
            string pArt, string pSecondaryArt, uint pRgb,
            float pPower, float pRadius, float pDuration,
            string pStatusId, float pStatusDuration, float pCooldown)
        {
            Id = pId;
            NameZh = pNameZh;
            NameEn = pNameEn;
            DescZh = pDescZh;
            Kind = pKind;
            RequireEntryId = pRequireEntryId;
            RequireRealmTier = pRequireRealmTier;
            Tier = pTier;
            CostKind = pCostKind;
            CostValue = pCostValue;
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
        }

        /// <summary>
        /// 六阶「域技」严格认定（2026-12-24 口径纠正后）：必须是持续留场的一片领域——
        /// Kind = Field（排除 Hex 控制阵/困阵等，与 TechniqueCaster.isField 同口径）+ Pattern = Field + RequireRealmTier ≥ 6 + Duration &gt; 0，
        /// 再过语义剔除表（天降打击 / 一次性爆发不算领域，见 <see cref="TechniqueDomainScope.NonFieldSemanticIds"/>）。
        /// 它不占技巧栏（TechniqueBar 按此剔除）；只在技巧库里可查，施放走 TechniqueCaster（六阶起留场开域）。
        /// </summary>
        public bool IsDomain
        {
            get { return TechniqueDomainScope.IsDomain(Id, Kind, Pattern, RequireRealmTier, Duration); }
        }
    }
}