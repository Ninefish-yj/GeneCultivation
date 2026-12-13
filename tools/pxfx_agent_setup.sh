#!/usr/bin/env bash
# 为移植子代理准备独立编译/出帧工作区：从 pristine 基线快照拷贝，绝不碰共享仓库。
# 用法：bash tools/pxfx_agent_setup.sh <片名>
# 产出 /home/user/Doubao/chats/38440491378911746/port_work/<片名>/
#   PixelFx/   我方特效源（含已完成 34 条的注册表 PxEffect.cs，可自行追加本片条目）
#   render/    离线渲染器工程（只编译 PixelFx/*.cs）
#   out/ up/   出帧目录
set -euo pipefail
GROUP="${1:?usage: pxfx_agent_setup.sh <group>}"
BASE=/home/user/Doubao/chats/38440491378911746
SNAP=$BASE/port_work/_base
WORK=$BASE/port_work/$GROUP
[ -d "$SNAP/PixelFx" ] || { echo "snapshot missing: $SNAP" >&2; exit 2; }
mkdir -p "$WORK"
rsync -a --delete "$SNAP/PixelFx/" "$WORK/PixelFx/"
rsync -a --delete "$SNAP/render/" "$WORK/render/"
cp "$BASE/mod_source/GeneCultivation-git/tools/pxfx_verify.py" "$WORK/pxfx_verify.py"
mkdir -p "$WORK/out" "$WORK/up"
echo "workspace: $WORK"
