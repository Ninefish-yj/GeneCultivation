# GeneCultivation one-click push (SSH, no tokens)
# usage: pwsh -File tools/push.ps1 [-SkipBuild] [-Message "msg"] [-Pause]
# creds: ~/.ssh (Host github.com), this script holds no token
param(
    [switch]$SkipBuild,
    [string]$Message = "",
    [switch]$Pause
)

$env:GC_PUSH_IN_PROGRESS = '1'
$ErrorActionPreference = 'Continue'
# 脚本位于 tools/，仓库根目录在上一级
$repo = Split-Path -Parent (Split-Path -Parent $MyInvocation.MyCommand.Path)
Set-Location $repo

$SSH_REMOTE = 'git@github.com:Ninefish-yj/GeneCultivation.git'

function Info($m) { Write-Host "[ .. ] $m" -ForegroundColor Cyan }
function Ok($m)   { Write-Host "[ OK ] $m" -ForegroundColor Green }
function Warn($m) { Write-Host "[WARN] $m" -ForegroundColor Yellow }
function Die($m)  { Write-Host "[FAIL] $m" -ForegroundColor Red; if ($Pause) { Read-Host "Press Enter to exit" }; exit 1 }

$cur = git remote get-url origin 2>$null
if ($cur -ne $SSH_REMOTE) {
    Info "switch remote to SSH"
    git remote set-url origin $SSH_REMOTE
    Ok "remote = $SSH_REMOTE"
}

$probe = ssh -o BatchMode=yes -o ConnectTimeout=10 -T git@github.com 2>&1
if (($probe -join ' ') -match 'successfully authenticated') { Ok "ssh github.com authenticated" }
else { Warn "ssh probe inconclusive; still trying push" }

$dirty = git status --porcelain
if ($dirty) {
    if (-not $Message) { $Message = "chore: auto commit (push.ps1)" }
    Info "commit local changes: $Message"
    git add -A | Out-Null
    git -c user.name=Ninefish-yj -c user.email=ninefish@users.noreply.github.com commit -m $Message | Out-Null
    Ok "committed"
}

function Build-Check {
    if ($SkipBuild) { Warn "build check skipped (-SkipBuild)"; return }
    Info "dotnet build ..."
    $out = dotnet build (Join-Path $repo "GeneCultivation.csproj") -c Debug 2>&1
    $errs = @($out | Select-String -Pattern "error CS")
    if ($errs.Count -gt 0) {
        $errs | Select-Object -First 5 | ForEach-Object { Write-Host $_ -ForegroundColor Red }
        Die "$($errs.Count) compile error(s); push aborted"
    }
    Ok "build 0 error"
}

function Try-Push {
    $out = git push origin main 2>&1
    if ($LASTEXITCODE -eq 0) { Ok ("pushed " + (git rev-parse --short HEAD)); return $true }
    $last = ($out | Select-Object -Last 1)
    Warn $last
    return $false
}

Build-Check
$done = $false
for ($i = 1; $i -le 3; $i++) {
    Info "push attempt $i ..."
    if (Try-Push) { $done = $true; break }
    if ($i -ge 3) { break }
    Info "fetch + rebase if remote advanced"
    git fetch origin 2>&1 | Out-Null
    $aheadRemote = git rev-list --count main..origin/main
    if ($aheadRemote -and [int]$aheadRemote -gt 0) {
        git -c user.name=Ninefish-yj -c user.email=ninefish@users.noreply.github.com rebase origin/main 2>&1 | Out-Null
        if ($LASTEXITCODE -ne 0) {
            git rebase --abort 2>&1 | Out-Null
            Die "rebase conflict: resolve manually then rerun"
        }
        Build-Check
    } else {
        Start-Sleep -Seconds 5
    }
}
if (-not $done) { Die "push failed after 3 attempts (check SSH key / network)" }
if ($Pause) { Read-Host "Press Enter to exit" }
exit 0