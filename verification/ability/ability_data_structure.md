# 超能数据结构实测（fx-verify @ 70ba3511）

目录：`Code/Realm/AbilityCodex/`（34 文件），演出侧 `Code/Combat/Fx/AbilityCodexShow.cs`、`TechniqueShow.cs`、`AbilityCodexArt.cs`，像素层 `Code/Combat/Fx/PixelFx/`（279 文件，`PxEffects` 可按 id 取 meta 与工厂）。

## 一、三层关系（代码实况）

| 层 | 载体 | 关键字段 | 现状 |
|---|---|---|---|
| 超能条目 | `AbilityCodexEntry`（`AbilityCodexTypes.cs`） | 23 字段，见下 | 在册 9 条，全为 `AbilitySeries.Element`（《火本源论篇章·火之九律》sprite_001–009，一阶一律） |
| 流派（本源→变式→奥义） | `CodexSkillSet` + `CodexSkillStage`（`AbilityCodexSkills.cs`），按 `RealmTier`/`YearsMin` 由 `AbilityCodexStages.StageOf` 递进 | 每套固定 3 个 `Stage`（Order/Name/Desc/Offset/TargetTier/TierName/RealmGate/YearsGate/RealmMin/YearsMin/Capped）＋ Passive/Trigger/Combo/MechanismRead | **数据结构在、数据为空**：`AbilityCodexSkillData.Element` 只有一行注释「待按新技巧口径重建（旧 396×3 段成型招式数据已随超能链清理）」，其余 11 系同为空数组 |
| 技巧（使用方式） | `TechniqueId` 枚举 8 值 + `CodexTechniqueSlot` / `CodexTechniqueSet`（`CodexTechnique.cs`、`AbilityCodexTechniqueTypes.cs`），施放走 `TechniqueDef`/`TechniqueCaster`/`TechniqueDb`（`Technique/`） | 槽位持 3 个 `CodexSkill`；`TechniqueAffinityRules.Pick` 按打分确定性选槽 | 空（无 `CodexTechniqueSet` 数据）；实兵只有 `TechniqueDb` 里 4 条火系招式（燎刃/流矢/灼环/灰步） |

术语：对外中文一律「技巧」= Technique/Trick；`CodexSkillSet` 那三层仍称「流派」。代码里**不存在** `CodexSchool` 类名，流派三层的实际载体就是 `CodexSkillSet/CodexSkillStage`。

## 二、一条超能由哪些字段描述

`AbilityCodexEntry`（readonly，构造器 23 参）：
Id / Name / NameEn / Series(12 系枚举) / Tier(阶级 1–13，与修行境界两条线) / CostKind(15 种代价) + CostValue / EffectKind(11 种) / Pattern(10 种 `AbilityFxPattern`) / Art + SecondaryArt（**sprite 美术键**，经 `AbilityCodexArt.TryResolve` 落到 `CombatFxArt.*`，与像素特效无关） / Rgb / Power / Radius / Duration / StatusId + StatusDuration / Tuned / Mechanism(机制长文) / Scene(演出画面描述) / CostText / Counter(反制) / Note。

派生：`HasStatus`。

`CodexSkill`（11 字段）：Name / Desc / EffectKind / Pattern / Art / SecondaryArt / Rgb / Power / Radius / StatusId / TargetTier。
`TechniqueDef`（21 字段）：Id / NameZh / NameEn / DescZh / Kind(TechniqueId) / RequireEntryId(前置超能) / RequireRealmTier / CostKind+CostValue / EffectKind / Pattern / Art+SecondaryArt / Rgb / Power / Radius / Duration / StatusId+StatusDuration / Cooldown / Tier。

施放链：`TechniqueCaster.Cast` → `AbilityCostEngine.Pay` → `TechniqueShow.Play`（缺专属编排回落 `AbilityCodexShow.Play`）→ 按 Pattern 分派 Burst/Beam/Field/Wave/Buff → `AbilityKit` 结算。**像素层目前只有渲染器消费，游戏内无宿主**（全仓库无 `PxEffects.Create` 的运行时调用点）。

## 三、关于「396 条概念字典」

`AbilityCodexDb` 里 `new List<AbilityCodexEntry>(396)` 只是**预分配容量**；`_expectedEntryCount = 9`。`UniqueAbilitySystems.Generated.cs` 注释写明「旧 396 条实现已整层下线」。全仓库 `ConceptKey` **零引用**。故 396 是历史规模/目标规模，当前可映射对象就是火系 9 条。

## 四、244 条像素特效的接入缺口

1. 无运行时宿主：无 `IPxEffect` → `Texture2D/Sprite` → `GameObject` 的桥，也无序列编排器（多特效叠加、延时、缩放、色相）。
2. `PxPainter` 无 hue/调色板外部改写 API；映射表里的「配色偏移」需在合成阶段做 HSL 旋转（新增工作量）。
3. 特效 meta 的 bg 分 ground/dark/sky/black 四类，叠层时底色须统一（宿主按 ground 合成、dark/sky 层单独加色叠加）。
