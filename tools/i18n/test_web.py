import requests

# 测试必应翻译
print("测试必应翻译...")
try:
    # 必应翻译的网页接口
    url = "https://api-edge.cognitive.microsofttranslator.com/translate"
    params = {
        'api-version': '3.0',
        'to': 'zh-Hans',
    }
    headers = {
        'Ocp-Apim-Subscription-Region': 'global',
        'Content-type': 'application/json',
    }
    body = [{
        'text': 'Hello World'
    }]
    # 这个可能需要key，先试试
    print("必应翻译需要API key，跳过")
except Exception as e:
    print(f"失败: {e}")

# 试试百度翻译网页版
print("\n测试百度翻译网页版...")
try:
    url = "https://fanyi.baidu.com/trans"
    data = {
        'from': 'en',
        'to': 'zh',
        'query': 'Hello World',
    }
    headers = {
        'User-Agent': 'Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36',
    }
    resp = requests.post(url, data=data, headers=headers, timeout=10)
    print(f"状态码: {resp.status_code}")
    print(f"返回: {resp.text[:200]}")
except Exception as e:
    print(f"失败: {e}")
