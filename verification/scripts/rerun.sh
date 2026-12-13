#!/bin/bash
# 单条重算：重渲染 → 上游 GIF → mae → 更新 rows_full/<id>.row 与 gifs/<id>.gif
set -u
REPO=/home/user/Doubao/chats/38440491378911746/mod_source/GeneCultivation-git
DOTNET=/home/user/dotnet8/dotnet
DLL=$REPO/tools/pxfx-render/bin/Release/net8.0/pxfx-render.dll
CMP=/home/user/pxwork/mae/compare_fast.py
UP=/home/user/Doubao/chats/38440491378911746/ref-mods/pixelfx
W=/home/user/pxwork/mae
for id in "$@"; do
  bg=$($DOTNET $DLL --list | awk -F'\t' -v i="$id" '$1==i{print $5}'); [ -z "$bg" ] && bg=ground
  r=$W/rerun/$id; rm -rf $r; mkdir -p $r/mine $r/up
  $DOTNET $DLL --effect "$id" --out $r/mine --bg "$bg" > $r/mine.log 2>&1
  mexit=$?; crash=no
  if [ -f $r/mine/crash.txt ] || [ -f $r/mine/crash_create.txt ]; then crash=yes; fi
  cat=$(cd $UP/src/fx && ls -d */"$id.js" 2>/dev/null | head -1 | cut -d/ -f1)
  ( cd $UP && node tools/render.mjs "$cat/$id" --gif --no-actor --bg "$bg" --out $r/up > $r/up.log 2>&1 )
  gif=$(find $r/up -name anim.gif 2>/dev/null | head -1)
  if [ $mexit -ne 0 ] || [ "$crash" = yes ]; then
    printf '%s\t%s\t%s\t%s\t%s\t%s\t%s\t%s\n' "$id" "$cat" "$bg" "" "" "" "" "fail_exit${mexit}_crash${crash}" > $W/rows_full/$id.row
  elif [ -z "$gif" ]; then
    printf '%s\t%s\t%s\t%s\t%s\t%s\t%s\t%s\n' "$id" "$cat" "$bg" "" "" "" "" "fail_nogif" > $W/rows_full/$id.row
  else
    out=$(python3 $CMP "$gif" $r/mine | tr -s ' ')
    avg=$(printf '%s' "$out" | sed -n 's/.*mae avg=\([0-9.]*\).*/\1/p')
    med=$(printf '%s' "$out" | sed -n 's/.*median=\([0-9.]*\).*/\1/p')
    p90=$(printf '%s' "$out" | sed -n 's/.*p90=\([0-9.]*\).*/\1/p')
    mx=$(printf '%s' "$out" | sed -n 's/.*max=\([0-9.]*\).*/\1/p')
    python3 - "$r/mine" "$W/gifs/$id.gif" <<'PY'
import sys, glob, os
from PIL import Image
d, out = sys.argv[1], sys.argv[2]
files = sorted(glob.glob(os.path.join(d, 'f*.ppm')))
frames = []
for f in files:
    data = open(f, 'rb').read()
    parts, idx = [], 0
    while len(parts) < 4:
        while data[idx:idx+1].isspace(): idx += 1
        if data[idx:idx+1] == b'#':
            while data[idx:idx+1] not in (b'\n', b''): idx += 1
            continue
        s = idx
        while not data[idx:idx+1].isspace(): idx += 1
        parts.append(data[s:idx])
    idx += 1
    w, h = int(parts[1]), int(parts[2])
    im = Image.frombytes('RGB', (w, h), data[idx:idx+w*h*3])
    frames.append(im.resize((w*2, h*2), Image.NEAREST))
if frames:
    frames[0].save(out, save_all=True, append_images=frames[1:], duration=33, loop=0, optimize=True)
PY
    printf '%s\t%s\t%s\t%s\t%s\t%s\t%s\t%s\n' "$id" "$cat" "$bg" "$avg" "$med" "$p90" "$mx" "ok" > $W/rows_full/$id.row
    echo "$id avg=$avg"
  fi
  rm -rf $r
done
