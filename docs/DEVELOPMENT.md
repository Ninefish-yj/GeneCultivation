# GeneCultivation 开发指南

> 本文档基于实际代码结构整理，用于给 AI 助手划定参考文件白名单，避免"许愿模式"式无边界读文件烧 Token。

---

## 项目结构（实际文件清单）

```
Code/
├── Core/           # 核心系统（20个文件）
│   ├── CultivationData.cs → 在 Data/ 里，见下面
│   ├── AnnualTickManager.cs      # 年度 tick 驱动
│   ├── DSConfigManager.cs        # 配置管理
│   ├── DSDebug.cs                 # 日志
│   ├── DSEventManager.cs          # 事件记录
│   ├── DSNotificationManager.cs   # 通知弹窗
│   ├── DSStatusManager.cs         # 状态效果管理
│   ├── EnergyTurbulenceCalculator.cs  # 能量/失控指数计算
│   ├── GeneEnergyCalculator.cs    # 基因能量计算
│   └── PerfGovernor.cs            # 性能优化
│
├── Data/           # 数据存取
│   ├── CultivationData.cs         # ★ 基础读写/初始化（partial 主文件）
│   ├── CultivationData.Realm.cs   # 境界/觉醒/掌控度/冷却
│   ├── CultivationData.Gene.cs    # 基因图谱/表达
│   ├── CultivationData.Sect.cs    # 组织数据
│   ├── CultivationData.Dimension.cs # 维度数据
│   ├── CultivationData.Combat.cs  # 战斗位格
│   ├── CultivationData.Traits.cs  # Trait 迁移/同步
│   ├── ReflectionAccessor.cs      # 反射访问原版私有字段
│   └── SimObjectAccess.cs         # SimObject 数据访问
│
├── Realm/          # 境界系统（最大模块，30+文件）
│   ├── RealmJudge.cs              # ★ 境界核心（门槛/门面）
│   ├── RealmJudge.Awakening.cs    # 觉醒
│   ├── RealmJudge.Breakthrough.cs # 突破判定与执行
│   ├── RealmJudge.Tiers.cs        # 名额/软上限/挑战
│   ├── RealmJudge.Era.cs          # 纪元与主宰
│   ├── RealmFeatures.cs           # 境界特性（特质注册相关）
│   ├── RealmMechanics.cs          # 境界机制
│   ├── RealmEvents.cs             # 境界事件
│   ├── GeneGraphManager.cs        # 基因图谱
│   ├── GeneBreakthroughSystem.cs  # 基因突破条件
│   ├── TranscendentSpeciesSystem.cs  # 登神亚种
│   ├── TrueGodManager.cs          # 真神管理（主文件/持久化）
│   ├── TrueGodManager.Sanctuary.cs # 圣所移动
│   ├── TrueGodManager.Reincarnation.cs # 回归池/召唤
│   ├── TrueGodManager.Spawn.cs    # 生成/快照恢复
│   ├── DivineNameRegistry.cs      # 神名注册
│   ├── TitleSuffixManager.cs      # 称号后缀
│   ├── ElementDef.cs              # 元素定义（基因染色体分组）
│   ├── EraBridge.cs               # 纪元桥接
│   ├── VanillaIntegration.cs      # 原版整合（信仰/城市/宗教）
│   ├── Genome/                    # 基因系统（15个文件）
│   │   ├── GenomeDef.cs           # 基因定义
│   │   ├── GenomeData.cs          # 基因数据
│   │   ├── GenomeEffects.cs       # 基因效果
│   │   └── GenomeMutation.cs      # 基因突变
│   ├── AbilityCodex/             # 图鉴超能（396 条）
│   │   ├── AbilityCodexDb.cs     # ★ 图鉴索引
│   │   ├── AbilityCodexIdentity.cs # 单位身份（ds_codex_ability）
│   │   ├── AbilityCodexAffinity.cs # 觉醒定相
│   │   └── AbilityCodexEvolution.cs # 同系 1→6 阶进化
│   └── Prototype/                # 仅保留基因元数据与召唤
│       ├── PrototypeTags.cs      # 基因元数据标签（不驱动战斗）
│       └── SummonEngine.cs       # 召唤
│
├── Traits/         # 特质系统（1个文件）
│   └── TraitManager.cs           # ★ 特质管理（注册/效果/成神判定）
│
├── Combat/        # 战斗系统（30+文件）
│   ├── AI/                        # 战斗 AI（仇恨/走位/风格）
│   ├── Fx/                        # 特效演出（粒子/帧动画/音效/电影化）
│   ├── Moves/                     # 招式动作（突进/斩击/领域/雷链）
│   ├── AbilityStatusPatch.cs      # 状态效果补丁
│   ├── CombatBalance.cs           # 战斗平衡
│   └── RealmSuppressionPatch.cs   # 境界压制补丁
│
├── Dimension/     # 维度空间（2个文件）
│   ├── DimensionRealmManager.cs  # 维度境界管理
│   └── DimensionWorldManager.cs   # 维度世界管理
│
├── Events/        # 事件系统（1个文件）
│   └── EventHooks.cs              # 事件钩子
│
├── Disaster/       # 灾难系统（2个文件）
│   ├── DisasterManager.cs         # 灾难管理
│   └── BarrierSavePatcher.cs      # 屏障存档补丁
│
├── Sect/          # 宗门系统（2个文件）
│   ├── SectManager.cs             # 宗门管理
│   └── SectArchivePatcher.cs      # 宗门存档补丁
│
├── UI/            # 界面（28个文件）
│   ├── AbilityCodexPanel.cs       # 登神录（图鉴面板）
│   ├── GeneEditorWindow.cs        # 基因编辑器
│   ├── CultivationRankWindow.cs   # 排行榜窗口
│   ├── DimensionRealmWindow.cs    # 维度空间窗口
│   ├── UnitGeneTab.cs             # 单位窗基因页签
│   └── UILocalization.cs          # 界面本地化
│
├── Patches/       # 原版补丁（1个文件）
│   └── TraitSyncPatches.cs        # 特质同步补丁
│
└── Compat/        # 第三方模组兼容（4个文件）
    ├── ZergCompat.cs              # 虫族模组兼容
    ├── ZergEvolution.cs            # 虫族进化兼容
    ├── WorldfallCompat.cs          # WorldFall 第一人称兼容
    └── AssetLibraryNullGuard.cs   # 资产库空值保护
```

---

## 核心模块速查（按开发需求选参考文件）

### 1. 加新特质（Trait）
**必读参考文件：**
- `Code/Traits/TraitManager.cs` — 特质管理（注册/效果/成神判定）
- `Code/Realm/RealmFeatures.cs` — 境界特性相关

**不要读：** 战斗特效、UI、维度空间

---

### 2. 改突破条件/境界逻辑
**必读参考文件：**
- `Code/Realm/RealmJudge.Breakthrough.cs` — 突破判定核心（CanBreakthrough / DoBreakthrough）
- `Code/Data/CultivationData.cs` — 境界数据存取

**不要读：** 战斗特效、宗门、维度空间

---

### 3. 加新基因/异能
**必读参考文件：**
- `Code/Realm/Genome/GenomeDef.cs` — 基因定义
- `Code/Realm/AbilityCodex/AbilityCodexDb.cs` — 图鉴索引与查询
- `Code/Realm/AbilityCodex/AbilityCodexData.Element.cs` — 参考写法（元素系）

**不要读：** UI、维度空间、灾难

---

### 4. 加新战斗招式/特效
**必读参考文件：**
- `Code/Combat/Moves/CombatMoveRegistry.cs` — 招式注册
- `Code/Combat/Fx/CombatFxDirector.cs` — 特效驱动

**不要读：** 境界突破、基因系统、维度空间

---

### 5. 改 UI
**必读参考文件：**
- `Code/UI/AbilityCodexPanel.cs` — 参考一个已有窗口的写法
- `Code/UI/UILocalization.cs` — 本地化

**不要读：** 战斗、基因、维度

**鼠标穿透拦截（自建 IMGUI 窗口必须做）：**

- 模组自建的 IMGUI 窗口（带 `OnGUI`，用 `GUI.Window` 或自绘背景的浮窗 / 全屏窗），在可见分支里、矩形确定后必须调 `InputBlocker.ReportWindowRect(rect)` 上报自己的矩形；漏报的话，鼠标点在面板上仍会穿透到世界（选中生物、拖拽地图、滚轮缩放、右键检查）。
- 可拖拽浮窗报自身矩形（`_windowRect` / `_rect`）；模态全屏窗报 `new Rect(0, 0, Screen.width, Screen.height)`。
- 上报放在 `if (!_visible) return;` **之后**；矩形用 OnGUI 的 IMGUI 坐标（左上角原点），不要传世界坐标。
- **豁免（不要再上报）：** 嵌入原版 `UnitWindow` 的页签、克隆原版 `ScrollWindow` 的窗口（如基因编辑器），原版窗口自身已遮挡世界。
- 机制：`Code/UI/InputBlocker.cs` 用 Harmony 前缀拦截原版点击 / 右键检查 / 地图拖拽 / 滚轮缩放，按上报矩形判定鼠标是否在模组窗口内。
- 参考实现：`Code/UI/DebugPanel.cs`（浮窗）、`Code/UI/AbilityCodexPanel.Frame.cs`（浮窗）、`Code/UI/DimensionRealmWindow.cs`（全屏）。

---

### 6. 兼容其他模组
**必读参考文件：**
- `Code/Compat/ZergEvolution.cs` — 已有兼容写法参考
- `Code/Compat/WorldfallCompat.cs` — WorldFall 兼容参考

**不要读：** 其他不相关的模块

---

## 代码风格规范

1. **命名：** 类名大驼峰，方法名大驼峰，私有字段小驼峰开头
2. **分层：** 业务逻辑 → 数据存取（CultivationData）→ 原版补丁，不要混在一起
3. **注释：** 中文注释，说明"为什么这么做"，不要复述代码
4. **新文件：** 大功能拆成多个小文件，不要写 1000 行的超大类
5. **数据存取：** 所有境界数据都通过 `CultivationData` 读写，不要直接操作 Actor 字段
6. **模块边界：** 跨目录引用先看 `tools/modules.json`，新增依赖需显式登记

## 提交前快检

```powershell
powershell -ExecutionPolicy Bypass -File tools/check-fast.ps1
```

- `tools/check-boundaries.py`：检查是否有未登记的跨模块 `using`（默认只警告）；
- `tools/check-wiki-links.py`：检查 CodeWiki 相对路径与行号锚点；
- `tools/check-file-size.py`：拦截超过 800 行的源文件（按职责拆 partial）；
- 有 `refs/` 与 `dotnet` 时顺带执行 `dotnet build`，否则跳过。

单人提交跑快检即可；多人合并或发布前再跑全量检查：

```powershell
powershell -ExecutionPolicy Bypass -File tools/check-full.ps1
```

全量检查会额外运行 `dotnet test tests/GeneCultivation.Tests.csproj`（纯逻辑测试）与模组编译（需 `refs/`）。
远端 CI（`.github/workflows/ci.yml`）会跑三项静态检查与纯逻辑测试，不依赖游戏 DLL。

## Git 工作流

完整规则见 [docs/GIT_WORKFLOW.md](GIT_WORKFLOW.md)：分支模型、提交粒度、rebase / cherry-pick、冲突处理、PR 模板、代理协作。

日常三条：

```bash
python tools/git/flow.py status    # 领先/落后、脏文件、冲突
python tools/git/flow.py sync      # fetch + rebase（--autostash 可带未提交改动）
python tools/git/flow.py ship -m "feat(fx): ..." --test   # 门禁 → 提交；加 --push 才推
```

**防覆盖红线（动手前 / 提交前都要做）：**

- 改任何文件前先 `flow.py sync`（fetch + rebase）对齐 `origin/main`，确认本地是远端最新；不要拿过期副本改完整体写回，覆盖别人刚推的改动。
- 改某个文件前先读远端该文件的最新内容再动手；提交前再 `git fetch` 复查一次，确认远端没有新提交。
- 推送被拒（non-fast-forward）时先 rebase 再推；**禁止 force push 共享分支**，禁止用本地旧基线整体覆盖远端。
- 解冲突后重点复查删除行，确认没把他人改动误删。

本仓库一次性配置：

```bash
git config --local pull.rebase true
git config --local rebase.autoStash true
git config --local rerere.enabled true
git config --local merge.conflictStyle zdiff3
git config --local commit.template .gitmessage
```

约束：`main` 不直接开发；一个提交只回答一个问题；代理只推 `agent/*`，禁止 push `main`。

### 数据表

超能已统一为图鉴体系：396 条条目定义在 `Code/Realm/AbilityCodex/AbilityCodexData.*.cs`（12 系 × 33 条），
单位身份直接使用图鉴 Id（`ds_codex_ability`），不再有旧原型表与绑定表，也不再兼容旧存档。
修改后跑一次 `dotnet test` 与静态检查即可。

---

## AI 开发提问模板（直接复制用）

### 模板 1：新建模块/新类（标准模式）

```
任务：新建一个【XXX】类，实现效果：XXX

参考文件：
1. Code/XXX/XXX.cs（参考写法）
2. Code/XXX/XXX.cs（注册逻辑）

允许你自主规划实现步骤，只读上面这些文件，禁止读取其他文件。
输出：先简短实现思路，再输出完整新增代码 + 注册 patch。
不要额外增加功能。
```

---

### 模板 2：兼容其他模组

```
任务：实现和【WorldFall】模组的兼容：XXX效果

参考文件：
1. Code/Compat/ZergEvolution.cs（已有兼容写法参考）
2. WorldFall 反编译源码：E:\...\FirstPerson\（只看 FirstPersonController.cs）

只读上面这些文件，不要读其他。
```

**更省 Token 的做法：** 直接把对方模组的关键代码片段贴在 prompt 里，不让它自己去读文件。

---

### 模板 3：小修改/修 bug（极简模式）

```
任务：修复 XXX 问题
文件：Code/XXX/XXX.cs 第 XXX 行左右
问题描述：XXX

直接给 patch，不需要读其他文件。
```

---

### 模板 4：大系统更新（分三步）

**第一步：先写设计文档（不写代码）**
```
任务：设计 XXX 系统的整体架构
要求：输出模块划分、类结构、接口定义，不写具体实现代码。
参考文件：只看 Code/Core/ 和 Code/Realm/ 下的现有核心类（了解现有架构风格）。
```

**第二步：分模块逐个实现（每个模块单独开一个会话）**
```
任务：实现 XXX 系统的【数据结构】模块
参考文件：
1. Code/Data/CultivationData.cs（数据存取参考）
2. Code/Realm/Genome/GenomeDef.cs（定义写法参考）

只读上面这些文件。输出完整实现代码。
```

**第三步：最后整合（所有模块写完后）**
```
任务：把 XXX 系统的几个模块整合起来，修复接口不匹配的地方
涉及文件：Code/XXX/Module1.cs、Code/XXX/Module2.cs、Code/XXX/Module3.cs

只看这几个文件，做整合调整。
```

**核心原则：不要让 AI 一次做太大的事——拆得越小，Token 越省，出错越少。**

---

### Harness 参数配置

```
auto_planning: true
reasoning_effort: low
max_turn_history: 8
auto_compaction: true
auto_compaction_threshold: 6000

file_reader:
  max_read_once_lines: 200
  default_chunk_lines: 120
tool_return_max_chars: 8000
```

---

### 系统提示词（直接用）

```
你是 WorldBox NML C# 模组开发助手。

规则：
1. 权威基准：所有 API、属性、行为以项目反编译源码为准；multiplier 系列为加法增量，不是倍率，禁止臆造 API。
2. 文件读取范围严格限制在用户指定的文件清单；没有用户允许，禁止主动读取清单以外任何文件。
3. 单次读取最多 200 行，分块读取大文件。
4. 先输出简短实现思路，再输出完整代码或 patch。
5. 新增代码遵循项目现有代码风格、类结构。
6. 不需要额外扩展功能，用户没提的特性一律不做。
7. 完成当前模块实现后自动停止，不要自主延伸。
8. 信息不足时，只提问：需要哪一段源码参考，不自行猜测。
9. 同一个文件不要重复多次读取；参考信息足够之后，停止继续调用 file_reader，直接开始编码。
10. 所有境界数据都通过 CultivationData 读写，不要直接操作 Actor 字段。
```

---

## 关键 API 注意事项

- `multiplier_*` 属性是**加法值**（0.3 = +30%），不是倍率
- `attack_speed` 是**攻击间隔加法值**，攻速倍率要用 `multiplier_attack_speed`
- 写代码前先查反编译源码确认 API 语义，不要臆造
- 所有境界数据（能量/掌控度/失控/深度觉醒经验/境界阶位）都通过 `CultivationData` 类读写，不要直接操作 Actor
- 自建 IMGUI 窗口必须 `InputBlocker.ReportWindowRect` 上报矩形，否则鼠标穿透到世界；判定范围与豁免见上文「改 UI · 鼠标穿透拦截」
