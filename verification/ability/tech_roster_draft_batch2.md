# 阶段二 技巧名册草案（第二批 / 第三批）· 待主对话裁定

> 状态：`draft-before-build`。本草案只列名册字段与底子来源，**未落库、未接运行时、未做特效**。
> 边界口径（实码核对，不新增枚举值、不造原版不存在 API）：
> - EffectKind：Damage / Dot / Heal / Shield / Buff / Debuff / Control / Summon / Move / Terrain / Utility
> - Pattern：Burst / Projectile / Field / Beam / Chain / Slash / Wave / Summon / Attach / Buff
> - CostKind：None / Health / Blood / BodyHeat / Lifespan / Memory / Emotion / Sense / Environment / Fate / Soul / Sanity / Time / Freedom / Identity
> - TechniqueId：Melee / Ranged / Field / Summon / Boon / Hex / Mobility / Oracle
> - 状态白名单：burning / poisoned / frozen / stunned / slowness / shield / rage / dodge / weakened / slow / ds_rooted
> - 半径 clamp(1.2, 7)；状态时长 clamp(0.5, 12)；自身状态 clamp(0.5, 30)；场域状态 clamp(1, 4)
> - 已核对：`ExecuteDefault` 各分支内**没有**调用 `Knockback`（`AbilityKit.cs:212` 仅留 helper），技巧层当前表达不出击退；击退只在被动系统内生效。新技巧不挂击退承诺。
>
> 已落地 14 条占岗（避免撞车基线）：
> 001 燎刃 Melee/Burst·burning；流矢 Ranged/Beam·burning；引燃 Field/Wave·burning；退火 Mobility/Wave·slowness；余温护体 Boon/Buff·shield；复燃 Hex/Attach·burning。
> 002 养火环 Field/Field·burning(自身节拍)。003 焚风卷 Ranged/Wave·weakened。004 熔骨穿 Melee/Slash·weakened。
> 005 燎原 Field/Field·burning。006 心火燃血 Boon/Buff·rage。007 焚天落 Ranged/Projectile·burning。
> 008 余烬折壳 Boon/Buff·shield。009 涅槃归位 Boon/Heal·burning 反冲。

## 第二批：已在 TechniqueDb 落库、但尚无特效的两条（补特效，机制不新设计）

### B-1 `tq_zhuohuan` 灼环 Scorch Ring（归属 sprite_002 薪火）
- **定位**：落点成环推进，一片同时被烧；区别于养火环的自身常驻节拍环。Tier3，六阶以下只算落点不成领域。
- **被动依据**：`SelfKindlingSystem.cs:15-44` 自身脚下 SpawnField 半径 1.5–3.0、3.0s、节拍 0.75s；首跳 0.08 倍 + burning 0.6×，节拍 0.06 倍 + burning 1.6s；自付 2% 气血。灼环取其「环火推出」的落点变体。
- **effect 字段**（沿用 `TechniqueDb.cs:81-89` 实码，不改）：
  - TechniqueId `Field`；EffectKind `Damage`；Pattern `Field`；CostKind `BodyHeat` 0.03；Power 0.90；Radius 1.9；Duration 6.0；StatusId `burning` 3.0s；Cooldown 10.0s；Tier 3。
- **母题**：一圈火从脚下推出去，扫过之处同时被烧，推完就散。
- **色向**：薪火暖橙暗炭板（同养火环低饱和档），火星板 `#fff3a6 #ffe26b #ff8a2a #f2561d`；无冷蓝冷紫。
- **底子来源**：待裁定。`fire-ring` 几何已被 yinran/yanghuo 复用；候选 `energy-disc`（圆盘环推，近似）/ 仍复刻 `fire-ring` 几何变体。缺「3s 内周期搏动」节拍库内无对应站桩火盆，与养火环同缺口。

### B-2 `tq_huibu` 灰步 Ash Step（归属 sprite_003 焚风）
- **定位**：位移脱身，化灰移位，落点留灰痕；区别于退火的沿温后撤。Tier4。
- **被动依据**：`BurningWindSystem.cs:16-30` 命中挂 weakened 2.5s + 击退 1.0 格；灰步取其「被抽干的一步空气」身法位，落点状态用 weakened 绊追兵（实码 `TechniqueDb.cs:92-100`）。
- **effect 字段**（沿用实码，不改）：
  - TechniqueId `Mobility`；EffectKind `Move`；Pattern `Wave`；CostKind `None`；Power 0.60；Radius 1.8；Duration 0.4；StatusId `weakened` 2.0s；Cooldown 6.0s；Tier 4。
- **母题**：人化成灰退开，原地那片还冒着烟；落点留一道灼痕灰。
- **色向**：焚风暖橙板 + 烟灰中性灰槽位（不带紫灰）；火星板同上。
- **底子来源**：候选 `smoke-bomb`（烟团散出，近似灰痕）/ `blink-out`（闪现离场，复刻）。退火已用 `poof`，本条约灰烟/解离，造型错开。

## 第三批：衍生候选（机制在边界内可立，定位是否撞车交主对话裁定）

### C-1 熔骨横扫（暂名 `tq_hengsao`，归属 sprite_004 熔骨）— 存疑：同律近程撞车
- **定位**：近身范围重劈破防，铺一片 weakened；区别于熔骨穿的单体穿刺。
- **被动依据**：`MeltBoneSystem.cs:17-32` 命中 0.30 倍 + weakened 3.0s（破防近似）+ burning 0.6×；半径 1.4；自付气血 1%。
- **effect 字段（拟）**：TechniqueId `Melee`；EffectKind `Damage`；Pattern `Slash`；CostKind `Health` 0.01；Power 0.30；Radius 1.8（clamp 内）；Duration 0.8；StatusId `weakened` 3.0s；Cooldown 4.0s；Tier 2。
- **母题**：熔骨之力横扫一弧，弧上敌人骨节发脆、甲片崩裂。
- **色向**：熔骨暖红褐板；火星板同上。
- **底子来源**：`heavy-cleave` 复刻（宽弧劈几何）；备选 `spin-slash`。
- **存疑理由**：与 `tq_ronggu` 同属 004 近身位，一个单体穿甲、一个范围破防，是否构成两个不重复槽位，需主对话按槽位/职责裁定。

### C-2 焚风刃（暂名 `tq_fengren`，归属 sprite_003 焚风）— 存疑：同律弱化位重复
- **定位**：远程单点削弱，一道风刃点中目标挂 weakened；区别于焚风卷的 AoE 击退浪。
- **被动依据**：`BurningWindSystem.cs:16-30` 命中 0.15 倍 + weakened 2.5s；半径 1.8。单体化取 OnHit 那一下的弱化。
- **effect 字段（拟）**：TechniqueId `Ranged`；EffectKind `Debuff`；Pattern `Beam`；CostKind `None`；Power 0.25；Radius 1.2；Duration 0.5；StatusId `weakened` 2.5s；Cooldown 5.0s；Tier 2。
- **母题**：压缩的一道热风刃离手，落点目标气息一滞、动作发沉。
- **色向**：焚风暖橙板；火星板同上。
- **底子来源**：`whip-crack` 复刻（窄刃抽击）；备选 `arcane-beam` 近似。
- **存疑理由**：003 已有焚风卷（范围弱化）+ 灰步（位移）；本候选是单体弱化，是否与卷浪职责重叠需裁定。击退不承诺（分支无 Knockback）。

### C-3 焚天火沼（暂名 `tq_huozhao`，归属 sprite_007 焚天）— 存疑：与燎原铺散撞角色
- **定位**：落点贴地裂出一片火沼/焦土，持续灼烧；区别于焚天落的天幕单点砸落。
- **被动依据**：`SkyBurnSystem.cs:17-32` 命中 0.30 倍 + Terrain 火 0.85 + burning；半径 2.5。取其地形火一面。
- **effect 字段（拟）**：TechniqueId `Field`；EffectKind `Terrain`；Pattern `Field`；CostKind `Health` 0.02；Power 0.40；Radius 2.5；Duration 4.0（场域状态 clamp 1–4）；StatusId `burning` 2.5s；Cooldown 8.0s；Tier 3。
- **母题**：落点地面灼裂，一道贴地火沼翻卷，踩入者持续灼烫。
- **色向**：焚天深橙红板 + 石褐暗槽；火星板同上。
- **底子来源**：`geyser` / `earth-spike` 近似（裂地翻涌）；无现成贴地持续火沼库底子，可能需自研单条贴地造型。
- **存疑理由**：与 005 燎原（大面积铺开 Field/Field·burning）角色相邻；Terrain 分支当前只 ApplyTerrain + 小伤害 + 状态，无留场节拍（六阶门），能否立为独立位需裁定。

## 穷尽初判（当前边界内暂提不出机制不重复新位的律）

| 律 | 已占岗 | 穷尽判断 |
|---|---|---|
| 001 引火 | 近/远/范围/位移/盾/咒蚀 六岗 | 被动行为只有 burning + 余温标记复燃；标记通道跨条目不可读（G1），再立会撞六岗之一 |
| 002 薪火 | 养火环（自身节拍环）+ 灼环（落点环，B-1） | 被动只生成自身/落点 field，无位移/护盾/增益行为可立 |
| 005 燎原 | 燎原铺散 | 被动即场域铺火，Terrain 化候选 C-3 归属 007；005 内再立火柱/火线会撞铺散角色 |
| 006 心火 | 心火燃血（rage 自增益） | 条目自带 rage 10s 已落 xinhuo；被动本体未挂 rage，无第二增益行为 |
| 008 余烬不熄 | 余烬折壳（shield） | 免死回血只在 OnStruck 触发；技巧层无受击钩子（G5），主动回血立不住，列存疑不上硬造 |
| 009 涅槃 | 涅槃归位（回血 + 反冲 burning） | 被动反冲已含在归位条内；无第二独立行为 |

## 待主对话裁定 / 上交项

1. B-1 底子：fire-ring 复用 vs energy-disc 近似。
2. B-2 底子：smoke-bomb 近似 vs blink-out 复刻。
3. C-1 是否与熔骨穿撞车（同律近战两槽）。
4. C-2 是否与焚风卷弱化职责重复。
5. C-3 是否与燎原铺散撞角色；Terrain 留场节拍边界（六阶门）是否允许本候选在低阶表达。
6. 008 主动回血：受击钩子缺失属 G5 边界缺口，不硬造；若要立需先补技巧级 OnStruck 钩子（新机制，硬例外）。

## 硬例外核查（本批未触发）

- 定义撑不起机制：无。
- 跨律冲突自决不了：无。
- 需原版不存在 API：击退分支、技巧级 OnStruck 钩子、跨条目标记读取，均为既有缺口（G1/G5），本批候选不依赖它们。
- 合规抄袭风险：无；底子只从已移植库类复刻几何，色板换火色。
