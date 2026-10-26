# AGENTS.md — GeneCultivation（基因修炼模组）

本文件为仓库级 AI 助手指令（供 Cursor / Cline / Claude Code / 其他读 AGENTS.md 的助手使用）。

## 项目

WorldBox 0.51.4 模组「基因修炼 GeneCultivation」——NML 源码模组（运行时编译 .cs），Harmony 补丁接管原版基因编辑器渲染。
GitHub 仓库：`Ninefish-yj/GeneCultivation`。

## 硬约束（不可违背）

1. 机制/名称/数值必须出自原著设定原文（用户提供的原著文件），自研内容禁止进入模组。
2. 被用户否决的系统整个删除：不合并、不改名、不续命。
3. 加机制前先出「原著原文 vs 模组实现」对照表供确认。
4. 新增 UI 参考同类游戏、符合大众审美；本地化汉化完整；严格代码/面板残留清理审查。

## 开发工作流（每次改动后）

1. 同步推送到 GitHub（main 分支）。
2. 同步更新相关 .md 文档（README、交接文档、开发文档）。
3. 按实际改动幅度计算版本号（mod.json `"version"` + README 当前版本两行同步），不随意跳版本。
4. 编译验证：`cd .tmp-tool-results/gc_compile && dotnet build -c Debug --nologo -v q`，0 error 才算通过。
5. 打包：`zip -rq dist/GeneCultivation_vX.Y.Z.zip GeneCultivation -x "GeneCultivation/.git/*" ...`，覆盖式交付。

## 技术要点（踩坑记录）

- Harmony 挂载：必须 ModClass 显式 `harmony.Patch`；`[HarmonyPatch]` 特性在 PatchAll 会被静默跳过。
- 基因渲染：克隆原版 GeneEditor 到单位窗（A 路：代理基因资产 + 原版渲染，零自绘）；克隆体挂 GeneEditorHost 占位元素（LayoutElement 200/360），容器 ContentSizeFitter + VerticalLayoutGroup。
- 懒渲染：点基因页签才渲染（开窗即克隆激活会原生闪退）。
- 未觉醒单位显示空位点网络（"chromosome_medium" 空骨架兜底）。

## 产物

- `dist/GeneCultivation_vX.Y.Z.zip` — 发布包
- `.github/review-reports/latest-review.md` — DeepSeek 云端审查最新报告（自动）
- `CHANGELOG.md` — 更新日志（自动累积）
