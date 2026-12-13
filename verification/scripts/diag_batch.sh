#!/bin/bash
# 批量定性诊断：对指定 id 重新渲染并做差图分析，输出到 diag/<id>.txt
set -u
REPO=/home/user/Doubao/chats/38440491378911746/mod_source/GeneCultivation-git
DOTNET=/home/user/dotnet8/dotnet
DLL=$REPO/tools/pxfx-render/bin/Release/net8.0/pxfx-render.dll
UP=/home/user/Doubao/chats/38440491378911746/ref-mods/pixelfx
W=/home/user/pxwork/mae
D=$W/diag; mkdir -p $D
for id in "$@"; do
  bg=$($DOTNET $DLL --list | awk -F'\t' -v i="$id" '$1==i{print $5}')
  [ -z "$bg" ] && bg=ground
  r=$W/diagrun/$id; rm -rf $r; mkdir -p $r/mine $r/up
  $DOTNET $DLL --effect "$id" --out $r/mine --bg "$bg" > $r/mine.log 2>&1
  echo "mine_exit=$? bg=$bg" > $D/$id.txt
  if [ -f $r/mine/crash.txt ]; then echo "--- crash.txt ---" >> $D/$id.txt; head -20 $r/mine/crash.txt >> $D/$id.txt; fi
  if [ -f $r/mine/crash_create.txt ]; then echo "--- crash_create.txt ---" >> $D/$id.txt; head -20 $r/mine/crash_create.txt >> $D/$id.txt; fi
  cat=$(cd $UP/src/fx && ls -d */"$id.js" 2>/dev/null | head -1 | cut -d/ -f1)
  ( cd $UP && node tools/render.mjs "$cat/$id" --gif --no-actor --bg "$bg" --out $r/up > $r/up.log 2>&1 )
  gif=$(find $r/up -name anim.gif 2>/dev/null | head -1)
  if [ -n "$gif" ] && [ -d $r/mine ]; then
    python3 $W/diag_np.py "$gif" $r/mine >> $D/$id.txt 2>&1
  fi
  rm -rf $r
done
echo "DIAG_DONE $(date +%H:%M:%S)"
