# 火系特效资产链：共享图集 + spritesheet + PXFB v2 索引帧（体积/内存/耗时实测）

日期：2026-12-21　　对应 roster：`verification/ability/tech_roster.json`（450 条技巧）
渲染口径：480×270、原点 (72,232)、`ground` 底、30fps；自检 `verification/scripts/check_tech37.py`。

---

## 一、结论先行

| 指标 | 目标 | 实测 | 状态 |
|---|---|---|---|
| `GameResources/fx` 总资产（450 条共用） | ≤ 5MB | **2.13MB**（2,233,512 B） | ✓ 余量 2.87MB |
| 共享火元素图集（sheet 单张 PNG + manifest） | ≤ 1.5MB | **318.5KB**（2000×1360、47 帧）+ 3.9KB manifest | ✓ |
| 12 本图元索引帧书（sheet 的回退/对照后端） | — | **287.4KB**（原 846.8KB） | ✓ |
| ⑦ 炎龙降·龙口 专属素材（flight 43 帧 + blast 15 帧） | ≤ 1.2MB | **1.50MB**（975.5 + 560.5KB） | ✗ 见第五节 |
| 新增一条技巧的素材增量 | 0 | **0 字节**（只组合图元 + 换色板/节拍） | ✓ |
| 整包（GameResources + mod.json + Locales + icon，zip） | ≤ 10MB | **9.97MB**（`GameResources` 未压缩 9.54MB） | ✓（贴边，见第五节） |
| 构建 | 0 error | **0 error**（8 warning 均为既有未使用字段） | ✓ |
| 测试 | 全绿 | **463 / 463** | ✓ |
| 画质 | 画面与节拍不变 | ⑦ 96 帧渲染 **96/96 逐字节相同**（v1 帧书 vs v2 帧书） | ✓ |

资产体积：**4.71MB → 2.13MB（−55%）**；其中 ⑦ 的三本素材书 3.3MB → 1.99MB，图集图元 847KB → 287KB。

---

## 二、存储格式：PXFB v2

统一前缀 `PXFB` + 版本字节，v1/v2 由 `PxFrameBook` 按版本分支，旧文件不改也能读。

```
v1（旧）：w,h,n | 每帧 u32 len + 16bit RGBA4444 的 RLE        —— 整画布、无 zlib
v2（新）：'PXFB' 02 flags | zlib( payload )
  payload := u16 w, u16 h, u16 nFrames, u16 nSlots
             nSlots × u16  slot → frame
             nFrames × { u16 ox, oy, w, h; u32 len; len 字节 RLE }
```

三条省体积的手段，各自都与"画面不变"解耦：

1. **逐帧裁透明边 + 包围盒偏移**：480×270 的整屏帧里有效像素常常不足 15%。帧里只存包围盒，
   解码时贴回原画布坐标，**调用方锚点/坐标一律不用改**。
2. **两种像素模式**
   - `index`（1 字节/像素 = 4bit 色板序号 + 4bit alpha）：索引帧书/共享图集用。硬边手绘只有 8~9 阶，
     色深本来就是 4bit，压缩后**像素完全不变**（运行时仍 `nibble*17` 还原、仍按条目色板现查现上色）。
   - `color`（RGBA4444，2 字节/像素）：手绘素材帧书用。它们单帧有 560~4000 种颜色，
     压成 16 阶会断层，所以**不降色深**，只靠裁边 + zlib 省（实测 1.99MB / 3.3MB）。
3. **帧去重 + slot 索引表**：完全相同的帧只存一份，播放仍按 slot 走，**帧数与节拍不变**
   （`longkou_flight` 43 → 41 本、`smoke_puff` 6 → 4 本）。

---

## 三、共享火元素图集：一份图元，450 条只组合

12 个被代码引用的图元（`PxFireAtlas` 常量表与锚点一一对应）：

| 图元 | 尺寸 | 帧 | v2 体积 | 用途 |
|---|---|---|---|---|
| `arc_rot` | 326×314 | 9 | 86.0KB | 弧身（-52°..+52° 预烘 9 个角度，`ArcU(deg)` 取帧） |
| `blast_burst` | 280×280 | 6 | 86.6KB | 命中爆开 |
| `white_core` | 200×212 | 8 | 63.0KB | 白热核 |
| `smoke_puff` | 240×199 | 6（存 4） | 12.3KB | 冷却成烟 |
| `comet_orb` | 240×240 | 1 | 9.7KB | 真火焰球弹体头 |
| `flame_ribbon` | 320×177 | 1 | 8.1KB | 厚尾焰 |
| `shock_ring` | 280×98 | 1 | 5.7KB | 贴地冲击环 |
| `flame_tongue` | 180×109 | 1 | 4.9KB | 起手薄焰/余韵火舌 |
| `streak_thrust` | 220×87 | 1 | 3.4KB | 直刺火束（锚=左端中线） |
| `streak_tail` | 220×87 | 1 | 3.3KB | 同一件的镜像（锚=右端中线），烘焙期烘 |
| `ember_grain` | 53×53 | 9 | 2.7KB | 沿途火星/余烬 |
| `scorch_patch` | 320×43 | 3 | 1.8KB | 地面灼痕 |

合计 **287.4KB**，12 件 / 47 帧。

**sheet 打包**（`tools/pxfx_book/pack_sheet.py`）：shelf 装箱 → 手写 8bit 灰度+alpha PNG
（color type 4、逐行 filter=0、`zlib -9`）+ `fx_atlas.json`（每图元每帧的矩形 `s/x/y`、锚点、帧数）。
`GameResources/fx/atlas/fx_atlas_0.png` = 2000×1360、**318.5KB**；manifest 3.9KB。

对齐要点（踩过的坑）：`.pxb` 是 RGBA4444，运行时按 `nibble*17` 解码；Python 侧看图时是 `nibble<<4`。
sheet 的灰度/alpha 必须存**运行时那一套值**（`(v>>4)*17`），否则两条后端差 1/255~17/255，逐像素等价直接断掉。

---

## 四、运行时两条后端 + 实测

- `PxSheetAtlas`：整张 sheet **解码一次常驻**（5.19MB 灰度+alpha 缓冲），按矩形 blit；`Enabled=false` 即回退。
- `PxFrameBook`：`.pxb` 流式单帧解码，只缓存当前帧（480×270 画布 518KB）。
- `PxFireAtlas.Blit`：sheet 优先、`.pxb` 回退，调用方无感。

`--bench-atlas`（12 图元 / 47 帧，同一帧集）：

| 后端 | 载入 | 解全部帧 | 单帧 | 常驻内存 | 存盘体积 |
|---|---|---|---|---|---|
| sheet（1 张 PNG） | 106.5ms（一次性） | **7.66ms** | **0.163ms** | 5.19MB | 318.5KB |
| `.pxb` v2 索引帧 | 61.3ms | 21.74ms | 0.464ms | 490KB | 287.4KB |
| `.pxb` v1（改造前） | 45.9ms | 18.35ms | 0.39ms | 860KB | 846.8KB |

结论：sheet 取帧快 ~2.8×、存盘只比压缩帧书大 11%，代价是 5.19MB 常驻——
**所以 sheet 只装共享小件，整屏长序列继续走 `.pxb`**。

⑦ 单条（`--effect px-tech-yanlongjiang_longkou --bench`，96 帧）：

```
avg 0.564ms/帧   p95 1.149ms   max 3.408ms   冷启 59.5ms
mem_books 2.95MB  → 多轮后 4.36MB      帧预算占用 3.4%（60fps 的 16.7ms 里）
```

---

## 五、两条没达标的指标（如实记录）

**1）⑦ 专属素材 1.50MB > 1.2MB。**
`longkou_flight`(43 帧 480×270) + `longkou_blast`(15 帧) 是**真彩手绘**素材：单帧 560~4000 种颜色、
画面是拍平的火焰渐变。已榨干无损手段（裁边 + slot 去重 + zlib）：

| 方案 | 体积 | 画面 |
|---|---|---|
| v2 `color`（当前采用） | **1.99MB**（三本含 blast_core）/ 1.50MB（⑦ 用的两本） | 与 v1 **逐像素相同** |
| 每本 256 色调色板（最近色，无抖动） | 1.72MB | 平均误差 2.12/255，最大 185（个别稀有色调丢失） |
| 4bit 16 阶索引（与共享图集同口径） | ~0.4MB | 火焰渐变会明显断层，**不可用** |

结论：1.2MB 只有"降色深到 16 阶"才做得到，而那是画面质变。选择保画面：**1.50MB**。
这与整条链 ≤5MB 不冲突（fx 现在 2.13MB，余量 2.87MB）。

**2）整包 9.97MB 贴着 10MB 上限。**
构成：`GameResources` 9.54MB（其中 `ui/ability_icons` 5.23MB、`fx` 2.13MB、`otherAssets` 1.15MB）。
即：**整包的体积大头已经不在特效，而在 450 张技能图标**。特效这侧再做优化收益已经很小，
要把包体往下压得动 `ui/ability_icons`（缩尺寸或换 8bit 索引 PNG），那是另一条线的活。

---

## 六、门禁与复现

- **构建期资产预算断言**（`GeneCultivation.csproj` 的 `CheckFxAssetBudget`，`BeforeTargets="Build"`）：
  `python3 tools/pxfx_book/asset_budget.py --limit-mb 5`，超限直接中断构建并打印按文件的体积榜。
  本地 Windows 无 python3 时用 `-p:SkipAssetBudget=true` 跳过。
- **等价测试**（`tests/PixelFxSheetTests.cs`）：sheet 覆盖全部图元、锚点与 `PxFireAtlas` 一致、
  sheet 与 `.pxb` 在多种缩放/位移下**逐像素相同**（含 alpha）、`Enabled=false` 能回退。
- **构件单独测试**（`tests/PixelFxArchetypeTests.cs`）：每件至少 1 帧、合计 ≥40 帧、锚点齐全、
  `PxActionArchetype` 引用的图元都在册。

复现命令：

```bash
python3 tools/pxfx_book/build_fire_atlas_src.py            # 素材 → 12 本 v2 索引帧书
python3 tools/pxfx_book/pack_sheet.py                      # 帧书 → sheet + manifest
python3 tools/pxfx_book/asset_budget.py --limit-mb 5       # 体积门禁 + 体积榜
~/dotnet8/dotnet tools/pxfx-render/bin/Release/net8.0/pxfx-render.dll --bench-atlas
```

素材原件（`blast_core / fire_wave / fire_orb / dragon_spear`）不进包体，放在
`tools/pxfx_book/src_books/`：它们只在烘焙图元时被读一次，运行时用的是切出来的图元。
