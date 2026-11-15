# gc.ps1 - 基因修炼 开发控制台（唯一入口）
# 用法：
#   powershell -ExecutionPolicy Bypass -File GeneCultivation\tools\gc.ps1            # 交互菜单
#   powershell -ExecutionPolicy Bypass -File GeneCultivation\tools\gc.ps1 -Action build|sync|pack|status|logs|push|launch|all
param(
    [ValidateSet('menu','build','sync','pack','status','logs','push','launch','all')]
    [string]$Action = 'menu'
)

$ErrorActionPreference = 'Stop'
$toolsDir = $PSScriptRoot
$modDir = Split-Path $toolsDir -Parent
$repo = Split-Path $modDir -Parent
$csproj = Join-Path $modDir 'GeneCultivation.csproj'
$modJson = Join-Path $modDir 'mod.json'

function Get-Version {
    try {
        $raw = Get-Content $modJson -Raw
        $m = [regex]::Match($raw, '"version"\s*:\s*"([^"]+)"')
        if ($m.Success) { return $m.Groups[1].Value }
    } catch { }
    return '?'
}

function Get-Targets {
    return @(
        (Join-Path $env:USERPROFILE 'AppData\LocalLow\mkarpenko\WorldBox\workshop_upload_mod\GENECULTIVATION'),
        'C:/Users/<user>\AppData\Local\OWL_worldboxGameLuncher\gameversion\worldbox-4382996bde78\mods\GeneCultivation',
        'E:/<steam>\STEAM\steamapps\common\worldbox\mods\基因修炼（Gene Cultivation）'
    )
}

function Invoke-Build {
    Write-Host '[编译] dotnet build ...' -ForegroundColor Cyan
    $out = & dotnet build $csproj -c Debug 2>&1
    $errs = @($out | Select-String -Pattern 'error CS')
    if ($errs.Count -gt 0) {
        Write-Host ('[编译] 失败：' + $errs.Count + ' 个错误') -ForegroundColor Red
        $errs | Select-Object -First 8 | ForEach-Object { Write-Host ('  ' + $_.Line) -ForegroundColor Red }
        return $false
    }
    Write-Host '[编译] 成功（0 错误）' -ForegroundColor Green
    return $true
}

function Invoke-Sync {
    $script = Join-Path $toolsDir 'sync_game.ps1'
    if (-not (Test-Path $script)) { Write-Host '[同步] 缺少 sync_game.ps1' -ForegroundColor Red; return $false }
    & powershell -NoProfile -ExecutionPolicy Bypass -File $script
    $ver = Get-Version
    $ok = $true
    foreach ($t in Get-Targets) {
        if (-not (Test-Path -LiteralPath $t)) { continue }
        $raw = Get-Content (Join-Path $t 'mod.json') -Raw -ErrorAction SilentlyContinue
        $m = [regex]::Match([string]$raw, '"version"\s*:\s*"([^"]+)"')
        $tv = if ($m.Success) { $m.Groups[1].Value } else { '?' }
        $stale = @(Get-ChildItem $t -Recurse -Filter 'UnitAvatarBoostPanel.cs' -ErrorAction SilentlyContinue).Count
        $state = if ($tv -eq $ver -and $stale -eq 0) { '正常' } else { '需检查' }
        if ($state -ne '正常') { $ok = $false }
        Write-Host ("[同步] {0}  版本={1} 旧文件残留={2}  {3}" -f $state, $tv, $stale, $t) -ForegroundColor $(if ($state -eq '正常') { 'Green' } else { 'Yellow' })
    }
    return $ok
}

function Invoke-Pack {
    $script = Join-Path $toolsDir 'pack.ps1'
    if (-not (Test-Path $script)) { Write-Host '[打包] 缺少 pack.ps1' -ForegroundColor Red; return $false }
    & powershell -NoProfile -ExecutionPolicy Bypass -File $script
    $ver = Get-Version
    $dirs = @(
        'E:/<steam>\STEAM\steamapps\common\世界盒子mod\基因修炼压缩包',
        (Join-Path $modDir 'dist')
    )
    foreach ($dir in $dirs) {
        if (-not (Test-Path -LiteralPath $dir)) { continue }
        $zip = Get-ChildItem $dir -Filter ('GeneCultivation_v' + $ver + '.zip') -ErrorAction SilentlyContinue | Select-Object -First 1
        if ($zip) {
            Write-Host ('[打包] 成功 -> ' + $zip.FullName) -ForegroundColor Green
            return $true
        }
    }
    Write-Host '[打包] 未找到生成的 zip' -ForegroundColor Red
    return $false
}

function Show-Status {
    Write-Host ('版本   : ' + (Get-Version))
    Write-Host ('仓库   : ' + $repo)
    Write-Host ('模组   : ' + $modDir)
    Push-Location $modDir
    try {
        $changes = @(& git status --short 2>$null)
        Write-Host ('改动   : ' + $changes.Count + ' 个文件') -ForegroundColor $(if ($changes.Count -eq 0) { 'Green' } else { 'Yellow' })
        if ($changes.Count -gt 0) { $changes | Select-Object -First 12 | ForEach-Object { Write-Host ('  ' + $_) } }
        & git log --oneline -3 2>$null | ForEach-Object { Write-Host ('  ' + $_) }
    } finally { Pop-Location }
    foreach ($t in Get-Targets) {
        if (-not (Test-Path -LiteralPath $t)) { Write-Host ('同步目标: 不存在 ' + $t) -ForegroundColor DarkGray; continue }
        Write-Host ('同步目标: ' + $t)
    }
}

function Show-Logs {
    $world = Join-Path $env:USERPROFILE 'AppData\LocalLow\mkarpenko\WorldBox'
    $player = Join-Path $world 'Player.log'
    if (Test-Path $player) {
        Write-Host ('--- Player.log 末尾（' + (Get-Item $player).LastWriteTime + '）---') -ForegroundColor Cyan
        Get-Content $player -Tail 15 | ForEach-Object { Write-Host ('  ' + $_) }
    }
    $latest = Get-ChildItem (Join-Path $world 'logs') -Filter 'error_*.log' -ErrorAction SilentlyContinue | Sort-Object LastWriteTime -Descending | Select-Object -First 1
    if ($latest) {
        Write-Host ('--- ' + $latest.Name + ' ---') -ForegroundColor Cyan
        Get-Content $latest.FullName -TotalCount 30 | ForEach-Object { Write-Host ('  ' + $_) }
    }
    $boot = Join-Path $world 'GeneCultivation\boot_trace.txt'
    if (Test-Path $boot) {
        Write-Host '--- boot_trace.txt 末尾 ---' -ForegroundColor Cyan
        Get-Content $boot -Tail 8 | ForEach-Object { Write-Host ('  ' + $_) }
    }
}

function Invoke-Push {
    Push-Location $modDir
    try {
        $changes = @(& git status --short 2>$null)
        if ($changes.Count -gt 0) {
            Write-Host '将提交以下文件：' -ForegroundColor Yellow
            $changes | ForEach-Object { Write-Host ('  ' + $_) }
            $msg = Read-Host '提交说明（留空=取消）'
            if ([string]::IsNullOrWhiteSpace($msg)) { Write-Host '[提交] 已取消'; return $false }
            & git add -A
            & git commit -m $msg
        }
        & git pull --rebase
        & git push origin main
        Write-Host '[提交] 完成' -ForegroundColor Green
        return $true
    } finally { Pop-Location }
}

function Invoke-Launch {
    $candidates = @(
        'E:/<steam>\STEAM\steamapps\common\WorldBox\worldbox.exe',
        'C:/Users/<user>\AppData\Local\OWL_worldboxGameLuncher\gameversion\worldbox-4382996bde78\worldbox.exe'
    )
    foreach ($exe in $candidates) {
        if (Test-Path $exe) {
            Write-Host ('[启动] ' + $exe) -ForegroundColor Green
            Start-Process -FilePath $exe -WorkingDirectory (Split-Path $exe -Parent)
            return $true
        }
    }
    Write-Host '[启动] 未找到 worldbox.exe' -ForegroundColor Red
    return $false
}

function Show-Menu {
    while ($true) {
        Write-Host ''
        Write-Host '==============================' -ForegroundColor Cyan
        Write-Host ('  基因修炼 开发控制台   v' + (Get-Version)) -ForegroundColor Cyan
        Write-Host '==============================' -ForegroundColor Cyan
        Write-Host '  [1] 编译 + 同步（编译通过才同步到游戏）'
        Write-Host '  [2] 只同步到游戏源码目录'
        Write-Host '  [3] 打包发布 zip'
        Write-Host '  [4] 查看状态（版本/改动/同步目标）'
        Write-Host '  [5] 查看日志（Player.log / error / boot_trace）'
        Write-Host '  [6] 提交并推送'
        Write-Host '  [7] 启动游戏'
        Write-Host '  [0] 退出'
        $c = (Read-Host '请选择').Trim()
        switch -Regex ($c) {
            '^1|编译' { if (Invoke-Build) { Invoke-Sync | Out-Null } }
            '^2|同步' { Invoke-Sync | Out-Null }
            '^3|打包' { Invoke-Pack | Out-Null }
            '^4|状态' { Show-Status }
            '^5|日志' { Show-Logs }
            '^6|提交|推送' { Invoke-Push | Out-Null }
            '^7|启动' { Invoke-Launch | Out-Null }
            '^0|退出|q' { return }
            default { Write-Host '未知选项' -ForegroundColor Yellow }
        }
    }
}

switch ($Action) {
    'menu'   { Show-Menu }
    'build'  { Invoke-Build | Out-Null }
    'sync'   { Invoke-Sync | Out-Null }
    'pack'   { Invoke-Pack | Out-Null }
    'status' { Show-Status }
    'logs'   { Show-Logs }
    'push'   { Invoke-Push | Out-Null }
    'launch' { Invoke-Launch | Out-Null }
    'all'    { if (Invoke-Build) { Invoke-Sync | Out-Null; Invoke-Pack | Out-Null } }
}
