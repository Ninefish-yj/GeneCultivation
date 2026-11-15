# pack.ps1 - build a clean distribution zip (ASCII only, PS5.1 compatible)
# usage: powershell -ExecutionPolicy Bypass -File GeneCultivation\pack.ps1
$ErrorActionPreference = 'Stop'

$root = Split-Path (Split-Path $PSScriptRoot -Parent) -Parent   # tools/ -> mod -> repo
$src = Join-Path $root 'GeneCultivation'
$modJson = Join-Path $src 'mod.json'
$ver = '0.0.0'
$rawJson = Get-Content $modJson -Raw
$m = [regex]::Match($rawJson, '"version"\s*:\s*"([^"]+)"')
if ($m.Success) { $ver = $m.Groups[1].Value }

$stage = Join-Path $env:TEMP ('gc_pack_' + [guid]::NewGuid().ToString('N'))
$pkgDir = Join-Path $stage 'GeneCultivation'
$outDir = 'E:/<steam>\STEAM\steamapps\common\世界盒子mod\基因修炼压缩包'
New-Item -ItemType Directory -Force -Path $pkgDir | Out-Null
New-Item -ItemType Directory -Force -Path $outDir | Out-Null

# whitelist: only files the mod needs at runtime
$files = @('mod.json', 'icon.png', 'default_config.json', 'LICENSE', 'ModClass.cs', 'qr_support.png')
foreach ($f in $files) {
    $p = Join-Path $src $f
    if (Test-Path $p) { Copy-Item $p $pkgDir -Force }
}
$dirs = @('Code', 'Locales', 'GameResources')
foreach ($d in $dirs) {
    $p = Join-Path $src $d
    if (Test-Path $p) { Copy-Item $p $pkgDir -Recurse -Force }
}

# strip dev leftovers inside staged copy
foreach ($f in (Get-ChildItem $pkgDir -Recurse -File)) {
    $ext = $f.Extension
    $drop = ($ext -eq '.py') -or ($ext -eq '.log') -or ($ext -eq '.pdb') -or ($ext -eq '.md')
    if ($f.Name -eq 'remaining.txt') { $drop = $true }
    if ($drop) { Remove-Item $f.FullName -Force -ErrorAction SilentlyContinue }
}

$zip = Join-Path $outDir ('GeneCultivation_v' + $ver + '.zip')
if ([System.IO.File]::Exists($zip)) { [System.IO.File]::Delete($zip) }
Compress-Archive -Path (Join-Path $stage 'GeneCultivation') -DestinationPath $zip -CompressionLevel Optimal
if ([System.IO.Directory]::Exists($stage)) { [System.IO.Directory]::Delete($stage, $true) }

$count = @(Get-ChildItem $outDir -Filter '*.zip').Count
Write-Host ('[pack] version ' + $ver + ' -> ' + $zip)
Write-Host ('[pack] files in dist: ' + $count)
