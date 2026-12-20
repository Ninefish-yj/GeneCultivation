# 火系手绘分镜 · 描摹式程序化重绘动画（12 格）

> 蓝本：用户上传的笔记本手绘火系火柴人技能分镜页（1080×2400）。
> 做法：**不是抠图平移，也不是另画一套无关矢量火**——先从每格手绘里提取火焰轮廓/骨架/色阶分层作为造型依据，再由程序沿这些轮廓逐帧重新绘制（描摹式程序化重绘）。

## 流程

1. **裁剪**：`panels/*.png` 为 12 格手绘参考（其中 ⑥/⑦ 共用第 3 排左图：同一构图拆成“火焰旋风·炎兽”与“一斩成龙”两条动作）。
2. **描摹提取**（`trace_extract.py` → `traced/*.npz`）：
   - 火焰轮廓：暖色阈值 + 连通域清理，安全剔除纸底、横线、黑笔火柴人；不填大块纸缝，保留火焰之间的镂空；
   - 形状场：轮廓内外符号距离场 `sdf`、由原画明度/暖度归一得到的 `heat`（色阶层依据）；
   - 线条骨架：外轮廓多边形、红色排线笔触骨架 `red_branches`、白热高光骨架 `white_branches`；
   - 生长顺序场 `arrival`：按每格动作方向（举剑回旋角扫 / 环身放射 / 横斩轴推 / 从地面向上 / 自下而上卷涡）。
3. **逐帧程序重绘**（`fire_trace.py`，640×360 @30fps）：
   - 蓄势：源点聚气旋转弧、向心火星、火焰沿 `arrival` 自源点萌芽；
   - 出手：轮廓沿生长顺序场涌出，整体带旋/移/缩放的挥斩位移与残影；
   - 成形：平涂十级暖色带（暗红描边→大红→朱红→橙→琥珀→亮黄→浅黄→白热芯）+ 沿轮廓的红色排线笔触流动 + 白热芯脉冲沿骨架流动 + 轮廓边缘火舌摆动 + 飘散火星；
   - 命中/铺开：命中点放散碎裂弧环 + 放射火星 + 速度线；
   - 余散：按 `arrival`+噪声从焰尾向源点侵蚀碎裂，余烬/火星/地面残火/暖灰持续到最后一帧。
   - 全程用安全框（10px）裁切，任何像素不触画布边；仅用暖色（r≥g≥b），不偏蓝；**不绘制火柴人**，火柴人由游戏内真实单位姿态承担。
4. **自检**（`check_fire_board.py` → `fire_board_stats.json`）：12/12 通过——无空/近空帧、无触边、无偏蓝、无内部停顿；中位运动差分 1.76~6.77。
5. **拼图**（`make_sheets.py`）：`keyframes/` 每格 5 关键帧+手绘蓝本；`strips/` 每格连续 8 帧过渡条；`fire_board_overview.png` 3×4 总览；`manifest.json` 汇总。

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

> 说明：以上为**建议映射清单**，尚未写入 `PxTechniqueTable`。原因：测试 `tests/PixelFxTechniqueTableTests.cs` 硬约束 450 条表项必须各自保有 `px-tech-*` 特效与 Meta；而本套描摹动画是 Python 逐帧程序重绘产物（640×360 GIF），要落到游戏内运行时还需确定“预烘焙帧序列/精灵图 → PxEffect 播放”的接入层，直接改表项会破坏现有断言。原先行编写的程序化 C# 草稿（`PxFireBoard*.cs`，未提交）因造型不贴合手绘已全部移除，未混入仓库。

## 复现

```bash
cd verification/fire_board
python3 trace_extract.py          # 从 panels/ 重新提取 shape guides -> traced/
python3 render_all.py             # 并行重渲 12 条 -> /tmp/tr_frames + gifs/
python3 check_fire_board.py       # 自检 -> fire_board_stats.json
python3 make_sheets.py            # keyframes/ strips/ overview + manifest.json
```

依赖：Python3 + numpy/scipy/opencv-python/Pillow/scikit-image，ffmpeg（GIF 调色板编码）。
