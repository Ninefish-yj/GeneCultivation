# -*- coding: utf-8 -*-
"""对账已注册特质/状态图标资源是否真实落盘。
- 特质：TraitManager.Register*(常量/字面量) → GameResources/trait/<id>.png
- 状态：DSStatusAsset/Registry 中模组自有前缀(trait/、ui/ability_icons/)的 path_icon 落盘；
  otherAssets/、ui/Icons/ 为原版路径，跳过核对。
只读审计，不写回。
"""
import re, pathlib

ROOT = pathlib.Path(__file__).resolve().parents[2]
TR = ROOT / "Code/Traits/TraitManager.cs"
REG = ROOT / "Code/Core/DSStatusAsset.cs"
REG2 = ROOT / "Code/Core/DSStatusRegistry.cs"

issues = []

# --- 1. 特质 ---
text = TR.read_text(encoding="utf-8")
# 剥离 // 注释，避免把注释掉的旧注册计入
text = "\n".join(line.split("//", 1)[0] for line in text.splitlines())
const = dict(re.findall(r"const string\s+(\w+)\s*=\s*\"([^\"]+)\"", text))
# RegisterXxx(ARG, ...) 首参
for m in re.finditer(r"Register(?:Realm|Status|Awakening|Sect)Trait\(\s*([A-Za-z_][A-Za-z0-9_]*)", text):
    arg = m.group(1)
    if arg == "string":
        continue  # 方法签名行，非调用
    tid = const.get(arg, arg) if re.match(r"^[A-Za-z_]", arg) else arg.strip('"')
    if tid.startswith("\""):
        tid = tid.strip('"')
    png = ROOT / "GameResources/trait" / f"{tid}.png"
    if not png.exists():
        issues.append(("trait", tid, f"缺图标 trait/{tid}.png"))

# --- 2. 状态 path_icon（模组自有前缀）---
for f in (REG, REG2):
    t = f.read_text(encoding="utf-8")
    for m in re.finditer(r"\"((?:trait|ui/ability_icons)/[A-Za-z0-9_/]+)\"", t):
        rel = m.group(1)
        png = ROOT / "GameResources" / (rel + ".png")
        if not png.exists():
            issues.append(("status", rel, f"缺图标 {rel}.png"))

print(f"特质/状态图标对账完成，问题 {len(issues)} 条:")
for kind, tid, msg in issues:
    print(f"  [{kind}] {tid}: {msg}")

# 非零退出码供打包/发布门禁判断
raise SystemExit(1 if issues else 0)
