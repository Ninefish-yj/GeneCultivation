# 离线程序化特效预览器 · 设计基线（#413）

> 目的：不启动 WorldBox，在浏览器里批量预览 StageSpec 条目三段特效的选型/配色/节奏/段位递进，供 #410 观感重做对比验收。
> 性质：**开发工具**，放 `AbilitySystemDesign/preview/`，不进模组打包（模组包仅 Code/Locales/GameResources）。

## 1. 边界（先讲清不做什么）

- 图元为**占位几何**：按 85 键语义大类映射到 Canvas 基本形状（环/弧/球/柱/链/刃/扇/点团/波纹/法阵/雾团/星芒/花瓣），**不追求与烘焙 Sprite 像素一致**。像素级造型属 L2 图元资产，不在本工具复刻。
- 未复刻项（预览与实机有差异，以实机为准）：弹道曲线/追踪/弧高、扭曲 Twist、拖尾 TrailSystem、残像/风线/挤压拉伸、帧书动画、骨骼/虚影、震屏位移、命中反馈与残留订阅层、Brightness/Intensity/Pulse/Wave 材质增益。
- 本工具只读规格数据，不改任何 .cs / override.json / StageSpec。

### 1.1 giant 视图地面单位帧（离线预览参照）

- `giant`（巨灵虚影）视图的地面人群与主角，使用内联的原版人类单位像素帧作地面比例参照：`male / female` 各 2 帧行走姿态，base64 内嵌于单文件；帧未解码就绪时回退原几何剪影占位。
- 口径：这些帧为 WorldBox 版权素材，**仅用于本开发工具离线预览场景的地面参照**；本目录不进模组分发包，不在实机模组内作为单位贴图使用，也不复刻其造型/服饰/配色到自研图元。

## 2. 数据导出口径

Python 脚本 `export_preview_data.py` 导出条目数据（中间产物 `preview_data.js/.json`），并入单文件 `index.html` 内联 `window.PREVIEW_DATA`：
- 骨架读 `AbilitySystemDesign/特效规格.json`（num/stage/name/series/pattern/tier/timeline/cast.art/cast.sub_art/cast.aux/evolve.rgb/evolve.scale/evolve.t_mult/env）。
- `cs_override.json` 命中段覆盖 art/sub/extra/rgb/scale/tmul（未命中回落 json）。
- 数字 Tier 从 `skill-fx-audit/all_entries.csv` 取（json 里是文字档 D级 等，不直接用于 TierScale）。
- 输出结构：
```
{ "entries": [ { "id","name","series","seriesEn","tier","pattern","kind",
  "stages":[ { "art","sub","extra":[],"rgb","scale","tmul","flt":[29] } ×3 ] } ] }
```

### 2.1 flt[29] 字段顺序（照抄 CodexStageFx 构造器，不得错序）

| idx | 字段 | idx | 字段 |
|---|---|---|---|
| 0 | Windup | 15 | Brightness |
| 1 | Charge | 16 | Intensity |
| 2 | Release | 17 | PulseFreq |
| 3 | Impact | 18 | WaveAmp |
| 4 | Settle | 19 | LengthScale |
| 5 | Size0 | 20 | WidthScale |
| 6 | Size1 | 21 | Curve |
| 7 | Alpha0 | 22 | Twist |
| 8 | Alpha1 | 23 | Ballistic(0 Straight/1..3) |
| 9 | Life | 24 | HomingTurn |
| 10 | Spin | 25 | ArcHeight |
| 11 | Count | 26 | CurveBend |
| 12 | Ring0 | 27 | Blend(0 Auto/1/2) |
| 13 | Ring1 | 28 | Anchor(0 Center…) |
| 14 | HitStop | | |

### 2.2 全局口径（照搬 AbilityCodexFx.cs）

- `ScaleBoost = 1.8`；`Px = 1/128`。
- `TierScale`：5→1.05，6→1.10，7→1.18，8→1.28，9→1.40，其余 1.00。
- `scale = (fx.Scale>0?fx.Scale:1) * TierScale(tier) * ScaleBoost`；`s0=max(0.04, Size0*scale)`，`s1=max(0.08, Size1*scale)`，`life=max(0.12, Life*tmul)`。
- 相位：`LeadTime=(Windup+Charge)*tmul`，`ImpactDelay=(Windup+Charge+Release)*tmul`。
- 颜色：Rgb 拆 r/g/b/255；Envelope 信封 clear(α0=0)→mid(α0)→hi(rgb*0.55+0.45,α0)→mid→end(α1)；Fade 信封 clear→mid(α0)→end(α1)。

## 3. Pattern 形态编排复刻口径（10 类，源自 AbilityCodexFx.cs）

- **Burst（默认）**：Count(clamp 1..6) 个径向均分 2π；偏移 s1*0.35；延迟 LeadTime + i*0.02；尺寸 s0*(1+0.06i)→s1；Envelope；自旋 ±Spin 交替；多粒子径向外移，单粒子小幅上浮。SubArt 件延后 Release*tmul*0.15，缩放 0.8/0.65，寿命*0.9，反向自旋。
- **Projectile**：from 起手偏移 (0,0.25)，方向归一；飞行时长 Release*tmul，速度 clamp(mag/flight,2,18)，寿命 min(life,flight)；命中点补 1 个 Burst。
- **Field**：主件驻留 life；副件延迟 life*0.1，缩放 0.6/0.7，寿命*0.8，反向自旋。
- **Summon**：双环延迟 i*0.05，缩放 (0.85+0.32i)/(0.95+0.28i)，寿命 0.92-0.12i；光柱延迟 0.06，缩放 s1*0.24→s0*0.42；Burst 2 个延迟 0.12。
- **Attach**：贴附偏移 (0,0.3)，尺寸 s1*0.35→0.55；2 跳环延迟 life*(0.22+i*0.34)，缩放 0.30→0.62，α 到 0。
- **Buff**：主件跟随偏移 (0,0.2)；3 环绕光点相位 120°，延迟 i*0.055，偏移 cos/sin*s1*0.52；底环驻留。
- **Wave**：3 圈延迟 i*0.085，缩放 (0.55+0.24i)/(0.72+0.24i)，寿命 1+0.16i；补 1 Burst。
- **Beam**：from→to 直线，线宽比 0.14，旋转路径角；核心件缩放 dist*0.8 / s1*0.5；命中 Burst 延迟 beamLife*0.6。
- **Chain**：Count 段折线，段中点/段角，延迟 i*0.02；命中 Burst。
- **Slash**：3 弧延迟 i*0.05，角 ang+(i-1)*16°，缩放 (0.90+0.07i)/(0.92+0.06i)；命中 Burst。

## 4. 图元键 → 占位几何映射

依据 `skill-fx-audit/art_key_semantics.md` 的"适用机制/形态"列归大类：
- 环/法阵/印记 → 同心圆 + 径向刻度；弧/刃 → 扇弧；球/ orb/火团/雾团 → 填充圆 + 边缘噪声点；柱/光柱 → 竖矩形 + 渐变；链/电流/线 → 折线/节点；花瓣/莲/花 → 径向瓣片；星芒/碎屑 → 散射点；波纹/涟漪 → 扩散环；沙漏/时钟 → 扇形+指针（占位）。
- 映射表在 JS 内建 `KEY_SHAPE`：键名 → 形状大类 + 变体；闭集外键兜底法阵形。存疑键先标通用圆/环，不臆造细节。

## 5. UI 与导出

- 左侧：系别筛选 + 条目列表（名/号/Tier/Pattern），搜索框；右侧画布 + 信息栏（条目/段位/Art/Sub/Extra/Rgb/Pattern/Tier）。
- 控件：段位 1/2/3 切换、播放/暂停、循环、倍速(0.5/1/2)、单步；同条目三段并排对比开关。
- 导出：当前段录 WebM（MediaRecorder canvas.captureStream）；可选逐帧 PNG 序列打包下载（MVP 先 WebM）。
- 画布背景深灰棋盘格，便于看 α；占位形状用 Rgb 着色，半透明叠加。

## 6. 落地顺序

1. `export_preview_data.py` 导出条目数据（Element 33 条先通），并入单文件 `index.html` 的 `window.PREVIEW_DATA`。
2. 渲染/UI/导出全部内联在 `index.html`，双击浏览器打开即可，无构建依赖。
3. Element 样板跑通验收后，导出脚本切全 12 系。
