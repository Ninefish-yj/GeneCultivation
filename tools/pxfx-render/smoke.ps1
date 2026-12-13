<#
.SYNOPSIS
    pixelfx 移植冒烟脚本：逐条渲染已注册特效，检查退出码与崩溃落盘，不比对画面。

.DESCRIPTION
    对每个 id 调用 pxfx-render.dll 渲染极短一帧（默认 duration 0.04s），
    检查进程 exit code 与输出目录里的 crash.txt / crash_create.txt，
    最后打印 `id | exit | crash | 用时ms` 表与「通过 N / 失败 M」汇总；
    有失败时脚本退出码为 1，供 CI / 其它线直接复用。

.PARAMETER Dll
    pxfx-render.dll 完整路径。

.PARAMETER Ids
    要跑的 id 列表；逗号分隔或留空。留空表示对 --list 里全部已注册特效跑一遍。
    （-File 调用时数组字面量不会被展开，所以这里用字符串 + 逗号拆分，两种调用方式都兼容。）

.PARAMETER Duration
    渲染时长（秒），默认 0.04（约 1 帧）。

.PARAMETER OutRoot
    每条特效产物的根目录，每条落在 <OutRoot>\<id>\。

.PARAMETER DotnetPath
    dotnet 可执行路径。

.PARAMETER Bg
    渲染底色（ground / dark / black / white / none / light）。

.EXAMPLE
    pwsh tools\smoke.ps1 -Dll tools\pxfx-render\bin\Release\net8.0\pxfx-render.dll
    pwsh tools\smoke.ps1 -Dll ... -Ids @("potion","coin-spin") -Duration 0.04
#>
[CmdletBinding()]
param(
    [Parameter(Mandatory = $true)][string]$Dll,
    [string]$Ids = "",
    [double]$Duration = 0.04,
    [string]$OutRoot = "C:\pxwork\mae\out\smoke",
    [string]$DotnetPath = "C:\Program Files\Dotnet\dotnet.exe",
    [string]$Bg = "ground"
)

$ErrorActionPreference = "Stop"

if (-not (Test-Path -LiteralPath $Dll)) {
    Write-Error "找不到渲染器 dll: $Dll"
    exit 2
}
if (-not (Test-Path -LiteralPath $DotnetPath)) {
    Write-Error "找不到 dotnet: $DotnetPath"
    exit 2
}

# 未指定 id 时从 --list 取全部已注册条目（首列即 id）
$idList = @()
if (-not [string]::IsNullOrWhiteSpace($Ids)) {
    $idList = @($Ids.Split(",", [System.StringSplitOptions]::RemoveEmptyEntries) |
        ForEach-Object { $_.Trim() } | Where-Object { $_ })
}
if ($idList.Count -eq 0) {
    $listOut = & $DotnetPath $Dll --list
    $idList = @($listOut | ForEach-Object {
        $line = "$_".Trim()
        if ($line.Length -gt 0) { ($line -split "`t")[0] }
    } | Where-Object { $_ })
}

if ($Ids.Count -eq 0) {
    Write-Warning "没有可跑的特效 id"
    exit 0
}

New-Item -ItemType Directory -Force -Path $OutRoot | Out-Null

$rows = New-Object System.Collections.Generic.List[object]
$pass = 0
$fail = 0

foreach ($id in $idList) {
    $id = "$id".Trim()
    $dir = Join-Path $OutRoot $id
    if (Test-Path -LiteralPath $dir) { Remove-Item -LiteralPath $dir -Recurse -Force }
    New-Item -ItemType Directory -Force -Path $dir | Out-Null

    $sw = [System.Diagnostics.Stopwatch]::StartNew()
    $stderr = & $DotnetPath $Dll --effect $id --out $dir --duration $Duration --bg $Bg 2>&1
    $code = $LASTEXITCODE
    $sw.Stop()

    $crash = "-"
    $create = Join-Path $dir "crash_create.txt"
    $frame = Join-Path $dir "crash.txt"
    if (Test-Path -LiteralPath $create) { $crash = "crash_create" }
    elseif (Test-Path -LiteralPath $frame) { $crash = "crash_frame" }

    $ok = ($code -eq 0 -and $crash -eq "-")
    if ($ok) { $pass++ } else { $fail++ }

    $rows.Add([pscustomobject]@{
        Id   = $id
        Exit = $code
        Crash = $crash
        Ms   = [int]$sw.ElapsedMilliseconds
    })

    if (-not $ok) {
        Write-Host "[fail] $id exit=$code crash=$crash" -ForegroundColor Red
        if ($stderr) { $stderr | ForEach-Object { Write-Host "       $_" } }
    }
    else {
        Write-Host "[ ok ] $id ($([int]$sw.ElapsedMilliseconds) ms)" -ForegroundColor Green
    }
}

Write-Host ""
$rows | Format-Table -AutoSize | Out-String | Write-Host
Write-Host ("通过 {0} / 失败 {1}（共 {2} 条）" -f $pass, $fail, $idList.Count)

if ($fail -gt 0) { exit 1 }
exit 0
