# setup-dev.ps1 - 一键恢复本机开发环境（git 钩子 + 桌面快捷方式）
# 换机 / 重新 clone 后跑一次即可；不会修改仓库内容
# 用法: 右键「使用 PowerShell 运行」，或
#   powershell -ExecutionPolicy Bypass -File tools\setup-dev.ps1
param(
    [string]$ShortcutPath = ''
)

$ErrorActionPreference = 'Stop'

$modDir = Split-Path $PSScriptRoot -Parent
$gitDir = Join-Path $modDir '.git'
if (-not (Test-Path -LiteralPath $gitDir)) {
    Write-Host ('不是 git 仓库：' + $gitDir) -ForegroundColor Red
    exit 1
}

$hooks = Join-Path $gitDir 'hooks'
New-Item -ItemType Directory -Force -Path $hooks | Out-Null
$utf8Bom = New-Object System.Text.UTF8Encoding($true)
$utf8NoBom = New-Object System.Text.UTF8Encoding($false)

# ---------- 1) post-commit：提交后自动镜像到各游戏 mod 目录 ----------
$shPath = ($modDir -replace '\\', '/') + '/tools/sync_game.ps1'
$postCommit = "#!/bin/sh`npowershell -NoProfile -ExecutionPolicy Bypass -File `"$shPath`" >/dev/null 2>&1 || true`n"
[System.IO.File]::WriteAllText((Join-Path $hooks 'post-commit'), $postCommit, $utf8NoBom)
Write-Host '[ok] .git/hooks/post-commit'

# ---------- 2) .git/hooks/menu.ps1：仅兼容旧快捷方式的转发壳 ----------
$shim = @'
# 兼容旧快捷方式：转发到 tools\menu.ps1
# 本文件不受版本控制，丢失后重跑 tools\setup-dev.ps1
$ErrorActionPreference = 'Stop'
$here = Split-Path -Parent $MyInvocation.MyCommand.Path
$modDir = Split-Path (Split-Path $here -Parent) -Parent
$entry = Join-Path $modDir 'tools\menu.ps1'
if (-not (Test-Path -LiteralPath $entry)) {
    Write-Host ('找不到 tools\menu.ps1：' + $entry) -ForegroundColor Red
    Read-Host '按回车退出'
    exit 1
}
& $entry
'@
[System.IO.File]::WriteAllText((Join-Path $hooks 'menu.ps1'), $shim, $utf8Bom)
Write-Host '[ok] .git/hooks/menu.ps1'

# ---------- 3) 桌面快捷方式：直接指向 tools\menu.ps1 ----------
$pwsh = 'C:\Program Files\PowerShell\7\pwsh.exe'
if (-not (Test-Path -LiteralPath $pwsh)) { $pwsh = 'powershell.exe' }

if ([string]::IsNullOrWhiteSpace($ShortcutPath)) {
    $desktop = [Environment]::GetFolderPath('Desktop')
    $ShortcutPath = Join-Path $desktop '基因修炼-快捷操作.lnk'
}
$entry = Join-Path $modDir 'tools\menu.ps1'

$ws = New-Object -ComObject WScript.Shell
$lnk = $ws.CreateShortcut($ShortcutPath)
$lnk.TargetPath = $pwsh
$lnk.Arguments = '-NoProfile -ExecutionPolicy Bypass -File "' + $entry + '"'
$lnk.WorkingDirectory = $modDir
$lnk.IconLocation = '%SystemRoot%\System32\shell32.dll,13'
$lnk.Description = 'GeneCultivation 快捷操作菜单'
$lnk.WindowStyle = 1
$lnk.Save()
[System.Runtime.InteropServices.Marshal]::ReleaseComObject($lnk) | Out-Null
[System.Runtime.InteropServices.Marshal]::ReleaseComObject($ws) | Out-Null
Write-Host ('[ok] 快捷方式：' + $ShortcutPath)

Write-Host ''
Write-Host '开发环境就绪。双击桌面快捷方式即可打开控制台。' -ForegroundColor Green
