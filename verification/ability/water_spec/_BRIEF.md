# 水系 120 条同源超能 · 内容规格编写说明（子代理用）

## 你要做什么
为分配给你的**若干条水系超能**（`verification/ability/water_spec/roster.json` 里已定死 id/名字/品质/tier/chain）编写
「条目文案 + 每条超能的技巧规格」，写成一个独立 JSON 文件 `verification/ability/water_spec/batch_XX.json`。
主流程会把你的 JSON 生成 C# 数据（图鉴条目 / 技巧行 / 特效 / 领域 / 图标），所以**你的产出必须严格合法**。

- 只能读写自己的 `batch_XX.json`（以及读 `roster.json` / `batch_01.json` / `tools/check_water_spec.py`）。
- **不要碰 git**；不要改任何 C# / 别的 batch 文件。
- 完成后跑自检直到 errors=0、warnings 尽量=0：
  `python3 tools/check_water_spec.py batch_XX.json`

## 文件格式
```json
{
 "batch": XX,
 "entries": [
  {
   "entry": "sprite_154",              // 只填分配给你的 id，顺序按 id 升序
   "costKind": "BodyHeat", "costValue": 0.01,   // 代价：None 时 costValue=0；否则 (0, 0.2]
   "effectKind": "Heal", "pattern": "Burst",    // 不得用 pattern=Field；effectKind 不得用 Terrain
   "art": "WaterDew", "art2": "WaterRipple",    // 两者须不同？不强制，但建议不同
   "rgb": "#7FC8F2",                            // 必须是冷色 #RRGGBB：蓝分量 >= 红分量 + 8
   "power": 0.55, "radius": 1.4, "duration": 2.5,
   "status": "shield", "statusDur": 3.0,        // 无状态填 null 且 statusDur=0
   "mech": "...",      // 18~130 字：机制说明（它如何显化/代价/边界）
   "scene": "...",     // 8~70 字：一句白描场景
   "costText": "...",  // 1~24 字：代价短名（如「指尖一点体温」；无代价写「无」）
   "counter": "...",   // 2~30 字：什么能克制它
   "note": "...",      // 2~46 字：边界/弱点/备注
   "appraisal": "...", // 15~45 字：鉴评者判词（**全库唯一**，不能与别的条目雷同）
   "techniques": [ { 技巧 }, ... ]  // 条数：F/E/D=2，C/B=3，A/S=4，SS/SSS=5
  }
 ]
}
```

### 技巧对象字段
```json
{
 "suffix": "taihen_nianbu",     // 技巧 id 后缀：小写字母/数字/下划线，建议「该条拼音_手法拼音」，全局唯一
 "name": "苔痕·黏步",            // 必须「超能名·XX」开头（超能名 + 中点「·」+ 2~4 字），≤14 字，全库唯一
 "nameEn": "Moss Trace: Sticky Step",
 "desc": "青苔贴着地面洇开，沾住脚底……",   // 16~60 字；不含英文双引号、反斜杠、换行
 "role": "普攻起手",             // 只能：普攻起手 / 特征技 / 变化技 / 控制技 / 身法技 / 护体技 / 终结技
 "kind": "Hex",                 // 只能：Melee Ranged Field Summon Boon Hex Mobility Oracle
 "effect": "Debuff",            // 只能：Damage Dot Heal Shield Buff Debuff Control Summon Move Terrain Utility（Terrain 禁用）
 "pattern": "Attach",           // 只能：Burst Projectile Field Beam Chain Slash Wave Summon Attach Buff
                                //   ⚠ 当 realm >= 6 时 pattern 不得为 Field（会被误判为领域场）；建议新条目尽量不用 Field
 "status": "slowness",          // 可空(null)；白名单：burning poisoned frozen stunned slowness shield rage dodge weakened slow ds_rooted
 "statusDur": 2.5,              // 有 status：0.5~12；无 status：0
 "tier": 1,                     // 必须 = min(条目 tier, 6)
 "realm": 1,                    // 必须 >= 条目 tier；首条技巧 realm 必须 = 条目 tier；条数>=3 时全条目至少 2 个不同 realm
 "cost": "None",                // 只能：None Health Blood BodyHeat Lifespan Memory Emotion Sense Environment Fate Soul Sanity Time Freedom Identity
 "costValue": 0,                // None→0；否则 (0, 0.5]
 "cooldown": 4.0,               // 0~24
 "power": 0.45,                 // 0.15~3.6（按品质递增）
 "radius": 1.2,                 // 1.2~7.0
 "duration": 1.4,               // 0.5~12.0
 "rgb": "#7FC8F2",              // 冷色 #RRGGBB（蓝 >= 红+8）
 "anchor": "Target",            // Self / Target / Ground / Hand（Boon/Mobility 用 Self；铺场用 Ground）
 "motif": "指腹凝露，弹珠而出",   // 一句意象/动作（10~30 字）
 "fx": { "motif": "Projectile", "variant": 1, "radius": 34, "spread": 0.45, "tilt": 0,
         "count": 5, "hitU": 0.38, "dur": 1.5, "accent": 1, "alt": false }
}
```

### fx 约束
- `fx.motif` ∈ {Slash, Thrust, Projectile, Burst, Shield, BuffAura, Field, Cage, Chain, Beam, Wave, Dash, Rain, Heal, Mark, Roar, Vortex, Summon, Wall, Corona}
- `variant` 0..5；**同一超能内不同技巧 (motif, variant) 不得重复**
- `radius`: 20..80；`spread`: 0.3..1.5；`tilt`: -25..25；`count`: 3..16；`hitU`: 0.2..0.7；`dur`: 1.2..3.6；`accent`: 0..3；`alt`: true/false

## 文风与设计口径
- 全套世界观是《水系本源论》：水 = 流/沉/蚀/润/漫/归。**冷、克制、白描**，不堆砌辞藻、不中二口号。
- 参考样板：`batch_01.json`（sprite_153 露珠，F 档 2 技）与现有泉脉 6 条（`Code/Realm/AbilityCodex/AbilityCodexData.Element.Water.Sample.cs` 看文案；`docs/水本源论篇章.md` 看总世界观）。
- 同一组（chain）条目要**同源递进**：组内 tier 越高，威力/范围/代价越重、意象越往深处去；写法避免互相复制同一句式。
- 每条超能 1 个「主用法」；技巧之间分工明确（至少 3 种 kind，覆盖 起手/控制/护体/身法 中的几项）。
- `appraisal` 判词必须**别致且全库唯一**，不要都写「X 易得，Y 难得」的套句——尽量各写各的角度。
- 数值带（power 参考，可略超但要合理）：
  F 0.45~0.8 / E 0.5~1.1 / D 0.55~1.25 / C 0.65~1.5 / B 0.7~1.8 / A 0.75~2.0 / S 0.9~2.3 / SS 1.8~2.7 / SSS 0.8~3.1
  （SSS 组的低 tier 条目可以偏小，高 tier 偏大，和火系 SSS 组一样呈递增）
- 代价要贴合水：BodyHeat（体温）、Blood（血）、Lifespan（寿）、Memory（记）、Emotion（情）、Environment（环境里的干气/干土）、Soul（魂）、None（无）。不可请乱用 Fate/Time/Identity 等。
- 状态与水的调性：slowness（浸湿滞足）、slow（黏滞）、weakened（泡软）、shield（水膜）、dodge（滑开）、frozen（寒浸）。不要用 burning。

## 快速校验（务必跑）
```
python3 tools/check_water_spec.py batch_XX.json
```
输出 `errors=0` 才算合格；有 WARN 尽量把 power 调回参考带内。
（校验只覆盖你的文件；跨批次评语撞车由主流程兜底，但你尽量避开常见套句。）