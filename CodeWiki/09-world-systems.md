# 09 世界系统（维度 / 宗门 / 灾难 / 事件 / 兼容）

> 这些系统把个人修炼扩展为「世界级」玩法：维度空间提供高阶增益，宗门组织人口，灾难给世界施加压力，事件钩子驱动因果，兼容层保证与其他模组共存。

## 1. 维度空间

### 1.1 定位

`Code/Dimension` 早期实现是「第二张地图 + 存档热切换」，因单位丢失/维护成本高已在 v0.27.0 **整体废弃**。现在维度空间是**位面增益场**：

- 不切图、不备份、不重建化身；
- 单位登记为「空间成员」后，在主世界内享受空间增益；
- 空间等级/能量/主人/封禁/成员/倍率随**主存档**持久化。

### 1.2 `DimensionRealmManager`

文件：[DimensionRealmManager.cs](../Code/Dimension/DimensionRealmManager.cs)

| 状态 | 说明 |
| --- | --- |
| `_realmLevel` | 空间等级（起始 1） |
| `_realmEnergy` | 空间能量 |
| `_realmSize` | 空间大小（起始 100） |
| `_ownerId / _ownerName` | 空间主人（第一个进入的真神） |
| `_cultivationBonus` | 主宰调控的修炼倍率（0.5~3.0） |
| `_bannedIds` | 被主宰封禁的单位 |
| `_memberIds` | 空间成员（去空间才随行；退出主世界只清「当前在空间」标记，成员身份保留） |

能量收支（每年）：

| 项 | 数值 |
| --- | --- |
| 基础恢复 | +10 |
| 每位居民贡献 | +50 |
| 主宰额外注入 | +500 |
| 每级维持成本 | -100 |
| 修炼加速消耗 | 每人 -50 |
| 空间内失控消解 | -15/年（由失控结算处理） |

关键 API：

```csharp
DimensionRealmManager.Init();
DimensionRealmManager.RebuildInhabitants();  // 从存档标记重建居民列表
DimensionRealmManager.AddMember(id) / IsMember(id) / GetMemberIds();
DimensionRealmManager.LoadMetaFromDisk() / SaveMetaToDisk();
```

### 1.3 `DimensionWorldManager`（兼容壳）

文件：[DimensionWorldManager.cs](../Code/Dimension/DimensionWorldManager.cs)

- `IsInDimensionWorld => false`；
- `RefreshSaveKey() => false`、`EnsureStateMatchesWorld()`、`TickPendingSave()` 全部安全空实现；
- 仅保留 `MetaFilePath`（当前主存档目录下的 `GeneCultivationDim/meta.json`，回退 `persistentDataPath/GeneCultivation/dim_meta.json`）与地形解析等少量 API。

### 1.4 存档目录

```text
<主存档目录>/
└── GeneCultivationDim/
    └── meta.json      # Level/Energy/Size/Owner/Banned/Members/Bonus
```

> 回退路径：`persistentDataPath/GeneCultivation/dim_meta.json`。

> 读档时 `OnWorldLoaded` 清「当前在空间」标记并 `RebuildInhabitants()`，防止主世界「看不见、放不出」。

## 2. 宗门（超能组织）

文件：[SectManager.cs](../Code/Sect/SectManager.cs)

### 2.1 数据模型

```csharp
class SectData {
    string Id, Name;
    long MasterId;             // 首领
    int FoundingYear;
    List<long> MemberIds;
    float TotalContribution;
    int HeritageGen;           // 届数（首领换届 +1）
    string AncestorName;       // 创始人
    int AncestorTier;
    int Breaks, BreakYear;     // 传承断裂次数/最近年份
}
```

### 2.2 职位体系（11 级）

`None(0)`、`Probationary(1)` 见习、`Member(2)` 正式、`Senior(3)` 资深、`Captain(4)` 队长、`Commander(5)` 指挥官、`Leader(6)` 领袖、`DeputyLeader(7)` 副领袖、`Guardian(8)` 守护者、`Advisor(9)` 顾问、`Heritor(10)` 继承者、`Founder(11)` 创始人。

### 2.3 运行规则

| 规则 | 数值 |
| --- | --- |
| 总开关 | `EnableSectSystem`（关闭后不创立/招募/结算/清理，UI 隐藏，数据保留） |
| 加入门槛 | 已觉醒且 ≥3 阶 |
| 组织人数上限 | 50 |
| 加入概率 | `0.3 + tier×0.07`（3 阶 51%，13 阶必进） |
| 创立概率 | `0.03 + tier×0.02`（3 阶 9%，13 阶 29%） |
| 组织名 | 全局去重（现存 + 灭门档案 + 已用名） |
| 首领陨落 | 从管理职位/高境界/资深成员中推举继任，`HeritageGen +1` |
| 传承断裂 | 无合格继任者时 `Breaks +1`，记录 `BreakYear` |
| 全灭档案 | 保留 **50 年**，新组织 **30%** 概率继承（死灰复燃） |

### 2.4 持久化

- 组织数据**不集中存储**，而是拆散在成员单位上（`ds_sect_*`）：id/职位/贡献/名称/创立年/创始人/届数/断裂信息；
- 读档时 `Init()` → `RebuildFromActors()` 从存活单位重建；
- 首领缺失时从成员恢复名称并推举临时首领；
- `SectArchivePatcher` 把灭门档案额外写入存档目录，防世界文件丢失。

### 2.5 贡献与收益

- 年度结算 `AddSectContribution`；
- 职位提供能量/修炼加成（2%~18%）；
- 贡献用于晋升与组织传承。

## 3. 灾难系统

文件：[DisasterManager.cs](../Code/Disaster/DisasterManager.cs)

### 3.1 天地屏障

- 全局完整度 `_barrierIntegrity`（0~100）；
- 每年按 `CalculateBarrierDecay()` 衰减（与高失控单位/虚空污染相关）；
- 衰减 <0.5 且未满时自然恢复 +0.3/年；
- 8 阶+ 主动修复：`0.04 × (tier-7) / 人 / 年`（源码注释写 0.1，实际实现为 0.04）；
- 屏障破碎且衰减无法压制时触发「天地狂乱」：高阶超能者互相仇恨残杀，直到屏障恢复增长。

### 3.2 虚空裂隙

| 参数 | 值 |
| --- | --- |
| 开始生成阈值 | 屏障 <80% |
| 危险阈值 | 屏障 <30%（生成率 ×2） |
| 同时存在上限 | 10 |
| 生成概率 | `(80-完整度)/80 × 0.3`，真神在世 ×0.8 |
| 单条裂隙 | 强度/生成年/持续年/脉冲间隔/修改地块记录 |
| 伤害 | 每年对附近单位结算 |
| 消散 | 恢复原始地形 |

- `BarrierSavePatcher` 把屏障状态写入存档；
- 裂隙视觉为程序化虚空旋涡 + 紫黑能量喷涌，实现在 `Code/Combat/Fx/Effects/VoidRiftFx.cs`；
- 灾变侧不直接引用特效命名空间：裂隙生成/消散只发 `Code.Core.FxBridge`（`RiftOpening/RiftClosing/VoidBurst`），
  由 `ModClass` 启动时把表现层实现装配进来——缺表现层时只剩数据流转，逻辑不受影响。

### 3.3 开关

`EnableDisasterSystem`（总开关）、`EnableVoidRifts`（裂隙）。

## 4. 事件与死亡钩子

文件：[EventHooks.cs](../Code/Events/EventHooks.cs)

| 机制 | 说明 |
| --- | --- |
| `Init()` | 注册世界加载回调（`_worldLoadedHooked` 防热重载重复挂载） |
| `HookActorDeath(actor)` | 为单位挂死亡回调，`HashSet<long>` 去重 |
| `OnActorDeath` | 失控指数 +2/击杀；年度大规模击杀（≥5）额外 +5；触发宗门首领继任/神名释放等 |
| `CheckAndHookNewActors()` | 补挂新单位（年度/新世界） |
| `OnAnnualTick()` | 年度清理与统计 |
| 字段缓存 | 反射 `(Type, fieldName) → FieldInfo` 缓存，死亡风暴下避免重复查找 |

## 5. 兼容层

### 5.1 虫族（Zerg）

文件：[ZergCompat.cs](../Code/Compat/ZergCompat.cs)

- **识别方式修正**：虫族资产 id 是 `Larva/Drone/Zergling…`（无 `zerg_` 前缀），旧前缀判断永远失败；
- 现用三重判定：资产 id 白名单 + `kingdom_id_wild == "Zerg"` + 特质含「异虫」；
- `AllowAwaken` 独立开关；`DefaultElement` 给虫族默认元素；`Apply()` 注册兼容资产与特质；
- `ZergAssetPool` / `ZergEvolution` 提供虫族资产池与进化支持。

### 5.2 Worldfall（3D 第一人称附身模组）

文件：[WorldfallCompat.cs](../Code/Compat/WorldfallCompat.cs)、[WorldfallBridge.cs](../Code/Integration/WorldfallBridge.cs)

- 闭源 DLL，无公开 API；
- **能做**：自动检测（2 秒重试，因 NML 加载顺序）；3D 模式下屏蔽本模组屏幕层（Cine）特效；保留世界状态类表现（地形/原版天灾/数值/状态）；
- `WorldfallBridge`：检测到后把图鉴技能注入 Worldfall 魔法面板（`OpenMagicPanel/ClosePanel`）；
- `WorldfallSkillRegistry`：技能映射注册。

### 5.3 AssetLibrary

- [AssetLibraryNullGuard.cs](../Code/Compat/AssetLibraryNullGuard.cs)：资源库空值保护，防第三方资产缺失导致 NRE。

## 6. 原版宗教 / 信仰

| 文件 | 职责 |
| --- | --- |
| `Patches/ReligionKingdomlessPatch.cs` | 无王国单位也能创教：接管 `Religion.newReligion` 的「无王国」分支，自行填 `creator_kingdom_*` 并调用原版 `generateNewMetaObject/generateName` |
| `Patches/ReligionDeityRowPatch.cs` | 宗教窗口神祇行显示模组神名/境界 |
| `Realm/VanillaInteractionManager.cs` | 11 阶+ 自动创建宗教、信仰结算、与原版文明互动 |
| `ReligionRecallRite.cs` | 宗教召回仪式（圣所神回归） |

宗教是 11 阶+ 单位「立教」的载体，也是真神回归世界的主要入口之一（`TrueGodManager.ReturnGodToWorld`）。

## 7. 特质同步与其它补丁

| 文件 | 作用 |
| --- | --- |
| `Patches/TraitSyncPatches.cs` | 旧档 Trait id 迁移、模组 Trait 与原版特质同步 |
| `Patches/ReligionKingdomlessPatch.cs` | 无国创教 |
| `Dimension/BarrierSavePatcher` | 屏障状态随档 |
| `Sect/SectArchivePatcher` | 灭门档案随档 |
| `Realm/PioneerSavePatcher` | 先驱者记录随档 |
| `UI/FavoritesDedupPatch` | 原版收藏列表去重 |

## 8. 系统耦合图

```mermaid
flowchart LR
    RE[境界/真神] --> SECT[宗门]
    RE --> DIM[维度空间]
    RE --> REL[宗教]
    RE --> DIS[灾难屏障]
    DEATH[死亡钩子] --> TURB[失控指数]
    TURB --> DIS
    TURB --> BR[突破失败风险]
    SECT --> TITLE[称号后缀]
    DIM --> CULT[修炼加成]
    DIS --> RIFT[虚空裂隙]
    RIFT --> FX[程序化特效]
    COMPAT[兼容层] -.可选.-> ALL[全部系统]
```

## 9. 扩展指南（摘要）

- **新灾难**：在 `DisasterManager` 增加状态 + 年度步骤 + 存档字段 + 视觉；
- **新组织职位**：`SectRank` 加枚举值（不要改旧值），补晋升/加成分支与本地化；
- **新维度规则**：改 `DimensionRealmManager` 常量（收支/倍率/上限），元数据结构变更要兼容旧 `meta.json`；
- **第三方模组兼容**：独立 `Compat` 类 + `Present` 检测 + 失败安全降级，禁止硬引用对方 DLL；
- **新宗教交互**：优先在 `VanillaInteractionManager` 内扩展，不改原版 `Religion` 数据语义。
