# 03 数据与持久化

> 模组**没有自己的单位数据库**。所有单位级数据都写进原版 `ActorData` 的通用字典容器，随世界存档一起保存；少数跨存档数据（真神圣所、神名）落在 `persistentDataPath`。

## 1. 存储模型：`ActorData.custom_data*`

原版每个 `Actor` 持有 `ActorData`，后者提供四个通用容器：

| 容器 | 类型 | 用途 |
| --- | --- | --- |
| `custom_data_string` | `Dictionary<string,string>` | 超能 id、基因编码、组织 id/名称、神名等 |
| `custom_data_int` | `Dictionary<string,int>` | 境界阶位、年份、冷却、计数、schema 版本 |
| `custom_data_float` | `Dictionary<string,float>` | 超能能量、失控指数、掌控度、缓存、亲和度 |
| `custom_data_bool` | `Dictionary<string,bool>` | 各类标记（是否在维度空间、领域激活等） |

访问入口：

- [ActorDataAccessor](../Code/Core/UtilityHelpers.cs)：反射拿到 `actor.data`（原版字段不可直接访问，按单位缓存 1 秒并加锁）；
- [CultivationData](../Code/Data/CultivationData.cs)：**唯一推荐**的业务读写层，屏蔽键名与容器差异；v0.48.0 起按域拆为 partial（`Realm`/`Gene`/`Sect`/`Dimension`/`Combat`/`Traits`），主文件保留基础读写与初始化；
- [SaveKeys](../Code/Core/Persistence/SaveKeys.cs)：核心键的唯一真源。

### 1.1 初始化与读取语义

文件：[CultivationData.cs](../Code/Data/CultivationData.cs#L52-L104)

```csharp
CultivationData.EnsureCustomDataInitialized(actor);
```

- **写入前**确保四个容器存在（null → 新建）；
- **读取路径禁止新建容器**：`custom_data_int` 为空时原版 `removeInt/checkInt` 有特殊语义，随意替换会破坏原版行为；
- 每次初始化会调用 `SaveSchema.Migrate(data)`，把旧档推进到当前版本。

### 1.2 数据访问 API 分组

| 分组 | 代表方法 | 底层键 |
| --- | --- | --- |
| 能量 | `GetEnergy/SetEnergy` | `ds_qi` |
| 境界 | `GetRealmTier/SetRealmTier/ForceRealmTier/RestoreRealmTierQuiet` | `ds_tier` |
| 失控 | `GetTurbulence/SetTurbulence`、`UpdateMaxTurbulence` | `ds_turb` |
| 掌控度 | `GetMastery/SetMastery/AddMastery/HasCompleteMastery/ResetMasteryOnBreakthrough` | `ds_mastery` |
| 深度觉醒 | `GetEnlightenmentExp/SetEnlightenmentExp`、`GetEnlightenmentDuration`、`EnlightenmentNeedFor` | `ds_enlight`、`ds_enlight_dur` |
| 缓存 | `GetGeneEnergyCache`、`GetLinkage*Cache` | `ds_ge_cache`、`ds_link_*` |
| 基因 | `GetUnlockedGenes/IsGeneUnlocked/UnlockGene`、`GetGeneExpressionLevel` | `ds_gene_unlocked`、`gc_genome` |
| 元素 | `GetUnlockedElements/IsElementUnlocked/UnlockElement/ClearElements` | 元素集合 |
| 组织 | `GetSectId/Rank/Contribution/Name/Ancestor...` | `ds_sect_*` |
| 维度 | `IsInDimensionSpace/Set...`、`GetDimensionSpaceEnergy/Level/Size` | `ds_dim_*` |
| 特殊 | `IsLifetimeBanned/SetLifetimeBan`、`IsDivineGeneUnlocked`、`GetMonolithDone`、`IsDomainActive` | 各标记键 |
| 统计 | `GetCultivationYears/AddCultivationYear`、`GetBreakthroughCount`、`GetKillsTotal`、`GetDisastersSurvived` | 统计键 |
| 兼容 | `SyncFromTraits/MigrateOldTraitIds/HasAnyModTrait` | 旧档 trait 同步 |
| 重置 | `ClearRuntimeCaches` | 读档清缓存 |

> 约束：这些方法内部只做「读字典 / 写字典 / 夹取范围」，不做业务判定；业务阈值在 `RealmJudge`、`EnergyTurbulenceCalculator` 等处。

## 2. 存档键清单

### 2.1 核心键（`SaveKeys`）

| 键 | 类型 | 含义 |
| --- | --- | --- |
| `ds_schema_version` | int | schema 版本；旧档读不到视为 0 |
| `ds_qi` | float | 超能能量 |
| `ds_turb` | float | 失控指数 |
| `ds_tier` | int | 境界阶位 |
| `ds_anchor` | float | 道心锚点 |
| `ds_domain` | bool | 领域激活 |
| `ds_sanctuary` | bool | 圣域激活 |
| `ds_in_divine` | bool | 处于神域 |
| `ds_fallen` | bool | 永久堕落 |
| `ds_enlight` / `ds_enlight_dur` | float | 深度觉醒经验 / 剩余时长 |
| `ds_last_year` | int | 上次结算年份 |
| `ds_cd_*` | int | 机制冷却标记 |
| `ds_mastery` | float | 能力掌控度 |
| `ds_pact_control` | float | 超能协定控制力 |
| `ds_ge_cache` | float | 基因能量缓存 |
| `ds_link_dmg/def/hp/skill` | float | 基因连锁加成缓存 |
| `ds_gene_unlocked` | string | 已解锁基因（序列化） |
| `gc_genome` | string | 基因组编码 |

### 2.2 其他模块自持键

| 前缀/键 | 所属 | 说明 |
| --- | --- | --- |
| `gc_genome_meta`、`gc_genome_version` | Genome | 解锁条数/填点进度/位阶种子；迁移版本 |
| `ds_prototype` | Prototype | 当前超能 id（终身锁定） |
| `ds_prototype_origin`、`ds_prototype_evolve_count`、`ds_prototype_awaken_year` | PrototypeEvolution | 超能来源、进化次数、觉醒年份 |
| `ds_affinity_*`、`ds_tagaff_*` | GeneAffinityBridge | 基因亲和度 / 标签亲和度缓存 |
| `ds_sect_*` | Sect | 组织 id/职位/贡献/传承信息 |
| `ds_dim_*` | Dimension | 维度空间能量/等级/大小/是否在空间 |

> 规则：**已发布键字符串永久冻结**（改键 = 旧档丢数据），只允许新增。新增键应集中到 `SaveKeys` 或至少在同文件顶部常量区声明。

## 3. Schema 迁移

文件：[SaveSchema.cs](../Code/Core/Persistence/SaveSchema.cs)

```csharp
public interface IDataMigration {
    int From { get; }        // 从哪个版本迁移
    string Id { get; }
    void Apply(ActorData data);
}
```

- 当前版本 `Current = 1`；
- `Migrate(data)` 读取 `ds_schema_version`，逐条执行 `From < Current` 的迁移，最后写回当前版本；
- 迁移只允许**补键/补默认值**，禁止删键/改语义；每个迁移必须幂等；版本号只增不减；
- 由 `CultivationData.EnsureCustomDataInitialized` 在每次访问前调用，覆盖读档与运行时新单位。

> 新增迁移的步骤：实现 `IDataMigration` → `SaveSchema.Register(...)` → `Current += 1` → 回归旧档。

## 4. 读档 / 新世界重置

原版 `MapBox.on_world_loaded` 通过反射挂到 `ModClass.OnWorldLoaded`（[ModClass.cs](../ModClass.cs#L335-L373)）。

### 4.1 静态运行时 → 必须重置

| 状态 | 重置方式 |
| --- | --- |
| 年度年份去重 / 驱动计时 | `AnnualTickManager.ResetYearTracker()`、`AnnualTickDriver.ResetTracker()` |
| 先驱者记录 | `RealmJudge.ResetPioneers()` |
| 纪元 | `RealmJudge.ResetEras()` |
| 宗门运行时/灭门档案 | `SectManager.Init()` |
| 维度「是否在空间」/目录 | `DimensionWorldManager.RefreshSaveKey()`、`EnsureStateMatchesWorld()` |
| 灾难 | `DisasterManager.Init()` |
| 维度居民 | `DimensionRealmManager.Init()` + `RebuildInhabitants()` |
| 境界计数缓存 | `RealmJudge.RebuildTierCountCache()` |
| 基因能量/连锁缓存 | `CultivationData.ClearRuntimeCaches()`（由相关初始化触发） |

> v0.48.0 起，`AnnualTickManager.ResetYearTracker`、`HighTierFlight.RebuildRegistry`、展示名缓存、`GenomeEffects.ClearAllCaches`、`DSGlobalStats.Reset`、`CultivationData.ClearRuntimeCaches` 由 `EventHooks` 注册到 [LifecycleRegistry](../Code/Core/LifecycleRegistry.cs)，读档时统一执行；新增系统注册即可，不必改 `EventHooks`。

### 4.2 读档后的数据修复

`OnWorldLoaded` 中按顺序执行：

1. `TrimTierOverflow()`：高阶单位超软上限时杀掉最弱者；
2. `GeneLibraryRegistrar.EnsureRegistered()`：把 35 个原素基因注册进原版基因库；
3. `TrueGodManager.RepairBrokenWorldObjects()`：剔除损坏亚种（data 为空/种族不存在）；
4. `TitleSuffixManager.SanitizeStoredNames()` / `SanitizeSubspeciesNames()`：清洗展示名污染；
5. `TrueGodManager.ReleaseOrphanDivineNames()`：释放孤儿神名；
6. `TrueGodManager.MigrateOvergodRecordsToSanctuary()`：历史超神记录迁移。

> 设计动机：原版自动存档在 `BaseSystemData.checkInit` 中遇到空 `data` 会 NRE；损坏对象必须在读档后立刻剔除。

## 5. 跨存档数据

有三类数据**不随单个世界存档**，而是跨存档共享：

| 数据 | 路径 | 管理者 |
| --- | --- | --- |
| 真神圣所 | `Application.persistentDataPath/GeneCultivation/data/true_gods_global.json` | [TrueGodManager](../Code/Realm/TrueGodManager.cs#L178-L202) |
| 神名占用表 | `.../GeneCultivation/data/divine_names.json` | [DivineNameRegistry](../Code/Realm/DivineNameRegistry.cs) |
| 先驱者记录 | `<当前存档目录>/divine_ascension_pioneers.json` | `PioneerSavePatcher` |
| 维度空间元数据 | `<存档>/GeneCultivationDim/meta.json` | `DimensionWorldManager` |

### 5.1 真神圣所

- `TrueGodData` 保存：名称/种族/境界/神名（东西方）/已解锁基因/组合/能量/掌控度/失控/深度觉醒/登神时间/起源世界/击杀数/存活年数/基因序列/特质，以及**整档快照**（`ActorSnapshot`、`SubspeciesSnapshot`、`Culture/Language/Clan`）；
- 写入采用「临时文件 + 替换」避免截断；读到损坏 JSON 时备份 `.corrupt-时间戳` 并尝试宽松反序列化；
- 关键 API：`MoveGodToSanctuary(actor)`、`ReturnGodToWorld(count)`、`EnshrineOnDeath(deadActor)`、`AutoEnshrineGod(actor)`、`IsGodPresentInWorld(god)`、`ReleaseOrphanDivineNames()`；
- 神名跨存档唯一：`DivineNameRegistry` 一旦分配即永久占用，即使读旧档也不会再分配给别人。

### 5.2 为什么神要离开世界

高境界真神若长期存在会持续影响世界（纪元、信仰、全局加成）。圣所机制把 12/13 阶单位「收走」到跨存档池，需要时再放回，既保留角色又避免世界被永久锁死。

## 6. 删除与清理

| 场景 | 处理 |
| --- | --- |
| 单位死亡 | `EventHooks` 死亡回调 + `EnableDeathImmediateCleanup` 立即清理字典缓存 |
| 单位长时间无交互 | `AnnualTickDriver.PruneCombatStates` 每 60s 清理 2 分钟无受伤记录 |
| 队列积压 | `UnitSettleQueue` 丢弃最老项并累计 `DroppedUnitSettleCount` |
| 组织全灭 | `SectManager` 写入灭门档案，50 年内可概率复燃 |
| 神名孤儿 | 读档时 `ReleaseOrphanDivineNames()` |
| 损坏亚种 | 读档时 `RepairBrokenWorldObjects()` |

## 7. 数据层开发约定

1. **不要在业务代码里直接拼 `custom_data_*` 键**：优先加 `CultivationData` 方法；
2. **读路径不要创建容器**；写路径先 `EnsureCustomDataInitialized`；
3. **浮点写入做范围夹取**（能量 ≥0、掌控度 0~100、失控 ≥0）；
4. **新增持久字段必须考虑旧档**：缺省值要在 getter 中给出，不要依赖初始化时机；
5. **跨存档数据必须显式路径 + 原子写 + 损坏恢复**；
6. **缓存不是真源**：`ds_ge_cache` 等可由年度结算重算，读档后允许失效。
