# AI 特效生成协议 v1

> **给谁看**：把这份文档整份丢给任意 LLM，它就能产出可直接编译进游戏的超能特效参数。
> **核心分工**：AI 只填 **21 个字段** + **两行文案**；时序、粒子、配色、震屏、地形、残留、氛围**全部由确定性管线推导**，AI 不许自己编数值。
> **与《超能特效规划手册》的分工**：手册回答"该用哪个图元、什么场合用"，本协议回答"怎么把它填成能跑的数据"。选图元前先查手册第 1 节。

---

## 0. 三分钟跑通

```bash
# 1. 拿一条待填骨架（会自动列出该系可用图元）
python3 AbilitySystemDesign/ai_fx.py scaffold --series 机械 --tier 5

# 2. 把三行填进一个文件，例如 /tmp/new.txt

# 3. 校验：闭集、范围、语义、连带风险，一次全查
python3 AbilitySystemDesign/ai_fx.py check /tmp/new.txt

# 4. 预览：不写文件，直接看它会被推导成什么样（三段参数 + AI 演出提示词）
python3 AbilitySystemDesign/ai_fx.py preview --inline "<把 ROW 后面那行粘进来>" --series 机械

# 5. 落地：写入 data/、names3.txt、stage_desc3.txt，重跑管线，打印改动范围
python3 AbilitySystemDesign/ai_fx.py apply /tmp/new.txt --series 机械
```

`check` 退出码非 0 表示有错，脚本化调用可以直接拿它当门禁。

---

## 1. 数据流：谁决定什么

| 层 | 谁决定 | AI 能改吗 | 产物 |
|---|---|---|---|
| 21 字段（语义 + 图元 + 三个数值） | **AI** | ✅ | `AbilitySystemDesign/data/s*.txt` |
| 三段名、三段描述 | **AI** | ✅ | `names3.txt`、`stage_desc3.txt` |
| 五相位时序 | 管线（tier + pattern + duration 推导） | ❌ | `特效规格.json` |
| 粒子尺寸/透明度/寿命/自转/数量 | 管线（pattern 配方 × power × scale） | ❌ | 同上 |
| 三档配色 | 管线（一段本色、二段提亮、三段混金） | ❌ | 同上 |
| 震屏/击停/慢动作/镜头 | 管线（effect + pattern + tier） | ❌ | 同上 |
| 地形/残留/氛围 | 管线（art / costKind / series 查表） | ❌ | 同上 |
| 附加层图元与叠放序 | 管线（pattern 基础层 + 同系升级链） | ❌ | 同上 |
| 运行时 C# 表 | `gen_fx_stage.py` | ❌ | `Code/Combat/Fx/StageSpec/*.cs` |

管线顺序，**不可跳步、不可乱序**：

```
data/s*.txt ──gen_fx.py──> 特效规格.json ──gen_fx_stage.py──> StageSpec/*.cs ──> 编译
     │                                                       
     └──names3.txt / stage_desc3.txt──┘（二/三段名与描述）
```

> `rebalance_tiers.py` 只在**新增条目**时才需要，且会重排全系阶位，见 §9。

---

## 2. 三行输入

一个文件可以只放一条，也可以放多条；空行与 `#` 开头的行会被忽略。

| 前缀 | 格式 | 作用 |
|---|---|---|
| `ROW` | `ROW|21 个字段` | 能力本体。前缀可省略，裸 21 字段行同样接受 |
| `NAME` | `NAME|num|二段名|三段名` | 二/三段升华名 |
| `DESC` | `DESC|num|二段述|三段述` | 二/三段升华描述 |

- 三级前缀顺序无要求，但 `NAME`/`DESC` 的 `num` 必须能在同批 `ROW` 或既有数据里找到。
- 字段之间只能用**半角** `|`。全角 `｜`、制表符、全角空格都会被拒。

---

## 3. 21 字段规格

顺序固定，少一个就报错：

```
num|name|nameEn|mech|scene|cost|counter|note|effect|pattern|costKind|costVal|art|subArt|rgb|power|radius|duration|status|statusDur|tier
```

### 3.1 身份组

| 字段 | 规则 | 例 |
|---|---|---|
| `num` | 3 位数字。1~396 已占，**新增从 397 起**；1~396 内按 `(系序-1)×33+序号` 分配（331~363 = 机械系） | `331` |
| `name` | 一段本名，2~6 字最佳，上限 8。**禁止** `·` 或 `.` | `磁暴` |
| `nameEn` | 英文名，只用字母/数字/空格/连字符 | `Magnetic Storm` |

> 三段名不是 `原名·二段`。三段的语义是"同源深化"，见 §7。

### 3.2 语义组（决定质感，最该花时间）

| 字段 | 长度参考 | 必须包含 | 反例 |
|---|---|---|---|
| `mech` | 8~40 字 | **能力的边界**：只能做什么、不能做什么 | "操控火焰"（无边界） |
| `scene` | 10~60 字 | **一个具体动作 + 一个具体物件 + 一个反常细节** | "他释放了强大的火焰"（无物件） |
| `cost` | 8~40 字 | **可量化、可累积**的代价 | "消耗体力"（不可量化） |
| `counter` | 8~40 字 | **明确的失效条件**，能被人利用 | "怕水"（太笼统） |
| `note` | 8~32 字 | 一句**带反差**的判词 | "非常强大"（无反差） |

### 3.3 战斗语义组

| 字段 | 闭集 | 说明 |
|---|---|---|
| `effect` | 11 种，见 §4.2 | 决定震屏与击停 |
| `pattern` | 10 种，见 §4.1 | 决定层级、叠放序、时长档、尺寸模板 |
| `costKind` | 15 种，见 §4.3 | 决定地面残留 |
| `costVal` | 0.05~0.35 | 代价强度，越小越轻 |

### 3.4 表现组

| 字段 | 规则 |
|---|---|
| `art` | **主图元**，只能取 23 个 `Detailed*` 之一（§4.5）。它是能力的"姓氏"，三段全程不变 |
| `subArt` | **副图元**，同样取 `Detailed*`，可留空。它是"名字"，用来和同系其他条目拉开差异 |
| `rgb` | 一段主色，格式 `0xRRGGBB`，**不要写 `#`**。二三段由它自动提亮/混金 |

### 3.5 数值组（AI 唯一能调的三个手轮）

| 字段 | 范围 | 作用 | 选法 |
|---|---|---|---|
| `power` | 0.60~2.00 | 粒子尺寸整体倍率 | 按 §4.6 的阶位区间取，宁低勿高 |
| `radius` | 1.20~5.00 | 影响判定半径（世界单位） | 范围型 3~4.5，单体 1.2~2 |
| `duration` | 0.80~4.50 | 余韵时长基准 | 瞬时 2~3，领域 3~4 |

三者的下游影响不对称：`power` 改一次，三段粒子尺寸全变；`duration` 只改余韵，`radius` 不进演出参数。

### 3.6 状态组

| 字段 | 闭集 |
|---|---|
| `status` | `burning` `frozen` `poisoned` `stunned` `slow` `slowness` `weakened` `rage` `shield` `dodge` |
| `statusDur` | 0.5~5.0 秒 |
| `tier` | 1~9（F/E/D/C/B/A/S/SS/SSS） |

---

## 4. 闭集字典

> 以下值**逐字复制**，大小写敏感。拼错不会报"未知枚举"，会直接导致这句能力不播放。

### 4.1 pattern：10 种摆法

pattern 决定"这一招怎么摆"，**不决定用什么图元**（主图元永远取 `art`）。

| pattern | 基础层（固定） | layers | order | 释放/命中 | 尺寸模板 | 速度 | 自转 | 数量 |
|---|---|---|---|---|---|---|---|---|
| `Burst` | `Rings[0]` | Top, Ground | 30, 20 | 0.45 / 0.28 | 0.18→0.55 | — | 90 | 1 |
| `Projectile` | `Rings[0]` | Top, Ground | 32, 20 | 0.42 / 0.28 | 0.16→0.30 | 9 | 0 | 1 |
| `Beam` | `Rings[0]` | Top, Ground | 34, 20 | 0.28 / 0.28 | 0.18→0.12 | — | 0 | 1 |
| `Chain` | `Burst` `Zap` | Top, Top, Ground | 31, 30, 20 | 0.28 / 0.22 | 0.35→0.35 | — | 0 | 3 |
| `Field` | `subArt` | Ground, Top | 18, 24 | 0.60 / 0.30 | 0.28→0.34 | — | 12 | 1 |
| `Summon` | `subArt` `Rings[0]` | Ground, Top, Ground | 18, 30, 20 | 0.60 / 0.35 | 0.28→0.34 | — | 12 | 1 |
| `Attach` | 无 | Over | 26 | 0.60 / 0.20 | 0.35→0.35 | — | 25 | 1 |
| `Buff` | `Sparks` | Over, Top | 27, 28 | 0.50 / 0.30 | 0.20→0.45 | — | 40 | 5 |
| `Slash` | `Rings[0]` | Top, Ground | 33, 20 | 0.28 / 0.28 | 0.50→0.50 | — | 0 | 1 |
| `Wave` | `Rings[0]` | Ground, Ground | 22, 20 | 0.45 / 0.28 | 0.15→1.00 | — | 0 | 1 |

选法：

- **`Attach` 占 39%**（465/1188 段）——它只有一层（`Over`），永远不叠层、永远不截断，适合"作用于自身的状态"。
- **`Field` 是领域**：主体贴地，副图元在上层。想表达"一片区域持续存在"就用它。
- **`Wave` 的两层都在地面**，看起来像"从地面推出去"，不要用它做空中爆发。
- **`Chain` 天生 3 个基础层**，二段再加 2 层就会截断，是唯一会"二段就丢层"的 pattern。

### 4.2 effect：11 种，决定运镜

| effect | 基础震屏 | 是否可能击停 |
|---|---|---|
| `Damage` | medium | ✅（power ≥ 1.05 或 tier ≥ 7） |
| `Dot` | medium | ✅ |
| `Terrain` | heavy | ✅ |
| `Control` | light | ✅ |
| `Debuff` | light | ❌ |
| `Move` | light | ✅ |
| `Summon` | none | ✅ |
| `Utility` | light | ❌ |
| `Shield` `Buff` `Heal` | none | ❌ |

击停时长：0.08 秒基准，三段 0.10 秒；`Beam`/`Slash` 且 tier ≥ 7 时 0.14 秒。
慢动作：`Control`/`Move` 且 tier ≥ 6 时触发，三段 0.4x、二段 0.6x。

### 4.3 costKind：15 种，决定地面残留

| costKind | 残留 | costKind | 残留 |
|---|---|---|---|
| `BodyHeat` | `scorch` 焦痕 | `Soul` | `ash` 灰烬 |
| `Health` | `ember` 余烬 | `Sanity` | `crack` 裂痕 |
| `Blood` | `ember` | `Time` | `rune_glow` 符文辉光 |
| `Lifespan` | `ash` | `Freedom` | `crack` |
| `Memory` | `ash` | `Identity` | `crack` |
| `Emotion` | `rune_glow` | `None` | `ember` |
| `Sense` | `rune_glow` | `Fate` | `rune_glow` |
| `Environment` | `water_stain` 水渍 | | |

残留是"能力留下的痕迹"，所以 `Sanity`（精神代价）对应裂痕、`Emotion`（情绪代价）对应符文辉光——**代价类型决定痕迹形状**，这是本模组的一条美学约定，别随便换。

### 4.4 status：10 种

`burning` 燃烧｜`frozen` 冰冻｜`poisoned` 中毒｜`stunned` 眩晕｜`slow` 减速｜`slowness` 减速（旧键，保留兼容）｜`weakened` 虚弱｜`rage` 狂暴｜`shield` 护盾｜`dodge` 闪避

`slow` 与 `slowness` 是历史遗留的两个键，新条目**一律用 `slow`**。

### 4.5 art：23 个主图元

| 键 | 中文 | 地形 | 惯用系 |
|---|---|---|---|
| `DetailedFireVortex` | 火旋 | `Magma` 熔岩 | 元素、机械 |
| `DetailedIceLotus` | 冰莲 | `Frost` 冰封 | 元素 |
| `DetailedStormCloud` | 雷云 | `Scorch` 焦土 | 元素、机械、心智 |
| `DetailedWaterSpout` | 水柱 | `Flood` 水淹 | 元素 |
| `DetailedWindCyclone` | 风旋 | `Furrow` 沟壑 | 元素、兽化 |
| `DetailedRockSpikes` | 岩刺 | `Crater` 坑洞 | 元素、肉身 |
| `DetailedMetalLotus` | 金属莲 | `Crater` | 肉身、机械 |
| `DetailedWorldTree` | 世界树 | `Furrow` | 生命 |
| `DetailedHolyWheel` | 圣轮 | `Scorch` | 心智、生命 |
| `DetailedAbyssRift` | 深渊裂隙 | `Crater` | 死亡、心智 |
| `DetailedVoidDistortion` | 虚空扭曲 | `Crater` | 空间、心智 |
| `DetailedSoulLantern` | 魂灯 | 无 | 死亡 |
| `DetailedBloodMoon` | 血月 | `Scorch` | 兽化、肉身 |
| `DetailedTimeHourglass` | 时之沙漏 | 无 | 时间 |
| `DetailedStarChart` | 星图 | 无 | 感知、命运 |
| `DetailedSoulChain` | 魂链 | `Crater` | 心智、兽化 |
| `DetailedCompositeShockRings` | 复合冲击环 | `Quake` 震裂 | 通用（纯力量） |
| `DetailedPoisonBloom` | 毒华 | `Corrode` 腐蚀 | 生命、兽化 |
| `DetailedHealingBloom` | 愈合之花 | 无 | 生命 |
| `DetailedRuneMandal` | 符文曼陀罗 | 无 | 概念、命运 |
| `DetailedSealArray` | 封印阵 | 无 | 概念、空间 |
| `DetailedGlassShatter` | 碎晶 | `Crater` | 概念、肉身 |
| `DetailedDebrisCone` | 碎屑锥 | `Crater` | 肉身、机械 |

"惯用系"不是限制，是**读者预期**。跨系借用会读成"另一个东西"，例如给时间系配火旋，玩家第一眼会以为那是火系能力。

### 4.6 rgb：一段主色

- 格式 `0xRRGGBB`。语义色优先：火 `0xFF6B2A`、冰 `0x8FD8FF`、雷 `0x8FB6FF`、木 `0x6FD08C`、死 `0xB48CD8`。
- 二三段自动推导，**AI 不要填三档色**：
  - 二段 = 一段向白提亮 ×1.15
  - 三段 = 二段再混 20% 金色 `0xFFD700`（满阶段不混金）
  - 高光 = 主色提亮 ×1.32；边缘 = 蓝通道 +36、红绿 ×0.94

---

## 5. 派生规则

> AI 不填这些，但**必须知道后果**，否则会出现"改了图元却不知道为什么地面变成岩浆"。

### 5.1 时序

```
起手 = [0.04,0.05,0.06,0.07,0.08,0.09,0.10,0.11,0.12][tier-1] × tmul
蓄力 = (0.08 + 0.015 × tier) × tmul
释放 = pattern.释放 × tmul
命中 = pattern.命中 × tmul
余韵 = clamp(duration × 0.35, 0.20, 0.80) × tmul
tmul = 1.0 / 1.4 / 1.8（一/二/三段）
```

三段总时长约为一段的 1.8 倍，这是"规模感"的主要来源，不需要 AI 额外调。

### 5.2 粒子

```
尺寸0 = pattern.尺寸0 × power × scale
尺寸1 = pattern.尺寸1 × power × scale
寿命 = (Field/Summon/Attach) ? max(0.6, duration) × tmul : (释放 + 命中) × tmul
自转 = pattern.自转 × (1 + 0.2 × 段序)
透明度 = 0.95 → 0.0（恒定）
```

`power` 是唯一能整体放大/缩小粒子的手轮。

### 5.3 三段

| | 一段 | 二段 | 三段 |
|---|---|---|---|
| 阶位 | tier | tier+1 | tier+2（封顶 9） |
| 规模 | ×1.00 | ×1.35 | ×1.70 |
| 时长 | ×1.00 | ×1.40 | ×1.80 |
| 配色 | 本色 | 提亮 | 提亮+混金 |
| 附加层 | pattern 基础 | +同系升级图元 +`RuneRing` | +顶点图元 +`DivineCircle` |

满阶（`tier + 2 > 9`）时：规模改为 ×1.25 / ×1.45，不混金，三段不再叠顶点图元——形态"固化"在 SSS 级。

### 5.4 环境

| 来源 | 映射 |
|---|---|
| `art` → 地形 | 见 §4.5。非 `Damage`/`Dot`/`Terrain`/`Control` 的一段**不破坏地形** |
| `costKind` → 残留 | 见 §4.3 |
| 系 → 氛围 | 元素/生命 `sparks_air`｜兽化/时间 `mist`｜肉身/机械 `embers_float`｜感知/死亡 `soul_wisp`｜心智/空间/命运/概念 `void_warp` |

### 5.5 ⚠ 附加层截断：前 3 层之后不播

运行时 `SpawnExtras` 取 `min(3, extras.Length)`。实测 **395/1188 段（33%）附加层超过 3 个**，其中**三段 380/396 条（96%）超标**。

被丢掉的第 4 层：`DivineCircle` 139 次、`Burst` 54 次、同系升级图元若干；第 5 层几乎全是 `DivineCircle`（172 次）。

> **也就是说：三段的神圣法阵，绝大多数从来没被播出来过。** 这是当前"三段不够神"的物理原因之一，已登记在 `文档地图.md` 的不一致清单。协议层面无法绕过（顺序由 pattern + 升级链决定），AI 只能通过减少附加层来规避——选基础层少的 pattern（`Attach` 1 层、`Burst` 2 层），或接受截断。

`preview` 会对超限段打印 `⚠ 第 N 段附加层 X > 3`。

---

## 6. 校验清单

`ai_fx.py check` 的判定与这张表一一对应。

### ERROR（阻断，必须改）

| 检查 | 说明 |
|---|---|
| 字段数 = 21 | 少了最常见的是 `note` 或 `costVal` |
| 无全角 `｜` / 制表符 / 空字段 | 中文输入法粘贴的常见事故 |
| `num` 3 位、批次内唯一 | |
| `effect`/`pattern`/`costKind`/`status` 在闭集内 | |
| `art` 在 23 个 `Detailed*` 内 | `SubArt` 同理；写 `DivineVision` 会被降级为"无副图元" |
| `rgb` = `0x` + 6 位十六进制 | `#RRGGBB` 会被拒 |
| `power` 0.60~2.00｜`radius` 1.20~5.00｜`duration` 0.80~4.50｜`costVal` 0.05~0.35｜`statusDur` 0.50~5.00 | |
| `tier` 1~9 | |
| `name` ≤ 8 字且不含 `·` | |
| `mech`/`scene`/`cost`/`counter`/`note` 非空 | |
| `DESC` 每条 ≥ 20 字，二段 ≠ 三段 | |

### WARN（可跑，但要确认）

| 检查 | 含义 |
|---|---|
| `num` 已存在 | apply 会**覆盖**原条目 |
| `pattern × effect` 组合在 396 条里没出现过 | 可能是笔误，也可能是新玩法 |
| `art` 该系从未用过 | 跨系借用，注意读者预期 |
| `status` 是减益却配了 `Heal`/`Shield`/`Buff` | 语义冲突 |
| `power` 超出该阶位区间 | rebalance 时会抬/降阶 |
| `subArt == art` | 副图元形同虚设 |
| 文本长度偏离参考区间 | 过短显得敷衍，过长塞不进单位窗 |

---

## 7. 语义五句：质感真正的来源

特效参数只决定"看起来多响"，决定"像不像一个真能力"的是这五句。

### 公式

```
mech    = 【只能/必须】+ 对象 + 【不能】+ 例外
scene   = 主体动作 + 具体物件 + 反常细节（一个能被拍下来的镜头）
cost    = 代价 + 累积方式（越用越怎样）
counter = 一个具体的、可被对手利用的失效条件
note    = 反差判词（强与弱、得与失在同一句里）
```

### 正例（来自现有 396 条）

> `mech`：只能点燃曾燃烧过的东西——灰烬、余温、余烟，全新物体上一星火也点不着
> `scene`：他搓了搓手，那盆早冷透的炭火，从最深的灰底重新透出一点红，像记起一件旧事
> `cost`：每点一次体温流失一分，越来越畏寒，最终永远比常人低一度
> `counter`：从未受热的新物对他而言就是石头；把他丢进冰窖，他连自己都暖不回来
> `note`：最擅长纵火的人，反倒最怕冷

### 反例与改法

| 反例 | 问题 | 改法 |
|---|---|---|
| `mech`：控制火焰 | 无边界，等于没说 | 加"只能/不能"："只能推动已经存在的火，点不着新的" |
| `scene`：他释放出强大的火焰 | 无物件、无细节 | 换成一个可拍镜头："他指尖一弹，灶膛里的火苗整根立起来，像被线提着" |
| `cost`：消耗精神力 | 不可量化 | "每维持一秒，忘记一个近期记忆，先丢的是名字" |
| `counter`：怕水 | 太笼统 | "水泼到火上是火在退，不是水在灭——他把火挪走，但水渍永远留在地上" |
| `note`：非常强大 | 无反差 | "他烧得越旺，越像个快熄的人" |

---

## 8. 完整示例：从需求到落地

**需求**：机械系，B 级，电磁囚笼，控制向，要有"压制"的手感。

### ① 骨架

```bash
python3 AbilitySystemDesign/ai_fx.py scaffold --series 机械 --tier 5
```

输出（已填入答案）：

```
ROW|397|电磁囚笼|Faraday Cage|生成封闭电磁场，场内金属与雷系能力被压制|他五指一收，半空炸开的雷光像被按进一个看不见的笼子，瞬间哑火|维持笼体时神经持续过载，用后耳鸣数日、反应变慢|绝缘体不受影响；脱离磁场范围立刻失效|他造出了囚禁雷霆的笼子，代价是自己的神经先被电哑|Control|Field|Sanity|0.14|DetailedStormCloud|DetailedMetalLotus|0x8FB6FF|1.20|3.60|2.80|stunned|2.80|5
NAME|397|雷狱锁链|万雷天牢
DESC|397|笼体从"压制"变成"收割"：场内每件金属都成了引雷的尖端，敌人越多落雷越密；代价是他必须站在原地维持场域，等于把自己钉在雷击中心|他不再造笼子，而是让整片天空成为笼子——雷落向"被电磁标记的一切"，包括他自己；代价是每次全力施为都会永久烧掉一段神经
```

### ② 校验

```
✅ 3 项：通过
```

### ③ 预览（这就是 AI 该看的那张表）

```
397  电磁囚笼 ｜机械系｜Field｜B级
段    阶位   主/副图元                  辅助层                    规模×时长
一段   B级    StormCloud / MetalLotus  MetalLotus                ×1.00 / ×1.00
二段   A级    StormCloud / MetalLotus  MetalLotus|SealArray|R…   ×1.35 / ×1.40
三段   S级    StormCloud / MetalLotus  MetalLotus|SealArray|R…   ×1.70 / ×1.80

段    时序 起/蓄/放/中/余 = 总        粒子 尺寸→ 寿命     运镜/环境
一段  0.08/0.15/0.6/0.3/0.8=1.93   0.34→0.41 2.8s   light | Scorch/crack/embers_float
二段  0.11/0.21/0.84/0.42/1.12=2.7 0.45→0.55 3.92s  light | Scorch/crack/embers_float
三段  0.14/0.27/1.08/0.54/1.44=3.47 0.57→0.69 5.04s  medium| Scorch/crack/embers_float
```

三段因 `Field` 基础层 + 升级链共 5 层，第 4、5 层不播（§5.5）。

### ④ 落地

```bash
python3 AbilitySystemDesign/ai_fx.py apply /tmp/new.txt --series 机械
```

```
  追加 397 → data/s11_mechanical.txt
  追加 397 → names3.txt
  追加 397 → stage_desc3.txt
⚠ 新增条目 397 只生成了演出规格；图鉴与技能表尚未注册。
▶ 重跑生成管线…
▶ 改动范围： M data/s11_mechanical.txt  M StageSpec/AbilityCodexFxSpecData.Machine.cs
```

### ⑤ 进游戏验收

`Shift + G` 打开特效图库 → 页签 2「超能演出」→ 按 num 找到 397 → 三段逐段播放。

> 注意：这个窗口是 **IMGUI 2D 模拟**，只贴图 + 变透明度，看不到 additive 叠加、色温三段、贴地冲击环。要验收真实质感，必须在世界里打一场。

---

## 9. 两条路径：改写 vs 新增

| | 路径 A：改写 | 路径 B：新增 |
|---|---|---|
| 做法 | 保留 `num`，只改表现列（`art`/`subArt`/`rgb`/`power`/`radius`/`duration`/`pattern`/`status`/`statusDur`） | 用 397+ 的 `num` 写入同系文件 |
| 管线 | `gen_fx` → `gen_fx_stage` | 同上，另需图鉴注册 |
| 影响面 | 该条 3 段（实测 9 行 C#） | 该条 3 段 + 图鉴/技能表 |
| 风险 | 无结构风险 | `rebalance_tiers.py` 会重排**全系 33 条**的阶位；新增第 34 条不在配比表内，会保留手填 `tier` 而破坏 4/4/4/4/4/4/3/3/3 分布 |
| 图鉴 | 已存在，无需处理 | **未自动注册**，需跑 rebalance 或手工追加 `AbilityCodexEntry` |
| 适用 | 调手感、换图元、试配色 | 真正增加一条新能力 |

**建议**：AI 批量产出时走路径 A——把"新想法"落到现有 396 个槽位里，风险为零、可立即验收。确实要扩容再走 B，且必须人工过一遍 `rebalance_tiers.py` 后的全系 tier diff。

---

## 10. 给 LLM 的 prompt 模板

### System

```
你在为一个 WorldBox 模组编写超能特效参数。严格按《AI 特效生成协议》输出，不要解释、不要注释、不要 Markdown 代码块外的文字。

硬规则：
1. 只输出三行，前缀固定：ROW| / NAME| / DESC|
2. ROW 后面必须恰好 21 个字段，用半角 | 分隔，顺序不可变
3. 所有枚举值逐字复制文档 §4，不得改写或翻译
4. art 只能取 §4.5 表里的 23 个键之一
5. rgb 写成 0xRRGGBB，不要 #
6. 不要自己编时序、粒子、配色数值——那些由管线推导
7. mech 必须写出"只能做什么/不能做什么"；cost 必须可累积；counter 必须可被对手利用
8. 二段名/三段名是同源深化，禁止使用 · 后缀
```

### User

```
需求：{系列}系，{阶位} 级，主题「{一句话}」，倾向 {effect}，{风格补充}。
该系可用主图元：{scaffold 输出的列表}。
请输出 ROW / NAME / DESC 三行。
```

### 自检回路（强烈建议）

```
把输出写入 /tmp/x.txt，依次执行：
  python3 AbilitySystemDesign/ai_fx.py check /tmp/x.txt --series {系列}
  python3 AbilitySystemDesign/ai_fx.py preview  （或 preview --inline）
若 check 报错，按提示改；若 preview 出现「附加层 > 3」而你希望该层可见，换基础层更少的 pattern。
最多迭代 3 轮，仍不过就报告失败原因，不要伪造通过。
```

---

## 11. 故障对照表

| 现象 | 原因 | 处理 |
|---|---|---|
| apply 后 C# 没变 | 只改了 `ai_prompt` 相关字段（如文案），数值未动 | 正常，看 `git status` 是否只有 JSON |
| 图鉴里找不到新条目 | 路径 B 未注册 `AbilityCodexEntry` | 跑 `rebalance_tiers.py` 或手工追加，见 §9 |
| 能力完全不放特效 | `art` 拼错 / `pattern` 不在闭集，spec 查不到 | 跑 check |
| 地面变成岩浆 | `art` 是 `DetailedFireVortex`，地形由它推导 | 换图元，或改 `effect` 为非破坏类 |
| 三段没有神性法阵 | 附加层第 4 位起被截断（§5.5） | 选基础层少的 pattern；或接受 |
| 特效很平、没质感 | 图库窗口是 2D 模拟，看不到 additive/色温 | 进世界里实打 |
| 改完名后二段还叫旧名 | `NAME` 行缺失或 num 不匹配 | 补 `NAME|num|二段|三段` |
| 同系两条看起来一样 | 主图元相同、`subArt` 也相同 | 拉开 `subArt`，主图元是姓氏、副图元才是名字 |

---

## 12. 边界：本协议不管什么

| 不管 | 原因 | 该找谁 |
|---|---|---|
| 生成贴图/手绘图 | 文本模型画不了图 | 见规划手册附录 A 的外部 PNG 契约 |
| 新增图元键 | 需要改 `AbilityCodexArt.Resolve` 与 `CombatFxArt` | 手工改 C# |
| 改 pattern 配方 | 会改所有 1188 段的手感 | 改 `gen_fx.py` 的 `PATTERN_RECIPE` |
| 改渲染管线（additive/闪白/拖尾） | 属引擎层，需实机调试 | `CombatFxCore.cs` |
| 图鉴 UI 排版 | 与本协议无关 | `Code/UI/AbilityCodexPanel.*` |
| 平衡（伤害数值） | 这里只管演出 | `rebalance_tiers.py` + 技能表 |
