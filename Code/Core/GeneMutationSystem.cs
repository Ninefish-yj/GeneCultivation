using System;
using Code;
using System.Collections.Generic;
using UnityEngine;
using Code.Realm;
using Code.Data;
using Code.Realm.Genome;

namespace Code.Core
{
	public static class GeneMutationSystem
	{
		public const float VanillaGeneChance = 0.25f;

		public static void MutateOnBreakthrough(Actor actor, int newTier)
		{
			if (actor == null || !actor.isAlive()) return;
			if (!CultivationData.IsAscended(actor)) return;

			float mutationChance = Mathf.Clamp(0.3f + newTier * 0.05f, 0.3f, 0.8f);

			float geUnlockBonus = GeneEnergyCalculator.GetElementUnlockBonus(actor);
			float eraUnlockBonus = GeneEnergyCalculator.GetEraElementUnlockBonus();
			mutationChance = Mathf.Clamp(mutationChance * (1f + geUnlockBonus + eraUnlockBonus), 0.3f, 0.95f);

			if (UnityEngine.Random.value > mutationChance)
			{
				DSDebug.Verbose($"[基因突变] {actor.getName()} 突破到{newTier}阶时未发生基因突变（概率{mutationChance:F0}%）");
				return;
			}

			float energyCost = 10f + newTier * 5f;
			float currentEnergy = CultivationData.GetEnergy(actor);
			CultivationData.SetEnergy(actor, Mathf.Max(0f, currentEnergy - energyCost));

			int mutationCount = UnityEngine.Random.Range(1, Mathf.Min(3, newTier / 2 + 1));
			List<string> mutatedGenes = new List<string>();

			for (int i = 0; i < mutationCount; i++)
			{
				if (UnityEngine.Random.value < 0.5f)
				{
					string geneId = SelectRandomNewGene(actor, newTier);
					if (geneId != null && !mutatedGenes.Contains(geneId))
					{
						if (CultivationData.UnlockElement(actor, geneId))
						{
							mutatedGenes.Add(geneId);
							var gene = ElementDef.GetById(geneId);
							DSDebug.Verbose($"[基因突变] {actor.getName()} 突破突变激活新基因: {gene?.NameZh}({geneId})");
						}
					}
				}
				else
				{
					string geneId = SelectRandomGeneForUpgrade(actor);
					if (geneId != null && !mutatedGenes.Contains(geneId))
					{
						if (TryUpgradeGeneGrade(actor, geneId))
						{
							mutatedGenes.Add(geneId);
							var gene = ElementDef.GetById(geneId);
							DSDebug.Verbose($"[基因突变] {actor.getName()} 突破突变提升基因等阶: {gene?.NameZh}({geneId})");
						}
					}
				}
			}

			if (mutatedGenes.Count > 0)
			{
				DSDebug.Verbose($"[基因突变] {actor.getName()} 突破到{newTier}阶时发生基因突变，影响{mutatedGenes.Count}个基因，消耗能量{energyCost:F0}");
				Code.Core.Safe.Run("GeneMutation", () => { GeneLinkageSystem.CheckAllLinkages(actor); });
			}
		}

		public static void AnnualMutationCheck(Actor actor)
		{
			if (actor == null || !actor.isAlive()) return;
			if (!CultivationData.IsAscended(actor)) return;

			float baseChance = 0.02f;

			int tier = CultivationData.GetRealmTier(actor);
			baseChance += tier * 0.005f;

			float energy = CultivationData.GetEnergy(actor);
			if (energy > 50f) baseChance += 0.01f;
			if (energy > 100f) baseChance += 0.01f;

			float turbulence = CultivationData.GetTurbulence(actor);
			if (turbulence > 50f) baseChance += 0.02f;

			baseChance = Mathf.Clamp(baseChance, 0.01f, 0.1f);

			float geUnlockBonus = GeneEnergyCalculator.GetElementUnlockBonus(actor);
			float eraUnlockBonus = GeneEnergyCalculator.GetEraElementUnlockBonus();
			baseChance = Mathf.Clamp(baseChance * (1f + geUnlockBonus + eraUnlockBonus), 0.01f, 0.2f);

			if (UnityEngine.Random.value > baseChance) return;

			float lifespanCost = UnityEngine.Random.Range(1f, 5f);
			try
			{
				var actorData = Code.Data.ActorDataAccessor.GetData(actor);
				if (actorData != null)
				{
					var lifespanField = actorData.GetType().GetField("lifespan", System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
					if (lifespanField != null)
					{
						float currentLifespan = (float)lifespanField.GetValue(actorData);
						lifespanField.SetValue(actorData, Mathf.Max(1f, currentLifespan - lifespanCost));
					}
				}
			}
			catch (System.Exception dsEx) { Code.Core.Safe.Report("GeneMutation", dsEx); }

			if (UnityEngine.Random.value < 0.5f)
			{
				string geneId = SelectRandomNewGene(actor, tier);
				if (geneId != null)
				{
					if (CultivationData.UnlockElement(actor, geneId))
					{
						var gene = ElementDef.GetById(geneId);
						DSDebug.Verbose($"[基因突变] {actor.getName()} 年度突变激活新基因: {gene?.NameZh}({geneId})，消耗寿命{lifespanCost:F1}年");
						Code.Core.Safe.Run("GeneMutation", () => { GeneLinkageSystem.CheckAllLinkages(actor); });
					}
				}
			}
			else
			{
				string geneId = SelectRandomGeneForUpgrade(actor);
				if (geneId != null)
				{
					if (TryUpgradeGeneGrade(actor, geneId))
					{
						var gene = ElementDef.GetById(geneId);
						DSDebug.Verbose($"[基因突变] {actor.getName()} 年度突变提升基因等阶: {gene?.NameZh}({geneId})，消耗寿命{lifespanCost:F1}年");
						Code.Core.Safe.Run("GeneMutation", () => { GeneLinkageSystem.CheckAllLinkages(actor); });
					}
				}
			}
		}

		public static void CombatMutationCheck(Actor actor)
		{
			if (actor == null || !actor.isAlive()) return;
			if (!CultivationData.IsAscended(actor)) return;

			float mutationChance = 0.01f;

			float healthRatio = actor.getHealth() / actor.getMaxHealth();
			if (healthRatio < 0.3f) mutationChance += 0.02f;
			else if (healthRatio < 0.5f) mutationChance += 0.01f;

			int tier = CultivationData.GetRealmTier(actor);
			mutationChance += tier * 0.002f;

			mutationChance = Mathf.Clamp(mutationChance, 0.005f, 0.05f);

			float geUnlockBonus = GeneEnergyCalculator.GetElementUnlockBonus(actor);
			float eraUnlockBonus = GeneEnergyCalculator.GetEraElementUnlockBonus();
			mutationChance = Mathf.Clamp(mutationChance * (1f + geUnlockBonus + eraUnlockBonus), 0.005f, 0.1f);

			if (UnityEngine.Random.value > mutationChance) return;

			string geneId = SelectRandomGeneForUpgrade(actor);
			if (geneId != null)
			{
				if (TryUpgradeGeneGrade(actor, geneId))
				{
					var gene = ElementDef.GetById(geneId);
					DSDebug.Verbose($"[基因突变] {actor.getName()} 战斗中突变提升基因等阶: {gene?.NameZh}({geneId})");
					Code.Core.Safe.Run("GeneMutation", () => { GeneLinkageSystem.CheckAllLinkages(actor); });
				}
			}
		}

		private static string SelectRandomNewGene(Actor actor, int tier)
		{
			var unlockedElements = CultivationData.GetUnlockedElements(actor);
			var allElements = ElementDef.AllElements;
			if (allElements == null || allElements.Count == 0) return null;

			if (UnityEngine.Random.value < VanillaGeneChance)
			{
				string vanillaId = SelectRandomVanillaGene(actor, unlockedElements);
				if (!string.IsNullOrEmpty(vanillaId)) return vanillaId;
			}

			List<ElementDef.ElementInfo> availableGenes = new List<ElementDef.ElementInfo>();
			foreach (var elem in allElements)
			{
				if (elem == null) continue;
				if (unlockedElements.Contains(elem.Id)) continue;
				availableGenes.Add(elem);
			}

			if (availableGenes.Count == 0) return null;

			List<float> weights = new List<float>();
			float totalWeight = 0f;
			foreach (var gene in availableGenes)
			{
				float weight = 1f / (1f + 0.12f * Mathf.Max(0, gene.Period - 1));
				weights.Add(weight);
				totalWeight += weight;
			}

			float randomValue = UnityEngine.Random.value * totalWeight;
			float cumulativeWeight = 0f;
			for (int i = 0; i < availableGenes.Count; i++)
			{
				cumulativeWeight += weights[i];
				if (randomValue <= cumulativeWeight)
				{
					return availableGenes[i].Id;
				}
			}

			return availableGenes[availableGenes.Count - 1].Id;
		}

		private static string SelectRandomVanillaGene(Actor actor, List<string> unlocked)
		{
			try
			{
				var lib = AssetManager.gene_library;
				if (lib == null || lib.list == null) return null;

				var candidates = new List<string>();
				foreach (var gene in lib.list)
				{
					if (gene == null) continue;
					if (gene.is_empty || gene.is_bad || gene.for_generation) continue;
					if (!gene.is_stat_gene) continue;
					if (string.IsNullOrEmpty(gene.id)) continue;
					if (ElementDef.GetById(gene.id) != null) continue;
					if (unlocked != null && unlocked.Contains(gene.id)) continue;
					candidates.Add(gene.id);
				}
				if (candidates.Count == 0) return null;
				return candidates[UnityEngine.Random.Range(0, candidates.Count)];
			}
			catch (System.Exception e)
			{
				Code.Core.Safe.Report("GeneMutation", e);
				return null;
			}
		}

		/// <summary>基因等阶升阶：解锁列表与已挂载位点中的旧基因原位替换为下一阶（Ⅰ→Ⅵ）。</summary>
		private static bool TryUpgradeGeneGrade(Actor actor, string geneId)
		{
			if (actor == null || string.IsNullOrEmpty(geneId)) return false;
			string kind;
			int grade;
			if (!GeneRegulationCore.TryParseGrade(geneId, out kind, out grade)) return false;
			if (grade >= GeneRegulationCore.MaxGeneGrade) return false;
			string nextId = GeneRegulationCore.WithGrade(kind, grade + 1);
			if (ElementDef.GetById(nextId) == null) return false;
			if (!CultivationData.ReplaceUnlockedElement(actor, geneId, nextId)) return false;

			var chroms = GenomeData.GetChromosomes(actor);
			bool mountedChanged = false;
			if (chroms != null)
			{
				foreach (var chrom in chroms)
				{
					if (chrom == null || chrom.Loci == null) continue;
					for (int i = 0; i < chrom.Loci.Count; i++)
					{
						if (chrom.Loci[i].GeneId != geneId) continue;
						chrom.Loci[i] = new LocusSlot(nextId);
						mountedChanged = true;
					}
				}
				if (mountedChanged) GenomeData.SaveChromosomes(actor, chroms);
			}
			GenomeEffects.InvalidateCache(actor);
			return true;
		}

		private static string SelectRandomGeneForUpgrade(Actor actor)
		{
			var unlockedElements = CultivationData.GetUnlockedElements(actor);
			if (unlockedElements == null || unlockedElements.Count == 0) return null;

			List<string> upgradeableGenes = new List<string>();
			List<float> weights = new List<float>();
			float totalWeight = 0f;

			foreach (var geneId in unlockedElements)
			{
				string kind;
				int grade;
				if (!GeneRegulationCore.TryParseGrade(geneId, out kind, out grade)) continue;
				if (grade >= GeneRegulationCore.MaxGeneGrade) continue;
				if (ElementDef.GetById(GeneRegulationCore.WithGrade(kind, grade + 1)) == null) continue;

				float weight = Mathf.Pow(0.6f, grade - 1);
				upgradeableGenes.Add(geneId);
				weights.Add(weight);
				totalWeight += weight;
			}

			if (upgradeableGenes.Count == 0) return null;

			float randomValue = UnityEngine.Random.value * totalWeight;
			float cumulativeWeight = 0f;
			for (int i = 0; i < upgradeableGenes.Count; i++)
			{
				cumulativeWeight += weights[i];
				if (randomValue <= cumulativeWeight)
				{
					return upgradeableGenes[i];
				}
			}

			return upgradeableGenes[upgradeableGenes.Count - 1];
		}
	}
}
