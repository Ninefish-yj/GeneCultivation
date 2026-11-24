# pack.ps1 - 唯一打包入口（tools\gc.ps1 的 [3] 与 release.sh 都调这里）
# 用法:
#   powershell -ExecutionPolicy Bypass -File tools\pack.ps1
#   powershell -ExecutionPolicy Bypass -File tools\pack.ps1 -OutDir <目录>
# 输出: <OutDir>\GeneCultivation_v<版本>.zip，内部统一带一层 GeneCultivation\ 外壳
# PS5.1 兼容；本文件含中文，必须保存为 UTF-8 with BOM
param(
    [string]$OutDir = ''
)

$ErrorActionPreference = 'Stop'
# 复制/压缩的进度条会污染控制台输出（gc.ps1 只过滤文本行），全部关掉
$ProgressPreference = 'SilentlyContinue'

$modDir = Split-Path $PSScriptRoot -Parent
$modJson = Join-Path $modDir 'mod.json'
$ver = '0.0.0'
$m = [regex]::Match((Get-Content -LiteralPath $modJson -Raw), '"version"\s*:\s*"([^"]+)"')
if ($m.Success) { $ver = $m.Groups[1].Value }

if ([string]::IsNullOrWhiteSpace($OutDir)) {
    $OutDir = 'E:/<steam>\STEAM\steamapps\common\世界盒子mod\基因修炼压缩包'
}
New-Item -ItemType Directory -Force -Path $OutDir | Out-Null

$stage = Join-Path $env:TEMP ('gc_pack_' + [guid]::NewGuid().ToString('N'))
$pkgDir = Join-Path $stage 'GeneCultivation'
New-Item -ItemType Directory -Force -Path $pkgDir | Out-Null

try {
    # ---------- 1) 根目录白名单 ----------
    $rootFiles = @('mod.json', 'icon.png', 'default_config.json', 'LICENSE', 'ModClass.cs', 'README.md')
    foreach ($f in $rootFiles) {
        $p = Join-Path $modDir $f
        if (Test-Path -LiteralPath $p) { Copy-Item -LiteralPath $p -Destination $pkgDir -Force }
    }

    # ---------- 2) 运行期目录（整体复制，随后清理） ----------
    foreach ($d in @('Code', 'Locales', 'GameResources')) {
        $p = Join-Path $modDir $d
        if (Test-Path -LiteralPath $p) { Copy-Item -LiteralPath $p -Destination $pkgDir -Recurse -Force }
    }

    # ---------- 3) 清理开发残留 ----------
    $dropDirs = @('__pycache__', 'bin', 'obj', '.git', '.vs', '.idea')
    $dropFiles = @(
        '*.py', '*.pyc', '*.pyo', '*.log', '*.pdb', '*.psd', '*.xcf', '*.bak', '*.orig', '*.tmp',
        '*.sh', '*.ps1', '*.csproj', '*.sln', '*.user', '*.csv', '*.txt', '*.7z', '*.rar',
        'remaining.txt', 'untranslated.csv', '_translation_gaps.txt'
    )
    $removed = 0

    Get-ChildItem -LiteralPath $pkgDir -Recurse -Directory -Force -ErrorAction SilentlyContinue |
        Where-Object { $dropDirs -contains $_.Name } |
        ForEach-Object { Remove-Item -LiteralPath $_.FullName -Recurse -Force -ErrorAction SilentlyContinue; $removed++ }

    foreach ($pat in $dropFiles) {
        Get-ChildItem -LiteralPath $pkgDir -Recurse -File -Filter $pat -Force -ErrorAction SilentlyContinue |
            ForEach-Object { Remove-Item -LiteralPath $_.FullName -Force -ErrorAction SilentlyContinue; $removed++ }
    }

    # 只保留根目录 README.md，其余 .md 属开发文档（Locales\README.md、CodeWiki 等）
    $keepReadme = Join-Path $pkgDir 'README.md'
    Get-ChildItem -LiteralPath $pkgDir -Recurse -File -Filter '*.md' -Force -ErrorAction SilentlyContinue |
        Where-Object { $_.FullName -ne $keepReadme } |
        ForEach-Object { Remove-Item -LiteralPath $_.FullName -Force -ErrorAction SilentlyContinue; $removed++ }

    # ---------- 4) 完整性自检：缺东西就别产出坏包 ----------
    $problems = @()
    if (-not (Test-Path -LiteralPath (Join-Path $pkgDir 'mod.json'))) { $problems += '缺 mod.json' }
    if (-not (Test-Path -LiteralPath (Join-Path $pkgDir 'ModClass.cs'))) { $problems += '缺 ModClass.cs（NML 入口）' }
    $csCount = @(Get-ChildItem -LiteralPath (Join-Path $pkgDir 'Code') -Recurse -File -Filter '*.cs' -ErrorAction SilentlyContinue).Count
    if ($csCount -le 0) { $problems += 'Code 下没有 .cs' }
    $locCount = @(Get-ChildItem -LiteralPath (Join-Path $pkgDir 'Locales') -File -Filter '*.json' -ErrorAction SilentlyContinue).Count
    if ($locCount -lt 9) { $problems += ('Locales 只有 ' + $locCount + ' 个 json（应为 9）') }
    $sprites = @(Get-ChildItem -LiteralPath (Join-Path $pkgDir 'GameResources') -Recurse -File -Filter 'sprites.json' -ErrorAction SilentlyContinue).Count
    if ($sprites -le 0) { $problems += '缺 GameResources 下的 sprites.json（帧书元数据）' }
    if ($problems.Count -gt 0) {
        foreach ($p in $problems) { Write-Host ('[pack] FAIL: ' + $p) -ForegroundColor Red }
        Write-Host '[pack] 已中止，未生成 zip'
        exit 1
    }

    # ---------- 5) 压缩 ----------
    $zip = Join-Path $OutDir ('GeneCultivation_v' + $ver + '.zip')
    if ([System.IO.File]::Exists($zip)) { [System.IO.File]::Delete($zip) }
    # 用 .NET API 而不是 Compress-Archive：后者会把进度条写进控制台，且慢一个数量级
    # includeBaseDirectory=$true -> 包内保留一层 GeneCultivation\，与历史发行包一致
    Add-Type -AssemblyName System.IO.Compression.FileSystem -ErrorAction SilentlyContinue
    [System.IO.Compression.ZipFile]::CreateFromDirectory($pkgDir, $zip, [System.IO.Compression.CompressionLevel]::Optimal, $true)

    $entries = 0
    try {
        $z = [System.IO.Compression.ZipFile]::OpenRead($zip)
        $entries = $z.Entries.Count
        $z.Dispose()
    } catch { }

    $sizeMB = [math]::Round((Get-Item -LiteralPath $zip).Length / 1MB, 1)
    Write-Host ('[pack] version ' + $ver)
    Write-Host ('[pack] zip     ' + $zip)
    Write-Host ('[pack] size    ' + $sizeMB + ' MB / ' + $entries + ' entries / ' + $csCount + ' .cs')
    if ($removed -gt 0) { Write-Host ('[pack] cleaned ' + $removed + ' dev leftover(s)') }
}
finally {
    if ([System.IO.Directory]::Exists($stage)) { [System.IO.Directory]::Delete($stage, $true) }
}

# 显式退出码：gc.ps1 / release.sh 靠它判断成败（不写会沿用上一条外部命令的旧值）
exit 0
