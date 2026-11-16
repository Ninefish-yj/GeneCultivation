# 06 超能系统（Prototype）

> 超能是单位觉醒后终身锁定的「异能」。**大众认知的超能名**（火焰操控、亡灵召唤…）是展示层；真正战斗行为由 **1 个本质标签 + 1 个机制标签**组合驱动，一次实现、398 种复用。

## 1. 数据模型

文件：[PrototypeRegistry.cs](../Code/Realm/Prototype/PrototypeRegistry.cs#L14-L46)

```csharp
public sealed class PrototypeDef {
    string Id;                 // 唯一 id，写入 custom_data_string["ds_prototype"]
    string NameZh;             // 显示名
    string DescZh;             // 真实机制描述
    string Category;           // 大类（元素/自然/精神/时空/光明/黑暗/生命/死亡/星辰/机械/血族/神话/兽化/命运/召唤/强化）
    string SubCategory;        // 小类（火/水/风…）
    PrototypeTag MainTag;      // 主标签（觉醒优先表现，100% 触发）
    PrototypeTag SubTag;       // 副标签（60% 触发）
    int ChromosomePreference;  // 已废弃，仅兼容旧调用
    int Tier;                  // 品质 1~9（F/E/D/C/B/A/S/SS/SSS）
    string EssGeneId   => GeneComboBus.EssenceGeneOf(MainTag);   // 推导本质基因
    string MechGeneId  => GeneComboBus.MechanismGeneOf(SubTag);  // 推导机制基因
}
```

## 2. 规模与分类

### 2.1 12 个数据文件

| 文件 | 覆盖大类 | 条目 |
| --- | --- | --- |
| `PrototypeData_Elemental.cs` | 元素系 | 87 |
| `PrototypeData_Nature.cs` | 自然系 | 26 |
| `PrototypeData_Psychic.cs` | 精神系 | 44 |
| `PrototypeData_SpaceTime.cs` | 时空系 | 28 |
| `PrototypeData_Light.cs` / `_Dark.cs` | 光明系 / 黑暗系 | 42 |
| `PrototypeData_Life.cs` / `_Death.cs` | 生命系 / 死亡系 | 37 |
| `PrototypeData_Celestial.cs` / `_Machine.cs` | 星辰系 / 机械系 | 27 |
| `PrototypeData_Blood.cs` / `_Myth.cs` | 血族系 / 神话系 | 34 |
| `PrototypeData_Beast.cs` | 兽化系 | 19 |
| `PrototypeData_Fate.cs` | 命运系 | 15 |
| `PrototypeData_Summon.cs` | 召唤系 | 17 |
| `PrototypeData_Fortify.cs` | 强化系 | 22 |
| **合计** | 16 个大类 / 12 个数据文件 | **398** |

> 统计口径：`grep -c "new PrototypeDef" PrototypeData_*.cs` 合计 398。数据文件只放数据，禁止放逻辑；部分文件以 partial/双列表形式承载两个大类。

### 2.2 标签体系

文件：[PrototypeTags.cs](../Code/Realm/Prototype/PrototypeTags.cs)

- 枚举现有 **58 个** `PrototypeTag`（源码头部注释写 44 个基础标签，后续扩展元素/领域/标记等）；
- 每个标签有静态强度、概率与上限表（`PrototypeTags.Get(tag)`）；
- 基础标签：`Burn/Slow/Stun/Poison/Lifesteal/Crit/Heal/Chain/Frostbite/Knockback/Gravity/TimeSlow/Fear/Berserk/Drain/Blood/Soul/Curse/Frost/Plasma/Telekinesis/Shield/Dodge/Blessing/Magnetism/Vibration/Sound/Illusion/Invisibility/Regeneration/Entangle/Petrify/Aging/Weakness/ArmorBreak/Execute/Sleep/MultiShot/HealAlly/Thorns/Clone/ElementResist/Cleanse/Teleport/Summon/Water/Wind/Thunder/Earth/Metal/Light/Shadow/Aura/Mark/ManaDrain/Buff/Reflect/Domain`。

## 3. 注册与查询

```csharp
PrototypeRegistry.All;                    // 全部 398 条
PrototypeRegistry.Categories;             // 大类 → 小类 → List<PrototypeDef>
PrototypeRegistry.Get("fire");           // 按 id
PrototypeRegistry.GetForActor(actor);    // 读 ds_prototype
PrototypeRegistry.HasPrototype(actor);   // 是否已定相（补发判定）
```

- 静态构造函数按 16 个列表依次 `RegisterAll`；
- **去重规则**：同 id 以先注册为准（旧档兼容）；
- 分类索引用于 UI 超能树「大类 → 小类 → 超能」三级浏览。

## 4. 效果引擎

文件：[PrototypeEffectEngine.cs](../Code/Realm/Prototype/PrototypeEffectEngine.cs)（partial，按功能拆多个文件）

调用方：[AbilityStatusPatch](../Code/Combat/AbilityStatusPatch.cs) 在 `Actor.getHit` 的攻击/防御段落调用。

### 4.1 攻击侧 `OnAttack(attacker, target, ref damage)`

```text
1. 空值/存活/伤害校验；溅射来源直接返回（防递归）
2. 取攻击者超能；无超能返回
3. 主标签按 100% 概率触发
4. 副标签按 60% 概率触发
5. TryTriggerAttackCombo：主+副标签命中组合表时追加化学反应
```

上限与限幅（延续全局「限幅原则」）：

| 效果 | 上限 |
| --- | --- |
| 护盾减伤 | 40% |
| 闪避率 | 40% |
| 吸血 | 30% |
| 暴击率 | 40% |
| 连锁半径 / 目标数 | 3 格 / 4 |

### 4.2 防守侧 `OnDefend(defender, attacker, ref damage)`

覆盖：护盾、闪避、祝福/再生、磁力/震动/声波反击、元素抗性、净化、反弹、反射、领域压制等。

- 防守标签同样受上限约束；
- 部分标签带**反击**（对攻击者施加麻痹/击退/减速）；
- 反射类组合有递归防护集合（`_comboReflectGuard`）。

### 4.3 标签强度与亲和

- `PrototypeTags.Get(tag)` 给出基础强度；
- `GeneAffinityBridge.GetTagAffinity(actor, tag)` 返回基因亲和加成，按 `+0.03/点` 叠加到部分效果（如护盾）；
- 亲和度由觉醒时 `SyncAffinities` 从原版核染色体与已解锁基因计算，缓存到 `ds_affinity_* / ds_tagaff_*`。

## 5. 组合联动

文件：[PrototypeComboTable.cs](../Code/Realm/Prototype/PrototypeComboTable.cs)

- 数据结构：`(PrototypeTag, PrototypeTag) → ComboEffect`，无序对查表（正反各试一次），O(1)；
- 现有 **10 组**组合（源码注释示例）：

| 组合 | 名称 | 机制 |
| --- | --- | --- |
| Burn + Chain | 燃烧传染 | 溅射范围内敌人也被点燃 |
| Poison + Curse | 毒咒蔓延 | 50% 掷骰传染中毒，主目标额外虚弱 |
| Lifesteal + Berserk | 狂暴吸血 | 吸血额外 +15% |
| Poison + Lifesteal | 毒血 | 中毒目标吸血 +10% |
| Stun + Crit | 眩晕暴击 | 对眩晕目标暴击倍率 1.6× |
| Summon + Lifesteal | 契约汲取 | 25% 召唤，召唤物吸血 +20% |
| Stun + Curse | 咒缚 | 眩晕延长 + 易伤 1.25× |
| Execute + ... | 处决 | 目标 <35% 生命时处决 |
| Shield + Regeneration | 护盾再生 | 每秒回复 12% 护盾 |
| Illusion + Clone | 镜影 | 25% 幻影反弹 8%，带递归防护 |

> 组合表是「两个标签各打各的」之上的额外化学反应，不是替代。数值集中在文件顶部常量区，便于调平衡。

## 6. 超能进化

文件：[PrototypeEvolution.cs](../Code/Realm/Prototype/PrototypeEvolution.cs)

设计要点：

- 独立于境界的「宝可梦式」进化链：同 `Category/SubCategory` 家族内按品质从低到高，每个超能唯一上级 = 家族内第一个更高品质；
- 品质 9 档（`TIER_MAX=9`）：F/E/D/C/B/A/S/SS/SSS；
- 觉醒抽签按稀有度加权（SSS 极低）；
- 年度事件判定：境界达标 + 觉醒年限达标 + 低概率（品质越高越难）；
- 记录来源：`ds_prototype_origin`（awakened/evolved）、`ds_prototype_evolve_count`、`ds_prototype_awaken_year`；
- `AnnualSweep()` 由年度管线 `ProtoEvo` 步骤调用。

```csharp
PrototypeEvolution.GetTier(def);          // 品质（显式 Tier 优先，回退注册顺序线性分档）
PrototypeEvolution.GetEvolveTarget(def);  // 唯一上级，顶点返回 null
PrototypeEvolution.GetRarityWeight(tier); // 觉醒抽签权重
```

## 7. 召唤系统

文件：[SummonEngine.cs](../Code/Realm/Prototype/SummonEngine.cs)

- 入口：`PrototypeEffectEngine.TryApplyAttackTag` → `SummonEngine.TrySummon`；
- 帧驱动：`CombatFxFramePatch` → `SummonEngine.Tick`；
- 小类 → 原版生物映射：

| 召唤小类 | 原版生物 |
| --- | --- |
| 兽灵 | wolf / bear |
| 巨兽 / 龙裔 | bear |
| 虫潮 | bee / crab |
| 亡灵 | ghost |
| 幻影 | bee / ghost |
| 元素 | bee / crab |
| 圣灵 | ghost / bee |

- 约束：同时存活 **4** 只、存活 8 秒、生成在目标相邻格并 `addAggro`；
- **召唤物不写任何模组数据**，避免存档膨胀与世界污染。

## 8. 觉醒定相

文件：[GeneAffinityBridge.cs](../Code/Realm/Prototype/GeneAffinityBridge.cs)、[RealmJudge.Awakening.cs](../Code/Realm/RealmJudge.Awakening.cs)

```mermaid
flowchart TD
    A[AwakenMortal] --> B[SyncAffinities<br/>原版核染色体 + 已解锁基因]
    B --> C[RollPrototype<br/>按亲和加权抽取]
    C --> D[写入 ds_prototype]
    D --> E[写 ds_prototype_origin=awakened]
    E --> F[记录觉醒年份]
    F --> G[刷新基因连锁缓存]
    G --> H[战力图/UI 读取]
```

- **一次定相，终身锁定**；进化不改变家族；
- 亲和来源：原版亚种核染色体标签 → 超能标签 → 权重；
- 若无任何亲和，回退等概率随机；
- 觉醒时还会因 5% 概率额外获得随机低阶基因、必得 `gene_cell_division` 与 SRC-α。

## 9. 与战斗/基因的关系

```mermaid
flowchart LR
    G[基因] -->|决定亲和| P[超能定相]
    P --> T[主/副标签]
    T --> E[标签引擎]
    T --> C[组合表]
    E --> H[getHit 伤害管线]
    C --> H
    G -->|本质+机制推导| P
    T -->|战斗中触发| S[SummonEngine]
    T -->|特效映射| FX[CombatElementFx]
```

| 系统 | 关系 |
| --- | --- |
| 基因 | 超能 = 1 本质 + 1 机制；由 `GeneComboBus` 从标签推导，不改 398 条数据 |
| 战斗 | `getHit` 中攻击/防守标签；战力计算读超能品质与进化次数 |
| 特效 | 标签映射到元素色/图元（`CombatElementFx`） |
| UI | 超能树、单位窗、图鉴（`PrototypeWindow`/`AbilityCodexPanel`） |
| 灾难/世界 | 领域/标记标签参与灾难与地形事件 |

## 10. 扩展指南（摘要）

新增一种超能：

1. 在对应 `PrototypeData_*.cs` 的 `List` 末尾 `new PrototypeDef(...)`；
2. 选择现有 MainTag/SubTag（避免新增标签，除非确需新机制）；
3. `Id` 用小写英文/下划线，**不得与旧 id 冲突**；旧 10 个 id（fire/water/…）禁止改名；
4. 设置 `Tier`（1~9）；同家族品质递增即自动形成进化链；
5. 补本地化：`prototype_<id>_name`、`prototype_<id>_desc`；
6. 若需新组合：在 `PrototypeComboTable.BuildComboTable` 增加 `Add(...)` + 处理器；
7. 若需新标签：`PrototypeTags` 加枚举 + 强度表 + 引擎攻击/防守分支 + 特效映射 + 亲和推导；
8. 回归：旧档 `GetForActor`、进化链、觉醒抽签、UI 树、战力。

详细步骤见 [12-extension-guide.md](./12-extension-guide.md)。
