# P3 基因面板渲染 — DeepSeek 交接单

- 交接对象：Cline / DeepSeek（Codespaces 云端 IDE）
- 模组：GeneCultivation（WorldBox 0.51.4 + NML，GitHub：**Ninefish-yj/GeneCultivation**，私有仓库）
- 当前版本：v0.25.54（HEAD e77d400）

## 一、任务目标

修复基因面板（单位窗基因页签）渲染问题，验收标准：
1. **位点列表显示出来**（不再 0 高裁切、不空白）
2. **染色体列表 / 位点列表 / 基因选择器三个区域不重叠**
3. `dotnet build` 0 error，打包 zip 可安装实测

## 二、背景与架构

- 渲染方案：克隆原版亚种窗 **Genetics 页签**（内含 GeneEditor）→ 挂单位窗页签容器
- 宿主挂载：`Code/UI/GenomeEditorHost.cs`（EnsureHost：占位元素 GeneEditorHost LayoutElement 200/360、容器 VerticalLayoutGroup 控高、剥离 ScrollWindow/SubspeciesWindow/WindowMetaElementBase、激活链节点 SetActive+CanvasGroup 重置）
- 渲染接管：`Code/Realm/Genome/GenomeEditorBridge.cs`（showGenes Prefix 用原版对象池 `_pool_elements_loci` 渲染位点；loadChromosomes/reloadButtons 等 Prefix 接管激活链）
- 会话门禁：GenomeEditorSession.IsActive

## 三、实测诊断（v0.25.53，用户游戏内截图）

```
[P3] showGenes OK loci=24 画=24 | LocusEl=24 act=24 lociH=0 | eW=711 cW=717 sW=935
```

- **lociH=0**：位点列表容器高度 0 → 24 个位点元素**全部激活但被裁切看不见**（核心根因）
- 历史根因链（同源塌缩，逐层修复）：
  - v0.25.49：sW=935 滚动偏移 → resetScroll + content.anchoredPosition=0
  - v0.25.50：cH=0 容器塌缩（克隆体无 LayoutElement）→ 克隆体加 LayoutElement
  - v0.25.51：eH=360 生效（外层容器不再塌缩）✅
  - v0.25.54：**lociH=0 是同一塌缩根因发生在克隆体内部层**（池元素 LocusElement 无 LayoutElement → 内部 ContentSizeFitter 算 0 高）

## 四、已做修复（v0.25.54，待实测验证）

位于 `GenomeEditorBridge.cs` 的 showGenes Prefix 末尾：
1. 探测位点条目高 itemH（取元素 rect 高度 >0.1 的原版值，否则兜底 36）
2. 给全部池元素加 `LayoutElement(preferredHeight=itemH)`
3. `ForceRebuildLayoutImmediate(位点列表容器)`；高度仍 <1 时 `sizeDelta = 位点数 × itemH` 兜底；`Canvas.ForceUpdateCanvases()`
4. 诊断追加 `itemH=` / `lociH2=` 验证

**待验证**：lociH2 是否 >0、位点是否可见。

## 五、待解决问题

1. **位点可见性**：v0.25.54 的 lociH2 实测值。若仍 0：查 `_transform_loci` 下 ScrollRect.content 的 ContentSizeFitter 链与池容器结构（池元素父节点是否参与布局）。
2. **区域重叠**：用户报"遗传学（Genetics）和染色体（Chromosomes）图标在底部重叠"。诊断已含 `chr=/loci=/sel=`（三区域 anchoredPosition.y / rect.height / sizeDelta.y），但实测诊断行太长被 UI 截断未显示——缩短诊断或分两行输出；修复目标=三区域上下排布不冲突。
3. **sW=935**：滚动区域世界坐标仍在底部附近（v0.25.49 已加 resetScroll+归零兜底），确认滚动是否归位。

## 六、模组硬约束（必须遵守）

- 机制 / 名称 / 数值必须出自**原著设定文件原文**；自研内容不进模组
- 加机制前先出「原著原文 vs 模组实现」对照表供确认
- 被用户否决的系统整体删除，不合并 / 不改名 / 不续命
- 版本号按**实际改动幅度**计算，不随意跳版本
- 每次改动：推 GitHub（Ninefish-yj/GeneCultivation）+ 更新 .md + 打包 zip

## 七、开发环境（Codespaces 已配）

- `refs/`：12 个编译依赖 dll（Assembly-CSharp-Publicized / NeoModLoader / UnityEngine 分模块 / 0Harmony / Newtonsoft.Json）已入私有仓库
- csproj 引用已改走 `refs\`，`dotnet build` 0 error（已实测）
- 打包命令（仓库根执行）：
  `zip -rq dist/GeneCultivation_vX.Y.Z.zip . -x ".git/*" -x "GeneCultivation.csproj" -x "GeneTonic_Plan.md" -x "refs/*" -x "bin/*" -x "obj/*" -x "dist/*" -x ".devcontainer/*" -x ".gitignore"`

## 八、接手工作流

1. 读本单 → 读 `GenomeEditorBridge.cs`（showGenes Prefix + 诊断/修复段）→ 读 `GenomeEditorHost.cs`（宿主结构）
2. 按"五、待解决问题"逐项排查（复现路径：游戏 → 单位窗 → 基因页签）
3. 修改 → `dotnet build` 0 error → 打包 zip
4. 推 GitHub + 更新 README 版本记录 + 本单状态 → 交付 zip 链接
