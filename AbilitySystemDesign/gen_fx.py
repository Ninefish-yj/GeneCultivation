#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""
超能特效规格生成器（AI 可直接生成版）
读取 data/s*.txt（396条）+ names3.txt + stage_desc3.txt，为每条三段各生成一套完整特效规格：
  A 分镜时间轴 / B 图元组合配方 / C 粒子参数 / D 运镜层 / E 三段独立演变 / F 环境交互
所有参数对齐仓库真实系统（AbilityCodexFx/Art/CombatFxCore/Locales），详见 SCHEMA.md。
三段同源：一段为基线形态，二/三段为升级形态（满阶 capped）。
产出：特效规格文档.md / 特效规格表.csv / 特效规格.json
"""
import glob, os, json, csv, collections

BASE = os.path.dirname(os.path.abspath(__file__))
F = "num name nameEn mech scene cost counter note effect pattern costKind costVal art subArt rgb power radius duration status statusDur tier".split()

# ===== 段级外部手绘帧书指派（独立于 data txt，重跑管线不覆盖）=====
# 结构: { 编号: { 段号(1/2/3): 帧书id } }；仅高阶/终极三段挂手绘帧书。
FRAMEBOOK_MAP = {}
try:
    _mb = os.path.join(BASE, 'framebook_map.json')
    if os.path.isfile(_mb):
        FRAMEBOOK_MAP = json.load(open(_mb, encoding='utf-8'))
except Exception:
    FRAMEBOOK_MAP = {}

# ===== 段级主/副图元指派（独立于 data txt，重跑管线不覆盖）=====
# 结构: { 编号: { 段号(1/2/3): { "art": 键, "sub": 键(可空) } } }；仅覆盖本表列出的段。
ART_MAP = {}
try:
    _ma = os.path.join(BASE, 'art_map.json')
    if os.path.isfile(_ma):
        ART_MAP = json.load(open(_ma, encoding='utf-8'))
except Exception:
    ART_MAP = {}
SERIES_ZH = ['元素','兽化','肉身','感知','心智','空间','时间','生命','死亡','命运','机械','概念']
TIER_NAME = {1:'F级',2:'E级',3:'D级',4:'C级',5:'B级',6:'A级',7:'S级',8:'SS级',9:'SSS级'}

# ===== 合法图元白名单（对齐 AbilityCodexArt.Resolve）=====
LEGAL_ART = set('''DetailedFireVortex DetailedIceLotus DetailedStormCloud DetailedWaterSpout
DetailedWindCyclone DetailedRockSpikes DetailedMetalLotus DetailedWorldTree DetailedHolyWheel
DetailedAbyssRift DetailedVoidDistortion DetailedSoulLantern DetailedBloodMoon DetailedTimeHourglass
DetailedStarChart DetailedSoulChain DetailedCompositeShockRings DetailedPoisonBloom
DetailedHealingBloom DetailedRuneMandal DetailedSealArray DetailedGlassShatter DetailedDebrisCone
DetailedIceBladeArray DetailedMagnetField DetailedTectonicRift
DetailedSeaUpsideDown DetailedThunderPrison DetailedSilentBurst
HandCrack HandRuneGlow HandAsh HandEmber HandScorch HandWaterStain HandVoidWarp HandSparkAir
HandMist HandEmbersFloat HandSoulWisp HandCultivatorMark
AtomRing AtomArc AtomShard AtomChain AtomBeam AtomPillar AtomOrb AtomRune AtomSmoke AtomSpark
AtomCrack AtomWave AtomClockHand AtomSandFlow AtomTimeRipple AtomPortal AtomFoldSeam AtomGravityLens
AtomFateThread AtomConstellation AtomDiceMark AtomBoneSpike AtomUnderworldMist AtomSoulFlame
AtomVineWhip AtomSporeCloud AtomHeartbeatRing'''.split())
AUX_LEGAL = set('''Rings[0] Rings[1] Rings[2] Shocks[0] Shocks[1] Shocks[2] Burst White Zap Blade
Slash Debris Sparks Dust Glint ToonBolt HitStars[0] HitStars[1] HitStars[2]
DivineCircle RuneRing DivineVision'''.split())

# ===== 系别图元升级链（SCHEMA §5）=====
UPGRADE_CHAIN = {
 '元素':['CompositeShockRings','DivineVision'], '兽化':['SoulChain','AbyssRift'],
 '肉身':['GlassShatter','DebrisCone'], '感知':['StarChart','VoidDistortion'],
 '心智':['SealArray','StarChart'], '空间':['VoidDistortion','CompositeShockRings'],
 '时间':['StarChart','VoidDistortion'], '生命':['HealingBloom','HolyWheel'],
 '死亡':['BloodMoon','AbyssRift'], '命运':['RuneMandal','VoidDistortion'],
 '机械':['SealArray','CompositeShockRings'], '概念':['StarChart','DivineVision'],
}
def to_key(name):  # 'CompositeShockRings' -> 'DetailedCompositeShockRings'
    if name in LEGAL_ART or name in AUX_LEGAL: return name  # 已合法键(如 DivineVision)原样返回
    return name if name.startswith('Detailed') else 'Detailed'+name

# ===== Pattern → 真实配方（SCHEMA §3，源自 AbilityCodexFx.cs）=====
# 每项: (主体, 辅助[], 层[], order[], 时长档, 尺寸模板, 速度, 自转, 朝向)
PATTERN_RECIPE = {
 'Burst':      dict(main='art', aux=['Rings[0]'], layers=['Top','Ground'], order=[30,20],
                    rel=0.45, imp=0.28, size=(0.18,0.55), vel=0, spin=90, face=False, ring_size=(0.12,0.55)),
 'Projectile': dict(main='art', aux=['Rings[0]'], layers=['Top','Ground'], order=[32,20],
                    rel=0.42, imp=0.28, size=(0.16,0.30), vel=9, spin=0, face=True, ring_size=(0.12,0.55)),
 'Beam':       dict(main='Blade', aux=['Rings[0]'], layers=['Top','Ground'], order=[34,20],
                    rel=0.28, imp=0.28, size=(0.18,0.12), vel=0, spin=0, face=False, ring_size=(0.12,0.55)),
 'Chain':      dict(main='Zap', aux=['Burst','Zap'], layers=['Top','Top','Ground'], order=[31,30,20],
                    rel=0.28, imp=0.22, size=(0.35,0.35), vel=0, spin=0, face=False, ring_size=(0.12,0.55), count=3),
 'Field':      dict(main='art', aux=['sub'], layers=['Ground','Top'], order=[18,24],
                    rel=0.60, imp=0.30, size=(0.28,0.34), vel=0, spin=12, face=False, sub_size=(0.10,0.28)),
 'Summon':     dict(main='art', aux=['sub','Rings[0]'], layers=['Ground','Top','Ground'], order=[18,30,20],
                    rel=0.60, imp=0.35, size=(0.28,0.34), vel=0, spin=12, face=False, sub_size=(0.10,0.28)),
 'Attach':     dict(main='art', aux=[], layers=['Over'], order=[26],
                    rel=0.60, imp=0.20, size=(0.35,0.35), vel=0, spin=25, face=False),
 'Buff':       dict(main='art', aux=['Sparks'], layers=['Over','Top'], order=[27,28],
                    rel=0.50, imp=0.30, size=(0.20,0.45), vel=0, spin=40, face=False, spark_count=5),
 'Slash':      dict(main='Slash', aux=['Rings[0]'], layers=['Top','Ground'], order=[33,20],
                    rel=0.28, imp=0.28, size=(0.50,0.50), vel=0, spin=0, face=False, ring_size=(0.12,0.55)),
 'Wave':       dict(main='Shocks[1]', aux=['Rings[0]'], layers=['Ground','Ground'], order=[22,20],
                    rel=0.45, imp=0.28, size=(0.15,1.00), vel=0, spin=0, face=False, ring_size=(0.12,0.55)),
}

# ===== effect → 运镜 / 环境 基调 =====
CAMERA_BY_EFFECT = {
 'Damage':('medium','heavy'), 'Dot':('medium','medium'), 'Terrain':('heavy','medium'),
 'Control':('light','light'), 'Debuff':('light',None), 'Move':('light','light'),
 'Shield':(None,None), 'Buff':(None,None), 'Heal':(None,None), 'Summon':(None,'medium'),
 'Utility':('light',None),
}
LENS_BY_PATTERN = {
 'Field':'orbit', 'Summon':'push_in', 'Burst':'pull_out', 'Wave':'pull_out',
 'Projectile':'push_in', 'Beam':'push_in', 'Chain':'push_in', 'Slash':'none',
 'Attach':'none', 'Buff':'none',
}
TERRAIN_BY_ART = {
 'DetailedFireVortex':'Magma','DetailedIceLotus':'Frost','DetailedStormCloud':'Scorch',
 'DetailedWaterSpout':'Flood','DetailedWindCyclone':'Furrow','DetailedRockSpikes':'Crater',
 'DetailedMetalLotus':'Crater','DetailedWorldTree':'Furrow','DetailedHolyWheel':'Scorch',
 'DetailedAbyssRift':'Crater','DetailedVoidDistortion':'Crater','DetailedSoulLantern':'none',
 'DetailedBloodMoon':'Scorch','DetailedTimeHourglass':'none','DetailedStarChart':'none',
 'DetailedSoulChain':'Crater','DetailedCompositeShockRings':'Quake','DetailedPoisonBloom':'Corrode',
 'DetailedHealingBloom':'none','DetailedRuneMandal':'none','DetailedSealArray':'none',
 'DetailedGlassShatter':'Crater','DetailedDebrisCone':'Crater',
}
RESIDUE_BY_COST = {
 'BodyHeat':'scorch','Health':'ember','Blood':'ember','Lifespan':'ash','Memory':'ash',
 'Emotion':'rune_glow','Sense':'rune_glow','Environment':'water_stain','Fate':'rune_glow',
 'Soul':'ash','Sanity':'crack','Time':'rune_glow','Freedom':'crack',
 'Identity':'crack','None':'ember',
}
AMBIENT_BY_SERIES = {
 '元素':'sparks_air','兽化':'mist','肉身':'embers_float','感知':'soul_wisp','心智':'void_warp',
 '空间':'void_warp','时间':'mist','生命':'sparks_air','死亡':'soul_wisp','命运':'void_warp',
 '机械':'embers_float','概念':'void_warp',
}

# ===== 配色工具 =====
def hex2rgb(h):
    h=h.lstrip('0x').lstrip('0X')
    if len(h)!=6: return (255,255,255)
    return tuple(int(h[i:i+2],16) for i in (0,2,4))
def rgb2hex(t): return '0x%02X%02X%02X'%tuple(max(0,min(255,int(x))) for x in t)
def brighten(t,mul):
    # 提亮且轻微饱和：向 255 拉近
    return tuple(v+(255-v)*(mul-1) for v in t)
def goldedge(t):
    # 混入金色 0xFFD700 提边（20%）
    g=(255,215,0)
    return tuple(v*0.8+gi*0.2 for v,gi in zip(t,g))

def fnum(x): return round(float(x),2)

# 图元键→中文语义（让 AI 提示词可读，不必反查英文键）
ART_ZH='''DetailedFireVortex=火旋 DetailedIceLotus=冰莲 DetailedStormCloud=雷云 DetailedWaterSpout=水柱
DetailedWindCyclone=风旋 DetailedRockSpikes=岩刺 DetailedMetalLotus=金属莲 DetailedWorldTree=世界树
DetailedHolyWheel=圣轮 DetailedAbyssRift=深渊裂隙 DetailedVoidDistortion=虚空扭曲 DetailedSoulLantern=魂灯
DetailedBloodMoon=血月 DetailedTimeHourglass=时之沙漏 DetailedStarChart=星图 DetailedSoulChain=魂链
DetailedCompositeShockRings=复合冲击环 DetailedPoisonBloom=毒华 DetailedHealingBloom=愈合之花
DetailedRuneMandal=符文曼陀罗 DetailedSealArray=封印阵 DetailedGlassShatter=碎晶 DetailedDebrisCone=碎屑锥
DivineVision=神形显现'''.strip()
ART_ZH=dict(tok.split('=') for tok in ART_ZH.replace('\n',' ').split() if '=' in tok)
ENV_ZH={'ember':'余烬','scorch':'焦痕','frost':'冰霜','ash':'灰烬','water_stain':'水渍',
 'rune_glow':'符文辉光','crack':'裂痕',
 'none':'无','Crater':'坑洞','Magma':'熔岩','Scorch':'焦土','Furrow':'沟壑','Quake':'震裂',
 'Frost':'冰封','Flood':'水淹','Corrode':'腐蚀',
 'heat_haze':'热浪','mist':'薄雾','sparks_air':'浮空火星','embers_float':'飘浮余烬',
 'void_warp':'虚空扭曲','soul_wisp':'魂火'}
AUX_ZH={'Rings[0]':'细光环','Rings[1]':'中光环','Rings[2]':'宽光环','Shocks[0]':'细冲击波',
 'Shocks[1]':'粗冲击波','Shocks[2]':'巨冲击波','Burst':'中心爆点','White':'受击白闪','Zap':'电弧',
 'Blade':'贯穿剑气','Slash':'月牙斩弧','Debris':'碎石','Sparks':'火花','Dust':'尘雾','Glint':'四芒闪',
 'ToonBolt':'卡通闪电','HitStars[0]':'小命中星','HitStars[1]':'中命中星','HitStars[2]':'大命中星',
 'DivineCircle':'神圣法阵','RuneRing':'符文环','DivineVision':'神形显现'}
SHAKE_ZH={'none':'无震屏','light':'轻微震屏','medium':'中等震屏','heavy':'剧烈震屏'}
LENS_ZH={'none':'固定机位','push_in':'镜头推近','pull_out':'镜头拉远','orbit':'环绕运镜'}

def make_prompt(name,stage_idx,stage_label,tier,patt,art,sub,aux,tl,pa,cm,grad,env,scene,mech,scale,capped):
    """把六类规格串成一段可直接喂给 AI 图像/视频模型的中文演出指令。"""
    artzh=ART_ZH.get(art,art)
    _seen=[]
    for a in aux:
        if a in ('sub', art, sub) or a in _seen: continue
        _seen.append(a)
    auxzh='、'.join(AUX_ZH.get(a,ART_ZH.get(a,a)) for a in _seen)
    subzh=('（第二层复用主图元）' if sub==art else ART_ZH.get(sub,sub)) if sub else ''
    stage_hint=['初觉形态，形态单一、代价轻微','进化形态，同源强化、规模放大',
                '终极形态，触及本源、质变并伴反转'][stage_idx]
    dur=f"起手{tl['windup']}秒、蓄力{tl['charge']}秒、释放{tl['release']}秒、命中{tl['impact']}秒、余韵{tl['settle']}秒（共{tl['total']}秒）"
    cam=f"{SHAKE_ZH.get(cm['shake'],'无震屏')}"+(f"、击停{cm['hitstop_s']}秒" if cm['hitstop_s'] else '')+\
        (f"、{cm['slowmo']}慢动作" if cm['slowmo'] else '')+f"、{LENS_ZH.get(cm['lens'],'固定机位')}"
    envzh=f"地面残留{ENV_ZH.get(env['residue'],env['residue'])}"+\
          (f"、破坏出{ENV_ZH.get(env['terrain'],env['terrain'])}地形" if env['terrain']!='none' else '')+\
          (f"、空气层「{ENV_ZH.get(env['ambient'],env['ambient'])}」" if env['ambient']!='none' else '')
    capnote='（已满阶·形态固化于SSS级，不叠加顶点图元）' if (stage_idx>0 and capped) else ''
    parts=[
      f"【{stage_label}·{name}｜{tier}｜{stage_hint}{capnote}】",
      f"画面神韵：{scene}。机制内核：{mech}。",
      '主体：以「%s」为核心图元（规模×%s）%s%s；' % (
          artzh, scale,
          ('，副图元' + subzh) if subzh else '',
          ('，叠加' + auxzh) if auxzh else ''),
      f"主色{grad['rgb']}、高光{grad['core']}、边缘{grad['edge']}。",
      f"时序：{dur}；粒子从尺寸{pa['size0']}涨到{pa['size1']}、透明度{pa['alpha0']}渐隐至{pa['alpha1']}、寿命{pa['life']}秒、自转{pa['spin']}度每秒。",
      f"运镜：{cam}。",
      f"环境：{envzh}。",
    ]
    return ' '.join(parts)

def load():
    rows=[]
    for fi,f in enumerate(sorted(glob.glob(os.path.join(BASE,'data','s*.txt')))):
        for ln in open(f,encoding='utf-8'):
            ln=ln.strip()
            if not ln or ln.startswith('#'): continue
            p=ln.split('|')
            if len(p)!=21: continue
            r=dict(zip(F,p)); r['series']=SERIES_ZH[fi]; rows.append(r)
    rows.sort(key=lambda r:int(r['num']))
    # 三段名/描述
    n2={};n3={};d2={};d3={}
    for ln in open(os.path.join(BASE,'names3.txt'),encoding='utf-8'):
        ln=ln.strip()
        if ln and not ln.startswith('#'):
            p=ln.split('|')
            if len(p)==3: n2[p[0]]=p[1];n3[p[0]]=p[2]
    for ln in open(os.path.join(BASE,'stage_desc3.txt'),encoding='utf-8'):
        ln=ln.strip()
        if ln and not ln.startswith('#'):
            p=ln.split('|')
            if len(p)==3: d2[p[0]]=p[1];d3[p[0]]=p[2]
    return rows,n2,n3,d2,d3

def build_stage(r, stage_idx, series, name, d2, d3):
    """为某条某段生成完整规格。stage_idx: 0/1/2"""
    tier=int(r['tier'])
    base_tier=min(tier+stage_idx,9)
    capped=(tier+stage_idx)>9
    patt=r['pattern']; rec=PATTERN_RECIPE.get(patt,PATTERN_RECIPE['Burst'])
    power=fnum(r['power']); dur=fnum(r['duration']); radius=fnum(r['radius'])

    # --- B 图元配方 ---
    # 语义锚定：主/副图元三段全程保留能力本图元——火能力升华后仍是火，同源深化，
    # 不因"升阶"换成不相干的冲击波/神形。升级感来自叠加层 + 规模 + 配色 + 时长递进。
    art=r['art']
    sub=r['subArt'] if (r['subArt'] in LEGAL_ART) else None
    # 段级图元指派覆盖（art_map.json）；未列出的段沿用 data txt 本图元。
    _seg = ART_MAP.get(r['num'], {}).get(str(stage_idx + 1), {})
    if _seg.get('art'): art = _seg['art']
    if 'sub' in _seg: sub = _seg['sub'] if _seg['sub'] in LEGAL_ART else None
    scale=[1.0,1.35,1.70][stage_idx] if not capped else [1.0,1.25,1.45][stage_idx]

    # 辅助图元：一段按 Pattern 模板；二/三段叠加同系升级图元 + 法阵（语义增强层）
    aux=list(rec['aux'])
    chain=[to_key(x) for x in UPGRADE_CHAIN[series]]  # [同系升级图元, 顶点图元]
    upgrade_add=[]
    if stage_idx>=1:
        for extra in (chain[0],'RuneRing'):
            if extra not in aux: aux.append(extra); upgrade_add.append(extra)
    if stage_idx==2:
        # 三段：非满阶再叠顶点图元 + 神圣法阵；满阶形态固化，仅常规强化，不升顶点
        for extra in ((chain[1],'DivineCircle') if not capped else ('Burst',)):
            if extra not in aux: aux.append(extra); upgrade_add.append(extra)
    # 校验辅助图元合法（sub 用 Detailed*；其余须在 AUX_LEGAL 或 LEGAL_ART）
    clean_aux=[]
    for a in aux:
        if a=='sub':
            if sub: clean_aux.append(sub)
        elif a in AUX_LEGAL or a in LEGAL_ART: clean_aux.append(a)
    aux=clean_aux

    # --- A 分镜时间轴 ---
    # 起手随 tier，蓄力随 pattern，释放=rec.rel，命中=rec.imp，余韵随 duration
    wind=[0.04,0.05,0.06,0.07,0.08,0.09,0.10,0.11,0.12][min(tier-1,8)]
    charge=fnum(0.08+0.015*min(tier,9))
    release=rec['rel']; impact=rec['imp']
    settle=fnum(max(0.20,min(0.80,dur*0.35)))
    tmul=[1.0,1.4,1.8][stage_idx]
    timeline={'windup':fnum(wind*tmul),'charge':fnum(charge*tmul),
              'release':fnum(release*tmul),'impact':fnum(impact*tmul),
              'settle':fnum(settle*tmul)}
    timeline['total']=fnum(sum(v for k,v in timeline.items() if k!='total'))

    # --- C 粒子参数 ---
    sz0=fnum(rec['size'][0]*power*scale)
    sz1=fnum(rec['size'][1]*power*scale)
    if 'ring_size' in rec:
        ring=(fnum(rec['ring_size'][0]*power*scale),fnum(rec['ring_size'][1]*power*scale))
    elif 'sub_size' in rec:
        ring=(fnum(rec['sub_size'][0]*power*scale),fnum(rec['sub_size'][1]*power*scale))
    else: ring=None
    vel=rec['vel']*scale if rec['vel'] else 0
    life=fnum(max(0.6,dur)*tmul) if patt in ('Field','Summon','Attach') else fnum(release*tmul+impact*tmul)
    spin=rec['spin']*(1+0.2*stage_idx)
    particle={'size0':sz0,'size1':sz1,'alpha0':0.95,'alpha1':0.0,
              'vel':fnum(vel),'life':life,'spin':fnum(spin),
              'face_vel':rec['face'], 'count':rec.get('count',rec.get('spark_count',1))}
    if ring: particle['ring_size']=list(ring)

    # --- D 运镜层 ---
    shake_base,hitstop_base=CAMERA_BY_EFFECT.get(r['effect'],('light',None))
    shake=shake_base or 'none'
    if stage_idx>0 and shake!='none':
        shake={'light':'medium','medium':'heavy','heavy':'heavy'}[shake] if stage_idx==2 else shake
    # 击停：超能阶位 1~9（非 1~13 角色境界），高 power 或高阶触发，随形态递进
    hitstop=None
    if hitstop_base and (power>=1.05 or base_tier>=7):
        hitstop=0.14 if (patt in ('Beam','Slash') and base_tier>=7) else (0.10 if stage_idx==2 else 0.08)
    # 慢动作：Control/Move 且形态达高阶（base_tier>=6）触发，随形态加深
    slowmo=None
    if r['effect'] in ('Control','Move') and base_tier>=6:
        slowmo='0.4x' if stage_idx==2 else '0.6x'
    lens=LENS_BY_PATTERN.get(patt,'none')
    # 三段运镜收束：终极形态常给一个推近或环绕，凸显"登场感"
    if stage_idx==2 and lens=='none' and not capped:
        lens='push_in' if r['effect'] in ('Damage','Summon','Control') else 'orbit'
    camera={'shake':shake,'hitstop_s':hitstop,'slowmo':slowmo,'lens':lens}

    # --- E 三段演变 + 配色 ---
    rgb=hex2rgb(r['rgb'])
    if stage_idx==0: stage_rgb=tuple(rgb)
    elif stage_idx==1: stage_rgb=brighten(rgb,1.15)
    else: stage_rgb=goldedge(brighten(rgb,1.15)) if not capped else brighten(rgb,1.15)
    grad={'rgb':rgb2hex(stage_rgb),'core':rgb2hex(brighten(stage_rgb,1.32)),
          'edge':rgb2hex(tuple(min(255,v+36) if i==2 else v*0.94 for i,v in enumerate(stage_rgb)))}
    fb = FRAMEBOOK_MAP.get(r['num'], {}).get(str(stage_idx + 1), '') or ''
    evolve={'stage':['一段','二段','三段'][stage_idx],'name':name,
            'tier':TIER_NAME[base_tier],'capped':capped,
            'art':art,'sub_art':sub,'framebook': fb if stage_idx >= 1 else '',
            'rgb':grad['rgb'],'scale':scale,'t_mult':tmul,
            'upgrade_add':upgrade_add,
            'desc':[r['mech'],d2.get(r['num'],''),d3.get(r['num'],'')][stage_idx]}

    # --- F 环境交互 ---
    terrain=TERRAIN_BY_ART.get(r['art'],'none')
    if r['effect'] not in ('Damage','Dot','Terrain','Control') and terrain!='none' and stage_idx==0:
        terrain='none'  # 非破坏类一段不破坏地形
    if stage_idx==2 and terrain!='none': terrain=terrain  # 三段保留地形痕迹
    residue=RESIDUE_BY_COST.get(r['costKind'],'ember')
    ambient=AMBIENT_BY_SERIES.get(series,'none')
    env={'terrain':terrain,'residue':residue,'ambient':ambient}

    # --- 语义校准提示（给 AI 的神韵锚点，三段各自独立）---
    # 一段=初觉画面(scene)；二/三段=各自的升华描述，杜绝三段共用同一画面。
    stage_scene=[r['scene'], d2.get(r['num'],''), d3.get(r['num'],'')][stage_idx]
    anchor={
      'mechanism':r['mech'],
      'scene':stage_scene,
      'cost':r['cost'],
      'note':r['note'],
    }
    # --- AI 演出提示词：把六类参数串成一段可直接喂图/视频模型的自然语言指令 ---
    ai_prompt=make_prompt(name,stage_idx,evolve['stage'],TIER_NAME[base_tier],patt,
                          art,sub,aux,timeline,particle,camera,grad,env,stage_scene,r['mech'],scale,capped)

    # 合法性自检（主图元允许 23 个 Detailed*，或顶点图元 DivineVision 等辅助键）
    assert art in LEGAL_ART or art in AUX_LEGAL, f'{r["num"]} 段{stage_idx} 非法主图元 {art}'
    for a in clean_aux:
        assert a in AUX_LEGAL or a in LEGAL_ART, f'{r["num"]} 段{stage_idx} 非法辅助 {a}'
    for k in rec['layers']:
        assert k in ('Ground','Top','Over'), f'非法层 {k}'

    return {'num':r['num'],'stage':stage_idx+1,'name':name,'series':series,
            'pattern':patt,'tier':TIER_NAME[base_tier],'capped':capped,
            'timeline':timeline,'cast':{'art':art,'sub_art':sub,'framebook': fb if stage_idx == 0 else '','aux':aux,
                                        'layers':rec['layers'],'order':rec['order']},
            'particle':particle,'camera':camera,'evolve':evolve,'grad':grad,'env':env,'anchor':anchor,
            'ai_prompt':ai_prompt}

def main():
    rows,n2,n3,d2,d3=load()
    allst=[]
    for r in rows:
        names=[r['name'],n2.get(r['num'],''),n3.get(r['num'],'')]
        for si in range(3):
            allst.append(build_stage(r,si,r['series'],names[si],d2,d3))
    assert len(allst)==len(rows)*3, len(allst)

    # ===== JSON（主，机器/AI 可消费）=====
    obj={'schema':'SCHEMA.md','count':len(allst),
         'note':'三段同源：一段基线、二三段升级；capped=true 表示满阶不再升图元',
         'stages':allst}
    json.dump(obj,open(os.path.join(BASE,'特效规格.json'),'w',encoding='utf-8'),ensure_ascii=False,indent=1)

    # ===== CSV（扁平，Excel/检索）=====
    cols=['编号','段','技能名','系','形态Pattern','阶位','满阶',
          '起手s','蓄力s','释放s','命中s','余韵s','总时长s',
          '主图元','副图元','辅助图元','层级','叠放序',
          '尺寸0','尺寸1','速度','寿命s','自转','朝向','粒子数',
          '震屏','击停','慢动作','运镜',
          '演变图元','演变RGB','核心色','边缘色','规模倍数',
          '地形','残留','氛围','机制文案','画面文案','AI演出提示词']
    with open(os.path.join(BASE,'特效规格表.csv'),'w',newline='',encoding='utf-8-sig') as f:
        w=csv.writer(f); w.writerow(cols)
        for s in allst:
            t=s['timeline'];c=s['cast'];p=s['particle'];cm=s['camera'];e=s['evolve'];g=s['grad'];en=s['env'];a=s['anchor']
            w.writerow([s['num'],s['stage'],s['name'],s['series'],s['pattern'],s['tier'],s['capped'],
                t['windup'],t['charge'],t['release'],t['impact'],t['settle'],t['total'],
                c['art'],c['sub_art'] or '', '/'.join(c['aux']), '/'.join(c['layers']), '/'.join(map(str,c['order'])),
                p['size0'],p['size1'],p['vel'],p['life'],p['spin'],p['face_vel'],p['count'],
                cm['shake'],cm['hitstop_s'] or '',cm['slowmo'] or '',cm['lens'],
                e['art'],e['rgb'],g['core'],g['edge'],e['scale'],
                en['terrain'],en['residue'],en['ambient'],a['mechanism'],a['scene'],s['ai_prompt']])

    # ===== 人读文档 =====
    doc=[
      '# 超能特效规格（AI 可直接生成版）','',
      '> 396 条 × 3 段 = **1188 套完整特效规格**。每段含六类字段：分镜时间轴 / 图元组合配方 / 粒子参数 / 运镜层 / 三段独立演变 / 环境交互。',
      '> 每段另附一段 **AI 演出提示词**——把六类参数串成可直接喂图像/视频模型的中文指令，实现"读后即生成"。',
      '> 三段画面锚点各自独立（一段=初觉画面，二/三段=各自升华描述），杜绝共用。',
      '> 字段口径与取值域见 `SCHEMA.md`；一段对齐现有 `AbilityCodexFx` 真实配方，二/三段为升级蓝图（满阶 capped）。','',
      '---','']
    for s in allst:
        t=s['timeline'];c=s['cast'];p=s['particle'];cm=s['camera'];e=s['evolve'];g=s['grad'];en=s['env'];a=s['anchor']
        doc+=[
          f"## {s['num']} · {s['name']} — {['一段','二段','三段'][s['stage']-1]}（{s['tier']}｜{s['pattern']}）"+('【满阶固化】' if s['capped'] else ''),
          '',
          f"**机制**：{a['mechanism']}",
          f"**画面锚点**：{a['scene']}",
          '',
          f"> **AI 演出提示词**（可直接喂图像/视频模型）：{s['ai_prompt']}",
          '',
          '**A 分镜时间轴**：'+f"起手 {t['windup']}s → 蓄力 {t['charge']}s → 释放 {t['release']}s → 命中 {t['impact']}s → 余韵 {t['settle']}s（总 {t['total']}s）",
          f"**B 图元配方**：主 `{c['art']}`｜副 `{c['sub_art'] or '—'}`｜辅助 `{('/'.join(c['aux'])) or '—'}`",
          f"　层级/叠放序：{' / '.join(c['layers'])} ｜ order {c['order']}",
          '**C 粒子参数**：'+f"尺寸 {p['size0']}→{p['size1']}｜透明度 {p['alpha0']}→{p['alpha1']}｜速度 {p['vel']}｜寿命 {p['life']}s｜自转 {p['spin']}°/s｜朝向 {'随速度' if p['face_vel'] else '固定'}"+(f"｜环 {p['ring_size']}" if 'ring_size' in p else ''),
          '**D 运镜层**：'+f"震屏 {cm['shake']}｜击停 {cm['hitstop_s'] or '无'}｜慢动作 {cm['slowmo'] or '无'}｜镜头 {cm['lens']}",
          '**E 三段演变**：'+f"{e['stage']}「{e['name']}」{e['tier']}｜主图元 `{e['art']}`（语义锚定不变）｜色 `{e['rgb']}`（核心 {g['core']}／边缘 {g['edge']}）｜规模 ×{e['scale']}｜时长 ×{e['t_mult']}"+('【满阶·形态固化】' if e['capped'] else ''),
          f"　升级叠加层：{'、'.join(e['upgrade_add']) if e['upgrade_add'] else '无（一段基准）'}",
          f"　升华描述：{e['desc']}",
          '**F 环境交互**：'+f"地形 {en['terrain']}｜残留 {en['residue']}｜氛围 {en['ambient']}",
          '',
        ]
    open(os.path.join(BASE,'超能特效规格.md'),'w',encoding='utf-8').write('\n'.join(doc))

    print(f'生成完成：1188 段规格')
    print(f'  超能特效规格.md / 特效规格表.csv / 特效规格.json')
    print(f'  主图元种类:',len(set(s['cast']['art'] for s in allst)))
    print(f'  满阶段数:',sum(1 for s in allst if s['capped']))

if __name__=='__main__':
    main()
