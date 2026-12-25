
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

		public static void AutoEnshrineGod(Actor actor)
		{
			if (actor == null || !actor.isAlive() || World.world == null) return;
			int tier = CultivationData.GetRealmTier(actor);
			if (tier != 12) return;

			try
			{
				TrueGodData godData = BuildTrueGodData(actor);


				lock (_lock)
				{
					if (!_initialized) Init();
					var pool = _globalData.Reincarnations;

					var existing = pool.FirstOrDefault(g => g.Name == godData.Name && g.OriginWorld == godData.OriginWorld);
					if (existing != null) pool.Remove(existing);

					pool.Add(godData);
					SaveGlobalData();
				}

				DSDebug.Verbose($"[GeneCultivation] 神系回归池：{godData.Name} 突破至{GetTierName(tier)}自动入池（当前共 {_globalData.Reincarnations.Count} 条）");
				if (_globalData.Reincarnations.Count > 500)
				{
					DSDebug.Warning($"[圣所] 回归池记录已达 {_globalData.Reincarnations.Count} 条，建议手动清理旧记录（不会自动删除）");
				}
			}
			catch (Exception e)
			{ Code.Core.Safe.Report("TrueGod", e); }
		}


		public static bool IsGodPresentInWorld(TrueGodData god)
		{
			if (god == null) return false;
			try
			{
				if (!string.IsNullOrEmpty(god.ActorUid) && World.world?.units != null)
				{
					var alive = World.world.units.units_only_alive;
					if (alive != null)
					{
						foreach (var a in alive)
						{
							if (a == null || !a.isAlive()) continue;
							if (UnitIdentity.GetUid(a) == god.ActorUid) return true;
						}
					}
				}
			}
			catch (System.Exception __safeEx) { Code.Core.Safe.Report("TrueGod", __safeEx); }
			return IsNamePresentInWorld(god.Name);
		}

		public static bool IsNamePresentInWorld(string name)
		{
			if (string.IsNullOrEmpty(name) || World.world == null) return false;
			try
			{
				var alive = World.world.units?.units_only_alive;
				if (alive == null) return false;
				foreach (var actor in alive)
				{
					if (actor == null || !actor.isAlive()) continue;
					string shown = actor.getName();
					if (shown == name) return true;
					string baseName = TitleSuffixManager.GetBaseName(actor);
					if (!string.IsNullOrEmpty(baseName) && baseName == name) return true;
				}
			}
			catch (Exception e)
			{ Code.Core.Safe.Report("TrueGod", e); }
			return false;
		}

		/// <summary>当前世界已流逝年份（与 DSEventManager 口径一致）。</summary>
		public static long CurrentYear()
		{
			if (World.world == null) return 0;
			return (long)(World.world.getCurWorldTime() / 365.0);
		}

		/// <summary>
		/// 稳定匹配：优先唯一 ActorUid，其次东方神名、西方神名，最后普通名。
		/// 替代旧版“只按 Name 精确 FirstOrDefault”的脆弱匹配，避免重名/神名变体错配。
		/// </summary>
		public static TrueGodData FindGodByChantKey(string chantKey)
		{
			if (string.IsNullOrEmpty(chantKey)) return null;
			lock (_lock)
			{
				if (!_initialized) Init();
				var pool = _globalData.Reincarnations;
				if (pool == null || pool.Count == 0) return null;

				TrueGodData byUid = pool.FirstOrDefault(g => !string.IsNullOrEmpty(g.ActorUid) && g.ActorUid == chantKey);
				if (byUid != null) return byUid;

				TrueGodData byEast = pool.FirstOrDefault(g => !string.IsNullOrEmpty(g.DivineName) && g.DivineName == chantKey);
				if (byEast != null) return byEast;

				TrueGodData byWest = pool.FirstOrDefault(g => !string.IsNullOrEmpty(g.DivineNameWest) && g.DivineNameWest == chantKey);
				if (byWest != null) return byWest;

				return pool.FirstOrDefault(g => g.Name == chantKey);
			}
		}

		/// <summary>对外展示用名：东方神名 → 西方神名 → 普通名。</summary>
		public static string GetGodDisplayName(TrueGodData god)
		{
			if (god == null) return "";
			if (!string.IsNullOrEmpty(god.DivineName)) return god.DivineName;
			if (!string.IsNullOrEmpty(god.DivineNameWest)) return god.DivineNameWest;
			return god.Name;
		}

		private static long GetLastSummonYear(TrueGodData god, string worldName)
		{
			if (god == null || string.IsNullOrEmpty(worldName)) return 0;
			if (god.LastSummonYearByWorld == null) return 0;
			long year;
			return god.LastSummonYearByWorld.TryGetValue(worldName, out year) ? year : 0;
		}

		private static void RecordSummonYear(TrueGodData god, long year)
		{
			if (god == null || World.world == null) return;
			string worldName = World.world.name;
			if (string.IsNullOrEmpty(worldName)) return;
			if (god.LastSummonYearByWorld == null) god.LastSummonYearByWorld = new Dictionary<string, long>();
			god.LastSummonYearByWorld[worldName] = year;
		}

		/// <summary>该神在当前世界剩余冷却年数（0 表示冷却已结束或从未降临）。</summary>
		public static long GetCooldownRemainingYears(TrueGodData god)
		{
			if (god == null || World.world == null) return 0;
			string worldName = World.world.name;
			long last = GetLastSummonYear(god, worldName);
			if (last <= 0) return 0;
			long remaining = PantheonRitual.CooldownYears - (CurrentYear() - last);
			return remaining > 0 ? remaining : 0;
		}

		/// <summary>
		/// 真正降临：调用方（仪式服务）负责条件预检与献祭扣除。
		/// 口径：降临成功后保留回归池条目，仅记录“已降临世界”与冷却年份；
		/// 该神死亡后冷却期满可再次回归。已在世的神拒绝重复降临，且不会从池中删除。
		/// </summary>
		public static TrueGodData DescendGod(TrueGodData god, string bornSource)
		{
			if (god == null || World.world == null) return null;
			try
			{
				lock (_lock)
				{
					if (!_initialized) Init();
					if (IsGodPresentInWorld(god))
					{
						DSDebug.Verbose($"[GeneCultivation] 神名念诵：{GetGodDisplayName(god)} 已在世间，跳过且保留池中");
						return null;
					}

					Actor spawned = SpawnTrueGod(god, bornSource);
					if (spawned == null || !spawned.isAlive()) return null;

					Code.Core.Safe.Run("TrueGod", () => { Code.Realm.VanillaIntegration.TryCreateReligion(spawned); });
					RecordSummonedWorld(god);
					RecordSummonYear(god, CurrentYear());
					god.ReturnCount++;
					SaveGlobalData();
					DSDebug.Verbose($"[GeneCultivation] 神名念诵：{GetGodDisplayName(god)} 应召降临（保留池中，记录已降临世界与冷却）");
					return god;
				}
			}
			catch (Exception e)
			{ Code.Core.Safe.Report("TrueGod", e); }
			return null;
		}

		public static int ReturnGodToWorld(int count)
		{
			if (World.world == null || count <= 0) return 0;
			int returned = 0;

			try
			{
				lock (_lock)
				{
					if (!_initialized) Init();
					var pool = _globalData.Reincarnations;
					if (pool.Count == 0) return 0;

					var candidates = pool.OrderBy(g => Guid.NewGuid()).Take(count).ToList();
					foreach (var god in candidates)
					{
						// 已在世：跳过并保留池中，不再静默误删池神。
						if (IsGodPresentInWorld(god)) continue;
						Actor spawned = SpawnTrueGod(god);
						if (spawned != null && spawned.isAlive())
						{
							RecordSummonedWorld(god);
							RecordSummonYear(god, CurrentYear());
							returned++;
							DSDebug.Verbose($"[GeneCultivation] 神系回归：{god.Name} 降临新世界（保留池中，席位流转）");
						}
					}
					SaveGlobalData();
				}
			}
			catch (Exception e)
			{ Code.Core.Safe.Report("TrueGod", e); }
			return returned;
		}

		public static string TrySummonRandomGod()
		{
			if (World.world == null) return null;
			try
			{
				lock (_lock)
				{
					if (!_initialized) Init();
					var pool = _globalData.Reincarnations;
					if (pool.Count == 0) return null;

					var god = pool.OrderBy(g => Guid.NewGuid()).FirstOrDefault(g => !IsGodPresentInWorld(g));
					if (god == null) return null;
					Actor spawned = SpawnTrueGod(god);
					if (spawned != null && spawned.isAlive())
					{
						Code.Core.Safe.Run("TrueGod", () => { Code.Realm.VanillaIntegration.TryCreateReligion(spawned); });
						RecordSummonedWorld(god);
						RecordSummonYear(god, CurrentYear());
						SaveGlobalData();
						DSDebug.Verbose($"[GeneCultivation] 神名念诵：{god.Name} 应召降临（保留池中）");
						return god.Name;
					}
				}
			}
			catch (Exception e)
			{ Code.Core.Safe.Report("TrueGod", e); }
			return null;
		}

		/// <summary>
		/// 按念诵名召回指定神。匹配走稳定键；已在世则跳过（不删池）；降临成功保留池中。
		/// 保留旧公开签名，供旧调用方与仪式服务使用。
		/// </summary>
		public static TrueGodData TrySummonGodByName(string divineName)
		{
			if (World.world == null || string.IsNullOrEmpty(divineName)) return null;
			try
			{
				TrueGodData god = FindGodByChantKey(divineName);
				if (god == null) return null;
				return DescendGod(god, "summon");
			}
			catch (Exception e)
			{ Code.Core.Safe.Report("TrueGod", e); }
			return null;
		}

		private static void RecordSummonedWorld(TrueGodData god)
		{
			if (god == null || World.world == null) return;
			string worldName = World.world.name;
			if (string.IsNullOrEmpty(worldName)) return;
			if (god.SummonedWorlds == null) god.SummonedWorlds = new List<string>();
			if (!god.SummonedWorlds.Contains(worldName)) god.SummonedWorlds.Add(worldName);
		}

		public static int MigrateOvergodRecordsToSanctuary()
		{
			int moved = 0;
			try
			{
				lock (_lock)
				{
					if (!_initialized) Init();
					var overgods = _globalData.Reincarnations.Where(g => g != null && g.RealmTier >= 13).ToList();
					foreach (var g in overgods)
					{
						_globalData.Reincarnations.Remove(g);
						bool dup = _globalData.TrueGods.Any(x => (g.ActorUid != null && x.ActorUid == g.ActorUid)
							|| x.Name == g.Name);
						if (!dup) _globalData.TrueGods.Add(g);
						moved++;
					}
					if (moved > 0)
					{
						_globalData.TotalTrueGods = _globalData.TrueGods.Count;
						SaveGlobalData();
						DSDebug.Warning($"[圣所] 已把回归池中 {moved} 条超神级记录迁入圣所（两池不再重叠）");
					}
				}
			}
			catch (Exception e) { Code.Core.Safe.Report("TrueGod", e); }
			return moved;
		}
		public static List<TrueGodData> GetReincarnations()
		{
			lock (_lock)
			{
				if (!_initialized) Init();
				return new List<TrueGodData>(_globalData.Reincarnations);
			}
		}

		public static void DeleteReincarnation(string name, string originWorld)
		{
			lock (_lock)
			{
				if (!_initialized) Init();
				var god = _globalData.Reincarnations.FirstOrDefault(g => g.Name == name && g.OriginWorld == originWorld);
				if (god != null)
				{
					_globalData.Reincarnations.Remove(god);
					SaveGlobalData();
					Code.Core.Safe.Run("TrueGod", () => { DivineNameRegistry.ReleaseByOwner(god.ActorUid, name); });
				}
			}
		}
	}
}
