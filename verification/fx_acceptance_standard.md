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
| D4 | `kind` 对应真实枚举 `PxArchetype` 之一（WeaponSlash / PalmFinger / LegFoot / ProjectileSummon / DomainAura，见 `Code/Combat/Fx/PixelFx/PxActionArchetype.cs`） | `fxspec.kind → archetype` 映射表命中（门禁自动校验：WeaponSlash→WeaponSlash，Ranged/Projectile/Summon→ProjectileSummon，Field→DomainAura，Dash/Mobility→ProjectileSummon\|LegFoot，Melee→WeaponSlash\|PalmFinger\|LegFoot，Hex/Boon/Oracle→DomainAura\|ProjectileSummon） |

## 三、观感（硬门槛，全部写进自检）

| 编号 | 硬标准 | 度量 / 门禁（480×270，`--bg none` 的 plain 帧） |
|---|---|---|
| V1 | 大尺寸真手绘图元：slash8 已抠帧书切件 + 缺件手绘/生图；兽形意象（龙/凤/蛇/蟒）必须用兽形图元（`build_beast_books.py` 烘的 `dragon_*/phoenix_*/snake_*/python_*` + `longkou_*`），不得拿通用旋转弧冒充兽；**禁止程序抖动多边形当造型** | 图元清单来自 `fxspec.unitsUsed` 且全部在 `PxFireAtlas.All` 里；通用件源为 `tools/pxfx_book/build_fire_atlas_src.py`，兽形件源为 `tools/pxfx_book/build_beast_books.py`（龙=slash8 真帧切件，凤/蛇/蟒=image_gen 透明底手绘大图经旋转/镜像/索引分阶，见 `verification/fx_units_board_2026-12-22.png` 第二栏）；不得引用 `build_fire_atlas.py`(v1，已删除) 产物 |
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
| T2 | 锁敌飞行/推进分两种形态：位移式（push，默认）或自身为心的展开式（expand） | 第 2 段（主体，`stageWindows[1]`）：`spec.motion="push"` → lit 质心位移 ≥ 60px（`stage1_centroid_dx ≥ 60`，投射类按质心沿瞄准方向推进）；`spec.motion="expand"` → 以自身/原点为心的展开型（凤翼、护体、领域等）lit 包围盒对角线 max/主体首帧 ≥ **1.8×**（门禁 `MIN_EXPAND_RATIO`，`stage1_expand_x`），质心位移仅记录不设门槛；**`spec.expandMetric="light"`**（整段视频帧书类：火焰拖尾自 f0 起就铺满画幅，包围盒常满幅无量纲意义）→ 改判规模扩张 = 主体段单帧光量 `Σ(r+g+b)` 峰值 / 起手段平均光量 ≥ 1.8×（同 `MIN_EXPAND_RATIO`） |
| T3 | 命中帧才炸、并延迟到命中帧结算伤害 | 爆开层（BlastBurst/WhiteCore 大尺度）只在命中时刻附近出现：`fxspec.blastAt` 必填，`blastAt ≤ hitTime` 且 `hitTime − blastAt ≤ 0.10s`（门禁自动校验）；爆焰最盛帧落在命中窗口 `[floor(HitTime*fps)-1, +1]` 内（`hit_idx` 在此窗口）；`HitTime` 与伤害结算点一致（代码复核） |
| T4 | 无目标飞满射程末端炸开 | 无目标时主体段仍推进到 `MaxAimPx` 并触发命中段（fxspec 声明 `noTarget` 行为 + 无 --aim 渲染目检/代码复核） |
| T5 | 姿态轨对齐 | 动作姿态帧与特效发力/命中帧对齐（`PostureTracks` 的 HitTime 与 `fxspec.hitTime` 相等；代码/配置复核） |
| T6 | 相邻帧主体形状必须有形变/位移（动画不能是同一张静态图的缩放淡入） | `motion="expand"` 的整段动画类：主体段逐帧 lit 掩码（`r+g+b>24`）裁到自身包围盒 → 最近邻缩到 64×64（消掉整体缩放/平移假象）→ 相邻帧 IoU，中位 δ = 1 − IoU ≥ **0.14**（门禁 `MIN_SHAPE_DELTA`，`stage1_shape_delta_med`；`spec.minShapeDelta` 可覆写）。标定：凤翼 v2「静态部件缩放淡入」δ=**0.102**（不过）；⑦ 龙口（slash8 视频抽帧）δ=**0.166**；凤翼 v3（视频帧书）δ=**0.196**（≥0.25 的相邻对占 16%） |

## 五、预算

| 编号 | 硬标准 | 度量 / 门禁 |
|---|---|---|
| B1 | fx 资产合计 ≤ 10MB | `tools/pxfx_book/asset_budget.py --limit-mb 10`（构建期 `CheckFxAssetBudget` 自动跑）。**2026-12-22 用户裁决：5MB→10MB（画质优先，旗舰整段动画帧书可上 RGBA4444 真彩；通用组合图元仍走索引色板，预算省给旗舰）** |
| B2 | 单条峰值内存 ≤ 5MB | 单条特效**自身增量** = `--bench` 的 `mem_after_rounds_kb − mem_books_kb` ≤ 5120KB；`mem_books_kb` 是共享帧书缓存首次驻留（全局底座，所有特效同一份，单独记入报告） |
| B3 | 单帧平均 ≤ 1ms | `--bench` 的 `avg_ms` ≤ 1.0（480×270 一帧绘制） |
| B4 | 整包 ≤ 16MB | 包体 zip 实测 ≤ 16MB（`zip -qr` 后看字节）。**2026-12-22 用户裁决：10MB→16MB** |
| B5 | 共享帧书常驻 `mem_books_kb` ≤ 12MB | `--bench` 的 `mem_books_kb` ≤ 12288KB（全局共享底座；2026-12-22 用户裁决上限 ≤12MB；凤翼 v3 8 阶索引 9.2MB → 画质档升级 512 色真彩后实测 11.9MB 仍 OK。注意整本常驻类帧书 payload ≈ 文件 2–2.5×：真彩整段书常驻 = 解压 RLE payload，不是文件体积；`avg_ms`（B3）与 `mem_books`（B5）在 480×270×90 帧整画布书上互相顶牛，取舍见第十节注） |

## 六、禁令

| 编号 | 硬标准 | 度量 / 门禁 |
|---|---|---|
| N1 | 无人物剪影 | 图元清单不含人形件；渲染帧不得出现黑/深色人形剪影（图元来源审计 + 人工目检） |
| N2 | 无偏蓝像素 | 任意帧 `b > r + 8` 的像素数 == 0 |
| N3 | 无夹空帧 | 活动段 `[first_nonempty, last_nonempty]` 内 lit==0 的帧数 == 0 |

---

## 六·二、审美核验（A 门，强制，**逐条**；数字全绿也不等于过）

> 2026-12-22 用户裁决（两轮）：**不能只凭门禁数字通过就交付**；兽形 38 + 通用样板这一轮、以及后续 **B1~B4 每一批/每一分片收口前**，做特效的人（执行子代理 + 主对话）必须自己逐条过一遍审美，对照三条观感基准（**凤翼 v3**、**⑦ 龙口**、**熔骨横扫 v4**），不过就当场打回重改、复验后才收口提交。

| 编号 | 审美项（逐条看 GIF + 4×2 时间轴板 + 命中帧大图） | 打回线（命中任一即打回重改） |
|---|---|---|
| A1 | **手绘火焰笔触**：像凤翼/龙口/横扫那样是手绘/真帧的火舌、焰带、爆焰、烟、余烬；不是细线条/矢量弧线/几何色块/程序抖动多边形 | 主体是细线、圆环线、纯矩形色块；或图元看起来像矢量图标 |
| A2 | **真动作演化**：形体在阶段内展开→推进/爆开→收束有余韵；每一步画面有变化（不是同一张图缩放/淡入/平移糊完整条） | 主体定型后只是原地明灭/放大；阶段间只有 alpha 变化 |
| A3 | **层次与色阶**：有暗底→主焰→白热核→飞散火星→烟/焦痕的层次；色阶用满板内亮阶，暗部压得住、亮部有白热核 | 只有一两层、糊成一片同色块、通篇灰暗或通篇惨白 |
| A4 | **像定义**：画面读得出 roster `phenomenon/motif` 里写的那件事（谁在做、打哪、什么形态）；兽形条目必须看得出是那只兽在做那个动作 | 换成别的条目名也成立（千人一面）；或与定义说的形态/方向/兽种不符 |
| A5 | **不撞脸/不互借凑数**：同一批内两两对比不雷同（不同条目不得只换色板/换位置）；不是拿别人的素材硬拼、不是「随便贴几张图元凑数」 | 与同批另一条并排看几乎同一画面；或一条里 3 个以上图元各干各的没有构图 |
| A6 | **阶段节拍**：起手(蓄势/预兆)→主体(推进/展开)→命中(爆点落在 hit 帧)→余韵(收束/余烬/烟) 四段画面都对得上 `stageWindows` | 中途突然断片、命中段没爆点、余韵段空窗 |
| A7 | **可交付观感**：放进游戏 480×270 单帧里，主形态站在画面中央清楚可辨（或按 push 推到目标点），不截断、不偏角落、不像调试图 | 主体缩在角落/超框被裁/中心被杂物挡死 |

**A 门执行口径**：
- 每条出 **A 门结论**：`通过` / `边缘可接受（写明理由）` / `打回`（打回 → 改 → 重出样本 → 复验 A 门 + 全部数字门）。
- 每个分片报告（`verification/fx_samples/_batches/<shard>/<shard>_report.md`）必须含：逐条 A 门结论 + 与三条基准并排的**同屏对照板/GIF**（接触表 `contact.png`）+ **打回记录**（哪条、毛病、怎么改的）。
- 收口交付必须附：**审美自检结论**（哪些条打回过、怎么改的、哪些是边缘可接受）+ **可给用户抽检的对照板/GIF 链接**。
- B1~B4 每一批同样走 A 门，批次不过 A 门不进下一批；用户抽查不过的片原样打回。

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
- **过数字门禁也要过审美（A 门，见六·二）**：每片/每批收口前逐条看 GIF/时间轴板/命中帧，对照凤翼 v3 / ⑦ 龙口 / 熔骨横扫 v4；不过就当场打回重改，复验后才提交；交付附审美自检结论 + 对照板/GIF 链接。
- 遇到「定义本身撑不起画面」（纯增益类 Boon、无 fxDesign 且意象极抽象）→ 打包上交用户裁决，不自行编定义。
- 单文件 ≤800 行；小批提交推送；不升版、不动 `mod.json`、不碰图标线改动。

## 八、当前进度（2026-12-22）

| 项 | 状态 |
|---|---|
| 图元底座·通用 | 12 件 v2 真帧切件（`GameResources/fx/ytbook/*.pxb` + sheet `fx_atlas_0.png`，2000×1360）；对照板 `verification/fx_units_board_2026-12-22.png` 第一栏（深/浅底大图） |
| 图元底座·生物意象（兽形） | 9 件 + 3 整段书：`dragon_head/coil`、`snake_head/body`、`python_head/coil/straight`（`tools/pxfx_book/build_beast_books.py`）；⑦ 的 `longkou_flight/longkou_blast`；凤翼 v3 的 `phoenix_flight`（480×270/90 帧/锚 0,0/**2478KB 512 色浅有损真彩**，`tools/pxfx_book/build_phoenix_books.py`）。**旧静态凤件 `phoenix_wings/head/tail` 随 v2 否决已删除**；对照板第二栏（深/浅底，phoenix_flight 抽 10 代表帧）。**不进 spritesheet**（共享 sheet 常驻 5.3MB 已满），走 .pxb 单帧解码 |
| 兽形样板（火凤临·凤翼 **v3 视频管线**） | **已过全部门禁（含新增 T6 形变门禁）**，交付物 `verification/fx_samples/px-tech-huofenglin_fengyi/`（GIF / 4×2 板 / 命中帧 f52 大图 / 与⑦并排板 / gate.json / bench.json；2026-12-22 画质档升级 512 色真彩）— 见第十节实测；v2 静态件版已废弃（用户判「丑 + 没有动作」） |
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

## 十、兽形第 1 条基准实测记录：火凤临·凤翼 `px-tech-huofenglin_fengyi`（兽形 v3 · 视频管线，`tq_huofenglin_fengyi`）

roster 定义：Field · 8 阶色板 `#100402 #351206 #531B07 #92300B #D0480F #FF5810 #FFBC8F #FFE7D2` · 3.0s / 30fps / 90 帧 ·
现象「一对完整焰翅自身后展开，凤翼张起托着人浮在半空，热浪压地，翼下所过之处只剩焦红」（fxDesign motif Summon / variant 3 / anchor Self）。

> **v2 被用户否决**（2026-12-22）：v2 用静态手绘图元（翼 / 首 / 尾）缩放淡入拼 → 「丑 + 连动作都没有」：
> 静态徽章式正面对称、棕锈硬羽片、像贴纸 / 金属浮雕，不是火焰；所谓动画只是同一张定姿图放大·缩小·淡入 + 微抖（f13→f89 同一只定姿凤凰）。
> 结论：凤族（及后续蛇/蟒）不再手拼静态件，改走 ⑦ 龙口同一条「关键姿态 → image_to_video → 抽帧 → 暖色抠火 → 帧书」管线。

**v3 管线**（`tools/pxfx_book/build_phoenix_books.py`，与 ⑦ 同源）：
1. image_gen 4 张关键姿态（纯黑底手绘火焰凤凰、四分之三侧右前：收翼蓄势 / 展翼上扬 / 下压扇风 / 收势余烬）；
2. image_to_video（seedance_2.0_fast，5s，16:9，24fps → 121 帧 1280×720）：整段连续动作（收翼火球 → 展开上扬 → 扇翼下压 + 贴地火浪 → 回弹再扇 → 收翼滑翔余烬）；
3. ffmpeg 抽源帧 → `fire_alpha` 暖色抠火（同 slash8 口径，纯黑底无剪影）+ 预乘 0.375 缩到 480×270；
4. **画质档（2026-12-22 用户裁决「放开一点体积·画质优先」后升级）**：8 阶索引（16 色）→ **浅有损真彩 512 色**（RGB 各 3bit + alpha 3bit，nibble 落点 {0,2,4,6,9,11,13,15}；4444 真彩与 3bit 肉眼无差别，对照图 `fv3_quant_cmp`）——
   同时 alpha<224 的薄雾晕清零（RGBA 全清零，只清 A 会让隐藏 RGB 噪声炸出短 run）；payload 6.79→5.86MB、帧书 2478KB（90 帧存 83，逐帧裁边 + RLE16 + zlib），运行时 `PxFrameBook.Blit`（palette=null 直通色，不再经条目 8 阶色板重映射）；
5. 写 `phoenix_flight.pxb`（480×270 / 90 帧 / 锚 (0,0) 整画布 1:1；**整本解压常驻**（`mem_books` 11.9MB ≤ 12MB），不走逐帧 zlib —— 逐帧/分组 zlib 实测 inflate 0.52ms/帧 → avg 1.6ms 破 B3 ≤1ms），`PxFireAtlas.PhoenixFlight`。
   叠层随画质档微调：命中白热闪 `white_core` 放大（0.66→1.0 倍径）+ 加一圈白热外晕（补 alpha 截断后命中帧覆盖 0.4475→0.5016，V5 ≥0.45）。

**时间轴**（演出帧 f0..f89 ← 源帧 n，分段线性）：起手 f0–f13 ← n0..n6（火球蓄势，放慢蓄势）；
展翼 f14–f46 ← n12..n45（n12 双翼爆开 **T1 1.62×**；高举上扬 → 扇动第一拍：翼下压触地 → 再扬；与源动画 1:1，不慢放不出重复帧）；
下压 f47–f68 ← n46..n68（n48 翼高举 → n50–n55 下压扫落 = 命中区 f51←n51 翼正下压中段 → n60–n66 收翼拍地）；
余韵 f69–f89 ← n70..n100（再扬 → 滑翔余势拖尾）。

**叠层**（只补不抢戏，本类只做定标 / 位移 / 上色 / 降阶查表）：起手 7 颗向心 `ember_grain` + 亮心 `white_core` 心跳；
命中段（`BlastAt=1.62`）落点白热闪（`white_core` 头两帧不透明硬切 ~0.16s）+ 贴地 `shock_ring`×2 + `flame_ribbon` 横掠热浪 ×2 + 26 颗外溅火星；
地面层 `scorch_patch`×3 翼下焦红 + 11 颗余烬（命中后才出现，余韵渐冷）；余韵 `smoke_puff`×4 + 16 颗飘散火星。
> v3 **去掉** v2 的 `blast_burst`×3 与 `comet_orb/flame_tongue`：帧书火体铺满画幅，再叠大块爆焰会盖住手绘火焰（观感像半透明纸片）；
> 命中「炸开」由帧书自身的下压拍 + 贴地火浪 + 白热闪 + 冲击环承担。

| 门禁项 | 阈值 | 实测 | 结果 |
|---|---|---|---|
| 覆盖 `dens_med`（非零帧中位） | ≥ 0.15 | **0.3232** | ✅ |
| 峰值 `dens_max` | ≥ 0.35 | **0.5016** | ✅ |
| 命中帧峰值 `hit_dens`（f52，命中窗 [50,52] 内） | ≥ 0.45 | **0.5016** | ✅ |
| 命中宽度 `hit_width_frac` | ≥ 0.40 | **1.000** | ✅ |
| 色阶数 `levels_used` | ≥ 4 | **8**（用满 8 阶） | ✅ |
| 边缘毛边 `edge_rough` | ≥ 0.25 | **0.925** | ✅ |
| 偏蓝像素 `blue_px` | == 0 | **0** | ✅ |
| 夹空帧 `interior_gaps` / 最长零覆盖 | 无 / < 3 帧 | **[] / 0** | ✅ |
| 段覆盖（4 段平均密度） | 每段有内容且可辨 | 0.1795 / 0.3307 / 0.4022 / 0.2931 | ✅ |
| T1 发力跃升（f14 / f13） | ≥ 1.5× | **1.62×** | ✅ |
| T2 主体段（motion=expand，`expandMetric=light`） | 光量峰值 / 起手均值 ≥ 1.8× | **2.74×**（19.64 / 7.16；质心位移 18.9px 仅记录） | ✅ |
| **T6 形体演化** | 相邻帧归一化剪影 IoU 中位 δ ≥ 0.14 | **0.226**（≥0.25 的相邻对 38.7%；v2 静态拼装仅 0.102 不过，⑦ 龙口 0.166） | ✅ |
| 层数 `layers`（base/body/core/spark/smoke） | ⊇ 5 角色 | 5 层 / 7 件图元（整段书 1 + 通用 6） | ✅ |
| 预算：`avg_ms`（480×270 单帧，90 帧） | ≤ 1.0ms | **0.991ms**（p95 1.87，max 6.03） | ✅（贴线） |
| 预算：单条峰值内存（自身增量） | ≤ 5120KB | `mem_after_rounds_kb − mem_books_kb` = 12219 − 11915 = **304KB** | ✅ |
| 资产：`phoenix_flight.pxb` | 单条计入 10MB 合计 | **2478KB**（fx 合计 4.75MB / 10MB，`asset_budget.py` 余量 5.25MB） | ✅ |
| 共享底座：帧书常驻 `mem_books_kb` | ≤ 12288KB（B5） | **11915KB**（通用 sheet 5.3MB + phoenix 解压 RLE payload 5.86MB；8 阶索引时代 9168KB） | ✅（余量 373KB） |

> 注（画质档取舍，2026-12-22 实测）：`PxFrameBook` 常驻内存 = 解压后的 RLE payload（≈ 文件 2–2.5×），不是文件体积；`avg_ms` 只算绘制，不含解压（除非解压放进 Decode）。
> 三条硬线（B3 avg≤1ms / B5 mem≤12MB / V5 命中覆盖≥0.45）下实测过的档位：
> - RGBA4444 真彩整本常驻：文件 4955KB，payload 8.0MB → mem_books **14219KB ✗ B5**；avg 1.022 ✗ B3；
> - 512 色（3+3bit）逐帧/分组 zlib（内存=文件体积 3405KB → mem 9642 ✓）：inflate 0.52ms/帧 → avg **1.598 ✗ B3**（分组不摊薄，inflate 耗时 ∝ 输出字节）；
> - 512 色整本常驻 + alpha<224 清零（本版）：payload 5.86MB → mem **11915 ✓**、avg **0.991 ✓**、文件 2478KB；命中覆盖靠白热外晕补回 0.5016 ✓；
> - 8 阶索引（上一版）：mem 9168 ✓ / avg 0.977 ✓ / 1747KB，但用户裁决画质优先后弃用。
> 后续视频帧书（凤族余 3 + 龙族主战）：480×270×90 帧整画布书的常驻内存/耗时代价已达上限，务必减画布（如 320×180–360×203）+ 按内容裁边，单本目标 ≤0.85MB、mem_books ≤12288KB、avg_ms ≤1ms 实测为准。`PxFrameBook` 现已支持 v2 逐帧 zlib（flags bit2）与分组 zlib（flags bit3），仅适合小 payload 书（<1.5MB）。
