param(
    [Parameter(Mandatory = $true)][string[]]$Classes,
    [string]$Repo = 'E:\Ksoftware\STEAM\steamapps\common\GitHub\GeneCultivation-main\GeneCultivation'
)

# 往 PxEffect.cs 的静态构造里追加注册（幂等、带文件锁，避免并行子代理互相覆盖）。
# 用法：& "<repo>\tools\fx-register.ps1" -Classes PxArrow,PxBulletTracer

$file = Join-Path $Repo 'Code\Combat\Fx\PixelFx\PxEffect.cs'
$lock = Join-Path $env:TEMP 'pxfx-register.lock'
$fs = $null
for ($i = 0; $i -lt 300; $i++) {
    try { $fs = [System.IO.File]::Open($lock, 'OpenOrCreate', 'ReadWrite', 'None'); break }
    catch { Start-Sleep -Milliseconds 100 }
}
if (-not $fs) { throw 'cannot acquire register lock' }
try {
    $enc = New-Object System.Text.UTF8Encoding($false)
    $txt = [System.IO.File]::ReadAllText($file, $enc)
    $anchor = '        private static void Add(PxEffectMeta meta, Func<IPxEffect> factory)'
    if ($txt.IndexOf($anchor) -lt 0) { throw "anchor not found in $file" }
    $add = ''
    foreach ($c in $Classes) {
        $c = $c.Trim()
        if (-not $c) { continue }
        $entry = "            Add($c.Meta, () => new $c());"
        if ($txt.Contains($entry)) { continue }
        $add += $entry + "`r`n"
    }
    if ($add -ne '') {
        $txt = $txt.Replace($anchor, $add + $anchor)
        [System.IO.File]::WriteAllText($file, $txt, $enc)
        Write-Output ("registered: " + ($Classes -join ', '))
    } else {
        Write-Output ("already registered: " + ($Classes -join ', '))
    }
}
finally {
    if ($fs) { $fs.Dispose() }
    Remove-Item $lock -ErrorAction SilentlyContinue
}
