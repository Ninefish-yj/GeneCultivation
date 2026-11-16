# 12 扩展开发指南

> 面向想加内容/改机制的开发者。按「先数据、再注册、后表现、最后存档兼容」的顺序操作，可避免大多数返工。

## 1. 开发前准备

1. 配好 `refs/`（见 [10-build-deploy.md](./10-build-deploy.md#2-依赖-dllrefs)）；
2. 能成功 `dotnet build`；
3. 用 `tools/gc.ps1 -Action all` 一键编译+同步+启动；
4. 打开 `F3` 调试面板，确认年度管线、队列、性能正常。

### 1.1 三条铁律

| 铁律 | 原因 |
| --- | --- |
| **不改已发布的存档键/资产 id** | 旧档会丢数据 |
| **不在热路径（`getHit`/`updateStats`/`OnGUI`）分配/遍历** | 性能会随人口/命中数指数放大 |
| **补丁必须 `try/catch` + 返回原版行为** | 一个异常不能拖垮整局 |

## 2. 新增一个基因

### 2.1 数据

在 [ElementDef.cs](../Code/Realm/ElementDef.cs) 增加 4 个等级条目：

```csharp
new ElementInfo {
    Id = "gene_ess_crystal_1", NameZh = "晶体·Ⅰ", NameEn = "Crystal I",
    Symbol = "晶", Group = 0, Period = 23,       // 本质染色体第 23 位（注意与 SRC-α 冲突）
    UnlockType = UnlockType.Realm, UnlockParam = 4,
    EffectType = EffectType.Damage, EffectValue = 0.03f,
    EffectValues = new[] { 0.03f, 0.03f, 0.06f, 0.10f, 0.16f, 0.24f }
},
// Ⅱ/Ⅲ/Ⅳ 同 id 前缀，Period 相同，等级递增
```

注意：

- `Period` 在**同一染色体**内唯一；本质染色体 24 位已被「神创封印」占用，新增本质基因需先扩位或复用空位；
- 机制染色体只有 12 个基因位 + 6 空位；
- `EffectValues` 必须 6 档，否则回退为 `EffectValue × 层级系数`。

### 2.2 注册与效果

1. [GenomeLayout.cs](../Code/Realm/Genome/GenomeLayout.cs)：若新增位点，更新布局与容量；
2. [GeneLibraryRegistrar.cs](../Code/Realm/Genome/GeneLibraryRegistrar.cs)：确认新 id 进入原版基因库（按 35 个注册表遍历，通常无需改）；
3. 属性效果：在 [GeneStatBonus.cs](../Code/Realm/Genome/GeneStatBonus.cs) 的 `EffectType` 分支加映射；
4. 元素联动：在 [GeneElementSynergy.cs](../Code/Realm/Genome/GeneElementSynergy.cs) 加元素系；
5. 连锁：在 [GeneLinkageSystem.cs](../Code/Realm/GeneLinkageSystem.cs) 增加组合规则；
6. 图标：`GameResources/` 放同名 PNG，`GeneIconCache` 自动查找。

### 2.3 本地化

`Locales/*.json` 增加 `gene_ess_crystal_1_name` / `_desc`（9 种语言）。

## 3. 新增一个超能

### 3.1 数据

在对应 [PrototypeData_*.cs](../Code/Realm/Prototype/) 的 `List` 末尾追加：

```csharp
new PrototypeDef("crystal_blade", "晶刃", "操控晶体形成锋刃，攻击附带破甲。",
    "元素", "晶体", PrototypeTag.Burn, PrototypeTag.ArmorBreak, tier: 5),
```

- `Id` 全局唯一、小写下划线；
- `MainTag/SubTag` 优先复用现有 58 个标签；
- `Tier` 1~9 决定品质与进化链；同 `Category/SubCategory` 内品质递增自动成链。

### 3.2 本地化与检查

1. `prototype_crystal_blade_name` / `_desc`；
2. 若标签组合需要特殊反应：在 [PrototypeComboTable.cs](../Code/Realm/Prototype/PrototypeComboTable.cs) 的 `Add(...)` 增加组合与处理器；
3. 检查：`PrototypeRegistry.Get("crystal_blade")` 非空、UI 树可见、觉醒可抽到、战力/进化正常。

### 3.3 新增标签（较重）

需要同时改：

| 文件 | 改动 |
| --- | --- |
| `PrototypeTags.cs` | 枚举 + 强度/概率/上限表 |
| `PrototypeEffectEngine*.cs` | 攻击/防守分支 |
| `PrototypeComboTable.cs` | 可能的组合 |
| `GeneComboBus.cs` | 标签→本质/机制基因映射 |
| `GeneAffinityBridge.cs` | 亲和权重 |
| `CombatElementFx.cs` / `PrototypeFx.cs` | 颜色/图元 |
| 本地化 | 标签名/描述 |

> 如果只是「换皮」，绝不新增标签——复用现有标签 + 新名称/描述即可。

## 4. 新增境界

按顺序改 6 处：

1. **[TraitManager.cs](../Code/Traits/TraitManager.cs)**：加 `ds_tier_14_*` 常量、注册 Trait、`SetRealmTrait` 映射；
2. **[RealmJudge.Tiers.cs](../Code/Realm/RealmJudge.Tiers.cs) / [RealmJudge.Breakthrough.cs](../Code/Realm/RealmJudge.Breakthrough.cs)**：`_qiThresholds`、`_baseCultivationSpeed`、`_breakthroughMastery`、名额/软上限、`CanBreakthrough`/`DoBreakthrough` 分支；
3. **[RealmFeatures.cs](../Code/Realm/RealmFeatures.cs)**：`GetFeatureDescription`、`ApplyAnnualRealmFeatures`、`ApplyAllRealmFeaturesUpTo`；
4. **[RealmAbilities.cs](../Code/Realm/RealmAbilities.cs)**：新增技能条目（可选）；
5. **[GeneEnergyCalculator.cs](../Code/Core/GeneEnergyCalculator.cs)**：境界系数；
6. **本地化**：`ds_tier_14_*` 名称/描述/特色。

回归点：突破提示、战力、单位窗、图鉴、称号、纪元、名额计数、读档 `RebuildTierCountCache`。

## 5. 新增境界技能 / 主动技能

1. 在 `GameResources/Data/realm_abilities.tsv` 增加一行（`Id`、境界、冷却、能量、类型、名称/描述键或直填文本）；
   代码默认表在 [RealmAbilityTable.cs](../Code/Realm/RealmAbilityTable.cs)，文件缺失时自动回退；
2. `DSStatusAsset` 注册对应 `ds_ability_*` 状态；
3. `DSSkillEffectManager` 实现效果（伤害/治疗/控制/地形）；
4. `ActiveSkillRegistry` 注册主动技能（若需技能栏）；
5. `SkillBarHud` 检查冷却与能量；
6. `AbilityFx` 增加演出规格；
7. 本地化 + 图标。

## 6. 新增状态

1. `DSStatusAsset.Init` 注册新状态（幂等判重）；
2. `DSStatusManager` 增加 `AddXxx` 便捷方法；
3. 状态效果通过原版 status 资产/年度结算实现；
4. 若需要 Trait 身份标识，在 `TraitManager` 注册 `ds_status_*`；
5. `StatusResistPatch` 若需抗性，加新 id 分支；
6. 本地化。

## 7. 新增招式

1. `CombatMoveRegistry` 注册 `CombatMove`（id/名称/距离/倍率/标签/冷却/连段）；
2. `CombatBrain.SelectMove` 增加选择权重（境界/标签/距离）；
3. `CombatMoveDirector` 若需新动作类型，扩展命中的时间轴；
4. `CombatFx` 增加演出（可选）；
5. 数值走 `CombatBalance`，不要写死半径。

## 8. 新增窗口/页签

1. 在 `Code/UI` 新建 `MonoBehaviour`（或复用现有窗口基类）；
2. `ModClass.OnModLoad` 初始化并挂到常驻 GameObject；
3. 绘制遵循 [08-ui.md](./08-ui.md#41-imgui-硬规则)：缓存样式、`InputBlocker.ReportWindowRect`、`try/finally` 配平；
4. 数据只读 `CultivationData`/管理器；
5. 文本走 `UILocalization`；
6. 若挂单位窗，用 Postfix 并在 `OnEnable` 清理旧行（参考 `UnitWindowIntegration`）。

## 9. 新增配置项

1. `default_config.json` 增加条目，`Callback` 命名 `GeneCultivationConfig:XXXCallBack`；
2. `DSConfigManager` 增加静态字段 + 回调方法；
3. 在 `LoadConfig` 中读取并夹取范围；
4. 若影响年度结算，确保开关关闭时**完全不执行**（性能）。

## 10. 新增灾难 / 世界事件

1. `DisasterManager` 增加状态字段与年度步骤；
2. `BarrierSavePatcher`（或新的 saver patch）持久化；
3. 视觉用 `CombatFxCore` 程序化生成；
4. 历史/通知通过 `DSEventManager.RecordEvent`；
5. 读档在 `OnWorldLoaded` 重建。

## 11. 兼容其他模组

| 步骤 | 做法 |
| --- | --- |
| 检测 | 在 `Code/Compat` 新建类，`Present` 属性做程序集/类型检测，2 秒重试 |
| 隔离 | 反射调用对方 API，**禁止直接引用对方 DLL** |
| 降级 | 检测失败/异常时回退本模组默认行为 |
| 开关 | 提供独立配置项 |
| 文档 | 在 README 标注兼容范围 |

参考实现：`ZergCompat`、`WorldfallCompat`、`AssetLibraryNullGuard`。

## 12. 存档兼容清单

新增持久字段时：

- [ ] 键名加入常量区（`SaveKeys` 或模块常量）；
- [ ] 旧档缺省值在 getter 中给出；
- [ ] 若结构变化，新增 `IDataMigration` 并 `SaveSchema.Current++`；
- [ ] 读档路径不创建容器、不覆盖原版空容器语义；
- [ ] 新档 → 读档 → 再读档，数据不翻倍/不丢失；
- [ ] 跨存档字段（圣所/神名）确认路径与原子写。

## 13. 性能检查清单

- [ ] 每帧逻辑是否可改为年度/事件？
- [ ] 全局遍历是否受 `PerfGovernor` 预算控制？
- [ ] `getHit`/`updateStats`/`OnGUI` 是否零分配？
- [ ] 反射是否缓存？
- [ ] 静态字典是否可清理（读档/定期）？
- [ ] 特效是否经过 `FxGovernor` 分级？
- [ ] 高倍速（>50×）是否有降级路径？
- [ ] 新增队列是否有去重/上限？

## 14. 常见坑

| 坑 | 现象 | 正确做法 |
| --- | --- | --- |
| 直接写 `custom_data_*` | 读档丢数据/空容器语义被破坏 | 走 `CultivationData` |
| 读取时新建字典 | 原版 `removeInt/checkInt` 行为异常 | 读路径不创建容器 |
| 倍率写成乘法 | 属性指数膨胀 | 本模组约定大部分加成是**加法**，最终 `1+x` |
| 修改已有基因/超能 id | 旧档基因/超能消失 | 只新增，不重命名 |
| 在 `OnGUI` new `GUIStyle` | 每帧 GC、卡顿 | `DSGUISkinHelper` 缓存 |
| 在 `getHit` 里 `GetField` | 战场卡顿 | 启动时缓存 `FieldInfo` |
| 单位窗 Postfix 直接加行 | 切换单位后行叠加 | `OnEnable` 先 `ClearOwnRows` |
| 年度结算里遍历全图 | 每年卡死 | 入队 + 分帧预算 |
| 突破只处理目标阶 | 跳阶丢失中间机制 | `ApplyAllRealmFeaturesUpTo` |
| 补丁异常未捕获 | 整帧中断/闪退 | `try/catch` + 返回原版 |
| 技能 `getHit` 的 attacker 传 `null` | 境界压制/伤害加成为 0 | 一律传施法者 `actor` |
| 基因页同步挂载 | 上千 Graphic 卡死 | 下一帧协程 + 幂等 |
| 高倍速仍播特效 | 100× 下卡顿 | `IsHighSpeed` 跳过表现 |
| 神名可重复分配 | 跨存档重名 | `DivineNameRegistry` 持久占用 |
| 改 `SaveKeys` 字符串 | 旧档字段读不到 | 键冻结，只增不改 |

## 15. 提交前自测清单

- [ ] 新档完整走一遍：觉醒 → 修炼 → 突破 → 超能/基因 → 战斗；
- [ ] 读档后：年份、队列、缓存、宗门、维度、灾难均正常；
- [ ] 高倍速 100× 运行 5 分钟无异常；
- [ ] `F3` 无红色报错，`error_log.txt` 无新增堆栈；
- [ ] 旧档（至少上一个版本）可正常加载；
- [ ] 9 种语言 key 齐全；
- [ ] 资源图标路径正确、无 404；
- [ ] `dist/` 包内容完整。

## 16. 推荐阅读顺序

1. [01-architecture.md](./01-architecture.md) — 先建立全局图景；
2. [03-data-persistence.md](./03-data-persistence.md) — 数据怎么存；
3. [04-realm-cultivation.md](./04-realm-cultivation.md) / [05-genome.md](./05-genome.md) / [06-prototype.md](./06-prototype.md) — 三大核心；
4. [07-combat.md](./07-combat.md) — 行为如何落地；
5. [08-ui.md](./08-ui.md) — 如何展示；
6. [10-build-deploy.md](./10-build-deploy.md) — 如何发布。

## 17. 文档同步对照表

`CodeWiki/` 是静态文档，**不会随代码自动更新**。改完代码后按下表定位需要同步的文档；不确定时把 `git diff --name-only` 的结果交给维护者（或直接要求"同步 CodeWiki"）。

| 改动的代码区域 | 需要同步的文档 | 重点核对内容 |
| --- | --- | --- |
| `ModClass.cs`、`Code/Core/AnnualTickDriver.cs`、`AnnualTickManager.cs`、`PerfGovernor.cs`、`UnitSettleQueue.cs` | [01-architecture.md](./01-architecture.md)、[02-runtime-core.md](./02-runtime-core.md) | 初始化步骤、年度管线顺序、调度档位与预算 |
| `Code/Core/DSConfigManager.cs`、`default_config.json` | [02-runtime-core.md](./02-runtime-core.md)、[10-build-deploy.md](./10-build-deploy.md) | 配置项名称/默认值/数量 |
| `Code/Core/Persistence/*`、`Code/Data/CultivationData.cs`、`ActorLookup.cs` | [03-data-persistence.md](./03-data-persistence.md)、[11-api-reference.md](./11-api-reference.md) | 新增存档键（只增不改）、Schema 版本、API 签名 |
| `Code/Core/DSStatus*.cs`、`Code/Traits/TraitManager.cs` | [02-runtime-core.md](./02-runtime-core.md)（§7） | 状态资产数量、Trait 注册清单与分组 |
| `Code/Realm/*.cs`（不含 Genome/Prototype）、`RealmAbilities.cs`、`TrueGodManager.cs` | [04-realm-cultivation.md](./04-realm-cultivation.md) | 境界门槛/名额/倍率、突破条件、技能冷却与能量 |
| `Code/Realm/Genome/**` | [05-genome.md](./05-genome.md) | 基因数量、染色体布局、表达层级、落位规则 |
| `Code/Realm/Prototype/**` | [06-prototype.md](./06-prototype.md) | 超能条数/分类/标签、组合表、进化与召唤映射 |
| `Code/Combat/**` | [07-combat.md](./07-combat.md) | 战力公式、压制表、AI 门槛、招式与特效门禁 |
| `Code/UI/**`、`Locales/*.json` | [08-ui.md](./08-ui.md)、[10-build-deploy.md](./10-build-deploy.md) | 热键、窗口清单、本地化 key 数量 |
| `Code/Dimension/**`、`Code/Sect/**`、`Code/Disaster/**`、`Code/Compat/**`、`Code/Integration/**`、`Code/Patches/**` | [09-world-systems.md](./09-world-systems.md) | 维度增益、宗门职位与上限、灾难修复速率、兼容补丁点 |
| `GeneCultivation.csproj`、`mod.json`、`release.sh`、`tools/*.ps1` | [10-build-deploy.md](./10-build-deploy.md)、[README.md](./README.md) | 版本号、targetGameBuild、脚本 Action、包布局 |
| 新增公开类/方法/事件 | [11-api-reference.md](./11-api-reference.md) | 表格条目与文件链接 |
| 新增扩展类型（基因/超能/境界/技能/状态/招式/窗口） | 本文件第 2~11 节 | 步骤是否仍成立、是否有新坑 |

同步流程建议：

1. `git diff --name-only <上次文档更新点>` 列出改动文件；
2. 按上表找到对应文档，**只重读受影响模块**；
3. 改路径/行号/常量/API 名称/流程图；
4. 校验：文档内相对链接全部可解析、代码块中的键名与源码一致；
5. 在提交信息中注明"docs: 同步 CodeWiki（涉及 X/Y/Z）"。

> 行号引用是最易失效的部分。若只想低成本维护，可把行号改成"文件 + 方法名"；本套文档已尽量用方法名定位，行号仅作辅助。
