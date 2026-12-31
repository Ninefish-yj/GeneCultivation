#!/usr/bin/env python3
"""审计 PxTechniqueTable 技巧专属图元覆盖：名册 vs 表内 key/fx id。只读。"""
import re, glob, collections

ROOT = "/home/user/Doubao/chats/38440491378911746/mod_source/GeneCultivation-git"

# 名册 id
row_files = sorted(glob.glob(ROOT + "/Code/Realm/AbilityCodex/Technique/Fire/TechniqueRows*.cs")
                 + glob.glob(ROOT + "/Code/Realm/AbilityCodex/Technique/Water/TechniqueRows*.cs"))
roster = []
BLOCK = re.compile(r"new TechniqueRow\((.*?)\)\s*[,;]", re.S)
for f in row_files:
    for m in BLOCK.finditer(open(f, encoding="utf-8").read()):
        first = m.group(1).strip().split(",")[0].strip().strip('"')
        roster.append(first)
roster_set = set(roster)
print("roster techniques:", len(roster), "unique:", len(roster_set))

# 表内 key 与 fx
tbl = open(ROOT + "/Code/Combat/Fx/PixelFx/PxTechniqueTable.cs", encoding="utf-8").read()
KEY = re.compile(r'\{\s*"(tq_[^"]+)"\s*,\s*new\[\]\s*\{(.*?)\}\s*\}', re.S)
FX = re.compile(r'"(px-tech-[^"]+)"')
table = {}
for m in KEY.finditer(tbl):
    key = m.group(1)
    fxs = FX.findall(m.group(2))
    table[key] = fxs

print("table keys:", len(table))
missing = sorted(roster_set - set(table))
extra = sorted(set(table) - roster_set)
print("\nMISSING (roster 无专属图元):", len(missing))
for x in missing: print("  ", x)
print("\nEXTRA (表里有但名册无):", len(extra))
for x in extra: print("  ", x)

# fx 共享
fx_users = collections.defaultdict(list)
for k, fxs in table.items():
    for fx in fxs:
        fx_users[fx].append(k)
shared = {fx: users for fx, users in fx_users.items() if len(users) > 1}
print("\nfx 总数:", len(fx_users), " 被多技巧共用的 fx:", len(shared))
for fx, users in sorted(shared.items()):
    print(f"  {fx}  <- {users}")

# 单层 vs 多层
multi = {k: v for k, v in table.items() if len(v) > 1}
print("\n多层图层的技巧:", len(multi))
for k, v in multi.items(): print("  ", k, v)

# 命名一致性：suffix 应为 id 去掉 tq_
mismatch = []
for k, fxs in table.items():
    suffix = k[3:]  # 去 tq_
    for fx in fxs:
        if suffix not in fx:
            mismatch.append((k, fx))
print("\n命名不匹配(后缀不含 id 段):", len(mismatch))

# 复用度统计
deg = collections.Counter(len(v) for v in fx_users.values())
print("\nfx 按被引用次数分布:", dict(deg))
reused_tech = sum(len(v) for v in shared.values())
print("落在共用 fx 上的技巧数:", reused_tech)
print("独占 fx 的技巧数:", sum(len(v) for v in fx_users.values() if len(v) == 1))
three = {fx: u for fx, u in shared.items() if len(u) == 3}
print("三技巧共用 fx:", len(three))
for fx, u in three.items(): print("  ", fx, u)
