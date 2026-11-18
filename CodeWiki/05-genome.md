# 05 基因系统（Genome）

> 基因系统是模组的「底层设计图」：35 个原素基因决定超能是什么、属性怎么长、战斗标签如何组合，并在单位窗里用原版染色体编辑器可视化。

## 1. 基因构成

定义：[ElementDef.cs](../Code/Realm/ElementDef.cs)

| 分类 | 数量 | 说明 |
| --- | --- | --- |
| 本质基因（Essence） | 22 种 × 4 级 = 88 | 火/水/风/雷/冰/土/木/光/暗/金/精神/时空/血肉/机械/命运…，决定「是什么」 |
| 超能本源基因 | 1（`gene_super_source`，SRC-α） | 觉醒定相时自动解锁，生命染色体第 23 位 |
| 机制基因（Mechanism） | 12 种 × 4 级 = 48 | 决定「怎么打」：连锁、吸血、护盾、闪避、反制等 |
| 起源基因 | 1（`gene_cell_division`） | 觉醒必得，一切能力的根源 |
| 合计条目 | **138** | 34 种基因 × Ⅰ~Ⅳ 级 + 本源 + 起源 |

基因 ID 规则：

- `gene_ess_*`：本质基因（如 `gene_ess_fire_1` ~ `gene_ess_fire_4`）；
- `gene_mech_*`：机制基因；
- `gene_super_source`：超能本源；
- 旧 `gene_*` 命名在 v0.26.0 全部作废（不兼容旧档）。

每个 `ElementInfo` 字段（[ElementDef.cs](../Code/Realm/ElementDef.cs#L26-L47)）：

| 字段 | 含义 |
| --- | --- |
| `Id / NameZh / NameEn / Symbol` | 标识与展示 |
| `UnlockType / UnlockParam / UnlockHint*` | 解锁方式（无/击杀/修炼/境界/图谱…） |
| `EffectType / EffectValue` | 基因效果类型与基准值 |
| `EffectValues[6]` | 机制基因的 6 档强度曲线（表达层级 0~5） |
| `Group` | 0=本质，1=机制 |
| `Period` | 染色体内位点序（1 起） |

## 2. 染色体布局

文件：[GenomeLayout.cs](../Code/Realm/Genome/GenomeLayout.cs)

固定 **2 条**原版染色体（不新建资产）：

| 染色体 | 原版型别 | 位点数 | 布局 |
| --- | --- | --- | --- |
| 本质染色体 | `chromosome_medium` | 24 | 1~22 本质基因；23 超能基因 α；24 神创封印位（虚空，不可放置） |
| 机制染色体 | `chromosome_small` | 18 | 1~12 机制基因；13~18 空置 |

- 位点 = 基因 `Period - 1`（与原版 6 列网格、`Chromosome.getXYFromIndex` 一致）；
- 空位点、扩增位点（super）、虚空位点（void）是三种特殊状态；
- v0.39.44 起支持**按亚种染色体结构动态对齐**：亚种突变出新位点/换种族时，下次读取自动补空位、不动已有基因。

## 3. 存储与编码

### 3.1 存储键

文件：[GenomeData.cs](../Code/Realm/Genome/GenomeData.cs#L20-L25)

| 键 | 类型 | 含义 |
| --- | --- | --- |
| `gc_genome` | string | 主数据：染色体编码 |
| `gc_genome_meta` | string | 元数据：`解锁条数;填点进度;位阶种子` |
| `gc_genome_version` | string | 迁移版本（当前 `3`） |

另有旧键保留兼容：`ds_gene_unlocked`（图谱源）、`ds_elem_unlocked`（业务源）、`gene_expr_{id}`（表达层级）。

### 3.2 编码格式

文件：[GenomeCodec.cs](../Code/Realm/Genome/GenomeCodec.cs#L5-L13)

```text
gc_genome = "条1编码|条2编码|..."
每条      = "type@locus1,locus2,...@superIdx1;idx2@voidIdx1;idx2"
type      = b(大) / m(中) / s(小)
locus     = "empty" 或 "geneId:exprLevel"（如 "gene_ess_fire_3:2"）
```

健壮性约定：

- 解码 `try/catch`，损坏片段直接丢弃，不炸档；
- 条数上限 8、单条位点上限 64；
- 检查失败整体重置为空基因组（记录警告）。

## 4. 表达层级

文件：[GeneExpressionSystem.cs](../Code/Realm/GeneExpressionSystem.cs#L38-L60)

| 层级 | 名称 | 效果倍率 |
| --- | --- | --- |
| 0 | 沉默 | ×0 |
| 1 | 低表达 | ×0.25 |
| 2 | 中表达 | ×0.5 |
| 3 | 高表达 | ×1.0 |
| 4 | 过表达 | ×1.5 |
| 5 | 突变 | ×2.0 |

- 默认落位表达为 **1**（不能为 0，否则基因进位点反而零加成）；
- 表达层级优先取位点值，回退旧键 `gene_expr_*`；
- 写入时**双写**（位点 + 旧键），保证旧 API 调用方仍工作。

## 5. 效果聚合

### 5.1 有效基因集

文件：[GenomeEffects.cs](../Code/Realm/Genome/GenomeEffects.cs#L22-L70)

```text
有效基因 = 位点基因（按位点序） ∪ 待挂基因（已激活但未入位点，按激活序）
```

- 提供 `GetEffectiveGeneIds`、`GetExpressionLevel`、`GetGroupGeneCount`、`CountGenesOfType` 等统一入口；
- **2 秒 TTL 缓存** + 写入口显式失效（`InvalidateCache`），避免 `getHit` 热路径反复分配容器；
- 读档/换世界调用 `ClearAllCaches()`，防止跨档串数据。

### 5.2 属性加成

文件：[GeneStatBonus.cs](../Code/Realm/Genome/GeneStatBonus.cs)

- 按表达层级缩放静态 `base_stats`（低表达减、高表达加）；
- 每个属性有**总上限**，防止叠满 35 基因后数值失控；
- 只通过 `SimObjectAccess.TryAddStat` 修改原版属性，不改写基因资产；
- `ApplyAnnual(actor)` 每年校正一次，`Forget/ClearAll` 清理缓存。

### 5.3 元素伤害联动

文件：[GeneElementSynergy.cs](../Code/Realm/Genome/GeneElementSynergy.cs#L6-L51)

```text
攻击者主元素 = 其最高等级的本质基因系
该系基因等级 → 全攻击伤害加成：
  Ⅰ +10% / Ⅱ +25% / Ⅲ +45% / Ⅳ +80%
```

- 按单位缓存 2 秒；
- 觉醒同系超能时产生 ×1.5 双向联动（基因 ↔ 超能）。

### 5.4 连锁组合

文件：[GeneLinkageSystem.cs](../Code/Realm/GeneLinkageSystem.cs)

- `CheckAllLinkages(actor)`：扫描已激活基因，匹配组合规则，产出 `DynamicLinkage`；
- 结果汇总为伤害/防御/生命/技能伤害加成，并写入 `ds_link_*` 缓存；
- 已激活组合数量还提供能量恢复加成（每组合 +2%，上限 +50%）；
- `GetLinkageHintsForGene` 给 UI 显示「这个基因能参与哪些组合」。

### 5.5 基因图谱

文件：[GeneGraphManager.cs](../Code/Realm/GeneGraphManager.cs)

- `Init()` 按境界注册节点（`GeneNode`）；
- `CalculateEffects(actor)` 汇总当前解锁节点效果（修炼速度、属性等）；
- `AreAllCoreNodesUnlocked` / `GetRequiredElementsForTier` 提供突破与 UI 判定；
- 图谱节点是「基因解锁条件」的展示层，核心节点限制已在 v0.41.1 从突破条件中移除。

## 6. 基因的获得与成长

### 6.1 激活来源

| 来源 | 入口 |
| --- | --- |
| 觉醒 | 必得 `gene_cell_division`；5% 额外随机低阶基因 |
| 年度突变 | `GeneMutationSystem`（按概率激活新基因/提升表达） |
| 突破突变 | `GeneMutationSystem.MutateOnBreakthrough`（消耗能量） |
| 基因图谱 | 节点解锁写 `ds_gene_unlocked` |
| 登神/神创 | 10 阶+ 补神创基因（独立加成体系） |
| 维度/事件 | 特定事件与维度奖励 |

### 6.2 修炼填点

文件：[GenomeCultivationProgress.cs](../Code/Realm/Genome/GenomeCultivationProgress.cs)

- **复用年度修炼产出**（不另造数值），累积 `gc_fill_progress`；
- 填满 1 格需求 = 当前境界年产出 × 基准年数 ×（1 + 0.2 × 已填格数）；
- 填满后把「待挂基因」按分组放入对应染色体的空位点；
- 位点满时基因留在待挂队列，等待扩增/换位。

### 6.3 位点突变

文件：[GenomeMutation.cs](../Code/Realm/Genome/GenomeMutation.cs)

- `SyncAfterMutation(actor)`：突变激活后立即尝试入位点（有空位直接挂载，否则留待填点）；
- 提供位点表达突变的读写辅助，保持与旧突变系统兼容。

## 7. 存档迁移

文件：[GenomeMigration.cs](../Code/Realm/Genome/GenomeMigration.cs)

旧格式：

- `ds_elem_unlocked`：业务真实源（觉醒/突变/登神/图谱窗口写）；
- `ds_gene_unlocked`：图谱兜底源；
- `gene_expr_{id}`：表达层级。

迁移策略：

1. 合并两个来源 → 有效基因集；
2. 按 `GenomeLayout` 落入两条染色体（本质→medium、机制→small）；
3. 写入 `gc_genome` + `gc_genome_meta`，并写 `gc_genome_version=3`；
4. **保留旧键**（P4 退役前不删），调用方通过 `GenomeEffects` 兼容垫片读取；
5. 惰性迁移：单位首次被访问时执行，绝不在加载全图时全量迁移；
6. 幂等：重复迁移结果一致。

## 8. 基因编辑器（UI 侧）

这块是「复用原版亚种基因编辑器」的高风险集成，采用四层结构：

```mermaid
flowchart LR
    TAB[单位窗 Genetics 页签] --> HOST[GenomeEditorHost<br/>克隆原版 GeneEditor]
    HOST --> SES[GenomeEditorSession<br/>门禁 + 目标单位 + 数据源]
    SES --> BRIDGE[GenomeEditorBridge<br/>Harmony 接管 6+ 方法]
    BRIDGE --> VAN[原版 GeneEditor 渲染]
    HOST -.失败回退.-> FALLBACK[UnitGeneTabPanel<br/>自绘只读视图]
    SES --> DATA[GenomeData.GetChromosomes]
```

| 层 | 文件 | 职责 |
| --- | --- | --- |
| 宿主 | [GenomeEditorHost.cs](../Code/UI/GenomeEditorHost.cs) | 克隆 `subspecies` 预制体中的 Genetics 页签，剥离 Window 基类，协程挂载到单位窗容器；幂等/防重入/失败回退 |
| 会话 | [GenomeEditorSession.cs](../Code/Realm/Genome/GenomeEditorSession.cs) | `Active` 门禁、`TargetActor`、`CurrentNucleus`；`SetTarget/EndSession` |
| 桥接 | [GenomeEditorBridge.cs](../Code/Realm/Genome/GenomeEditorBridge.cs) | Harmony Prefix 接管 `loadChromosomes`、`loadGeneButtons`、`showGenes`、`chromosomeUpdatedEvent` 等；`IsActive=false` 时完全走原版 |
| 回退 | `UnitGeneTabPanel` | 克隆失败时自绘基因页（不空屏） |

为什么这么复杂：

- 原版 `GeneEditor` 是亚种编辑器的一部分，直接实例化会因依赖 `SubspeciesWindow` 而 NRE；
- 挂载会创建上千个 Graphic，同步执行会卡死/闪退，因此必须**下一帧协程**执行；
- 同一个单位重复调用必须提前返回，否则窗口刷新会反复重建；
- `Active` 门禁保证玩家编辑亚种时零污染。

调试：`F8`（[GenomeEditorToggler](../Code/Realm/Genome/GenomeEditorToggler.cs)）可强制接管预览；`GenomeBridgeDiag` 显示最近一次桥接状态。

## 9. 与其他系统的接口

| 系统 | 交互 |
| --- | --- |
| 境界/突破 | 读取本质/机制基因数量作为突破条件；突变在突破时发生 |
| 超能 | 超能 = 1 本质 + 1 机制（22×12=264 组合）；觉醒按基因亲和从 396 条图鉴中定相，同系 1→6 阶进化 |
| 战斗 | `GeneElementSynergy` 提供伤害倍率；`GeneLinkageSystem` 提供连锁加成；`getHit` 读取缓存 |
| 属性 | `GeneStatBonus` 在 `updateStats`/年度校正属性 |
| UI | 基因页签、提示、图标（[GeneIconCache](../Code/UI/GeneIconCache.cs)） |
| 原版 | 35 基因注册进 `AssetManager.gene_library`（[GeneLibraryRegistrar](../Code/Realm/Genome/GeneLibraryRegistrar.cs)），原版选择器可直接显示/拖拽 |

## 10. 扩展指南（摘要）

新增一个基因：

1. 在 `ElementDef` 增加 4 个等级条目（`Period` 唯一、`Group` 正确、`EffectValues` 6 档）；
2. 若需解锁条件，补 `UnlockType/UnlockParam` 与提示；
3. 同步 `GenomeLayout`（若新增位点，注意 24/18 容量与封印位）；
4. 在 `GeneLinkageSystem` 增加组合规则（可选）；
5. 在 `GeneElementSynergy` 增加元素系映射（若为本质元素）；
6. 本地化 key（`gene_*`）；
7. **不要改已有基因 id**，否则旧档丢基因。

新增机制基因的强度曲线时，务必填写 `EffectValues[6]`，否则会回退为 `EffectValue × 层级系数`。

详细步骤见 [12-extension-guide.md](./12-extension-guide.md)。
