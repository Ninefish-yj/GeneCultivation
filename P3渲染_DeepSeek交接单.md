# P3 基因面板渲染 — DeepSeek 交接单（v0.25.76）

- 交接对象：Cline / DeepSeek（Codespaces 云端 IDE / 本机 DSH）
- 模组：GeneCultivation（WorldBox 0.51.4 + NML，GitHub：**Ninefish-yj/GeneCultivation**，私有仓库）
- 当前 HEAD：见 `git log -1`
- **本轮结论**：v0.25.74 布局原版化（预制体反解实测契约）；v0.25.75 幂等挂载+协程（卡死/闪退）；v0.25.76 修复基因库创建异常 + 保证 load 执行 + 步骤埋点

## 〇、已完成的核心问题（v0.25.74）

**单位窗基因面板的布局不是原版**（用户实测原话："和原版游戏的布局不一样，背景图位置也不对，染色体，基因库都没有"，v0.25.65）。v0.25.74 已按**预制体反解实测值**回归原版挂载契约。

验收标准（v0.25.74 处理情况）：
1. 三区域位置/尺寸/比例 = 原版亚种窗 Genetics 页签 → **已按预制体实测参数实现**（el 210 宽固定居中、高=内容 preferred、三区 Grid 原参数），待实机复核
2. 位点格子内容（底图三色+基因按钮+链条）→ 走原版 `LocusElement.show/checkSprite/colorChains`，模组不接管；本轮撤销了会覆盖格子尺寸的手工补丁
3. 背景图 → **结论更正：不是亚种窗残留**，是三个区各自的棋盘底板 `image_group→mask→image`；区高恢复后自然对齐
4. `dotnet build` → **0 error**（2 条既有无害 warning）

## 一、关键文件（先读这些）

- 宿主挂载：`Code/UI/GenomeEditorHost.cs`（EnsureHost：克隆源选择/剥离链/激活链/布局重建）
- 渲染接管：`Code/Realm/Genome/GenomeEditorBridge.cs`（showGenes/loadChromosomes/loadGeneButtons/reloadButtons Prefix）
- 页签容器：`Code/UI/UnitGeneTabPanel.cs`（BuildContainer 布局参数）

## 二、克隆源演进史（已验证结论，别走回头路）

| 版本 | 克隆源 | 结果 |
|---|---|---|
| ≤v0.25.56 | 整 el | 带出亚种窗背景（蓝色星球）/头像 |
| v0.25.57 | 内容根（向上爬） | 修掉星球/头像，但带相邻区域组件 |
| v0.25.63 | GeneEditor 本体 | 丢失页签布局外壳（VG/fitter）→ 布局混乱 |
| v0.25.65 | el 整体（PreferGeneEditorRoot，同天人） | 布局仍非原版 |
| v0.25.67-68 | **live 运行时克隆** | **闪退**（运行时排布 el 带 live 世界引用/已实例池元素）——**不要再试** |
| v0.25.69 | 预制体 el 整体 + 剥离链 + loadGeneButtons + el 根 ForceRebuild | 稳定不闪退，布局非原版 |
| v0.25.70/72/73 | 预制体 el + 动态算高 / stretch / 占位 CSF | 前两者**闪退**；v0.25.73 高度链断（占位 CSF preferred=0 → el 高 0） |
| **v0.25.74（当前）** | 预制体 el 整体（克隆源不变） | **布局契约按预制体实测回归**：el 保持 210×0 + 占位元素 = 原版 Content VLG；撤销两处 bridge 手工撑高补丁 |

## 三、布局非原版的已知线索（历史，已被三·六取代）

1. **预制体 rect 全 0**：预制体 el 未经运行时排布，rect 是**设计值**不是"全 0 的坏值"——el 的 sizeDelta=(210,0) 是**正确**的（宽 210 固定、高由父级布局算）。v0.25.34-51 把它当"坏值"改成手动 360 才是错的
2. **手动 360 覆盖**：v0.25.51 天人 `AttachCloneToHost` 的 360 是**自编高度**，与亚种窗真实布局无关
3. **容器尺寸不同**：真因不是"尺寸不同"，而是**容器宽被算成 0**（见三·六根因 1）
4. **背景图位置不对**：真因是区内底板跟着"区高=0"一起塌（见三·六）
5. **原版布局参数在预制体序列化值里**：正确——但 C# 反编译看不到，必须解 `resources.assets`（三·六给了方法与全部实测值）

## 三·五、布局修复记录（v0.25.81 断链修复：enable el 根 VLG，布局原版化关键一步）

- **v0.25.74-80（Harness/接手开发者批）**：协程化防卡死（幂等门禁+让帧）、MarkLayoutForRebuild 替代立即重建、
  LogLayout 布局真值诊断（el/host/cont/三区/Grid cellSize）、克隆体保持原版预制体 rect（210×0，UnityPy 实测）、
  等容器激活再挂载、关闭常驻诊断小字——均为合理改进，已并入主线
- **v0.25.81 断链根因（实测铁证）**：`el=210×0 host=232×0 cont=232×10 chromH/lociH/selH=0 vlg=off G=45
  lociKids=25/25 selKids=46/46 Ccell/Lcell/Scell 全对`——原版预制体 el 根 VLG **序列化为 disabled**（反编译
  GeneEditor 无 enable 调用）→ host VLG(childControlHeight=true) 要 el preferred 时无 ILayoutElement → 0 → 全链塌缩
- **v0.25.73-80 共同错误假设**："el 自带 VLG 提供 preferred"——el VLG 实际 off，连续 7 版高度恒 0
- **v0.25.81 修复**：激活链 enable el 根 VLG（存在且 off）+ el 根 CSF 同步 enable；无 VLG 时挂静态
  LayoutElement(preferred 640/min 320) 保底——不运行中算/改尺寸（避开 v0.25.70/72 闪退路径）
- **死路登记更新**："依赖 el VLG 提供 preferred 而不 enable"（v0.25.73-80 塌缩根因，已修）；其余死路不变
- 待实测：三区高度恢复 + 观感对照原版（染色体/位点/基因库上下排居中）



- v0.25.72（stretch 契约）实测闪退——运行中 GetPreferredHeight+手动改占位 sizeDelta 是闪退源（v0.25.70 同款）
- v0.25.73：①占位 GeneEditorHost 加 ContentSizeFitter(verticalFit=PreferredSize)（配置式）②删激活链手动算高段——**但 CSF 在无 ILayoutElement 的占位节点上 preferred=0 → 高度链断（el 高 0），v0.25.74 已改回原版 Content 同款 VLG**
- **死路登记**：运行中 GetPreferredHeight + 改尺寸（v0.25.70/72 两次闪退，勿恢复）；live 克隆（v0.25.67/68）；白名单剥离（v0.25.64）；固定 360 高（观感非原版）；**占位元素用 CSF 控高（preferred=0，v0.25.74 登记）**

## 三·六、v0.25.74 布局原版化（预制体反解实测，已成结论）

### 取证方法（C# 反编译看不到布局，必须解资产）

```python
# UnityPy 直接读游戏资产，脚本类名从 globalgamemanagers.assets 的 MonoScript 解析
env = UnityPy.load(r"...\worldbox_Data\resources.assets")
# 亚种窗预制体根 GameObject path_id=61594("subspecies")
#   → Background/Scroll View/Viewport/Content/content_gene_editor(transform path_id=152535)
# MonoBehaviour 的 typetree 缺失 → 用 raw bytes 手解（脚本头 32B + m_Script 指向
# globalgamemanagers.assets 的 MonoScript，取其 m_ClassName 定位组件类型，再按字段序解）
```

### 原版实测契约（世界盒子 0.51.4 预制体序列化值）

| 节点 | rect | 布局组件（实测参数） |
|---|---|---|
| `subspecies` 根 | 222×320 | — |
| `Background` | 240×320 | 亚种窗大背景（在 el 之外，克隆 el 不带） |
| `Scroll View` | 232×286.2 @y−6.5 | — |
| `Content`（亚种窗滚动内容） | 232×0，anchor(0,1)-(1,1)，pivot(0,1) | VLG：padding bottom 10，**spacing 2.6**，UpperCenter，**childControlWidth=false，childControlHeight=true**，forceExpandW=false，forceExpandH=true；+ CSF(h=Unconstrained, v=PreferredSize) |
| **`content_gene_editor`（= 克隆源 el）** | **210×0**，anchor(0,0)-(0,0)，pivot(0,1)，pos(0,0) | VLG：padding bottom 10，**spacing 5**，UpperCenter，childControlWidth=false，childControlHeight=true，forceExpandW=false，forceExpandH=true；+ `GeneEditor` |
| `tab_title_container_genetics` | 214×0 | 页签标题容器 |
| `content_stat_icons (1)` | 210×0 | 属性图标行（生命/护甲/…） |
| `Title Chromosomes` / `content_chromosomes` | 210×0 | **GridLayoutGroupExtended cell=(26,40)**，spacing=(0,0)，UpperCenter；+Image+Mask |
| `Title Loci` / `content_loci` | 210×0 | **Grid cell=(25,25)**，**spacing=(6,5)**，padding top/bottom=5，UpperCenter；+Image+Mask |
| `Title Gene Pool` / `content_gene_selector` | 210×0 | **Grid cell=(25,25)**，spacing=(0.8,0)，padding top=2，UpperCenter；+Image+Mask |
| `Selected Locus` / `Selected Gene Asset` | 30×30 / 25×25 | 选中框（bridge Update 跟随） |
| `locus` 预制体 | 34×34（localScale 0.8 → 显示 27.2） | dot_* 6×6 @±15；GeneButton 28×28（PetriBG 34×34 + 链条 14.8×40） |
| 区间底板 | `image_group → mask(-6,-6) → image(210.1×218.6)` | **每区各一块棋盘底板，随区高 stretch —— 不是亚种窗残留** |

### 两个根因（此前所有版本都没命中）

1. **容器宽被算成 0**：容器用 stretch 锚点（sizeDelta=0），而父级 `Content` 的 VLG 是 `childControlWidth=false` —— Unity 的布局组在这种模式下会把子项锚点**改写成 (0,1)** 并按 `sizeDelta.x` 定位 → 容器 width=0、克隆体被摆到内容区左边界外（"染色体/基因库都没有"）
2. **高度链断**：`GeneEditorHost` 挂 CSF(verticalFit=PreferredSize)，但该节点自身没有 ILayoutElement/布局组 → `preferred=0` → 克隆体高 0（v0.25.73 状态）

### v0.25.74 修复（全部静态配置，无运行中算高/改尺寸）

- `UnitGeneTabPanel.BuildContainer`：容器宽度**显式 = 滚动内容宽**（未排版时 232 兜底），anchor(0,1)+pivot(0,1)；`GeneEditorHost` 去 CSF，改挂**原版 Content 同款 VLG**（ctlW=false 让 el 保持 210 居中、ctlH=true 向 el 要 preferred、spacing 2.6）
- `GenomeEditorHost`：克隆体**恢复预制体 rect**（不 stretch、不 360），只归零缩放/旋转；激活后 `ForceRebuild(cloneRoot)` + `ForceRebuild(父级)`（等价原版 ScrollWindow 的 show 回调 SetDirty）
- `GenomeEditorBridge`：**撤销 v0.25.54/55** 给 Locus/Chromosome 强加 LayoutElement + 手改 content 高度（会覆盖原版 Grid 的 25×25 / 26×40）
- `GenomeEditorHost.StripForeignUI`：收紧为只删克隆体**直接子节点**的 `Background`（防误删区内底板）
- 保留不动：克隆源选择（预制体 el）、剥离链（ScrollWindow/SubspeciesWindow/WindowMetaElementBase/残留窗组件/调试按钮/ForcedGeneInput）、会话门禁、live 克隆禁用、白名单剥离停用

### 待实机复核项

- 三区域是否与亚种窗 Genetics 页签一致（尤其 loci 6 列 × 4 行 = 24）
- 底板是否贴合位点棋盘（区高恢复后应自动对齐）
- 诊断行应出现：`[P3] showGenes OK loci=24` + `chr=h≈40 loci=h≈125 sel=…`（数值随染色体位点数变化）

## 三·七、v0.25.75 卡死/闪退根因与修复（点基因页签 → PC 卡死、手机闪退）

### 根因（代码级，不是"布局不对"）

`GenomeEditorHost.EnsureHost` 注释写"幂等"，实现上**每次调用都重跑整条激活段**：

```
EnsureHost
  └─ (每次都执行) SetActive(true) → 显式 GeneEditor.load()
       → ForceRebuildLayoutImmediate(el 根)
       → ForceRebuildLayoutImmediate(父链)
       → Canvas.ForceUpdateCanvases()      ← 整块 Canvas 同步重建
```

而调用链是 **每次单位窗刷新 / 每次页签点击都会进来**：
`UnitWindow.showStatsRows|showInfo|OnEnable` → `TryRefresh` → `UnitGeneTab.Refresh` → `ShowForActor(render=onTab)` → `Render` → `EnsureHost`；页签点击还有一条 `tab_action → showTab → ShowForActor → Render`。

本层级约 1000+ Graphic（24 位点 × 13 张图 + 90 基因按钮 × 7 张图 + 5 染色体 + 标题/底板），在同一次 UI 事件里被重建多遍 + 强制 Canvas 重建 → **PC 卡死；手机（Redmi K70）原生闪退**。v0.25.70/72 的"闪退"也是这条链的变体（当时是手动算高 + ForceRebuild 叠加）。

### 次因

1. 克隆体 inactive 时 `SetActive(true)` 已触发 `OnEnable→load()`，随后又显式 `load()` → 渲染链跑两遍
2. `Canvas.ForceUpdateCanvases()` 在 UI 回调栈里强制整块 Canvas 同步重建（既慢又易触发引擎层崩溃）
3. `showGenes` 的 v0.25.55/56 诊断会遍历每个位点里的全部 Image 再对整棵 el 做 `GetComponentsInChildren<Image>` 并拼字符串

### 修复（v0.25.75）

- `EnsureHost` 拆成「判定 + 调度」：热路径（同单位已挂载且 `activeInHierarchy`）直接 `return true`；`_mounting` 重入保护；`_failedActorId` 缓存失败单位让调用方回退自绘
- 真正挂载移入**协程** `MountRoutine`：先 `yield return null` **脱离 UI 回调栈**，再 `Instantiate → 剥离 → 挂载 → 激活`（与 v0.25.28「OnEnable 时机克隆=引擎层闪退」同源教训）
- 只在"对象本来就激活"时才手动 `load()`；删除 `Canvas.ForceUpdateCanvases()`；诊断瘦身为 bgOn/btnOn/chrH2
- 页签点击/基因按钮入口：**先 `GenomeEditorSession.SetTarget(actor)` 再 `showTab`**——否则 `showTab` 激活 tab_elements 时克隆体 `OnEnable→load` 会因会话未绑走原版路径（读亚种全局态 → NRE）
- 挂载延迟一帧，无观感影响

### 死路登记（新增）

- **在 `EnsureHost` 里做"每次调用都重跑 load + 全树 ForceRebuild + ForceUpdateCanvases"**（v0.25.34 ~ v0.25.74 一直如此）：这是卡死/闪退主因，任何"每次刷新都重建"的写法都不许再回来
- 在 UI 事件回调栈内同步 `Instantiate` 大层级（v0.25.1/0.25.20/0.25.28 的历史 NRE/闪退同源）
- 反射调用原版 `loadGeneButtons`（v0.25.66~0.25.75）：会抛 TargetInvocationException 且"整段全灭" → 基因库空白；已改逐条隔离实现

## 三·八、v0.25.76 实测取证与修复（基因库空 / 面板空白的真因）

### 证据链（玩家机 Player.log + 截图）

```
[GeneCultivation][P3] 渲染会话绑定单位=Mulman 染色体=1 总位点=24
[GeneCultivation][P3] loadGeneButtons 恢复失败: Exception has been thrown by the target of an invocation.
```
截图诊断：`[P3] 渲染未触发 | eW=629 cW=633 sW=803 cnv=1 cgH=0 eH=0 cH=10`
→ ①`loadGeneButtons` 抛异常（原版整段失败即全灭）= 基因选择器 0 按钮；②`eH=0/cH=10` 说明 `load()` 根本没跑（否则 el 里至少有染色体/位点/按钮 → 高度>0）。

### 修复

1. `loadGeneButtons` 改**逐条隔离**实现（等价原版逻辑）：一条坏不影响其余，失败 id+异常类型进日志
2. 挂载时**保证 load 执行**：OnEnable 没渲染（诊断无 `chrom渲染`）就显式补一次
3. `ForceRebuildLayoutImmediate` → `MarkLayoutForRebuild`（避免在 LayoutGroupExtended 的 DOTween/SetDirty 抖动中重入布局 = AppHang 风险）
4. **步骤埋点**：`[P3] mount step N <step> t=<ms>` 写 Player.log，卡死时能定位断点
5. 屏显诊断追加 `G=`（按钮数）/ `secC/secL/secS`（三区域高度）

### 排查手册（下次直接照做）

- 看 `%USERPROFILE%\AppData\LocalLow\mkarpenko\WorldBox\Player.log` 里 `[GeneCultivation]` 行：最后一条 `mount step N` = 卡在哪一步
- 看 `logs\error_*.log`：`FPS: 0` + 无托管栈 = 原生崩溃/挂起；`AppHangB1`（事件查看器）= 主线程死循环
- 模组自身文件日志（`Application.persistentDataPath/GeneCultivation/debug_log_*.txt`）当前写入被注释，只有 Warning 走 Unity 日志

## 四、反编译参考（世界盒子 0.51.4 源码）

- `02_хОЯчЙИхПНч╝ЦшпС/GeneEditor.cs`（字段：_transform_chromosomes/_transform_loci/_transform_gene_selector/_text_unlocked_genes/genome_counter_text/selection_locus/selection_gene_asset；loadGeneButtons 遍历 AssetManager.gene_library.list 生成 GeneButton）
- `LocusElement.cs`（show/checkSprite/colorChains：底图三色 normal蓝/synergy金/bad红 + 基因按钮 + 扩增特效 + 链条）
- `ChromosomeElement.cs`（染色体条目：金色=协同满/蓝色=普通图标，点击白/灰高亮）
- `GeneButton.cs`（基因按钮：培养皿 _petri_bg + 链条 + 锁定背景 + 可拖拽 DraggableLayoutElement）
- 天人武道参照（云端可读）：**worldbox-decompiled 私人仓库 `05_参考模组_天人/TianrenMartialWay1.0.7/Code/UI/ShenZang/`**（TmShenZangGeneEditorHost.cs：PreferGeneEditorRoot/StripWindowBehaviours/StripMetaWindowElements/StripRaceOnlyBehaviours/StripForeignGeneEditorExtras/AttachCloneToHost；TmShenZangGeneEditorBridge.cs：ConfigureForTabPanel/ApplyScrollContentHeight：容器高度=克隆体 preferred+28，220-720 夹取）。反编译源码全量也在同仓库 `02_原版反编译/`。取用：`git clone https://github.com/Ninefish-yj/worldbox-decompiled.git`（私人仓库，默认分支 main）

## 五、已建立的稳定机制（保留，不要破坏）

- 剥离链：StripWindowComponents（ScrollWindow/SubspeciesWindow）→ StripForeignUI（**v0.25.74 起只删克隆体直接子节点里的 Background**）→ StripResidualWindowComps（黑名单：WindowMetaElementBase/StatsRowsContainer/TaxonomyRowsContainer/MetaListNoItems/BaseEmptyListMono/GraphController/PopulationPyramidController）→ StripRaceOnlyBehaviours（random/shuffle/debug 按钮清监听）→ StripForcedGeneInput
- 白名单通用剥离（v0.25.64）**已停用**（克隆源 el 时会误删布局外壳组件）——不要恢复
- loadGeneButtons 恢复（v0.25.66）：原版遍历基因库生成选择器按钮，不依赖亚种态
- el 根 ForceRebuild + 父链 ForceRebuild + Canvas.ForceUpdateCanvases（v0.25.66 / v0.25.74 补父链）
- 会话门禁 GenomeEditorSession.IsActive；克隆体实例化到 inactive 临时父 → 剥离 → 挂容器 → SetActive(true) → 主动调 load()
- **幂等挂载（v0.25.75，保留）**：`EnsureHost` 热路径同单位直接返回；挂载走协程（先 yield 一帧脱离 UI 回调栈）；`_mounting` 重入保护；`_failedActorId` 回退自绘；页签点击先 `SetTarget` 再 `showTab`
- **已撤销（v0.25.74，勿恢复）**：v0.25.54 位点 LayoutElement(36)+手改 content 高；v0.25.55 染色体 LayoutElement(30)+手改 content 高；v0.25.72 克隆体 stretch；v0.25.73 占位 CSF

## 六、模组硬约束（必须遵守）

- 机制 / 名称 / 数值必须出自**原著设定文件原文**；自研内容不进模组
- 加机制前先出「原著原文 vs 模组实现」对照表供确认
- 被用户否决的系统整体删除，不合并 / 不改名 / 不续命
- 版本号按**实际改动幅度**计算（本轮小幅改动按 v0.25.7x 微版本递增，不跳版本）
- 每次改动：推 GitHub（Ninefish-yj/GeneCultivation）+ 更新 README/交接单 + 打包 zip

## 七、开发环境

- `refs/`：12 个编译依赖 dll，**不入库**（`.gitignore` 里 `*.dll` 已排除）——新机器按 csproj HintPath 从游戏目录/旧构建产物补齐：
  `Assembly-CSharp-Publicized.dll`（公有化 Assembly-CSharp）、`NeoModLoader.dll`、`UnityEngine*.dll`(UnityEngine/CoreModule/UI/UIModule/IMGUIModule/InputLegacyModule/JSONSerializeModule/TextRenderingModule)、`0Harmony.dll`、`Newtonsoft.Json.dll`
- 编译：`dotnet build GeneCultivation.csproj -c Debug`（**0 error 才算过**；个别 CS0169/CS0414 无害 warning）
- 发布 zip 排除 refs/；打包：`zip -rq dist/GeneCultivation_vX.Y.Z.zip . -x ".git/*" -x "GeneCultivation.csproj" -x "GeneTonic_Plan.md" -x "refs/*" -x "bin/*" -x "obj/*" -x "dist/*" -x ".devcontainer/*" -x ".gitignore"`
- 本机（Windows/DSH）注意：git 需 `-c http.sslBackend=openssl`（schannel 取凭据失败）；凭据走 Windows Credential Manager

## 八、接手工作流

1. `git pull` 拉最新（以 `git log -1` 为准；v0.25.74 = 布局原版化）
2. 读本单 + 关键文件（一节）→ 布局问题先看三·六（预制体实测契约，别再靠猜）
3. 涉及"原版长什么样"的问题：**先解 `resources.assets`**（UnityPy），不要只读 C# 反编译
4. 出「原版 vs 当前对照表」给用户确认 → 实现 → `dotnet build` 0 error → 更新版本号/README/交接单 → commit + push
5. 如需打包交付：按七节命令出 zip

## 九、《超能协定》机制（v0.25.86，非渲染层，供后续维护查阅）

- 原文依据：「从此超能将分为十三个阶段，再不会有超能者的控制力跟不上无限增长的力量而导致的失控」
- 力量 `P` = Σ(位点 `LocusSlot.ExprLevel`) × 品质乘区（单位觉醒异能品质档 1~9，`PrototypeEvolution.GetTier`）
- 阶位桶 = 力量落入 `[Fib(n), Fib(n+1))`（只读派生，不改既有阶位推进链）
- 门禁：晋升 n 阶需 `C ≥ Fib(n+2)`，1 阶免检；挂在 `GeneBreakthroughSystem.CheckGeneBreakthroughCondition` 唯一入口，既有表达条件保留（叠加）
- 控制力：`CultivationData` 新增 `ds_pact_control`（0~∞ 不封顶）；年增 `1+0.5·ln(1+C)`（C2）
- 失衡：缺口 `Fib(当前阶+2) − C`，>1 时按 `缺口×0.5` 调 `EnergyTurbulenceCalculator.AddExternalTurbulence`；失控阈值/惩罚不改
- 数值出处：Fib 门禁表（2,3,5,8,13,21,34,55,89,144,233,377,610）与 C2 曲线为用户确认项；力量公式字段全部沿用既有（位点/品质档）
- **死路**：不要为"玩家可达"调大 C2 曲线（原文语境即"顶点少数"）；不要让门禁绕开 `CheckGeneBreakthroughCondition` 另开入口
