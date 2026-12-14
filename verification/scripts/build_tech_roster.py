#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""
全量技巧名册生成：九条火律 sprite_001–009。
- 001 六条直接并入 mechanics_001_yinhuo.json，不重复造。
- 002–009 按 mechanics_001_yinhuo.md 0.1 节被动实码摘录推技巧位。
- 引擎字段只取既有枚举/状态白名单；复用底子从 228 条库内选几何最接近者，缺几何标近似/自研。
产出：tech_roster.json / tech_roster.csv / tech_roster.md（同目录）。
"""
import csv
import json
import os
import math

HERE = os.path.dirname(os.path.abspath(__file__))
ABILITY = os.path.join(os.path.dirname(HERE), "ability")

FPS = 30

# 归属色板（刃背最深 -> 白芯最亮，7 档）；火星板沿 001 原样。
SPARKS = ["#fff3a6", "#ffe26b", "#ff8a2a", "#f2561d"]

ROSTER = [
    # ---------------- 001 引火（已有六条，并入） ----------------
    {
        "law": "sprite_001", "lawName": "引火",
        "id": "tq_liaoren", "name": "燎刃", "nameEn": "Blaze Edge",
        "kind": "Melee", "role": "近身单体",
        "requireRealmTier": 1, "tier": 1,
        "cost": {"kind": "None", "value": 0.0, "text": "无"},
        "cooldown": 3.0,
        "effect": {"effectKind": "Damage", "pattern": "Burst", "power": 1.00,
                   "radius": 1.6, "duration": 0.6, "statusId": "burning", "statusDuration": 2.5},
        "passiveBasis": "EmberTouchSystem：命中挂 burning 3.0s + 余温标记，窗口内再命中爆开 0.35 倍 AoE。",
        "motif": "把余温压进刃口，贴脸一刀既砍又烧。",
        "palette": ["#3A1008", "#8F2B10", "#C83E12", "#FF7A2A", "#FFB05A", "#FFE8C0", "#FFFFFF"],
        "fx": {"baseFx": "sword-slash", "matchLevel": "复刻",
               "fallback": None,
               "missingGeometry": "",
               "diff": "几何/Swing/粒子数速度/帧结构/时长逐字复用剑斩，仅主色板蓝白换火色；火星板原样。已落地 PxTechLiaoren。"},
        "fxDesign": {"durationSec": 0.75, "fps": FPS,
                      "stages": [
                          "起手：刃在手中成形（沿用剑斩起手帧）",
                          "主体：月牙两帧甩出，白热转暗红随尾冷却",
                          "收束：刃口闪光 + 甩出火星（10 Spark + 16 Mote）",
                          "余韵：拖尾暗红随帧冷却散尽"]},
        "gaps": []
    },
    {
        "law": "sprite_001", "lawName": "引火",
        "id": "tq_liushi", "name": "流矢", "nameEn": "Ember Bolt",
        "kind": "Ranged", "role": "远程单体",
        "requireRealmTier": 1, "tier": 1,
        "cost": {"kind": "None", "value": 0.0, "text": "无"},
        "cooldown": 5.0,
        "effect": {"effectKind": "Damage", "pattern": "Beam", "power": 1.10,
                   "radius": 1.2, "duration": 0.5, "statusId": "burning", "statusDuration": 3.0},
        "passiveBasis": "点燃的远程显化；Beam 同帧在目标点结算，无飞行弹道（G2）。",
        "motif": "一点余温顺手甩出，落点同帧先亮。",
        "palette": ["#3A1008", "#8F2B10", "#C83E12", "#FF7A2A", "#FFB05A", "#FFE8C0", "#FFFFFF"],
        "fx": {"baseFx": "fireball", "matchLevel": "近似",
               "fallback": "laser-bolt",
               "missingGeometry": "库内火球自带翻滚飞行段与冷却烟尾；本技巧无弹道时刻，复刻时保留白热头与尾帧形态，不做位移飞行。",
               "diff": "火球几何/粒子/时长复用，色板换火；同帧落点读作命中，不补飞行体与拦截（G2）。"},
        "fxDesign": {"durationSec": 1.2, "fps": FPS,
                      "stages": [
                          "起手：手心一点白热核聚拢",
                          "主体：白热头甩出，尾段火团冷却成烟",
                          "收束：落点白芯爆一下 + 命中火星",
                          "余韵：落点舔出小火舌，薄烟散尽"]},
        "gaps": ["G2 无飞行弹道/瞄准线/中途拦截"]
    },
    {
        "law": "sprite_001", "lawName": "引火",
        "id": "tq_yinran", "name": "引燃", "nameEn": "Kindle Field",
        "kind": "Field", "role": "范围点燃",
        "requireRealmTier": 1, "tier": 1,
        "cost": {"kind": "BodyHeat", "value": 0.03, "text": "体温"},
        "cooldown": 10.0,
        "effect": {"effectKind": "Damage", "pattern": "Wave", "power": 1.00,
                   "radius": 2.6, "duration": 6.0, "statusId": "burning", "statusDuration": 4.0},
        "passiveBasis": "认下可燃物的范围版；1–5 阶不留场，六阶变式才走场域节拍（D2 保持 Wave）。",
        "motif": "一圈引线在落点铺开，一片同时着火。",
        "palette": ["#3A1008", "#8F2B10", "#C83E12", "#FF7A2A", "#FFB05A", "#FFE8C0", "#FFFFFF"],
        "fx": {"baseFx": "fire-breath", "matchLevel": "近似",
               "fallback": "fire-ring",
               "missingGeometry": "火床是定向锥状铺地；缺少多向铺开与贴地余火，六阶场域节拍另接。",
               "diff": "fire-breath 铺地火床时序与火团/火舌几何复用；去掉窄锥束感，位点沿地面推进放宽成一片火面；火板取赤橙暖板。"},
        "fxDesign": {"durationSec": 1.5, "fps": FPS,
                      "stages": [
                          "起手：落点火线一点亮起",
                          "主体：火舌沿地面前进铺开成一片火面，前沿带余烬火星",
                          "收束：外沿火舌放慢，床心余火稍高",
                          "余韵：贴地余火喘息两拍后散"]},
        "gaps": ["G6 低阶无持久焦土贴片"]
    },
    {
        "law": "sprite_001", "lawName": "引火",
        "id": "tq_tuihuo", "name": "退火", "nameEn": "Ash Retreat",
        "kind": "Mobility", "role": "位移脱身",
        "requireRealmTier": 1, "tier": 1,
        "cost": {"kind": "None", "value": 0.0, "text": "无"},
        "cooldown": 6.0,
        "effect": {"effectKind": "Move", "pattern": "Wave", "power": 0.60,
                   "radius": 1.8, "duration": 0.4, "statusId": "slowness", "statusDuration": 2.0},
        "passiveBasis": "体系身法位；后撤约 1.8 格，落点留温绊追兵（D3 保持 slowness）。",
        "motif": "人化成灰退开，原地那片还冒着烟。",
        "palette": ["#3A1008", "#8F2B10", "#C83E12", "#FF7A2A", "#FFB05A", "#FFE8C0", "#FFFFFF"],
        "fx": {"baseFx": "poof", "matchLevel": "近似",
               "fallback": "blink-out",
               "missingGeometry": "噗烟是爆开一团软烟；缺少抽身残影擦除与落点余温痕迹，路径火痕待 API（G9）。",
               "diff": "噗烟烟团几何复用，色板换暗火；落点 slowness 由状态层表现，fx 只留一点余温烟。"},
        "fxDesign": {"durationSec": 1.6, "fps": FPS,
                      "stages": [
                          "起手：自身位置一蓬灰烟聚拢",
                          "主体：烟团爆开，身形从中解离",
                          "收束：离场一点暗红火芯压灭",
                          "余韵：落点薄烟 + 一点余温残红"]},
        "gaps": ["G9 位移路径火痕/持久地形贴纸"]
    },
    {
        "law": "sprite_001", "lawName": "引火",
        "id": "tq_yuwen", "name": "余温护体", "nameEn": "Lingering Warmth",
        "kind": "Boon", "role": "自保护盾",
        "requireRealmTier": 1, "tier": 1,
        "cost": {"kind": "None", "value": 0.0, "text": "无"},
        "cooldown": 14.0,
        "effect": {"effectKind": "Shield", "pattern": "Buff", "power": 0.80,
                   "radius": 1.6, "duration": 6.0, "statusId": "shield", "statusDuration": 6.0},
        "passiveBasis": "008 折灰免死的下位替代；001 阶段无免死钩子，只给短时护盾（G7 厚度走原版口径）。",
        "motif": "余温收回体表，浮起一层暖色的壳替人挡。",
        "palette": ["#3A1008", "#8F2B10", "#C83E12", "#FF7A2A", "#FFB05A", "#FFE8C0", "#FFFFFF"],
        "fx": {"baseFx": "divine-shield", "matchLevel": "近似",
               "fallback": "force-field",
               "missingGeometry": "神盾是金膜光泡；缺少壳面余火脉络与受击裂纹，护盾破碎外溢待钩子（G5）。",
               "diff": "光泡薄膜几何复用，金色板换暖火色；只表现护体壳，不表现免死。"},
        "fxDesign": {"durationSec": 2.4, "fps": FPS,
                      "stages": [
                          "起手：体表一圈暖光自胸口升起",
                          "主体：光泡合拢成膜，经纬缓转",
                          "收束：膜面亮边压稳，浮一层暖色",
                          "余韵：膜上余火小点明灭到消散"]},
        "gaps": ["G7 无独立护盾厚度字段", "G5 护盾破碎/受击钩子"]
    },
    {
        "law": "sprite_001", "lawName": "引火",
        "id": "tq_furan", "name": "复燃", "nameEn": "Rekindle",
        "kind": "Hex", "role": "咒蚀标记/连招入口",
        "requireRealmTier": 1, "tier": 1,
        "cost": {"kind": "BodyHeat", "value": 0.02, "text": "体温"},
        "cooldown": 8.0,
        "effect": {"effectKind": "Debuff", "pattern": "Attach", "power": 1.10,
                   "radius": 1.6, "duration": 5.0, "statusId": "burning", "statusDuration": 5.0},
        "passiveBasis": "余温未散再点一次爆开的显式入口；技巧读不到被动标记（G1），爆开仍由被动后续命中完成。",
        "motif": "在目标身上烙一个等下次火点上去的记号。",
        "palette": ["#3A1008", "#8F2B10", "#C83E12", "#FF7A2A", "#FFB05A", "#FFE8C0", "#FFF3A6", "#FFFFFF"],
        "fx": {"baseFx": "burning", "matchLevel": "自研",
               "fallback": "cursed",
               "missingGeometry": "库内 cursed/charmed 是状态位咒印/心形 overlay，rune-circle 是地面咒圈，wisp/spirit-flame 是青碧浮游焰，burning 是整身持续火舌；均无贴肤烙印记心，且 hex-sigil 系多角星+双圈法阵脱不开 occult 几何。",
               "diff": "自研单条火烙印：记心 coal + 短舌火舌 + 不规则烬边；不搬咒星/咒圈。burning 的火舌与烬屑节奏仅作参考。爆后火记留在原地两拍搏动明灭，只飘下坠烬屑，符记本体不碎不散；只补燃烧与小额伤害，不消费被动标记。"},
        "fxDesign": {"durationSec": 4.2, "fps": FPS,
                      "stages": [
                          "烙记：一道火线落下，压成一枚小火烙印（记心 + 短舌 + 烬边）",
                          "白焰一爆：记心白热爆开一瞬，甩一圈小焰环随即收住",
                          "留记：火记留在原地两拍明暗搏动，等待下次命中",
                          "余韵：只飘少量下坠烬屑，符记本体不碎不散"]},
        "gaps": ["G1 跨条目标记不可读", "G3 烙印层数/贴肤状态白名单外"]
    },
    # ---------------- 002 薪火 ----------------
    {
        "law": "sprite_002", "lawName": "薪火",
        "id": "tq_yanghuo", "name": "养火环", "nameEn": "Kindling Ward",
        "kind": "Field", "role": "自身范围持续温养",
        "requireRealmTier": 1, "tier": 1,
        "cost": {"kind": "Health", "value": 0.02, "text": "气血 2%"},
        "cooldown": 8.0,
        "effect": {"effectKind": "Damage", "pattern": "Field", "power": 0.30,
                   "radius": 2.0, "duration": 3.0, "statusId": "burning", "statusDuration": 1.6},
        "passiveBasis": "SelfKindlingSystem：自身脚下 SpawnField 半径 1.5–3.0、3.0s、节拍 0.75s；首跳 0.08 倍 + burning 0.6×，节拍 0.06 倍 + burning 1.6s；触发自付 2% 气血。",
        "motif": "脚下一圈温养环火，每节拍向外舔一圈小火舌。",
        "palette": ["#2A140C", "#5C2A12", "#9A4A1E", "#D97A33", "#F2A95C", "#FBE0B8", "#FFF4E6"],
        "fx": {"baseFx": "campfire", "matchLevel": "近似",
               "fallback": "fire-ring",
               "missingGeometry": "篝火带交叉原木；缺少自身位低矮炭烬环的收束，节拍温养由结算层。",
               "diff": "campfire 稳态火舌呼吸节拍与炭床几何复用；交叉原木压低删去，成脚下低矮炭烬扁床，火舌短稳不外扩。"},
        "fxDesign": {"durationSec": 3.0, "fps": FPS,
                      "stages": [
                          "起手：脚下暗炭红点一圈亮起",
                          "主体：低矮炭床上火舌按节拍明灭，偶发爆响火星",
                          "收束：炭床压暗，余火贴脚喘息",
                          "余韵：几点暗红火烬随节拍灭掉"]},
        "gaps": []
    },
    # ---------------- 003 焚风 ----------------
    {
        "law": "sprite_003", "lawName": "焚风",
        "id": "tq_fenfeng", "name": "焚风卷", "nameEn": "Blazing Gust",
        "kind": "Ranged", "role": "范围击退/削弱",
        "requireRealmTier": 1, "tier": 1,
        "cost": {"kind": "None", "value": 0.0, "text": "无"},
        "cooldown": 6.0,
        "effect": {"effectKind": "Damage", "pattern": "Wave", "power": 0.45,
                   "radius": 1.8, "duration": 0.6, "statusId": "weakened", "statusDuration": 2.5},
        "passiveBasis": "BurningWindSystem：命中半径 1.8，0.15 倍 + burning + weakened 2.5s + 击退 1.0 格；冷却 3.5s。",
        "motif": "一道灼风卷过，目标被推后，周身火风撕扯。",
        "palette": ["#241A12", "#6B3A18", "#B5652A", "#E89A3C", "#F5C06A", "#FBE7C4", "#FFE26B", "#FFF3A6", "#FFFFFF"],
        "fx": {"baseFx": "whirlpool", "matchLevel": "近似",
               "fallback": "leaf-storm",
               "missingGeometry": "漩涡是俯视水平涡盘；横向撕扯风丝为自研补，库内无横卷风束。",
               "diff": "whirlpool 水平螺旋旋臂流线复用；蓝涡板换焚风暖橙，补横向撕扯风丝；竖直火柱/漏斗弃用。"},
        "fxDesign": {"durationSec": 3.0, "fps": FPS,
                      "stages": [
                          "起手：身前一道暖风压低卷起",
                          "主体：水平涡盘旋臂缠绕入眼，横向风丝撕扯",
                          "收束：涡旋放慢，风丝散开",
                          "余韵：几缕暖灰烟拖散，残烬落地"]},
        "gaps": []
    },
    # ---------------- 004 熔骨 ----------------
    {
        "law": "sprite_004", "lawName": "熔骨",
        "id": "tq_ronggu", "name": "熔骨穿", "nameEn": "Molten Pierce",
        "kind": "Melee", "role": "近单体穿甲破防",
        "requireRealmTier": 1, "tier": 1,
        "cost": {"kind": "Health", "value": 0.01, "text": "气血 1%"},
        "cooldown": 5.0,
        "effect": {"effectKind": "Damage", "pattern": "Slash", "power": 1.30,
                   "radius": 1.4, "duration": 0.5, "statusId": "weakened", "statusDuration": 3.0},
        "passiveBasis": "MeltBoneSystem：命中半径 1.4，0.30 倍 + weakened 3.0s（破防近似）+ burning 0.6×；自付 1% 气血；冷却 2.5s。",
        "motif": "一记穿甲直刺，端点熔蚀亮环，目标甲片软化。",
        "palette": ["#2B0E06", "#6E1F0C", "#B03A12", "#E85A1E", "#FF8A3C", "#FFC490", "#FFF0DC"],
        "fx": {"baseFx": "thrust", "matchLevel": "复刻",
               "fallback": "heavy-cleave",
               "missingGeometry": "",
               "diff": "突刺 streak 到一点 + 端点星芒穿刺环几何复用，色板换熔浆暗红 + 亮橙穿点；破防状态由结算层挂 weakened。"},
        "fxDesign": {"durationSec": 0.75, "fps": FPS,
                      "stages": [
                          "起手：手边一束熔红 streak 聚起",
                          "主体：直刺扎到一点，端点四星芒 + 穿刺环",
                          "收束：穿点亮橙爆一下，火星逆溅",
                          "余韵：穿刺环冷却成暗红残圈"]},
        "gaps": ["G3 破甲无独立状态，用 weakened 近似"]
    },
    # ---------------- 005 燎原 ----------------
    {
        "law": "sprite_005", "lawName": "燎原",
        "id": "tq_liaoyuan", "name": "燎原", "nameEn": "Prairie Wildfire",
        "kind": "Field", "role": "大面积铺开",
        "requireRealmTier": 2, "tier": 2,
        "cost": {"kind": "None", "value": 0.0, "text": "无"},
        "cooldown": 12.0,
        "effect": {"effectKind": "Damage", "pattern": "Field", "power": 0.80,
                   "radius": 3.5, "duration": 4.0, "statusId": "burning", "statusDuration": 2.0},
        "passiveBasis": "PrairieFireSystem：OnHit/OnTick/OnExpire，冷却 9s、节拍 1.0s、场域 4s；Terrain 火 0.75，SpawnField 半径 2.5–4.5；首跳 0.12 倍，节拍 0.08 倍 + burning 2s，收尾 0.06 倍回卷。",
        "motif": "贴地火线铺开成一片燎原，火舌沿地面蔓延。",
        "palette": ["#331006", "#7A2410", "#C24A16", "#FF7A26", "#FFA846", "#FFD29A", "#FFF2D8"],
        "fx": {"baseFx": "poison-cloud", "matchLevel": "近似",
               "fallback": "fire-tornado",
               "missingGeometry": "毒雾是贴地瘴气上卷羽带；缺少贴地火线逐格蔓延的火舌前锋与焦土贴片，库内无野火扩散类。",
               "diff": "贴地铺开轮廓与漂浮亮点几何复用，毒绿紫板全换赤橙；场域节拍与地形火由结算层接 TechniqueFieldSystem/Terrain。"},
        "fxDesign": {"durationSec": 4.0, "fps": FPS,
                      "stages": [
                          "起手：落点几点火线贴地亮起",
                          "主体：火舌沿地面前卷铺开，亮点漂浮",
                          "收束：外沿火舌放慢，场心余火高一些",
                          "余韵：逐格回卷熄灭，留暗红余烬"]},
        "gaps": ["G6 低阶持久焦土贴片", "Terrain 火 0.75 由结算层 ApplyTerrain"]
    },
    # ---------------- 006 心火 ----------------
    {
        "law": "sprite_006", "lawName": "心火",
        "id": "tq_xinhuo", "name": "心火燃血", "nameEn": "Heartfire",
        "kind": "Boon", "role": "自身增益/提气",
        "requireRealmTier": 1, "tier": 1,
        "cost": {"kind": "Health", "value": 0.015, "text": "气血 1.5%"},
        "cooldown": 10.0,
        "effect": {"effectKind": "Buff", "pattern": "Buff", "power": 0.0,
                   "radius": 1.4, "duration": 2.5, "statusId": "rage", "statusDuration": 10.0},
        "passiveBasis": "HeartFlameSystem：命中半径 1.4，burning 2.5s + 0.12 倍；条目自带 rage 10s；自付 1.5% 气血；冷却 2s。",
        "motif": "胸口一颗光核随心跳搏动，燃血提气。",
        "palette": ["#260A08", "#6E1610", "#B83218", "#E85526", "#FF8A4A", "#FFC8A0", "#FFF4EA", "#FFFFFF"],
        "fx": {"baseFx": "rage", "matchLevel": "自研",
               "fallback": "spell-charge",
               "missingGeometry": "rage 是 actor 状态位（怒气纹/裂纹/蒸汽/应力线），spell-charge 是轨道碎笼，库内均无居中搏动的胸口心核。",
               "diff": "自研单颗居中搏动心核：上两瓣下收尖的心形轮廓，红→亮红→白热心级配色，lub/dub 两拍鼓胀—收缩，重拍甩出一圈缓扩暖环；不搬怒气纹/裂纹/蒸汽，无立柱、无笼框、无电弧；rage 状态由结算层挂，fx 只做心核搏动。"},
        "fxDesign": {"durationSec": 2.4, "fps": FPS,
                      "stages": [
                          "起手：胸口暗红光点聚拢成核",
                          "主体：心核随两拍心跳鼓胀—收缩，重拍甩出缓扩暖环",
                          "收束：心核压稳，环带渐淡",
                          "余韵：心口余红光点明灭，几点余烬上浮"]},
        "gaps": []
    },
    # ---------------- 007 焚天 ----------------
    {
        "law": "sprite_007", "lawName": "焚天",
        "id": "tq_fentian", "name": "焚天落", "nameEn": "Skyburn Fall",
        "kind": "Ranged", "role": "天幕灼落 AoE",
        "requireRealmTier": 2, "tier": 2,
        "cost": {"kind": "Health", "value": 0.02, "text": "气血 2%"},
        "cooldown": 12.0,
        "effect": {"effectKind": "Damage", "pattern": "Projectile", "power": 1.30,
                   "radius": 2.5, "duration": 1.0, "statusId": "burning", "statusDuration": 2.5},
        "passiveBasis": "SkyBurnSystem：命中半径 2.5，0.30 倍 + Terrain 火 0.85 + burning + 击退 1.5 格；自付 2% 气血；冷却 6s。",
        "motif": "天幕裂开一线，一团灼火从天幕砸落，落点冲击环推开。",
        "palette": ["#2A1208", "#7A2E10", "#D05A18", "#FF8A2A", "#FFB85C", "#FFE0AC", "#FFFFFF"],
        "fx": {"baseFx": "meteor", "matchLevel": "近似",
               "fallback": "star-fall",
               "missingGeometry": "陨火是石块拖彗尾砸地；缺少天幕裂缝预示层与落点碎石，库内无高空灼落光柱。",
               "diff": "彗尾 + 砸地白闪 + 冲击环几何复用，石炭板换亮橙白灼光；击退 1.5 格由结算层表现。"},
        "fxDesign": {"durationSec": 5.0, "fps": FPS,
                      "stages": [
                          "起手：天幕一线灼光亮起，落点预选",
                          "主体：灼火拖着彗尾斜坠砸下",
                          "收束：落点白闪，冲击环沿地推开",
                          "余韵：焦土火舌喘息，彗尾余烬散尽"]},
        "gaps": ["Terrain 火 0.85 由结算层 ApplyTerrain"]
    },
    # ---------------- 008 余烬不熄 ----------------
    {
        "law": "sprite_008", "lawName": "余烬不熄",
        "id": "tq_yujin", "name": "余烬折壳", "nameEn": "Ember Shell",
        "kind": "Boon", "role": "自保折损",
        "requireRealmTier": 1, "tier": 1,
        "cost": {"kind": "None", "value": 0.0, "text": "无"},
        "cooldown": 18.0,
        "effect": {"effectKind": "Shield", "pattern": "Buff", "power": 0.0,
                   "radius": 1.6, "duration": 4.0, "statusId": "shield", "statusDuration": 4.0},
        "passiveBasis": "UndyingEmberSystem：OnStruck 致命时 NegateLethal 完全抵挡并回 25% 气血；折灰冷却 45s。免死原语不在 kit 边界内，技巧位只能用护盾近似。",
        "motif": "濒死时一层灰壳折下替挡一击，壳面余烬明灭。",
        "palette": ["#1C1714", "#4A3A30", "#7A5A48", "#A87A5C", "#C89A72", "#E8C8A0", "#F4E4CC"],
        "fx": {"baseFx": "shield-block", "matchLevel": "近似",
               "fallback": "force-field",
               "missingGeometry": "盾挡是实体弧板；折裂纹与壳面烬火为自研补，免死回光待钩子（G5/G7）。",
               "diff": "shield-block 半椭弧面实体壳板几何复用；蓝膜换灰褐暖壳，加折裂纹与零星烬火；蜂窝网格与半透蓝膜弃用。"},
        "fxDesign": {"durationSec": 1.1, "fps": FPS,
                      "stages": [
                          "起手：体表灰气自脚下收拢成壳",
                          "主体：半椭实体壳折下，一道折裂纹展开",
                          "收束：壳面烬火点明灭两拍，压成灰褐壳",
                          "余韵：余烬逐个熄灭，壳散成灰烟"]},
        "gaps": ["NegateLethal 免死原语不存在于 kit", "G5 受击/破壳钩子", "G7 护盾厚度字段"]
    },
    # ---------------- 009 涅槃 ----------------
    {
        "law": "sprite_009", "lawName": "涅槃",
        "id": "tq_niepan", "name": "涅槃归位", "nameEn": "Nirvana Rebirth",
        "kind": "Boon", "role": "归位重生 + 反冲",
        "requireRealmTier": 2, "tier": 2,
        "cost": {"kind": "None", "value": 0.0, "text": "无"},
        "cooldown": 30.0,
        "effect": {"effectKind": "Heal", "pattern": "Buff", "power": 1.00,
                   "radius": 5.0, "duration": 1.2, "statusId": "burning", "statusDuration": 2.0},
        "passiveBasis": "NirvanaSystem：OnStruck NegateLethal 回 100%；抵挡成功且存活时半径 5 格 0.40 倍 + burning；冷却 120s。免死原语不在边界，技巧位用自疗 + 周身火环反冲近似。",
        "motif": "灰烬余烬向本体收拢重聚，火光自余烬回升，最后一圈火环沿地外溢反冲。",
        "palette": ["#2A180E", "#6E3A18", "#B86A28", "#E89A3C", "#FFC06A", "#FFE8B8", "#FFFFFF"],
        "fx": {"baseFx": "egg-hatch", "matchLevel": "自研",
               "fallback": "burn-away",
               "missingGeometry": "egg-hatch/burn-away/dissolve-burn/soul-rise/respawn-beam 均无余烬收拢→火光复燃→火环反冲一体三段；resurrection 的光翼羽毛与圣光垂束不沿用。",
               "diff": "自研三段：余烬收拢重聚 → 火舌自余烬复燃回升 → 火环沿地外溢反冲甩出火星余烬；不画羽翼、不画圣光垂束；egg-hatch 爆环与 burn-away 余烬仅作节奏参考；周身反冲 AoE 由结算层挂 burning。"},
        "fxDesign": {"durationSec": 4.8, "fps": FPS,
                      "stages": [
                          "收拢：四周余烬向本体收拢重聚",
                          "复燃：火光自余烬一点回升，火舌渐高",
                          "反冲：一圈火环沿地外溢，甩出火星余烬",
                          "余韵：余烬向外散作暖光，落定"]},
        "gaps": ["NegateLethal 免死原语不存在于 kit", "G5 技巧级 OnStruck 钩子"]
    },
    # ---------------- 第二批：已落库补特效 ----------------
    {
        "law": "sprite_002", "lawName": "薪火",
        "id": "tq_zhuohuan", "name": "灼环", "nameEn": "Scorch Ring",
        "kind": "Field", "role": "落点环火推出",
        "requireRealmTier": 3, "tier": 3,
        "cost": {"kind": "BodyHeat", "value": 0.03, "text": "体温 0.03"},
        "cooldown": 10.0,
        "effect": {"effectKind": "Damage", "pattern": "Field", "power": 0.90,
                   "radius": 1.9, "duration": 6.0, "statusId": "burning", "statusDuration": 3.0},
        "passiveBasis": "SelfKindlingSystem：自身脚下 SpawnField 半径 1.5–3.0、3.0s、节拍 0.75s；首跳 0.08 倍 + burning 0.6×，节拍 0.06 倍 + burning 1.6s；自付 2% 气血。灼环取其环火外推的落点变体，六阶以下只算落点不成领域。",
        "motif": "一圈火从脚下推出去扫过，推完就散。",
        "palette": ["#2A140C", "#5C2A12", "#9A4A1E", "#D97A33", "#F2A95C", "#FBE0B8", "#FFE26B", "#FFF4E6", "#FFFFFF"],
        "fx": {"baseFx": "fire-ring", "matchLevel": "复刻",
               "fallback": "sunburst",
               "missingGeometry": "",
               "diff": "脚下白闪→火沿地面前锋奔涌成环外扩→环锋过后留贴地灼痕→推完即散的地面环带时序逐字复用；能量飞盘的飞行拖线几何弃用；蓝紫板全换暗炭暖橙，烟垢走暖灰不带紫灰。"},
        "fxDesign": {"durationSec": 3.9, "fps": FPS,
                      "stages": [
                          "起手：脚下一点白闪，炭火暗下",
                          "主体：火环沿地面前锋奔涌向外扩张成环",
                          "收束：环锋扫过留下贴地灼痕，环体压暗",
                          "余韵：环散成几点暖烬，贴地灭掉"]},
        "gaps": ["G6 低阶持久焦土贴片", "六阶以下 Field 只算落点"]
    },
    {
        "law": "sprite_003", "lawName": "焚风",
        "id": "tq_huibu", "name": "灰步", "nameEn": "Ash Step",
        "kind": "Mobility", "role": "位移脱身留灰",
        "requireRealmTier": 4, "tier": 3,
        "cost": {"kind": "None", "value": 0.0, "text": "无"},
        "cooldown": 6.0,
        "effect": {"effectKind": "Move", "pattern": "Wave", "power": 0.60,
                   "radius": 1.8, "duration": 0.4, "statusId": "weakened", "statusDuration": 2.0},
        "passiveBasis": "BurningWindSystem：命中 0.15 倍 + burning + weakened 2.5s + 击退 1.0 格；灰步取被抽干一步空气的身法位，落点挂 weakened 绊追兵。",
        "motif": "人化成灰退开，原地那片还冒着烟，落点留一道灰痕。",
        "palette": ["#241A12", "#6B3A18", "#B5652A", "#E89A3C", "#F5C06A", "#FBE7C4", "#FFE26B", "#FFFFFF"],
        "fx": {"baseFx": "blink-out", "matchLevel": "复刻",
               "fallback": "smoke-bomb",
               "missingGeometry": "",
               "diff": "聚拢光线、白闪、收成一点、爆开余烬火星与贴地环的解离离场几何逐字复用；奥术冷板换焚风暖橙，烟灰走暖灰槽位不带紫灰；退火已用 poof 烟团，本条不叠烟团造型。"},
        "fxDesign": {"durationSec": 1.6, "fps": FPS,
                      "stages": [
                          "起手：周身光线向中线聚拢",
                          "主体：白闪后挤成一点，解离爆开",
                          "收束：余烬/火星散射，贴地灰环推开",
                          "余韵：暖灰烟痕拖散，残烬落地"]},
        "gaps": []
    },
    # ---------------- 第三批：004/003/007 衍生 ----------------
    {
        "law": "sprite_004", "lawName": "熔骨",
        "id": "tq_hengsao", "name": "熔骨横扫", "nameEn": "Molten Sweep",
        "kind": "Melee", "role": "近范围宽弧破防",
        "requireRealmTier": 2, "tier": 2,
        "cost": {"kind": "Health", "value": 0.01, "text": "气血 1%"},
        "cooldown": 4.0,
        "effect": {"effectKind": "Damage", "pattern": "Slash", "power": 0.30,
                   "radius": 1.8, "duration": 0.8, "statusId": "weakened", "statusDuration": 3.0},
        "passiveBasis": "MeltBoneSystem：命中半径 1.4，0.30 倍 + weakened 3.0s（破防近似）+ burning 0.6×；自付 1% 气血；冷却 2.5s。横扫取宽弧面范围破防，区别于熔骨穿的单体点穿刺。",
        "motif": "熔骨之力横扫一弧，弧上敌人骨节发脆、甲片崩裂。",
        "palette": ["#2B0E06", "#6E1F0C", "#B03A12", "#E85A1E", "#FF8A3C", "#FFC490", "#FFF0DC"],
        "fx": {"baseFx": "spear-sweep", "matchLevel": "近似",
               "fallback": "spin-slash",
               "missingGeometry": "扫线碎屑几何；宽弧刃面亮度过渡与甲片碎块为自研补。",
               "diff": "spear-sweep 低位宽幅扫弧与沿途碎屑几何复用；青板换熔浆暖红橙，碎屑取暖褐/熔橙，烟压到最少只作尾迹。"},
        "fxDesign": {"durationSec": 1.5, "fps": FPS,
                      "stages": [
                          "起手：热量聚到抬起的刃上",
                          "主体：宽弧横扫扫过，弧面占主帧，沿途崩出暖褐/熔橙碎块",
                          "收束：弧刃压暗，碎屑沿弧溅落，仅少量薄烟尾迹",
                          "余韵：余烬从切口升起，沿地散掉"]},
        "gaps": ["G3 破甲无独立状态，用 weakened 近似"]
    },
    {
        "law": "sprite_003", "lawName": "焚风",
        "id": "tq_fengren", "name": "焚风刃", "nameEn": "Gust Lash",
        "kind": "Ranged", "role": "单体窄刃削弱",
        "requireRealmTier": 2, "tier": 2,
        "cost": {"kind": "None", "value": 0.0, "text": "无"},
        "cooldown": 5.0,
        "effect": {"effectKind": "Debuff", "pattern": "Beam", "power": 0.25,
                   "radius": 1.2, "duration": 0.5, "statusId": "weakened", "statusDuration": 2.5},
        "passiveBasis": "BurningWindSystem：命中 0.15 倍 + weakened 2.5s + 击退 1.0 格；刃取 OnHit 那一下的单体窄刃弱化，区别于焚风卷的 AoE 浪。",
        "motif": "压缩的一道热风刃离手，落点目标气息一滞、动作发沉。",
        "palette": ["#241A12", "#6B3A18", "#B5652A", "#E89A3C", "#F5C06A", "#FBE7C4", "#FFFFFF"],
        "fx": {"baseFx": "claw-swipe", "matchLevel": "近似",
               "fallback": "sword-slash",
               "missingGeometry": "爪痕是平行窄弧；热风刃的暖橙边与余烬尾迹为自研补。",
               "diff": "claw-swipe 三道平行窄弧痕扫过几何复用；月牙宽弧与大星爆弃用；刃宽压窄，亮橙暖边；单体弱化由结算层挂 weakened。"},
        "fxDesign": {"durationSec": 0.9, "fps": FPS,
                      "stages": [
                          "起手：一道窄热风刃在身前凝起",
                          "主体：窄弧刃痕离手扫过，亮橙暖边拖余烬",
                          "收束：刃痕压暗，零星火星沿弧溅落",
                          "余韵：一缕暖烟拖散"]},
        "gaps": []
    },
    {
        "law": "sprite_007", "lawName": "焚天",
        "id": "tq_huozhao", "name": "焚天火沼", "nameEn": "Ember Mire",
        "kind": "Field", "role": "落点焦土翻涌",
        "requireRealmTier": 3, "tier": 3,
        "cost": {"kind": "Health", "value": 0.02, "text": "气血 2%"},
        "cooldown": 8.0,
        "effect": {"effectKind": "Terrain", "pattern": "Field", "power": 0.40,
                   "radius": 2.5, "duration": 4.0, "statusId": "burning", "statusDuration": 2.5},
        "passiveBasis": "SkyBurnSystem：命中 0.30 倍 + Terrain 火 0.85 + burning + 击退 1.5 格；自付 2% 气血；冷却 6s。火沼取落点焦土翻涌一面，区别于焚天落的天幕单点砸落。当前 Terrain 分支只 ApplyTerrain + 小伤害 + 状态，无留场节拍；只做落点裂地火沼 + burning，不承诺持续灼烧滴答，六阶以下按落点表达。",
        "motif": "落点地面灼裂，一道贴地火沼翻卷，踩入者持续灼烫。",
        "palette": ["#2A1208", "#7A2E10", "#D05A18", "#FF8A2A", "#FFB85C", "#FFE0AC", "#FFFFFF"],
        "fx": {"baseFx": "geyser", "matchLevel": "自研",
               "fallback": "earth-spike",
               "missingGeometry": "间歇泉是竖直高水柱 + 雨珠蒸汽回落；撑不起贴地铺开的焦土火沼，柱体/水珠/蒸汽几何不搬，自研单条贴地翻涌火沼造型。",
               "diff": "仅借泉口冒泡→爆开→塌落的三段时序节奏；水柱冠盖/雨珠/蒸汽全部不画，改为贴地裂池、翻卷火舌与浮烬；Terrain 火由结算层 ApplyTerrain，fx 不做常驻场域节拍。"},
        "fxDesign": {"durationSec": 2.5, "fps": FPS,
                      "stages": [
                          "起手：落点地面灼裂，几点暗红火泡翻起",
                          "主体：贴地火沼铺开翻卷，火舌沿池边舔动",
                          "收束：池面火舌放慢翻沉，浮烬漂起",
                          "余韵：焦土暗红喘息，余烬逐个灭掉"]},
        "gaps": ["Terrain 分支无留场节拍", "G6 低阶持久焦土贴片", "击退 1.5 格分支无 Knockback 原语"]
    },
]


def frames_of(sec):
    # 对齐渲染器 Math.Round 默认 ToEven（银行家舍入）。
    return int(round(sec * FPS))


def main():
    # JSON
    laws = {}
    for t in ROSTER:
        laws.setdefault(t["law"], {"entry": t["law"], "name": t["lawName"], "techniques": []})
        laws[t["law"]]["techniques"].append({
            "id": t["id"], "name": t["name"], "nameEn": t["nameEn"],
            "kind": t["kind"], "role": t["role"],
            "requireEntryId": t["law"], "requireRealmTier": t["requireRealmTier"], "tier": t["tier"],
            "cost": t["cost"], "cooldown": t["cooldown"],
            "effect": t["effect"], "passiveBasis": t["passiveBasis"],
            "motif": t["motif"], "palette": t["palette"], "sparks": SPARKS,
            "fx": t["fx"],
            "fxDesign": {**t["fxDesign"], "frames": frames_of(t["fxDesign"]["durationSec"])},
            "gaps": t["gaps"],
        })
    doc = {
        "_schema": "technique-roster/1",
        "_status": "approved",
        "_note": "技巧层名册；引擎字段只取既有枚举与状态白名单。001 六条并入 mechanics_001_yinhuo.json；002–009 由 0.1 节被动摘录推技巧位。主对话已裁定本批 5 条立项与底子；本批只做离线特效，不落库、不接运行时。",
        "fps": FPS,
        "boundary": {
            "effectKind": ["Damage", "Dot", "Heal", "Shield", "Buff", "Debuff", "Control", "Summon", "Move", "Terrain", "Utility"],
            "pattern": ["Burst", "Projectile", "Field", "Beam", "Chain", "Slash", "Wave", "Summon", "Attach", "Buff"],
            "costKind": ["None", "Health", "Blood", "BodyHeat", "Lifespan", "Memory", "Emotion", "Sense", "Environment", "Fate", "Soul", "Sanity", "Time", "Freedom", "Identity"],
            "techniqueId": ["Melee", "Ranged", "Field", "Summon", "Boon", "Hex", "Mobility", "Oracle"],
            "statusWhitelist": ["burning", "poisoned", "frozen", "stunned", "slowness", "shield", "rage", "dodge", "weakened", "slow", "ds_rooted"]
        },
        "laws": list(laws.values())
    }
    json_path = os.path.join(ABILITY, "tech_roster.json")
    with open(json_path, "w", encoding="utf-8") as f:
        json.dump(doc, f, ensure_ascii=False, indent=2)

    # CSV
    csv_path = os.path.join(ABILITY, "tech_roster.csv")
    cols = ["law", "lawName", "id", "name", "nameEn", "kind", "role", "requireRealmTier", "tier",
            "costKind", "costValue", "cooldown", "effectKind", "pattern", "power", "radius",
            "duration", "statusId", "statusDuration", "motif", "baseFx", "matchLevel",
            "fallback", "missingGeometry", "durationSec", "frames", "gaps"]
    with open(csv_path, "w", encoding="utf-8", newline="") as f:
        w = csv.writer(f)
        w.writerow(cols)
        for t in ROSTER:
            e = t["effect"]
            w.writerow([
                t["law"], t["lawName"], t["id"], t["name"], t["nameEn"], t["kind"], t["role"],
                t["requireRealmTier"], t["tier"], t["cost"]["kind"], t["cost"]["value"], t["cooldown"],
                e["effectKind"], e["pattern"], e["power"], e["radius"], e["duration"],
                e["statusId"], e["statusDuration"], t["motif"], t["fx"]["baseFx"], t["fx"]["matchLevel"],
                t["fx"]["fallback"] or "", t["fx"]["missingGeometry"],
                t["fxDesign"]["durationSec"], frames_of(t["fxDesign"]["durationSec"]),
                "；".join(t["gaps"])
            ])

    # MD
    md_path = os.path.join(ABILITY, "tech_roster.md")
    lines = [
        "# 全量技巧名册 · 九条火律",
        "",
        "> 状态：approved。本批只做离线特效设计与制作，不落库、不接运行时。",
        "> 引擎字段只取既有枚举与状态白名单；复用底子取自 228 条库内 fx，几何不符处标近似并列缺什么。",
        "",
        "## 名册总览",
        "",
        "| 律 | 技巧 id | 名称 | 类 | 定位 | 结算 | 状态 | 代价 | CD | 底子 | 匹配 |",
        "|---|---|---|---|---|---|---|---|---|---|---|",
    ]
    for t in ROSTER:
        e = t["effect"]
        lines.append(
            f"| {t['lawName']} | {t['id']} | {t['name']} | {t['kind']} | {t['role']} | "
            f"{e['effectKind']}/{e['pattern']} | {e['statusId']} {e['statusDuration']}s | "
            f"{t['cost']['text']} | {t['cooldown']}s | {t['fx']['baseFx']} | {t['fx']['matchLevel']} |"
        )
    lines += ["", "## 逐条特效设计", ""]
    for t in ROSTER:
        e = t["effect"]
        d = t["fxDesign"]
        lines += [
            f"### {t['name']} `{t['id']}`（{t['lawName']} · {t['role']}）",
            "",
            f"- **机制依据**：{t['passiveBasis']}",
            f"- **母题**：{t['motif']}",
            f"- **引擎落点**：{e['effectKind']}/{e['pattern']}，Power {e['power']}，半径 {e['radius']}，时长 {e['duration']}s，{e['statusId']} {e['statusDuration']}s；{t['cost']['text']}；CD {t['cooldown']}s；门槛 {t['requireRealmTier']} 阶。",
            f"- **时长/帧数**：{d['durationSec']}s · {FPS}fps · {frames_of(d['durationSec'])} 帧。",
            f"- **复用底子**：`{t['fx']['baseFx']}`（{t['fx']['matchLevel']}）" + (f"，备选 `{t['fx']['fallback']}`" if t['fx']['fallback'] else "") + "。",
        ]
        if t["fx"]["missingGeometry"]:
            lines.append(f"- **缺几何**：{t['fx']['missingGeometry']}")
        lines += [
            f"- **与上游对照差异**：{t['fx']['diff']}",
            "- **四阶段节奏**：",
        ]
        for i, s in enumerate(d["stages"], 1):
            lines.append(f"  {i}. {s}")
        lines.append(f"- **归属色板**：{' / '.join(t['palette'])}；火星板：{' / '.join(SPARKS)}。")
        if t["gaps"]:
            lines.append(f"- **缺口**：{'；'.join(t['gaps'])}")
        lines.append("")
    with open(md_path, "w", encoding="utf-8") as f:
        f.write("\n".join(lines))

    print(f"techniques: {len(ROSTER)}")
    for p in (json_path, csv_path, md_path):
        print(os.path.relpath(p, ABILITY), os.path.getsize(p), "bytes")


if __name__ == "__main__":
    main()
