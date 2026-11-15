# sync_game.ps1 - 仓库源码 -> 所有"游戏实际读取"的 mod 源码目录（NML 下次启动自动重编）
# 这是**唯一真源**：.git/hooks/sync-mod.ps1 会调用本脚本。
# 特性: /MIR 镜像（仓库删掉的文件，目标里也会删掉，杜绝旧代码残留）
# 用法: powershell -ExecutionPolicy Bypass -File GeneCultivation\sync_game.ps1
$ErrorActionPreference = 'Stop'

$repo = Split-Path $PSScriptRoot -Parent
$src = Join-Path $repo 'GeneCultivation'

$excludeDirs = @('.git', 'bin', 'obj', 'dist', '.devcontainer', 'refs', 'tools')
$excludeFiles = @(
    '*.py', '*.log', '*.pdb', '*.md',
    'remaining.txt', 'untranslated.csv', '_translation_gaps.txt',
    '.gitattributes', '.gitignore',
    '*.csproj', '*.sln',
    'pack.ps1', 'push.ps1', 'push.cmd', 'release.sh', 'sync_game.ps1'
)

$targets = @(
    (Join-Path $env:USERPROFILE 'AppData\LocalLow\mkarpenko\WorldBox\workshop_upload_mod\GENECULTIVATION'),
    'C:/Users/<user>\AppData\Local\OWL_worldboxGameLuncher\gameversion\worldbox-4382996bde78\mods\GeneCultivation',
    'E:/<steam>\STEAM\steamapps\common\worldbox\mods\基因修炼（Gene Cultivation）'
)

$synced = 0
foreach ($dst in $targets) {
    if (-not (Test-Path -LiteralPath $dst)) {
        Write-Host ('[sync] skip (not found): ' + $dst)
        continue
    }
    $args = @($src, $dst, '/MIR', '/XD') + $excludeDirs + @('/XF') + $excludeFiles + @('/R:1', '/W:1', '/NFL', '/NDL', '/NJH', '/NJS', '/NP')
    & 'C:\Windows\System32\Robocopy.exe' @args | Out-Null
    Write-Host ('[sync] ok: ' + $dst)
    $synced++
}

$ver = '?'
$rawJson = Get-Content (Join-Path $src 'mod.json') -Raw
$m = [regex]::Match($rawJson, '"version"\s*:\s*"([^"]+)"')
if ($m.Success) { $ver = $m.Groups[1].Value }
Write-Host ('[sync] version ' + $ver + ', targets synced: ' + $synced)
