# tools/ops —— 三件固定差事的一条命令入口

当前版本、开发命令和发布报告分别见 [mod.json](../../mod.json)、[开发运维](../../docs/开发运维.md) 和 [发版更新报告](../../docs/发版更新报告_2.0.0之后.md)。以下命令是可单独调用的工作流。

原本每次都要人肉/对话推进的三件事：**跑检查、分批提交推送、打发行包**。现在各有脚本，调用一条命令即可。

| 差事 | 命令（Linux / 云 VM） | 命令（Windows 仓库） |
|---|---|---|
| 发布前门禁 | `bash tools/ops/ops.sh gate` | `powershell -File tools\ops\ops.ps1 gate` |
| 快速门禁（秒级） | `bash tools/ops/ops.sh gate --quick` | 同左 `--quick` |
| 分批提交推送 | `bash tools/ops/ops.sh batch --yes` | 同左 |
| 打发行包 | `bash tools/ops/ops.sh pack` | 同左 |
| 看 CI 结论 | `bash tools/ops/ops.sh ci --wait --logs` | 同左 |

`ops.sh` 只是转发，等价于直接 `python3 tools/ops/<脚本>.py`。

## gate.py —— 门禁

一次跑完 6 项，顺序固定，任一失败即停并打印该步末尾日志：

1. 模块边界 `tools/check-boundaries.py --strict`
2. 文档链接 `tools/check-wiki-links.py`
3. 单文件行数 `tools/check-file-size.py`（棘轮基线 `tools/file-size-baseline.json`，只降不升）
4. 图标对账 `tools/i18n/audit_icons.py`
5. 模组编译 `dotnet build GeneCultivation.csproj -c Release`
6. 纯逻辑测试 `dotnet test tests/GeneCultivation.Tests.csproj -c Release`

- dotnet 自动探测：`$DOTNET` → `~/dotnet8/dotnet` → PATH。
- `--quick` 只跑 1–3；`--no-tests` 跳过 6；`--json` 出机器可读结果。
- 退出码 0/1。

## batch.py —— 分批提交推送

按桶自动切片，每批 ≤ 60 个文件（`--max` 可调），顺序：

`资源贴图 → 代码 → 单测 → 文案 → 工具 → 文档 → 其他`

- 只处理已跟踪改动 + 未被 `.gitignore` 忽略的新文件；`dist/`、`bin/`、`obj/`、zip/pdb/log 等永不入库。
- `preview_work/`、`_scratch/`、`tmp/` 视为临时目录默认跳过（`--include-scratch` 强制纳入）。
- 开跑前先跑一次**全量**门禁，过不了直接停；每批提交后跑一次**快速**门禁；每批单独 commit + push，push 失败立刻停。
- 默认是 dry-run：只打印 24 批之类的计划，不动仓库。确认后加 `--yes`。
- `--list` 列出每个文件及其状态与所属桶；`--only code,docs` 只推指定桶。

提交信息格式：`chore(<桶>): 批次 i/N <桶名>资源合入（k 个文件）`。

## pack.py —— 打发行包

规则与 `tools/pack.ps1` 逐条对齐（同一白名单、同一清理表、同一自检），跨平台：

- 输出 `dist/GeneCultivation_v<mod.json 里的 version>.zip`，包内带一层 `GeneCultivation/` 外壳。
- 剔除开发残留（`*.py`/`*.log`/`*.pdb`/`*.csproj`/`*.csv`/`*.txt`、非根 `.md`）与空目录。
- 自检：`mod.json`、`ModClass.cs`、`Code/*.cs` 非空、`Locales/*.json` ≥ 9。不通过不产出 zip。
- `--check-only` 只自检；`--out DIR` 换输出目录。

## ci.py —— GitHub Actions

- token 自动取：`$GH_TOKEN` → `~/.git-credentials` 里 github.com 那行。**不用手输**。
- 默认打印最近一次运行的每步结论；`--wait` 等跑完（`--timeout` 秒）；`--logs` 拉失败步骤日志尾巴；`--trigger` 请求 rerun。
- 退出码：success 0 / 失败 1 / 仍在跑 2。

## 一次性人工前提（脚本无法代办）

1. `~/.git-credentials` 里要有带 `repo` + `workflow` 权限的 PAT（否则 push 与 CI 都会挡）。
2. `refs/` 里要有 13 个引用 dll（被 gitignore 排除），否则门禁第 5 步跳过编译。
