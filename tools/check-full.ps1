# ============================================================
# 全量检查（多人合并 / 发布前）
# 用法：powershell -ExecutionPolicy Bypass -File tools/check-full.ps1
# ============================================================
$ErrorActionPreference = "Stop"
$root = Split-Path -Parent $PSScriptRoot
Set-Location $root

$py = (Get-Command python -ErrorAction SilentlyContinue).Source
if (-not $py) { $py = (Get-Command python3 -ErrorAction SilentlyContinue).Source }
if (-not $py) {
    Write-Host "[FAIL] 未找到 python / python3"
    exit 1
}

$failed = 0

Write-Host "[1/6] 模块边界（严格）"
& $py "tools/check-boundaries.py" --strict
if ($LASTEXITCODE -ne 0) { $failed = 1 }

Write-Host "[2/6] 文档链接"
& $py "tools/check-wiki-links.py"
if ($LASTEXITCODE -ne 0) { $failed = 1 }

Write-Host "[3/6] 单文件行数"
& $py "tools/check-file-size.py"
if ($LASTEXITCODE -ne 0) { $failed = 1 }

Write-Host "[4/6] 纯逻辑测试"
if (Get-Command dotnet -ErrorAction SilentlyContinue) {
    & dotnet test "tests/GeneCultivation.Tests.csproj" -c Release --nologo
    if ($LASTEXITCODE -ne 0) { $failed = 1 }
} else {
    Write-Host "[FAIL] 未找到 dotnet，无法运行测试"
    $failed = 1
}

Write-Host "[5/6] 模组编译（有 refs/ 时）"
if ((Test-Path "refs") -and (Get-Command dotnet -ErrorAction SilentlyContinue)) {
    & dotnet build "GeneCultivation.csproj" -c Release -p:UseSharedCompilation=false
    if ($LASTEXITCODE -ne 0) { $failed = 1 }
} else {
    Write-Host "[skip] 缺少 refs/；请在本机或私有 CI 注入后重跑"
}

Write-Host "[6/6] 特质/状态图标对账"
& $py "tools/i18n/audit_icons.py"
if ($LASTEXITCODE -ne 0) { $failed = 1 }

if ($failed -ne 0) {
    Write-Host "[FAIL] 全量检查未通过"
    exit 1
}
Write-Host "[ OK ] 全量检查通过"
