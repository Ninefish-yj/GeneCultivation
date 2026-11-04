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
