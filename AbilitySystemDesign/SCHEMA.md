# 超能特效规格 Schema（AI 可直接生成版）

> 目标：让 AI 或特效实现者**仅凭本规格**即可生成与设定完美契合的特效，无需二次追问。
> 所有字段取值域对齐仓库真实系统（`AbilityCodexFx.cs` / `AbilityCodexArt.cs` / `CombatFxCore` / `Locales/cz.json`），
> 不凭空发明引擎不认识的参数。三段各自独立配方，杜绝"三段共用一套参数"。

---

## 0. 设计前提：一段对齐现状，二/三段是升级蓝图

- **一段**：参数与当前 `AbilityCodexData.*.cs` 条目**逐字段一致**，可直接被现有 `AbilityCodexFx.Play()` 播放。
- **二段 / 三段**：当前引擎尚无"一超能多形态"承载结构，故二/三段的配方是**面向未来的升级蓝图**——
  每一维都给出"相对一段如何升级"的明确值，新增字段以 `v2_/v3_` 前缀或 `stage[]` 结构标注，
  一旦引擎支持形态切换即可直接消费。

---

## 1. 六类字段总览

| 类别 | 字段前缀 | 作用 | 是否对齐现有引擎 |
|---|---|---|---|
| A 分镜时间轴 | `timeline` | 一次施放从起手到余韵的逐拍时序 | 一段=真实；二/三=蓝图 |
| B 图元组合配方 | `cast` | 用到哪些图元、哪层、几个、什么顺序 | 完全对齐（图元键/层名合法） |
| C 粒子参数 | `particle` | 尺寸/速度/寿命/渐变/自转/朝向 | 完全对齐 `CombatFxParticle` API |
| D 运镜层 | `camera` | 震屏/击停/慢动作/镜头推拉 | 完全对齐 `CombatFxHitStop` 等 |
| E 三段独立演变 | `stage[].evolve` | 二/三段相对一段的图元/配色/规模升级 | 蓝图（需引擎支持） |
| F 环境交互 | `env` | 地形破坏/残留痕迹/氛围层 | 完全对齐 `ApplyTerrain`/光环系统 |
| G AI 演出提示词 | `ai_prompt` | 把 A~F 六类串成可直接喂图/视频模型的中文指令 | 文档层（无需引擎） |

---

## 2. 逐字段定义

### A. 分镜时间轴 `timeline`

一次施放拆为 5 拍，每拍给出**秒数**与**画面动作**（AI 按此逐拍生成动画/分镜）：

| 拍 | 字段 | 时长来源 | 画面动作 |
|---|---|---|---|
| 起手 | `t_windup` | 0.04~0.12s，tier 越高越长 | 施法者预备姿态（抬手/凝神/踏步） |
| 蓄力 | `t_charge` | 0.08~0.25s | 图元在施法点汇聚、亮度爬升 |
| 释放 | `t_release` | 由 Pattern 决定（见 §3） | 主体图元飞出/展开/落下 |
| 命中 | `t_impact` | 0.10~0.45s | 爆点、飘字、受击反馈 |
| 余韵 | `t_settle` | 0.20~0.80s，随 duration | 残留/消散/环境痕迹 |

- 总时长 `t_total = windup+charge+release+impact+settle`，须与条目 `duration` 量级一致（±30%）。
- 三段逐级：二段 `t_total` ×1.4，三段 ×1.8，且余韵占比提高（体现"余波不绝"）。

### B. 图元组合配方 `cast`

| 字段 | 取值域 | 来源 |
|---|---|---|
| `art` | 23 个合法 `Detailed*` 键 + 顶点图元（见 §5） | 三段语义锚定，恒=条目 `art` |
| `sub_art` | 同上或 `null` | 一段=条目 `subArt` |
| `aux[]` | `Rings[0..2]`/`Shocks[0..2]`/`Burst`/`White`/`Zap`/`Blade`/`Slash`/`Debris`/`Sparks`/`Dust`/`Glint`/`ToonBolt`/`HitStars[0..2]` | 由 Pattern 固定搭配（见 §3） |
| `layers[]` | `Ground`/`Top`/`Over` | 见 §3 各 Pattern |
| `order` | 18~34（整数） | 见 §3；同幕多图元 order 递增定叠放序 |
| `count` | 正整数 | 如 Chain=3 段电弧，Buff 上升火花=5 |

### C. 粒子参数 `particle`

对齐 `CombatFxParticle` 的链式 API（`.Sized(a,b).Color(a,b).Moving(...)`）：

| 字段 | 含义 | 取值 |
|---|---|---|
| `size0`→`size1` | 出生→消亡尺寸（相对画布半宽比例或像素） | 一段按 Pattern 模板 + `power`（0.7~1.3）缩放 |
| `vel` | 初速向量/标量 | Projectile≈9；上升火花≈(±0.3,0.6)；Field=0 |
| `life` | 寿命秒 | 见 §3，随 duration |
| `alpha0`→`alpha1` | 起止不透明度 | 常见 0.95→0、0.8→0、0.9→0.1 |
| `spin` | 自转角速（度/秒） | Field=12、Attach=25、Buff=40、Burst=±90 |
| `face_vel` | 是否朝速度方向 | Projectile=true，其余 false |
| `grad` | 运行时叠色（`Rgb` + 高光/边缘泛蓝） | 由 `rgb` 推导，见 §4 |

### D. 运镜层 `camera`

| 字段 | 取值域 | 规则 |
|---|---|---|
| `shake` | `none`/`light`/`medium`/`heavy` | Damage/Blast=medium~heavy；Control/Debuff=light；Heal/Buff=none |
| `hitstop_s` | 0（无）/0.08/0.10/0.14 | 高 power 或超能阶位≥5 的 Beam/Slash 触发，随形态递进 |
| `slowmo` | `none`/0.6x/0.4x | Control/Move 且超能阶位≥6 触发（注意：超能阶位是 1~9，非角色境界 1~13） |
| `lens` | `none`/`push_in`/`pull_out`/`orbit` | Summon/Domain=push_in；爆发=pull_out；Field=orbit |

- 受全局门禁约束（UltraLow 性能档、高倍速、离屏、法阵强度=0 时跳过），规格不绕过门禁。

**运行时落地状态（v0.53.0）**：

| 层 | 状态 |
|---|---|
| 五相位 `windup/charge/release/impact/settle` | 已消费：主粒子按 `起手+蓄力` 延迟出场，命中环/震屏/地形在 `+释放` 帧触发，残留按 `余韵` 延迟 |
| 粒子 `size0/size1/alpha0/alpha1/life/spin/count` | 已消费：逐条取值，`size × scale` 后写入粒子 |
| `shake` | 已消费：命中帧调用 `MapBox.startShake(duration, interval, intensity)` |
| `hitstop_s` | 已消费：命中帧调用 `CombatFxHitStop.Request` |
| `slowmo` / `lens` | **未接入**：WorldBox 无时间缩放与镜头推拉 API |
| `env.terrain` | 已消费：命中帧按施法者境界调用 `CombatFx.ApplyTerrain`（Magma 走火系） |
| `env.residue` / `env.ambient` | 已消费：6 种残留与 5 种氛围各有手绘图元（裂纹/符文残光/灰烬/余烬/焦痕/水渍、虚空扭曲/空气火花/薄雾/浮烬/魂火） |

### E. 三段独立演变 `stage[].evolve`

每段是一个完整 `stage` 对象，`evolve` 描述**相对一段的升级**：

| 字段 | 一段 | 二段（进化+1） | 三段（进化+2，封顶 SSS级） |
|---|---|---|---|
| `art` | 能力本图元 | **同图元（语义锚定）** | **同图元（语义锚定）** |
| `upgrade_add[]` | 无 | +同系升级图元 +`RuneRing` | +顶点图元 +`DivineCircle` |
| `rgb` | 原色 | 提亮 + 饱和（明度 ×1.15） | 加金/白边（混入 0xFFD700 或白金） |
| `aux[]` | 基础搭配 | 基础 + 升级叠加层 | 基础 + 全部叠加层 + 法阵 |
| `scale` | 1.0× | 1.35× | 1.7× |
| `t_mult` | 1.0 | 1.4 | 1.8 |

- **语义锚定铁律**：主/副图元三段全程不变——火能力升华后仍是火（同源深化），
  **严禁**因升阶把"余烬复燃"换成不相干的 `CompositeShockRings`/`DivineVision`。
  升级感来自 `upgrade_add[]` 叠加层 + 规模 + 配色 + 时长，不靠替换核心图元。
- **满阶条目**（固有 Tier=6/A级）：二/三段标注 `capped:true`，**不叠加顶点图元**，
  仅通过常规 `aux`/`scale`/`layer_add` 强化，如实反映"形态固化于 A级"。

### F. 环境交互 `env`

| 字段 | 取值域 | 规则 |
|---|---|---|
| `terrain` | `none`/`Crater`/`Magma`/`Scorch`/`Furrow`/`Quake`/`Frost`/`Flood`/`Corrode` | Terrain/Damage 系按 effect 与图元语义选 |
| `residue` | `none`/`ember`/`scorch`/`frost`/`water_stain`/`ash`/`rune_glow`/`crack` | 余韵期地面残留，按代价类型/图元定 |
| `ambient` | `none`/`heat_haze`/`mist`/`sparks_air`/`embers_float`/`void_warp`/`soul_wisp` | 常驻氛围层，按系别基调 |

---

## 3. Pattern → 特效配方对照（源自 `AbilityCodexFx.cs`，一字不差）

| Pattern | 主体图元 | 辅助图元 | 层 | order | 时长 | 尺寸/速度 | 朝向 |
|---|---|---|---|---|---|---|---|
| **Burst**(default) | `art` | `sub`×0.55 + `Rings[0]` | Top+Ground | 30/20 | 主体0.45s，环0.38s | size×0.18→0.55；环×0.12→0.55 | Spin±90 |
| **Projectile** | `art` | 命中点 `SpawnBurst` | Top | 32 | 0.42s | size×0.16→0.30；速度9 | FaceVel=true |
| **Beam** | `Blade` | 命中点 `SpawnBurst` | Top | 34 | 0.28s | Size0/1=len×0.5；宽0.18→0.12 | Rot 指向目标 |
| **Chain** | `Zap`×3 | 命中点 Burst×2 | Top | 31 | 0.22/0.25/0.28s | 位置 t=(i+1)/4，y偏移(i−1)×0.18 | Rot 指向 |
| **Field** | `art` | `sub` | Ground+Top | 18/24 | max(0.6,duration)/0.5s | 主×0.28→0.34，副×0.10→0.28 | Spin12 |
| **Summon** | `art`(Field) | `sub` Burst×0.7 | Ground+Top | 18/30 | 同 Field | 同 Field + 爆发 | Spin12 |
| **Attach** | `art` | — | Over | 26 | max(0.6,duration) | 0.35→0.35 | FollowActor，Spin25 |
| **Buff** | `art` | `sub`上升火花×5 | Over+Top | 27/28 | 0.5/0.6s | 0.2→0.45；火花(±0.3,0.6) | Spin40 |
| **Slash** | `Slash` | `art` Burst×0.7 | Top | 33 | 0.28s | size×0.5 | Rot 指向 |
| **Wave** | `Shocks[1]` | `art` Burst×0.8 | Ground | 22 | 0.45s | size×0.15→1.0 | — |

> 所有粒子颜色渐变、尺寸缩放均再乘条目 `power`（C# 中由 Radius/RGB 参与），渐变由 `rgb` 经 `Tint()` 注入。

---

## 4. 配色推导 `grad`

`rgb`（0xRRGGBB）经 `AbilityCodexArt.Tint()` 转为 Color(r,g,b,1)，再由 `Make()` 统一叠加：
- 中心高光 ×1.32，边缘 ×0.94
- 边缘泛蓝：B 通道 +0.14
- 亮度区间 0.72~1.5，双线性过滤

规格中 `grad` 字段给出**三段各阶段的色值**（一段原色 / 二段提亮饱和 / 三段混金白），AI 按此上色即可。

---

## 5. 图元升级叠加链（二/三段 `upgrade_add[]` 依据）

主图元三段语义锚定不变；升级链用于**叠加增强层**（取同系语义相近的更高级图元），不替换主图元。
12 系各有一条"由基到巅"的图元语义链（均取自合法键）：

| 系 | 主图元（三段锚定） | 二段叠加层 | 三段叠加层（顶点） |
|---|---|---|---|
| 元素 | FireVortex/IceLotus/StormCloud/WaterSpout/WindCyclone/RockSpikes | CompositeShockRings | DivineVision+对应 Detailed |
| 兽化 | BloodMoon | SoulChain | AbyssRift |
| 肉身 | MetalLotus | GlassShatter | DebrisCone |
| 感知 | SoulLantern | StarChart | VoidDistortion |
| 心智 | RuneMandal | SealArray | StarChart |
| 空间 | AbyssRift | VoidDistortion | CompositeShockRings |
| 时间 | TimeHourglass | StarChart | VoidDistortion |
| 生命 | WorldTree | HealingBloom | HolyWheel |
| 死亡 | SoulLantern | BloodMoon | AbyssRift |
| 命运 | StarChart | RuneMandal | VoidDistortion |
| 机械 | MetalLotus | SealArray | CompositeShockRings |
| 概念 | VoidDistortion | StarChart | DivineVision |

> 满阶（Tier6）条目三段 `capped:true`，不叠加顶点图元，仅常规强化。

---

## 6. 合法图元键白名单（23 个， engineer 可校验）

`DetailedFireVortex` `DetailedIceLotus` `DetailedStormCloud` `DetailedWaterSpout` `DetailedWindCyclone`
`DetailedRockSpikes` `DetailedMetalLotus` `DetailedWorldTree` `DetailedHolyWheel` `DetailedAbyssRift`
`DetailedVoidDistortion` `DetailedSoulLantern` `DetailedBloodMoon` `DetailedTimeHourglass` `DetailedStarChart`
`DetailedSoulChain` `DetailedCompositeShockRings` `DetailedPoisonBloom` `DetailedHealingBloom` `DetailedRuneMandal`
`DetailedSealArray` `DetailedGlassShatter` `DetailedDebrisCone`

辅助图元合法键：`Rings[0..2]` `Shocks[0..2]` `Burst` `White` `Zap` `Blade` `Slash` `Debris` `Sparks` `Dust` `Glint` `ToonBolt` `HitStars[0..2]` `DivineCircle` `RuneRing` `DivineVision`

---

## 7. AI 消费指南（如何"读后即生成"）

0. **最快路径**：直接读 `stage[i].ai_prompt`——它已把神韵、图元、配色、时序、粒子、运镜、环境串成一段完整中文指令，可直接喂图像/视频生成模型；以下几步用于需要精确定制字段时。
1. 读 `stage[i].timeline`：按 5 拍时长排时间轴，每拍画面动作直接转成动画/分镜。
2. 读 `stage[i].cast`：用 `art`/`sub_art`/`aux[]` 取图元，按 `layers[]`+`order` 定层级与叠放序，`count` 定数量。
3. 读 `stage[i].particle`：按 `size0→size1`/`alpha0→alpha1`/`vel`/`life`/`spin` 调粒子系统。
4. 读 `stage[i].camera`：叠加震屏/击停/慢动作/运镜；受全局门禁约束。
5. 读 `stage[i].env`：在余韵期铺地形破坏/残留/氛围层。
6. 读 `stage[i].grad` 上色；三段主 `art` 语义锚定不变，靠各自 `rgb`/`scale`/`upgrade_add[]`/`aux[]` 确保形态递进。
7. 语义校准：读该条的 `mechanism`（机制文案）与 `scene`（画面文案）校准神韵，避免"形似神不似"。

> 校验口径：任一段的 `art`/`sub_art` 必在 §6 白名单；`pattern` 必在 §3 表内；`t_total` 与 `duration` 量级一致；
> 三段主 `art` 恒定（语义锚定），`rgb`/`scale`/`upgrade_add[]`/`aux[]` 逐级变化（满阶不叠顶点）；全部字段非空。
