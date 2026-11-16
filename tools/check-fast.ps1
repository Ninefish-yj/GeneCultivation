# ============================================================
# 单人快检（不跑全量构建、不跑全量测试）
# 用法：powershell -ExecutionPolicy Bypass -File tools/check-fast.ps1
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

Write-Host "[1/5] 模块边界"
& $py "tools/check-boundaries.py"
if ($LASTEXITCODE -ne 0) { $failed = 1 }

Write-Host "[2/5] 文档链接"
& $py "tools/check-wiki-links.py"
if ($LASTEXITCODE -ne 0) { $failed = 1 }

Write-Host "[3/5] 单文件行数"
& $py "tools/check-file-size.py"
if ($LASTEXITCODE -ne 0) { $failed = 1 }

Write-Host "[4/5] 纯逻辑测试（有 dotnet 时执行）"
if ((Test-Path "tests/GeneCultivation.Tests.csproj") -and (Get-Command dotnet -ErrorAction SilentlyContinue)) {
    & dotnet test "tests/GeneCultivation.Tests.csproj" -c Release --nologo -v q
    if ($LASTEXITCODE -ne 0) { $failed = 1 }
} else {
    Write-Host "[skip] 缺少 dotnet 或 tests/；仅做静态检查"
}

Write-Host "[5/5] 编译检查（有 refs/ 与 dotnet 时才执行）"
if ((Test-Path "refs") -and (Get-Command dotnet -ErrorAction SilentlyContinue)) {
    & dotnet build "GeneCultivation.csproj" -c Debug -p:UseSharedCompilation=false
    if ($LASTEXITCODE -ne 0) { $failed = 1 }
} else {
    Write-Host "[skip] 缺少 refs/ 或 dotnet；进游戏前请自行确认 NML 编译通过"
}

if ($failed -ne 0) {
    Write-Host "[FAIL] 快检未通过"
    exit 1
}
Write-Host "[ OK ] 快检通过"
