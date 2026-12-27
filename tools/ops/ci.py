#!/usr/bin/env python3
# ============================================================
# ci.py —— GitHub Actions 状态查询（免手输 token）
#
# 用法：
#   python3 tools/ops/ci.py            # 打印最近 3 次运行与各步骤结论
#   python3 tools/ops/ci.py --wait     # 等最新一次跑完再打印（最多等 --timeout 秒）
#   python3 tools/ops/ci.py --logs     # 失败时拉失败步骤的日志尾巴
#   python3 tools/ops/ci.py --trigger  # 触发一次 rerun（不行就提示 push 空提交）
#
# token 来源：环境变量 GH_TOKEN → ~/.git-credentials 里 github.com 那行 → 都无则报错。
# 退出码：最新一次 success → 0；failure/cancelled → 1；仍在跑且未 --wait → 2。
# ============================================================
import json
import os
import re
import subprocess
import sys
import time
import urllib.request

REPO = "Ninefish-yj/GeneCultivation"
API = "https://api.github.com"


def token():
    t = os.environ.get("GH_TOKEN") or os.environ.get("GITHUB_TOKEN")
    if t:
        return t.strip()
    path = os.path.expanduser("~/.git-credentials")
    if os.path.isfile(path):
        with open(path, "r", encoding="utf-8", errors="ignore") as f:
            for line in f:
                m = re.match(r"https://([^:]+):([^@]+)@github\.com", line.strip())
                if m:
                    return m.group(2)
    raise SystemExit("[ci] 找不到 token：设置 GH_TOKEN，或先在 ~/.git-credentials 存一条 github.com 凭据")


def api(path, tok, method="GET"):
    req = urllib.request.Request(API + path, method=method,
                                 headers={"Authorization": "token " + tok,
                                          "Accept": "application/vnd.github+json",
                                          "User-Agent": "gc-ops"})
    with urllib.request.urlopen(req, timeout=30) as r:
        body = r.read().decode("utf-8")
    return json.loads(body) if body.strip() else {}


def latest_runs(tok, n=3):
    return api("/repos/%s/actions/runs?per_page=%d" % (REPO, n), tok).get("workflow_runs", [])


def show_run(tok, run, logs=False):
    print("run %s  %s  %s  %s" % (run["id"], run["head_sha"][:8], run["status"], run["conclusion"] or "-"))
    jobs = api("/repos/%s/actions/runs/%s/jobs" % (REPO, run["id"]), tok).get("jobs", [])
    fail_steps = []
    for j in jobs:
        print("  JOB %s -> %s" % (j["name"], j["conclusion"] or j["status"]))
        for s in j.get("steps", []):
            print("    %2d %-28s %s" % (s["number"], s["name"], s["conclusion"] or s["status"]))
            if s.get("conclusion") == "failure":
                fail_steps.append((j["id"], s["name"]))
    if logs and fail_steps:
        for job_id, step in fail_steps:
            print("\n----- 失败步骤日志尾巴：%s -----" % step)
            req = urllib.request.Request("%s/repos/%s/actions/jobs/%s/logs" % (API, REPO, job_id),
                                         headers={"Authorization": "token " + tok, "User-Agent": "gc-ops"})
            try:
                with urllib.request.urlopen(req, timeout=60) as r:
                    text = r.read().decode("utf-8", "ignore")
                lines = [l for l in text.splitlines() if l.strip()]
                print("\n".join(lines[-60:]))
            except Exception as e:  # 日志未生成/过期
                print("[ci] 取日志失败：%s" % e)


def main():
    args = sys.argv[1:]
    tok = token()
    wait = "--wait" in args
    logs = "--logs" in args
    deadline = time.time() + (600 if "--timeout" not in args else int(args[args.index("--timeout") + 1]))

    runs = latest_runs(tok)
    if not runs:
        print("[ci] 仓库还没有 Actions 运行记录")
        return 2
    if "--trigger" in args:
        try:
            api("/repos/%s/actions/runs/%s/rerun" % (REPO, runs[0]["id"]), tok, "POST")
            print("[ci] 已请求 rerun %s" % runs[0]["id"])
        except Exception as e:
            print("[ci] rerun 失败：%s（可改用空提交触发）" % e)
            return 1
        return 0

    run = runs[0]
    while wait and run["status"] != "completed" and time.time() < deadline:
        time.sleep(10)
        run = latest_runs(tok, 1)[0]
    show_run(tok, run, logs=logs)
    if run["status"] != "completed":
        print("[ci] 仍在运行（未加 --wait 或超时）")
        return 2
    if run["conclusion"] == "success":
        return 0
    return 1


if __name__ == "__main__":
    sys.exit(main())
