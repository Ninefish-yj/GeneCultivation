// ============================================================
// 文件: ElementDef.cs
// 模组: 基因修炼 (GeneCultivation)
// 职责: 基因（超能原素）定义 —— v0.26.0 重构：56 平铺能力 → 35 原素基因
//
// 承载（v0.26.7 用户定稿：不设链式结构，直接落原版染色体型别）：
//   中型染色体 chromosome_medium（24 位点）：22 本质基因 + 1 超能基因 α + 1 神创封印位
//   小型染色体 chromosome_small（18 位点）：12 机制基因（余 6 位点空置）
//   组合：每个超能 = 1 本质 + 1 机制（22×12=264 组合；S3 允许同组合多超能，398 条靠 Tier/家族区分）
//   id 段：gene_ess_* / gene_mech_* / gene_super_source（v0.26.0 不做旧兼容：旧 gene_* 一律作废）
//
// 数值来源：EffectType/EffectValue/UnlockType/意象 全部照录《超能原素重构实施方案 v0.26.0》第二~四节表格；
//   Desc/UnlockHint/UnlockParam 为模板派生（见文件内注释），机制基因的 6 档强度曲线留在注释里，供 P3 表达层使用。
// ============================================================

using System.Collections.Generic;
using Code.Realm;

namespace Code
{
	/// <summary>基因（超能原素）定义表 —— v0.26.0：35 原素基因（本质 22 + 本源 1 + 机制 12）</summary>
	public static class ElementDef
	{
		/// <summary>基因序列信息（字段与 v0.25.x 完全一致，保证下游零改动）</summary>
		public class ElementInfo
		{
			public string Id;
			public string NameZh;
			public string NameEn;
			public string Symbol;
			public string DescZh;
			public string DescEn;
			public GeneUnlockType UnlockType;
			public float UnlockParam;
			public string UnlockHintZh;
			public string UnlockHintEn;
			public GeneEffectType EffectType;
			public float EffectValue;
			/// <summary>v0.26.2：6 档强度曲线（显形→顶点，对应 ExpressionLevel 0..5）；仅机制基因填写，null=用 EffectValue×层级系数</summary>
			public float[] EffectValues;
			public GeneNodeType NodeType = GeneNodeType.Main;
			public int Profile;   // v0.26.0：35 原素基因不再用 8 分类，保留字段供旧代码/神创基因兼容
			public int Period;    // 染色体内位点序（本质 1..23 / 机制 1..12）
			public int Group;     // v0.26.7：0=本质基因 1=机制基因（本质→中型染色体 / 机制→小型染色体）
			public bool UseAutoStats = false;
		}

		/// <summary>本质组（0）= 中型染色体承载，机制组（1）= 小型染色体承载</summary>
		public const int EssenceGroup = 0;
		public const int MechanismGroup = 1;
		/// <summary>中型染色体位点数（原版 chromosome_medium）</summary>
		public const int EssenceLociCount = 24;
		/// <summary>小型染色体位点数（原版 chromosome_small）</summary>
		public const int MechanismLociCount = 18;

		private static readonly ElementInfo[] _elements = new ElementInfo[]
		{
			// ===== 本质基因（22种×4级 = 88）：决定超能「是什么」 =====
			// —— 火（Ⅰ/Ⅱ/Ⅲ/Ⅳ）——
			new ElementInfo { Id = "gene_ess_fire_1", NameZh = "火Ⅰ", NameEn = "Fire I", Symbol = "火", DescZh = "ESS-01-Ⅰ 火：微弱的烈焰符文球显现。", DescEn = "ESS-01-I Fire: weak flame rune ball.", UnlockType = GeneUnlockType.CombatDefense, UnlockParam = 5f, UnlockHintZh = "战斗坚守5次", UnlockHintEn = "Manifests after 5 combat defenses", EffectType = GeneEffectType.SpecialAbility, EffectValue = 2f, Profile = 0, Period = 1, Group = 0, UseAutoStats = false },
			new ElementInfo { Id = "gene_ess_fire_2", NameZh = "火Ⅱ", NameEn = "Fire II", Symbol = "火", DescZh = "ESS-01-Ⅱ 火：稳定的烈焰符文球显现。", DescEn = "ESS-01-II Fire: stable flame rune ball.", UnlockType = GeneUnlockType.CombatDefense, UnlockParam = 8f, UnlockHintZh = "战斗坚守8次", UnlockHintEn = "Manifests after 8 combat defenses", EffectType = GeneEffectType.SpecialAbility, EffectValue = 4f, Profile = 0, Period = 1, Group = 0, UseAutoStats = false },
			new ElementInfo { Id = "gene_ess_fire_3", NameZh = "火Ⅲ", NameEn = "Fire III", Symbol = "火", DescZh = "ESS-01-Ⅲ 火：炽烈的烈焰符文球显现。", DescEn = "ESS-01-III Fire: intense flame rune ball.", UnlockType = GeneUnlockType.CombatDefense, UnlockParam = 15f, UnlockHintZh = "战斗坚守15次", UnlockHintEn = "Manifests after 15 combat defenses", EffectType = GeneEffectType.SpecialAbility, EffectValue = 7f, Profile = 0, Period = 1, Group = 0, UseAutoStats = false },
			new ElementInfo { Id = "gene_ess_fire_4", NameZh = "火Ⅳ", NameEn = "Fire IV", Symbol = "火", DescZh = "ESS-01-Ⅳ 火：毁灭的烈焰符文球显现。", DescEn = "ESS-01-IV Fire: devastating flame rune ball.", UnlockType = GeneUnlockType.CombatDefense, UnlockParam = 30f, UnlockHintZh = "战斗坚守30次", UnlockHintEn = "Manifests after 30 combat defenses", EffectType = GeneEffectType.SpecialAbility, EffectValue = 12f, Profile = 0, Period = 1, Group = 0, UseAutoStats = false },
			// —— 水（Ⅰ/Ⅱ/Ⅲ/Ⅳ）——
			new ElementInfo { Id = "gene_ess_water_1", NameZh = "水Ⅰ", NameEn = "Water I", Symbol = "水", DescZh = "ESS-02-Ⅰ 水：微弱的水滴波纹环显现。", DescEn = "ESS-02-I Water: weak water ripple.", UnlockType = GeneUnlockType.EnergyThreshold, UnlockParam = 6f, UnlockHintZh = "能量阈值6", UnlockHintEn = "Manifests at energy threshold 6", EffectType = GeneEffectType.SpecialAbility, EffectValue = 2f, Profile = 0, Period = 2, Group = 0, UseAutoStats = false },
			new ElementInfo { Id = "gene_ess_water_2", NameZh = "水Ⅱ", NameEn = "Water II", Symbol = "水", DescZh = "ESS-02-Ⅱ 水：稳定的水滴波纹环显现。", DescEn = "ESS-02-II Water: stable water ripple.", UnlockType = GeneUnlockType.EnergyThreshold, UnlockParam = 10f, UnlockHintZh = "能量阈值10", UnlockHintEn = "Manifests at energy threshold 10", EffectType = GeneEffectType.SpecialAbility, EffectValue = 4f, Profile = 0, Period = 2, Group = 0, UseAutoStats = false },
			new ElementInfo { Id = "gene_ess_water_3", NameZh = "水Ⅲ", NameEn = "Water III", Symbol = "水", DescZh = "ESS-02-Ⅲ 水：深邃的水滴波纹环显现。", DescEn = "ESS-02-III Water: deep water ripple.", UnlockType = GeneUnlockType.EnergyThreshold, UnlockParam = 18f, UnlockHintZh = "能量阈值18", UnlockHintEn = "Manifests at energy threshold 18", EffectType = GeneEffectType.SpecialAbility, EffectValue = 7f, Profile = 0, Period = 2, Group = 0, UseAutoStats = false },
			new ElementInfo { Id = "gene_ess_water_4", NameZh = "水Ⅳ", NameEn = "Water IV", Symbol = "水", DescZh = "ESS-02-Ⅳ 水：狂暴的水滴波纹环显现。", DescEn = "ESS-02-IV Water: raging water ripple.", UnlockType = GeneUnlockType.EnergyThreshold, UnlockParam = 35f, UnlockHintZh = "能量阈值35", UnlockHintEn = "Manifests at energy threshold 35", EffectType = GeneEffectType.SpecialAbility, EffectValue = 12f, Profile = 0, Period = 2, Group = 0, UseAutoStats = false },
			new ElementInfo { Id = "gene_ess_wind", NameZh = "风", NameEn = "Wind", Symbol = "风", DescZh = "ESS-03 风：风翼流光的显现。", DescEn = "ESS-03 Wind: the manifestation of 风翼流光.", UnlockType = GeneUnlockType.AbilityUses, UnlockParam = 12f, UnlockHintZh = "在超能施放条件下显现", UnlockHintEn = "Manifests under ability usage", EffectType = GeneEffectType.SpecialAbility, EffectValue = 4f, Profile = 0, Period = 3, Group = 0, UseAutoStats = false },
			new ElementInfo { Id = "gene_ess_thunder", NameZh = "雷", NameEn = "Thunder", Symbol = "雷", DescZh = "ESS-04 雷：雷闪符文的显现。", DescEn = "ESS-04 Thunder: the manifestation of 雷闪符文.", UnlockType = GeneUnlockType.CombatKills, UnlockParam = 14f, UnlockHintZh = "在战斗击破条件下显现", UnlockHintEn = "Manifests under combat kills", EffectType = GeneEffectType.SpecialAbility, EffectValue = 4f, Profile = 0, Period = 4, Group = 0, UseAutoStats = false },
			new ElementInfo { Id = "gene_ess_frost", NameZh = "冰", NameEn = "Frost", Symbol = "冰", DescZh = "ESS-05 冰：冰晶棱镜的显现。", DescEn = "ESS-05 Frost: the manifestation of 冰晶棱镜.", UnlockType = GeneUnlockType.ContinuousCultivation, UnlockParam = 16f, UnlockHintZh = "在持续修炼条件下显现", UnlockHintEn = "Manifests under continuous cultivation", EffectType = GeneEffectType.SpecialAbility, EffectValue = 4f, Profile = 0, Period = 5, Group = 0, UseAutoStats = false },
			new ElementInfo { Id = "gene_ess_earth", NameZh = "土", NameEn = "Earth", Symbol = "土", DescZh = "ESS-06 土：山岩符文的显现。", DescEn = "ESS-06 Earth: the manifestation of 山岩符文.", UnlockType = GeneUnlockType.LowCorruption, UnlockParam = 18f, UnlockHintZh = "在低失控条件下显现", UnlockHintEn = "Manifests under low turbulence", EffectType = GeneEffectType.SpecialAbility, EffectValue = 4f, Profile = 0, Period = 6, Group = 0, UseAutoStats = false },
			new ElementInfo { Id = "gene_ess_wood", NameZh = "木", NameEn = "Wood", Symbol = "木", DescZh = "ESS-07 木：藤蔓螺旋的显现。", DescEn = "ESS-07 Wood: the manifestation of 藤蔓螺旋.", UnlockType = GeneUnlockType.AgeRequirement, UnlockParam = 20f, UnlockHintZh = "在岁月淬炼条件下显现", UnlockHintEn = "Manifests under age requirement", EffectType = GeneEffectType.SpecialAbility, EffectValue = 4f, Profile = 0, Period = 7, Group = 0, UseAutoStats = false },
			new ElementInfo { Id = "gene_ess_light", NameZh = "光", NameEn = "Light", Symbol = "光", DescZh = "ESS-08 光：圣光十字的显现。", DescEn = "ESS-08 Light: the manifestation of 圣光十字.", UnlockType = GeneUnlockType.DeepEnlightenment, UnlockParam = 22f, UnlockHintZh = "在深度觉醒条件下显现", UnlockHintEn = "Manifests under deep enlightenment", EffectType = GeneEffectType.SpecialAbility, EffectValue = 4f, Profile = 0, Period = 8, Group = 0, UseAutoStats = false },
			new ElementInfo { Id = "gene_ess_shadow", NameZh = "暗", NameEn = "Shadow", Symbol = "暗", DescZh = "ESS-09 暗：暗影漩涡的显现。", DescEn = "ESS-09 Shadow: the manifestation of 暗影漩涡.", UnlockType = GeneUnlockType.Ritual, UnlockParam = 24f, UnlockHintZh = "在至高仪式条件下显现", UnlockHintEn = "Manifests under supreme ritual", EffectType = GeneEffectType.SpecialAbility, EffectValue = 4f, Profile = 0, Period = 9, Group = 0, UseAutoStats = false },
			new ElementInfo { Id = "gene_ess_metal", NameZh = "金", NameEn = "Metal", Symbol = "金", DescZh = "ESS-10 金：金属刃轮的显现。", DescEn = "ESS-10 Metal: the manifestation of 金属刃轮.", UnlockType = GeneUnlockType.DomainMaintain, UnlockParam = 26f, UnlockHintZh = "在领域维持条件下显现", UnlockHintEn = "Manifests under domain maintenance", EffectType = GeneEffectType.SpecialAbility, EffectValue = 4f, Profile = 0, Period = 10, Group = 0, UseAutoStats = false },
			new ElementInfo { Id = "gene_ess_nature", NameZh = "自然", NameEn = "Nature", Symbol = "自然", DescZh = "ESS-11 自然：生命之树环的显现。", DescEn = "ESS-11 Nature: the manifestation of 生命之树环.", UnlockType = GeneUnlockType.CombatDefense, UnlockParam = 28f, UnlockHintZh = "在战斗坚守条件下显现", UnlockHintEn = "Manifests under combat defense", EffectType = GeneEffectType.SpecialAbility, EffectValue = 4f, Profile = 0, Period = 11, Group = 0, UseAutoStats = false },
			new ElementInfo { Id = "gene_ess_psychic", NameZh = "精神", NameEn = "Psychic", Symbol = "精神", DescZh = "ESS-12 精神：第三只眼的显现。", DescEn = "ESS-12 Psychic: the manifestation of 第三只眼.", UnlockType = GeneUnlockType.AbilityUses, UnlockParam = 30f, UnlockHintZh = "在超能施放条件下显现", UnlockHintEn = "Manifests under ability usage", EffectType = GeneEffectType.SpecialAbility, EffectValue = 4f, Profile = 0, Period = 12, Group = 0, UseAutoStats = false },
			new ElementInfo { Id = "gene_ess_spacetime", NameZh = "时空", NameEn = "Spacetime", Symbol = "时空", DescZh = "ESS-13 时空：扭曲时钟的显现。", DescEn = "ESS-13 Spacetime: the manifestation of 扭曲时钟.", UnlockType = GeneUnlockType.EnergyThreshold, UnlockParam = 32f, UnlockHintZh = "在能量阈值条件下显现", UnlockHintEn = "Manifests under energy threshold", EffectType = GeneEffectType.SpecialAbility, EffectValue = 4f, Profile = 0, Period = 13, Group = 0, UseAutoStats = false },
			new ElementInfo { Id = "gene_ess_life", NameZh = "生命", NameEn = "Life", Symbol = "生命", DescZh = "ESS-14 生命：叶脉心脏的显现。", DescEn = "ESS-14 Life: the manifestation of 叶脉心脏.", UnlockType = GeneUnlockType.ContinuousCultivation, UnlockParam = 34f, UnlockHintZh = "在持续修炼条件下显现", UnlockHintEn = "Manifests under continuous cultivation", EffectType = GeneEffectType.SpecialAbility, EffectValue = 4f, Profile = 0, Period = 14, Group = 0, UseAutoStats = false },
			new ElementInfo { Id = "gene_ess_death", NameZh = "死亡", NameEn = "Death", Symbol = "死亡", DescZh = "ESS-15 死亡：骸骨印记的显现。", DescEn = "ESS-15 Death: the manifestation of 骸骨印记.", UnlockType = GeneUnlockType.Ritual, UnlockParam = 36f, UnlockHintZh = "在至高仪式条件下显现", UnlockHintEn = "Manifests under supreme ritual", EffectType = GeneEffectType.SpecialAbility, EffectValue = 4f, Profile = 0, Period = 15, Group = 0, UseAutoStats = false },
			new ElementInfo { Id = "gene_ess_celestial", NameZh = "星辰", NameEn = "Celestial", Symbol = "星辰", DescZh = "ESS-16 星辰：星辰罗盘的显现。", DescEn = "ESS-16 Celestial: the manifestation of 星辰罗盘.", UnlockType = GeneUnlockType.DeepEnlightenment, UnlockParam = 38f, UnlockHintZh = "在深度觉醒条件下显现", UnlockHintEn = "Manifests under deep enlightenment", EffectType = GeneEffectType.SpecialAbility, EffectValue = 4f, Profile = 0, Period = 16, Group = 0, UseAutoStats = false },
			new ElementInfo { Id = "gene_ess_blood", NameZh = "血族", NameEn = "Blood", Symbol = "血族", DescZh = "ESS-17 血族：血月之印的显现。", DescEn = "ESS-17 Blood: the manifestation of 血月之印.", UnlockType = GeneUnlockType.CombatKills, UnlockParam = 40f, UnlockHintZh = "在战斗击破条件下显现", UnlockHintEn = "Manifests under combat kills", EffectType = GeneEffectType.SpecialAbility, EffectValue = 4f, Profile = 0, Period = 17, Group = 0, UseAutoStats = false },
			new ElementInfo { Id = "gene_ess_myth", NameZh = "神话", NameEn = "Myth", Symbol = "神话", DescZh = "ESS-18 神话：神谕符文环的显现。", DescEn = "ESS-18 Myth: the manifestation of 神谕符文环.", UnlockType = GeneUnlockType.Ritual, UnlockParam = 42f, UnlockHintZh = "在至高仪式条件下显现", UnlockHintEn = "Manifests under supreme ritual", EffectType = GeneEffectType.SpecialAbility, EffectValue = 4f, Profile = 0, Period = 18, Group = 0, UseAutoStats = false },
			new ElementInfo { Id = "gene_ess_beast", NameZh = "兽化", NameEn = "Beast", Symbol = "兽化", DescZh = "ESS-19 兽化：兽爪图腾的显现。", DescEn = "ESS-19 Beast: the manifestation of 兽爪图腾.", UnlockType = GeneUnlockType.CombatDefense, UnlockParam = 44f, UnlockHintZh = "在战斗坚守条件下显现", UnlockHintEn = "Manifests under combat defense", EffectType = GeneEffectType.SpecialAbility, EffectValue = 4f, Profile = 0, Period = 19, Group = 0, UseAutoStats = false },
			new ElementInfo { Id = "gene_ess_fate", NameZh = "命运", NameEn = "Fate", Symbol = "命运", DescZh = "ESS-20 命运：命运之线球的显现。", DescEn = "ESS-20 Fate: the manifestation of 命运之线球.", UnlockType = GeneUnlockType.DomainMaintain, UnlockParam = 46f, UnlockHintZh = "在领域维持条件下显现", UnlockHintEn = "Manifests under domain maintenance", EffectType = GeneEffectType.SpecialAbility, EffectValue = 4f, Profile = 0, Period = 20, Group = 0, UseAutoStats = false },
			new ElementInfo { Id = "gene_ess_summon", NameZh = "召唤", NameEn = "Summon", Symbol = "召唤", DescZh = "ESS-21 召唤：召唤法阵的显现。", DescEn = "ESS-21 Summon: the manifestation of 召唤法阵.", UnlockType = GeneUnlockType.AbilityUses, UnlockParam = 48f, UnlockHintZh = "在超能施放条件下显现", UnlockHintEn = "Manifests under ability usage", EffectType = GeneEffectType.SpecialAbility, EffectValue = 4f, Profile = 0, Period = 21, Group = 0, UseAutoStats = false },
			new ElementInfo { Id = "gene_ess_fortify", NameZh = "强化", NameEn = "Fortify", Symbol = "强化", DescZh = "ESS-22 强化：装甲符文的显现。", DescEn = "ESS-22 Fortify: the manifestation of 装甲符文.", UnlockType = GeneUnlockType.LowCorruption, UnlockParam = 50f, UnlockHintZh = "在低失控条件下显现", UnlockHintEn = "Manifests under low turbulence", EffectType = GeneEffectType.SpecialAbility, EffectValue = 4f, Profile = 0, Period = 22, Group = 0, UseAutoStats = false },
			// ===== 本质组顶点：超能基因 α（不可主动获得） =====
			new ElementInfo { Id = SuperSourceGeneId, NameZh = "超能基因", NameEn = "Superpower Gene", Symbol = "超能基因", DescZh = "SRC-α 超能基因：本源 α的显现。", DescEn = "SRC-α Superpower Gene: the manifestation of 本源 α.", UnlockType = GeneUnlockType.SourceUnknown, UnlockParam = 60f, UnlockHintZh = "觉醒定相时显现（本源条件）", UnlockHintEn = "Manifests on awakening (source condition)", EffectType = GeneEffectType.SpecialAbility, EffectValue = 0f, Profile = 0, Period = 23, Group = 0, UseAutoStats = false },

			// ===== 机制基因（12）：决定超能「怎么作用」 =====
			// 6 档强度（显形→顶点，对应既有 ExpressionLevel 0..5）留给 P3 表达层：
			//   击 = 6/8/10/12/14/16；其余 11 个机制 = 5/6.5/8/9.5/11/12.5（此处 EffectValue 存第 1 档基准值）
			new ElementInfo { Id = "gene_mech_strike", NameZh = "击", NameEn = "Strike", Symbol = "击", DescZh = "MCH-01 击：交叉疾刃的显现。", DescEn = "MCH-01 Strike: the manifestation of 交叉疾刃.", UnlockType = GeneUnlockType.CombatKills, UnlockParam = 6f, UnlockHintZh = "在战斗击破条件下显现", UnlockHintEn = "Manifests under combat kills", EffectType = GeneEffectType.AttackBonus, EffectValue = 6f, Profile = 0, Period = 1, Group = 1, UseAutoStats = false, EffectValues = new float[] { 6f, 8f, 10f, 12f, 14f, 16f } },
			new ElementInfo { Id = "gene_mech_chain", NameZh = "溅", NameEn = "Splash", Symbol = "溅", DescZh = "MCH-02 溅：扩散波纹的显现。", DescEn = "MCH-02 Splash: the manifestation of 扩散波纹.", UnlockType = GeneUnlockType.CombatDefense, UnlockParam = 8f, UnlockHintZh = "在战斗坚守条件下显现", UnlockHintEn = "Manifests under combat defense", EffectType = GeneEffectType.AttackBonus, EffectValue = 5f, Profile = 0, Period = 2, Group = 1, UseAutoStats = false, EffectValues = new float[] { 5f, 6.5f, 8f, 9.5f, 11f, 12.5f } },
			new ElementInfo { Id = "gene_mech_burn", NameZh = "灼", NameEn = "Burn", Symbol = "灼", DescZh = "MCH-03 灼：燃烧符文的显现。", DescEn = "MCH-03 Burn: the manifestation of 燃烧符文.", UnlockType = GeneUnlockType.LowCorruption, UnlockParam = 10f, UnlockHintZh = "在低失控条件下显现", UnlockHintEn = "Manifests under low turbulence", EffectType = GeneEffectType.AttackBonus, EffectValue = 5f, Profile = 0, Period = 3, Group = 1, UseAutoStats = false, EffectValues = new float[] { 5f, 6.5f, 8f, 9.5f, 11f, 12.5f } },
			new ElementInfo { Id = "gene_mech_erode", NameZh = "蚀", NameEn = "Erode", Symbol = "蚀", DescZh = "MCH-04 蚀：腐蚀之爪的显现。", DescEn = "MCH-04 Erode: the manifestation of 腐蚀之爪.", UnlockType = GeneUnlockType.ContinuousCultivation, UnlockParam = 12f, UnlockHintZh = "在持续修炼条件下显现", UnlockHintEn = "Manifests under continuous cultivation", EffectType = GeneEffectType.DamageReduction, EffectValue = 5f, Profile = 0, Period = 4, Group = 1, UseAutoStats = false, EffectValues = new float[] { 5f, 6.5f, 8f, 9.5f, 11f, 12.5f } },
			new ElementInfo { Id = "gene_mech_control", NameZh = "控", NameEn = "Control", Symbol = "控", DescZh = "MCH-05 控：锁链符文的显现。", DescEn = "MCH-05 Control: the manifestation of 锁链符文.", UnlockType = GeneUnlockType.AgeRequirement, UnlockParam = 14f, UnlockHintZh = "在岁月淬炼条件下显现", UnlockHintEn = "Manifests under age requirement", EffectType = GeneEffectType.SpecialAbility, EffectValue = 5f, Profile = 0, Period = 5, Group = 1, UseAutoStats = false, EffectValues = new float[] { 5f, 6.5f, 8f, 9.5f, 11f, 12.5f } },
			new ElementInfo { Id = "gene_mech_guard", NameZh = "御", NameEn = "Guard", Symbol = "御", DescZh = "MCH-06 御：重盾甲片的显现。", DescEn = "MCH-06 Guard: the manifestation of 重盾甲片.", UnlockType = GeneUnlockType.CombatDefense, UnlockParam = 16f, UnlockHintZh = "在战斗坚守条件下显现", UnlockHintEn = "Manifests under combat defense", EffectType = GeneEffectType.DefenseBonus, EffectValue = 5f, Profile = 0, Period = 6, Group = 1, UseAutoStats = false, EffectValues = new float[] { 5f, 6.5f, 8f, 9.5f, 11f, 12.5f } },
			new ElementInfo { Id = "gene_mech_evade", NameZh = "避", NameEn = "Evade", Symbol = "避", DescZh = "MCH-07 避：残影遁形的显现。", DescEn = "MCH-07 Evade: the manifestation of 残影遁形.", UnlockType = GeneUnlockType.AbilityUses, UnlockParam = 18f, UnlockHintZh = "在超能施放条件下显现", UnlockHintEn = "Manifests under ability usage", EffectType = GeneEffectType.SpeedBonus, EffectValue = 5f, Profile = 0, Period = 7, Group = 1, UseAutoStats = false, EffectValues = new float[] { 5f, 6.5f, 8f, 9.5f, 11f, 12.5f } },
			new ElementInfo { Id = "gene_mech_heal", NameZh = "愈", NameEn = "Heal", Symbol = "愈", DescZh = "MCH-08 愈：治愈光核的显现。", DescEn = "MCH-08 Heal: the manifestation of 治愈光核.", UnlockType = GeneUnlockType.EnergyThreshold, UnlockParam = 20f, UnlockHintZh = "在能量阈值条件下显现", UnlockHintEn = "Manifests under energy threshold", EffectType = GeneEffectType.HealthBonus, EffectValue = 5f, Profile = 0, Period = 8, Group = 1, UseAutoStats = false, EffectValues = new float[] { 5f, 6.5f, 8f, 9.5f, 11f, 12.5f } },
			new ElementInfo { Id = "gene_mech_reflect", NameZh = "反", NameEn = "Reflect", Symbol = "反", DescZh = "MCH-09 反：镜面反弹的显现。", DescEn = "MCH-09 Reflect: the manifestation of 镜面反弹.", UnlockType = GeneUnlockType.Ritual, UnlockParam = 22f, UnlockHintZh = "在至高仪式条件下显现", UnlockHintEn = "Manifests under supreme ritual", EffectType = GeneEffectType.DamageReduction, EffectValue = 5f, Profile = 0, Period = 9, Group = 1, UseAutoStats = false, EffectValues = new float[] { 5f, 6.5f, 8f, 9.5f, 11f, 12.5f } },
			new ElementInfo { Id = "gene_mech_drain", NameZh = "摄", NameEn = "Drain", Symbol = "摄", DescZh = "MCH-10 摄：汲取漩涡的显现。", DescEn = "MCH-10 Drain: the manifestation of 汲取漩涡.", UnlockType = GeneUnlockType.CombatKills, UnlockParam = 24f, UnlockHintZh = "在战斗击破条件下显现", UnlockHintEn = "Manifests under combat kills", EffectType = GeneEffectType.Lifesteal, EffectValue = 5f, Profile = 0, Period = 10, Group = 1, UseAutoStats = false, EffectValues = new float[] { 5f, 6.5f, 8f, 9.5f, 11f, 12.5f } },
			new ElementInfo { Id = "gene_mech_summon", NameZh = "召", NameEn = "Summon", Symbol = "召", DescZh = "MCH-11 召：召唤之环的显现。", DescEn = "MCH-11 Summon: the manifestation of 召唤之环.", UnlockType = GeneUnlockType.DeepEnlightenment, UnlockParam = 26f, UnlockHintZh = "在深度觉醒条件下显现", UnlockHintEn = "Manifests under deep enlightenment", EffectType = GeneEffectType.SpecialAbility, EffectValue = 5f, Profile = 0, Period = 11, Group = 1, UseAutoStats = false, EffectValues = new float[] { 5f, 6.5f, 8f, 9.5f, 11f, 12.5f } },
			new ElementInfo { Id = "gene_mech_domain", NameZh = "域", NameEn = "Domain", Symbol = "域", DescZh = "MCH-12 域：领域光圈的显现。", DescEn = "MCH-12 Domain: the manifestation of 领域光圈.", UnlockType = GeneUnlockType.DomainMaintain, UnlockParam = 28f, UnlockHintZh = "在领域维持条件下显现", UnlockHintEn = "Manifests under domain maintenance", EffectType = GeneEffectType.SpecialAbility, EffectValue = 5f, Profile = 0, Period = 12, Group = 1, UseAutoStats = false, EffectValues = new float[] { 5f, 6.5f, 8f, 9.5f, 11f, 12.5f } },
		};

		/// <summary>全部基因（数组顺序 = 本质 1..23 → 机制 1..12）</summary>
		public static IReadOnlyList<ElementInfo> AllElements => _elements;

		/// <summary>基因总数（35）</summary>
		public static int Count => _elements.Length;

		/// <summary>基因序数：本质 1..24，机制 25..36（本质末位 24 = 神创封印位）</summary>
		public static int GetNumber(ElementInfo elem)
		{
			if (elem == null) return 0;
			return elem.Group == EssenceGroup ? elem.Period : EssenceLociCount + elem.Period;
		}

		/// <summary>按 id 取基因：先查 35 原素基因，再回退旧表（v0.25.x 旧档 id 不报空）</summary>
		public static ElementInfo GetById(string id)
		{
			if (string.IsNullOrEmpty(id)) return null;
			for (int i = 0; i < _elements.Length; i++)
			{
				if (_elements[i].Id == id) return _elements[i];
			}
			return null;   // v0.26.0：不做旧兼容（旧 gene_* 作废）
		}

		/// <summary>按（分组, 位点序）取基因（仅新表；旧表为 8×7 布局不再参与）</summary>
		public static ElementInfo GetByGroupPeriod(int group, int period)
		{
			for (int i = 0; i < _elements.Length; i++)
			{
				if (_elements[i].Group == group && _elements[i].Period == period) return _elements[i];
			}
			return null;
		}

		/// <summary>v0.26.2（P3）：按表达层级取基因效果值。机制基因有 6 档曲线（0..5=显形→顶点），直接取该档；其余返回基础 EffectValue。</summary>
		public static float GetEffectValueAt(ElementInfo pGene, int pExprLevel)
		{
			if (pGene == null) return 0f;
			if (pGene.EffectValues != null && pGene.EffectValues.Length > 0)
			{
				int lv = pExprLevel;
				if (lv < 0) lv = 0;
				if (lv >= pGene.EffectValues.Length) lv = pGene.EffectValues.Length - 1;
				return pGene.EffectValues[lv];
			}
			return pGene.EffectValue;
		}

		/// <summary>是否有 6 档曲线（机制基因）</summary>
		public static bool HasTierCurve(ElementInfo pGene)
		{
			return pGene != null && pGene.EffectValues != null && pGene.EffectValues.Length > 0;
		}
		/// <summary>神创基因 id（v0.26.0：不做旧兼容，仅保留常量供下游解锁判定引用）</summary>
		public const string DivineGeneId = "gene_divine";
		/// <summary>超能基因 id（原"超能本源"，SRC-α 本源；v0.26.17 起觉醒定相自动解锁）</summary>
		public const string SuperSourceGeneId = "gene_super_source";
	}
}
