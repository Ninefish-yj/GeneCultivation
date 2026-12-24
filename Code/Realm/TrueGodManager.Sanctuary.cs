
using System;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using Code.Data;
using Code.Core;
using UnityEngine;
using Code.Dimension;

namespace Code.Realm
{
	public static partial class TrueGodManager
	{
		private static bool _autoSanctuaryInProgress;

		public static bool AutoMoveToSanctuary(Actor actor)
		{
			if (actor == null || !actor.isAlive() || World.world == null) return false;
			if (_autoSanctuaryInProgress) return false;
			if (!Code.Core.GeneCultivationConfig.AutoSanctuaryOnOvergod) return false;
			if (CultivationData.GetRealmTier(actor) < 13) return false;
			if (CultivationData.IsInDimensionSpace(actor)) return false;

			string uid = UnitIdentity.GetUid(actor);
			lock (_lock)
			{
				if (!_initialized) Init();
				if (!string.IsNullOrEmpty(uid) && _globalData.TrueGods.Any(g => g != null && g.ActorUid == uid)) return false;
			}

			_autoSanctuaryInProgress = true;
			try
			{
				string baseName = Code.Realm.TitleSuffixManager.GetBaseName(actor);
				TrueGodData rec = MoveGodToSanctuary(actor);
				if (rec == null) return false;
				try
				{
					Code.Core.DSNotificationManager.NotifyMajor(
						Code.UI.UILocalization.Get("sanctuary_auto_title"),
						Code.UI.UILocalization.Format("sanctuary_auto_desc", baseName));
				}
				catch (System.Exception __safeEx) { Code.Core.Safe.Report("TrueGod", __safeEx); }
				DSDebug.Verbose($"[圣所] {baseName} 成就超神，已自动移入圣所（可在任意存档放置）");
				return true;
			}
			catch (Exception e)
			{
				Code.Core.Safe.Report("TrueGod", e);
				return false;
			}
			finally
			{
				_autoSanctuaryInProgress = false;
			}
		}

		public static void SetAutoSanctuarySuspended(bool pSuspended)
		{
			_autoSanctuaryInProgress = pSuspended;
		}
		public static void EnshrineOnDeath(Actor deadActor)
		{
			try
			{
				if (deadActor == null || World.world == null) return;
				int tier = CultivationData.GetRealmTier(deadActor);
				if (tier < 12) return;

				string uid = UnitIdentity.GetUid(deadActor);
				string baseName = Code.Realm.TitleSuffixManager.GetBaseName(deadActor);

				if (IsSanctuaryBorn(deadActor) || (!string.IsNullOrEmpty(uid) && HasRecordByUid(uid)))
				{
					try
					{
						Code.Core.DSNotificationManager.NotifyInfo(Code.UI.UILocalization.Tr(baseName + " 陨落，魂归圣所——日后仍可再度降临", baseName + " has fallen; the soul returned to the sanctuary and may descend again"));
					}
					catch (System.Exception __safeEx) { Code.Core.Safe.Report("TrueGod", __safeEx); }
					return;
				}

				TrueGodData godData = BuildTrueGodData(deadActor);
				if (godData == null) return;

				lock (_lock)
				{
					if (!_initialized) Init();
					if (tier >= 13)
					{
						var pool = _globalData.TrueGods;
						var existing = (pool.FirstOrDefault(g => g != null && g.ActorUid == godData.ActorUid)
							?? pool.FirstOrDefault(g => g != null && g.Name == godData.Name && g.OriginWorld == godData.OriginWorld));
						if (existing != null) pool.Remove(existing);
						pool.Add(godData);
						_globalData.TotalTrueGods = pool.Count;
						SaveGlobalData();
					}
					else
					{
						var pool = _globalData.Reincarnations;
						var existing = (pool.FirstOrDefault(g => g != null && g.ActorUid == godData.ActorUid)
							?? pool.FirstOrDefault(g => g != null && g.Name == godData.Name && g.OriginWorld == godData.OriginWorld));
						if (existing != null) pool.Remove(existing);
						pool.Add(godData);
						SaveGlobalData();
					}
				}

				try
				{
					Code.Core.DSNotificationManager.NotifyMajor(
						Code.UI.UILocalization.Get(tier >= 13 ? "sanctuary_death_title" : "pool_death_title"),
						Code.UI.UILocalization.Format(tier >= 13 ? "sanctuary_death_desc" : "pool_death_desc", baseName));
				}
				catch (System.Exception __safeEx) { Code.Core.Safe.Report("TrueGod", __safeEx); }

				DSDebug.Verbose($"[圣所] {baseName}（{tier} 阶）陨落，已自动记入{(tier >= 13 ? "圣所" : "回归池")}");
			}
			catch (Exception e)
			{ Code.Core.Safe.Report("TrueGod", e); }
		}

		private static bool HasRecordByUid(string pUid)
		{
			try
			{
				if (string.IsNullOrEmpty(pUid)) return false;
				lock (_lock)
				{
					if (!_initialized) Init();
					return _globalData.TrueGods.Any(g => g != null && g.ActorUid == pUid);
				}
			}
			catch (System.Exception __safeEx) { Code.Core.Safe.Report("TrueGod", __safeEx); return false; }
		}
		public static TrueGodData MoveGodToSanctuary(Actor actor)
		{
			if (actor == null || !actor.isAlive() || World.world == null) return null;

			int tier = CultivationData.GetRealmTier(actor);
			if (tier < 13)
			{
				DSDebug.Warning("[GeneCultivation] 仅超神级（13阶）单位可移入圣所跨存档移动");
				return null;
			}

			try
			{
				TrueGodData godData = BuildTrueGodData(actor);

				lock (_lock)
				{
					if (!_initialized) Init();

					var existing = (!string.IsNullOrEmpty(godData.ActorUid)
						? _globalData.TrueGods.FirstOrDefault(g => g.ActorUid == godData.ActorUid)
						: null)
						?? _globalData.TrueGods.FirstOrDefault(g => g.Name == godData.Name && g.OriginWorld == godData.OriginWorld);
					if (existing != null)
					{
						_globalData.TrueGods.Remove(existing);
					}
					_globalData.TrueGods.Add(godData);
					_globalData.TotalTrueGods = _globalData.TrueGods.Count;
					SaveGlobalData();
				}

				actor.removeByMetamorphosis();

				DSDebug.Verbose($"[GeneCultivation] 真神 {godData.Name} 已移入圣所（全量数据+离开当前世界），当前共有 {_globalData.TrueGods.Count} 位");
				return godData;
			}
			catch (Exception e)
			{
				Code.Core.Safe.Report("TrueGod", e);
				return null;
			}
		}

		private static TrueGodData BuildTrueGodData(Actor actor)
		{
			actor.prepareForSave();
			string godName = TitleSuffixManager.GetBaseName(actor);
			string currentWorld = World.world?.name ?? "Unknown";

			var entry = new TrueGodData
			{
				Name = godName,
				ActorUid = UnitIdentity.EnsureUid(actor),
				Race = ReadAssetId(actor) ?? "Unknown",
				RealmTier = CultivationData.GetRealmTier(actor),
				DivineName = ReadDivineName(actor, "divine_name"),
				DivineNameWest = ReadDivineName(actor, "divine_name_west"),
				UnlockedElements = CultivationData.GetUnlockedElements(actor),
				ActiveCombos = CultivationData.GetActiveCombos(actor),
				Qi = CultivationData.GetEnergy(actor),
				Mastery = CultivationData.GetMastery(actor),
				Turbulence = CultivationData.GetTurbulence(actor),
				EnlightenmentExp = CultivationData.GetEnlightenmentExp(actor),
				AscensionTime = DateTime.Now.Ticks,
				OriginWorld = currentWorld,
				KillCount = 0,
				YearsLived = actor.getAge(),
				Genome = actor.subspecies?.nucleus != null ? actor.subspecies.nucleus.getListForSave() : null,
				Traits = ReadSavedTraits(actor),
				ActorSnapshot = DeepCopy(actor.getData() as ActorData),
				SubspeciesSnapshot = DeepCopy(actor.subspecies?.data),
				CultureSnapshot = DeepCopy(actor.culture?.data),
				LanguageSnapshot = DeepCopy(actor.language?.data),
				ClanSnapshot = DeepCopy(actor.clan?.data),
				EnshrineTime = DateTime.Now.Ticks,
				ReturnCount = 0
			};

			if (entry.ActorSnapshot == null)
			{
				DSDebug.Warning($"[圣所] {godName} 的整档快照序列化失败（放置时将降级为按字段重建，外观/基因可能与原单位不同）");
			}
			else if (entry.SubspeciesSnapshot == null)
			{
				DSDebug.Warning($"[圣所] {godName} 的亚种快照为空（放置时外观可能无法完全还原）");
			}
			return entry;
		}

		public static List<TrueGodData> GetAllTrueGods()
		{
			lock (_lock)
			{
				if (!_initialized) Init();
				return new List<TrueGodData>(_globalData.TrueGods);
			}
		}

		public static int GetTrueGodCount()
		{
			lock (_lock)
			{
				if (!_initialized) Init();
				return _globalData.TrueGods.Count;
			}
		}

		public static void ClearAllTrueGods()
		{
			lock (_lock)
			{
				if (!_initialized) Init();
				_globalData.TrueGods.Clear();
				_globalData.TotalTrueGods = 0;
				SaveGlobalData();
			}
		}

		public static void DeleteTrueGod(string name, string originWorld)
		{
			lock (_lock)
			{
				if (!_initialized) Init();
				var god = _globalData.TrueGods.FirstOrDefault(g => g.Name == name && g.OriginWorld == originWorld);
				if (god != null)
				{
					_globalData.TrueGods.Remove(god);
					_globalData.TotalTrueGods = _globalData.TrueGods.Count;
				}
				var rein = _globalData.Reincarnations.FirstOrDefault(g => g.Name == name && g.OriginWorld == originWorld);
				if (rein != null)
				{
					_globalData.Reincarnations.Remove(rein);
				}
				SaveGlobalData();
				Code.Core.Safe.Run("TrueGod", () => { DivineNameRegistry.ReleaseByOwner(god?.ActorUid, name); });
			}
		}

		public static int ReleaseOrphanDivineNames()
		{
			try
			{
				if (!_initialized) Init();
				return DivineNameRegistry.ReleaseOrphans((uid, ownerName) =>
				{
					try
					{
						if (World.world?.units != null && World.world.units.units_only_alive != null)
						{
							foreach (var a in World.world.units.units_only_alive)
							{
								if (a == null || !a.isAlive()) continue;
								if (!string.IsNullOrEmpty(uid) && UnitIdentity.GetUid(a) == uid) return true;
								if (string.IsNullOrEmpty(uid) && !string.IsNullOrEmpty(ownerName) && a.getName() == ownerName) return true;
							}
						}
						bool inPool = _globalData.TrueGods.Any(g => (!string.IsNullOrEmpty(uid) && g.ActorUid == uid)
							|| (string.IsNullOrEmpty(uid) && g.Name == ownerName))
							|| _globalData.Reincarnations.Any(g => (!string.IsNullOrEmpty(uid) && g.ActorUid == uid)
							|| (string.IsNullOrEmpty(uid) && g.Name == ownerName));
						return inPool;
					}
					catch (System.Exception __safeEx) { Code.Core.Safe.Report("TrueGod", __safeEx); return true; }
				});
			}
			catch (Exception e)
			{
				Code.Core.Safe.Report("TrueGod", e);
				return 0;
			}
		}
	}
}
