/*
 * #420/#421 离线「领域展开」特效预览器 · 前端渲染端
 * 纯 Canvas 2D，无构建依赖；只读规格数据，不修改任何 .cs / override.json / StageSpec。
 *
 * 口径来源（只读，照搬不得改系数）：
 *   - AbilitySystemDesign/领域展开特效层方案.md §4 字段映射、§5 扩散/呼吸/旋转曲线
 *   - 天人武道 1.0.9.5 MartialKillingWillDomainVisual.cs（逐环铺开 / breath 进度 / 分样式转速，仅取曲线）
 *   - Code/Realm/DSDomainSystem.cs（境界分级半径 GetRadiusTiles）
 *
 * 与旧招式版（preview.legacy-burst.js）区别：
 *   领域是挂在领域展开状态上的持续场域，不再做一次性投射/斩击/命中爆发；
 *   主构图 = 盘片 + 外环 + 核心 + 环绕件 + 边缘氛围件，逐环铺开后稳定呼吸/旋转，循环重播。
 */
(function () {
  'use strict';

  /* =====================================================================
   * 1. 常量与 flt[29] 下标（照抄 CodexStageFx 构造器顺序，不得错序）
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

  // 领域半径分级（对齐 DSDomainSystem.GetRadiusTiles：base 12，境界加成）
  var DOMAIN_BASE_RADIUS = 12;

  // 天人武道 1.0.9.5 扩散/呼吸口径（方案 §5，仅曲线，不抄贴图）
  var BREATH_MIN = 0.72;          // 未稳定盘片最小缩放系数
  var BREATH_GROW = 0.28;         // 随铺开进度补到 1
  var BREATH_STABLE_MIN = 0.97;   // 稳定呼吸下限
  var BREATH_STABLE_AMP = 0.03;   // 稳定呼吸幅度
  var RAD2DEG = 180 / Math.PI;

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

  // 对齐 DSDomainSystem.GetRadiusTiles：base12，>=9 +5、>=11 +5、>=12 +5、>=13 +10
  function domainRadiusTiles(tier) {
    var r = DOMAIN_BASE_RADIUS;
    if (tier >= 9) r += 5;
    if (tier >= 11) r += 5;
    if (tier >= 12) r += 5;
    if (tier >= 13) r += 10;
    return r;
  }

  function clamp01(v) { return v < 0 ? 0 : v > 1 ? 1 : v; }
  function clamp(v, lo, hi) { return v < lo ? lo : v > hi ? hi : v; }
  function lerp(a, b, t) { return a + (b - a) * t; }

  /* =====================================================================
   * 2. 图元键 → 占位几何映射（大类；闭集外兜底 RING 法阵形，不臆造细节）
   * =================================================================== */
  var KEY_SHAPE = {
    // ---- Hand 组（18）----
    RuneRing: ['RING', 'rune'],
    DivineCircle: ['RING', 'circle'],
    DivineVision: ['RING', 'eye'],
    Burst: ['STAR', 'burst'],
    Sparks: ['STAR', 'spark'],
    Zap: ['ARC', 'arc'],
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

  function resolveShape(artKey) {
    if (artKey == null) return ['RING', 'mandal'];
    var k = String(artKey);
    if (k.indexOf('Rings[') === 0) return ['RING', 'ring'];
    var hit = KEY_SHAPE[k];
    if (hit) return hit;
    return ['RING', 'mandal'];
  }

  /* =====================================================================
   * 3. 领域展开样式（方案 §5.2）：转速 rad/s + 中文样式名
   *    由图元大类/变体推导；闭集外兜底默认盘片。
   * =================================================================== */
  var STYLE_TABLE = [
    { key: 'Vortex',   name: '漩涡',   speed: 5.60, match: function (cls, v) { return cls === 'ORB' && (v === 'vortex' || v === 'ember' || v === 'flame' || v === 'wisp' || v === 'cloud' || v === 'moon' || v === 'lantern'); } },
    { key: 'Array',    name: '阵列',   speed: 1.85, match: function (cls, v) { return cls === 'STAR' || cls === 'CHAIN' || (cls === 'RING' && (v === 'seal' || v === 'mandal' || v === 'magnet' || v === 'prison')); } },
    { key: 'Slash',    name: '斩弧',   speed: 2.25, match: function (cls, v) { return cls === 'ARC' && (v === 'arc' || v === 'crescent'); } },
    { key: 'Dome',     name: '穹顶',   speed: 1.05, match: function (cls) { return cls === 'PILLAR'; } },
    { key: 'Bagua',    name: '八卦',   speed: 1.55, match: function (cls) { return cls === 'PETAL'; } },
    { key: 'Wave',     name: '波纹',   speed: 1.65, match: function (cls) { return cls === 'RIPPLE'; } },
    { key: 'Compass',   name: '罗盘',   speed: 2.45, match: function (cls, v) { return cls === 'HOURGLASS' || (cls === 'RING' && (v === 'wheel' || v === 'eye' || v === 'cyclone')); } },
    { key: 'Sword',    name: '剑阵',   speed: 1.40, match: function (cls, v) { return cls === 'ARC' && (v === 'blade' || v === 'blades' || v === 'arrow' || v === 'disc'); } },
    { key: 'Default',   name: '盘片',   speed: 1.35, match: function () { return true; } }
  ];

  function resolveStyle(artKey) {
    var s = resolveShape(artKey);
    for (var i = 0; i < STYLE_TABLE.length; i++) {
      if (STYLE_TABLE[i].match(s[0], s[1])) return STYLE_TABLE[i];
    }
    return STYLE_TABLE[STYLE_TABLE.length - 1];
  }

  /* =====================================================================
   * 4. 未复刻项清单（页面"关于/口径"列出，勿在此硬凑）
   * =================================================================== */
  var ABOUT_UNIMPLEMENTED = [
    '领域内弹道曲线 / 追踪 / 弧高（Ballistic / HomingTurn / ArcHeight / CurveBend）',
    '扭曲 Twist、帧书动画、骨骼 / 虚影',
    '震屏位移、命中反馈与残留订阅层',
    '贴图像素级造型一致（占位几何仅表达大类与构图）',
    'Brightness / Intensity / Pulse / Wave 材质增益仅做幅度近似，未走真实材质通道',
    '地形改写与环境残留仍由实机 DomainTerrainLaw 独立链路负责，预览器不模拟'
  ];

  /* =====================================================================
   * 5. 数据读取与 fixture 兜底
   * =================================================================== */
  var RAW_DATA = { meta: { fltOrder: [] }, entries: [] };

  function parseRgb(rgb) {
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

  // 内置 fixture：真实数据未落盘前开发用；读取路径严格按契约。
  function makeFixture() {
    function stage(art, sub, rgb, scale, tmul, f) {
      var flt = new Array(FLT_COUNT).fill(0);
      for (var k in f) { if (f.hasOwnProperty(k) && FLT[k] !== undefined) flt[FLT[k]] = f[k]; }
      return { stage: 0, art: art, sub: sub, extra: [], rgb: rgb, scale: scale, tmul: tmul, flt: flt };
    }
    var e1 = {
      id: 'fixture_vortex', num: 'FX-001', name: '【样板】余烬领域', series: 'Element', seriesEn: 'Element',
      tier: 9, pattern: 'Field', kind: 'Domain',
      stages: [
        stage('HandEmber', 'HandScorch', 'FF6B2A', 1.0, 1.0,
          { Windup: 0.12, Charge: 0.18, Release: 0.35, Size0: 0.5, Size1: 1.0, Alpha0: 0.9, Alpha1: 0.35, Life: 1.4, Spin: 40, Count: 6, Ring0: 0.28, Ring1: 0.93, PulseFreq: 0.5, WaveAmp: 0.24, Brightness: 1.0, Intensity: 0.96 }),
        stage('DetailedFireVortex', 'AtomSpark', 'FF8A3D', 1.1, 1.0,
          { Windup: 0.12, Charge: 0.18, Release: 0.35, Size0: 0.55, Size1: 1.1, Alpha0: 0.92, Alpha1: 0.35, Life: 1.5, Spin: 50, Count: 8, Ring0: 0.3, Ring1: 0.95, PulseFreq: 0.55, WaveAmp: 0.26, Brightness: 1.0, Intensity: 0.96 }),
        stage('DetailedSilentBurst', 'HandEmbersFloat', 'FFB066', 1.2, 1.1,
          { Windup: 0.14, Charge: 0.2, Release: 0.4, Size0: 0.6, Size1: 1.2, Alpha0: 0.95, Alpha1: 0.35, Life: 1.6, Spin: 60, Count: 10, Ring0: 0.32, Ring1: 0.98, PulseFreq: 0.6, WaveAmp: 0.28, Brightness: 1.0, Intensity: 0.98 })
      ]
    };
    var e2 = {
      id: 'fixture_ripple', num: 'FX-002', name: '【样板】潮汐领域', series: 'Element', seriesEn: 'Element',
      tier: 7, pattern: 'Field', kind: 'Domain',
      stages: [
        stage('AtomWave', 'AtomOrb', '3FA9F5', 1.0, 1.0,
          { Windup: 0.12, Charge: 0.2, Release: 0.4, Size0: 0.45, Size1: 0.9, Alpha0: 0.9, Alpha1: 0.3, Life: 1.4, Spin: 20, Count: 5, Ring0: 0.3, Ring1: 0.9, PulseFreq: 0.45, WaveAmp: 0.3, Brightness: 1.0, Intensity: 0.9 }),
        stage('DetailedWaterSpout', 'AtomWave', '5FC2FF', 1.05, 1.0,
          { Windup: 0.12, Charge: 0.2, Release: 0.4, Size0: 0.5, Size1: 1.0, Alpha0: 0.9, Alpha1: 0.3, Life: 1.5, Spin: 25, Count: 6, Ring0: 0.3, Ring1: 0.92, PulseFreq: 0.5, WaveAmp: 0.32, Brightness: 1.0, Intensity: 0.9 }),
        stage('DetailedStormCloud', 'AtomWave', '8FD8FF', 1.15, 1.05,
          { Windup: 0.14, Charge: 0.22, Release: 0.42, Size0: 0.55, Size1: 1.1, Alpha0: 0.92, Alpha1: 0.3, Life: 1.6, Spin: 25, Count: 7, Ring0: 0.32, Ring1: 0.95, PulseFreq: 0.5, WaveAmp: 0.34, Brightness: 1.0, Intensity: 0.92 })
      ]
    };
    return { meta: { fltOrder: Object.keys(FLT) }, entries: [e1, e2] };
  }

  // 派生领域参数（方案 §4 字段映射；招式专用弹道/命中字段在此不消费）
  function domainDerived(entry, stageIdx) {
    var st = entry.stages && entry.stages[stageIdx];
    if (!st) return null;
    var tier = Number(entry.tier) || 0;
    var scaleRaw = Number(st.scale); if (!isFinite(scaleRaw) || scaleRaw <= 0) scaleRaw = 1;
    var tmul = Number(st.tmul); if (!isFinite(tmul) || tmul <= 0) tmul = 1;

    var windup = fltNum(st, FLT.Windup), charge = fltNum(st, FLT.Charge), release = fltNum(st, FLT.Release);
    var size0 = fltNum(st, FLT.Size0), size1 = fltNum(st, FLT.Size1);
    var a0 = clamp01(fltNum(st, FLT.Alpha0)), a1 = clamp01(fltNum(st, FLT.Alpha1));
    var lifeRaw = fltNum(st, FLT.Life), spin = fltNum(st, FLT.Spin);
    var count = Math.max(1, Math.round(fltNum(st, FLT.Count)));
    var ring0 = clamp(fltNum(st, FLT.Ring0) || 0.3, 0.1, 1);
    var ring1 = clamp(fltNum(st, FLT.Ring1) || 0.9, 0.4, 1.2);
    var pulseFreq = Math.max(0, fltNum(st, FLT.PulseFreq));
    var waveAmp = clamp(fltNum(st, FLT.WaveAmp), 0, 1);
    var brightness = clamp01(fltNum(st, FLT.Brightness) || 1);
    var intensity = clamp01(fltNum(st, FLT.Intensity) || 1);

    // 领域是铺满画布的大构图：规格缩放只做 ±微调（0.7~1.35），不套用招式粒子的 SCALE_BOOST 放大链
    var domainScale = clamp(scaleRaw * tierScale(tier), 0.7, 1.35);
    var s0 = Math.max(0.06, size0);
    var s1 = Math.max(0.10, size1);

    // 入场展开时长 / 驻留呼吸节拍（循环周期）
    var expandSeconds = clamp((windup + charge + release) * tmul, 0.45, 1.2);
    var stableSeconds = clamp(lifeRaw * tmul, 1.2, 2.4);

    var style = resolveStyle(st.art);
    var radiusTiles = domainRadiusTiles(tier);

    return {
      entry: entry, stage: st, tier: tier,
      tint: parseRgb(st.rgb), tmul: tmul,
      domainScale: domainScale, s0: s0, s1: s1,
      a0: a0, a1: a1, life: lifeRaw,
      spin: spin, count: clamp(count, 3, 10),
      ring0: ring0, ring1: ring1,
      pulseFreq: pulseFreq, waveAmp: waveAmp,
      brightness: brightness, intensity: intensity,
      art: st.art, sub: st.sub, extra: Array.isArray(st.extra) ? st.extra : [],
      style: style, radiusTiles: radiusTiles,
      expandSeconds: expandSeconds, stableSeconds: stableSeconds,
      period: expandSeconds + stableSeconds
    };
  }

  /* =====================================================================
   * 6. 领域构图组件（持续驻留；无弹道位移/命中寿命）
   * =================================================================== */
  function buildDomain(d) {
    var comps = [];
    var mainShape = resolveShape(d.art);
    var subShape = d.sub ? resolveShape(d.sub) : null;

    // pos/size 均为相对 unit（画布短边 0.40）的比例系数，Renderer 内乘 unit*domainScale*breath。
    // 领域是俯视持续场域：底盘恒为环/盘形（稳定居中轮廓），条目专属图元作为盘内主纹/核心；
    // 副图元不占外环主位，降为环绕小件；柱/刃/链等招式形不在底盘上放大贯穿。

    // 恒底盘（环形轮廓，不随条目图元变）
    comps.push({
      role: 'disc', art: d.art, shape: ['RING', 'mandal'],
      pos: 0, size: d.ring1, rot: 1,
      alphaMul: 0.85, pulse: 0.3
    });
    // 半透幕布底
    comps.push({
      role: 'veil', art: d.art, shape: ['RING', 'mandal'],
      pos: 0, size: d.ring1 * 1.12, rot: -0.4,
      alphaMul: 0.16, pulse: 0.1
    });
    // 条目主纹（叠加在盘内，半透不遮底盘环）；柱形类压成中心细光柱，不放大贯穿
    var mainSize = mainShape[0] === 'PILLAR' ? 0.32 : d.s1 * 0.72;
    comps.push({
      role: 'main', art: d.art, shape: mainShape,
      pos: 0, size: mainSize, rot: 0.6,
      alphaMul: 0.55, pulse: 0.25
    });
    // 核心
    comps.push({
      role: 'core', art: d.art, shape: mainShape,
      pos: 0, size: 0.30 * d.ring0, rot: 0.6,
      alphaMul: 1.0, pulse: 0.6
    });
    // 环绕件（主图元 / 副图元交替，小件）
    for (var i = 0; i < d.count; i++) {
      var useSub = subShape && (i & 1) === 1;
      comps.push({
        role: 'orbit',
        art: useSub ? d.sub : d.art,
        shape: useSub ? subShape : mainShape,
        pos: 0.66, size: 0.07,
        angle: i / d.count * Math.PI * 2,
        rot: 1,
        alphaMul: 0.8, pulse: 0.25,
        seed: 100 + i
      });
    }
    // 边缘氛围件（Extra）
    var nEx = Math.min(4, d.extra.length);
    for (var e = 0; e < nEx; e++) {
      comps.push({
        role: 'extra',
        art: d.extra[e], shape: resolveShape(d.extra[e]),
        pos: 0.82, size: 0.06,
        angle: e / nEx * Math.PI * 2 + Math.PI / 4,
        rot: -0.7,
        alphaMul: 0.55, pulse: 0.15,
        seed: 200 + e
      });
    }
    return comps;
  }

  /* =====================================================================
   * 7. 颜色 / 随机 / 占位几何绘制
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

  // 领域相位：返回扩散进度 / 稳定标记 / breath 系数 / 入场透明度系数
  function domainPhase(d, now) {
    var p = clamp01(now / d.period);
    var expanded = now >= d.expandSeconds;
    var ring = d.radiusTiles * (expanded ? 1 : p * d.period / d.expandSeconds);
    var progress = expanded ? 1 : clamp01(ring / d.radiusTiles);

    var breath = expanded ? 1 : BREATH_MIN + BREATH_GROW * progress;
    // 稳定呼吸（漩涡类幅度大，其余轻微）
    var amp = d.style.key === 'Vortex' ? BREATH_STABLE_AMP : BREATH_STABLE_AMP * 0.35;
    var base = d.style.key === 'Vortex' ? BREATH_STABLE_MIN : 0.99;
    if (expanded) breath *= base + amp * Math.sin(d.spin * 1.6 + now * 2.0);

    var enterAlpha = clamp01(now / (d.expandSeconds * 0.5));
    return { expanded: expanded, progress: progress, breath: breath, enterAlpha: enterAlpha };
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
    var g = ctx.createRadialGradient(0, 0, R * 0.1, 0, 0, R * 0.8);
    g.addColorStop(0, rgba({ r: color.r, g: color.g, b: color.b, a: color.a * 0.55 }));
    g.addColorStop(1, rgba({ r: color.r, g: color.g, b: color.b, a: 0 }));
    ctx.beginPath(); ctx.arc(0, 0, R * 0.8, 0, Math.PI * 2);
    ctx.fillStyle = g;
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
    var grow = 0.5 + 0.5 * (t || 0);
    for (var i = 0; i < 3; i++) {
      var rr = R * (0.4 + 0.3 * i) * grow;
      ctx.beginPath(); ctx.arc(0, 0, rr, 0, Math.PI * 2);
      ctx.strokeStyle = rgba({ r: color.r, g: color.g, b: color.b, a: color.a * (0.8 - 0.2 * i) });
      ctx.stroke();
    }
  }

  function drawHourglass(ctx, variant, R, color) {
    ctx.beginPath(); ctx.arc(0, 0, R, 0, Math.PI * 2); ctx.stroke();
    ctx.beginPath();
    ctx.moveTo(-R * 0.5, -R * 0.6); ctx.lineTo(R * 0.5, -R * 0.6);
    ctx.lineTo(-R * 0.5, R * 0.6); ctx.lineTo(R * 0.5, R * 0.6);
    ctx.closePath(); ctx.stroke();
    ctx.beginPath(); ctx.moveTo(0, 0); ctx.lineTo(R * 0.5, -R * 0.3); ctx.stroke();
    ctx.beginPath(); ctx.moveTo(0, 0); ctx.lineTo(-R * 0.3, R * 0.2); ctx.stroke();
  }

  /* =====================================================================
   * 8. 渲染器：一个画布对应一个领域视图（持续循环场域）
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
    this.d = null;
    this.comps = [];
    this.clip = 1;
  }

  Renderer.prototype.setEntry = function (entry, stageIdx) {
    this.d = domainDerived(entry, stageIdx);
    this.comps = this.d ? buildDomain(this.d) : [];
    this.clip = this.d ? this.d.period : 1;
  };

  Renderer.prototype.draw = function (now) {
    var ctx = this.ctx, canvas = this.canvas;
    var w = canvas.width, h = canvas.height;
    Checkerboard(ctx, w, h);
    if (!this.d) return;

    var d = this.d;
    var ph = domainPhase(d, now);
    var cx = w / 2, cy = h / 2;
    var unit = Math.min(w, h) * 0.40;

    // 样式转速（rad/s → deg/s），规格 Spin 作为微调叠加
    var styleSpeedDeg = d.style.speed * RAD2DEG;
    var spinDeg = d.spin * 0.15;
    var pulseWave = d.pulseFreq > 0 ? 0.5 + 0.5 * Math.sin(now * d.pulseFreq * Math.PI * 2) : 1;

    for (var i = 0; i < this.comps.length; i++) {
      var c = this.comps[i];
      // 组件半径（盘片随 breath 缩放；核心凝聚略滞后于盘片扩散）
      var compBreath = c.role === 'core' ? ph.breath * 0.92 : ph.breath;
      var base = unit * d.domainScale * compBreath;
      var posR = c.pos * base;
      var R = c.size * base;

      // 环绕件 / 氛围件绕中心分布
      var ang = (c.angle || 0) + (c.rot >= 0 ? now : -now) * styleSpeedDeg * 0.01745;
      var ox = 0, oy = 0;
      if (c.role === 'orbit' || c.role === 'extra') {
        ox = Math.cos(ang) * posR;
        oy = Math.sin(ang) * posR;
      }

      // 透明度：入场淡入 → 驻留；脉动与亮度近似
      var pulse = 1 - (1 - d.intensity) * c.pulse * (1 - pulseWave);
      var alphaBase = lerp(d.a1, d.a0, ph.progress);
      var a = alphaBase * ph.enterAlpha * c.alphaMul * pulse;
      var col = { r: d.tint.r, g: d.tint.g, b: d.tint.b, a: clamp01(a) };
      if (d.brightness > 0 && c.role === 'core') {
        col.r = Math.min(1, col.r * 0.55 + 0.45 * d.brightness);
        col.g = Math.min(1, col.g * 0.55 + 0.45 * d.brightness);
        col.b = Math.min(1, col.b * 0.55 + 0.45 * d.brightness);
      }

      var rotDeg = (c.rot >= 0 ? 1 : -1) * (styleSpeedDeg + spinDeg) * now + (c.angle || 0) * RAD2DEG;
      var localT = clamp01(now / d.period);

      ctx.save();
      ctx.translate(cx + ox, cy - oy);
      drawShape(ctx, c.shape[0], c.shape[1], R, localT, col, rotDeg, c.seed || i + 1);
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
      var style = resolveStyle(en.stages && en.stages[state.stage - 1] && en.stages[state.stage - 1].art);
      li.querySelector('.ei-meta').textContent =
        (en.num || '') + ' · T' + (en.tier != null ? en.tier : '?') + ' · ' + (style.name || en.pattern || '?');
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
    els.seriesFilter.innerHTML = '<option value="">全部系别（样板仅 Element 落盘）</option>';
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
    var style = st ? resolveStyle(st.art) : null;
    function row(k, v) { return '<div class="info-row"><span class="ik">' + k + '</span><span class="iv"></span></div>'; }
    var html = '';
    html += row('条目', (en.name || '') + '（' + (en.num || en.id) + '）');
    html += row('段位', state.stage + ' / 3');
    html += row('领域样式', style ? style.name : '?');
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
    var rows = els.info.querySelectorAll('.info-row');
    var vals = [
      en.name ? en.name + '（' + (en.num || en.id) + '）' : en.id,
      state.stage + ' / 3',
      style ? style.name : '?',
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

  /* ---------------- WebM 导出 ---------------- */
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
      a.download = (en ? en.id : 'domain') + '_stage' + state.stage + '.webm';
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
        refreshStageBtns(); refreshList(); refreshInfo(); refreshRenderers();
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
    KEY_SHAPE: KEY_SHAPE, resolveShape: resolveShape, resolveStyle: resolveStyle,
    tierScale: tierScale, domainRadiusTiles: domainRadiusTiles,
    domainDerived: domainDerived, buildDomain: buildDomain, FLT: FLT,
    UNIMPLEMENTED: ABOUT_UNIMPLEMENTED
  };

  if (typeof document !== 'undefined' && document.readyState !== 'loading') boot();
  else if (typeof document !== 'undefined') document.addEventListener('DOMContentLoaded', boot);
})();
