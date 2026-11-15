# gc.ps1 - GeneCultivation dev console (single entry)
# usage:
#   powershell -ExecutionPolicy Bypass -File GeneCultivation\tools\gc.ps1            # interactive menu
#   ... gc.ps1 -Action build|sync|pack|status|logs|push|launch|all
param(
    [ValidateSet('menu','build','sync','pack','status','logs','push','launch','panel','panel-stop','all')]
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
    $list = @(
        (Join-Path $env:USERPROFILE 'AppData\LocalLow\mkarpenko\WorldBox\workshop_upload_mod\GENECULTIVATION'),
        'C:/Users/<user>\AppData\Local\OWL_worldboxGameLuncher\gameversion\worldbox-4382996bde78\mods\GeneCultivation',
        'E:/<steam>\STEAM\steamapps\common\worldbox\mods\基因修炼（Gene Cultivation）'
    )
    return $list
}

function Invoke-Build {
    Write-Host '[build] dotnet build ...' -ForegroundColor Cyan
    $out = & dotnet build $csproj -c Debug 2>&1
    $errs = @($out | Select-String -Pattern 'error CS')
    if ($errs.Count -gt 0) {
        Write-Host ('[build] FAILED: ' + $errs.Count + ' errors') -ForegroundColor Red
        $errs | Select-Object -First 8 | ForEach-Object { Write-Host ('  ' + $_.Line) -ForegroundColor Red }
        return $false
    }
    Write-Host '[build] OK (0 errors)' -ForegroundColor Green
    return $true
}

function Invoke-Sync {
    $script = Join-Path $toolsDir 'sync_game.ps1'
    if (-not (Test-Path $script)) { Write-Host '[sync] sync_game.ps1 missing' -ForegroundColor Red; return $false }
    & powershell -NoProfile -ExecutionPolicy Bypass -File $script
    $ver = Get-Version
    $ok = $true
    foreach ($t in Get-Targets) {
        if (-not (Test-Path -LiteralPath $t)) { continue }
        $raw = Get-Content (Join-Path $t 'mod.json') -Raw -ErrorAction SilentlyContinue
        $m = [regex]::Match([string]$raw, '"version"\s*:\s*"([^"]+)"')
        $tv = if ($m.Success) { $m.Groups[1].Value } else { '?' }
        $stale = @(Get-ChildItem $t -Recurse -Filter 'UnitAvatarBoostPanel.cs' -ErrorAction SilentlyContinue).Count
        $state = if ($tv -eq $ver -and $stale -eq 0) { 'OK' } else { 'CHECK' }
        if ($state -ne 'OK') { $ok = $false }
        Write-Host ("[sync] {0}  ver={1} stale={2}  {3}" -f $state, $tv, $stale, $t) -ForegroundColor $(if ($state -eq 'OK') { 'Green' } else { 'Yellow' })
    }
    return $ok
}

function Invoke-Pack {
    $script = Join-Path $toolsDir 'pack.ps1'
    if (-not (Test-Path $script)) { Write-Host '[pack] pack.ps1 missing' -ForegroundColor Red; return $false }
    & powershell -NoProfile -ExecutionPolicy Bypass -File $script
    $ver = Get-Version
    $candidates = @(
        'E:/<steam>\STEAM\steamapps\common\世界盒子mod\基因修炼压缩包',
        (Join-Path $modDir 'dist')
    )
    foreach ($dir in $candidates) {
        if (-not (Test-Path -LiteralPath $dir)) { continue }
        $zip = Get-ChildItem $dir -Filter ('GeneCultivation_v' + $ver + '.zip') -ErrorAction SilentlyContinue | Select-Object -First 1
        if ($zip) {
            Write-Host ('[pack] OK -> ' + $zip.FullName) -ForegroundColor Green
            return $true
        }
    }
    Write-Host '[pack] zip not found' -ForegroundColor Red
    return $false
}

function Show-Status {
    Write-Host ('version : ' + (Get-Version))
    Write-Host ('repo    : ' + $repo)
    Write-Host ('mod     : ' + $modDir)
    $dir = Split-Path $modDir -Parent
    Push-Location $modDir
    try {
        $changes = @(& git status --short 2>$null)
        Write-Host ('git     : ' + $changes.Count + ' changed') -ForegroundColor $(if ($changes.Count -eq 0) { 'Green' } else { 'Yellow' })
        if ($changes.Count -gt 0) { $changes | Select-Object -First 12 | ForEach-Object { Write-Host ('  ' + $_) } }
        & git log --oneline -3 2>$null | ForEach-Object { Write-Host ('  ' + $_) }
    } finally { Pop-Location }
    foreach ($t in Get-Targets) {
        if (-not (Test-Path -LiteralPath $t)) { Write-Host ('target  : missing ' + $t) -ForegroundColor DarkGray; continue }
        Write-Host ('target  : ' + $t)
    }
}

function Show-Logs {
    $world = Join-Path $env:USERPROFILE 'AppData\LocalLow\mkarpenko\WorldBox'
    $player = Join-Path $world 'Player.log'
    if (Test-Path $player) {
        Write-Host ('--- Player.log (tail) ' + (Get-Item $player).LastWriteTime + ' ---') -ForegroundColor Cyan
        Get-Content $player -Tail 15 | ForEach-Object { Write-Host ('  ' + $_) }
    }
    $errDir = Join-Path $world 'logs'
    $latest = Get-ChildItem $errDir -Filter 'error_*.log' -ErrorAction SilentlyContinue | Sort-Object LastWriteTime -Descending | Select-Object -First 1
    if ($latest) {
        Write-Host ('--- ' + $latest.Name + ' ---') -ForegroundColor Cyan
        Get-Content $latest.FullName -TotalCount 30 | ForEach-Object { Write-Host ('  ' + $_) }
    }
    $boot = Join-Path $world 'GeneCultivation\boot_trace.txt'
    if (Test-Path $boot) {
        Write-Host '--- boot_trace.txt (tail) ---' -ForegroundColor Cyan
        Get-Content $boot -Tail 8 | ForEach-Object { Write-Host ('  ' + $_) }
    }
}

function Invoke-Push {
    Push-Location $modDir
    try {
        $changes = @(& git status --short 2>$null)
        if ($changes.Count -gt 0) {
            Write-Host 'changed files:' -ForegroundColor Yellow
            $changes | ForEach-Object { Write-Host ('  ' + $_) }
            $msg = Read-Host 'commit message (empty = abort)'
            if ([string]::IsNullOrWhiteSpace($msg)) { Write-Host '[push] aborted'; return $false }
            & git add -A
            & git commit -m $msg
        }
        & git pull --rebase
        & git push origin main
        Write-Host '[push] done' -ForegroundColor Green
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
            Write-Host ('[launch] ' + $exe) -ForegroundColor Green
            Start-Process -FilePath $exe -WorkingDirectory (Split-Path $exe -Parent)
            return $true
        }
    }
    Write-Host '[launch] worldbox.exe not found' -ForegroundColor Red
    return $false
}

function Invoke-Panel {
    $vbs = Join-Path $toolsDir 'dev_panel.vbs'
    if (-not (Test-Path $vbs)) { Write-Host '[panel] dev_panel.vbs missing' -ForegroundColor Red; return $false }
    Write-Host '[panel] start dev panel (browser will open)' -ForegroundColor Green
    & wscript.exe $vbs
    return $true
}

function Invoke-PanelStop {
    $procs = @(Get-CimInstance Win32_Process -Filter "Name='python.exe' OR Name='python3.exe'" -ErrorAction SilentlyContinue | Where-Object { $_.CommandLine -match 'dev_panel\.py' })
    if ($procs.Count -eq 0) {
        # 兜底：按监听端口找（WMI 不可用时）
        foreach ($port in 8765..8774) {
            $conn = Get-NetTCPConnection -LocalPort $port -State Listen -ErrorAction SilentlyContinue | Select-Object -First 1
            if ($conn -and $conn.OwningProcess -gt 0) {
                try { Stop-Process -Id $conn.OwningProcess -Force; Write-Host ('[panel] stopped pid ' + $conn.OwningProcess + ' port=' + $port) -ForegroundColor Green } catch { }
            }
        }
        Write-Host '[panel] stop attempted' -ForegroundColor Yellow
        return $true
    }
    foreach ($proc in $procs) {
        try {
            Stop-Process -Id $proc.ProcessId -Force
            Write-Host ('[panel] stopped pid ' + $proc.ProcessId) -ForegroundColor Green
        } catch {
            Write-Host ('[panel] stop failed: ' + $_) -ForegroundColor Red
        }
    }
    return $true
}
function Show-Menu {
    while ($true) {
        Write-Host ''
        Write-Host '==============================' -ForegroundColor Cyan
        Write-Host ('  GeneCultivation dev  v' + (Get-Version)) -ForegroundColor Cyan
        Write-Host '==============================' -ForegroundColor Cyan
        Write-Host '  [1] build + sync   (compile, then push source to game)'
        Write-Host '  [2] sync only'
        Write-Host '  [3] pack zip'
        Write-Host '  [4] status'
        Write-Host '  [5] logs (Player.log / error / boot_trace)'
        Write-Host '  [6] commit + push'
        Write-Host '  [7] launch game'
        Write-Host '  [8] dev panel (browser UI)'
        Write-Host '  [9] stop dev panel'
        Write-Host '  [0] exit'
        $c = (Read-Host 'select').Trim()
        switch -Regex ($c) {
            '^1|build' { if (Invoke-Build) { Invoke-Sync | Out-Null } }
            '^2|sync'  { Invoke-Sync | Out-Null }
            '^3|pack'  { Invoke-Pack | Out-Null }
            '^4|status' { Show-Status }
            '^5|log'   { Show-Logs }
            '^6|push'  { Invoke-Push | Out-Null }
            '^7|launch' { Invoke-Launch | Out-Null }
            '^8|panel'  { Invoke-Panel | Out-Null }
            '^9|stop'   { Invoke-PanelStop | Out-Null }
            '^0|exit|q' { return }
            default { Write-Host 'unknown option' -ForegroundColor Yellow }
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
    'panel'  { Invoke-Panel | Out-Null }
    'panel-stop' { Invoke-PanelStop | Out-Null }
    'all'    { if (Invoke-Build) { Invoke-Sync | Out-Null; Invoke-Pack | Out-Null } }
}
