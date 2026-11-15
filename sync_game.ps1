# sync_game.ps1 - sync this repo's source into the folder the game actually compiles
# usage: powershell -ExecutionPolicy Bypass -File GeneCultivation\sync_game.ps1
# 说明: NML 源码模组从 LocalLow\...\worldbox_upload_mod\GENECULTIVATION 读取并编译，
#       仓库改动必须同步到这里，否则游戏跑的还是旧代码。
$ErrorActionPreference = 'Stop'

$repo = Split-Path $PSScriptRoot -Parent
$src = Join-Path $repo 'GeneCultivation'
$localLow = Join-Path $env:USERPROFILE 'AppData\LocalLow\mkarpenko\WorldBox'
$dst = Join-Path $localLow 'workshop_upload_mod\GENECULTIVATION'

if (-not (Test-Path $dst)) {
    Write-Host ('[sync] target not found: ' + $dst)
    Write-Host '[sync] 请在游戏里确认源码模组路径后手动指定'
    exit 1
}

# 1) 代码与本地化整目录替换（删除旧文件，避免残留）
foreach ($d in @('Code', 'Locales')) {
    $to = Join-Path $dst $d
    if ([System.IO.Directory]::Exists($to)) { [System.IO.Directory]::Delete($to, $true) }
    Copy-Item (Join-Path $src $d) $to -Recurse -Force
}
if (Test-Path (Join-Path $src 'GameResources')) {
    $to = Join-Path $dst 'GameResources'
    if ([System.IO.Directory]::Exists($to)) { [System.IO.Directory]::Delete($to, $true) }
    Copy-Item (Join-Path $src 'GameResources') $to -Recurse -Force
}

# 2) 根文件
foreach ($f in @('mod.json', 'ModClass.cs', 'icon.png', 'default_config.json', 'LICENSE')) {
    $p = Join-Path $src $f
    if (Test-Path $p) { Copy-Item $p $dst -Force }
}

# 3) 清掉开发残留（若历史同步带过来）
foreach ($f in (Get-ChildItem $dst -Recurse -File)) {
    $drop = ($f.Extension -eq '.py') -or ($f.Extension -eq '.log') -or ($f.Extension -eq '.pdb') -or ($f.Extension -eq '.md')
    if ($f.Name -eq 'remaining.txt') { $drop = $true }
    if ($f.Name -eq '_translation_gaps.txt') { $drop = $true }
    if ($drop) { Remove-Item $f.FullName -Force -ErrorAction SilentlyContinue }
}

$ver = '?'
$rawJson = Get-Content (Join-Path $src 'mod.json') -Raw
$m = [regex]::Match($rawJson, '"version"\s*:\s*"([^"]+)"')
if ($m.Success) { $ver = $m.Groups[1].Value }
Write-Host ('[sync] version ' + $ver + ' -> ' + $dst)
Write-Host ('[sync] code files: ' + @(Get-ChildItem (Join-Path $dst 'Code') -Recurse -Filter *.cs).Count)
