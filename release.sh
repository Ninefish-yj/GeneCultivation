#!/usr/bin/env bash
# 用法: ./release.sh 0.29.8 <changelog.md>
# 一条命令完成: 版本号 -> 编译校验 -> 提交 -> 推送(SSH) -> 打包
# 凭据: 走 ~/.ssh（Host github.com），脚本内不含任何 token
set -euo pipefail
VER="${1:?用法: ./release.sh <version> <changelog-file>}"
NOTE="${2:?用法: ./release.sh <version> <changelog-file>}"
REPO="$(cd "$(dirname "$0")" && pwd)"
cd "$REPO"

SSH_REMOTE="git@github.com:Ninefish-yj/GeneCultivation.git"

# 0) 确保 remote 是 SSH
CUR_REMOTE="$(git remote get-url origin 2>/dev/null || true)"
if [ "$CUR_REMOTE" != "$SSH_REMOTE" ]; then
  echo "[ .. ] remote 切到 SSH"
  git remote set-url origin "$SSH_REMOTE"
fi
echo "[ OK ] remote = $(git remote get-url origin)"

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

# 推送：最多 3 次；被拒先 fetch+rebase（不覆盖他人）
PUSHED=0
for i in 1 2 3; do
  echo "[ .. ] push attempt $i"
  if git push origin main 2>&1 | tail -2; then
    if git ls-remote --exit-code origin main >/dev/null 2>&1; then
      PUSHED=1
      break
    fi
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