# 火系手绘分镜 · 分层平涂 cel 程序化重绘（12 格）

> 蓝本：用户上传的笔记本手绘火系火柴人技能分镜页（1080×2400）。
> 本轮 v2 按抖音手绘特效教程《如何画好风格化特效（火）》的方法论重做，并融合火柴人火系特效与元素特效参考：
> **外轮廓剪影（大形/长尖/缺口/脱体碎火）→ 亮暗二分 → 暗部第二层 → 最深局部压边/前后遮挡 → 少量火星**；
> 所有色块都是逐帧重新生成的矢量多边形（沿手绘流场波动、沿分镜路径生长、破裂成碎片、余晖分层衰减），**不是整张位图平移/缩放，也不是 v1 那种发虚的描摹排线+渐变**。

## 工艺流程

1. **裁剪**：`panels/*.png` 为 12 格手绘参考（⑥/⑦ 共用第 3 排左图：同一构图拆成“火焰旋风·炎兽”与“一斩成龙”两条动作）。
2. **描摹提取**（`trace_extract.py` → `traced/*.npz`，v1 沿用）：
   - 暖色阈值 + 连通域清理得到火焰 `mask`；符号距离场 `sdf`；原画明度/暖度归一 `heat`；生长顺序场 `arrival`；轮廓/骨架备用。
3. **教程式形状建模**（`cel_build.py` → `cel_models/*.pkl.gz`）：
   - **外轮廓**：对每个主连通域做高斯等值轮廓平滑（pad 后 `find_contours`，避免贴边轮廓被弦线封成三角形）+ Douglas-Peucker 简化，得到干净实心剪影（最大 5 块）；14~520px 小连通域保留为脱体碎块。
   - **亮暗二分**：`vector_inner_layers()` 在剪影内做流场偏置的内缩（向运动前缘偏移，尾侧留厚暗边），再从阴影侧沿流向切入 2~4 个流线楔形缺口，亮部面积约 25%~54%，不呈同心贴纸轮廓。
   - **亮芯/白热高光**：在亮部内继续前移内缩，强制亮芯 ≤ 38% 亮部、白热 ≤ 30% 亮芯，只做小面积火芯。
   - **暗部第二层**：暗区远点采样 + 1~3 大楔形，并新增沿尾侧轮廓向流入渗的 `dark_licks`（#C93A12）。
   - **最深压边/遮挡**：沿轮廓阴影侧法向生成 1~2 片弧形厚压边（#5A1508），只压局部边缘不描边。
4. **逐帧形状渲染**（`fire_cel.py` + `cel_shapes.py`）：
   - **平涂色板（克制 4 层 + 白热/火星）**：#FFC24A / #FFD98A / #FFF7DA 亮部与火芯，`#E8501A` 外焰暗面，`#C93A12` 暗部第二层，`#5A1508` 最深压边，#F57A1E 少量受光小舌；背景 `#150F0D`，地面平涂阴影。
   - **形状级连续变形**：每个多边形顶点按 `sdf`/`arrival` 采样流场后做法向波 + 沿流场摆动/涌动（外轮廓→亮部→亮芯→白热→压边 分振幅与相位）；压边/蚀刻随轮廓同源变形。
   - **生长**：`clip_region(prog, t)` 沿分镜路径（角扫 / 轴推 / 放射）推进，生长前缘带正弦抖动（不是直线切面）；各层按外轮廓→亮部→暗部二层→亮芯→白热→最深压边 依次延迟出现。
   - **节拍**：蓄势（2~4 帧聚拢：旋转平涂弧 + 向心菱形火星 + 小焰芽）→ 涌出/挥斩（沿路径涌出 + 平移/旋转/缩放位移）→ 成形流动（色块涌动 + 边缘锯齿短火舌 + 脱体碎火片沿流飘飞）→ 命中/铺开（断弧冲击波 + 放射尖刺，`impact` 配置生效）→ 余晖余散（外轮廓先侵蚀、亮部→亮芯→白热依次保留，核心最后熄灭；源点平涂余烬床 + 滞留火星，地面残余热浪弧）。
   - **辅助物理感**：少量沿流向呈“近源密远端疏”的火星/碎屑（~14 颗、斜向菱形、点状到为止）；2 条低对比上浮热浪波纹；10px 安全框硬裁切，不触边、不偏蓝、不画火柴人（动作姿态由游戏内单位承担）。
   - **GIF**：ffmpeg 64 色 palettegen + `dither=none`（平涂风格不抖动），640×360 @30fps，0.8~1.6s。
5. **自检**（`check_fire_board.py` → `fire_board_stats.json`）：帧源 `/tmp/cel_frames/<name>/f%03d.png`；检查无空/近空帧（≥120px）、无触边、无偏蓝、连续运动、平涂层存在（base/light/hot 帧数门槛）、最深压边存在、平涂色块占火像素比 ≥45%。**12/12 全部 OK**。
6. **拼图**（`make_sheets.py`）：
   - `keyframes/<name>_keyframes.png`：5 关键帧（蓄势/涌出/成形/命中铺开/余晖余散）+ 手绘蓝本 + 教程分层色板对照；
   - `strips/<name>_strip.png`：连续 8 帧过渡条；
   - `fire_board_overview.png`：3×4 总览；
   - `manifest.json`：汇总（style/method/palette/frames/qa/建议映射）。

## 自检汇总（v2 cel）

| panel | frames | dur(s) | lit min/med/max | edge px | blue px | motion med | motion p90 | flat frac |
|---|---|---|---|---|---|---|---|---|
| 01_overhead_arc | 40 | 1.30 | 539/32156/37955 | 0 | 0 | 2.29 | 4.50 | 0.89 |
| 02_back_arc_wall | 44 | 1.43 | 521/26921/32243 | 0 | 0 | 1.68 | 3.98 | 0.87 |
| 03_downslash_crescent | 39 | 1.27 | 542/16398/18664 | 0 | 0 | 1.59 | 2.50 | 0.81 |
| 04_ring_pillars | 45 | 1.47 | 529/57525/71810 | 0 | 0 | 2.93 | 6.99 | 0.88 |
| 05_rolling_wave | 44 | 1.43 | 449/49580/72320 | 0 | 0 | 2.17 | 7.38 | 0.93 |
| 06_vortex_beast | 44 | 1.43 | 526/70551/80749 | 0 | 0 | 2.83 | 7.88 | 0.91 |
| 07_dragon_slash | 39 | 1.27 | 526/70442/83072 | 0 | 0 | 3.40 | 9.01 | 0.90 |
| 08_fan_blades | 37 | 1.20 | 530/40297/56774 | 0 | 0 | 3.81 | 6.16 | 0.86 |
| 09_palm_beam | 40 | 1.30 | 538/44087/61149 | 0 | 0 | 2.68 | 6.57 | 0.89 |
| 10_sweep_arc | 38 | 1.23 | 534/19548/22131 | 0 | 0 | 1.44 | 3.25 | 0.87 |
| 11_c_vortex | 45 | 1.47 | 523/34033/63052 | 0 | 0 | 2.96 | 5.59 | 0.89 |
| 12_flame_shield | 45 | 1.47 | 527/37141/45216 | 0 | 0 | 1.32 | 3.96 | 0.93 |

> `flat frac` = 与平涂色板（±12）匹配像素 / 全部火像素；其余为抗锯齿边缘。v2 全部 0.81~0.94，确认不是渐变/发虚描摹。

## 12 格清单与建议映射

| # | 分镜 | 特效 id | 时长 | 帧数 | GIF | 建议接入技巧（语义最贴合） |
|---|---|---|---|---|---|---|
| ① | 举剑回旋火弧 | `fireboard-01-overhead-arc` | 1.30s | 40 | `gifs/01_overhead_arc.gif` | `tq_huofenglin_yilve` 火凤临·翼掠（回旋火弧） |
| ② | 回身背斩·火墙 | `fireboard-02-back-arc-wall` | 1.43s | 44 | `gifs/02_back_arc_wall.gif` | `tq_xiaotianyan_zhangbi` 啸天炎·障壁（火墙成壁） |
| ③ | 过顶下劈·火月牙 | `fireboard-03-downslash-crescent` | 1.27s | 39 | `gifs/03_downslash_crescent.gif` | `tq_yanchi_chilve` 焰翅·翅掠（下劈火弧） |
| ④ | 环身火柱 | `fireboard-04-ring-pillars` | 1.47s | 45 | `gifs/04_ring_pillars.gif` | `tq_huofenglin_fengzhu` 火凤临·封柱（四柱拔起合拢） |
| ⑤ | 贴地翻滚火浪 | `fireboard-05-rolling-wave` | 1.43s | 44 | `gifs/05_rolling_wave.gif` | `tq_chimang_zhalie` 炽蟒·炸裂（贴地火龙卷）；备选 `tq_mentan_relang` 闷炭·热浪 |
| ⑥ | 火焰旋风·炎兽 | `fireboard-06-flame-vortex-beast` | 1.43s | 44 | `gifs/06_vortex_beast.gif` | `tq_xiaotianyan_xuanchang` 啸天炎·旋场（旋涡场） |
| ⑦ | 一斩成龙 | `fireboard-07-dragon-slash` | 1.27s | 39 | `gifs/07_dragon_slash.gif` | `tq_yanlongjiang_longkou` 炎龙降·龙口；备选 `tq_yanlongjiang_zhuiying` 炎龙降·坠影 |
| ⑧ | 扇形焰刃 | `fireboard-08-fan-blades` | 1.20s | 37 | `gifs/08_fan_blades.gif` | `tq_xuanyan_xuanren` 旋焰·旋刃（多道焰刃） |
| ⑨ | 推掌焰束 | `fireboard-09-palm-beam` | 1.30s | 40 | `gifs/09_palm_beam.gif` | `tq_chuyan_kuaishi` 初炎·快矢（掌心直焰）；备选 `tq_luhou_hongliu` 炉喉·洪流 |
| ⑩ | 横扫火弧 | `fireboard-10-body-sweep-arc` | 1.23s | 38 | `gifs/10_sweep_arc.gif` | `tq_yanlun_fusao` 焰轮·辐扫（贴地横旋一圈） |
| ⑪ | 卷身烈焰旋风 | `fireboard-11-c-vortex` | 1.47s | 45 | `gifs/11_c_vortex.gif` | `tq_xuanyan_woxin` 旋焰·涡心火（身周成涡） |
| ⑫ | 焰盾 | `fireboard-12-flame-shield` | 1.47s | 45 | `gifs/12_flame_shield.gif` | `tq_lubi_hongbi` 炉壁·红壁（身前烧红之壁）；备选 `tq_longxi_rezhang` 龙息·热障 |

> 说明：以上为**建议映射清单**，尚未写入 `PxTechniqueTable`。原因：`tests/PixelFxTechniqueTableTests.cs` 硬约束 450 条表项必须各自保有 `px-tech-*` 特效与 Meta；而本套动画是 Python 逐帧渲染产物（640×360 GIF/帧序列），落到游戏内运行时还需确定“预烘焙帧序列/精灵图 → PxEffect 播放”的接入层，直接改表项会破坏现有断言。

## 文件

- `trace_extract.py`：手绘 → `traced/*.npz`（`fire_trace.py` 仍提供 `SPECS`/`TracedArt` 作为分镜节拍与形状场后端；其 v1 `render_frame` 不再被主流程调用）。
- `cel_build.py`：`traced` → `cel_models/*.pkl.gz`（v2 教程式分层形状模型）。
- `cel_shapes.py`：边缘短火舌/脱体碎火片/暗部二层舌/稀疏火星的形状库。
- `fire_cel.py`：v2 逐帧形状渲染 + GIF 编码入口。
- `check_fire_board.py`：自检；`make_sheets.py`：关键帧/过渡条/总览/manifest；`render_all.py`：一键全流程。

## 复现

```bash
cd verification/fire_board
python3 render_all.py             # cel_build -> fire_cel -> check_fire_board -> make_sheets
```

依赖：Python3 + numpy/scipy/opencv-python/Pillow/scikit-image/shapely，ffmpeg。
