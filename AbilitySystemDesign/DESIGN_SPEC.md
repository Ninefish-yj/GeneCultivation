# 超能机制与技能体系 · 设计规范

> 适用对象：WorldBox 基因修炼模组（GeneCultivation）v0.50.0+ 超能图鉴系统
> 目标：为 12 系 396 条超能，每条单独设计「专属基因机制映射」+「完整技能体系」
> 核心哲学：**代价守恒**——力量越近神，代价越私人、越无法转嫁

---

## 一、系统边界（基于最新 main 分支 391ce4c8 真实代码）

| 结构 | 源码位置 | 现状 | 本次设计如何对应 |
|---|---|---|---|
| 一条超能 | `AbilityCodexEntry` | 23 字段：5 段文案 + 玩法字段 + 视觉字段 | 保持，不改架构 |
| 本源基因 | `gene_ess_*`（22 种 ×4 阶） | `EssenceGeneOf()` 按图元/系列粗映射 | 逐条精配，提升语义准确度 |
| 机制基因 | `gene_mech_*`（12 种 ×4 阶） | `MechanismGeneOf()` 按 EffectKind 粗映射，大量共用 | **核心：逐条精配，最大化组合区分度** |
| 技能 | `ProtoSkill`（`cx_sprite_NNN`） | 每单位唯一绑定、单一主动技 | 设计「技能体系蓝图」：小技/大技/进阶 + 主动/被动/触发/连招 |
| 技能描述 | `DescZh = 机制｜代价：代价` | 只显示一行 | 蓝图扩展为完整技能卡（不改现有显示，作为开发蓝图） |

**说明**：当前代码没有「一超能多技能/进阶/被动」的承载结构，UI 也只显示一行。本次产出是**可落地的设定蓝图 + 基因映射数据表**：
- 基因映射表可直接替换 `AbilityCodexGenes.cs` 的两个函数（或作为 override 表）；
- 技能体系是后续开发「多技能栏 / 进阶系统」的权威设定源。

---

## 二、基因库全表（真实效果，来自 ElementDef.cs）

### 2.1 本源基因（22 种，取 2 阶描述；Ⅰ/Ⅱ/Ⅲ/Ⅳ 数值递增）

| 基因 | 符号 | 效果（2阶） |
|---|---|---|
| gene_ess_fire | 火 | 攻击时将 10% 伤害转化为自身生命值（吸血） |
| gene_ess_water | 水 | 损失生命值时按 10% 比例恢复法力 |
| gene_ess_frost | 冰 | 攻击时降低敌人 10% 移动速度 |
| gene_ess_thunder | 雷 | 攻击时 10% 概率触发连锁闪电 |
| gene_ess_wind | 风 | 每 10% 护甲转化为攻击速度 |
| gene_ess_earth | 土 | 法力值 10% 转化为额外护甲 |
| gene_ess_wood | 木 | 每秒恢复 10% 最大生命值 |
| gene_ess_metal | 金 | 攻击无视敌人 10% 护甲 |
| gene_ess_light | 光 | 治疗效果提升 10% |
| gene_ess_shadow | 暗 | 暴击伤害提升 10% |
| gene_ess_blood | 血 | 吸血效果提升 10% |
| gene_ess_death | 死亡 | 击杀敌人后恢复 10% 生命值 |
| gene_ess_life | 生命 | 最大生命值提升 10% |
| gene_ess_fortify | 强化 | 护甲提升 10% |
| gene_ess_beast | 兽化 | 狂暴状态下攻击提升 10% |
| gene_ess_psychic | 精神 | 感知范围提升 10% |
| gene_ess_spacetime | 时空 | 时间减速效果提升 10% |
| gene_ess_fate | 命运 | 幸运值提升 10% |
| gene_ess_celestial | 星辰 | 经验获取提升 10% |
| gene_ess_myth | 神话 | 全属性提升 10% |
| gene_ess_nature | 自然 | 全属性提升 10% |
| gene_ess_summon | 召唤 | 召唤物属性提升 10% |

### 2.2 机制基因（12 种，取 2 阶描述）

| 基因 | 符号 | 效果（2阶） |
|---|---|---|
| gene_mech_strike | 击 | 攻击力 +中等 |
| gene_mech_burn | 灼 | 持续灼烧伤害 +中等 |
| gene_mech_chain | 溅 | 溅射伤害 +中等 |
| gene_mech_control | 控 | 控制时长 +中等 |
| gene_mech_domain | 域 | 领域范围 +中等 |
| gene_mech_drain | 摄 | 吸血效果 +中等 |
| gene_mech_erode | 蚀 | 减甲效果 +中等 |
| gene_mech_evade | 避 | 移动速度 +中等 |
| gene_mech_guard | 御 | 护甲 +中等 |
| gene_mech_heal | 愈 | 最大生命值 +中等 |
| gene_mech_reflect | 反 | 伤害减免 +中等 |
| gene_mech_summon | 召 | 召唤数量 +中等 |

---

## 三、机制基因映射规则（核心：最大化区分度）

当前代码只按 `EffectKind` 映射 → 396 条挤在 10 个机制基因上。新规则用**多维度联合判定**，让每条有专属的 (本源, 机制) 组合。

### 3.1 机制基因：优先级判定链（从上到下，命中即停）

```
1. EffectKind=Summon 或 Pattern=Summon            → summon（召）
2. EffectKind=Heal                                → heal（愈）
3. EffectKind=Shield 或 status=shield             → guard（御）/ reflect（反）
   - Pattern=Attach/Field 且偏反弹语义           → reflect
   - 其余护盾                                     → guard
4. EffectKind=Buff 且 status∈{dodge}             → evade（避）
5. EffectKind=Buff 且 status∈{rage}              → strike（击）/ domain（域）
6. EffectKind=Dot 或 status∈{burning,poisoned}   → burn（灼）/ erode（蚀）
   - burning/火系 → burn；poisoned/腐蚀 → erode
7. EffectKind=Damage                              → strike（击）/ chain（溅）
   - Pattern∈{Chain,Wave,Burst} → chain；其余 → strike
8. EffectKind=Control/Debuff 且 Pattern=Field     → domain（域）
9. EffectKind=Control 且 status=stunned/frozen    → control（控）
10. status∈{slowness,slow} 或 EffectKind=Move     → evade（避）
11. CostKind∈{Health,Blood,Soul,Lifespan} 且攻击 → drain（摄）
12. 其余                                           → strike（击）
```

**区分度增强**：同一判定分支内，用「系列 + 代价类型 + 编号」做次级判别（如 Damage 分支里，Fate 系偏 chain 表"命运扩散"，Concept 系偏 strike 表"概念直击"），并让 4 个阶位（Ⅰ-Ⅳ）随 Tier 提升，使组合唯一性最大化。

### 3.2 本源基因：系列基调 + 图元语义 + 个体微调

- 元素系：按图元（火/水/冰/雷/风/土）对应本源基因
- 兽化系：beast 为主，毒虫→wood/poison，飞行→wind
- 肉身系：fortify / metal / blood 为主
- 感知系：psychic 为主，预感类→fate
- 心智系：psychic / shadow / fate
- 空间/时间系：spacetime 为主
- 生命系：life / wood / nature
- 死亡系：death / blood / shadow
- 命运系：fate / celestial
- 机械系：metal / thunder
- 概念系：myth / celestial

**个体微调**：同系内若多条落在同一本源基因，用编号与机制基因组合做偏移，切换到该系次选本源基因，确保 (本源, 机制, 阶位) 三元组尽量唯一。

---

## 四、技能体系模板（每条超能一套）

每条超能设计 **7 个技能维度 + 3 段进阶**，共 10 个要素：

### 4.1 技能组（7 维度）

| 维度 | 说明 | 设计来源 |
|---|---|---|
| **主动技·核心** | 现有超能本身，施法即触发 | 复用 Mechanism/Scene，补演出分阶段 |
| **被动·常驻** | `{本源意象}·{能力名}` + 一句具象常驻效果 | 22 本源意象各异，杜绝"持有即生效"套话 |
| **触发·条件** | 代价情境 + 按类型轮换的施放措辞 | 15 代价类型×2 措辞，杜绝"自动触发弱化版"套话 |
| **连招·协同** | 按机制类型描述与伙伴的具体配合 | 12 机制各异，杜绝"触发系列共鸣"套话 |
| **克制·反制** | 被什么克制、克制什么 | 复用 Counter 字段 |
| **代价·守恒** | 使用代价的真实结算 | 复用 CostText + CostKind |
| **彩蛋·注** | 设定余味 / 隐藏细节 | 复用 Note 字段 |

### 4.2 异能品质与三段成长（严格对齐仓库既有设定）

**异能品质**——沿用仓库既有设定，**不新增、不重造**（见 `SuperpowerPact.cs` / `AbilityCodexAffinity.cs` / `AbilityCodexTypes.cs`）：

- 品质 = 超能条目的固有阶位 `entry.Tier`（**1~9**），觉醒时定相、**终身锁定**；
- 1 阶最常见、9 阶极罕见（稀有度权重 1.0 → 0.00015）；
- 战力上作为品质乘区：力量 P = 位点强化 × Tier（`GetQualityMultiplier`，clamp 1~9）；
- 进化链：同系内 1→9 阶逐级晋升（境界 3/5/7/9/11/12/13 达标）。
- **品质是超能本身的属性，不挂在三段上**；三段技能不论升到哪一段，品质恒为该超能的固有 Tier。数据表 `异能品质Tier` 列、JSON `quality_tier` 字段均回填此值。

**三段成长**——直接映射仓库真实进化链 `AbilityCodexEvolution.cs`，与异能品质解耦（品质恒定，三段是进化形态切片）：

| 段位 | 进化链切片 | 超能阶位（`TierName`） | 解锁门槛（`MinRealm`/`MinYears`） | 命名 |
|---|---|---|---|---|
| **一段** | 觉醒固有品质形态 | 固有 Tier（F~SSS级） | 觉醒定相即得 | 能力本名 |
| **二段** | 同系进化至 Tier+1 | Tier+1（封顶 SSS级） | 进化到该阶需角色境界≥3/5/7/9/11/12/13、觉醒满2/5/10/20/30/45/65/90年 | 独立升华名（中级） |
| **三段** | 同系进化至 Tier+2 | Tier+2（封顶 SSS级） | 同上，取更高目标阶 | 独立升华名（终极） |

- **超能阶位名**取自 `AbilityCodexEvolution.TierName`：1~9 阶 = F级/E级/D级/C级/B级/A级/S级/SS级/SSS级（直接使用代码原名，不自造境界称谓）。
- **进化门槛**取自 `AbilityCodexEvolution` 的 `MinRealm={0,0,3,5,7,9,11,12,13}` 与 `MinYears={0,0,2,5,10,20,30,45,65,90}`（索引=目标 Tier）；角色境界中文代号见 `Locales/cz.json` 的 `Divine_N_name`（1~7=F~S级，8~13=称号/天灾/使徒/登神/真神/超神级）。
- **满阶处理**：固有 Tier=9（SSS级）的超能已在进化链终点，二/三段标注「进化链已满阶，无法再进化」，形态固化于 SSS级——如实反映代码上限，不虚构更高阶。
- **术语区分**：段位后的「F级/A级」是**超能品质阶位**；门槛里的「角色境界≥3阶」是**修炼者境界**，二者同名不同物。
- **命名铁律**：三段的三个名字必须是三个**独立的、语义逐级升维**的技能名，**严禁**使用「能力名·强化字」「能力名·终极字」这类后缀拼接。396 条的三段名落在 `names3.txt`，全局零重名（含与本名不撞车）。
- 参考异能/玄幻文做法：能力进化**不是在原名后加后缀**，而是**同源深化、逐级换用更高级的独立名字**（如「火球→炎爆→焚天」「余烬复燃→死灰燎原→劫火焚天」）。
- 升华名遵循「同源深化」：保留能力的核心意象（火/潮/雷/空间/概念…），动词与格局逐级拔高（复燃→燎原→焚天；牵引→卷海→倒悬）。
- **三段独立描述**：每段除名字外，各配一条具体的升华文案（二段=进化+1 的能力扩展，三段=进化+2 的质变与代价守恒），396×2=792 条逐条手写、非套话、无雷同，落在 `stage_desc3.txt`。杜绝「同源进阶，威力翻倍」「触及本源，质变」这类千篇一律的空话。

### 4.3 精品标准（硬约束）

- 396 条编号连续、12 系各 33
- 每条 (本源基因, 机制基因, 阶位) 三元组全局尽量唯一（实测 328/396 = 82.8% 唯一；在"语义准确优先"约束下，剩余重复均为同系同机制的自然呼应，属于设定上合理的家族共性）
- 语义强约束：本源基因必须落在该系列/图元的合理语义池内（如兽化系不出 death、生命系不出 death、机械系不出 wood），唯一性只在语义池内追求——语义准确优先于数字唯一
- 三段技能名（本名 + 二段 + 三段）全局零重名、不含「·」后缀、无外文残留（日文假名/韩文）
- 二/三段各 396 条升华描述无套话、无雷同、无外文；被动/触发/连招/机制解读 5 类模板句零残留
- 每条 10 要素非空、文案有具体画面、不空泛
- 机制描述相似度 ≥0.62 雷同对为 0（复用已验证的 396 条机制文案）
- 数据表 CSV/JSON 字段完整、可被开发直接读取

---

## 五、产出物

1. `超能机制与技能体系设计.md` —— 396 条完整设计（每条一张技能卡）
2. `机制基因映射表.csv` —— 编号 → 本源基因/机制基因/阶位（可直接落地）
3. `机制基因映射表.json` —— 同上，程序友好格式
4. `data/s*.txt` —— 结构化源数据（12 文件，每条 21 字段）
5. `names3.txt` —— 396 条三段独立升华名表（num｜二段名｜三段名）
6. `stage_desc3.txt` —— 396 条二段/三段独立升华描述（num｜二段文案｜三段文案）
7. `gen.py` —— 生成器（读 data + names3 + stage_desc3 → 产文档/CSV/JSON）
