# Fx 特效清理审计（Code/Combat/Fx）

> 口径：除**领域特效**与**终极技能特效**外，其余招式演出按既定清理口径下线。
> 依据：全部结论来自实码全仓调用方核实（含 Fx 内部互调、Harmony 特性挂载、委托挂接），不凭类名引用猜测。
> 基线：build 0 error / 0 warning，tests 30 绿（清理前）。

## 0 接线方式陷阱（避免误判死代码）

- **Harmony Patch**：`CombatFxFramePatch` 靠 `[HarmonyPatch(typeof(MapBox), "checkMainSimulationUpdate")]` 特性自动注入，全仓没有显式调用点，属于**活链路**，不可按"零引用"删除。
- **委托挂接**：`FxBridge.RiftOpening / RiftClosing` 由 `VoidRiftFx.Register()` 赋值；`Register()` 若无调用点，委托恒为 null，走灾变侧 null 兜底静默跳过。
- **partial 图元生成器**：`CombatFxArt.*` 各分片是同一 partial 类，经 `EnsureInit / TryResolve` 按键路由，不能按单片文件名判断死活。

## 1 保留 · 领域链路

| 文件 | 职责 | 实码证据 |
| --- | --- | --- |
| `Domain/DomainFieldVisual.cs` | 领域场域视觉主入口（外环小篆 + 内环卢恩字环、场域核心/底盘图元） | `InscriptionRegistry.TryResolve` 解析后 `InscriptionRingFx.Spawn`；图元经 `AbilityCodexArt.TryResolve(spec.Art/SubArt)` |
| `Inscription/InscriptionRingFx.cs` | 领域字环演出（小篆外环 / 卢恩内环） | 领域场域唯一挂载点；`Tick` 被帧补丁驱动 |
| `Inscription/InscriptionRingLayout.cs` | 字环环形排版计算 | 被 `InscriptionRingFx` 内部使用 |
| `Inscription/SealGlyphCache.cs` | 铭文字形 Sprite 缓存（小篆 / 卢恩） | `InscriptionRingFx` 取 `SealGlyphCache.Seal/Rune` |
| `CodexFxEnvelope.cs` | 领域记录纯数据信封，被 `CodexDomainRecord` 持有 | 领域侧只消费保留项；弹道/顿帧/震屏等招式专用字段类型层保留但不被领域读取 |
| `ElementTraceFx.cs` | **机制层**元素归属判定（反推单位主元素 id + 短周期缓存） | 头注释明确"不含配色、命中、残像演出"；被领域法则、元素协同、静态清理器读取 |
| `AbilityCodexFxSpec.cs` + `StageSpec/` 13 系（1188 段） | 领域场域选型规格：配色/图元/副图元/节奏/数量/自旋 | `DomainFieldVisual.Pulse` 经 `AbilityCodexFxSpecs.Of(entry.Id, stage)` 读取；stage 由 `AbilityDomainRules.VisualSpecStage(境界)` 决定（#552 分级选型数据源） |

> 领域字环（双层小篆 + 卢恩）属领域专属演出，**不在清理清单**。早期汇总曾把它列入摘除链路，已作废纠正。

## 2 保留 · 终极演出链路

| 文件 | 职责 | 实码证据 |
| --- | --- | --- |
| `Ultimate/` 12 个 Fx（ElementDoom / BeastAvatar / BloodOcean / SpiritSense / MindAbyss / SpaceTear / TimeFreeze / LifeBloom / DeathFerry / FateVerdict / MachineFlood / ConceptNull） | 十二终极技专属演出 | 帧补丁 `Postfix` 以 `ultDt = dt / UltimateGrow` 逐个 `.Tick(ultDt)` |
| `Ultimate/UltimateFxKit.cs` | 终极演出共享工具集 | 被各终极 Fx 调用 |
| `Choreography/UltimateDirector.cs` | 终极序列导演 | `Play(actor, point, color, tier, tracks)`；`Tick` 被 `CombatFxDirector.Tick` 驱动 |
| `Choreography/UltimateSequence.cs` | 单条终极序列编排 | 调 `CombatFxCinema.Freeze/SlowMo/Dim/Undim`、`FxTimelineBus.Publish` |
| `Choreography/PhaseTrack.cs` | 相位轨道（Enter/Freeze/SlowMo/Dim 段） | 被 Director/Sequence 持有 |
| `Choreography/UltimatePhase.cs` | 相位枚举 | 被 PhaseTrack 用 |
| `Effects/CombatFxCinema.cs` | 高光聚焦演出（聚光/压暗/慢放/定格/推近） | 终极序列调；`FramePatch` 调 `Tick/SkipFrame/Rate`；`Director.ClearAll` 调 `Clear` |
| `CombatFxFramePatch.cs` | Harmony 帧驱动核心 | 喂终极 dt、驱动 `CombatFxCore.Update`、各终极 Fx、领域字环、MoveDirector、CombatBrain |
| `Timeline/FxTimelineBus.cs` | 编排轴相位事件分发器 | 终极序列 `Publish`；**订阅侧当前为空**（半成品，见 §4） |
| `Timeline/FxTimelineEvent.cs` | 相位事件不可变快照 | 被总线/序列用 |
| `Timeline/FxTimelinePhase.cs` | 相位枚举 | 被总线用 |

## 3 保留 · 底层共用机制（非招式演出，勿误清）

| 文件 | 职责 | 实码证据 |
| --- | --- | --- |
| `CombatFxCore.cs` / `CombatFxCore.Tick.cs` | 粒子生成、存活推进、回收核心 | `FramePatch.Postfix` 调 `CombatFxCore.Update`；`BallisticIntegrator.Step` 在 Tick 内 |
| `CombatFxParticle.cs` | 粒子数据与外观/运动接口 | 被 Core、弹道、锚点、各生成器持有 |
| `CombatFxDirector.cs` / `CombatFxDirector.Tick.cs` | Fx 导演调度与清场 | 驱动 `UltimateDirector.Tick`、`MoveScript.Tick`、`DomainFieldVisual.Tick`；`ClearAll` 清终极 + 领域 + 字环 + cinema |
| `CombatFxArt.*`（18 个图元生成分片：Atlas/Atoms/Atoms.Series/Detailed.Domains/Detailed.Elements/Detailed.Elements.Plants/Detailed.Shift/Flipbooks/Generators/Glyphs/GroundDisc/Handdrawn/LightVolume/Prototype/Shading/Shapes/Atlas 主文件） | 程序化逐像素生成 Sprite 并打包图集 | 经 `AbilityCodexArt.TryResolve` 被领域场域、UI 超能树、粒子选型调用 |
| `AbilityCodexArt.cs` | 图元/帧书按键解析路由 | `DomainFieldVisual` 130/161 行、`AbilityTreeWindow.Shell` 68 行调 `TryResolve` |
| `Ballistics/BallisticIntegrator.cs` | 弹道转向/弯曲推进积分 | `CombatFxCore.Tick.cs:55` 调 `Step(p, step, k)` |
| `Ballistics/BallisticSpec.cs` | 弹道规格（直行/追踪/弧形） | 粒子 `SetBallistic(BallisticSpec)` 持有 |
| `FxAnchors.cs` | 施法者/目标锚点坐标解析 | 弹道、Core.Tick、Director、MoveDirector、AbilitySystemManager 多处调用 |

> `CombatFxArt.Handdrawn.cs` 的 `Hand*` 虽名为 Hand，注释明确是 **Make* 原语程序化烘焙单帧 Sprite**，不是外部手绘帧书；与已出包的 `gc_*` 严格区分，保留。

## 4 可清 · 纯死代码 / 未接线（证据固化）

| 编号 | 文件 | 定性 | 证据 | 处置 |
| --- | --- | --- | --- | --- |
| D1 | `FxEase.cs` | 缓动生成器工具类，公开方法全仓零调用 | `FxEase.SpawnEased/SpawnFadeIn/SpawnThrow/SpawnFadeOut/Ring` 全仓 grep 无外部调用；仅依赖保留项 Core/Particle | 已删，低风险 |
| D5 | `Code/Realm/GeneBreakthroughSystem.cs`（109 行） | 旧突破条件判定静态类，已被新链路取代 | 唯一公开方法 `CheckGeneBreakthroughCondition` 全仓零外部调用；tests 无引用。现行门禁为 `RealmJudge.CanBreakthrough(actor, out failReason)`，被 `AnnualTickManager.Breakthrough.cs:66` 调用；旧类 2 个 private helper 仅服务该死方法 | 已删，build 0/0、tests 167 绿 |
| D6 | `Code/Combat/CombatTargeting.cs`（26 行） | 敌我/友伤判定静态工具类，现行逻辑已另置 | `SameSide/CanDamage` 全仓零外部调用；tests 无引用。现行敌我判定在 `HighTierAggroService` 私有 `IsSameSide`，不引用本类 | 已删，build 0/0、tests 167 绿 |

### 4.1 全仓零引用扫描的误报分类（避免重复误判）

全仓类型扫描输出的"外部 0 引用"候选中，**绝大多数不是死代码**，删除前必须先排除以下三类：

1. **Harmony Patch 类**：靠 `[HarmonyPatch]` 特性自动挂载，不显式调用（各 `*Patch`/`*Hook`/`GenomeBridge_*`/`Flight*Patch`/`TraitSync*Patch` 等）。
2. **反射/特性注册**：类名或方法名经 ModClass bridge 数组、字符串反射、存档补丁特性挂载，词面 grep 无调用。
3. **同文件嵌套/内部类型**：嵌套 struct、内部 enum、私有缓存条目（`*CacheEntry`、`Meta*`、`State`、`GeneNode`、`RankEntry` 等）仅在定义文件内使用。

> 真死代码甄别顺序：先排除上述三类 → 再查方法名（不只查类名）全仓调用 → 再查 tests 引用 → 确认新链路已自洽取代（非漏接）后才删。
| ~~D2~~ | `AbilityCodexFxSpec.cs` + `StageSpec/` 13 系规格数据（Element/Beast/Body/Perception/Mind/Space/Time/Life/Death/Fate/Machine/Concept） | **经复核属领域保留链路，不可删**。早期审计因 `\b` 词边界把 `AbilityCodexFxSpecs`（带 s）误判为零调用，结论作废 | `DomainFieldVisual.Pulse` 121 行实际调用 `AbilityCodexFxSpecs.Of(entry.Id, stage)`，取 `Tint/TimeMult/Spin/Count/Art/SubArt` 供领域场域选型；396 个 Entry 的 id 即 `sprite_001`…`sprite_396`，与 13 系数据（每系 33 条 × 3 段 = 99，共 1188 段）对齐 | 保留。招式侧演出规格在 `AbilityCodexEntry` 自带字段（Art/Radius/Duration/Status…），属 #556 概念/奥义重构范畴，不在本 Fx 清理清单 |
| D3 | `Effects/VoidRiftFx.cs` + `External/RiftTearBook.cs` | **经复核已接通、保留**。早期审计因 grep 范围只扫 `Code/` 目录，漏掉根目录 `ModClass.cs:198` 的接线点，误判为"Register 未接线"，结论作废 | `ModClass.OnModLoad` 198 行 `VoidRiftFx.Register()` 把 `FxBridge.RiftOpening/RiftClosing` 指到 `PlayOpening/PlayClosing`；灾变 `PlayRiftOpening/Closing` 经委托触发；帧书 `gc_space_tear` 32 帧（00–31）+ `sprites.json` 在 `GameResources/effects/` 包内，`RiftTearBookLoader` 双路加载 | 保留，无需改动。遗留小项：`FxBridge.UnwireRift` 提供给世界卸载/换档清理委托，当前无调用点；静态函数引用不持旧世界对象，安全 |
| D4 | `Timeline/FxTimelineBus` 订阅侧 | 半成品编排总线：只发不收 | `Publish` 被终极序列调，`Subscribe/Unsubscribe` 全仓零调用 | 属终极编排配套；是否随 D2 重构精简待定 |

## 5 活招式演出 · 口径待拍板

| 编号 | 文件 | 现状 | 待决问题 |
| --- | --- | --- | --- |
| M1 | `Effects/TerrainEffect.cs`（`CombatFx.ApplyTerrain`） | 地形落点演出，被三处调用：招式 `CombatMoveDirector.Strikes.cs:135`、`AbilityKit.cs:101/229`、领域脉冲 `DomainFieldPulse.cs:167`。历史口径 #495：已下线被动自动填海造陆，**仅留事件/技能落点显化**，即招式落点地形表现属有意保留 | 维持现状（保留招式落点显化 + 领域脉冲），还是按"除领域/终极外全清"摘除招式侧两处调用？待拍板 |

## 6 最终处置结论（本轮）

1. **已清**：D1 `FxEase.cs`、D5 `GeneBreakthroughSystem.cs`、D6 `CombatTargeting.cs` 三个纯死类删除；build 0 error / 0 warning，tests 167 绿。
2. **保留 · 已接通复核**：
   - D3 灾变裂隙视觉：`ModClass.OnModLoad:198` 已挂 `Register()`，帧书 32 帧在包，链路完整；保留，无需补接线。
   - M1 招式地形落点：保留。#495 口径明确下线被动造陆、仅留事件/技能落点显化，招式侧落点地形演出属有意保留，不摘除。
3. **复核后保留 · 不删**：
   - D2 StageSpec 13 系（1188 段）：经 `DomainFieldVisual.Pulse` 实测调用，是领域分级选型数据源，非死层。
4. **随 #556 / 终极编排重构再议**：
   - D4 `FxTimelineBus` 空订阅侧；`FxTimelineEvent.StageFx` 预留字段（当前恒 null、无订阅读取）。
