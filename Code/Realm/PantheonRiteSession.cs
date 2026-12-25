
using System.Collections.Generic;
using System.Linq;
using Code.Core;
using Code.UI;

namespace Code.Realm
{
	/// <summary>
	/// 自动神名念诵流程：年度 tick 驱动的“预兆 → 次年降临”两阶段仪式。
	/// 预兆队列为内存态，不写盘；读档后由年度检查重新评估（不跨存档保留待办）。
	/// </summary>
	public static class PantheonRiteSession
	{
		/// <summary>一条尚未应验的念诵预兆。</summary>
		private sealed class PendingOmen
		{
			public TrueGodManager.TrueGodData God;
			public Religion Religion;
			public Actor Presider;
			public long OmenYear;
		}

		// 同一时刻最多保留一条预兆，避免多宗教同时刷屏。
		private static readonly List<PendingOmen> _omens = new List<PendingOmen>();

		/// <summary>年度入口：先复核上一年的预兆是否应验，再按低概率产生新预兆。</summary>
		public static void AnnualRiteCheck()
		{
			if (World.world == null) return;
			try
			{
				AdvancePendingOmens();
				MaybeRaiseNewOmen();
			}
			catch (System.Exception ex)
			{ Code.Core.Safe.Report("PantheonRiteSession", ex); }
		}

		/// <summary>复核并应验上一年留存的预兆；条件不再满足则预兆消散。</summary>
		private static void AdvancePendingOmens()
		{
			if (_omens.Count == 0) return;
			for (int i = _omens.Count - 1; i >= 0; i--)
			{
				PendingOmen omen = _omens[i];
				_omens.RemoveAt(i);

				if (omen?.God == null) continue;
				if (omen.Religion == null || omen.Presider == null || !omen.Presider.isAlive())
				{
					DSDebug.Verbose("[PantheonRite] 预兆消散：主持者或宗教已不复存在");
					continue;
				}

				var assessment = PantheonRitual.Evaluate(omen.Religion, omen.God);
				if (!assessment.AllConditionsMet)
				{
					DSDebug.Verbose($"[PantheonRite] 预兆消散：{TrueGodManager.GetGodDisplayName(omen.God)} 条件未满足");
					continue;
				}

				// 降临阶段走统一仪式服务：扣除献祭能量并真正降临，成功/失败由服务反馈。
				PantheonRiteService.AttemptRite(omen.Religion, omen.God);
			}
		}

		/// <summary>按低概率挑选一个有渊源的神与具备主持者的宗教，留下预兆。</summary>
		private static void MaybeRaiseNewOmen()
		{
			if (_omens.Count > 0) return;
			if (UnityEngine.Random.value >= PantheonRitual.AutoRiteChance) return;

			Religion religion = FindEligibleReligion();
			if (religion == null) return;

			TrueGodManager.TrueGodData god = FindAffinityGod(religion);
			if (god == null) return;

			var assessment = PantheonRitual.Evaluate(religion, god);
			if (!assessment.AllConditionsMet) return;

			_omens.Add(new PendingOmen
			{
				God = god,
				Religion = religion,
				Presider = assessment.Presider,
				OmenYear = TrueGodManager.CurrentYear(),
			});

			string godName = TrueGodManager.GetGodDisplayName(god);
			string religionName = religion.name;
			string title = UILocalization.Get("pantheon_omen_title");
			string desc = UILocalization.Format("pantheon_omen_desc", godName, religionName);
			DSNotificationManager.NotifyInfo(title + "：" + desc);
			DSEventManager.RecordEvent(DSEventType.Divine, title, desc);
			DSDebug.Verbose($"[PantheonRite] 生出预兆：{godName} 将在 {religionName} 被念诵");
		}

		/// <summary>挑选存在合格主持登神者的宗教。</summary>
		private static Religion FindEligibleReligion()
		{
			var religions = World.world.religions;
			if (religions == null) return null;
			List<Religion> eligible = new List<Religion>();
			foreach (Religion rel in religions)
			{
				if (rel == null) continue;
				if (PantheonRitual.FindPresider(rel) != null) eligible.Add(rel);
			}
			if (eligible.Count == 0) return null;
			return eligible[UnityEngine.Random.Range(0, eligible.Count)];
		}

		/// <summary>在回归池中挑一个与当前世界有渊源（生于此世或曾被召至此世）的神。</summary>
		private static TrueGodManager.TrueGodData FindAffinityGod(Religion religion)
		{
			string worldName = World.world.name;
			if (string.IsNullOrEmpty(worldName)) return null;

			var pool = TrueGodManager.GetReincarnations();
			if (pool == null) return null;

			List<TrueGodManager.TrueGodData> affinity = pool.Where(g => g != null
				&& (System.StringComparer.OrdinalIgnoreCase.Equals(g.OriginWorld, worldName)
					|| (g.SummonedWorlds != null && g.SummonedWorlds.Contains(worldName)))).ToList();
			if (affinity.Count == 0) return null;
			return affinity[UnityEngine.Random.Range(0, affinity.Count)];
		}
	}
}
