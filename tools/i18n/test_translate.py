from deep_translator import GoogleTranslator
t = GoogleTranslator(source='en', target='zh-CN')
result = t.translate('Hello World')
print(f'测试: Hello World -> {result}')
