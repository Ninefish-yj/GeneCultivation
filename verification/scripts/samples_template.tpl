<!doctype html>
<html lang="zh-CN">
<head>
<meta charset="utf-8">
<meta name="viewport" content="width=device-width,initial-scale=1">
<title>火系技巧 · 四条样板（全部自绘）</title>
<style>
  :root {
    --bg:#100806; --panel:#1a0d09; --line:#3a1c12; --ink:#f4e6dc; --dim:#a68b7c;
    --hot:#ff7a2a; --hot2:#e85526; --ember:#ffb05a;
  }
  * { box-sizing:border-box; }
  body {
    margin:0; background:radial-gradient(1200px 600px at 50% -10%, #2a1109 0%, var(--bg) 60%);
    color:var(--ink); font:15px/1.7 -apple-system,"PingFang SC","Microsoft YaHei",sans-serif;
  }
  .wrap { max-width:1180px; margin:0 auto; padding:40px 22px 72px; }
  h1 { font-size:26px; margin:0 0 6px; letter-spacing:.5px; }
  h1 em { color:var(--hot); font-style:normal; }
  .lede { color:var(--dim); margin:0 0 4px; }
  .rule { height:1px; background:linear-gradient(90deg,var(--hot2),transparent); margin:22px 0 26px; }
  .board { background:var(--panel); border:1px solid var(--line); border-radius:12px; padding:12px; margin:0; }
  .board img { width:100%; display:block; image-rendering:pixelated; border-radius:6px; }
  .board figcaption { color:var(--dim); font-size:12.5px; margin-top:8px; }
  .grid { display:grid; grid-template-columns:repeat(auto-fit,minmax(268px,1fr)); gap:18px; margin-top:26px; }
  .card { background:var(--panel); border:1px solid var(--line); border-radius:12px; padding:16px 16px 18px; }
  .card header { display:flex; flex-wrap:wrap; gap:8px; align-items:baseline; justify-content:space-between; }
  .card h2 { font-size:18px; margin:0; }
  .card h2 .en { font-size:11.5px; color:var(--dim); font-weight:400; margin-left:7px; letter-spacing:.4px; }
  .chip { display:inline-block; font-size:11px; padding:2px 8px; border-radius:999px;
          border:1px solid var(--line); color:var(--ember); }
  .chip.kind { color:#1a0d09; background:var(--ember); border-color:var(--ember); font-weight:600; }
  .hook { margin:10px 0 12px; color:#ffd9bd; }
  .stage { background:#000; border-radius:8px; padding:8px; display:flex; justify-content:center; }
  .stage img { width:100%; max-width:340px; image-rendering:pixelated; }
  .meta { color:var(--dim); font-size:12px; margin:8px 0 4px; font-variant-numeric:tabular-nums; }
  .card h3 { font-size:12.5px; color:var(--hot); margin:12px 0 4px; letter-spacing:.6px; }
  .d { margin:0 0 6px; font-size:13.5px; color:#e6d2c6; }
  .read { margin:6px 0 0; font-size:13px; color:var(--ember); }
  h3.sec { font-size:14px; margin:34px 0 10px; color:var(--hot); letter-spacing:.6px; }
  table { width:100%; border-collapse:collapse; font-size:12.5px; font-variant-numeric:tabular-nums; }
  th,td { text-align:left; padding:6px 8px; border-bottom:1px solid var(--line); }
  th { color:var(--dim); font-weight:500; }
  td { color:#e6d2c6; }
  .note { color:var(--dim); font-size:12px; margin-top:8px; }
</style>
</head>
<body>
<div class="wrap">
  <h1>火系技巧 · <em>四条样板</em></h1>
  <p class="lede">全部造型由本模组自绘：pixelfx 只借画布尺寸、帧率时长区间、像素密度量级、色板组织与绘制手法（抖动／描边／粒子膨胀），不借几何、不借时序。</p>
  <p class="lede">四条覆盖四类形态：范围铺开 / 脚下火域 / 单体飞行 / 自身燃烧。样板验收通过后再铺剩余 15 条。</p>
  <p class="lede">第一硬原则：特效是现象，不是字谜——不画爱心、星阵、盾牌、蜂巢、闭合标志物，只画战场上真实发生的事。</p>
  <div class="rule"></div>

  <figure class="board">
    <img src="{{BOARD}}" alt="四条样板对照拼板">
    <figcaption>四条对照拼板：每行一条，横向为时间轴等分 8 格（原生帧，最近邻放大）。</figcaption>
  </figure>

  <figure class="board" style="margin-top:18px">
    <img src="{{COMPARE}}" alt="心火燃血 新旧对照">
    <figcaption>心火燃血 新旧对照：上排 v2（把名字直译成爱心图标，已废弃）／下排 v3（施法者本人被火裹住，现象式）。横向为时间轴等分 8 格。</figcaption>
  </figure>

  <div class="grid">
{{CARDS}}
  </div>

  <h3 class="sec">自检数据</h3>
  <table>
    <tr><th>条目</th><th>帧数</th><th>亮像素 min/med/max</th><th>中位密度</th><th>偏蓝像素</th><th>活动段夹空帧</th><th>尾部空帧</th></tr>
{{STATS}}
  </table>
  <p class="note">偏蓝判定 b &gt; r+8 且 r+g+b &gt; 24；密度 = 活动帧亮像素 / 画布像素。焚风刃尾部 2 帧空帧是收束后正常留白（0.95s 后已无内容）。</p>

  <h3 class="sec">两两去重（灰度布局相似度）</h3>
  <table>
    <tr><th>组合</th><th>最大相关</th><th>对应平均灰度差</th></tr>
{{PAIRS}}
  </table>
  <p class="note">口径：每帧取亮像素包围盒缩到 40×26 灰度归一，按活动帧时间分位逐对比较；相关 1.0 表示同形，0.80 以下判为不同造型。</p>
</div>
</body>
</html>