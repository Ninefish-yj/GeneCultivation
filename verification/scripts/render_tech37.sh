#!/bin/bash
# 37 条技巧特效的渲染入口：一条 id 渲两遍——落地底（给 GIF/对照板看）与纯黑底（给自检量）。
# 用法：verification/scripts/render_tech37.sh <fx-id> <输出目录> [fps]
#   可选环境变量：DUMMIES=1（仅 ground 预览叠加火柴人施法者/靶子）、AIM=<px>（指定预览目标距离）
# 产物：
#   <out>/frames/f%04d.ppm      ground 底（观感）
#   <out>/_plain/f%04d.ppm      none 底（量密度/偏蓝，只有特效本身点亮）
#   <out>/<id>.gif              原生 loop GIF
#   <out>/<id>_board.png        8 格时间轴对照板
#   <out>/<id>.json             自检数值与判据结论（ok/bad）
set -u
REPO=${REPO:-/home/user/Doubao/chats/38440491378911746/mod_source/GeneCultivation-git}
DOTNET=${DOTNET:-/home/user/dotnet8/dotnet}
PROJ=$REPO/tools/pxfx-render/pxfx-render.csproj
DLL=$REPO/tools/pxfx-render/bin/Release/net8.0/pxfx-render.dll

ID=${1:-}
OUT=${2:-}
FPS=${3:-30}
if [ -z "$ID" ] || [ -z "$OUT" ]; then
  echo "usage: $0 <fx-id> <out-dir> [fps]" >&2
  exit 2
fi

if [ ! -f "$DLL" ]; then
  echo "[build] $PROJ" >&2
  $DOTNET build "$PROJ" -c Release -v q --nologo >/dev/null || { echo "[build] 失败" >&2; exit 3; }
fi

rm -rf "$OUT"
mkdir -p "$OUT/frames" "$OUT/_plain"
EXTRA=""
[ "${DUMMIES:-0}" = "1" ] && EXTRA="$EXTRA --dummies"
[ -n "${AIM:-}" ] && EXTRA="$EXTRA --aim $AIM"
if ! $DOTNET "$DLL" --effect "$ID" --out "$OUT/frames" --bg ground --fps "$FPS" $EXTRA >"$OUT/render_ground.log" 2>&1 || [ ! -f "$OUT/frames/f0000.ppm" ]; then
  echo "[render] ground 失败 id=$ID" >&2; tail -20 "$OUT/render_ground.log" >&2; exit 4
fi
if ! $DOTNET "$DLL" --effect "$ID" --out "$OUT/_plain" --bg none --fps "$FPS" >"$OUT/render_plain.log" 2>&1 || [ ! -f "$OUT/_plain/f0000.ppm" ]; then
  echo "[render] plain 失败 id=$ID" >&2; tail -20 "$OUT/render_plain.log" >&2; exit 4
fi

python3 "$REPO/verification/scripts/check_tech37.py" "$OUT/_plain" \
  --gif "$OUT/$ID.gif" --gif-dir "$OUT/frames" --board "$OUT/${ID}_board.png" --json "$OUT/$ID.json" \
  --label "$ID" --fps "$FPS"
exit $?