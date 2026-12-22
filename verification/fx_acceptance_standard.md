# 火系技巧特效验收硬标准（450 条 · 手绘组合路线）

日期：2026-12-22　　适用范围：`verification/ability/tech_roster.json` 全部 450 条火系技巧特效
配套门禁：`verification/scripts/fx_accept_gate.py`（单条）、`verification/scripts/roster_conformance.py`（全量）
本文件是「达标」的唯一定义：任一条未过本文件任一门禁，不得提交、不得计入进度。

---

## 一、覆盖（450/450）

| 编号 | 硬标准 | 度量 / 门禁 |
|---|---|---|
| C1 | 450/450 条全部有特效（专属版或图集组合版），0 条缺 | `roster_conformance.py`：每条 `tech_id` 都能解析到 `fx_id` 且 `PxEffects.Create(fx_id)` 可创建 |
| C2 | 37 条无 `fxDesign` 的条目按已定推定默认补齐，配置里标 `specSource = "inferred"` | `fxspec/*.json` 的 `specSource ∈ {roster, inferred}`；roster 有 `fxDesign` 的必须是 `roster` |

## 二、定义一致（逐字段对 roster，零误差）

| 编号 | 硬标准 | 度量 / 门禁 |
|---|---|---|
| D1 | 色板严格等于该条 roster `palette`（逐色相等，含顺序、阶数） | `fx_accept_gate.py`：spec.palette == roster.palette；像素颜色必须落在色板内（最近色距离 0） |
| D2 | `durationSec` / `fps` / `frames` 与 roster `fxDesign` 严格相等（误差 0） | 渲染帧数 == `frames` == `round(durationSec*fps)`；`PxEffectMeta` 值逐项相等 |
| D3 | `fxDesign.stages` 有几段就至少几段：逐段落到时间轴且可辨认 | `fxspec.stages` 段数 ≥ roster stages 数；`stageWindows` 段数 == `stages` 数且首段从 0 起、末段到 `durationSec` 止、相邻段首尾相等（门禁自动校验）；每段内至少 1 个非零帧（`stage_info[].nonzero ≥ 1`），且该段平均覆盖与相邻段不同（可辨认） |
| D4 | `kind` 对应真实枚举 `PxArchetype` 之一（WeaponSlash / PalmFinger / LegFoot / ProjectileSummon / DomainAura，见 `Code/Combat/Fx/PixelFx/PxActionArchetype.cs`） | `fxspec.kind → archetype` 映射表命中（门禁自动校验：WeaponSlash→WeaponSlash，Ranged/Projectile/Summon→ProjectileSummon，Field→DomainAura，Dash→ProjectileSummon\|LegFoot，Melee→WeaponSlash\|PalmFinger\|LegFoot） |

## 三、观感（硬门槛，全部写进自检）

| 编号 | 硬标准 | 度量 / 门禁（480×270，`--bg none` 的 plain 帧） |
|---|---|---|
| V1 | 大尺寸真手绘图元：slash8 已抠帧书切件 + 缺件手绘/生图；兽形意象（龙/凤/蛇/蟒）必须用兽形图元（`build_beast_books.py` 烘的 `dragon_*/phoenix_*/snake_*/python_*` + `longkou_*`），不得拿通用旋转弧冒充兽；**禁止程序抖动多边形当造型** | 图元清单来自 `fxspec.unitsUsed` 且全部在 `PxFireAtlas.All` 里；通用件源为 `tools/pxfx_book/build_fire_atlas_src.py`，兽形件源为 `tools/pxfx_book/build_beast_books.py`（龙=slash8 真帧切件，凤/蛇/蟒=image_gen 透明底手绘大图经旋转/镜像/索引分阶，见 `verification/fx_units_board_2026-12-22.png` 第二栏）；不得引用 `build_fire_atlas.py`(v1) 产物 |
| V2 | 每条 ≥ 5 层：底焰 / 主体 / 白热芯 / 飞散火星 / 烟 | `fxspec.layers` 的角色集合 ⊇ {base, body, core, spark, smoke}，且每层有对应图元 |
| V3 | 用到色阶 ≥ 4 | 全片 lit 像素按最近色映射到 roster palette，被用到的不同 palette 索引数 ≥ 4 |
| V4 | 单帧覆盖密度：中位 ≥ **0.15**，峰值 ≥ **0.35** | lit 像素 = `r+g+b > 24`；`dens_med`（非零帧的中位）≥0.15；`dens_max`（全片最大）≥0.35 |
| V5 | 命中帧峰值 ≥ **0.45** | 命中帧窗口 `[floor(HitTime*fps)-1, +1]` 内的最大密度 ≥0.45 |
| V6 | 连续 3 帧零覆盖判失败 | 任意连续 ≥3 帧 lit==0 → fail；且活动段内不得夹空帧 |
| V7 | 命中要占画面 ≥40% 宽度 | 命中帧窗口内，lit 像素的 x 跨度 `(maxx-minx+1)/480` ≥ 0.40 |
| V8 | 边缘有手绘毛边 | 图元为真帧切件（V1）；门禁用「边缘毛边能量」复核：lit 边界像素中至少 25% 相邻亮差 > 24（硬边抖动，非矢量抗锯齿） |

## 四、节拍

| 编号 | 硬标准 | 度量 / 门禁 |
|---|---|---|
| T1 | 出招同步：发力帧 = 发射/触发帧 | 第 1 段（起手，`stageWindows[0]`）平均覆盖 → 第 2 段（主体）首帧覆盖跃升 ≥1.5×（门禁 T1：主体首帧 lit / 起手末帧 lit ≥ 1.5），且起手末帧已出现白热核/聚焰（主体图元预兆） |
| T2 | 锁敌飞行/推进分两种形态：位移式（push，默认）或自身为心的展开式（expand） | 第 2 段（主体，`stageWindows[1]`）：`spec.motion="push"` → lit 质心位移 ≥ 60px（`stage1_centroid_dx ≥ 60`，投射类按质心沿瞄准方向推进）；`spec.motion="expand"` → 以自身/原点为心的展开型（凤翼、护体、领域等）lit 包围盒对角线 max/主体首帧 ≥ **1.8×**（门禁 `MIN_EXPAND_RATIO`，`stage1_expand_x`），质心位移仅记录不设门槛 |
| T3 | 命中帧才炸、并延迟到命中帧结算伤害 | 爆开层（BlastBurst/WhiteCore 大尺度）只在命中时刻附近出现：`fxspec.blastAt` 必填，`blastAt ≤ hitTime` 且 `hitTime − blastAt ≤ 0.10s`（门禁自动校验）；爆焰最盛帧落在命中窗口 `[floor(HitTime*fps)-1, +1]` 内（`hit_idx` 在此窗口）；`HitTime` 与伤害结算点一致（代码复核） |
| T4 | 无目标飞满射程末端炸开 | 无目标时主体段仍推进到 `MaxAimPx` 并触发命中段（fxspec 声明 `noTarget` 行为 + 无 --aim 渲染目检/代码复核） |
| T5 | 姿态轨对齐 | 动作姿态帧与特效发力/命中帧对齐（`PostureTracks` 的 HitTime 与 `fxspec.hitTime` 相等；代码/配置复核） |

## 五、预算

| 编号 | 硬标准 | 度量 / 门禁 |
|---|---|---|
| B1 | fx 资产合计 ≤ 5MB | `tools/pxfx_book/asset_budget.py --limit-mb 5`（构建期 `CheckFxAssetBudget` 自动跑） |
| B2 | 单条峰值内存 ≤ 5MB | 单条特效**自身增量** = `--bench` 的 `mem_after_rounds_kb − mem_books_kb` ≤ 5120KB；`mem_books_kb` 是共享帧书缓存首次驻留（全局底座，所有特效同一份，单独记入报告） |
| B3 | 单帧平均 ≤ 1ms | `--bench` 的 `avg_ms` ≤ 1.0（480×270 一帧绘制） |
| B4 | 整包 ≤ 10MB | 包体 zip 实测 ≤ 10MB（`zip -qr` 后看字节） |

## 六、禁令

| 编号 | 硬标准 | 度量 / 门禁 |
|---|---|---|
| N1 | 无人物剪影 | 图元清单不含人形件；渲染帧不得出现黑/深色人形剪影（图元来源审计 + 人工目检） |
| N2 | 无偏蓝像素 | 任意帧 `b > r + 8` 的像素数 == 0 |
| N3 | 无夹空帧 | 活动段 `[first_nonempty, last_nonempty]` 内 lit==0 的帧数 == 0 |

---

## 七、门禁实现与用法

### 1）单条门禁 `verification/scripts/fx_accept_gate.py`

输入：`fxspec/<fx_id>.json` + `--plain <plain 帧目录>`（`--bg none` 渲的 `f*.ppm`）。
输出：一行 JSON（`ok`/`bad`/各项实测值），退出码 0/1。

`fxspec/<fx_id>.json` 字段（per-tech 配置，组合器生成，人工可读）：

```json
{
  "fx_id": "px-tech-hengsao_atlas",
  "tech_id": "tq_hengsao",
  "name": "熔骨横扫",
  "specSource": "roster",
  "kind": "Melee",
  "archetype": "WeaponSlash",
  "durationSec": 1.5, "fps": 30, "frames": 45, "hitTime": 0.55,
  "palette": ["#2B0E06", "... 共 7 阶，与 roster 逐项相等"],
  "stages": ["起手：…", "主体：…", "收束：…", "余韵：…"],
  "stageWindows": [[0,0.27],[0.27,0.90],[0.90,1.20],[1.20,1.50]],
  "layers": ["base","body","core","spark","smoke"],
  "unitsUsed": ["arc_rot", "blast_burst", "white_core", "smoke_puff", "ember_grain", "scorch_patch"]
}
```

### 2）全量一致性 `verification/scripts/roster_conformance.py`

覆盖 450 条；检查 C1/D1/D2/D3/D4 与 fx_id 映射完整。

### 3）渲染 → 自检 → 门禁 → 交付 流水线（单条样板）

```bash
~/dotnet8/dotnet build tools/pxfx-render/pxfx-render.csproj -c Release -v q --nologo
AIM=176 bash verification/scripts/render_tech37.sh px-tech-hengsao_atlas /tmp/h_v4
python3 verification/scripts/fx_accept_gate.py \
    --spec verification/ability/fxspec/px-tech-hengsao_atlas.json \
    --plain /tmp/h_v4/_plain
~/dotnet8/dotnet tools/pxfx-render/bin/Release/net8.0/pxfx-render.dll \
    --effect px-tech-hengsao_atlas --bench
```

一键出全套交付物（渲染 → 门禁 → GIF → 8 格板 → 命中帧大图 → bench → 与 ⑦ 并排对照板）：

```bash
python3 verification/scripts/build_fx_sample.py \
    --fx px-tech-hengsao_atlas \
    --spec verification/ability/fxspec/px-tech-hengsao_atlas.json \
    --out verification/fx_samples/px-tech-hengsao_atlas --aim 176
```

产物：`frames/f*.ppm`（ground）、`_plain/f*.ppm`（bg none）、`gate.json`、`bench.json`、
`<fx>.gif` 无 dummies 干净 GIF、`<fx>_board.png` 4×2 时间轴板、`<fx>_hit_f<N>.png` 命中帧 2× 大图、
`<fx>_vs_<ref>_board.png` 与 ⑦ 并排对照板（按归一化进度 0→1 各取 8 帧）。
任一项门禁不过（`gate ok=false`）则脚本退出码 1、不得提交。

### 4）量产分片与打回

- 分片按九律或 B1~B4 并行；每片交付：干净 GIF 合集页（带条目名）、联系人表、逐条「定义→阶段→实际帧」对照、
  `roster_conformance.py` + `fx_accept_gate.py` 全绿、体积/性能。
- **没过门禁不许提交**；用户抽查不过的片原样打回返工，不将就。
- 遇到「定义本身撑不起画面」（纯增益类 Boon、无 fxDesign 且意象极抽象）→ 打包上交用户裁决，不自行编定义。
- 单文件 ≤800 行；小批提交推送；不升版、不动 `mod.json`、不碰图标线改动。

## 八、当前进度（2026-12-22）

| 项 | 状态 |
|---|---|
| 图元底座·通用 | 12 件 v2 真帧切件（`GameResources/fx/ytbook/*.pxb` + sheet `fx_atlas_0.png`，2000×1360）；对照板 `verification/fx_units_board_2026-12-22.png` 第一栏（深/浅底大图） |
| 图元底座·生物意象（兽形） | 10 件 + 2 整龙书（`dragon_head/coil`、`phoenix_wings/head/tail`、`snake_head/body`、`python_head/coil/straight`，另有 ⑦ 的 `longkou_flight/longkou_blast`），合计 415KB；烘焙器 `tools/pxfx_book/build_beast_books.py`；对照板第二栏（深/浅底）。**不进 spritesheet**（共享 sheet 常驻 5.3MB 已满），走 .pxb 单帧解码 |
| 兽形样板（火凤临·凤翼 v2） | **已过全部门禁**，交付物 `verification/fx_samples/px-tech-huofenglin_fengyi/`（GIF / 4×2 板 / 命中帧 f52 大图 / 与⑦并排板 / gate.json / bench.json）— 见第十节实测；用作兽形第 1 条基准（与⑦龙口 2 条基准并列） |
| 组合器（per-tech fxspec） | 已落 schema `fxspec/1`；`verification/ability/fxspec/px-tech-hengsao_atlas.json` 首份；量产按 kind→5 类原型节拍 + motif/phenomenon 关键词→图元组 自动生成 |
| 第 1 条返工样板（熔骨横扫 v4） | **已过全部门禁**，交付物 `verification/fx_samples/px-tech-hengsao_atlas/`（GIF / 4×2 板 / 命中帧大图 / 与⑦并排板 / gate.json / bench.json）— 见下节实测 |
| 其余 4 条样板（通用） | 等样板过用户体量关后铺开（sweep 刀光 / projectile 流矢 / melee-impact / field-aoe / dash 各挑 1 条） |
| 其余 38 条兽形 + 通用 5 条样板 | 等凤翼 + ⑦ 两条兽形基准体量过关后铺开；兽形归「专属形态」路线：兽形图元（龙/凤/蛇/蟒）+ 通用火件（爆焰/烟/火星/灼痕）拼，每条须看出定义里的兽在做什么 |
| 37 条无 fxDesign 的 inferred spec | 未开始（排到样板过关后、量产前，先出清单交用户过目） |
| B1 量产（450 条） | 暂停，等 5 条样板过关后按九律或 B1~B4 分片 |
| 共享 blit 优化（`PxSheetAtlas.cs` / `PxFrameBook.cs` 列偏移表） | 已并入：bit-exact，463 测试全绿，⑦ 96/96 帧逐字节一致；⑦ avg 0.564→0.43ms |

## 九、第 1 条样板实测记录：熔骨横扫 `px-tech-hengsao_atlas`（v4，`tq_hengsao`）

roster 定义：Melee · 7 阶色板 `#2B0E06 #6E1F0C #B03A12 #E85A1E #FF8A3C #FFC490 #FFF0DC` · 1.5s / 30fps / 45 帧 ·
4 段（起手聚热于抬起的刃 / 主体宽弧横扫、沿途崩出暖褐熔橙碎块 / 收束弧刃压暗、碎屑溅落、薄烟 / 余烬从切口升起沿地散掉）。

做法：一柄真手绘弧刃（`arc_rot` 九帧旋转挥斩 -52°→+52°）沿上扬横掠线扫过；底焰=滞后帧放大压暗、主体=主刃 1.08×；
命中点在刃锋热点（`HotSpot`：距刃心 52px、按旋转角投到刃锋）——命中窗内在该点炸 `blast_burst` 圆火球×3（主爆 + 两侧）+ `white_core`
白热星 + `shock_ring` 冲击环 + 14 颗逆溅火星 + 6 件 `scorch_patch` 焦块；收束=两把残弧 + 3 簇 `flame_tongue` 地火 + `smoke_puff`
薄烟×2；余韵=18 颗上升余烬 + 12 颗地面余烬（`ember_grain`，绕开第 6 帧白条）；全程贴地灼痕 `scorch_patch`×2。
色板全部出自 roster 7 阶，烟/余烬/地火用降阶查表（只做色板内映射，不引入新色）。

| 门禁项 | 阈值 | 实测 | 结果 |
|---|---|---|---|
| 覆盖 `dens_med`（非零帧中位） | ≥ 0.15 | **0.1909** | ✅ |
| 峰值 `dens_max` | ≥ 0.35 | **0.5183** | ✅ |
| 命中帧峰值 `hit_dens`（f17） | ≥ 0.45 | **0.5172** | ✅ |
| 命中宽度 `hit_width_frac` | ≥ 0.40 | **1.000** | ✅ |
| 色阶数 `levels_used`（roster 7 阶） | ≥ 4 | **7** | ✅ |
| 边缘毛边 `edge_rough` | ≥ 0.25 | **0.923** | ✅ |
| 偏蓝像素 `blue_px` | == 0 | **0** | ✅ |
| 夹空帧 `interior_gaps` / 最长零覆盖 | 无 / < 3 帧 | **[] / 0** | ✅ |
| 段覆盖（4 段平均密度） | 每段有内容且可辨 | 0.0444 / 0.3015 / 0.2206 / 0.0173 | ✅ |
| T1 发力跃升（主体首帧 / 起手末帧） | ≥ 1.5× | 实测通过 | ✅ |
| T2 主体段质心位移 `stage1_centroid_dx` | ≥ 60px | **87.4px** | ✅ |
| 层数 `layers`（base/body/core/spark/smoke） | ⊇ 5 角色 | base/body/core/spark/smoke 5 层 8 件图元 | ✅ |
| 预算：`avg_ms`（480×270 单帧） | ≤ 1.0ms | **0.65–0.68ms**（p95 ≈1.9，max ≈2.2–4.4，2 核机 load 2–6） | ✅ |
| 预算：单条峰值内存（自身增量） | ≤ 5120KB | `mem_after_rounds_kb − mem_books_kb` = 5334 − 5330 = **4KB** | ✅ |
| 共享底座：帧书常驻 `mem_books_kb` | 单列报告 | **5330KB**（全局共享，⑦ 与横扫同为 5330KB） | 见注 |

> 注：`mem_books_kb = GC.GetTotalMemory(true) − 基准`（`PxFrameBook.ResetCache()` 后首次建特效并画第一帧时懒加载该条用到的帧书）。
> 它是**所有用到这些图元的特效共享的全局缓存**，不随特效条数增长；单条特效自身不持有像素缓冲（帧/画笔缓冲复用），增量只有 ~4KB。
> 该值 5330KB（5.2MB）与 ⑦ 基准完全一致（⑦ 同为 5330KB），是共享底座的体量；是否要进一步压它单列给用户裁决。

相对 v3 的改动：① 推翻「5 段 326px 弧切片沿椭圆叠成肉串」→ 旋转真弧刃；② 删起手刃形淡入（T1 不达标）；③ 爆焰节拍前移到 `blastAt=0.47`
让命中窗口 f15–f17 即峰值；④ 白热星只取 2–3 帧且 `k<0.50` 提前退；⑤ 烟/余烬/地火改降阶查表；⑥ 余韵加量（12→18 上升余烬、7→12 地面余烬）；
⑦ 共享 blit 内环列偏移表（bit-exact）把 avg 从 1.87ms 压到 0.65–0.68ms。

## 十、兽形第 1 条基准实测记录：火凤临·凤翼 `px-tech-huofenglin_fengyi`（兽形 v2，`tq_huofenglin_fengyi`）

roster 定义：Field · 8 阶色板 `#100402 #351206 #531B07 #92300B #D0480F #FF5810 #FFBC8F #FFE7D2` · 3.0s / 30fps / 90 帧 ·
现象「一对完整焰翅自身后展开，凤翼张起托着人浮在半空，热浪压地，翼下所过之处只剩焦红」（fxDesign motif Summon / variant 3 / anchor Self）。

做法（兽形图元 + 通用火件）：起手聚白热核 + 3 簇 `flame_tongue` + 5 颗向心 `ember_grain`；展翼段 `phoenix_wings`（一对焰翅同帧，左右镜像合成，
扇动 5 姿态：翼尖 +18°→-18°；尺度 0.20→0.60 展开、之后按 ±0.75 姿态摆动）自背后张开 + `phoenix_head`（3 姿态，昂首）
+ `phoenix_tail`（3 姿态，垂落轻摆）+ `comet_orb` 胸腹火团 + 胸核 `white_core` + 翼根底焰 `flame_tongue`×2 +
羽爆 `white_core` 闪光；下压段（`blastAt=1.62`）双翼压到姿态 4、贴地 `shock_ring`×2 + `flame_ribbon` 热浪横掠 +
翼下 `blast_burst`×3 + `white_core` 白热星 + 26 颗外溅火星 + `scorch_patch`×3 翼下焦红（中央 + 两侧）；余韵段双翼收势回摆、
`smoke_puff`×4 薄烟 + 16 颗飘散火星 + 地面余烬 11 颗，焦红渐冷。色板全部出自 roster 8 阶；烟/地火/火星用降阶查表（`Shade`），
兽形件用 `PalBeast = Shade(0..7)` 整体提 1 阶（仍在 roster 色板内，小尺寸不发闷）。

| 门禁项 | 阈值 | 实测 | 结果 |
|---|---|---|---|
| 覆盖 `dens_med`（非零帧中位） | ≥ 0.15 | **0.2646** | ✅ |
| 峰值 `dens_max` | ≥ 0.35 | **0.5716** | ✅ |
| 命中帧峰值 `hit_dens`（f52） | ≥ 0.45 | **0.5316** | ✅ |
| 命中宽度 `hit_width_frac` | ≥ 0.40 | **1.000** | ✅ |
| 色阶数 `levels_used` | ≥ 4 | **8**（用满 8 阶） | ✅ |
| 边缘毛边 `edge_rough` | ≥ 0.25 | **0.927** | ✅ |
| 偏蓝像素 `blue_px` | == 0 | **0** | ✅ |
| 夹空帧 `interior_gaps` / 最长零覆盖 | 无 / < 3 帧 | **[] / 0** | ✅ |
| 段覆盖（4 段平均密度） | 每段有内容且可辨 | 0.0267 / 0.2347 / 0.4409 / 0.2238 | ✅ |
| T1 发力跃升（f14 / f13） | ≥ 1.5× | **1.81×**（0.0385 → 0.0698） | ✅ |
| T2 主体段（motion=expand） | 包围盒对角线 max/首帧 ≥ 1.8× | **2.48×**（质心位移 -6.2px，仅记录） | ✅ |
| 层数 `layers`（base/body/core/spark/smoke） | ⊇ 5 角色 | 5 层 / 12 件图元（兽形 3 + 通用 9） | ✅ |
| 预算：`avg_ms`（480×270 单帧，90 帧） | ≤ 1.0ms | **0.86–0.92ms**（p95 ≈2.3，max ≈15–16 首帧/换帧解码尖峰） | ✅ |
| 预算：单条峰值内存（自身增量） | ≤ 5120KB | `mem_after_rounds_kb − mem_books_kb` = 8031 − 5339 = **2692KB**（兽形帧书解码缓存：`phoenix_wings` 728×382×4≈1.06MB + 凤首/尾 + 其余懒加载） | ✅ |
| 共享底座：帧书常驻 `mem_books_kb` | 单列报告 | **5339KB**（与横扫 5330KB 同量级；兽形书不进 sheet，只在用到时解码） | 见注 |

> 注（内存取舍）：兽形图元**不塞进共享 spritesheet**（`fx_atlas_0.png` 常驻已 5.3MB，再塞会撑爆），走 .pxb 流式单帧解码。
> `PxFrameBook` 每本只保留 1 帧解码缓冲，所以「左右翼两本交替贴」会每帧解码两次 → avg 1.23ms 超预算；
> 改为**一对焰翅烘进同一帧**（`phoenix_wings` 左右镜像合成 5 姿态，一次 Blit）后降到 0.86–0.92ms，解码缓存增量 2.7MB 仍 ≤5MB。
> 帧书旋转防裁：双翼各姿态在放大垫边画布上旋转后按并集包围盒统一裁剪（±18° 摆幅翼尖不裁）。
> 门禁脚本本轮同步：`KIND_TO_ARCH` 对齐真实 `PxArchetype` 枚举；T2 增 `motion="expand"` 展开口径。
