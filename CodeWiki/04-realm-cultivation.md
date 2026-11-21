# 04 境界与修炼体系

> 境界是本模组的主干成长线：**觉醒 → 13 阶突破 → 登神/超神**。它把基因、超能、战斗、宗教、维度、称号与跨存档机制全部串起来。

## 1. 13 阶总览

定义位置：

- Trait ID 常量：[TraitManager.cs](../Code/Traits/TraitManager.cs#L18-L48)
- 能量门槛：[RealmJudge.cs](../Code/Realm/RealmJudge.cs#L46-L61)
- 倍率系数：[GeneEnergyCalculator.cs](../Code/Core/GeneEnergyCalculator.cs)
- 阶位名额：[RealmJudge.Era.cs](../Code/Realm/RealmJudge.Era.cs#L29-L34)
- 称号显示名：[Locales/cz.json](../Locales/cz.json)（`ds_tier_XX_*`）

| 阶 | 游戏内称号 | 机制名 | Trait ID | 能量门槛 | 战力系数 | 世界名额 | 基础修炼/年 |
| --- | --- | --- | --- | --- | --- | --- | --- |
| 1 | 觉醒 | 超能者 | `ds_tier_01_awakened` | 100 | ×1 | 不限 | 3 |
| 2 | E级 | 共振者 | `ds_tier_02_initiate` | 500 | ×1.5 | 不限 | 17 |
| 3 | D级 | 强化者 | `ds_tier_03_refined` | 2,500 | ×2 | 不限 | 83 |
| 4 | C级 | 突变者 | `ds_tier_04_transformed` | 12,000 | ×3 | 不限 | 400 |
| 5 | B级 | 调控者 | `ds_tier_05_controller` | 60,000 | ×4 | 不限 | 2,000 |
| 6 | A级 | 场域者 | `ds_tier_06_domain` | 300,000 | ×6 | 不限 | 10,000 |
| 7 | S级 | 具象者 | `ds_tier_07_materialized` | 1,500,000 | ×8 | 不限 | 50,000 |
| 8 | 称号级 | 干涉者 | `ds_tier_08_lawbearer` | 7,000,000 | ×12 | 不限 | 230,000 |
| 9 | 天灾级 | 解析者 | `ds_tier_09_originator` | 30,000,000 | ×16 | 不限 | 1,000,000 |
| 10 | 使徒级 | 破界者 | `ds_tier_10_realmbreaker` | 120,000,000 | ×25 | **64** | 4,000,000 |
| 11 | 登神级 | 圣所之主 | `ds_tier_11_sanctuary` | 450,000,000 | ×35 | **16** | 15,000,000 |
| 12 | 真神级 | 飞升者 | `ds_tier_12_ascended` | 1,500,000,000 | ×50 | **7** | 50,000,000 |
| 13 | 超神 | 真神 | `ds_tier_13_truegod` | 5,000,000,000 | ×100 | **3** | 166,000,000 |

补充规则：

- 能量上限 = 当前阶门槛 × 10（12 阶及以上无上限）；
- 名额满时，后来者可「挑战上位」随机击杀同阶一人腾位（[EnsureTierSlot](../Code/Realm/RealmJudge.Tiers.cs#L184)）；
- 世界容量按软上限修剪：超过上限 +3 时杀最弱者（[TrimTierOverflow](../Code/Realm/RealmJudge.Tiers.cs#L41)）。

## 2. 觉醒流程

### 2.1 谁会觉醒

`CanAwaken(actor)`（[RealmJudge.Awakening.cs](../Code/Realm/RealmJudge.Awakening.cs#L20-L34)）：

- 智慧人形生物 → 可觉醒；
- 动物 → 受 `EnableAnimalAwakening` 控制；
- 虫族（Zerg 模组）→ 由 `ZergCompat.AllowAwaken` 独立控制；
- 船/树/石/建筑等非生物 → 永不。

年度侧（`StepAwaken`）：

- 每年按人口抽样（约 0.6% 候选池），单个单位基础概率 `MortalAwakenChance`（默认 1%）；
- 受 `MaxAwakenedRatio`（默认 10%）软上限约束；达到上限后概率大幅降低而非完全停止；
- 高倍速下按真实时间节流。

### 2.2 `AwakenMortal(actor)` 副作用链

文件：[RealmJudge.Awakening.cs](../Code/Realm/RealmJudge.Awakening.cs#L37-L186)

```mermaid
flowchart TD
    A[CanAwaken 通过] --> B[按虫族种族推断初始阶位]
    B --> C[SetRealmTier 1 / 能量=100 / 掌控度=0]
    C --> D[TraitManager.SetRealmTrait 1]
    D --> E[解锁 gene_cell_division<br/>觉醒根本基因]
    E --> F[SetAwakened true]
    F --> G[AbilityCodexAffinity.RollForActor<br/>阶位稀有度 × 基因亲和]
    G --> H[写入 ds_codex_ability<br/>定相超能 终身锁定]
    H --> I[解锁 SRC-α 超能本源基因]
    I --> J[授予觉醒之心 Trait]
    J --> K[5% 天赋异禀：额外随机 1 个低阶基因]
    K --> L[刷新基因连锁缓存]
    L --> M[记录觉醒年份 + 全局统计]
    M --> N[首位 1 阶先驱记录]
    N --> O[1 阶晋升演出]
```

要点：

- **超能定相一次，终身不可更换**；由基因亲和（原版亚种核染色体 + 已解锁基因）加权随机；
- 超能觉醒不全局播报（避免刷屏），只有「世界首位超能者」会记录；
- 动物即使觉醒，非智慧状态下修炼速度 ×0.25。

## 3. 年度修炼结算

单个超能者每年走一遍 `SettleSingleCultivator`（[AnnualTickManager.UnitSettle.cs](../Code/Core/AnnualTickManager.UnitSettle.cs)），核心四件事：

### 3.1 超能能量（`SettleAnnualQi`）

文件：[EnergyTurbulenceCalculator.cs](../Code/Core/EnergyTurbulenceCalculator.cs#L58-L246)

```text
gain = 基础速度[tier]
     × CultivationRateMultiplier(默认3)
     × 1.2(世界系数)
     × 高倍速×10(若>50×)
     × 原版智力/天赋加成
     × 深度觉醒×2
     × 非智慧生物×0.25
     × 地块波动(0.8~1.3)
     × 静坐×1.3
     × 前四阶加速(×5/4/3/2.5/1)
     × 9阶+×1.2
     × 境界效率
     × 门徒×1.5
     × (1+组织职位加成 2%~18%)
     × 纪元能量/修炼加成
     × 基因个体效果
     × 连锁修炼加成
     × (1+已激活组合数×2%，上限50%)

cost = 场域维持(6阶+, 基础×10%)
     + 圣域维持(11阶+, 基础×15%)
```

- 维度滞留（12 阶+）时收益 ×0.5、消耗 ×0.3；
- **禁令：杀戮/破坏绝不产生超能能量**，只推高失控指数。

### 3.2 掌控度（`SettleAnnualMastery`）

文件：[AnnualTickManager.Breakthrough.cs](../Code/Core/AnnualTickManager.Breakthrough.cs)

| 境界 | 每年基础 |
| --- | --- |
| 1~3 | +15 |
| 4~6 | +10 |
| 7~9 | +7 |
| 10~12 | +5 |

再乘：深度觉醒 ×2 × 配置倍率 × 基因图谱修炼加成 × 原版智力加成 × 纪元加成 × 随机 0.8~1.2；高倍速 ×10。达到 100 后停止，突破后重置为 0。

> 同一次产出会喂给基因「填点进度」（`GenomeCultivationProgress.AddProgress`），不另造数值。

### 3.3 深度觉醒（`SettleEnlightenment`）

文件：[EnergyTurbulenceCalculator.cs](../Code/Core/EnergyTurbulenceCalculator.cs#L399-L441)

- 增长概率随经验下降：<1000 → 100%、<5000 → 80%、<10000 → 60%、<20000 → 40%、以上 35%；
- 增量 = `50 × tier² ÷ DifficultyScale`；
- 跨过 1000/5000/10000/20000 门槛时触发「深度觉醒」状态（修炼/掌控度 ×2，持续 3 年）。

### 3.4 失控指数（`SettleAnnualTurbulence`）

文件：[EnergyTurbulenceCalculator.cs](../Code/Core/EnergyTurbulenceCalculator.cs#L280-L344)

- 增长来源：击杀（每次 +2）、年度大规模杀戮（+5）、战乱/灾难等地形事件；
- 压制：5~10 阶增长减半；12 阶+停止增长；11 阶每年额外 -8；维度空间额外 -15；
- 自然衰减 `TurbulenceDecayRate`；
- 惩罚：>80 每年 30% 概率虚弱；≥100 每年 50% 概率「能力失控」；
- **突破要求 <70**，成神要求 **<50**。

### 3.5 其他年度步骤

| 步骤 | 内容 |
| --- | --- |
| 环境清理 | 高阶飞行/溺水/燃烧修正 |
| 基因能量缓存 | `GeneEnergyCalculator` 写入 `ds_ge_cache`，战斗直接读 |
| 真神全局加成 | 世界内真神给予全体能量/修炼加成 |
| 维度加成 | 维度空间内修炼加成 |
| 基因连锁 | `GeneLinkageSystem.RefreshLinkageCaches` |
| 超能协定 | `SuperpowerPact.SettleAnnual`（控制力亚线性增长，失衡推高失控） |
| 基因图谱 | 检查当前境界节点解锁条件 |
| 突破 | **只入队**，由驱动分帧执行 |
| 战斗防护 | 即时压制关闭时退回 `CombatRank` 回溯衰减 |
| 称号/贡献 | 刷新称号后缀、组织贡献累积 |

## 4. 突破判定

### 4.1 六大条件（`CanBreakthrough`）

文件：[RealmJudge.Breakthrough.cs](../Code/Realm/RealmJudge.Breakthrough.cs#L24-L152)

| # | 条件 | 细节 |
| --- | --- | --- |
| 0 | 13 阶成神锁 | `CanAscendToGod`：≥12 基因（难度缩放 10~20）、失控 <50、深度觉醒 ≥40 万×难度 |
| 0.1 | 12 阶信仰锁 | 目标为真神级时，信仰值必须 ≥ `GodhoodFaithThreshold`（默认 200，0 = 不限制）；信徒按伪/泛/真/虔/狂/圣六档每年产出信仰，圣徒殉道时一次性追加，不再按人头卡 |
| 0.5 | 世界名额 | 10/11/12/13 阶分别 64/16/7/3；满员时挑战上位 |
| 1 | 能量 | ≥ 下一阶门槛 |
| 2 | 掌控度 | 必须 100 |
| 3 | 失控 | <70 |
| 4 | 深度觉醒 | 8 阶+ ≥2 万；10 阶+ ≥8 万；12 阶+ ≥30 万 |
| 5 | 基因分布 | 7 阶+ 本质≥2/机制≥1；8 阶 3/2；9 阶 4/3；10 阶 5/4；11 阶 7/5；12 阶 10/7；13 阶 15/10 |

基因图谱「核心节点」条件已在 v0.41.1 移除（改为纯数量分布）。

### 4.2 失败风险

文件：[RealmJudge.Breakthrough.cs](../Code/Realm/RealmJudge.Breakthrough.cs#L429-L457)

```text
风险 = 基础风险[目标阶] + (失控/10)×3% + 同阶存活人数×4%（8阶+）
     - 纪元突破加成(3%~10%)
     - 世界有真神且当前≤9阶：5%
最终夹取 [3%, 95%]
```

基础风险：1~3 阶 8%、4~6 阶 18%、7~9 阶 35%、10~11 阶 55%、12 阶 70%、13 阶 85%。

### 4.3 失败惩罚（阶梯式）

| 目标阶 | 惩罚 |
| --- | --- |
| ≤5 | 失控 +15，能量 -30% |
| 6~9 | 失控 +30，能量 -50%，掌控度 -15 |
| 10~12 | 失控 +50，能量 -70%，掌控度 -30，**30% 掉 2 阶** |
| 13 | 失控 +80，能量 -90%，深度觉醒 -70%，**50% 掉 2 阶**，**20% 天谴死亡** |

### 4.4 成功副作用链（`DoBreakthrough`）

文件：[RealmJudge.Breakthrough.cs](../Code/Realm/RealmJudge.Breakthrough.cs#L153-L357)

```mermaid
flowchart TD
    S[成功] --> A[SetRealmTier + 消耗门槛能量]
    A --> B[晋升演出 BreakthroughCeremony]
    B --> C[虫族原地进化]
    C --> D[SetRealmTrait]
    D --> E[ApplyAllRealmFeaturesUpTo<br/>补全 1→N 阶机制]
    E --> F[组织贡献 +100]
    F --> G[RealmEvents.OnBreakthrough<br/>天劫/异象/全局效果]
    G --> H[GeneMutationSystem.MutateOnBreakthrough]
    H --> I[授予原版特质 + 寿命加成]
    I --> J[掌控度重置 0]
    J --> L[动物 3 阶+ 开启智慧]
    L --> M[12 阶真神加冕<br/>13 阶超神诞生]
    M --> N[先驱/通知/历史记录]
```

## 5. 境界特色机制

文件：[RealmFeatures.cs](../Code/Realm/RealmFeatures.cs#L76-L96)

| 阶 | 机制 |
| --- | --- |
| 1 | 基因觉醒：解锁第一个能力基因，可感知引导能量，随机获得首个基础元素 |
| 2 | 元素共鸣：能量内循环自动回复，可解锁更多基础元素，元素产生弱组合 |
| 3 | 肉身强化：能量淬体，消耗 -20%，抗性提升，可解锁物质/生命元素 |
| 4 | 基因蜕变：免疫疾病与毒素，寿命大增，元素组合增强 |
| 5 | 元素掌控：精细控制，失控增长减半，可稳定组合 3+ 元素 |
| 6 | 元素场域：展开专属场域，范围内组合 +30%，压制敌人 |
| 7 | 元素具象：免疫低阶精神干扰，组合可凝成实体攻击，解锁精神/信息元素 |
| 8 | 本源触碰：攻击附带本源伤害，组合产生质变 |
| 9 | 本源回归：消耗二次降低，能量回复加速，解锁终极元素 |
| 10 | 维度突破：远程共鸣环境能量，攻击距离 +50%，跨空间感知 |
| 11 | 元素圣化：失控每年 -5，可凝聚元素化身独立作战，组合产生领域级效果 |
| 12 | 飞升：失控停止增长，不朽之躯，个人维度空间投影 |
| 13 | 超神：固化永恒维度空间，执掌完整本源，可孕育神眷，名不随世逝 |

实现方式：

- 年度只执行当前阶位（`ApplyAnnualRealmFeatures`）；
- 跳阶突破时从 1 阶补跑到目标阶（`ApplyAllRealmFeaturesUpTo`），保证机制不遗漏；
- 11 阶+ 每年兜底确保宗教存在（覆盖读档/回归池/跳阶）。

## 6. 超能（图鉴体系）

旧境界技能表（`realm_abilities.tsv`、`RealmAbilityTable`）、怒气/能量技能栏与技能栏 HUD 已移除。

- 数据：[AbilityCodexData.<Series>.cs](../Code/Realm/AbilityCodex/)（12 系 × 33 条，共 396 条）；
- 身份：[AbilityCodexIdentity.cs](../Code/Realm/AbilityCodex/AbilityCodexIdentity.cs) 读写 `ds_codex_ability`，不再使用旧 `ds_prototype`；
- 结算：[AbilityCodexEffect.cs](../Code/Realm/AbilityCodex/AbilityCodexEffect.cs) 依次执行真实代价、图鉴演出与玩法效果；
- 施放入口：AI `PrototypeSkillTable.TryCastAll`、Worldfall 魔法面板；
- 每个单位只能使用自己当前持有的一条 `cx_sprite_NNN`，未定相时不提供替代技能。

## 7. 高阶机制

### 7.1 真神加冕与超神诞生

- 12 阶 `HandleTrueGodCoronation`：统一处理跨存档登记、立教、纪元、通知；
- 13 阶 `HandleOvergodBirth`：纪元记录 + 超神通知；
- [TrueGodManager.Sanctuary.cs](../Code/Realm/TrueGodManager.Sanctuary.cs)、[TrueGodManager.Reincarnation.cs](../Code/Realm/TrueGodManager.Reincarnation.cs)、[TrueGodManager.Spawn.cs](../Code/Realm/TrueGodManager.Spawn.cs)：跨存档圣所、回归池、快照恢复；
- [DivineNameRegistry](../Code/Realm/DivineNameRegistry.cs)：神名全局唯一、永不复用；
- [TranscendentSpeciesSystem](../Code/Realm/TranscendentSpeciesSystem.cs)：10 阶+ 成为独立种族，注册亚种/特质，免疫基因突变。

### 7.2 纪元

| 类型 | 文件 | 职责 |
| --- | --- | --- |
| `EraBridge` | `Code/Realm/EraBridge.cs` | 与原版 `Era` 资产桥接，注册超神纪元 |
| `EraEffects` | `Code/Realm/EraEffects.cs` | 按主宰染色体决定全局能量/修炼/突破/战斗加成 |
| `RealmJudge.GetCurrentEraEffect()` | 同上 | 纪元效果读取入口 |

纪元主宰获得唯一 Trait `ds_era_dominator_trait`；13 阶真神可改写全球规则。

### 7.3 称号与先驱

- [TitleSuffixManager](../Code/Realm/TitleSuffixManager.cs)：把「境界 + 组织职位 + 基因称号」拼成单位名后缀，并在读档时清洗污染名；
- [PioneerRegistry](../Code/Realm/PioneerRegistry.cs)：记录每阶世界首位突破者；
- `PioneerSavePatcher`：把先驱记录额外写入存档目录 `divine_ascension_pioneers.json`，防止世界文件丢失；
- 跳阶突破有独立的「越级先驱」文案与历史记录。

### 7.4 飞行与化身

- [HighTierFlight](../Code/Realm/HighTierFlight.cs)：11 阶+ 自动飞行、悬停、跨地形移动；
- 11 阶元素化身/神域投影：`RealmMechanics`、`DSStatusManager`、`RealmFeatures`；
- 12 阶+ 维度空间投影，13 阶固化维度空间。

### 7.5 原版深度交互

[VanillaInteractionManager](../Code/Realm/VanillaInteractionManager.cs)：

- 按境界授予原版特质（strong/fast/smart/blessed 等）；
- 寿命加成；
- 修炼速度受原版智力/天赋影响；
- 11 阶+ 自动创建宗教（`VanillaIntegration.TryCreateReligion`）；
- 与原版宗教/信仰/文明系统联动。
- **信仰能量**（v0.56.3：六档信徒 + 殉道事件）：登神/真神每年按信徒档位收信仰，存于 `ds_faith`，独立于超能能量。阶梯为 **伪信徒 → 泛信徒 → 真信徒 → 虔信徒 → 狂信徒 → 圣徒 →（死亡）殉道**：

| 档位 | 判定 | 配置项 | 默认 | 形态 |
| --- | --- | --- | --- | --- |
| 伪信徒 | 异族 + 未觉醒 | `FaithPerFalseBeliever` | 0.1 / 年 | 存量 |
| 泛信徒 | 异族 + 已觉醒 | `FaithPerLayBeliever` | 0.3 / 年 | 存量 |
| 真信徒 | 同族 + 未觉醒 | `FaithPerTrueBeliever` | 1.0 / 年 | 存量 |
| 虔信徒 | 同族 + 觉醒，未达狂信阶位 | `FaithPerDevoutBeliever` | 3.0 / 年 | 存量 |
| 狂信徒 | 同族 + 觉醒 ≥ `ZealotRealmTier`（默认 7） | `FaithPerZealotBeliever` | 8.0 / 年 | 存量 |
| 圣徒 | 同族 + 觉醒 ≥ `SaintRealmTier`（默认 9） | `FaithPerSaintBeliever` | 20.0 / 年 | 存量 |
| 殉道 | 圣徒死亡 | `MartyrFaithMultiplier`（默认 10） | 圣徒年产 ×10 | 一次性事件 |

  六档全部是存量，按存活信徒每年结算；殉道不占人头、不年年产出，只在圣徒死亡那一刻把「圣徒年产 × 倍率」一次性记给其宗教的神，并累计 `ds_martyrs`（单位窗显示「殉道 N」）。判定只用可观测属性（同族/异族 + 觉醒阶位），不猜内心，零额外存档。

  圣徒门槛默认 9 阶：模组进化门槛的最后一档就是 9 阶，且 10 阶才受世界名额限制（64 个），9 阶能自然出现，不会出现「几乎没有圣徒」的死档。判定时圣徒门槛强制高于狂信门槛，避免调参倒挂。

  突破真神只看 `GodhoodFaithThreshold`（默认 200，0 = 不限制），不再按信徒人头卡。默认殉道一次 = 20 × 10 = 200，恰好够一次真神突破。

## 8. 与其他系统的关系

```mermaid
flowchart LR
    AW[觉醒] --> P[超能定相 AbilityCodex]
    AW --> G[基因组]
    G --> Q[基因能量]
    Q --> AT[年度结算]
    AT --> BR[突破判定]
    BR --> TR[Trait/技能/机制]
    BR --> ERA[纪元/真神]
    BR --> SP[种族升华]
    P --> CB[战斗标签]
    Q --> CB
    TR --> CB
    ERA --> DIM[维度空间]
    ERA --> REL[宗教/信仰]
```

| 依赖 | 说明 |
| --- | --- |
| Genome | 突破需要本质/机制基因数量；基因加成进入能量与属性 |
| AbilityCodex | 觉醒时定相；图鉴效果/形态决定战斗行为 |
| Traits | 每个阶位一个原版 Trait，作为身份与轻量属性载体 |
| Combat | 提供跨阶压制、战力、演出 |
| Dimension/Sect/Disaster | 高阶内容与年度世界事件 |
| UI | 单位窗、图鉴、维度窗读取境界数据 |

## 9. 扩展提示

- 加新阶位：`TraitManager` 常量 + `RealmFeatures` 描述/机制 + `RealmJudge` 门槛/名额/风险 + 本地化 key；
- 改数值：优先 `default_config.json` / `GeneCultivationConfig`，其次 `_qiThresholds`、`_baseCultivationSpeed`、`GetBreakthroughRiskChance`；
- 加突破条件：在 `CanBreakthrough` 增加分支并扩展 `BreakthroughResult` 枚举，同步 UI 失败提示；
- 改突破副作用：集中改 `DoBreakthrough`，注意跳阶路径 `PromoteToTier` 也要同步。
