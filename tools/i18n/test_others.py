from deep_translator import single_translation

print("=== 测试 Papago 翻译 ===")
try:
    # Papago 是 Naver 出的
    from deep_translator import PapagoTranslator
    print("Papago 类存在，试试...")
except Exception as e:
    print(f"Papago 类不存在: {e}")

print("\n=== 测试 Yandex 翻译 ===")
try:
    from deep_translator import YandexTranslator
    print("Yandex 类存在，试试...")
except Exception as e:
    print(f"Yandex 类不存在: {e}")

print("\n=== 看看 deep-translator 都支持什么 ===")
import deep_translator
print(dir(deep_translator))
