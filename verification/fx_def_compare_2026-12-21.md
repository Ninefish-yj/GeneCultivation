# ⑨/⑤/⑦ 按定义重做 · 定义→阶段→实际帧 对照（2026-12-21）

事实源：`verification/ability/tech_roster.json`（不改）。实现：`Code/Combat/Fx/PixelFx/PxTech*.cs`。
渲染：`verification/scripts/render_tech37.sh px-tech-<id> <out> 30`（`--bg ground` 供观感、`--bg none` 供自检量），
无 dummies（`DUMMIES` 未设）即纯特效，GIF 与对照板均无参照火柴人。

## ⑨ 初炎·快矢（tq_chuyan_kuaishi）

| 项 | roster 定义 | 实现 | 判定 |
|---|---|---|---|
| durationSec | 1.5 | `Duration = 1.5f` | ✅ |
| fps | 30 | `Fps = 30` | ✅ |
| frames | 45 | 实渲 45 帧 | ✅ |
| motif / variant | Projectile / 1 | 掌心焰梭直射 + 单颗火核钉住（无爆炸） | ✅ |
| palette（8 阶金） | `#100402 #352215 #533722 #92643B #D09C5E #FFD888 #FFE6B2 #FFF3D8` | 同序，`gold_lance`/`gold_core` 逐像素只取板内色 | ✅ |
| kind / role | Ranged / 普攻起手 | `px-tech-chuyan_kuaishi`，Burst 无飞行体 → 有飞行体的 Projectile | ✅ |

阶段节拍（30fps）：

| 阶段 | 时间 | 帧号 | 实际帧数 | 内容 |
|---|---|---|---|---|
| 掌心聚焰 | 0–0.1667s | f0–f4 | 5 | 一点金焰（gold_core 帧0）由 0.10→0.34 缩放，三粒金火星向心收拢 |
| 金焰梭飞行 | 0.1667–0.7333s | f5–f21 | 17 | 推掌同帧射出细直金焰梭（gold_lance 3 帧按伸展比切帧），梭身两拍淡金残影 + 极短速度线，垂直压扁 0.62 |
| 金火核钉住 | 0.7333–1.50s | f22–f44 | 23 | 命中只留一颗金火核（44×44，8 帧）+ 一圈 9→16px 金芒 + 4 粒金火星，f44 前渐隐；**不放大爆炸、地面不留焦痕**（仅 0.16 透明度的 10×1.6 热感） |

自检（`check_tech37.py`，none 底量）：frames 45、interior_gaps 0、blue_px 0、dens_med 0.0036 / dens_max 0.0095、px 8→1229。
`dens_med` 低于全局下限 0.004，原因是定义本身要求「落点干净、命中只留一颗火核」，1.5s 里有 23 帧只有单颗 44×44 核，
全段中位天然低；已在 `check_tech37.py` 的 `DENS_FLOOR` 给该条 0.0025 的逐条下限（附理由），其余判据不变。

性能（`--bench --aim 176`）：冷首帧 14.84ms、均 0.090ms/帧、p95 0.154ms、60fps 预算 0.5%、帧书内存 21KB→57KB。

## ⑤ 炭爆·踩裂（tq_tanbao_cai）

| 项 | roster 定义 | 实现 | 判定 |
|---|---|---|---|
| durationSec | 1.6 | `Duration = 1.6f` | ✅ |
| fps | 30 | `Fps = 30` | ✅ |
| frames | 48 | 实渲 48 帧 | ✅ |
| motif / variant | Burst / 0 | 原地热气炸开（无飞行体），`HitTime = LaunchTime = 5/30` | ✅ |
| palette（8 阶暗炭） | `#100402 #321308 #4B1C0A #853310 #BA4C17 #DE5E1C #F1B384 #F8DBC2` | 同序，`coal_block`/`heat_wave`/`coal_dust` 只取板内色 | ✅ |

阶段节拍（30fps）：

| 阶段 | 时间 | 帧号 | 内容 |
|---|---|---|---|
| 蓄势踩下 | 0–0.1667s | f0–f4 | 后退半步、闷炭块整块坐地，裂纹由 1px 渐亮（`coal_block` 帧0–2，帧3–5 是碎裂备用） |
| 炭块碎裂 + 热浪 | 0.1667–0.55s | f5–f16 | 踩下同帧炭块碎裂 3 帧，脚底热浪环（`heat_wave` 10 帧）0.85→1.20 外扩 |
| 环锋抵达落点 | `arrive = min(0.26, 0.10 + aim/900)` | f8 起 | 目标脚下再爆一小圈（0.42→0.64 缩放，0.85 透明），近者先震远者后到 |
| 碎炭崩飞 | 0.1667–0.72s | f5–f21 | 7 块确定性伪随机碎炭（角度/距离/尺寸三组种子数组），带暗红拖尾，落地 0.55s |
| 扬尘沉降 | 0.55–1.22s | f17–f36 | 脚底 + 落点两圈扬尘（`coal_dust` 8 帧）渐隐 |
| 余烬收尾 | 1.22–1.60s | f37–f42 | 明灭余烬渐暗，f43–f47 无新增覆盖（渐隐收尾，属设计） |

自检：frames 48、interior_gaps 0、blue_px 0、dens_med 0.0155 / dens_max 0.0539、px 18→6982，全过（默认下限 0.004）。
性能：冷首帧 17.04ms、均 0.254ms/帧、p95 0.541ms、预算 1.5%、内存 44KB→271KB。

素材修正：首版 `coal_block` 用同心多边形叠色，中心被涂暗，实机看像「空洞/甜甜圈」；已改成**实心块体**
（底边压平坐地、亮面在上、右下暗面棱一笔、裂纹为自上而下的 1px 折线并随碎裂分叉变亮），体积 2.5→2.8KB。

## ⑦ 炎龙降·龙口（tq_yanlongjiang_longkou）

| 项 | roster 定义 | 实现（改前 → 改后） | 判定 |
|---|---|---|---|
| durationSec | 3.2 | `58f/24f = 2.4167s` → `3.2f` | ✅ |
| fps | 30 | `24` → `30` | ✅ |
| frames | 96 | 58 → **96** | ✅ |
| motif / variant | Summon / 4 | 炎龙自高空压下、龙口吞尽、落定散入火光 | ✅ |
| palette（8 阶赤红） | `#100402 #350E04 #531204 #922005 #D02D04 #FF3000 #FFAF89 #FFE2D0` | 帧书重抠时已逐像素吸附该板 | ✅ |

阶段节拍（30fps，帧书沿用已清干净的 `longkou_flight` 43 帧 + `longkou_blast` 15 帧，按需重采样到时间轴）：

| 阶段 | 时间 | 帧号 | 显示帧数 | 帧书取帧 |
|---|---|---|---|---|
| 蓄势 | 0–0.30s | f0–f8 | 9 | flight 0–3（慢放），起势 0.35→1.0 淡入 |
| 斩出 | 0.30–0.50s | f9–f14 | 6 | flight 4–8 |
| 飞行 | 0.50–2.50s | f15–f74 | 60 | flight 9–42（34 帧铺 60 显示帧），缩放由 0.82 平滑过渡到按目标距离的 `kAim`，末帧龙首正落目标 |
| 命中爆焰 | 2.50–3.05s | f75–f91 | 17 | blast 0–12（13 帧铺 17 显示帧），贴目标中心 `(OriginX+aimX, OriginY-aimY-26)` |
| 余烬 | 3.05–3.20s | f92–f95 | 4 | blast 13–14，整段再降 35% 透明度渐隐 |

自检：frames 96、interior_gaps 0、blue_px 0、dens_med 0.078 / dens_max 0.3951、px 930→51208，全过（480×270 大画布放宽档）。
性能：冷首帧 21.64ms、均 0.672ms/帧、p95 1.249ms、预算 4.0%、内存 3.34MB→4.11MB（三本帧书合计）。

命中段逐帧人工扫查（f75–f95 放大 2×）：无黑块、无小人剪影；右侧灰色条状是原片烟尘被抬亮后的冷灰拖尾（暖灰、非蓝），
不属于剪影残留。f92 之后是余烬/烟尘渐隐，画面主体按设计收空。

## 素材与代码变更清单

- 新增图元（`tools/pxfx_book/build_atlas_books.py` → `GameResources/fx/ytbook/`）：`gold_lance`(150×36,3帧,1.0KB)、
  `gold_core`(44×44,8帧,4.9KB)、`coal_block`(58×46,6帧,2.8KB)、`heat_wave`(210×124,10帧,16.9KB)、`coal_dust`(150×80,8帧,4.3KB)，合计 29.9KB。
  全部素材新建，不借 slash8 的橙红件。
- 代码：`PxTechChuyanKuaishi.cs`（重写）、`PxTechTanbaoCai.cs`（重写）、`PxTechYanlongjiangLongkou.cs`（时间轴改 3.2s/30fps/五段）、
  `PostureTracks.Extra.cs`（三条时长跟随 1.5/1.6/3.2）、`tests/PixelFxDirectionalTests.cs`（断言改 30fps/3.2s/2.5s、⑨⑤ 1.5/1.6、
  满射程命中覆盖下限按定义分档 ⑦300/⑨120/⑤300）、`verification/scripts/check_tech37.py`（加 `DENS_FLOOR` 逐条下限）、
  `verification/scripts/stage_strobe.py`（新增，阶段对照条生成器）。
