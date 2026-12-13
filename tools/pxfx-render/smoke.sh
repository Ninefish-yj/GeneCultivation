#!/usr/bin/env bash
# 逐条冒烟：只判 exit=0 且输出目录无 crash 文件，不看画面、不算 mae。
# 用法：smoke.sh <pxfx-render.dll> [id...]   （不给 id 则用 --list 全量）
set -uo pipefail
DLL="${1:?usage: smoke.sh <dll> [id...]}"; shift || true
DOTNET=${DOTNET:-/home/user/dotnet8/dotnet}
OUTROOT=${OUTROOT:-/tmp/px_smoke}
mkdir -p "$OUTROOT"
if [ $# -eq 0 ]; then
  mapfile -t IDS < <("$DOTNET" "$DLL" --list | cut -f1)
else
  IDS=("$@")
fi
ok=0; fail=0; failed=()
for id in "${IDS[@]}"; do
  out="$OUTROOT/$id"; rm -rf "$out"
  "$DOTNET" "$DLL" --effect "$id" --out "$out" --duration 0.04 --bg ground >/dev/null 2>&1
  code=$?
  if [ $code -ne 0 ] || [ -f "$out/crash.txt" ] || [ -f "$out/crash_create.txt" ]; then
    fail=$((fail+1)); failed+=("$id(exit=$code)")
  else ok=$((ok+1)); fi
done
echo "smoke ok=$ok fail=$fail total=${#IDS[@]}"
[ $fail -gt 0 ] && { printf 'failed: %s\n' "${failed[*]}"; exit 1; }
exit 0
