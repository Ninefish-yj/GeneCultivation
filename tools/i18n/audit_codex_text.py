#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""
超能条目文案审计：解析 AbilityCodexData.*.cs 中每条 new AbilityCodexEntry(...)，
核对 5 段文案（Mechanism/Scene/CostText/Counter/Note）+ 中英文名是否缺失/占位。
仅审计，不写回。
"""
import os, re, glob, json

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
DATA_DIR = os.path.join(ROOT, "Code", "Realm", "AbilityCodex")

# 构造内字符串参数位置（按出现顺序）
STR_POS = ["Id", "Name", "NameEn", "Art", "SecondaryArt", "StatusId",
           "Mechanism", "Scene", "CostText", "Counter", "Note"]
TEXT_POS = ["Name", "NameEn", "Mechanism", "Scene", "CostText", "Counter", "Note"]

STR_RE = re.compile(r'"((?:[^"\\]|\\.)*)"')

def split_entries(text):
    """按 new AbilityCodexEntry( 切出每条到匹配右括号。"""
    out = []
    idx = 0
    while True:
        i = text.find("new AbilityCodexEntry(", idx)
        if i < 0: break
        depth = 0; j = i + len("new AbilityCodexEntry(") - 1
        start = j
        while j < len(text):
            if text[j] == '(': depth += 1
            elif text[j] == ')':
                depth -= 1
                if depth == 0: break
            j += 1
        out.append(text[start:j])
        idx = j + 1
    return out

def main():
    files = sorted(glob.glob(os.path.join(DATA_DIR, "AbilityCodexData.*.cs")))
    total = 0
    problems = []
    for f in files:
        text = open(f, encoding="utf-8").read()
        for entry in split_entries(text):
            strs = STR_RE.findall(entry)
            total += 1
            sid = strs[0] if strs else "?"
            if len(strs) != len(STR_POS):
                problems.append((sid, f"字符串参数数={len(strs)}（期望 {len(STR_POS)}）"))
                continue
            for pos in TEXT_POS:
                val = strs[STR_POS.index(pos)].strip()
                if not val:
                    problems.append((sid, f"{pos} 为空"))
                elif any(tok in val for tok in ["TODO", "XXX", "xxx", "待补", "占位", "示例", "??"]):
                    problems.append((sid, f"{pos} 疑似占位: {val[:20]}"))
            # NameEn 应为拉丁字母（非中文）
            en = strs[2]
            if en and re.search(r'[一-鿿]', en):
                problems.append((sid, f"NameEn 含中文: {en}"))
            # 文案段过短（<4 字）
            for pos in ["Mechanism", "Scene", "CostText", "Counter", "Note"]:
                val = strs[STR_POS.index(pos)].strip()
                if val and len(val) < 4:
                    problems.append((sid, f"{pos} 过短({len(val)}字): {val}"))

    print(f"扫描条目总数: {total}")
    print(f"问题条目: {len(problems)}")
    for sid, msg in problems:
        print(f"  {sid:14s} {msg}")

if __name__ == "__main__":
    main()
