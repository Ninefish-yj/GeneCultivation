namespace Code.Realm.AbilityCodex
{
    /// <summary>
    /// 专属实现注册表：按条目 id 覆盖 <see cref="AbilitySystemRegistry"/> 的默认实现。
    /// 当前登记《火本源论篇章》火之九律（sprite_001–009）与《水本源论篇章》水之九律（sprite_137–145）；旧 396 条实现已整层下线
    /// （归档见私有仓 worldbox-decompiled 09_离线生成器_旧超能规格/）。
    /// </summary>
    internal static class UniqueAbilitySystemsGenerated
    {
        internal static void Register()
        {
            // 火之九律
            AbilitySystemRegistry.Override("sprite_001", e => new EmberTouchSystem(e));
            AbilitySystemRegistry.Override("sprite_002", e => new SelfKindlingSystem(e));
            AbilitySystemRegistry.Override("sprite_003", e => new BurningWindSystem(e));
            AbilitySystemRegistry.Override("sprite_004", e => new MeltBoneSystem(e));
            AbilitySystemRegistry.Override("sprite_005", e => new PrairieFireSystem(e));
            AbilitySystemRegistry.Override("sprite_006", e => new HeartFlameSystem(e));
            AbilitySystemRegistry.Override("sprite_007", e => new SkyBurnSystem(e));
            AbilitySystemRegistry.Override("sprite_008", e => new UndyingEmberSystem(e));
            AbilitySystemRegistry.Override("sprite_009", e => new NirvanaSystem(e));

            // 水之九律（sprite_137–145，实现见 ByEntry/Element/Water/）
            AbilitySystemRegistry.Override("sprite_137", e => new DewTouchSystem(e));
            AbilitySystemRegistry.Override("sprite_138", e => new GatheringFlowSystem(e));
            AbilitySystemRegistry.Override("sprite_139", e => new SeepingCorrosionSystem(e));
            AbilitySystemRegistry.Override("sprite_140", e => new DrowningNeedleSystem(e));
            AbilitySystemRegistry.Override("sprite_141", e => new SpreadingTideSystem(e));
            AbilitySystemRegistry.Override("sprite_142", e => new AbyssalPressureSystem(e));
            AbilitySystemRegistry.Override("sprite_143", e => new SkyfallDelugeSystem(e));
            AbilitySystemRegistry.Override("sprite_144", e => new ReturningWaveSystem(e));
            AbilitySystemRegistry.Override("sprite_145", e => new ReturnToTheDeepSystem(e));
        }
    }
}
