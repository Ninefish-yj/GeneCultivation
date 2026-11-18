// ============================================================
// 文件: GeneComboBus.cs
// 模组: 基因修炼 (GeneCultivation)
// 职责: v0.26.0 组合总线 —— 原版标签 ↔ 35 原素基因 的唯一解析入口
//
// 用户定稿映射（49 主标签 → 19 个有象本质基因；54 副标签 → 12 机制基因）：
//   本质：决定超能「是什么」；机制：决定超能「怎么作用」；超能 = 1 本质 + 1 机制
//   星辰 / 神话 / 命运 = 体系承载，无专属主标签（不出现在本表，留给组合扩展）
//   S3：允许同一组合承载多个超能（398 条靠 Tier/家族区分），故本表是多对一映射
//
// 说明：本表只做「标签 → 基因」推导，不反向改写 398 条 PrototypeData（标签引擎照旧）。
// ============================================================

using System.Collections.Generic;
using Code.Realm.Genome;

namespace Code.Realm.Prototype
{
	/// <summary>超能组合总线：标签 ↔ 原素基因</summary>
	public static class GeneComboBus
	{
		/// <summary>主标签 → 本质基因（19 个有象本质；每标签唯一归属）</summary>
		private static readonly Dictionary<PrototypeTag, string> _essenceOfMainTag = new Dictionary<PrototypeTag, string>()
		{
			// 火 → gene_ess_fire
			{ PrototypeTag.Burn, "gene_ess_fire_2" },
			{ PrototypeTag.Plasma, "gene_ess_fire_2" },
			// 水 → gene_ess_water
			{ PrototypeTag.Water, "gene_ess_water_2" },
			// 风 → gene_ess_wind
			{ PrototypeTag.Wind, "gene_ess_wind_2" },
			{ PrototypeTag.Knockback, "gene_ess_wind_2" },
			{ PrototypeTag.Sound, "gene_ess_wind_2" },
			{ PrototypeTag.Dodge, "gene_ess_wind_2" },
			// 雷 → gene_ess_thunder
			{ PrototypeTag.Thunder, "gene_ess_thunder_2" },
			// 冰 → gene_ess_frost
			{ PrototypeTag.Frost, "gene_ess_frost_2" },
			{ PrototypeTag.Frostbite, "gene_ess_frost_2" },
			{ PrototypeTag.Slow, "gene_ess_frost_2" },
			// 土 → gene_ess_earth
			{ PrototypeTag.Earth, "gene_ess_earth_2" },
			// 木 → gene_ess_wood
			{ PrototypeTag.Entangle, "gene_ess_wood_2" },
			// 光 → gene_ess_light
			{ PrototypeTag.Light, "gene_ess_light_2" },
			{ PrototypeTag.Cleanse, "gene_ess_light_2" },
			{ PrototypeTag.Reflect, "gene_ess_light_2" },
			// 暗 → gene_ess_shadow
			{ PrototypeTag.Shadow, "gene_ess_shadow_2" },
			{ PrototypeTag.Curse, "gene_ess_shadow_2" },
			{ PrototypeTag.Invisibility, "gene_ess_shadow_2" },
			// 金 → gene_ess_metal
			{ PrototypeTag.Metal, "gene_ess_metal_2" },
			{ PrototypeTag.Magnetism, "gene_ess_metal_2" },
			{ PrototypeTag.Crit, "gene_ess_metal_2" },
			// 自然 → gene_ess_nature
			{ PrototypeTag.Poison, "gene_ess_nature_2" },
			{ PrototypeTag.Thorns, "gene_ess_nature_2" },
			// 精神 → gene_ess_psychic
			{ PrototypeTag.Telekinesis, "gene_ess_psychic_2" },
			{ PrototypeTag.Fear, "gene_ess_psychic_2" },
			{ PrototypeTag.Sleep, "gene_ess_psychic_2" },
			{ PrototypeTag.Illusion, "gene_ess_psychic_2" },
			{ PrototypeTag.Stun, "gene_ess_psychic_2" },
			// 时空 → gene_ess_spacetime
			{ PrototypeTag.TimeSlow, "gene_ess_spacetime_2" },
			{ PrototypeTag.Gravity, "gene_ess_spacetime_2" },
			{ PrototypeTag.Teleport, "gene_ess_spacetime_2" },
			{ PrototypeTag.Clone, "gene_ess_spacetime_2" },
			// 生命 → gene_ess_life
			{ PrototypeTag.Heal, "gene_ess_life_2" },
			{ PrototypeTag.HealAlly, "gene_ess_life_2" },
			{ PrototypeTag.Regeneration, "gene_ess_life_2" },
			{ PrototypeTag.Blessing, "gene_ess_life_2" },
			{ PrototypeTag.Soul, "gene_ess_life_2" },
			// 死亡 → gene_ess_death
			{ PrototypeTag.Aging, "gene_ess_death_2" },
			{ PrototypeTag.Execute, "gene_ess_death_2" },
			// 血族 → gene_ess_blood
			{ PrototypeTag.Blood, "gene_ess_blood_2" },
			{ PrototypeTag.Drain, "gene_ess_blood_2" },
			{ PrototypeTag.Lifesteal, "gene_ess_blood_2" },
			// 兽化 → gene_ess_beast
			{ PrototypeTag.Berserk, "gene_ess_beast_2" },
			// 召唤 → gene_ess_summon
			{ PrototypeTag.Summon, "gene_ess_summon_2" },
			// 强化 → gene_ess_fortify
			{ PrototypeTag.Buff, "gene_ess_fortify_2" },
			{ PrototypeTag.MultiShot, "gene_ess_fortify_2" },
			{ PrototypeTag.Shield, "gene_ess_fortify_2" },
			{ PrototypeTag.ElementResist, "gene_ess_fortify_2" },
		};

		/// <summary>副标签 → 机制基因（12 机制；每标签唯一归属）</summary>
		private static readonly Dictionary<PrototypeTag, string> _mechanismOfSubTag = new Dictionary<PrototypeTag, string>()
		{
			// 击 → gene_mech_strike
			{ PrototypeTag.Crit, "gene_mech_strike_2" },
			{ PrototypeTag.MultiShot, "gene_mech_strike_2" },
			{ PrototypeTag.Execute, "gene_mech_strike_2" },
			{ PrototypeTag.ArmorBreak, "gene_mech_strike_2" },
			{ PrototypeTag.Telekinesis, "gene_mech_strike_2" },
			{ PrototypeTag.Thunder, "gene_mech_strike_2" },
			{ PrototypeTag.Wind, "gene_mech_strike_2" },
			// 溅 → gene_mech_chain
			{ PrototypeTag.Chain, "gene_mech_chain_2" },
			// 灼 → gene_mech_burn
			{ PrototypeTag.Burn, "gene_mech_burn_2" },
			{ PrototypeTag.Plasma, "gene_mech_burn_2" },
			{ PrototypeTag.Poison, "gene_mech_burn_2" },
			{ PrototypeTag.Frost, "gene_mech_burn_2" },
			{ PrototypeTag.Curse, "gene_mech_burn_2" },
			{ PrototypeTag.Light, "gene_mech_burn_2" },
			{ PrototypeTag.Shadow, "gene_mech_burn_2" },
			// 蚀 → gene_mech_erode
			{ PrototypeTag.Weakness, "gene_mech_erode_2" },
			{ PrototypeTag.Aging, "gene_mech_erode_2" },
			// 控 → gene_mech_control
			{ PrototypeTag.Stun, "gene_mech_control_2" },
			{ PrototypeTag.Slow, "gene_mech_control_2" },
			{ PrototypeTag.Knockback, "gene_mech_control_2" },
			{ PrototypeTag.Gravity, "gene_mech_control_2" },
			{ PrototypeTag.TimeSlow, "gene_mech_control_2" },
			{ PrototypeTag.Fear, "gene_mech_control_2" },
			{ PrototypeTag.Sleep, "gene_mech_control_2" },
			{ PrototypeTag.Petrify, "gene_mech_control_2" },
			{ PrototypeTag.Frostbite, "gene_mech_control_2" },
			{ PrototypeTag.Entangle, "gene_mech_control_2" },
			// 御 → gene_mech_guard
			{ PrototypeTag.Shield, "gene_mech_guard_2" },
			{ PrototypeTag.ElementResist, "gene_mech_guard_2" },
			// 避 → gene_mech_evade
			{ PrototypeTag.Dodge, "gene_mech_evade_2" },
			{ PrototypeTag.Teleport, "gene_mech_evade_2" },
			{ PrototypeTag.Invisibility, "gene_mech_evade_2" },
			{ PrototypeTag.Illusion, "gene_mech_evade_2" },
			{ PrototypeTag.Clone, "gene_mech_evade_2" },
			// 愈 → gene_mech_heal
			{ PrototypeTag.Heal, "gene_mech_heal_2" },
			{ PrototypeTag.Regeneration, "gene_mech_heal_2" },
			{ PrototypeTag.Blessing, "gene_mech_heal_2" },
			{ PrototypeTag.HealAlly, "gene_mech_heal_2" },
			{ PrototypeTag.Cleanse, "gene_mech_heal_2" },
			{ PrototypeTag.Soul, "gene_mech_heal_2" },
			// 反 → gene_mech_reflect
			{ PrototypeTag.Reflect, "gene_mech_reflect_2" },
			{ PrototypeTag.Thorns, "gene_mech_reflect_2" },
			{ PrototypeTag.Magnetism, "gene_mech_reflect_2" },
			{ PrototypeTag.Vibration, "gene_mech_reflect_2" },
			{ PrototypeTag.Sound, "gene_mech_reflect_2" },
			// 摄 → gene_mech_drain
			{ PrototypeTag.Lifesteal, "gene_mech_drain_2" },
			{ PrototypeTag.Drain, "gene_mech_drain_2" },
			{ PrototypeTag.Blood, "gene_mech_drain_2" },
			{ PrototypeTag.ManaDrain, "gene_mech_drain_2" },
			// 召 → gene_mech_summon
			{ PrototypeTag.Summon, "gene_mech_summon_2" },
			// 域 → gene_mech_domain
			{ PrototypeTag.Domain, "gene_mech_domain_2" },
			{ PrototypeTag.Aura, "gene_mech_domain_2" },
			{ PrototypeTag.Mark, "gene_mech_domain_2" },
			{ PrototypeTag.Buff, "gene_mech_domain_2" },
			{ PrototypeTag.Berserk, "gene_mech_domain_2" },
		};

		/// <summary>本质基因 id（由 MainTag 推导；无映射返回 null）</summary>
		public static string EssenceGeneOf(PrototypeTag pMainTag)
		{
			string id;
			return _essenceOfMainTag.TryGetValue(pMainTag, out id) ? id : null;
		}

		/// <summary>机制基因 id（由 SubTag 推导；无映射返回 null）</summary>
		public static string MechanismGeneOf(PrototypeTag pSubTag)
		{
			string id;
			return _mechanismOfSubTag.TryGetValue(pSubTag, out id) ? id : null;
		}

		/// <summary>超能的本质基因 id</summary>
		public static string EssenceGeneOf(PrototypeDef pDef)
		{
			return pDef == null ? null : EssenceGeneOf(pDef.MainTag);
		}

		/// <summary>超能的机制基因 id</summary>
		public static string MechanismGeneOf(PrototypeDef pDef)
		{
			return pDef == null ? null : MechanismGeneOf(pDef.SubTag);
		}

		/// <summary>该本质基因对应哪些超能（多对一，S3）</summary>
		public static List<PrototypeDef> AbilitiesOfEssence(string pEssenceGeneId, int pLimit = 0)
		{
			var result = new List<PrototypeDef>();
			if (string.IsNullOrEmpty(pEssenceGeneId)) return result;
			var all = PrototypeRegistry.All;
			for (int i = 0; i < all.Count; i++)
			{
				if (all[i] == null) continue;
				if (EssenceGeneOf(all[i]) != pEssenceGeneId) continue;
				result.Add(all[i]);
				if (pLimit > 0 && result.Count >= pLimit) break;
			}
			return result;
		}

		/// <summary>该机制基因对应哪些超能（多对一，S3）</summary>
		public static List<PrototypeDef> AbilitiesOfMechanism(string pMechanismGeneId, int pLimit = 0)
		{
			var result = new List<PrototypeDef>();
			if (string.IsNullOrEmpty(pMechanismGeneId)) return result;
			var all = PrototypeRegistry.All;
			for (int i = 0; i < all.Count; i++)
			{
				if (all[i] == null) continue;
				if (MechanismGeneOf(all[i]) != pMechanismGeneId) continue;
				result.Add(all[i]);
				if (pLimit > 0 && result.Count >= pLimit) break;
			}
			return result;
		}

		/// <summary>组合查询：本质 × 机制（同组合可有多个超能）</summary>
		public static List<PrototypeDef> AbilitiesOfCombo(string pEssenceGeneId, string pMechanismGeneId, int pLimit = 0)
		{
			var result = new List<PrototypeDef>();
			if (string.IsNullOrEmpty(pEssenceGeneId) || string.IsNullOrEmpty(pMechanismGeneId)) return result;
			var all = PrototypeRegistry.All;
			for (int i = 0; i < all.Count; i++)
			{
				var d = all[i];
				if (d == null) continue;
				if (EssenceGeneOf(d) != pEssenceGeneId) continue;
				if (MechanismGeneOf(d) != pMechanismGeneId) continue;
				result.Add(d);
				if (pLimit > 0 && result.Count >= pLimit) break;
			}
			return result;
		}

		/// <summary>诊断：映射表规模（主/副）</summary>
		public static string Describe()
		{
			return "combo map: main=" + _essenceOfMainTag.Count + " sub=" + _mechanismOfSubTag.Count;
		}
	}
}
