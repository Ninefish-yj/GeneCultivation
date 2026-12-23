#!/bin/bash
# 35 条重做 · 串行构建+渲染门（所有子代理共享同一 pxfx-render.dll，必须 flock 串行）。
# 用法: r35.sh                只编译 pxfx-render
#       r35.sh <suffix> ...   编译并重渲这些条的 8x2 板 + GIF + stats
set -o pipefail -e
HERE="$(cd "$(dirname "$0")" && pwd)"
R="$(cd "$HERE/../.." && pwd)"
DOTNET="${DOTNET:-$HOME/dotnet8/dotnet}"
exec 9>/tmp/gc_dotnet.lock
flock -w 900 9
cd "$R"
export DOTNET_CLI_USE_MSBUILD_SERVER=0
"$DOTNET" build tools/pxfx-render/pxfx-render.csproj -c Release -v q --nologo -p:UseSharedCompilation=false 2>&1 | grep -E "error|warning CS|Error|Elapsed" | tail -8
for s in "$@"; do
  python3 "$HERE/make_board.py" "px-tech-$s" "$HERE/fx/$s" --gif
done