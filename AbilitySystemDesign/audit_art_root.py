#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""统计实码 396 条 art/subArt 对 ART_GENE 词根表的覆盖率，列未命中清单。"""
import os, re, glob, collections, sys

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
CODE = os.path.join(ROOT, "Code", "Realm", "AbilityCodex")

ART_GENE = [
    (['Fire','Flame','Ember','Blaze','Pyre','Cinder','Magma'],'fire'),
    (['Water','Tide','Wave','Dew','Rain','Spout'],'water'),
    (['Ice','Frost','Snow','Glacier'],'frost'),
    (['Storm','Lightning','Thunder','Bolt','Zap'],'thunder'),
    (['Wind','Cyclone','Gale'],'wind'),
    (['Rock','Earth','Stone','Quake','Spike'],'earth'),
    (['Poison','Venom','Toxin','Blight'],'poison'),
    (['Bloom','Thorn','Vine','Leaf','Wood','Mycelium'],'wood'),
    (['Sand','Dune','Quicksand','Grit'],'sand'),
    (['Crystal','Prism','Shard','Gem','Lattice'],'crystal'),
    (['Illusion','Mirage','Phantom','Delusion'],'illusion'),
    (['Sound','Resonance','Chord','Shriek','Buzz'],'sound'),
    (['Light','Holy','Radiance','Dawn'],'light'),
    (['Shadow','Dark','Night','Ghost','Soul'],'shadow'),
    (['Metal','Steel','Iron','Blade','Edge','Gear'],'metal'),
    (['Blood','Crimson'],'blood'),
    (['Bone','Death','Grave','Corpse','Skull'],'death'),
    (['Star','Cosmic','Gravity','Portal','Rift','Void','Abyss'],'spacetime'),
    (['Seal','Rune','Mandal'],'myth'),
    (['Tree','World','Seed','Flower'],'nature'),
]

def split_args(s):
    args, cur, depth, in_str, esc = [], [], 0, False, False
    for ch in s:
        if in_str:
            cur.append(ch)
            if esc: esc = False
            elif ch == "\\": esc = True
            elif ch == '"': in_str = False
            continue
        if ch == '"': in_str = True; cur.append(ch)
        elif ch in "([": depth += 1; cur.append(ch)
        elif ch in ")]": depth -= 1; cur.append(ch)
        elif ch == "," and depth == 0: args.append("".join(cur).strip()); cur = []
        else: cur.append(ch)
    if cur: args.append("".join(cur).strip())
    return args

def extract(text, ctor):
    out, key, i = [], ctor + "(", 0
    while True:
        i = text.find(key, i)
        if i < 0: break
        start, depth, j = i + len(key), 1, i + len(key)
        while j < len(text) and depth > 0:
            if text[j] == "(": depth += 1
            elif text[j] == ")": depth -= 1
            j += 1
        out.append(text[start:j-1]); i = j
    return out

def match(art):
    for keys, r in ART_GENE:
        if any(k in art for k in keys): return r
    return None

def main():
    arts = collections.Counter(); miss = collections.Counter(); total = 0
    for p in sorted(glob.glob(CODE + "/AbilityCodexData.*.cs")):
        txt = open(p, encoding="utf-8").read()
        for body in extract(txt, "new AbilityCodexEntry"):
            a = split_args(body)
            if len(a) < 23: continue
            total += 1
            for art in (a[9].strip('"'), a[10].strip('"')):
                arts[art] += 1
                if not match(art): miss[art] += 1
    print(f"条目 {total}  去重图元词 {len(arts)}  未命中词 {len(miss)}", file=sys.stderr)
    for k, v in miss.most_common(): print(f"  {v:3d}  {k}", file=sys.stderr)

if __name__ == "__main__":
    main()
