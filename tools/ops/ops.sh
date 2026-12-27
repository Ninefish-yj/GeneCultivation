#!/usr/bin/env bash
# ============================================================
# ops.sh —— 运维单入口（Linux / macOS；Windows 用 tools/ops/ops.ps1）
#
#   bash tools/ops/ops.sh gate            发布前全量门禁
#   bash tools/ops/ops.sh gate --quick     静态三项（秒级）
#   bash tools/ops/ops.sh batch            看分批计划（不提交）
#   bash tools/ops/ops.sh batch --yes      真提交推送
#   bash tools/ops/ops.sh pack             打 dist/GeneCultivation_v<版本>.zip
#   bash tools/ops/ops.sh pack --check-only
#   bash tools/ops/ops.sh ci               看最近 CI 结论
#   bash tools/ops/ops.sh ci --wait --logs 等跑完并拉失败日志
# ============================================================
set -u
ROOT="$(cd "$(dirname "${BASH_SOURCE[0]}")/../.." && pwd)"
cd "$ROOT" || exit 1

PY="${PY:-python3}"
cmd="${1:-}"
shift || true

case "$cmd" in
  gate)  exec "$PY" tools/ops/gate.py "$@" ;;
  batch) exec "$PY" tools/ops/batch.py "$@" ;;
  pack)  exec "$PY" tools/ops/pack.py "$@" ;;
  ci)    exec "$PY" tools/ops/ci.py "$@" ;;
  *)
    sed -n '2,20p' "${BASH_SOURCE[0]}" | sed 's/^# \{0,1\}//'
    exit 1
    ;;
esac
