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
	/// <summary>
	/// 真神跨存档互通管理器（v0.18.52 移动语义）
	/// 圣所 = 跨存档移动仓：单位「移入圣所」= 全量数据快照 + 从当前世界移除（原存档不再存在）；
	/// 「放置」= 整档恢复到目标世界 + 删除圣所记录（移动完成）。
	/// 所有数据完整保留：ActorData 全量（含境界/能量/神名/基因等 custom_data）+ 亚种/氏族/文化/语言。
	/// </summary>
	public static partial class TrueGodManager
	{
		/// <summary>
		/// 真神数据结构
		/// </summary>
		[Serializable]
		public class TrueGodData
		{
			public string Name;           // 真神名称
			public string Race;           // 种族
			public int RealmTier;         // 境界（13=真神）
			public string DivineName;     // 神名·东方（v0.18.51：跨存档唯一性——放置时恢复本单位的神名，而非重新分配）
			public string DivineNameWest; // 神名·西方（与东方一一对应）
			public List<string> UnlockedElements; // 已解锁基因
			public List<string> ActiveCombos;     // 已激活组合
			public float Qi;              // 超能能量
			public float Mastery;         // 能力掌控度
			public float Turbulence;      // 失控指数
			public float EnlightenmentExp; // 深度觉醒经验
			public long AscensionTime;    // 奇点时间（Ticks）
			public string OriginWorld;    // 起源世界名称
			public int KillCount;         // 击杀数
			public int YearsLived;        // 存活年数
			public List<ChromosomeData> Genome; // 基因序列快照（nucleus 染色体；ChromosomeData 为原版 [Serializable] 类，Newtonsoft.Json 可直接序列化）
			public List<string> Traits;   // 特质快照（ActorData.saved_traits；含登神特质/修炼特质/完美生命）

			// v0.18.52 整档快照：所有数据完整保留（跨存档移动）。旧记录（升级前）这些字段为 null → 放置走业务字段重建降级路径
			public ActorData ActorSnapshot;       // 单位全量数据（含 custom_data：境界/能量/神名/基因标签等）
			public SubspeciesData SubspeciesSnapshot; // 专属亚种（登神单位基因载体）
			public CultureData CultureSnapshot;  // 所属文化
			public LanguageData LanguageSnapshot; // 所属语言
			public ClanData ClanSnapshot;        // 所属氏族

			// v0.18.83 神系回归池字段（旧存档缺省：0/null 兼容）
			public long EnshrineTime;            // 入池时间（Ticks，轮换顶替依据）
			public int ReturnCount;              // 已回归次数（预留：多段轮换用，当前回归即出池）

			// v0.18.96 本世界留痕：念诵降临过的世界名列表（旧存档缺省 null = 无降临记录）
			public List<string> SummonedWorlds;

			// v0.26.57：跨存档稳定身份（custom_data_string["ds_uid"]）。名字会被称号/改名影响，UID 不会
			public string ActorUid;
		}

		/// <summary>
		/// 真神全局数据列表
		/// </summary>
		[Serializable]
		public class TrueGodGlobalData
		{
			public List<TrueGodData> TrueGods = new List<TrueGodData>();
			public int TotalTrueGods = 0;
			public long LastUpdateTime = 0;

			// v0.18.83 神系回归池：登神级(11)/真神(12)/超神(13)突破时自动快照入池（跨存档）。
			// 与圣所（TrueGods，手动移动仓）独立：入池=复制快照，单位继续留在当前世界。
			public List<TrueGodData> Reincarnations = new List<TrueGodData>();
		}

		private static TrueGodGlobalData _globalData;
		private static bool _initialized = false;
		private static readonly object _lock = new object();

		/// <summary>整档序列化配置：包含非公开成员（ActorData 大量字段/属性为 internal/private，需完整复制所有数据）</summary>
		private static readonly JsonSerializerSettings PrivateSettings = new JsonSerializerSettings
		{
			ContractResolver = new DefaultContractResolver
			{
#pragma warning disable 618
				DefaultMembersSearchFlags = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance
#pragma warning restore 618
			}
		};

		/// <summary>深拷贝（整档快照用：序列化→反序列化，含私有成员；失败返回 null）</summary>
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

		/// <summary>
		/// v0.26.55：修快照里可能损坏的自定义数据容器。
		/// 原版 BaseSystemData.save() 会对每个 custom_data_* 调 checkInt/checkLong/...，
		/// 一旦容器的内部 dict 为 null 就 NRE（自动存档崩溃的直接原因）。
		/// 这里把坏容器整体置 null——原版对 null 容器按"无自定义数据"处理。
		/// </summary>
		/// <summary>v0.26.65：最近一次整档恢复失败的原因（放在日志/提示里，方便定位）</summary>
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

		/// <summary>
		/// v0.26.55：读档后清理"损坏的亚种"——data 为 null / species_id 在当前世界不存在 / 自定义数据容器损坏。
		/// 这类对象会让原版自动存档在 BaseSystemData.checkInit 里 NRE，必须移除。
		/// </summary>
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
		/// <summary>
		/// 全局真神数据文件路径
		/// 存储在data子目录，与日志目录分开，避免清理日志时误删
		/// </summary>
		private static string GlobalDataPath
		{
			get
			{
				// 和游戏其他数据同位置（Application.persistentDataPath）
				// 这样OWL启动器和Steam直接启动都自动匹配，不需要手动处理两个位置
				string dataDir = Path.Combine(
					Application.persistentDataPath,
					"GeneCultivation", "data"
				);
				if (!Directory.Exists(dataDir))
				{
					Directory.CreateDirectory(dataDir);
				}
				// 旧目录数据迁移兼容：新目录无数据时复制旧目录数据，避免改名后丢失跨存档真神记录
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

		/// <summary>
		/// 初始化全局真神数据
		/// </summary>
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

		/// <summary>
		/// 加载全局真神数据
		/// </summary>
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
					// 修复：反序列化时TrueGods可能为null，需要初始化为空列表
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
				// v0.26.64：绝不静默清空——先把坏文件挪开保留，再尽力宽松抢救一次；
				// 之前这里直接 new 空列表，随后任何一次保存都会把圣所/回归池覆盖成空文件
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

		// v0.47.8：全局存档写盘节流。
		// 实测「死亡回调链」出现过单次 14ms —— 12/13 阶陨落时 EnshrineOnDeath 会同步 JSON 序列化 + 文件写入。
		// 高倍速下这类死亡会连续发生，每次都要磁盘 IO。改为「标记脏 + 最多 5 秒真正写一次」，
		// 由 AnnualTickDriver 的 C 级调度定期 Flush（跨存档数据，5 秒延迟可接受）。
		private static bool _globalDataDirty;
		private static float _lastGlobalSaveAt = -999f;

		/// <summary>标记需要写盘（不立即 IO）</summary>
		public static void MarkGlobalDataDirty() { _globalDataDirty = true; }

		/// <summary>如有待写数据则立即写一次（由驱动定期调用）</summary>
		public static void FlushPendingGlobalData()
		{
			if (!_globalDataDirty) return;
			SaveGlobalDataNow();
		}

		/// <summary>
		/// 保存全局真神数据（v0.47.8：5 秒合并写盘；紧急路径用 SaveGlobalDataNow）
		/// </summary>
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
				// v0.26.64：先写临时文件再替换——避免写到一半崩溃把 truegods.json 截断成空文件（=圣所被清空）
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
