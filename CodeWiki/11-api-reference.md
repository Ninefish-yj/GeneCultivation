# 11 API 速查

> 按模块列出高频使用的类与入口。行号基于当前源码，重构后可能偏移，以文件为准。

## 1. 入口与生命周期

| 类 / 方法 | 文件 | 说明 |
| --- | --- | --- |
| `ModClass.OnModLoad()` | [ModClass.cs](../ModClass.cs#L40) | 模组初始化总入口 |
| `ModClass.OnWorldLoaded()` | [ModClass.cs](../ModClass.cs#L335) | 读档/新世界重置 |
| `ModClass.OnLogReceived()` | [ModClass.cs](../ModClass.cs#L315) | 全局异常落盘 |
| `BootTrace.SafeMode` | [BootTrace.cs](../Code/Core/BootTrace.cs#L24) | `SAFE_MODE` 文件检测 |
| `BootTrace.Enabled` | [BootTrace.cs](../Code/Core/BootTrace.cs#L38) | `DIAG` 文件检测 |
| `LifecycleRegistry.RegisterWorldLoaded/RegisterActorDeath` | [LifecycleRegistry.cs](../Code/Core/LifecycleRegistry.cs) | 登记读档/死亡清理回调（key 幂等） |
| `LifecycleRegistry.RunWorldLoaded/RunActorDeath` | 同上 | 统一执行，单项失败不影响其余 |

## 2. 数据层

| 类 / 方法 | 文件 | 说明 |
| --- | --- | --- |
| `CultivationData.EnsureCustomDataInitialized(actor)` | [CultivationData.cs](../Code/Data/CultivationData.cs#L52) | 确保四容器存在并执行 schema 迁移 |
| `GetEnergy/SetEnergy` | [CultivationData.cs](../Code/Data/CultivationData.cs) | 超能能量 |
| `GetRealmTier/SetRealmTier/ForceRealmTier` | [CultivationData.Realm.cs](../Code/Data/CultivationData.Realm.cs) | 境界 |
| `GetMastery/SetMastery/AddMastery/HasCompleteMastery` | [CultivationData.Realm.cs](../Code/Data/CultivationData.Realm.cs) | 掌控度 |
| `GetTurbulence/SetTurbulence` | [CultivationData.cs](../Code/Data/CultivationData.cs) | 失控指数 |
| `GetEnlightenmentExp/SetEnlightenmentExp` | [CultivationData.Realm.cs](../Code/Data/CultivationData.Realm.cs) | 深度觉醒经验 |
| `GetGeneEnergyCache/SetGeneEnergyCache` | [CultivationData.cs](../Code/Data/CultivationData.cs) | 基因能量缓存 |
| `IsGeneUnlocked/UnlockGene/GetUnlockedGenes` | [CultivationData.Gene.cs](../Code/Data/CultivationData.Gene.cs) | 基因解锁 |
| `IsInDimensionSpace/Set...` | [CultivationData.Dimension.cs](../Code/Data/CultivationData.Dimension.cs) | 维度标记 |
| `ClearRuntimeCaches()` | [CultivationData.Gene.cs](../Code/Data/CultivationData.Gene.cs) | 读档清缓存 |
| `ActorDataAccessor.GetData(actor)` | [UtilityHelpers.cs](../Code/Core/UtilityHelpers.cs#L35) | 反射取 `ActorData`（缓存+加锁） |
| `ActorLookup.Get(long id)` | [ActorLookup.cs](../Code/Data/ActorLookup.cs#L10) | 按 id 找单位 |
| `SimObjectAccess.TryAddStat(...)` | [SimObjectAccess.cs](../Code/Data/SimObjectAccess.cs#L22) | 安全写原版属性 |
| `SaveSchema.Migrate(data)` | [SaveSchema.cs](../Code/Core/Persistence/SaveSchema.cs) | 存档迁移 |
| `SaveKeys` | [SaveKeys.cs](../Code/Core/Persistence/SaveKeys.cs) | 核心键常量 |

## 3. 运行时

| 类 / 方法 | 文件 | 说明 |
| --- | --- | --- |
| `AnnualTickDriver.Update()` | [AnnualTickDriver.cs](../Code/Core/AnnualTickDriver.cs#L127) | 每帧时间驱动 |
| `AnnualTickDriver.TriggerGlobalAnnualSettlement()` | 同上 | 每年触发（只标记） |
| `AnnualTickManager.DrainAnnualSteps(ms)` | [AnnualTickManager.Pipeline.cs](../Code/Core/AnnualTickManager.Pipeline.cs) | 分帧推进全局管线 |
| `AnnualTickManager.ExecuteUnitAnnualSettlement(actor)` | 同上 L572 | 单位年度结算 |
| `AnnualTickManager.FlushUnitSettlement(ms, cap)` | 同上 | 消费单位队列 |
| `AnnualTickManager.ForceAnnualSettlement()` | 同上 | 强制立即跑完整年 |
| `AnnualTickManager.EnqueueUnitSettlement(ids, backfill)` | 同上 | 入队 |
| `UnitSettleQueue.Enqueue/Drain` | [UnitSettleQueue.cs](../Code/Core/UnitSettleQueue.cs) | 去重/限长/预算队列 |
| `AgeQueue.Enqueue/Drain` | `Code/Core/AgeQueue.cs` | 年龄事件队列 |
| `PerfGovernor.Tick()` / `ProcessBudgetMs` | [PerfGovernor.cs](../Code/Core/PerfGovernor.cs) | 帧健康与预算 |
| `PerfMeter.Begin/End(Section)` | `Code/Core/PerfMeter.cs` | 分段耗时 |
| `PerfProbe` | `Code/Core/PerfProbe.cs` | 性能探针 |
| `Safe.Report(tag, ex)` / `Safe.PanicMode` | `Code/Core/Safe.cs` | 异常熔断 |
| `WorldSafe.TryGetAliveUnits(...)` | `Code/Core/WorldSafe.cs` | 空值安全遍历 |
| `DSDebug.Verbose/Warning/Error` | `Code/Core/DSDebug.cs` | 分级日志 |

## 4. 状态 / 事件 / 通知

| 类 / 方法 | 文件 | 说明 |
| --- | --- | --- |
| `DSStatusAsset.Init()` | [DSStatusAsset.cs](../Code/Core/DSStatusAsset.cs) | 注册 18 个状态资产（日志旧口径 17） |
| `DSStatusRegistry.EnsureRegistered()` | [DSStatusRegistry.cs](../Code/Core/DSStatusRegistry.cs) | 补注册 weakened/slow |
| `DSStatusManager.SafeAddStatusEffect(...)` | [DSStatusManager.cs](../Code/Core/DSStatusManager.cs) | 安全加状态 |
| `AddDeepAwakening/AddOutOfControl/AddVoidCorruption/AddFoundationDamaged` | 同上 | 状态入口 |
| `AddTierAbility/RemoveTierAbilities` | 同上 | 境界技能 |
| `DSEventManager.RecordEvent(...)` | [DSEventManager.cs](../Code/Core/DSEventManager.cs) | 记录事件 + 通知 |
| `DSHistoryManager.LogEvent(...)` | [DSHistoryManager.cs](../Code/Core/DSHistoryManager.cs) | 世界日志 |
| `DSNotificationManager.NotifyMajor/NotifyInfo/NotifyWarning` | [DSNotificationManager.cs](../Code/Core/DSNotificationManager.cs) | 屏幕通知 |
| `EventHooks.Init/HookActorDeath/OnAnnualTick` | [EventHooks.cs](../Code/Events/EventHooks.cs) | 死亡/年度钩子 |
| `DSGlobalStats` | `Code/Core/DSGlobalStats.cs` | 全局统计 |
| `GeneEnergyCalculator.GetGeneEnergy(actor)` | [GeneEnergyCalculator.cs](../Code/Core/GeneEnergyCalculator.cs) | 能量公式 |

## 5. 境界

| 类 / 方法 | 文件 | 说明 |
| --- | --- | --- |
| `RealmJudge.CanAwaken(actor)` | [RealmJudge.Awakening.cs](../Code/Realm/RealmJudge.Awakening.cs#L25) | 觉醒资格 |
| `RealmJudge.AwakenMortal(actor)` | [RealmJudge.Awakening.cs](../Code/Realm/RealmJudge.Awakening.cs#L39) | 觉醒副作用链 |
| `RealmJudge.CanBreakthrough(actor, out reason)` | [RealmJudge.Breakthrough.cs](../Code/Realm/RealmJudge.Breakthrough.cs#L29) | 突破条件 |
| `RealmJudge.DoBreakthrough(actor)` | [RealmJudge.Breakthrough.cs](../Code/Realm/RealmJudge.Breakthrough.cs#L157) | 执行突破 |
| `RealmJudge.GetBreakthroughRiskChance(actor)` | [RealmJudge.Breakthrough.cs](../Code/Realm/RealmJudge.Breakthrough.cs#L432) | 失败风险 |
| `RealmJudge.EnsureTierSlot(actor)` | [RealmJudge.Tiers.cs](../Code/Realm/RealmJudge.Tiers.cs#L184) | 名额挑战 |
| `RealmJudge.TrimTierOverflow()` | [RealmJudge.Tiers.cs](../Code/Realm/RealmJudge.Tiers.cs#L41) | 超限裁剪 |
| `RealmJudge.RebuildTierCountCache()` | [RealmJudge.cs](../Code/Realm/RealmJudge.cs) | 重建计数 |
| `RealmJudge.CanAscendToGod(actor)` | [TraitManager.cs](../Code/Traits/TraitManager.cs) | 成神条件 |
| `RealmFeatures.ApplyAnnualRealmFeatures(actor)` | [RealmFeatures.cs](../Code/Realm/RealmFeatures.cs#L113) | 年度机制 |
| `RealmFeatures.ApplyAllRealmFeaturesUpTo(actor, tier)` | 同上 | 跳阶补齐 |
| `RealmAbilities.Init()` / `GetAbilitiesForTier(tier)` | [RealmAbilities.cs](../Code/Realm/RealmAbilities.cs) | 境界技能表 |
| `RealmAbilityTable.Defaults/Parse/Validate/LoadOrFallback` | [RealmAbilityTable.cs](../Code/Realm/RealmAbilityTable.cs) | 技能数据表与回退 |
| `TraitManager.SetRealmTrait/GetRealmTraitId` | [TraitManager.cs](../Code/Traits/TraitManager.cs#L18) | Trait 映射 |
| `TrueGodManager.MoveGodToSanctuary(actor)` | [TrueGodManager.Sanctuary.cs](../Code/Realm/TrueGodManager.Sanctuary.cs) | 入圣所 |
| `TrueGodManager.ReturnGodToWorld(count)` | [TrueGodManager.Reincarnation.cs](../Code/Realm/TrueGodManager.Reincarnation.cs) | 神回归 |
| `DivineNameRegistry.Claim(name, god)` | [DivineNameRegistry.cs](../Code/Realm/DivineNameRegistry.cs) | 唯一神名 |
| `EraEffects.Get(elementGroup)` | [EraEffects.cs](../Code/Realm/EraEffects.cs) | 纪元全局加成 |
| `TitleSuffixManager.UpdateTitleSuffix(actor)` | [TitleSuffixManager.cs](../Code/Realm/TitleSuffixManager.cs) | 称号后缀 |
| `PioneerRegistry.TryRecord(actor, tier)` | [PioneerRegistry.cs](../Code/Realm/PioneerRegistry.cs) | 先驱记录 |

## 6. 基因

| 类 / 方法 | 文件 | 说明 |
| --- | --- | --- |
| `GenomeData.GetChromosomes(actor)` | [GenomeData.cs](../Code/Realm/Genome/GenomeData.cs) | 解码为模型 |
| `GenomeData.SaveChromosomes(actor, list)` | 同上 | 编码写回 |
| `GenomeCodec.EncodeNucleus/DecodeNucleus` | [GenomeCodec.cs](../Code/Realm/Genome/GenomeCodec.cs) | 染色体字符串 |
| `GenomeLayout.BuildEmpty/CanonicalLocusOf` | [GenomeLayout.cs](../Code/Realm/Genome/GenomeLayout.cs) | 35 基因布局 |
| `GenomeEffects.GetEffectiveGeneIds(actor)` | [GenomeEffects.cs](../Code/Realm/Genome/GenomeEffects.cs#L22) | 有效基因集 |
| `GenomeEffects.GetExpressionLevel(actor, geneId)` | 同上 | 表达层级 |
| `GeneExpressionSystem` | [GeneExpressionSystem.cs](../Code/Realm/GeneExpressionSystem.cs#L38) | 层级倍率 |
| `GeneStatBonus.ApplyAnnual` | [GeneStatBonus.cs](../Code/Realm/Genome/GeneStatBonus.cs) | 属性加成 |
| `GeneElementSynergy.GetDamageBonus(attacker)` | [GeneElementSynergy.cs](../Code/Realm/Genome/GeneElementSynergy.cs#L51) | 元素伤害联动 |
| `GeneLinkageSystem.CheckAllLinkages` | [GeneLinkageSystem.cs](../Code/Realm/GeneLinkageSystem.cs) | 连锁组合 |
| `GeneGraphManager.CalculateEffects` | [GeneGraphManager.cs](../Code/Realm/GeneGraphManager.cs) | 图谱效果 |
| `GeneMutationSystem.MutateOnBreakthrough` | [GeneMutationSystem.cs](../Code/Core/GeneMutationSystem.cs) | 突破突变 |
| `GenomeCultivationProgress.AddProgress` | [GenomeCultivationProgress.cs](../Code/Realm/Genome/GenomeCultivationProgress.cs) | 填点进度 |
| `GenomeMigration.Migrate(actor)` | [GenomeMigration.cs](../Code/Realm/Genome/GenomeMigration.cs#L30) | 旧格式迁移 |
| `GeneLibraryRegistrar.EnsureRegistered()` | [GeneLibraryRegistrar.cs](../Code/Realm/Genome/GeneLibraryRegistrar.cs) | 注册原版基因库 |
| `GenomeEditorSession.SetTarget/EndSession` | [GenomeEditorSession.cs](../Code/Realm/Genome/GenomeEditorSession.cs) | 编辑器会话 |
| `GenomeEditorHost.Show(actor)` | [GenomeEditorHost.cs](../Code/UI/GenomeEditorHost.cs) | 挂载基因页 |

## 7. 超能

| 类 / 方法 | 文件 | 说明 |
| --- | --- | --- |
| `PrototypeRegistry.All/Get/GetForActor` | [PrototypeRegistry.cs](../Code/Realm/Prototype/PrototypeRegistry.cs#L86) | 398 超能查询 |
| `PrototypeRegistry.Categories` | 同上 | 大类/小类索引 |
| `PrototypeDef.MainTag/SubTag` | 同上 L14 | 效果标签 |
| `PrototypeEffectEngine.OnAttack/OnDefend` | [PrototypeEffectEngine.cs](../Code/Realm/Prototype/PrototypeEffectEngine.cs#L33) | 标签引擎 |
| `PrototypeTags.Get(tag)` | [PrototypeTags.cs](../Code/Realm/Prototype/PrototypeTags.cs) | 标签强度 |
| `PrototypeComboTable.TryGetCombo(main, sub, out effect)` | [PrototypeComboTable.cs](../Code/Realm/Prototype/PrototypeComboTable.cs#L153) | 组合表 |
| `PrototypeEvolution.GetTier/GetEvolveTarget/AnnualSweep` | [PrototypeEvolution.cs](../Code/Realm/Prototype/PrototypeEvolution.cs#L27) | 进化 |
| `SummonEngine.TrySummon/Tick` | [SummonEngine.cs](../Code/Realm/Prototype/SummonEngine.cs#L32) | 召唤 |
| `GeneAffinityBridge.SyncAffinities/RollPrototype` | [GeneAffinityBridge.cs](../Code/Realm/Prototype/GeneAffinityBridge.cs) | 觉醒定相 |
| `GeneComboBus.EssenceGeneOf/MechanismGeneOf` | [GeneComboBus.cs](../Code/Realm/Prototype/GeneComboBus.cs) | 标签→基因 |
| `PrototypeFx` | `Code/Realm/Prototype/PrototypeFx.cs` | 超能表现映射 |

## 8. 战斗

| 类 / 方法 | 文件 | 说明 |
| --- | --- | --- |
| `CombatPowerCalculator.Calculate(actor)` | [CombatPowerCalculator.cs](../Code/Combat/CombatPowerCalculator.cs#L30) | 战力 |
| `CombatPowerCalculator.CalculateFromSnapshot(...)` | [CombatPowerCalculator.Core.cs](../Code/Combat/CombatPowerCalculator.Core.cs#L29) | 快照战力（纯函数） |
| `CombatRank` | [CombatRank.cs](../Code/Combat/CombatRank.cs) | 境界压制等级 |
| `CombatBalance` | [CombatBalance.Tiers.cs](../Code/Combat/CombatBalance.Tiers.cs#L11) | 演出/判定半径 |
| `AbilityStatusPatch` | [AbilityStatusPatch.cs](../Code/Combat/AbilityStatusPatch.cs) | `getHit` 总入口 |
| `HealthSuppressionPatch` | `Code/Combat/HealthSuppressionPatch.cs` | 治疗压制 |
| `StatusResistPatch` | `Code/Combat/StatusResistPatch.cs` | 状态抗性 |
| `EnergyAbsorbPatch` | `Code/Combat/EnergyAbsorbPatch.cs` | 能量抵伤 |
| `CombatBrain.Tick/RunDecisions` | [CombatBrain.cs](../Code/Combat/AI/CombatBrain.cs#L49) | 战斗 AI |
| `CombatRead` | [CombatRead.cs](../Code/Combat/AI/CombatRead.cs#L46) | 读招反击 |
| `CombatThreat` | [CombatThreat.cs](../Code/Combat/AI/CombatThreat.cs) | 威胁评估 |
| `CombatStanceAI` | `Code/Combat/AI/CombatStanceAI.cs` | 走位 |
| `CombatMoveRegistry.All` | [CombatMoveRegistry.cs](../Code/Combat/Moves/CombatMoveRegistry.cs#L22) | 49 招式 |
| `CombatMoveDirector.Execute/Tick` | [CombatMoveDirector.cs](../Code/Combat/Moves/CombatMoveDirector.cs) | 招式执行 |
| `CombatFxDirector` | [CombatFxDirector.cs](../Code/Combat/Fx/CombatFxDirector.cs#L48) | 演出编排 |
| `FxGovernor` | [FxGovernor.cs](../Code/Combat/Fx/FxGovernor.cs#L37) | 特效分级 |
| `CombatFxCore` | `Code/Combat/Fx/CombatFxCore.cs` | 图元/生命周期 |
| `DSAoEDamageManager` | `Code/Combat/DSAoEDamageManager.cs` | 范围伤害 |
| `DSTerrainDestruction` | `Code/Combat/DSTerrainDestruction.cs` | 地形破坏 |

## 9. 世界系统

| 类 / 方法 | 文件 | 说明 |
| --- | --- | --- |
| `DimensionRealmManager.Init/RebuildInhabitants` | [DimensionRealmManager.cs](../Code/Dimension/DimensionRealmManager.cs#L28) | 维度空间 |
| `DimensionRealmManager.AddMember/GetMemberIds` | 同上 | 居民 |
| `DimensionRealmManager.LoadMetaFromDisk/SaveMetaToDisk` | 同上 | 元数据 |
| `DimensionWorldManager.MetaFilePath` | [DimensionWorldManager.cs](../Code/Dimension/DimensionWorldManager.cs) | 存档目录 |
| `SectManager.Init/RebuildFromActors` | [SectManager.cs](../Code/Sect/SectManager.cs) | 宗门 |
| `SectManager.FoundSect/JoinSect/EnsureSectMembership` | [SectManager.cs](../Code/Sect/SectManager.cs) | 组织操作 |
| `DisasterManager.Init/OnAnnualTick` | [DisasterManager.cs](../Code/Disaster/DisasterManager.cs#L54) | 灾难 |
| `DisasterManager.GetBarrierIntegrity/ForceRepairBarrier` | 同上 | 天地屏障 |
| `DaVoidRift`（内部） | 同上 | 虚空裂隙 |
| `ZergCompat.AllowAwaken/IsZerg` | [ZergCompat.cs](../Code/Compat/ZergCompat.cs) | 虫族兼容 |
| `WorldfallCompat.Detected` | [WorldfallCompat.cs](../Code/Compat/WorldfallCompat.cs) | 3D 模组检测 |
| `WorldfallBridge` | [WorldfallBridge.cs](../Code/Integration/WorldfallBridge.cs) | 技能接管 |
| `VanillaInteractionManager` | [VanillaInteractionManager.cs](../Code/Realm/VanillaInteractionManager.cs) | 原版交互 |

## 10. UI

| 类 / 方法 | 文件 | 说明 |
| --- | --- | --- |
| `AbilityCodexPanel.Update/OnGUI` | [AbilityCodexPanel.cs](../Code/UI/AbilityCodexPanel.cs) | Shift+L 主面板 |
| `PrototypeWindow.Show/Hide` | [PrototypeWindow.cs](../Code/UI/PrototypeWindow.cs) | 超能树 |
| `PactCodexWindow` | [PactCodexWindow.cs](../Code/UI/PactCodexWindow.cs) | Shift+P |
| `DimensionRealmWindow` | [DimensionRealmWindow.cs](../Code/UI/DimensionRealmWindow.cs) | Shift+B |
| `SkillBarHud.HandleInput` | [SkillBarHud.cs](../Code/UI/SkillBarHud.cs) | 1~7 技能 |
| `DebugPanel.OnGUI` | [DebugPanel.cs](../Code/UI/DebugPanel.cs#L59) | F3 |
| `UnitWindowIntegration` | [UnitWindowIntegration.cs](../Code/UI/UnitWindowIntegration.cs) | 单位窗 |
| `UnitWindowPowerRow` | [UnitWindowPowerRow.cs](../Code/UI/UnitWindowPowerRow.cs) | 战力行 |
| `UnitOwnStatsRows.AddRow/ClearOwnRows` | `Code/UI/UnitOwnStatsRows.cs` | 自建行 |
| `InputBlocker.ReportWindowRect` | [InputBlocker.cs](../Code/UI/InputBlocker.cs) | 输入拦截 |
| `MouseOverlayBlocker.RequestBlock/ReleaseBlock` | `Code/UI/MouseOverlayBlocker.cs` | 鼠标拦截 |
| `DSUITheme` / `DSGUISkinHelper` | `Code/UI/DSUITheme.cs` | 主题/样式缓存 |
| `UILocalization.Get/Format` | [UILocalization.cs](../Code/UI/UILocalization.cs) | 本地化 |
| `GeneIconCache` | [GeneIconCache.cs](../Code/UI/GeneIconCache.cs) | 图标缓存 |
| `PossessionGate` | `Code/UI/PossessionGate.cs` | 附身门禁 |

## 11. 常用扩展点速记

| 需求 | 改哪里 |
| --- | --- |
| 加配置项 | `default_config.json` + `DSConfigManager` 字段/回调 |
| 加状态 | `DSStatusAsset.Init` + `DSStatusManager` + 本地化 |
| 加境界 | `TraitManager` + `RealmJudge` + `RealmFeatures` + `RealmAbilities` |
| 加基因 | `ElementDef` + `GenomeLayout` + 效果/连锁/图标/本地化 |
| 加超能 | `PrototypeData_*.cs` + 组合表（可选）+ 本地化 |
| 加招式 | `CombatMoveRegistry` + `CombatBrain` 选择 + `Fx` |
| 加窗口 | `Code/UI` + `ModClass` 初始化 |
| 加灾难 | `DisasterManager` + 存档 + 特效 |
| 加兼容 | `Code/Compat` 独立类 + 检测 + 降级 |
