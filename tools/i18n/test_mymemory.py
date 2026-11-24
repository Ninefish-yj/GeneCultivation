from deep_translator import MyMemoryTranslator

print("测试 MyMemory 翻译...")
try:
    t = MyMemoryTranslator(source='en-GB', target='zh-CN')
    result = t.translate('Hello World')
    print(f'测试: Hello World -> {result}')
except Exception as e:
    print(f'失败: {e}')
