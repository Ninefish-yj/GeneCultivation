#!/bin/bash
# 244 条串行验收：本机渲染 → 上游 GIF → mae 对照 → 存逐条行 + 预览用 GIF
set -u
REPO=/home/user/Doubao/chats/38440491378911746/mod_source/GeneCultivation-git
DOTNET=/home/user/dotnet8/dotnet
DLL=$REPO/tools/pxfx-render/bin/Release/net8.0/pxfx-render.dll
CMP=/home/user/pxwork/mae/compare_fast.py
UP=/home/user/Doubao/chats/38440491378911746/ref-mods/pixelfx
W=/home/user/pxwork/mae
ROWS=$W/rows_full
GIFS=$W/gifs
mkdir -p $ROWS $GIFS
rm -f $ROWS/*.row
LIST=$W/ids_meta.txt
$DOTNET $DLL --list | awk -F'\t' '{print $1"\t"$3"\t"$5}' | sed 's/[[:space:]]*$//' | sort > $LIST
echo "START $(date +%H:%M:%S) n=$(wc -l < $LIST)" > $W/full.status

to_gif() {
  local dir="$1" out="$2"
  python3 - "$dir" "$out" <<'PY'
import sys, glob, os
from PIL import Image
d, out = sys.argv[1], sys.argv[2]
files = sorted(glob.glob(os.path.join(d, 'f*.ppm')))
if not files:
    sys.exit(1)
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
frames[0].save(out, save_all=True, append_images=frames[1:], duration=33, loop=0, optimize=True)
PY
}

while IFS=$'\t' read -r id size bg; do
  [ -z "$id" ] && continue
  [ -z "$bg" ] && bg=ground
  d=$W/run/$id; mkdir -p $d/mine $d/up
  $DOTNET $DLL --effect "$id" --out $d/mine --bg "$bg" > $d/mine.log 2>&1
  mexit=$?
  crash=no
  if [ -f $d/mine/crash.txt ] || [ -f $d/mine/crash_create.txt ]; then crash=yes; fi
  cat=$(cd $UP/src/fx && ls -d */"$id.js" 2>/dev/null | head -1 | cut -d/ -f1)
  ( cd $UP && node tools/render.mjs "$cat/$id" --gif --no-actor --bg "$bg" --out $d/up > $d/up.log 2>&1 )
  gif=$(find $d/up -name anim.gif 2>/dev/null | head -1)
  if [ $mexit -ne 0 ] || [ "$crash" = yes ]; then
    printf '%s\t%s\t%s\t%s\t%s\t%s\t%s\t%s\n' "$id" "$cat" "$bg" "" "" "" "" "fail_exit${mexit}_crash${crash}" > $ROWS/$id.row
  elif [ -z "$gif" ]; then
    printf '%s\t%s\t%s\t%s\t%s\t%s\t%s\t%s\n' "$id" "$cat" "$bg" "" "" "" "" "fail_nogif" > $ROWS/$id.row
  else
    out=$(python3 $CMP "$gif" $d/mine | tr -s ' ')
    avg=$(printf '%s' "$out" | sed -n 's/.*mae avg=\([0-9.]*\).*/\1/p')
    med=$(printf '%s' "$out" | sed -n 's/.*median=\([0-9.]*\).*/\1/p')
    p90=$(printf '%s' "$out" | sed -n 's/.*p90=\([0-9.]*\).*/\1/p')
    mx=$(printf '%s' "$out" | sed -n 's/.*max=\([0-9.]*\).*/\1/p')
    to_gif $d/mine $GIFS/$id.gif 2>/dev/null
    printf '%s\t%s\t%s\t%s\t%s\t%s\t%s\t%s\n' "$id" "$cat" "$bg" "$avg" "$med" "$p90" "$mx" "ok" > $ROWS/$id.row
  fi
  rm -rf $d
  echo "$(date +%H:%M:%S) $id done=$(ls $ROWS | wc -l)" > $W/full.status
done < $LIST
echo "DONE $(date +%H:%M:%S) rows=$(ls $ROWS | wc -l)" > $W/full.status
