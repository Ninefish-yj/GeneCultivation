
using System;
using System.Collections.Generic;
using UnityEngine;
using Code.Data;
using Code.Core;

namespace Code
{
	public static class GeneLinkageSystem
	{
		public enum LinkageEffectType
		{
			DamageBonus,
			DefenseBonus,
			HealthBonus,
			SpeedBonus,
			EnergyBonus,
			CultivationBonus,
			SkillDamageBonus,
			AllAttributeBonus,
			SpecialAbility,
		}

		public class DynamicLinkage
		{
			public string Id;
			public string NameZh;
			public string NameEn;
			public LinkageEffectType EffectType;
			public float EffectValue;
			public string DescZh;
			public string DescEn;
			public int Tier;
			public string Category;
		}

		private static readonly string[] GroupNamesZh = { "力量", "敏捷", "体质", "智力", "感知", "意志", "超能", "潜能" };
		private static readonly string[] GroupNamesEn = { "Strength", "Agility", "Constitution", "Intelligence", "Perception", "Will", "Ability", "Potential" };

		private static readonly LinkageEffectType[] GroupEffectTypes = {
			LinkageEffectType.DamageBonus,
			LinkageEffectType.SpeedBonus,
			LinkageEffectType.HealthBonus,
			LinkageEffectType.CultivationBonus,
			LinkageEffectType.SpeedBonus,
			LinkageEffectType.DefenseBonus,
			LinkageEffectType.EnergyBonus,
			LinkageEffectType.SpecialAbility,
		};

		private static readonly (int MinGenes, string SuffixZh, string SuffixEn, float Bonus, int Tier)[] ChromosomeLinkageLevels = {
			(2, "超能者", "Superpowered", 0.05f, 1),
			(4, "掌控者", "Master", 0.15f, 2),
			(6, "主宰者", "Dominator", 0.30f, 3),
			(7, "本源觉醒", "Source Awakening", 0.50f, 4),
		};

		private static readonly (int MinChromosomes, int MinGenesPerChromosome, string NameZh, string NameEn, float Bonus, int Tier)[] CrossChromosomeLinkageLevels = {
			(2, 3, "双组协同", "Dual Group Synergy", 0.10f, 2),
			(4, 3, "四象掌控者", "Four Symbols Master", 0.25f, 3),
			(8, 3, "全知全能者", "Omniscient Almighty", 0.50f, 4),
		};

		private static readonly (int MinGenes, int MinExpressionLevel, string NameZh, string NameEn, float Bonus, int Tier)[] ExpressionLinkageLevels = {
			(3, 3, "基因高表达者", "Gene High Expressor", 0.15f, 2),
			(3, 4, "基因过表达者", "Gene Over Expressor", 0.30f, 3),
			(1, 5, "基因突变者", "Gene Mutant", 0.50f, 4),
		};

		public static List<DynamicLinkage> CheckAllLinkages(Actor actor)
		{
			var result = new List<DynamicLinkage>();
			if (actor == null || !actor.isAlive()) return result;
			if (!CultivationData.IsAscended(actor)) return result;

			var unlockedGenes = CultivationData.GetUnlockedElements(actor);
			if (unlockedGenes == null || unlockedGenes.Count == 0) return result;

			result.AddRange(CheckChromosomeLinkages(actor, unlockedGenes));

			result.AddRange(CheckCrossChromosomeLinkages(actor, unlockedGenes));

			result.AddRange(CheckExpressionLinkages(actor, unlockedGenes));

			ApplyLinkageBonuses(actor, result);

			try
			{
				var comboIds = new List<string>();
				foreach (var linkage in result)
				{
					if (linkage != null && !string.IsNullOrEmpty(linkage.Id))
					{
						comboIds.Add(linkage.Id);
					}
				}
				CultivationData.SetActiveCombos(actor, comboIds);
			}
			catch (System.Exception dsEx) { Code.Core.DSDebug.Warning("[GeneCultivation] CheckAllLinkages 写组合异常: " + dsEx.Message); }

			return result;
		}

		private static void ApplyLinkageBonuses(Actor actor, List<DynamicLinkage> result)
		{
			try
			{
				if (actor == null || result == null || result.Count == 0) return;
				ActorData data = ActorDataAccessor.GetData(actor);
				if (data == null) return;
				if (data.custom_data_float == null) data.custom_data_float = new CustomDataContainer<float>();

				var agg = new Dictionary<LinkageEffectType, float>();
				foreach (var linkage in result)
				{
					float cur;
					agg.TryGetValue(linkage.EffectType, out cur);
					agg[linkage.EffectType] = cur + linkage.EffectValue;
				}

				foreach (var kv in agg)
				{
					string statKey = LinkageEffectToStatKey(kv.Key);
					if (statKey != null)
						data.custom_data_float["ds_link_" + statKey] = kv.Value;
				}
			}
			catch (System.Exception dsEx) { DSDebug.Warning("[GeneCultivation] ApplyLinkageBonuses 异常: " + dsEx.Message); }
		}

		private static string LinkageEffectToStatKey(LinkageEffectType type)
		{
			switch (type)
			{
				case LinkageEffectType.DamageBonus:   return "damage";
				case LinkageEffectType.HealthBonus:   return "health";
				case LinkageEffectType.SpeedBonus:    return "speed";
				case LinkageEffectType.DefenseBonus:  return "armor";
				case LinkageEffectType.EnergyBonus:   return "mana";
				case LinkageEffectType.CultivationBonus:  return "cultivation";
				case LinkageEffectType.SkillDamageBonus:  return "skill_damage";
				case LinkageEffectType.AllAttributeBonus: return "all";
				case LinkageEffectType.SpecialAbility:    return "special";
				default: return null;
			}
		}

		private static List<DynamicLinkage> CheckChromosomeLinkages(Actor actor, List<string> unlockedGenes)
		{
			var result = new List<DynamicLinkage>();

			var chromosomeGeneCounts = new int[8];
			foreach (var geneId in unlockedGenes)
			{
				var geneInfo = ElementDef.GetById(geneId);
				if (geneInfo != null)
				{
					chromosomeGeneCounts[geneInfo.Group]++;
				}
			}

			for (int chromosome = 0; chromosome < 8; chromosome++)
			{
				int geneCount = chromosomeGeneCounts[chromosome];
				if (geneCount < 2) continue;

				for (int i = ChromosomeLinkageLevels.Length - 1; i >= 0; i--)
				{
					var level = ChromosomeLinkageLevels[i];
					if (geneCount >= level.MinGenes)
					{
						var linkage = new DynamicLinkage
						{
							Id = $"linkage_chromosome_{chromosome}_{level.MinGenes}",
							NameZh = $"{GroupNamesZh[chromosome]}{level.SuffixZh}",
							NameEn = $"{GroupNamesEn[chromosome]} {level.SuffixEn}",
							EffectType = GroupEffectTypes[chromosome],
							EffectValue = level.Bonus,
							DescZh = $"{GroupNamesZh[chromosome]}组拥有{geneCount}个基因，{level.SuffixZh}，+{level.Bonus * 100:F0}%对应属性",
							DescEn = $"{GroupNamesEn[chromosome]} chromosome has {geneCount} genes, {level.SuffixEn}, +{level.Bonus * 100:F0}% corresponding attributes",
							Tier = level.Tier,
							Category = "同组"
						};
						result.Add(linkage);
						break;
					}
				}
			}

			return result;
		}

		private static List<DynamicLinkage> CheckCrossChromosomeLinkages(Actor actor, List<string> unlockedGenes)
		{
			var result = new List<DynamicLinkage>();

			var chromosomeGeneCounts = new int[8];
			foreach (var geneId in unlockedGenes)
			{
				var geneInfo = ElementDef.GetById(geneId);
				if (geneInfo != null)
				{
					chromosomeGeneCounts[geneInfo.Group]++;
				}
			}

			for (int i = CrossChromosomeLinkageLevels.Length - 1; i >= 0; i--)
			{
				var level = CrossChromosomeLinkageLevels[i];
				int qualifiedChromosomes = 0;
				for (int chromosome = 0; chromosome < 8; chromosome++)
				{
					if (chromosomeGeneCounts[chromosome] >= level.MinGenesPerChromosome)
					{
						qualifiedChromosomes++;
					}
				}

				if (qualifiedChromosomes >= level.MinChromosomes)
				{
					var linkage = new DynamicLinkage
					{
						Id = $"linkage_cross_{level.MinChromosomes}",
						NameZh = level.NameZh,
						NameEn = level.NameEn,
						EffectType = LinkageEffectType.AllAttributeBonus,
						EffectValue = level.Bonus,
						DescZh = $"{qualifiedChromosomes}个组各拥有{level.MinGenesPerChromosome}+基因，{level.NameZh}，+{level.Bonus * 100:F0}%全属性",
						DescEn = $"{qualifiedChromosomes} chromosomes each have {level.MinGenesPerChromosome}+ genes, {level.NameEn}, +{level.Bonus * 100:F0}% all attributes",
						Tier = level.Tier,
						Category = "跨组"
					};
					result.Add(linkage);
					break;
				}
			}

			return result;
		}

		private static List<DynamicLinkage> CheckExpressionLinkages(Actor actor, List<string> unlockedGenes)
		{
			var result = new List<DynamicLinkage>();

			var expressionLevelCounts = new int[6];
			foreach (var geneId in unlockedGenes)
			{
				int exprLevel = CultivationData.GetGeneExpressionLevel(actor, geneId);
				if (exprLevel >= 0 && exprLevel <= 5)
				{
					expressionLevelCounts[exprLevel]++;
				}
			}

			for (int i = ExpressionLinkageLevels.Length - 1; i >= 0; i--)
			{
				var level = ExpressionLinkageLevels[i];
				int qualifiedGenes = 0;
				for (int exprLevel = level.MinExpressionLevel; exprLevel <= 5; exprLevel++)
				{
					qualifiedGenes += expressionLevelCounts[exprLevel];
				}

				if (qualifiedGenes >= level.MinGenes)
				{
					var linkage = new DynamicLinkage
					{
						Id = $"linkage_expression_{level.MinExpressionLevel}",
						NameZh = level.NameZh,
						NameEn = level.NameEn,
						EffectType = LinkageEffectType.SkillDamageBonus,
						EffectValue = level.Bonus,
						DescZh = $"{qualifiedGenes}个基因达到{level.MinExpressionLevel}级表达，{level.NameZh}，+{level.Bonus * 100:F0}%技能伤害",
						DescEn = $"{qualifiedGenes} genes reach level {level.MinExpressionLevel} expression, {level.NameEn}, +{level.Bonus * 100:F0}% skill damage",
						Tier = level.Tier,
						Category = "表达层级"
					};
					result.Add(linkage);
					break;
				}
			}

			return result;
		}

		public static float GetTotalDamageBonus(Actor actor)
		{
			if (actor == null) return 0f;
			float cached = CultivationData.GetLinkageDamageCache(actor);
			if (cached >= 0f) return cached;
			RefreshLinkageCaches(actor);
			return CultivationData.GetLinkageDamageCache(actor);
		}

		public static float GetTotalDefenseBonus(Actor actor)
		{
			if (actor == null) return 0f;
			float cached = CultivationData.GetLinkageDefenseCache(actor);
			if (cached >= 0f) return cached;
			RefreshLinkageCaches(actor);
			return CultivationData.GetLinkageDefenseCache(actor);
		}

		public static void RefreshLinkageCaches(Actor actor)
		{
			if (actor == null) return;
			try
			{
				string raw = CultivationData.GetUnlockedGenesRaw(actor);
				int tier = CultivationData.GetRealmTier(actor);
				LinkageStamp old;
				if (_stamp.TryGetValue(actor, out old)
					&& ReferenceEquals(old.Raw, raw)
					&& old.Tier == tier
					&& CultivationData.GetLinkageDamageCache(actor) >= 0f)
				{
					return;
				}

				List<DynamicLinkage> linkages = CheckAllLinkages(actor);
				float dmg = 0f, def = 0f, hp = 0f, skill = 0f;
				for (int i = 0; i < linkages.Count; i++)
				{
					DynamicLinkage l = linkages[i];
					if (l.EffectType == LinkageEffectType.DamageBonus || l.EffectType == LinkageEffectType.AllAttributeBonus) dmg += l.EffectValue;
					if (l.EffectType == LinkageEffectType.DefenseBonus || l.EffectType == LinkageEffectType.AllAttributeBonus) def += l.EffectValue;
					if (l.EffectType == LinkageEffectType.HealthBonus || l.EffectType == LinkageEffectType.AllAttributeBonus) hp += l.EffectValue;
					if (l.EffectType == LinkageEffectType.SkillDamageBonus) skill += l.EffectValue;
				}

				CultivationData.SetLinkageDamageCache(actor, ApplyGeMultiplier(actor, dmg, 0));
				CultivationData.SetLinkageDefenseCache(actor, ApplyGeMultiplier(actor, def, 1));
				CultivationData.SetLinkageHealthCache(actor, ApplyGeMultiplier(actor, hp, 2));
				CultivationData.SetLinkageSkillCache(actor, ApplyGeMultiplier(actor, skill, 3));

				if (_stamp.Count >= 4096) _stamp.Clear();
				_stamp[actor] = new LinkageStamp { Raw = raw, Tier = tier };
			}
			catch (System.Exception dsEx) { Code.Core.DSDebug.Warning("[GeneCultivation] RefreshLinkageCaches 异常: " + dsEx.Message); }
		}

		private struct LinkageStamp
		{
			public string Raw;
			public int Tier;
		}

		private static readonly System.Collections.Generic.Dictionary<Actor, LinkageStamp> _stamp =
			new System.Collections.Generic.Dictionary<Actor, LinkageStamp>();

		public static void ForgetActor(Actor actor)
		{
			if (actor == null) return;
			try { _stamp.Remove(actor); } catch { }
		}

		private static float ApplyGeMultiplier(Actor actor, float total, int kind)
		{
			if (total <= 0f) return total;
			try
			{
				float geBonus;
				if (kind == 1) geBonus = Code.Core.GeneEnergyCalculator.GetArmorBonus(actor);
				else if (kind == 2) geBonus = Code.Core.GeneEnergyCalculator.GetHealthBonus(actor);
				else geBonus = Code.Core.GeneEnergyCalculator.GetDamageBonus(actor);
				return total * (1f + Mathf.Min(0.5f, geBonus / 100f));
			}
			catch { return total; }
		}

		private static float ComputeTotalBonus(Actor actor, LinkageEffectType type)
		{
			var linkages = CheckAllLinkages(actor);
			float total = 0f;
			foreach (var linkage in linkages)
			{
				if (linkage.EffectType == type ||
					linkage.EffectType == LinkageEffectType.AllAttributeBonus)
				{
					total += linkage.EffectValue;
				}
			}
			if (actor != null && total > 0f)
			{
				try {
					float geBonus = 0f;
					if (type == LinkageEffectType.DamageBonus) geBonus = Code.Core.GeneEnergyCalculator.GetDamageBonus(actor);
					else if (type == LinkageEffectType.DefenseBonus) geBonus = Code.Core.GeneEnergyCalculator.GetArmorBonus(actor);
					else geBonus = Code.Core.GeneEnergyCalculator.GetHealthBonus(actor);
					float geMultiplier = 1f + Mathf.Min(0.5f, geBonus / 100f);
					total *= geMultiplier;
				} catch (System.Exception dsEx) { Code.Core.DSDebug.Warning("[GeneCultivation] ComputeTotalBonus 异常: " + dsEx.Message); }
			}
			return total;
		}

		public static float GetTotalSkillDamageBonus(Actor actor)
		{
			if (actor == null) return 0f;
			float cached = CultivationData.GetLinkageSkillCache(actor);
			if (cached >= 0f) return cached;
			RefreshLinkageCaches(actor);
			float again = CultivationData.GetLinkageSkillCache(actor);
			return again >= 0f ? again : 0f;
		}

		public static List<string> GetLinkageHintsForGene(string geneId)
		{
			var result = new List<string>();
			var geneInfo = ElementDef.GetById(geneId);
			if (geneInfo == null) return result;

			int chromosome = geneInfo.Group;
			result.Add($"同组连锁：{GroupNamesZh[chromosome]}组拥有更多基因可触发连锁（2/4/6/7个基因）");
			result.Add($"跨组连锁：多个组各拥有3+基因可触发协同效果");
			result.Add($"表达层级连锁：多个基因达到高表达层级可触发技能伤害加成");

			return result;
		}
	}
}
