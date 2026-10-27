# P3 基因面板渲染 — DeepSeek 交接单（v0.25.69）

- 交接对象：Cline / DeepSeek（Codespaces 云端 IDE）
- 模组：GeneCultivation（WorldBox 0.51.4 + NML，GitHub：**Ninefish-yj/GeneCultivation**，私有仓库）
- 当前 HEAD：35f363e（v0.25.69 稳定基线，不闪退）

## 〇、当前待解决的核心问题（本轮任务）

**单位窗基因面板的布局不是原版**。用户实测原话："和原版游戏的布局不一样，背景图位置也不对，染色体，基因库都没有"（v0.25.65 时）；v0.25.69 已恢复基因库按钮与外壳重建，稳定不闪退，但**三区域（染色体列表/位点棋盘/基因选择器）的位置、尺寸、比例仍与原版亚种窗 Genetics 页签不一致**。

验收标准：
1. 打开单位窗基因页签：布局观感 = 原版亚种窗 Genetics 页签（三区域排布/比例/间距一致）
2. 位点格子内容显示（底图三色 + 基因按钮 + 链条，对照原版 LocusElement.show/checkSprite/colorChains）
3. 背景图位置正确（或确认其为亚种窗残留应清除）
4. `dotnet build` 0 error，可打包实测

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
| **v0.25.69（当前）** | **预制体 el 整体 + 剥离链 + loadGeneButtons + el 根 ForceRebuild** | **稳定不闪退，布局非原版** |

## 三、布局非原版的已知线索（分析方向）

1. **预制体 rect 全 0**：亚种窗预制体 el 未经运行时排布，rect 是默认值；v0.25.34-51 曾试"保持原版 rect"→ 塌缩 0 高 → 改手动 offsetMin(0,-360)/offsetMax=0（**自编高度，非原版布局**）
2. **手动 360 覆盖**：`GenomeEditorHost.cs` 挂载时把克隆体 rect 设为 `anchorMin(0,1) anchorMax(1,1) offsetMin(0,-360) offsetMax=0`（v0.25.51 天人 AttachCloneToHost 基线）——克隆体内部 VLG 按此 360 容器排布 → 与原版页签容器的真实尺寸/比例不同 → 布局观感差异
3. **容器尺寸不同**：单位窗页签容器 ≠ 原版亚种窗 Genetics 页签容器 → VG 按容器 stretch 变形
4. **背景图位置不对**：克隆体 el 内可能有页签背景装饰（坐标相对原版容器），挂单位窗后坐标系偏移
5. **原版布局参数在预制体序列化值里**（VLG spacing/padding/childAlignment、三区域锚点）——克隆体 ForceRebuild 后应按原参数排——若仍乱，说明 ForceRebuild 范围/时机不够，或克隆体根 rect（360）与内部锚点冲突

**建议方向**（供参考，以你分析为准）：
- 对照 `refs` 同款游戏 UI 与天人武道完整实现（路径见下），还原克隆体应保持的原版锚点/尺寸
- 或：容器尺寸 = 原版页签容器尺寸，克隆体不再手动 360，ForceRebuild 让 VLG 按原参数排
- 背景图：确认是否为页签背景（原版有则对齐坐标，亚种窗残留则剥离）

## 三·五、布局修复记录（v0.25.73 修复 v0.25.72 闪退，配置式 CSF，不回退）

- v0.25.72（stretch 契约）实测闪退——运行中 GetPreferredHeight+手动改占位 sizeDelta 是闪退源（v0.25.70 同款）
- v0.25.73：①占位 GeneEditorHost 加 ContentSizeFitter(verticalFit=PreferredSize)（配置式）②删激活链手动算高段——克隆体内容高经 占位CSF→容器VLG/fitter→滚动内容 全自动传导，无运行中动态算高/改尺寸
- **死路登记**：运行中 GetPreferredHeight + 改尺寸（v0.25.70/72 两次闪退，勿恢复）；live 克隆（v0.25.67/68）；白名单剥离（v0.25.64）；固定 360 高（观感非原版）
- 待用户实测：闪退修复 + 布局是否接近原版



- DeepSeek 根因：克隆体强设 360 高 + LayoutElement(200/360) 破坏原版 el"stretch 宽+内容自适应高"契约 → 内部 VLG 按 360 重排 → 三区域裁剪/压缩 → 观感非原版；背景图本在窗口层，清除即正确
- 修复（三处）：①克隆体 el stretch（anchor(0,0)-anchor(1,1)-pivot(0.5,0.5)-offset 0，不加强制 LayoutElement）②占位 GeneEditorHost 去固定 LayoutElement（sizeDelta 0）③激活后 GetPreferredHeight(editor)→夹取 220-720+28 设占位元素高度（目标=占位元素，非克隆体 rect、非 container——避开 v0.25.70 闪退路径）
- 待用户实测：布局是否接近原版；若仍偏差，用诊断行（eW/eH/chromH/lociH/selH 需补打）定位



- v0.25.70 动态高度（preferred+28 重设克隆体 rect + ForceRebuild(container)）**实测闪退**——已整段撤销，回 v0.25.69 稳定基线
- **死路警告**：运行中直接改克隆体 rect 高度 + ForceRebuild(container) 触发布局连锁异常 → 不要再用
- 下一步安全方向（未验证）：**不动克隆体 rect**，只调整容器/占位元素高度让滚动区显示完整；或布局原版化只在克隆源选择/剥离链上找差异

## 四、反编译参考（世界盒子 0.51.4 源码）

- `02_хОЯчЙИхПНч╝ЦшпС/GeneEditor.cs`（字段：_transform_chromosomes/_transform_loci/_transform_gene_selector/_text_unlocked_genes/genome_counter_text/selection_locus/selection_gene_asset；loadGeneButtons 遍历 AssetManager.gene_library.list 生成 GeneButton）
- `LocusElement.cs`（show/checkSprite/colorChains：底图三色 normal蓝/synergy金/bad红 + 基因按钮 + 扩增特效 + 链条）
- `ChromosomeElement.cs`（染色体条目：金色=协同满/蓝色=普通图标，点击白/灰高亮）
- `GeneButton.cs`（基因按钮：培养皿 _petri_bg + 链条 + 锁定背景 + 可拖拽 DraggableLayoutElement）
- 天人武道参照（云端可读）：**worldbox-decompiled 私人仓库 `05_参考模组_天人/TianrenMartialWay1.0.7/Code/UI/ShenZang/`**（TmShenZangGeneEditorHost.cs：PreferGeneEditorRoot/StripWindowBehaviours/StripMetaWindowElements/StripRaceOnlyBehaviours/StripForeignGeneEditorExtras/AttachCloneToHost；TmShenZangGeneEditorBridge.cs：ConfigureForTabPanel/ApplyScrollContentHeight：容器高度=克隆体 preferred+28，220-720 夹取）。反编译源码全量也在同仓库 `02_原版反编译/`。取用：`git clone https://github.com/Ninefish-yj/worldbox-decompiled.git`（私人仓库，默认分支 main）

## 五、已建立的稳定机制（保留，不要破坏）

- 剥离链：StripWindowComponents（ScrollWindow/SubspeciesWindow）→ StripForeignUI（Background）→ StripResidualWindowComps（黑名单：WindowMetaElementBase/StatsRowsContainer/TaxonomyRowsContainer/MetaListNoItems/BaseEmptyListMono/GraphController/PopulationPyramidController）→ StripRaceOnlyBehaviours（random/shuffle/debug 按钮清监听）→ StripForcedGeneInput
- 白名单通用剥离（v0.25.64）**已停用**（克隆源 el 时会误删布局外壳组件）——不要恢复
- loadGeneButtons 恢复（v0.25.66）：原版遍历基因库生成选择器按钮，不依赖亚种态
- el 根 ForceRebuild + Canvas.ForceUpdateCanvases（v0.25.66）
- 会话门禁 GenomeEditorSession.IsActive；克隆体实例化到 inactive 临时父 → 剥离 → 挂容器 → SetActive(true) → 主动调 load()

## 六、模组硬约束（必须遵守）

- 机制 / 名称 / 数值必须出自**原著设定文件原文**；自研内容不进模组
- 加机制前先出「原著原文 vs 模组实现」对照表供确认
- 被用户否决的系统整体删除，不合并 / 不改名 / 不续命
- 版本号按**实际改动幅度**计算（本轮小幅改动按 v0.25.7x 微版本递增，不跳版本）
- 每次改动：推 GitHub（Ninefish-yj/GeneCultivation）+ 更新 README/交接单 + 打包 zip

## 七、开发环境（Codespaces 已配，可编译）

- `refs/`：12 个编译依赖 dll 已入私有仓库；csproj HintPath 走 `refs\xxx.dll`
- 编译：`dotnet build GeneCultivation.csproj -c Debug`（**0 error 才算过**；个别 CS0169/CS0414 无害 warning）
- 发布 zip 排除 refs/；打包：`zip -rq dist/GeneCultivation_vX.Y.Z.zip . -x ".git/*" -x "GeneCultivation.csproj" -x "GeneTonic_Plan.md" -x "refs/*" -x "bin/*" -x "obj/*" -x "dist/*" -x ".devcontainer/*" -x ".gitignore"`

## 八、接手工作流

1. `git pull` 拉最新（HEAD 35f363e）
2. 读本单 + 关键文件（一节）→ 对照反编译（四节）定位布局差异根因
3. 出「布局差异对照表」（原版 vs 当前）给用户确认
4. 实现 → `dotnet build` 0 error → 更新版本号/README/交接单 → commit + push
5. 如需打包交付：按七节命令出 zip
