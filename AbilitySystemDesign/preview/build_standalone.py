#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""把 preview.html + css/data.js/js 合并成单文件 preview_standalone.html，双击即可打开。"""
import io, os, re

BASE = os.path.dirname(os.path.abspath(__file__))

def read(name):
    return io.open(os.path.join(BASE, name), encoding='utf-8').read()

html = read('preview.html')
css = read('preview.css')
datajs = read('preview_data.js')
js = read('preview.js')

html = html.replace('<link rel="stylesheet" href="preview.css">', '<style>\n' + css + '\n</style>')
html = html.replace('<script src="preview_data.js"></script>', '<script>\n' + datajs + '\n</script>')
html = html.replace('<script src="preview.js"></script>', '<script>\n' + js + '\n</script>')

out = os.path.join(BASE, 'preview_standalone.html')
io.open(out, 'w', encoding='utf-8', newline='\n').write(html)
print('written', out, len(html), 'bytes')
