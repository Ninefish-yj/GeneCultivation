# WorldBoxVFX 框架范式对照（程序化特效运行核心）

> 基线日期：对齐远端 main（v1.1.0）。本文只对照**分层职责、模式与接口思路**；WorldBoxVFX 为闭源自有模组，不复制其 C# 代码、贴图、数值与命名。仅其 `Pixelfx/Pack` 素材为 MIT（Patch / Hugo Duprez），若后续复用素材须保留原作者许可声明。

## 0. 素材与本地位置

- 包：`ref-mods/_compare/WorldBoxVFX/WorldBoxVFX/`，mod.json `worldboxvfx` v0.51.0，自述"独立程序化特效运行核心 / Procedural VFX runtime"。
- 代码：`Mod/WorldBoxVFX/Code/`，338 个 cs；文档：`Documentation/`（30+ 篇 + 4 个 JSON schema：graph / preset / recipe / timeline）。
- 协议版本与引擎版本、动作同步协议、各 JSON 格式版本相互独立；消费方按协议号注册，缺能力/缺资源只关闭可选视觉功能。

## 1. 分层职责（按目录）

| 层 | 目录 | 职责 | 关键类型 |
|---|---|---|---|
| 核心调度 | `Core/` | 实例表、生命周期、时钟、事件总线、定义校验、性能探针 | `VfxManager` `VfxInstance` `VfxLifecycle` `VfxClock` `VfxEventBus` `VfxDefinition` `VfxPerformanceProbe` |
| 对外 SDK | `SDK/` | 静态门面、版本化注册、句柄回收、快照查询、兼容检查 | `VFX` `VfxSdk` `VfxRecipeSdk` `VfxHandle` `VfxCueHandle` `VfxTimelineHandle` `VfxInstanceSnapshot` `VfxSdkCompatibility` |
| 原语生成器 | `Generators/` | 运行时按参数构建网格/图元，按元素族分目录 | `IVfxGenerator` `IVfxParameterizedGenerator`；Elements / Energy / Geometry / Mystic / Organic / Physical / Space / Trajectories / Special / Flexible 等 |
| 配方 | `Recipes/` | 时间轴定义 + 子配方剪辑嵌套，注册表 / JSON / 示例 | `VfxRecipeDefinition` `VfxRecipeClip` `VfxRecipeRegistry` `VfxRecipeJson` `VfxRecipeExamples` |
| 时间轴 | `Timeline/` | 轨、关键帧、程序定义、运行时 | `VfxTimelineDefinition` `VfxTimelineProgram` `VfxTimelineRuntime` |
| 组合 | `Composition/` | 多层变换嵌套，Flatten 到时间轴 | `VfxComposition` `VfxCompositionLayer` |
| 状态机 | `StateMachine/` | 定义 / 运行时 | `VfxStateMachineDefinition` `VfxStateMachineRuntime` |
| 拖尾 | `Trails/` | 运动历史 / 武器轨迹历史 | `VfxMotionHistory` `WeaponTrailHistory` |
| 粒子 | `Particles/` | 发射器 / 粒子 | `VfxEmitter` `VfxParticles` |
| 动作融合 | `MotionVFXFusion/` | 接真实动作协议，蓄力→释放→命中→余辉演化 | `Core/Contracts/Adapters/Collision/Recipes/WeaponTrajectory` |

## 2. 对外门面（`SDK/VFX.cs` 实测签名）

- 状态：`IsLoaded` / `IsWorldReady`。
- 生成：`Spawn(resourceId, position, owner, seed?)`；`TrackWeapon(source, owner, retention, …)`。
- 注册：`RegisterGenerator(owner, id, generator)`；`RegisterPreset(owner, definition)`；`GetResourceIds()`。
- 演出：`PlayTimeline(definition, origin, owner, seed?)`；`PlayComposition(composition, …)`；`PlayTimelineProgram(program, …)`；`PlayCameraCue` / `PlayEnvironmentCue`。
- 查询：`GetInstanceSnapshots()`；帧统计 `GetFrameStats()`；交互 / 折射 / 镜头 / 音效统计读数。
- 全局治理：`PauseAll` / `ResumeAll` / `SetTimeScale` / `SetPixelStyle`；交互、场景折射、镜头反馈、音效开关；`ClearAll` / `ClearByMod(owner)` 按归属清理。

## 3. 放大机制：少量原语如何覆盖海量技能演出

这是"三千多技能特效不靠画三千张贴图"的核心链路，自上而下五级：

### 3.1 参数化原语生成器
- 接口：`IVfxGenerator`；带参数表的 `IVfxParameterizedGenerator : IVfxGenerator`，暴露 `Parameters`（`VfxParameterSchema`）与 `Build(VfxContext fx, VfxMeshBuilder mesh)`。
- 纪律：`Build` 只写当前回调提供的网格构建器，不缓存构建器，不在回调里重入公用 API。
- 塑形方式（以 `Generators/Energy/EnergyPulse.cs` 为例）：参数取强度 / 抬升 / 相位 / 粗糙度；用 `Mathf.Sin(t*PI)` 包络 + 幂次曲线算半径 / 高度 / 宽度，按点数沿圆周提交三角带；相位重复、波数、破碎系数可调。同一原语靠参数分化出不同观感。

### 3.2 预设固化
- 生成器 + 一组参数固化成可复用资源 ID（preset / definition），运行时按 ID 取用，不在每次施法时拼参数。

### 3.3 配方（时间轴 + 子剪辑嵌套）
- `VfxRecipeDefinition`：`Id / Revision / Owner / Label / Timeline / Clips`；ID 须以所属命名空间开头，修订号 ≥1；子配方剪辑 `VfxRecipeClip` 携带 `RecipeId / Revision / Time / Offset / Rate`。
- 时间轴轨枚举 `VfxTimelineTrackKind`：`Spawn / Destroy / Control / Marker / Camera / Environment / Sound`。
  - `Spawn(slot, time, resourceId, offset, rate)`：在槽位生成预设。
  - `Control(slot, channel, params keyframes)`：按控制通道 `Intensity / Scale / Rotation / Parameter(...)` 插关键帧。
  - `Marker(time, name)`：阶段标记（示例用 `charged / release / impact / residual`）。
  - `Camera / Environment / Sound`：挂镜头、环境、音效 cue。
- 关键帧带缓动：`EaseOut / Smooth / Step`；示例 `VfxRecipeExamples` 三套：符印蓄流（起手聚能）、双印·回潮（嵌两份蓄流子剪辑，左右偏移 + 不同倍率）、聚能·引锋（阶段参数 0→1→2 驱动蓄力 / 释放 / 命中余辉）。

### 3.4 多层组合
- `VfxComposition`：一组 `VfxCompositionLayer`，每层变换 `Position / Rotation / Scale / Height`；可嵌套，`MaxDepth = 6`；`Flatten` 把子层展开进父层时间轴，`Compile()` 产出 `VfxTimelineDefinition`。

### 3.5 片段排列放大
- 文档 / README 自述：10 套主打演出 + 210 套大型组合 + 106 个正式预设；大型组合由 14 种开场片段 × 15 种终章片段排列而成。即"打磨少量开场 / 终章片段 + 参数与编排组合"得到大量演出，而非逐技能手绘。

### 3.6 动作同步
- `MotionVFXFusion` 接真实起手 / 命中阶段：采样手位、武器方向、身体倾角，短时延续上一击运动再交给下一击曲线；近战蓄力随起手阶段变化，命中后同一实例在接触点重组为余辉。阶段参数（stage / progress / energy / fromx… / motiontime / impactstart / chargehold / released / blade… / surge）由时间轴关键帧驱动。

## 4. 治理与预算

- `VfxPerformanceProbe` / `VfxManager`：帧统计 `ActiveInstances / SubmittedVertices / SkippedByBudget / RenderBatches`；超预算跳过提交。
- 全局开关与按归属清理：`ClearByMod(owner)` 只清自己实例，不动其他模组与原版时间。
- 兼容检查：`VfxSdkCompatibility.Check(协议号, 引擎版本下限, 上限, 能力标志, 资源 ID)`，区分协议不符 / 引擎不符 / 缺能力 / 未加载 / 缺资源。

## 5. 对照己方现状（`Code/Combat/Fx/`）

| 维度 | WorldBoxVFX | 己方现状 | 缺口 / 可借鉴方向（仅方向，不直接改） |
|---|---|---|---|
| 原语供给 | 运行时参数化生成器 `Build(ctx, mesh)`，参数 schema | `CombatFxArt.Generators/Shapes/Glyphs/Flipbooks` 加载期烘焙 Sprite 缓存 | 现状是稳妥后端 A（运行时仍 SpriteRenderer）；运行时网格构建器作为后端 B，待最小原型验证，不是禁区。 |
| 编排模型 | 声明式时间轴：轨 + 关键帧 + 缓动 + 控制通道 | `Timeline/` 仅 `FxTimelineBus / Event / Phase`；`PhaseTrack` 是终极技阶段回调（顿帧 / 慢镜 / 压暗） | 可抽"轨 + 关键帧 + 通道"中间数据层，渲染只消费当帧快照；阶段事件走订阅而非写死在绘制里。 |
| 配方复用 | 子配方剪辑嵌套（offset / rate / revision） | 无配方嵌套概念 | 高频起手 / 命中 / 余辉段可固化为可复用片段，招式按偏移 / 倍率引用。 |
| 多层组合 | Layer 变换嵌套 Flatten | `FxComposition` 仅 `HitImpact / Cast` 两个静态组合方法 | 复杂演出可分层编排后 Flatten，避免单方法堆全部图元。 |
| 片段放大 | 开场 × 终章片段排列出大量组合 | `Ultimate/` 13 个大招 kit 手工编排 | 先打磨少量开场 / 终章片段，按系别 / 境界参数组合，减少逐 kit 手写。 |
| 动作同步 | 真实动作阶段驱动状态参数 | `CombatImpactPose` 姿态状态机、`CombatFxFeel` 白闪 / 倾斜 / 顿帧 | 阶段参数与姿态快照分离，渲染订阅进入 / 退出事件。 |
| 句柄 / 治理 | Handle 回收、按归属清理、预算跳过 | `CombatFxParticle : IFxHandle`、`FxGovernor` 分级节流、`FxShakeGate` | 现状已高度对应；可补代际防串、按归属清理边界梳理。 |
| 拖尾 / 粒子 / 弹道 | `Trails` `Particles` `Emitter` | `Trails/` `Particles/` `Ballistics/` | 已对应，对照其历史记录与实例隔离边界梳理。 |

## 6. 合规约束

- WVFX 闭源：只搬分层职责、模式与接口思路；跨引擎 / 跨模组不照搬 API、代码结构命名、贴图图案与数值设定。
- `Pixelfx/Pack` 素材 MIT：若复用须保留 `LICENSE.txt` 原作者声明。
- 任何落地前先在反编译原版与己方代码里核实 API 语义，禁止臆造不存在的方法 / 字段。
