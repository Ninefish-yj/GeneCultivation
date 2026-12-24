# 其余 126 条超能 · 技巧规格编写规范（子任务共用）

目标：为每一条超能（sprite_010 ~ sprite_134，共 125 条；sprite_135 焚世样板已完成，不要改）编写技巧规格 JSON。
每条技巧 = 1 条数据行（名称/描述/数值/状态）+ 1 个专属像素特效配方（母题/变体/参数/配色）。
最终由 `tools/gen_tech_126.py` 统一生成 C# 代码与 `tech_roster.json`，**子任务只写自己的 spec JSON，不要改任何 C# 代码，不要运行生成脚本，不要 git 操作**。

## 1. 输出

- 写入：`verification/ability/techspec/batch_<NN>.json`（NN 即输入批次号，两位补零）。
- 结构：
```json
{
  "entries": [
    {"entry": "sprite_010", "techniques": [ { ...技巧1... }, { ...技巧2... } ]},
    ...
  ]
}
```
- 输入文件：`verification/ability/techspec/_input_batch<NN>.json`，其中每个条目的 `techCount` 就是必须写的技巧条数（严格等于，不能多不能少）：
  - F/E/D（1~3 品）：2 条（普攻起手 + 特征技）
  - C/B（4~5 品）：3 条（普攻起手 + 特征技 + 变化技）
  - A/S（6~7 品）：4 条（普攻起手 + 特征技 + 控制/位移技 + 护体/终结技）
  - SS/SSS（8~9 品）：5 条（普攻起手 + 特征技 + 控制技 + 身法/护体技 + 终结技）
- 注意：品阶 `quality` 已按「同链最高阶」在输入里算好，直接照抄使用。
- 命名：
  - `suffix`：小写蛇形拼音，必须以该超能名的拼音开头（如 灯芯 → `dengxin_huo`），全局唯一（批内自查；同批不要重复），长度 4~40，字符 `[a-z0-9_]`。
  - `name`：`<超能名>·<2~4 字后缀>`，如 `灯芯·引火`。每条技巧名必须唯一（前缀是超能名，后缀在本超能内不要重复；不要与九律现有 56 条技巧重名）。
  - `nameEn`：`<EntryNameEn>: <2~3 words>`。
  - `desc`：20~45 个汉字，一句有画面感的说明；要体现该超能设定（机制/状态/场景），不写数值、不加引号、不换行。
  - `role`：`普攻起手` / `特征技` / `变化技` / `控制技` / `身法技` / `护体技` / `终结技` 之一。
  - `motif`（纯文本，可选）：一句话描述该招动作意象（给事实源存档用，可复用 desc）。

## 2. 每条技巧的数据字段（全部必填，除 status 可 null）

| 字段 | 取值 |
|---|---|
| `kind` | `Melee` / `Ranged` / `Field` / `Summon` / `Boon` / `Hex` / `Mobility` / `Oracle` |
| `effect` | `Damage` / `Dot` / `Heal` / `Shield` / `Buff` / `Debuff` / `Control` / `Summon` / `Move` / `Terrain` / `Utility` |
| `pattern` | `Burst` / `Projectile` / `Field` / `Beam` / `Chain` / `Slash` / `Wave` / `Summon` / `Attach` / `Buff` |
| `status` | `burning` / `poisoned` / `frozen` / `stunned` / `slowness` / `shield` / `rage` / `dodge` / `weakened` / `slow` / `ds_rooted` 或 `null` |
| `statusDur` | 有 status 时：`pattern=="Field"` 必须 1.0~4.0；其余 0.5~12.0。无 status 填 0 |
| `status` 约束 | `pattern=="Field"` 的 status 只能用 0.5~4.0（引擎 clamp）；状态要贴合机制（火系多为 burning；护体用 shield；增益用 rage/dodge；控制用 stunned/slow/slowness/weakened/ds_rooted） |
| `tier` | 1~6 整数，`= min(entry.tier, 6)`（同一超能各招一致即可） |
| `realm` | 1~13 整数，`= entry.tier`（境界门槛） |
| `cost` | 照抄条目的 CostKind 去掉 `AbilityCostKind.`：`None` / `Soul` / `Health` / `Lifespan` / `BodyHeat` |
| `costValue` | `cost=="None"` 必须 0；否则 >0 且 ≤0.5（建议：普攻 0.5~0.7×条目值，特征 0.6~0.8×，控制/变化 0.7~0.9×，身法/护体 0.5~0.7×，终结 0.8~1.0×，保留 2 位小数） |
| `cooldown` | 普攻 3~5；特征 8~12；变化 8~12；控制 10~14；身法/护体 10~16；终结 16~24（同超能内要有差异，不要全相等） |
| `power` | 无状态伤害技 ≥0。普攻 0.75~0.9×条目 power；特征 0.7~0.95×；控制 0.6~0.85×；身法/护体 0.5~0.75×；终结 1.0~1.18×（上限 3.6）；保留 2 位小数 |
| `radius` | 1.2~7.0。普攻≈条目 radius−0.3；特征/终结≈条目 radius+0.4~0.8；身法/护体≈−0.4；保留 2 位小数 |
| `duration` | 普攻 0.6~2.5；特征 2~5；变化 2~4；控制 1.5~3.5；护体 2.5~6；终结 3~5 |
| `rgb` | `#RRGGBB`，贴近条目 Rgb 但可微调（更亮/更红/更金），**必须暖色系且 R≥G≥B**（不要偏蓝、不要灰蓝）。 |
| `art` / `art2` | 直接照抄条目的 `art` / `art2`（输入里已有） |
| `anchor` | 可选：`Self`（自身增益/护体/身法）、`Ground`（地面场域/铺场）、`Target`（其余）；不填由生成器按 kind/pattern 自动判定，建议按语义显式填写 |

各角色建议组合（让同一超能的技巧有分工差异）：
- **普攻起手**：`effect=Damage`；近战系（条目 pattern 为 Slash/Burst/Attach）用 `kind=Melee` + `pattern=Slash` 或沿用条目 pattern；远程系用 `kind=Ranged` + `pattern=Projectile/Beam/Chain/Wave`。带条目状态（status=条目 status，statusDur 2.5~4）。
- **特征技**：体现该超能核心设定：延续条目 pattern/effectKind（Field→Field；Summon→Summon；Buff→Boon/Buff；Attach/Debuff→Hex/Attach；Damage+Burst→Field 或 Burst 或 Dot）。status 用条目状态。
- **变化技 / 控制技**：`kind=Hex`，`effect=Control` 或 `Debuff`，pattern 用 Attach/Burst/Field/Chain；status 用 stunned/slow/slowness/weakened/ds_rooted（或条目状态）。
- **身法技**：`kind=Mobility`，`effect=Move`，pattern=Wave/Burst，status=dodge 或 null，anchor=Self。
- **护体技**：`kind=Boon`，`effect=Shield/Buff/Heal`，pattern=Buff，status=shield/rage（或条目状态），anchor=Self。
- **终结技**：`kind=Ranged/Field/Summon`，`effect=Damage`，pattern=Burst/Field/Summon，power/radius/cooldown 取上限，status=条目状态（3~5s；Field 则 ≤4）。

## 3. 特效配方 `fx`（每条技巧必须有，且同超能内各招不同母题/不同变体）

```json
"fx": {"motif": "Field", "variant": 5, "radius": 58, "spread": 0.5, "tilt": 0, "count": 8, "hitU": 0.34, "dur": 2.6, "accent": 2, "alt": false}
```
- `motif` 20 选 1（见下表）。`variant` 0~5 必须与下表变体含义对应。
- `radius` 30~68（生成器会按画布安全边自动 clamp，不必担心轻微越界）。
- `hitU` 0.30~0.58（命中/发力拍占总时长比例；起手快的 0.32~0.42，蓄势重的 0.46~0.55）。
- `dur` 1.4~3.4（秒）。
- `spread` 0.3~1.2（张角/扩散；不需要就填 0.5~0.7）。
- `tilt` −20~20（度；多数 0，斜斩/斜落/斜冲可用 ±10~20）。
- `count` 4~14（火舌/柱/雨滴/碎芒数量）。
- `accent` 0~3（余韵：0 无 / 1 烟 / 2 余烬 / 3 烟+余烬）；`alt` 默认 false（Dash 反向/个别对称变体可 true）。
- **去重**：同一超能内每条技巧的 `(motif, variant)` 不要重复；同一批次里同一 `(motif, variant)` 尽量不超过 3 次；形状要与语义相符（刀用 Slash，弹用 Projectile，墙用 Wall，护盾用 Shield，场域用 Field，牢用 Cage，召唤用 Summon，位移用 Dash，天降用 Rain，回复用 Heal，标记/诅咒用 Mark，咆哮用 Roar，漩涡用 Vortex，光环/终极用 Corona，光束/吐息用 Beam，连锁/蛇/鞭用 Chain，爆发用 Burst，气浪用 Wave，突刺/穿刺用 Thrust，增益气场用 BuffAura）。
- **允许（鼓励）**：同一超能不同技巧选不同母题/变体，体现分工（如 普攻=Projectile#1、特征=Field#5、控制=Cage#4、护体=Shield#4、终结=Corona#5）。

### 母题与变体对照表（必须严格按此选 variant）

| motif | 中文语义 | variant 0..5 含义 |
|---|---|---|
| Slash | 斩击弧刃 | 0 横斩 / 1 上挑 / 2 下劈 / 3 双连斩 / 4 交叉X斩 / 5 回旋斩 |
| Thrust | 突刺贯穿 | 0 单刺 / 1 三连刺 / 2 钻旋刺 / 3 重刺+冲击环 / 4 贯穿后内爆 / 5 连刺雨 |
| Projectile | 投射弹道 | 0 弧抛弹 / 1 平直快矢 / 2 重弹 / 3 散弹三颗 / 4 钩弧弹 / 5 天落弹 |
| Burst | 爆裂 | 0 地爆 / 1 空爆 / 2 内缩后爆 / 3 双响 / 4 地裂喷发尖刺 / 5 连环三点爆 |
| Shield | 护体 | 0 泡罩 / 1 鳞甲叠片 / 2 披风回旋 / 3 旋环屏障 / 4 双层壳 / 5 双翼收拢 |
| BuffAura | 增益气场 | 0 余烬升腾 / 1 冠形光环 / 2 心脉双拍 / 3 热浪竖纹 / 4 符环托升 / 5 翼光 |
| Field | 地面场域 | 0 外环+沿环火舌 / 1 火池 / 2 三重环 / 3 旋涡场 / 4 三层叠场 / 5 裂网+喷口 |
| Cage | 牢笼封锁 | 0 四柱+顶环 / 1 六柱 / 2 穹顶网格 / 3 锁链柱 / 4 收拢火墙 / 5 四角火柱横梁 |
| Chain | 连锁/蛇形 | 0 折线连锁 / 1 蛇形缎带 / 2 缠身收束 / 3 多目标三连跳 / 4 长鞭甩击 / 5 巨口合拢 |
| Beam | 光束/喷射 | 0 细束 / 1 锥形喷射 / 2 扫射 / 3 双叉 / 4 洪流粗束 / 5 炉喉大锥 |
| Wave | 冲击波 | 0 单月牙波 / 1 三重波 / 2 地面波纹 / 3 热浪竖层 / 4 冲击推动尘 / 5 海啸巨浪 |
| Dash | 位移残影 | 0 前冲 / 1 斜步 / 2 后撤 / 3 闪现 / 4 跃起 / 5 折线冲刺 |
| Rain | 天降 | 0 疏落火雨 / 1 陨星齐落 / 2 天柱 / 3 灰烬飘落 / 4 密火雨 / 5 天炉巨柱 |
| Heal | 回复 | 0 聚拢光粒 / 1 暖光绽放 / 2 左右合缝 / 3 聚烬+脉冲 / 4 暖柱回春 / 5 安神涟漪 |
| Mark | 标记/诅咒 | 0 烙印环 / 1 菱形目印 / 2 锁标记 / 3 焦痕烙 / 4 暗涌 / 5 三叉叠印 |
| Roar | 咆哮/音波 | 0 锥形声浪 / 1 环形声浪 / 2 冲天啸 / 3 钟鸣 / 4 三连扇形 / 5 震地咆哮 |
| Vortex | 漩涡 | 0 火龙卷 / 1 滚轮 / 2 轨道环 / 3 地面漩涡 / 4 火轮环 / 5 气旋柱 |
| Summon | 召唤法阵 | 0 法阵+余烬柱 / 1 爪击 / 2 蛇形升起 / 3 凤翼 / 4 龙口 / 5 炉形 |
| Wall | 焰墙/焰幕 | 0 火幕 / 1 炉壁 / 2 烟幕 / 3 热屏障 / 4 环墙 / 5 栏栅 |
| Corona | 炽冠/光环 | 0 烈日盘 / 1 冠环 / 2 浮环 / 3 天顶白闪 / 4 三重晕 / 5 蚀环 |

## 4. 质量要求

- 中文文案要贴合该超能条目里的 `mech`（机制）、`scene`（场景）、`counter`（克制）与 `art`/`art2`，不要写成通用模板句。例如 灯芯：微弱但能借风引火；纸烬：烧过之后只剩一碰就散的灰片。
- 同一超能的各条技巧要有明确「动作分工」：普攻轻快、特征显机制、控制束缚、护体/身法自保、终结压轴。
- 不要出现英文引号/反斜杠/换行；desc 用中文标点。
- 写完后自检：`python3 -c "import json;d=json.load(open('<你的文件>'));print(len(d['entries']), sum(len(e['techniques']) for e in d['entries']))"`，确保条目数、技巧总数与输入文件的 `techCount` 总和一致，suffix/name 在文件内不重复。
- 完成后回报：文件绝对路径、条目数、技巧总数、每条的 `超能id→[技巧名(母题#变体)]` 清单（简短）。