using System;
using System.Collections.Generic;
using Code.Data;
using Code.Realm.Genome;

namespace Code.Realm
{
	/// <summary>
	/// 基因效果聚合：基因效果一律按 ElementDef.EffectValue 固定基础值 100% 结算（Ⅰ~Ⅵ 阶数值阶差照旧），
	/// 按位点满协同（GenomeBasePairing）对单基因贡献 ×2，超能基因不翻倍。
	/// </summary>
	public static class GeneEffectAggregator
	{
		public static float GetSkillDamageBonus(Actor actor)
		{
			if (actor == null || !CultivationData.IsAscended(actor)) return 0f;

			try
			{
				var unlockedGenes = GenomeEffects.GetEffectiveGeneIds(actor);
				if (unlockedGenes == null || unlockedGenes.Count == 0) return 0f;

				float totalBonus = 0f;
				const float perGeneBonus = 0.01f;
				foreach (var geneId in unlockedGenes)
				{
					if (ElementDef.GetById(geneId) == null) continue;
					totalBonus += perGeneBonus * GenomeEffects.GetSynergyMultiplier(actor, geneId);
				}

				return Math.Min(0.5f, totalBonus);
			}
			catch (System.Exception __safeEx) { Code.Core.Safe.Report("GeneEffect", __safeEx); return 0f; }
		}

		public static float GetSkillHealBonus(Actor actor)
		{
			if (actor == null || !CultivationData.IsAscended(actor)) return 0f;

			try
			{
				var unlockedGenes = GenomeEffects.GetEffectiveGeneIds(actor);
				if (unlockedGenes == null || unlockedGenes.Count == 0) return 0f;

				float totalBonus = 0f;
				const float perGeneBonus = 0.01f;
				foreach (var geneId in unlockedGenes)
				{
					var gene = ElementDef.GetById(geneId);
					if (gene == null) continue;
					totalBonus += perGeneBonus * GenomeEffects.GetSynergyMultiplier(actor, geneId);
				}

				return Math.Min(0.5f, totalBonus);
			}
			catch (System.Exception __safeEx) { Code.Core.Safe.Report("GeneEffect", __safeEx); return 0f; }
		}

		/// <summary>按基因固定基础值 EffectValue 求和（满协同基因 ×2），封顶 cap。</summary>
		public static float GetIndividualEffectSum(Actor actor, GeneEffectType type, float cap = 0.5f)
		{
			if (actor == null || !CultivationData.IsAscended(actor)) return 0f;
			try
			{
				var unlockedGenes = GenomeEffects.GetEffectiveGeneIds(actor);
				if (unlockedGenes == null || unlockedGenes.Count == 0) return 0f;

				float total = 0f;
				foreach (var geneId in unlockedGenes)
				{
					var info = ElementDef.GetById(geneId);
					if (info == null || info.EffectType != type) continue;
					total += info.EffectValue * GenomeEffects.GetSynergyMultiplier(actor, geneId);
				}
				return Math.Min(cap, total);
			}
			catch (System.Exception __safeEx) { Code.Core.Safe.Report("GeneEffect", __safeEx); return 0f; }
		}

		public static int CountGenesOfType(Actor actor, GeneEffectType type)
		{
			if (actor == null || !CultivationData.IsAscended(actor)) return 0;
			try
			{
				var unlockedGenes = GenomeEffects.GetEffectiveGeneIds(actor);
				if (unlockedGenes == null || unlockedGenes.Count == 0) return 0;

				int count = 0;
				foreach (var geneId in unlockedGenes)
				{
					var info = ElementDef.GetById(geneId);
					if (info == null || info.EffectType != type) continue;
					count++;
				}
				return count;
			}
			catch (System.Exception __safeEx) { Code.Core.Safe.Report("GeneEffect", __safeEx); return 0; }
		}
	}
}
