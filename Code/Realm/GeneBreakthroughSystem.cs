using System;
using System.Collections.Generic;
using UnityEngine;
using Code.Data;
using Code.Core;

namespace Code.Realm
{
	public static class GeneBreakthroughSystem
	{
		public static bool CheckGeneBreakthroughCondition(Actor actor, int targetTier)
		{
			if (actor == null || !actor.isAlive()) return false;
			if (!CultivationData.IsAscended(actor)) return false;

			if (!SuperpowerPact.CheckGate(actor, targetTier))
			{
				Code.Core.DSDebug.Verbose("[GeneCultivation] 超能协定门禁未达 " + actor.getName() +
					" target=" + targetTier + " C=" + SuperpowerPact.GetControl(actor).ToString("F1") +
					" need=" + SuperpowerPact.GetControlRequirement(targetTier));
				return false;
			}

			switch (targetTier)
			{
				case 1:
					return true;

				case 2:
					return GeneExpressionSystem.GetTotalGeneCountAtLevel(actor, GeneExpressionSystem.ExpressionLevel.Low) >= 1;

				case 3:
					return GeneExpressionSystem.GetTotalGeneCountAtLevel(actor, GeneExpressionSystem.ExpressionLevel.Low) >= 2 ||
						   GeneExpressionSystem.GetTotalGeneCountAtLevel(actor, GeneExpressionSystem.ExpressionLevel.Medium) >= 1;

				case 4:
					return GeneExpressionSystem.GetTotalGeneCountAtLevel(actor, GeneExpressionSystem.ExpressionLevel.Low) >= 3 ||
						   GeneExpressionSystem.GetTotalGeneCountAtLevel(actor, GeneExpressionSystem.ExpressionLevel.Medium) >= 2 ||
						   GeneExpressionSystem.GetTotalGeneCountAtLevel(actor, GeneExpressionSystem.ExpressionLevel.High) >= 1;

				case 5:
					return GetChromosomeCountWithMinGenes(actor, 2) >= 1;

				case 6:
					return GetChromosomeCountWithMinGenes(actor, 3) >= 1;

				case 7:
					return GetChromosomeCountWithMinGenes(actor, 3) >= 2;

				case 8:
					return GetChromosomeCountWithMinGenes(actor, 3) >= 3 ||
						   GetChromosomeCountWithMinLevel(actor, GeneExpressionSystem.ExpressionLevel.High) >= 1;

				case 9:
					return GetChromosomeCountWithMinGenes(actor, 3) >= 4 ||
						   GetChromosomeCountWithMinLevel(actor, GeneExpressionSystem.ExpressionLevel.High) >= 2;

				case 10:
					return GetChromosomeCountWithMinGenes(actor, 3) >= 5 ||
						   GetChromosomeCountWithMinLevel(actor, GeneExpressionSystem.ExpressionLevel.High) >= 3;

				case 11:
					return GetChromosomeCountWithMinGenes(actor, 3) >= 6 ||
						   GetChromosomeCountWithMinLevel(actor, GeneExpressionSystem.ExpressionLevel.High) >= 4;

				case 12:
					return GetChromosomeCountWithMinGenes(actor, 3) >= 7 ||
						   GetChromosomeCountWithMinLevel(actor, GeneExpressionSystem.ExpressionLevel.High) >= 5 ||
						   GeneExpressionSystem.GetTotalGeneCountAtLevel(actor, GeneExpressionSystem.ExpressionLevel.Over) >= 1;

				case 13:
					return GetChromosomeCountWithMinGenes(actor, 3) >= 8 ||
						   GetChromosomeCountWithMinLevel(actor, GeneExpressionSystem.ExpressionLevel.High) >= 6 ||
						   GeneExpressionSystem.GetTotalGeneCountAtLevel(actor, GeneExpressionSystem.ExpressionLevel.Over) >= 2 ||
						   GeneExpressionSystem.GetTotalGeneCountAtLevel(actor, GeneExpressionSystem.ExpressionLevel.Mutant) >= 1;

				default:
					return false;
			}
		}

		private static int GetChromosomeCountWithMinGenes(Actor actor, int minGeneCount)
		{
			int count = 0;
			for (int i = 0; i < 8; i++)
			{
				if (Code.Realm.Genome.GenomeEffects.GetGroupGeneCount(actor, i, 0) >= minGeneCount)
				{
					count++;
				}
			}
			return count;
		}

		private static int GetChromosomeCountWithMinLevel(Actor actor, GeneExpressionSystem.ExpressionLevel minLevel)
		{
			int count = 0;
			for (int i = 0; i < 8; i++)
			{
				if (Code.Realm.Genome.GenomeEffects.GetGroupGeneCount(actor, i, (int)minLevel) >= 1)
				{
					count++;
				}
			}
			return count;
		}

	}
}
