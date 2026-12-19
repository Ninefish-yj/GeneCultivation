using System;
using System.Collections.Generic;
using UnityEngine;
using Code.Data;
using Code.Core;
using Code.Realm.Genome;

namespace Code.Realm
{
	public static class GeneExpressionSystem
	{
		public enum ExpressionLevel
		{
			Silent = 0,
			Low = 1,
			Medium = 2,
			High = 3,
			Over = 4,
			Mutant = 5
		}

		public static readonly float[] EffectMultipliers = { 0f, 0.25f, 0.5f, 1.0f, 1.5f, 2.0f };

		public static readonly string[] LevelNamesZh = { "沉默", "低表达", "中表达", "高表达", "过表达", "突变" };

		public static readonly string[] LevelNamesEn = { "Silent", "Low Expression", "Medium Expression", "High Expression", "Over Expression", "Mutant" };

		public static readonly Color[] LevelColors = {
			new Color(0.5f, 0.5f, 0.5f),
			new Color(0.6f, 0.8f, 0.6f),
			new Color(0.4f, 0.8f, 0.4f),
			new Color(0.2f, 0.8f, 0.2f),
			new Color(0.8f, 0.6f, 0.2f),
			new Color(0.9f, 0.3f, 0.3f)
		};

		public static ExpressionLevel GetExpressionLevel(Actor actor, string geneId)
		{
			if (actor == null || string.IsNullOrEmpty(geneId)) return ExpressionLevel.Silent;

			if (!CultivationData.IsElementUnlocked(actor, geneId) &&
			    !GenomeEffects.IsGeneMounted(actor, geneId)) return ExpressionLevel.Silent;

			int level = GenomeEffects.GetExpressionLevel(actor, geneId);

			return (ExpressionLevel)Mathf.Clamp(level, 0, 5);
		}

		public static void SetExpressionLevel(Actor actor, string geneId, ExpressionLevel level)
		{
			if (actor == null || string.IsNullOrEmpty(geneId)) return;

			GenomeEffects.SetExpressionLevel(actor, geneId, (int)level);
		}

		public static bool UpgradeExpressionLevel(Actor actor, string geneId)
		{
			if (actor == null || string.IsNullOrEmpty(geneId)) return false;

			ExpressionLevel currentLevel = GetExpressionLevel(actor, geneId);

			if (currentLevel >= ExpressionLevel.Mutant) return false;

			SetExpressionLevel(actor, geneId, currentLevel + 1);

			DSDebug.Verbose($"[基因表达] {actor.getName()} 基因{geneId}表达层级提升: {currentLevel} -> {currentLevel + 1}");

			return true;
		}

		public static int GetActivatedGeneCountInChromosome(Actor actor, int chromosome)
		{
			if (actor == null || chromosome < 0 || chromosome > 7) return 0;
			return GenomeEffects.GetGroupGeneCount(actor, chromosome, 0);
		}

		public static int GetGeneCountAtLevelInChromosome(Actor actor, int chromosome, ExpressionLevel minLevel)
		{
			if (actor == null || chromosome < 0 || chromosome > 7) return 0;
			return GenomeEffects.GetGroupGeneCount(actor, chromosome, (int)minLevel);
		}

		public static int GetTotalGeneCountAtLevel(Actor actor, ExpressionLevel minLevel)
		{
			if (actor == null) return 0;
			int count = 0;
			foreach (var geneId in GenomeEffects.GetEffectiveGeneIds(actor))
			{
				if (GetExpressionLevel(actor, geneId) >= minLevel) count++;
			}
			return count;
		}

		public static void CultivationExpressionUpgrade(Actor actor)
		{
			if (actor == null || !actor.isAlive()) return;
			if (!CultivationData.IsAscended(actor)) return;

			var unlockedGenes = GenomeEffects.GetEffectiveGeneIds(actor);
			if (unlockedGenes == null || unlockedGenes.Count == 0) return;

			if (UnityEngine.Random.value > 0.01f) return;

			string randomGene = unlockedGenes[UnityEngine.Random.Range(0, unlockedGenes.Count)];

			ExpressionLevel currentLevel = GetExpressionLevel(actor, randomGene);
			float upgradeChance = Mathf.Pow(0.5f, (int)currentLevel);

			if (UnityEngine.Random.value < upgradeChance)
			{
				UpgradeExpressionLevel(actor, randomGene);
			}
		}

		public static float GetSkillDamageBonus(Actor actor)
		{
			if (actor == null || !CultivationData.IsAscended(actor)) return 0f;

			try
			{
				var unlockedGenes = GenomeEffects.GetEffectiveGeneIds(actor);
				if (unlockedGenes == null || unlockedGenes.Count == 0) return 0f;

				float totalBonus = 0f;
				foreach (var geneId in unlockedGenes)
				{
					int exprLevel = GenomeEffects.GetExpressionLevel(actor, geneId);
					float[] levelBonus = { 0f, 0.01f, 0.02f, 0.04f, 0.06f, 0.10f };
					if (exprLevel >= 0 && exprLevel < levelBonus.Length)
					{
						totalBonus += levelBonus[exprLevel];
					}
				}

				return Mathf.Min(0.5f, totalBonus);
			}
			catch (System.Exception __safeEx) { Code.Core.Safe.Report("GeneExpression", __safeEx); return 0f; }
		}

		public static float GetSkillHealBonus(Actor actor)
		{
			if (actor == null || !CultivationData.IsAscended(actor)) return 0f;

			try
			{
				var unlockedGenes = GenomeEffects.GetEffectiveGeneIds(actor);
				if (unlockedGenes == null || unlockedGenes.Count == 0) return 0f;

				float totalBonus = 0f;
				foreach (var geneId in unlockedGenes)
				{
					var gene = ElementDef.GetById(geneId);
					if (gene == null) continue;
					if (gene.Group != 2 && gene.Group != 6) continue;

					int exprLevel = GenomeEffects.GetExpressionLevel(actor, geneId);
					float[] levelBonus = { 0f, 0.01f, 0.02f, 0.04f, 0.06f, 0.10f };
					if (exprLevel >= 0 && exprLevel < levelBonus.Length)
					{
						totalBonus += levelBonus[exprLevel];
					}
				}

				return Mathf.Min(0.5f, totalBonus);
			}
			catch (System.Exception __safeEx) { Code.Core.Safe.Report("GeneExpression", __safeEx); return 0f; }
		}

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
					int exprLevel = GenomeEffects.GetExpressionLevel(actor, geneId);
					if (exprLevel < 0 || exprLevel >= EffectMultipliers.Length) exprLevel = 1;
					total += ElementDef.HasTierCurve(info)
						? ElementDef.GetEffectValueAt(info, exprLevel)
						: info.EffectValue * EffectMultipliers[exprLevel];
				}
				return Mathf.Min(cap, total);
			}
			catch (System.Exception __safeEx) { Code.Core.Safe.Report("GeneExpression", __safeEx); return 0f; }
		}

		public static int CountGenesOfType(Actor actor, GeneEffectType type, int minExprLevel = 1)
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
					if (GenomeEffects.GetExpressionLevel(actor, geneId) >= minExprLevel) count++;
				}
				return count;
			}
			catch (System.Exception __safeEx) { Code.Core.Safe.Report("GeneExpression", __safeEx); return 0; }
		}
	}
}

