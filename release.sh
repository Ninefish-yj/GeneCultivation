#!/usr/bin/env bash
# 用法:
#   ./release.sh patch|minor|major [changelog.md]   # 自动按语义化版本递增
#   ./release.sh 0.31.2 [changelog.md]              # 指定版本
# 一条命令完成: 版本号 -> 编译校验 -> 提交 -> 推送(SSH) -> 打包
# 凭据: 走 ~/.ssh（Host github.com），脚本内不含任何 token
set -euo pipefail
ARG="${1:?用法: ./release.sh patch|minor|major|<version> [changelog-file]}"
NOTE="${2:-}"
REPO="$(cd "$(dirname "$0")" && pwd)"
cd "$REPO"

SSH_REMOTE="git@github.com:Ninefish-yj/GeneCultivation.git"

# 解析 dotnet 可执行文件：优先 PATH，其次本地 dotnet8 / dotnet6
if command -v dotnet >/dev/null 2>&1; then
  DOTNET="$(command -v dotnet)"
elif [ -x "$HOME/dotnet8/dotnet" ]; then
  DOTNET="$HOME/dotnet8/dotnet"
elif [ -x "$HOME/dotnet/dotnet" ]; then
  DOTNET="$HOME/dotnet/dotnet"
else
  DOTNET=dotnet
fi

CUR_REMOTE="$(git remote get-url origin 2>/dev/null || true)"
HAS_SSH_KEY=""; [ -f "$HOME/.ssh/id_rsa" ] || [ -f "$HOME/.ssh/id_ed25519" ] && HAS_SSH_KEY=1
if [ -n "$HAS_SSH_KEY" ] && [ "$CUR_REMOTE" != "$SSH_REMOTE" ]; then
  echo "[ .. ] 检测到 SSH 私钥，remote 切到 SSH"
  git remote set-url origin "$SSH_REMOTE"
elif [ -z "$HAS_SSH_KEY" ]; then
  echo "[ .. ] 无 SSH 私钥，保留当前 remote: $CUR_REMOTE"
fi
echo "[ OK ] remote = $(git remote get-url origin)"

# 计算版本号：patch / minor / major / 显式版本
VER="$(python - "$ARG" <<'PY'
import io,json,re,sys
arg=sys.argv[1].strip()
cur=json.load(io.open('mod.json',encoding='utf-8'))['version']
m=re.match(r'^(\d+)\.(\d+)\.(\d+)$',cur)
if not m: raise SystemExit('bad current version: '+cur)
maj,mi,pa=map(int,m.groups())
if arg=='patch':
    pa+=1
elif arg=='minor':
    mi+=1; pa=0
elif arg=='major':
    maj+=1; mi=0; pa=0
elif re.match(r'^\d+\.\d+\.\d+$',arg):
    maj,mi,pa=map(int,arg.split('.'))
else:
    raise SystemExit('arg must be patch|minor|major|x.y.z')
print('%d.%d.%d'%(maj,mi,pa))
PY
)"
echo "[ .. ] version: $(python -c "import json,io;print(json.load(io.open('mod.json',encoding='utf-8'))['version'])") -> $VER"

python - "$VER" "$NOTE" <<'PY'
import io,re,sys,os
ver,note=sys.argv[1],sys.argv[2]
if note and os.path.exists(note):
    entry=io.open(note,encoding='utf-8').read().strip()+"\n\n"
else:
    entry="### v%s\n\n- 版本 %s\n\n"%(ver,ver)
r='README.md'; s=io.open(r,encoding='utf-8').read()
m=re.search(r'^### v(\d+\.\d+\.\d+).*$', s, re.M)
if m: s=s[:m.start()]+entry+s[m.start():]
else: s=entry+s
s=re.sub(r'- 当前版本：\*\*v[\d.]+\*\*', '- 当前版本：**v%s**'%ver, s, count=1)
io.open(r,'w',encoding='utf-8',newline='\n').write(s)
m2='mod.json'; t=io.open(m2,encoding='utf-8').read()
t=re.sub(r'"version":\s*"[\d.]+"','"version": "%s"'%ver,t,count=1)
io.open(m2,'w',encoding='utf-8',newline='\n').write(t)
# CodeWiki 与 mod.json 同步，避免文档版本再次漂移
p3='CodeWiki/README.md'
if os.path.exists(p3):
    s3=io.open(p3,encoding='utf-8').read()
    s3=re.sub(r'对应版本 \*\*v[\d.]+\*\*','对应版本 **v%s**'%ver,s3,count=1)
    s3=re.sub(r'\| 当前版本 \| `[\d.]+`','| 当前版本 | `%s`'%ver,s3,count=1)
    io.open(p3,'w',encoding='utf-8',newline='\n').write(s3)
print('version',ver)
PY

if [ "${SKIP_BUILD:-1}" = "0" ]; then
  "$DOTNET" build GeneCultivation.csproj -c Debug -p:UseSharedCompilation=false 2>&1 | tr -d '\r' | grep -E "error CS|个错误" | tail -3 || true
  if "$DOTNET" build GeneCultivation.csproj -c Debug -p:UseSharedCompilation=false 2>&1 | tr -d '\r' | grep -qE "[1-9][0-9]* 个错误"; then echo BUILD_FAILED; exit 1; fi
fi

git add -A
git -c user.name=Ninefish-yj -c user.email=ninefish@users.noreply.github.com commit -q -m "v$VER" || true

PUSHED=0
for i in 1 2 3; do
  echo "[ .. ] push attempt $i"
  if git push origin main 2>&1 | tail -2; then
    PUSHED=1
    break
  fi
  git fetch origin >/dev/null 2>&1 || true
  AHEAD_REMOTE=$(git rev-list --count main..origin/main 2>/dev/null || echo 0)
  if [ "${AHEAD_REMOTE:-0}" -gt 0 ]; then
    echo "[ .. ] 远端前进，rebase"
    if ! git -c user.name=Ninefish-yj -c user.email=ninefish@users.noreply.github.com rebase origin/main; then
      git rebase --abort >/dev/null 2>&1 || true
      echo "[FAIL] rebase 冲突，请手动解决后重跑"
      exit 1
    fi
  else
    sleep 5
  fi
done

if [ "${PUSHED:-0}" != "1" ]; then
  echo "[FAIL] push 失败（3 次），检查 SSH 钥匙或网络"
  exit 1
fi
echo "[ OK ] pushed $(git rev-parse --short HEAD)"

python - "$VER" <<'PY'
import zipfile,os,sys,glob
ver=sys.argv[1]
os.makedirs('dist',exist_ok=True)
out='dist/GeneCultivation_v%s.zip'%ver
if os.path.exists(out): os.remove(out)
z=zipfile.ZipFile(out,'w',zipfile.ZIP_DEFLATED)
n=0
# 目录整体入包，但跳过任何开发残留（__pycache__/pyc/隐藏文件/备份）
for d in ['Code','GameResources']:
    for root,dirs,files in os.walk(d):
        dirs[:] = [x for x in dirs if x not in ('__pycache__','bin','obj','.git','.vs')]
        for f in files:
            if f.startswith('.') or f.endswith(('.pyc','.pyo','.bak','.orig','.tmp','.psd','.xcf')): continue
            p=os.path.join(root,f); z.write(p,p.replace(os.sep,'/')); n+=1
# 语言文件只收 json：Locales 下的脚本/CSV/报告属开发物料，禁止入包
for p in sorted(glob.glob('Locales'+os.sep+'*.json')):
    z.write(p,p.replace(os.sep,'/')); n+=1
for f in ['default_config.json','icon.png','LICENSE','mod.json','ModClass.cs','README.md']:
    if os.path.exists(f): z.write(f,f); n+=1
z.close()
print('zip',out,round(os.path.getsize(out)/1024,1),'KB','files',n)
PY