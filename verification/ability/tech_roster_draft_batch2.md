# 阶段二 技巧名册（第二批 / 第三批）· 已裁定落地

> 状态：`approved`。主对话已按实码与名册基线自决，下列最终底子来源与裁定理由写死；**落库与运行时接线（TechniqueDb / TechniqueTable）本阶段仍不碰**，离线像素特效已按此制作。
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
- **底子来源（定稿）**：`energy-disc` 近似（外推圆盘几何），类 `PxTechZhuohuan`。**不复用 fire-ring**——母题是「环火从脚下推出去扫过、推完就散」，fire-ring 是站桩环且已被引燃/养火环占用；energy-disc 的圆盘外推时序更贴。层位按技巧落点取 ground，不照抄底子 sky 层；色向薪火暖橙暗炭板 + 既定火星板。备选 fire-ring 弃用。

### B-2 `tq_huibu` 灰步 Ash Step（归属 sprite_003 焚风）
- **定位**：位移脱身，化灰移位，落点留灰痕；区别于退火的沿温后撤。Tier4。
- **被动依据**：`BurningWindSystem.cs:16-30` 命中挂 weakened 2.5s + 击退 1.0 格；灰步取其「被抽干的一步空气」身法位，落点状态用 weakened 绊追兵（实码 `TechniqueDb.cs:92-100`）。
- **effect 字段**（沿用实码，不改）：
  - TechniqueId `Mobility`；EffectKind `Move`；Pattern `Wave`；CostKind `None`；Power 0.60；Radius 1.8；Duration 0.4；StatusId `weakened` 2.0s；Cooldown 6.0s；Tier 4。
- **母题**：人化成灰退开，原地那片还冒着烟；落点留一道灼痕灰。
- **色向**：焚风暖橙板 + 烟灰中性灰槽位（不带紫灰）；火星板同上。
- **底子来源（定稿）**：`blink-out` 复刻（闪现离场解离几何），类 `PxTechHuibu`。**不用 smoke-bomb**——退火已用 poof 烟团，smoke-bomb 是留烟团会和退火造型撞；灰步是 Mobility 位移脱身，blink-out 的解离离场更贴，落点烟灰用暖灰槽位（不带紫灰）。备选 smoke-bomb 弃用。

## 第三批：衍生候选（机制在边界内可立，定位是否撞车交主对话裁定）

### C-1 熔骨横扫（暂名 `tq_hengsao`，归属 sprite_004 熔骨）— 存疑：同律近程撞车
- **定位**：近身范围重劈破防，铺一片 weakened；区别于熔骨穿的单体穿刺。
- **被动依据**：`MeltBoneSystem.cs:17-32` 命中 0.30 倍 + weakened 3.0s（破防近似）+ burning 0.6×；半径 1.4；自付气血 1%。
- **effect 字段（拟）**：TechniqueId `Melee`；EffectKind `Damage`；Pattern `Slash`；CostKind `Health` 0.01；Power 0.30；Radius 1.8（clamp 内）；Duration 0.8；StatusId `weakened` 3.0s；Cooldown 4.0s；Tier 2。
- **母题**：熔骨之力横扫一弧，弧上敌人骨节发脆、甲片崩裂。
- **色向**：熔骨暖红褐板；火星板同上。
- **底子来源（定稿）**：`heavy-cleave` 复刻（宽弧劈几何），类 `PxTechHengsao`；备选 spin-slash。
- **撞车裁定（立项）**：熔骨穿是单体穿刺（thrust，点），横扫是宽弧范围破防（heavy-cleave，面），交付几何与目标范围都不同；001 已有「近战单体 + 范围 AoE」同律双槽先例，不构成重复。石色取暖褐（底子默认紫石 `#4a3f69` 已换）。

### C-2 焚风刃（暂名 `tq_fengren`，归属 sprite_003 焚风）— 存疑：同律弱化位重复
- **定位**：远程单点削弱，一道风刃点中目标挂 weakened；区别于焚风卷的 AoE 击退浪。
- **被动依据**：`BurningWindSystem.cs:16-30` 命中 0.15 倍 + weakened 2.5s；半径 1.8。单体化取 OnHit 那一下的弱化。
- **effect 字段（拟）**：TechniqueId `Ranged`；EffectKind `Debuff`；Pattern `Beam`；CostKind `None`；Power 0.25；Radius 1.2；Duration 0.5；StatusId `weakened` 2.5s；Cooldown 5.0s；Tier 2。
- **母题**：压缩的一道热风刃离手，落点目标气息一滞、动作发沉。
- **色向**：焚风暖橙板；火星板同上。
- **底子来源（定稿）**：`whip-crack` 复刻（窄刃抽击），类 `PxTechFengren`；备选 arcane-beam。
- **撞车裁定（立项）**：焚风卷是 AoE 弱化浪（wave-crash，面），焚风刃是单体窄刃弱化（whip-crack，点）；同 001「流矢单体 beam + 引燃范围 wave」同状态不同交付的先例，职责不撞。击退不承诺（分支无 Knockback）。

### C-3 焚天火沼（暂名 `tq_huozhao`，归属 sprite_007 焚天）— 存疑：与燎原铺散撞角色
- **定位**：落点贴地裂出一片火沼/焦土，持续灼烧；区别于焚天落的天幕单点砸落。
- **被动依据**：`SkyBurnSystem.cs:17-32` 命中 0.30 倍 + Terrain 火 0.85 + burning；半径 2.5。取其地形火一面。
- **effect 字段（拟）**：TechniqueId `Field`；EffectKind `Terrain`；Pattern `Field`；CostKind `Health` 0.02；Power 0.40；Radius 2.5；Duration 4.0（场域状态 clamp 1–4）；StatusId `burning` 2.5s；Cooldown 8.0s；Tier 3。
- **母题**：落点地面灼裂，一道贴地火沼翻卷，踩入者持续灼烫。
- **色向**：焚天深橙红板 + 石褐暗槽；火星板同上。
- **底子来源（定稿）**：先 `geyser` 近似（裂地向上翻涌），落点水柱/雨珠/蒸汽几何撑不起贴地火沼，**按已放行口径自研单条贴地焦土造型**，类 `PxTechHuozhao`，matchLevel `自研`，不与 geyser 做逐帧 Shape_Parity；备选 earth-spike。
- **撞车裁定（立项）**：燎原（005）是大面积铺散火盖（Damage/Field），火沼（007）是落点焦土翻涌（Terrain/Field），归属律与 EffectKind 都不同，角色不撞。**边界约束**：当前 Terrain 分支只 ApplyTerrain + 小伤害 + 状态，无留场节拍；本候选只做落点裂地火沼 + burning，不承诺持续灼烧滴答；六阶以下按落点表达，不立常驻场域。

## 穷尽初判（当前边界内暂提不出机制不重复新位的律）

| 律 | 已占岗 | 穷尽判断 |
|---|---|---|
| 001 引火 | 近/远/范围/位移/盾/咒蚀 六岗 | 被动行为只有 burning + 余温标记复燃；标记通道跨条目不可读（G1），再立会撞六岗之一 |
| 002 薪火 | 养火环（自身节拍环）+ 灼环（落点环，B-1） | 被动只生成自身/落点 field，无位移/护盾/增益行为可立 |
| 005 燎原 | 燎原铺散 | 被动即场域铺火，Terrain 化候选 C-3 归属 007；005 内再立火柱/火线会撞铺散角色 |
| 006 心火 | 心火燃血（rage 自增益） | 条目自带 rage 10s 已落 xinhuo；被动本体未挂 rage，无第二增益行为 |
| 008 余烬不熄 | 余烬折壳（shield） | 免死回血只在 OnStruck 触发；技巧层无受击钩子（G5），主动回血立不住，列存疑不上硬造 |
| 009 涅槃 | 涅槃归位（回血 + 反冲 burning） | 被动反冲已含在归位条内；无第二独立行为 |

## 裁定结果（主对话自决，已落名册）

1. B-1 灼环：`energy-disc` 近似，不复用 fire-ring（理由见上）。
2. B-2 灰步：`blink-out` 复刻，不用 smoke-bomb（理由见上）。
3. C-1 熔骨横扫：**立项**，`heavy-cleave` 复刻；点/面交付不同，同律双槽不重复。
4. C-2 焚风刃：**立项**，`whip-crack` 复刻；单体窄刃与范围浪职责不撞。
5. C-3 焚天火沼：**立项**，geyser 近似后转自研贴地焦土；Terrain 落点表达，不承诺持续滴答。
6. 008 主动回血：**不立项**。技巧级 OnStruck 钩子缺失（G5），不硬造；要立得先补钩子，属新机制硬例外，挂起。

穷尽初判认可：001/002/005/006/008/009 现有边界内穷尽；003 占卷+步+刃三槽，004 占穿+横扫两槽，007 占落+沼两槽。

## 硬例外核查（本批未触发）

- 定义撑不起机制：无。
- 跨律冲突自决不了：无。
- 需原版不存在 API：击退分支、技巧级 OnStruck 钩子、跨条目标记读取，均为既有缺口（G1/G5），本批候选不依赖它们。
- 合规抄袭风险：无；底子只从已移植库类复刻几何，色板换火色。
