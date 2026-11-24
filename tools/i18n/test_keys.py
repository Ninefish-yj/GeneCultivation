print("=== 测试 Papago 翻译 ===")
try:
    from deep_translator import PapagoTranslator
    # Papago 需要 client_id 和 client_secret
    print("Papago 需要 client_id 和 client_secret")
except Exception as e:
    print(f"失败: {e}")

print("\n=== 测试 Yandex 翻译 ===")
try:
    from deep_translator import YandexTranslator
    # Yandex 需要 api_key
    print("Yandex 需要 api_key")
except Exception as e:
    print(f"失败: {e}")

print("\n=== 测试 Baidu 翻译 ===")
try:
    from deep_translator import BaiduTranslator
    print("Baidu 需要 app_id 和 app_key")
except Exception as e:
    print(f"失败: {e}")

print("\n=== 测试 Microsoft 翻译 ===")
try:
    from deep_translator import MicrosoftTranslator
    print("Microsoft 需要 api_key")
except Exception as e:
    print(f"失败: {e}")
