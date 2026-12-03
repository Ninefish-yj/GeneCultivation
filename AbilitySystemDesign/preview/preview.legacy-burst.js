/*
 * #413 离线程序化特效预览器 MVP · 前端渲染端
 * 纯 Canvas 2D，无构建依赖；只读规格数据，不修改任何 .cs / override.json / StageSpec。
 *
 * 口径来源（只读，照搬不得改系数）：
 *   - DESIGN.md §2.2 全局公式 / §3 十类 Pattern 编排 / §4 占位几何映射 / §5 UI 与导出
 *   - Code/Combat/Fx/AbilityCodexFx.cs（Spawn* 编排系数）
 *   - Code/Combat/Fx/AbilityCodexFxSpec.cs（flt[29] 字段顺序、LeadTime/ImpactDelay）
 *
 * §1 未复刻项（本文件刻意不实现，见 ABOUT_UNIMPLEMENTED）：
 *   弹道曲线/追踪/弧高、扭曲 Twist、拖尾 TrailSystem、残像/风线/挤压拉伸、
 *   帧书动画、骨骼/虚影、震屏位移、命中反馈与残留订阅层、Brightness/Intensity/
 *   Pulse/Wave 材质增益。
 */
(function () {
  'use strict';

  /* =====================================================================
   * 1. 常量与 flt[29] 下标（DESIGN §2.1，照抄 CodexStageFx 构造器顺序）
   * =================================================================== */
  var FLT = {
    Windup: 0, Charge: 1, Release: 2, Impact: 3, Settle: 4,
    Size0: 5, Size1: 6, Alpha0: 7, Alpha1: 8, Life: 9,
    Spin: 10, Count: 11, Ring0: 12, Ring1: 13, HitStop: 14,
    Brightness: 15, Intensity: 16, PulseFreq: 17, WaveAmp: 18,
    LengthScale: 19, WidthScale: 20, Curve: 21, Twist: 22,
    Ballistic: 23, HomingTurn: 24, ArcHeight: 25, CurveBend: 26,
    Blend: 27, Anchor: 28
  };
  var FLT_COUNT = 29;

  // DESIGN §2.2 全局口径（系数照搬 AbilityCodexFx.cs，不得改）
  var SCALE_BOOST = 1.8;
  var PX = 1 / 128; // 预览端仅保留口径常量；占位几何按归一化半径绘制，不做像素换算

  function tierScale(tier) {
    switch (tier) {
      case 5: return 1.05;
      case 6: return 1.10;
      case 7: return 1.18;
      case 8: return 1.28;
      case 9: return 1.40;
      default: return 1.00;
    }
  }

  function clamp01(v) { return v < 0 ? 0 : v > 1 ? 1 : v; }
  function clamp(v, lo, hi) { return v < lo ? lo : v > hi ? hi : v; }

  /* =====================================================================
   * 2. 图元键 → 占位几何映射（DESIGN §4）
   *    大类：RING 环/法阵/印记 | ARC 弧/刃 | ORB 球/orb/火团/雾团
   *          PILLAR 柱/光柱 | CHAIN 链/电流/线 | PETAL 花瓣/莲/花
   *          STAR 星芒/碎屑 | RIPPLE 波纹/涟漪 | HOURGLASS 沙漏/时钟
   *    闭集外键兜底 RING（法阵形）；存疑键先标通用圆/环，不臆造细节。
   *    闭集 85 键以 AbilityCodexArt.cs TryResolve 为准。
   * =================================================================== */
  var KEY_SHAPE = {
    // ---- Hand 组（18）----
    RuneRing: ['RING', 'rune'],
    DivineCircle: ['RING', 'circle'],
    DivineVision: ['RING', 'eye'],
    Burst: ['STAR', 'burst'],
    Sparks: ['STAR', 'spark'],
    Zap: ['ARC', 'arc'],                       // Zap → AtomArc
    HandCrack: ['CHAIN', 'crack'],
    HandRuneGlow: ['RING', 'rune'],
    HandAsh: ['ORB', 'ash'],
    HandEmber: ['ORB', 'ember'],
    HandScorch: ['ORB', 'scorch'],
    HandWaterStain: ['ORB', 'stain'],
    HandVoidWarp: ['RING', 'warp'],
    HandSparkAir: ['STAR', 'spark'],
    HandMist: ['ORB', 'mist'],
    HandEmbersFloat: ['STAR', 'ember'],
    HandSoulWisp: ['ORB', 'wisp'],
    HandCultivatorMark: ['RING', 'mark'],

    // ---- Detailed 组（29）----
    DetailedFireVortex: ['ORB', 'vortex'],
    DetailedIceLotus: ['PETAL', 'lotus'],
    DetailedStormCloud: ['ORB', 'cloud'],
    DetailedWaterSpout: ['PILLAR', 'spout'],
    DetailedWindCyclone: ['RING', 'cyclone'],
    DetailedRockSpikes: ['STAR', 'spikes'],
    DetailedMetalLotus: ['PETAL', 'lotus'],
    DetailedWorldTree: ['CHAIN', 'tree'],
    DetailedHolyWheel: ['RING', 'wheel'],
    DetailedAbyssRift: ['CHAIN', 'rift'],
    DetailedVoidDistortion: ['RING', 'warp'],
    DetailedSoulLantern: ['ORB', 'lantern'],
    DetailedBloodMoon: ['ORB', 'moon'],
    DetailedTimeHourglass: ['HOURGLASS', 'hourglass'],
    DetailedStarChart: ['STAR', 'chart'],
    DetailedSoulChain: ['CHAIN', 'chain'],
    DetailedCompositeShockRings: ['RIPPLE', 'shock'],
    DetailedPoisonBloom: ['PETAL', 'bloom'],
    DetailedHealingBloom: ['PETAL', 'bloom'],
    DetailedRuneMandal: ['RING', 'mandal'],
    DetailedSealArray: ['RING', 'seal'],
    DetailedGlassShatter: ['STAR', 'shatter'],
    DetailedDebrisCone: ['STAR', 'cone'],
    DetailedIceBladeArray: ['ARC', 'blades'],
    DetailedMagnetField: ['RING', 'magnet'],
    DetailedTectonicRift: ['CHAIN', 'rift'],
    DetailedSeaUpsideDown: ['PILLAR', 'spout'],
    DetailedThunderPrison: ['RING', 'prison'],
    DetailedSilentBurst: ['RIPPLE', 'silent'],

    // ---- Atom 组（35）----
    AtomRing: ['RING', 'ring'],
    AtomArc: ['ARC', 'arc'],
    AtomShard: ['STAR', 'shard'],
    AtomChain: ['CHAIN', 'chain'],
    AtomBeam: ['CHAIN', 'beam'],
    AtomPillar: ['PILLAR', 'pillar'],
    AtomOrb: ['ORB', 'orb'],
    AtomRune: ['RING', 'rune'],
    AtomSmoke: ['ORB', 'smoke'],
    AtomSpark: ['STAR', 'spark'],
    AtomCrack: ['CHAIN', 'crack'],
    AtomWave: ['RIPPLE', 'wave'],
    AtomBlade: ['ARC', 'blade'],
    AtomCrescent: ['ARC', 'crescent'],
    AtomHalfMoon: ['ARC', 'crescent'],
    AtomArrow: ['ARC', 'arrow'],
    AtomDiscBlade: ['ARC', 'disc'],
    AtomCurrent: ['CHAIN', 'current'],
    AtomLink: ['CHAIN', 'link'],
    AtomStrand: ['CHAIN', 'strand'],
    AtomClockHand: ['HOURGLASS', 'clock'],
    AtomSandFlow: ['PILLAR', 'sand'],
    AtomTimeRipple: ['RIPPLE', 'ripple'],
    AtomPortal: ['RING', 'portal'],
    AtomFoldSeam: ['CHAIN', 'seam'],
    AtomGravityLens: ['RIPPLE', 'lens'],
    AtomFateThread: ['CHAIN', 'thread'],
    AtomConstellation: ['STAR', 'constellation'],
    AtomDiceMark: ['RING', 'dice'],
    AtomBoneSpike: ['STAR', 'spike'],
    AtomUnderworldMist: ['ORB', 'mist'],
    AtomSoulFlame: ['ORB', 'flame'],
    AtomVineWhip: ['CHAIN', 'whip'],
    AtomSporeCloud: ['ORB', 'spore'],
    AtomHeartbeatRing: ['RING', 'heartbeat'],

    // ---- Shift 组（3）----
    ShiftRing0: ['RING', 'shift'],
    ShiftRing1: ['RING', 'shift'],
    ShiftRing2: ['RING', 'shift']
  };

  // Rings[0] 等遗留引用按环处理（AbilityCodexFx.AddArtSprite）
  function resolveShape(artKey) {
    if (artKey == null) return ['RING', 'mandal'];
    var k = String(artKey);
    if (k.indexOf('Rings[') === 0) return ['RING', 'ring'];
    var hit = KEY_SHAPE[k];
    if (hit) return hit;
    // 闭集外键兜底法阵形（DESIGN §4）
    return ['RING', 'mandal'];
  }

  /* =====================================================================
   * 3. 未复刻项清单（DESIGN §1，页面"关于/口径"面板列出，勿在此硬凑）
   * =================================================================== */
  var ABOUT_UNIMPLEMENTED = [
    '弹道曲线 / 追踪 / 弧高（Ballistic / HomingTurn / ArcHeight / CurveBend）',
    '扭曲 Twist',
    '拖尾 TrailSystem',
    '残像 / 风线 / 挤压拉伸',
    '帧书动画（Flipbook 帧序列）',
    '骨骼 / 虚影',
    '震屏位移',
    '命中反馈与残留订阅层（FxTimelineBus Impact / Residue）',
    'Brightness / Intensity / Pulse / Wave 材质增益',
    'LengthScale / WidthScale / Curve / Blend / Anchor 仅安全读取，未施加形态效果'
  ];

  /* =====================================================================
   * 4. 数据读取与 fixture 兜底
   * =================================================================== */
  var RAW_DATA = { meta: { fltOrder: [] }, entries: [] };

  function parseRgb(rgb) {
    // 契约 rgb 为十六进制字符串 "FF6B2A"；兼容数值与 # 前缀。
    if (rgb == null) return { r: 1, g: 1, b: 1 };
    var s = String(rgb).replace('#', '');
    if (/^[0-9a-fA-F]{6}$/.test(s)) {
      return {
        r: parseInt(s.substr(0, 2), 16) / 255,
        g: parseInt(s.substr(2, 2), 16) / 255,
        b: parseInt(s.substr(4, 2), 16) / 255
      };
    }
    var n = Number(rgb);
    if (isFinite(n)) {
      return { r: ((n >> 16) & 255) / 255, g: ((n >> 8) & 255) / 255, b: (n & 255) / 255 };
    }
    return { r: 1, g: 1, b: 1 };
  }

  function fltNum(stage, idx) {
    var f = stage && stage.flt;
    if (!f || idx >= f.length) return 0;
    var v = Number(f[idx]);
    return isFinite(v) ? v : 0;
  }

  // 内置 fixture：真实 preview_data.js/json 未落盘前用于开发；读取路径严格按契约。
  function makeFixture() {
    function stage(art, sub, rgb, scale, tmul, f) {
      var flt = new Array(FLT_COUNT).fill(0);
      for (var k in f) { if (f.hasOwnProperty(k) && FLT[k] !== undefined) flt[FLT[k]] = f[k]; }
      return { stage: 0, art: art, sub: sub, extra: [], rgb: rgb, scale: scale, tmul: tmul, flt: flt };
    }
    var e1 = {
      id: 'fixture_burst', num: 'FX-001', name: '【样板】余烬爆发', series: 'Element', seriesEn: 'Element',
      tier: 5, pattern: 'Burst', kind: 'Damage',
      stages: [
        stage('Burst', 'AtomSpark', 'FF6B2A', 1.0, 1.0,
          { Windup: 0.1, Charge: 0.15, Release: 0.3, Impact: 0.2, Settle: 0.2, Size0: 0.5, Size1: 1.0, Alpha0: 0.9, Alpha1: 0.2, Life: 0.9, Spin: 40, Count: 5 }),
        stage('HandEmber', 'AtomSpark', 'FF8A3D', 1.1, 1.0,
          { Windup: 0.1, Charge: 0.15, Release: 0.3, Impact: 0.2, Settle: 0.2, Size0: 0.55, Size1: 1.1, Alpha0: 0.9, Alpha1: 0.2, Life: 1.0, Spin: 50, Count: 6 }),
        stage('DetailedSilentBurst', 'HandEmbersFloat', 'FFB066', 1.2, 1.1,
          { Windup: 0.1, Charge: 0.2, Release: 0.35, Impact: 0.25, Settle: 0.2, Size0: 0.6, Size1: 1.2, Alpha0: 0.95, Alpha1: 0.2, Life: 1.1, Spin: 60, Count: 6 })
      ]
    };
    var e2 = {
      id: 'fixture_projectile', num: 'FX-002', name: '【样板】潮汐水箭', series: 'Element', seriesEn: 'Element',
      tier: 7, pattern: 'Projectile', kind: 'Damage',
      stages: [
        stage('AtomOrb', 'AtomWave', '3FA9F5', 1.0, 1.0,
          { Windup: 0.1, Charge: 0.2, Release: 0.4, Impact: 0.2, Settle: 0.2, Size0: 0.4, Size1: 0.8, Alpha0: 0.9, Alpha1: 0.2, Life: 1.0, Spin: 20, Count: 1 }),
        stage('AtomArrow', 'AtomWave', '5FC2FF', 1.05, 1.0,
          { Windup: 0.1, Charge: 0.2, Release: 0.4, Impact: 0.2, Settle: 0.2, Size0: 0.45, Size1: 0.9, Alpha0: 0.9, Alpha1: 0.2, Life: 1.1, Spin: 20, Count: 1 }),
        stage('DetailedWaterSpout', 'AtomWave', '8FD8FF', 1.15, 1.05,
          { Windup: 0.1, Charge: 0.25, Release: 0.45, Impact: 0.25, Settle: 0.2, Size0: 0.5, Size1: 1.0, Alpha0: 0.95, Alpha1: 0.2, Life: 1.2, Spin: 25, Count: 1 })
      ]
    };
    return { meta: { fltOrder: Object.keys(FLT) }, entries: [e1, e2] };
  }

  function stageDerived(entry, stageIdx) {
    // stageIdx: 0..2
    var st = entry.stages && entry.stages[stageIdx];
    if (!st) return null;
    var tier = Number(entry.tier) || 0;
    var scaleRaw = Number(st.scale); if (!isFinite(scaleRaw) || scaleRaw <= 0) scaleRaw = 1;
    var tmul = Number(st.tmul); if (!isFinite(tmul) || tmul <= 0) tmul = 1;

    var windup = fltNum(st, FLT.Windup), charge = fltNum(st, FLT.Charge),
      release = fltNum(st, FLT.Release), impact = fltNum(st, FLT.Impact);
    var size0 = fltNum(st, FLT.Size0), size1 = fltNum(st, FLT.Size1);
    var a0 = clamp01(fltNum(st, FLT.Alpha0)), a1 = clamp01(fltNum(st, FLT.Alpha1));
    var lifeRaw = fltNum(st, FLT.Life), spin = fltNum(st, FLT.Spin);
    var count = Math.max(1, Math.round(fltNum(st, FLT.Count)));

    // DESIGN §2.2 公式（照搬系数）
    var scale = scaleRaw * tierScale(tier) * SCALE_BOOST;
    var s0 = Math.max(0.04, size0 * scale);
    var s1 = Math.max(0.08, size1 * scale);
    var life = Math.max(0.12, lifeRaw * tmul);
    var lead = (windup + charge) * tmul;
    var impactDelay = (windup + charge + release) * tmul;

    return {
      entry: entry, stage: st, tier: tier,
      tint: parseRgb(st.rgb), tmul: tmul,
      windup: windup, charge: charge, release: release, impact: impact,
      scale: scale, s0: s0, s1: s1, life: life, lead: lead, impactDelay: impactDelay,
      a0: a0, a1: a1, spin: spin, count: clamp(count, 1, 6),
      art: st.art, sub: st.sub, extra: Array.isArray(st.extra) ? st.extra : []
    };
  }

  /* =====================================================================
   * 5. Actor 模型与 Pattern 编排（DESIGN §3，系数照抄 AbilityCodexFx.cs）
   * =================================================================== */
  function makeActor(o) {
    return {
      art: o.art, shape: resolveShape(o.art),
      x: o.x || 0, y: o.y || 0, vx: o.vx || 0, vy: o.vy || 0,
      delay: o.delay || 0, life: o.life || 0.5,
      s0: o.s0, s1: o.s1, env: o.env || 'env',
      a0: o.a0, a1: o.a1, spin: o.spin || 0, rot0: o.rot0 || 0,
      seed: o.seed || 1
    };
  }

  // Burst 通用子过程（SpawnBurst）
  function pushBurst(list, d, art, s0, s1, life, delay, a0, a1, spin, count, env) {
    for (var i = 0; i < count; i++) {
      var ang = (i / count) * Math.PI * 2;
      var radial = { x: Math.cos(ang), y: Math.sin(ang) };
      var off = count > 1 ? radial.x * (s1 * 0.35) : 0;
      var offY = count > 1 ? radial.y * (s1 * 0.35) : 0;
      var vx = 0, vy = 0;
      if (count > 1) { vx = radial.x * (1.2 + s1 * 0.35); vy = radial.y * (1.2 + s1 * 0.35); }
      else { vy = 0.35; } // 单粒子小幅上浮
      list.push(makeActor({
        art: art, x: off, y: offY, vx: vx, vy: vy,
        delay: delay + i * 0.02, life: life,
        s0: s0 * (1 + 0.06 * i), s1: s1,
        env: env || 'env', a0: a0, a1: a1,
        spin: (i & 1) === 0 ? spin : -spin, seed: i + 1
      }));
    }
  }

  // 附加件 Extras（SpawnExtras：最多 4，延后 lead+i*0.05）
  function pushExtras(list, d) {
    var n = Math.min(4, d.extra.length);
    for (var i = 0; i < n; i++) {
      list.push(makeActor({
        art: d.extra[i], x: 0, y: 0,
        delay: d.lead + i * 0.05, life: 0.55 * d.tmul,
        s0: d.s1 * (0.22 + 0.06 * i), s1: d.s1 * (0.9 + 0.15 * i),
        env: 'fade', a0: 0.75, a1: 0,
        spin: (i & 1) === 0 ? 18 : -18, seed: 100 + i
      }));
    }
  }

  // 编排入口：按 pattern 分派十类（默认 Burst）
  function buildActors(d) {
    var list = [];
    var p = String(d.entry.pattern || '').toLowerCase();
    var art = d.art, sub = d.sub;

    switch (p) {
      case 'projectile': buildProjectile(list, d, art, sub); break;
      case 'field': buildField(list, d, art, sub); break;
      case 'summon': buildSummon(list, d, art, sub); break;
      case 'attach': buildAttach(list, d, art, sub); break;
      case 'buff': buildBuff(list, d, art, sub); break;
      case 'wave': buildWave(list, d, art, sub); break;
      case 'beam': buildBeam(list, d, art, sub); break;
      case 'chain': buildChain(list, d, art, sub); break;
      case 'slash': buildSlash(list, d, art, sub); break;
      case 'burst':
      default: buildBurst(list, d, art, sub); break;
    }
    pushExtras(list, d);
    return list;
  }

  // Burst（默认）
  function buildBurst(list, d, art, sub) {
    pushBurst(list, d, art, d.s0, d.s1, d.life, d.impactDelay, d.a0, d.a1, d.spin, d.count, 'env');
    if (sub) {
      // SubArt 件延后 Release*tmul*0.15，缩放 0.8/0.65，寿命*0.9，反向自旋
      pushBurst(list, d, sub, d.s0 * 0.8, d.s1 * 0.65, d.life * 0.9,
        d.impactDelay + d.release * d.tmul * 0.15, d.a0 * 0.85, d.a1, -d.spin, 1, 'env');
    }
  }

  // Projectile：from 起手偏移 (0,0.25)，方向归一；命中点补 1 Burst
  function buildProjectile(list, d, art, sub) {
    var flight = Math.max(0.12, d.release * d.tmul);
    var from = { x: 0, y: -0.25 };
    var target = { x: 0, y: 0 };
    var dx = target.x - from.x, dy = target.y - from.y;
    var dist = Math.sqrt(dx * dx + dy * dy);
    var dir = dist > 0.0001 ? { x: dx / dist, y: dy / dist } : { x: 1, y: 0 };
    var speed = clamp(dist / flight, 2, 18);
    var flightLife = Math.min(d.life, flight);
    var ang = Math.atan2(dir.y, dir.x) * 180 / Math.PI;

    list.push(makeActor({
      art: art, x: from.x, y: from.y, vx: dir.x * speed, vy: dir.y * speed,
      delay: d.lead, life: flightLife, s0: d.s0, s1: d.s1,
      env: 'env', a0: d.a0, a1: d.a1, spin: d.spin, rot0: ang, seed: 1
    }));
    // 命中点补 1 个 Burst
    pushBurst(list, d, art, d.s0 * 0.9, d.s1, d.life * 0.8, d.lead + flight, d.a0, d.a1, d.spin, 1, 'env');
  }

  // Field：主件驻留 life；副件延迟 life*0.1，缩放 0.6/0.7，寿命*0.8，反向自旋
  function buildField(list, d, art, sub) {
    list.push(makeActor({
      art: art, x: 0, y: 0, delay: d.lead, life: d.life,
      s0: d.s0, s1: d.s1, env: 'env', a0: d.a0, a1: d.a1, spin: d.spin, seed: 1
    }));
    if (sub) {
      list.push(makeActor({
        art: sub, x: 0, y: 0.1, delay: d.lead + d.life * 0.1, life: d.life * 0.8,
        s0: d.s0 * 0.6, s1: d.s1 * 0.7, env: 'fade', a0: d.a0 * 0.8, a1: d.a1,
        spin: -d.spin, seed: 2
      }));
    }
  }

  // Summon：双环 → 光柱 → 2 Burst
  function buildSummon(list, d, art, sub) {
    var ringArt = art; // 占位：原版环取 HandRuneRing，缺省回落主图
    for (var i = 0; i < 2; i++) {
      list.push(makeActor({
        art: ringArt, x: 0, y: 0, delay: d.lead + i * 0.05,
        life: d.life * (0.92 - i * 0.12),
        s0: d.s0 * (0.85 + i * 0.32), s1: d.s1 * (0.95 + i * 0.28),
        env: 'fade', a0: d.a0 * (0.90 - i * 0.20), a1: d.a1,
        spin: (i === 0 ? 1 : -1) * (d.spin + 18), seed: 10 + i
      }));
    }
    var pillarArt = sub || art;
    list.push(makeActor({
      art: pillarArt, x: 0, y: 0, delay: d.lead + 0.06, life: d.life * 0.75,
      s0: d.s1 * 0.24, s1: d.s0 * 0.42, env: 'fade',
      a0: d.a0 * 0.75, a1: d.a1, spin: d.spin * 0.5, seed: 20
    }));
    pushBurst(list, d, sub || art, d.s0 * 0.72, d.s1 * 0.88, d.life, d.lead + 0.12, d.a0, d.a1, d.spin, 2, 'env');
  }

  // Attach：贴附偏移 (0,0.3)；2 跳环延迟 life*(0.22+i*0.34)，α 到 0
  function buildAttach(list, d, art, sub) {
    list.push(makeActor({
      art: art, x: 0, y: 0.3, delay: d.lead, life: d.life,
      s0: d.s1 * 0.35, s1: d.s1 * 0.55, env: 'env', a0: d.a0, a1: d.a1,
      spin: d.spin, seed: 1
    }));
    for (var i = 0; i < 2; i++) {
      list.push(makeActor({
        art: art, x: 0, y: 0.3, delay: d.lead + d.life * (0.22 + i * 0.34),
        life: d.life * 0.30, s0: d.s1 * 0.30, s1: d.s1 * 0.62,
        env: 'fade', a0: d.a0 * 0.55, a1: 0, spin: 0, seed: 30 + i
      }));
    }
  }

  // Buff：主件跟随偏移 (0,0.2)；3 环绕光点相位 120°；底环驻留
  function buildBuff(list, d, art, sub) {
    list.push(makeActor({
      art: art, x: 0, y: 0.2, delay: d.lead, life: d.life,
      s0: d.s0, s1: d.s1, env: 'env', a0: d.a0, a1: d.a1, spin: d.spin, seed: 1
    }));
    for (var i = 0; i < 3; i++) {
      var a = i * Math.PI * 2 / 3;
      var offX = Math.cos(a) * d.s1 * 0.52;
      var offY = 0.16 + Math.sin(a) * 0.10;
      list.push(makeActor({
        art: art, x: offX, y: 0.2 + offY, delay: d.lead + i * 0.055,
        life: d.life * 0.92, s0: d.s1 * 0.16, s1: d.s1 * 0.04,
        env: 'fade', a0: d.a0 * 0.85, a1: 0, spin: 110 + i * 45, seed: 40 + i
      }));
    }
    list.push(makeActor({
      art: art, x: 0, y: 0.2, delay: d.lead, life: d.life * 0.85,
      s0: d.s0 * 0.55, s1: d.s1 * 0.95, env: 'fade', a0: d.a0 * 0.5, a1: 0,
      spin: 0, seed: 50
    }));
  }

  // Wave：3 圈延迟 i*0.085；补 1 Burst
  function buildWave(list, d, art, sub) {
    for (var i = 0; i < 3; i++) {
      list.push(makeActor({
        art: art, x: 0, y: 0, delay: d.impactDelay + i * 0.085,
        life: d.life * (1 + i * 0.16),
        s0: d.s0 * (0.55 + i * 0.24), s1: d.s1 * (0.72 + i * 0.24),
        env: 'fade', a0: Math.min(1, d.a0 * (0.95 - i * 0.18) + 0.05), a1: d.a1,
        spin: 0, seed: 60 + i
      }));
    }
    pushBurst(list, d, art, d.s0 * 0.8, d.s1 * 0.85, d.life, d.impactDelay, d.a0, d.a1, d.spin, 1, 'env');
  }

  // Beam：from→to 直线，线宽比 0.14；核心件缩放 dist*0.8 / s1*0.5；命中 Burst
  function buildBeam(list, d, art, sub) {
    var from = { x: 0, y: -0.25 }, target = { x: 0, y: 0 };
    var dx = target.x - from.x, dy = target.y - from.y;
    var dist = Math.sqrt(dx * dx + dy * dy);
    var ang = dist > 0.0001 ? Math.atan2(dy, dx) : 0;
    var beamLife = Math.max(0.18, (d.release + d.impact) * d.tmul);
    var mid = { x: (from.x + target.x) / 2, y: (from.y + target.y) / 2 };

    // 线件（占位以细长矩形表达，线宽比 0.14 作用于宽度）
    list.push(makeActor({
      art: art, x: mid.x, y: mid.y, delay: d.lead, life: beamLife,
      s0: dist, s1: dist, env: 'fade', a0: d.a0, a1: d.a1, spin: 0,
      rot0: ang * 180 / Math.PI, seed: 1, beamWidth: 0.14
    }));
    list.push(makeActor({
      art: art, x: mid.x, y: mid.y, delay: d.lead, life: beamLife,
      s0: dist * 0.8, s1: d.s1 * 0.5, env: 'fade',
      a0: Math.min(1, d.a0 + 0.1), a1: d.a1, spin: 0,
      rot0: ang * 180 / Math.PI, seed: 2
    }));
    pushBurst(list, d, art, d.s0, d.s1, d.life, d.lead + beamLife * 0.6, d.a0, d.a1, d.spin, 1, 'env');
  }

  // Chain：Count 段折线，段中点/段角，延迟 i*0.02；命中 Burst
  function buildChain(list, d, art, sub) {
    var count = Math.max(1, Math.round(fltNum(d.stage, FLT.Count)));
    var from = { x: 0, y: -0.25 }, target = { x: 0, y: 0 };
    var chainLife = Math.max(0.18, (d.release + d.impact) * d.tmul);
    for (var i = 0; i < count; i++) {
      var t0 = i / count, t1 = (i + 1) / count;
      var mx = from.x + (target.x - from.x) * (t0 + t1) / 2;
      var my = from.y + (target.y - from.y) * (t0 + t1) / 2;
      // 折线节点横向抖动（占位，jitter 幅度 s1*0.12）
      var jitter = (i % 2 === 0 ? 1 : -1) * d.s1 * 0.12;
      mx += jitter;
      var segAng = Math.atan2(target.y - from.y, target.x - from.x) * 180 / Math.PI + (i % 2 === 0 ? 12 : -12);
      list.push(makeActor({
        art: art, x: mx, y: my, delay: d.lead + i * 0.02, life: chainLife,
        s0: d.s0, s1: d.s1, env: 'fade', a0: d.a0, a1: d.a1, spin: 0,
        rot0: segAng, seed: 70 + i
      }));
    }
    pushBurst(list, d, art, d.s0, d.s1, d.life, d.lead + chainLife * 0.6, d.a0, d.a1, d.spin, 1, 'env');
  }

  // Slash：3 弧延迟 i*0.05，角 ang+(i-1)*16°；命中 Burst
  function buildSlash(list, d, art, sub) {
    var from = { x: 0, y: 0 }, target = { x: 0, y: 0 };
    var ang = 0; // 无 Actor 方位信息，占位方向角 0
    for (var i = 0; i < 3; i++) {
      list.push(makeActor({
        art: art, x: target.x, y: target.y, delay: d.lead + i * 0.05,
        life: d.life * (1 - i * 0.10),
        s0: d.s0 * (0.90 + i * 0.07), s1: d.s1 * (0.92 + i * 0.06),
        env: 'env', a0: d.a0 * (1 - i * 0.15), a1: d.a1,
        spin: d.spin * (i === 2 ? 1.4 : 1),
        rot0: ang + (i - 1) * 16, seed: 80 + i
      }));
    }
    pushBurst(list, d, art, d.s0 * 0.8, d.s1 * 0.85, d.life, d.lead, d.a0, d.a1, d.spin, 1, 'env');
  }

  /* =====================================================================
   * 6. 信封颜色（DESIGN §2.2）
   *    Envelope: clear(α0=0)→mid(α0)→hi(rgb*0.55+0.45, α0)→mid→end(α1)
   *    Fade:     clear→mid(α0)→end(α1)
   * =================================================================== */
  function lerp(a, b, t) { return a + (b - a) * t; }

  function envelopeColor(env, tint, a0, a1, t) {
    var hi = {
      r: Math.min(1, tint.r * 0.55 + 0.45),
      g: Math.min(1, tint.g * 0.55 + 0.45),
      b: Math.min(1, tint.b * 0.55 + 0.45)
    };
    if (t <= 0) return { r: tint.r, g: tint.g, b: tint.b, a: 0 };
    if (t >= 1) return { r: tint.r, g: tint.g, b: tint.b, a: a1 };

    if (env === 'fade') {
      if (t < 0.5) {
        var k = t / 0.5;
        return { r: tint.r, g: tint.g, b: tint.b, a: lerp(0, a0, k) };
      }
      var k2 = (t - 0.5) / 0.5;
      return { r: tint.r, g: tint.g, b: tint.b, a: lerp(a0, a1, k2) };
    }
    // Envelope 五段：clear → mid → hi → mid → end
    if (t < 0.25) {
      var k1 = t / 0.25;
      return { r: tint.r, g: tint.g, b: tint.b, a: lerp(0, a0, k1) };
    }
    if (t < 0.5) {
      var k3 = (t - 0.25) / 0.25;
      return { r: lerp(tint.r, hi.r, k3), g: lerp(tint.g, hi.g, k3), b: lerp(tint.b, hi.b, k3), a: a0 };
    }
    if (t < 0.75) {
      var k4 = (t - 0.5) / 0.25;
      return { r: lerp(hi.r, tint.r, k4), g: lerp(hi.g, tint.g, k4), b: lerp(hi.b, tint.b, k4), a: a0 };
    }
    var k5 = (t - 0.75) / 0.25;
    return { r: tint.r, g: tint.g, b: tint.b, a: lerp(a0, a1, k5) };
  }

  /* =====================================================================
   * 7. 占位几何绘制（DESIGN §4；不追求像素一致）
   * =================================================================== */
  function mulberry32(seed) {
    var a = seed >>> 0;
    return function () {
      a |= 0; a = (a + 0x6D2B79F5) | 0;
      var t = Math.imul(a ^ (a >>> 15), 1 | a);
      t = (t + Math.imul(t ^ (t >>> 7), 61 | t)) ^ t;
      return ((t ^ (t >>> 14)) >>> 0) / 4294967296;
    };
  }

  function rgba(c) {
    return 'rgba(' + Math.round(c.r * 255) + ',' + Math.round(c.g * 255) + ',' +
      Math.round(c.b * 255) + ',' + c.a.toFixed(3) + ')';
  }

  function drawShape(ctx, cls, variant, R, t, color, rotDeg, seed) {
    if (R <= 0.5 || color.a <= 0.004) return;
    ctx.save();
    ctx.rotate(rotDeg * Math.PI / 180);
    ctx.strokeStyle = rgba(color);
    ctx.fillStyle = rgba(color);
    ctx.lineWidth = Math.max(1, R * 0.08);

    switch (cls) {
      case 'RING': drawRing(ctx, variant, R, color); break;
      case 'ARC': drawArc(ctx, variant, R, color); break;
      case 'ORB': drawOrb(ctx, variant, R, color, seed); break;
      case 'PILLAR': drawPillar(ctx, R, color); break;
      case 'CHAIN': drawChain(ctx, variant, R, color, seed); break;
      case 'PETAL': drawPetal(ctx, R, color); break;
      case 'STAR': drawStar(ctx, variant, R, color, seed); break;
      case 'RIPPLE': drawRipple(ctx, variant, R, color, t); break;
      case 'HOURGLASS': drawHourglass(ctx, variant, R, color); break;
      default: drawRing(ctx, 'mandal', R, color);
    }
    ctx.restore();
  }

  function drawRing(ctx, variant, R, color) {
    // 同心圆 + 径向刻度
    ctx.beginPath(); ctx.arc(0, 0, R, 0, Math.PI * 2); ctx.stroke();
    ctx.beginPath(); ctx.arc(0, 0, R * 0.6, 0, Math.PI * 2); ctx.stroke();
    var ticks = variant === 'wheel' || variant === 'mandal' ? 24 : 12;
    ctx.lineWidth = Math.max(1, R * 0.05);
    for (var i = 0; i < ticks; i++) {
      var a = i / ticks * Math.PI * 2;
      ctx.beginPath();
      ctx.moveTo(Math.cos(a) * R * 0.72, Math.sin(a) * R * 0.72);
      ctx.lineTo(Math.cos(a) * R * 0.92, Math.sin(a) * R * 0.92);
      ctx.stroke();
    }
    if (variant === 'eye') {
      ctx.beginPath(); ctx.arc(0, 0, R * 0.25, 0, Math.PI * 2); ctx.fill();
    }
  }

  function drawArc(ctx, variant, R, color) {
    // 扇弧（刃 / 月牙 / 箭 / 飞轮）
    var span = variant === 'crescent' ? Math.PI * 0.9 : Math.PI * 1.1;
    var start = -span / 2;
    ctx.beginPath(); ctx.arc(0, 0, R, start, start + span); ctx.stroke();
    ctx.beginPath(); ctx.arc(0, 0, R * 0.7, start, start + span); ctx.stroke();
    if (variant === 'blade' || variant === 'blades' || variant === 'arrow') {
      ctx.beginPath();
      ctx.moveTo(-R, 0); ctx.lineTo(R * 0.8, 0);
      ctx.moveTo(R * 0.4, -R * 0.18); ctx.lineTo(R, 0); ctx.lineTo(R * 0.4, R * 0.18);
      ctx.stroke();
    }
    if (variant === 'disc') {
      for (var i = 0; i < 4; i++) {
        ctx.save(); ctx.rotate(i * Math.PI / 2);
        ctx.beginPath(); ctx.ellipse(R * 0.5, 0, R * 0.36, R * 0.14, 0, 0, Math.PI * 2); ctx.stroke();
        ctx.restore();
      }
    }
  }

  function drawOrb(ctx, variant, R, color, seed) {
    // 填充圆 + 边缘噪声点
    ctx.beginPath(); ctx.arc(0, 0, R * 0.8, 0, Math.PI * 2);
    ctx.fillStyle = rgba({ r: color.r, g: color.g, b: color.b, a: color.a * 0.85 });
    ctx.fill();
    var rnd = mulberry32(seed * 7919);
    var n = variant === 'mist' || variant === 'smoke' || variant === 'spore' ? 10 : 7;
    for (var i = 0; i < n; i++) {
      var a = rnd() * Math.PI * 2, rr = R * (0.7 + rnd() * 0.3);
      ctx.beginPath(); ctx.arc(Math.cos(a) * rr, Math.sin(a) * rr, R * 0.12 * rnd(), 0, Math.PI * 2);
      ctx.fillStyle = rgba({ r: color.r, g: color.g, b: color.b, a: color.a * 0.6 });
      ctx.fill();
    }
    if (variant === 'wisp') {
      ctx.beginPath(); ctx.moveTo(0, -R * 0.9); ctx.lineTo(R * 0.15, R * 0.6); ctx.stroke();
    }
  }

  function drawPillar(ctx, R, color) {
    // 竖矩形 + 渐变
    var w = R * 0.5, h = R * 1.8;
    var grad = ctx.createLinearGradient(0, -h / 2, 0, h / 2);
    grad.addColorStop(0, rgba({ r: color.r, g: color.g, b: color.b, a: color.a * 0.15 }));
    grad.addColorStop(0.5, rgba({ r: color.r, g: color.g, b: color.b, a: color.a * 0.8 }));
    grad.addColorStop(1, rgba({ r: color.r, g: color.g, b: color.b, a: color.a * 0.15 }));
    ctx.fillStyle = grad;
    ctx.fillRect(-w / 2, -h / 2, w, h);
    ctx.beginPath(); ctx.ellipse(0, h / 2, w * 0.8, R * 0.16, 0, 0, Math.PI * 2); ctx.fill();
  }

  function drawChain(ctx, variant, R, color, seed) {
    // 折线 + 节点
    var pts;
    if (variant === 'beam') {
      pts = [[-R, 0], [R, 0]];
    } else {
      var rnd = mulberry32(seed * 131);
      pts = [];
      for (var i = 0; i < 4; i++) {
        pts.push([-R + (2 * R * i) / 3, (rnd() - 0.5) * R * 0.5]);
      }
    }
    ctx.beginPath();
    ctx.moveTo(pts[0][0], pts[0][1]);
    for (var j = 1; j < pts.length; j++) ctx.lineTo(pts[j][0], pts[j][1]);
    ctx.stroke();
    for (var k = 0; k < pts.length; k++) {
      ctx.beginPath(); ctx.arc(pts[k][0], pts[k][1], R * 0.12, 0, Math.PI * 2); ctx.fill();
    }
  }

  function drawPetal(ctx, R, color) {
    var petals = 8;
    for (var i = 0; i < petals; i++) {
      ctx.save(); ctx.rotate(i * Math.PI * 2 / petals);
      ctx.beginPath();
      ctx.ellipse(R * 0.55, 0, R * 0.45, R * 0.18, 0, 0, Math.PI * 2);
      ctx.fillStyle = rgba({ r: color.r, g: color.g, b: color.b, a: color.a * 0.7 });
      ctx.fill();
      ctx.restore();
    }
    ctx.beginPath(); ctx.arc(0, 0, R * 0.22, 0, Math.PI * 2); ctx.fill();
  }

  function drawStar(ctx, variant, R, color, seed) {
    var rnd = mulberry32(seed * 313);
    var n = variant === 'spark' || variant === 'burst' ? 8 : 10;
    for (var i = 0; i < n; i++) {
      var a = rnd() * Math.PI * 2, rr = R * (0.3 + rnd() * 0.7);
      ctx.beginPath(); ctx.arc(Math.cos(a) * rr, Math.sin(a) * rr, R * 0.1 * rnd(), 0, Math.PI * 2);
      ctx.fillStyle = rgba(color); ctx.fill();
    }
    ctx.beginPath(); ctx.arc(0, 0, R * 0.18, 0, Math.PI * 2); ctx.fill();
    if (variant === 'burst' || variant === 'spark') {
      for (var s = 0; s < 4; s++) {
        ctx.save(); ctx.rotate(s * Math.PI / 2);
        ctx.beginPath(); ctx.moveTo(0, 0); ctx.lineTo(R * 0.9, 0); ctx.stroke();
        ctx.restore();
      }
    }
  }

  function drawRipple(ctx, variant, R, color, t) {
    // 扩散环：半径随生命周期外扩
    var grow = 0.5 + 0.5 * (t || 0);
    for (var i = 0; i < 3; i++) {
      var rr = R * (0.4 + 0.3 * i) * grow;
      ctx.beginPath(); ctx.arc(0, 0, rr, 0, Math.PI * 2);
      ctx.strokeStyle = rgba({ r: color.r, g: color.g, b: color.b, a: color.a * (0.8 - 0.2 * i) });
      ctx.stroke();
    }
  }

  function drawHourglass(ctx, variant, R, color) {
    // 扇形 + 指针占位
    ctx.beginPath(); ctx.arc(0, 0, R, 0, Math.PI * 2); ctx.stroke();
    ctx.beginPath();
    ctx.moveTo(-R * 0.5, -R * 0.6); ctx.lineTo(R * 0.5, -R * 0.6);
    ctx.lineTo(-R * 0.5, R * 0.6); ctx.lineTo(R * 0.5, R * 0.6);
    ctx.closePath(); ctx.stroke();
    ctx.beginPath(); ctx.moveTo(0, 0); ctx.lineTo(R * 0.5, -R * 0.3); ctx.stroke();
    ctx.beginPath(); ctx.moveTo(0, 0); ctx.lineTo(-R * 0.3, R * 0.2); ctx.stroke();
  }

  /* =====================================================================
   * 8. 渲染器：一个画布对应一条 derived 规格
   * =================================================================== */
  function Checkerboard(ctx, w, h) {
    var cell = 16;
    ctx.fillStyle = '#2b2b2e'; ctx.fillRect(0, 0, w, h);
    ctx.fillStyle = '#333337';
    for (var y = 0; y < h; y += cell) {
      for (var x = 0; x < w; x += cell) {
        if ((((x / cell) | 0) + ((y / cell) | 0)) % 2 === 0) ctx.fillRect(x, y, cell, cell);
      }
    }
  }

  function Renderer(canvas) {
    this.canvas = canvas;
    this.ctx = canvas.getContext('2d');
    this.actors = [];
    this.clip = 1;
    this.d = null;
  }

  Renderer.prototype.setEntry = function (entry, stageIdx) {
    this.d = stageDerived(entry, stageIdx);
    this.actors = this.d ? buildActors(this.d) : [];
    var maxEnd = 0;
    for (var i = 0; i < this.actors.length; i++) {
      var a = this.actors[i];
      maxEnd = Math.max(maxEnd, a.delay + a.life);
    }
    this.clip = Math.max(0.4, maxEnd + 0.15);
  };

  Renderer.prototype.draw = function (now) {
    var ctx = this.ctx, canvas = this.canvas;
    var w = canvas.width, h = canvas.height;
    Checkerboard(ctx, w, h);
    if (!this.d) return;

    var cx = w / 2, cy = h / 2;
    var unit = Math.min(w, h) * 0.16;

    for (var i = 0; i < this.actors.length; i++) {
      var a = this.actors[i];
      var local = now - a.delay;
      if (local < 0 || local > a.life) continue;
      var t = clamp(local / a.life, 0, 1);
      var col = envelopeColor(a.env, this.d.tint, a.a0, a.a1, t);
      var rad = lerp(a.s0, a.s1, t) * unit;
      var px = cx + (a.x + a.vx * local) * unit;
      var py = cy - (a.y + a.vy * local) * unit; // 世界 +y 向上，画布 -y 向上
      var rot = a.rot0 + a.spin * local;

      ctx.save();
      ctx.translate(px, py);
      if (a.beamWidth) {
        // Beam 线件：细长矩形，线宽比 0.14
        ctx.rotate(a.rot0 * Math.PI / 180);
        ctx.fillStyle = rgba({ r: col.r, g: col.g, b: col.b, a: col.a * 0.8 });
        var len = rad, bw = rad * a.beamWidth;
        ctx.fillRect(-len / 2, -bw / 2, len, bw);
        ctx.restore();
        continue;
      }

      // 平移必须保留到 drawShape 调用之后；drawShape 内部自行 save/rotate/restore。
      drawShape(ctx, a.shape[0], a.shape[1], rad, t, col, rot, a.seed);
      ctx.restore();
    }
  };

  /* =====================================================================
   * 9. UI 状态与交互
   * =================================================================== */
  var state = {
    entries: [],
    selectedId: null,
    stage: 1,            // 1/2/3
    playing: true,
    loop: true,
    speed: 1,
    compare: false,
    clock: 0,
    lastTs: 0,
    recordChunks: []
  };

  var els = {};
  var mainRenderer, compareRenderers = [];

  function $(id) { return document.getElementById(id); }

  function currentEntry() {
    for (var i = 0; i < state.entries.length; i++) {
      if (state.entries[i].id === state.selectedId) return state.entries[i];
    }
    return state.entries[0] || null;
  }

  function refreshList() {
    var q = (els.search.value || '').trim().toLowerCase();
    var series = els.seriesFilter.value;
    var frag = document.createDocumentFragment();
    state.entries.forEach(function (en) {
      if (series && en.seriesEn !== series) return;
      if (q) {
        var hay = (en.name + ' ' + en.num + ' ' + en.id + ' ' + en.pattern).toLowerCase();
        if (hay.indexOf(q) < 0) return;
      }
      var li = document.createElement('div');
      li.className = 'entry-item' + (en.id === state.selectedId ? ' active' : '');
      li.innerHTML = '<span class="ei-name"></span><span class="ei-meta"></span>';
      li.querySelector('.ei-name').textContent = en.name || en.id;
      li.querySelector('.ei-meta').textContent =
        (en.num || '') + ' · T' + (en.tier != null ? en.tier : '?') + ' · ' + (en.pattern || '?');
      li.addEventListener('click', function () {
        state.selectedId = en.id;
        state.clock = 0;
        refreshList(); refreshInfo(); refreshRenderers();
      });
      frag.appendChild(li);
    });
    els.list.innerHTML = '';
    els.list.appendChild(frag);
  }

  function refreshSeriesFilter() {
    var seriesSeen = {};
    state.entries.forEach(function (e) { seriesSeen[e.seriesEn || e.series] = true; });
    var cur = els.seriesFilter.value;
    els.seriesFilter.innerHTML = '<option value="">全部系别（MVP 仅 Element 落盘）</option>';
    Object.keys(seriesSeen).sort().forEach(function (s) {
      var opt = document.createElement('option');
      opt.value = s; opt.textContent = s;
      els.seriesFilter.appendChild(opt);
    });
    els.seriesFilter.value = cur && seriesSeen[cur] ? cur : '';
  }

  function refreshInfo() {
    var en = currentEntry();
    if (!en) { els.info.innerHTML = '<span>无条目</span>'; return; }
    var st = en.stages && en.stages[state.stage - 1];
    function row(k, v) { return '<div class="info-row"><span class="ik">' + k + '</span><span class="iv"></span></div>'; }
    var html = '';
    html += row('条目', (en.name || '') + '（' + (en.num || en.id) + '）');
    html += row('段位', state.stage + ' / 3');
    html += row('Pattern', en.pattern || '?');
    html += row('Tier', en.tier != null ? en.tier : '?');
    if (st) {
      html += row('Art', st.art || '—');
      html += row('Sub', st.sub || '—');
      html += row('Extra', (st.extra && st.extra.length) ? st.extra.join(' | ') : '—');
      html += row('Rgb', st.rgb || '—');
    } else {
      html += row('Stage', '缺段数据');
    }
    els.info.innerHTML = html;
    // 回填文本（防 HTML 注入）
    var rows = els.info.querySelectorAll('.info-row');
    var vals = [
      en.name ? en.name + '（' + (en.num || en.id) + '）' : en.id,
      state.stage + ' / 3',
      en.pattern || '?',
      en.tier != null ? String(en.tier) : '?',
      st ? (st.art || '—') : '—',
      st ? (st.sub || '—') : '—',
      st ? ((st.extra && st.extra.length) ? st.extra.join(' | ') : '—') : '—',
      st ? (st.rgb || '—') : '—'
    ];
    rows.forEach(function (r, i) { if (vals[i] !== undefined) r.querySelector('.iv').textContent = vals[i]; });
  }

  function refreshRenderers() {
    var en = currentEntry();
    mainRenderer.setEntry(en, state.stage - 1);
    compareRenderers.forEach(function (r, i) { r.setEntry(en, i); });
  }

  function resizeCanvases() {
    function fit(cv) {
      var rect = cv.getBoundingClientRect();
      cv.width = Math.max(200, Math.floor(rect.width));
      cv.height = Math.max(160, Math.floor(rect.height));
    }
    fit(els.canvas);
    compareRenderers.forEach(function (r) { fit(r.canvas); });
  }

  /* ---------------- 主循环 ---------------- */
  function tick(ts) {
    if (!state.lastTs) state.lastTs = ts;
    var dt = (ts - state.lastTs) / 1000;
    state.lastTs = ts;
    if (state.playing) {
      state.clock += dt * state.speed;
      var clip = mainRenderer.clip || 1;
      if (state.loop) {
        if (state.clock > clip) state.clock -= clip;
      } else if (state.clock > clip) {
        state.clock = clip;
        state.playing = false;
        updatePlayBtn();
      }
    }
    mainRenderer.draw(state.clock);
    compareRenderers.forEach(function (r) { r.draw(state.clock); });
    requestAnimationFrame(tick);
  }

  function updatePlayBtn() {
    els.playBtn.textContent = state.playing ? '暂停' : '播放';
  }

  /* ---------------- WebM 导出（MediaRecorder + captureStream） ---------------- */
  var recorder = null, recordBlobs = [];

  function startRecording() {
    var stream = els.canvas.captureStream(60);
    var mimeCandidates = ['video/webm;codecs=vp9', 'video/webm;codecs=vp8', 'video/webm'];
    var mime = mimeCandidates.filter(function (m) { return window.MediaRecorder && MediaRecorder.isTypeSupported(m); })[0];
    recorder = new MediaRecorder(stream, mime ? { mimeType: mime, videoBitsPerSecond: 4_000_000 } : undefined);
    recordBlobs = [];
    recorder.ondataavailable = function (e) { if (e.data && e.data.size) recordBlobs.push(e.data); };
    recorder.onstop = function () {
      var blob = new Blob(recordBlobs, { type: 'video/webm' });
      var url = URL.createObjectURL(blob);
      var a = document.createElement('a');
      a.href = url;
      var en = currentEntry();
      a.download = (en ? en.id : 'fx') + '_stage' + state.stage + '.webm';
      document.body.appendChild(a); a.click(); a.remove();
      setTimeout(function () { URL.revokeObjectURL(url); }, 1000);
    };
    recorder.start();
    els.recordBtn.textContent = '停止录制';
  }

  function stopRecording() {
    if (recorder && recorder.state !== 'inactive') recorder.stop();
    recorder = null;
    els.recordBtn.textContent = '录制 WebM';
  }

  /* ---------------- 控件绑定 ---------------- */
  function bindUI() {
    els.seriesFilter = $('seriesFilter');
    els.search = $('search');
    els.list = $('entryList');
    els.info = $('infoBar');
    els.canvas = $('mainCanvas');
    els.playBtn = $('playBtn');
    els.stepBtn = $('stepBtn');
    els.loopChk = $('loopChk');
    els.speedSel = $('speedSel');
    els.compareChk = $('compareChk');
    els.recordBtn = $('recordBtn');
    els.stageBtns = [$('stage1'), $('stage2'), $('stage3')];
    els.compareArea = $('compareArea');
    els.compareCanvases = [$('cmp1'), $('cmp2'), $('cmp3')];
    els.aboutList = $('aboutList');

    mainRenderer = new Renderer(els.canvas);
    compareRenderers = els.compareCanvases.map(function (cv) { return new Renderer(cv); });

    els.seriesFilter.addEventListener('change', refreshList);
    els.search.addEventListener('input', refreshList);

    els.stageBtns.forEach(function (btn, i) {
      btn.addEventListener('click', function () {
        state.stage = i + 1; state.clock = 0;
        refreshStageBtns(); refreshInfo(); refreshRenderers();
      });
    });

    els.playBtn.addEventListener('click', function () {
      state.playing = !state.playing; state.lastTs = 0; updatePlayBtn();
    });
    els.stepBtn.addEventListener('click', function () {
      state.playing = false; updatePlayBtn();
      state.clock += 1 / 30;
      var clip = mainRenderer.clip || 1;
      if (state.clock > clip) state.clock = clip;
    });
    els.loopChk.addEventListener('change', function () { state.loop = els.loopChk.checked; });
    els.speedSel.addEventListener('change', function () { state.speed = Number(els.speedSel.value) || 1; });
    els.compareChk.addEventListener('change', function () {
      state.compare = els.compareChk.checked;
      els.compareArea.style.display = state.compare ? 'flex' : 'none';
      els.canvas.parentElement.style.display = state.compare ? 'none' : 'block';
      resizeCanvases(); refreshRenderers();
    });

    els.recordBtn.addEventListener('click', function () {
      if (recorder) stopRecording(); else startRecording();
    });

    // 关于/口径：未复刻项清单
    ABOUT_UNIMPLEMENTED.forEach(function (item) {
      var li = document.createElement('li'); li.textContent = item;
      els.aboutList.appendChild(li);
    });

    window.addEventListener('resize', resizeCanvases);
  }

  function refreshStageBtns() {
    els.stageBtns.forEach(function (btn, i) {
      btn.classList.toggle('active', state.stage === i + 1);
    });
  }

  /* ---------------- 数据加载 ---------------- */
  function adoptData(data) {
    if (data && Array.isArray(data.entries)) {
      RAW_DATA.entries = data.entries;
      if (data.meta) RAW_DATA.meta = data.meta;
    }
    if (!RAW_DATA.entries.length) RAW_DATA = makeFixture();
    state.entries = RAW_DATA.entries;
    state.selectedId = state.entries[0] ? state.entries[0].id : null;
  }

  function boot() {
    bindUI();
    var haveInline = typeof window.PREVIEW_DATA !== 'undefined' && window.PREVIEW_DATA && Array.isArray(window.PREVIEW_DATA.entries);
    if (haveInline) {
      adoptData(window.PREVIEW_DATA);
      afterData();
    } else {
      fetch('preview_data.json').then(function (r) {
        if (!r.ok) throw new Error('HTTP ' + r.status);
        return r.json();
      }).then(function (data) { adoptData(data); afterData(); })
        .catch(function () {
          // 真实数据未落盘：内置 fixture 开发，待导出端落盘后联调。
          adoptData(makeFixture());
          afterData();
          console.warn('[preview] preview_data.json 未命中，使用内置 fixture；待导出端落盘后联调。');
        });
    }
  }

  function afterData() {
    refreshSeriesFilter();
    refreshList();
    refreshInfo();
    refreshStageBtns();
    resizeCanvases();
    refreshRenderers();
    requestAnimationFrame(function (ts) { state.lastTs = ts; tick(ts); });
  }

  // 暴露给自检/调试（非模块，挂全局）
  window.PreviewPreview = {
    KEY_SHAPE: KEY_SHAPE, resolveShape: resolveShape, tierScale: tierScale,
    stageDerived: stageDerived, buildActors: buildActors, FLT: FLT,
    UNIMPLEMENTED: ABOUT_UNIMPLEMENTED
  };

  if (typeof document !== 'undefined' && document.readyState !== 'loading') boot();
  else if (typeof document !== 'undefined') document.addEventListener('DOMContentLoaded', boot);
})();
