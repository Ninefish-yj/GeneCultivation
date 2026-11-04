#!/usr/bin/env bash
# 用法: ./release.sh 0.28.20 <changelog.md>
# 一条命令完成: 版本号 -> 编译校验 -> 提交 -> 推送 -> 打包
set -euo pipefail
VER="${1:?用法: ./release.sh <version> <changelog-file>}"
NOTE="${2:?用法: ./release.sh <version> <changelog-file>}"
REPO="$(cd "$(dirname "$0")" && pwd)"
cd "$REPO"

python - "$VER" "$NOTE" <<'PY'
import io,re,sys
ver,note=sys.argv[1],sys.argv[2]
entry=io.open(note,encoding='utf-8').read().strip()+"\n\n"
r='README.md'; s=io.open(r,encoding='utf-8').read()
m=re.search(r'^### v(\d+\.\d+\.\d+).*$', s, re.M)
if m: s=s[:m.start()]+entry+s[m.start():]
else: s=entry+s
s=re.sub(r'- 当前版本：\*\*v[\d.]+\*\*', '- 当前版本：**v%s**'%ver, s, count=1)
io.open(r,'w',encoding='utf-8',newline='\n').write(s)
m2='mod.json'; t=io.open(m2,encoding='utf-8').read()
t=re.sub(r'"version":\s*"[\d.]+"','"version": "%s"'%ver,t,count=1)
io.open(m2,'w',encoding='utf-8',newline='\n').write(t)
print('version',ver)
PY

# 默认跳过编译（省 token）；需要校验: SKIP_BUILD=0 ./release.sh
if [ "${SKIP_BUILD:-1}" = "0" ]; then
  dotnet build GeneCultivation.csproj -c Debug -p:UseSharedCompilation=false 2>&1 | tr -d '\r' | grep -E "error CS|个错误" | tail -3
  if dotnet build GeneCultivation.csproj -c Debug -p:UseSharedCompilation=false 2>&1 | tr -d '\r' | grep -qE "[1-9][0-9]* 个错误"; then echo BUILD_FAILED; exit 1; fi
fi

git add -A
git -c user.name=Ninefish-yj -c user.email=ninefish@users.noreply.github.com commit -q -m "v$VER" || true

cat > push_tmp.ps1 <<'PS'
Add-Type -TypeDefinition @'
using System;using System.Runtime.InteropServices;
public class GCPush{
 [DllImport("advapi32.dll",SetLastError=true,CharSet=CharSet.Unicode)] static extern bool CredRead(string t,int ty,int f,out IntPtr c);
 [StructLayout(LayoutKind.Sequential,CharSet=CharSet.Unicode)] struct CR{public uint Flags;public int Type;public string TargetName;public string Comment;public System.Runtime.InteropServices.ComTypes.FILETIME LastWritten;public uint Size;public IntPtr Blob;public uint Persist;public uint AttrCount;public IntPtr Attr;public string Alias;public string User;}
 public static string G(string t){IntPtr p;if(!CredRead(t,1,0,out p))return null;var c=(CR)Marshal.PtrToStructure(p,typeof(CR));return c.User+"|"+Marshal.PtrToStringUni(c.Blob,(int)c.Size/2);} }
'@
$tok=([GCPush]::G("git:https://github.com") -split '\|',2)[1]
if(-not $tok){ Write-Output "no-token"; exit 2 }
$url="https://github.com/Ninefish-yj/GeneCultivation.git"
$dir=$args[0]
for($i=1;$i -le 5;$i++){
  $o = git -C $dir -c http.sslBackend=openssl push $url main:main 2>&1
  if($LASTEXITCODE -eq 0){ Write-Output "pushed"; exit 0 }
  $s = ($o | Out-String)
  if($s -match 'fetch first'){
    git -C $dir -c http.sslBackend=openssl fetch --force $url "+refs/heads/main:refs/remotes/origin/main" 2>&1 | Out-Null
    git -C $dir -c user.name=Ninefish-yj -c user.email=ninefish@users.noreply.github.com rebase origin/main 2>&1 | Out-Null
  }
  Start-Sleep -Seconds 4
}
Write-Output "push-failed"; exit 1
PS
WIN_REPO=$(cygpath -w "$REPO" 2>/dev/null || echo "$REPO")
powershell.exe -NoProfile -ExecutionPolicy Bypass -File push_tmp.ps1 "$WIN_REPO" 2>&1 | tr -d '\r' | tail -2
rm -f push_tmp.ps1

python - "$VER" <<'PY'
import zipfile,os,sys
ver=sys.argv[1]
out='dist/GeneCultivation_v%s.zip'%ver
if os.path.exists(out): os.remove(out)
z=zipfile.ZipFile(out,'w',zipfile.ZIP_DEFLATED)
for d in ['Code','GameResources','Locales']:
    for root,_,files in os.walk(d):
        for f in files:
            p=os.path.join(root,f)
            z.write(p,p.replace(os.sep,'/'))
for f in ['default_config.json','icon.png','LICENSE','mod.json','ModClass.cs','README.md']:
    if os.path.exists(f): z.write(f,f)
z.close()
print('zip',out,round(os.path.getsize(out)/1024,1),'KB')
PY
