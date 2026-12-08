# sync_game.ps1 - 仓库源码 -> 所有"游戏实际读取"的 mod 源码目录（NML 下次启动自动重编）
# 由 .git/hooks/post-commit 与 tools/gc.ps1 的 [2]/[1] 调用；这是**唯一真源**。
# 特性: /MIR 镜像（仓库删掉的文件，目标里也会删掉，杜绝旧代码残留）
# 退出码: 0 全部成功 / 1 至少一个目标失败（robocopy 错误码 >= 8）
$ErrorActionPreference = 'Stop'

$modDir = Split-Path $PSScriptRoot -Parent   # tools/ 的父目录就是模组目录
$src = $modDir

# Steam 库根目录：优先环境变量 GC_STEAM，缺省探测常见安装位置，不写死个人盘符
$SteamRoot = $env:GC_STEAM
if ([string]::IsNullOrWhiteSpace($SteamRoot)) {
    $SteamRoot = @('C:\Program Files (x86)\Steam', 'C:\Program Files\Steam') |
        Where-Object { Test-Path $_ } | Select-Object -First 1
}

$excludeDirs = @('.git', 'bin', 'obj', 'dist', '.devcontainer', 'refs', 'tools')
$excludeFiles = @(
    '*.py', '*.log', '*.pdb', '*.md',
    'remaining.txt', 'untranslated.csv', '_translation_gaps.txt',
    '.gitattributes', '.gitignore',
    '*.csproj', '*.sln',
    'pack.ps1', 'push.ps1', 'push.cmd', 'release.sh', 'sync_game.ps1', 'menu.ps1', 'setup-dev.ps1'
)

# 目标表：统一用 $env:USERPROFILE，避免换用户名/换机后路径失配
$targets = @(
    (Join-Path $env:USERPROFILE 'AppData\LocalLow\mkarpenko\WorldBox\workshop_upload_mod\GENECULTIVATION')
)
if ($SteamRoot) {
    $targets += (Join-Path $SteamRoot 'steamapps\common\worldbox\mods\基因修炼（Gene Cultivation）')
}

# OWL 启动器的世界版本目录名带随机后缀（worldbox-<hash>），按通配展开
foreach ($luncherName in @('OWL_worldboxGameLuncher', 'OWL_worldboxGameLauncher')) {
    $gv = Join-Path $env:USERPROFILE ('AppData\Local\' + $luncherName + '\gameversion')
    if (-not (Test-Path -LiteralPath $gv)) { continue }
    $ver = Get-ChildItem -LiteralPath $gv -Directory -Filter 'worldbox-*' -ErrorAction SilentlyContinue |
        Select-Object -First 1
    if ($ver) {
        $owlMod = Get-ChildItem -LiteralPath (Join-Path $ver.FullName 'mods') -Directory -ErrorAction SilentlyContinue |
            Where-Object { $_.Name -match 'Gene|基因' } | Select-Object -First 1
        if ($owlMod) { $targets += $owlMod.FullName }
    }
    break
}

$failed = @()
$synced = 0
foreach ($dst in $targets) {
    if (-not (Test-Path -LiteralPath $dst)) {
        Write-Host ('[sync] skip (not found): ' + $dst)
        continue
    }
    $rcArgs = @($src, $dst, '/MIR', '/XD') + $excludeDirs + @('/XF') + $excludeFiles + @('/R:1', '/W:1', '/NFL', '/NDL', '/NJH', '/NJS', '/NP')
    & 'C:\Windows\System32\Robocopy.exe' @rcArgs | Out-Null
    $code = $LASTEXITCODE
    # robocopy: 0-7 表示成功（含"有文件被复制/多余文件被删"），>= 8 才是真失败
    if ($code -ge 8) {
        Write-Host ('[sync] FAIL (robocopy exit ' + $code + '): ' + $dst)
        $failed += $dst
    } else {
        Write-Host ('[sync] ok: ' + $dst)
        $synced++
    }
}

$ver = '?'
$rawJson = Get-Content -LiteralPath (Join-Path $src 'mod.json') -Raw
$m = [regex]::Match($rawJson, '"version"\s*:\s*"([^"]+)"')
if ($m.Success) { $ver = $m.Groups[1].Value }
Write-Host ('[sync] version ' + $ver + ', synced: ' + $synced + ', failed: ' + $failed.Count)

if ($failed.Count -gt 0) {
    foreach ($f in $failed) { Write-Host ('[sync] 未写入: ' + $f) }
    exit 1
}
exit 0
