#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""
Google 翻译批量翻译脚本（googletrans 版）
用法：
1. 安装依赖：pip install googletrans==4.0.0-rc1
2. 运行：python google_translate.py
注意：免费无限制，但偶尔会被限流，失败了重试几次就行
"""

import json
import os
import time

from googletrans import Translator

# ============ 配置 ============
TARGET_LANGS = {
    "ja": "ja",
    "ko": "ko",
    "de": "de",
    "fr": "fr",
    "es": "es",
    "ru": "ru",
}
SLEEP_BETWEEN = 0.5  # 每批间隔秒数，避免被限流
BATCH_SIZE = 20  # 每次批量翻译的条数
# ==============================

LOCALE_DIR = os.path.dirname(os.path.abspath(__file__))


def main():
    translator = Translator()

    # 读取英文文件
    en_path = os.path.join(LOCALE_DIR, "en.json")
    with open(en_path, "r", encoding="utf-8") as f:
        en = json.load(f)

    total_translated = 0

    for lang_code, google_lang in TARGET_LANGS.items():
        lang_path = os.path.join(LOCALE_DIR, f"{lang_code}.json")
        with open(lang_path, "r", encoding="utf-8") as f:
            lang = json.load(f)

        # 找出未翻译的 key（lang 里等于 en 的）
        untranslated = []
        for k, v in en.items():
            if isinstance(v, str) and v and lang.get(k) == v:
                # 跳过纯符号/格式串
                if v.startswith("{") or v.startswith("%") or v in ("中/EN", "EP"):
                    continue
                untranslated.append((k, v))

        if not untranslated:
            print(f"{lang_code}: 没有未翻译的内容")
            continue

        print(f"{lang_code}: 发现 {len(untranslated)} 个未翻译的 key，开始批量翻译...")

        # 分批翻译
        translated_count = 0
        for i in range(0, len(untranslated), BATCH_SIZE):
            batch = untranslated[i:i + BATCH_SIZE]
            texts = [t[1] for t in batch]

            try:
                results = translator.translate(texts, dest=google_lang)
                # googletrans 批量返回的是列表
                if not isinstance(results, list):
                    results = [results]

                for (k, v), translated in zip(batch, results):
                    lang[k] = translated.text
                    translated_count += 1

                print(f"  进度: {min(i + BATCH_SIZE, len(untranslated))}/{len(untranslated)}")
                time.sleep(SLEEP_BETWEEN)

            except Exception as e:
                print(f"  ✗ 批次失败，跳过: {e}")
                time.sleep(2)  # 失败了多等一会

        # 写回文件
        with open(lang_path, "w", encoding="utf-8") as f:
            json.dump(lang, f, ensure_ascii=False, indent=2)

        print(f"{lang_code}: 完成，翻译了 {translated_count} 个 key")
        total_translated += translated_count

    print(f"\n=== 全部完成！总共翻译了 {total_translated} 条 ===")
    print("注意：这是机器翻译的初稿，建议后续人工精修游戏术语。")


if __name__ == "__main__":
    main()
