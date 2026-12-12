#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""
把 SkillData 中招式形态 Field 占位措辞「领域」改为「场域」，与领域展开(Domain)区分。

严格边界：
- 仅改 CodexSkillSet 的 ComboDesc(a11) 与 MechanismRead(a12) 两个参数；
- Stage 名称/描述、Passive 招式名、Entry Data 世界观文案一律不动；
- 招式具名（死亡领域/绝对领域/领域展开/静止领域/凝滞领域/领域为王）保留原名。

用法：
  python3 migrate_field_rename.py          # dry-run 预览
  python3 migrate_field_rename.py --apply # 落盘
"""
import glob
import os
import sys

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
CODE = os.path.join(ROOT, "Code", "Realm", "AbilityCodex")
APPLY = "--apply" in sys.argv


def find_block(text, start):
    """定位 `new CodexSkillSet(...)`。返回 (body_start, close_idx, body)；close_idx 为收尾 ')' 索引。"""
    key = "new CodexSkillSet("
    k = text.find(key, start)
    if k < 0:
        return None
    paren = k + len(key) - 1
    depth, in_str, esc, j = 1, False, False, paren + 1
    while j < len(text) and depth > 0:
        ch = text[j]
        if in_str:
            if esc:
                esc = False
            elif ch == "\\":
                esc = True
            elif ch == '"':
                in_str = False
        else:
            if ch == '"':
                in_str = True
            elif ch == "(":
                depth += 1
            elif ch == ")":
                depth -= 1
        j += 1
    close_idx = j - 1  # 收尾 ')' 索引
    return paren + 1, close_idx, text[paren + 1:close_idx]


def split_args(s):
    args, cur, depth, in_str, esc = [], [], 0, False, False
    for ch in s:
        if in_str:
            cur.append(ch)
            if esc:
                esc = False
            elif ch == "\\":
                esc = True
            elif ch == '"':
                in_str = False
            continue
        if ch == '"':
            in_str = True
            cur.append(ch)
        elif ch in "([":
            depth += 1
            cur.append(ch)
        elif ch in ")]":
            depth -= 1
            cur.append(ch)
        elif ch == "," and depth == 0:
            args.append("".join(cur).strip())
            cur = []
        else:
            cur.append(ch)
    if cur:
        args.append("".join(cur).strip())
    return args


def decode(tok):
    tok = tok.strip()
    if len(tok) >= 2 and tok[0] == '"' and tok[-1] == '"':
        return tok[1:-1].replace('\\"', '"').replace("\\\\", "\\")
    return tok


def encode(s):
    return '"' + s.replace("\\", "\\\\").replace('"', '\\"') + '"'


def process_file(path):
    text = open(path, encoding="utf-8").read()
    out, pos, changed = [], 0, 0
    while True:
        blk = find_block(text, pos)
        if blk is None:
            out.append(text[pos:])
            break
        bs, close_idx, body = blk
        out.append(text[pos:bs])
        a = split_args(body)
        if len(a) > 12:
            for idx in (11, 12):
                if "领域" in a[idx]:
                    old = a[idx]
                    new = encode(decode(a[idx]).replace("领域", "场域"))
                    if new != old:
                        body = body.replace(old, new, 1)
                        changed += 1
        out.append(body)
        out.append(text[close_idx:close_idx + 1])  # 收尾 ')'
        pos = close_idx + 1
    new_text = "".join(out)
    if APPLY and new_text != text:
        open(path, "w", encoding="utf-8").write(new_text)
    return changed


def main():
    total = 0
    for path in sorted(glob.glob(CODE + "/AbilityCodexSkillData.*.cs")):
        n = process_file(path)
        if n:
            print(f"{os.path.basename(path)}: {n} 处")
        total += n
    print(f"合计改动参数位: {total}（{'已落盘' if APPLY else 'dry-run，未写文件'}）")


if __name__ == "__main__":
    main()
