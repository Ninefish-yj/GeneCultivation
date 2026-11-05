# 本地化维护规则（重要）

本目录下的语言文件维护策略，**所有推送者（包括 AI 协作者）必须遵守**：

## 文件职责

| 文件 | 语言 | 维护策略 |
|---|---|---|
| `cz.json` | 简体中文 | **主语言，所有新功能/新文案必须最先加在这里** |
| `en.json` | English | **次主语言，新功能同步加英文翻译** |
| `tw.json` | 繁體中文 | 从 cz.json OpenCC 机器转换生成，不手动维护 |
| `ja.json` | 日本語 | 占位文件（当前=英文原文），不自动同步 |
| `ko.json` | 한국어 | 占位文件（当前=英文原文），不自动同步 |
| `es.json` | Español | 占位文件（当前=英文原文），不自动同步 |
| `ru.json` | Русский | 占位文件（当前=英文原文），不自动同步 |
| `de.json` | Deutsch | 占位文件（当前=英文原文），不自动同步 |
| `fr.json` | Français | 占位文件（当前=英文原文），不自动同步 |

## 硬规则

1. **新功能加文案时，只改 `cz.json` 和 `en.json`。**
2. **绝对不要手动改 `tw.json` / `ja.json` / `ko.json` / `es.json` / `ru.json` / `de.json` / `fr.json`。**
3. `tw.json` 由 `cz.json` 通过 OpenCC `s2twp` 批量转换生成，需要更新时由维护者手动跑脚本。
4. 其他语言（ja/ko/es/ru/de/fr）当前是英文占位，等以后有人工翻译再替换。
5. 除非作者（用户）单独说"更新某语言"，否则这些语言一律不随功能更新自动同步。

## 为什么这么规定

- 繁中只有一份机器翻译，人工维护成本高且容易漏；
- 作者精力优先放在简中（主用户群）和英文（Steam 国际版）；
- 繁中玩家能看懂简中，机器转换版够用，不值得每条功能都手动同步。

## 重新生成 tw.json 的命令

```bash
cd <mod root>
python3 -c "
import json
from opencc import OpenCC
cc = OpenCC('s2twp')
with open('Locales/cz.json','r',encoding='utf-8') as f: d=json.load(f)
tw={k:cc.convert(v) if isinstance(v,str) else v for k,v in d.items()}
with open('Locales/tw.json','w',encoding='utf-8') as f: json.dump(tw,f,ensure_ascii=False,indent=2)
print('tw.json regenerated:', len(tw), 'keys')
"
```
