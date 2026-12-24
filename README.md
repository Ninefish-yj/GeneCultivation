# 基因修炼（Gene Cultivation）

> 在这片诸神俯瞰的古老大陆上，血脉深处沉睡着远古的伟力。凡人中有人于命运之日觉醒，掌握各异超能——元素、精神、时空、血肉、机械、命运……超能由血脉亲和决定，随进化而升华，终而登神。

## 模组特色

**13 阶境界修炼体系**：从凡人觉醒 → F/E/D/C/B/A/S 级 → 称号级 → 天灾级 → 使徒级 → 登神级 → 真神级 → 超神级，每阶都有独立战斗倍率和特殊能力（御空飞行、神名加冕、独立种族等）。

**138 个分级基因**：34 种基因 × Ⅰ/Ⅱ/Ⅲ/Ⅳ 四级，编辑器直接选，效果逐级递增。主元素系基因等级越高，全攻击伤害越高；觉醒同系超能 → 加成 ×1.5 双向联动。

**396 种图鉴超能**：按基因亲和度觉醒，终身锁定。元素/兽/肉体/感知/心灵/时空/生命/死亡/命运/机械/概念……12 大系，1~9 阶（F~SSS）。

**战斗演出**：命中特效、地形破坏（火系打出去地面变岩浆）、普攻与超能演出动画、领域展开、登神升华……450 条技巧各有专属自绘像素特效（程序化像素笔触，暖色同系、透明底）；炎龙降·龙口 / 火凤临·凤翼 / 炎龙降·天柱 / 熔骨·横扫 / 召魂 另有手绘旗舰与索引帧书随包（符文点阵署名见下方「第三方资源与署名」）；虚空裂隙灾变保留一套序列帧书（`GameResources/effects/gc_space_tear/`，闭源随包），其余历史手绘帧书已隔离出模组包、不参与实机演出。

**全 136 超能领域（纯领域场）**：136 个超能条目（`sprite_001…sprite_136`，含主超能）各配一个专属 **WorldBox 原版像素画风纯领域场**（384×288 贴地、96×72 逻辑格 ×4px 块、14 色族 A…N 每域 14 色硬边平涂、无半透明 / 无 dither / 无偏蓝，`verification/domain_field/全136域总览.png` 一图看全）：名册 34 条「六阶 Pattern=Field」经 `TechniqueDomainScope` 重审为**真领域 17 / 大范围 AoE 10 / Hex 控制阵 7**，仅 17 条真域技行沿用（`px-tech-<术>`），其余 119 条超能条目为合成领域（`dm_sprite_XXX` / `px-tech-dm_sprite_XXX`）。领域技是**战斗主动释放招式**（玩家技巧栏 / 技巧库可施放；修炼者 NPC 接敌 2~7 格择机释放；无自动开域、无常驻领域态）；展开 1.05s 固定，存续由集中纯逻辑 `DomainSustain` 运行时判定收域（施法者死亡 / 失能 / 脱离领域 / 脱战 / 灵力或维持耗尽 / 被更强压制 / 同施法者覆盖 / 被驱散 / 战场结束）→ `PxDomainFieldFx.Close` 播收域散尽 0.65s → `PxStage` 摘层并同步 `ds_domain=false`；持续时长不固定（随境界 / 门槛 / 品质 / 能量与战斗状态浮动，4.5~60s），不按名义 4.2s 或招式 Duration 定时截断；离线预览保留 4.2s 名义整段循环。

**跨存档圣所**：把神放进圣所，整个世界随你演化，神名永久记录。

## 第三方资源与署名

场域上浮符文的离线二值点阵内嵌于 `Code/Combat/Fx/CombatFxArt.Runes.cs`，由开发侧离线栅格化而成（未抽取轮廓、未重绘、未补造字形；字体本体不随模组分发）。署名与许可如下，完整条款见 [LICENSE](./LICENSE) 第三部分。（原火篇概念字点阵已随六阶纯领域场改 WorldBox 像素画风一并删除，模组不再分发任何字形点阵。）

- **卢恩点阵**（ᚲ ᛋ ᛞ ᚢ ᚨ ᛃ 6 枚）：Elder Futhark 如尼字母（公有领域古文字），字形底本 **Noto Sans Runic**，Copyright 2014 The Noto Project Authors，许可 **SIL OFL 1.1**，https://scripts.sil.org/OFL 。离线采样为二值点阵，不随模组附带字体本体、不内嵌轮廓曲线。
- **pixelfx 像素特效渲染层**（`Code/Combat/Fx/PixelFx/`）：由 **pixelfx**（https://github.com/patch-gg/pixelfx ）的 JavaScript 源码逐函数移植为 C#；**MIT License**，Copyright (c) 2026 Patch、Copyright (c) 2026 Hugo Duprez；其中粒子与火焰配方改编自 **Sprite Fusion**（https://www.spritefusion.com/pixel-art-vfx ），Copyright (c) 2026 Hugo Duprez，MIT License。完整条款见 [LICENSE](./LICENSE) 第四部分。

## 开发者文档

- [文档地图](./docs/文档地图.md)：**先看这份**——全仓库文档的职责、状态与阅读路径；
- [代码地图](./docs/代码地图.md)：完整代码 Wiki（整体架构、模块职责、关键类与函数、依赖关系、构建运行方式）；
- [超能四系统规格存档](docs/超能四系统规格存档.md)：领域 / 终极技 / 铭文环 / 技巧层的参数冻结与下线记录（现行超能数据为空，待新口径重建）；
- [DEVELOPMENT.md](docs/开发运维.md)：开发指南（项目结构、核心模块速查、代码风格、提问模板）；
- [PERF.md](docs/开发运维.md)：性能设计说明（热路径规则、分层调度、缓存与测量）；
- 脚本：[tools/gc.ps1](./tools/gc.ps1)（构建/同步/打包菜单）、[tools/pack.ps1](./tools/pack.ps1)（唯一打包实现，桌面「快捷操作」与 release.sh 都调它）、[tools/push.ps1](./tools/push.ps1)（一键构建并推送）、[release.sh](./release.sh)（发布流程）、[tools/setup-dev.ps1](./tools/setup-dev.ps1)（换机后重建钩子与快捷方式）。

---

## 更新记录

> 只保留 v0.41.0 起的记录。更早的 **426 个版本（v0.11.x ~ v0.39.6）** 已归档到
> [docs/CHANGELOG-archive.md](docs/开发运维.md)（从 git 历史原样摘出，未改写措辞）。

### v1.5.30（2026-12-24）— 450 条技巧伤害/地形/AI 接线修复 + 超能自身施放取消 + 技能栏/技巧库响应式布局

- **超能自身施放不出画面（保留领域 + 450 技巧像素特效）**：`AbilitySystemManager.ReleaseCast` 不再调用 `AbilityCodexShow.Play`，只走结算（OnRelease / Move / state 照旧）；`AbilityCodexShow.cs` 整文件删除（5 项旧图元 Flash/Spark/Ring/Pillar 与像素桥一并摘除）；`TechniqueCaster` 不再回落任何旧程序化图元或超能施放特效——450 条技巧全在 `PxTechniqueTable`（450 条各自独立 fx id），领域技继续走 `PxDomainFieldFx` 常驻领域场。
- **系列归属按 RequireEntryId 带入（去硬编码）**：`TechniqueDef` 新增 `Series` 字段，构造时由 `AbilityResolutionPlan.ResolveSeries(RequireEntryId)` 取对应超能条目的系列；`ToEntry()` 不再硬编码 `AbilitySeries.Element`；`TechniqueCaster` 的 `field.Element` 不再写死 `"fire"`，改为 `AbilityKit.ElementOf(entry.Series)`；`TechniqueFieldSystem` 删掉硬编码 `_element`。审计确认：当前 450 条名册技巧全部挂在火系元素条目（`RequireEntryId` 均指向 `sprite_001…135`，系列均为 `Element` → `fire`），因此旧 `ElementOf(Element)` 实际仍为 fire；但仍把「系列来源」从硬编码改为按条目解析，后续扩展非火系条目即自动生效。
- **地形破坏修复（9 条 EffectKind.Terrain）**：旧 `AbilityKit` 走 `CombatFx.ApplyTerrain(..., 0.6f)`，破坏半径按「境界半径 × 0.6 × 1.5」稀释，与技巧自身 `Radius`（1.9~5.6 格）脱节；新增 `CombatFx.ApplyTerrainAt(pos, radius, tier, element, caster)`，9 条地形技直接按 `plan.TerrainRadius = clamp(row.Radius, 1.2, 7)` 与所属系列元素（火系 → `FireLava`）破坏地形，冷却仍为 8~11s（技能栏/冷却状态照旧），并保留 `TerrainChance = 0.50 + tier*0.04`。
- **伤害/状态/治疗/地形统一进入可测计划**：新增纯逻辑 `AbilityResolutionPlan`（无 UnityEngine / Actor 依赖，`AbilityKit` 与单测共用同一公式）：按 EffectKind 计算实际伤害系数（Damage 1.0 / Dot 0.35 / Terrain 0.4 / Debuff 0.25 / Control·Move 0.2 / Summon 0.6 / Heal 0.8 / Utility 0.4），并解析 Radius（clamp 1.2~7）、Status（`RootedStatusResolver.Derive`）、Duration（clamp 0.5~12）与 Terrain 半径/元素；`AbilityKit.ExecuteDefault` 消费该计划调用 `DSAoEDamageManager` / 状态 / 地形 / 净化，不再让 entry 或目标为空时静默跳过结算公式。450 条单测逐条断言 `HasPayload` 非空（伤害/恢复/状态/地形/净化至少一项）。
- **AI 实战释放 450 条技巧**：新增纯逻辑 `TechniqueCombatRule` + 运行时 `TechniqueCombatCast`，挂在 `CombatBrain` 的领域技释放之后、**领域技独立额度**：`TechniqueDomainCast` 继续只放领域技（17 条名册真领域 + 119 条合成领域）；`TechniqueCombatCast` 从 `TechniqueDb.CollectForActor` 排除领域后，按境界达标 / 冷却已好 / 气血付得起 / 射程内有敌 / 自身治疗不空放（HP<88%）选招，按 0.35s 扫描 + 同单位 1.1s 间隔走 `TechniqueCaster.Cast`（命中后照常走 `AbilityKit` 与 `PxTechniqueFx`）。433 条一般技巧 + 17 条领域技 = 450 条全覆盖；火主（`sprite_136`）持有全部 450 条前置。
- **技能栏避让原版单位面板**：纯布局 `TechniqueUiLayout` 默认停靠面板**右侧、底边对齐**（间距 12×scale，x = 面板右缘 + 间距，y = 面板底边 - 栏高）；右侧放不下（窄屏/手机竖屏）自动切换**面板上方水平居中**（间距 8×scale）；仍放不下则逐级缩槽位 scale（最低 0.35）直到栏 + 库按钮全部落在屏幕安全区且不压面板。库按钮随栏移动（上方模式右侧放不下时换到栏左侧），`InputBlocker.ReportWindowRect` 同步上报栏与库按钮矩形；`CultivationStatusBar` 跟随新栏位。原版面板矩形优先取 `UnitWindowIntegration.TryGetActivePanelRect`（真实 `UnitWindow` RectTransform 转 GUI 坐标）；拿不到则按原版 460×430@1080p 居中贴底 6px 估算（代码已注明依据）。
- **特效图层排序审计（PxRenderLayers 收口）**：地面类 `Field`（领域场）与 `UnitGround`（地面落点/AoE/大范围爆炸）统一走 Ground 槽（`World.world` 真实地图排序层，反编译核实 `MapLayer.create` 复制该层且低于 `Objects`）：Field order 30000..30019（默认 30008）、UnitGround order 30020..30059（默认 30024），均在真实地表之上、单位/树/建筑之下；贴身/命中/斩击/投射物/被动/辉光/顶层保持 Screen 槽（优先 `MapOverlay`，缺失才退化 `EffectsTop`/`Objects`）画在单位之上，Top 仍是 `SpriteRenderer`（IMGUI 永远最上，无需改、已验证）。辉光层恒为底色 order + 1（`LightOrderAfter(_baseOrder)`，同排序层成对不分离）。`CombatFxCore` 层解析改为枚举原版真实 `SortingLayer.layers`（弃用 `NameToID`+`IsValid(0)`，避免缺失层落到默认 layer 0）；Ground 槽只取严格低于 `Objects` 的层，World.world 层不可用时找低于 Objects 的可用层，再不行才退化到 Objects + 负 order（Field -220 / UnitGround -200）。最终层序（含地形/单位/UI 相对关系）见 `docs/代码地图.md`。
- **技巧库响应式布局**：`TechniqueLibraryLayout` 纯逻辑 + `TechniqueLibraryPanel` 接入：宽高按屏幕可用区 clamp（含顶部/底部安全区），字号/行高/标题/关闭按钮/底部 9 槽由同一 scale 联动；可见行数按可用高度动态计算（最多 16 行），滚轮与光标自动翻页共用动态行数并正确夹紧；列宽按优先级分配（名称主列 + 英文副列 + 信息列，窄屏自动切 Compact 隐藏英文并列，编号/名称/信息互不重叠）；标题、关闭按钮、列表、底部 9 槽始终在窗口内，窗口矩形沿用 `InputBlocker.ReportWindowRect`。
- **测试**：新增 `TechniqueCombatResolutionTests`（6 条：450 条非空结算/系列去硬编码/9 条地形专项/伤害公式/AI 选招 433+17=450 与火主前置/旧图元源码摘除）、`TechniqueLayoutTests`（22 条：9 组分辨率技能栏不压面板不越界 + 宽屏右侧底对齐 + 竖屏上方缩 scale + 9 组分辨率技巧库所有矩形在窗口内且不重叠 + 动态行数滚动夹紧 + 窄屏 Compact），并更新 `PixelFxRenderLayerTests` 至 8 条（Field/UnitGround 均在单位之下、命中/主体/顶层在单位之上、Ground 兜底负 order、排序层源码解析门禁）；主工程完整 Rebuild **0 Warning / 0 Error**，全量单测 **668/668 通过**。

### v1.5.29（2026-12-24）— 领域场改在施法者脚下 + 像素呈现语义层统一收口

- **领域场落在脚底**：136 超能纯领域场中心一律取施法者 `current_position` 地面投影（不取胸腹 +0.35、不随跳跃/飞行上浮、不挂目标/落点），逐帧跟随施法者脚底移动；椭圆中心（画布 192,148）经 `PxPlacement` pivot 精确落在脚底锚点，展开/收尾/判定半径贴合不变。
- **语义层表 `PxRenderLayers`**：集中定义 Field / UnitGround / PassiveBack / Passive / Overlay / Main / Top 的排序槽、order 区间、默认 order 与默认锚点；领域场 Field 走地表层（WorldBox 世界地图层，低于 Objects 单位层），其余技巧层保持 MapOverlay 层级不变；`PxDomainFieldFx` / `PxTechniqueFx` / `PxPassiveFx` 全部按语义层选层，不再散写 order 魔法数字（如 8/30/34）。
- 新增 `PxDomainAnchor` 纯逻辑（脚底锚点/跟随位移），补 6 条单测断言锚点（脚底 x/y、飞行/跳跃不上浮、跟随位移）、椭圆中心 pivot 与语义层相对顺序（领域 < 单位 < 被动/地面 < 辅助 < 技巧主体 < 顶层）。
- **旧程序化图元摘除 / 施放统一像素管线**：`AbilityCodexShow` 重写为纯像素桥（不再走 Flash/Spark/Ring/Pillar 旧图元），`TechniqueShow` 整文件删除，`TechniqueCaster` / `TechniqueFieldSystem` 不再回落旧符文图元；136 条超能自身不再单独出施放画面（v1.5.30 起 `AbilityCodexShow` 整文件删除），演出只保留 136 专属领域场 + 450 条技巧像素特效。

### v1.5.28（2026-12-24）— 实机 PxStage 与离线预览渲染管线统一（含 v1.5.27 警告清理）

- **辉光合成统一**：新增纯逻辑 `PxRenderPipeline`，实机改为「底色层（正常 alpha 混合）+ 辉光层（Additive，A=255）」两层渲染，与预览共用 `dest = clamp(c*pa + bg*(1-pa) + light)`；不再把辉光折进透明底 alpha 导致实机偏暗/硬边。
- **EdgeFade 统一**：`PxRenderPipeline.RenderFrame` 固定调用 `EdgeFade(8)`，预览与实机同码；画幅边缘不再出现硬裁切亮边。
- **缩放/锚点/朝向统一**：新增 `PxPlacement` 锁定 32 画布 px = 1 格；实机 sprite pivot 改为 `(Ox/W, 1-Oy/H)`，修正 `Ox≠W/2` 技巧的横向/纵向偏移；领域场按判定半径贴合；新增 `PxWorldComposer` 让预览按世界缩放/锚点/镜像出图并叠 32px 格网与格高剪影，对比用 `--world/--scale/--fit-radius/--anchor/--mirror`。
- **Hue/Alpha 统一**：`PxTint` 移入纯逻辑层，预览与实机共用同一两层色相/透明度应用。
- **领域预览掉色**：`verification/domain_field/build_previews.py` 的 GIF 由 32 色改为 256 色 palette，并重出 001 留温。
- **对照验证**：新增 `verification/render_pipeline/compare.py`，对火龙龙口 / 留温领域场 / 搏回三条样例在相同 t、同一世界取景（640×480）与底图下出预览帧与无头实机帧，逐像素 diff 均为 0，并排图与说明见 `verification/render_pipeline/REPORT.md`；补 12 条组合成/缩放对齐单测。

### v1.5.27（2026-12-24）— 清理 8 条既有编译器警告（仅删纯残留声明，零行为改动）

- 删除未使用声明：`PxFallingLeaves` 的局部 `back`、`PxMuzzlePistol` 的 `_lobes` 字段、`PxShatterDeath.Piece.Born`、`PxSmallExplosion.Ring.X/Y`、`PxSummonRise` 未使用的 `Rock` 内部类、`PxTechFenshiGuijin` 的局部 `seed`、`PxTechHuoyiMo` 的局部 `v`；不改变任何绘制/逻辑。
- 主工程完整 Rebuild **0 warning / 0 error**；全量单测 620/620 通过。

### v1.5.26（2026-12-24）— 地形破坏实机根因修复：对齐原版 `explodeTile` 阈值/真实距离衰减，只按实际变化计数，移除 60s 封格与随机跳过

- **根因 1：`explode_strength` 恒为 0** → 原版 `MapAction.explodeTile` 只在 `tile.Type.strength <= options.explode_strength` 时 `decreaseTile`，而旧代码从未赋值，strength>0 的陆地/山体永远不削，却无条件 `return true` 计入 destroyed 并写入 60s `_recentlyDestroyed`，造成「经常完全不破坏 + 漏块」。现按类型设阈值：`Generic / FireLava / EnergyStorm = 3`（削普通陆地/山体），`DimensionalStrike / DivinePunishment = 4`（可削古代墙，不误伤 strength 10 的光墙）；阈值选择集中在纯逻辑 `TerrainDestructionCore.ExplodeStrengthFor`。
- **根因 2：每格 `pDist=0 / pRadius=1` 恒满衰减 + 逐格 `setDirty`** → 改为按目标格到施放锚点的真实距离/半径调用 `MapAction.explodeTile(tile, dist, radius, centerTile, options)`，衰减与概率交由原版 `1 - pDist/pRadius` 与 `Randy` 判定；`TerraformOptions.explosion_pixel_effect=false` 关掉每格 `explosion_layer.setDirty`，一次施放结束只调用一次 `World.world.resetRedrawTimer()`。
- **根因 3：带建筑直接 `return false` / `damage_buildings` 失效 / 手动多次 `decreaseTile` 破坏过头** → 移除带建筑早退，按原版 `applyTileDamage` 顺序对活建筑调用 `building.getHit(options.damage)`；移除 DimensionalStrike / DivinePunishment 额外的手动 `decreaseTile` 叠挖，每格每次施放只由原版 `explodeTile` 削一层（表层 → 主类型逐层变化），不再一次挖空整块地形；液体仅在 DimensionalStrike 下走 `MapAction.removeLiquid`。
- **根因 4：随机跳过 + 圆心冷却 + 60s 封格** → `CombatFx.ApplyTerrain` 删除 `Random.value < 0.1f` 与 0.6s `TerrainCooldown`；`DSTerrainDestruction` 删除 `_recentlyDestroyed` 60s 封格表和 `new System.Random()`，改为单次施放内 `TerrainTileDedup` 去重 + 纯逻辑确定性 `TileRoll` 抽样（中心必中，边缘按 `ChanceAt` 线性衰减到 `destructionChance`），同一格下一次施放立即可再次生效。
- **只按实际变化计数**：破坏前对 `tile.Type / tile.top_type / tile.building（引用、health、alive、onRemove）` 取快照，只有主类型/表层/建筑真的变化才计入 `destroyed`；只是 `setBurned` / 加热等伴随状态变化不再误计数。
- **形状/中心与特效对齐**：`InShape` 去掉 hash jitter 与 spokes wobble，Circle / Ring / Arc / Line / Spokes 严格按施放锚点浮点中心与真实半径判定（`dist >= radius` 与原版 `explodeTile` 早退口径一致，边界不纳入目标）；`DestroyTerrainMasked` 同步到同一套阈值/真实距离/去重/计数口径。
- **死代码清理**：删除全仓无调用方的 `DSTerrainDestruction.Blast / Furrow / ApplyForceToTile / FinalForce / ForceForTier / ScaleRadius / DestructionScale`，只保留仍被年度 tick 使用的 `CoolOldLava` 与 `RegisterOurLava`；不再保留第二套破坏口径。
- **未改动**：岩浆生成概率与条件（FireLava 5 阶+ 30% lava3、DimensionalStrike 40%、DivinePunishment 55%、EnergyStorm 30%）、`LavaHelper.addLava/coolDownLava/removeLava` 链路与 `CoolOldLava` 冷却年限均保持原样。
- **测试**：新增 `Code/Combat/TerrainDestructionCore.cs` 纯逻辑（无 UnityEngine 依赖，已链接进测试工程）与 `tests/Combat/TerrainDestructionCoreTests.cs` 13 Fact（阈值选择与默认 0 对比、Circle/Ring/Arc/Line/Spokes 无 jitter 形状、浮点中心不取整、中心必中/边缘衰减与确定性抽样、地图裁剪、单次施放去重不封格、`Changed` 只认主类型/表层/建筑真实变化）；主工程 build 0 error（8 条既有警告），全量测试 620/620 通过。

### v1.5.25（2026-12-24）— 超能品质×综合天赋决定境界上限；单位面板「境界」行悬浮提示窗；个人级提示不再全局播报；136 超能领域 / 纪元主宰同批收口

- **品质×综合天赋境界上限**：新增纯逻辑 `Code/Realm/RealmTalentLimit.cs`（`TalentCapBreakdown` / `Evaluate` / `EvaluateCap`）：`可突破最高境界 = Clamp(6 + 综合分, 6, 13)`。综合分 = 超能品质档（F=0、E=1、D=2、C=3、B=4、A=5、S=6、SS=7、SSS=8、九律=9、主宰=10；主超能取持久化品质，普通超能按身份条目链顶派生）+ 悟性（原版智力 ≥8 +1 / ≥14 +2 / ≥20 +3）+ 本源基因（Group 0 基因数 ≥4 +1 / ≥7 +2 / ≥10 +3 / ≥15 +4）+ 感悟（深度觉醒经验 ≥20000 +1 / ≥80000 +2 / ≥300000 +3）+ 基因共鸣 `ds_trait_gene_resonance` +2（觉醒之心是所有觉醒者底子不加分）。F 级满天赋可到 13 阶、SSS 及以上天然 13 阶、任何品质保底 6 阶（保证 136 超能都能开到领域）。
- **突破拦截**：`BreakthroughResult` 独立为纯枚举并新增 `Fail_TalentCap`，同时把原 `Fail_AscensionLocked` 细分为 `Fail_Faith`（信仰不足）/ `Fail_Godhood`（成神条件未满足）/ `Fail_TierSlot`（名额已满）；`RealmJudge.EvaluateBreakthrough` 统一判定并把个人受限原因登记到 `RealmUnitFeedback`；普通突破（`CanBreakthrough` → `DoBreakthrough`）、年度自动突破（`AnnualTickManager.TryBreakthrough` 先查上限再允许深层觉醒回落）与深度觉醒路径（`DoEnlightenmentBreakthrough`）均拦截天赋上限，不能绕行。
- **单位面板「境界」行悬浮提示窗**：不新增面板行（保持原行与顺序不变）；鼠标悬停「境界」行（移动端点按切换固定/收起）弹出 IMGUI 独立浮窗，跟随光标/贴行侧边并做屏幕四边避让，不占焦点、不阻塞原面板输入、关闭单位面板即消失。内容分三段卡片：① 当前境界与可突破最高境界；② 综合天赋分项（品质档/悟性/本源基因/感悟/天赋特质各 +分 + 综合分换算）；③ 当前限制与下一阶缺口（`Fail_TalentCap`、信仰不足、成神条件、名额已满、能量不足等个人门槛）、个人提示（挑战主宰失败·虚弱期）与觉醒标记（天赋异禀·觉醒之心 / 基因共鸣）。标签列固定对齐、数值列自动换行、宽度自适应并设上限（320~480×缩放）、字号/行距随缩放联动；数据由纯逻辑 `Code/Realm/RealmTalentHint.cs`（`RealmHintModel`：标题 + 段落 + 标签/数值行）生成，`Code/UI/UnitRealmHintOverlay.cs` 只负责渲染与上报 `InputBlocker.ReportWindowRect`；布局避让纯函数 `Code/UI/UnitHintLayout.cs`。
- **个人提示降级，世界级播报保留**：`ExileChallenger` 挑战主宰失败/进入虚弱期不再 `DSNotificationManager.NotifyMajor`，改为写入日志 + 单位面板「状态」行（`judge_challenge_failed_title`）+ 境界悬浮提示个人提示；`DemoteActor` 阶位回退由全局 `NotifyInfo` 降为日志；新纪元开启、主宰更替/陨落、真神/超神降世等世界级 `NotifyMajor` 保留。
- **领域维持品质取值修复**：`AbilitySystemManager.InitDomainSustain` 不再只读 `AbilityCodexIdentity.GetQuality`（普通超能为 null 导致品质档恒 0）；改走 `AbilityCodexIdentity.Get(caster)` 身份条目 + `AbilityCodexDb.ByChain` + `AbilityQuality.GradeOf(entry, chain, stored)`（与面板/天赋上限同口径），由纯函数 `RealmTalentLimit.ResolveQualityGrade` 收口。
- **纪元主宰特质接线（同批确认）**：`ds_era_dominator_trait` 注册 + 攻防/速度加成生效口径、年度补位与死亡清理链路保持；个人失败提示已按上条移除全局播报。
- **本地化**：新增 49 个 key（`breakthrough_fail_*` 17 个 + `unit_realm_hint_*` 32 个）；按口径只补齐核心三语言 **cz（简中）/ ch（繁中）/ en（英文）**，de/es/fr/ja/ko/ru 本轮不新增 key（`UILocalization.Get` 懒加载 `Locales/en.json` 做英文回落），旧文案未改动。
- **测试**：新增 `tests/Realm/RealmTalentLimitTests.cs` 24 Fact（品质档/各维阈值/保底 6/F 满天赋 13/SSS+ 13/上限夹取/品质解析/受限原因登记与面板优先级/失败 key 唯一性/提示模型三段与各行/布局四边避让与宽度夹取/源码守卫：ExileChallenger 无全局播报、不新增天赋上限行、InitDomainSustain 品质取值、两条突破路径均拦上限、三语言 key 齐备）。主工程 build 0 error；`dotnet test` 全量 607/607 通过。

### v1.5.24（2026-12-24）— 全 136 超能领域（17 真域技 + 119 合成领域）；领域技改战斗主动释放；DomainSustain 运行时收域不固定时长；超神纪元主宰链路

- **34 条重审**：`TechniqueDomainScope` 硬条件（Kind=Field / Pattern=Field / 六阶 / Duration>0）+ 10 条 AoE 语义剔除表；裁定真领域 17 / 大范围 AoE 10 / Hex 控制阵 7；16 条被剔除的六阶行回落为一次性 `px-tech-*` 特效（`PxTechTianfen` 重写为一次性 `IPxEffect`，其余 15 条从 HEAD 还原）。
- **全 136 超能领域**：`AbilityDomainRegistry`（136 条纯数据：条目 / 编号 / 领域中英文名 / 技 id / fx id / 门槛 / FromRoster / 色族 / Rim / Motif / Weather / GroundStyle / Emblem / 图标 / 语义）+ `AbilityDomainDefs.BuildSyntheticDefs()`（119 条 `dm_sprite_XXX` 合成 TechniqueDef，仅入 `TechniqueDb._byId`，`All` 仍 450）+ 119 个 `PxDomainSpriteXXX : PxTechDomainField` 薄类（384×288、4.2s 名义、Seed=200+3·num、PeakGlow、SkyClip=14）；14 色族 A…N 全用到、同族 `(Rim,Motif,Weather,Ground,Emblem)` 组合唯一；全部 136 域离线渲染 `empty_frames=[]`、`edge_frames=[]`。
- **领域技 = 战斗释放**：删除 `TechniqueDomainAuto` 及 `CastMode.AutoDomain`；`TechniqueDomainRule` 重写为纯规则（`ResolveSpec` 自身条目优先，`CanCastDomain` 要求存活 / 门槛 / 冷却 / 无同域在场 / 敌距 2~7）；新增 `TechniqueDomainCast`（0.4s 扫描 + `CombatBrain.Tick` 挂接，NPC 接敌择机释放）；玩家技巧栏不再剔除域技，技巧库 F / 回车施放；`PxTechniqueFx.Show` 域技前置走 `PxDomainFieldFx.BeginCast`（`Held` 常驻层，`lifeOverride=0`）；`ds_domain` 仅域场在场期间 `true`。
- **运行时收域 `DomainSustain`**：集中纯逻辑枚举 10 种收域原因 + 优先级（死亡 > 失能 > 驱散 > 覆盖 > 压制 > 离场 > 战场结束 > 维持耗尽 > 脱战）；维持预算 `InitialBudgetSeconds` = clamp(10×(1+0.18·(境界-6))×(1+0.08·(门槛-6))×(1+0.05·品质)×(0.60+0.55·能量比), 4.5, 60)，战斗 / 脱战消耗 1.15 / 0.85 每秒、灵力见底 ×1.8，域场每秒扣 2 灵力；`AbilitySystemManager` 走 `StepDomainSustain`，域场不扣 `Remaining` 不走 `OnExpire`；任一条件成立 → `PxDomainFieldFx.Close` 播 0.65s 收域 → PxStage 摘层 → 同步 `ds_domain=false`；`AddField` 处理同施法者覆盖（旧层静默移除）与更强压制（旧域播收域动画）；新增 `DispelDomains` / `HasAnyDomainField`。
- **超神纪元主宰**：`Code/Realm/EraDominatorCore.cs` 纯决策层（首任选最强 / 夺权 / 失败虚弱 / 年度 3 次独立额度）+ `RealmJudge.Era` 链路（`HandleOvergodBirth` 触发 + 年度 `EnsureInauguralDominator` 兜底；`OnDominatorDeath` 摘 trait + status；`ResetEras` 同步）；`TraitManager.RegisterStatusTrait` 补 `ERA_DOMINATOR_TRAIT` 分支（`multiplier_damage=0.20`、`multiplier_speed=0.10` 原版倍率通道），防御 +20% 由 `EraDominatorCombatPatch` 在 `Actor.getHit` Prefix 承伤 ×0.80；`tests/Realm/EraDominatorTests.cs` 11 Fact。
- **预览**：`verification/domain_field/` 重出全部 136 域的 板图（4×4 抽帧）/ 单程 GIF（4.2s 名义）/ 静帧（f75）/ 逐帧统计，另有 `全136域总览.png`（8×17）、`全136域总览_九律.png`（3×3）与 4 张分族拼板（`全136域总览_001-036.png` 等）。
- **测试**：`TechniqueDomainRuleTests`（新增 11 Fact：裁定 / 136 注册表 / ResolveSpec / CanCastDomain / 预算非固定 / 收域各路径 / 单次触发 / 覆盖压制优先级 / 模拟帧数 A<B、C<A、D<C）；`PixelFxDomainFieldTests` 扩到 136 域（Held 6/11.5/23/61s 仍显示、不自动收）；`TechniqueDbRosterTests` 改严格 17 条口径；`PixelFxTechExtraTests` 纳检 385 行；`EraDominatorTests`（新增 11 Fact）。主工程 build 0 error；`dotnet test` 全量 583/583 通过。

### v1.5.23（2026-12-24）— 六阶纯领域场铺满全部 34 条域技；自动开域规则泛化到 26 个超能；清理古字形点阵

- **纯领域场（WorldBox 像素画风）**：九律 9 条之外，其余 **25 条域技**（17 个条目：轮焰·环内转 / 尽燃·燃身火柱·一怒成灰 / 炉鸣·断力 / 炉倾·泻釜 / 天炉降世·扣界·封路 / 火凤临·封柱 / 天炽·热涡 / 龙怒·封锋 / 炎龙降·天柱·锁穹 / 劫灰·飘灰·叠场·裂网 / 劫焰·环火 / 劫炎临世·三环·天炉 / 焚界·火界·封界 / 炎皇·万火俯首 / 万炎·归雨 / 终炎·尽路·火尽 / 焚世·劫余焦土）逐条做主题化领域场：盘沿风格（焰舌 / 凤羽 / 斜切 / 骨脊 / 火浪 / 莲瓣 / 星芒 / 灰堆 / 金芒 / 钟纹 / 轮齿 / 三重环 / 厚火环 / 方墙 / 八柱 / 裂网）、环带阵纹（回纹 / 骨阵 / 星阵 / 莲阵 / 鳞阵 / 羽阵 / 涡阵 / 金轮 / 灰丘 / 火符 / 炉穹 / 柱门 / 王座 / 归墟等 22 种）、盘内气象（余烬 / 追逐亮弧 / 向心 / 斜风 / 熔脉 / 火浪 / 心灯 / 天火 / 灰落 / 伏火 / 火柱 / 顶闪 / 声波 / 轮转 / 倾泻 / 凤羽 / 热涡 / 四柱 / 八柱 / 光雨 / 弯弧），主色分 A 橙红 / B 深红 / C 金白 / D 灰烬 / E 炉铁 / F 焦土灰 / H 象牙白七族；留温样板保持逐像素不变。所有 34 域共用 `PxTechDomainField` 基类（最近邻 4×、满幅领域圈 ≥90%、展开 1.05s → 存续 2.5s → 收域 0.65s 共 4.2s 30fps），`IPxPersistentEffect` 常驻、`DiskRadiusPx=174` 对齐判定半径，接入 `PxTechniqueTable` / `PxEffects` / `PxDomainFieldFx` 自动开域常驻层。
- **自动开域规则泛化**：`TechniqueDomainRule` 删除九律硬编码 `LawEntries`——名册里所有 `IsDomain` 行（34 条 / 26 个超能）全部成为自动开域域技；多域技条目（7 个：037/045/122/123/125/131/134，共 15 行）按名册顺序取首条为主域（7 条），其余 8 条保留为手动技巧；主超能 `sprite_136` 涵盖下位身份，6 阶起解析到 `tq_liuwen`；域技门槛为各自 `RequireRealmTier`（6~9），门槛以下不开域；一单位同时只开一域。
- **清理古字形点阵**：删除旧字形点阵实现与其测试/生成脚本、旧单文件域盘实现、旧域阵编排，以及 `domain_motto` / `domain_open_*` 产物；`CombatFxArt` 只保留卢恩点阵（公有领域古文字）；文案/文档中相关表述统一改为「符文 / 概念字」口径，全仓已无残留。
- **预览与文档**：`verification/domain_field/` 重出 34 域的 板图（4×4 抽帧）/ GIF（4.2s 单程循环）/ 静帧 / 逐帧统计，另有 `全34域总览.png`（6×6）与 `全34域总览_九律.png`（3×3）；设计文档改写为 `全超能领域场设计.md`（含 34 域矩阵）。
- **测试**：`PixelFxDomainFieldTests` 13 条遍历全部 34 个 fx id；`TechniqueDomainAutoTests` 42 条（34 行预期表、多域技首条主域、下位身份、主超能、门槛以下不开、非域身份不开）；`PixelFxTech37Tests` 追加 25 个新域薄类自检；`PixelFxTechExtraTests` 跳过六阶域技改查 369 行；`dotnet test` 全量 600/600 通过；离线渲染 34 域 ×126 帧 `empty_frames=[]`、`edge_frames=[]`。

### v1.5.22（2026-12-23）— 450 条技巧特效全部为各自专属自绘像素特效；35 条旧图元技巧恢复并重做；UI 字号适配补完与告警加固

- **技巧特效体系**：450 条技巧（九律 56 条 + 扩展 394 条）每条对应自己的 `PxTech*.cs` 自绘像素特效（小画幅、暖橙暗红同系整阶跳变、透明底无黑底、无蓝像素，遮住名字看板可辨语义）；下线实验性的混合帧书管线（`PxTechMixed`/`PxMixedTable` 与 `base_*`/`kf_*` 帧书已清），保留手写旗舰与索引帧书（炎龙降·龙口、火凤临·凤翼、炎龙降·天柱、熔骨·横扫、召魂）及旧图元库。
- **35 条旧图元技巧恢复 + 重做**：此前随旧图元清理下线、误从名册移除的 35 条技巧全部恢复（名册 415 → 450）——炽蟒、火蛇、龙鳞、龙怒、龙息、龙吟、蟒吞、炎蟒 8 族 28 条，加初炎·快矢、炭爆·踩裂、熔滴·弹灼、焰翅·驰掠、养火环、炎龙降·锁穹、狱火·压气 7 条；逐条重做为实心像素焰笔触（去棋盘 dither 网点、矢量细线环与白色尖角星爆），首尾空帧、蓝像素、峰值/色彩/帧间差硬性自检全部通过。
- **UI 与交互**：`Code/UI` 字号与行高适配补完（统一走 `UiFontScale`，去除双重缩放与写死字号）；超能树右上角徽记改为超能专属图标；技能栏 / 技能库 / 修为条等自建 IMGUI 浮层补上 `InputBlocker.ReportWindowRect` 鼠标穿透拦截。
- **告警与稳定性**：`Safe` 异常节流日志补累计计数与熔断到期自恢复；资源/帧书/图标缺失改为一次性 Warning（带路径与字节数）；`PxFrameBook` 按需加载 + LRU 9MB 预算 + 并发锁。
- **性能**：`PxPainter` 增加空底/全覆盖快路径与扫描线 `BlendSpan`；重做 35 条整段均值 0.35–3.38ms（60fps 预算占比 ≤20.3%），九律代表 0.08–0.51ms。
- **旧条收尾**：旧 450 条全量复核 `--bg none` 全绿——首尾空帧（连续空帧 <3）450 条全达标（基线 70 条 lzr≥3 全部清零）、中位覆盖密度 ≥0.012 全部达标（基线 20 条 <0.012 已抬升，最低 0.0124）、蓝像素 0、内部空洞 0、色阶 ≥4、帧数与画幅未变；另修 4 条小瑕疵（蟒吞·张口 / 炽蟒·扎裂 / 龙吟·唤音 / 龙鳞·鳞扑），3 条时长与 `tech_roster` 对齐（引燃 1.6s / 焚风刃 1.0s / 熔骨横扫 1.2s）。
- **测试**：`dotnet test` 477/477 通过（含 `UiInputBlockerGuardTests` 源码守卫：`Code/UI` 下所有 `OnGUI` 浮层必须调用 `InputBlocker.ReportWindowRect`）；450 条反射逐条解析到专属 `PxTech*`（无 fallback / 无 Mixed）；`GameResources/fx` 合计 5.60MB（预算 10MB）。

### v1.5.21（2026-12-19）— 火系扩充至 135 条：品质按「超能潜力上限」分布成 F 最多→九律最少递减金字塔

- **品质口径**：品质=超能潜力上限——非九律条目按 `GradeOfTier(ChainId 链顶阶位)` 派生（上限 1→F … 上限 9→SSS）；链内 Tier 连续，允许不从 Tier1 起步（如 {3,4,5}→B）。九律 9 条保持独立单条目链（`fire_law_01`..`fire_law_09`）并显式 `Potential="九律"`。UI 单字段「品质：X」。
- **金字塔分布（135 条）**：F=18、E=17、D=16、C=15、B=14、A=13、S=12、SS=11、SSS=10、九律=9（严格递减；共 50 条传承链 + 9 条九律单链 = 59 链）。
- **新增 90 条（sprite_046~135）**：F 17 条 {1} 单链（灶火/烛泪/炭星/火镰/松明/纸烬/灯花/暖炉/火折/香头/炉渣/火绒/薪屑/烟煤/焦痕/星火/热灰）；E 7 条 {1,2}+{2}；D 4 条 {1,2,3}+{3}；C 2 条 {1..4}+{2,3,4}；B {1..5}+{3,4,5}+{5}；A {1..6}+{6}；S {3..7}；SS {6,7,8}；SSS {1..9}+{9}。每条全字段（图元/状态合法、数值随阶位成长）、评语古雅且 135 条互不重复、`SourceEssence` 全部映射 `gene_ess_fire_1..6`。
- **数据拆分**：新增品质拆分的 partial 文件 `AbilityCodexData.Element.{F,E,D,CB,ASSS}.cs` 控制单文件行数；`_expectedEntryCount` 45→135。
- **口径约束**：全部新条目按「图鉴超能」口径书写（能力本质/被动显化，不写成招式技能，不接技巧/招式系统）。
- **测试**：`AbilityQualityTests` 增加各链链顶→品质派生、非 1 起链品质、59 链不串链、分布严格递减 18..9；`FireSourceChapterTests` 覆盖 135 条编号连续 001~135、链内 Tier 连续、图元/状态/数值合法、全字段与 135 条评语唯一。

### v1.5.20（2026-12-19）— 品质单轴阶梯 F→九律 + 九律九条独立皆九律 + 补齐 A/S/SS 三条链（火系 45 条）

- **品质阶梯扩为 10 档**：`1=F、2=E、3=D、4=C、5=B、6=A、7=S、8=SS、9=SSS、10=九律`；「九律」是 SSS 之上的最高品质档，专属于九律 9 条超能。显示统一「品质：X」单字段（去掉「品级」字样与链名/字母两层），图鉴详情与超能树详情同步。
- **九律 9 条各自独立**：`fire_nine_laws` 拆为 `fire_law_01`..`fire_law_09` 9 条互不相通的单条目链，`NextInChain`/`GetEvolveTarget`/`TryEvolve` 对九律条目无后继（互不进化），各自当前 Tier 1~9 保持当前强度；全部显式 `Potential="九律"`，品质显示「品质：九律」。其余链仍按「链顶→品质」派生。
- **新增三条高品质火系链（21 条，sprite_025~045）**：`fire_blaze` 炽焰（Tier1~6：豆焰/游焰/叠焰/旋焰/炽幕/炽焰冠 → A）、`fire_pyre` 焚轮（Tier1~7：火种/燃点/回燃/焰轮/焚圈/轮焰/尽燃 → S）、`fire_crucible` 天炉（Tier1~8：炉星/炉壁/炉喉/炉潮/炉心/炉鸣/炉倾/天炉降世 → SS）；全字段填写、评语古雅且全火系 45 条唯一、`SourceEssence` 映射 `gene_ess_fire_1..6`（含新增 fire_5/fire_6）。
- **稀有度/成长**：九律最稀有（权重 0.003，低于 SSS 的 0.005），F 最常见 1；`GrowthFactor` 九律=1.55 最高，进化成功率加成/门槛减免按品质档位生效。
- **品质分布**（火系 45 条）：九律 9、SSS 0（档位保留给未来 Tier9 链顶）、SS 8、S 7、A 6、B 5、C 4、D 3、E 2、F 1。
- **本地化**：9 语言新增 `proto_quality_10`（九律 / Ninefold Laws / Neunfache Gesetze / Neuf Lois / Nueve Leyes / 구율 / Девять Законов 等），`proto_tier_1..9` 继续承载 F~SSS。
- 测试：`AbilityQualityTests` 10 档映射/九律独立单链/八链链顶/分布严格金字塔/稀有度反序/成长单调/旧链回落/无「品级」字样；`FireSourceChapterTests` 45 条编号连续、阶位连续、图元/状态合法性、全字段与评语唯一。

### v1.5.19（2026-12-19）— 新增火系四条传承链（残烬 / 燧火 / 熔流 / 炎狱）补齐低~中潜力档

- **残烬 `fire_ash`**（Tier1 单条，潜力 F）：sprite_012 残烬（余温/灼痕）。
- **燧火 `fire_flint`**（Tier1~3，潜力 D）：sprite_013 燧石、sprite_014 引薪、sprite_015 燎薪（引燃/火花）。
- **熔流 `fire_molten`**（Tier1~4，潜力 C）：sprite_016 熔滴、sprite_017 流火、sprite_018 熔河、sprite_019 销骨熔流（灼烧/穿甲）。
- **炎狱 `fire_hell`**（Tier1~5，潜力 B）：sprite_020 狱火、sprite_021 枷焰、sprite_022 炎牢、sprite_023 狱门、sprite_024 炎狱降临（爆发/压制）。
- 全 13 条全字段填写、评语古雅且全火系 24 条唯一；`SourceEssence` 逐个登记到 `gene_ess_fire_1..6`；`ChainDisplayName` 新增四链名（不含「火」前缀）；`_expectedEntryCount` 24；图鉴/超能树按链条目正常显示。

### v1.5.18（2026-12-19）— 传承链展示名去前缀

- `AbilityQuality.ChainDisplayName`：`fire_nine_laws` → 「九律」（原「火·九律」），`fire_lampwick` → 「灯芯」（原「火·灯芯」）；未知链回落逻辑不变（`legacy_<Series>` → 「系别·通用」，其余回落 ChainId 本身）。系别已由图鉴/超能树的 Series 单独展示，链名不再重复系别前缀。
- 图鉴详情、超能树详情随该函数自动生效；单测断言链名等于「九律」「灯芯」且不含「火」，并保留未知链回落断言。

### v1.5.17（2026-12-19）— 超能传承链 ChainId 多链支持 + 新增火系第二链「火·灯芯」

- **数据模型**：`AbilityCodexEntry` 新增 `ChainId`（构造参数可选，留空回退 `legacy_<Series>` 兼容老数据）；火之九律 9 条显式标 `fire_nine_laws`；`AbilityCodexDb` 新增 `ByChain(chainId)` 索引。
- **逻辑改按链维度**：`AbilityCodexEvolution.GetEvolveTarget` / `TryEvolve`、`AbilityQuality.CeilingTier` / `GradeOf` / `RemainingSteps` / `IsPotentialRealized`、`AbilityCodexAffinity` 稀有度全部改按 `ChainId`（Series 只作系别展示/觉醒分类）；新增纯逻辑 `AbilityQuality.NextInChain(entry, chain)` 让进化查找可单测。防环、断链、单条目回落保持。
- **新增火系第二传承链 `fire_lampwick`（火·灯芯）**：低上限短链 2 条——`sprite_010 灯芯`（Tier1，E 级）与 `sprite_011 长明`（Tier2，E 级、潜力已兑现），全字段填写（Art 用已登记 `HandRuneGlow/HandEmber/HandEmbersFloat`），评语古雅判词且与九律 9 条不重复；本源基因映射 `gene_ess_fire_1/fire_2`。整链潜力 E 级与九律 SSS 形成潜力分化，验证多链并行不串链、不串潜力。
- **展示**：图鉴/超能树详情显示「系别 · 传承链名（如 火·九律）· 阶位 · 潜力品质」，列表标题按当前链名标注；编号兼容 `sprite_010+`（`NumberOf` 取 `sprite_` 后三位）；图鉴顶部计数改为按实际登记条目数显示。
- **结算不变**：`AbilityKit.DamageOf` 与 `SuperpowerPact.GetQualityMultiplier` 仍按当前 `Tier`。
- **测试**：`AbilityQualityTests` 新增两链不串链、链顶 9 vs 2 与 SSS vs E、旧链回退与显式链不互通、链名等 3 条；`FireSourceChapterTests` 适配 11 条并新增灯芯链全字段自检；tests 389 全绿。
- **文档**：docs/代码地图「超能口径」新增传承链说明与扩展指南（新增超能先定链、同链 Tier 连续、链顶决定潜力品质）。

### v1.5.16（2026-12-19）— 超能品质系统重构：当前阶位与潜力品质两轴分离 + 每律评语

- **潜力品质纯逻辑 `Code/Realm/AbilityCodex/AbilityQuality.cs`**（无 UnityEngine，可单测）：`GradeOfTier` 1→F、2→E、3→D、4→C、5→B、6→A、7→S、8→SS、9→SSS；`CeilingTier` 沿同 Series 的 Tier+1 链找最高可达阶位（visited 防环，无后继则=自身 Tier）；`GradeOf` 优先显式 `Potential` 覆写否则按链顶派生；`RemainingSteps`、`GrowthFactor`（F=.85→SSS=1.45）、`EvolutionChanceBonus`（每级 +6%）、`GateDiscountFactor`（每级 -4%，下限 50%）。
- **火之九律口径**：整条链顶到涅槃(Tier9)，9 条潜力均为 SSS；图鉴/超能树展示「当前阶位 · 潜力品质」，如引火=「1阶 · 潜力 SSS」、涅槃=「9阶 · 潜力 SSS（潜力已兑现）」。`AbilityCodexEvolution.TierName` 改为复用 `AbilityQuality.QualityName`；`QualityNameOf` 经 `proto_tier_1..9` 本地化键取名（9 语言已有译文，代码现真正引用）。
- **功能联动**：① 觉醒/定相 `AbilityCodexAffinity.RarityWeight` 改按潜力品质反向加权（F=1 最常见 → SSS=0.005 最稀有）；② 进化 `TryEvolve` 不可越过链顶，成功率 × `EvolutionChanceMul`、门槛 × `GateDiscountFactor`；③ 当前强度仍严格按当前 `Tier` 结算（`AbilityKit.DamageOf` 72+Tier×34，`SuperpowerPact.GetQualityMultiplier` = Clamp(Tier)），潜力只影响成长斜率与进化，不再与当前强度等价。
- **每律评语 `Appraisal`**：新增字段（构造参数可选、空则回落不显示）；火之九律 9 条各配一句古雅简练的潜力判词（约 20~45 字，各不相同、不重复机制说明），图鉴详情与超能树以「评语：—— 「……」」斜体引文样式展示。
- 扩展指南同步口径：新增超能条目时评语按潜力品质写。
- 新增 `tests/AbilityQualityTests.cs` 10 条：映射、全链链顶、断链、单条目、防环、覆写、权重反序、成长/进化单调、本地化键、九律评语齐全且唯一；tests 385 全绿。

### v1.5.15（2026-12-19）— 全模组 UI 字号缩放统一 + 手机端自动大字号

- **唯一字号真源**：全部 `fontSize` 硬编码改为走 `GeneCultivationConfig.ScaleFont` / `DSGUIStylePool`（基准字号 `<12` 自动抬到 12，再乘 `UiFontScale`，上限 `MaxFontScale=2.0`）。覆盖 技能栏 TechniqueBar、天赋树 AbilityTreeWindow（含样式按缩放变化重建）、维度领域 DimensionRealmWindow（CosmosTheme/FlowUI）、契约图鉴 PactCodexWindow、能量条 AbilityEnergyBarRegistry 等，消灭绕过缩放的字号写法。
- **缓存按系数失效**：`DSGUIStylePool` 记录当前字号系数，`UiFontScale` 变化时只清空一次 `Label/Button/Box` 缓存并重建；`SuppressFontScale` 切换同步失效。保留 v1.5.11 的 GUIStyle 缓存/预取策略，不每帧刷新。TechniqueBar 改用 `LabelExact` 避免「屏幕比例 × UiFontScale」二次缩放。
- **布局随字号缩放**：行高、按钮高、标题行等改用 `DSGUIStylePool.LineH/BtnHeight`、`UIScale.Px/RowH` 或按字号测量取 `Max`，不再写死像素。
- **手机自动默认字号**（`Code/UI/UiFontAutoScale.cs`，纯逻辑+单测）：PC 保持 1.0；移动端按屏幕短边与 DPI 推导——短边 ≥1080 或 DPI ≥400 → 1.35；短边 ≥720 或 DPI ≥300 → 1.25；其余移动端 1.15；未知 1.25。启动时 `ApplyStartupConfig` 的 E 段把默认值写回 `UiFontScale`；用户在配置里手动调过（`PlayerPrefs gc_ui_font_manual`）则永不覆盖。
- **回调恢复**：补回 v1.5.14 打包时被误删的 `UiFontScaleCallBack`（同时写入手动标记）。
- 新增单测 5 条（`tests/Core/UiFontAutoScaleTests.cs`）：设备推导、手动不覆盖、缩放取整与下限、手机/PC 行与块拟合、行高下限。

### v1.5.14（2026-12-19）— 配置项精简与组合联动：53 项 → 36 项（功能不减）

- **世界节奏档位 `GameplayPreset`**（TEXT，默认 2；0=关闭 / 1=悠闲 / 2=标准 / 3=浩劫 / 4=自定义）：一项替 9 项，一键联动 自动修炼、自动觉醒、自动突破、兽类觉醒、灾难系统、虚空裂隙、境界事件、难度系数 `DifficultyScale`、觉醒人口上限 `MaxAwakenedRatio`。
  - 0 关闭：上述自动/事件全关，难度 0.5、觉醒上限 1%；1 悠闲：自动修炼/觉醒/兽类觉醒/境界事件开，自动突破与灾难/裂隙关，难度 0.75、上限 6%；2 标准（默认）：全开，难度 1.0、上限 10%；3 浩劫：全开，难度 1.5、上限 25%。
  - 4 自定义：不再查表，沿用旧配置里的细项键（没有旧键则保持标准档组合）。
- **自动收藏最低境界 `AutoFavoriteMinTier`**（TEXT，默认 10；0=关，8~13=达到该境界及以上自动收藏）：一项替 6 项 `AutoFavoriteTier8..13`（旧默认 10~13 开 → 阈值 10）。
- **调试模式总开关 `EnableDebugTools`**（默认关）：一项替 5 项 `EnableVerboseLog / EnablePerfProbe / ShowPerfPanel / StrictExceptionLog / EnableGeneEditorDebug`；关闭时子项一律不生效（保留子项意向，重开恢复），子项改在调试面板「调试工具」页签内逐项开关。
- **删除死配置** `MagicCircleStrength`（全库零读取方，已下线；字段保留仅为旧文件反序列化兼容）。
- **旧键兼容迁移**（`DSConfigManager.ApplyStartupConfig`，启动时自动运行）：旧文件的 9 项节奏开关按组合表精确匹配映射到 0~3 档；组合不在表内则落到 4=自定义并原样保留旧值；`AutoFavoriteTier8..13` 取最低为 true 的境界，全 false 映射 0=关；任一调试子项为 true 则打开总开关并恢复对应子项意向；迁移结果写回新键，旧键不再影响行为。
- 保留全部玩法平衡开关（`EnableXxx`、信仰六档、`UiFontScale`、`CultivationRateMultiplier`、`MortalAwakenChance`、`TurbulenceDecayRate` 等）；`EnableTechniqueDemo` 作为面向玩家的演武按钮独立保留，未并入调试总开关。
- 9 语言文案同步：新增 3 个条目文案，清理 21 个已合并/删除旧 Id 的配置文案键。

### v1.5.13（2026-12-19）— 异常处理规范化：静默吞错改为可见、可限流

- 全仓约 1255 处 catch 统一走现有安全边界 `Code.Core.Safe.Report(tag, e)`（按 tag 限流 + 5 秒 200 次熔断）：320 处空 catch / 只 return 的静默 catch 不再吞错，保留原返回值语义；单行 `catch { DSDebug.Warning(...) }` 样板批量收拢为 `Safe.Run(tag, () => ...)`（241 处）或 `Safe.Report`，其余带恢复逻辑的 catch 保留原逻辑、仅把日志换成 `Safe.Report`。日志 tag 按模块名（AnnualTick / CombatFx / GeneReg / 各文件名模块）。
- 基础设施与纯逻辑层有意保留原样：`Safe.cs`、`DSDebug.cs`、`BootTrace.cs`（日志自身递归保护）、`GenomeCodec.cs`（存档解码容错边界）、`PxEffect.cs`（测试链接的纯逻辑反射兜底）；`GeneRegulationCore.cs` 等纯逻辑类保持零 try/catch，异常直接冒泡给单测。
- 新增配置开关 `StrictExceptionLog`（严格异常日志，默认关）：开启后 `Safe.Report` 会把 tag + 异常类型/消息 + 首帧堆栈即时写入 `GeneCultivation/breadcrumb.txt`（复用 DSDebug 面包屑环形缓冲与落盘封装）；9 语言文案同步。
- 新增 4 条 Safe 单元测试（吞错上报、泛型回退、严格日志面包屑、按 tag 计数）。

### v1.5.12（2026-12-19）— B 级·调控者：第 5 阶起真实改写基因组（基因调控）

- 新增「基因调控」系统（`Code/Realm/Genome/GeneRegulationCore.cs` 纯逻辑 + `GeneRegulationSystem.cs` 宿主接线）：入道且达第 5 阶（调控者）解锁。
- 突破瞬间一次成型：已解锁但未入位的基因挂入标准位点（跳过虚空/扩增位）、站错位点的基因归位到规范位点、全基因组表达层级保底抬到高表达(3)（6 阶起为过表达(4)）、本命基因等阶 +1（如 火Ⅰ→火Ⅱ），随后再推进一格。
- 6 阶及以上每次突破再推进一格；每年修炼另按年度掌控度产出累积调控进度（约 2.5 年一格，境界越高越快，与基因填点同基准），满一格自动推进：本命基因优先 → 表达层级低者优先 → 位点序。表达 +1 直到突变(5)，满 5 后基因等阶 +1（Ⅰ→Ⅵ）。
- 每次改写同步写回染色体位点与旧表达键、把已解锁列表里的旧基因替换成新等阶基因，并即刻重算基因效果/连锁/年度属性。
- 调试面板单位页新增「GeneReg」状态行与「基因调控 推一格」「调控进度 蓄满1格」按钮；先「觉醒」再「强制突破」到 5 阶即可实机验证一次成型。
- 新增 9 语言通知 `notify_gene_regulation`；「全解锁基因」可从调试面板直接给测试单位备好基因组。

### v1.5.11（2026-12-19）— 技巧栏只在操控单位时显示；手机闪退加固

- 技巧栏改为只在「操控单位」（原版附身/操控模式 `ControllableUnit`）时于屏幕底部出现；普通点选单位打开的单位窗口不再显示技巧栏。
- 移除「技巧栏跟在单位窗口内」配置项与单位窗口定位补丁（`UnitWindowAnchor`，不再挂钩 `UnitWindow.showStatsRows`），打开单位面板不再触发模组额外逻辑。
- 手机端闪退加固：GUIStyle 改为按用途缓存（原先 OnGUI 每帧新建约 20 个 GUIStyle，持有原生资源，移动端持续制造原生垃圾）；槽位图元改为在 Update 刷新时预取，OnGUI 不再刷新/碰资源接口。

### v1.5.10（2026-12-19）— 闪退止血：移动端像素层压力回收与取证

- 舞台预算收回 24 层（1.5.9 抬到 48 会翻倍贴图/每帧上传量，手机端按 OOM 口径收回）；技巧主演出仍可挤掉被动层。
- 被动常驻层并发封顶 8 层（4 条常驻途径），混战不再让几十个单位同时挂常驻贴图。
- 起点坐标/缩放非有限值直接丢弃；breadcrumb 的 frame 行追加 `px/pk/ev/dr`（在册/峰值/挤占/丢弃）便于闪退后定位。

### v1.5.9（2026-12-18）— 像素层复核：时钟/预算/锚点三处纠正

- 动画推进不再另行封顶 0.05s：与寿命共用同一时钟按全量 dt 细分推进，修复高速档/掉帧下动画比寿命慢数倍、演到一半被拆层的"残缺"。
- 像素舞台满员时，技巧主演出层（34/30/8）可挤掉最早的被动常驻/命中反馈层，不再出现技巧只起一部分层的残缺；预算 24→48。
- 自身向/场域技巧的落点中心本来就是施法者脚下，不再误扣 0.35 格（此前整盘沉降约 11px）。

### v1.5.8（2026-12-18）— 像素层改 alpha 混合，与预览口径一致

- 像素特效贴图改用 Sprite 默认材质（alpha 混合），不再用加色材质：Composite 出的直通 RGBA 里炭黑焦土、轮廓、暗部都是不透明暗色，加色会把它们整块吞掉只剩亮芯，看着就是"残缺"，也与预览 GIF 的 alpha 叠加口径对不上。
- 新增对照板 verification/assets/tech56_gauge/blend_fix_proof.png：同一帧贴到地面底上，加色 vs alpha 混合观感对比。

### v1.5.7（2026-12-17）— 特效纹理正立 + 地面线钉在脚下

- 像素特效纹理上传按行翻正：帧缓冲自顶向下、Texture2D 像素索引自下而上，此前整层图元在游戏里上下镜像，域技地面盘因此看着浮在单位头顶。
- 地面类图元支点改为 1 - Oy/H：画布地面线（meta.Oy 行）钉在施法者或落点的脚下，不再以图元中心对齐。
- 技巧锚点统一给脚下地面点，手上层保留手部位置；天空类特效仍按中心对齐。
- 新增对照板 verification/assets/tech56_gauge/pivot_fix_proof.png：同一帧在 v1.5.4 / v1.5.6 / v1.5.7 三个口径下的实机观感对比。

### v1.5.6（2026-12-17）— 九域域技字形点阵（v1.5.7 已撤）+ 预览实机口径对齐

- 九域技环带 18 字位曾接真字形点阵：按椭圆弧长等分为 18 字位，整段绕盘走一圈，近侧亮、远侧暗（v1.5.7 已随纯领域场改 WorldBox 像素画风整体撤除，环带改 12 个粗颗粒像素图腾）
- 盘内两句 4 字箴言（共 8 字）曾悬空游移：起始角错开、轨道三档、升空错层，近大远小并带柔光（同上已撤除）
- 字形字表、点阵数据、生成脚本与字表单测均已随点阵文件一并删除，公开仓不再含任何字形点阵资源
- 预览合集页加「实机口径」开关：32px=1 格网格 + 1 格高单位剪影 + 地面基线 + 锚点十字 + 格数/order 标注，56 条各出一张对照帧
- 预览口径写进页面与报告：32px=1 格、WorldTilesOf、贴地 pivot (0.5, Oy/H)、锚点口径、order 34/30/8、zoom 观感
- 九域 GIF、对照板与合集页重渲；`verification/tech37/REPORT_ALL56.md` 增补第九节

### v1.5.5（2026-12-17）— 特效落地对齐 + 锚点收口

- 像素特效贴地对齐：地面类图元改用底面支点（画布地面线 meta.Oy 对齐锚点），不再以图元中心贴锚点，整片特效不再浮到单位头顶。
- 技巧锚点统一给「脚下地面点」：自施/落点/铺场扣掉结算中心那 0.35 格抬升，手上层保留手部位置。
- 舞台上「贴地/居中」口径改为按特效自带背景判定，未显式指定的调用方（战斗、被动光效）行为不变。

### v1.5.4（2026-12-17）— 技巧栏移进单位窗口

- 技巧栏改画在点单位弹出的单位窗口里：窗口移动它跟着走，窗口关闭它就消失，不再常驻屏幕底部压住战场
- 栏宽按窗口宽度自动收缩（最小 55%），窄屏也放得下 9 格，右侧「库」按钮一并跟随
- 窗口太矮（不足栏高约三倍）时，栏贴到窗口下沿外侧，避免压住属性行
- 新增配置项「技巧栏跟在单位窗口内」：关闭后回到原先的屏幕底部常驻浮栏，供不适应窗口内摆放时切回

### v1.5.3（2026-12-17）— 演武按钮挪到左上角与独立开关

- 「演武」按钮从屏幕底部居中挪到左上角，不再压住战场中心；位置固定，不随技巧栏出现与消失跳动
- 新增配置项「演武按钮」：关闭后左上角按钮隐藏、F8 不响应，施放与演武已开的一次演示会当场收场，正常技巧不受影响
- 演武按钮与技巧栏开关互相独立：关掉技巧栏仍保留左上角演武按钮，关掉演武仍保留技巧栏

### v1.5.2（2026-12-17）— 手机与触屏可点入口

**演武按钮**
- 底部新增「演武」按钮：点按等同 F8，选中任意存活单位即可开演，不必入修行；演武进行中按钮显示「停止」
- 技巧栏显示时，「演武」按钮与「库」按钮挪到栏的右侧；未选到可上栏单位时只留底部中央的「演武」

**技巧库**
- 技巧栏右侧新增「库」按钮，触屏没有 R 键也能打开技巧库
- 技巧库右上角新增「×」关闭按钮
- 技巧库底部新增 1~9 槽位按钮：点选一条技巧后再点槽位即完成绑定，等同按数字键
- 技巧库打开时技巧栏暂时收起，避免误点施放

### v1.5.1（2026-12-17）— 招式动作层与演武测试

**招式动作层**
- 近战六条（燎刃、熔骨穿、熔骨横扫、心焰、压薪、拨灰）出手带本体动作：回拉蓄力、前探出手、顿住、收步归位；横扫类前探 0.50 格，爆发类 0.36 格
- 位移三条（退火、灰步、逆风）落位后带闪身步：位移成功朝挪动方向窜 0.42 格再回位，未挪动则朝目标反方向后撤半步
- 技巧命中挂受击姿态：轻颤、后仰、击飞按伤害占比与境界差判定，仅技巧结算窗口内生效，不影响其他范围伤害
- 修正受击姿态方向反了的问题（原先受害者被拉向攻击者），并改为增量叠加写法，与出手动作、击退冲量互不覆盖

**演武测试**
- 选中任意存活单位按 F8 开始演武：依次演示 9 条近战与身法招式动作，不校验境界、途径、冷却与代价，不结算伤害；再按 F8 或 9 招演完自动结束
- 附近 4.5 格内没有其他单位时，自动在身旁生成一个人类木桩；生成的木桩演武结束后保留
- 演武进行时顶部通知逐条报出招名与受击档位（轻颤、后仰、击飞、身法）

### v1.5.0（2026-12-17）— 火律五十六技巧与开域演出

**技巧名册**
- 技巧从 8 条扩至 56 条，九律分布 9/7/8/6/6/6/5/5/4
- 新增 8 条六阶域技：留温、续薪、焦风、熔窟、原火、心炉、不熄、归位（焚天沿用天焚），九律各有一条开域入口（六阶开域：`TechniqueCaster.FieldRealmGate = 6`，六阶 = A 级/灵域境 `ds_tier_06_domain`）
- 新增中途技：火种、温养、压薪、抽薪、风引、逆风、淬骨、铁水、播火、烧荒、心焰、焚念、日灼、云焚、埋灰、拨灰、灰生、焚身、添薪、守薪、风口、风裂、销骨、延烧、野火、血沸、平心、拾烬
- 名册拆成九律行表，值域与状态全部收在既有枚举与白名单内

**技巧栏**
- 技巧栏实机挂载：选中已入修行的单位，底部出现 9 格招式槽，按 1~9 释放
- 新增技巧库：按 R 打开该律全部技巧，点选一条再按 1~9 绑定槽位
- 六阶域技不占栏（`TechniqueRow.IsDomain` 剔除），仅在技巧库可查；六阶起留场开域（九域 2.5~4.0 秒），五阶以下只作落点。**六阶自动开域已接通**：`TechniqueDomainAuto` 挂 `AbilitySystemManager.Tick` 每拍驱动，境界 ≥ 6 且持火之九律身份（`sprite_001…009`）自动开对应域（`TechniqueCaster.CastAutoDomain` 走完整开域领域场/首跳/留场管线，仅跳过 30s 冷却与气血代价，场域到期仍合格即续开，常驻）；已有同域不叠开；死亡/失去身份/降到六阶以下即收域；开/收域同步 `CultivationData.IsDomainActive`（`ds_domain` 状态位）。开域视觉为脚下「纯领域场」常驻层（384×288 贴地领域场，WorldBox 原版像素画风：96×72 逻辑像素格 ×4px 块、14 色同系硬边平涂；`PxDomainFieldFx` 挂 `PxStage`，`PxTechDomainField` 按「展开 → 存续呼吸循环 → 收域」走），领域状态维持期间一直在场，随收域一起散尽。另在技巧库高亮域技按 F/回车可手动开域一次（`TechniqueCaster.Cast`，校验境界/前置途径/冷却/代价）
- 平心补净化结算：Utility 型先解削弱、减速，再补自愈

**技巧特效**
- 56 条技巧全部配自绘像素特效，一条技巧一条主层表，按类型与形态落点
- 新增火律专用画笔：阵风、熔渣、血焰、灰烬、野火
- 九域开域演出：俯视焦土盘、边界符环与外圈追逐亮弧

**口径**
- 归位维持自愈与免伤壳，不另做死亡复活；真复活仍由余烬不熄与涅槃被动承担

### v1.4.0（2026-12-12）— 火本源论篇章与火之九律落地

**新篇章**
- 新增《火本源论篇章》：本源非元素、承用与代价、火之三性、火之九律、境界与显化门槛、血脉与定相
- 超能体系改按本源分篇重建，元素系先落火之九律，一阶一律，构成一条完整承用链
- 九律依次为引火、薪火、焚风、熔骨、燎原、心火、焚天、余烬不熄、涅槃

**机制**
- 引火在命中处留余温，余温未散时再点直接复燃爆开
- 薪火以自身体温为薪，在脚下铺定点火场持续灼烧，人走火不灭
- 焚风推出灼热气浪，附加点燃与破力，并把人推开
- 熔骨以极窄一线打出高穿伤害，贯入处破防
- 燎原铺大范围火场，落地留焦土，收尾回卷一次
- 心火以寿数换增益，期间每次出手附带点燃
- 焚天自上而下全域灼落，落地成焦土并击退
- 余烬不熄受致命一击时折灰，一次性免死并收回部分气血
- 涅槃以寿数换全场灼烧与自身复原

**亲和与定相**
- 九律显式绑定火系本源基因，按阶位逐级加深，不再走旧编号错位映射
- 有火基因只提高被火本源挑中的概率，不等于必然觉醒火律；当前在册只有火之九律，其余本源篇章待补

**演出**
- 新增超能演出层：按条目 Pattern 分派五类形态（爆发、一线、场域、气浪、加持），全部由现役程序化图元拼装，不引入外部帧书
- 爆发：外焰放大淡出、白热芯、错位火花；范围五格以上补地环与三道自上而下的火柱
- 一线：沿施法者到落点每格六点密铺，中段夹白热点，落点补白热
- 场域：双层地环、中心引燃、余烬上浮（薪火铺在施法者脚下，燎原铺在落点）
- 气浪：快速扩开的扁环与中心尘点
- 加持：双层符环随行、心口三层白热、六点余烬上浮
- 演出在释放结算前触发，受屏幕裁剪、粒子预算与高速档丢弃约束，图元缺失时静默跳过

**演出时长**
- 五类形态整体拉长，单次施法不再一瞬即收：爆发主焰约一点二秒、尾焰至一点四秒，一线光带零点四到零点八秒且越近落点越晚灭，场域地环一点八到二点九秒，气浪约一秒，加持随行环二点二到三点八秒
- 淡出曲线改为前四成驻留再衰退，不再一出现就在灭；火柱下落速度略收，砸下的过程看得清
- 地环与心口三层补低频脉动，持久段不呆板

**普通攻击命中**
- 平A 命中在接触点出极短火花：白点、星芒、两点溅射；只对已绑定图鉴身份的修炼者生效，同一单位四分之一秒内只出一次，避免混战满屏闪与高速档爆量
- 抽出 FxScale 与 TierTint 两个共用件，平A 与超能不再各抄一份尺寸换算与配色

**旧招式编排下线**
- 旧通用动作编排四十九条整层下线：招式注册表、编排导演、打击图元分派、浮空倒地擒拿连段、招式姿态位移、威胁挑招与 AI 选招链路一并摘除
- 配套摘除连段伤害加成、格挡反弹、普攻接招钩子与相关静态字典清理；保留施法节奏调度、受击顿挫、走位环绕、格挡反击与仇恨站位底座
- 单位战斗回退原版普攻，成型招式待技巧层定型后重建，旧编排已归档私有仓留作重建参考

**旧程序化图元下线**
- 旧程序化图元死层整层下线：几何人形原型、帧序列类型与九种帧书、原子光体积、三段 Shift 环、星座与心跳环序列共五个分片归档私有仓，公开仓移除
- 图元路由表只保留现役九律命中项与兜底符环，摘除无命中键与已死帧序列门面方法
- 启动烘焙清单收窄到现役图元，未被演出命中的命中形状、字形与私有辅助函数一并摘除，不再白占加载烘焙与内存
- 图集分页打包、像素着色、噪声与线段距离等共享底座保留，供后续元素系重建复用

**超能定位订正与主动施放层下线**
- 超能是修炼途径，不是可施放技能：觉醒后决定血脉倾向与被动特质，本身不主动出手、不占技能栏、不按招式扣代价
- 下线超能快捷栏整层：九槽位、数字键释放、绑定面板与图元图标一并摘除
- 下线招式壳包装：把超能条目包成可施放动作的中间层移除，施放出口改为直接吃图鉴条目
- 下线怒气满自动放超能：怒气只作蓄势值累积与封顶，不再触发施放
- 下线外部模组技能注入：把超能塞进第三方魔法面板当技能的桥接与面板检测一并摘除
- 图鉴面板仍可查看途径条目，不再提供施放；怒气条保留显示，消费方待招式层
- 领域场域推进与命中、受击被动钩子保留；结算底座、演出层与蓄力调度保留，供招式层接入
- 上述下线源码归档私有仓留作重建参考，公开仓整层移除

**途经被动化（九律）**
- 九律由主动施放改为途径被动：只在承用者命中与受击两个口子上显化，不占技能栏
- 引火命中点燃并留余温，八秒内再命中同一目标复燃爆开，是全篇唯一无冷却被动
- 薪火命中在脚下铺三秒火场持续灼烧，每次显化自扣百分之二气血
- 焚风命中掀起一格半气浪，点燃、削弱并推开半步
- 熔骨命中在贯入处留熔痕，破防三秒，自扣百分之一气血
- 燎原命中在目标脚下留焦土并铺四秒火场
- 心火每次出手带火，按年折算为每次百分之一点五气血
- 焚天命中落下二格半天火，焦土、点燃并推开一格半，自扣百分之二气血
- 余烬不熄受致命一击折灰免死，回四分之一气血，四十五秒一次
- 涅槃受致命一击回到完整，自身五格内全场灼烧，一百二十秒一次
- 被动伤害只取原主动的一至四成并带冷却，避免每次普攻炸一片；场域推进与到期回卷保留
- 失律、烬期与被动专属演出尚未接入，见 docs 火之九律途径被动表

**招式层（技巧）**
- 招式与超能分离：超能是修炼途径，招式是以途径为前置、可主动施放的成型手段
- 新增招式数据层，每条招式记前置途径、境界门槛、类型、代价、冷却与演出形态
- 火源一篇先落四条样板：燎刃、流矢、灼环、灰步
- 燎刃为近战，前置引火，一阶可用，刃上带火并点燃
- 流矢为远程，前置引火，二阶可用，一道窄火线
- 灼环为场域，前置薪火，三阶可用，以体温为代价在脚下铺环
- 灰步为身法，前置焚风，四阶可用，移位并在落脚处留灼痕
- 招式施放不复制第二套结算：折成一次性目录条目复用既有演出与结算管线，先演出后结算
- 新增技能栏：九槽位、数字键与点按释放、右键清除绑定、冷却遮罩与境界不足灰显
- 技能栏只列招式，不列超能；未持途径的单位不显示技能栏
- 途径被动、结算底座与演出层保持不变，招式只作接入方

**招式演出**
- 招式走专属演出编排，按类型分派近战、远程、场域、身法、加持、召唤、咒缚、卜算八型，不再直接套用途径的五类通用形态
- 每招固定四拍：起手聚气、释放主形态、命中定帧、余韵留残痕
- 起手用收拢式聚气，把光点从四周压向手部，出手前先有蓄势
- 近战为刀弧扫过加定向拖影，命中处炸开并留地面刮痕
- 远程为三层光带叠出厚度，白芯最细、外焰最宽，落点爆开并上浮余烬
- 场域为双层地环加四向低火柱，环上四点余烬标出范围边界
- 身法为起点灰环、移位残影、落点扬尘与燃痕
- 命中定帧按招式阶位分档：定格、慢放与暗角聚焦同源，阶位越高压得越实，但有上限
- 新增一次性暗角脉冲接口，亮起驻留后自动退回，避免压暗残留
- 演出基元抽成共用件，途径演出与招式演出不再各写一份

**技能栏画法**
- 栏体改为与其余面板同一套绘制：投影、外发光、深底、内亮描边四层叠出浮起感
- 槽位底色与描边取主题色，悬停转亮、按下转暖，境界不足转灰并标所需阶位
- 冷却自下而上退去，中心显示剩余整秒
- 悬停提示改为浮层，显示招式名、类型、代价、冷却与未达条件

**超能树右栏**
- 右栏顶部新增承用状态条，四行气血与三类代价，与 HUD 同一份取数与画法
- 未入修行的单位不显示，右栏只留菜单与在册系
- 菜单撤掉与路径视图完全重复的聚焦当前按钮，收为路径视图、全图视图、重置视图三项
- 系列列表只列在册系，未成篇的系不占位
- 全图视图的条目改网格排布：圆点带下方居中标签，列距按标签宽给足
- 同时只展开一个系，两组网格不会叠在一起
- 枝杈连线改贝塞尔弧线：条目枝朝所在侧外鼓，根系枝左右交替长短不一，不再是硬直直线
- 十二系不再等分圆周，枝长与角度各带确定性偏移，条目隔行错半列并带轻微抖动，不再像表格

**场域是地面状态层**
- 场域做四件事：铺地点火、进场冲击、场内续伤续火、离开不灭火
- 持续来自地面本身（原版火系统接管），不靠每帧发伤害数字
- 占用分开计：进场只算一次，之后按 0.5 秒节拍续
- 五阶以下只有落点，环推出去就散；六阶起才铺场域
- 门槛写在施放器，低阶招式填了时长也只当落点打
- 环径对齐判定半径，视觉略小于判定

**承用状态条**
- 技能栏上方新增承用状态条，四行：气血、体温、血肉、心神
- 气血按血量分三档变色，低于三成转红
- 体温、血肉、心神取代价账本的债务快照，按档位压缩量程：浅伤占前四成五，深伤二成八，反噬一成七，封顶段一成
- 债务条上标三道刻度，越线即跨档并触发对应反噬；数值保留两位小数
- 债务快照按当前时刻推算衰减，只读不写回，界面刷新不影响机制
- 状态条与技能栏共用同一套布局常量，缩放与居中对齐不会错位
- 未入修行的单位不显示状态条

**验收**
- 新增九律数据自检用例：编号连续、阶位唯一、基因归属、状态 id 合法、字段完整
- 主工程 0 warning / 0 error，测试 97 绿

### v1.3.2（2026-12-11）— 终极演出时长舒展与境界档位称谓订正

**演出时长**
- 十二终极技演出本体整体拉长约四分之一，起手、中段动作与收尾余韵按同一节奏舒展；高速帧节奏、铭文环与普通招式粒子时长不变
- 时长倍率收敛到驱动层单一系数，各演出相位与粒子尾段随演出时间自动跟随，无需逐招调整

**口径订正**
- 订正境界档位称谓注释：十三阶为超神级，十一阶登神级、十二阶真神级；最高成长档原注释误写的登神改为超神

**离线预览器**
- 终极舞台重播周期与实码时长倍率保持一致

### v1.3.1（2026-12-10）— 灾变裂隙帧书演出接回随包

**灾变裂隙演出**
- 虚空裂隙接回 gc_space_tear 序列帧书：破开展开、最大张开帧常驻定格、收拢淡出三段式，帧书随包置于 GameResources/effects/gc_space_tear/
- 重建裂隙帧书加载库与 FxBridge 开闭委托；裂隙生成挂破开段与定格帧，消散先摘定格帧再播收拢段淡出
- 移除包外 HandDrawn 样例目录，帧书仅保留 GameResources 一份；订正 LICENSE 与 README 演出口径

### v1.3.0（2026-12-10）— 终极五档阶梯成长与普通演出瘦身收口

**终极技成长**
- 十二终极技机制随境界五档阶梯成长：半径、倍率、减益时长、自愈与采样段数按档位递增，登神档半径覆盖世界对角；结算链传入档位，解除原 7 格半径封顶，补档位映射与递增用例
- 终极演出体量随境界五档放大：统一档位倍率表，十二招移除各自硬编码的高境界三元判断，档位与机制层对齐
- 7 个失链终极技专属特效接回招式内联分支；摘除零调用终极门面与死辅助方法；下线不可达的圣光审判及其死特效与无身份死兜底分支

**演出瘦身**
- 除领域展开主视觉、铭文环与终极演出外，普通技能与氛围演出整体下线：施法条目与技巧演出、蓄力光球、普通出招、手感反馈与受击演出、招式导演与世界事件触发点、氛围粒子轨迹与系别风格主体文件；伤害、姿势、召唤、地形改造、位移与记账机制保留
- 突破登神演出与龙蛇虚影下线，突破机制数值与登神判定保留
- 清理非领域非终极的死代码特效子系统：天体光环、法相虚影、宇宙领域虚影、物理力场，摘除调度 Tick、清场与调试面板计数行及对应测试
- 摘除灾变裂隙、维度撕裂句柄与震屏爆发演出；裂隙地形、伤害、湍流、屏障机制与输入门控保留
- 摘除换位、腾空、元素追踪、震屏等普通演出参数与触发；换位结算、腾空位移、元素判定与地形改造机制保留
- 下线被动自动填海造陆，地形抬升仅留技能与事件落点显化；下线单位常驻地面光环；收口招式层漏网法阵（域阵分支、落点地面环、高阶莲环印记）
- 摘除已下线演出对应的死配置面板条目与九语言文案（震屏、闪屏、星轨、领域星云、法相、特效分级）；死配置回调删除，门控字段仅作存档兼容保留
- 清理机制文件残留的未用特效命名空间引用；摘除零读取标签到招式死映射表、零调用死方法、常驻浮光空配置开关与常驻光环死代码接线及计数指标

**机制与修复**
- 顿帧定格收敛到重击与高阶招式，造陆落点改为瞬时冲击环；摘除地形破坏落点贴地冲击环
- 输入屏蔽去除 Harmony 特性与手工路由双挂载，保留显式自检
- 订正繁中称号永珍为萬象，对齐简中口径
- 补全德、西、法、俄短词与标签译文第一批

**离线预览器**
- 补境界五档切换：下拉联动结算半径、倍率、时长、段数与演出缩放，登神档显示世界对角全图，地面范围提示圈随档放大
- 全量活链路特效入预览器，新增总览目录与终极原语反馈常驻样板；终极技并入三栏版式与右侧机制规格面板，补英文标识与核对后的机制文本
- 十二终极技按实码逐像素烘焙并入舞台：兽形扑杀、心智深渊、空间撕裂、生灵绽放、血海、概念归零、渡亡、元素灾变、天命裁决、机械洪流、神识、时停；补齐图元并回填贴图数、排序层、峰值部件与世界占位
- 领域法阵贴地压扁与落地、悬浮两遍分层；普攻视图接入斩击、链击、波纹骨架；巨灵预览补单位受特效影响光环层；其余视图接入单位参照帧与窄屏适配
- 新增贯穿光束原语：施法者到目标的三层光束本体与源点光点

**工程与合规**
- 移除规格表里帧书死参数与悬空映射
- 第三方字体位图署名补列；脱敏本机路径与提交身份，脚本路径改环境变量或相对定位；订正帧书归档口径与 LICENSE 闭源清单
- CI 工作流暂不纳入（凭据缺 workflow scope，本地保留待恢复）

### v1.2.0（2026-12-06）— 领域归位、双层字环与特效分层收官

**领域展开**
- 领域判定回归修炼主道路：只认境界（6 阶起）与当前域状态，撤掉条目自声明、段位大成门票与形态启发式；同一单位同时只维持一片域
- 域成为状态：持续 6 秒起、每阶加 1.2 秒、上限 18 秒；半径每阶加 10%、上限 1.8 倍，开域时统一生效
- 领域挂载改判域状态，字环按字距自适应尺寸；长领域不丢环，跟随型领域在新锚点重写
- 特效分层归位：技巧层信封脱离 1188，领域层接管法阵与 1188 图元；AI 领域与召唤招式、编排层印记下线

**铭文法阵**
- 双层字环接入领域：外环汉字概念字、内环卢恩，按条目名解析 396 条铭文表，解析失败不产出
- 条目名沿决策链路透传到法阵门面，命中铭文后挂双层字环
- 实机铭文离线点阵图集落地：1333 个汉字概念字与 27 卢恩共 1360 张 64px 透明位图，按码点命名（该图集已随字形点阵撤除）

**技巧与受击**
- 技巧层特效全量分化，立体原语补齐透视盘片、定向光照、接触阴影与纵深分层
- 受击反馈收敛：去掉白闪与顿帧，只留火花与挤压倾侧
- 束缚状态换自研魂链图元，按系别派生，九语言文案改中性表述
- 流派结构归并技巧槽，删 Schools 死数据；技巧、境界、调试面板适配并拦截穿透
- 无身份单位全禁模组招式，决策、可用性与施法三道纵深校验

**演出**
- 突破演出整链下线，升格仪式与突破机制保持不变
- 巨灵虚影样板定稿为原型纯程序化几何人形：三波环阵、编织构形、并拢捧护手型

**预览器与工具**
- 预览器收口为两个舞台参照加三层预览，删去五个废弃视图
- 领域层补双层字环渲染，按实机布局器复刻半径比、起角、旋向与 5.5 秒重写节奏；缺字以缺省占位符兜底，不留空档
- 技巧层加节奏包络对照，默认关闭，可逐条目对比起手压、释放过冲与命中回落
- 打包剔除空目录，发行包不再出现空文件夹
- 文档收口：78 份散落文档合并为 12 份主文档，删去 4 份子目录说明，全仓引用改指

**修复**
- 句柄代际防串：束缚与灾变裂隙换绑不再串特效

### v1.1.0（2026-12-01）— 技巧流派分化、条目招式普及与特效规格精修

**超能体系**
- 396 条图鉴超能扩展为多流派多技能体系：每条按 3 流派 × 3 技能分化为 3564 个技能变体，变体注册表聚合 12 系 484 槽
- 新增技巧层作为超能使用方式的平行分类：槽位结构、注册表与 12 系数据落盘，归属持久化与亲和绑定，施法解析逐字段回退到特效门面
- 变体解析器接入施法与特效门面，按技巧子集派生情境标志；超能机制类按一超能一文件拆分并重命名为语义化类名
- 四条持续场超能补全周期 tick 承接

**战斗机制**
- 超能受击方反应钩子：谁打中我正交于我打中谁，反弹、偏转、致命豁免等受击行为落地，带递归深度守卫防乒乓死循环，高速模拟下也生效
- 能量护盾条目按设定落地反弹风味，纯减伤、纯免疫条目保持原生护盾不臆造

**条目招式演出**
- 蓄力生命周期接线：蓄力开始、释放、取消钩子与待施放登记，高倍速、低档位、自面增益跳过蓄力；蓄力光球短段演出按重量分级
- 出手残像普及：挥砍、投射物、波状招式起手带残像，位移路径留涂抹与落点残影，寿命与透明度随境界分级
- 破空风线普及：出手补沿施法者到目标的短寿命风线，线长线厚按境界分级；独立挥砍破空线门面接入近战分支
- 挤压拉伸兜底：姿态层起手同帧转发命中包络，按击飞、踉跄、慌乱分级振幅
- 多段连招链：攻击类招式按境界追加后续特效 cue，段数节奏分级，脱战校验回收
- 环境残留按境界四档分级：寿命、半径、尺寸、粒子数随境界缩放，补全焦土与霜域空壳
- 线条点序列抽取为纯几何结构，光束、锁链、剑弧连线几何统一由路径提供
- 相位事件订阅底座：进入、命中、残留、大招进场、收尾五相位分桶广播，不可变事件快照，逐订阅方异常隔离

**弹道与受击**
- 曲线弹道补水平弯刀转向：积分器按弯曲度接管路径方向，龄期包络与转角限幅，判空兜底
- 自研战斗状态挂附着图标：管理器唯一入口复核后接线，注册表图标解析、烘焙图元兜底，无图不画
- 受击反馈去法阵化：挨打瞬间的贴地符文环改为瞬时冲击环与径向碎屑，保留顶光高光与领域、施法法阵
- 投射物在途段接入拖尾，修复超射、拖尾层级与过曝
- 十二个终极技补专属机制，不再共用单体重击；程序化烘焙特效共 132 张贴图

**规格与性能**
- 1188 段特效规格密度回灌：A 类时序、寿命、尺寸对齐，B 类震屏三段分级、领域静音与规模档位收敛，生成物由管线重生成
- 实例状态缓存隔离与清场补漏：修复常驻光环池句柄悬挂泄漏，换绑清场回收地形运行期表与像素缓存，世界重开不滞留
- 持续氛围光环收敛，特效集中给技能与突破演出；下线单位浮光膜与零引用死演出

**界面与交互**
- 超能树触屏双指捏合缩放、单指拖拽平移，两个滚动视图接入触摸滚动；修复点一下就关窗与缩放锚点失效
- 突破阶位上限配置滑块，正规与顿悟两条突破路径统一拦截
- 单位窗补信徒虔诚档位与信仰对象两行，神明解析抽出共用解析器复用
- 四个自建面板补齐鼠标穿透拦截矩形上报
- 调试面板补子系统只读监控、突破阶位上限状态与受伤链路诊断埋点

**高阶突破演出**
- 12 阶真神领域全屏星云：深空盘、双反向星云带、恒星与错峰流星，中心指数跟随不粘脚
- 13 阶超神诸星绕身：三圈星轨加带环行星与星尘外溢，亮头沿轨掠过，突破瞬间星爆
- 13 阶成道法相：立起长袍人影，布幅甩开、光核脉动，演完即销毁不常驻
- 高境界突破镜头单程推近，到位不回拉，推近期间屏蔽滚轮缩放与拖拽
- 程序化样条光龙：盘旋样条长身加头部光球与鬃毛，接入登神仪式；光龙拆状态快照与渲染句柄
- 突破高光聚焦与径向暗角，总开关可控

**修复与本地化**
- 神名中文订正 40 条：简中、繁中病句、叠字与意象串台修正；繁中文件名对齐原版语言码
- 修复领域脉冲周期性命中杂音；高阶飞行改为战斗或追击才起飞，脱战落地并保留飞行记忆
- 移除维度投影死键；订正公牛怒英文译名；清理下线机制基因残留贴图与九语言文案键
- 移除战斗音效层封装与仅为静音服务的管道

**工程**
- 表现层依赖倒置：灾变、维度、裂隙、震屏统一走桥接层装配，未装配静默降级；拆分两个超长文件
- 清理全量代码注释与零引用图元；手绘序列帧书素材移出模组包，外部帧书链路摘除

### v1.0.1（2026-11-26）— 修复常驻熔岩背景音，补齐本质基因图标与名称

**修复**
- 修复后期静止后仍持续的熔岩燃烧背景声：两条造岩浆路径补登冷却清单，岩浆残留不再永久触发熔岩环境音循环
- 基因图标缺失时回退同系低阶手绘，不再空显示

**招式与演出**
- 精神、命运、概念、时间四系轻击改配本系专属招式，不再借用封穴指与风镰回旋
- 冰、雷、木、风、光、灵冷色系主色在取色出口 HSV 加法提饱和，避免偏浅发灰；金属、机械灰系保持中性不提

**本地化**
- 日、韩、德、西、法、俄六语言补齐反噬状态与觉醒预览共 13 个缺键
- 补齐中英双语 162 个本质基因名称缺键

**基因素材**
- 补齐毒、沙、晶、幻、声五新系 1 至 6 级本质基因图标
- 补齐二十二老系 5、6 级本质基因图标
- 基因库窗口背景重制为高清紫黑星云，中央留暗阅读区

**许可**
- 代码维持 MIT 开源，美术资源闭源保留版权

### v1.0.0（2026-11-25）— 超能体系、战斗演出、领域法则与界面全套成型

**超能与修炼**
- 超能品阶扩为 F~SSS 九阶，396 条超能按数值强度与叙事权重重新分档，伤害基数、进化门槛与图鉴配色同步扩展
- 超能演出由规格表驱动，1188 段参数逐条生效：五相位时序、粒子尺寸/透明度/寿命/自转/数量、命中停顿与震屏档位
- 普攻攒怒满怒施放：每次普攻积累怒气，满怒在这一击释放超能，脱战衰减；移除定时扫描自动施法，行军待机不再乱放技能
- 技能与超能严格配对：十二系映射轻击/重击/终极三档，只从本系取招，补齐九系专属终极技
- 代价账本与反噬：施放超能记入血肉/心灵/感官三账户，按欠账档位触发轻度/深度反噬与致命回索，心灵账不可逆衰减
- 信仰能量系统：突破真神改信仰值门槛，信徒分六档，圣徒可堕圣，档位按个人虔诚度判定
- 瞬移真位移：闪现/缩地/穿墙/瞬步/换位/大挪移真正改写坐标，落点校验安全格，带冷却与起收涟漪演出
- 高阶强者入伍只做王国归属、不主动宣战；附近登神级强者互相加入仇恨列表，野生强者也能被选中追击；空王国单位回退野生兜底

**战斗演出与特效**
- 图元原子库：三十余枚程序化原子，主图元加原子双层演出；动漫色阶烘焙（四阶量化、白核、描边高光、三色冷暖），噪声斑驳边界与内缘双线高光
- 手绘与烘焙帧书入库覆盖终极招式及大量三段超能；帧书按主副图元四级关键词自动匹配，同一条目稳定选书，进场分帧预载
- 运动语法：投射物、剑弧、爆发带初速、阻力与重力，从原地胀大改为打出去；常驻层拆浮光膜、脚下环、环绕光点三种跟随；领域法阵脱体锚定
- 统一命中手感：受击白闪、方向形变回弹、重击顿帧，爆发/震屏/停帧/冲击环同刻锚点
- 体型分级：招式按轻/重/终极三档重量乘子拉开尺寸，超能再按品质 Tier 叠体型乘子
- 调色收敛：中间调基线、线描、序列帧压沉，冷色提饱和，高光朝白混收敛；主图元实色混合加暗轮廓，亮背景不发白
- 空间裂隙三段演出：破开动画、持续期定格最大张开帧、消散收拢
- 死亡残留治理：单位死亡同步回收跟随粒子、常驻光环、状态附着、领域法阵与循环帧书
- 镜头拉远门禁放宽，重招大招整段放行；帧书 LRU 常驻上限加显存硬顶，贴图丢弃 CPU 侧副本

**领域系统**
- 领域从减伤光环改为规则改写：火域熔地、血域抽血回主、械灵空域打断出招；十三系地形法则按系改写地形，带城市/道路/建筑安全门
- 十三系领域帧书接入，常驻视觉三层去重；超能领域场域存活期持续挂视觉盘面，引用计数管理

**界面与交互**
- 登神录主面板银灰科幻换肤，排行榜星空主页风重构，维度空间星海星盘界面，超能树墨韵与辐射星图重写，超能协定分页排版
- 全窗口按钮、页签、详情卡随字体倍率自适应；详情卡自动折叠不遮挡节点；能量条、气力条接入原版悬浮提示与数值缩写
- 特效图库：图元库脉冲预览、三段演出实时模拟、逐帧预览、导出全部图元 PNG、支持外部 PNG 覆盖；神力栏补图库按钮供手机端使用

**性能与稳定**
- 高倍速与万人规模适配：热路径去分配、队列与对象池复用、年度结算分帧管线、单位结算预算保底
- 手机闪退治理：贴图内存压缩、帧书抖动修复、崩溃面包屑落盘、性能诊断面板
- 清理静态字典、状态附着、击停冷却的内存泄漏；修复窗口卡死与触屏失灵；修复能量条数值溢出与普攻攻击者解析失败无伤害
- 编译错误与告警清零，安全访问器统一空值检查

**本地化**
- 九语言文案补全：简中占位符、英文译名、繁中重建；日韩文全量补翻，西俄德法高频短键补翻；神名汉化与世界观称谓审计

### v0.45.54（2026-11-13）— 修复ContentSizeFitter枚举编译错误

- 修复 CS0117 编译错误：ContentSizeFitter.Fit 改成 ContentSizeFitter.FitMode

### v0.45.53（2026-11-13）— 基因页面属性显示改成原版属性框样式

- 选中基因后详情面板改用原版 KeyValueFieldStats 预制体，每行一个属性框，整齐排列
- 替代之前文字重叠的旧样式（"基因：攻击 +50%"三行文字重叠）
- 正面属性绿色显示，负面属性红色显示，与原版 Tooltip 样式一致

### v0.45.52（2026-11-13）— 修复超能树窗口鼠标穿透问题

- 窗口是全屏的，鼠标在任何位置都不应该穿透到下面的游戏
- 之前只有树区里的鼠标事件被拦截，窗口背景区域鼠标点上去会穿透到游戏地图
- 现在在OnGUI最后统一拦截未处理的鼠标事件，防止穿透

### v0.45.51（2026-11-13）— 修复默认折叠bug，叶子默认收起

- 修复可见性判断bug：之前叶子节点也恒可见，导致472个节点全显示
- 现在默认只显示根 + 系 + 小类，叶子默认折叠
- 点击小类节点展开/收起这个小类的叶子
- 界面不再密密麻麻，层次更清晰

### v0.45.50（2026-11-13）— 超能树布局优化，更紧凑层次更清晰

- 超能叶从径向链排列改成环绕小类节点排列，布局更紧凑
- 整体尺寸缩小，不再密密麻麻挤成一团
- 层次更清晰：系 → 小类 → 具体超能

### v0.45.49（2026-11-13）— 全局错误日志记录，方便排查闪退

- 加了全局错误日志记录，捕获所有未处理异常并写入文件
- 日志文件位置：游戏目录/GeneCultivation/error_log.txt
- 闪退发生后，请把这个日志文件发给我，我就能定位具体是哪里出了问题

### v0.45.48（2026-11-13）— 修复NullReferenceException错误

- 修复召唤单位的kingdom为null导致的NullReferenceException错误
- 召唤单位后检查kingdom，如果是null就设置一个野生王国

### v0.45.47（2026-11-13）— 性能优化，更激进的升降档阈值

- 调整PerfGovernor升降档阈值，提前预留性能余量
- 35帧就降档，确保万人规模下依旧保持30帧率

### v0.45.46（2026-11-13）— 全面优化计划，统一安全访问

- 统一安全访问：把直接访问World.world.units.units_only_alive的地方改成用WorldSafe安全访问器
- 集中封装null检查，代码更简洁，不容易出bug

### v0.45.45（2026-11-13）— 软件工程检查，修复异常处理

- 批量修复232个空catch块，加上日志输出，不再吞掉异常
- 这样以后出问题时可以在日志里看到异常信息，方便调试

### v0.45.44（2026-11-13）— 全面性能优化，万人规模保底30帧

- 静态字典清理：新增AnnualTickDriver的_lastKnownHealth/_lastDamagedTime清理，修复内存泄漏
- 特效系统优化：RealmAuraFx动画更新从每帧改成每0.1秒一次，大幅降低性能开销
- 恢复所有常驻特效（之前紧急关闭的），因为已经优化了性能
- 年度结算优化：已经有真实时间节流、自适应节流、分帧消费等机制，保持不变

### v0.45.43（2026-11-13）— 紧急关闭常驻特效，排查卡退根因

- 紧急关闭所有常驻特效：
  - RealmAuraFx（境界描边光环）
  - CombatAuraFx（环绕光点）
  - DomainAuraFx（领域纹路）
  - DSDomainSystem.TickAuras（领域脉冲）
- 目的：排查玩家反馈"新版本老是卡退"的根因
- 如果关闭后不卡了，说明是特效导致的，后续再优化特效性能

### v0.45.42（2026-11-13）— 万人规模性能优化，保底30帧

- PerfGovernor增加第四档UltraLow（帧率<10时）
- 单位结算预算更激进：UltraLow档每帧只处理5个单位
- 特效降采样：Minimal档命中特效只播20%概率
- 常驻光环：UltraLow档完全关闭
- 升降档阈值调整：30帧就降档，提前预留性能余量
- 目标：万人规模下保底30帧

### v0.45.41（2026-11-13）— 修复圣域技能判定问题

- 修复圣域技能效果太强导致10阶打13阶打不动的问题
- 移除blessed特质（原版太强：伤害+50%/生命+50%），只保留regenerating（缓慢回血）
- 避免友军无敌，让战斗能正常进行

### v0.45.40（2026-11-13）— 紧急修复编译错误（CS0052/CS0722/CS0029/CS0122）

- 修复WorldSafe.cs：World是静态类不能作为返回类型，改成MapBox
- 修复7个内部类访问级别不一致问题（private → internal）：
  - CombatBalance.Impulse
  - CombatRead.CounterState
  - CombatFxDirector.DashState
  - DomainAuraFx.TrackState
  - ElementTraceFx.ElemCacheEntry
  - GeneElementSynergy.CacheEntry
  - RealmAuraFx.Ring
- 修复StaticDictionaryCleaner的PruneActorDict/PruneLongDict方法访问级别（private → internal）
- 原因：v0.45.35把字典改成internal后，字典的value类型（内部类）还是private，导致访问级别不一致

### v0.45.39（2026-11-13）— 继续替换散落null检查（RealmFeatures.cs 4处）

- 替换RealmFeatures.cs里的4处散落null检查
- 全部改成WorldSafe.TryGetAliveUnits
- 确保false分支都正确处理（return/return 0/return false）
- 没有"拿到false却继续foreach"的隐性回归

### v0.45.38（2026-11-13）— 继续替换散落null检查（P0）

- 继续替换AnnualTickManager.cs里的散落null检查（3处）
- 替换DebugPanel.cs里的散落null检查（1处）
- 全部改成WorldSafe.TryGetAliveUnits
- 后续版本会继续替换其他20+文件

### v0.45.37（2026-11-13）— 创建WorldSafe安全访问器（P0）

- 新建WorldSafe.cs，集中封装World.world.units.units_only_alive的安全访问
- 三层null检查：World.world / World.world.units / units_only_alive
- 替换AnnualTickManager.cs里的散落null检查
- 后续版本会继续替换其他20+文件
- 目标：解决世界未加载时崩溃的问题

### v0.45.36（2026-11-13）— 彻底修复触屏失灵（完全禁用MouseOverlayBlocker）

- 问题：手机版，游戏运行着，但触屏没反应了
- 根因：MouseOverlayBlocker的全屏Image拦截太激进，RequestBlock/ReleaseBlock计数不平衡，导致全局触屏被拦截
- 修复：完全禁用MouseOverlayBlocker，只用IMGUI的e.Use()来拦截窗口内的鼠标事件
- 这样窗口打开时不会影响地图操作，窗口内的按钮也能正常点击

### v0.45.35（2026-11-13）— 全面清理静态字典内存泄漏（28个字典）

- 把28个静态Dictionary全部改成internal，加入StaticDictionaryCleaner定期清理
- 问题：人数到300-400的时候卡死，到100多年就卡了，手机版触屏没反应
- 根因：大量静态Dictionary按Actor/long ID做key，不清理死单位条目，导致字典膨胀、性能下降
- 已清理：Realm/Combat/Fx/Genome四个模块共28个字典

### v0.45.34（2026-11-13）— 修复静态字典内存泄漏（高倍速卡死根因）

- 新增StaticDictionaryCleaner，定期清理静态字典中的死单位条目
- 问题：人数到300-400的时候卡死，到100多年就卡了，手机版触屏没反应
- 根因：大量静态Dictionary按Actor/long ID做key，不清理死单位条目，导致字典膨胀、性能下降
- 已清理：RealmAbilities._cooldowns、RealmAbilities._rageValues
- 后续版本会继续把其他字典也改成internal并加入清理

### v0.45.33（2026-11-12）— 修复所有窗口偶发卡死+无法操作地图

- 修复MouseOverlayBlocker的全屏Image拦截偶发bug
- 问题：打开模组窗口时，偶尔会卡住，无法操作地图和菜单
- 原因：全屏Image拦截太激进，多窗口同时打开时帧内状态混乱，导致鼠标事件被全拦了
- 修复：直接禁用全屏Image拦截，只用IMGUI的e.Use()来拦截鼠标事件

### v0.45.32（2026-11-12）— 恢复异能树点击超能叶切换当前超能

- 恢复v0.45.10的功能：点击超能叶，给选中单位切换当前超能
- 之前这个功能弄丢了，点击超能叶只是选中看详情
- 现在点击超能叶直接切换当前超能，方便测试

### v0.45.31（2026-11-12）— 修复异能树全显示+节点交互失效

- 修复异能树全部显示模式下所有节点都显示的问题
- 修复全部显示模式下点击分类节点没有展开/收起效果的问题
- 现在全部显示模式下，根/系/小类恒可见，超能叶仅在其所属小类展开时可见
- 点击分类节点，展开/收起该分类下的超能叶

### v0.45.30（2026-11-12）— 修复_hitCooldown内存泄漏（高倍速卡死根因之一）

- 修复CombatFxDirector里的_hitCooldown Dictionary没有定期清理死单位条目的问题
- 每60秒自动清理一次死单位的条目，防止字典膨胀导致卡顿
- 这是高倍速跑50年左右开始卡死的根因之一

### v0.45.29（2026-11-12）— 登神三阶三层旋转符文环

- 采用多层差速旋转的符文环光效
- 登神三阶脚下光环改成多层旋转符文环
- 登神（11阶）：4个描边 + 1层脚下金色光环（简单圆环，缓慢旋转）
- 真神（12阶）：6个描边 + 2层脚下紫色光环（内层旋转 + 外层反向旋转）
- 超神（13阶）：8个描边 + 3层脚下白色光环（三层旋转，像天体符文环）
- 每一层都以不同速度旋转，增加"神性"感觉
- 全部程序化绘制，无外部素材

### v0.45.28（2026-11-12）— 登神三阶加脚下能量光环

- 采用能量场式光效设计
- 登神三阶加脚下圆形能量光环（不是描边，是能量场）
- 登神（11阶）：4个描边 + 1个脚下金色光环
- 真神（12阶）：6个描边 + 1个脚下紫色光环（有旋转感）
- 超神（13阶）：8个描边 + 2个脚下白色光环（内层+外层冲击波）
- 光环有呼吸式脉动，战斗中整体提亮
- 全部程序化绘制，无外部素材

### v0.45.27（2026-11-12）— 修复编译错误

- 修复AnnualTickManager.cs里actor.id是long类型不能直接传System.Random的错误
- 修复DebugPanel.cs里actor.data.kingdom不对（应该是actor.kingdom）的错误
- 修复moveTo方法参数不对的错误

### v0.45.26（2026-11-12）— 调试面板加强制战斗测试功能

- 修复atkTier重复定义编译错误
- 调试面板（F3）→ 调试工具 标签页加"强制战斗测试"
- 选中一个单位，点"强制攻击最近敌人"，它就自动攻击最近的敌人
- 点"全场强制战斗"，全场单位都变成无王国，互相敌对
- 方便测试境界压制效果（12阶能不能打13阶）

### v0.45.24（2026-11-12）— 登神三阶分层特效（原创设计）

- 回滚直接照搬外部粒子系统的方案，改为全自绘
- 自绘登神三阶分层特效，符合基因修炼世界观
- 登神（11阶）：4个描边，淡淡的生物荧光光环
- 真神（12阶）：6个（4描边+2外环），更亮的光环，有微弱压迫感
- 超神（13阶）：8个（4描边+4外环），耀眼光环，有压倒性气场
- 按境界调整光环亮度和呼吸幅度（神性分层）

### v0.45.23（2026-11-12）— 裂纹改为随机游走风格

- 裂纹改成随机游走（不是直线），更自然
- 中心加弹坑效果（带深度渐变）
- 加碎石效果（随机散点）
- 线宽渐变：近中心粗（2.2px），远中心细（0.8px）
- 随机分支：走的过程中随机长侧枝

### v0.45.22（2026-11-12）— 三阶冲击帧各不相同

- 裂纹改成随机游走（不是直线），更自然
- 中心加弹坑效果（带深度渐变）
- 加碎石效果（随机散点）
- 线宽渐变：近中心粗（2.2px），远中心细（0.8px）
- 随机分支：走的过程中随机长侧枝

### v0.45.22（2026-11-12）— 三阶冲击帧各不相同

- 登神（11阶）：白色剪影 + 淡金色光环
- 真神（12阶）：白色剪影 + 亮金色光环 + 符文法阵
- 超神（13阶）：白色剪影 + 耀眼金色光环 + 更大更亮的符文法阵 + 金色光芒

### v0.45.21（2026-11-12）— 冲击帧加神性图元

- 冲击帧加神性图元：金色光环、符文法阵、金色光芒
- 让登神/真神/超神出手更有神性感

### v0.45.20（2026-11-12）— 冲击帧特效调整

- 冲击帧（白闪+白色剪影）改为登神/真神/超神专属（攻方境界≥11才触发）
- 冲击帧特效归属改为攻击方（显示在攻方头上，而不是被攻击方头上）

### v0.45.19（2026-11-12）— 境界压制增强

- 境界压制每差1阶从15%调到30%（解决高阶打低阶打十年不分胜负的问题）
- 境界压制上限从85%调到150%

### v0.45.18（2026-11-12）— 真神/超神创造世界能力

- 真神（12阶）：每年在周围4格范围内随机改造地形（造山、种树、造水）
- 超神（13阶）：每年在周围6格范围内随机改造地形，还能创造生物（普通人类）
- 修正11阶突破12阶条件注释（实际是200信徒，不是5个城市）

### v0.45.17（2026-11-12）— 地形破坏效果增强

- 加深破坏深度：force=1 边缘格也小概率降格（4-5阶也能看到坑）
- force=2 降两次、force=3 降两次（原来只降一次，不够深）
- 裂纹样式改进：线宽从1.5px调到2.8px、主干从11-19px调到16-32px、8条主干+两层分叉
- 裂纹颜色更黑更明显（alpha从0.45-0.8调到0.6-1.0）
- 焦痕圈更大更黑（radius从0.9-1.35调到1.1-1.6，alpha从0.42调到0.6）
- 低阶加热增强（从8+force*4调到15+force*6）

### v0.45.16（2026-11-12）— 路径模式分类节点交互修正

- 路径模式下分类节点也可以展开/收起（玩家反馈：路径模式下点分类节点应该能看到同系其他超能）
- 修复路径模式下分类节点点击后视图移动/缩放的问题

### v0.45.15（2026-11-12）— 交互修正

- 全部显示模式：分类节点=展开/收起
- 路径模式：分类节点=只选中看详情

### v0.45.14（2026-11-12）— 两种模式交互区分

- 路径模式：分类节点=展开/收起，显示同系其他超能
- 全部显示模式：分类节点=只选中看详情，不展开（所有节点已可见）

### v0.45.13（2026-11-12）— 异能树交互防误触

- 超能叶点击只选中显示详情，不直接切换单位超能
- 详情卡底部加"切换到此超能"确认按钮，避免误触

### v0.45.12（2026-11-12）— 异能树路径模式交互完善

- 路径模式下分类节点（大类/小类）可点击展开/收起，显示该分类下所有超能叶
- 所有节点都有交互：分类节点=展开收起，超能叶=切换单位超能

### v0.45.11（2026-11-12）— 异能树交互微调

- 分类节点（大类/小类）点击不再视图聚焦导航，只更新详情卡

### v0.45.10（2026-11-11）— 异能树交互优化

- 所有异能节点都可点击（原来只有展开的小类下的叶子能点）
- 点击超能叶直接给单位切换当前超能

### v0.45.9（2026-11-11）— 排行榜UI修复

- 排行榜徽章高度和名字标签高度跟随字体大小，解决字体大了被截断挤压的问题

### v0.45.8（2026-11-11）— 高倍速修炼速度修复

- 高倍速下修炼速度×10，不然200年都攒不够突破能量
- 高倍速下掌控度增长×10，不然200年都攒不够100掌控度

### v0.45.7（2026-11-11）— 高倍速觉醒逻辑修复

- 高倍速下放开觉醒人口上限（原10%到顶就不再觉醒新单位）
- 高倍速下每年检查所有凡人（原每年最多检查2000个，后面的永远觉醒不到）

### v0.45.6（2026-11-11）— 一倍速高人口性能优化

- 非核心战斗/演出系统（碰撞分离、战斗AI、招式动画、常驻光环等）改为每3帧跑一次，解决高人口世界一倍速也卡顿

### v0.45.5（2026-11-11）— 修复手机端崩溃

- 修复 `PruneDataCache` 中 key 为 null 时调用 `Dictionary.Remove(null)` 导致的 ArgumentNullException

### v0.45.4（2026-11-11）— 高倍速极致优化

- 高倍速（>50倍）下完全跳过每帧战斗/演出系统（碰撞分离、战斗AI、招式动画、常驻光环等），只保留核心结算
- 修复手机端编译错误 CS0103（year变量作用域）

### v0.45.3（2026-11-11）— 高倍速突破逻辑修复

- 修复高倍速下"年龄几百岁但境界只涨一阶"的问题：高倍速（>50倍）时突破改为循环突破，一次性补完几十年的境界进度

### v0.45.2（2026-11-11）— 修复高人口世界卡死 + 高倍速适配

- **真正根因**：`FindActorById` 每次调用都反射 `GetField("dict")`，年度结算遍历几百个活跃修炼者时反射慢100~1000倍，直接卡死主线程 → 缓存FieldInfo只反射一次
- 领域脉冲频率从 1 秒/次降到 2.5 秒/次，扫描半径从 20 格缩到 12 格
- 屏幕外单位跳过领域脉冲计算，不再做无效区域扫描
- 修复 `CombatAuraFx.Prune()` 内存泄漏：之前只清 `_attached`，漏清 `_auraParts`/`_auraKey` 两个字典
- 修复 `CombatRank` 每次受伤都反射 `GetField("attackedBy")` → 缓存FieldInfo/MethodInfo
- 补 `CombatRead._readCooldown` 死单位清理
- **高倍速适配**：>50倍速时年度结算改为每2秒真实时间结算一次（不再每年触发），粒子生成概率降低90%，领域脉冲降频到5秒/次
- 解决 16 年+人口、多王国混战下 worldbox.exe 未响应问题

---

### v0.45.0（2026-11-11）— 常驻附身特效重构

采用双层结构重构附身特效系统，解决手机端闪退隐患并提升视觉表现：

**新增**
1. **境界描边光环**：10 阶（使徒）及以上单位自动获得像素描边呼吸光环，按境界分色——使徒青/登神金/真神紫/超神白，超神额外外层淡金晕；战斗中整体提亮，相机拉远自动关闭
2. **战斗领域法阵**：11 阶（登神）以上单位**仅在战斗时**展开脚下领域——贴地光盘 + 双层旋转法环 + 周期脉冲扩散环 + 上升光点，脱战 1.1 秒自动淡出，不再常驻亮在脚下

**性能优化（防手机闪退）**
- 描边光环对象池复用，同屏上限 120 个，超出按境界只留高阶
- 领域法阵同屏上限按世界人口分档 24/18/12/8，屏幕外单位不生成光点
- 取消旧版 6 阶起常驻挂阵的设计，减少满屏粒子导致的 OOM

---

### v0.44.14（2026-11-10）— 修复手机端闪退

- 重存全部141个基因图标为标准无元数据PNG，修复Android端Unity解码非标准PNG导致的原生闪退
- 解决打开亚种基因编辑器、高倍速长时间游玩时的崩溃问题

---

### v0.44.13（2026-11-10）— 分级图标对齐原版堆叠风格

逆向解包原版游戏资源，确认原版基因分级设计逻辑：**基础小图标不变，几级就斜着叠几个**（1把剑→3把剑叠一起、1个心脏→5个心脏叠一团）。

- 全部35个基础基因的 Ⅱ/Ⅲ/Ⅳ阶图标改为原版堆叠样式
- 自动解决了之前召唤Ⅲ阶图标带DNA链的问题
- 图标体积大幅缩小（每个从几KB降到几百字节~1KB）

---

### v0.44.12（2026-11-10）— 补全超能基因图标

- 补全超能本源基因（gene_super_source）缺失图标，金色能量核心风格

---

### v0.44.11（2026-11-10）— 补全召唤系图标

- 补全召唤系（mech_summon）Ⅰ~Ⅳ阶 4个基因缺失图标，紫色法阵风格

---

### v0.44.10（2026-11-10）— 补全分级基因本地化名称

- 修复136个分级基因（元素系/机械系 Ⅰ~Ⅳ阶）名称缺失本地化，游戏内显示空白或报missing text错误的问题

---

### v0.44.9（2026-11-10）— 修复手机端编译错误 + 文档优化

- 修复手机端 CS0117 编译错误（ElementFxArt 没有 Debris/Main 方法，改成 Shatter/Focus）
- mod.json 简介加世界观开场白
- README 前面加模组特色介绍

---

### v0.44.8（2026-11-10）— 补全溅+控机制基因命中特效

**命中时能触发的6个机制基因全部有专属特效了**
- **击**：大星爆 + 中心白闪光（暴击感）
- **灼**：余烬粒子四散
- **蚀**：腐蚀液滴
- **摄**：旋转漩涡吸光点
- **溅**：向外多溅射一圈小粒子
- **控**：上下左右四道短光带定身

全部颜色跟随攻击方主元素系——雷系带蚀基因出紫色腐蚀液，不是绿色。

---

### v0.44.6（2026-11-10）— 觉醒才有元素特效

**玩家反馈**："没觉醒怎么会有雷系特效？"

改动：普通基因只是加面板属性，不出元素炫酷特效；只有觉醒了对应系超能的人，打出去才有闪电/火焰/冰霜等元素特效。这样觉醒才有稀缺感和逼格，不是随便带个基因就有闪电。

---

### v0.44.3（2026-11-10）— 火系地形破坏生成岩浆

**玩家问**："有没有岩浆？"

高阶火系单位打出去，地面直接变岩浆地形（用原版 LavaHelper，和世界生成的岩浆完全一致）。5阶以上才生成，30%概率——不会打久了整个世界都变成岩浆海。

---

### v0.44.2（2026-11-10）— 地形破坏大幅增强

**玩家反馈**："地形破坏是不是太差了"

之前太保守：40%概率跳过、同一格1.5秒冷却、破坏概率只有30%~75%。现在：
- 跳过概率 40% → 10%
- 同一格冷却 1.5秒 → 0.6秒
- 破坏概率 30%~75% → 50%~100%
- 破坏半径放大1.5倍

打出去地面真的会被炸出大坑、烧焦、砸裂。

---

### v0.44.1（2026-11-10）— 机制基因命中特效

**回应玩家核心吐槽**："原来是标签啊，我还以为有特殊联动技能"

现在打出去就能视觉上看到基因联动效果：
- 击基因 → 额外冲击星爆
- 灼基因 → 额外燃烧余烬
- 蚀基因 → 额外腐蚀酸液
- 摄基因 → 额外吸取漩涡

不再只是面板数字变大——打出去一眼就能看到基因在生效。

---

### v0.44.0（2026-11-10）— 全新基因图标

138个基因全部重新做像素风图标，沿用原版风格：
- 简洁像素风，没有华丽发光特效
- 分级堆叠：Ⅰ级=单层、Ⅱ级=两层嵌套、Ⅲ级=三层、Ⅳ级=四层
- 34种基础基因 × 4级 = 136个图标

---

### v0.43.0（2026-11-09）— 基因数值放大 + 元素伤害联动

**玩家反馈回应**：之前基因只是被动小补丁，玩家吐槽"原来是标签啊，我还以为有特殊联动技能"。这次把基因从"小补丁"升级成"build核心"。

**数值权重放大 3~5 倍**
- 单个基因属性加成大幅提升：攻击 +12/级、生命 +120/级、速度 +8/级、护甲 +10/级
- 总上限同步提高：攻击 30→150、护甲 20→80、生命 400→2000、速度 12→50、智力 15→60
- 等级差距拉开：Ⅰ级 = 基础值 50%，Ⅳ级 = 基础值 250%（一个Ⅳ级顶 5 个Ⅰ级）

**新增：基因元素伤害联动**
- 攻击者的主元素系 = 他身上最强的本质基因系（和命中特效用同一套判定）
- 这个系的基因等级越高，所有攻击伤害越高：
  - Ⅰ级基因 → 伤害 +10%
  - Ⅱ级基因 → 伤害 +25%
  - Ⅲ级基因 → 伤害 +45%
  - Ⅳ级基因 → 伤害 +80%
- **玩法意义**：玩火系 build 就全堆火基因，伤害拉满；玩治疗就全堆水+愈基因——基因选择开始真正影响战斗体验，不再是随便挂几个凑数的标签

**代码重构**
- GeneStatBonus.BaseOf 从 138 个硬编码 case 重构成「类型分组 × 等级倍率」，后续加新基因不用再写一堆 case

---

### v0.42.0（2026-11-09）— 全量基因分级重构（34种×4级=138个基因）

**基因分级体系（沿用原版基因编辑器）**
- 原来 34 种基因（火/水/风/雷/冰/土/木/光/暗/金/自然/精神/时空/生命/死亡/星辰/血族/神话/兽化/命运/召唤/强化/击/溅/灼/蚀/控/御/避/愈/反/摄/召/域），每种各分 **Ⅰ/Ⅱ/Ⅲ/Ⅳ 四级**
- 总基因数：**34 × 4 + 2 特殊 = 138 个**
- 等级效果倍率：Ⅰ级 50%、Ⅱ级 100%、Ⅲ级 160%、Ⅳ级 250%
- **原版风格**：全部 `GeneUnlockType.None`，基因编辑器里直接选，没有解锁条件

**基因联动数值互转系统**
- 基础属性按 **15% 转化率** 循环互转：
  血量 → 蓝量 → 盾量 → 攻击 → 血量
- 改任何一个属性，其他三个会自动联动转换

**同步修复**
- 所有引用旧基因 id 的地方（GeneStatBonus / GeneLibraryRegistrar / GeneComboBus / TitleSuffixManager）全部改成新分级版本
- 清理死代码：ActiveSkillBarHud.cs、空的 DimensionRealmManager.cs
- 修复战斗状态字典内存泄漏（CombatMoveDirector._lastMove、AnnualTickDriver._lastDamagedTime/_lastKnownHealth）

---

### v0.41.1（2026-11-08）— 特效颜色统一跟元素 + 虫族紫色统一

- 超能命中/光环特效颜色改成跟攻击者元素色走（之前全是橙色，违和）
- 能量刃投射物改成程序化帧动画（白芯青色辉光 6 帧），缺贴图不再退成原版箭头
- 虫族进化事件统一紫色（进化提示也改紫色）
- 虫族突破提示改走 WorldTip 颜色参数
- 修复自伤拦截bug

---

### v0.41.0（2026-11-08）— 命中火花/爆炸改用攻击者元素色

- 命中火花、爆炸冲击波、碎片全部改成用攻击者元素色
- 之前不管什么元素打出去都是橙红色，现在火系红、冰系蓝、雷系紫——视觉上能区分元素了

---

## 开发与维护约定

> 原 `tests/README.md` 与 `Locales/README.md` 的硬规则，自 2026-12-06 起收口在本节维护；这两个目录不再单独放 README。

### 测试目录约定（`tests/`）

1. 所有测试文件必须整体包在 `#if UNIT_TESTS` / `#endif` 中：
   - NML 在游戏内编译源码模组时不会定义 `UNIT_TESTS`，测试代码会被预处理剔除；
   - 只有测试工程（`DefineConstants` 含 `UNIT_TESTS`）才会编译这些文件。
2. `GeneCultivation.csproj` 已排除 `tests/**/*.cs`，避免 IDE/本地构建把测试并入模组。
3. 测试只针对纯逻辑（`Domain`）：基因编解码、战力公式、境界表、布局算法等；
   不引用 `UnityEngine`、`Actor`、`World`，需要时通过接口或桩替代。
4. 发布包 `release.sh` 只打包白名单目录，`tests/` 不会进入 zip。
5. 推荐命名：`tests/<Module>/<Class>Tests.cs`，例如 `tests/Genome/GenomeCodecTests.cs`。

测试工程放在 `tests/GeneCultivation.Tests.csproj`（net8.0），只链接纯逻辑源文件，不引用 Unity/WorldBox；运行：

```powershell
dotnet test tests/GeneCultivation.Tests.csproj -c Release
```

当前覆盖：

- 基因组编解码、元数据、位点与类型回退（`tests/Genome`）；
- 存档 schema 迁移链（`tests/Persistence/SaveSchemaTests.cs`）；
- 存档键冻结快照（`tests/Persistence/SaveKeysTests.cs`）；
- 战力开方公式与境界半径表（`tests/Combat`）。

黄金存档（真实历史档）待收集后放入 `tests/fixtures/saves/`，再补读档 → 重存 → 字段比对。

### 本地化维护（`Locales/`）

`Locales/` 下语言文件的维护策略，**所有推送者（包括 AI 协作者）必须遵守**：

**文件职责**

| 文件 | 语言 | 维护策略 |
|---|---|---|
| `cz.json` | 简体中文 | **主语言，所有新功能/新文案必须最先加在这里** |
| `en.json` | English | **次主语言，新功能同步加英文翻译** |
| `ch.json` | 繁體中文 | 从 cz.json OpenCC 机器转换生成，不手动维护 |
| `ja.json` | 日本語 | 占位文件（当前=英文原文），不自动同步 |
| `ko.json` | 한국어 | 占位文件（当前=英文原文），不自动同步 |
| `es.json` | Español | 占位文件（当前=英文原文），不自动同步 |
| `ru.json` | Русский | 占位文件（当前=英文原文），不自动同步 |
| `de.json` | Deutsch | 占位文件（当前=英文原文），不自动同步 |
| `fr.json` | Français | 占位文件（当前=英文原文），不自动同步 |

**硬规则**

1. **新功能加文案时，只改 `cz.json` 和 `en.json`。**
2. **绝对不要手动改 `ch.json` / `ja.json` / `ko.json` / `es.json` / `ru.json` / `de.json` / `fr.json`。**
3. `ch.json` 由 `cz.json` 通过 OpenCC `s2twp` 批量转换生成，需要更新时由维护者手动跑脚本。
4. 其他语言（ja/ko/es/ru/de/fr）当前是英文占位，等以后有人工翻译再替换。
5. 除非作者（用户）单独说"更新某语言"，否则这些语言一律不随功能更新自动同步。

**为什么这么规定**

- 繁中只有一份机器翻译，人工维护成本高且容易漏；
- 作者精力优先放在简中（主用户群）和英文（Steam 国际版）；
- 繁中玩家能看懂简中，机器转换版够用，不值得每条功能都手动同步。

**重新生成 ch.json 的命令**

```bash
cd <mod root>
python3 -c "
import json
from opencc import OpenCC
cc = OpenCC('s2twp')
with open('Locales/cz.json','r',encoding='utf-8') as f: d=json.load(f)
ch={k:cc.convert(v) if isinstance(v,str) else v for k,v in d.items()}
with open('Locales/ch.json','w',encoding='utf-8') as f: json.dump(ch,f,ensure_ascii=False,indent=2)
print('ch.json regenerated:', len(ch), 'keys')
"
```
