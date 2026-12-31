#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""
图鉴条目文案审计：解析 AbilityCodexData.*.cs 中每条 new AbilityCodexEntry(...)，
核对条目文案（Name / NameEn / Mechanism / Scene / CostText / Counter / Note / Appraisal）
是否缺失、占位或过短，英文名是否混入中文。
仅审计，不写回。

构造参数位置（字符串形参；StatusId 允许为 null 字面量，不计入引号串）：
  Id, Name, NameEn, Art, SecondaryArt, StatusId,
  Mechanism, Scene, CostText, Counter, Note, Appraisal, Quality, ChainId
"""
import os, re, glob, json

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
DATA_DIR = os.path.join(ROOT, "Code", "Realm", "AbilityCodex")

STR_POS = ["Id", "Name", "NameEn", "Art", "SecondaryArt", "StatusId",
           "Mechanism", "Scene", "CostText", "Counter", "Note",
           "Appraisal", "Quality", "ChainId"]
TEXT_POS = ["Name", "NameEn", "Mechanism", "Scene", "CostText", "Counter", "Note", "Appraisal"]
# 描述性字段长度下限（代价标签 CostText 允许短文案，不参与长度判定）。
MIN_LEN = {"Mechanism": 4, "Scene": 4, "Counter": 4, "Note": 4}
PLACEHOLDERS = ["TODO", "XXX", "xxx", "待补", "占位", "示例", "??"]

STR_RE = re.compile(r'"((?:[^"\\]|\\.)*)"')
CJK_RE = re.compile(r'[一-鿿]')


def split_entries(text):
    """按 new AbilityCodexEntry( 切出每条到匹配右括号。"""
    out = []
    idx = 0
    while True:
        i = text.find("new AbilityCodexEntry(", idx)
        if i < 0:
            break
        depth = 0
        j = i + len("new AbilityCodexEntry(") - 1
        start = j
        while j < len(text):
            if text[j] == '(':
                depth += 1
            elif text[j] == ')':
                depth -= 1
                if depth == 0:
                    break
            j += 1
        out.append(text[start:j])
        idx = j + 1
    return out


def parse_entry(entry):
    """返回 (字段字典, 问题列表)。StatusId 为 null 时引号串少一位，按位置回填。"""
    strs = STR_RE.findall(entry)
    issues = []
    if len(strs) == 14:
        data = dict(zip(STR_POS, strs))
    elif len(strs) == 13:
        # StatusId 位置为 null 字面量：前 5 个串不变，其后整体后移一位。
        data = dict(zip(STR_POS[:5], strs[:5]))
        data["StatusId"] = None
        data.update(zip(STR_POS[6:], strs[5:]))
    else:
        return None, [("?", f"字符串参数数={len(strs)}（期望 13 或 14）")]
    return data, issues


def main():
    files = sorted(glob.glob(os.path.join(DATA_DIR, "AbilityCodexData.*.cs")))
    total = 0
    problems = []
    for f in files:
        text = open(f, encoding="utf-8").read()
        for entry in split_entries(text):
            data, _ = parse_entry(entry)
            if data is None:
                for sid, msg in _:
                    problems.append((sid, msg))
                continue
            total += 1
            sid = data["Id"]
            for pos in TEXT_POS:
                val = data[pos].strip()
                if not val:
                    problems.append((sid, f"{pos} 为空"))
                    continue
                if any(tok in val for tok in PLACEHOLDERS):
                    problems.append((sid, f"{pos} 疑似占位: {val[:20]}"))
                if pos in MIN_LEN and len(val) < MIN_LEN[pos]:
                    problems.append((sid, f"{pos} 过短({len(val)}字): {val}"))
            if CJK_RE.search(data["NameEn"]):
                problems.append((sid, f"NameEn 含中文: {data['NameEn']}"))

    print(f"扫描条目总数: {total}")
    print(f"问题条目: {len(problems)}")
    for sid, msg in problems:
        print(f"  {sid:14s} {msg}")
    return 1 if problems else 0


if __name__ == "__main__":
    raise SystemExit(main())
