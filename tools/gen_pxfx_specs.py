#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""
像素特效（PixelFx）规格单一数据源生成器。

背景（审计 D3「领域色板 / 配方重复铺量」修复）：
  - 418 个 ``PxDomainSprite*.cs`` 原本各自写一份 14 色板 + Seed/PeakGlow/SkyClip/
    Rim/Motif/Weather/GroundStyle/EmblemRows；
  - 706 个 ``PxTech*.cs`` 配方包装原本各自写一份 8 色 Pal + 4 色 Spark + 全套参数字面量。
本脚本把上述字面量全部抽回到 ``tools/pxfx_data/`` 下的 JSON 单一数据源，再由 JSON 确定性
生成：共享色板表、规格数据表、薄子类（领域基类 / 配方包装基类只保留 Meta + 规格引用 + 转发）。

用法：
  python3 tools/gen_pxfx_specs.py --bootstrap   # 一次性：从现役 C# 反解出 JSON（仅迁移期使用）
  python3 tools/gen_pxfx_specs.py               # 由 JSON 重新生成全部 C# 产物
  python3 tools/gen_pxfx_specs.py --check       # 只校验：重新生成结果与仓库现有文件逐字节一致（零 diff）
  python3 tools/gen_pxfx_specs.py --clean       # 删除本脚本生成的薄子类 / 规格表产物（保留基类与共享表）

口径：
  - 只重构 418 领域薄类 + 706 配方包装；17 个直接继承 PxTechDomainField 的 PxTech* 与
    214 个手写复杂特效不在本脚本范围内，保持原样。
  - 所有数值 / 颜色 / 元数据与迁移前逐项一致；不做任何渲染语义改动。
"""
import argparse
import glob
import json
import os
import re
import sys

REPO = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
FX_DIR = os.path.join(REPO, 'Code', 'Combat', 'Fx', 'PixelFx')
DATA_DIR = os.path.join(REPO, 'tools', 'pxfx_data')
DOMAIN_JSON = os.path.join(DATA_DIR, 'domain_specs.json')
RECIPE_JSON = os.path.join(DATA_DIR, 'recipe_specs.json')

# 每个规格表分片文件容纳的规格条数（保证单文件 ≤800 行门禁）。
PER_DOMAIN_FILE = 55
PER_RECIPE_FILE = 55

# PxThunderFieldMotif（基类 protected 嵌套枚举）名 → 整型值；规格表只存整型，避免在非派生类引用 protected 枚举。
THUNDER_MOTIFS = {
    'NerveArc': 0, 'DropBolt': 1, 'ChainNodes': 2, 'BindLash': 3, 'StormCloud': 4,
    'VeinLines': 5, 'StepScar': 6, 'Pillar': 7, 'LordRays': 8,
}
THUNDER_BY_VALUE = {v: k for k, v in THUNDER_MOTIFS.items()}

# 不在本脚本范围内的手写特效（仅作校验 / 文档口径，不参与生成）。
DIRECT_DOMAIN_TECH = 17


# --------------------------------------------------------------------------- #
# 数值 / 文本工具
# --------------------------------------------------------------------------- #

def _num(text):
    """把 C# 数值字面量（204.0f / 252f / 54 / -4f / 0.42f）解析成 int 或 float。"""
    t = text.strip().rstrip('f').rstrip('F')
    if '.' in t:
        return float(t)
    return int(t)


def _fnum(v):
    """规格里的浮点 → C# 浮点字面量；整数浮点输出 `{int}f`，避免无意义的 `.0`。"""
    if isinstance(v, int):
        return '%df' % v
    if float(v).is_integer():
        return '%df' % int(v)
    return '%sf' % v


def _hex_list(text):
    return [h.upper() for h in re.findall(r'PxColor\.Hex\("([0-9A-Fa-f#]+)"\)', text)]


# --------------------------------------------------------------------------- #
# 迁移期反解：现役 C# → JSON
# --------------------------------------------------------------------------- #

def parse_domain_file(path):
    s = open(path, encoding='utf-8').read()
    cls = re.search(r'class (PxDomainSprite\d+)', s).group(1)
    meta = re.search(r'new PxEffectMeta\(\s*"([^"]+)",\s*"([^"]*)"', s)
    pid, name = meta.group(1), meta.group(2)
    palette = _hex_list(s)
    if len(palette) != 14:
        raise ValueError('%s 领域色板 %d 色 != 14' % (cls, len(palette)))
    seed = int(re.search(r'Seed \{ get \{ return (\d+);', s).group(1))
    peak = re.search(r'PeakGlow \{ get \{ return (true|false);', s).group(1) == 'true'
    sky = int(re.search(r'SkyClip \{ get \{ return (\d+);', s).group(1))
    rim = re.search(r'Rim \{ get \{ return PxRimStyle\.(\w+);', s).group(1)
    motif = re.search(r'Motif \{ get \{ return PxMotifStyle\.(\w+);', s).group(1)
    weather = re.search(r'Weather \{ get \{ return ([^;]+);', s).group(1)
    weather = [w.strip().split('.')[-1] for w in weather.split('|') if w.strip()]
    ground = re.search(r'GroundStyle \{ get \{ return PxGroundStyle\.(\w+);', s).group(1)
    tm = re.search(r'ThunderMotif \{ get \{ return PxThunderFieldMotif\.(\w+);', s)
    tm_value = THUNDER_MOTIFS[tm.group(1)] if tm else None
    emblem_block = re.search(r'EmblemRows\s*=\s*\{(.*?)\};', s, re.S).group(1)
    emblem = re.findall(r'"([^"]*)"', emblem_block)
    return {
        'cls': cls, 'id': pid, 'name': name,
        'seed': seed, 'peakGlow': peak, 'skyClip': sky,
        'rim': rim, 'motif': motif, 'weather': weather, 'ground': ground,
        'thunderMotif': tm_value,
        'emblem': emblem, 'palette': palette,
    }


def parse_recipe_file(path):
    s = open(path, encoding='utf-8').read()
    cls = re.search(r'class (PxTech\w+)', s).group(1)
    meta = re.search(
        r'new PxEffectMeta\(\s*"([^"]+)",\s*"([^"]*)",\s*([\d.]+),\s*([\d.]+),\s*'
        r'([\d.]+),\s*([\d.]+),\s*([\d.]+)f', s)
    ctor = re.search(
        r'new PxSkillRecipe\(\s*PxMotif\.(\w+),\s*(\d+),\s*(\d+),\s*'
        r'([\d.\-]+)f,\s*([\d.\-]+)f,\s*([\d.\-]+)f,\s*([\d.\-]+)f,\s*([\d.\-]+)f,\s*'
        r'([\d.\-]+)f,\s*([\d.\-]+)f,\s*([\d.\-]+)f,\s*([\d.\-]+)f,\s*(\d+),', s)
    if not ctor:
        raise ValueError('%s 配方构造参数未匹配' % cls)
    pal_blocks = re.findall(r'new uint\[\]\s*\{([^}]*)\}', s)
    pal = _hex_list(pal_blocks[0])
    spark = _hex_list(pal_blocks[1]) if len(pal_blocks) > 1 else []
    accent_alt = re.search(r'(\d+),\s*(true|false)\);', s)
    return {
        'cls': cls, 'id': meta.group(1), 'name': meta.group(2),
        'w': _num(meta.group(3)), 'h': _num(meta.group(4)),
        'ox': _num(meta.group(5)), 'oy': _num(meta.group(6)),
        'dur': _num(meta.group(7)),
        'motif': ctor.group(1), 'variant': int(ctor.group(2)), 'seed': int(ctor.group(3)),
        'hitU': _num(ctor.group(9)), 'radius': _num(ctor.group(10)),
        'spread': _num(ctor.group(11)), 'tilt': _num(ctor.group(12)),
        'count': int(ctor.group(13)),
        'pal': pal, 'spark': spark,
        'accent': int(accent_alt.group(1)), 'alt': accent_alt.group(2) == 'true',
    }


def bootstrap():
    os.makedirs(DATA_DIR, exist_ok=True)
    domain_files = sorted(glob.glob(os.path.join(FX_DIR, 'PxDomainSprite*.cs')))
    recipe_files = [f for f in sorted(glob.glob(os.path.join(FX_DIR, 'PxTech*.cs')))
                    if 'new PxSkillRecipe(' in open(f, encoding='utf-8').read()]
    domains = [parse_domain_file(f) for f in domain_files]
    recipes = [parse_recipe_file(f) for f in recipe_files]
    json.dump({'note': '领域场单一数据源（gen_pxfx_specs.py 生成 C# 产物，勿手改生成代码）。',
               'domains': domains},
              open(DOMAIN_JSON, 'w', encoding='utf-8'), ensure_ascii=False, indent=1)
    json.dump({'note': '技巧配方单一数据源（gen_pxfx_specs.py 生成 C# 产物，勿手改生成代码）。',
               'recipes': recipes},
              open(RECIPE_JSON, 'w', encoding='utf-8'), ensure_ascii=False, indent=1)
    print('bootstrap: domains=%d recipes=%d -> %s' % (len(domains), len(recipes), DATA_DIR))


# --------------------------------------------------------------------------- #
# 数据源加载
# --------------------------------------------------------------------------- #

def load_data():
    d = json.load(open(DOMAIN_JSON, encoding='utf-8'))['domains']
    r = json.load(open(RECIPE_JSON, encoding='utf-8'))['recipes']
    return d, r


def _dedup(rows, key):
    """按色板元组去重，返回 {tuple: index} 与有序色板列表。"""
    index = {}
    boards = []
    for row in rows:
        t = tuple(row[key])
        if t not in index:
            index[t] = len(boards)
            boards.append(list(t))
    return index, boards


# --------------------------------------------------------------------------- #
# C# 产物生成
# --------------------------------------------------------------------------- #

HEADER = ('// 由 tools/gen_pxfx_specs.py 从 tools/pxfx_data/*.json 确定性生成，勿手改。\n'
          '// 重构自 418 领域薄类 + 706 配方包装；数值 / 颜色 / 元数据与迁移前逐项一致，零行为变化。\n\n')


def _write(path, content):
    old = open(path, encoding='utf-8').read() if os.path.exists(path) else None
    if old != content:
        open(path, 'w', encoding='utf-8', newline='\n').write(content)
        return True
    return False


def _emit_domain_palette(boards):
    lines = [HEADER, 'namespace Code.Combat.Fx.PixelFx', '{',
             '    /// <summary>领域 14 色同系色板共享表：同一色族只存一份，改色只改一处。</summary>',
             '    public static class PxDomainPalettes', '    {']
    for i, b in enumerate(boards):
        cells = ', '.join('PxColor.Hex("%s")' % c for c in b)
        lines.append('        public static readonly uint[] P%d = { %s };' % (i, cells))
    lines.append('        public static uint[] Get(int index)')
    lines.append('        {')
    lines.append('            return index >= 0 && index < _all.Length ? _all[index] : null;')
    lines.append('        }')
    lines.append('        private static readonly uint[][] _all = {')
    for i in range(len(boards)):
        lines.append('            P%d%s' % (i, ',' if i < len(boards) - 1 else ''))
    lines.append('        };')
    lines += ['    }', '}', '']
    return '\n'.join(lines)


def _emit_domain_spec_class():
    return HEADER + '''namespace Code.Combat.Fx.PixelFx
{
    /// <summary>一条领域场的规格数据（色板 / 种子 / 式样 / 徽记），由 JSON 数据源生成。</summary>
    public sealed class PxDomainSpec
    {
        public readonly string Id;
        public readonly string Name;
        public readonly int Seed;
        public readonly bool PeakGlow;
        public readonly int SkyClip;
        public readonly PxRimStyle Rim;
        public readonly PxMotifStyle Motif;
        public readonly PxWeather Weather;
        public readonly PxGroundStyle Ground;
        public readonly int? ThunderMotif;
        public readonly string[] Emblem;
        public readonly int PaletteIndex;

        public PxDomainSpec(string id, string name, int seed, bool peakGlow, int skyClip,
            PxRimStyle rim, PxMotifStyle motif, PxWeather weather, PxGroundStyle ground,
            int? thunderMotif, string[] emblem, int paletteIndex)
        {
            Id = id; Name = name; Seed = seed; PeakGlow = peakGlow; SkyClip = skyClip;
            Rim = rim; Motif = motif; Weather = weather; Ground = ground;
            ThunderMotif = thunderMotif; Emblem = emblem; PaletteIndex = paletteIndex;
        }
    }
}
'''


def _spec_field_name(cls):
    return 'S' + cls.replace('PxDomainSprite', '')


def _emit_domain_spec_table(domains, pal_index):
    """返回分片文件列表 [(filename, content)]。"""
    files = []
    for chunk_i in range(0, len(domains), PER_DOMAIN_FILE):
        chunk = domains[chunk_i:chunk_i + PER_DOMAIN_FILE]
        no = chunk_i // PER_DOMAIN_FILE + 1
        lines = [HEADER, 'namespace Code.Combat.Fx.PixelFx', '{',
                 '    /// <summary>领域规格表（第 %d 批，%d 条，生成产物勿手改）。</summary>'
                 % (no, len(chunk)),
                 '    internal static partial class PxDomainSpecTable', '    {']
        for d in chunk:
            key = tuple(d['palette'])
            pidx = pal_index[key]
            weather = ' | '.join('PxWeather.%s' % w for w in d['weather'])
            tm = 'null' if d['thunderMotif'] is None else str(d['thunderMotif'])
            emblem_var = 'Emblem_' + _spec_field_name(d['cls'])
            emblem_cells = ', '.join('"%s"' % e for e in d['emblem'])
            lines.append('        private static readonly string[] %s = { %s };'
                         % (emblem_var, emblem_cells))
            lines.append('        public static readonly PxDomainSpec %s = new PxDomainSpec('
                         % _spec_field_name(d['cls']))
            lines.append('            "%s", "%s", %d, %s, %d,'
                         % (d['id'], d['name'], d['seed'], 'true' if d['peakGlow'] else 'false',
                            d['skyClip']))
            lines.append('            PxRimStyle.%s, PxMotifStyle.%s, %s, PxGroundStyle.%s,'
                         % (d['rim'], d['motif'], weather, d['ground']))
            lines.append('            %s, %s, %d);' % (tm, emblem_var, pidx))
            lines.append('')
        if lines[-1] == '':
            lines.pop()
        lines += ['    }', '}', '']
        fname = 'PxDomainSpecTable.part%02d.cs' % no
        files.append((fname, '\n'.join(lines)))
    return files


def _emit_domain_base():
    return HEADER + '''namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 领域场薄类共享基类：把规格数据接到 <see cref="PxTechDomainField"/> 的各钩子上。
    /// 子类只保留 <see cref="PxEffectMeta"/> 与规格引用；绘制 / 三段生命 / 常驻语义全部走基类，零行为变化。
    /// </summary>
    public abstract class PxDomainSpriteBase : PxTechDomainField
    {
        protected readonly PxDomainSpec Spec;

        protected PxDomainSpriteBase(PxDomainSpec spec)
        {
            Spec = spec;
        }

        public PxDomainSpec DomainSpec { get { return Spec; } }

        protected override uint[] Pal { get { return PxDomainPalettes.Get(Spec.PaletteIndex); } }
        protected override int Seed { get { return Spec.Seed; } }
        protected override bool PeakGlow { get { return Spec.PeakGlow; } }
        protected override int SkyClip { get { return Spec.SkyClip; } }
        protected override PxRimStyle Rim { get { return Spec.Rim; } }
        protected override PxMotifStyle Motif { get { return Spec.Motif; } }
        protected override PxWeather Weather { get { return Spec.Weather; } }
        protected override PxGroundStyle GroundStyle { get { return Spec.Ground; } }
        protected override string[] Emblem { get { return Spec.Emblem; } }

        protected override PxThunderFieldMotif ThunderMotif
        {
            get
            {
                return Spec.ThunderMotif.HasValue
                    ? (PxThunderFieldMotif)Spec.ThunderMotif.Value
                    : base.ThunderMotif;
            }
        }
    }
}
'''


def _emit_domain_subclass(d):
    motif_note = ''
    if d['thunderMotif'] is not None:
        motif_note = '；雷系母题 ' + THUNDER_BY_VALUE[d['thunderMotif']]
    body = HEADER + '''using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>%s（%s）：领域场薄类，规格见 <see cref="PxDomainSpecTable.%s"/>%s。</summary>
    public sealed class %s : PxDomainSpriteBase
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "%s", "%s", CanvasW, CanvasH, CenterX, CenterY, NominalDuration, Fps, "ground");

        public %s() : base(PxDomainSpecTable.%s) { }
    }
}
''' % (d['name'], d['id'], _spec_field_name(d['cls']), motif_note, d['cls'],
       d['id'], d['name'], d['cls'], _spec_field_name(d['cls']))
    return body


# --------------------------------------------------------------------------- #
# 配方侧产物
# --------------------------------------------------------------------------- #

def _recipe_field_name(cls):
    return 'S' + cls.replace('PxTech', '')


def _emit_recipe_palettes(boards_pal, boards_spark):
    lines = [HEADER, 'namespace Code.Combat.Fx.PixelFx', '{',
             '    /// <summary>技巧配方共享调色板表：8 阶 Pal + 4 阶 Spark，同色板只存一份。</summary>',
             '    public static class PxRecipePalettes', '    {']
    lines.append('        public static readonly uint[][] Pal = {')
    for i, b in enumerate(boards_pal):
        cells = ', '.join('PxColor.Hex("%s")' % c for c in b)
        lines.append('            new uint[] { %s }%s' % (cells, ',' if i < len(boards_pal) - 1 else ''))
    lines.append('        };')
    lines.append('        public static readonly uint[][] Spark = {')
    for i, b in enumerate(boards_spark):
        cells = ', '.join('PxColor.Hex("%s")' % c for c in b)
        lines.append('            new uint[] { %s }%s' % (cells, ',' if i < len(boards_spark) - 1 else ''))
    lines.append('        };')
    lines += ['    }', '}', '']
    return '\n'.join(lines)


def _emit_recipe_spec_class():
    return HEADER + '''namespace Code.Combat.Fx.PixelFx
{
    /// <summary>一条技巧配方的规格数据（母题 / 几何 / 节奏 / 色板索引），由 JSON 数据源生成。</summary>
    public sealed class PxSkillRecipeSpec
    {
        public readonly string Id;
        public readonly string Name;
        public readonly int W, H, Ox, Oy;
        public readonly float Dur;
        public readonly PxMotif Motif;
        public readonly int Variant;
        public readonly int Seed;
        public readonly float HitU, Radius, Spread, Tilt;
        public readonly int Count;
        public readonly int PalIndex, SparkIndex;
        public readonly int Accent;
        public readonly bool Alt;

        public PxSkillRecipeSpec(string id, string name, int w, int h, int ox, int oy, float dur,
            PxMotif motif, int variant, int seed, float hitU, float radius, float spread, float tilt,
            int count, int palIndex, int sparkIndex, int accent, bool alt)
        {
            Id = id; Name = name; W = w; H = h; Ox = ox; Oy = oy; Dur = dur;
            Motif = motif; Variant = variant; Seed = seed;
            HitU = hitU; Radius = radius; Spread = spread; Tilt = tilt; Count = count;
            PalIndex = palIndex; SparkIndex = sparkIndex; Accent = accent; Alt = alt;
        }
    }
}
'''


def _emit_recipe_spec_table(recipes, pal_index, spark_index):
    files = []
    for chunk_i in range(0, len(recipes), PER_RECIPE_FILE):
        chunk = recipes[chunk_i:chunk_i + PER_RECIPE_FILE]
        no = chunk_i // PER_RECIPE_FILE + 1
        lines = [HEADER, 'namespace Code.Combat.Fx.PixelFx', '{',
                 '    /// <summary>技巧配方规格表（第 %d 批，%d 条，生成产物勿手改）。</summary>'
                 % (no, len(chunk)),
                 '    internal static partial class PxRecipeSpecTable', '    {']
        for r in chunk:
            pidx = pal_index[tuple(r['pal'])]
            sidx = spark_index[tuple(r['spark'])]
            lines.append('        public static readonly PxSkillRecipeSpec %s = new PxSkillRecipeSpec('
                         % _recipe_field_name(r['cls']))
            lines.append('            "%s", "%s", %d, %d, %d, %d, %s,'
                         % (r['id'], r['name'], r['w'], r['h'], r['ox'], r['oy'], _fnum(r['dur'])))
            lines.append('            PxMotif.%s, %d, %d, %s, %s, %s, %s, %d,'
                         % (r['motif'], r['variant'], r['seed'], _fnum(r['hitU']),
                            _fnum(r['radius']), _fnum(r['spread']), _fnum(r['tilt']), r['count']))
            lines.append('            %d, %d, %d, %s);'
                         % (pidx, sidx, r['accent'], 'true' if r['alt'] else 'false'))
            lines.append('')
        if lines[-1] == '':
            lines.pop()
        lines += ['    }', '}', '']
        fname = 'PxRecipeSpecTable.part%02d.cs' % no
        files.append((fname, '\n'.join(lines)))
    return files


def _emit_recipe_wrapper_base():
    return HEADER + '''namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 技巧配方薄类共享基类：按规格构造 <see cref="PxSkillRecipe"/> 并转发 Update / DrawBack / Draw。
    /// 子类只保留 <see cref="PxEffectMeta"/> 与规格引用；母题绘制统一走 <see cref="PxSkillKit"/>，零行为变化。
    /// </summary>
    public abstract class PxSkillRecipeWrapper : IPxEffect
    {
        protected readonly PxSkillRecipe Fx;

        protected PxSkillRecipeWrapper(PxSkillRecipeSpec spec)
        {
            RecipeSpec = spec;
            Fx = new PxSkillRecipe(
                spec.Motif, spec.Variant, spec.Seed,
                spec.W, spec.H, spec.Ox, spec.Oy, spec.Dur,
                spec.HitU, spec.Radius, spec.Spread, spec.Tilt, spec.Count,
                PxRecipePalettes.Pal[spec.PalIndex], PxRecipePalettes.Spark[spec.SparkIndex],
                spec.Accent, spec.Alt);
        }

        public PxSkillRecipeSpec RecipeSpec { get; private set; }
        public PxSkillRecipe Recipe { get { return Fx; } }

        public void Update(float dt) { Fx.Update(dt); }
        public void DrawBack(PxPainter p) { Fx.DrawBack(p); }
        public void Draw(PxPainter p) { Fx.Draw(p); }
    }
}
'''


def _emit_recipe_subclass(r):
    return HEADER + '''using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>%s（%s）：技巧配方薄类，规格见 <see cref="PxRecipeSpecTable.%s"/>。</summary>
    public sealed class %s : PxSkillRecipeWrapper
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "%s", "%s", %d, %d, %d, %d, %s, 30, "ground");

        public %s() : base(PxRecipeSpecTable.%s) { }
    }
}
''' % (r['name'], r['id'], _recipe_field_name(r['cls']), r['cls'], r['id'], r['name'],
       r['w'], r['h'], r['ox'], r['oy'], _fnum(r['dur']), r['cls'], _recipe_field_name(r['cls']))


# --------------------------------------------------------------------------- #
# 生成编排
# --------------------------------------------------------------------------- #

GENERATED_KEEP = {
    # 基类 / 共享表 / 规格记录（长期保留，由本脚本生成内容）
    'PxDomainPalettes.cs', 'PxDomainSpec.cs', 'PxDomainSpriteBase.cs',
    'PxRecipePalettes.cs', 'PxSkillRecipeSpec.cs', 'PxSkillRecipeWrapper.cs',
}


def generate(write=True):
    domains, recipes = load_data()
    d_pal_index, d_boards = _dedup(domains, 'palette')
    r_pal_index, r_boards = _dedup(recipes, 'pal')
    r_spark_index, r_spark_boards = _dedup(recipes, 'spark')

    artifacts = {}  # relpath -> content

    artifacts['PxDomainPalettes.cs'] = _emit_domain_palette(d_boards)
    artifacts['PxDomainSpec.cs'] = _emit_domain_spec_class()
    artifacts['PxDomainSpriteBase.cs'] = _emit_domain_base()
    for fname, content in _emit_domain_spec_table(domains, d_pal_index):
        artifacts[fname] = content
    for d in domains:
        artifacts[d['cls'] + '.cs'] = _emit_domain_subclass(d)

    artifacts['PxRecipePalettes.cs'] = _emit_recipe_palettes(r_boards, r_spark_boards)
    artifacts['PxSkillRecipeSpec.cs'] = _emit_recipe_spec_class()
    artifacts['PxSkillRecipeWrapper.cs'] = _emit_recipe_wrapper_base()
    for fname, content in _emit_recipe_spec_table(recipes, r_pal_index, r_spark_index):
        artifacts[fname] = content
    for r in recipes:
        artifacts[r['cls'] + '.cs'] = _emit_recipe_subclass(r)

    changed = 0
    if write:
        for rel, content in artifacts.items():
            if _write(os.path.join(FX_DIR, rel), content):
                changed += 1
    return artifacts, changed


def existing_artifacts():
    """列出当前仓库里属于本脚本产物的文件（薄子类 + 规格表 + 基类/共享表）。"""
    keep = set(GENERATED_KEEP)
    out = set()
    for f in glob.glob(os.path.join(FX_DIR, 'PxDomainSprite*.cs')):
        out.add(os.path.basename(f))
    for f in glob.glob(os.path.join(FX_DIR, 'PxTech*.cs')):
        if 'new PxSkillRecipe(' in open(f, encoding='utf-8').read() \
                or os.path.basename(f).startswith('PxTech'):
            # 仅配方包装薄类由本脚本接管；17 直承 / 214 手写不在此列。
            pass
    for f in glob.glob(os.path.join(FX_DIR, 'PxTech*.cs')):
        s = open(f, encoding='utf-8').read()
        if 'new PxSkillRecipe(' in s:
            out.add(os.path.basename(f))
    for f in glob.glob(os.path.join(FX_DIR, 'PxDomainSpecTable*.cs')):
        out.add(os.path.basename(f))
    for f in glob.glob(os.path.join(FX_DIR, 'PxRecipeSpecTable*.cs')):
        out.add(os.path.basename(f))
    for k in keep:
        out.add(k)
    return out


def clean():
    for rel in existing_artifacts():
        p = os.path.join(FX_DIR, rel)
        if os.path.exists(p):
            os.remove(p)
    print('cleaned generated artifacts in PixelFx')


def check():
    artifacts, _ = generate(write=False)
    diffs = []
    missing = []
    for rel, content in artifacts.items():
        p = os.path.join(FX_DIR, rel)
        if not os.path.exists(p):
            missing.append(rel)
        elif open(p, encoding='utf-8').read() != content:
            diffs.append(rel)
    # 本脚本产物里不应残留旧格式文件（旧手写调色 / 参数字面量）。
    orphan = existing_artifacts() - set(artifacts.keys())
    if missing or diffs or orphan:
        print('CHECK FAILED')
        for m in missing:
            print('  missing:', m)
        for d in diffs:
            print('  diff:', d)
        for o in sorted(orphan):
            print('  orphan:', o)
        return 1
    print('CHECK OK: %d artifacts deterministic, zero diff.' % len(artifacts))
    return 0


def main():
    ap = argparse.ArgumentParser(description=__doc__,
                                 formatter_class=argparse.RawDescriptionHelpFormatter)
    ap.add_argument('--bootstrap', action='store_true', help='从现役 C# 反解 JSON（迁移期一次性）')
    ap.add_argument('--check', action='store_true', help='确定性校验：重新生成与仓库逐字节一致')
    ap.add_argument('--clean', action='store_true', help='删除本脚本生成的产物')
    args = ap.parse_args()

    if args.bootstrap:
        bootstrap()
    elif args.check:
        sys.exit(check())
    elif args.clean:
        clean()
    else:
        _, changed = generate(write=True)
        print('generate: changed=%d files' % changed)


if __name__ == '__main__':
    main()
