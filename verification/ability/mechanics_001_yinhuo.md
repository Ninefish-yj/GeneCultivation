# 引火（sprite_001）技巧机制设计案 · 第一批草案

> 状态：`draft-awaiting-approval`。本批只做机制设计，**未落库、未接运行时、未更新预览页**。
> 术语：超能=修炼途径，不出手；技巧=可主动施放的成型手段（代码 `Technique`/`Trick`，中文「技巧」）。
> 旧版以 fx 时序为主轴的草案（`tech_design_001_yinhuo.json/.csv`）降级为附录，仅保留 fx 选型理由，不做时序编排。

## 0. 设计依据：现有实码摘录（文件:行号 + 行为）

### 0.1 九条火律被动实现（`Code/Realm/AbilityCodex/Runtime/Unique/ByEntry/Element/`）

被动只在承用者**命中 / 受击 / 常驻节拍**上显化，不主动出手。命中通知上游：`Code/Combat/AbilityStatusPatch.cs:18-23`（双方均为承用者/登神单位时，受害者 `getHit` 调 `NotifyHit(attacker, victim)`）；受击通知：同文件 `:238`。

| 条目 | 系统文件:行 | 触发时机 | 条件/冷却 | 行为与数值 | 状态 |
|---|---|---|---|---|---|
| sprite_001 引火 | `EmberTouchSystem.cs:14-33` | `OnHit`（命中敌人） | 无被动冷却；余温窗口 `EmberWindow=8s`（`:9`） | 无标记：`AreaStatus burning` = 条目 StatusDuration(3.0s)，随后 `Mark` 受害者（`:31-32`）。窗口内再命中：`ConsumeMarkWithin` 成功 → `AreaDamage` = `DamageOf × 0.35`（`RekindleMul`，`:10`），半径 clamp(条目 Radius, 1.2, 2.4)（`:20`），`burning 4.5s`（`:26-27`），标记消费 | burning |
| sprite_002 薪火 | `SelfKindlingSystem.cs:15-44` | `OnHit` + `OnTick` | 触发冷却 4s（`:10`）；自付最大气血 2%（`:9,:21`） | 自身脚下 `SpawnField` 半径 clamp(1.5,3.0)、3.0s、节拍 0.75s（`:27-30`）；首跳 `DamageOf×0.08` + `burning 0.6×StatusDur`（`:32-35`）；节拍 `DamageOf×0.06` + `burning 1.6s`（`:41-43`） | burning |
| sprite_003 焚风 | `BurningWindSystem.cs:16-30` | `OnHit` | 冷却 3.5s（`:11`）；半径 1.8（`:12`） | `DamageOf×0.15` + burning + `weakened 2.5s`（`:9`）+ 击退 1.0 格（`:10,:29`） | burning / weakened |
| sprite_004 熔骨 | `MeltBoneSystem.cs:17-32` | `OnHit` | 冷却 2.5s（`:10`）；自付气血 1%（`:12,:23`）；半径 1.4（`:11`） | `DamageOf×0.30` + `weakened 3.0s`（破防近似，`:30`）+ `burning 0.6×StatusDur` | burning / weakened |
| sprite_005 燎原 | `PrairieFireSystem.cs:15-51` | `OnHit` + `OnTick` + `OnExpire` | 冷却 9s（`:10`）；节拍 1.0s（`:9`）；场域 4s（`:11`） | `Terrain` 火 0.75（`:26`）；`SpawnField` 半径 clamp(2.5,4.5)（`:23,:31`）；首跳 `DamageOf×0.12`；节拍 `×0.08` + burning 2s；收尾 `×0.06` 回卷 | burning |
| sprite_006 心火 | `HeartFlameSystem.cs:16-28` | `OnHit` | 冷却 2s（`:11`）；自付气血 1.5%（`:12,:22`）；半径 1.4 | `burning 2.5s`（`:9`）+ `DamageOf×0.12`（`:10,:26-27`）。条目自带 `rage 10s`，被动本体未挂 rage | burning |
| sprite_007 焚天 | `SkyBurnSystem.cs:17-32` | `OnHit` | 冷却 6s（`:11`）；自付气血 2%（`:12,:23`）；半径 2.5（`:11`） | `DamageOf×0.30` + `Terrain` 火 0.85（`:29`）+ burning + 击退 1.5 格（`:9,:31`） | burning |
| sprite_008 余烬不熄 | `UndyingEmberSystem.cs:14-18` | `OnStruck`（受致命一击） | 折灰冷却 45s（`:9`） | `NegateLethal`：致命时完全抵挡并回复最大气血 25%（`:10,:17`）；非致命/冷却中返回 1（不减免） | 无（免死） |
| sprite_009 涅槃 | `NirvanaSystem.cs:14-27` | `OnStruck` | 冷却 120s（`:9`） | `NegateLethal` 回复 100%（`:17`）；抵挡成功且存活时，半径 5 格 `DamageOf×0.40` + burning（`:21-24`） | burning |

### 0.2 现有 4 条技巧的真实结算路径（`Technique/TechniqueDb.cs`）

技巧不是纯壳：施放后 `TechniqueCaster.Cast` 把 `TechniqueDef` 折成一次性目录条目（`TechniqueDef.ToEntry`，`TechniqueDef.cs:91-99`），走既有 `AbilityKit.ExecuteDefault` 管线。

| 技巧 | 数据（`TechniqueDb.cs`） | 管线实际行为（`AbilityKit.ExecuteDefault`） |
|---|---|---|
| tq_liaoren 燎刃 | `:15-23` Melee / Damage / Burst / Radius1.6 / Duration0.6 / burning2.5s / CD3 / Tier1 / None | Damage 分支（`AbilityKit.cs:41-44`）：圆心 `DamageOf` 全额 AoE + burning 2.5s |
| tq_liushi 流矢 | `:26-34` Ranged / Damage / Beam / Radius1.2 / Duration0.5 / burning3.0s / CD5 / Tier2 / None | 同上 Damage 分支；**Beam 只是形态标签，无弹道**，同帧在目标点结算 |
| tq_zhuohuan 灼环 | `:37-45` Field / Damage / Field / BodyHeat0.03 / Radius1.9 / Duration6.0 / burning3.0s / CD10 / Tier3 | Damage 分支 AoE；**留场被 `FieldRealmGate=6` 拦住**：RequireRealmTier=3 < 6，`isField=false`（`TechniqueCaster.cs:66-67`），六阶以下只算落点 |
| tq_huibu 灰步 | `:48-56` Mobility / Move / Wave / Radius1.8 / Duration0.4 / weakened2.0s / CD6 / Tier3 / None | Move 分支（`AbilityKit.cs:86-94`）：`AbilityShift.ShiftForAbility` 位移 + 落点状态 + `DamageOf×0.20` |

### 0.3 施放与结算规则常量（实码）

- **槽位**：`TechniqueBarLayout.cs:11` `Slots=9`（键 1–9）；`TechniqueBar.cs:76` `CollectForActor` 只列 `RequireEntryId == 当前持有途径` 的技巧，未绑定槽按 `_known`（=库数组顺序）自动填充（`:83`）。
- **准入**：`TechniqueDb.CanUse`（`:93-101`）：途径一致 + 境界 `CultivationData.GetRealmTier` ≥ `RequireRealmTier`。
- **冷却**：`AbilityRuntimeState.Of(caster, def.Id).LastCastAt`（`TechniqueCaster.cs:31-34`），每条技巧独立计时。
- **代价**：`AbilityCostEngine.Pay`（`AbilityCostEngine.cs:10-47`）；气血门槛校验 `HealthCostRatio` + 12% 余量（`TechniqueCaster.cs:40-42`）。
- **目标解析**：`pTarget` 空/死亡/自身 → 回退 `attack_target`（`TechniqueCaster.cs:45-47`）；自心判定：Heal/Shield/Buff/Utility(Buff|Field) 或 Pattern==Field（`AbilityAnchor.cs:78-86`、`TechniqueCaster.cs:51`）。
- **半径**：`ExecuteDefault` clamp(1.2, 7)（`AbilityKit.cs:33`）；状态时长 clamp(0.5, 12)（`:36`）；自身状态 clamp(0.5, 30)（`:207`）。
- **场域**：六阶起才有留场（`TechniqueCaster.cs:14,66-67,98-106`）；`TechniqueFieldSystem`：进场 25%、留场每跳 6%、每跳点 2 格可燃格、离场不灭火（`TechniqueFieldSystem.cs:15-17,47-69,81-93`）；场域状态时长 clamp(1,4)（`:29`）。
- **伤害基数**：`DamageOf = (72 + Tier×34) × max(0.2, Power) + stats.damage×0.9×Power`（`AbilityKit.cs:134-144`）。
- **标记**：`Mark/ConsumeMark/ConsumeMarkWithin`（`AbilityKit.cs:186-202`）；标记字典按 **systemId** 隔离（`AbilityRuntimeState.cs:15-39,49-60`）——被动条目标记与技巧状态互不可见。
- **位移**：落点距离 1–7 格；不可落液体/岩浆/阻挡（Space/Time 系除外）（`AbilityShift.cs:8-10,42-52,69`）；位移自身冷却 0.6s（`:12`）。

## 1. 引擎现有能力边界（设计只许落在边界内）

### 1.1 枚举全集（不新增值）

- **EffectKind 11**（`AbilityCodexTypes.cs:16-20`）：Damage, Dot, Heal, Shield, Buff, Debuff, Control, Summon, Move, Terrain, Utility。
- **Pattern 10**（`AbilityCodexTypes.cs:22-25`）：Burst, Projectile, Field, Beam, Chain, Slash, Wave, Summon, Attach, Buff。
- **CostKind 15**（`AbilityCodexTypes.cs:10-14`）：None, Health, Blood, BodyHeat, Lifespan, Memory, Emotion, Sense, Environment, Fate, Soul, Sanity, Time, Freedom, Identity。
- **TechniqueId 8**（`AbilityCodexTechniqueTypes.cs:7-17`）：Melee, Ranged, Field, Summon, Boon, Hex, Mobility, Oracle（`None=0` 不占槽）。

### 1.2 可用状态白名单（`AbilityKit.cs:237-253`，白名单外一律被置 null 丢弃）

`burning, poisoned, frozen, stunned, slowness, shield, rage, dodge, weakened, slow, ds_rooted`（`ds_rooted` 按系别派生 `ds_rooted_element`，`RootedStatusResolver.cs:123-127`）。

### 1.3 可挂的结算原语（`AbilityKit`）

`AreaDamage / AreaStatus / SelfStatus / AreaHeal / SelfHeal / SpawnField / Mark / ConsumeMark(Within) / Knockback / Terrain`；召唤走 `SummonEngine.TrySummon`（`AbilityKit.cs:75-84`）。

### 1.4 阶段结构（成长路径落点）

每条技巧槽持有 3 个阶段技能（本源 / 变式 / 奥义），`CodexTechniqueSlot.Skills[3]`（`CodexTechnique.cs:8-44`）；阶段解锁看境界 `RealmMin` + 承用年数 `YearsMin`（`AbilityCodexSkills.cs:16-36`、`AbilityCodexStages.cs:20-36`）。当前 Element 系技能/变式数据均为空表，待按新口径重建（`AbilityCodexSkillData.Element.cs:6-9`、`Variants/AbilityCodexVariantData.Element.cs:9-11`）。

## 2. 引火 001 技巧设计案（第一批 6 条）

### 2.0 批次总览

| # | 技巧 | id | TechniqueId | EffectKind / Pattern | 定位 | 门槛 | 代价 | CD |
|---|---|---|---|---|---|---|---|---|
| 1 | 燎刃 | tq_liaoren | Melee | Damage / Burst | 近身单体 | 1 | None | 3s |
| 2 | 流矢 | tq_liushi | Ranged | Damage / Beam | 远程单体 | 2（既有值，见注） | None | 5s |
| 3 | 引燃 | tq_yinran | Field | Damage / Wave | 范围点燃 | 1 | BodyHeat 0.03 | 10s |
| 4 | 退火 | tq_tuihuo | Mobility | Move / Wave | 位移脱身 | 1 | None | 6s |
| 5 | 余温护体 | tq_yuwen | Boon | Shield / Buff | 自保护盾 | 1 | None | 14s |
| 6 | 复燃 | tq_furan | Hex | Debuff / Attach | 咒蚀标记/连招 | 1 | BodyHeat 0.02 | 8s |

场景互斥：1/2 单体（近/远），3 范围，4 脱身，5 自保，6 连招咒蚀。6 ≤ 9 槽位，不拆层。

### 2.1 燎刃 `tq_liaoren`（实兵，沿用既有数据）

- **定位**：近身单体出手。把余温压进刃口，贴脸一下既砍又烧；批次内唯一近战槽。
- **设计意图（对应 001 被动）**：被动「命中即点燃 + 留余温标记」的近战显化。技巧伤害命中受害者后，仍由被动 `OnHit` 在同次命中上补 `burning` 与余温标记；技巧自身不另存标记。
- **触发条件**：自施，目标取 `attack_target`；途径 sprite_001；境界 ≥1；无代价；冷却 3s。
- **行为流程**：
  1. 起手：选中攻击目标，`CanUse` 校验途径/境界，冷却与气血校验通过。
  2. 判定：目标为空回退自身攻击目标（`TechniqueCaster.cs:45-47`）。
  3. 结算：Damage 管线（`AbilityKit.cs:41-44`）——圆心目标点 `DamageOf(Power 1.00)`，半径 1.6，挂 `burning 2.5s`。
  4. 残留：本次命中经 `NotifyHit` 触发被动，受害者被标记余温（8s 窗口）；标记消费权在被动条目。
- **数值表**：

  | 字段 | 值 | 口径 |
  |---|---|---|
  | Power | 1.00 | 直接挂 `DamageOf` 系数 |
  | Radius | 1.6 | 估算，待平衡校准（clamp 下限 1.2） |
  | Duration | 0.6s | 演出/结算占位，Damage 分支不取留场 |
  | StatusId / 时长 | burning / 2.5s | 白名单内 |
  | Cooldown | 3.0s | 技巧独立冷却 |
  | Tier | 1 | 伤害基数阶位 |

- **成长路径**：本源=现状（近战单点）；变式（Stage2）Power 1.15、半径 1.9、burning 3.5s；奥义（Stage3）命中已带余温目标时，伤害段按被动复燃口径放大（读被动标记，见缺口 G1）。
- **文案五件**：
  - 机制描述：把余温压进刃口，贴上去的一下不只是砍，还烧。
  - 场景文案：一指点出，火从接触处开始算账。
  - 代价文本：无。
  - 计数器口径：冷却 3s；余温标记由本条被动自身消费，不跨技巧共享。
  - 注脚：近身后手短，命中距离以半径 1.6 格为准。
- **连招/互斥**：连招起手位——命中挂余温后，8s 内接 流矢/复燃 的再命中，由被动触发复燃爆开。与流矢互斥场景（近/远），不叠伤害系数。

### 2.2 流矢 `tq_liushi`（实兵，沿用既有数据）

- **定位**：远程单体。把一点余温顺着手甩出，批次内唯一远程槽。
- **设计意图**：被动点燃的远程显化；**无飞行弹道**，Beam 同帧在目标点结算。
- **触发条件**：自施，目标 `attack_target`；途径 sprite_001；境界 ≥2；无代价；冷却 5s。
- **行为流程**：起手选目标 → 判定 → Damage 管线 `DamageOf(Power 1.10)`，半径 1.2，`burning 3.0s` → 残留被动余温标记。
- **数值表**：Power 1.10 / Radius 1.2 / Duration 0.5s / burning 3.0s / CD 5s / Tier 2。半径与时长为既有值，待校准。
- **成长路径**：本源现状；变式半径 1.5、burning 3.5s；奥义二次命中复燃时伤害外溢 0.4 格小 AoE。
- **文案五件**：机制「火不必等贴脸，把一点余温顺着手甩出去，就是一支箭。」；场景「火线离手，落点先亮。」；代价「无」；计数「冷却 5s；无弹道，落点即命中」；注脚「既有门槛 2 阶，与 001 Tier=1 未严格对齐，是否降 1 阶待指示」。
- **连招/互斥**：与燎刃互为远近位；命中后同样进 8s 余温窗口。
- **缺口**：无飞行时刻/瞄准线/中途拦截（G2）。

### 2.3 引燃 `tq_yinran`（新设计）

- **定位**：范围点燃。一次认下一片可燃物，替代单体手段处理成群目标。
- **设计意图**：被动「认下可燃物」的范围版。低阶无留场能力（见下），六阶变式才走场域节拍。
- **触发条件**：自施，落点取目标点（Pattern 选 Wave 而非 Field，避免被 `TechniqueCaster.cs:51` 强制拉到自身脚下）；途径 sprite_001；境界 ≥1；代价 BodyHeat 0.03；冷却 10s。
- **行为流程**：
  1. 起手：选定落点。
  2. 判定：途径/境界/冷却/体温代价（BodyHeat 自挂 slowness，`AbilityCostEngine.cs:23-25`）。
  3. 结算：Damage 管线 AoE，`DamageOf(Power 1.00)`，半径 2.6，`burning 4.0s`。
  4. 残留：场内被命中敌人各自进入被动余温窗口；**1–5 阶不留场**，烧过即散。
- **数值表**：

  | 字段 | 值 | 口径 |
  |---|---|---|
  | Power | 1.00 | 估算 |
  | Radius | 2.6 | 估算，待校准（上限 7） |
  | Duration | 6.0s | 仅六阶变式留场时生效；低阶为占位 |
  | StatusId / 时长 | burning / 4.0s | 白名单内 |
  | Cost | BodyHeat 0.03 | 自挂迟缓 |
  | Cooldown | 10s | |
  | Tier | 1 | |

- **成长路径**：本源=低阶落点 AoE；变式（Stage2，境界 ≥6）Pattern 转 Field、Duration 6s，接入 `TechniqueFieldSystem` 节拍（进场 25% / 留场 6% / 每跳点 2 格）；奥义场内 burning 续到 4.5s。
- **文案五件**：机制「一圈引线一次认下，落点一片同时被烧。」；场景「火不追人，火换一片地方着起来。」；代价「体温」；计数「冷却 10s；六阶以下只有落点，不成领域」；注「焦土贴片暂缺，见 G6/G9」。
- **连招/互斥**：范围位，不与单体技巧抢同一目标；场内敌人挂标记后可接复燃。

### 2.4 退火 `tq_tuihuo`（新设计）

- **定位**：位移脱身。借已经烧过的那片空气一步跨开，脱离近战包围。
- **设计意图**：001 体系里的身法位；落点留一点温，绊住追兵。
- **触发条件**：自施；目标缺省取自身/攻击方向；途径 sprite_001；境界 ≥1；无代价；冷却 6s。
- **行为流程**：
  1. 起手：面向脱身方向。
  2. 判定：境界/冷却；落点校验（不可液/浆/阻挡，`AbilityShift.cs:42-52`）。
  3. 结算：Move 管线（`AbilityKit.cs:86-94`）——`ShiftForAbility` 位移约 1.8 格；落点挂 `slowness 2.0s`；`DamageOf×0.20` 小烧伤。
  4. 残留：落点余温 1.5s（若实现需额外状态调用，列 G3）。
- **数值表**：Power 0.60 / Radius 1.8（位移距离兼落点圈）/ Duration 0.4s / slowness 2.0s / CD 6s / Tier 1。距离与迟缓时长为估算，待校准。
- **成长路径**：本源=短距脱身；变式位移 2.4 格 + 落点 burning 1.5s；奥义路径留短暂火痕（需地形/场域支持，G9）。
- **文案五件**：机制「沿已经烧过的地方后撤，落脚留一点温。」；场景「人化成灰退开，原地那片还冒着烟。」；代价「无」；计数「冷却 6s；位移自身 0.6s 公共冷却」；注「非空间系，不能穿墙」。
- **连招/互斥**：脱身位，不打爆发；与灰步（sprite_003 途径）分属不同途径，槽位互不可见。

### 2.5 余温护体 `tq_yuwen`（新设计）

- **定位**：自保护盾。把还没散尽的余温收回体表，短时间替承用者挡一下；批次内唯一自保位。
- **设计意图**：008 折灰免死的下位替代——001 阶段没有免死钩子，只能给短时护盾。
- **触发条件**：自施，自身中心（Shield 自动 selfCentered，`AbilityAnchor.cs:78-86`）；途径 sprite_001；境界 ≥1；无代价；冷却 14s。
- **行为流程**：
  1. 起手：无需选目标。
  2. 判定：境界/冷却。
  3. 结算：Shield 管线（`AbilityKit.cs:57-59`）——`SelfStatus shield`，时长取 `max(2, Duration)` = 6.0s；无 AoE 伤害。
  4. 残留：护盾存续期间不挂攻击状态。
- **数值表**：Power 0.80（Shield 管线不入伤害系数，占位）/ Radius 1.6（自身位占位）/ Duration 6.0s / StatusId shield 6.0s / CD 14s / Tier 1。护盾厚度无独立字段，走原版 shield 状态自身口径（G7）。
- **成长路径**：本源=短时护盾；变式护盾 8s + 受击回一点血（需技巧级 `OnStruck` 钩子，G5）；奥义护盾破碎时外溢一圈 burning。
- **文案五件**：机制「把还没散尽的余温收回体表，短时间替你挡。」；场景「他体表浮起一层暖色的壳。」；代价「无」；计数「冷却 14s；护盾时长 6s」；注「不是免死，挡不住致命一击」。
- **连招/互斥**：自保位，与进攻技巧错开冷却节奏；不替代 008 折灰。

### 2.6 复燃 `tq_furan`（新设计）

- **定位**：咒蚀/连招入口。对已燃目标追加一层灼蚀，促成「再点一次」的二次命中节奏。
- **设计意图**：被动「余温未散时再点一次，没烧完的部分爆开」的显式主动入口。**限制**：技巧状态字典与被动条目隔离（G1），本条不能主动读取/消费被动余温标记；爆开本仍是被动在后续命中时完成，本条只负责补状态与小额伤害。
- **触发条件**：自施，目标 `attack_target`；途径 sprite_001；境界 ≥1；代价 BodyHeat 0.02；冷却 8s。
- **行为流程**：
  1. 起手：选定目标。
  2. 判定：途径/境界/冷却/体温代价。
  3. 结算：Debuff 管线（`AbilityKit.cs:65-68`）——目标点 `burning 5.0s`（管线只挂单一状态，weakened 本次不叠，见 G3）；`DamageOf×0.25` 小额伤害。
  4. 残留：目标维持燃烧，等待被动下一次命中触发复燃爆开。
- **数值表**：Power 1.10 / Radius 1.6 / Duration 5.0s / burning 5.0s / BodyHeat 0.02 / CD 8s / Tier 1。半径与灼烧时长估算，待校准。
- **成长路径**：本源=补灼烧 + 小额伤害；变式判定目标已带 burning 时伤害倍率提到 0.35（需在技法层读目标 `hasStatus`，G5）；奥义持续烙印（无对应状态 id，G3）。
- **文案五件**：机制「在已认下的目标身上烙一个会自己爆的记号。」；场景「记号落下，等下一次火点上去。」；代价「体温」；计数「冷却 8s；不消费余温标记，只补燃烧」；注「与 001 被动的『再点一次』对应：爆开仍由被动完成」。
- **连招/互斥**：连招收尾位——燎刃/流矢/引燃先挂燃烧，8s 内复燃补层，再由任意命中触发被动复燃。不与引燃重复范围职责。

## 3. 缺口清单（想要但现有能力撑不起，交判）

| 编号 | 想要什么 | 现有什么 | 差在哪 | 建议 |
|---|---|---|---|---|
| G1 | 技巧主动读取/消费被动条目的余温标记，实现「先挂标记、技巧引爆」 | 标记字典按 systemId 隔离：被动用条目 id，技巧用技巧 id（`AbilityRuntimeState.cs:15-39,49-60`）；同 id 内才有 `ConsumeMarkWithin` | 跨条目状态通道不存在；技巧 `ctx.State` 拿不到被动条目状态 | 要么开放条目级标记可读 API，要么技巧复用条目 state；需主对话自决 |
| G2 | 飞行弹道：出手到落点有飞行段、可被拦截、有瞄准线 | Beam/Projectile 同帧落点结算（`AbilityKit.cs:39-117`），Pattern 仅为标签 | 无弹道时刻、无飞行体、无拦截判定 | 现版本放弃弹道，全部读作同帧落点 |
| G3 | 丰富状态：烙印/标记/破甲/流血/点燃层数积累；同次结算叠两个状态 | 白名单 11 种（`AbilityKit.cs:237-253`）；每条技巧单 StatusId；Debuff 分支只挂一个状态 | 白名单外状态被丢 null；无层数/DoT 叠加字段 | 破防暂用 weakened 近似；新状态需先入白名单并接原版状态机 |
| G4 | Chain 连环：一次命中跳跃到邻近目标 | Pattern Chain 枚举在册，但 `ExecuteDefault` 无 Chain 分支，落入 default Utility 兜底（治疗） | 无多目标跳跃逻辑 | 本批不用 Chain；需要时补分支 |
| G5 | 技巧级被动钩子：挂在技巧上的 OnHit/OnStruck/OnTick，受击回血、读目标状态加成 | 技巧只在施放同帧结算；场域技巧例外走 `TechniqueFieldSystem`；被动钩子只挂途径系统 | 技巧无受击/节拍入口；变式「已燃增伤」「受击回血」无挂载点 | 若要做，需在施放器或状态机加技巧级钩子，属新机制 |
| G6 | 低阶持久焦土/留场地形 | 六阶起场域（`TechniqueCaster.cs:14,66-67`）；Terrain 走 `CombatFx.ApplyTerrain` | 1–5 阶 Pattern Field 只落点；无持久焦土贴片 | 低阶放弃留场，六阶变式接场域链 |
| G7 | 独立护盾厚度字段 | Shield 管线只挂原版 shield 状态（`AbilityKit.cs:57-59`） | 无护盾值/吸收量字段，厚度由原版状态决定 | 厚度数值待原版状态口径确认后回填 |
| G8 | 自定义召唤物形象 | Summon 走 `SummonEngine.TrySummon`（`AbilityKit.cs:75-84`） | 无自定义实体；本批 001 不用 Summon 位 | 留待召唤系批次 |
| G9 | 位移路径火痕 / 持久地形贴纸 | 位移只改落点；地形改写走 Terrain 原语 | 路径段无逐格写入能力 | 奥义位暂记，不进本批结算 |

## 4. 待指示项

1. 流矢门槛：既有 2 阶 vs 001 Tier=1，是否降为 1 阶对齐。
2. 引燃低阶是否允许把 Pattern 写成 Field（演出标签）而结算仍按落点——当前设计选 Wave 避免被强制自心。
3. 退火落点状态选 slowness（绊追兵）；既有灰步用 weakened，两条途径不同，是否统一口径。
