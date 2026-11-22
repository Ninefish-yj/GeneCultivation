# 02 Core 运行时

> `Code/Core` 是模组的骨架：配置、时间驱动、结算队列、性能治理、安全封装、状态/事件/历史/通知与通用工具。玩法层只通过这里提供的入口与预算运行。

## 1. 配置系统：`DSConfigManager` + `default_config.json`

文件：[DSConfigManager.cs](../Code/Core/DSConfigManager.cs)、[default_config.json](../default_config.json)

### 1.1 工作机制

- NML 读取 `default_config.json`，在游戏设置界面自动生成控件；
- 每项通过 `Callback: "GeneCultivationConfig:XXXCallBack"` 回写到 [DSConfigManager.cs](../Code/Core/DSConfigManager.cs) 的静态字段；
- 启动时 `DSConfigManager.LoadConfig()` 载入，`LoadCultivationConfig()` 再从 NML 配置读取并修正滑块范围。

配置共 **51 项**，主要分为：

| 分组 | 代表项 | 说明 |
| --- | --- | --- |
| 称号/光环 | `EnableTitleSuffix`、`EnableUnitAura` | 境界后缀、11 阶以上常驻浮光 |
| 自动收藏 | `AutoFavoriteTier8` ~ `AutoFavoriteTier13` | 按具体境界自动收藏 |
| 修炼开关 | `EnableAutoCultivation`、`EnableAutoAwakening`、`EnableAutoBreakthrough`、`EnableAnimalAwakening` | 自动修炼/觉醒/突破/动物觉醒 |
| 世界交互 | `EnableDisasterSystem`、`EnableVoidRifts`、`EnableRealmEvents` | 灾难、虚空裂隙、境界事件 |
| 战斗规则 | `EnableGlobalHealthSuppression`、`EnableRealmSuppression`、`EnableEnergyAbsorb`、`EnableMonolithEffect` | 治疗压制、境界压制、能量抵伤、巨石阵效果 |
| 表现 | `UiFontScale`、`EnableRichFx`、`MagicCircleStrength`、`EnableFxTiering` | 字体倍率、丰富特效、法阵强度、特效分级 |
| 性能 | `EnableDeathImmediateCleanup`、`EnablePerfProbe` | 死亡即时清理、性能探针 |
| 数值 | `CultivationRateMultiplier`、`DifficultyScale`、`MortalAwakenChance`、`MaxAwakenedRatio`、`LavaCoolYears` | 修炼倍率、难度、觉醒概率、觉醒人口上限、岩浆冷却 |
| 组织 | `EnableSectSystem` | 宗门系统总闸 |
| 信仰/殉道 | `FaithPerSaintBeliever`、`PietyGrowthMultiplier`、`MartyrFaithMultiplier`、`GodhoodFaithThreshold` | 六档信徒年产、虔诚积累快慢、殉道倍率、真神门槛（0=不限） |
| 堕圣 | `EnableApostasy`、`ApostasyFaithPenaltyRatio`、`ApostasyPietySpread`、`DivineFlawYears` | 圣徒死于神失格时的信仰倒扣、教区虔诚扩散、神性瑕疵年数 |
| UI | `EnableAbilityEnergyBar` | 单位窗超能能量条；关闭后不显示该条（旧数值行已移除，不会回退） |

### 1.2 关键参数

| 字段 | 默认 | 作用 |
| --- | --- | --- |
| `CultivationRateMultiplier` | 3.0 | 掌控度/修炼速度总倍率 |
| `DifficultyScale` | 1.0（0.5~3.0） | 深度觉醒速度、成神基因数、突破门槛 |
| `MortalAwakenChance` | 0.01 | 凡人年度觉醒基础概率 |
| `MaxAwakenedRatio` | 0.10 | 超能者占可修炼人口软上限，0=不限 |
| `EnableRealmSuppression` | true | `getHit` 当场结算跨境界真伤/减免 |
| `EnableGlobalHealthSuppression` | true | 战斗中拦截外部治疗 |
| `UiFontScale` | 1.0（1~2） | 模组 IMGUI 字体倍率（上限见 §1.3） |

> 历史坑：旧版 `default_config.json` 用了 NML 不识别的 `MinVal/MaxVal/Step`，导致滑块全被建成 0..1；启动代码会检测 `MaxFloatVal <= 1` 并重设范围（[ModClass.cs](../ModClass.cs#L393-L414)）。

### 1.3 控件类型选择（v0.59.26）

NML 只提供三种控件：`SWITCH` / `SLIDER`（`FloatVal`+`MinFloatVal`+`MaxFloatVal`）/ `TEXT`（`TextVal`，
回调收 `string`）。选型标准是**这个值能不能"拖"出来**：

| 该用 `SLIDER` | 该用 `TEXT` |
| --- | --- |
| 连续感受型倍率：难度、修炼速度、虔诚增长、法阵强度、觉醒人口占比、堕圣倒扣比例 | 本质是计数/年数/阈值：信仰阈值、殉道倍率、教区扩散点数、神性瑕疵年数、岩浆冷却年数、湍流衰减 |
| 取值范围窄（≤ 一个数量级）、默认值在区间中段 | 取值范围跨数量级（0~5000 里要 200），或需要 0.01 这种精度 |

已改为 `TEXT` 的 13 项：六档信徒年产（`FaithPer*Believer`）、`MartyrFaithMultiplier`、
`GodhoodFaithThreshold`、`MortalAwakenChance`、`ApostasyPietySpread`、`DivineFlawYears`、
`LavaCoolYears`、`TurbulenceDecayRate`。它们共用 `DSConfigManager.ParseNum`：

- 空串 / 解析失败 → 回落默认值（不抛异常，配置界面不会卡死）；
- 容忍全角句号、中文逗号、前后空格；
- 最后按 `[min,max]` 钳制，**范围只在这一处定义**（不要再在 `ModClass` 启动代码里写第二套）。

`MortalAwakenChance` 额外支持两种写法：`"2%"`（百分比）或 `"0.02"`（比例）；不带 `%` 一律按比例解析，
这样老存档里存的 `0.01` 迁移过来不会被误读成 0.01%。

**字体倍率上限**：`GeneCultivationConfig.MaxFontScale = 2f`。原因不是"照顾性能"，而是
三栏绝对布局（登神录阶位图鉴）在 2.2× 以上、窄屏下没有成立的空间——给到 5× 只会让玩家
拖到一个必然重叠的档位。所有钳制点（`UiFontScaleCallBack`、`UIScale.Factor`、
`DSGUIStylePool.BtnWidth`、`ModClass` 启动兜底）统一引用这个常量。

## 2. 时间驱动：`AnnualTickDriver`

文件：[AnnualTickDriver.cs](../Code/Core/AnnualTickDriver.cs)

- 是 `MonoBehaviour`，由 `ModClass` 挂在 `DontDestroyOnLoad` 的 GameObject 上；
- 用 `World.world.getCurWorldTime()` 累计世界时间，**1 世界年 = 60 游戏秒**；
- 时间回退（读档/切世界）时重置基准，不结算；
- 驱动四类工作：单位结算队列、年龄事件队列、全局年度管线、突破队列；
- 另有持续生命恢复表 `_regenRatePerSecond`（1 阶 0.03%/s → 13 阶 5%/s）与战斗状态清理逻辑。

### 2.1 分级调度

| 级别 | 频率 | 内容 |
| --- | --- | --- |
| S 级 | 每帧 | `PerfGovernor.Tick`、`PerfMeter.Tick`、世界时间累计、技能特效、虚拟武器延迟、单位结算/年龄队列、年度管线步骤 |
| A 级 | 每 2 帧 | 次要 UI/统计刷新 |
| B 级 | 每 0.5s | 低频维护 |
| C 级 | 每 1s | 极低频清理 |

> 高倍速（`IsHighSpeed`，>50×）下：演出与战斗 AI 全跳、粒子每 4 帧更新、年度结算改为真实时间 5s 节流、单位结算分两批轮转。

## 3. 年度结算：`AnnualTickManager`

文件：[AnnualTickManager.cs](../Code/Core/AnnualTickManager.cs)

### 3.1 公开入口

| 方法 | 用途 |
| --- | --- |
| `TriggerGlobalAnnualSettlement()` | 驱动每年调用；只做节流/标记，不做实际工作 |
| `DrainAnnualSteps(msBudget)` | 每帧按预算推进全局管线 |
| `ForceAnnualSettlement()` | 调试/按钮强制立即跑完整年（含所有活跃超能者） |
| `ExecuteUnitAnnualSettlement(actor)` | 单个单位的年度结算（被队列消费） |
| `EnqueueUnitSettlement(ids, backfill)` | 单位结算入队（门面到 `UnitSettleQueue`） |
| `FlushUnitSettlement(msBudget, hardCap=400)` | 按预算消费队列 |
| `QueueAgeTick(actor)` / `DrainAgeQueue(...)` | 年龄事件入队/消费（门面到 `AgeQueue`） |
| `ResetYearTracker()` | 读档/新世界重置年份去重 |

### 3.2 状态与调试属性

- `CurrentSpeedMultiplier`：读原版 `Config.time_scale_asset.multiplier`；
- `IsHighSpeed`：>50×，按帧缓存；
- `PendingUnitCount`、`AgeQueueCount`、`AnnualStepIndex`、`HasPendingAnnualSteps` 供调试面板显示。

### 3.3 设计要点

- **全局/单位分离**：全局只做一次性的世界级操作，单位级工作全部入队；
- **分帧管线**：7 个步骤最多每年跑一轮，避免单帧 20~100ms；
- **高倍速适配**：补做年数最多 3 年，防止「自己给自己加活」；
- **可观测**：每一步用 `PerfMeter` 归因。

## 4. 队列：`UnitSettleQueue` / `AgeQueue`

文件：[UnitSettleQueue.cs](../Code/Core/UnitSettleQueue.cs)、`AgeQueue.cs`

| 特性 | 说明 |
| --- | --- |
| 去重 | `HashSet<long>` 保证同一单位一个窗口只结算一次（避免能量/掌控度双倍） |
| 有界 | 上限 20000；溢出丢弃**最老**的一半（不是清空） |
| 预算消费 | 每帧按毫秒预算 + 硬上限 400 个；慢单位立即收手 |
| 兜底 | 预算保底 1.5ms，积压 >300/800 时加码，单帧上限 8ms |
| 可观测 | `PendingUnitCount`、`DroppedUnitSettleCount` |

## 5. 性能治理

### 5.1 `PerfGovernor`：帧健康预算曲线

文件：[PerfGovernor.cs](../Code/Core/PerfGovernor.cs)

| 参数 | 值 | 含义 |
| --- | --- | --- |
| `HealthyMs` | 16ms | ≤16ms 全速（60fps） |
| `YieldMs` | 33ms | ≥33ms 只剩兜底（30fps 以下） |
| `MaxBudgetMs` | 3ms | 健康帧每帧计算预算 |
| `MinBudgetMs` | 0.5ms | 卡顿帧下限 |
| 降档迟滞 | 4s | 避免档位边界抖动 |
| 升档 | 立即 | 恢复快 |
| 冻结检测 | 连续 2s <5fps | 保持 UltraLow 5~20s |
| 恢复缓动 | 4s | 平滑升档 |

档位：`Full / Balanced / Minimal / UltraLow`；`ProcessBudgetMs` 在 16~33ms 之间线性插值。

### 5.2 `PerfMeter` / `PerfProbe`

- `PerfMeter.Begin()/End(Section, t0)` 记录分段耗时；分节包括 `AnnualGlobal`、`AnnualAwaken`、`AnnualLava`、`AnnualProtoEvo`、`AnnualDisaster`、`AnnualTitle`、`SettleQi`、`SettleGenes`、`SettleGraph`、`SettleFeatures`、`FxCore`、`UiGui` 等；
- `PerfProbe` 默认关闭（`EnablePerfProbe`），开启后输出 `perf_log.txt`，用于定位慢单位。

### 5.3 其他性能措施

- 死亡即时清理：`EnableDeathImmediateCleanup`；
- 特效 S/A/B/C 分级：`EnableFxTiering` + [FxGovernor.cs](../Code/Combat/Fx/FxGovernor.cs)；
- 静态字典清理：`StaticDictionaryCleaner`（读档/定期）；
- 对象池：`ObjectPool`（描边光环等高频对象）；
- 按帧缓存：`IsHighSpeed`、相机缩放等热路径值。

## 6. 安全访问封装

| 类型 | 文件 | 职责 |
| --- | --- | --- |
| `Safe` | `Code/Core/Safe.cs` | `PanicMode` 熔断、`Report(tag, ex)` 统一异常上报；补丁异常不拖垮整帧 |
| `WorldSafe` | `Code/Core/WorldSafe.cs` | 世界/单位列表的空值安全访问（如 `TryGetAliveUnits`） |
| `WorldQuery` | `Code/Core/WorldQuery.cs` | 世界查询辅助（坐标/地块/邻居判断） |
| `Safe` + `BootTrace` | `Code/Core/BootTrace.cs` | 启动埋点与心跳；`SafeMode` 下跳过 `PatchAll` |
| `ActorLookup` | `Code/Data/ActorLookup.cs` | 按 ID 查找单位（走 `World.world.units.get`） |
| `SimObjectAccess` / `DSReflectionHelper` | `Code/Data`、`Code/Core` | 反射读写原版 internal 字段并缓存 `FieldInfo` |

约定：

- 所有 Harmony 补丁内部必须 `try/catch`，通过 `Safe.Report` 上报并降级；
- 热路径禁止每次 `GetField/GetMethod`，必须缓存；
- 遍历原版集合前判空，避免读档中途对象销毁导致 `Collection was modified`。

## 7. 状态系统

### 7.1 资产注册

文件：[DSStatusAsset.cs](../Code/Core/DSStatusAsset.cs)、[DSStatusRegistry.cs](../Code/Core/DSStatusRegistry.cs)

- `DSStatusAsset.Init()` 是权威注册器，实际注册 **8 个**状态（深度觉醒/失控/虚空侵蚀/根基受损/纪元主宰/虚弱期/能量生命体/维度空间）；
- `DSStatusRegistry.EnsureRegistered()` 是补丁层，补注册原版缺失的 `weakened`、`slow` 两个战斗负面状态；
- 合计 **10 个**状态资产；幂等：先 `AssetManager.status.get(id)` 判重，进程内只执行一次。

> 为什么不直接 `addStatusEffect`：原版 `addStatusEffect(id)` 在资产不存在时会静默返回 `false`，状态栏不显示、`hasStatus` 查不到。

### 7.2 状态管理器

文件：[DSStatusManager.cs](../Code/Core/DSStatusManager.cs)

| 方法 | 用途 |
| --- | --- |
| `SafeAddStatusEffect(actor, statusId, duration, addToUI)` | 安全添加状态 |
| `AddDeepAwakening(actor)` | 深度觉醒状态 |
| `AddOutOfControl(actor)` | 失控状态 |
| `AddVoidCorruption(actor)` | 虚空侵蚀 |
| `AddFoundationDamaged(actor)` | 根基受损 |
| `AddEraDominatorBuff(actor)` | 纪元主宰增益 |
| `OnAnnualTick(actor)` | 状态年度维护 |

### 7.3 与 Trait 的状态映射

文件：[TraitManager.cs](../Code/Traits/TraitManager.cs#L54-L67)（常量定义）、`RegisterAllTraits`（L103-L184，注册逻辑）

状态在模组里走两条路，**不要混用**：

1. **状态栏系统（主力）**：限时/可查询状态（深度觉醒、能力失控、能量过载、虚空侵蚀等）统一用原版 `addStatusEffect`，状态资产由 `DSStatusAsset` / `DSStatusRegistry` 提供，数据与生命周期由 `DSStatusManager` 管理（见 7.1、7.2）。这类状态**不再注册为 Trait**，源码中对应的 `RegisterStatusTrait(...)` 调用已被整段注释。
2. **Trait 身份标识（少量）**：`TraitManager` 里以 `STATUS_*` 常量集中定义了全部状态 ID（共 14 个常量，L54-L67），但 `RegisterAllTraits` 实际只把其中 4 个注册成 Trait：

   | 已注册为 Trait | 用途 |
   | --- | --- |
   | `ds_status_energy_shield` | 能量护盾（被动增益） |
   | `ds_status_body_boost` | 肉体强化（被动增益） |
   | `ds_status_energy_weapon` | 能量武器（被动增益） |
   | `ds_status_gene_mutation` | 4 阶基因突变者标志 |

   仅定义常量、**未注册**为 Trait 的：`ds_status_demonic_obsession`、`ds_status_enlightenment`、`ds_status_damaged_foundation`、`ds_status_sanctuary_avatar`、`ds_status_divine_projection`、`ds_status_divine_blessing`、`ds_status_void_corruption`、`ds_status_immortal_body`、`ds_status_divine_punishment`、`ds_status_breakthrough_momentum`（破境之势已改回原版状态栏）。

注册总量与分组：`RegisterAllTraits` 日志口径为「25 个超能 Trait（13 境界 + 11 组织 + 1 纪元主宰）」；此外还注册了 2 个觉醒数值 Trait（`TIER_AWAKENED_HEART` 觉醒之心、`TIER_GENE_RESONANCE` 基因共鸣，后者仅兼容旧存档、不再自动授予）与上表 4 个状态 Trait。全部注册由 `_registered` 保证只执行一次。

> 判据：需要被 `hasStatus` 查询、需要显示在状态栏、需要按秒倒计时的 → 走状态栏；只需要一个可持久化的身份/被动加成标记 → 走 Trait。禁止为同一语义同时注册两种。

## 8. 事件、历史与通知

### 8.1 `DSEventManager`

文件：[DSEventManager.cs](../Code/Core/DSEventManager.cs)

事件类型：`Breakthrough`、`Evolution`、`RuleBacklash`、`Awakening`、`Disaster`、`Faction`、`Divine`、`System`、`Warning`、`Error`。

```csharp
DSEventManager.RecordEvent(
    DSEventType.Breakthrough, title, desc,
    actorName, actorId, tier, actor, suppressNotification);
```

`RecordEvent` 统一写入历史并可选弹通知；突破场景常传 `suppressNotification: true` 手动控制文案。

### 8.2 `DSHistoryManager`

文件：[DSHistoryManager.cs](../Code/Core/DSHistoryManager.cs)

- 接入原版 `WorldLogAsset`，按类别分日志：`breakthrough`、`awakening`、`element`、`faction`、`disaster`、`divine`、`anomaly`、`system`；
- `LogEvent(category, title, description, actorName, color)` / `LogEventWithActor(...)`。

### 8.3 `DSNotificationManager`

文件：[DSNotificationManager.cs](../Code/Core/DSNotificationManager.cs)

- `NotifyMajor(title, desc, color)`：屏幕中央大通知；
- `NotifyInfo(message, color)`：短通知；
- `NotifyWarning(message)`：警告；
- `GetRecent(count, maxAge)`：供 UI 读取最近通知。

### 8.4 `EventHooks`

文件：[EventHooks.cs](../Code/Events/EventHooks.cs)

- `Init()`：注册世界加载/死亡钩子（防热重载重复挂载）；
- `HookActorDeath(actor)`：为单位注册死亡回调（`HashSet<long>` 去重）；
- `OnAnnualTick()`：年度清理与统计；
- `CheckAndHookNewActors()`：补挂新单位；
- 死亡回调负责**失控指数增长**（每次击杀 +2，年度大规模击杀 +5，阈值 5）。

#### 生命周期清理注册表

文件：[LifecycleRegistry.cs](../Code/Core/LifecycleRegistry.cs)

- `RegisterWorldLoaded(key, action)` / `RegisterActorDeath(key, action)`：按 `key` 幂等登记清理回调；
- `RunWorldLoaded()` / `RunActorDeath(actor)`：按登记顺序执行，每个回调独立 `try/catch`，单个失败只记 `Warning`/`Verbose`，不中断其余清理；
- `EventHooks.Init()` 负责登记内置项（年度计时、高阶位登记表、展示名缓存、基因缓存、全局统计、运行时缓存；死亡侧的静态字典清扫、活跃超能者、高阶位、展示名）；
- 新增系统只需注册回调，不必再改 `EventHooks.OnWorldLoaded` / `OnActorDeathCore`。

## 9. 通用工具

| 类型 | 文件 | 用途 |
| --- | --- | --- |
| `GeneEnergyCalculator` | `Code/Core/GeneEnergyCalculator.cs` | 基因能量公式与缓存（见下） |
| `EnergyTurbulenceCalculator` | `Code/Core/EnergyTurbulenceCalculator.cs` | 年度能量/失控/深度觉醒结算 |
| `GeneMutationSystem` | `Code/Core/GeneMutationSystem.cs` | 突破时基因突变 |
| `GeneEnergyAttributeApplier` | `Code/Core/GeneEnergyAttributeApplier.cs` | `updateStats` 时应用攻速/射程/速度加成 |
| `AutoFavoriteManager` | `Code/Core/AutoFavoriteManager.cs` | 按境界自动收藏 |
| `DSGlobalStats` | `Code/Core/DSGlobalStats.cs` | 全局统计（超能者数量、最高境界等） |
| `StaticDictionaryCleaner` | `Code/Core/StaticDictionaryCleaner.cs` | 清理长期静态缓存 |
| `LifecycleRegistry` | `Code/Core/LifecycleRegistry.cs` | 世界加载/单位死亡清理回调的登记与统一执行 |
| `ObjectPool` | `Code/Core/ObjectPool.cs` | 特效/UI 对象复用 |
| `UtilityHelpers` | `Code/Core/UtilityHelpers.cs` | 通用数学/字符串辅助 |
| `DSDebug` | `Code/Core/DSDebug.cs` | 分级日志（Verbose/Warning/Error）；Verbose 同消息 2s、全局 20 条/秒节流 |
| `DSEventTexts` | `Code/Core/DSEventTexts.cs` | 事件文案模板（先驱、突破描述等） |

### 9.1 基因能量公式

文件：[GeneEnergyCalculator.cs](../Code/Core/GeneEnergyCalculator.cs#L5-L35)

```text
基因能量 = √(超能能量) × 境界系数 × (1 + 基因加成) × 纪元乘数
```

境界系数：1/1.5/2/3/4/6/8/12/16/25/35/50/100（1~13 阶）。

属性转换系数：伤害 0.2、生命 10.0、防御 0.1、攻速 0.002、射程/速度 0.0001、突破成功率 0.02、基因崩溃率 0.01、生命恢复 0.005、基因解锁 0.001。

缓存策略：年度 Tick 计算一次写入 `custom_data_float`，战斗时直接读缓存，避免每帧开方与遍历。

## 10. 本模块的调用约定

1. 新增每帧逻辑前，先问：能否放到年度 Tick / 事件 / 队列？
2. 任何可能跨帧的状态，必须考虑读档重置（在 `OnWorldLoaded` 或各 `Init` 中）。
3. 任何补丁入口必须 `try/catch` + `Safe.Report`，返回原版默认行为。
4. 任何全局遍历必须受预算控制（`PerfGovernor` 或固定毫秒）。
5. 日志使用 `DSDebug`，避免 `Debug.Log` 刷屏；高频路径用 `Verbose` 或限频。
6. `DSDebug.Verbose` 已内置两级节流（同消息 2s、全局 20 条/秒），超额部分合并为每秒一条汇总；`Warning` 按消息 10s 节流；`Error` 不节流。
7. 关键路径的空 `catch` 不再完全静默：`ModClass` 初始化、`AnnualTickDriver` 调度、`CultivationData` 读写统一记录 `DSDebug.Verbose`。
