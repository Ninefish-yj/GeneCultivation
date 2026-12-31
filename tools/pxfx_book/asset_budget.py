#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""火系特效资产预算门禁：GameResources/fx 总字节超预算直接 fail，并输出按文件的体积榜。

为什么要有这条闸：
  「450 条火系技巧特效共用一个手绘图集」这个设计，唯一的硬约束就是包体。
  只要有人往 fx/ 里塞一本大的专属帧书、或者把某件图元换成未压缩的整屏序列，
  条目数不变、代码也不报错，只有包体悄悄涨上去——所以把它做成构建期断言。

预算（默认 10MB，2026-12-22 用户裁决 5MB→10MB：画质优先，旗舰视频帧书可上真彩）：
  GameResources/fx 全部文件合计 ≤ 10*1024*1024 字节。
  这是"存盘体积"（zip 前的原始体积），比实测的包体增量更保守。

用法：
    python3 tools/pxfx_book/asset_budget.py                # 检查并打印体积榜
    python3 tools/pxfx_book/asset_budget.py --limit-mb 10  # 指定预算
    python3 tools/pxfx_book/asset_budget.py --json out.json
退出码：0 = 通过；1 = 超预算（构建应当中断）。
"""
import argparse
import json
import os
import sys

REPO = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
FX = os.path.join(REPO, 'GameResources', 'fx')
ICONS = os.path.join(REPO, 'GameResources', 'ui', 'ability_icons')


def scan(root):
    rows = []
    for dirpath, _dirnames, filenames in os.walk(root):
        for fn in filenames:
            p = os.path.join(dirpath, fn)
            try:
                rows.append((os.path.relpath(p, REPO).replace('\\', '/'), os.path.getsize(p)))
            except OSError:
                pass
    rows.sort(key=lambda r: -r[1])
    return rows


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument('--limit-mb', type=float, default=10.0)
    ap.add_argument('--top', type=int, default=15)
    ap.add_argument('--json', default='')
    ap.add_argument('--icons-limit-mb', type=float, default=3.5)
    args = ap.parse_args()

    if not os.path.isdir(FX):
        print('没有 %s，跳过资产预算检查' % FX)
        return 0
    rows = scan(FX)
    total = sum(s for _p, s in rows)
    limit = int(args.limit_mb * 1024 * 1024)

    print('火系特效资产预算：%s' % os.path.relpath(FX, REPO))
    print('  合计 %8.2f MB (%d 字节) / 预算 %.1f MB' % (total / 1048576.0, total, args.limit_mb))
    print('  体积榜前 %d：' % args.top)
    for p, s in rows[:args.top]:
        print('    %8.1f KB  %s' % (s / 1024.0, p))

    if args.json:
        with open(args.json, 'w') as f:
            json.dump({'total_bytes': total, 'limit_bytes': limit,
                       'files': [{'path': p, 'bytes': s} for p, s in rows]}, f, indent=1)

    if total > limit:
        over_kb = (total - limit) / 1024.0
        sys.stderr.write('资产预算超限：%0.2f MB > %.1f MB（超 %.0f KB）。'
                         '先把体积榜第一名降下来再加素材。\n'
                         % (total / 1048576.0, args.limit_mb, over_kb))
        return 1
    print('  ✓ 在预算内（余量 %.2f MB）' % ((limit - total) / 1048576.0))

    # ---- 顺带：技能图标目录预算（≤3MB）----
    # 图鉴已从 136 条扩到 272 条（火 152 + 水 120 同源超能）：512×512 单色图标原为 RGBA 4 通道，
    # 已改「索引色 + tRNS」(见 tools/ability_icons/repack_icons.py) 压到约 2.45MB；
    # 若有人新加图标或改回 RGBA 就会顶破。
    if not os.path.isdir(ICONS):
        print('没有 %s，跳过图标预算检查' % ICONS)
        return 0
    irows = scan(ICONS)
    itotal = sum(s for _p, s in irows)
    ilimit = int(args.icons_limit_mb * 1024 * 1024)
    print('技能图标资产预算：%s' % os.path.relpath(ICONS, REPO))
    print('  合计 %8.2f MB (%d 字节) / 预算 %.1f MB' % (itotal / 1048576.0, itotal, args.icons_limit_mb))
    for p, s in irows[:5]:
        print('    %8.1f KB  %s' % (s / 1024.0, p))
    if itotal > ilimit:
        sys.stderr.write('图标预算超限：%0.2f MB > %.1f MB。'
                         '新图标须是单色 alpha 图并用 tools/ability_icons/repack_icons.py 重打包。\n'
                         % (itotal / 1048576.0, args.icons_limit_mb))
        return 1
    print('  ✓ 在预算内（余量 %.2f MB）' % ((ilimit - itotal) / 1048576.0))
    return 0


if __name__ == '__main__':
    sys.exit(main())
