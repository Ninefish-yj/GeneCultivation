# B 类程序化形体分级方案

> 范围：图鉴 396 条中被划入 B 类的 30 条常驻/控制型超能（清单见文末附表）。
> 目的：按"系池合规 + 主副撞脸 + 语义覆盖 + 实机雷同度"把 30 条分层，明确哪些例外保留、哪些改挂既有池件、哪些升入 A 类手绘帧书。
> 链路口径（已核代码 `AbilityCodexFx.cs:39-42`）：演出主图元读 Spec `fx.Art`（解析失败回退条目源 `pEntry.Art`），副图元读 Spec `fx.SubArt`（回退条目源 `SecondaryArt`）；第二层点缀原子由 `AbilityCodexAtoms.ResolveAccent` 按系池 + 条目稳定哈希自动轮换，不在 Spec 手配。
> 本方案为分级与挂接依据；除已确认项外不改代码，落地顺序与每批 2~3 个另行确认。

## 0. 已拍板决策

1. **205 停秒**：冰莲副图元作冻结语义例外保留，不改挂（跨系但贴合 frozen 状态，实机观感成立）。
2. **261 生命之泉**：不做程序化烘焙，直接升入 A 类手绘帧书队列（池内无泉涌形体，程序化样板仍需补手绘）。**已落地** `gc_fountain_of_life` 循环帧书（0125c3dc）。
3. **原 A 档 16 条**：实机雷同度高，不能靠 pattern/尺寸节奏/自动原子拉开，全部转入"待重判"，下一轮按"池内可分流优先，不足升手绘"逐条过。

---

## 1. 判定口径

### 1.1 三层与系池

- 主体：1 个 `Detailed*` 主图元；副图元同族 1 个 `Detailed*`。
- 附加：`RuneRing / DivineCircle / DivineVision / CompositeShockRings`。
- 空气：`Hand*` 氛围 + `Atom*` 原子（自动轮换）。
- **主图元必须落在本系池内**；跨系借图只允许三个中性件：`CompositeShockRings`（纯力量）、`DebrisCone`（纯物理）、`GlassShatter`（纯崩解）。其余 Detailed 件跨系即记为违规借主/借副；语义贴合的跨系例外需逐条标注（如 205 冰莲）。

### 1.2 各系主/副图元池（摘自规划手册 §2）

| 系 | 主图元池 | 副图元池 |
|---|---|---|
| Beast | 血月 / 金莲 / 风旋 / 岩刺 | 冲击环 / 碎屑锥 / 碎玻璃 |
| Body | 血月 / 岩刺 / 金莲 / 碎屑锥 | 冲击环 / 碎玻璃 |
| Perception | 星图 / 虚空扭曲 / 碎玻璃 | 曼陀罗 / 魂灯 |
| Mind | 虚空扭曲 / 魂链 / 圣光轮 / 深渊裂隙 | 碎玻璃 / 封印阵 |
| Space | 虚空扭曲 / 封印阵 / 深渊裂隙 | 风旋 / 碎玻璃 |
| Time | 沙漏 / 星图 | 虚空扭曲 / 魂灯 |
| Life | 世界树 / 治疗花 / 毒花 | 魂链 / 血月 |
| Death | 魂灯 / 深渊裂隙 / 血月 | 毒花 / 虚空扭曲 |
| Fate | 星图 / 曼陀罗 / 魂链 | 深渊裂隙 / 圣光轮 |
| Machine | 金莲 / 火旋 / 雷云 / 封印阵 | 碎玻璃 / 沙漏 |
| Concept | 曼陀罗 / 封印阵 / 碎玻璃 / 虚空扭曲 | 圣光轮 / 星图 |

### 1.3 分层定义

- **例外保留**：跨系但语义/状态贴合，实机观感成立，不改挂，仅记录理由。
- **A 待重判（实机雷同偏高）**：主副落池但同系主复用严重，实机区分度不足；下一轮先尝试池内既有件分流，池内无对应语义者升 A 手绘。
- **B 既有池件分流**：主/副存在跨系违规，或与另一条主副完全撞脸；只需把 Spec 主/副键改挂到本系池既有件，零新烘焙。
- **C 升 A 手绘**：条目语义在本系池内无对应形体，既有件与程序化形体均不足以表达，直接进手绘帧书生产队列。

---

## 2. 分级总览（30 条）

| 层 | 数量 | 编号 |
|---|---|---|
| 例外保留 | 1 | 205 |
| A 待重判（雷同偏高） | 16 | 060 091 096 097 156 165 198 226 251 253 259 289 291 297 330 396 |
| B 既有池件分流 | 12 | 124 126 160 186 224 257 262 317 351 381 387 392 |
| C 升 A 手绘 | 1 | 261 |

---

## 3. 例外保留（1 条）

| 编号 | 名称 | 系 | 演出主 / 副 | 保留理由 |
|---|---|---|---|---|
| 205 | 停秒 | Time | Hourglass / IceLotus | frozen 冻结状态，冰莲贴冻结语义；跨系副图元作为状态例外，实机观感成立，不改挂。 |

---

## 4. A 待重判：实机雷同偏高（16 条）

> 现状主副落池，但同系主复用在实机拉不开差异。下一轮处置顺序：先看能否在本系池内换件分流；池内三件都不贴语义的，升 A 手绘。分组与初步倾向如下，最终以实机预览逐条确认。

**复核归类（本轮）**：
- 池内分流已落地（2）：289、291（见 §4.2）。
- 手绘候选，池内无专属形（5）：060 象踏、091 裂地击、096 大地震、097 万钧（物理冲击组）、251 万藤。
- 实机复核升手绘已落地（9）：156 幻觉、165 万物归心、198 天地逆转、226 逆流、253 菌毯、259 生生不息、297 万物终结、330 命运主宰、396 万物有价（落地明细见 §6.3）。

### 4.1 物理冲击组（Body/Beast，4 条，雷同最集中）

| 编号 | 名称 | 系 | 演出主 / 副 | 初步倾向 |
|---|---|---|---|---|
| 060 | 象踏 | Beast | RockSpikes / ShockRings | 跺地震荡；Body/Beast 池内血月/金莲不贴砸地，手绘候选优先 |
| 091 | 裂地击 | Body | DebrisCone / RockSpikes | 砸地开裂；与 096/097 物理形交叉复用，手绘候选 |
| 096 | 大地震 | Body | DebrisCone / ShockRings | 大范围地震；池内可分流空间小，手绘候选 |
| 097 | 万钧 | Body | RockSpikes / DebrisCone | 重压地陷；与 060 主同岩刺，手绘候选 |

### 4.2 死亡组（Death，3 条，主全为深渊裂隙）

| 编号 | 名称 | 系 | 演出主 / 副 | 初步倾向 |
|---|---|---|---|---|
| 289 | 死亡领域 | Death | ~~AbyssRift / SoulLantern~~ → SoulLantern / VoidDistortion | **已落地**（7595dec0）：主 `SoulLantern`（引魂笼罩），副 `VoidDistortion`（Death 副池虚空弥漫） |
| 291 | 万物凋敝 | Death | ~~AbyssRift / PoisonBloom~~ → BloodMoon / PoisonBloom | **已落地**（7595dec0）：主 `BloodMoon`（枯败血色），副毒花保留 |
| 297 | 万物终结 | Death | AbyssRift / DebrisCone | **已落地**（f7e27b88 素材 / 07a44c88 代码）：`gc_ending_all` 24 帧循环 Ground/Additive，深渊裂隙崩解归寂 |

### 4.3 生命组（Life，3 条，树/花/毒花交叉）

| 编号 | 名称 | 系 | 演出主 / 副 | 初步倾向 |
|---|---|---|---|---|
| 251 | 万藤 | Life | WorldTree / SoulChain | 藤蔓缠绕生长；池内毒花/治疗花不贴藤，手绘候选 |
| 253 | 菌毯 | Life | PoisonBloom / WorldTree | **已落地**（337549e3 素材 / d7f11875 代码）：`gc_fungal_mat` 24 帧循环 Ground/Additive，放射菌丝脉络铺地 |
| 259 | 生生不息 | Life | WorldTree / HealingBloom | **已落地**（ce160c77 素材 / 6f4c4f4b 代码）：`gc_everlife` 24 帧循环 Ground/Additive，生命光垫草木萌发 |

### 4.4 散条（6 条）

| 编号 | 名称 | 系 | 演出主 / 副 | 初步倾向 |
|---|---|---|---|---|
| 156 | 幻觉 | Mind | VoidDistortion / GlassShatter | **已落地**（a4998f24 素材 / 32c0da91 代码）：`gc_hallucination` 24 帧循环 Ground/Additive，紫雾扭曲旋涡 + 碎晶虚影 |
| 165 | 万物归心 | Mind | SoulChain / HolyWheel | **已落地**（8408b735 素材 / 830afdd3 代码）：`gc_minds_unite` 24 帧循环 Ground/Additive，魂链光丝向心收拢 |
| 198 | 天地逆转 | Space | VoidDistortion / ShockRings | **已落地**（9820b481 素材 / 56182fd0 代码）：`gc_sky_turn` 24 帧循环 Ground/Additive，逆旋旋涡 + 空间碎片冲击环 |
| 226 | 逆流 | Time | Hourglass / StarChart | **已落地**（87146f53 素材 / 8efa7384 代码）：`gc_time_reverse` 24 帧循环 Ground/Additive，沙漏光团逆旋回卷 |
| 330 | 命运主宰 | Fate | StarChart / HolyWheel | **已落地**（a399c7c2 素材 / 53b96634 代码）：`gc_fate_master` 24 帧循环 Ground/Additive，命运星盘符文轮转 |
| 396 | 万物有价 | Concept | RuneMandal / HolyWheel | **已落地**（41fbbc09 素材 / e1046fc7 代码）：`gc_equal_price` 24 帧循环 Ground/Additive，法则天平符文轮盘 |

---

## 5. B 档：既有池件分流（12 条）

> 动作均为改 Spec 主/副键到本系池既有已注册件；条目源 `art/sec` 为回退与图鉴图标，落地时建议同步，避免回退与演出不一致。

| 编号 | 名称 | 系 | 现状主 / 副 | 问题 | 建议挂接 |
|---|---|---|---|---|---|
| 124 | 全知一瞬 | Perception | ~~StarChart / ShockRings~~ → StarChart / GlassShatter | 与 317 主副完全撞脸 | **已落地**（b017a305）：副 `GlassShatter`（感知超载、碎裂失聪） |
| 126 | 天地耳目 | Perception | ~~WorldTree / StarChart~~ → VoidDistortion / RuneMandal | 主跨系借树（Perception 池无树） | **已落地**（c28fe39c）：主 `VoidDistortion`，副 `RuneMandal` |
| 160 | 集体潜意识的低语 | Mind | ~~SoulChain / StarChart~~ → SoulChain / GlassShatter | 副跨系星图 | **已落地**（c28fe39c）：副 `GlassShatter`（Mind 副池碎玻璃） |
| 186 | 重力井 | Space | ~~VoidDistortion / RockSpikes~~ → VoidDistortion / GlassShatter | 副跨系岩刺（非中性件） | **已落地**（c28fe39c）：副 `GlassShatter`（Space 副池碎玻璃） |
| 224 | 岁月无声 | Time | ~~Hourglass / WorldTree~~ → Hourglass / VoidDistortion | 副跨系树 | **已落地**（b6b3a85b）：副 `VoidDistortion`（Time 副池） |
| 257 | 花海 | Life | HealingBloom / WorldTree | 与 261 撞脸；Life 池第三件毒花不贴花海 | **已解套**：261 生命之泉段3 升手绘 `gc_fountain_of_life`，257 保留程序化 Bloom/Tree 池件复用，不再分流 |
| 262 | 万物复苏 | Life | ~~WorldTree / HolyWheel~~ → WorldTree / SoulChain | 副跨系圣轮 | **已落地**（b6b3a85b）：副 `SoulChain`（Life 副池魂链） |
| 317 | 命运之轮 | Fate | ~~StarChart / ShockRings~~ → RuneMandal / ShockRings | 与 124 撞脸；"轮"语义星图不贴 | **已落地**（b017a305）：主 `RuneMandal`（轮盘符文），副 ShockRings 保留 |
| 351 | 电磁网 | Machine | ~~StormCloud / SoulChain~~ → StormCloud / GlassShatter | 副跨系链 | **已落地**（b6b3a85b）：副 `GlassShatter`（Machine 副池碎玻璃） |
| 381 | 归一 | Concept | ~~RuneMandal / WorldTree~~ → SealArray / StarChart | 副跨系树；与 387 撞脸 | **已落地**（42bac8fe）：主 `SealArray`（向心收拢），副 `StarChart` |
| 387 | 世界重写 | Concept | ~~RuneMandal / WorldTree~~ → GlassShatter / VoidDistortion | 与 381 撞脸；"改写崩解"曼陀罗不贴 | **已落地**（42bac8fe）：主 `GlassShatter`（碎裂重排），副 `VoidDistortion`（扭曲改写） |
| 392 | 万物归一 | Concept | ~~VoidDistortion / WorldTree~~ → VoidDistortion / HolyWheel | 副跨系树 | **已落地**（b6b3a85b）：副 `HolyWheel`（Concept 副池圣光轮） |

### 5.1 撞脸对处理顺序

1. **381 归一 ↔ 387 世界重写**（Concept，主副全同）：分流后 381 走封印阵收拢、387 走碎玻璃崩解，形态对立，优先处理。
2. **124 全知一瞬 ↔ 317 命运之轮**（跨 Perception/Fate，主副全同）：317 主转曼陀罗轮盘，124 副转碎玻璃。
3. **257 花海 ↔ 261 生命之泉**（Life，主副全同）：261 已升手绘 `gc_fountain_of_life`，257 解套保留程序化池件。

---

## 6. C 档：升 A 手绘（1 条）

| 编号 | 名称 | 系 | 状态 | 颜色 | 演出主 / 副 | Loop | 备货规格 |
|---|---|---|---|---|---|---|---|
| 261 | 生命之泉 | Life | Heal / Field / shield | 0x8FE0A8 → 0x9FE4B5 | HealingBloom / WorldTree | 一段 false、二段 false、三段 true | **已落地**（0125c3dc 素材 / 代码批）：`gc_fountain_of_life` 循环常驻 24 帧 / 24fps / Over / Additive，仅三段挂接；主题：清泉涌出、泉柱 + 环形水纹 + 上升治愈光点 + 花叶孢子，纯氛围无实体人物 |

### 6.1 手绘落地链路（沿用 A 类已闭环流程）

1. `image_gen` 透明底三关键帧（起幅薄泉 → 盛幅泉涌 → 回收凋零），落 `fx_work/fountain_of_life/raw/`，核验 alpha 透明占比与半透梯度。
2. `fx_normalize.py`（循环 `--loop`，Over / Additive）→ `fx_interpolate.py --frames 24` → 末帧复制首帧闭合（MAE=0）。
3. `framebook_map.json` 加 `"261": { "3": "gc_fountain_of_life" }`，重跑 `gen_fx.py / gen_fx_stage.py`。
4. 核验 Spec 三段 book 字段与 diff 范围，build 0 error、test 绿后素材批 + 代码批分批提交推送。

### 6.2 A 档手绘候选蓝图（5 条，池内无专属形）

> 帧书链路实证：层由 Pattern 决定（Wave/Field/Summon→Ground，Slash/Burst/Projectile→Top）；Blend 统一 Additive；仅三段挂接，`framebook_map.json` 编号 → `{"3": 帧书id}`；24fps、242 画布、Pivot 0.5/0.5、PPU64。帧型：爆发命中 16 帧单次 Loop=false；场域持续 24 帧循环闭合 Loop=true。下列帧数/图层为建议值，首条生产前可按实机调整。

| 编号 | 名称 | 系 / Pattern | 层 | 语义主题 | 配色（段1 → 段2/3 高光） | 帧型 | 拟目录 |
|---|---|---|---|---|---|---|---|
| 060 | 象踏 | Beast / Wave | Ground | 灵象虚影重踏落点，前倾下压、象鼻甩动，环形震波外扩，碎石尘烟翻涌，岩土灰暗 | 0x9A9AA8 → 0xA9A9B5 | **已落地**（5cdd038a 素材 / e7ff3461 代码）：`gc_elephant_stomp` 16 帧单次 Ground/Additive |
| 091 | 裂地击 | Body / Slash | Top | 斜向斩光劈裂地面，地缝绽开、碎石迸射，土褐黄 | 0xB89868 → 0xCEB065 | **已落地**（8e40e12b 素材 / 506b1895 代码）：`gc_earth_sunder` 16 帧单次 Top/Additive |
| 096 | 大地震 | Body / Wave | Ground | 大范围地裂起伏，多环尘烟碎石持续震颤，土黄褐 | 0xA88A68 → 0xB59B7E | **已落地**（9bcb645e 素材 / 2cb847d7 代码）：`gc_major_quake` 24 帧循环 Ground/Additive，首尾闭合 MAE=0 |
| 097 | 万钧 | Body / Burst | Top | 重压砸下地陷，碎石尘烟向上爆发翻卷，冷灰 | 0x8A8A98 → 0x9B9BA7 | **已落地**（468bb9ac 素材 / 3be878a9 代码）：`gc_heavy_smite` 16 帧单次 Top/Additive |
| 251 | 万藤 | Life / Field | Ground | 青绿卷须藤蔓蔓延缠绕，小叶卷须束缚，嫩绿 | 0x7FC890 → 0xA7D180 | **已落地**（3f347e33 素材 / a39f18c7 代码）：`gc_tangle_vines` 24 帧循环 Ground/Additive，首尾闭合 MAE=0 |

### 6.3 复核组升手绘落地（9 条，全 Field / Ground 24 帧循环）

> 出图标准：三关键帧保持同一形体轮廓与构图对齐，仅变亮度 / 内部细节密度 / 外扩幅度（同形体渐显渐隐）；半透明柔辉体积感，盘内间隙透明、不蒙底色；Blend Additive，24fps，首尾闭合 MAE=0，仅三段挂接。

| 编号 | 名称 | 系 / Pattern | 层 | 语义主题 | 配色（段1 → 段3 高光） | 落地帧书 |
|---|---|---|---|---|---|---|
| 156 | 幻觉 | Mind / Field | Ground | 紫雾扭曲旋涡 + 碎玻璃虚影环绕，迷离虚实 | 0x9A7FD8 → 0xBA9FB1 | **已落地**（a4998f24 素材 / 32c0da91 代码）：`gc_hallucination` 24 帧循环 Ground/Additive |
| 165 | 万物归心 | Mind / Field | Ground | 魂链光丝四周向心收拢成旋涡光核 + 淡圣光环 | 0xA898C8 → 0xB5A7D0 | **已落地**（8408b735 素材 / 830afdd3 代码）：`gc_minds_unite` 24 帧循环 Ground/Additive |
| 198 | 天地逆转 | Space / Field | Ground | 上下颠倒逆旋旋涡 + 冲击环外扩 + 虚空碎片 | 0x9A7FD8 → 0xA992DD | **已落地**（9820b481 素材 / 56182fd0 代码）：`gc_sky_turn` 24 帧循环 Ground/Additive |
| 226 | 逆流 | Time / Field | Ground | 沙漏光团逆螺旋回卷，金褐时光星点回流 | 0xC8B898 → 0xD9C685 | **已落地**（87146f53 素材 / 8efa7384 代码）：`gc_time_reverse` 24 帧循环 Ground/Additive |
| 253 | 菌毯 | Life / Field | Ground | 放射菌丝脉络铺地织网，孢子光点散布 | 0x8FC86A → 0xB2D166 | **已落地**（337549e3 素材 / d7f11875 代码）：`gc_fungal_mat` 24 帧循环 Ground/Additive |
| 259 | 生生不息 | Life / Field | Ground | 生命光垫上茎叶光丝萌发舒展，生机光点上浮 | 0x7FC890 → 0x92D0A0 | **已落地**（ce160c77 素材 / 6f4c4f4b 代码）：`gc_everlife` 24 帧循环 Ground/Additive |
| 297 | 万物终结 | Death / Field | Ground | 深渊裂隙裂开，碎屑凋零下沉，归寂暗紫幽辉 | 0x7A5AA8 → 0x8D72B5 | **已落地**（f7e27b88 素材 / 07a44c88 代码）：`gc_ending_all` 24 帧循环 Ground/Additive |
| 330 | 命运主宰 | Fate / Field | Ground | 命运星盘双层符文环 + 轨道丝线，执掌乾坤 | 0x8AA8E8 → 0x9BB5EB | **已落地**（a399c7c2 素材 / 53b96634 代码）：`gc_fate_master` 24 帧循环 Ground/Additive |
| 396 | 万物有价 | Concept / Field | Ground | 等价法则天平符文轮盘，两侧对称法则刻度 | 0xB48CD8 → 0xBF9DDD | **已落地**（41fbbc09 素材 / e1046fc7 代码）：`gc_equal_price` 24 帧循环 Ground/Additive |

---

## 7. 下一步建议顺序

1. B 档 11 条分流 + C 档 261 手绘 + A 档 Death 两条分流 + A 档 5 条手绘候选均已落地推送；257 花海随 261 手绘解套，保留程序化池件复用。
2. A 档 5 条手绘候选（§6.2 蓝图）已全部闭环：091 裂地击、060 象踏、096 大地震、097 万钧、251 万藤。
3. 原 9 条实机复核条目（156/165/198/226/253/259/297/330/396）已全部升手绘落地（§6.3），复核组清零。

---

## 附：30 条原始清单（条目源 art / sec 与演出 Spec 主/副对照）

| 编号 | 名称 | 系 | 状态 | 条目主 | 条目副 | 演出主 | 演出副 | 层 |
|---|---|---|---|---|---|---|---|---|
| 060 | 象踏 | Beast | stunned | RockSpikes | ShockRings | RockSpikes | ShockRings | A 待重判 |
| 091 | 裂地击 | Body | stunned | DebrisCone | RockSpikes | DebrisCone | RockSpikes | A 待重判 |
| 096 | 大地震 | Body | stunned | DebrisCone | ShockRings | DebrisCone | ShockRings | A 待重判 |
| 097 | 万钧 | Body | stunned | RockSpikes | DebrisCone | RockSpikes | DebrisCone | A 待重判 |
| 124 | 全知一瞬 | Perception | dodge | AtomArc | ShockRings | StarChart | ShockRings | B 分流 |
| 126 | 天地耳目 | Perception | dodge | WorldTree | StarChart | WorldTree | StarChart | B 分流 |
| 156 | 幻觉 | Mind | stunned | VoidDistortion | GlassShatter | VoidDistortion | GlassShatter | 升手绘 |
| 160 | 集体潜意识的低语 | Mind | rage | SoulChain | StarChart | SoulChain | StarChart | B 分流 |
| 165 | 万物归心 | Mind | stunned | AtomOrb | HolyWheel | SoulChain | HolyWheel | 升手绘 |
| 186 | 重力井 | Space | slowness | AtomFoldSeam | RockSpikes | VoidDistortion | RockSpikes | B 分流 |
| 198 | 天地逆转 | Space | stunned | AtomGravityLens | ShockRings | VoidDistortion | ShockRings | 升手绘 |
| 205 | 停秒 | Time | frozen | AtomRune | IceLotus | Hourglass | IceLotus | 例外保留 |
| 224 | 岁月无声 | Time | weakened | AtomTimeRipple | WorldTree | Hourglass | WorldTree | B 分流 |
| 226 | 逆流 | Time | dodge | AtomArc | StarChart | Hourglass | StarChart | 升手绘 |
| 251 | 万藤 | Life | ds_rooted | AtomVineWhip | SoulChain | WorldTree | SoulChain | A 待重判 |
| 253 | 菌毯 | Life | ds_rooted | PoisonBloom | WorldTree | PoisonBloom | WorldTree | 升手绘 |
| 257 | 花海 | Life | dodge | AtomHeartbeatRing | WorldTree | HealingBloom | WorldTree | B 分流 |
| 259 | 生生不息 | Life | shield | AtomVineWhip | HealingBloom | WorldTree | HealingBloom | 升手绘 |
| 261 | 生命之泉 | Life | shield | AtomHeartbeatRing | WorldTree | HealingBloom | WorldTree | C 升手绘 |
| 262 | 万物复苏 | Life | shield | AtomSporeCloud | HolyWheel | WorldTree | HolyWheel | B 分流 |
| 289 | 死亡领域 | Death | weakened | AtomSoulFlame | SoulLantern | AbyssRift | SoulLantern | A 待重判 |
| 291 | 万物凋敝 | Death | weakened | AtomSoulFlame | PoisonBloom | AbyssRift | PoisonBloom | A 待重判 |
| 297 | 万物终结 | Death | weakened | AtomSoulFlame | DebrisCone | AbyssRift | DebrisCone | 升手绘 |
| 317 | 命运之轮 | Fate | stunned | AtomConstellation | ShockRings | StarChart | ShockRings | B 分流 |
| 330 | 命运主宰 | Fate | stunned | AtomDiceMark | HolyWheel | StarChart | HolyWheel | 升手绘 |
| 351 | 电磁网 | Machine | stunned | StormCloud | SoulChain | StormCloud | SoulChain | B 分流 |
| 381 | 归一 | Concept | weakened | AtomCrack | WorldTree | RuneMandal | WorldTree | B 分流 |
| 387 | 世界重写 | Concept | stunned | AtomCrack | WorldTree | RuneMandal | WorldTree | B 分流 |
| 392 | 万物归一 | Concept | stunned | VoidDistortion | WorldTree | VoidDistortion | WorldTree | B 分流 |
| 396 | 万物有价 | Concept | weakened | AtomShard | HolyWheel | RuneMandal | HolyWheel | 升手绘 |
