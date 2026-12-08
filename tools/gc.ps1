# gc.ps1 - 基因修炼 开发控制台（唯一入口）
# 用法：
#   powershell -ExecutionPolicy Bypass -File GeneCultivation\tools\gc.ps1
#   powershell -ExecutionPolicy Bypass -File GeneCultivation\tools\gc.ps1 -Action build|pull|sync|pack|status|logs|push|launch|all
param(
    [ValidateSet('menu','build','pull','sync','pack','status','logs','push','launch','all')]
    [string]$Action = 'menu'
)

$ErrorActionPreference = 'Stop'
$toolsDir = $PSScriptRoot
$modDir = Split-Path $toolsDir -Parent
$repo = Split-Path $modDir -Parent
$csproj = Join-Path $modDir 'GeneCultivation.csproj'
$modJson = Join-Path $modDir 'mod.json'

# Steam 库根目录：优先环境变量 GC_STEAM，缺省探测常见安装位置，不写死个人盘符
$SteamRoot = $env:GC_STEAM
if ([string]::IsNullOrWhiteSpace($SteamRoot)) {
    $SteamRoot = @('C:\Program Files (x86)\Steam', 'C:\Program Files\Steam') |
        Where-Object { Test-Path $_ } | Select-Object -First 1
}

# 自适应定位 git：PATH 优先，回退常见安装路径；避免某些启动环境 PATH 缺失导致裸调 git 爆红闪退
function Resolve-GitExe {
    $cmd = Get-Command git -ErrorAction SilentlyContinue
    if ($cmd) { return $cmd.Source }
    $candidates = @(
        'C:\Program Files\Git\cmd\git.exe',
        'C:\Program Files\Git\bin\git.exe',
        'C:\Program Files (x86)\Git\cmd\git.exe',
        'C:\Program Files (x86)\Git\bin\git.exe'
    )
    foreach ($c in $candidates) { if (Test-Path $c) { return $c } }
    return $null
}
$script:GitExe = Resolve-GitExe

# 统一调用 git：临时放宽 ErrorActionPreference，避免 git 进度/提示走 stderr 被 Stop 模式误判为终止异常；成败以退出码为准
function Invoke-Git {
    param([Parameter(ValueFromRemainingArguments = $true)][string[]]$GitArgs)
    if ($null -eq $script:GitExe) { return [pscustomobject]@{ Code = -1; Output = @() } }
    $prev = $ErrorActionPreference
    $prevEnc = [Console]::OutputEncoding
    $code = -1
    $out = @()
    try {
        # git 输出是 UTF-8；控制台默认 OEM 代码页（936）会把中文提交信息解成乱码
        try { [Console]::OutputEncoding = [System.Text.Encoding]::UTF8 } catch { }
        $ErrorActionPreference = 'Continue'
        $out = & $script:GitExe @GitArgs 2>&1
        $code = $LASTEXITCODE
    } finally {
        $ErrorActionPreference = $prev
        try { [Console]::OutputEncoding = $prevEnc } catch { }
    }
    return [pscustomobject]@{ Code = $code; Output = @($out) }
}

# ---------- 输出工具 ----------
$script:BoxWidth = 64

function Write-Rule([string]$ch = '─') {
    Write-Host ($ch * $script:BoxWidth) -ForegroundColor DarkGray
}

function Write-Title([string]$text) {
    Write-Host ''
    Write-Host ('┌' + ('─' * ($script:BoxWidth - 2)) + '┐') -ForegroundColor DarkCyan
    Write-Host ('│ ' + (Format-Pad $text ($script:BoxWidth - 2)) + '│') -ForegroundColor Cyan
    Write-Host ('└' + ('─' * ($script:BoxWidth - 2)) + '┘') -ForegroundColor DarkCyan
}

function Write-Section([string]$text) {
    Write-Host ''
    Write-Host ('▌ ' + $text) -ForegroundColor Cyan
    Write-Rule
}

function Write-Ok([string]$text)   { Write-Host ('  ✔ ' + $text) -ForegroundColor Green }
function Write-Warn([string]$text) { Write-Host ('  ! ' + $text) -ForegroundColor Yellow }
function Write-Err([string]$text)  { Write-Host ('  ✘ ' + $text) -ForegroundColor Red }
function Write-Info([string]$text) { Write-Host ('  · ' + $text) -ForegroundColor Gray }

# 中文按 2 格宽计算，保证列对齐
function Format-Pad([string]$text, [int]$width) {
    if ($null -eq $text) { $text = '' }
    $w = 0
    foreach ($ch in $text.ToCharArray()) {
        $code = [int]$ch
        if (($code -ge 0x1100 -and $code -le 0x115F) -or ($code -ge 0x2E80 -and $code -le 0xA4CF) -or
            ($code -ge 0xAC00 -and $code -le 0xD7A3) -or ($code -ge 0xF900 -and $code -le 0xFAFF) -or
            ($code -ge 0xFE30 -and $code -le 0xFE4F) -or ($code -ge 0xFF00 -and $code -le 0xFF60) -or
            ($code -ge 0xFFE0 -and $code -le 0xFFE6)) { $w += 2 } else { $w += 1 }
    }
    if ($w -ge $width) { return $text }
    return $text + (' ' * ($width - $w))
}

function Write-KV([string]$k, [string]$v, [ConsoleColor]$vc = 'White') {
    Write-Host ('  ' + (Format-Pad $k 12) + ': ') -ForegroundColor DarkGray -NoNewline
    Write-Host $v -ForegroundColor $vc
}

function Format-Size([long]$bytes) {
    if ($bytes -ge 1MB) { return ('{0:N1} MB' -f ($bytes / 1MB)) }
    if ($bytes -ge 1KB) { return ('{0:N0} KB' -f ($bytes / 1KB)) }
    return ($bytes.ToString() + ' B')
}

function Shorten-Path([string]$path, [int]$keep = 44) {
    if ([string]::IsNullOrEmpty($path)) { return '' }
    if ($path.Length -le $keep) { return $path }
    return ('…' + $path.Substring($path.Length - $keep + 1))
}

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
        @{ Name = 'LocalLow（实际编译）'; Path = (Join-Path $env:USERPROFILE 'AppData\LocalLow\mkarpenko\WorldBox\workshop_upload_mod\GENECULTIVATION') }
    )
    if ($SteamRoot) {
        $list += @{ Name = 'Steam mods'; Path = (Join-Path $SteamRoot 'steamapps\common\worldbox\mods\基因修炼（Gene Cultivation）') }
    }
    # OWL 启动器的世界版本目录带随机后缀（worldbox-<hash>），不能写死
    foreach ($luncherName in @('OWL_worldboxGameLuncher', 'OWL_worldboxGameLauncher')) {
        $gv = Join-Path $env:USERPROFILE ('AppData\Local\' + $luncherName + '\gameversion')
        if (-not (Test-Path -LiteralPath $gv)) { continue }
        $ver = Get-ChildItem -LiteralPath $gv -Directory -Filter 'worldbox-*' -ErrorAction SilentlyContinue |
            Select-Object -First 1
        if ($ver) {
            $owlMod = Get-ChildItem -LiteralPath (Join-Path $ver.FullName 'mods') -Directory -ErrorAction SilentlyContinue |
                Where-Object { $_.Name -match 'Gene|基因' } | Select-Object -First 1
            if ($owlMod) { $list += @{ Name = 'OWL 启动器'; Path = $owlMod.FullName } }
        }
        break
    }
    return $list
}

function Get-GitSummary {
    if ($null -eq $script:GitExe) { return @{ Changed = @(); LastCommit = '(未找到 git)'; Dirty = $false } }
    $ch = Invoke-Git -C $modDir status --short
    $changed = @($ch.Output | ForEach-Object { $_.ToString().Trim() } | Where-Object { $_ })
    $lg = Invoke-Git -C $modDir log -1 --pretty=format:'%h %s'
    $last = [string]($lg.Output | Select-Object -First 1)
    return @{ Changed = $changed; LastCommit = $last; Dirty = ($changed.Count -gt 0) }
}

# ---------- 动作 ----------
function Invoke-Build {
    Write-Section '编译'
    $sw = [System.Diagnostics.Stopwatch]::StartNew()
    $out = & dotnet build $csproj -c Debug 2>&1
    $sw.Stop()
    $errs = @($out | Select-String -Pattern 'error CS')
    $warns = @($out | Select-String -Pattern 'warning CS')
    if ($errs.Count -gt 0) {
        Write-Err ('编译失败：' + $errs.Count + ' 个错误（' + $sw.ElapsedMilliseconds + ' ms）')
        $errs | Select-Object -First 8 | ForEach-Object { Write-Host ('    ' + $_.Line) -ForegroundColor Red }
        return $false
    }
    Write-Ok ('编译通过：0 错误 / ' + $warns.Count + ' 警告（' + $sw.ElapsedMilliseconds + ' ms）')
    return $true
}

function Invoke-Sync {
    Write-Section '同步到游戏源码目录'
    $script = Join-Path $toolsDir 'sync_game.ps1'
    if (-not (Test-Path $script)) { Write-Err '缺少 tools\sync_game.ps1'; return $false }
    $sw = [System.Diagnostics.Stopwatch]::StartNew()
    # 同引擎内直接调用（不再退回 5.1），并检查退出码：robocopy 失败会以 1 返回
    $syncOut = & $script 2>&1
    $rc = $LASTEXITCODE
    $sw.Stop()
    $syncOut | Where-Object { $_ -match '^\[sync\]' } | Select-Object -First 12 | ForEach-Object { Write-Info ([string]$_) }

    $ver = Get-Version
    $okCount = 0; $badCount = 0
    foreach ($t in Get-Targets) {
        if (-not (Test-Path -LiteralPath $t.Path)) { Write-Info ((Format-Pad $t.Name 20) + ' 不存在，跳过'); continue }
        $raw = Get-Content (Join-Path $t.Path 'mod.json') -Raw -ErrorAction SilentlyContinue
        $m = [regex]::Match([string]$raw, '"version"\s*:\s*"([^"]+)"')
        $tv = if ($m.Success) { $m.Groups[1].Value } else { '?' }
        $stale = @(Get-ChildItem $t.Path -Recurse -Filter 'UnitAvatarBoostPanel.cs' -ErrorAction SilentlyContinue).Count
        $good = ($tv -eq $ver) -and ($stale -eq 0)
        if ($good) { Write-Ok ((Format-Pad $t.Name 20) + ' 版本=' + $tv + '  残留=0'); $okCount++ }
        else { Write-Warn ((Format-Pad $t.Name 20) + ' 版本=' + $tv + '  残留=' + $stale + '（需检查）'); $badCount++ }
    }
    Write-Rule
    if ($rc -ne 0) {
        Write-Err '同步脚本报告失败（robocopy 未写入，常见原因：文件被占用/权限不足）'
        return $false
    }
    Write-Info ('同步完成：' + $okCount + ' 个一致 / ' + $badCount + ' 个需检查（' + $sw.ElapsedMilliseconds + ' ms）')
    return ($badCount -eq 0)
}

function Invoke-Pack {
    Write-Section '打包发布 zip'
    $script = Join-Path $toolsDir 'pack.ps1'
    if (-not (Test-Path $script)) { Write-Err '缺少 tools\pack.ps1'; return $false }
    $sw = [System.Diagnostics.Stopwatch]::StartNew()
    # 不再吞掉打包输出：失败时把原因打出来，避免只看到"未找到生成的 zip"
    $global:LASTEXITCODE = 0
    $packOut = & $script 2>&1
    $packRc = $LASTEXITCODE
    $sw.Stop()
    $packOut | Where-Object { $_ -match '^\[pack\]|error|Exception|拒绝|denied|找不到' } | Select-Object -First 10 | ForEach-Object {
        $line = [string]$_
        if ($line -match 'FAIL') { Write-Err $line } elseif ($line -match '^\[pack\]') { Write-Info $line } else { Write-Warn $line }
    }
    if ($packRc -ne 0) { return $false }

    $ver = Get-Version
    $packOut = if ($env:GC_PACK_OUT) { $env:GC_PACK_OUT } else { $null }
    $dirs = @($packOut, (Join-Path $modDir 'dist')) | Where-Object { $_ }
    # 跨目录取"最新生成的包"，避免只认第一个目录里的旧包而报错版本
    $zips = @()
    foreach ($dir in $dirs) {
        if (-not (Test-Path -LiteralPath $dir)) { Write-Info ('目录不存在：' + $dir); continue }
        $zips += @(Get-ChildItem -LiteralPath $dir -Filter 'GeneCultivation_v*.zip' -File -ErrorAction SilentlyContinue)
    }
    if ($zips.Count -gt 0) {
        $zip = $zips | Sort-Object LastWriteTime -Descending | Select-Object -First 1
        if ($zip.Name -notmatch [regex]::Escape($ver)) { Write-Warn ('最新 zip 是 ' + $zip.Name + '，与 mod.json 版本 ' + $ver + ' 不一致') }
        $count = 0
        try {
            Add-Type -AssemblyName System.IO.Compression.FileSystem -ErrorAction SilentlyContinue
            $z = [System.IO.Compression.ZipFile]::OpenRead($zip.FullName)
            $count = $z.Entries.Count
            $z.Dispose()
        } catch { }
        Write-Ok ('生成：' + $zip.Name)
        Write-KV '大小' (Format-Size $zip.Length)
        Write-KV '文件数' ($count.ToString())
        Write-KV '位置' (Shorten-Path $zip.DirectoryName 52) 'DarkGray'
        Write-KV '时间' ($zip.LastWriteTime.ToString('MM-dd HH:mm:ss')) 'DarkGray'
        Write-Info ('耗时 ' + $sw.ElapsedMilliseconds + ' ms')
        return $true
    }
    Write-Err '未找到生成的 zip（下面列出实际搜索位置的最新文件）'
    foreach ($dir in $dirs) {
        if (-not (Test-Path -LiteralPath $dir)) { Write-Info ('不存在：' + $dir); continue }
        $recent = Get-ChildItem $dir -File -ErrorAction SilentlyContinue | Sort-Object LastWriteTime -Descending | Select-Object -First 3
        if (@($recent).Count -eq 0) { Write-Info ('空目录：' + $dir); continue }
        Write-Info ('目录：' + $dir)
        $recent | ForEach-Object { Write-Host ('      ' + $_.Name + '  ' + (Format-Size $_.Length) + '  ' + $_.LastWriteTime.ToString('MM-dd HH:mm')) -ForegroundColor DarkGray }
    }
    return $false
}

function Show-Status {
    Write-Section '状态总览'
    Write-KV '版本' (Get-Version) 'Green'
    # “仓库”以前显示的是父目录，真实 git 根就是模组目录本身，从 git 取才准
    $rootPath = $modDir
    $branch = ''
    if ($null -ne $script:GitExe) {
        $r = Invoke-Git -C $modDir rev-parse --show-toplevel
        $line = [string]($r.Output | Select-Object -First 1)
        if ($r.Code -eq 0 -and $line) { $rootPath = $line.Trim() }
        $br = Invoke-Git -C $modDir rev-parse --abbrev-ref HEAD
        $bl = [string]($br.Output | Select-Object -First 1)
        if ($br.Code -eq 0 -and $bl) { $branch = $bl.Trim() }
    }
    Write-KV '仓库根' (Shorten-Path $rootPath 50) 'DarkGray'
    if ($branch) { Write-KV '分支' $branch 'DarkGray' }

    $g = Get-GitSummary
    if ($g.Dirty) { Write-KV '改动' ($g.Changed.Count.ToString() + ' 个文件') 'Yellow' }
    else { Write-KV '改动' '无（工作区干净）' 'Green' }
    if ($g.LastCommit) { Write-KV '最新提交' $g.LastCommit 'DarkGray' }
    if ($g.Dirty) {
        Write-Rule
        $g.Changed | Select-Object -First 10 | ForEach-Object { Write-Host ('    ' + $_) -ForegroundColor Yellow }
        if ($g.Changed.Count -gt 10) { Write-Info ('… 还有 ' + ($g.Changed.Count - 10) + ' 个') }
    }

    Write-Rule
    $ver = Get-Version
    foreach ($t in Get-Targets) {
        if (-not (Test-Path -LiteralPath $t.Path)) { Write-Info ((Format-Pad $t.Name 20) + ' 不存在'); continue }
        $raw = Get-Content (Join-Path $t.Path 'mod.json') -Raw -ErrorAction SilentlyContinue
        $m = [regex]::Match([string]$raw, '"version"\s*:\s*"([^"]+)"')
        $tv = if ($m.Success) { $m.Groups[1].Value } else { '?' }
        $color = if ($tv -eq $ver) { 'Green' } else { 'Yellow' }
        Write-Host ('  ' + (Format-Pad $t.Name 20) + ' : ') -ForegroundColor DarkGray -NoNewline
        Write-Host $tv -ForegroundColor $color
    }
}

function Show-Logs {
    Write-Section '日志'
    $world = Join-Path $env:USERPROFILE 'AppData\LocalLow\mkarpenko\WorldBox'
    $player = Join-Path $world 'Player.log'
    if (Test-Path $player) {
        Write-Host ('  ▸ Player.log 末尾 15 行（' + (Get-Item $player).LastWriteTime.ToString('MM-dd HH:mm:ss') + '）') -ForegroundColor Cyan
        Get-Content $player -Tail 15 | ForEach-Object {
            $color = if ($_ -match 'Exception|Error|error') { 'Red' } elseif ($_ -match 'warning|Warning') { 'Yellow' } else { 'Gray' }
            Write-Host ('    ' + $_) -ForegroundColor $color
        }
    }
    $latest = Get-ChildItem (Join-Path $world 'logs') -Filter 'error_*.log' -ErrorAction SilentlyContinue | Sort-Object LastWriteTime -Descending | Select-Object -First 1
    if ($latest) {
        Write-Host ('  ▸ ' + $latest.Name + ' 前 20 行') -ForegroundColor Cyan
        Get-Content $latest.FullName -TotalCount 20 | ForEach-Object { Write-Host ('    ' + $_) -ForegroundColor Gray }
    } else { Write-Info '没有 error_*.log' }
    $boot = Join-Path $world 'GeneCultivation\boot_trace.txt'
    if (Test-Path $boot) {
        Write-Host '  ▸ boot_trace.txt 末尾 8 行' -ForegroundColor Cyan
        Get-Content $boot -Tail 8 | ForEach-Object { Write-Host ('    ' + $_) -ForegroundColor Gray }
    }
}

function Invoke-Pull {
    Write-Section '拉取远端最新代码'
    if ($null -eq $script:GitExe) {
        Write-Err '未找到 git，请确认已安装 Git 并加入 PATH（常见路径 C:\Program Files\Git\cmd）'
        return $false
    }
    Push-Location $modDir
    try {
        # 1. 工作区必须干净，避免拉取时覆盖未提交改动
        $ch = Invoke-Git status --short
        $changed = @($ch.Output | ForEach-Object { $_.ToString().Trim() } | Where-Object { $_ })
        if ($changed.Count -gt 0) {
            Write-Warn ('有 ' + $changed.Count + ' 个未提交改动，为避免冲突已中止拉取')
            $changed | Select-Object -First 10 | ForEach-Object { Write-Host ('    ' + $_) -ForegroundColor Yellow }
            Write-Info '请先在 [6] 提交并推送，或自行 stash 后再拉取'
            return $false
        }

        # 2. 抓取远端引用
        Write-Info '正在 fetch origin ...'
        $fr = Invoke-Git fetch origin
        $fr.Output | ForEach-Object { Write-Host ('    ' + [string]$_) -ForegroundColor DarkGray }
        if ($fr.Code -ne 0) { Write-Err 'fetch 失败（检查网络 / SSH 凭据）'; return $false }

        $local  = ([string]((Invoke-Git rev-parse HEAD).Output | Select-Object -First 1)).Trim()
        $remote = ([string]((Invoke-Git rev-parse origin/main).Output | Select-Object -First 1)).Trim()
        $behind = [int]([string]((Invoke-Git rev-list --count HEAD..origin/main).Output | Select-Object -First 1))
        $ahead  = [int]([string]((Invoke-Git rev-list --count origin/main..HEAD).Output | Select-Object -First 1))
        Write-KV '本地提交' ($local.Substring(0, 7)) 'DarkGray'
        Write-KV '远端 main' ($remote.Substring(0, 7)) 'DarkGray'
        Write-KV '落后' $behind.ToString() 'White'
        Write-KV '领先' $ahead.ToString() 'White'

        if ($local -eq $remote) { Write-Ok '已是远端最新，无需拉取'; return $true }

        # 3. 判断能否快进：本地必须是远端祖先且没有本地独立提交
        $anc = Invoke-Git merge-base --is-ancestor HEAD origin/main
        $canFF = ($anc.Code -eq 0)

        if ($canFF -and $ahead -eq 0) {
            Write-Info '本地为远端祖先，执行快进合并 ...'
            $mg = Invoke-Git merge --ff-only origin/main
            $mg.Output | ForEach-Object { Write-Host ('    ' + [string]$_) -ForegroundColor DarkGray }
            if ($mg.Code -ne 0) { Write-Err '快进合并失败'; return $false }
            $short = ([string]((Invoke-Git rev-parse --short HEAD).Output | Select-Object -First 1)).Trim()
            Write-Ok ('已快进到 ' + $short)
            return $true
        }

        # 4. 已分叉：不自动合并/变基，交回用户手动处理
        Write-Warn ('本地与远端已分叉（领先 ' + $ahead + ' / 落后 ' + $behind + '），未自动合并')
        Write-Info '可手动执行：git pull --rebase origin main（变基）或 git merge origin/main（合并）'
        return $false
    } catch {
        Write-Err ('拉取过程出错：' + $_.Exception.Message)
        return $false
    } finally { Pop-Location }
}

function Invoke-Push {
    Write-Section '提交并推送'
    if ($null -eq $script:GitExe) {
        Write-Err '未找到 git，请确认已安装 Git 并加入 PATH（常见路径 C:\Program Files\Git\cmd）'
        return $false
    }
    Push-Location $modDir
    try {
        $ch = Invoke-Git status --short
        $changed = @($ch.Output | ForEach-Object { $_.ToString().Trim() } | Where-Object { $_ })
        if ($changed.Count -eq 0) {
            Write-Info '没有改动，仅推送已有提交'
            $p = Invoke-Git push origin main
            if ($p.Code -ne 0) { Write-Err '推送失败'; return $false }
            Write-Ok '推送完成'
            return $true
        }
        Write-Info ('待提交 ' + $changed.Count + ' 个文件：')
        $i = 0
        foreach ($c in $changed) { $i++; Write-Host ('    ' + $i.ToString().PadLeft(2) + '. ' + $c) -ForegroundColor Yellow }

        # 未跟踪项（?? 开头）默认不提交：可能含临时目录、辅助工程（如 website/）
        $untracked = @($changed | Where-Object { $_ -like '??*' })
        $addAll = $true
        if ($untracked.Count -gt 0) {
            Write-Warn ('其中 ' + $untracked.Count + ' 个是未跟踪项（新文件/新目录）：')
            $untracked | Select-Object -First 8 | ForEach-Object { Write-Host ('      ' + $_) -ForegroundColor DarkYellow }
            $ans = Read-Host '  是否一并提交这些未跟踪项？(y=一并提交 / 回车=只提交已跟踪文件的改动)'
            if ($ans -notmatch '^[yY]') { $addAll = $false }
        }

        $msg = Read-Host '  提交说明（留空=取消）'
        if ([string]::IsNullOrWhiteSpace($msg)) { Write-Info '已取消'; return $false }
        if ($addAll) { $null = Invoke-Git add -A; Write-Info '已暂存全部改动（含未跟踪项）' }
        else { $null = Invoke-Git add -u; Write-Info '仅暂存已跟踪文件的修改/删除' }
        $cm = Invoke-Git commit -m $msg
        if ($cm.Code -ne 0) { Write-Err '提交失败'; return $false }
        Write-Ok '已提交'
        $rb = Invoke-Git pull --rebase
        if ($rb.Code -ne 0) { Write-Err 'rebase 失败，请手动处理冲突'; return $false }
        $p2 = Invoke-Git push origin main
        if ($p2.Code -ne 0) { Write-Err '推送失败'; return $false }
        Write-Ok ('已推送：' + $msg)
        return $true
    } catch {
        Write-Err ('推送过程出错：' + $_.Exception.Message)
        return $false
    } finally { Pop-Location }
}

function Invoke-Launch {
    Write-Section '启动游戏'
    $candidates = @()
    if ($SteamRoot) { $candidates += (Join-Path $SteamRoot 'steamapps\common\WorldBox\worldbox.exe') }
    # OWL 启动器的世界版本目录带随机后缀，按通配展开，别写死
    foreach ($luncherName in @('OWL_worldboxGameLuncher', 'OWL_worldboxGameLauncher')) {
        $gv = Join-Path $env:USERPROFILE ('AppData\Local\' + $luncherName + '\gameversion')
        if (-not (Test-Path -LiteralPath $gv)) { continue }
        $ver = Get-ChildItem -LiteralPath $gv -Directory -Filter 'worldbox-*' -ErrorAction SilentlyContinue |
            Select-Object -First 1
        if ($ver) { $candidates += (Join-Path $ver.FullName 'worldbox.exe') }
        break
    }
    foreach ($exe in $candidates) {
        if (Test-Path $exe) {
            Write-Ok ('启动：' + (Shorten-Path $exe 52))
            Start-Process -FilePath $exe -WorkingDirectory (Split-Path $exe -Parent)
            return $true
        }
    }
    Write-Err '未找到 worldbox.exe'
    return $false
}

function Show-Menu {
    while ($true) {
        $ver = Get-Version
        $g = Get-GitSummary
        $flag = if ($g.Dirty) { ' ● 有未提交改动' } else { ' ○ 干净' }
        Write-Title ('基因修炼 开发控制台   v' + $ver + $flag)
        Write-Host '   [1] 编译 + 同步        [5] 查看日志'
        Write-Host '   [2] 只同步             [6] 提交并推送'
        Write-Host '   [3] 打包 zip           [7] 启动游戏'
        Write-Host '   [4] 查看状态           [8] 拉取远端'
        Write-Host '                          [0] 退出'
        Write-Host ''
        $c = (Read-Host '  请选择').Trim()
        switch -Regex ($c) {
            '^1|编译'       { if (Invoke-Build) { Invoke-Sync | Out-Null } }
            '^2|同步'       { Invoke-Sync | Out-Null }
            '^3|打包'       { Invoke-Pack | Out-Null }
            '^4|状态'       { Show-Status }
            '^5|日志'       { Show-Logs }
            '^6|提交|推送'  { Invoke-Push | Out-Null }
            '^7|启动'       { Invoke-Launch | Out-Null }
            '^8|拉取|pull'  { Invoke-Pull | Out-Null }
            '^0|退出|q|Q'   { Write-Info '再见'; return }
            default         { Write-Warn '未知选项' }
        }
    }
}

switch ($Action) {
    'menu'   { Show-Menu }
    'build'  { Invoke-Build | Out-Null }
    'pull'   { Invoke-Pull | Out-Null }
    'sync'   { Invoke-Sync | Out-Null }
    'pack'   { Invoke-Pack | Out-Null }
    'status' { Show-Status }
    'logs'   { Show-Logs }
    'push'   { Invoke-Push | Out-Null }
    'launch' { Invoke-Launch | Out-Null }
    'all'    { if (Invoke-Build) { Invoke-Sync | Out-Null; Invoke-Pack | Out-Null } }
}
