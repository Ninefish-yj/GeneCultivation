# HANDOFF — 基因修炼 v0.26（给新会话，先读这一页就够）

## 0. 一句话现状
v0.26 基因重构（56 平铺 → 35 原素基因 / 组合总线 / 6 档强度 / 图标）已完成；v0.26.6 删除独立「谱系表」并入单位窗基因页签；v0.26.7 重写《超能协定》叙事文案；v0.26.8 去掉"链"概念——承载改原版染色体型别（medium 24 + small 18），35 基因注册进原版基因库。**待实机验证 v0.26.8**。

## 1. 坐标
- 工作副本：`_repo/`（git，`Ninefish-yj/GeneCultivation`，main）
- 编译：`dotnet build _repo/GeneCultivation.csproj -c Debug` → **必须 0 error**（2 条 CS0169/CS0414 是基线遗留）
- 推送：双击 `push.cmd` / `pwsh -File push.ps1`（内含 commit→build→push→被拒自动 rebase；已装 post-commit 钩子）
- 日志：`%USERPROFILE%\AppData\LocalLow\mkarpenko\WorldBox\Player.log`；崩溃报告 `logs\error_*.log`
- 安装位置（本机）：`%LOCALAPPDATA%\OWL_worldboxGameLuncher\gameversion\worldbox-4382996bde78\mods\基因修炼\`

## 2. v0.26 已落地
| 版本 | 内容 |
|---|---|
| 0.26.0 | `ElementDef` 重写为 **35 原素基因**：链A 24 位（22 本质 + 本源 α + 神创封印位）、链B 12 位（机制）；`Group` 0=本质/1=机制；`GetNumber`=链A Period / 链B 24+Period；**不做旧兼容**（旧 gene_* 作废，无迁移）；谱系表删掉旧 8×7，改两链平铺 + 详情 |
| 0.26.1 | `GeneComboBus`：49 主标签→本质、54 副标签→机制（用户定稿表）；`PrototypeDef.EssGeneId/MechGeneId` 只读派生（398 条数据零改动）；实测 398 条→138 组合、0 未映射 |
| 0.26.2 | 机制基因 6 档强度 `EffectValues[6]`（击 6/8/10/12/14/16，其余 5/6.5/8/9.5/11/12.5）+ `GetEffectValueAt`；`GeneExpressionSystem` 按档取值 |
| 0.26.3 | `GeneIconCache`：35 图标（`GameResources/ui/gene_icons/<id>.png`）双策略加载（Resources→文件路径），谱系表格内 + 详情 48×48 |
| 0.26.4 | 修 `StatusResistPatch` 补丁歧义（addStatusEffect 双重重载）→ **引入新 bug** |
| 0.26.5 | 修 0.26.4：Prefix 形参必须与原版 `pID/pOverrideTimer/pColorEffect` 同名；`PatchAll` 加 try/catch 防单补丁拖垮模组 |
| 0.26.6 | **删独立谱系表**（`AbilityCodexPanel` 的 `Tab.AbilityCodex` + 7 个绘制方法 + 3 个本地化键，-246 行，零残留）；35 基因改为并入单位窗基因页签：克隆编辑器下方「原素基因库（35）」三行/基因（图标+`[编号] 名称·链·位点` / 效果+解锁 / 描述） |
| 0.26.7 | 《超能协定》四幕 + 页脚文案重写（去开发口吻；`pact_act_3` 保留「基因链」，cz/en 同步） |
| 0.26.8 | **去"链"概念**：`GenomeLayout` 用原版染色体型别承载（本质→medium 24 位点 / 机制→small 18 位点，位点=Period-1）；`GenomeMigration` v3 按 id 重建布局；`GeneLibraryRegistrar` 把 35 基因注册进 `AssetManager.gene_library`（原版候选列表直接可点选、显示模组图标）；70 个基因本地化键（`<id>_name` / `<id>_desc`）；cz/en 清"基因链"文案（协定叙事保留） |

## 3. 待办 / 待验证
1. **装 v0.26.8 实测**：日志无 `has been disabled` / `IL Compile Error`；单位窗基因页签的染色体应是 **2 条**（中型 24 位点 / 小型 18 位点）；原版候选基因列表最后应出现 **35 个模组基因**（点名 `gene_ess_fire` …），点选可写入位点并显示模组图标；旧档单位打开后基因应自动归位（不需要手动重排）
2. 若图标未加载：按日志改为扫描实际安装路径（当前扫 NML mods 目录 + `<game>/mods` + `persistentDataPath/mods`）
3. 机制 6 档强度是否在战斗中有可感跃升（沉默→突变）
4. `StatusResistPatch` 首次真正生效：境外阶 +2 免疫 / +1 半抗，强度需实测
5. P3 位点表达细化只剩"数值感知"，逻辑已通

## 4. 禁忌（别走回头路）
- 不改 `ExpressionLevel` 枚举（用户定稿：表达层级语义不动）
- 不做旧档基因迁移（用户定稿：不做旧兼容）
- 不动 13 阶 / 控制力 `ds_pact_control` / 力量 P / 失控管线（已锁定）
- 布局相关见 `P3渲染_DeepSeek交接单.md`（预制体实测值在 AGENTS.md §3）
- Harmony 补丁：**必须显式指定重载参数类型 + 形参名与原版一致**，否则整类失败（0.26.4 事故）

## 5. 协作约定
- 用户偏好：**少废话、直接给结论 + diff**；改完必须 build 0 error → README 版本段 + `mod.json` version 同步 → 推送
- 版本号：微版本递增（0.26.x），按实际改动幅度
- 长输出（dump/日志/编译）**落地文件再分片读**，不要整段贴对话
