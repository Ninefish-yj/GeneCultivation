#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""
本地化 key 审计：提取 Code/ 下 UILocalization.Get/Format 引用的字面量 key，
与 Locales/cz.json（主）、en.json（次）比对，输出缺失 / 未翻译 / 模板前缀。
仅审计，不写回。
"""
import json, os, re, sys, glob

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
CODE_DIR = os.path.join(ROOT, "Code")
LOC_DIR = os.path.join(ROOT, "Locales")

# 匹配 Get("key") / Format("key", ...) / Get($"key{var}")
LIT_RE = re.compile(r'(?:UILocalization\.)?(?:Get|Format)\(\s*@?"([^"{]+)"')
TPL_RE = re.compile(r'(?:UILocalization\.)?(?:Get|Format)\(\s*\$"([^"]+)"')

def load(name):
    with open(os.path.join(LOC_DIR, name), encoding="utf-8") as f:
        return json.load(f)

def main():
    cz = load("cz.json"); en = load("en.json")
    code_keys, tpl_prefix = set(), set()
    for path in glob.glob(os.path.join(CODE_DIR, "**", "*.cs"), recursive=True):
        with open(path, encoding="utf-8") as f:
            text = f.read()
        for m in LIT_RE.finditer(text):
            code_keys.add(m.group(1))
        for m in TPL_RE.finditer(text):
            # 取模板静态前缀（到第一个 { 为止）
            tpl_prefix.add(m.group(1).split("{")[0])

    cz_keys, en_keys = set(cz), set(en)

    miss_cz = sorted(k for k in code_keys if k not in cz_keys)
    miss_en = sorted(k for k in code_keys if k not in en_keys)
    # en 有但 cz 缺（漏翻主语言）
    cz_missing_but_en = sorted(cz_keys - en_keys)  # 反向参考
    en_missing_but_cz = sorted(en_keys - cz_keys)

    print(f"代码字面量 key 数: {len(code_keys)}")
    print(f"cz.json: {len(cz_keys)}  en.json: {len(en_keys)}")
    print(f"\n=== 代码引用但 cz 缺失 ({len(miss_cz)}) ===")
    for k in miss_cz: print("  [cz] " + k)
    print(f"\n=== 代码引用但 en 缺失 ({len(miss_en)}) ===")
    for k in miss_en: print("  [en] " + k)
    print(f"\n=== en 有 / cz 缺 ({len(en_missing_but_cz)}) ===")
    for k in en_missing_but_cz[:80]: print("  [cz缺] " + k)
    print(f"\n=== cz 有 / en 缺 ({len(cz_missing_but_en)}) ===")
    for k in cz_missing_but_en[:80]: print("  [en缺] " + k)
    print(f"\n=== 插值模板前缀（需按族核对） ===")
    for k in sorted(tpl_prefix): print("  [tpl] " + k)

if __name__ == "__main__":
    main()
