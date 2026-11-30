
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
			{
				DSDebug.Warning($"[GeneCultivation] 自动入池失败: {e.Message}");
			}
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
			catch (Exception) { }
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
			{
				DSDebug.Verbose($"[GeneCultivation] 世界同名检查异常: {e.Message}");
			}
			return false;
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
						if (IsNamePresentInWorld(god.Name))
						{
							pool.Remove(god);
							DSDebug.Verbose($"[GeneCultivation] 神系回归：{god.Name} 已在世间（同名存活），出池流转席位");
							continue;
						}
						Actor spawned = SpawnTrueGod(god);
						if (spawned != null && spawned.isAlive())
						{
							pool.Remove(god);
							returned++;
							DSDebug.Verbose($"[GeneCultivation] 神系回归：{god.Name} 降临新世界（出池，席位流转）");
						}
					}
					SaveGlobalData();
				}
			}
			catch (Exception e)
			{
				DSDebug.Warning($"[GeneCultivation] 召回回归池异常: {e.Message}");
			}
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

					var god = pool.OrderBy(g => Guid.NewGuid()).FirstOrDefault(g => !IsNamePresentInWorld(g.Name));
					if (god == null)
					{
						foreach (var stale in pool.ToList()) pool.Remove(stale);
						SaveGlobalData();
						DSDebug.Verbose("[GeneCultivation] 神名念诵：回归池所有神均已在世间，池清空流转席位");
						return null;
					}
					Actor spawned = SpawnTrueGod(god);
					if (spawned != null && spawned.isAlive())
					{
						try { Code.Realm.VanillaIntegration.TryCreateReligion(spawned); } catch (System.Exception) { }
						RecordSummonedWorld(god);
						pool.Remove(god);
						SaveGlobalData();
						DSDebug.Verbose($"[GeneCultivation] 神名念诵：{god.Name} 应召降临（出池，席位流转）");
						return god.Name;
					}
				}
			}
			catch (Exception e)
			{
				DSDebug.Warning($"[GeneCultivation] 神名念诵召唤异常: {e.Message}");
			}
			return null;
		}
		public static TrueGodData TrySummonGodByName(string divineName)
		{
			if (World.world == null || string.IsNullOrEmpty(divineName)) return null;
			try
			{
				lock (_lock)
				{
					if (!_initialized) Init();
					var pool = _globalData.Reincarnations;
					if (pool.Count == 0) return null;

					TrueGodData god = pool.FirstOrDefault(g =>
						!string.IsNullOrEmpty(g.DivineName) && g.DivineName == divineName)
						?? pool.FirstOrDefault(g =>
						!string.IsNullOrEmpty(g.DivineNameWest) && g.DivineNameWest == divineName)
						?? pool.FirstOrDefault(g => g.Name == divineName);
					if (god == null) return null;

					if (IsNamePresentInWorld(god.Name))
					{
						pool.Remove(god);
						SaveGlobalData();
						DSDebug.Verbose($"[GeneCultivation] 神名念诵：{god.Name} 已在世间，出池流转席位（不重复降临）");
						return null;
					}

					Actor spawned = SpawnTrueGod(god);
					if (spawned != null && spawned.isAlive())
					{
						try { Code.Realm.VanillaIntegration.TryCreateReligion(spawned); } catch (System.Exception) { }
						RecordSummonedWorld(god);
						pool.Remove(god);
						SaveGlobalData();
						DSDebug.Verbose($"[GeneCultivation] 神名念诵：{god.Name} 应召降临（出池，席位流转）");
						return god;
					}
				}
			}
			catch (Exception e)
			{
				DSDebug.Warning($"[GeneCultivation] 指定神名召唤异常: {e.Message}");
			}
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
			catch (Exception e) { DSDebug.Verbose("[圣所] 超神记录迁移跳过: " + e.Message); }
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
					try { DivineNameRegistry.ReleaseByOwner(god.ActorUid, name); } catch (Exception) { }
				}
			}
		}
	}
}
