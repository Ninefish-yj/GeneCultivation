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

			/// <summary>
			/// 各世界上次成功降临的年份（世界名 → 年份）。用于同一神在同一世界的念诵冷却。
			/// 新增字段：旧存档缺失时为 null，按“无冷却记录”处理，保持旧档兼容。
			/// </summary>
			public Dictionary<string, long> LastSummonYearByWorld;
		}

		[Serializable]
		public class TrueGodGlobalData
		{
			public const int CurrentSchema = 1;
			public int Schema = CurrentSchema;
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
			catch (System.Exception __safeEx) { Code.Core.Safe.Report("TrueGod", __safeEx); return null; }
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
			catch (System.Exception __safeEx) { Code.Core.Safe.Report("TrueGod", __safeEx); }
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
					catch (System.Exception __safeEx) { Code.Core.Safe.Report("TrueGod", __safeEx); }
				}
				int removed = 0;
				foreach (var b in broken)
				{
					try { if (b != null) { World.world.subspecies.removeObject(b); removed++; } } catch (System.Exception __safeEx) { Code.Core.Safe.Report("TrueGod", __safeEx); }
				}
				if (removed > 0)
				{
					DSDebug.Warning($"[GeneCultivation] 已清理 {removed} 个损坏亚种（防止自动存档 NRE）");
				}
			}
			catch (Exception e)
			{ Code.Core.Safe.Report("TrueGod", e); }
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
					Code.Core.Safe.Run("TrueGod", () => { File.Copy(legacyFile, newFile); });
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
			if (!File.Exists(GlobalDataPath))
			{
				_globalData = new TrueGodGlobalData();
				SaveGlobalData();
				return;
			}
			// 损坏 / 空文件 / 反序列化 null 一律走 SidecarJson 公共重建：坏文件备份为 .corrupt，返回干净空表，_globalData 与列表永不为 null。
			_globalData = SidecarJson.LoadOrRebuild(GlobalDataPath, "TrueGod",
				json => JsonConvert.DeserializeObject<TrueGodGlobalData>(json, PrivateSettings),
				d => JsonConvert.SerializeObject(d, Formatting.Indented, PrivateSettings));
			if (_globalData.TrueGods == null)
			{
				_globalData.TrueGods = new List<TrueGodData>();
			}
			if (_globalData.Reincarnations == null)
			{
				_globalData.Reincarnations = new List<TrueGodData>();
			}
			int ver = SidecarSchema.Normalize(_globalData.Schema);
			if (SidecarSchema.IsFuture(_globalData.Schema, TrueGodGlobalData.CurrentSchema))
				DSDebug.Warning("[GeneCultivation] true_gods_global.json schema v" + ver + " 高于当前 v" + TrueGodGlobalData.CurrentSchema + "，按当前版本宽容读取");
			_globalData.Schema = ver;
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
				_globalData.Schema = TrueGodGlobalData.CurrentSchema;
				string json = JsonConvert.SerializeObject(_globalData, Formatting.Indented);
				AtomicFile.WriteAllText(GlobalDataPath, json);
				_globalDataDirty = false;
				_lastGlobalSaveAt = UnityEngine.Time.realtimeSinceStartup;
				DSDebug.Verbose($"[圣所] 存档写入：圣所 {_globalData.TrueGods.Count} 位 / 回归池 {_globalData.Reincarnations.Count} 条");
			}
			catch (Exception e)
			{ Code.Core.Safe.Report("TrueGod", e); }
		}

	}
}
