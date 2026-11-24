from deep_translator import LibreTranslator

print("测试 LibreTranslate 翻译...")
try:
    t = LibreTranslator(source='en', target='zh')
    result = t.translate('Hello World')
    print(f'测试: Hello World -> {result}')
except Exception as e:
    print(f'失败: {e}')
