# Git 工作流（单人 + AI 代理）

> 目标只有三个：**历史能读、回滚精确、审查不被大 diff 淹没**。
> 本仓库是单主干 + 短命分支 + 每代理一个 worktree，不需要 GitFlow。

---

## 0. 一张图

```
origin/main ──●──●──●──────────────●──────────●──→  只收线性提交，随时可发布
                \                  /          /
                 ●──●  work/xxx ──●          /     一件事一条分支，1~3 天
                          ↑ rebase            /
                 ●──●  agent/fx-a ───────────●      一代理一 worktree，禁止直推 main
```

三条规则撑起全部流程：

1. **main 不开发**，只在工作分支上改，rebase 后快进合并；
2. **一个提交只回答一个问题**，diff 超过 400 行就拆；
3. **代理不碰共享分支**，产出经人工 diff 后才进 main。

---

## 1. 分支

| 类型 | 命名 | 生命周期 | 谁能推 |
|---|---|---|---|
| 主干 | `main` | 永久 | 人工，且只接受 rebase 后的提交 |
| 工作分支 | `work/<主题>` | 1~3 天，合并即删 | 人工 |
| 代理分支 | `agent/<任务>-<序号>` | 任务结束即删 | 代理自己，**禁止** push `main` |
| 冻结线（可选） | `release/<x.y.z>` | 发版期间 | 人工，只 cherry-pick 修复 |

命名用小写连字符，主题写「做什么」不写人名：`work/fx-nebula-band`、`agent/i18n-audit-2`。

一条分支只做一件事。开分支前先问：这件事能不能用一个提交说清？不能就再拆。

---

## 2. 提交粒度

**一个提交 = 一个可单独回滚的原因**，不是一次保存。

提交前自查：

```bash
git diff --stat          # 超过 15 个文件或 400 行，考虑拆
git diff                 # 有没有调试输出、注释掉的代码、临时文件
```

推荐的拆分顺序：**重构（不改行为）→ 功能 → 文案/本地化 → 文档**。
这样出问题时可以只回滚功能，保留重构和文案。

禁止的提交信息：`wip`、`fix`、`update`、`改了一下`、`临时`。

---

## 3. 提交信息

```
<type>(<scope>): <subject>

为什么：
- 说清动机和旧行为的问题

影响：
- 改了哪些对外可见的东西（配置项、存档、文案、性能）

验证：
- python tools/check-boundaries.py --strict
- dotnet test tests/GeneCultivation.Tests.csproj（114 passed）
```

| type | 用途 |
|---|---|
| `feat` | 新增能力 |
| `fix` | 修缺陷 |
| `refactor` | 不改行为的结构调整 |
| `perf` | 只改性能 |
| `docs` | 文档 / CodeWiki |
| `test` | 测试 |
| `chore` | 构建、依赖、素材、发布脚本 |

| scope | 范围 |
|---|---|
| `fx` | `Code/Combat/Fx` |
| `core` | `Code/Core` |
| `realm` | `Code/Realm` |
| `combat` | `Code/Combat`（非 Fx） |
| `ui` | `Code/UI` |
| `i18n` | `Locales/` |
| `wiki` | `CodeWiki/`、`docs/` |
| `tools` | `tools/` |
| `tests` | `tests/` |

subject 用中文、动词开头、不超过 50 字、不加句号。
正文写**为什么**，不写「改了什么」——diff 已经说明了。

代理提交追加 trailer：

```
Agent: fx-worker-2
```

便于 `git log --grep="^Agent:"` 单独审查机器产出。

---

## 4. 同步：只 rebase，不 merge

```bash
git fetch origin
git rebase origin/main          # 或 python tools/git/flow.py sync
```

- 本地分支**不要** `git merge main`，否则历史出现菱形，`git log` 再也读不清；
- rebase 前工作区必须干净；有未提交改动时用 `--autostash`；
- **开工前先对齐基线**：改文件前先 fetch + rebase 到 `origin/main` 最新，不凭过期副本改完整体写回，避免覆盖他人新提交；提交前再 fetch 复查一次远端有无新提交；
- rebase 后复查一遍，确认没在解冲突时丢东西：

```bash
git range-diff origin/main...HEAD@{1} origin/main...HEAD
```

- **已推送且别人可能基于它工作的分支，禁止改写**。这种情况改用 merge，或者从 main 重开一条分支。

---

## 5. cherry-pick

只用于「把一条线上已验证的提交搬到另一条线」，**不是日常同步手段**。

```bash
git cherry-pick -x <sha>             # -x 记录来源，审查时能追溯
git cherry-pick -x A^..B             # 连续区间
git cherry-pick --continue           # 解完冲突后
```

规则：

- 永远带 `-x`；
- pick 完跑一次快检，别假设「原分支过了这里也过」；
- 同一改动不要既 pick 又 merge，会变成两个副本；
- 修 bug 的顺序是「先修 main，再 pick 到 release」，不要反向。

---

## 6. 冲突

一次性配置：

```bash
git config --local merge.conflictStyle zdiff3
git config --local rerere.enabled true
```

解决顺序：

1. `git status` 看清是 `both modified` 还是 `deleted by us/them`；
2. 打开文件找 `<<<<<<<`，**按语义合并**，不要无脑「两边都要」；
3. 删干净标记，`git add <file>`；
4. `git rebase --continue` 或 `git cherry-pick --continue`；
5. **必须**跑一次快检——冲突最常见的后遗症是重复函数、半截 if、丢分号。

放弃比硬解更安全的情况：

- 冲突文件超过 3 个；
- 冲突落在生成物上（`Locales/*.json`、`AbilityCodexData.*.cs`、`特效规格表.csv`）；
- 两边改的是同一段逻辑的不同目的。

这时 `git rebase --abort`，然后「以 main 为底重做一遍」，通常比手工合并快且不出错。生成物冲突一律重跑生成脚本，不手工编辑 JSON。

---

## 7. 审查与 PR

一个 PR 只做一件事，标题与提交 subject 同格式。

模板见 [`.github/pull_request_template.md`](../.github/pull_request_template.md)，四段：**改了什么 / 为什么 / 怎么验证 / 风险与回滚**。

自审清单（提交前逐条过）：

- [ ] diff 里没有 `Debug.Log`、`Console.WriteLine`、临时开关
- [ ] 没有注释掉的大段代码、`TODO` 占位
- [ ] 版本号 / `mod.json` / README 更新记录同步
- [ ] 新增本地化键在 10 个语言包里都有（至少英文 + 简中不缺失）
- [ ] 门禁三项 + 单测通过

大改动拆成「重构 PR + 行为 PR」：reviewer 只看行为那一半，重构那半靠测试兜底。

合并方式：提交本身干净用 **rebase merge**；一堆噪音提交用 **squash**；**禁用 merge commit**。

---

## 8. AI 代理协作

| 约束 | 做法 |
|---|---|
| 隔离 | 一代理 = 一 worktree = 一分支，`flow.py agent new <name>` |
| 权限 | 代理只能推自己的 `agent/*`，禁止 push `main`、禁止 force push 共享分支 |
| 可追溯 | 提交带 `Agent: <name>` trailer |
| 可验证 | 每个提交的「验证」段必须写跑了什么、结果多少 |
| 防撞车 | 并行代理不分配同一文件；冲突在派活阶段解决，不留到合并 |
| 人工闸门 | 合并前 `git diff main...agent/x` 全量过一遍，**重点看删除行** |

代理产出审查的三个高发问题：

1. **顺手重构**：diff 里出现与任务无关的格式化、重命名——退回，要求只改目标；
2. **假验证**：「已测试」但没写命令和数字——视为未验证；
3. **静默降级**：把没实现的逻辑写成空函数或 `return null`——搜 `TODO`、`NotImplemented`、空 `catch`。

---

## 9. 本仓库现状

当前：只有 `main` 一条分支，工作区干净，本地领先 `origin/main` 46 个提交。

建议：

- **不要 squash 这 46 条**。它们已经形成可读序列（`feat(fx)` / `fix(i18n)` 分段清楚），改写收益低、丢改动风险高；
- 确认远端没有他人新提交后，直接 `git push origin main`；
- 之后按本文开短命分支，不再直接改 main。

一次性启用（只影响本仓库）：

```bash
git config --local pull.rebase true
git config --local rebase.autoStash true
git config --local rerere.enabled true
git config --local merge.conflictStyle zdiff3
git config --local commit.template .gitmessage
git config --local alias.lg "log --graph --oneline --decorate -20"
```

---

## 10. 速查

| 场景 | 命令 |
|---|---|
| 看当前状态 | `python tools/git/flow.py status` |
| 同步 main | `python tools/git/flow.py sync` |
| 跑门禁后提交 | `python tools/git/flow.py ship -m "feat(fx): ..."` |
| 看本分支该不该压 | `python tools/git/flow.py tidy` |
| 开代理工作区 | `python tools/git/flow.py agent new fx-a` |
| 收掉代理工作区 | `python tools/git/flow.py agent rm fx-a` |
| 只看机器提交 | `git log --grep="^Agent:" --oneline` |
| rebase 后复查 | `git range-diff origin/main...HEAD@{1} origin/main...HEAD` |
| 放弃本次 rebase | `git rebase --abort` |

---

## 11. 工具

`tools/git/flow.py` 只封装高频动作，不替代 git：

| 子命令 | 行为 | 安全性 |
|---|---|---|
| `status` | 分支、ahead/behind、脏文件、冲突、最近 5 条 | 只读 |
| `sync` | fetch + rebase（可 `--autostash`） | 冲突即停并打印指引 |
| `ship` | 跑三项静态检查 → add → commit；`--push` 才推 | 默认不推 |
| `tidy` | 列出 `main..HEAD` 的提交与文件数，打印建议 | 只读，不改写 |
| `agent new/rm` | 建/删 worktree 与 `agent/*` 分支 | rm 前检查是否已合并 |
| `check` | 跑三项静态检查 | 只读 |

所有子命令支持 `--dry-run`，先看要执行什么再落地。
