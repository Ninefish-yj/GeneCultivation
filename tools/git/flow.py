#!/usr/bin/env python3
# ============================================================
# Git 流程助手（配套 docs/GIT_WORKFLOW.md）
#
# 只封装高频动作，不替代 git：
#   status   看分支、领先/落后、脏文件、冲突、最近提交
#   sync     fetch + rebase（默认 autostash）
#   ship     跑三项静态检查 → add → commit（--push 才推）
#   tidy     列出 main..HEAD 的提交，给出是否该压的建议（只读）
#   agent    建/删代理 worktree 与 agent/* 分支
#   check    跑三项静态检查
#
# 用法：python tools/git/flow.py status
# 所有子命令支持 --dry-run。
# ============================================================
import argparse
import re
import shutil
import subprocess
import sys
from pathlib import Path

ROOT = Path(__file__).resolve().parents[2]
OK, BAD, WARN = "[ OK ]", "[FAIL]", "[ ! ]"


def _configure_stdout():
    try:
        sys.stdout.reconfigure(encoding="utf-8", errors="replace")
    except Exception:
        pass


def run(cmd, cwd=ROOT, check=False):
    p = subprocess.run(
        [str(c) for c in cmd],
        cwd=str(cwd),
        text=True,
        encoding="utf-8",
        errors="replace",
        capture_output=True,
    )
    if check and p.returncode != 0:
        msg = (p.stderr or p.stdout or "").strip()
        raise SystemExit(f"{BAD} 命令失败：{' '.join(str(c) for c in cmd)}\n{msg}")
    return p


def git(*args, cwd=ROOT, check=False):
    return run(["git", *args], cwd=cwd, check=check)


def git_out(*args, cwd=ROOT):
    return git(*args, cwd=cwd).stdout.strip()


def branch():
    b = git_out("rev-parse", "--abbrev-ref", "HEAD")
    return b or "(detached)"


def upstream():
    p = git("rev-parse", "--abbrev-ref", "--symbolic-full-name", "@{u}")
    return p.stdout.strip() if p.returncode == 0 else ""


def ahead_behind(base):
    p = git("rev-list", "--left-right", "--count", f"{base}...HEAD")
    if p.returncode != 0:
        return None
    parts = p.stdout.split()
    if len(parts) != 2:
        return None
    return int(parts[0]), int(parts[1])  # behind, ahead


def dirty_files():
    return [l for l in git_out("status", "--porcelain").splitlines() if l.strip()]


def conflicts():
    p = git("diff", "--name-only", "--diff-filter=U")
    return [l for l in p.stdout.splitlines() if l.strip()]


def cmd_status(args):
    b, u = branch(), upstream()
    print(f"分支    {b}")
    print(f"上游    {u or '（未设置）'}")
    if u:
        ab = ahead_behind(u)
        if ab:
            behind, ahead = ab
            print(f"位置    领先 {ahead} / 落后 {behind}")
            if behind:
                print(f"{WARN} 落后 {behind} 条，建议先 sync 再提交")
    d = dirty_files()
    print(f"工作区  {'干净' if not d else f'{len(d)} 项改动'}")
    for line in d[:10]:
        print(f"        {line}")
    if len(d) > 10:
        print(f"        …… 另有 {len(d) - 10} 项")
    c = conflicts()
    if c:
        print(f"{BAD} 冲突 {len(c)} 个文件：")
        for f in c:
            print(f"        {f}")
        print("        解决后 git add <file> && git rebase --continue")
    print("最近提交：")
    for line in git_out("log", "--oneline", "--decorate", "-5").splitlines():
        print(f"  {line}")
    return 0


def cmd_sync(args):
    base = f"{args.remote}/{args.base}"
    print(f"→ git fetch {args.remote}")
    if args.dry_run:
        print(f"  (dry-run) git fetch {args.remote}")
    else:
        p = git("fetch", args.remote)
        if p.returncode != 0:
            print(f"{BAD} fetch 失败：{(p.stderr or '').strip()}")
            return 1

    if not args.dry_run and git("rev-parse", "--verify", base).returncode != 0:
        print(f"{BAD} 找不到 {base}")
        return 1

    d = dirty_files()
    if d and not args.autostash:
        print(f"{BAD} 工作区有 {len(d)} 项改动，先提交或加 --autostash")
        return 1

    cmd = ["rebase", base]
    if args.autostash:
        cmd.insert(1, "--autostash")
    print(f"→ git {' '.join(cmd)}")
    if args.dry_run:
        return 0

    p = git(*cmd, cwd=ROOT)
    if p.returncode != 0:
        c = conflicts()
        if c:
            print(f"{BAD} 冲突 {len(c)} 个文件：")
            for f in c:
                print(f"        {f}")
            print("  按 docs/GIT_WORKFLOW.md §6 处理；超过 3 个文件建议 git rebase --abort 后重做")
        else:
            print(f"{BAD} rebase 未完成：{(p.stderr or p.stdout).strip()}")
        return 1

    ab = ahead_behind(base)
    if ab:
        print(f"{OK} 已对齐 {base}（领先 {ab[1]} / 落后 {ab[0]}）")
    else:
        print(f"{OK} 已对齐 {base}")
    return 0


def _run_checks(include_tests):
    checks = [
        ["tools/check-boundaries.py", "--strict"],
        ["tools/check-wiki-links.py"],
        ["tools/check-file-size.py"],
    ]
    failed = 0
    for rel, *extra in checks:
        print(f"→ {rel}")
        p = run([sys.executable, rel, *extra])
        sys.stdout.write(p.stdout)
        if p.returncode != 0:
            failed = 1
    if include_tests:
        print("→ dotnet test")
        p = run(["dotnet", "test", "tests/GeneCultivation.Tests.csproj", "-c", "Release", "--nologo", "-v", "q"])
        tail = (p.stdout or p.stderr or "").strip().splitlines()[-3:]
        print("\n".join(tail))
        if p.returncode != 0:
            failed = 1
    return failed


def cmd_check(args):
    print("三项静态检查" + ("＋单测" if args.test else ""))
    rc = _run_checks(args.test)
    print(f"{OK} 全部通过" if rc == 0 else f"{BAD} 有检查未通过")
    return rc


def cmd_ship(args):
    if not args.message:
        print(f"{BAD} 需要 -m/--message，例如：-m \"feat(fx): 星云带加宽\"")
        return 1
    d = dirty_files()
    if not d:
        print(f"{BAD} 没有可提交的改动")
        return 1

    print(f"工作区 {len(d)} 项改动：")
    for line in d[:12]:
        print(f"  {line}")
    if len(d) > 12:
        print(f"  …… 另有 {len(d) - 12} 项")

    print("\n跑门禁……")
    if args.dry_run:
        print("  (dry-run) 跳过门禁")
    else:
        rc = _run_checks(args.test)
        if rc != 0:
            print(f"{BAD} 门禁未通过，未提交")
            return 1

    if args.dry_run:
        shown = " ".join(f"-m {m!r}" for m in args.message)
        print(f"  (dry-run) git add -A && git commit {shown}")
        if args.push:
            print(f"  (dry-run) git push origin {branch()}")
        return 0

    git("add", "-A", check=True)
    commit = ["commit"]
    for m in args.message:
        commit += ["-m", m]
    p = git(*commit)
    if p.returncode != 0:
        print(f"{BAD} 提交失败：{(p.stderr or p.stdout).strip()}")
        return 1
    print(f"{OK} 已提交：{git_out('log', '-1', '--oneline')}")

    if args.push:
        b = branch()
        if b == "main":
            print(f"{WARN} 当前在 main，确认远端没有他人提交后再推")
        p = git("push", "origin", b)
        if p.returncode != 0:
            print(f"{BAD} 推送失败：{(p.stderr or '').strip()}")
            return 1
        print(f"{OK} 已推送 origin/{b}")
    return 0


def cmd_tidy(args):
    base = f"{args.remote}/{args.base}"
    if git("rev-parse", "--verify", base).returncode != 0:
        base = args.base if git("rev-parse", "--verify", args.base).returncode == 0 else "HEAD~1"
    shas = git_out("rev-list", "--reverse", f"{base}..HEAD").splitlines()
    if not shas:
        print(f"{OK} 本分支没有领先 {base} 的提交")
        return 0

    window = shas[-args.last:]
    total_files, total_lines = 0, 0
    print(f"相对 {base} 共 {len(shas)} 条提交，检查最近 {len(window)} 条：\n")
    for sha in window:
        subj = git_out("log", "-1", "--format=%s", sha)
        stat = git_out("show", "--shortstat", "--format=", sha)
        m = re.search(r"(\d+) files? changed(?:, (\d+) insertions?)?(?:, (\d+) deletions?)?", stat)
        if m:
            total_files += int(m.group(1))
            total_lines += int(m.group(2) or 0) + int(m.group(3) or 0)
        print(f"  {sha[:8]}  {subj}")
        if m:
            print(f"            {m.group(1)} 个文件  +{m.group(2) or 0} / -{m.group(3) or 0}")
    print(f"\n最近 {len(window)} 条合计 {total_files} 个文件、{total_lines} 行变更")

    has_sync = any(
        git_out("log", "-1", "--format=%s", s).startswith(("chore(sync)", "sync:")) for s in shas
    )
    if has_sync or len(shas) > 20:
        print(f"{WARN} 分支已含同步提交，历史已成型——不要整体压缩")
        print("        只对本次未推送的几条按语义整理：")
        print(f"        git reset --soft HEAD~{len(window)} && git commit   # 再分 2~3 条重提")
    elif len(window) >= 4 or total_lines > 400:
        print(f"{WARN} 最近几条偏碎或偏大，若尚未推送可压缩：")
        print(f"        git reset --soft {base} && git commit   # 再按语义分 2~3 条重提")
    else:
        print(f"{OK} 粒度合适，保持线性历史即可")
    return 0


def _worktree_path(name):
    return ROOT.parent / f"{ROOT.name}-agent-{name}"


def cmd_agent(args):
    name = args.name
    if not name or "/" in name or "\\" in name:
        print(f"{BAD} 名称只能用小写字母、数字、连字符")
        return 1
    br = f"agent/{name}"
    wt = _worktree_path(name)
    base_ref = f"{args.remote}/{args.base}"
    if git("rev-parse", "--verify", base_ref).returncode != 0:
        base_ref = args.base

    if args.action == "new":
        if git("rev-parse", "--verify", br).returncode == 0:
            print(f"{BAD} 分支 {br} 已存在")
            return 1
        if wt.exists():
            print(f"{BAD} 目录已存在：{wt}")
            return 1
        cmd = ["worktree", "add", str(wt), "-b", br, base_ref]
        print(f"→ git {' '.join(cmd)}")
        if args.dry_run:
            return 0
        p = git(*cmd)
        if p.returncode != 0:
            print(f"{BAD} 创建失败：{(p.stderr or '').strip()}")
            return 1
        print(f"{OK} 工作区：{wt}")
        print(f"       分支：{br}（基于 {base_ref}）")
        print(f"       进入：cd \"{wt}\"")
        print("       约束：只推 agent/*，禁止 push main")
        return 0

    # rm
    if not wt.exists():
        print(f"{BAD} 工作区不存在：{wt}")
        return 1
    merged = git("branch", "--merged", base_ref, "--list", br).stdout.strip()
    if not merged and not args.force:
        print(f"{BAD} {br} 尚未合入 {base_ref}，确认丢弃加 --force")
        return 1
    print(f"→ git worktree remove \"{wt}\"{' --force' if args.force else ''}")
    print(f"→ git branch -D {br}")
    if args.dry_run:
        return 0
    p = git("worktree", "remove", str(wt), *(["--force"] if args.force else []))
    if p.returncode != 0:
        print(f"{BAD} 移除失败：{(p.stderr or '').strip()}")
        return 1
    p = git("branch", "-D", br)
    if p.returncode != 0:
        print(f"{WARN} 分支删除失败：{(p.stderr or '').strip()}")
    print(f"{OK} 已清理 {br}")
    return 0


def build_parser():
    parser = argparse.ArgumentParser(
        prog="flow.py",
        description="Git 流程助手：status / sync / ship / tidy / agent / check",
    )
    parser.add_argument("--dry-run", action="store_true", help="只打印将执行的命令")
    parser.add_argument("--remote", default="origin")
    parser.add_argument("--base", default="main")
    sub = parser.add_subparsers(dest="cmd", required=True)

    sub.add_parser("status", help="分支、领先/落后、脏文件、冲突")

    p_sync = sub.add_parser("sync", help="fetch + rebase")
    p_sync.add_argument("--autostash", action="store_true", help="自动暂存未提交改动")

    p_check = sub.add_parser("check", help="三项静态检查")
    p_check.add_argument("--test", action="store_true", help="追加 dotnet test")

    p_ship = sub.add_parser("ship", help="门禁 → add → commit")
    p_ship.add_argument("-m", "--message", action="append", help="提交信息，可重复传多段")
    p_ship.add_argument("--test", action="store_true", help="提交前跑单测")
    p_ship.add_argument("--push", action="store_true", help="提交后推送当前分支")

    p_tidy = sub.add_parser("tidy", help="列出本分支提交并给压缩建议")
    p_tidy.add_argument("--last", type=int, default=8, help="只检查最近 N 条，默认 8")

    p_agent = sub.add_parser("agent", help="代理 worktree 管理")
    p_agent.add_argument("action", choices=["new", "rm"])
    p_agent.add_argument("name")
    p_agent.add_argument("--force", action="store_true", help="rm 时允许丢弃未合并分支")

    # 允许 --dry-run / --remote / --base 写在子命令之后；SUPPRESS 避免覆盖顶层值
    for p in sub.choices.values():
        p.add_argument("--dry-run", action="store_true", default=argparse.SUPPRESS, help="只打印将执行的命令")
        p.add_argument("--remote", default=argparse.SUPPRESS, help="远端名，默认 origin")
        p.add_argument("--base", default=argparse.SUPPRESS, help="基线分支，默认 main")

    return parser


def main():
    _configure_stdout()
    args = build_parser().parse_args()
    if not shutil.which("git"):
        print(f"{BAD} 未找到 git")
        return 1
    handlers = {
        "status": cmd_status,
        "sync": cmd_sync,
        "check": cmd_check,
        "ship": cmd_ship,
        "tidy": cmd_tidy,
        "agent": cmd_agent,
    }
    return handlers[args.cmd](args)


if __name__ == "__main__":
    sys.exit(main())
