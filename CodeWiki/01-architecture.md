# 01 整体架构

> 本文描述模组的静态分层、启动生命周期、运行时主循环、年度管线与模块依赖关系。

## 1. 架构目标与硬约束

这套代码从注释与实现中可以提炼出几条贯穿全局的设计约束（源码中称为「禁令」）：

1. **不覆写原版底层**：只注册新资产（Trait/Status/Era）、监听事件、附加独立组件；数值调整以倍率与补丁为主。
2. **数据随存档**：单位数据存放在原版 `ActorData.custom_data*` 中，随世界存档持久化；读档必须重置静态运行时状态。
3. **不逐帧遍历单位**：单位为单位的计算统一放到年度 Tick 或事件回调，避免人口规模下的 O(N)/帧。
4. **性能预算优先**：年度结算、单位结算、战斗 AI、特效均按帧预算或分级调度执行。
5. **单一职责/数据与逻辑分离**：`AbilityCodexData_*.cs` 只放图鉴条目，`AbilityCodexEffect` 只放结算；`GenomeDef/Codec` 为纯数据层，`GenomeEffects` 为业务读源。
6. **存档键字符串冻结**：已发布的 `ds_*`/`gc_*` 键只允许新增，不允许改名或删除。

## 2. 分层架构

```mermaid
flowchart TB
    subgraph Entry["入口层"]
        M[ModClass<br/>OnModLoad / OnWorldLoaded]
    end

    subgraph Runtime["运行时骨架 Code/Core"]
        ATD[AnnualTickDriver<br/>每帧时间驱动]
        ATM[AnnualTickManager<br/>年度管线 + 单位结算]
        Q[UnitSettleQueue / AgeQueue]
        PG[PerfGovernor / PerfMeter / PerfProbe]
        CFG[DSConfigManager]
        ST[DSStatusManager / DSStatusRegistry]
        EV[DSEventManager / DSHistoryManager / DSNotificationManager]
        SAFE[Safe / WorldSafe / WorldQuery]
    end

    subgraph Data["数据层 Code/Data"]
        CD[CultivationData]
        AD[ActorDataAccessor]
        SK[SaveKeys / SaveSchema]
    end

    subgraph Gameplay["玩法层"]
        REALM[Realm<br/>境界/突破/技能/纪元/真神]
        GEN[Genome<br/>基因模型/编码/效果/编辑]
        PROTO[AbilityCodex<br/>396 条图鉴超能]
        TRAIT[Traits<br/>原版 Trait 注册]
        COMBAT[Combat<br/>数值/AI/招式/特效]
    end

    subgraph World["世界层"]
        DIM[Dimension 维度空间]
        SECT[Sect 宗门]
        DIS[Disaster 灾难]
        HOOK[Events 死亡/年度钩子]
        COMPAT[Compat / Integration / Patches]
    end

    subgraph UI["表现层 Code/UI"]
        TAB[单位窗集成 / 基因页签]
        WIN[图鉴 / 协定 / 维度 / 调试]
        THEME[主题 / 本地化 / 输入拦截]
    end

    M --> Runtime
    M --> Gameplay
    M --> World
    M --> UI
    ATD --> ATM
    ATM --> Q
    ATM --> REALM
    ATM --> DIS
    ATM --> DIM
    ATM --> SECT
    ATM --> HOOK
    REALM --> GEN
    REALM --> PROTO
    REALM --> TRAIT
    GEN --> CD
    PROTO --> CD
    COMBAT --> CD
    COMBAT --> PROTO
    COMBAT --> GEN
    TAB --> GEN
    TAB --> REALM
    WIN --> PROTO
    WIN --> REALM
    World --> CD
    UI --> CD
    CFG -.开关.-> Gameplay
    CFG -.开关.-> World
    PG -.预算.-> ATM
    PG -.预算.-> COMBAT
    SAFE -.空值保护.-> Runtime
```

## 3. 启动生命周期

入口是 [ModClass.cs](../ModClass.cs) 中的 `ModClass.OnModLoad()`（L40 起）。顺序如下：

| 步骤 | 动作 | 关键调用 |
| --- | --- | --- |
| 0 | 初始化反射访问器 | `ActorDataAccessor.Init()` |
| 0.1 | 载入模组配置 | `DSConfigManager.LoadConfig()`、`LoadCultivationConfig()` |
| 2 | 注册 Trait | `TraitManager.RegisterAllTraits()` |
| 2.1 | Harmony PatchAll | `new Harmony("GeneCultivation").PatchAll()` |
| 2.1.1 | 显式挂单位窗页签补丁 | `UnitWindow.OnEnable/showInfo/showStatsRows/OnDisable` 四个 Postfix |
| 2.1.2 | 显式挂基因编辑器渲染补丁 | `GeneEditor.loadGeneButtons/loadChromosomes/showGenes/...` 等 10 个前缀 |
| 2.3 | 输入拦截补丁 | `InputBlocker.Patch()` |
| 3 | 调试面板（F3） | `DebugPanel` |
| 4 | 登神录主面板（Shift+L） | `AbilityCodexPanel` |
| 4.0.0 | 超能协定法典（Shift+P） | `PactCodexWindow` |
| 4.0 | 年度 Tick 驱动 | `AnnualTickDriver` |
| 4.0.2 | 基因编辑器调试切换器（F8） | `GenomeEditorToggler` |
| 4.1 | 境界内容初始化 | `RealmEvents/RealmFeatures.Init()`（超能由图鉴体系驱动） |
| 4.2 | 神力栏 Tab 注册 | `AbilityCodexPowerTab.Register(...)` |
| 5 | 死亡事件钩子 | `EventHooks.Init()` |
| 6 | 世界观子系统 | `SectManager/DisasterManager/DimensionRealmManager/VanillaInteractionManager.Init()` |
| 6.5 | 纪元桥接 / 超神纪元注册 | `EraBridge.Init()`、`RealmJudge.RegisterTranscendentEra()` |
| 6.5.1 | 状态资产注册 | `DSStatusAsset.Init()` |
| 6.5.4 | 登神种族特质 | `TranscendentSpeciesSystem.RegisterTraits()` |
| 6.5.5 | 基因图谱节点 | `GeneGraphManager.Init()` |
| 6.5.6 | 真神跨存档系统 | `TrueGodManager.Init()` |
| 6.6 | 历史 / 通知 | `DSHistoryManager.Init()`、`DSNotificationManager.Init()` |
| 6.6.1 | 先驱者存档补丁 | `PioneerSavePatcher.Init()` |
| 6.6.2 | 宗门灭门档案补丁 | `SectArchivePatcher.Init()` |
| 6.7 | 事件管理器 | `DSEventManager.Init()` |
| 7 | 挂世界加载回调 | 反射 `MapBox.on_world_loaded += OnWorldLoaded` |
| 8 | 全局错误日志 | `Application.logMessageReceived += OnLogReceived` |

### 3.1 读档/新世界重置（`OnWorldLoaded`，L335-L373）

读档时**必须**重置的运行时状态：

- 年度 Tick 的年份去重与驱动计时（`AnnualTickManager.ResetYearTracker()`、`AnnualTickDriver.ResetTracker()`）；
- 先驱者、纪元（`RealmJudge.ResetPioneers()`、`ResetEras()`）；
- 宗门运行时与灭门档案（`SectManager.Init()`）；
- 维度目录与「是否在空间」状态（`DimensionWorldManager.RefreshSaveKey()`、`EnsureStateMatchesWorld()`）；
- 灾难、维度居民列表（`DisasterManager.Init()`、`DimensionRealmManager.Init()` + `RebuildInhabitants()`）；
- 境界计数缓存与超限裁剪（`RebuildTierCountCache()`、`TrimTierOverflow()`）；
- 注册原版基因库、修复损坏对象、清洗称号/亚种名、释放孤儿神名、迁移超神记录。

> 这套逻辑对应「不跨存档互通」约束：静态字段（队列、缓存、计数器）不随存档走，读档后由物理数据重建。

## 4. 运行时主循环

模组有两条并行的帧驱动链，互不阻塞：

### 4.1 年度/性能主循环：`AnnualTickDriver.Update()`

文件：[AnnualTickDriver.cs](../Code/Core/AnnualTickDriver.cs#L103-L260)

```mermaid
flowchart TD
    U[Update 每帧] --> P[PerfGovernor.Tick / PerfMeter.Tick]
    P --> W{World.world 已加载?}
    W -- 否 --> X[返回]
    W -- 是 --> T[累计世界时间差]
    T --> R{timeDiff < 0?}
    R -- 是 --> X
    R -- 否 --> FX[更新图鉴/战斗特效与虚拟武器延迟效果]
    FX --> CQ{单位结算队列非空?}
    CQ -- 是 --> F[FlushUnitSettlement<br/>1.5~8ms 预算]
    CQ -- 否 --> AQ
    F --> AQ{年龄事件队列非空?}
    AQ -- 是 --> D[DrainAgeQueue<br/>0.25ms 预算]
    AQ -- 否 --> Y{累计时间 ≥ 1 世界年?}
    D --> Y
    Y -- 是 --> G[TriggerGlobalAnnualSettlement<br/>只标记管线待做]
    Y -- 否 --> Z[结束]
    G --> Z
```

调度分四级（源码 L121-L260）：A 级每 2 帧、B 级每 0.5s、C 级每 1s，高倍速自动降频。世界时间回退（读档/切世界）时重置基准且不结算。

### 4.2 战斗表现循环：`CombatFxFramePatch`

文件：[CombatFxFramePatch.cs](../Code/Combat/Fx/CombatFxFramePatch.cs)

- 以 `MapBox.checkMainSimulationUpdate` 为挂载点；
- **Prefix**：击停/电影化冻结时返回 `false` 跳过世界模拟；高倍速下不跳帧（避免丢 ticks）；
- **Postfix**：按真实帧间隔驱动 `CombatFxCore`、`FxGovernor`、`CombatFxDirector`、`CombatBrain`、`DSAoEDamageManager`、`DSTerrainDestruction` 等；
- 高倍速（>50×）时跳过演出与战斗 AI，只保留核心结算。

### 4.3 其他补丁入口

| 补丁 | 目标 | 作用 |
| --- | --- | --- |
| `AnnualTickManager` 内部补丁 | `Actor.updateAge` | 年龄事件只入队，由驱动按预算消费 |
| `GeneEnergyAttributeApplier` | `Actor.updateStats` | 每次属性重建时应用基因能量加成 |
| `AbilityStatusPatch` | `Actor.getHit` | 受击演出、反震、境界压制、状态与能量结算 |
| `RealmSuppressionPatch` | `Actor.getHit`（反射解析 5/7 参数重载） | 即时境界压制 |
| `HealthSuppressionPatch` | `Actor.restoreHealth` 等 | 战斗中全局治疗压制 |
| `StatusResistPatch` | `BaseSimObject.addStatusEffect` | 状态抗性 |
| `EnergyAbsorbPatch` | 受伤入口 | 能量抵伤 |
| `OffhandAttackHook` | `CombatActionLibrary` | 副手/虚拟武器攻击 |
| `UnitWindowIntegration` / `UnitWindowPowerRow` | `UnitWindow` | 单位窗战力与境界行 |
| `InputBlocker` | `PlayerControl` / `MoveCamera` | 面板打开时拦截地图输入 |
| `ReligionKingdomlessPatch` / `ReligionDeityRowPatch` | `Religion` / `ReligionWindow` | 无国宗教、神祇行显示 |
| `TranscendentSpeciesSystem` | `UnitWindow` / `Actor` | 登神种族名与突变免疫 |
| `GeneTooltipSafetyPatch` | `Chromosome` | 基因提示空值保护 |

## 5. 年度结算管线

`AnnualTickManager` 把「每年一次」的工作拆成**全局管线**与**单位结算**两级。

### 5.1 全局管线（7 步，分帧）

代码：[AnnualTickManager.Pipeline.cs](../Code/Core/AnnualTickManager.Pipeline.cs)

| 步骤 | 方法 | 内容 |
| --- | --- | --- |
| `Misc` | `StepMisc` | 清理失效超能者 ID、补挂死亡回调、主宰存活检查、战乱/地形失控结算、`EventHooks.OnAnnualTick` |
| `Awaken` | `StepAwaken` | 凡人觉醒抽样（约 0.6% 预算/年，含软上限与抽样） |
| `Lava` | `StepLava` | 自家岩浆按年冷却为陆地 |
| `ProtoEvo` | `StepProtoEvo` | 超能概率进化（`AbilityCodexEvolution.AnnualSweep`） |
| `Enqueue` | `StepEnqueue` | 活跃超能者快照入队；高倍速分两批轮转；组织清理与兜底维护 |
| `Disaster` | `StepDisaster` | `DisasterManager.OnAnnualTick`、`DimensionRealmManager.OnAnnualTick` |
| `Tail` | `StepTail` | 基因化身/神眷清理、境界事件、称号、信仰结算、自动建宗 |

触发侧只做节流/去重（`BeginGlobalAnnualSettlement`），实际步骤由 `DrainAnnualSteps(msBudget)` 每帧按预算执行；同一年不会重复结算（`_globalSettledYear`），管线忙时最多补做 3 年。

### 5.2 单位结算

文件：[AnnualTickManager.UnitSettle.cs](../Code/Core/AnnualTickManager.UnitSettle.cs)

`ExecuteUnitAnnualSettlement(actor)` 分流：

- 凡人 → `TryAwakenSingleMortal`（补漏抽样）；
- 超能者 → `SettleSingleCultivator`：
  1. 高阶环境清理（飞行/溺水/燃烧）；
  2. `SettleAnnualQi`（能量）→ 基因能量缓存 → 基因连锁缓存；
  3. 真神在世的全局能量加成、12/13 阶地形创造、维度空间加成；
  4. `SettleEnlightenment`（深度觉醒）、`GeneStatBonus.ApplyAnnual`；
  5. `SettleAnnualMastery`（掌控度，附带基因填点进度）；
  6. `SuperpowerPact.SettleAnnual`、基因图谱解锁检查；
  7. 突破判定**只入队**（`QueueBreakthrough`），由驱动分帧做 1~2 个；
  8. 失控惩罚、境界防护兜底、状态时长、境界特色机制、称号刷新、组织贡献。

### 5.3 队列削峰

- [UnitSettleQueue.cs](../Code/Core/UnitSettleQueue.cs)：去重入队、上限 20000、溢出丢最老一半、按毫秒预算消费；
- `AgeQueue`：`updateAge` 钩子只入队，由驱动按 0.25ms 预算消费；
- 突破队列：单次突破链约 12ms，驱动每帧只执行少量。

## 6. 模块依赖矩阵

> 行 = 调用方，列 = 被依赖方（● 强依赖，○ 弱/条件依赖）。

| 模块 | Core | Data | Realm | Genome | Codex | Traits | Combat | Dimension/Sect/Disaster | UI |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| Core | — | ● | ○ | ○ | ○ | ○ | ○ | ○ | ○ |
| Data | ○ | — | | ○ | | | | | |
| Realm | ● | ● | — | ● | ● | ● | ○ | ○ | ○ |
| Genome | ● | ● | ○ | — | ○ | | | | ○ |
| Codex | ● | ● | ○ | ● | — | | ○ | | ○ |
| Traits | ● | ● | ● | | | — | | | ● |
| Combat | ● | ● | ● | ● | ● | ○ | — | | |
| Dimension | ● | ● | ○ | | | ○ | ○ | — | ● |
| Sect | ● | ● | ○ | | | ● | | | ● |
| Disaster | ● | ● | ● | | | ● | | ○ | ● |
| UI | ● | ● | ● | ● | ● | | ○ | ○ | — |

关键观察：

- **Core 不反向依赖玩法层**（只有少量条件回调），保证运行时骨架可独立测试；
- **Data 是唯一的数据真源**，玩法层不直接拼 `custom_data` 键；
- **Combat 依赖最重**：同时读境界、基因、超能、状态与特效；
- **UI 只读数据 + 调管理器**，不持有业务状态（基因页签为「纯视图」）；
- **表现层被内容层反向依赖是不允许的**：灾变/维度要播演出时只调 `Code.Core.FxBridge`
  （`RiftOpening/RiftClosing/VoidBurst/SpaceTear/ShakeOn`），具体实现在 `Combat/Fx`，
  由 `ModClass` 启动时装配——World 目录对 `Code.Combat` 的 using 已清零（v1.0.3）。

## 7. 目录与职责速查

| 目录 | 核心类型 | 职责 |
| --- | --- | --- |
| `Code/Core` | `AnnualTickDriver`、`AnnualTickManager`、`PerfGovernor`、`DSStatusManager` | 运行时骨架 |
| `Code/Data` | `CultivationData`、`ActorLookup`、`SimObjectAccess` | 单位数据读写 |
| `Code/Realm` | `RealmJudge`、`RealmFeatures`、`AbilityCodex*`、`TrueGodManager` | 境界与高阶内容 |
| `Code/Realm/Genome` | `GenomeData/Codec/Effects/Editor*` | 基因系统 |
| `Code/Realm/AbilityCodex` | `AbilityCodexDb/Identity/Affinity/Evolution` | 图鉴数据、身份、定相与进化 |
| `Code/Traits` | `TraitManager` | 原版 Trait 注册与映射 |
| `Code/Combat` | `CombatPowerCalculator`、`AbilityStatusPatch`、`CombatBrain` | 战斗与演出 |
| `Code/UI` | `UnitGeneTab`、`AbilityCodexPanel`、`DebugPanel` | 界面 |
| `Code/Dimension` | `DimensionRealmManager` | 维度空间 |
| `Code/Sect` | `SectManager` | 超能组织 |
| `Code/Disaster` | `DisasterManager` | 天地屏障/虚空裂隙 |
| `Code/Compat` | `ZergCompat`、`WorldfallCompat` | 第三方模组兼容 |

## 8. 扩展热点与风险区

| 类型 | 文件 | 风险提示 |
| --- | --- | --- |
| 突破规则 | [RealmJudge.Breakthrough.cs](../Code/Realm/RealmJudge.Breakthrough.cs) | 突破条件与基础执行链；执行/顿悟已拆至 `Breakthrough.Part1`，名额在 Tiers、纪元在 Era、觉醒在 Awakening |
| 年度管线 | [AnnualTickManager.cs](../Code/Core/AnnualTickManager.cs) | 步骤顺序有依赖（唤醒 → 入队 → 灾难 → 收尾），不可随意交换 |
| 基因编码 | [GenomeCodec.cs](../Code/Realm/Genome/GenomeCodec.cs) | 存档格式，修改必须走 `GenomeMigration` |
| 超能数据 | `AbilityCodexData_*.cs` | `sprite_NNN` 图鉴 Id 是唯一身份（`ds_codex_ability`） |
| 战斗补丁 | [AbilityStatusPatch.cs](../Code/Combat/AbilityStatusPatch.cs) | `getHit` 热路径，任何遍历/装箱都会放大到全战场 |
| 基因编辑器宿主 | [GenomeEditorHost.cs](../Code/UI/GenomeEditorHost.cs) | 大量反射原版私有字段，版本升级易碎 |
