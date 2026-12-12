#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""
#556 超能概念归属表（通用）：按系列产出归属 CSV，供口径验收；`--apply` 才回填源码。

归属口径（已拍板路径 A：逐条按本意判定）
- 优先级：机制本意 > 效果类型 > 图元（图元仅视觉，不单独定概念）。
- 跨界：效果类型优先，跨界成分写进备注。
- 置信度 H=高置信；Q=存疑边界条。

用法：
  python3 gen_concept_series.py Beast            # 只出 CSV
  python3 gen_concept_series.py Beast --apply    # 回填源码（幂等，自复核）
  python3 gen_concept_series.py --all            # 所有已定义系列
"""
import csv, os, re, sys

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
CODE = os.path.join(ROOT, "Code", "Realm", "AbilityCodex")

CONCEPT = {
    "fire": "火焰操控", "water": "水流操控", "wind": "风息操控", "thunder": "雷霆导引",
    "frost": "冰霜凝造", "earth": "岩土操控", "wood": "草木催长",
    "shadow": "暗影潜行", "metal": "金属御使", "nature": "自然亲和",
    "psychic": "心灵操控", "insight": "感知洞察", "spacetime": "时序干预",
    "warp": "空间挪移", "concept": "概念操控",
    "blood": "血源维系", "death": "死亡执掌", "life": "生命调控",
    "fortify": "体魄强化", "beast": "兽化变身", "fate": "命运牵引",
    "summon": "召唤眷属",
}

# 各系列人工归属：id -> (conceptKey, 置信度, 备注)
MAPS = {}

MAPS["Element"] = {
    "sprite_001": ("fire", "H", ""),
    "sprite_002": ("water", "H", ""),
    "sprite_003": ("thunder", "H", ""),
    "sprite_004": ("frost", "H", ""),
    "sprite_005": ("water", "Q", "媒介为水面；映过去属感知/幻，跨界未单列概念"),
    "sprite_006": ("death", "Q", "生锈腐朽崩裂=朽败；图元岩土，跨界 earth"),
    "sprite_007": ("metal", "H", ""),
    "sprite_008": ("fire", "H", "掌心熔化金属，火热熔温"),
    "sprite_009": ("wind", "H", ""),
    "sprite_010": ("earth", "H", ""),
    "sprite_011": ("water", "Q", "液体沸腾；状态 burning 偏火，跨界 fire"),
    "sprite_012": ("earth", "H", ""),
    "sprite_013": ("fire", "H", "灼热熔流，跨界 earth"),
    "sprite_014": ("frost", "H", ""),
    "sprite_015": ("death", "H", "毒雾朽败（22 表无 poison，归 death）"),
    "sprite_016": ("earth", "Q", "盐/矿物结晶脆化；偏 metal 待核"),
    "sprite_017": ("frost", "H", ""),
    "sprite_018": ("fire", "H", "硫焰，毒跨界"),
    "sprite_019": ("psychic", "Q", "能量抽取/空间两点；疑 spacetime 待核"),
    "sprite_020": ("earth", "Q", "无声震冲击；疑 nature 待核"),
    "sprite_021": ("blood", "H", "血液沸腾，跨界 fire"),
    "sprite_022": ("shadow", "H", "隐匿为要，媒介风/水"),
    "sprite_023": ("frost", "H", "冻伤蔓延，跨界 blood"),
    "sprite_024": ("wind", "H", ""),
    "sprite_025": ("water", "H", ""),
    "sprite_026": ("fire", "H", ""),
    "sprite_027": ("thunder", "H", ""),
    "sprite_028": ("wind", "H", "高温干风，跨界 fire"),
    "sprite_029": ("frost", "H", ""),
    "sprite_030": ("fire", "H", ""),
    "sprite_031": ("frost", "H", ""),
    "sprite_032": ("thunder", "H", ""),
    "sprite_033": ("death", "Q", "崩解归尘=朽败；图元岩土，跨界 earth"),
}

# 兽化系口径：兽体/器官本能 → beast；役使外部兽类 → summon；
# 兽感/声波直接作用于他人精神 → psychic；纯体魄力量 → fortify；跺地震动 → earth；
# 无声潜行 → shadow；兽性狂怒（血怒同源）→ blood。
MAPS["Beast"] = {
    "sprite_034": ("beast", "H", "兽吼震慑，兽体本能"),
    "sprite_035": ("beast", "H", "鹰眼视力，兽体感官"),
    "sprite_036": ("beast", "H", "断尾独立行动，兽体再生；effect=Summon 但非役使外物"),
    "sprite_037": ("beast", "H", "腕间抽丝，蛛类器官"),
    "sprite_038": ("fortify", "H", "力量暴涨，纯体魄；熊名仅为取象"),
    "sprite_039": ("beast", "H", "目光蛊毒，蛇性；毒属朽败但施放靠兽体"),
    "sprite_040": ("summon", "H", "召乌鸦传信窃物，役使外物"),
    "sprite_041": ("beast", "H", "嗅觉追踪，兽体感官"),
    "sprite_042": ("beast", "H", "腿部爆发跳跃，兽体"),
    "sprite_043": ("psychic", "Q", "眼神魅惑迷失=精神干涉；兽体取象为狐"),
    "sprite_044": ("summon", "H", "召毒蜂袭扰，役使外物"),
    "sprite_045": ("beast", "H", "俯冲借重力，兽体"),
    "sprite_046": ("beast", "H", "掌足吸附爬行，兽体"),
    "sprite_047": ("summon", "H", "与狼群缔盟，役使外物"),
    "sprite_048": ("psychic", "Q", "高频鸣声干扰听觉平衡=感官/精神干涉"),
    "sprite_049": ("beast", "H", "皮肤随境变色，兽体拟态"),
    "sprite_050": ("beast", "H", "低头猛冲，兽体"),
    "sprite_051": ("beast", "H", "手臂伸长，兽体"),
    "sprite_052": ("beast", "Q", "猫九命免死；也可读 fate，按兽体取象归 beast"),
    "sprite_053": ("beast", "H", "超声波回声视物，兽体感官"),
    "sprite_054": ("beast", "H", "吐丝成茧自护，兽体产物"),
    "sprite_055": ("beast", "H", "小臂化镰刃，兽体"),
    "sprite_056": ("beast", "H", "布隐形黏网，蛛类产物"),
    "sprite_057": ("beast", "H", "蜕皮脱控，兽体"),
    "sprite_058": ("beast", "H", "肺活量暴涨潜水，兽体"),
    "sprite_059": ("beast", "H", "爆发速度留残影，兽体"),
    "sprite_060": ("earth", "Q", "跺地引发震动=地形震荡；兽体取象为象"),
    "sprite_061": ("shadow", "Q", "脚步无声如影=潜行匿踪；兽体取象为枭"),
    "sprite_062": ("blood", "Q", "狂怒无视疼痛越伤越凶=血怒同源（同沸血）"),
    "sprite_063": ("beast", "Q", "声波击碎内部结构；兽体取象为海豚，也可读 psychic"),
    "sprite_064": ("beast", "H", "与影合一突袭，兽体"),
    "sprite_065": ("beast", "H", "披兽性全属性提升，兽化本体"),
    "sprite_066": ("summon", "H", "号令范围内所有兽类，役使外物"),
}

# 肉身系口径：身体改造/强化 → fortify；血液相关 → blood；自愈重塑 → life；
# 力灌大地 → earth；影子/变形伪装 → shadow。
MAPS["Body"] = {
    "sprite_067": ("fortify", "H", "皮肤硬化护体"),
    "sprite_068": ("fortify", "H", "身体失重，体质变化"),
    "sprite_069": ("fortify", "H", "肌肉暴涨"),
    "sprite_070": ("life", "H", "伤口自愈，生命调控"),
    "sprite_071": ("fortify", "H", "神经传导强化"),
    "sprite_072": ("fortify", "H", "长出骨刺，身体改造"),
    "sprite_073": ("fortify", "H", "身体灵活性强化"),
    "sprite_074": ("fortify", "H", "消化系统强化，耐毒腐"),
    "sprite_075": ("fortify", "H", "皮肤粗厚，非兽化变身"),
    "sprite_076": ("fortify", "H", "骨骼错位，身体改造"),
    "sprite_077": ("blood", "H", "越伤越强=血勇，血源同源"),
    "sprite_078": ("fortify", "H", "齿爪硬化"),
    "sprite_079": ("fortify", "H", "骨骼压缩"),
    "sprite_080": ("fortify", "H", "角质层护体"),
    "sprite_081": ("fortify", "H", "力聚一点"),
    "sprite_082": ("blood", "H", "血液浓稠凝痂"),
    "sprite_083": ("fortify", "H", "力量提升"),
    "sprite_084": ("shadow", "H", "影子缠影，暗影系"),
    "sprite_085": ("blood", "H", "交换血液"),
    "sprite_086": ("fortify", "H", "发力路径改造"),
    "sprite_087": ("blood", "H", "血液沸腾护体，跨界 fire"),
    "sprite_088": ("fortify", "H", "筋骨全面强化"),
    "sprite_089": ("fortify", "H", "全身发力点改造"),
    "sprite_090": ("fortify", "Q", "心脏与致命伤对换=身体代偿；也可读 fate"),
    "sprite_091": ("earth", "H", "砸地开裂，地形"),
    "sprite_092": ("shadow", "Q", "身体变形伪装=匿形；也可读 fortify 身体重组"),
    "sprite_093": ("blood", "H", "血液凝成分身"),
    "sprite_094": ("fortify", "H", "身体无限伸长"),
    "sprite_095": ("life", "H", "伤口瞬间愈合"),
    "sprite_096": ("earth", "H", "力灌大地引发地震"),
    "sprite_097": ("fortify", "H", "身体重量巨大"),
    "sprite_098": ("life", "H", "濒死重塑回巅峰，生命重塑"),
    "sprite_099": ("fortify", "H", "肉身升华"),
}

# 感知系口径：读/扰感官与心神 → psychic；预见/因果 → fate；
# 抹除踪迹 → shadow；直视灵魂 → death。
MAPS["Perception"] = {
    "sprite_100": ("insight", "H", "锁定异常，感知"),
    "sprite_101": ("insight", "H", "听力放大"),
    "sprite_102": ("insight", "H", "气味读情绪"),
    "sprite_103": ("insight", "H", "触知读经历"),
    "sprite_104": ("insight", "H", "视力放大"),
    "sprite_105": ("insight", "H", "视线透壁"),
    "sprite_106": ("insight", "H", "听出虚假"),
    "sprite_107": ("fate", "Q", "预感危险=命数先兆；也可读 psychic 感知"),
    "sprite_108": ("insight", "H", "制造幻听，精神干扰"),
    "sprite_109": ("insight", "H", "锁定目标方位"),
    "sprite_110": ("insight", "H", "感知情绪共鸣"),
    "sprite_111": ("insight", "H", "意识遥视；也可读 spacetime"),
    "sprite_112": ("insight", "H", "看出破绽"),
    "sprite_113": ("insight", "H", "复制记忆画面"),
    "sprite_114": ("shadow", "H", "抹去踪迹与声音=匿踪"),
    "sprite_115": ("insight", "H", "读心"),
    "sprite_116": ("insight", "H", "视线极远"),
    "sprite_117": ("fate", "H", "看见因果后果"),
    "sprite_118": ("psychic", "Q", "感知威压令弱者恐惧；也可读 myth"),
    "sprite_119": ("insight", "H", "切断感官"),
    "sprite_120": ("insight", "H", "从声辨动静"),
    "sprite_121": ("insight", "H", "看穿规则"),
    "sprite_122": ("insight", "H", "群体视觉失灵"),
    "sprite_123": ("insight", "H", "投射画面扰乱"),
    "sprite_124": ("insight", "H", "一瞬全知"),
    "sprite_125": ("insight", "H", "对视扰动心神"),
    "sprite_126": ("insight", "H", "感知极大范围"),
    "sprite_127": ("insight", "H", "看穿本质"),
    "sprite_128": ("fate", "H", "看见行动轨迹"),
    "sprite_129": ("insight", "Q", "抹去声音传播；也可读 death 寂灭"),
    "sprite_130": ("death", "H", "直视灵魂，死亡系"),
    "sprite_131": ("insight", "Q", "感知过去现在未来；也可读 fate"),
    "sprite_132": ("insight", "H", "感知与世界合一"),
}

# 心智系口径：一切读/写/扰心神与意识 → psychic。记忆抹除读作心智操作（非时间线改动）。
MAPS["Mind"] = {
    "sprite_133": ("psychic", "H", "平息心绪"),
    "sprite_134": ("psychic", "H", "插入杂念"),
    "sprite_135": ("psychic", "H", "意志定身"),
    "sprite_136": ("psychic", "H", "种下怯意"),
    "sprite_137": ("psychic", "H", "点燃怒火"),
    "sprite_138": ("psychic", "H", "自我认知错乱"),
    "sprite_139": ("psychic", "H", "植入指令"),
    "sprite_140": ("psychic", "H", "痛觉共享放大"),
    "sprite_141": ("psychic", "Q", "抹去记忆=心智操作；也可读 spacetime"),
    "sprite_142": ("psychic", "H", "免疫精神干扰"),
    "sprite_143": ("psychic", "H", "恐惧幻象"),
    "sprite_144": ("psychic", "H", "亢奋暗示"),
    "sprite_145": ("psychic", "H", "精神护壁"),
    "sprite_146": ("psychic", "H", "意志僵直"),
    "sprite_147": ("psychic", "H", "牵引敌意"),
    "sprite_148": ("psychic", "H", "催眠"),
    "sprite_149": ("psychic", "H", "意图反噬"),
    "sprite_150": ("psychic", "H", "植入狂热信念"),
    "sprite_151": ("psychic", "H", "精神链接"),
    "sprite_152": ("psychic", "H", "彻底抹去记忆"),
    "sprite_153": ("psychic", "H", "封住施法意志"),
    "sprite_154": ("psychic", "H", "群体植入指令"),
    "sprite_155": ("psychic", "H", "侵入梦境"),
    "sprite_156": ("psychic", "H", "制造幻觉"),
    "sprite_157": ("psychic", "H", "占据身体"),
    "sprite_158": ("psychic", "H", "拨动心弦"),
    "sprite_159": ("psychic", "H", "思绪风暴"),
    "sprite_160": ("psychic", "H", "借用潜意识"),
    "sprite_161": ("psychic", "H", "强制真言"),
    "sprite_162": ("psychic", "H", "困于恐惧幻境"),
    "sprite_163": ("psychic", "Q", "分裂人格协同=意识分裂；也可读 summon"),
    "sprite_164": ("psychic", "H", "群体遗忘"),
    "sprite_165": ("psychic", "H", "意识融合"),
}

# 空间系口径：全部空间操作（移动/屏障/折叠/切割/放逐）→ spacetime。
MAPS["Space"] = {
    "sprite_166": ("warp", "H", "短距闪现"),
    "sprite_167": ("warp", "H", "缩短空间距离"),
    "sprite_168": ("warp", "H", "隔空移物"),
    "sprite_169": ("warp", "H", "穿墙"),
    "sprite_170": ("warp", "H", "力场屏障"),
    "sprite_171": ("warp", "H", "空间折叠"),
    "sprite_172": ("warp", "H", "跨空间瞬步"),
    "sprite_173": ("warp", "H", "空间封闭成笼"),
    "sprite_174": ("warp", "H", "位置交换"),
    "sprite_175": ("warp", "H", "藏入空间夹层"),
    "sprite_176": ("warp", "H", "投影分身"),
    "sprite_177": ("warp", "H", "空间成刃"),
    "sprite_178": ("warp", "H", "压缩为点"),
    "sprite_179": ("warp", "H", "开门穿越"),
    "sprite_180": ("warp", "H", "身体错位"),
    "sprite_181": ("warp", "H", "私人空间领域"),
    "sprite_182": ("warp", "H", "次元屏障"),
    "sprite_183": ("warp", "H", "空间跃迁"),
    "sprite_184": ("warp", "H", "放逐夹层"),
    "sprite_185": ("warp", "H", "镜面对称翻转"),
    "sprite_186": ("warp", "H", "空间凹陷引力"),
    "sprite_187": ("warp", "H", "空间压窄"),
    "sprite_188": ("warp", "Q", "实体分身共享意识；也可读 summon"),
    "sprite_189": ("warp", "H", "空间裂缝吞噬"),
    "sprite_190": ("warp", "H", "空间坐标标记"),
    "sprite_191": ("warp", "H", "标记传送点"),
    "sprite_192": ("warp", "H", "收缩空间盒"),
    "sprite_193": ("warp", "H", "大范围换位"),
    "sprite_194": ("warp", "H", "封闭空间球"),
    "sprite_195": ("warp", "H", "攻击落点转移"),
    "sprite_196": ("warp", "H", "稳定通道"),
    "sprite_197": ("warp", "H", "微型空间泡"),
    "sprite_198": ("warp", "H", "翻转区域空间"),
}

# 时间系口径：时间流操作（快慢/回溯/停滞/压缩）→ spacetime；只涉命数进程 → fate。
MAPS["Time"] = {
    "sprite_199": ("spacetime", "H", "局部时间变慢"),
    "sprite_200": ("spacetime", "H", "主观时间加速"),
    "sprite_201": ("spacetime", "H", "倒回数息"),
    "sprite_202": ("spacetime", "H", "感觉动作错位"),
    "sprite_203": ("spacetime", "Q", "让目标衰老=时间流逝；也可读 life"),
    "sprite_204": ("spacetime", "H", "时间跳跃位移"),
    "sprite_205": ("spacetime", "H", "时间静止"),
    "sprite_206": ("spacetime", "H", "刻岁月痕"),
    "sprite_207": ("spacetime", "Q", "预见自身动作；也可读 fate"),
    "sprite_208": ("spacetime", "H", "倒计时冲击"),
    "sprite_209": ("spacetime", "H", "状态定格"),
    "sprite_210": ("spacetime", "H", "动作与时间错开"),
    "sprite_211": ("spacetime", "H", "时间成刃"),
    "sprite_212": ("spacetime", "H", "循环时间牢"),
    "sprite_213": ("spacetime", "H", "瞬间老化"),
    "sprite_214": ("spacetime", "Q", "预见多种可能；也可读 fate"),
    "sprite_215": ("spacetime", "H", "区域时间倒回"),
    "sprite_216": ("spacetime", "Q", "寿命流逝=时间；也可读 life"),
    "sprite_217": ("spacetime", "H", "时间静止领域"),
    "sprite_218": ("spacetime", "H", "区域回到昨日"),
    "sprite_219": ("spacetime", "H", "压缩一生时间"),
    "sprite_220": ("spacetime", "H", "时间裂缝"),
    "sprite_221": ("spacetime", "H", "逆转已发生之事"),
    "sprite_222": ("fate", "H", "命运进程加速"),
    "sprite_223": ("spacetime", "H", "一瞬拉长"),
    "sprite_224": ("spacetime", "H", "区域岁月流逝"),
    "sprite_225": ("spacetime", "H", "时间悖论"),
    "sprite_226": ("spacetime", "H", "区域时间整体倒流"),
    "sprite_227": ("spacetime", "H", "看任意时空"),
    "sprite_228": ("spacetime", "H", "岁月重量成刃"),
    "sprite_229": ("fate", "H", "看穿轮回因果"),
    "sprite_230": ("spacetime", "H", "触及时间尽头"),
    "sprite_231": ("spacetime", "H", "锚定永恒"),
}

# 生命系口径：治愈/再生/寿命 → life；催生植物与藤蔓菌丝 → wood；召食人花 → summon。
MAPS["Life"] = {
    "sprite_232": ("life", "H", "伤口愈合"),
    "sprite_233": ("wood", "H", "植物疯狂生长"),
    "sprite_234": ("life", "H", "凝血止血"),
    "sprite_235": ("life", "H", "共生共享"),
    "sprite_236": ("life", "H", "清除毒素"),
    "sprite_237": ("life", "H", "返老还童"),
    "sprite_238": ("wood", "H", "藤蔓缠敌"),
    "sprite_239": ("wood", "H", "孢子长菌丝"),
    "sprite_240": ("life", "H", "范围治愈"),
    "sprite_241": ("wood", "H", "生命种子催生植物"),
    "sprite_242": ("life", "H", "心跳同步"),
    "sprite_243": ("life", "H", "免疫疾病"),
    "sprite_244": ("wood", "H", "区域生态繁茂"),
    "sprite_245": ("life", "H", "抽取生命力"),
    "sprite_246": ("summon", "H", "召食人花护身"),
    "sprite_247": ("wood", "H", "催生灵草续命"),
    "sprite_248": ("life", "H", "群体治愈"),
    "sprite_249": ("wood", "H", "藤蔓织甲"),
    "sprite_250": ("wood", "H", "种子爆裂长藤"),
    "sprite_251": ("wood", "H", "漫天藤蔓"),
    "sprite_252": ("life", "H", "伤愈循环"),
    "sprite_253": ("wood", "H", "菌丝成网"),
    "sprite_254": ("life", "Q", "身体疯狂消耗消瘦；也可读 death"),
    "sprite_255": ("life", "H", "生命绑定共死"),
    "sprite_256": ("life", "H", "植物式愈合"),
    "sprite_257": ("wood", "H", "催生花海"),
    "sprite_258": ("life", "H", "血肉重塑"),
    "sprite_259": ("wood", "Q", "区域万物繁衍；也可读 life"),
    "sprite_260": ("wood", "Q", "召通天巨树=草木；也可读 summon"),
    "sprite_261": ("life", "H", "生命之泉"),
    "sprite_262": ("life", "H", "濒死者复苏"),
    "sprite_263": ("life", "H", "永生锚定"),
    "sprite_264": ("life", "H", "赋予无机物生命"),
}

# 死亡系口径：凋零/腐朽/摄魂/冥界/终结 → death；暗处移动 → shadow；唤醒尸体与怨灵 → summon。
MAPS["Death"] = {
    "sprite_265": ("death", "H", "生机断绝"),
    "sprite_266": ("shadow", "H", "融入阴影潜行"),
    "sprite_267": ("death", "H", "加速腐败"),
    "sprite_268": ("death", "Q", "看见死期预判；也可读 fate"),
    "sprite_269": ("death", "H", "濒死抽魂"),
    "sprite_270": ("death", "H", "鬼火灼魂"),
    "sprite_271": ("death", "H", "安抚亡灵/生者安眠"),
    "sprite_272": ("death", "H", "骨骼脆化"),
    "sprite_273": ("shadow", "H", "幽灵般无声"),
    "sprite_274": ("death", "H", "丧钟削生命力"),
    "sprite_275": ("summon", "H", "驱使尸体"),
    "sprite_276": ("death", "H", "冥火燃生命本源"),
    "sprite_277": ("death", "H", "听死者残语"),
    "sprite_278": ("death", "H", "抽取生命本源"),
    "sprite_279": ("death", "H", "冥界裂隙"),
    "sprite_280": ("death", "H", "区域死寂"),
    "sprite_281": ("death", "H", "短暂还魂"),
    "sprite_282": ("summon", "H", "召怨灵"),
    "sprite_283": ("death", "H", "死亡印记"),
    "sprite_284": ("death", "Q", "枯萎与增生失衡；也可读 life"),
    "sprite_285": ("summon", "H", "唤醒尸群"),
    "sprite_286": ("death", "H", "批量收割灵魂"),
    "sprite_287": ("death", "Q", "冥镜复制反打；也可读 spacetime"),
    "sprite_288": ("summon", "H", "召残魂附身"),
    "sprite_289": ("death", "H", "死亡领域流失生命"),
    "sprite_290": ("death", "H", "引出魂魄"),
    "sprite_291": ("death", "H", "生命加速衰亡"),
    "sprite_292": ("death", "H", "灵魂炼狱"),
    "sprite_293": ("death", "H", "一触即死"),
    "sprite_294": ("summon", "H", "唤起无尽亡者"),
    "sprite_295": ("death", "Q", "送轮回抹去身份；也可读 fate"),
    "sprite_296": ("death", "H", "存在归于虚无"),
    "sprite_297": ("death", "H", "万物终结"),
}

# 命运系口径：概率/因果/契约/命定/运势 → fate；纯时间闭环 → spacetime。
MAPS["Fate"] = {
    "sprite_298": ("fate", "H", "扭转小事概率"),
    "sprite_299": ("fate", "H", "引霉运"),
    "sprite_300": ("fate", "H", "预言成真"),
    "sprite_301": ("fate", "H", "与命运对赌"),
    "sprite_302": ("fate", "H", "善恶报应显现"),
    "sprite_303": ("fate", "H", "强制契约"),
    "sprite_304": ("fate", "H", "拨动命运线"),
    "sprite_305": ("fate", "H", "赐一次好运"),
    "sprite_306": ("fate", "H", "代价转嫁"),
    "sprite_307": ("fate", "Q", "因果悖论；也可读 spacetime"),
    "sprite_308": ("fate", "H", "兑现好运"),
    "sprite_309": ("fate", "H", "骰子定强弱"),
    "sprite_310": ("fate", "H", "伤害返还"),
    "sprite_311": ("fate", "H", "注定失败"),
    "sprite_312": ("fate", "H", "与命运交易"),
    "sprite_313": ("fate", "H", "化解必死"),
    "sprite_314": ("fate", "H", "厄运缠身"),
    "sprite_315": ("fate", "H", "编织命运走向"),
    "sprite_316": ("fate", "H", "等价交换"),
    "sprite_317": ("fate", "H", "命运之轮改写"),
    "sprite_318": ("fate", "H", "锁住因果"),
    "sprite_319": ("fate", "H", "替死"),
    "sprite_320": ("fate", "H", "宿命对决"),
    "sprite_321": ("fate", "H", "命运相连共损"),
    "sprite_322": ("fate", "Q", "运势反转；名字含时但机制为运势"),
    "sprite_323": ("fate", "H", "因果审判"),
    "sprite_324": ("fate", "H", "改写命运"),
    "sprite_325": ("fate", "H", "孤注换必中"),
    "sprite_326": ("spacetime", "Q", "时间闭环；也可读 fate"),
    "sprite_327": ("fate", "H", "福祸互转"),
    "sprite_328": ("fate", "H", "称量命运"),
    "sprite_329": ("fate", "H", "命定之死"),
    "sprite_330": ("fate", "H", "命运主宰"),
}

# 机械系口径：金属/磁力/机械构造与操控 → metal；纯电磁放电 → thunder；
# 熔铸与高温 → fire；逻辑悖论锁 → psychic。
MAPS["Machine"] = {
    "sprite_331": ("metal", "H", "强磁场"),
    "sprite_332": ("metal", "H", "身体金属化"),
    "sprite_333": ("metal", "H", "机械超频"),
    "sprite_334": ("metal", "H", "念力操控机械"),
    "sprite_335": ("metal", "H", "能量屏障装置"),
    "sprite_336": ("thunder", "Q", "电磁脉冲瘫痪机械；电磁本质归 thunder"),
    "sprite_337": ("metal", "H", "合金皮肤"),
    "sprite_338": ("metal", "H", "组装机械"),
    "sprite_339": ("thunder", "H", "电流传导"),
    "sprite_340": ("metal", "H", "机械解体"),
    "sprite_341": ("metal", "H", "磁力弹射"),
    "sprite_342": ("metal", "H", "金属流态化"),
    "sprite_343": ("metal", "H", "机械心脏"),
    "sprite_344": ("metal", "H", "合金骨"),
    "sprite_345": ("fire", "Q", "高压蒸汽烫伤推进=热能；也可读 wind"),
    "sprite_346": ("metal", "H", "发条驱动"),
    "sprite_347": ("metal", "Q", "镜面反射能量=器械；也可读 light"),
    "sprite_348": ("metal", "H", "临界超载"),
    "sprite_349": ("metal", "H", "磁力抓取"),
    "sprite_350": ("metal", "H", "看穿机械弱点"),
    "sprite_351": ("thunder", "H", "电磁网"),
    "sprite_352": ("metal", "H", "能量凝刃"),
    "sprite_353": ("metal", "H", "力场展开"),
    "sprite_354": ("metal", "H", "磁力飞行"),
    "sprite_355": ("metal", "Q", "金属熔化塑形=冶炼工艺；也可读 fire"),
    "sprite_356": ("thunder", "H", "静电场"),
    "sprite_357": ("metal", "H", "远程操控机械"),
    "sprite_358": ("metal", "Q", "物体共振碎裂=机械振动；也可读 psychic 声波"),
    "sprite_359": ("metal", "H", "磁极反转"),
    "sprite_360": ("metal", "H", "液压爆发"),
    "sprite_361": ("metal", "H", "机械自动修复"),
    "sprite_362": ("psychic", "Q", "逻辑悖论锁机械或心智=精神层面；也可读 metal"),
    "sprite_363": ("fire", "H", "高温刃灼烧"),
}

# 概念系口径：改写定义/规则/名讳/因果 → concept；个别偏精神抹除的标注备选。
MAPS["Concept"] = {
    "sprite_364": ("concept", "H", "抹去声音概念"),
    "sprite_365": ("concept", "Q", "倒果=概念悖论；也可读 spacetime"),
    "sprite_366": ("concept", "H", "扭曲方向概念"),
    "sprite_367": ("concept", "Q", "抹去脑中概念；也可读 psychic"),
    "sprite_368": ("concept", "H", "逻辑悖论"),
    "sprite_369": ("concept", "H", "交换概念属性"),
    "sprite_370": ("concept", "H", "真名束缚"),
    "sprite_371": ("concept", "H", "重新定义本质"),
    "sprite_372": ("concept", "H", "否定存在"),
    "sprite_373": ("concept", "H", "划定界限"),
    "sprite_374": ("concept", "H", "属性映照互换"),
    "sprite_375": ("concept", "H", "触碰临界点"),
    "sprite_376": ("concept", "H", "归谬崩信念"),
    "sprite_377": ("concept", "H", "省略环节"),
    "sprite_378": ("concept", "H", "概念立约"),
    "sprite_379": ("concept", "H", "免疫某概念"),
    "sprite_380": ("concept", "H", "履约印记"),
    "sprite_381": ("concept", "H", "概念合并归一"),
    "sprite_382": ("concept", "H", "强弱快慢倒置"),
    "sprite_383": ("concept", "H", "分解为概念要素"),
    "sprite_384": ("concept", "Q", "打上必然烙印；也可读 fate"),
    "sprite_385": ("concept", "H", "剥夺能力概念"),
    "sprite_386": ("concept", "H", "锚定概念护身"),
    "sprite_387": ("concept", "H", "重写概念规则"),
    "sprite_388": ("concept", "H", "赋新名改本质"),
    "sprite_389": ("concept", "H", "数值概念归零"),
    "sprite_390": ("concept", "H", "赋予绝对概念"),
    "sprite_391": ("concept", "H", "吞噬概念"),
    "sprite_392": ("concept", "H", "万物归一无分别"),
    "sprite_393": ("concept", "H", "回归无"),
    "sprite_394": ("concept", "Q", "改写因果律；也可读 fate"),
    "sprite_395": ("concept", "H", "概念崩坏"),
    "sprite_396": ("concept", "H", "等价交换支配"),
}

EFFECT = {"Damage": "伤害", "Dot": "持续伤害", "Heal": "治疗", "Shield": "护盾", "Buff": "增益",
          "Debuff": "减益", "Control": "控制", "Summon": "召唤", "Move": "位移",
          "Terrain": "地形", "Utility": "功能"}
PAT = {"Burst": "爆发", "Wave": "波动", "Chain": "连锁", "Field": "场域", "Attach": "附着",
       "Buff": "增益", "Projectile": "投射", "Slash": "斩击", "Beam": "光束", "Summon": "召唤"}


def split_args(s):
    args, cur, depth, in_str, esc = [], [], 0, False, False
    for ch in s:
        if in_str:
            cur.append(ch)
            if esc: esc = False
            elif ch == "\\": esc = True
            elif ch == '"': in_str = False
            continue
        if ch == '"': in_str = True; cur.append(ch)
        elif ch in "([": depth += 1; cur.append(ch)
        elif ch in ")]": depth -= 1; cur.append(ch)
        elif ch == "," and depth == 0: args.append("".join(cur).strip()); cur = []
        else: cur.append(ch)
    if cur: args.append("".join(cur).strip())
    return args


def find_bodies(text):
    out, key, i = [], "new AbilityCodexEntry(", 0
    while True:
        i = text.find(key, i)
        if i < 0: break
        start = i + len(key)
        depth, in_str, esc, j = 1, False, False, start
        while j < len(text) and depth > 0:
            ch = text[j]
            if in_str:
                if esc: esc = False
                elif ch == "\\": esc = True
                elif ch == '"': in_str = False
            else:
                if ch == '"': in_str = True
                elif ch == "(": depth += 1
                elif ch == ")": depth -= 1
            j += 1
        out.append((i, j - 1, text[start:j - 1]))
        i = j
    return out


def pstr(t):
    t = t.strip()
    return t[1:-1].replace('\\"', '"').replace("\\\\", "\\") if len(t) >= 2 and t[0] == '"' and t[-1] == '"' else t


def pnum(t):
    m = re.match(r"(-?[\d.]+)f?", t.strip())
    return m.group(1) if m else t.strip()


def load(series):
    path = os.path.join(CODE, f"AbilityCodexData.{series}.cs")
    text = open(path, encoding="utf-8").read()
    rows = []
    for _, _, body in find_bodies(text):
        a = split_args(body)
        if len(a) < 23: continue
        rows.append({
            "id": pstr(a[0]), "name": pstr(a[1]), "nameEn": pstr(a[2]), "tier": pnum(a[4]),
            "effect": a[7].split(".")[-1].strip(), "pattern": a[8].split(".")[-1].strip(),
            "art": pstr(a[9]), "subArt": pstr(a[10]), "status": pstr(a[15]),
            "statusDur": pnum(a[16]), "mechanism": pstr(a[18]),
            "conceptKey": pstr(a[23]) if len(a) > 23 else "",
        })
    return path, text, rows


def write_csv(series, rows):
    order = list(CONCEPT)
    table = MAPS.get(series, {})
    out_rows = []
    for r in rows:
        key, conf, note = table.get(r["id"], ("nature", "Q", "未映射"))
        out_rows.append({
            "概念": CONCEPT[key], "概念Key": key, "置信度": conf,
            "奥义名": r["name"], "奥义英文": r["nameEn"], "阶位": r["tier"],
            "效果类型": EFFECT.get(r["effect"], r["effect"]),
            "形态": PAT.get(r["pattern"], r["pattern"]),
            "状态": r["status"], "状态时长": r["statusDur"],
            "主图元": r["art"], "副图元": r["subArt"],
            "机制": r["mechanism"], "备注": note,
        })
    out_rows.sort(key=lambda x: (order.index(x["概念Key"]) if x["概念Key"] in order else 99, x["奥义名"]))
    out = os.path.abspath(os.path.join(ROOT, "..", "..", f"{series}系概念归并样板.csv"))
    with open(out, "w", newline="", encoding="utf-8-sig") as f:
        w = csv.DictWriter(f, fieldnames=list(out_rows[0].keys()))
        w.writeheader(); w.writerows(out_rows)
    agg = {}
    for r in out_rows: agg[r["概念"]] = agg.get(r["概念"], 0) + 1
    q = [r["奥义名"] for r in out_rows if r["置信度"] == "Q"]
    print(f"[{series}] {len(out_rows)} 条 → {out}")
    for k, v in sorted(agg.items(), key=lambda x: -x[1]): print(f"    {k}: {v}")
    if q: print(f"    存疑(Q) {len(q)}: {', '.join(q)}")


def apply(series, path, text):
    table = MAPS.get(series, {})
    edits, skipped = [], 0
    for _, endpos, body in find_bodies(text):
        a = split_args(body)
        if len(a) < 23: continue
        eid = pstr(a[0])
        key = table.get(eid, ("nature",))[0]
        if len(a) >= 24:
            if pstr(a[23]) == key: skipped += 1; continue
            edits.append((endpos - len(a[23]) - 1, endpos + 1, f'"{key}"'))
        else:
            edits.append((endpos, endpos, f', "{key}"'))
    for s, e, rep in sorted(edits, key=lambda x: -x[0]):
        text = text[:s] + rep + text[e:]
    open(path, "w", encoding="utf-8", newline="\n").write(text)
    bad = 0
    for _, _, body in find_bodies(text):
        a = split_args(body)
        eid = pstr(a[0])
        want = table.get(eid, ("nature",))[0]
        got = pstr(a[23]) if len(a) >= 24 else None
        if got != want:
            bad += 1; print(f"  ✗ {eid} want={want} got={got}")
    print(f"[{series}] 回填 {len(edits)} 条，幂等跳过 {skipped}，不符 {bad}")
    return bad


def main():
    args = [a for a in sys.argv[1:] if not a.startswith("--")]
    do_apply = "--apply" in sys.argv
    series_list = list(MAPS) if "--all" in sys.argv else args
    if not series_list:
        print("用法: gen_concept_series.py <Series> [--apply] | --all", file=sys.stderr)
        return 2
    bad = 0
    for s in series_list:
        path, text, rows = load(s)
        write_csv(s, rows)
        if do_apply:
            bad += apply(s, path, text)
    return 0 if bad == 0 else 1


if __name__ == "__main__":
    sys.exit(main())
