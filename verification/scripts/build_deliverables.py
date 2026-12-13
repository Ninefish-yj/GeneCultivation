#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""由逐条结果生成 mae 总表 CSV 与 18 个类别的内联预览页。

输入:
  /home/user/pxwork/mae/rows_full/*.row   id, cat, bg, avg, median, p90, max, status
  /home/user/pxwork/mae/ids_name.txt      id<TAB>中文名<TAB>尺寸<TAB>时长
  /home/user/pxwork/mae/gifs/<id>.gif     我方渲染的 2x GIF
  /home/user/pxwork/mae/verdicts.json     可选：{id: {"verdict": "...", "basis": "..."}} 覆盖自动判定
输出:
  /home/user/pxwork/mae/out/mae_table.csv
  /home/user/pxwork/mae/out/<class>.html
"""
import os, csv, json, base64, glob, html

W = '/home/user/pxwork/mae'
OUT = os.path.join(W, 'out')
os.makedirs(OUT, exist_ok=True)

CAT_CN = {
    'arcane': '奥术', 'critters': '生物', 'explosions': '爆炸', 'fire': '火焰',
    'holy': '圣光', 'ice': '冰霜', 'impacts': '打击', 'lightning': '雷电',
    'melee': '近战', 'moves': '招式', 'nature': '自然', 'pickups': '拾取',
    'projectiles': '投射物', 'scifi': '科幻', 'shadow': '暗影', 'spawn': '召唤',
    'status': '状态', 'transitions': '转场', 'ui': '界面', 'water': '水流', 'weather': '天象',
}

def load_rows():
    rows = []
    for p in sorted(glob.glob(os.path.join(W, 'rows_full', '*.row'))):
        parts = open(p, encoding='utf-8').read().rstrip('\n').split('\t')
        while len(parts) < 8:
            parts.append('')
        rows.append(dict(zip(['id', 'cat', 'bg', 'avg', 'median', 'p90', 'max', 'status'], parts[:8])))
    return rows

def load_names():
    names = {}
    for line in open(os.path.join(W, 'ids_name.txt'), encoding='utf-8'):
        p = line.rstrip('\n').split('\t')
        if len(p) >= 4:
            names[p[0]] = (p[1], p[2], p[3])
    return names

def verdict_of(r, overrides):
    if r['id'] in overrides:
        return overrides[r['id']].get('verdict', ''), overrides[r['id']].get('basis', '')
    if r['status'] != 'ok' or not r['avg']:
        return '回炉', '渲染失败：' + (r['status'] or '无结果')
    a = float(r['avg'])
    if a > 10:
        return '回炉', f'avg={a:.2f} 超出 10，需返工后重算'
    if a <= 5:
        return '直接通过', f'avg={a:.2f} ≤ 5，逐帧差落在噪声级（median={r["median"]}、p90={r["p90"]}、max={r["max"]}）'
    return '需定性', f'avg={a:.2f} 落在 5–10，待看图定性'

def main():
    rows = load_rows()
    names = load_names()
    overrides = {}
    vp = os.path.join(W, 'verdicts.json')
    if os.path.exists(vp):
        overrides = json.load(open(vp, encoding='utf-8'))

    order = ['id', 'cat', 'bg', 'avg', 'median', 'p90', 'max', 'verdict', 'basis']
    with open(os.path.join(OUT, 'mae_table.csv'), 'w', newline='', encoding='utf-8') as fh:
        w = csv.writer(fh)
        w.writerow(order)
        for r in rows:
            v, b = verdict_of(r, overrides)
            w.writerow([r['id'], r['cat'], r['bg'], r['avg'], r['median'], r['p90'], r['max'], v, b])

    by_cat = {}
    for r in rows:
        by_cat.setdefault(r['cat'], []).append(r)

    for cat, items in by_cat.items():
        items.sort(key=lambda r: r['id'])
        cards = []
        for r in items:
            v, b = verdict_of(r, overrides)
            name, size, dur = names.get(r['id'], ('', '', ''))
            gif = os.path.join(W, 'gifs_small', r['id'] + '.gif')
            b64 = ''
            if os.path.exists(gif):
                b64 = base64.b64encode(open(gif, 'rb').read()).decode('ascii')
            badge = {'直接通过': '#1f7a3f', '需定性': '#8a5a00', '回炉': '#a1231b'}.get(v, '#444')
            cards.append(f'''
  <article class="card">
    <div class="shot">{f'<img src="data:image/gif;base64,{b64}" alt="{html.escape(r["id"])}">' if b64 else '<span class="miss">无帧</span>'}</div>
    <div class="meta">
      <h3><span class="id">{html.escape(r['id'])}</span><span class="cn">{html.escape(name)}</span></h3>
      <p class="nums"><span>{html.escape(size)}</span><span>{html.escape(dur)}</span><span>bg={html.escape(r['bg'])}</span></p>
      <p class="mae"><b>{html.escape(r['avg'] or 'NA')}</b><span>avg</span><span>med {html.escape(r['median'] or '-')}</span><span>p90 {html.escape(r['p90'] or '-')}</span><span>max {html.escape(r['max'] or '-')}</span></p>
      <p class="verdict" style="color:{badge}"><b>{html.escape(v)}</b></p>
      <p class="basis">{html.escape(b)}</p>
    </div>
  </article>''')

        okc = sum(1 for r in items if verdict_of(r, overrides)[0] == '直接通过')
        page = f'''<!DOCTYPE html>
<html lang="zh-CN">
<head>
<meta charset="utf-8">
<meta name="viewport" content="width=device-width, initial-scale=1">
<title>{CAT_CN.get(cat, cat)}类 · 像素特效移植验收</title>
<style>
  :root {{ --bg:#0d0f14; --panel:#161a23; --fg:#e8ecf4; --dim:#8b94a7; --line:#242b38; }}
  * {{ box-sizing:border-box; }}
  body {{ margin:0; background:var(--bg); color:var(--fg); font:14px/1.6 -apple-system,"Segoe UI","Noto Sans SC",sans-serif; }}
  header {{ position:sticky; top:0; z-index:9; background:rgba(13,15,20,.92); backdrop-filter:blur(8px);
            border-bottom:1px solid var(--line); padding:14px 20px; }}
  header h1 {{ margin:0; font-size:18px; letter-spacing:.5px; }}
  header p {{ margin:4px 0 0; color:var(--dim); font-size:12px; }}
  main {{ display:grid; grid-template-columns:repeat(auto-fill,minmax(360px,1fr)); gap:14px; padding:16px 20px 40px; }}
  .card {{ background:var(--panel); border:1px solid var(--line); border-radius:10px; overflow:hidden; display:flex; flex-direction:column; }}
  .shot {{ display:flex; align-items:center; justify-content:center; min-height:170px; padding:10px;
           background:#0a0c10 repeating-conic-gradient(#101419 0% 25%, #0c1015 0% 50%) 50%/16px 16px; }}
  .shot img {{ max-width:100%; max-height:240px; image-rendering:pixelated; }}
  .miss {{ color:var(--dim); }}
  .meta {{ padding:10px 12px 12px; border-top:1px solid var(--line); }}
  .meta h3 {{ margin:0 0 4px; font-size:14px; display:flex; gap:8px; align-items:baseline; flex-wrap:wrap; }}
  .id {{ font-family:ui-monospace,Menlo,Consolas,monospace; }}
  .cn {{ color:var(--dim); font-size:12px; }}
  .nums {{ margin:0; color:var(--dim); font-size:11px; display:flex; gap:10px; flex-wrap:wrap; }}
  .mae {{ margin:6px 0 2px; display:flex; gap:8px; align-items:baseline; font-size:11px; color:var(--dim); flex-wrap:wrap; }}
  .mae b {{ font-size:18px; color:#ffd479; }}
  .verdict {{ margin:2px 0 0; font-size:12px; }}
  .basis {{ margin:2px 0 0; color:var(--dim); font-size:11px; }}
</style>
</head>
<body>
<header>
  <h1>{CAT_CN.get(cat, cat)}类（{cat}）· {len(items)} 条</h1>
  <p>上游 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez）逐函数移植 · 口径：本机渲染 vs 上游 anim.gif，2x GIF 最近邻放大到 3x 后每 3 像素取样，按比例映射 ±2 帧取最小平均绝对差 · 阈值 avg≤5 直接通过，5–10 需看图定性，&gt;10 回炉</p>
  <p>本类直接通过 {okc} / {len(items)}</p>
</header>
<main>
{''.join(cards)}
</main>
</body>
</html>
'''
        with open(os.path.join(OUT, cat + '.html'), 'w', encoding='utf-8') as fh:
            fh.write(page)

    print('rows', len(rows), 'cats', len(by_cat))
    for cat in sorted(by_cat):
        p = os.path.join(OUT, cat + '.html')
        print(cat, len(by_cat[cat]), round(os.path.getsize(p) / 1048576, 2), 'MiB')

if __name__ == '__main__':
    main()
