# 07 战斗系统

> 战斗层由四块组成：**数值与压制**（补丁层）、**战斗 AI**（决策层）、**招式系统**（表现与判定）、**程序化特效**（演出层）。图元主体全部由代码绘制，不依赖贴图包；部分流派会优先取原版特效条（`VanillaFxStrips`），缺失时自动回退程序化。

## 1. 战力计算

文件：[CombatPowerCalculator.cs](../Code/Combat/CombatPowerCalculator.cs)（Actor 入口）、[CombatPowerCalculator.Core.cs](../Code/Combat/CombatPowerCalculator.Core.cs)（纯函数）

### 1.1 输入

- 原版属性：`damage`、`getMaxHealth()`、`attack_speed`、`armor`、`healing`；
- 基因能量加成：伤害/生命/护甲/攻速（`GeneEnergyCalculator`）。

### 1.2 公式

```text
单次伤害 = 基础伤害 + GE伤害
总生命   = 基础生命 + GE生命
护甲     = 基础护甲 + GE护甲
回血     = 基础回血
攻速     = 基础攻速 + GE攻速

总输出 = 单次伤害 × clamp(攻速/100, 0, 1.5) × (10 次/秒 × 10 秒)
有效生命 = 总生命 × (1 + max(0,护甲)/100) + max(0,回血) × 10 秒
战力 = √(总输出 × 有效生命 / 70)
```

- `SCALE=70` 的校准目标：普通人类战士 raw≈6.93e5 → 战力≈100；
- 开方压缩防止高阶属性膨胀导致战力失真；
- `CalculateFromSnapshot(...)` 供存档/无实例场景复用（不含 GE）。

### 1.3 境界压制

文件：[CombatRank.cs](../Code/Combat/CombatRank.cs)

- 即时压制（推荐，`EnableRealmSuppression`）：`getHit` 当场结算，每差 1 阶伤害衰减 **15%**，上限 **85%**；
- 回溯压制（兜底，即时压制关闭时）：年度结算回溯血量差，返还衰减部分；
- 反射信息（`attackedBy` 字段 / `GetAttackedBy` 方法）**只解析一次**并缓存。

### 1.4 平衡表

文件：[CombatBalance.cs](../Code/Combat/CombatBalance.cs)（推挤/位移）、[CombatBalance.Tiers.cs](../Code/Combat/CombatBalance.Tiers.cs)（数值表）

| 量 | 公式 |
| --- | --- |
| 视觉半径 | `(0.8 + tier×0.06) × 1.2` 格 |
| 伤害半径 | 视觉半径 × 1.90 |
| 地形破坏半径 | 视觉半径 × 1.35 |
| 重击视觉半径 | `(0.55 + tier×0.05) × 1.9` |
| 特效缩放 | `0.85 + (tier-1) × 0.5/12` |

> 设计原则：**先确定演出画多大，再反推判定半径**，避免「特效一小圈、判定半屏」。近战交手还有 `SkirmishPulse` 的后撤节奏（只做水平位移，防止单位被抬到天上）。

## 2. 核心补丁：`Actor.getHit`

文件：[AbilityStatusPatch.cs](../Code/Combat/AbilityStatusPatch.cs)

`[HarmonyPatch(typeof(Actor), "getHit")]` + `[HarmonyPrefix(Priority.First)]`，是整个战斗体系的入口：

```text
1. 伤害<=0 / data 为空 → 早退
2. cosmetic = !AnnualTickManager.IsHighSpeed（>50× 跳过纯表现）
3. 自伤拦截：attacker == victim → 伤害置 0
4. 11 阶+ 免疫无来源环境伤害（溺水/岩浆/燃烧）
5. 记录最近攻击者（供眩晕抵抗）
6. 受击演出（仅超能/登神参与，避免干扰原版路人战斗）
7. 状态抗性 / 护盾 / 闪避 / 能量抵伤 / 境界压制
8. 招式/副手/虚拟武器钩子
9. 高倍速下跳过命中火花/漫画帧/叙事/电链/武器光效
```

设计要点：

- **先判空再计算**，任何反射读取只做一次；
- **技能/被动造成的伤害必须把施法者作为 `attacker` 传入 `getHit`**（不能传 `null`），否则境界压制、伤害加成、超能加成全部失效；已覆盖 `AbilityCodexEffect`、`RealmFeatures` 等施法入口；
- 表现层与结算层严格分离，高倍速/UltraLow 下只保结算；
- 自伤拦截避免 AOE/反射把施法者自己算进去。

### 2.1 相关补丁

| 文件 | 目标 | 作用 |
| --- | --- | --- |
| `RealmSuppressionPatch` | `Actor.getHit`（反射解析 5/7 参数重载） | 即时境界压制 |
| `HealthSuppressionPatch` | `Actor.restoreHealth` 等 | 战斗中全局治疗压制（防边打边满血） |
| `StatusResistPatch` | `BaseSimObject.addStatusEffect` | 按境界差抵抗眩晕/冰冻等 |
| `EnergyAbsorbPatch` | 受伤入口 | 消耗超能能量抵伤 |
| `OffhandAttackHook` | `CombatActionLibrary` | 副手/虚拟武器攻击插入 |
| `OffhandWeaponSystem` / `VirtualWeaponSystem` | — | 双持与无形武器（气刃/元素爪） |

### 2.2 受击方超能反应（`OnStruck`）

文件：[AbilitySystemManager.cs](../Code/Realm/AbilityCodex/Runtime/AbilitySystemManager.cs) / [AbilityStruckKit.cs](../Code/Realm/AbilityCodex/Runtime/AbilityStruckKit.cs)

与 `NotifyHit`（攻方「我打中了谁」→ `OnHit`）正交的**受击方**派发：`GetHit_Prefix` 在前述全部伤害乘算完成、`pDamage = damage` 写回之前，调用 `AbilitySystemManager.NotifyStruck(受击者, 攻击者, 最终伤害)`，解析受击者的图鉴条目并调用 `AbilitySystem.OnStruck`，把返回的伤害倍率（0~1）乘进最终 `damage`。

- **高速模拟下也生效**：不像 `NotifyHit` 被 `cosmetic` 门控，减伤/反弹/免死是结算逻辑，必须在快进中也成立；仅受击特效按 `AbilityRuntimeState.LastFxAt` 节流（每单位每能力 0.25s）避免国战刷屏。
- **递归守卫**：反弹会对攻击者再次触发 `getHit`，`_struckDepth > 0` 时直接返回 1f，杜绝两个反应单位乒乓死循环。
- **覆盖设定行为**（v1.0.8 起，15 条）：反弹/偏转（冥镜 287、镜面反射 347、报应 310、荆棘甲 249、沸血护体 087、骨刺 072、障壁 170、力场 353、次元壁 182、绝对防御 194）由 `AbilityStruckKit.Reflect` 落地；致命豁免（猫九命 052、替死符 319、天命护体 313、回光 209、换心 090）由 `AbilityStruckKit.NegateLethal` 落地（仅 incoming≥当前气血触发，带冷却）。

## 3. 战斗 AI

目录：`Code/Combat/AI`
驱动：普攻命中（`attackMeleeAction` / `attackRangeAction` 的 Postfix，见 `RageSystem.cs`）
→ `CombatBrain.OnNormalAttack( attacker, target )`

### 3.1 触发与降级

文件：[CombatBrain.cs](../Code/Combat/AI/CombatBrain.cs#L40-L83)

```text
OnNormalAttack(self, enemy):        // 打中这一下才决策
  世界暂停 / 一方已死 → 返回
  境界 < 2，且无超能且境界 < 11 → 返回
  距上次接招 < 1.2s → 返回（防连放）
  DecideFor(self, enemy)

Tick(dt):                           // 每帧，只剩常驻表现
  世界暂停 → 返回
  距上次 < CurrentInterval → 返回（按性能档位节流）
  若本局从未收到普攻回调（钩子未生效）→ RunDecisions() 退回轮询
  EnsureAmbientAuras()              // 11 阶+ 常驻浮光
  清理死亡单位记录
```

- 轮询降级路径用 `WorldQuery.SnapshotNearby(centerTile, 24, 60f)` 只取**镜头附近**单位（chunk 分区）；
- 每拍最多 80 个单位，避免人口爆炸；
- 参与门槛：已有超能，或境界 ≥11；
- 招式冷却（`CombatMoveDirector.CanUse`）+ 1.2s 接招间隔构成双闸。

### 3.2 单单位决策

文件：[CombatBrain.cs](../Code/Combat/AI/CombatBrain.cs#L101-L224)

```text
用普攻打中的目标（轮询降级时取最近敌人，含威胁评估）
选招式：按图鉴效果/形态 + 境界 + 距离 + 冷却
处理：衔击/群战/残血/威胁比/距离克制
执行 CombatMoveDirector.Execute
```

### 3.3 其它 AI 组件

| 文件 | 职责 |
| --- | --- |
| `CombatThreat` | 威胁值计算（血量/距离/境界/近期伤害） |
| `CombatRead` | 读招反击：境界不低于攻击者时概率格挡卸力并开反击窗口 |
| `CombatStanceAI` | 走位/保持距离/绕后/撤退 |
| `CombatStyle` | 战斗风格（激进/均衡/保守）与招式偏好 |
| `CombatTargeting` | 目标筛选 |

## 4. 招式系统

目录：`Code/Combat/Moves`

### 4.1 数据模型

文件：[CombatMove.cs](../Code/Combat/Moves/CombatMove.cs#L62-L94)

`CombatMove` 字段：`Id/Name/Desc/Cooldown`、触发距离/范围、伤害倍率、标签、`LinkIn/LinkOut`、`IsGrapple/IsCounter`、演出参数。

### 4.2 注册表

文件：[CombatMoveRegistry.cs](../Code/Combat/Moves/CombatMoveRegistry.cs)

- 注册 **49** 个招式；
- 覆盖元素系、血神系、机械系、时空系、召唤系；
- 另有「战斗本能」招式：挑空、追击、擒拿、防反，并设置 `LinkIn/LinkOut` 形成连段；
- 图鉴效果 → 招式匹配（同一超能不同距离/境界使用不同招）。

### 4.3 导演

文件：[CombatMoveDirector.cs](../Code/Combat/Moves/CombatMoveDirector.cs)

| API | 作用 |
| --- | --- |
| `CanUse(by, move)` | 距离/冷却/状态检查 |
| `GetCooldown(by, move)` | 读取 `ds_cd_*` |
| `Execute(move, by, target)` | 执行招式（判定 + 演出） |
| `Execute(move, by, pos, targetPos, target)` | 定点执行 |
| `Tick(dt)` | 推进招式时间轴（姿态/命中帧/收招） |
| `LastMoveOf(by)` | 连段判定 |
| `ClearAll()` | 读档清理 |

招式生命周期：`起手 → 位移 → 命中判定 → 受击 → 收招/连段窗口`；`CombatMovePose`/`CombatImpactPose`/`CombatLink`/`MoveEasing` 负责姿态与衔接。

### 4.4 异能专属攻击模板

文件：[AttackTemplateManager.cs](../Code/Combat/Fx/Effects/AttackTemplateManager.cs)

模板管理器复用 `ElementTraceFx` 的主导原素判断，不另建基因或技能映射。图鉴条目只声明数值、形态与图元，由导演自动选择系别演出；当前只实现火系与雷系，其余系别完整回退原有路径。

| 系别 | 接管的招式形态 | 基础演出 |
| --- | --- | --- |
| 火系 | `Blast`、`Beam` | 火球按距离飞行，火星拖尾；到达后爆炸、飞溅火星并生成短时地面燃烧环 |
| 雷系 | `Strike`、`Chain` | 抬手引雷，折线闪电从天而降；命中白闪、雷系爆点、地面电弧环与旁支电弧 |

接管与回退规则：

- 模板返回 `false` 表示系别不匹配，继续执行原通用演出；返回 `true` 表示该系别已接管本次演出。
- 系别匹配但被离屏、缩放、高倍速或性能门禁跳过时仍返回 `true`，避免额外退回通用激光或砸地特效。
- 火、雷的辅助速度线使用专属主色，其他系仍使用原境界色；召唤演出不变。
- `Double`、`Triple`、`Pulse`、`Cascade` 继续由原 `RhythmExtra` 编排，模板不复制节奏系统。
- 模板只生成视觉粒子与姿态，不结算伤害、不修改冷却、不添加控制状态；原伤害公式和 `getHit` 调用顺序不变。

## 5. 程序化特效

目录：`Code/Combat/Fx`（约 33 个文件）

### 5.1 分层

```mermaid
flowchart TD
    P[CombatFxFramePatch] --> G[FxGovernor<br/>性能分档 + 帧健康]
    P --> D[CombatFxDirector<br/>演出编排]
    D --> CORE[CombatFxCore<br/>图元/时间轴/屏幕检测]
    D --> ART[CombatFxArt<br/>纹理与图元生成]
    D --> MANGA[CombatFxArt 像素帧<br/>程序化像素动画]
    D --> ELEM[AbilityCodexArt<br/>图鉴图元]
    D --> AURA[CombatAuraFx / RealmAuraFx / DomainAuraFx<br/>常驻光环/领域]
    D --> SND[HitStop / Narrative<br/>顿帧/叙事]
    M[Moves/CombatMoveDirector] --> D
    B[AbilityCodex/AbilityCodexFx] --> D
```

### 5.2 门禁与预算

文件：[CombatFxDirector.cs](../Code/Combat/Fx/CombatFxDirector.cs#L22-L45)、[FxGovernor.cs](../Code/Combat/Fx/FxGovernor.cs#L23-L55)

- 全演出条件：世界运行中 + 相机缩放 ≤ `MaxFullZoom`（85）+ 目标在屏幕内（`CombatFxCore.OnScreen`）；
- **宽门禁**（v0.59.30）：重招/大招在 `Execute` 期间 `BeginWideGate`，缩放上限放宽到 `MaxCoreZoom`（260），
  拉远看国战时仍能看到技能轮廓；轻招仍受 85 限制。受击（`FxComposition.HitImpact`）与常驻光环不走门禁，所以
  "只剩受击和装饰"= 相机缩放超过上限，开 `EnableVerboseLog` 会打印 `[FxGate] 相机缩放 X > 上限 Y`；
- `PerfGovernor.FxAllowed` 为假（UltraLow）直接跳过；
- `FxGovernor` 将特效分 S/A/B/C 级，按帧健康度决定「生成 / 更新 / 跳过」；
- 高倍速（>50×）整体关闭演出，只保留结算。

### 5.3 主要演出

| 文件 | 内容 |
| --- | --- |
| `CombatFxDirector` | 技能释放、命中、受击、死亡、领域演出编排 |
| `CombatFxCore` | 粒子池、生成/回收、材质与排序层、屏幕检测（v1.0.3 与逐帧驱动分文件：`CombatFxCore.cs` + `CombatFxCore.Tick.cs`） |
| `CombatFxParticle` | 单个粒子的状态与链式配置 API（`Sized/Color/Moving/Bend/...`，v1.0.3 独立成文件） |
| `VoidRiftFx` | 虚空裂隙/空间撕裂演出（破开—定格—收拢三段 + 程序化回退），由内容层经 `Code.Core.FxBridge` 调用 |
| `CombatFxArt` | 运行时生成纹理（像素粒子、像素帧动画、34 个 `Detailed*`、16 个 `Hand*`、27 个 `Atom*`）；按职责拆为 13 个 partial 文件，分工见 §5.3 |
| `AbilityCodexArt` / `AbilityCodexFx` | 图鉴条目主/副图元解析与专属演出编排 |
| `ElementTraceFx` | 按基因原素上色/选图元 |
| `CombatAuraFx` / `RealmAuraFx` / `DomainAuraFx` | 11 阶+ 常驻光环、境界法阵、领域 |
| `CombatFxHitStop` | 顿帧/击停（高阶轻击停） |
| `CombatNarrative` | 叙事化文字（受击/击杀小字） |
| `CombatSpotlight` | 主角聚光/镜头关注 |
| `FxChoreography` / `FxComposition` / `FxEase` / `FxAnchors` | 编排曲线/构图/缓动/锚点 |

> `CombatFxArt` 由 **13 个 partial 文件**组成，按"图元来源"拆分，新增图元时先找对应文件再动手：
>
> | 文件 | 职责 |
> |---|---|
> | `CombatFxArt.cs` | 字段、惰性初始化、键查表 |
> | `.Atlas.cs` | 1024² 共享图集，减少 draw call |
> | `.Generators.cs` | 基础纹理工厂（`Make`/`MakeShaded`、噪声） |
> | `.Shapes.cs` | 通用几何、斩击/剑气/闪电 alpha 函数 |
> | `.Glyphs.cs` | 元素/状态专属 alpha 图元 |
> | `.Detailed.Elements.cs` | 128px 元素图元（12） |
> | `.Detailed.Domains.cs` | 128px 领域/状态/冲击图元（11） |
> | `.Detailed.Weapons.cs` | 128px 兵器图元（8，**当前未接入任何调用**） |
> | `.Detailed.Shift.cs` | 位移断口环（3：主环/内环/外淡环），极坐标现画，落点涟漪专用 |
> | `.Atoms.cs` | 通用原子（12） |
> | `.Atoms.Series.cs` | 流派专属原子（时间/空间/命运/死亡/生命各 3） |
> | `.Handdrawn.cs` | 手绘件（16）+ 外部 PNG 覆盖表 `ApplyExternalOverrides` |
> | `.Prototype.cs` | 像素帧动画与帧缓存 |
>
> 旧线描图元库（RuneRing/Manga/Hit/Advanced 等）已在 v0.50.1 删除。各类图元"该怎么用"见 [特效规划手册](../AbilitySystemDesign/超能特效规划手册.md)。

### 5.4 打击感反馈（v0.48.3）

| 反馈 | 实现 | 说明 |
| --- | --- | --- |
| 命中震屏 | `CombatFxDirector.HitShake` | 按伤害/境界计算极轻幅度，全局 0.12 秒节流，避免眩晕 |
| 死亡爆发 | `CombatFxDirector.DeathBurst` | 通过 `LifecycleRegistry.RegisterActorDeath` 注册；6 阶+ 冲击波，10 阶+ 震屏 |
| 元素/境界差异 | `AbilityCodexFx`、`FxChoreography` | 命中图元按基因原素与境界缩放，攻击形态按图鉴条目/招式区分 |

> 命中入口统一在 `AbilityStatusPatch` 的 `getHit` 前缀：伤害结算完成后才触发震屏，**不改动任何伤害数值**。伤害数字飘字已按需求移除。

### 5.5 锚点规则

- `AnchorOf` 对齐 `current_position + move_jump_offset`，并按 `position_height` 抬升（限制在 -0.5~1.2 格，防止飞行单位特效飘天）；
- 所有演出以**单位身体中心**为基准（`FxAnchors.BodyCenterOffset`），不贴脚底/头顶。

### 5.6 运动语法（v0.59.31）

引擎层一直有速度积分（`CombatFxParticle.Vel / VZ / Drag / Gravity / Bounce`），差别只在业务层用不用。

| 生成方式 | 结果 | 用在哪 |
| --- | --- | --- |
| `FxEase.SpawnEased` | 定点：位置不动，尺寸与透明度缓动 | 环、法阵、地面残留、残影 |
| `FxEase.SpawnThrow` | 抛射：初速 + 阻力（+ 重力）+ 可选 `FaceVel` | 剑弧、剑气、碎石、尘浪、施法光核 |

- 剑弧（`CombatFxDirector.WeaponArc`）每段带径向初速 + 阻力，速度随扇形顺序递增 → "扫出去"；
- 剑气（`SlashArcCore` 帧书）从攻击者身前起飞，阻力衰减，读作"飞向目标"；
- 震地（`GroundSlam`）补贴地尘浪 4 团外推，补上环与碎石之间缺失的那层；
- 超能中心爆发（`AbilityCodexFx.SpawnBurst`）带外扩/上浮初速，多段时按径向散开。

跟随也有三种模式（`CombatFxParticle`）：

| 模式 | 字段 | 行为 |
| --- | --- | --- |
| 严格贴合 | 默认 | 每帧重设坐标（护盾、神形、附着特效） |
| 迟滞 | `Lagged(0.085f)` | 指数追随，被单位甩开再追平（环绕光点、浮光膜） |
| 死区留地 | `Stepped(0.62f)` | 走出该距离才重锚，并对旧位置 `GhostDecal` 留一枚渐隐残环（脚下光环） |

帧书（v0.59.32）：

- 循环帧 12→**16** 帧（`FlipFrames`），帧间步进角 30°→22.5°，火焰双频摆动不再顿挫；
- `CombatFxParticle.FramePhase`：循环帧书随机起始相位，满屏同类粒子不再锁步扇动；
- `Fps = 0` = 帧书全长按粒子寿命均摊（帧数贴合寿命，不受固定帧率限制）；
- 帧书接线：`BlastBurst` → 剑击落点 / 重击核心（原静态 `Burst`）；`LightningStrike` → 雷系贯穿落雷；
- 图库窗口（Shift+G）图元/超能演出页对帧书**实播翻页** + 胶片条逐帧预览，不再旋转静态帧假装动画。

外部帧书已下线（2026-11-29）：`gc_slash_arc_*`、`gc_blast_burst`、`gc_lightning_strike`、`gc_space_tear`、
`gc_domain_*` 等 66 套手绘素材整体迁至仓库 `HandDrawn/effects/`，**不进入模组包**；
`AbilityCodexFx`、`VoidRiftFx`、`DomainFieldFx`、`SlashEffect` 与专用招式 Fx 全部改为程序化演出，
段规格里的 `FrameBook` 列保留兼容但运行时不再消费。

领域法阵（`DomainAuraFx`）**脱体**：法阵扎在展开位置，人走出 0.85 半径才重立，脉冲与上升光点都从锚点发，而不是从人物脚下发。

### 5.6.1 领域帧书与三层分工（v0.59.36）

高阶单位脚下的常驻视觉按境界分工，**同一位置只允许一套负责"环/脉冲"**：

| 境界 | 承担者 | 图层/order | 内容 |
| --- | --- | --- | --- |
| 1~9 阶 | `RealmAuraFx` | Objects / 880~890 | 修炼纹覆盖层（不替换本体） |
| 6~10 阶 | `DomainFieldFx` | Ground / 2~4 | 程序化三层：罩内染色盘 + 边界环 + 核心呼吸 |
| 11 阶 | `DomainAuraFx` + `CombatAuraFx` | Ground / 5~12 | 登神法阵（脱体盘 + 外环 + 脉冲）+ 超能身份光环（脚下环 + 浮光膜 + 环绕光点） |
| 12 阶 | 以上 + `CelestialAuraFx`（2 条星轨）+ `CosmicDomainFx`（22 格星云） | Objects 856~880 / Ground 30001~30006 | 真神：两圈倾斜星轨随身，战斗中领域铺成深空 |
| 13 阶 | 以上 + `CelestialAuraFx`（3 条星轨 + 行星）+ `CosmicDomainFx`（30 格星云） | 同上 | 超神：诸星绕身，脚下三层法阵环交棒，只保留描边；领域内星云/恒星/流星齐备 |

- 11 阶+ 是**分层共处**而非让位：脚下元素底纹、登神法阵、身份光环各管一层，互不重复画环；
- 手绘序列帧书已于 v1.0.4 整体隔离出模组包（`HandDrawn/effects/`，源码不再引用），
  领域底纹全部走 `CombatFxArt` 的程序化图元；
- 常驻粒子 `Life = ∞` 不会自然到期，`StaticDictionaryCleaner` 必须走
  `DomainAuraFx.PruneDead` 等清理入口，直接删字典会泄漏粒子。

### 5.6.2 星辰绕身（v1.0.5，参考视频《执道境·诸星绕身》）

**观感**：不是一圈线框光环，而是三圈**像素虚线椭圆**——每块虚线都带三阶明暗（上亮/体/下暗），
块长与亮度沿轨道起伏；亮头是一枚四芒星，沿轨道掠过并按远近侧改变明暗；13 阶另带一颗带环行星。

**分层**：每圈轨道烘焙成两张贴图（`front` / `back`），按椭圆在屏幕上的上下半环分流，
前半 order 866、后半 order 860——星轨因此真的从角色身后穿过，而不是整圈浮在身前。

**实现**：

| 文件 | 职责 |
| --- | --- |
| `Celestial/CelestialOrbits.cs` | 纯数学：阶位→轨道数、`Evaluate` 椭圆求值、`TangentDegrees` 切线角、`IsNearSide` |
| `Celestial/CelestialArt.cs` | 烘焙：虚线环（320px）、四芒星、带环行星、星尘雾、星爆扇面；同种子虚线恒定 |
| `Celestial/CelestialAuraFx.cs` | 常驻渲染：每单位一份 Body（3 环 × 前后 + 亮头 + 行星 + 8 星尘），对象池复用 |

- 驱动点在 `CombatFxFramePatch` 的**逐帧**段（不能塞进 20Hz 的光环块，否则公转一顿一顿）；
- 同屏上限 6 个单位（12 阶起本就稀缺），相机 `orthographicSize > 34` 或换世界整层回收；
- 开关 `EnableCelestialAura` 关闭时 `RealmAuraFx` 恢复 13 阶三层法阵环，不会变成"什么都没有"。

### 5.6.3 领域星云（v1.0.6，参考视频《执道境·诸星绕身》后半段「维度宇宙」）

**观感**：真神进入战斗后，脚下不再只有 4 格法阵，而是一整片深空——

- **深空盘**（12 阶半径 22 格 / 13 阶 30 格）：暗角式压暗地表并偏蓝，中心留亮（角色仍看得清），边缘羽化归零，不会在屏幕里露出圆盘硬边；
- **星云带**：两条反向慢转的絮状螺旋雾带（一紫一青），中心留空，避免把角色糊住；
- **恒星**：悬在中心偏上，沿缓慢的横向 8 字漂移，八芒 + 日冕环 + 呼吸脉动；
- **星云漩涡**：偏左下缓慢漂移、自转出旋臂；
- **流星**：三条错峰（7~13 秒一颗），从盘缘斜穿到对侧，头尾淡入淡出。

**不画行星**：v1.0.6 初版曾在轨道上挂 2~3 颗带环行星，实机观感像贴纸、且与本体抢视线，
已整体移除（贴图、轨道数学、渲染槽与单测一并删除），领域里只留弥漫星云与光点。

**分层**（四层尺寸递进，互不遮挡）：

| 元素 | 图层 | order |
| --- | --- | --- |
| 深空盘 / 星云带 / 漩涡 / 星尘 / 流星 | Ground（地形层） | 30001~30006 |
| 恒星 | Objects | 878 |

**实现**：

| 文件 | 职责 |
| --- | --- |
| `Cosmic/CosmicDomainLayout.cs` | 纯数学：半径分档、恒星/漩涡漂移、流星周期与轨迹、入场包络；坐标先按「星云半径 = 1」归一化 |
| `Cosmic/CosmicDomainArt.cs` | 烘焙：512 深空盘（暗角 + 云斑 + 560 星点）、两条 512 星云带（三臂 + 弥漫云底）、256 恒星、256 漩涡、128 流星、16 星尘 |
| `Cosmic/CosmicDomainFx.cs` | 展开与逐帧驱动：每单位一份 Body（22 个 SpriteRenderer），对象池复用 |

- **触发**：12 阶+ 且 `isFighting()`（或 3.5 秒内打过）；脱战 1.6 秒淡出并回收；
- **中心跟随**：指数追随主人（≈0.6 秒时间常数）。22~30 格的大盘若"留地"，人一走就整片瞬移；若严格贴身，又像一张贴纸；
- **性能**：同屏最多 2 片；屏幕外不建（回来时整层恢复）；扫描 0.8 秒一次；`orthographicSize > 40` 或换世界整层回收；
- **开关**：`EnableCosmicDomain`（设置页「领域星云」，默认开）。关闭后只保留 `DomainAuraFx` 法阵与 `CelestialAuraFx` 贴身星轨，不影响逻辑领域。

### 5.6.4 超神法相（v1.0.7，参考视频《执道境·诸星绕身》18~23 秒）

**观感**：13 阶成道瞬间，地面先亮一圈金光，随后一件灰白长袍从地里长起来，
收束成一尊约 11 格高的人影——窄肩、双臂在腹前交叠、腰束金带、垂一条金穗，
裙摆铺到 12 格宽，底部碎成絮。约 4 秒后整体淡出并轻微放大，像化进星空。

**时间线**（总 5.4 秒）：

| 时刻 | 事件 |
| --- | --- |
| 0.0~0.55s | 脚下积光撑到 9 格，整体透明度抬起 |
| 0.0~2.0s | 躯干 smoothstep 从 0.22 撑到 1.0（底边贴地，不瞬移） |
| 0.3~1.2s | 裙底布与 12 条布幅依次展开，每条错开 55ms |
| 2.0~4.2s | 悬停：光核脉动、金穗摆动、布幅轻摆 |
| 4.2~5.4s | 淡出（平方曲线）+ 放大到 1.06 |

**分层**（全部在地面层，永远在单位之下）：

| 元素 | order |
| --- | --- |
| 脚下积光 | 30008 |
| 裙底布 | 30011 |
| 布幅 ×12 | 30012~30014（三档交错） |
| 躯干 | 30015 |
| 金穗 | 30016 |
| 光核 | 30017 |

**实现**：

| 文件 | 职责 |
| --- | --- |
| `Dharma/DharmaFigure.cs` | 纯数学：门槛、生长曲线、透明包络、扇形角、布幅长度/宽度、光核脉动、金穗摆动 |
| `Dharma/DharmaArt.cs` | 烘焙：256×384 躯干（头/冠/肩披/门襟/双臂/腰带）、256×512 钟形裙底、128×512 布幅 ×4、32×320 金穗、128 光核 |
| `Dharma/DharmaFx.cs` | 一次性演出：每场一个 GameObject，结束即销毁；贴图缓存跨场复用 |

- **触发**：`BreakthroughCeremony` 的 `t >= 13` 分支，排在 `CelestialAuraFx.Burst` 之后；
- **驱动**：`CombatFxFramePatch` 逐帧段（在星辰绕身、领域星云之后）；
- **去重**：同一 `data.id` 正在演出时只重置 `Age`，不会叠第二尊；
- **清场**：`CombatFxDirector.ClearAll` 调 `DharmaFx.Clear()`，连同烘焙贴图一起释放；
- **开关**：`EnableDharmaFigure`（设置页「超神法相」，默认开）。关闭后只保留星爆与常驻星轨。

**与领域星云的区别**：法相是**一次性演出**（5.4 秒后自己消失），星云是**战斗中常驻**（12 阶起，脱战 1.6 秒淡出）。两者互不依赖——突破时通常不在战斗，星云不会铺开，法相独自完成仪式感。

### 5.7 领域视觉方向（参考《吞噬星空》动漫表现）

**改造对象界定（重要，勿混改）**

- **领域 = `DSDomainSystem`**：6 阶+ 参战单位的领域（展开/维持/范围压制/14 系差异化/被同阶以上敌人压制减半）。本次吞噬星空视觉方向作用于这套逻辑领域。
- **身份象征（保持不动）**：`DomainAuraFx`，11 阶+ 脚下光环法阵，是登神身份标识，**不纳入**领域改造。
- **另一套（勿混）**：`Pattern = Field` 超能场域演出（`AbilityField` / `AbilityCodexFx.SpawnField`）是技能形态，与本领域体系无关。

**现状（代码事实）**

- 逻辑 `DSDomainSystem`：`s_active` 参战登记，6 秒无战斗过期；`TickAuras` 按 `PulseInterval`（2.5s，高倍速 5s）节流遍历活跃 6 阶+、屏幕内单位跑 `Pulse`；半径 `GetRadiusTiles`（12 起步，9/11/12/13 阶加成）；`IsSuppressed` 近邻扫描判定压制；14 系对敌人/自身差异化。
- 视觉现状（改造前，v0.59.34 起已由 `DomainFieldFx` 补齐，见 §5.6.1）：6~10 阶领域**无专属常驻视觉**，脉冲只在命中时走通用 `ImpactEffect`；`DomainAuraFx` 是 11 阶光环、门槛独立，不复用给低阶领域。
- 可复用钩子：`RegisterActive`（参战登记）、`TickAuras`（节流节拍，可挂领域视觉刷新）、`Pulse`（脉冲节拍 + 压制结果）、`ACTIVE_TIMEOUT`（脱战过期）。

**缺口（相对吞噬星空领域）**：无领域边界罩/环、无罩内染色、无领域核心、无展开撑开/收束时序；微粒与边界游走未按场域组织；压制态无视觉反馈；6~10 阶领域在画面上读不出来。

**动漫语言 → 2D 像素落地映射**（建议新建独立领域视觉服务 `DomainFieldFx`，单一职责，不污染身份光环；只取符号语言，不照搬全屏 3D 特效）

| 吞噬星空表现 | 落地接入点 | 依赖 | 优先级 |
| --- | --- | --- | --- |
| 参战领域从脚下光圈撑开成边界，脱战塌缩 | 新视觉服务遍历活跃名单，按 `GetRadiusTiles` 建边界环，入场撑开包络 + 淡出 | 纯代码，复用 Rings/粒子池 | P0 |
| 领域核心呼吸脉动 | 中心 Atom 光核，呼吸缩放 | 复用现有 Atom 图元 | P0 |
| 脉冲节拍扩散环 | 挂 `Pulse` 节拍（2.5s）外扩淡环，不另起定时器 | 纯代码复用 Pulse 节奏 | P0 |
| 微粒按元素方向：火/光/风上浮，土/水/重沉降 | 微粒方向向量按 `PrimaryElement` 分上下 | 纯代码 | P0 |
| 被高阶压入时领域变暗/轻抖 | 复用 Pulse 算出的压制结果缓存，降 alpha + 轻抖；视觉层**禁止**每帧调 `IsSuppressed` 近邻扫描 | 纯代码 | P0 |
| 竖向领域罩：半透明半圆/圆柱光幕 + 边缘描边 | 走手绘帧书（AI 透明底 → 像素化 → 帧书接入），随半径缩放 | 待手绘素材（`domain_dome`） | P1 |
| 罩内空间染色：低透明领域色覆盖盘 | 新增程序化柔辉盘 `DomainVeil`（径向渐变软圆 + 外缘弱描边），Ground 层压边界环之下 | 纯代码，工厂自写 alpha | P1 ✅ |
| 边界碎光沿环游走 | 节流生成 AtomSpark，固定边界半径、切向漂移、随机转向 | 纯代码 | P1 ✅ |
| 压制态位置抖动 | 压制态给边界环/核心叠加小幅随机偏移 | 纯代码 | P1 ✅ |

**性能约束（沿用现有门禁，不另开口子）**：活跃名单上限 64，视觉需二次裁剪——屏幕外不建、UltraLow/Minimal 跳过、按人口分档设视觉同屏上限；领域视觉与 11 阶光环各自计数、互不叠加失控；高倍速不补细节。压制判定沿用 Pulse 节拍缓存结果，不在视觉层做近邻扫描。

**实现状态（P0 已落地）**

- 新建独立服务 `Code/Combat/Fx/Effects/DomainFieldFx.cs`，由 `CombatFxDirector.Tick` 驱动、清场一并 Clear；字典登记进 `StaticDictionaryCleaner` 防泄漏。
- 数据源：`DSDomainSystem.CopyActive` 提供活跃单位，视觉层不扫全图；压制态读 `IsSuppressedCached` 节拍缓存。
- 已落地（P0）：边界环入场撑开/慢旋、核心 AtomOrb 呼吸、脉冲扩散环、微粒按元素分上浮/沉降、压制态 alpha 压暗。
- 已落地（P1）：罩内柔辉盘 `DomainVeil` 低透明染色、边界碎光切向游走、压制态位置轻抖；新图元走程序化工厂自写 alpha，未引入外部 PNG。
- 本轮默认取值（均可调）：独立服务（不并入光环）；视觉半径 `VisualRadius = 4f`（独立于逻辑 `GetRadiusTiles`）；**v0.59.36 起 11 阶+ 保留帧书底纹、环/脉冲交给 `DomainAuraFx`**（不再整层让位，也不再叠第二套盘）。
- 未做（P1 剩余）：竖向罩面 `domain_dome`（半透明半圆/圆柱光幕），路线定为手绘帧书（AI 透明底 → 像素化 → 帧书接入），素材待生产。
- **v1.2.x 起突破演出整链下线**：`Code/Realm/RealmBreakthroughFx.cs`、`Code/Combat/Fx/Effects/BreakthroughCameraFx.cs` 已删除，突破成功只保留机制结算、历史/通知与日志，不再播演出、不再推镜头。下面两条保留为历史记录。
- 突破演出不请求相机震屏：10 阶+ 保留慢动作仪式感，13 阶保留压暗；高强度天地震屏（`BigSceneFxAt` 9f）只留给陨石落点、撕裂演出等场景，不再被突破复用。
- **v1.0.4 镜头推近（已随上述下线删除）**：`Code/Combat/Fx/Effects/BreakthroughCameraFx.cs`，10 阶+ 突破时把镜头单程推向突破者并停住（10-12 阶视野收到 62%、0.55s 到位、停留 1.5s；13 阶 46%、0.8s、2.6s），**结束不回拉**，机位留在推近处由玩家自行操作。开关 `EnableBreakthroughCamera`。屏外单位直接跳过；推近期间经 `FxBridge.CameraFree` 屏蔽滚轮与拖拽。

**待对齐项**

- ~~11 阶叠加共存为当前默认~~ → **v0.59.34 已分流**：11 阶起 `DomainFieldFx` 让位给 `DomainAuraFx` + `CombatAuraFx`，见 §5.6.1。
- 视觉半径 4 格为当前默认，实机观感偏大/偏小再调。
- 13 系领域帧书已接入（`gc_domain_*`）；首帧自检结论：fire/wind 通透，water/wood/thunder/light/spirit 内部偏亮（叠浅色地表易泛白），ice/metal/blood 结构需重出——实机叠加后再决定返工范围。

**领域法则（v0.59.36）**：领域不再只是"减伤光环"，而是改写脚下这块地的规则。

### 地形法则：13 系各写一种原版地形

原版能写的地形远不止岩浆：`MapAction.terraformMain/top` 接受任意 `TileType` / `TopTileType` 资产，
`TileLibrary`（主地形）+ `TopTileLibrary`（植被/覆盖层）已覆盖每一系：

| 系 | 改写目标（原版资产 id） | 层 | 读感 |
| --- | --- | --- | --- |
| fire | `lava0`（`LavaHelper.addLava`） | 主地形 | 熔地 |
| ice | 水面→`ice`；沙地→`snow_sand`；丘陵→`snow_hills`；其余→`permafrost_low/high` | 主/顶 | 冻土、结冰 |
| water | `swamp_low/high` | 植被层 | 沼泽化 |
| wood | `jungle_low/high` | 植被层 | 蔓生 |
| earth | `desert_low/high` | 植被层 | 沙化 |
| metal | `cybertile_low/high` | 植被层 | 金属/机巧化 |
| thunder | `crystal_low/high` | 植被层 | 晶簇 |
| light | `celestial_low/high` | 植被层 | 圣辉 |
| dark | `corrupted_low/high` | 植被层 | 腐化 |
| blood | `biomass_low/high` | 植被层 | 血肉增生 |
| space | `singularity_low/high` | 植被层 | 奇点 |
| spirit | `enchanted_low/high` | 植被层 | 附魔 |
| wind | `savanna_low/high` | 植被层 | 风化 |

- 坑：暗系原版字段叫 `corruption_low`，但资产 id 是 `corrupted_low`；按 id 取，别按字段名。
- 安全门（`DomainTerrainLaw.CanRewrite`）：不改城市地块、道路、建筑、坑洞（`pit*`）、边水（`border*`）、灰蛊、熔岩、农田（`field` top tile）；只写 `ground` 地块；水面只有冰系能冻；玩家开启"盖亚契约"世界法则时整体跳过。
- 预算：每个领域主 ≥18s 写一格、同格 ≥90s 不重复、全场累计上限 3000 格、高倍速档跳过——领域走过留一条"地貌路"，不会把地图换皮。
- 冰系刻意**不改主地形**（只盖 `permafrost` 壳），否则冻土无法随季节回暖。

| 法则 | 系 | 具体规则 | 实现 |
| --- | --- | --- | --- |
| 熔地 | fire | 领域内地面真的转成岩浆（原版火系地形） | `ApplyLawOnPulse` → `CombatFx.ApplyTerrain`，按 id+时间错峰约 15s 一次 |
| 冻土/沼泽/蔓生/沙化… | 其余 12 系 | 见上表 | `DomainTerrainLaw.OnPulse` |
| 血偿 | blood | 每次脉冲按目标最大生命 1.2% 抽血，抽到的量回给领域主人 | `DrainHealth` + `HealFlat` |
| 静默 | metal | 站进金属/机巧域，出招被打断（60%），只能普攻 | `IsMoveLocked` → `CombatBrain.DecideFor` 前置门 |
| 失神 | spirit | 出招被打断（45%） | 同上 |
| 迟滞 | space | 出招被打断（35%） | 同上 |

- 封锁只对 **8 阶+** 的领域主人生效，且要求敌对；概率写在 `IsMoveLocked` 内，读作"领域在压你"，不是"技能坏了"。
- `PrimaryElement` 只会返回图鉴映射后的 13 系 id（金属系是 `metal`，不存在 `machine`）；v0.59.36 已把法则与脉冲里遗留的 `machine` 分支改成 `metal`。
- **同轮修复**：11/12 阶旧实现每个脉冲把敌人 `damage/strength/intelligence` ×0.95，永久累积且不恢复；现改为限时 `weakened`/`slowness`/`stunned` 状态。

**同轮修复的地形写入空转（v0.59.36）**：`MapAction.terraformMain(tile, type, true)` 传的是 `pSkipTerraform=true`，
内部整段 `setTileTypes` 被跳过——等于"虚空裂隙填地形"和"造陆技能"从来没真正改过地形，只闪了一下。
两处改为传 `TerraformOptions`（`nothing`，不闪白），现在真的会写。

**觉醒预览（v0.59.35）**：`AbilityCodexAffinity.PeekForActor` 只读返回当前亲和下最可能的 3 条超能（不写入、不解锁，按单位缓存 8s），单位窗对未觉醒单位显示"可觉醒"一行——把"基因 → 超能"的因果放到第一屏。同时低阶（1~3 阶）把机械/概念/命运/时空/时间五系权重 ×1.9，4~6 阶 ×1.3，避免第一印象只剩火水风雷。

**版本同步约定**：领域视觉改造落地并发版时，`mod.json` 的 `version` 按规则 +1；更新日志走纯列表、无版本号无特殊符号；`description` 固定世界观文案保持不动。本轮方向梳理不改版本、不发版。

## 6. 范围伤害与地形破坏

| 文件 | 职责 |
| --- | --- |
| `DSAoEDamageManager` | 范围伤害收集/去重/分帧应用，防同帧递归 |
| `DSTerrainDestruction` | 按境界平衡表破坏地形（半径来自 `CombatBalance`），带纹理遮罩 alpha 收缩 |
| `AbilityCodexEffect` | 图鉴超能统一执行（代价/伤害/治疗/控制/地形） |
| `DSDomainSystem` | 领域展开/维持/范围压制 + 法则层（地形/血偿/金属·灵·空封锁，见 §5.7） |
| `DomainTerrainLaw` | 领域内 13 系地形改写（原版 `TileLibrary` / `TopTileLibrary` 资产），带安全门与预算 |
| 领域视觉 | `DomainFieldFx`（6~10 阶，元素帧书/程序化兜底）；`DomainAuraFx` 为 11 阶身份光环，另计，不属领域演出 |

## 7. 状态与抗性

| 机制 | 实现 |
| --- | --- |
| 眩晕抵抗 | `StatusResistPatch`：按攻防境界差概率抵抗 |
| 治疗压制 | `HealthSuppressionPatch`：战斗中拦截外部治疗 |
| 能量抵伤 | `EnergyAbsorbPatch`：按比例消耗超能能量 |
| 环境免疫 | 11 阶+ 免疫溺水/岩浆/燃烧 |
| 状态时长 | 年度结算维护（`DSStatusManager`） |

## 8. 数据流

```mermaid
flowchart LR
    A[基因能量] --> P[战力/属性]
    G[基因连锁] --> P
    S[图鉴效果] --> H[getHit]
    P --> H
    H --> M[招式导演]
    M --> F[特效导演]
    H --> F
    H --> D[AOE/地形]
    D --> F
    F --> G2[FxGovernor 限流]
```

## 9. 性能约束（必须遵守）

1. `getHit` 内禁止遍历、装箱、字符串拼接（高倍速按命中数放大）；
2. 任何反射只解析一次并缓存 `FieldInfo/MethodInfo`；
3. 演出必须经过 `CanFull` / `FxAllowed` / `FxGovernor` 三重门禁；
4. 高倍速下只保结算，表现层一律跳过；
5. 静态字典（AI 记录、光环、招式状态）必须定期 `Prune` 并支持 `ClearAll`；
6. 范围伤害必须去重、分帧，禁止在 `getHit` 里递归触发 AOE。

## 10. 扩展指南（摘要）

- 新增招式：`CombatMoveRegistry` 注册 `CombatMove` → 绑定效果/距离/境界 → 在 `CombatBrain` 选择逻辑中加权重 → 特效在 `CombatFx` 增加规格；
- 新增特效：写 `CombatFxCore.Spawn` 调用 + 图元（`CombatFxArt`），登记 S/A/B/C 级；
- 新增压制规则：改 `GetDamageReduction` 或新增补丁，注意热路径；
- 新增抗性：`StatusResistPatch` 中按状态 id 分支，返回 `false` 跳过原版。
