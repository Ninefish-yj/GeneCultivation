#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""
超能机制与技能体系生成器
读取 data/s*.txt（396条）+ names3.txt（三段独立升华名），为每条：
  1) 精配独特的(本源基因 + 机制基因 + 阶位)映射
  2) 生成完整技能体系（7维度 + 三段成长：本名/二段/三段）
  3) 异能品质沿用超能固有 Tier(1~9)；三段成长映射真实进化链（AbilityCodexEvolution）
产出：设计文档 md / 映射表 csv+json / 结构化源数据

三段成长口径（全部来自仓库真实代码，不新造境界名）：
  - 超能阶位名 TierName：1~9 阶 = F级~SSS级（AbilityCodexEvolution.TierName）
  - 进化链：同系内由低阶向高阶晋升，进化到目标阶需「角色境界 ≥ MinRealm[目标]、觉醒年限 ≥ MinYears[目标]」
    MinRealm={0,0,3,5,7,9,11}  MinYears={0,0,2,5,10,20,30}（AbilityCodexEvolution）
  - 三段切片：一段=觉醒固有品质形态；二段=进化至 Tier+1；三段=进化至 Tier+2（封顶 SSS级/9 阶）
  - 角色境界中文代号（Locales/cz.json Divine_N_name）：1~7=F~S级，8~13=称号/天灾/使徒/登神/真神/超神级
"""
import glob, os, re, json, csv, collections, hashlib

BASE = os.path.dirname(os.path.abspath(__file__))
F = "num name nameEn mech scene cost counter note effect pattern costKind costVal art subArt rgb power radius duration status statusDur tier".split()
SERIES_ZH = ['元素','兽化','肉身','感知','心智','空间','时间','生命','死亡','命运','机械','概念']
SERIES_EN = ['Element','Beast','Body','Perception','Mind','Space','Time','Life','Death','Fate','Machine','Concept']

# 异能品质 = 超能本身的固有属性（entry.Tier 1~9，觉醒定相终身锁定），
# 决定稀有度与战力品质乘区（SuperpowerPact.GetQualityMultiplier）——品质归超能本身，不另造品阶。
# 三段成长 = 真实进化链（AbilityCodexEvolution）的切片，按每条超能固有 Tier 动态计算。
# 能力进化不是"原名·后缀"，而是同源深化、换更高级的独立名字。

# 超能阶位名（AbilityCodexEvolution.TierName，1~9 阶）
TIER_NAME = {1:'F级', 2:'E级', 3:'D级', 4:'C级', 5:'B级', 6:'A级', 7:'S级', 8:'SS级', 9:'SSS级'}
# 进化到目标 Tier 的门槛（AbilityCodexEvolution.MinRealm / MinYears，索引=目标 Tier）
MIN_REALM = {0:0, 1:0, 2:0, 3:3, 4:5, 5:7, 6:9, 7:11, 8:12, 9:13}
MIN_YEARS = {0:0, 1:0, 2:2, 3:5, 4:10, 5:20, 6:30, 7:45, 8:65, 9:90}
# 角色境界中文代号（Locales/cz.json · Divine_N_name），用于说明解锁门槛对应的修炼境界
REALM_NAME = {1:'F级', 2:'E级', 3:'D级', 4:'C级', 5:'B级', 6:'A级', 7:'S级',
              8:'称号级', 9:'天灾级', 10:'使徒级', 11:'登神级', 12:'真神级', 13:'超神级'}

def stage_info(base_tier, offset):
    """按超能固有 Tier + 进化偏移量，返回一段切片的真实阶位/名字定位/解锁门槛。"""
    target = min(base_tier + offset, 9)
    tn = TIER_NAME[target]
    if offset == 0:
        return {'tier':target, 'tier_name':tn, 'realm_gate':'觉醒定相即得',
                'years_gate':'—', 'realm_min':0, 'years_min':0,
                'desc':'觉醒即得，形态单一、代价轻微',
                'capped':False}
    capped = (base_tier + offset) > 9
    realm = MIN_REALM.get(target, 0)
    years = MIN_YEARS.get(target, 0)
    if capped:
        # 封顶段仍需最高门槛：0/0 会让 StageOf 从高段判定时恒真，跳过二段门槛。
        cap_realm, cap_years = MIN_REALM[9], MIN_YEARS[9]
        return {'tier':target, 'tier_name':tn,
                'realm_gate':f'进化链已满阶·SSS级为上限（需境界≥{cap_realm}阶）',
                'years_gate':f'觉醒满{cap_years}年',
                'realm_min':cap_realm, 'years_min':cap_years,
                'desc':'同系进化链终点，形态固化于 SSS级', 'capped':True}
    desc = ('同源进阶，威力翻倍' if offset == 1 else '触及能力本源，质变并伴随反转代价')
    return {'tier':target, 'tier_name':tn,
            'realm_gate':(f'角色境界≥{realm}阶' if realm else '无境界门槛'),
            'years_gate':(f'觉醒满{years}年' if years else '—'),
            'realm_min':realm, 'years_min':years,
            'desc':desc, 'capped':False}

STAGES = [
    ('一段', 0, '觉醒固有品质形态'),
    ('二段', 1, '进化至 Tier+1'),
    ('三段', 2, '进化至 Tier+2'),
]

ART_GENE = [
 (['Fire','Flame','Ember','Blaze','Pyre','Cinder','Magma'],'fire'),
 (['Water','Tide','Wave','Dew','Rain','Spout'],'water'),
 (['Ice','Frost','Snow','Glacier'],'frost'),
 (['Storm','Lightning','Thunder','Bolt','Zap'],'thunder'),
 (['Wind','Cyclone','Gale'],'wind'),
 (['Rock','Earth','Stone','Quake','Spike'],'earth'),
 (['Poison','Venom','Toxin','Blight'],'poison'),
 (['Bloom','Thorn','Vine','Leaf','Wood','Mycelium'],'wood'),
 (['Sand','Dune','Quicksand','Grit'],'sand'),
 (['Crystal','Prism','Shard','Gem','Lattice'],'crystal'),
 (['Illusion','Mirage','Phantom','Delusion'],'illusion'),
 (['Sound','Resonance','Chord','Shriek','Buzz','Wave'],'sound'),
 (['Light','Holy','Radiance','Dawn'],'light'),
 (['Shadow','Dark','Night','Ghost','Soul'],'shadow'),
 (['Metal','Steel','Iron','Blade','Edge','Gear'],'metal'),
 (['Blood','Crimson'],'blood'),
 (['Bone','Death','Grave','Corpse','Skull'],'death'),
 (['Star','Cosmic','Gravity','Portal','Rift','Void','Abyss'],'spacetime'),
 (['Seal','Rune','Mandal'],'myth'),
 (['Tree','World','Seed','Flower'],'nature'),
]
MECH_ZH = {'strike':'击','burn':'灼','chain':'溅','control':'控','domain':'域','drain':'摄',
           'erode':'蚀','evade':'避','guard':'御','heal':'愈','reflect':'反','summon':'召'}
ESS_ZH = {'fire':'火','water':'水','frost':'冰','thunder':'雷','wind':'风','earth':'土','wood':'木',
          'metal':'金','light':'光','shadow':'暗','blood':'血','death':'死','life':'生','fortify':'强',
          'beast':'兽','psychic':'精','spacetime':'空','fate':'命','celestial':'星','myth':'神',
          'nature':'然','summon':'召','poison':'毒','sand':'砂','crystal':'晶','illusion':'幻','sound':'音'}
ESS_EFFECT = {
 'fire':'攻击吸血','water':'损血回蓝','frost':'攻击减速','thunder':'概率连锁闪电','wind':'护甲转攻速',
 'earth':'法力转护甲','wood':'每秒回血','metal':'无视护甲','light':'治疗增强','shadow':'暴伤增强',
 'blood':'吸血增强','death':'击杀回血','life':'最大生命提升','fortify':'护甲提升','beast':'狂暴增伤',
 'psychic':'感知范围提升','spacetime':'时间减速增强','fate':'幸运提升','celestial':'经验获取提升',
 'myth':'全属性提升','nature':'全属性提升','summon':'召唤物增强',
 'poison':'攻击附带持续侵蚀','sand':'流沙卸力护甲提升','crystal':'棱晶折射无视部分护甲',
 'illusion':'幻象扰乱判断','sound':'声波概率震慑',
}
PASSIVE_BY_ESS = {
 'fire':'浴火','water':'润物','frost':'凝霜','thunder':'引雷','wind':'御风','earth':'磐石',
 'wood':'生息','metal':'锐金','light':'圣辉','shadow':'匿影','blood':'嗜血','death':'摄魄',
 'life':'长生','fortify':'金刚','beast':'兽性','psychic':'灵觉','spacetime':'时滞','fate':'天缘',
 'celestial':'星耀','myth':'神谕','nature':'造化','summon':'唤灵',
 'poison':'蚀毒','sand':'流砂','crystal':'棱晶','illusion':'迷幻','sound':'鸣音',
}
MECH_EFFECT = {
 'strike':'攻击力增强','burn':'持续灼烧伤害增强','chain':'溅射伤害增强','control':'控制时长增强',
 'domain':'领域范围增强','drain':'吸血效果增强','erode':'减甲/削韧增强','evade':'移动与闪避增强',
 'guard':'护甲增强','heal':'最大生命与治疗增强','reflect':'伤害减免增强','summon':'召唤数量与强度增强',
}
TRIGGER_BY_COST = {
 'Health':'气血低于四成','Blood':'失血之际','Lifespan':'寿命将尽','Memory':'记忆模糊时',
 'Emotion':'情绪激荡','Sense':'感官受扰','Environment':'借地势之力','Fate':'运势翻转时',
 'Soul':'魂魄震荡','Sanity':'心神临界','Time':'时序错乱','Freedom':'受困之时',
 'Identity':'自我动摇','BodyHeat':'体温骤变','None':'蓄势之后',
}

# —— 精修文案库：让触发/连招/被动/机制解读按语义多样表达，杜绝千篇一律的套话 ——
# 触发：按代价类型给 2 种措辞（避免"自动触发一次弱化版XX"×396）
TRIGGER_VERB = {
 'Health':['本能迸发一次','胸口一热自行外放一次'],
 'Blood':['创口处被迫催动一次','血气躁动泄出一击'],
 'Lifespan':['大限临近被逼出一次','寿元震颤勉强提起一次'],
 'Memory':['刹那走火一次','忘却边缘无意识溢出一次'],
 'Emotion':['心潮翻涌无意带出一次','心绪失控自行引爆一次'],
 'Sense':['本能反扑一次','知觉错乱被牵动一次'],
 'Environment':['顺着余势带出一次','与地气共鸣流转一次'],
 'Fate':['被命运推着用出一次','气机逆转偶然应验一次'],
 'Soul':['本能护主一次','灵台震荡自发显形一次'],
 'Sanity':['被压力逼出一次','理智悬丝走火一次'],
 'Time':['被光阴拽出一次','断点处被动触发一次'],
 'Freedom':['强行挣出一次','束缚加身反弹一次'],
 'Identity':['下意识使出一次','心相错乱本能流露一次'],
 'BodyHeat':['身体自发调节一次','冷热失衡本能外放一次'],
 'None':['自然宣泄一次','气息流转到顶点自行施放一次'],
}
# 连招：按机制类型描述与伙伴如何配合（替代"联动可触发系列共鸣"）
COMBO_VERB = {
 'strike':['正面硬撼，其子以巧劲补位','强攻压阵，其子乘隙切入'],
 'burn':['灼烧铺场，其子收网收割','以持续伤害消磨，其子补上致命一击'],
 'chain':['连锁牵制群敌，其子逐个突破','溅射打开局面，其子定点清除'],
 'control':['先手控住，其子从容输出','锁死要害，其子接上连段'],
 'domain':['铺开领域压制，其子于域内生效','以场域改写战局，其子借势发力'],
 'drain':['先吸取敌方本源，其子将战果兑现','以损耗换资源，其子完成收割'],
 'erode':['削弱敌方根基，其子趁虚而入','削减护甲与韧性，其子一击贯穿'],
 'evade':['身法牵扯走位，其子觅得空档','以灵动扰乱视线，其子后发制人'],
 'guard':['正面扛下冲击，其子伺机反击','以防御稳住阵脚，其子发起反攻'],
 'heal':['续航托底，其子放手强攻','以治疗稳住血线，其子持续压制'],
 'reflect':['反弹敌方攻势，其子顺势追击','以彼之道还施，其子补刀'],
 'summon':['唤出助力牵制，其子专注主攻','以召唤分摊压力，其子直取要害'],
}
# 被动：按本源基因给一句具象的常驻效果（替代"持有即生效，对应 gene_xxx"）
PASSIVE_DESC = {
 'fire':'身周常有暖意，火种不易熄灭','water':'体液随潮起落，伤口渗血偏少','frost':'呼出的白气常年不散，指尖偏凉',
 'thunder':'毛发时而倒竖，周身隐隐有细响','wind':'步履轻快，衣角无风自动','earth':'脚踏实地，站桩稳如生根',
 'wood':'气息带草木清苦，小伤自愈偏快','metal':'皮肤透金属冷泽，指节叩之有声','light':'眉间似有微光，暗处尤为清晰',
 'shadow':'身形易没入暗处，影子比常人浓','blood':'血色偏浓，愈合后少留疤','death':'气息微冷，活物近之本能疏离',
 'life':'面色温润，精力回复较常人快','fortify':'筋骨结实，抗打击力强','beast':'瞳孔在暗处泛光，感官敏锐',
 'psychic':'直觉格外灵敏，易察觉窥视','spacetime':'周身寸许总有些许错位感','fate':'偶有巧合护身，逢凶常能化吉',
 'celestial':'眉眼清朗，似被星光映过','myth':'气度沉静，诸邪近身稍缓','nature':'亲近草木，走入林间格外安宁',
 'summon':'意念所及，器械与兽类更易响应',
 'poison':'气息带腥甜毒气，皮肉偏易溃烂','sand':'步履带起细沙，落脚沉稳干燥',
 'crystal':'体表偶透棱光，指尖冷硬','illusion':'身影偶尔重影，看人时若有恍惚',
 'sound':'呼吸间自带低鸣，周遭微有共振',
}
# 效果/演出中文映射（机制解读句子里不直接暴露英文字段值）
EFF_ZH = {'Damage':'伤害','Move':'位移','Control':'控制','Debuff':'减益','Shield':'护盾','Buff':'增益',
          'Dot':'持续伤害','Summon':'召唤','Heal':'治疗','Utility':'功能','Terrain':'地形'}
PAT_ZH = {'Burst':'爆发','Wave':'波动','Chain':'连锁','Field':'领域','Attach':'附着','Buff':'增益',
          'Projectile':'投射','Slash':'斩击','Beam':'光束','Summon':'召唤'}
# 机制解读：三种句式按编号轮换，避免"以X为本源…演出为Y形态…"×396
MECH_TPL = [
 '以{ess}为本源，{eff}；战斗中以{pat}之势承载{ef}之效',
 '{ess}作根基，{eff}为其骨；外显{pat}，内主{ef}',
 '取{ess}之性，{eff}；一旦催动，便以{pat}的形态作用于{ef}',
]

def load_names3():
    """读取三段独立升华名：num -> (二段名, 三段名)。一段名即本名。"""
    d={}
    path=os.path.join(BASE,'names3.txt')
    for ln in open(path,encoding='utf-8'):
        ln=ln.strip()
        if not ln or ln.startswith('#'):continue
        p=ln.split('|')
        if len(p)==3:
            d[p[0]]=(p[1],p[2])
    return d

def load_rows():
    rows=[]
    for f in sorted(glob.glob(os.path.join(BASE,'data','s*.txt'))):
        for ln in open(f,encoding='utf-8'):
            ln=ln.strip()
            if not ln or ln.startswith('#'):continue
            p=ln.split('|')
            if len(p)==21:
                d=dict(zip(F,p)); d['series']=SERIES_EN[(int(d['num'])-1)//33]
                rows.append(d)
    rows.sort(key=lambda r:int(r['num']))
    return rows

def art_gene(r):
    a=r['art'];s=r['subArt']
    for kws,g in ART_GENE:
        for k in kws:
            if k.lower() in a.lower():return g
    for kws,g in ART_GENE:
        for k in kws:
            if k.lower() in s.lower():return g
    return None

def pick_essence(r, used_counter, pair_counter, mech, rank):
    """语义强约束：只在语义合理的候选池内分散，绝不退化到全池。"""
    num=int(r['num'])
    sem=[]
    def add(x):
        if x and x not in sem: sem.append(x)
    ser=r['series']
    g=art_gene(r)
    if g:add(g)
    SER_POOL={
      'Element':['fire','water','frost','thunder','wind','earth','light','poison','crystal','sound'],
      'Beast':['beast','wind','wood','psychic','blood','nature'],
      'Body':['fortify','metal','blood','life','earth','beast','sand'],
      'Perception':['psychic','fate','light','spacetime','celestial','illusion'],
      'Mind':['psychic','shadow','fate','celestial','blood','illusion'],
      'Space':['spacetime','psychic','wind','celestial'],
      'Time':['spacetime','fate','celestial','frost'],
      'Life':['life','wood','nature','light','water'],
      'Death':['death','blood','shadow','frost','earth','poison'],
      'Fate':['fate','celestial','spacetime','light','myth'],
      'Machine':['metal','thunder','fortify','earth','light'],
      'Concept':['myth','celestial','psychic','fate','spacetime','illusion'],
    }
    for x in SER_POOL.get(ser,[]):add(x)
    if r['status']=='burning':add('fire')
    if r['status']=='poisoned':add('poison')
    if r['status']=='frozen':add('frost')
    if r['effect']=='Heal':add('life');add('light')
    if r['effect']=='Summon':add('summon')
    if r['effect']=='Move':add('wind')
    trio_counter=pair_counter
    def score(k):
        return (trio_counter.get((k,mech,rank),0), used_counter.get(k,0), sem.index(k))
    best=min(sem, key=score)
    used_counter[best]=used_counter.get(best,0)+1
    trio_counter[(best,mech,rank)]=trio_counter.get((best,mech,rank),0)+1
    return best

def pick_mechanism(r):
    e=r['effect'];p=r['pattern'];st=r['status'];ck=r['costKind'];num=int(r['num'])
    ser=r['series']
    if e=='Summon' or p=='Summon':return 'summon'
    if e=='Heal':return 'heal'
    if e=='Shield' or st=='shield':
        return 'reflect' if p in ('Attach','Field') and ser in ('Concept','Machine','Death') else 'guard'
    if e=='Buff' and st=='dodge':return 'evade'
    if e=='Buff' and st=='rage':return 'domain' if p=='Field' else 'strike'
    if e=='Dot' or st in ('burning','poisoned'):
        if st=='poisoned' or ser=='Life':return 'erode'
        return 'burn'
    if e=='Damage':
        if p in ('Chain','Wave','Burst'):return 'chain'
        if ck in ('Blood','Soul','Lifespan'):return 'drain'
        return 'strike'
    if e=='Control' and p=='Field':return 'domain'
    if e=='Control' and st in ('stunned','frozen'):return 'control'
    if e=='Debuff' and st in ('slowness','slow'):return 'evade'
    if e=='Debuff' and p=='Field':return 'domain'
    if e=='Move':return 'evade'
    if ck in ('Health','Blood','Soul','Lifespan'):return 'drain'
    if e=='Utility':
        if p in ('Field','Wave'):return 'chain'
        if ck in ('Fate','Sanity','Time'):return 'domain'
        return 'strike'
    if ck in ('Memory','Emotion','Sense'):return 'erode'
    if p in ('Field','Chain'):return 'domain'
    return 'strike'

def load_stage_desc():
    """读取二段/三段独立升华描述：num -> (二段文案, 三段文案)。"""
    d={}
    path=os.path.join(BASE,'stage_desc3.txt')
    for ln in open(path,encoding='utf-8'):
        ln=ln.strip()
        if not ln or ln.startswith('#'):continue
        p=ln.split('|')
        if len(p)==3:
            d[p[0]]=(p[1],p[2])
    return d

def build():
    rows=load_rows()
    names3=load_names3()
    stage_desc=load_stage_desc()
    used=collections.Counter()
    pair_counter=collections.Counter()
    combo_counter=collections.Counter()
    out=[]
    for r in rows:
        mgene=pick_mechanism(r)
        t=int(r['tier'])
        base_rank = 1 if t<=2 else 2 if t==3 else 3 if t==4 else 4 if t==5 else 5 if t==6 else 6
        jitter = int(hashlib.md5(r['num'].encode()).hexdigest(),16) % 3
        gene_rank = base_rank-1 if (jitter==0 and base_rank>1) else base_rank
        ess=pick_essence(r,used,pair_counter,mgene,gene_rank)
        combo_counter[(ess,mgene,gene_rank)]+=1
        # 三段独立升华名（无·后缀）
        n2,n3=names3[r['num']]
        n1=r['name']
        idx=int(r['num'])
        ess_img=PASSIVE_BY_ESS.get(ess,'天赋')
        passive=ess_img+'·'+n1
        passive_desc=PASSIVE_DESC.get(ess,'天赋异禀，常驻生效')
        # 触发：代价情境 + 按类型轮换的施放措辞
        ck=r['costKind']; tv=TRIGGER_VERB.get(ck,TRIGGER_VERB['None'])
        trigger_cond=TRIGGER_BY_COST.get(ck,'蓄势之后')
        trigger=f"{trigger_cond}，{tv[idx%2]}"
        # 机制解读：三种句式轮换
        eszh0=ESS_ZH.get(ess,ess); meff=MECH_EFFECT.get(mgene,'战斗效能提升')
        patzh=PAT_ZH.get(r['pattern'],r['pattern']); effzh=EFF_ZH.get(r['effect'],r['effect'])
        mech_desc=MECH_TPL[idx%3].format(ess=eszh0,eff=meff,pat=patzh,ef=effzh)
        # 二段/三段升华描述
        d2,d3=stage_desc.get(r['num'],('同源进阶，形态深化','触及本源，质变并伴随反转代价'))
        out.append({
            **r,
            'ess':ess,'mgene':mgene,'rank':gene_rank,
            'ess_gene':f'gene_ess_{ess}_{gene_rank}',
            'mech_gene':f'gene_mech_{mgene}_{gene_rank}',
            'n1':n1,'n2':n2,'n3':n3,
            'passive':passive,'passive_desc':passive_desc,'trigger':trigger,
            'mech_desc':mech_desc,'d2':d2,'d3':d3,
        })
    # 连招伙伴
    byser=collections.defaultdict(list)
    for o in out:byser[o['series']].append(o)
    for o in out:
        peers=[x for x in byser[o['series']] if x['num']!=o['num']]
        peer=next((x for x in peers if x['mgene']!=o['mgene']), peers[0])
        o['combo']=f"{peer['name']}（{peer['num']}）"
        cv=COMBO_VERB.get(o['mgene'],COMBO_VERB['strike'])
        o['combo_desc']=f"{cv[0]}——与{o['combo']}联手"
    uniq=len(combo_counter)
    print(f'条目:{len(out)} 唯一(本源,机制,阶位)组合:{uniq} 唯一率:{uniq/len(out)*100:.1f}%')
    return out

def emit_docs(rows):
    # 为每条预计算三段切片（含真实阶位/门槛）
    stage_map={}
    for r in rows:
        t=int(r['tier'])
        stage_map[r['num']]=[stage_info(t,s[1]) for s in STAGES]
    # CSV
    with open(os.path.join(BASE,'机制基因映射表.csv'),'w',newline='',encoding='utf-8-sig') as f:
        w=csv.writer(f)
        w.writerow(['编号','名称','英文名','系列','异能品质Tier','本源基因','机制基因','基因阶位',
                    '一段名','一段阶位','一段解锁','一段机制文案',
                    '二段名','二段阶位','二段解锁','二段升华描述',
                    '三段名','三段阶位','三段解锁','三段升华描述',
                    '被动','被动常驻','触发条件','连招配合','机制解读'])
        for r in rows:
            s1,s2,s3=stage_map[r['num']]
            w.writerow([r['num'],r['name'],r['nameEn'],r['series'],r['tier'],r['ess_gene'],r['mech_gene'],r['rank'],
                        r['n1'],s1['tier_name'],s1['realm_gate'],r['mech'],
                        r['n2'],s2['tier_name'],s2['realm_gate'],r['d2'],
                        r['n3'],s3['tier_name'],s3['realm_gate'],r['d3'],
                        r['passive'],r['passive_desc'],r['trigger'],r['combo_desc'],r['mech_desc']])
    # JSON
    js=[]
    for r in rows:
        t=int(r['tier']); sm=stage_map[r['num']]
        item={k:r[k] for k in ['num','name','nameEn','series','tier','ess_gene','mech_gene','mgene','ess','rank',
                                    'passive','passive_desc','trigger','combo','combo_desc','mech_desc','effect','pattern','costKind','status']}
        item['quality_tier']=t  # 异能品质：超能固有阶位1~9，觉醒定相终身锁定
        item['tier_name']=TIER_NAME[t]
        refined=[r['mech'],r['d2'],r['d3']]
        item['stages']=[
            {'order':STAGES[i][0],'name':nm,'offset':STAGES[i][1],
             'target_tier':sm[i]['tier'],'tier_name':sm[i]['tier_name'],
             'realm_gate':sm[i]['realm_gate'],'years_gate':sm[i]['years_gate'],
             'realm_min':sm[i]['realm_min'],'years_min':sm[i]['years_min'],
             'desc':refined[i],'capped':sm[i]['capped']}
            for i,nm in enumerate([r['n1'],r['n2'],r['n3']])
        ]
        item['n1']=r['n1'];item['n2']=r['n2'];item['n3']=r['n3']
        item['mechanism']=r['mech']
        item['scene']=r['scene']; item['counter']=r['counter']; item['cost']=r['cost']; item['note']=r['note']
        js.append(item)
    json.dump(js,open(os.path.join(BASE,'机制基因映射表.json'),'w',encoding='utf-8'),ensure_ascii=False,indent=1)
    # 设计文档
    lines=['# 超能机制与技能体系设计（396 条）','',
           '> WorldBox 基因修炼模组 · 基于最新 main 分支超能图鉴系统','',
           '> 每段含：专属基因机制映射（本源+机制+阶位）+ 完整技能体系（三段成长 + 主动/被动/触发/连招/克制/代价/彩蛋）','',
           '> **异能品质** = 超能本身的固有阶位（Tier 1~9），觉醒定相、终身锁定，决定稀有度与战力品质乘区；品质归超能本身，不挂在三段上。',
           '> **三段成长 = 真实进化链 `AbilityCodexEvolution` 的切片**：一段=觉醒固有品质形态，二段=同系进化至 Tier+1，三段=进化至 Tier+2（封顶 SSS级/9阶）。超能阶位名沿用代码 `TierName`：F级/E级/D级/C级/B级/A级/S级/SS级/SSS级。',
           '> 进化门槛（`MinRealm`/`MinYears`）：进化到 3~9 阶需**角色境界**≥3/5/7/9/11/12/13 阶、觉醒满 2/5/10/20/30/45/65/90 年。',
           '> 术语区分：本表「一段·F级」等阶位名指**超能品质阶位**（`TierName`，上限 SSS级）；进化门槛里的「角色境界≥3阶」指**修炼者的境界**（`Locales/cz.json`，F级→超神级）。二者同名不同物，勿混。',
           '> 能力进化不是"原名·后缀"，而是同源深化、换用更高级的独立名字（如「余烬复燃 → 死灰燎原 → 劫火焚天」）。','',
           '> 核心哲学：**代价守恒**——力量越近神，代价越私人、越无法转嫁','',
           '---','']
    cur=None
    for r in rows:
        si=(int(r['num'])-1)//33
        if si!=cur:
            cur=si
            lines+=['',f'# 第 {si+1} 系 · {SERIES_ZH[si]}（{SERIES_EN[si]}）','',
                    f'本系 33 条，编号 {rows[si*33]["num"]}–{rows[si*33+32]["num"]}。','']
        eff=MECH_ZH.get(r['mgene'],r['mgene']); eszh=ESS_ZH.get(r['ess'],r['ess'])
        s1,s2,s3=stage_map[r['num']]
        def seg_line(seg,info,nm,detail):
            gate=f"{info['realm_gate']}" + (f"、{info['years_gate']}" if info['years_gate']!='—' else '')
            return f"- **{seg} · {info['tier_name']}**（{gate}）：{nm} —— {detail}"
        lines+= [
            f"## {r['num']} · {r['name']} `{r['nameEn']}`",
            '',
            f"**系别**：{SERIES_ZH[si]}　**异能品质**：{r['tier']} 阶 · {TIER_NAME[int(r['tier'])]}（觉醒定相·终身锁定）　**效果**：{r['effect']}/{r['pattern']}　**代价类型**：{r['costKind']}",
            '',
            f"### 专属基因机制映射",
            f"- 本源基因：`{r['ess_gene']}`（{eszh}·{r['rank']}阶）　→ {ESS_EFFECT.get(r['ess'],'属性增益')}",
            f"- 机制基因：`{r['mech_gene']}`（{eff}·{r['rank']}阶）　→ {MECH_EFFECT.get(r['mgene'],'战斗效能提升')}",
            f"- 机制解读：{r['mech_desc']}",
            '',
            f"### 三段成长（进化链切片）",
            seg_line('一段',s1,r['n1'],r['mech']),
            seg_line('二段',s2,r['n2'],r['d2']),
            seg_line('三段',s3,r['n3'],r['d3']),
            '',
            f"### 技能体系（其余维度）",
            f"- **主动技·核心**：{r['n1']} —— 施法即触发，{r['mech']}",
            f"- **被动·常驻**：{r['passive']} —— {r['passive_desc']}",
            f"- **触发·条件**：{r['trigger']}",
            f"- **连招·协同**：{r['combo_desc']}",
            f"- **克制·反制**：{r['counter']}",
            f"- **代价·守恒**：{r['cost']}（{r['costKind']}，强度 {r['costVal']}）",
            f"- **彩蛋·注**：{r['note']}",
            '',
            '**机制文案**：'+r['mech'],
            '',
            '**画面**：'+r['scene'],
            '',
            '---','',
        ]
    open(os.path.join(BASE,'超能机制与技能体系设计.md'),'w',encoding='utf-8').write('\n'.join(lines))
    print('文档+CSV+JSON 生成完成')

if __name__=='__main__':
    rows=build()
    emit_docs(rows)
