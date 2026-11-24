import deep_translator

print("=== deep-translator 支持的翻译服务 ===")
for name in dir(deep_translator):
    if not name.startswith('_'):
        print(f"  - {name}")
