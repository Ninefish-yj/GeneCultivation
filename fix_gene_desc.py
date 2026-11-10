# -*- coding: utf-8 -*-
"""
批量精修 ElementDef.cs 里的基因描述
格式：意象 + 实际效果
"""
import re

# ===== 本质基因：每种基因的意象和效果模板 =====
essence_genes = {
    "fire":    {"name": "火",   "imagery": ["体表浮现微弱烈焰纹路", "烈焰纹路稳定燃烧", "烈焰浸染血肉骨骼", "烈焰焚尽周身一切"],
                "effect": "攻击时将{rate}%伤害转化为自身生命值"},
    "water":   {"name": "水",   "imagery": ["体液中流淌着微弱水之精华", "水之精华稳定循环", "体液化为深邃水流", "体液化为狂暴洪流"],
                "effect": "损失生命值时，按{rate}%比例恢复法力"},
    "wind":    {"name": "风",   "imagery": ["身后浮现淡淡风翼残影", "风翼流光清晰可见", "身形如风般飘忽", "身形与风融为一体"],
                "effect": "每{rate}%护甲转化为攻击速度"},
    "thunder": {"name": "雷",   "imagery": ["指尖偶尔闪过微弱雷光", "雷光稳定缠绕周身", "雷电在经脉中奔涌", "雷霆掌控周身一切"],
                "effect": "攻击时有{rate}%概率触发 chain lightning"},
    "frost":   {"name": "冰",   "imagery": ["体表结出薄薄一层霜花", "冰晶覆体晶莹剔透", "寒冰之力深入骨髓", "周身化为绝对零度"],
                "effect": "攻击时降低敌人{rate}%移动速度"},
    "earth":   {"name": "土",   "imagery": ["皮肤微微岩化", "皮肤呈岩石般坚硬", "身躯化为山岩之躯", "身躯与大地合为一体"],
                "effect": "法力值的{rate}%转化为额外护甲"},
    "wood":    {"name": "木",   "imagery": ["皮肤下隐约可见藤蔓纹路", "藤蔓纹路清晰浮现", "藤蔓缠绕全身生长", "化为参天巨木之躯"],
                "effect": "每秒恢复{rate}%最大生命值"},
    "light":   {"name": "光",   "imagery": ["周身笼罩淡淡圣光", "圣光稳定照耀", "圣光化为神圣领域", "自身即为光明之源"],
                "effect": "治疗效果提升{rate}%"},
    "shadow":  {"name": "暗",   "imagery": ["身影偶尔融入阴影", "暗影稳定包裹周身", "化为暗影中的猎手", "自身即为暗影本身"],
                "effect": "暴击伤害提升{rate}%"},
    "metal":   {"name": "金",   "imagery": ["指甲微微金属化", "皮肤泛出金属光泽", "身躯化为精金之躯", "化为不灭战神之躯"],
                "effect": "攻击无视敌人{rate}%护甲"},
    "nature":  {"name": "自然", "imagery": ["周身环绕淡淡生机", "生机之力稳定流转", "化为自然之灵化身", "与整个自然融为一体"],
                "effect": "全属性提升{rate}%"},
    "psychic": {"name": "精神", "imagery": ["眉心隐隐有第三只眼轮廓", "第三只眼微微睁开", "精神力化为实质", "精神力掌控一切"],
                "effect": "感知范围提升{rate}%"},
    "spacetime": {"name": "时空", "imagery": ["周身空间微微扭曲", "时空扭曲稳定可见", "可短暂操控时空", "自身即为时空主宰"],
                "effect": "时间减速效果提升{rate}%"},
    "life":    {"name": "生命", "imagery": ["心跳声隐约可闻", "生命之力稳定脉动", "生命之力化为洪流", "自身即为生命之源"],
                "effect": "最大生命值提升{rate}%"},
    "death":   {"name": "死亡", "imagery": ["周身萦绕淡淡死气", "死亡气息稳定扩散", "化为死亡使者", "自身即为死神化身"],
                "effect": "击杀敌人后恢复{rate}%生命值"},
    "celestial": {"name": "星辰", "imagery": ["头顶隐约浮现星图", "星辰之力稳定照耀", "化为星辰之子", "自身即为星辰本身"],
                "effect": "经验获取提升{rate}%"},
    "blood":   {"name": "血族", "imagery": ["瞳孔泛出血红色", "血月之印清晰浮现", "化为血族亲王", "自身即为血族始祖"],
                "effect": "吸血效果提升{rate}%"},
    "myth":    {"name": "神话", "imagery": ["周身环绕淡淡神谕", "神谕符文稳定显现", "化为神话中的存在", "自身即为神话本身"],
                "effect": "全属性提升{rate}%"},
    "beast":   {"name": "兽化", "imagery": ["指甲微微变长变尖", "兽化特征清晰显现", "化为半兽形态", "化为完全兽化形态"],
                "effect": "狂暴状态下攻击提升{rate}%"},
    "fate":    {"name": "命运", "imagery": ["眼前隐约浮现命运之线", "命运之线清晰可见", "可短暂操控命运", "自身即为命运主宰"],
                "effect": "幸运值提升{rate}%"},
    "summon":  {"name": "召唤", "imagery": ["脚下偶尔浮现召唤法阵", "召唤法阵稳定显现", "可同时召唤多个单位", "召唤物实力大幅提升"],
                "effect": "召唤物属性提升{rate}%"},
    "fortify": {"name": "强化", "imagery": ["皮肤微微变硬", "装甲符文清晰浮现", "全身覆盖厚重装甲", "化为不灭堡垒"],
                "effect": "护甲提升{rate}%"},
}

# ===== 机制基因：每种基因的意象和效果 =====
mechanism_genes = {
    "strike":  {"name": "击", "imagery": ["交叉疾刃初现", "交叉疾刃稳定", "交叉疾刃凌厉", "交叉疾刃毁灭"],
                "effect": "攻击力 +{val}"},
    "chain":   {"name": "溅", "imagery": ["扩散波纹初现", "扩散波纹稳定", "扩散波纹汹涌", "扩散波纹席卷"],
                "effect": "溅射伤害 +{val}"},
    "burn":    {"name": "灼", "imagery": ["燃烧符文初现", "燃烧符文稳定", "燃烧符文炽烈", "燃烧符文焚天"],
                "effect": "持续灼烧伤害 +{val}"},
    "erode":   {"name": "蚀", "imagery": ["腐蚀之爪初现", "腐蚀之爪稳定", "腐蚀之爪剧毒", "腐蚀之爪灭世"],
                "effect": "减甲效果 +{val}"},
    "control": {"name": "控", "imagery": ["锁链符文初现", "锁链符文稳定", "锁链符文坚固", "锁链符文天罗"],
                "effect": "控制时长 +{val}"},
    "guard":   {"name": "御", "imagery": ["重盾甲片初现", "重盾甲片稳定", "重盾甲片坚固", "重盾甲片不破"],
                "effect": "护甲 +{val}"},
    "evade":   {"name": "避", "imagery": ["残影遁形初现", "残影遁形稳定", "残影遁形迅捷", "残影遁形无影"],
                "effect": "移动速度 +{val}"},
    "heal":    {"name": "愈", "imagery": ["治愈光核初现", "治愈光核稳定", "治愈光核温暖", "治愈光核圣辉"],
                "effect": "最大生命值 +{val}"},
    "reflect": {"name": "反", "imagery": ["镜面反弹初现", "镜面反弹稳定", "镜面反弹完美", "镜面反弹无漏"],
                "effect": "伤害减免 +{val}"},
    "drain":   {"name": "摄", "imagery": ["汲取漩涡初现", "汲取漩涡稳定", "汲取漩涡强大", "汲取漩涡吞噬"],
                "effect": "吸血效果 +{val}"},
    "summon":  {"name": "召", "imagery": ["召唤之环初现", "召唤之环稳定", "召唤之环强大", "召唤之环神域"],
                "effect": "召唤数量 +{val}"},
    "domain":  {"name": "域", "imagery": ["领域光圈初现", "领域光圈稳定", "领域光圈广阔", "领域光圈神域"],
                "effect": "领域范围 +{val}"},
}

# 每级的转化率（百分比）
level_rates = {1: 5, 2: 10, 3: 16, 4: 25}
# 每级的数值（机制基因用）
level_values = {1: "少量", 2: "中等", 3: "较高", 4: "极高"}

def generate_desc(kind, gene_key, level, old_effect_value):
    """生成新的描述"""
    if kind == "essence":
        g = essence_genes[gene_key]
        imagery = g["imagery"][level - 1]
        rate = level_rates[level]
        effect = g["effect"].format(rate=rate)
        return f"{imagery}。{effect}。"
    else:
        g = mechanism_genes[gene_key]
        imagery = g["imagery"][level - 1]
        val = level_values[level]
        effect = g["effect"].format(val=val)
        return f"{imagery}。{effect}。"

# 读取文件
filepath = r"E:/<steam>\STEAM\steamapps\common\GeneCultivation-main\GeneCultivation\Code\Realm\ElementDef.cs"
with open(filepath, 'r', encoding='utf-8') as f:
    content = f.read()

# 匹配每个基因行，提取 id，替换 DescZh
# 格式：new ElementInfo { Id = "gene_ess_fire_1", ... DescZh = "...", ... }
pattern = r'(Id = "(gene_ess_\w+|gene_mech_\w+)",.*?DescZh = ")([^"]*)(")'

def replace_desc(match):
    prefix = match.group(1)
    gene_id = match.group(2)
    old_desc = match.group(3)
    suffix = match.group(4)

    # 解析基因 id
    if gene_id.startswith("gene_ess_"):
        # gene_ess_fire_1 → essence, fire, 1
        parts = gene_id.replace("gene_ess_", "").rsplit("_", 1)
        gene_key = parts[0]
        level = int(parts[1])
        if gene_key in essence_genes:
            new_desc = generate_desc("essence", gene_key, level, 0)
            return prefix + new_desc + suffix
    elif gene_id.startswith("gene_mech_"):
        # gene_mech_strike_1 → mechanism, strike, 1
        parts = gene_id.replace("gene_mech_", "").rsplit("_", 1)
        gene_key = parts[0]
        level = int(parts[1])
        if gene_key in mechanism_genes:
            new_desc = generate_desc("mechanism", gene_key, level, 0)
            return prefix + new_desc + suffix

    # 匹配不到就保留原样
    return match.group(0)

new_content = re.sub(pattern, replace_desc, content, flags=re.DOTALL)

# 写回文件
with open(filepath, 'w', encoding='utf-8') as f:
    f.write(new_content)

print("完成！基因描述已批量更新。")

# 统计一下替换了多少个
count_ess = sum(4 for k in essence_genes)
count_mech = sum(4 for k in mechanism_genes)
print(f"本质基因：{len(essence_genes)}种 × 4级 = {count_ess}个")
print(f"机制基因：{len(mechanism_genes)}种 × 4级 = {count_mech}个")
print(f"总计：{count_ess + count_mech}个基因描述已更新")
