// Edge 无头 + CDP 截图：domain 视图 段位1 / 段位3，1600×900。
// 用法: node shot_domain.js
const { spawn } = require('child_process');
const fs = require('fs');
const path = require('path');
const os = require('os');

const EDGE = 'C:\\Program Files (x86)\\Microsoft\\Edge\\Application\\msedge.exe';
const PAGE = 'file:///E:/<steam>/STEAM/steamapps/common/GitHub/GeneCultivation-main/GeneCultivation/AbilitySystemDesign/preview/index.html#domain';
const OUT = path.dirname(process.argv[1]);
const PORT = 9333;
const profile = fs.mkdtempSync(path.join(os.tmpdir(), 'edge-shot-'));

const sleep = (ms) => new Promise((r) => setTimeout(r, ms));

async function cdp(url) {
  const ws = new WebSocket(url);
  await new Promise((res, rej) => { ws.onopen = res; ws.onerror = rej; });
  let id = 0;
  const pending = new Map();
  ws.onmessage = (ev) => {
    const msg = JSON.parse(ev.data);
    if (msg.id && pending.has(msg.id)) {
      const { res, rej } = pending.get(msg.id);
      pending.delete(msg.id);
      msg.error ? rej(new Error(JSON.stringify(msg.error))) : res(msg.result);
    }
  };
  return {
    send(method, params = {}, sessionId) {
      return new Promise((res, rej) => {
        const mid = ++id;
        pending.set(mid, { res, rej });
        ws.send(JSON.stringify({ id: mid, method, params, sessionId }));
      });
    },
    close() { ws.close(); }
  };
}

(async () => {
  const proc = spawn(EDGE, [
    '--headless=new', `--remote-debugging-port=${PORT}`, `--user-data-dir=${profile}`,
    '--window-size=1600,900', '--hide-scrollbars', '--no-first-run', '--allow-file-access-from-files',
    'about:blank'
  ], { stdio: 'ignore' });

  let ver;
  for (let i = 0; i < 60; i++) {
    try { ver = await (await fetch(`http://127.0.0.1:${PORT}/json/version`)).json(); break; } catch (e) { await sleep(250); }
  }
  if (!ver) throw new Error('Edge 调试端口未就绪');

  const b = await cdp(ver.webSocketDebuggerUrl);
  const { targetId } = await b.send('Target.createTarget', { url: PAGE });
  const { sessionId } = await b.send('Target.attachToTarget', { targetId, flatten: true });
  const s = (m, p) => b.send(m, p, sessionId);

  await s('Page.enable');
  await s('Runtime.enable');
  await sleep(2500);

  const probe = async (expr) => {
    const r = await s('Runtime.evaluate', { expression: expr, returnByValue: true, awaitPromise: true });
    return r.result && r.result.value;
  };

  // 内联数据与挂载自检
  const diag = await probe(`(() => {
    const d = window.INSCRIPTION_DATA;
    const r = document.querySelector('#mainCanvas');
    return {
      hasData: !!d, sealChars: d ? d.sealChars.length : 0, runeChars: d ? d.runeChars.length : 0,
      entries: d ? Object.keys(d.table).length : 0,
      atlasLen: d ? d.atlas.length : 0,
      canvas: r ? [r.width, r.height] : null,
      mountedDomain: !!document.querySelector('.v-domain').children.length,
      preview: !!(window.PreviewPreview && window.PreviewPreview.insBuildRing)
    };
  })()`);
  console.log('diag', JSON.stringify(diag));

  await s('Emulation.setDeviceMetricsOverride', { width: 1600, height: 900, deviceScaleFactor: 1, mobile: false });
  await sleep(600);
  let shot = await s('Page.captureScreenshot', { format: 'png' });
  fs.writeFileSync(path.join(OUT, 'domain_stage1.png'), Buffer.from(shot.data, 'base64'));
  console.log('saved domain_stage1.png');

  await probe(`document.querySelector('#stage3').click(), 1`);
  await sleep(1600);
  const info = await probe(`(() => {
    const rows = [...document.querySelectorAll('#infoBar .info-row')].map(r => r.querySelector('.ik').textContent + '=' + r.querySelector('.iv').textContent);
    const st = [...document.querySelectorAll('#stageBtns, .controls button')].map(b => b.id + (b.classList.contains('active') ? '*' : '')).join(',');
    return rows.join(' | ') + ' || ' + st;
  })()`);
  console.log('info', info);
  shot = await s('Page.captureScreenshot', { format: 'png' });
  fs.writeFileSync(path.join(OUT, 'domain_stage3.png'), Buffer.from(shot.data, 'base64'));
  console.log('saved domain_stage3.png');

  // 字环几何自检：外环字距不叠字、内外环半径比、缺字跳过
  const geo = await probe(`(() => {
    const P = window.PreviewPreview;
    if (!P) return 'no preview api';
    const en = { num: '001', id: 'sprite_001', name: '余烬复燃' };
    const ring = P.insBuildRing(en);
    if (!ring) return 'no ring';
    const o = ring.outer, i = ring.inner;
    const gap = o.length > 1 ? (o[1].angle - o[0].angle) : 0;
    return JSON.stringify({ outerN: o.length, innerN: i.length, outer0: o[0].angle.toFixed(3), gap: gap.toFixed(4),
      outerRatio: o[0].ratio, innerRatio: i[0].ratio, dir: i.length > 1 ? (i[1].angle - i[0].angle).toFixed(4) : '-' });
  })()`);
  console.log('geo', geo);

  b.close();
  proc.kill();
  await sleep(300);
  try { fs.rmSync(profile, { recursive: true, force: true }); } catch (e) {}
})().catch((e) => { console.error(e); process.exit(1); });
