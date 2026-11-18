
using System;
using System.Collections.Generic;
using UnityEngine;
using Code.Data;
using Code.Core;

namespace Code
{
	/// <summary>
	/// 基因连锁系统（动态连锁）
	/// 不预设固定组合，根据单位拥有的基因动态计算连锁效果和名字
	/// </summary>
	public static class GeneLinkageSystem
	{
		/// <summary>
		/// 连锁效果类型
		/// </summary>
		public enum LinkageEffectType
		{
			DamageBonus,     // 伤害加成
			DefenseBonus,    // 防御加成
			HealthBonus,     // 生命加成
			SpeedBonus,      // 速度加成
			EnergyBonus,     // 能量加成
			CultivationBonus, // 修炼加成
			SkillDamageBonus, // 技能伤害加成
			AllAttributeBonus, // 全属性加成
			SpecialAbility,  // 特殊能力
		}

		/// <summary>
		/// 动态连锁结果
		/// </summary>
		public class DynamicLinkage
		{
			public string Id;              // 连锁ID
			public string NameZh;          // 中文名
			public string NameEn;          // 英文名
			public LinkageEffectType EffectType; // 效果类型
			public float EffectValue;      // 效果数值
			public string DescZh;          // 中文描述
			public string DescEn;          // 英文描述
			public int Tier;               // 连锁等级（1=初级, 2=中级, 3=高级, 4=本源）
			public string Category;        // 连锁类别（同组/跨组/表达层级）
		}

		// 基因分组名称
		private static readonly string[] GroupNamesZh = { "力量", "敏捷", "体质", "智力", "感知", "意志", "超能", "潜能" };
		private static readonly string[] GroupNamesEn = { "Strength", "Agility", "Constitution", "Intelligence", "Perception", "Will", "Ability", "Potential" };

		// 分组对应的主效果类型
		private static readonly LinkageEffectType[] GroupEffectTypes = {
			LinkageEffectType.DamageBonus,      // 力量 -> 伤害
			LinkageEffectType.SpeedBonus,       // 敏捷 -> 速度
			LinkageEffectType.HealthBonus,      // 体质 -> 生命
			LinkageEffectType.CultivationBonus, // 智力 -> 修炼
			LinkageEffectType.SpeedBonus,       // 感知 -> 速度
			LinkageEffectType.DefenseBonus,     // 意志 -> 防御
			LinkageEffectType.EnergyBonus,      // 超能 -> 能量
			LinkageEffectType.SpecialAbility,   // 潜能 -> 特殊能力
		};

		// 同组连锁等级配置
		private static readonly (int MinGenes, string SuffixZh, string SuffixEn, float Bonus, int Tier)[] ChromosomeLinkageLevels = {
			(2, "超能者", "Superpowered", 0.05f, 1),
			(4, "掌控者", "Master", 0.15f, 2),
			(6, "主宰者", "Dominator", 0.30f, 3),
			(7, "本源觉醒", "Source Awakening", 0.50f, 4),
		};

		// 跨组连锁等级配置
		private static readonly (int MinChromosomes, int MinGenesPerChromosome, string NameZh, string NameEn, float Bonus, int Tier)[] CrossChromosomeLinkageLevels = {
			(2, 3, "双组协同", "Dual Group Synergy", 0.10f, 2),
			(4, 3, "四象掌控者", "Four Symbols Master", 0.25f, 3),
			(8, 3, "全知全能者", "Omniscient Almighty", 0.50f, 4),
		};

		// 表达层级连锁等级配置
		private static readonly (int MinGenes, int MinExpressionLevel, string NameZh, string NameEn, float Bonus, int Tier)[] ExpressionLinkageLevels = {
			(3, 3, "基因高表达者", "Gene High Expressor", 0.15f, 2),
			(3, 4, "基因过表达者", "Gene Over Expressor", 0.30f, 3),
			(1, 5, "基因突变者", "Gene Mutant", 0.50f, 4),
		};

		/// <summary>
		/// 检查单位的所有动态基因连锁
		/// </summary>
		public static List<DynamicLinkage> CheckAllLinkages(Actor actor)
		{
			var result = new List<DynamicLinkage>();
			if (actor == null || !actor.isAlive()) return result;
			if (!CultivationData.IsAscended(actor)) return result;

			var unlockedGenes = CultivationData.GetUnlockedElements(actor);
			if (unlockedGenes == null || unlockedGenes.Count == 0) return result;

			// 1. 检查同组连锁
			result.AddRange(CheckChromosomeLinkages(actor, unlockedGenes));

			// 2. 检查跨组连锁
			result.AddRange(CheckCrossChromosomeLinkages(actor, unlockedGenes));

			// 3. 检查表达层级连锁
			result.AddRange(CheckExpressionLinkages(actor, unlockedGenes));

			// 连锁效果落地（v0.15.0）：把聚合后的百分比加成写入 custom_data_float["ds_link_{key}"]，
			// 由 GeneEnergyAttributeApplier 在 updateStats 后应用到 stats——
			// 此前连锁只生成描述文案（DynamicLinkage），属性从未真正生效。
			ApplyLinkageBonuses(actor, result);

			// 元素组合落地（v0.16.0）：激活的组合 = 已激活的连锁。写入 ds_combos_active（此前恒为空串，
			// 组合数据只有初始化+读取、无写入）。消费方：年度能量结算按组合数给"组合共鸣"能量恢复。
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

		/// <summary>
		/// 把连锁效果按类型聚合为百分比加成，写入 custom_data_float["ds_link_{key}"]。
		/// GeneEnergyAttributeApplier 读取并按 (1+百分比) 乘到对应属性。
		/// </summary>
		private static void ApplyLinkageBonuses(Actor actor, List<DynamicLinkage> result)
		{
			try
			{
				if (actor == null || result == null || result.Count == 0) return;
				ActorData data = ActorDataAccessor.GetData(actor);
				if (data == null) return;
				if (data.custom_data_float == null) data.custom_data_float = new CustomDataContainer<float>();

				// 按效果类型聚合百分比（同类型多连锁相加；如多条 SpeedBonus 累加）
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

		/// <summary>连锁效果类型 → 属性 key（写入 ds_link_{key}）。暂不落地的类型仍记录数值，供后续接入。</summary>
		private static string LinkageEffectToStatKey(LinkageEffectType type)
		{
			switch (type)
			{
				case LinkageEffectType.DamageBonus:   return "damage";
				case LinkageEffectType.HealthBonus:   return "health";
				case LinkageEffectType.SpeedBonus:    return "speed";
				case LinkageEffectType.DefenseBonus:  return "armor";
				case LinkageEffectType.EnergyBonus:   return "mana";
				case LinkageEffectType.CultivationBonus:  return "cultivation";   // 修炼加成：后续接入修炼结算（TODO）
				case LinkageEffectType.SkillDamageBonus:  return "skill_damage";  // 技能伤害：后续接入（TODO）
				case LinkageEffectType.AllAttributeBonus: return "all";           // 全属性：应用到全部主属性
				case LinkageEffectType.SpecialAbility:    return "special";       // 特殊能力：后续接入（TODO）
				default: return null;
			}
		}

		/// <summary>
		/// 检查同组连锁
		/// </summary>
		private static List<DynamicLinkage> CheckChromosomeLinkages(Actor actor, List<string> unlockedGenes)
		{
			var result = new List<DynamicLinkage>();

			// 按分组统计基因数量
			var chromosomeGeneCounts = new int[8];
			foreach (var geneId in unlockedGenes)
			{
				var geneInfo = ElementDef.GetById(geneId);
				if (geneInfo != null)
				{
					chromosomeGeneCounts[geneInfo.Group]++;
				}
			}

			// 检查每组的连锁等级
			for (int chromosome = 0; chromosome < 8; chromosome++)
			{
				int geneCount = chromosomeGeneCounts[chromosome];
				if (geneCount < 2) continue;

				// 找到最高的连锁等级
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
						break; // 只取最高等级
					}
				}
			}

			return result;
		}

		/// <summary>
		/// 检查跨组连锁
		/// </summary>
		private static List<DynamicLinkage> CheckCrossChromosomeLinkages(Actor actor, List<string> unlockedGenes)
		{
			var result = new List<DynamicLinkage>();

			// 按分组统计基因数量
			var chromosomeGeneCounts = new int[8];
			foreach (var geneId in unlockedGenes)
			{
				var geneInfo = ElementDef.GetById(geneId);
				if (geneInfo != null)
				{
					chromosomeGeneCounts[geneInfo.Group]++;
				}
			}

			// 检查跨组连锁等级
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
					break; // 只取最高等级
				}
			}

			return result;
		}

		/// <summary>
		/// 检查表达层级连锁
		/// </summary>
		private static List<DynamicLinkage> CheckExpressionLinkages(Actor actor, List<string> unlockedGenes)
		{
			var result = new List<DynamicLinkage>();

			// 统计各表达层级的基因数量
			var expressionLevelCounts = new int[6]; // 0-5级
			foreach (var geneId in unlockedGenes)
			{
				int exprLevel = CultivationData.GetGeneExpressionLevel(actor, geneId);
				if (exprLevel >= 0 && exprLevel <= 5)
				{
					expressionLevelCounts[exprLevel]++;
				}
			}

			// 检查表达层级连锁等级
			for (int i = ExpressionLinkageLevels.Length - 1; i >= 0; i--)
			{
				var level = ExpressionLinkageLevels[i];
				// 统计达到最低表达层级的基因数量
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
					break; // 只取最高等级
				}
			}

			return result;
		}

		/// <summary>
		/// 获取单位的总伤害加成（来自动态基因连锁）
		/// </summary>
		public static float GetTotalDamageBonus(Actor actor)
		{
			if (actor == null) return 0f;
			float cached = CultivationData.GetLinkageDamageCache(actor);
			if (cached >= 0f) return cached;
			RefreshLinkageCaches(actor);
			return CultivationData.GetLinkageDamageCache(actor);
		}

		/// <summary>
		/// 获取单位的总防御加成（来自动态基因连锁）
		/// </summary>
		public static float GetTotalDefenseBonus(Actor actor)
		{
			if (actor == null) return 0f;
			float cached = CultivationData.GetLinkageDefenseCache(actor);
			if (cached >= 0f) return cached;
			RefreshLinkageCaches(actor);
			return CultivationData.GetLinkageDefenseCache(actor);
		}

				/// <summary>
		/// 计算并缓存所有连锁加成（年度Tick时调用；战斗时直接读缓存，与GE缓存同模式）
		/// v0.47.0：① 一次 CheckAllLinkages 聚合四类效果（原来每类各算一遍 = 3~4 次全量重算 + 大量分配）
		///          ② 基因集合（存储串引用）与阶位都没变时直接跳过——解锁基因是低频事件
		/// </summary>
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
					return;   // 基因/阶位都没变，缓存仍有效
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

		/// <summary>v0.47.0：单位死亡/离开世界时丢弃脏标记（避免字典持有已销毁 Actor）</summary>
		public static void ForgetActor(Actor actor)
		{
			if (actor == null) return;
			try { _stamp.Remove(actor); } catch { }
		}

		/// <summary>GE 公式：基因能量越高连锁越强（最多 +50%）。kind: 0=伤害 1=护甲 2=生命 3=技能伤害</summary>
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

		/// <summary>计算单类连锁加成（含GE倍率）</summary>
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
			// 接入GE公式：基因能量越高，基因连锁效果越强（最多+50%）
			if (actor != null && total > 0f)
			{
				try {
					float geBonus = 0f;
					if (type == LinkageEffectType.DamageBonus) geBonus = Code.Core.GeneEnergyCalculator.GetDamageBonus(actor);
					else if (type == LinkageEffectType.DefenseBonus) geBonus = Code.Core.GeneEnergyCalculator.GetArmorBonus(actor);
					else geBonus = Code.Core.GeneEnergyCalculator.GetHealthBonus(actor);
					float geMultiplier = 1f + Mathf.Min(0.5f, geBonus / 100f); // GE100=+50%
					total *= geMultiplier;
				} catch (System.Exception dsEx) { Code.Core.DSDebug.Warning("[GeneCultivation] ComputeTotalBonus 异常: " + dsEx.Message); }
			}
			return total;
		}

		/// <summary>
		/// 获取单位的总技能伤害加成（来自动态基因连锁）
		/// v0.47.0：读年度刷新时算好的缓存；未缓存才现算一次（原来每次施法都重跑一遍全连锁）
		/// </summary>
		public static float GetTotalSkillDamageBonus(Actor actor)
		{
			if (actor == null) return 0f;
			float cached = CultivationData.GetLinkageSkillCache(actor);
			if (cached >= 0f) return cached;
			RefreshLinkageCaches(actor);
			float again = CultivationData.GetLinkageSkillCache(actor);
			return again >= 0f ? again : 0f;
		}

		/// <summary>
		/// 获取包含指定基因的所有连锁规则（用于基因图谱提示）
		/// </summary>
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
