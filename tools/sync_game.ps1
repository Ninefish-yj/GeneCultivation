# sync_game.ps1 - 仓库源码 -> 所有"游戏实际读取"的 mod 源码目录（NML 下次启动自动重编）
# 由 .git/hooks/post-commit 与 tools/gc.ps1 的 [2]/[1] 调用；这是**唯一真源**。
# 仅镜像发行包的运行目录。NML 会递归编译模组目录内的 .cs，不读取项目文件的排除规则。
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

$runtime = Import-PowerShellDataFile -LiteralPath (Join-Path $PSScriptRoot 'runtime_files.psd1')
$manifest = Get-Content -LiteralPath (Join-Path $src 'mod.json') -Raw -Encoding UTF8 | ConvertFrom-Json
$excludeDirs = @('.git', 'bin', 'obj', 'dist', '.devcontainer', 'refs', 'tools', 'tests')
$excludeFiles = @(
    '*.py', '*.log', '*.pdb',
    'remaining.txt', 'untranslated.csv', '_translation_gaps.txt',
    '.gitattributes', '.gitignore',
    '*.csproj', '*.sln',
    'pack.ps1', 'push.ps1', 'push.cmd', 'release.sh', 'sync_game.ps1', 'menu.ps1', 'setup-dev.ps1'
)

function Sync-RuntimeFiles([string]$Source, [string]$Destination, [string[]]$Options) {
    $rcArgs = @($Source, $Destination) + $Options + @('/XJ', '/XD') + $excludeDirs + @('/XF') + $excludeFiles +
        @('/R:1', '/W:1', '/NFL', '/NDL', '/NJH', '/NJS', '/NP')
    & 'C:\Windows\System32\Robocopy.exe' @rcArgs
    if ($LASTEXITCODE -ge 8) {
        throw "[sync] robocopy exit $LASTEXITCODE : $Destination"
    }
}

function Move-LegacyTests([string]$ModPath) {
    # /XD 不会移走旧版本已复制的测试。只处理独立安装目录，保留完整备份。
    $legacy = Join-Path $ModPath 'tests'
    if (-not (Test-Path -LiteralPath $legacy)) { return }
    $item = Get-Item -LiteralPath $legacy -Force
    if (-not $item.PSIsContainer -or $item.Parent.FullName -ne $ModPath -or
        ($item.Attributes -band [IO.FileAttributes]::ReparsePoint)) {
        throw "[sync] unexpected tests path: $legacy"
    }
    $backupRoot = [IO.Path]::GetFullPath((Join-Path $env:LOCALAPPDATA 'GeneCultivation\sync-backups'))
    $backup = Join-Path $backupRoot ('tests-' + [guid]::NewGuid().ToString('N'))
    New-Item -ItemType Directory -Path $backupRoot -Force | Out-Null
    Move-Item -LiteralPath $item.FullName -Destination $backup
    Write-Host "[sync] tests backup: $backup"
}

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
    foreach ($ver in Get-ChildItem -LiteralPath $gv -Directory -Filter 'worldbox-*') {
        $mods = Join-Path $ver.FullName 'mods'
        if (-not (Test-Path -LiteralPath $mods)) { continue }
        foreach ($candidate in Get-ChildItem -LiteralPath $mods -Directory) {
            if ($candidate.Name -notmatch 'Gene|基因') { continue }
            $json = Join-Path $candidate.FullName 'mod.json'
            if ((Test-Path -LiteralPath $json) -and
                (Get-Content -LiteralPath $json -Raw -Encoding UTF8 | ConvertFrom-Json).GUID -eq $manifest.GUID) {
                $targets += $candidate.FullName
            }
        }
    }
}

$synced = 0
foreach ($dst in ($targets | Select-Object -Unique)) {
    if (-not (Test-Path -LiteralPath $dst)) {
        Write-Host ('[sync] skip (not found): ' + $dst)
        continue
    }
    $target = Get-Item -LiteralPath $dst
    $dst = $target.FullName
    $json = Join-Path $dst 'mod.json'
    if (($target.Attributes -band [IO.FileAttributes]::ReparsePoint) -or
        (Test-Path -LiteralPath (Join-Path $dst '.git')) -or
        (Test-Path -LiteralPath (Join-Path $dst 'GeneCultivation.csproj')) -or
        ((Test-Path -LiteralPath $json) -and
            (Get-Content -LiteralPath $json -Raw -Encoding UTF8 | ConvertFrom-Json).GUID -ne $manifest.GUID)) {
        throw "[sync] invalid mod destination: $dst"
    }
    foreach ($dir in $runtime.Directories) {
        $path = Join-Path $dst $dir
        if ((Test-Path -LiteralPath $path) -and
            ((Get-Item -LiteralPath $path).Attributes -band [IO.FileAttributes]::ReparsePoint)) {
            throw "[sync] unexpected link: $path"
        }
        Sync-RuntimeFiles (Join-Path $src $dir) $path @('/MIR', '/XF', '*.md')
    }
    Move-LegacyTests $dst
    Sync-RuntimeFiles $src $dst $runtime.RootFiles
    $codeRoot = (Join-Path $dst 'Code') + '\'
    foreach ($file in Get-ChildItem -LiteralPath $dst -Filter '*.cs' -File -Recurse -Force) {
        if ($file.FullName -ne (Join-Path $dst 'ModClass.cs') -and
            -not $file.FullName.StartsWith($codeRoot, [StringComparison]::OrdinalIgnoreCase)) {
            throw "[sync] unexpected source: $($file.FullName)"
        }
    }
    Write-Host "[sync] ok: $dst"
    $synced++
}
Write-Host "[sync] version $($manifest.version), synced: $synced, failed: 0"
exit 0
