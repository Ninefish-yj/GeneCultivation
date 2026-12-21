# 技能图标压缩：RGBA → 8bit 索引色 + tRNS

日期：2026-12-22　　目录：`GameResources/ui/ability_icons/`　　脚本：`tools/ability_icons/repack_icons.py`

## 一、结论

| 项 | 压缩前 | 压缩后 |
|---|---|---|
| `ability_icons` 全目录（150 张） | **5.23 MB** | **1.50 MB**（−71%） |
| 其中 136 张 512×512 | 4.95 MB | **1.47 MB**（平均 ~11KB/张） |
| 单张最大 `sprite_131.png` | 70.6 KB | 20.2 KB |
| 14 张 32×32 彩色小图标 | 未动（非单色，不量化色相） | 未动 |
| 整包 zip（含 GameResources/exe 之外的全部包内文件） | 9.97 MB | **6.48 MB** |

## 二、做法（无损可还原，加载代码零改动）

136 张图标是「单色深红 `#9B1C16 (155,28,22)` + 只有 alpha 变化」的纹章剪影：原文件是 RGBA 4 通道，
RGB 三通道在同一像素上完全相同，纯属浪费。

重打包为 **索引色 PNG（color type 3）+ tRNS**：
- 调色板 256 项全部写 `(155,28,22)`；
- 像素值 = 量化到 16 级的 alpha（`round(a/17)*17` ∈ {0,17,...,255}）；
- `tRNS = bytes(range(256))`（调色板下标即 alpha，下标 0/17/.../255 分别对应 0/17/.../255 透明）。

因此任意标准 PNG 解码器（Unity `Texture2D.LoadImage`、NCMS `Sprites.LoadSprite`）解出来的仍是
「深红单色 + 16 级透明」的 RGBA 图，`AbilityIconCache` / `GeneIconCache` / NCMS 加载路径**一行都不用改**。

PNG 块结构（`sprite_001.png` 实测）：`IHDR(13) PLTE(768) tRNS(256) IDAT(11201) IEND(0)`。

## 三、校验

`python3 tools/ability_icons/repack_icons.py --check`：
- 136 张逐张解码回 RGBA，与 `tools/ability_icons/src_icons/` 的原件比对；
- **alpha 最大差 = 8**（≤8 合格，即量化步长一半）；alpha>0 处 RGB 与原件完全相等（全为 155,28,22）；
- 全部为 8bit 索引色 + tRNS；非单色图未被误压；`ability_icons` 目录总计 1.50 MB ≤ 2.0 MB。
- 结果：**不一致 0 张**。

目检对照图：`verification/ability_icons_repack_compare.png`（左=原图、右=重打包；上=深色底、下=浅色底；
整图 256 缩略 + 中心 96×96 区 ×4 放大）。肉眼无差异、无锯齿突变。

## 四、门禁与复现

- 资产预算脚本 `tools/pxfx_book/asset_budget.py` 顺带统计 `ability_icons`，预算 **2MB**，超限 fail；
  已挂在 `GeneCultivation.csproj` 的 `CheckFxAssetBudget` 目标（`BeforeTargets="Build"`）。
- 复现：
  ```bash
  python3 tools/ability_icons/repack_icons.py --check     # 只校验
  python3 tools/ability_icons/repack_icons.py             # 重打包（原件备份在 src_icons/，不覆盖已有备份）
  python3 tools/ability_icons/repack_icons.py --compare   # 出放大对照图
  ```
- 原件备份：`tools/ability_icons/src_icons/`（136 张，4.95 MB，逐字节拷贝；不进包体）。
- 既有测试 `tests/Realm/AbilityIconTests.cs` 的 `ReadPng` 已支持 color type 3 + tRNS（与 RGBA 直通并列合法），
  其余校验（单色、透明度、非空、覆盖区间、去重）原样通过。