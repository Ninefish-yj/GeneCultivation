# -*- coding: utf-8 -*-
"""审计 ElementDef.cs 内联基因文案：NameZh/NameEn/DescZh/DescEn 空值、英文名混入中文。
只读审计，不写回。UnlockHint 仅在 UnlockType 非 None 时要求非空。
"""
import re, sys, pathlib

ROOT = pathlib.Path(__file__).resolve().parents[2]
SRC = ROOT / "Code/Realm/ElementDef.cs"
text = SRC.read_text(encoding="utf-8")

blocks = re.findall(r"new ElementInfo\s*\{(.*?)\}", text, re.S)
cjk = re.compile(r"[一-鿿]")

def field(block, key):
    m = re.search(key + r"\s*=\s*\"(.*?)\"", block, re.S)
    return m.group(1).strip() if m else None

issues = []
for i, b in enumerate(blocks, 1):
    gid = field(b, "Id")
    if not gid:
        continue  # 非 ElementInfo 块（类内方法体误匹配）
    zh = field(b, "NameZh")
    en = field(b, "NameEn")
    dz = field(b, "DescZh")
    de = field(b, "DescEn")
    utype = re.search(r"UnlockType\s*=\s*GeneUnlockType\.(\w+)", b)
    utype = utype.group(1) if utype else ""
    if not zh: issues.append((i, gid, "NameZh 为空"))
    if not en: issues.append((i, gid, "NameEn 为空"))
    if not dz: issues.append((i, gid, "DescZh 为空"))
    if not de: issues.append((i, gid, "DescEn 为空"))
    if en and cjk.search(en): issues.append((i, gid, f"NameEn 含中文: {en}"))
    if de and cjk.search(de): issues.append((i, gid, f"DescEn 含中文: {de}"))
    if utype != "None":
        hz = field(b, "UnlockHintZh"); he = field(b, "UnlockHintEn")
        if not hz: issues.append((i, gid, "UnlockType 非 None 但 UnlockHintZh 为空"))
        if not he: issues.append((i, gid, "UnlockType 非 None 但 UnlockHintEn 为空"))

print(f"基因条目总数: {sum(1 for b in blocks if field(b, 'Id'))}")
if issues:
    print(f"问题 {len(issues)} 条:")
    for i, gid, msg in issues:
        print(f"  [{i}] {gid}: {msg}")
else:
    print("无空值/中文混入问题。")
sys.exit(1 if issues else 0)
