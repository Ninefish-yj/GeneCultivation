# ============================================================
# ops.ps1 —— 运维单入口（Windows 仓库用；逻辑与 tools/ops/*.py 完全一致）
#
#   powershell -File tools\ops\ops.ps1 gate
#   powershell -File tools\ops\ops.ps1 gate --quick
#   powershell -File tools\ops\ops.ps1 batch            # 看计划
#   powershell -File tools\ops\ops.ps1 batch --yes      # 真提交推送
#   powershell -File tools\ops\ops.ps1 pack
#   powershell -File tools\ops\ops.ps1 ci --wait --logs
#
# 本文件含中文，必须保持 UTF-8 with BOM
# ============================================================
$ErrorActionPreference = 'Stop'
$ProgressPreference = 'SilentlyContinue'

$python = (Get-Command python -ErrorAction SilentlyContinue).Source
if (-not $python) { $python = (Get-Command python3 -ErrorAction SilentlyContinue).Source }
if (-not $python) { Write-Host '[FAIL] 未找到 python / python3'; exit 1 }

$script = $args[0]
$rest = @()
if ($args.Count -gt 1) { $rest = $args[1..($args.Count - 1)] }

switch ($script) {
    'gate'  { & $python "$PSScriptRoot/gate.py" @rest }
    'batch' { & $python "$PSScriptRoot/batch.py" @rest }
    'pack'  { & $python "$PSScriptRoot/pack.py" @rest }
    'ci'    { & $python "$PSScriptRoot/ci.py" @rest }
    default {
        Write-Host '[ops] 用法: powershell -File tools\ops\ops.ps1 <gate|batch|pack|ci> [参数]'
        Write-Host '      gate   发布前全量门禁（--quick 只跑静态三项）'
        Write-Host '      batch  分批提交推送（默认 dry-run，加 --yes 执行）'
        Write-Host '      pack   打 dist/GeneCultivation_v<版本>.zip（--check-only 只自检）'
        Write-Host '      ci     查 CI 结论（--wait 等跑完，--logs 拉失败日志）'
        exit 1
    }
}
exit $LASTEXITCODE
