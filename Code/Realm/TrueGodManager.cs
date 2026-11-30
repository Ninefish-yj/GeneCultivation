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
		[Serializable]
		public class TrueGodData
		{
			public string Name;
			public string Race;
			public int RealmTier;
			public string DivineName;
			public string DivineNameWest;
			public List<string> UnlockedElements;
			public List<string> ActiveCombos;
			public float Qi;
			public float Mastery;
			public float Turbulence;
			public float EnlightenmentExp;
			public long AscensionTime;
			public string OriginWorld;
			public int KillCount;
			public int YearsLived;
			public List<ChromosomeData> Genome;
			public List<string> Traits;

			public ActorData ActorSnapshot;
			public SubspeciesData SubspeciesSnapshot;
			public CultureData CultureSnapshot;
			public LanguageData LanguageSnapshot;
			public ClanData ClanSnapshot;

			public long EnshrineTime;
			public int ReturnCount;

			public List<string> SummonedWorlds;

			public string ActorUid;
		}

		[Serializable]
		public class TrueGodGlobalData
		{
			public List<TrueGodData> TrueGods = new List<TrueGodData>();
			public int TotalTrueGods = 0;
			public long LastUpdateTime = 0;

			public List<TrueGodData> Reincarnations = new List<TrueGodData>();
		}

		private static TrueGodGlobalData _globalData;
		private static bool _initialized = false;
		private static readonly object _lock = new object();

		private static readonly JsonSerializerSettings PrivateSettings = new JsonSerializerSettings
		{
			ContractResolver = new DefaultContractResolver
			{
#pragma warning disable 618
				DefaultMembersSearchFlags = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance
#pragma warning restore 618
			}
		};

		private static TData DeepCopy<TData>(TData data) where TData : class
		{
			if (data == null) return null;
			try
			{
				return JsonConvert.DeserializeObject<TData>(
					JsonConvert.SerializeObject(data, Formatting.None, PrivateSettings), PrivateSettings);
			}
			catch (Exception) { return null; }
		}

		private static string _lastRestoreError;

		private static void RepairSnapshotData(object pData)
		{
			if (pData == null) return;
			try
			{
				var type = pData.GetType();
				foreach (var f in type.GetFields(System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic))
				{
					if (!f.Name.StartsWith("custom_data_")) continue;
					object container = f.GetValue(pData);
					if (container == null) continue;
					var dictField = container.GetType().GetField("dict", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic);
					if (dictField == null) continue;
					if (dictField.GetValue(container) == null)
					{
						f.SetValue(pData, null);
					}
				}
			}
			catch (Exception) { }
		}

		public static void RepairBrokenWorldObjects()
		{
			try
			{
				if (World.world == null || World.world.subspecies == null) return;
				var broken = new System.Collections.Generic.List<Subspecies>();
				foreach (var sub in World.world.subspecies)
				{
					if (sub == null || sub.data == null) { broken.Add(sub); continue; }
					RepairSnapshotData(sub.data);
					try
					{
						if (string.IsNullOrEmpty(sub.data.species_id) || AssetManager.actor_library.get(sub.data.species_id) == null)
							broken.Add(sub);
					}
					catch (Exception) { }
				}
				int removed = 0;
				foreach (var b in broken)
				{
					try { if (b != null) { World.world.subspecies.removeObject(b); removed++; } } catch (Exception) { }
				}
				if (removed > 0)
				{
					DSDebug.Warning($"[GeneCultivation] 已清理 {removed} 个损坏亚种（防止自动存档 NRE）");
				}
			}
			catch (Exception e)
			{
				DSDebug.Verbose("[GeneCultivation] 亚种清理跳过: " + e.Message);
			}
		}
		private static string GlobalDataPath
		{
			get
			{
				string dataDir = Path.Combine(
					Application.persistentDataPath,
					"GeneCultivation", "data"
				);
				if (!Directory.Exists(dataDir))
				{
					Directory.CreateDirectory(dataDir);
				}
				string newFile = Path.Combine(dataDir, "true_gods_global.json");
				string legacyDir = Path.Combine(Application.persistentDataPath, "DivineAscension", "data");
				string legacyFile = Path.Combine(legacyDir, "true_gods_global.json");
				if (!File.Exists(newFile) && File.Exists(legacyFile))
				{
					try { File.Copy(legacyFile, newFile); } catch { }
				}
				return newFile;
			}
		}

		public static void Init()
		{
			lock (_lock)
			{
				if (_initialized) return;
				_initialized = true;

				LoadGlobalData();
				DSDebug.Verbose($"[GeneCultivation] 真神跨存档系统初始化完成，当前共有 {_globalData.TrueGods.Count} 位真神");
			}
		}

		private static void LoadGlobalData()
		{
			try
			{
				if (File.Exists(GlobalDataPath))
				{
					string json = File.ReadAllText(GlobalDataPath);
					_globalData = JsonConvert.DeserializeObject<TrueGodGlobalData>(json);
					if (_globalData == null)
					{
						_globalData = new TrueGodGlobalData();
					}
					if (_globalData.TrueGods == null)
					{
						_globalData.TrueGods = new List<TrueGodData>();
					}
				}
				else
				{
					_globalData = new TrueGodGlobalData();
					SaveGlobalData();
				}
			}
			catch (Exception e)
			{
				DSDebug.Error($"[GeneCultivation] 加载真神全局数据失败: {e.Message}");
				try
				{
					if (File.Exists(GlobalDataPath))
					{
						string backup = GlobalDataPath + ".corrupt-" + DateTime.Now.ToString("yyyyMMdd_HHmmss");
						File.Copy(GlobalDataPath, backup, true);
						DSDebug.Error($"[GeneCultivation] 损坏数据已备份到 {backup}");
						try
						{
							var lenient = new JsonSerializerSettings { Error = (s, args) => { args.ErrorContext.Handled = true; }, MissingMemberHandling = MissingMemberHandling.Ignore };
							var salvaged = JsonConvert.DeserializeObject<TrueGodGlobalData>(File.ReadAllText(backup), lenient);
							if (salvaged != null)
							{
								if (salvaged.TrueGods == null) salvaged.TrueGods = new List<TrueGodData>();
								if (salvaged.Reincarnations == null) salvaged.Reincarnations = new List<TrueGodData>();
								_globalData = salvaged;
								DSDebug.Warning($"[GeneCultivation] 宽松解析抢救出 圣所 {_globalData.TrueGods.Count} 位 / 回归池 {_globalData.Reincarnations.Count} 条");
								return;
							}
						}
						catch (Exception leanEx) { DSDebug.Error("[GeneCultivation] 宽松解析失败: " + leanEx.Message); }
					}
				}
				catch (Exception) { }
				_globalData = new TrueGodGlobalData();
			}
		}

		private static bool _globalDataDirty;
		private static float _lastGlobalSaveAt = -999f;

		public static void MarkGlobalDataDirty() { _globalDataDirty = true; }

		public static void FlushPendingGlobalData()
		{
			if (!_globalDataDirty) return;
			SaveGlobalDataNow();
		}

		private static void SaveGlobalData()
		{
			float now = UnityEngine.Time.realtimeSinceStartup;
			if (now - _lastGlobalSaveAt < 5f)
			{
				_globalDataDirty = true;
				return;
			}
			SaveGlobalDataNow();
		}

		private static void SaveGlobalDataNow()
		{
			try
			{
				_globalData.LastUpdateTime = DateTime.Now.Ticks;
				string json = JsonConvert.SerializeObject(_globalData, Formatting.Indented);
				string tmp = GlobalDataPath + ".tmp";
				File.WriteAllText(tmp, json);
				if (File.Exists(GlobalDataPath)) File.Delete(GlobalDataPath);
				File.Move(tmp, GlobalDataPath);
				_globalDataDirty = false;
				_lastGlobalSaveAt = UnityEngine.Time.realtimeSinceStartup;
				DSDebug.Verbose($"[圣所] 存档写入：圣所 {_globalData.TrueGods.Count} 位 / 回归池 {_globalData.Reincarnations.Count} 条");
			}
			catch (Exception e)
			{
				DSDebug.Error($"[GeneCultivation] 保存真神全局数据失败: {e.Message}");
			}
		}

	}
}
