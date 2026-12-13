# 超能 / 技巧 数据结构与生命周期实测（fx-verify @ 70ba3511 实测重写）

**口径**（代码自己写在 `Runtime/AbilitySystem.cs:6-8`）：「超能是修炼途径：不主动出手，只在承用者命中、受击与常驻节拍上显化。」
能出手的是**技巧**（`TechniqueDef` / `TechniqueId`）。对外中文「技巧」，代码 Technique/Trick；`CodexSkillSet` 那三层仍称「流派」。代码里**没有 `CodexSchool` 类**，流派三层的载体是 `CodexSkillSet` + `CodexSkillStage`。

## 一、三层各是什么、落在哪

| 层 | 载体（文件） | 字段 | 现状 |
|---|---|---|---|
| 超能 = 途径 | `AbilityCodexEntry`（`AbilityCodexTypes.cs`） | 23 字段：Id/Name/NameEn/Series(12)/Tier/CostKind+CostValue/EffectKind(11)/Pattern(10)/Art+SecondaryArt(美术键)/Rgb/Power/Radius/Duration/StatusId+StatusDuration/Tuned/Mechanism/Scene/CostText/Counter/Note | 在册 9 条，全 `Element`（火之九律 sprite_001–009） |
| 流派（本源→变式→奥义） | `CodexSkillSet`+`CodexSkillStage`（`AbilityCodexSkills.cs`），`AbilityCodexStages.StageOf` 按 RealmTier+YearsMin 递进 | 每套 3 Stage（Order/Name/Desc/Offset/TargetTier/TierName/RealmGate/YearsGate/RealmMin/YearsMin/Capped）+ Passive/Trigger/Combo/MechanismRead；`CodexSkill` 11 字段 | 结构在、**数据空**（`AbilityCodexSkillData.Element` 仅一行「待按新技巧口径重建」） |
| 技巧 = 出手方式 | `TechniqueDef` / `TechniqueDb`（`Technique/`），分类 `TechniqueId` 8 值 | 21 字段：Id/NameZh/NameEn/DescZh/Kind/RequireEntryId/RequireRealmTier/CostKind+CostValue/EffectKind/Pattern/Art+SecondaryArt/Rgb/Power/Radius/Duration/StatusId+StatusDuration/Cooldown/Tier | 实兵 4 条火系：`tq_liaoren` 燎刃(Melee) / `tq_liushi` 流矢(Ranged) / `tq_zhuohuan` 灼环(Field) / `tq_huibu` 灰步(Mobility)；`CodexTechniqueSlot`/`CodexTechniqueSet` 结构存在但**无数据** |

`TechniqueId` 8 类（`AbilityCodexTechniqueTypes.cs`）：Melee 锋刃近战 / Ranged 遥射远攻 / Field 领域阵地 / Summon 召唤协战 / Boon 辅佑增益 / Hex 咒蚀控场 / Mobility 身法位移 / Oracle 洞微知机。

## 二、一次技巧释放的完整生命周期（实码）

**1) 谁触发** — 只有玩家 UI：`Code/UI/TechniqueBar.cs:76` `TechniqueDb.CollectForActor(unit,_known)` 列出本单位可用招式；`:117-119` 数字键 1–N 或点按钮 → `:319` `TechniqueCaster.Cast(_unit, def, target:null, out reason)`。**没有 AI/自动施放调用点**（`CollectForActor` 全仓仅此一处调用），也**没有热键以外的外部入口**。

**2) 准入** `TechniqueCaster.cs:23` → `TechniqueDb.CanUse`（`TechniqueDb.cs:90`）：`AbilityCodexIdentity.GetId(actor)` 必须**字符串等于** `def.RequireEntryId`，且 `CultivationData.GetRealmTier(actor) >= def.RequireRealmTier`。→ **`RequireEntryId` 就是「技巧挂到前置超能」的唯一方式**：一个单位只绑一条超能（`custom_data_string["ds_codex_ability"]`），该超能下可有多条技巧；换途径即失技。

**3) 冷却 / 代价**：`:33` 冷却读 `AbilityRuntimeState.Of(caster, def.Id).LastCastAt`，与 `def.Cooldown` 比 `Time.realtimeSinceStartup`；`:40` 气血代价 `AbilityKit.HealthCostRatio(def.ToEntry())` 不足则拒；`:74` `AbilityCostEngine.Pay(caster, entry)` 真正扣费（在演出与结算之前）。

**4) 落点 / 目标**：`:51-56` `selfCentered = AbilityAnchor.IsSelfCentered(entry) || entry.Pattern == Field`；自身中心用 `FxAnchors.Of(caster, pos)`，否则目标位 +`(0,0.35)`；目标为 null 时回落 `caster.attack_target`，再回落自身前 +1 格。UI 传入 `target = null`，所以实际目标永远取 `attack_target`。

**5) 阶段/流派** `:59` `AbilityCodexStages.StageOf(caster)`（RealmTier + YearsMin）→ 进 `ctx.Stage`，供变式/演出取段位。

**6) 场域门槛** `:66` `isField = Kind==Field && Duration>0 && RequireRealmTier >= 6`（`TechniqueCaster.FieldRealmGate=6`）→ 才建 `TechniqueFieldSystem`；五阶以下只当落点打。

**7) 上下文** `:72` `new AbilityCastContext(caster, target, center, entry, fieldSystem, state, stage)` —— **只传 7 参**，`AbilityCastContext` 另有 `Technique`(TechniqueId) 与 `TechniqueSkill`(CodexSkill) 两个字段，此处留默认 `TechniqueId.None`/`null`。⛔ 也就是说：**现在任何下游都拿不到「这是哪条技巧」**，只能拿到 `ctx.Entry.Id`——而 `TechniqueDef.ToEntry()`（`TechniqueDef.cs:92`）把技巧折成一次性 `AbilityCodexEntry` 时 **Id 填的就是技巧 id（`tq_*`）**，所以按技巧 id 选特效可以走 `ctx.Entry.Id`，或补传第 8 参。

**8) 演出插入点（现有）** `:79` `if (!TechniqueShow.Play(ctx, def)) AbilityCodexShow.Play(ctx);`
- `Code/Combat/Fx/TechniqueShow.cs:17` `Play` 按 `pDef.Kind` 分派 8 型，每型是**固定四拍**的 sprite 图元编排（注释原文：起手聚气 Gather → 释放主形态 → 命中定帧 Freeze/SlowMo/暗角 → 余韵残痕 Scorch/余烬），返回 `false` 表示未编排、回落通用。
- 回落层 `Code/Combat/Fx/AbilityCodexShow.cs:16` 按 `entry.Pattern` 分派 Burst/Beam/Field/Wave/Buff。
- **唯一常驻钩子**：`TechniqueShow.FieldRuneTick(entry, center, radius)`，由 `TechniqueFieldSystem.OnTick`（`TechniqueFieldSystem.cs:37`）按 0.5s 节拍调，每拍随机浮一枚符印——即「留场期间的 loop 层」已有先例。
- 两层都用 `CombatFxPrim` 程序化图元 + `CombatFxArt` sprite，**像素特效层（`Code/Combat/Fx/PixelFx/`）目前没有任何运行时调用点**（全仓只有 `tools/pxfx-render` 消费 `PxEffects`）。

**9) 结算（命中判定在哪）** `:83` `AbilityKit.ExecuteDefault(ctx)`（`Runtime/AbilityKit.cs:26`）：按 `EffectKind` 走 `AreaDamage`/`AreaStatus`/`ApplyAreaHeal`/`SummonEngine`/`AbilityShift`/`CombatFx.ApplyTerrain`，`radius = Clamp(entry.Radius,1.2,7)`。**没有投射物飞行、没有逐帧命中判定**——伤害在施法同帧落到以落点为中心的圆内，`DamageOf` 决定数值。所以不存在「飞行命中时刻」这种时间锚，只能以施法帧（t=0）+ 编排内部的视觉延时（如 TechniqueShow 里 `arcSweep=0.13f`）来对齐。

**10) 留场** `:91` `AbilityKit.SpawnField(ctx, fieldRadius, Duration, 0.5f)` → `AbilitySystemManager.AddField`；`CombatFxFramePatch.cs:64` 每帧（高速档 stride 4）调 `AbilitySystemManager.Tick(step)` → 0.5s 节拍里跑 `OnTick` / `OnFieldEnter` / `OnFieldStay` / `OnFieldExit` / `OnExpire`。`TechniqueFieldSystem` 的结算口径：进场 25% 冲击、留场每跳 6%、每跳点燃 2 格可燃地；**走出去不灭火**。

**11) 记账** `:99` `state.CastCount++ / LastCastAt = now`，供冷却与统计。

**旁路（不属于技巧）**：超能被动由 `AbilityStatusPatch.cs:71` 的 `getHit` 钩子 → `AbilitySystemManager.NotifyHit`，`:238` 受击 → `NotifyStruck`；`AbilitySystemManager.Cast`（`:113`）是**预留出口**，注释明写「超能是修炼途径，不由此出口触发」，当前无调用方。9 条火律的专属被动实现（`Runtime/Unique/ByEntry/Element/*System.cs`）只做结算，**零 FX 代码**。

## 三、对「用 244 条特效做演出」的直接影响

1. 演出主键 = 技巧 id（`tq_*`）+ `TechniqueId` 类别；超能 id 只在被动显化里当主键。
2. 接入点现成：`TechniqueShow.Play` 内部（按 `pDef.Id` 查表）或它前面新加一层；常驻 loop 走 `TechniqueFieldSystem.OnTick` 已有节拍。
3. 需要补的一处：`TechniqueCaster` 构造 ctx 时没传 `Technique`/`TechniqueSkill`（第 8/9 参），按技巧 id 选表要补这一行，或统一用 `ctx.Entry.Id`。
4. 时间锚只有 t=0（施法帧）；「相对命中」= 相对 t=0 的编排内延时，不存在真实弹道命中时刻。
5. 像素层无运行时宿主：`IPxEffect` → `Texture2D/Sprite` → 场景的桥、序列编排（多特效叠加/延时/缩放/色相）都需新建；`PxPainter` 无色相改写 API，配色偏移要在合成阶段做 HSL 旋转。
