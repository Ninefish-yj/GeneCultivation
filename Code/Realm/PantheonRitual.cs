
using System.Collections.Generic;
using System.Linq;
using Code.Data;
using Code.Core;

namespace Code.Realm
{
	/// <summary>
	/// 神名念诵 / 宗教召回仪式的口径常量与条件评估。
	/// 纯查询与判定，不直接扣费、不直接降临，供自动流程与手动入口共用。
	/// </summary>
	public static class PantheonRitual
	{
		// —— 先决条件门槛（具名常量，数值口径见下方注释） ——

		/// <summary>主持者最低登神阶位：宗教内需存在 11 阶（登神级）及以上的存活登神者主持仪式。</summary>
		public const int RequiredPresiderTier = 11;

		/// <summary>仪式所需存活信徒下限：该宗教信徒数达到此规模，信仰才有分量承载神名。</summary>
		public const int MinFollowers = 20;

		/// <summary>献祭超能能量：仪式从主持者身上真实扣除的超能能量（非信仰值）。</summary>
		public const float EnergyOffering = 3000f;

		/// <summary>同一神在同一世界两次成功降临的冷却间隔（年）；跨世界不受此冷却限制。</summary>
		public const int CooldownYears = 10;

		/// <summary>自动路径每年举行仪式的低概率（旧版为 35% 盲抽，现降级为条件满足时的小概率自动举行）。</summary>
		public const float AutoRiteChance = 0.12f;

		// —— 同阶存活名额上限（沿用旧版口径） ——
		private const int CapTier13 = 3;
		private const int CapTier12 = 7;
		private const int CapTier11 = 16;

		/// <summary>仪式被阻断的原因（用于分类反馈文案与 UI 状态）。</summary>
		public enum RiteBlockReason
		{
			None,
			NotInPool,
			PresentInWorld,
			NoPresider,
			NotEnoughFollowers,
			NotEnoughEnergy,
			OnCooldown,
			SlotFull,
		}

		/// <summary>一次仪式的逐项条件评估结果。</summary>
		public sealed class RiteAssessment
		{
			public TrueGodManager.TrueGodData God;
			public Actor Presider;
			public int FollowerCount;

			public bool HasPresider;
			public bool EnoughFollowers;
			public bool EnoughEnergy;
			public bool CooldownReady;
			public bool SlotAvailable;
			public bool PresentInWorld;

			public bool AllConditionsMet;
			public RiteBlockReason BlockReason;
		}

		/// <summary>统计某宗教的存活信徒数（走原版 religion.getUnits()）。</summary>
		public static int CountFollowers(Religion religion)
		{
			if (religion == null) return 0;
			int count = 0;
			try
			{
				foreach (Actor unit in religion.getUnits())
				{
					if (unit != null && unit.isAlive()) count++;
				}
			}
			catch (System.Exception __safeEx) { Code.Core.Safe.Report("PantheonRitual", __safeEx); }
			return count;
		}

		/// <summary>在宗教内挑选主持登神者：优先阶位最高者，其次取其一名存活者；无则返回 null。</summary>
		public static Actor FindPresider(Religion religion)
		{
			if (religion == null) return null;
			Actor best = null;
			int bestTier = -1;
			try
			{
				foreach (Actor unit in religion.getUnits())
				{
					if (unit == null || !unit.isAlive()) continue;
					int tier = CultivationData.GetRealmTier(unit);
					if (tier < RequiredPresiderTier) continue;
					if (tier > bestTier)
					{
						best = unit;
						bestTier = tier;
					}
				}
			}
			catch (System.Exception __safeEx) { Code.Core.Safe.Report("PantheonRitual", __safeEx); }
			return best;
		}

		/// <summary>
		/// 在当前世界找一个具备合格主持登神者的宗教（供面板等无选定宗教的念诵入口使用）；
		/// 找不到返回 null。
		/// </summary>
		public static Religion FindEligibleReligion()
		{
			var religions = World.world?.religions;
			if (religions == null) return null;
			foreach (Religion rel in religions)
			{
				if (rel == null) continue;
				if (FindPresider(rel) != null) return rel;
			}
			return null;
		}

		/// <summary>按真神记录的阶位查同阶存活名额上限。</summary>
		public static int SlotCap(int realmTier)
		{
			if (realmTier >= 13) return CapTier13;
			if (realmTier == 12) return CapTier12;
			return CapTier11;
		}

		/// <summary>该神对应阶位的存活名额是否已满。</summary>
		public static bool IsSlotFull(TrueGodManager.TrueGodData god)
		{
			if (god == null || World.world?.units?.units_only_alive == null) return false;
			int cap = SlotCap(god.RealmTier);
			int count = 0;
			foreach (Actor actor in World.world.units.units_only_alive)
			{
				if (actor == null || !actor.isAlive()) continue;
				if (CultivationData.GetRealmTier(actor) == god.RealmTier) count++;
			}
			return count >= cap;
		}

		/// <summary>逐项评估仪式条件；BlockReason 取优先级最高的未满足项。</summary>
		public static RiteAssessment Evaluate(Religion religion, TrueGodManager.TrueGodData god)
		{
			var assessment = new RiteAssessment { God = god };

			if (god == null)
			{
				assessment.BlockReason = RiteBlockReason.NotInPool;
				return assessment;
			}

			assessment.PresentInWorld = TrueGodManager.IsGodPresentInWorld(god);
			assessment.Presider = FindPresider(religion);
			assessment.HasPresider = assessment.Presider != null;
			assessment.FollowerCount = CountFollowers(religion);
			assessment.EnoughFollowers = assessment.FollowerCount >= MinFollowers;
			assessment.EnoughEnergy = assessment.HasPresider
				&& CultivationData.GetEnergy(assessment.Presider) >= EnergyOffering;
			assessment.CooldownReady = TrueGodManager.GetCooldownRemainingYears(god) <= 0;
			assessment.SlotAvailable = !IsSlotFull(god);

			if (assessment.PresentInWorld)
			{
				assessment.BlockReason = RiteBlockReason.PresentInWorld;
			}
			else if (!assessment.HasPresider)
			{
				assessment.BlockReason = RiteBlockReason.NoPresider;
			}
			else if (!assessment.EnoughFollowers)
			{
				assessment.BlockReason = RiteBlockReason.NotEnoughFollowers;
			}
			else if (!assessment.EnoughEnergy)
			{
				assessment.BlockReason = RiteBlockReason.NotEnoughEnergy;
			}
			else if (!assessment.CooldownReady)
			{
				assessment.BlockReason = RiteBlockReason.OnCooldown;
			}
			else if (!assessment.SlotAvailable)
			{
				assessment.BlockReason = RiteBlockReason.SlotFull;
			}
			else
			{
				assessment.BlockReason = RiteBlockReason.None;
			}

			assessment.AllConditionsMet = assessment.BlockReason == RiteBlockReason.None;
			return assessment;
		}
	}
}
