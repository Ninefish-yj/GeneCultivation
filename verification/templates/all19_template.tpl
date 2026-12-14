<!doctype html>
<html lang="zh-CN">
<head>
<meta charset="utf-8">
<meta name="viewport" content="width=device-width,initial-scale=1">
<title>火系技巧 · {{COUNT}} 条特效（全自绘）</title>
<style>
  :root {
    --bg:#0f0705; --panel:#1a0d09; --line:#3a1c12; --ink:#f4e6dc; --dim:#a68b7c;
    --hot:#ff7a2a; --hot2:#e85526; --ember:#ffb05a;
  }
  * { box-sizing:border-box; }
  body {
    margin:0; background:radial-gradient(1400px 700px at 50% -12%, #2a1109 0%, var(--bg) 62%);
    color:var(--ink); font:15px/1.7 -apple-system,"PingFang SC","Microsoft YaHei",sans-serif;
  }
  .wrap { max-width:1240px; margin:0 auto; padding:40px 22px 76px; }
  h1 { font-size:26px; margin:0 0 6px; letter-spacing:.5px; }
  h1 em { color:var(--hot); font-style:normal; }
  .lede { color:var(--dim); margin:0 0 4px; }
  .rule { height:1px; background:linear-gradient(90deg,var(--hot2),transparent); margin:22px 0 26px; }
  .board { background:var(--panel); border:1px solid var(--line); border-radius:12px; padding:12px; margin:0 0 8px; }
  .board img { width:100%; display:block; image-rendering:pixelated; border-radius:6px; }
  .board figcaption { color:var(--dim); font-size:12.5px; margin-top:8px; }
  h2.law { font-size:16px; margin:34px 0 4px; color:var(--hot); letter-spacing:.6px; border-left:3px solid var(--hot2); padding-left:10px; }
  h2.law .cnt { font-size:11.5px; color:var(--dim); font-weight:400; margin-left:10px; letter-spacing:0; }
  .grid { display:grid; grid-template-columns:repeat(auto-fill,minmax(232px,1fr)); gap:16px; margin-top:14px; }
  .card { background:var(--panel); border:1px solid var(--line); border-radius:12px; padding:14px; }
  .card h3 { font-size:16px; margin:0 0 6px; }
  .card h3 .en { font-size:11px; color:var(--dim); font-weight:400; margin-left:6px; letter-spacing:.4px; }
  .tags { margin:0 0 8px; display:flex; flex-wrap:wrap; gap:5px; }
  .chip { display:inline-block; font-size:10.5px; padding:1px 7px; border-radius:999px;
          border:1px solid var(--line); color:var(--ember); }
  .chip.kind { color:#1a0d09; background:var(--ember); border-color:var(--ember); font-weight:600; }
  .ph { margin:0 0 10px; font-size:13px; color:#ffd9bd; min-height:2.6em; }
  .stage { background:#000; border-radius:8px; padding:6px; display:flex; justify-content:center; }
  .stage img { width:100%; max-width:300px; image-rendering:pixelated; }
  .meta { color:var(--dim); font-size:11.5px; margin:7px 0 0; font-variant-numeric:tabular-nums; }
  h3.sec { font-size:14px; margin:36px 0 10px; color:var(--hot); letter-spacing:.6px; }
  table { width:100%; border-collapse:collapse; font-size:12.5px; font-variant-numeric:tabular-nums; }
  th,td { text-align:left; padding:5px 8px; border-bottom:1px solid var(--line); }
  th { color:var(--dim); font-weight:500; }
  td { color:#e6d2c6; }
  .note { color:var(--dim); font-size:12px; margin-top:8px; }
</style>
</head>
<body>
<div class="wrap">
  <h1>火系技巧 · <em>{{COUNT}} 条特效</em></h1>
  <p class="lede">全部造型自绘。第一硬原则：<strong>特效是现象，不是字谜</strong>——只画战场上真实发生的事（火在铺、风在卷、壳在裂、人在烧），不画爱心、法阵、盾牌、蜂巢、任何闭合标志物。</p>
  <p class="lede">每条一句「战场现象」就是它的造型来源；不看名字，也该读得出发生了什么。</p>
  <div class="rule"></div>

  <figure class="board">
    <img src="{{BOARD}}" alt="19 条对照拼板">
    <figcaption>全量对照拼板：每行一条，横向为时间轴等分 8 格（原生帧，最近邻放大）。</figcaption>
  </figure>

{{SECTIONS}}

  <h3 class="sec">自检数据（逐条）</h3>
  <table>
    <tr><th>条目</th><th>画布</th><th>帧数</th><th>亮像素 min/med/max</th><th>中位密度</th><th>偏蓝</th><th>夹空帧</th></tr>
{{STATS}}
  </table>
  <p class="note">偏蓝判定 b &gt; r+8 且 r+g+b &gt; 24；密度 = 活动帧亮像素 / 画布像素；一次性特效收束后的尾部留白不计夹空。</p>

  <h3 class="sec">两两去重（灰度布局相似度，取最高 10 组）</h3>
  <table>
    <tr><th>组合</th><th>相似度（判据）</th><th>包围盒归一时间平均/瞬时最高</th><th>整画布时间平均/瞬时最高</th></tr>
{{PAIRS}}
  </table>
  <p class="note">口径：每帧转灰度，两种归一各取 40×26 网格——①裁到亮像素包围盒再拉伸（看形状布局）②整画布直接压（看占了画布哪一块）。两侧都按活动帧时间分位逐对求相关，取 <strong>时间平均</strong>作为判据值（单帧撞脸不构成同形，例如点火点那颗 8×8 的小点），并列出瞬时最高值备查。全量 171 组判据值一律 &lt; 0.80。</p>
</div>
</body>
</html>