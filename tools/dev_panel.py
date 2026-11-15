#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""
基因修炼 - 开发者操作面板
双击运行后自动打开浏览器
"""

import http.server
import secrets
import subprocess
import json
import os
import threading
import webbrowser

PORT = 8765
MOD_DIR = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))   # 从 tools/ 反推，仓库移动也能用
GC_PS1 = os.path.join(MOD_DIR, "tools", "gc.ps1")
TOKEN = secrets.token_urlsafe(18)          # 每次启动随机；其它网页无法伪造（CSRF 防护）
ACTIONS = {"status", "logs", "build", "sync", "pack", "push", "build_sync", "launch"}
MUTATING = {"build", "sync", "pack", "push", "build_sync", "launch"}

class PanelHandler(http.server.BaseHTTPRequestHandler):
    def _authorized(self):
        if self.path == "/" or self.path.startswith("/index"):
            return True
        try:
            cookie = self.headers.get("Cookie", "") or ""
            if ("gc_token=" + TOKEN) not in cookie:
                self.send_response(403); self.end_headers(); self.wfile.write(b"forbidden"); return False
            action = self.path.split("/api/")[1].split("?")[0] if "/api/" in self.path else ""
            if action in MUTATING and getattr(self, "_method", "GET") != "POST":
                self.send_response(405); self.end_headers(); self.wfile.write(b"POST required"); return False
            return True
        except Exception:
            return False

    def do_POST(self):
        self._method = "POST"
        self.do_GET()

    def do_GET(self):
        self._method = getattr(self, "_method", "GET")
        if not self._authorized():
            return
        if self.path == '/':
            self.send_response(200)
            self.send_header('Content-type', 'text/html; charset=utf-8')
            self.send_header('Set-Cookie', 'gc_token=' + TOKEN + '; Path=/; SameSite=Strict')
            self.end_headers()
            self.wfile.write(HTML_PAGE.encode('utf-8'))
        elif self.path.startswith('/api/open_'):
            folder_type = self.path.split('/api/open_')[1].split('?')[0]
            self.open_folder(folder_type)
            self.send_response(200)
            self.send_header('Content-type', 'application/json; charset=utf-8')
            self.end_headers()
            self.wfile.write(json.dumps({'success': True, 'output': 'opened'}).encode('utf-8'))
        elif self.path.startswith('/api/'):
            # 解析路径和参数
            path_part = self.path.split('/api/')[1]
            if '?' in path_part:
                action, query = path_part.split('?', 1)
            else:
                action, query = path_part, ''
            result = self.run_action(action, query)
            self.send_response(200)
            self.send_header('Content-type', 'application/json; charset=utf-8')
            self.end_headers()
            self.wfile.write(json.dumps(result, ensure_ascii=False).encode('utf-8'))
        else:
            self.send_response(404)
            self.end_headers()

    def open_folder(self, folder_type):
        import os
        folders = {
            'mod': MOD_DIR,
            'game': r'E:/<steam>\STEAM\steamapps\common\worldbox',
            'logs': os.path.join(os.environ['USERPROFILE'], 'AppData\LocalLow\mkarpenko\WorldBox'),
        }
        path = folders.get(folder_type, '')
        if path and os.path.exists(path):
            os.startfile(path)

    def run_action(self, action, query=''):
        if action not in ACTIONS:
            return {'success': False, 'output': 'unknown action: ' + str(action)}
        try:
            powershell = r"C:\Windows\System32\WindowsPowerShell\v1.0\powershell.exe"
            
            # 提交+推送需要传msg
            if action == 'push':
                # 从query里解析msg；写临时文件后 git commit -F —— 避免引号 / $(...) 注入
                from urllib.parse import parse_qs
                import tempfile
                params = parse_qs(query)
                msg = (params.get('msg', [''])[0] or '')[:200]
                if not msg:
                    return {'success': False, 'output': 'empty commit message'}
                fd, msgfile = tempfile.mkstemp(suffix='.txt')
                os.close(fd)
                with open(msgfile, 'w', encoding='utf-8') as mf:
                    mf.write(msg)
                script = f'''
                Set-Location "{MOD_DIR}"
                $changes = @(& git status --short 2>$null)
                if ($changes.Count -gt 0) {{
                    & git add -A
                    & git commit -F "{msgfile}"
                }}
                & git pull --rebase
                & git push origin main
                Remove-Item -LiteralPath "{msgfile}" -Force -ErrorAction SilentlyContinue
                Write-Host "[push] done"
                '''
                result = subprocess.run(
                    [powershell, '-NoProfile', '-Command', script],
                    capture_output=True, text=True, timeout=120,
                    cwd=MOD_DIR
                )
            else:
                # build_sync = 先build再sync
                if action == 'build_sync':
                    # 先编译
                    cmd1 = [
                        powershell, '-NoProfile', '-ExecutionPolicy', 'Bypass',
                        '-File', GC_PS1, '-Action', 'build'
                    ]
                    result1 = subprocess.run(
                        cmd1, capture_output=True, text=True, timeout=120,
                        cwd=MOD_DIR
                    )
                    # 编译成功再同步
                    if result1.returncode == 0:
                        cmd2 = [
                            powershell, '-NoProfile', '-ExecutionPolicy', 'Bypass',
                            '-File', GC_PS1, '-Action', 'sync'
                        ]
                        result2 = subprocess.run(
                            cmd2, capture_output=True, text=True, timeout=120,
                            cwd=MOD_DIR
                        )
                        output = (result1.stdout or '') + '\n' + (result2.stdout or '')
                        return {
                            'success': result2.returncode == 0,
                            'output': output[-3000:]
                        }
                    else:
                        output = (result1.stdout or '') + (result1.stderr or '')
                        return {
                            'success': False,
                            'output': output[-3000:]
                        }
                else:
                    cmd = [
                        powershell, '-NoProfile', '-ExecutionPolicy', 'Bypass',
                        '-File', GC_PS1, '-Action', action
                    ]
                    result = subprocess.run(
                        cmd, capture_output=True, text=True, timeout=120,
                        cwd=MOD_DIR
                    )
            
            output = (result.stdout or '') + (result.stderr or '')
            # v2: 以退出码判定成功（原来"有输出就算成功"，失败也会显示成功）
            return {
                'success': result.returncode == 0,
                'output': output[-3000:]
            }
        except subprocess.TimeoutExpired:
            return {'success': False, 'output': '操作超时（120秒）'}
        except Exception as e:
            return {'success': False, 'output': f'错误: {str(e)}'}

    def log_message(self, format, *args):
        pass  # 静默日志


HTML_PAGE = '''<!DOCTYPE html>
<html lang="zh-CN">
<head>
<meta charset="UTF-8">
<title>基因修炼 - 开发者面板</title>
<style>
* { margin: 0; padding: 0; box-sizing: border-box; }
body {
    font-family: "Microsoft YaHei", sans-serif;
    background: #1a1a2e;
    min-height: 100vh;
    color: #eee;
}
.header {
    background: rgba(255,255,255,0.03);
    padding: 16px 24px;
    border-bottom: 1px solid rgba(255,255,255,0.1);
}
.header h1 {
    font-size: 1.3em;
    background: linear-gradient(90deg, #e94560, #f5a623);
    -webkit-background-clip: text;
    -webkit-text-fill-color: transparent;
}
.header p { color: #888; font-size: 0.8em; margin-top: 2px; }

.layout {
    display: grid;
    grid-template-columns: 220px 1fr 260px;
    gap: 1px;
    background: rgba(255,255,255,0.1);
    height: calc(100vh - 70px);
}

.col {
    background: #1a1a2e;
    overflow-y: auto;
}

.col-left { padding: 16px; }
.col-mid { padding: 16px; }
.col-right { padding: 16px; }

.btn {
    display: block;
    width: 100%;
    padding: 12px 16px;
    margin-bottom: 8px;
    background: rgba(255,255,255,0.05);
    border: 1px solid rgba(255,255,255,0.1);
    border-radius: 8px;
    color: #eee;
    cursor: pointer;
    text-align: left;
    font-size: 0.9em;
    transition: all 0.2s;
}
.btn:hover {
    background: rgba(233,69,96,0.2);
    border-color: #e94560;
}
.btn .icon { margin-right: 8px; }
.btn .desc { display: block; font-size: 0.75em; color: #888; margin-top: 4px; }

.section-title {
    font-size: 0.85em;
    color: #888;
    text-transform: uppercase;
    margin-bottom: 12px;
    padding-bottom: 8px;
    border-bottom: 1px solid rgba(255,255,255,0.1);
}

.output {
    background: rgba(0,0,0,0.3);
    border-radius: 8px;
    padding: 16px;
    font-family: "Consolas", monospace;
    font-size: 0.85em;
    white-space: pre-wrap;
    height: calc(100% - 80px);
    overflow-y: auto;
    border: 1px solid rgba(255,255,255,0.1);
}

.result-bar {
    padding: 10px 16px;
    border-radius: 8px;
    margin-bottom: 10px;
    font-weight: bold;
    text-align: center;
}
.result-bar.success {
    background: rgba(76,175,80,0.2);
    color: #4CAF50;
    border: 1px solid #4CAF50;
}
.result-bar.error {
    background: rgba(244,67,54,0.2);
    color: #f44336;
    border: 1px solid #f44336;
}

.status-item {
    margin-bottom: 12px;
    font-size: 0.85em;
}
.status-item .label { color: #888; font-size: 0.8em; }
.status-item .value { color: #4CAF50; margin-top: 2px; }

.loading {
    text-align: center;
    color: #f5a623;
    padding: 20px;
    display: none;
}
.loading.show { display: block; }
</style>
</head>
<body>
<div class="header">
    <h1>基因修炼 - 开发者面板</h1>
    <p>开发工具 v1.0</p>
</div>

<div class="layout">
    <div class="col col-left">
        <div class="section-title">同步</div>
        <button class="btn" onclick="run('sync')">
            <span class="icon">🔄</span>同步到游戏
            <span class="desc">同步到OWL+Steam两个目录</span>
        </button>

        <div class="section-title">发布</div>
        <button class="btn" onclick="run('pack')">
            <span class="icon">📦</span>打包发布
            <span class="desc">生成zip发布包</span>
        </button>
        <button class="btn" onclick="run('push')">
            <span class="icon">🚀</span>提交+推送
            <span class="desc">Git commit+push到远端</span>
        </button>

        <div class="section-title">查看</div>
        <button class="btn" onclick="run('status')">
            <span class="icon">📊</span>Git状态
            <span class="desc">查看未提交的改动</span>
        </button>
        <button class="btn" onclick="run('logs')">
            <span class="icon">📜</span>游戏日志
            <span class="desc">Player.log+崩溃日志</span>
        </button>
        <button class="btn" onclick="run('boot_trace')">
            <span class="icon">🔍</span>启动痕迹
            <span class="desc">模组启动步骤日志</span>
        </button>

        <div class="section-title">快捷打开</div>
        <button class="btn" onclick="openFolder('mod')">
            <span class="icon">📁</span>模组目录
            <span class="desc">打开源码文件夹</span>
        </button>
        <button class="btn" onclick="openFolder('game')">
            <span class="icon">📁</span>游戏目录
            <span class="desc">打开游戏安装目录</span>
        </button>
        <button class="btn" onclick="openFolder('logs')">
            <span class="icon">📁</span>日志目录
            <span class="desc">打开游戏日志文件夹</span>
        </button>
    </div>

    <div class="col col-mid">
        <div class="section-title">输出</div>
        <div class="loading" id="loading">⏳ 正在执行...</div>
        <div class="result-bar" id="result-bar" style="display:none"></div>
        <div class="output" id="output">点击左侧按钮执行操作...</div>
    </div>

    <div class="col col-right">
        <div class="section-title">状态信息</div>
        <div class="status-item">
            <div class="label">模组版本</div>
            <div class="value" id="ver">加载中...</div>
        </div>
        <div class="status-item">
            <div class="label">Git状态</div>
            <div class="value" id="git-status">加载中...</div>
        </div>
        <div class="status-item">
            <div class="label">最近提交</div>
            <div class="value" id="last-commit" style="font-size:0.75em">加载中...</div>
        </div>
    </div>
</div>

<script>
async function run(action) {
    const output = document.getElementById('output');
    const loading = document.getElementById('loading');
    const resultBar = document.getElementById('result-bar');
    
    output.textContent = '';
    resultBar.style.display = 'none';
    loading.classList.add('show');
    
    try {
        let url = '/api/' + action;
        if (action === 'push') {
            const msg = prompt('请输入 commit message:');
            if (!msg) {
                loading.classList.remove('show');
                return;
            }
            url += '?msg=' + encodeURIComponent(msg);
        }
        
        const mutating = ['build', 'sync', 'pack', 'push', 'build_sync', 'launch'];
        const resp = await fetch(url, mutating.includes(action) ? { method: 'POST' } : undefined);
        const data = await resp.json();
        
        loading.classList.remove('show');
        resultBar.style.display = 'block';
        resultBar.className = 'result-bar ' + (data.success ? 'success' : 'error');
        resultBar.textContent = data.success ? '✅ 执行成功' : '❌ 执行失败';
        output.textContent = data.output;
        loadStatus();
    } catch (e) {
        loading.classList.remove('show');
        resultBar.style.display = 'block';
        resultBar.className = 'result-bar error';
        resultBar.textContent = '❌ 请求失败';
        output.textContent = e.message;
    }
}

async function loadStatus() {
    try {
        const resp = await fetch('/api/status');
        const data = await resp.json();
        const lines = data.output.split('\\n');
        
        const verLine = lines.find(l => l.includes('version :'));
        if (verLine) document.getElementById('ver').textContent = verLine.split(':')[1].trim();
        
        const gitLine = lines.find(l => l.includes('git :'));
        if (gitLine) {
            const el = document.getElementById('git-status');
            el.textContent = gitLine.split(':')[1].trim();
            el.style.color = gitLine.includes('0 changed') ? '#4CAF50' : '#f5a623';
        }
        
        const commitLines = lines.filter(l => l.trim().match(/^[0-9a-f]{7}/));
        if (commitLines.length > 0) {
            document.getElementById('last-commit').textContent = commitLines[0].trim();
        }
    } catch (e) {}
}

// 页面加载时不自动加载，先手动测试
// loadStatus();

function openFolder(type) {
    fetch('/api/open_' + type);
    document.getElementById('output').textContent = '已打开文件夹: ' + type;
}
</script>
</body>
</html>'''


def _port_open(port):
    import socket
    try:
        with socket.create_connection(("127.0.0.1", port), timeout=0.3):
            return True
    except OSError:
        return False


def main():
    global PORT
    # v3: 已有实例在跑 → 直接打开浏览器，不再启第二个（避免端口冲突导致"点了没反应"）
    for p in range(8765, 8775):
        if _port_open(p):
            url = f"http://127.0.0.1:{p}/"
            print("already running:", url, flush=True)
            webbrowser.open(url)
            return
    server = None
    for p in range(8765, 8775):
        try:
            server = http.server.HTTPServer(('127.0.0.1', p), PanelHandler)
            PORT = p
            break
        except OSError:
            server = None
    if server is None:
        print('端口 8765-8774 都被占用，无法启动')
        return
    url = f'http://127.0.0.1:{PORT}/'
    print('PANEL_V2 token=' + TOKEN[:8] + ' url=' + url, flush=True)
    webbrowser.open(url)
    try:
        server.serve_forever()
    except KeyboardInterrupt:
        print('\n已退出')


if __name__ == '__main__':
    main()
