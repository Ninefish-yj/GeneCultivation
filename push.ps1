# ============================================================
# GeneCultivation 一键推送（无需 AI 参与）
#   用法：双击 push.cmd，或 pwsh -File push.ps1 [-SkipBuild] [-Message "msg"]
#   行为：读取本机凭据 → fetch → 远端有新提交则 rebase（不覆盖他人）→
#         dotnet build（默认 0 error 才推）→ push main
#   说明：token 只在本进程内使用，不打印、不落盘
# ============================================================
param(
    [switch]$SkipBuild,
    [string]$Message = ""
)

$ErrorActionPreference = 'Stop'
$repo = Split-Path -Parent $MyInvocation.MyCommand.Path
Set-Location $repo

function Fail($msg) { Write-Host "[FAIL] $msg" -ForegroundColor Red; if ($Pause) { Read-Host "按回车退出" }; exit 1 }
function Info($msg) { Write-Host "[ .. ] $msg" -ForegroundColor Cyan }
function Ok($msg)   { Write-Host "[ OK ] $msg" -ForegroundColor Green }

# ---------- 1. 连通性 ----------
if (-not (Test-NetConnection -ComputerName github.com -Port 443 -InformationLevel Quiet -ErrorAction SilentlyContinue)) {
    Fail "github.com:443 unreachable (network blocked). Turn on proxy/VPN and retry."
}

# ---------- 2. 取凭据（Windows Credential Manager） ----------
if (-not ("CredMan" -as [type])) {
    Add-Type -TypeDefinition @'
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
}
$cred = [CredMan]::Get("git:https://github.com")
if (-not $cred) { Fail "No GitHub credential found in Windows Credential Manager (target: git:https://github.com)." }
$tok = ($cred -split '\|', 2)[1]
$url = "https://github.com/Ninefish-yj/GeneCultivation.git"

# ---------- 3. 有未提交改动则先提交 ----------
$dirty = git status --porcelain
if ($dirty) {
    if (-not $Message) { $Message = "chore: auto-commit before push" }
    Info "Committing local changes: $Message"
    git add -A
    git -c user.name=Ninefish-yj -c user.email=ninefish@users.noreply.github.com commit -m $Message | Out-Null
}

# ---------- 4. fetch（强制更新远端引用，避免本地跟踪分支过期） ----------
Info "Fetching origin/main ..."
$fetchOut = git -c http.sslBackend=openssl fetch --force $url "+refs/heads/main:refs/remotes/origin/main" 2>&1
if ($LASTEXITCODE -ne 0) { Fail ("fetch failed: " + ($fetchOut | Select-Object -Last 1)) }
$local  = git rev-parse HEAD
$remote = git rev-parse origin/main
Ok "local=$($local.Substring(0,7)) remote=$($remote.Substring(0,7))"

# ---------- 5. 远端有他人提交 → rebase（不 force、不覆盖） ----------
if ($local -ne $remote) {
    $behind = git rev-list --count "$local..$remote"
    if ([int]$behind -gt 0) {
        Info "Remote is ahead by $behind commit(s); rebasing local work on top ..."
        git -c user.name=Ninefish-yj -c user.email=ninefish@users.noreply.github.com rebase origin/main
        if ($LASTEXITCODE -ne 0) {
            Fail "rebase conflict. Resolve manually, then 'git rebase --continue', then run this script again."
        }
        Ok "rebase done"
    }
}

# ---------- 6. 编译校验（0 error 才推） ----------
if (-not $SkipBuild) {
    Info "dotnet build ..."
    $buildOut = dotnet build (Join-Path $repo "GeneCultivation.csproj") -c Debug 2>&1
    $errs = ($buildOut | Select-String -Pattern "error CS" | Measure-Object).Count
    if ($errs -gt 0) {
        $buildOut | Select-String -Pattern "error CS" | Select-Object -First 5 | ForEach-Object { Write-Host $_ -ForegroundColor Red }
        Fail "$errs compile error(s); push aborted."
    }
    Ok "build 0 error"
}

# ---------- 7. push ----------
Info "Pushing main ..."
$pushOut = git -c http.sslBackend=openssl push $url main:main 2>&1
if ($LASTEXITCODE -ne 0) {
    Fail ("push failed: " + (($pushOut | Select-Object -Last 1) -replace [regex]::Escape($tok), '***'))
}
git update-ref refs/remotes/origin/main (git rev-parse HEAD)
Ok ("pushed " + (git rev-parse --short HEAD) + "  ->  main")
if ($Pause) { Read-Host "按回车退出" }
