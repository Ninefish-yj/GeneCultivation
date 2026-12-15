#!/bin/bash
# 把 56 条技巧特效（19 已验收 + 37 本轮）统一重渲到 out/tech56/<suffix>，口径一致才可比。
# 用法：verification/scripts/render_all56.sh [过滤子串]
set -u
REPO=${REPO:-/home/user/Doubao/chats/38440491378911746/mod_source/GeneCultivation-git}
FILTER=${1:-}
cd "$REPO" || exit 2

IDS=$(python3 - <<'PY'
import json
d19 = json.load(open('verification/ability/tech_roster.json'))
d37 = json.load(open('verification/ability/tech_roster37.json'))
out = []
for law in d19['laws']:
    for t in law['techniques']:
        out.append(t['id'])
for t in d37['techniques']:
    out.append(t['id'])
seen, uniq = set(), []
for i in out:
    if i not in seen:
        seen.add(i); uniq.append(i)
print('\n'.join(uniq))
PY
)

for id in $IDS; do
  case "$id" in tq_*) ;; *) continue ;; esac
  if [ -n "$FILTER" ] && [ "${id#tq_}" != "${id#tq_$FILTER}" ] && [ "${id#tq_}" != "$FILTER" ]; then continue; fi
  fx="px-tech-${id#tq_}"
  out="out/tech56/${id#tq_}"
  if [ -f "$out/_plain/f0000.ppm" ] && [ -f "$out/frames/f0000.ppm" ]; then
    echo "[skip] $fx"
    continue
  fi
  echo "[render] $fx"
  verification/scripts/render_tech37.sh "$fx" "$out" 30 >/dev/null 2>&1 || echo "  !! 失败 $fx"
done
echo "DONE $(date +%H:%M:%S)"