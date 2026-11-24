from deep_translator import MyMemoryTranslator

languages = {
    "ja": "ja-JP",
    "ko": "ko-KR",
    "de": "de-DE",
    "fr": "fr-FR",
    "es": "es-ES",
    "ru": "ru-RU",
}

text = "Hello World"
for lang_code, lang_name in languages.items():
    try:
        t = MyMemoryTranslator(source='en-GB', target=lang_name)
        result = t.translate(text)
        print(f"{lang_code}: {text} -> {result}")
    except Exception as e:
        print(f"{lang_code}: 失败 - {e}")
