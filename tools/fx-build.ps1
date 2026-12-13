param(
    [string]$Repo = 'E:\Ksoftware\STEAM\steamapps\common\GitHub\GeneCultivation-main\GeneCultivation',
    [switch]$MainOnly,
    [switch]$Fast
)
# 并行编译锁：多个子代理同时编译同一个 csproj 会抢 obj/bin 文件锁，这里串行化。
# 用法：& "<仓库>\tools\fx-build.ps1"            # 主工程 + 渲染器 Release
#       & "<仓库>\tools\fx-build.ps1" -Fast      # 只编渲染器 Release（改的是特效代码时够用）
$lock = Join-Path $env:TEMP 'pxfx-build.lock'
$fs = $null
for ($i = 0; $i -lt 1200; $i++) {
    try { $fs = [System.IO.File]::Open($lock, 'OpenOrCreate', 'ReadWrite', 'None'); break }
    catch { Start-Sleep -Milliseconds 250 }
}
if (-not $fs) { throw 'cannot acquire build lock' }
try {
    $dotnet = 'C:\Program Files\Dotnet\dotnet.exe'
    $ok = $true
    if (-not $Fast) {
        $out = & $dotnet build (Join-Path $Repo 'GeneCultivation.csproj') -v q -nologo 2>&1
        $out | Select-Object -Last 6
        if ($LASTEXITCODE -ne 0) { $ok = $false; Write-Output 'MAIN BUILD FAILED' }
    }
    if ($ok) {
        $out2 = & $dotnet build (Join-Path $Repo 'tools\pxfx-render\pxfx-render.csproj') -c Release -v q -nologo 2>&1
        $out2 | Select-Object -Last 6
        if ($LASTEXITCODE -ne 0) { Write-Output 'RENDER BUILD FAILED' }
    }
}
finally {
    if ($fs) { $fs.Dispose() }
    Remove-Item $lock -ErrorAction SilentlyContinue
}
