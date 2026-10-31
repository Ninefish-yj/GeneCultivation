# ============================================================
# GeneCultivation 一键推送（无需 AI 参与）
#   用法：双击 push.cmd，或 pwsh -File push.ps1 [-SkipBuild] [-Message "msg"] [-Pause]
#   行为：commit（如有改动）→ push → 被拒则 fetch+rebase（不覆盖他人）→ build 校验 → 再 push
#   说明：token 仅在本进程内存中使用，不打印、不落盘
# ============================================================
param(
    [switch]$SkipBuild,
    [string]$Message = "",
    [switch]$Pause
)

$env:GC_PUSH_IN_PROGRESS = '1'   # 防 post-commit 钩子递归`r`n$ErrorActionPreference = 'Continue'
$repo = Split-Path -Parent $MyInvocation.MyCommand.Path
Set-Location $repo

function Info($m) { Write-Host "[ .. ] $m" -ForegroundColor Cyan }
function Ok($m)   { Write-Host "[ OK ] $m" -ForegroundColor Green }
function Warn($m) { Write-Host "[WARN] $m" -ForegroundColor Yellow }
function Die($m)  { Write-Host "[FAIL] $m" -ForegroundColor Red; if ($Pause) { Read-Host "Press Enter to exit" }; exit 1 }

# 1) connectivity
if (-not (Test-NetConnection -ComputerName github.com -Port 443 -InformationLevel Quiet -ErrorAction SilentlyContinue)) {
    Die "github.com:443 unreachable (open proxy/VPN and retry)"
}

# 2) credential from Windows Credential Manager
if (-not ("CredMan" -as [type])) {
    $cs = @'
using System;
using System.Runtime.InteropServices;
public class CredMan {
  [DllImport("advapi32.dll", SetLastError=true, CharSet=CharSet.Unicode)]
  static extern bool CredRead(string t, int ty, int f, out IntPtr c);
  [StructLayout(LayoutKind.Sequential, CharSet=CharSet.Unicode)]
  struct CR { public uint Flags; public int Type; public string TargetName; public string Comment;
              public System.Runtime.InteropServices.ComTypes.FILETIME LastWritten; public uint Size;
              public IntPtr Blob; public uint Persist; public uint AttrCount; public IntPtr Attr;
              public string Alias; public string User; }
  public static string Get(string t) {
    IntPtr p; if (!CredRead(t, 1, 0, out p)) return null;
    var c = (CR)Marshal.PtrToStructure(p, typeof(CR));
    return c.User + "|" + Marshal.PtrToStringUni(c.Blob, (int)c.Size / 2);
  }
}
'@
    Add-Type -TypeDefinition $cs
}
$cred = [CredMan]::Get("git:https://github.com")
if (-not $cred) { Die "no GitHub credential in Credential Manager (git:https://github.com)" }
$tok = ($cred -split '\|', 2)[1]
$url = "https://github.com/Ninefish-yj/GeneCultivation.git"
function Mask($s) { return ($s -replace [regex]::Escape($tok), '***') }

# 3) commit local changes
$dirty = git status --porcelain
if ($dirty) {
    if (-not $Message) { $Message = "chore: auto commit (push.ps1)" }
    Info "commit local changes: $Message"
    git add -A | Out-Null
    git -c user.name=Ninefish-yj -c user.email=ninefish@users.noreply.github.com commit -m $Message | Out-Null
    Ok "committed"
}

function Build-Check {
    if ($SkipBuild) { Warn "build check skipped (-SkipBuild)"; return }
    Info "dotnet build ..."
    $out = dotnet build (Join-Path $repo "GeneCultivation.csproj") -c Debug 2>&1
    $errs = @($out | Select-String -Pattern "error CS")
    if ($errs.Count -gt 0) {
        $errs | Select-Object -First 5 | ForEach-Object { Write-Host $_ -ForegroundColor Red }
        Die "$($errs.Count) compile error(s); push aborted"
    }
    Ok "build 0 error"
}

function Do-Push($label) {
    Info "push main ($label) ..."
    $out = git -c http.sslBackend=openssl push $url main:main 2>&1
    $code = $LASTEXITCODE
    if ($code -eq 0) { Ok ("pushed " + (git rev-parse --short HEAD)); return $true }
    Warn ((Mask ($out -join "`n")) -split "`n" | Select-Object -Last 1)
    return $false
}

# 4) first push attempt
Build-Check
if (Do-Push "attempt 1") {
    git update-ref refs/remotes/origin/main (git rev-parse HEAD)
    if ($Pause) { Read-Host "Press Enter to exit" }
    exit 0
}

# 5) rejected -> fetch + rebase + build + push
Info "remote advanced; fetch + rebase (no overwrite) ..."
$f = git -c http.sslBackend=openssl fetch --force $url "+refs/heads/main:refs/remotes/origin/main" 2>&1
if ($LASTEXITCODE -ne 0) {
    Die ("fetch failed: " + (((Mask ($f -join "`n")) -split "`n") | Select-Object -Last 1))
}
Ok ("remote=" + (git rev-parse --short origin/main) + " local=" + (git rev-parse --short HEAD))
git -c user.name=Ninefish-yj -c user.email=ninefish@users.noreply.github.com rebase origin/main 2>&1 | Out-Null
if ($LASTEXITCODE -ne 0) {
    Die "rebase conflict: resolve manually, 'git rebase --continue', then run this script again"
}
Ok "rebase done"
Build-Check
if (Do-Push "attempt 2 (after rebase)") {
    git update-ref refs/remotes/origin/main (git rev-parse HEAD)
    if ($Pause) { Read-Host "Press Enter to exit" }
    exit 0
}
Die "push failed (network or permission)"
