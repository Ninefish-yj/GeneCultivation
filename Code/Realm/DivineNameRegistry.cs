using System;
using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json;
using Code.Data;
using Code.Core;
using UnityEngine;

namespace Code.Realm
{
	public static class DivineNameRegistry
	{
		public static int ReleaseByOwner(string ownerUid, string ownerName)
		{
			if (string.IsNullOrEmpty(ownerUid) && string.IsNullOrEmpty(ownerName)) return 0;
			EnsureLoaded();
			int released = 0;
			lock (_lock)
			{
				var toRemove = new List<string>();
				foreach (var kv in _data.Names)
				{
					var e = kv.Value;
					if (e == null) continue;
					bool same = (!string.IsNullOrEmpty(ownerUid) && e.OwnerUid == ownerUid)
						|| (string.IsNullOrEmpty(e.OwnerUid) && !string.IsNullOrEmpty(ownerName) && e.OwnerName == ownerName);
					if (same) toRemove.Add(kv.Key);
				}
				foreach (var k in toRemove) { _data.Names.Remove(k); released++; }
				if (released > 0)
				{
					_data.TotalTaken = _data.Names.Count;
					Save();
				}
			}
			if (released > 0)
				Code.Core.DSDebug.Verbose($"[GeneCultivation] 已释放神名占用 {released} 条（记录删除）");
			return released;
		}

		public static int ReleaseOrphans(System.Func<string, string, bool> stillExists)
		{
			if (stillExists == null) return 0;
			EnsureLoaded();
			int released = 0;
			lock (_lock)
			{
				var toRemove = new List<string>();
				foreach (var kv in _data.Names)
				{
					var e = kv.Value;
					if (e == null) continue;
					bool alive = false;
					try { alive = stillExists(e.OwnerUid, e.OwnerName); } catch (System.Exception __safeEx) { Code.Core.Safe.Report("DivineNameRegistry", __safeEx); alive = true; }
					if (!alive) toRemove.Add(kv.Key);
				}
				foreach (var k in toRemove) { _data.Names.Remove(k); released++; }
				if (released > 0)
				{
					_data.TotalTaken = _data.Names.Count;
					Save();
				}
			}
			if (released > 0)
				Code.Core.DSDebug.Warning($"[GeneCultivation] 已清理 {released} 条孤儿神名（占用者已不存在于世界与跨存档记录）");
			return released;
		}
		[Serializable]
		public class DivineNameEntry
		{
			public string OwnerName;
			public int OwnerId;
			public string OwnerUid;
			public string WorldName;
			public long TakenAt;
		}

		[Serializable]
		public class RegistryData
		{
			public const int CurrentSchema = 1;
			public int Schema = CurrentSchema;
			public Dictionary<string, DivineNameEntry> Names = new Dictionary<string, DivineNameEntry>();
			public int TotalTaken = 0;
		}

		private static RegistryData _data;
		private static bool _loaded = false;
		private static bool _swept = false;
		private static string _sweptWorld = null;
		private static readonly object _lock = new object();

		private static string FilePath
		{
			get
			{
				string dir = Path.Combine(Application.persistentDataPath, "GeneCultivation", "data");
				if (!Directory.Exists(dir)) Directory.CreateDirectory(dir);
				return Path.Combine(dir, "divine_names.json");
			}
		}

		public static void EnsureLoaded()
		{
			lock (_lock)
			{
				if (_loaded) return;
				_loaded = true;
				// 损坏 / 空文件 / 反序列化 null 一律走 SidecarJson 公共重建：坏文件备份为 .corrupt，返回干净空表，_data 永不为 null。
				_data = SidecarJson.LoadOrRebuild(FilePath, "DivineNameRegistry",
					json => JsonConvert.DeserializeObject<RegistryData>(json),
					d => JsonConvert.SerializeObject(d, Formatting.Indented));
				if (_data.Names == null)
				{
					_data.Names = new Dictionary<string, DivineNameEntry>();
				}
				int ver = SidecarSchema.Normalize(_data.Schema);
				if (SidecarSchema.IsFuture(_data.Schema, RegistryData.CurrentSchema))
					DSDebug.Warning("[GeneCultivation] divine_names.json schema v" + ver + " 高于当前 v" + RegistryData.CurrentSchema + "，按当前版本宽容读取");
				_data.Schema = ver;
				_data.TotalTaken = _data.Names.Count;
			}
		}

		private static void Save()
		{
			lock (_lock)
			{
				try
				{
					_data.TotalTaken = _data.Names.Count;
					_data.Schema = RegistryData.CurrentSchema;
					AtomicFile.WriteAllText(FilePath, JsonConvert.SerializeObject(_data, Formatting.Indented));
				}
				catch (Exception e)
				{ Code.Core.Safe.Report("DivineNameRegistry", e); }
			}
		}

		public static bool IsTaken(string name)
		{
			if (string.IsNullOrEmpty(name)) return false;
			EnsureLoaded();
			lock (_lock)
			{
				return _data.Names.ContainsKey(name);
			}
		}

		public static int Count
		{
			get
			{
				EnsureLoaded();
				lock (_lock) { return _data.Names.Count; }
			}
		}

		private static bool IsOwnerPresentInWorld(DivineNameEntry pEntry)
		{
			try
			{
				if (pEntry == null) return false;
				if (World.world == null || World.world.units == null) return false;
				var units = World.world.units.units_only_alive;
				if (units == null) return false;
				for (int i = 0; i < units.Count; i++)
				{
					var a = units[i];
					if (a == null || !a.isAlive()) continue;
					if (pEntry.OwnerId != 0 && a.getID() == pEntry.OwnerId) return true;
					if (!string.IsNullOrEmpty(pEntry.OwnerUid) && Code.Realm.UnitIdentity.GetUid(a) == pEntry.OwnerUid) return true;
					if (!string.IsNullOrEmpty(pEntry.OwnerName) && a.getName() == pEntry.OwnerName) return true;
				}
			}
			catch (System.Exception __safeEx) { Code.Core.Safe.Report("DivineNameRegistry", __safeEx); }
			return false;
		}
		public static bool Claim(string name, Actor god)
		{
			if (string.IsNullOrEmpty(name) || god == null) return false;
			EnsureLoaded();
			lock (_lock)
			{
				if (_data.Names.TryGetValue(name, out var existing))
				{
					string myUid = Code.Realm.UnitIdentity.GetUid(god);
					if ((!string.IsNullOrEmpty(myUid) && existing.OwnerUid == myUid)
					    || existing.OwnerId == ReadActorId(god)
					    || existing.OwnerName == god.getName())
					{
						return true;
					}
					if (!IsOwnerPresentInWorld(existing))
					{
						_data.Names[name] = new DivineNameEntry
						{
							OwnerName = god.getName(),
							OwnerId = ReadActorId(god),
							OwnerUid = Code.Realm.UnitIdentity.EnsureUid(god),
							WorldName = World.world?.name ?? "Unknown",
							TakenAt = DateTime.Now.Ticks
						};
						Save();
						Code.Core.DSDebug.Verbose($"[GeneCultivation] 神名 {name} 原占用者不在当前世界，已回收给 {god.getName()}");
						return true;
					}
					return false;
				}
				_data.Names[name] = new DivineNameEntry
				{
					OwnerName = god.getName(),
					OwnerId = ReadActorId(god),
					OwnerUid = Code.Realm.UnitIdentity.EnsureUid(god),
					WorldName = World.world?.name ?? "Unknown",
					TakenAt = DateTime.Now.Ticks
				};
				Save();
				return true;
			}
		}

		public static void EnsureSwept()
		{
			EnsureLoaded();
			lock (_lock)
			{
				string worldName = World.world?.name ?? "Unknown";
				if (_swept && _sweptWorld == worldName) return;
				_swept = true;
				_sweptWorld = worldName;
				try
				{
					if (World.world?.units == null) return;
					var units = World.world.units.units_only_alive;
					if (units == null) return;
					int added = 0;
					foreach (var unit in units)
					{
						if (unit == null) continue;
						var data = ActorDataAccessor.GetData(unit);
						if (data?.custom_data_string == null) continue;
						string dn;
						if (data.custom_data_string.TryGetValue("divine_name", out dn) && !string.IsNullOrEmpty(dn))
						{
							if (!_data.Names.ContainsKey(dn))
							{
								_data.Names[dn] = new DivineNameEntry
								{
									OwnerName = unit.getName(),
									OwnerId = ReadActorId(unit),
									WorldName = World.world?.name ?? "Unknown",
									TakenAt = DateTime.Now.Ticks
								};
								added++;
							}
						}
						string dnw;
						if (data.custom_data_string.TryGetValue("divine_name_west", out dnw) && !string.IsNullOrEmpty(dnw))
						{
							if (!_data.Names.ContainsKey(dnw))
							{
								_data.Names[dnw] = new DivineNameEntry
								{
									OwnerName = unit.getName(),
									OwnerId = ReadActorId(unit),
									WorldName = World.world?.name ?? "Unknown",
									TakenAt = DateTime.Now.Ticks
								};
								added++;
							}
						}
					}
					if (added > 0) Save();
					DSDebug.Verbose($"[GeneCultivation] 神名注册表扫描完成，本次登记 {added} 个，累计 {_data.Names.Count} 个");
				}
				catch (Exception e)
				{ Code.Core.Safe.Report("DivineNameRegistry", e); }
			}
		}

		private static int ReadActorId(Actor actor)
		{
			try
			{
				return (int)ActorDataAccessor.GetData(actor).id;
			}
			catch (System.Exception __safeEx) { Code.Core.Safe.Report("DivineNameRegistry", __safeEx); return 0; }
		}
	}
}
