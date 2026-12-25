
using Code.Core;
using Code.Data;
using Code.UI;

namespace Code.Realm
{
	/// <summary>
	/// 神名念诵仪式的执行服务：预检 → 扣除献祭超能能量 → 降临 → 反馈/事件。
	/// 手动入口（宗教窗口）与宗教仪式剧情（Plot）共用同一套流程与文案口径。
	/// </summary>
	public static class PantheonRiteService
	{
		/// <summary>仪式结果分类，供调用方区分反馈与 UI 状态。</summary>
		public enum RiteOutcome
		{
			Success,
			NotInPool,
			PresentInWorld,
			NoPresider,
			NotEnoughFollowers,
			NotEnoughEnergy,
			OnCooldown,
			SlotFull,
			SpawnFailed,
		}

		/// <summary>
		/// 无选定宗教的念诵入口（如圣所面板）：自动找一个具备主持者的宗教，再走统一仪式流程。
		/// </summary>
		public static RiteOutcome AttemptRite(TrueGodManager.TrueGodData god)
		{
			Religion religion = PantheonRitual.FindEligibleReligion();
			return AttemptRite(religion, god);
		}

		/// <summary>
		/// 尝试举行念诵仪式。预检不通过不扣费；预检通过后真实扣除献祭能量再降临，
		/// 降临生成失败则献祭白费（不退能量，不做更重惩罚）。
		/// </summary>
		public static RiteOutcome AttemptRite(Religion religion, TrueGodManager.TrueGodData god)
		{
			var assessment = PantheonRitual.Evaluate(religion, god);

			if (!assessment.AllConditionsMet)
			{
				NotifyBlocked(assessment);
				return MapReason(assessment.BlockReason);
			}

			// 预检通过：扣除主持者身上的献祭超能能量。
			float before = CultivationData.GetEnergy(assessment.Presider);
			CultivationData.SetEnergy(assessment.Presider, before - PantheonRitual.EnergyOffering);

			TrueGodManager.TrueGodData descended = TrueGodManager.DescendGod(god, "religion_rite");
			if (descended == null)
			{
				// 降临生成失败：能量不退，提示念诵中断；不进入额外冷却。
				NotifySpawnFailed(religion, god);
				return RiteOutcome.SpawnFailed;
			}

			NotifySuccess(assessment, descended);
			return RiteOutcome.Success;
		}

		private static RiteOutcome MapReason(PantheonRitual.RiteBlockReason reason)
		{
			switch (reason)
			{
				case PantheonRitual.RiteBlockReason.NotInPool: return RiteOutcome.NotInPool;
				case PantheonRitual.RiteBlockReason.PresentInWorld: return RiteOutcome.PresentInWorld;
				case PantheonRitual.RiteBlockReason.NoPresider: return RiteOutcome.NoPresider;
				case PantheonRitual.RiteBlockReason.NotEnoughFollowers: return RiteOutcome.NotEnoughFollowers;
				case PantheonRitual.RiteBlockReason.NotEnoughEnergy: return RiteOutcome.NotEnoughEnergy;
				case PantheonRitual.RiteBlockReason.OnCooldown: return RiteOutcome.OnCooldown;
				case PantheonRitual.RiteBlockReason.SlotFull: return RiteOutcome.SlotFull;
				default: return RiteOutcome.NotInPool;
			}
		}

		private static void NotifySuccess(PantheonRitual.RiteAssessment assessment, TrueGodManager.TrueGodData god)
		{
			string presiderName = assessment.Presider != null
				? TitleSuffixManager.GetBaseName(assessment.Presider) : "?";
			string religionName = assessment.Presider != null && assessment.Presider.religion != null
				? assessment.Presider.religion.name : "";
			string godName = TrueGodManager.GetGodDisplayName(god);
			string tierName = UILocalization.GetTierName(god.RealmTier);

			string title = UILocalization.Get("pantheon_rite_title");
			string desc = UILocalization.Format("pantheon_success_desc", presiderName, religionName, godName, tierName);

			long presiderId = 0;
			if (assessment.Presider != null)
			{
				var presiderData = ActorDataAccessor.GetData(assessment.Presider);
				if (presiderData != null) presiderId = presiderData.id;
			}
			DSNotificationManager.NotifyMajor(title, desc);
			DSEventManager.RecordEvent(DSEventType.Divine, title, desc, presiderName,
				presiderId, god.RealmTier, assessment.Presider);
			DSDebug.Verbose($"[PantheonRite] 念诵成功：{godName}（{tierName}）经 {religionName} 降临");
		}

		private static void NotifyBlocked(PantheonRitual.RiteAssessment assessment)
		{
			string godName = assessment.God != null ? TrueGodManager.GetGodDisplayName(assessment.God) : "";
			string message;
			switch (assessment.BlockReason)
			{
				case PantheonRitual.RiteBlockReason.PresentInWorld:
					message = UILocalization.Format("pantheon_fail_present", godName);
					break;
				case PantheonRitual.RiteBlockReason.NoPresider:
					message = UILocalization.Get("pantheon_fail_presider");
					break;
				case PantheonRitual.RiteBlockReason.NotEnoughFollowers:
					message = UILocalization.Format("pantheon_fail_followers", PantheonRitual.MinFollowers, assessment.FollowerCount);
					break;
				case PantheonRitual.RiteBlockReason.NotEnoughEnergy:
					message = UILocalization.Format("pantheon_fail_energy", PantheonRitual.EnergyOffering);
					break;
				case PantheonRitual.RiteBlockReason.OnCooldown:
					message = UILocalization.Format("pantheon_fail_cooldown", TrueGodManager.GetCooldownRemainingYears(assessment.God));
					break;
				case PantheonRitual.RiteBlockReason.SlotFull:
					message = UILocalization.Format("pantheon_fail_slot", godName);
					break;
				default:
					message = UILocalization.Get("pantheon_fail_not_in_pool");
					break;
			}
			DSNotificationManager.NotifyInfo(message);
		}

		private static void NotifySpawnFailed(Religion religion, TrueGodManager.TrueGodData god)
		{
			string godName = god != null ? TrueGodManager.GetGodDisplayName(god) : "";
			DSNotificationManager.NotifyWarning(UILocalization.Format("pantheon_fail_spawn", godName));
		}
	}
}
