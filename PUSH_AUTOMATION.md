# 推送自动化（v0.26.2+）

- 手动推送：双击 `push.cmd`，或 `pwsh -File push.ps1 [-SkipBuild] [-Message "说明"]`
- 自动推送：已装 `.git/hooks/post-commit` —— 每次 `git commit` 后，后台自动执行 `push.ps1 -SkipBuild`
  - 日志：`.git/push-hook.log`
  - 防递归：`push.ps1` 内部设 `GC_PUSH_IN_PROGRESS=1`，钩子检测到即退出
  - 被拒（他人先推）：脚本自动 fetch + rebase + 重推，不 force、不覆盖
- 网络要求：`github.com:443` 可达（不通时脚本直接报错，不重试）
