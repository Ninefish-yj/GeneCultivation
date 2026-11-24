# menu.ps1 - 桌面快捷方式入口（纳入版本控制，换机后仍在）
# 真正的逻辑全在 tools\gc.ps1，这里只做转发
# 用法: 双击桌面「基因修炼-快捷操作」，或
#   powershell -ExecutionPolicy Bypass -File tools\menu.ps1
$ErrorActionPreference = 'Stop'

$gc = Join-Path $PSScriptRoot 'gc.ps1'
if (-not (Test-Path -LiteralPath $gc)) {
    Write-Host ('找不到开发控制台脚本：' + $gc) -ForegroundColor Red
    Read-Host '按回车退出'
    exit 1
}

# 同进程调用：快捷方式已用 PS7 启动，这里不要退回 5.1（否则中文与框线字符会走代码页转换）
& $gc
