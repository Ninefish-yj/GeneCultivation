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
	public static class TrueGodManager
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

		/// <summary>
		/// 移入圣所（v0.18.52 移动语义）：全量快照 + 从当前世界移除单位
		/// 移入后原存档不再存在该单位；数据（ActorData 全量+亚种/氏族/文化/语言）完整保留，可在任意存档放置。
		/// 仅超神级（13阶）单位可移入。
		/// </summary>
		// v0.26.106：自动移入圣所的重入保护（放置/恢复期间不能再次触发，否则会互相递归）
		private static bool _autoSanctuaryInProgress;

		/// <summary>
		/// v0.26.106：超神（13 阶）诞生时**自动移入圣所**——快照 + 离开当前世界。
		/// 由 RealmJudge.HandleTrueGodBirth 调用；可用配置 `AutoSanctuaryOnOvergod` 关闭。
		/// 跳过条件：已在圣所记录里 / 在维度空间中 / 放置恢复期间 / 关闭配置。
		/// </summary>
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
				catch (Exception) { }
				DSDebug.Verbose($"[圣所] {baseName} 成就超神，已自动移入圣所（可在任意存档放置）");
				return true;
			}
			catch (Exception e)
			{
				DSDebug.Warning("[圣所] 自动移入失败: " + e.Message);
				return false;
			}
			finally
			{
				_autoSanctuaryInProgress = false;
			}
		}

		/// <summary>放置/恢复期间置位，避免自动移入逻辑在注入过程中再次触发</summary>
		public static void SetAutoSanctuarySuspended(bool pSuspended)
		{
			_autoSanctuaryInProgress = pSuspended;
		}
		/// <summary>
		/// v0.26.121：**死亡自动入圣所/回归池**。
		/// 13 阶超神陨落 → 记入圣所（不删任何东西，单位本来就死了；之后可从圣所放置归来）；
		/// 12 阶真神陨落 → 记入神系回归池。
		/// 由 EventHooks.OnActorDeath 调用（此时 data 仍完整，快照可用）。
		/// </summary>
		public static void EnshrineOnDeath(Actor deadActor)
		{
			try
			{
				if (deadActor == null || World.world == null) return;
				int tier = CultivationData.GetRealmTier(deadActor);
				if (tier < 12) return;

				string uid = UnitIdentity.GetUid(deadActor);
				string baseName = Code.Realm.TitleSuffixManager.GetBaseName(deadActor);

				// 圣所派遣出来的实例：记录本来就存在，只提示"魂归圣所"，不再重复快照
				if (IsSanctuaryBorn(deadActor) || (!string.IsNullOrEmpty(uid) && HasRecordByUid(uid)))
				{
					try
					{
						Code.Core.DSNotificationManager.NotifyInfo(baseName + " 陨落，魂归圣所——日后仍可再度降临");
					}
					catch (Exception) { }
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
				catch (Exception) { }

				DSDebug.Verbose($"[圣所] {baseName}（{tier} 阶）陨落，已自动记入{(tier >= 13 ? "圣所" : "回归池")}");
			}
			catch (Exception e)
			{
				DSDebug.Warning("[圣所] 死亡自动记录失败: " + e.Message);
			}
		}

		/// <summary>v0.26.121：是否已有同 UID 的圣所记录</summary>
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
			catch (Exception) { return false; }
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

					// 按名称+起源世界复合键去重（同名不同世界的真神允许共存）
					// v0.26.57：同 UID 视为同一角色（名字可能已被称号/改名影响）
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

				// 移动语义：从当前世界移除（原存档不再存在该单位；不走死亡链，无尸体/墓碑）
				actor.removeByMetamorphosis();

				DSDebug.Verbose($"[GeneCultivation] 真神 {godData.Name} 已移入圣所（全量数据+离开当前世界），当前共有 {_globalData.TrueGods.Count} 位");
				return godData;
			}
			catch (Exception e)
			{
				DSDebug.Error($"[GeneCultivation] 移入圣所失败: {e.Message}");
				return null;
			}
		}

		/// <summary>
		/// 构建真神整档快照（公共抽取：圣所移动仓与神系回归池共用）
		/// 冻结单位数据到最新（原版 save 前置）→ 全量快照（ActorData+亚种/氏族/文化/语言+业务字段）
		/// </summary>
		private static TrueGodData BuildTrueGodData(Actor actor)
		{
			actor.prepareForSave();
			string godName = TitleSuffixManager.GetBaseName(actor);   // v0.26.57：只记本名，不记展示装饰
			string currentWorld = World.world?.name ?? "Unknown";

			var entry = new TrueGodData
			{
				Name = godName,
				ActorUid = UnitIdentity.EnsureUid(actor),   // v0.26.57：记录稳定身份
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

			// v0.26.54：整档快照若序列化失败会静默为 null，放置时会走"新建单位"降级路径（即"什么都是新的"）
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

		/// <summary>
		/// 获取所有真神列表
		/// </summary>
		public static List<TrueGodData> GetAllTrueGods()
		{
			lock (_lock)
			{
				if (!_initialized) Init();
				return new List<TrueGodData>(_globalData.TrueGods);
			}
		}

		/// <summary>
		/// 获取真神总数
		/// </summary>
		public static int GetTrueGodCount()
		{
			lock (_lock)
			{
				if (!_initialized) Init();
				return _globalData.TrueGods.Count;
			}
		}

		/// <summary>
		/// 清空所有真神（管理功能，谨慎使用）
		/// </summary>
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

		/// <summary>
		/// 删除单个真神（按名称+起源世界）
		/// v0.18.85：联动清理——圣所与神系回归池的同一单位一并删除（彻底清除跨存档数据，不留残留）
		/// </summary>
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
				// 联动清理回归池同名记录（跨存档池——删除圣所单位时一并清除，避免文件夹残留）
				var rein = _globalData.Reincarnations.FirstOrDefault(g => g.Name == name && g.OriginWorld == originWorld);
				if (rein != null)
				{
					_globalData.Reincarnations.Remove(rein);
				}
				SaveGlobalData();
				// v0.26.59：记录删除 → 同步释放该角色占用的神名（否则名字永久被占，重新登神会登记失败）
				try { DivineNameRegistry.ReleaseByOwner(god?.ActorUid, name); } catch (Exception) { }
			}
		}

		/// <summary>
		/// v0.26.59：清理孤儿神名——占用者既不在世界、也不在圣所/回归池记录里 → 释放。
		/// 挂读档与世界初始化时调用（轻量：只扫注册表 + 两次池内查找）。
		/// </summary>
		public static int ReleaseOrphanDivineNames()
		{
			try
			{
				if (!_initialized) Init();
				return DivineNameRegistry.ReleaseOrphans((uid, ownerName) =>
				{
					try
					{
						// ① 世界里还在（UID 优先，退回名字）
						if (World.world?.units != null && World.world.units.units_only_alive != null)
						{
							foreach (var a in World.world.units.units_only_alive)
							{
								if (a == null || !a.isAlive()) continue;
								if (!string.IsNullOrEmpty(uid) && UnitIdentity.GetUid(a) == uid) return true;
								if (string.IsNullOrEmpty(uid) && !string.IsNullOrEmpty(ownerName) && a.getName() == ownerName) return true;
							}
						}
						// ② 圣所 / 回归池里还有记录（跨存档身份仍存在）
						bool inPool = _globalData.TrueGods.Any(g => (!string.IsNullOrEmpty(uid) && g.ActorUid == uid)
							|| (string.IsNullOrEmpty(uid) && g.Name == ownerName))
							|| _globalData.Reincarnations.Any(g => (!string.IsNullOrEmpty(uid) && g.ActorUid == uid)
							|| (string.IsNullOrEmpty(uid) && g.Name == ownerName));
						return inPool;
					}
					catch (Exception) { return true; }
				});
			}
			catch (Exception e)
			{
				DSDebug.Verbose("[GeneCultivation] 孤儿神名清理跳过: " + e.Message);
				return 0;
			}
		}

		// ============================================================
		//  神系回归池（v0.18.83 跨存档跨存档 + 席位轮换）
		//  - 自动入池：登神级(11)/真神(12)/超神(13)突破瞬间快照（复制，不移动世界）
		//  - 席位轮换（避免永远是同一个单位）：
		//      ① 段位分档容量：11阶池≤16 / 12阶池≤7 / 13阶池≤3（对应世界名额）
		//      ② 满员顶替：新入池者顶掉同段位最老（入池时间最早），席位必然流转
		//      ③ 回归即出池：召回新世界后从池中删除（同一快照最多回归 1 次）
		//      ④ 升级迁移：单位升入更高段位时，从低段位池移除（每单位占一席）
		// ============================================================

		/// <summary>
		/// v0.26.61：回归池容量**放大到世界名额的数倍**——池子是"历代名将陈列馆"，
		/// 世界名额（13阶≤3 / 12阶≤7）只约束"同时在世"，不该约束"历代能留几个"。
		/// 世界名额挑战机制不受影响（在 `RealmJudge.EnsureTierSlot`）。
		/// 旧值：T13=3 / T12=7 / T11=16（与世界名额相同）
		/// </summary>
		/// <summary>
		/// 自动入池（突破回调调用）：真神级及以上（12-13阶）单位突破瞬间复制快照入回归池。
		/// v0.18.98 登神级（11阶）不再入池：登神仍是"人间巅峰"的凡躯极限，不具备跨存档神格；
		/// 只有真神/超神拥有神格，可进入跨存档体系（回归池）与圣所（仅13阶可移入）。
		/// 单位继续留在当前世界；池满时顶替同段位最老，席位轮换。
		/// </summary>
		public static void AutoEnshrineGod(Actor actor)
		{
			if (actor == null || !actor.isAlive() || World.world == null) return;
			int tier = CultivationData.GetRealmTier(actor);
			// v0.26.72：回归池**只收真神（12 阶）**——超神（13 阶）的跨存档归属「圣所」，两池不再重叠
			if (tier != 12) return;

			try
			{
				TrueGodData godData = BuildTrueGodData(actor);


				lock (_lock)
				{
					if (!_initialized) Init();
					var pool = _globalData.Reincarnations;

					// ④ 升级迁移：先移除同名（跨段位占位）——单位升段后以新段位重新入池
					var existing = pool.FirstOrDefault(g => g.Name == godData.Name && g.OriginWorld == godData.OriginWorld);
					if (existing != null) pool.Remove(existing);

					// v0.26.74：名册**不再因满员移除记录**（原来是顶掉最早入池的那位，等于悄悄删档）
					// 现在是无上限累积；超过 500 条只打告警，不删任何记录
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


		/// <summary>
		/// 世界内是否已有同名存活单位（v0.18.95 防降临重复）。
		/// 根因：回归池降临/圣所放置只向世界生成新实例、不查重，导致同一角色在世界出现双份，
		/// 原版收藏夹（遍历 World.world.units 无去重）随之重复显示。
		/// 语义：单位名即角色身份标识——同名存活单位已存在时，不再重复生成。
		/// </summary>
		/// <summary>
		/// v0.26.64：该记录的角色是否已在当前世界（UID 优先，退回本名）。
		/// 放置/召唤入口统一用它判重，避免"世界里已有同名单位还能再放一个"。
		/// </summary>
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
					// v0.26.64：必须比较**本名**——getName() 返回的是展示名（"称号 - 本名-超神级"），
					// 与记录里的本名永远不相等，导致"世界里已有同名单位"检测形同虚设、可以无限重复放置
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

		/// <summary>
		/// 召回回归池单位到当前世界（新世界开局注入）。
		/// ③ 回归即出池：召回成功即从池中删除（一次性），席位空出给新突破者。
		/// v0.18.95 防重复：候选若已在世间（同名存活），仅出池流转席位，不再生成新实例。
		/// </summary>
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

					// 随机取 count 个（打乱，避免每次都是同一批最强单位）
					var candidates = pool.OrderBy(g => Guid.NewGuid()).Take(count).ToList();
					foreach (var god in candidates)
					{
						// v0.18.95 已在世间：视为已回归，出池流转席位（避免世界出现同名双份）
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

		/// <summary>
		/// 神名念诵召唤（v0.18.86）：随机召回回归池 1 位神到当前世界（回归即出池，席位轮换）。
		/// 返回召回单位名称（无神可召/失败返回 null）。
		/// v0.18.95 防重复：跳过世界内已同名存活的神；若池内全部神均已降临世间，清池流转席位。
		/// </summary>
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

					// 随机取 1 位（打乱，避免永远召唤同一批）；跳过世界已同名的（防重复降临）
					var god = pool.OrderBy(g => Guid.NewGuid()).FirstOrDefault(g => !IsNamePresentInWorld(g.Name));
					if (god == null)
					{
						// 池内所有神均已降临世间：清池流转席位（避免"永远召不出"的僵尸记录）
						foreach (var stale in pool.ToList()) pool.Remove(stale);
						SaveGlobalData();
						DSDebug.Verbose("[GeneCultivation] 神名念诵：回归池所有神均已在世间，池清空流转席位");
						return null;
					}
					Actor spawned = SpawnTrueGod(god);
					if (spawned != null && spawned.isAlive())
					{
						// v0.47.85：复活/降临后立刻确保宗教（不等年度兜底）
						try { Code.Realm.VanillaIntegration.TryCreateReligion(spawned); } catch (System.Exception) { }
						RecordSummonedWorld(god); // v0.18.96 本世界留痕：曾降临此世界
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
		/// <summary>
		/// 指定神名召唤（v0.18.87）：按名称精确匹配回归池单位并召回（回归即出池，席位轮换）。
		/// 念诵神名语义：优先按 DivineName（神名）匹配，未命中则回退按 Name（单位名）匹配。
		/// 返回召回的 TrueGodData（失败返回 null）。
		/// v0.18.95 防重复：目标神已在世间（同名存活）→ 视为已回归，出池流转席位，不再重复降临。
		/// </summary>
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

					// 神名优先（念诵神名语义），回退单位名
					TrueGodData god = pool.FirstOrDefault(g =>
						!string.IsNullOrEmpty(g.DivineName) && g.DivineName == divineName)
						?? pool.FirstOrDefault(g =>
						!string.IsNullOrEmpty(g.DivineNameWest) && g.DivineNameWest == divineName)
						?? pool.FirstOrDefault(g => g.Name == divineName);
					if (god == null) return null;

					// v0.18.95 已在世间：出池流转席位（神已降临，无需重复生成）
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
						// v0.47.85：复活/降临后立刻确保宗教（不等年度兜底）
						try { Code.Realm.VanillaIntegration.TryCreateReligion(spawned); } catch (System.Exception) { }
						RecordSummonedWorld(god); // v0.18.96 本世界留痕：曾降临此世界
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

		/// <summary>记录降临留痕：把当前世界名写入神的数据（v0.18.96 本世界留痕判定用）</summary>
		private static void RecordSummonedWorld(TrueGodData god)
		{
			if (god == null || World.world == null) return;
			string worldName = World.world.name;
			if (string.IsNullOrEmpty(worldName)) return;
			if (god.SummonedWorlds == null) god.SummonedWorlds = new List<string>();
			if (!god.SummonedWorlds.Contains(worldName)) god.SummonedWorlds.Add(worldName);
		}

		/// <summary>获取回归池全部单位（UI 展示用）</summary>
		/// v0.26.72：读档迁移——回归池里若残留超神级（13 阶）记录，搬到圣所（两池不重叠，也不丢数据）。
		/// 旧版本 AutoEnshrineGod 会把 12/13 阶都塞进回归池，造成"同一角色两池都有"。
		/// </summary>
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

		/// <summary>删除回归池单个单位（管理功能）</summary>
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
					// v0.26.59：记录删除 → 释放该角色占用的神名
					try { DivineNameRegistry.ReleaseByOwner(god.ActorUid, name); } catch (Exception) { }
				}
			}
		}

		/// <summary>段位名（11登神/12真神/13超神）</summary>
		private static string GetTierName(int tier)
		{
			if (tier == 13) return "超神级";
			if (tier == 12) return "真神级";
			if (tier == 11) return "登神级";
			return "T" + tier;
		}

		/// <summary>
		/// 放置真神（v0.18.52 移动语义：放置=移动完成）
		/// 整档快照优先：loadObject 全量恢复（所有数据原样，含境界/神名/基因/氏族/文化/语言）；
		/// 旧记录（升级前，无整档）降级：业务字段重建。
		/// </summary>
		public static Actor SpawnTrueGod(TrueGodData godData, string bornSource = "summon")
		{
			if (godData == null || World.world == null) return null;

			// v0.26.64：兜底判重——同名/同 UID 已在世界则拒绝生成（UI 之外的其他调用路径也受保护）
			if (IsGodPresentInWorld(godData))
			{
				DSDebug.Warning($"[圣所] {godData.Name} 已在当前世界存活，拒绝重复放置");
				return null;
			}

			// v0.26.106：放置期间暂停"自动移入圣所"，避免注入过程中再次触发快照/移除
			bool prevSuspended = _autoSanctuaryInProgress;
			_autoSanctuaryInProgress = true;
			try
			{
				Actor god = null;

				// 整档快照优先：所有数据完整保留（v0.18.52）
				if (godData.ActorSnapshot != null)
				{
					god = RestoreFullSnapshot(godData);
					if (god != null && god.isAlive())
					{
						// 神名注册表一致性：整档已含神名（custom_data_string），按现存神名登记（同角色跨存档复刻放行）
						string east = ReadDivineName(god, "divine_name");
						string west = ReadDivineName(god, "divine_name_west");
						Code.Realm.RealmMechanics.RestoreSpawnedGodDivineName(god, east, west);

						FinalizeSpawnedGod(god, godData, bornSource); // v0.18.96 境界/超能/觉醒兜底 + 来源标记
						VerifySpawnedGod(god, godData);
						DSDebug.Verbose($"[TrueGodManager] 真神 {godData.Name} 已整档恢复（移动完成）");
						return god;
					}
					DSDebug.Warning($"[TrueGodManager] 整档恢复失败（{_lastRestoreError ?? "快照恢复返回 null 或单位已死亡"}），回退业务字段重建——这是「放出来不是同一个单位」的根源：降级路径会用 spawnNewUnit 新造身体，外观/基因按字段近似还原");
				}

				// 旧记录降级：业务字段重建（登神亚种基因+境界+特质+神名）
				if (godData.ActorSnapshot == null)
				{
					DSDebug.Warning($"[TrueGodManager] {godData.Name} 没有整档快照（v0.18.52 之前的旧记录）→ 只能降级重建：新身体，外观不会与原单位一致");
				}
				god = SpawnTrueGodLegacy(godData);
				if (god != null && god.isAlive())
				{
					FinalizeSpawnedGod(god, godData, bornSource); // v0.18.96 境界/超能/觉醒兜底 + 来源标记
					VerifySpawnedGod(god, godData);
				}
				_autoSanctuaryInProgress = prevSuspended;   // v0.26.106：恢复自动移入状态
				return god;
			}
			catch (Exception e)
			{
				DSDebug.Warning($"[TrueGodManager] 生成真神失败: {e.Message}");
				_autoSanctuaryInProgress = prevSuspended;
				return null;
			}
		}

		/// <summary>
		/// 放置收尾（v0.18.96）：
		/// ①境界兜底恢复（快照境界强制写回——防 custom_data 载入丢失后单位被当凡人重新觉醒/重新突破）；
		/// ②超能恢复（快照有超能→写回；无→按基因静默定相，不播报，杜绝"播报觉醒但超能不符"）；
		/// ③觉醒状态补全（境界≥1 即超能者）；
		/// ④来源标记（sanctuary=圣所派遣/死亡可回归；summon=回归池念诵召回/记录已出池）。
		/// </summary>
		/// <summary>
		/// v0.26.54：放置后校验并补齐（防"放出来变新人"）。
		/// 校验四件事：①境界是否回到记录值（防从 0 阶重新突破）；②基因是否还在（防重新随机）；
		/// ③超能是否还在（防随机重抽）；④觉醒标记。任何一项缺失都会补齐并打日志。
		/// </summary>
		private static void VerifySpawnedGod(Actor god, TrueGodData godData)
		{
			if (god == null || !god.isAlive() || godData == null) return;
			try
			{
				int beforeTier = CultivationData.GetRealmTier(god);
				int wantTier = Mathf.Clamp(godData.RealmTier, 1, 13);
				if (beforeTier < wantTier)
				{
					CultivationData.RestoreRealmTierQuiet(god, wantTier);   // v0.26.71：静默恢复，不跑突破链
				}

				int geneCount = 0;
				try
				{
					var unlocked = CultivationData.GetUnlockedElements(god);
					geneCount = unlocked != null ? unlocked.Count : 0;
					if (geneCount == 0 && godData.UnlockedElements != null && godData.UnlockedElements.Count > 0)
					{
						foreach (string elementId in godData.UnlockedElements)
						{
							try { CultivationData.UnlockElement(god, elementId); } catch (Exception) { }
						}
						geneCount = CultivationData.GetUnlockedElements(god)?.Count ?? 0;
					}
				}
				catch (Exception) { }

				bool hasGenome = false;
				try
				{
					hasGenome = god.subspecies != null && god.subspecies.nucleus != null
						&& god.subspecies.nucleus.getListForSave() != null
						&& god.subspecies.nucleus.getListForSave().Count > 0;
					if (!hasGenome && godData.Genome != null && godData.Genome.Count > 0)
					{
						RestoreGenome(god, godData.Genome);
						hasGenome = true;
					}
				}
				catch (Exception) { }

				bool hasProto = false;
				try { hasProto = Code.Realm.Prototype.PrototypeRegistry.HasPrototype(god); } catch (Exception) { }

				try { if (!CultivationData.IsAwakened(god)) CultivationData.SetAwakened(god, true); } catch (Exception) { }

				// v0.26.57：把记录的 UID 写回放置出来的单位（身份延续，名字怎么变都不影响）
				if (!string.IsNullOrEmpty(godData.ActorUid)) UnitIdentity.SetUid(god, godData.ActorUid);

				int afterTier = CultivationData.GetRealmTier(god);
				DSDebug.Verbose($"[真神放置] {godData.Name} 记录阶级={godData.RealmTier} 放置前阶级={beforeTier} 修正后阶级={afterTier} 基因={geneCount} 基因组={(hasGenome ? "有" : "无")} 超能={(hasProto ? "有" : "无")}");
				if (afterTier < wantTier)
				{
					DSDebug.Warning($"[真神放置] {godData.Name} 境界写入失败（期望 {wantTier}，实得 {afterTier}），该单位可能会从低阶重新突破");
				}
			}
			catch (Exception ex)
			{
				DSDebug.Warning("[真神放置] 放置后校验异常: " + ex.Message);
			}
		}
		private static void FinalizeSpawnedGod(Actor god, TrueGodData godData, string bornSource)
		{
			if (god == null || !god.isAlive()) return;
			try
			{
				// 1. 境界兜底：快照境界必须恢复（RestoreFullSnapshot 载入异常 / Legacy 旧值均可能丢境界）
				int tier = CultivationData.GetRealmTier(god);
				int wantTier = (godData.RealmTier >= 1 && godData.RealmTier <= 13) ? godData.RealmTier : 11;
				if (tier < wantTier)
				{
					CultivationData.RestoreRealmTierQuiet(god, wantTier);   // v0.26.71：静默恢复，不跑突破链
				}

				// 2. 超能恢复：快照有超能→写回（与快照一致）；无→按基因静默定相（不全局播报）
				bool hasProto = Code.Realm.Prototype.PrototypeRegistry.HasPrototype(god);
				try
				{
					if (!hasProto && godData.ActorSnapshot?.custom_data_string != null)
					{
						string protoId = null;
						godData.ActorSnapshot.custom_data_string.TryGetValue("ds_prototype", out protoId);
						if (!string.IsNullOrEmpty(protoId))
						{
							var data = Code.Data.ActorDataAccessor.GetData(god);
							if (data != null)
							{
								Code.Data.CultivationData.EnsureCustomDataInitialized(god);
								if (data.custom_data_string != null)
								{
									data.custom_data_string["ds_prototype"] = protoId;
									foreach (string k in new[] { "ds_prototype_origin", "ds_prototype_evolve_count", "ds_prototype_awaken_year" })
									{
										string v = null;
										string existing = null;
										if (godData.ActorSnapshot.custom_data_string.TryGetValue(k, out v) && !string.IsNullOrEmpty(v) && !data.custom_data_string.TryGetValue(k, out existing))
											data.custom_data_string[k] = v;
									}
									hasProto = true;
								}
							}
						}
					}
					if (!hasProto && godData.UnlockedElements != null && godData.UnlockedElements.Count > 0)
					{
						// 旧记录（无快照超能数据）：按恢复的基因静默定相，与基因一致（不播报）
						Code.Realm.Prototype.GeneAffinityBridge.SyncAffinities(god);
						Code.Realm.Prototype.GeneAffinityBridge.RollPrototype(god);
					}
				}
				catch (System.Exception ex) { Code.Core.DSDebug.Warning("[GeneCultivation] 放置超能恢复异常: " + ex.Message); }

				// 3. 觉醒状态：境界≥1 即超能者（防被当凡人重新觉醒）
				try { if (!CultivationData.IsAwakened(god)) CultivationData.SetAwakened(god, true); } catch { }

				// 4. 来源标记（sanctuary=圣所派遣/死亡可回归；summon=回归池召回/记录已出池）
				try
				{
					var data = Code.Data.ActorDataAccessor.GetData(god);
					if (data != null)
					{
						Code.Data.CultivationData.EnsureCustomDataInitialized(god);
						if (data.custom_data_string != null)
						{
							string mark = string.IsNullOrEmpty(bornSource) ? "summon" : bornSource;
							data.custom_data_string["ds_sanctuary_born"] = mark;
						}
					}
				}
				catch { }
			}
			catch (System.Exception ex)
			{
				Code.Core.DSDebug.Warning("[GeneCultivation] 放置收尾异常: " + ex.Message);
			}
		}

		/// <summary>圣所是否存在该名字的记录（派遣单位死亡回归判定：有记录→可再次派遣）</summary>
		public static bool HasSanctuaryRecord(string name)
		{
			if (string.IsNullOrEmpty(name)) return false;
			try
			{
				lock (_lock) { if (!_initialized) Init(); }
				// v0.26.64：兼容传入展示名（带称号/境界后缀）——先用本名剥一次再比
				string baseName = Code.Realm.TitleSuffixManager.StripOurDecorations(name);
				if (string.IsNullOrEmpty(baseName)) baseName = name;
				return _globalData.TrueGods.Any(g => g.Name == name || g.Name == baseName);
			}
			catch (Exception) { return false; }
		}

		/// <summary>是否圣所派遣单位（仅 sanctuary 来源：死亡回归提示；免被当凡人重新觉醒）</summary>
		public static bool IsSanctuaryBorn(Actor actor)
		{
			if (actor == null) return false;
			try
			{
				var data = Code.Data.ActorDataAccessor.GetData(actor);
				if (data == null || data.custom_data_string == null) return false;
				string v = null;
				return data.custom_data_string.TryGetValue("ds_sanctuary_born", out v) && v == "sanctuary";
			}
			catch { return false; }
		}

		/// <summary>
		/// 整档恢复（v0.18.52）：亚种/文化/语言/氏族各自 loadObject 重建（换新id），
		/// 单位 ActorData 注入 units.loadObject——数据 100% 原样，境界/神名/基因等 custom_data 全部保留。
		/// </summary>
		private static Actor RestoreFullSnapshot(TrueGodData godData)
		{
			try
			{
				var subspeciesData = DeepCopy(godData.SubspeciesSnapshot);
				var languageData = DeepCopy(godData.LanguageSnapshot);
				var cultureData = DeepCopy(godData.CultureSnapshot);
				var clanData = DeepCopy(godData.ClanSnapshot);
				var data = DeepCopy(godData.ActorSnapshot);
				if (data == null) { _lastRestoreError = "ActorData 反序列化为 null"; return null; }

				// v0.26.55：快照 JSON 往返可能产生损坏的 custom_data 容器（内部 dict 为 null）→ 原版存档会 NRE，先修
				RepairSnapshotData(data);
				RepairSnapshotData(subspeciesData);
				RepairSnapshotData(languageData);
				RepairSnapshotData(cultureData);
				RepairSnapshotData(clanData);

				// 亚种合法性校验：species_id 在当前世界不存在 → 加载进去会得到"空亚种"，存档直接 NRE
				if (subspeciesData != null)
				{
					try
					{
						if (string.IsNullOrEmpty(subspeciesData.species_id) || AssetManager.actor_library.get(subspeciesData.species_id) == null)
						{
							DSDebug.Warning($"[真神恢复] {godData.Name} 的亚种种族 {subspeciesData.species_id} 在当前世界不存在，跳过亚种恢复");
							subspeciesData = null;
						}
					}
					catch (Exception) { subspeciesData = null; }
				}

				// 关联数据重建（沿用原版 loadObject 载入；id 全部换新，避免与目标存档冲突）
				var ms = Code.Core.DSReflectionHelper.GetMapStats();
				if (subspeciesData != null)
				{
					subspeciesData.id = ms.getNextId("subspecies");
					subspeciesData.created_time = ms.world_time;
					data.subspecies = subspeciesData.id;
					World.world.subspecies.loadObject(subspeciesData);
				}
				if (languageData != null)
				{
					languageData.id = ms.getNextId("language");
					languageData.created_time = ms.world_time;
					data.language = languageData.id;
					World.world.languages.loadObject(languageData);
				}
				if (cultureData != null)
				{
					cultureData.id = ms.getNextId("culture");
					cultureData.created_time = ms.world_time;
					data.culture = cultureData.id;
					World.world.cultures.loadObject(cultureData);
				}
				if (clanData != null)
				{
					clanData.id = ms.getNextId("clan");
					clanData.created_time = ms.world_time;
					data.clan = clanData.id;
					World.world.clans.loadObject(clanData);
				}

				// 单位本体：换新id、落到生成点、注入世界
				data.id = ms.getNextId("unit");
				WorldTile tile = FindSpawnTile();
				if (tile == null) { _lastRestoreError = "找不到可生成地块"; return null; }
				if (World.world.cities.get(data.cityID) == null) data.cityID = -1;
				data.homeBuildingID = -1;
				data.transportID = -1;
				data.x = tile.pos.x;
				data.y = tile.pos.y;

				// v0.26.53：跨存档外来引用一律清空——旧 id 在新世界里可能指向别的对象（阵列/宗教/家族/情人/军队），
				// 这是"放置出来的不是原来那个角色"（换脸/换种族/挂到别人名下）的主要来源之一
				data.army = -1;
				data.plot = -1;
				data.religion = -1;
				data.family = -1;
				data.lover = -1;
				data.best_friend_id = -1;
				data.civ_kingdom_id = -1;

				// v0.26.53：亚种快照缺失时，旧 subspecies id 在新世界会解析成"别的亚种"（外观完全变人）→ 清掉并回退到记录种族
				if (subspeciesData == null)
				{
					data.subspecies = -1;
					try
					{
						if (!string.IsNullOrEmpty(godData.Race) && AssetManager.actor_library.get(godData.Race) != null)
							data.asset_id = godData.Race;
					}
					catch { }
					DSDebug.Warning($"[真神恢复] {godData.Name} 缺少亚种快照，已清空外来亚种引用并回退种族 {data.asset_id}");
				}
				else if (!string.IsNullOrEmpty(data.asset_id))
				{
					try
					{
						if (AssetManager.actor_library.get(data.asset_id) == null)
						{
							DSDebug.Warning($"[真神恢复] {godData.Name} 的种族 {data.asset_id} 在当前世界不存在，回退 {godData.Race}");
							if (!string.IsNullOrEmpty(godData.Race) && AssetManager.actor_library.get(godData.Race) != null)
								data.asset_id = godData.Race;
						}
					}
					catch { }
				}

				// v0.26.75：loadObject 会返回新对象——直接拿它，别再去 units_only_alive 里找（那边可能还没登记）
				Actor restored = World.world.units.loadObject(data);

				if (restored == null) restored = GetActorById(data.id);
				if (restored != null && !restored.isAlive())
				{
					// 对象池取出的实例 _alive 可能是 false（未走 revive）——只重置默认位，不改 data
					try { restored.revive(); } catch (Exception) { }
					try { World.world.units.somethingChanged(); } catch (Exception) { }
					DSDebug.Verbose($"[真神恢复] {godData.Name} 载入后处于死亡态，已强制复活（revive）");
				}
				if (restored == null || !restored.isAlive())
				{
					_lastRestoreError = "loadObject 返回 null 或对象无法恢复为存活状态";
					try { if (restored != null) World.world.units.removeObject(restored); } catch (Exception) { }
					return null;
				}
				try
				{
					if (restored != null)
					{
						string gotAsset = ReadAssetId(restored) ?? "?";
						string gotSub = restored.subspecies != null ? (restored.subspecies.data?.species_id ?? "?") : "none";
						DSDebug.Verbose($"[真神恢复] {godData.Name} 快照种族={data.asset_id} 亚种快照={(subspeciesData != null ? (subspeciesData.species_id ?? "?") : "null")} → 实得种族={gotAsset} 亚种={gotSub} 皮肤={restored.subspecies?.data?.skin_id ?? -1}");
					}
				}
				catch { }
				return restored;
			}
			catch (Exception e)
			{
				_lastRestoreError = e.GetType().Name + ": " + e.Message;
				DSDebug.Warning($"[TrueGodManager] 整档恢复异常: {_lastRestoreError}");
				return null;
			}
		}

		/// <summary>按 id 从世界取单位实例（loadObject 注入后拿回 Actor）</summary>
		private static Actor GetActorById(long id)
		{
			try
			{
				if (World.world?.units == null) return null;
				var units = World.world.units.units_only_alive;
				if (units == null) return null;
				for (int i = 0; i < units.Count; i++)
				{
					var a = units[i];
					if (a != null && a.getID() == id) return a;
				}
			}
			catch (Exception) { }
			return null;
		}

		/// <summary>旧记录降级路径（无整档快照）：按业务字段重建（原 v0.18.51 逻辑）</summary>
		private static Actor SpawnTrueGodLegacy(TrueGodData godData)
		{
			if (godData == null || World.world == null) return null;

			try
			{
				// 1. 确定种族：优先真神记录的真实种族
				string assetId = godData.Race;
				if (string.IsNullOrEmpty(assetId) || assetId == "Unknown")
				{
					assetId = PickRandomRaceId();
					if (string.IsNullOrEmpty(assetId)) return null;
				}

				// 2. 找生成位置（非液体地面 tile）
				WorldTile tile = FindSpawnTile();
				if (tile == null) { _lastRestoreError = "找不到可生成地块"; return null; }

				// 3. 按原种族生成单位（pMiracleSpawn=true 奇迹生成、pAdultAge=true 成年体）
				Actor god = World.world.units.spawnNewUnit(assetId, tile, false, true, 6f, null, false, true);
				if (god == null || !god.isAlive()) return null;

				// 4. 恢复真神身份与数据（名字/境界/能量/掌控/失控/已解锁元素）
				god.setName(godData.Name);

				// 真·复刻：先重建基因序列（专属亚种），再登神升华（升华会基于恢复后的基因做协调效应）
				RestoreGenome(god, godData.Genome);

				// 恢复境界：按快照恢复（登神=11/真神=12/超神=13），不再硬编码 13——v0.18.96 修复
				// "登神放出来变超神"（旧代码一律 SetRealmTier(god,13)，登神放置后跳到超神、真神阶被跳过）；
				// allowBigJump 跳过跳阶限制（放置=直接恢复，不是从 0 突破）；
				// suppressBirth 跳过完整诞生链（切纪元/弹通知/重复存档在 OnGUI 点击帧内执行易原生崩溃）
				int restoreTier = (godData.RealmTier >= 11 && godData.RealmTier <= 13) ? godData.RealmTier : 11;
				CultivationData.RestoreRealmTierQuiet(god, restoreTier);   // v0.26.71：静默恢复，不跑突破链
				// v0.26.65：写完立刻校验——写不进去就会从 0 阶重新走突破流程（不是同一单位的观感根源之一）
				{
					int wroteTier = CultivationData.GetRealmTier(god);
					if (wroteTier < restoreTier)
					{
						DSDebug.Error($"[TrueGodManager] {godData.Name} 降级重建时境界写入失败（期望 {restoreTier}，实得 {wroteTier}）——该单位会从低阶重新突破");
						CultivationData.RestoreRealmTierQuiet(god, restoreTier);   // v0.26.71：静默恢复，不跑突破链
					}
				}
				CultivationData.SetEnergy(god, godData.Qi);
				CultivationData.SetMastery(god, godData.Mastery);
				CultivationData.SetTurbulence(god, godData.Turbulence);
				if (godData.UnlockedElements != null)
				{
					foreach (string elementId in godData.UnlockedElements)
					{
						try { CultivationData.UnlockElement(god, elementId); } catch (Exception) { }
					}
				}

				// 真·复刻：恢复特质快照（登神特质/修炼特质/完美生命）
				RestoreTraits(god, godData.Traits);

				// v0.18.51：恢复独属神名（快照有则写回+登记；旧记录无神名则补授唯一神名）
				// 只恢复神名本身，不触发氏族/神眷/宗教/切纪元等诞生链（放置≠诞生）
				Code.Realm.RealmMechanics.RestoreSpawnedGodDivineName(god, godData.DivineName, godData.DivineNameWest);

				DSDebug.Verbose($"[TrueGodManager] 真神 {godData.Name} 已按原种族 {assetId} 放置（基因+特质+神名已复刻）");
				return god;
			}
			catch (Exception e)
			{
				DSDebug.Warning($"[TrueGodManager] 生成真神失败: {e.Message}");
				return null;
			}
		}

		/// <summary>放置=真·复刻：按快照重建基因序列（专属亚种，不污染共享亚种；super/void 反射恢复）</summary>
		private static void RestoreGenome(Actor god, List<ChromosomeData> genome)
		{
			try
			{
				if (god == null || genome == null || genome.Count == 0) return;
				if (god.current_tile == null) return;

				// 创建专属亚种承载基因（登神单位基因是单位独有，不能写入共享亚种）
				Subspecies sp = World.world.subspecies.newSpecies(god.asset, god.current_tile);
				if (sp == null || sp.nucleus == null) return;
				// v0.26.79：放置时新建的亚种也用「称号/神名」命名（13阶=东方神名，其余=基因称号；空则保留原版名）
				try
				{
					string subTitle = null;
					if (CultivationData.GetRealmTier(god) >= 13) subTitle = Code.Realm.RealmMechanics.GetLocalizedDivineName(god);
					if (string.IsNullOrEmpty(subTitle)) subTitle = Code.Realm.TitleSuffixManager.GetElementTitle(god);
					if (!string.IsNullOrEmpty(subTitle))
					{
						Code.Data.SystemManagerExtensions.SetName(sp, string.Format(UI.UILocalization.Get("species_descendant"), subTitle));
					}
				}
				catch (Exception) { }

				// 清空默认染色体，按快照逐条重建（Chromosome public 构造 + genes 公开列表 + Nucleus.addChromosome/setDirty）
				sp.nucleus.reset();
				foreach (ChromosomeData cd in genome)
				{
					string chrType = string.IsNullOrEmpty(cd.chromosome_type) ? "chromosome_medium" : cd.chromosome_type;
					Chromosome chr = new Chromosome(chrType, false);
					foreach (string geneId in cd.loci)
					{
						GeneAsset gene = AssetManager.gene_library.get(geneId);
						if (gene != null) chr.genes.Add(gene);
					}
					// 恢复放大器位/空位（反射写 private readonly 列表内容；失败不影响普通基因）
					try
					{
						var ampField = typeof(Chromosome).GetField("_loci_amplifiers",
							System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
						if (ampField != null && cd.super_loci != null && cd.super_loci.Count > 0)
						{
							((List<int>)ampField.GetValue(chr)).AddRange(cd.super_loci);
						}
					}
					catch (Exception) { }
					try
					{
						var emptyField = typeof(Chromosome).GetField("_loci_empty",
							System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
						if (emptyField != null && cd.void_loci != null && cd.void_loci.Count > 0)
						{
							((List<int>)emptyField.GetValue(chr)).AddRange(cd.void_loci);
						}
					}
					catch (Exception) { }
					sp.nucleus.addChromosome(chr);
				}
				sp.nucleus.setDirty();

				// 切换到专属亚种（原版 public API，与登神升华/维度空间同一套单位亚种切换）
				god.setSubspecies(sp);
				DSDebug.Verbose($"[TrueGodManager] 真神 {god.getName()} 基因序列已复刻（{genome.Count} 条染色体）");
			}
			catch (Exception e)
			{
				DSDebug.Warning($"[TrueGodManager] 恢复基因序列失败: {e.Message}");
			}
		}

		/// <summary>恢复特质快照（addTrait 底层不拦 can_be_given；失败逐个跳过）</summary>
		private static void RestoreTraits(Actor god, List<string> traits)
		{
			if (god == null || traits == null) return;
			foreach (string traitId in traits)
			{
				if (string.IsNullOrEmpty(traitId)) continue;
				try { god.addTrait(traitId, false); }
				catch (Exception) { }
			}
		}

		/// <summary>读取单位特质快照（ActorData.saved_traits 为 public List<string>，反编译 ActorData.cs:30）</summary>
		private static List<string> ReadSavedTraits(Actor actor)
		{
			try
			{
				ActorData data = actor.getData() as ActorData;
				if (data == null || data.saved_traits == null) return null;
				return new List<string>(data.saved_traits);
			}
			catch (Exception) { return null; }
		}

		/// <summary>读取单位神名键（ActorData.custom_data_string）</summary>
		private static string ReadDivineName(Actor actor, string key)
		{
			try
			{
				var data = ActorDataAccessor.GetData(actor);
				if (data == null || data.custom_data_string == null) return null;
				return data.custom_data_string.TryGetValue(key, out string v) ? v : null;
			}
			catch (Exception) { return null; }
		}

		/// <summary>读取单位真实种族 asset_id（ActorData.asset_id 为 public 属性，反编译 ActorData.cs:121）</summary>
		private static string ReadAssetId(Actor actor)
		{
			try
			{
				if (actor == null) return null;
				ActorData data = actor.getData() as ActorData;
				if (data == null) return null;
				return string.IsNullOrEmpty(data.asset_id) ? null : data.asset_id;
			}
			catch (Exception) { return null; }
		}

		/// <summary>从当前世界随机取一个种族的 asset_id（旧真神记录无种族时的回退）</summary>
		private static string PickRandomRaceId()
		{
			try
			{
				if (World.world == null || World.world.units == null) return null;
				List<Actor> alive = World.world.units.units_only_alive;
				if (alive == null || alive.Count == 0) return null;
				for (int i = 0; i < 20; i++)
				{
					Actor a = alive[UnityEngine.Random.Range(0, alive.Count)];
					if (a == null) continue;
					string id = ReadAssetId(a);
					if (!string.IsNullOrEmpty(id)) return id;
				}
				return null;
			}
			catch (Exception) { return null; }
		}

		/// <summary>找一个非液体地面 tile（与 DimensionWorldManager.GetSpawnTile 同思路）</summary>
		private static WorldTile FindSpawnTile()
		{
			try
			{
				if (MapBox.instance == null) return null;
				FieldInfo field = typeof(MapBox).GetField("tiles_list",
					BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
				WorldTile[] list = field != null ? field.GetValue(MapBox.instance) as WorldTile[] : null;
				if (list == null || list.Length == 0) return null;

				for (int i = 0; i < 50; i++)
				{
					WorldTile t = list[UnityEngine.Random.Range(0, list.Length)];
					if (t != null && !t.is_liquid) return t;
				}
				for (int i = 0; i < list.Length; i++)
				{
					if (list[i] != null && !list[i].is_liquid) return list[i];
				}
				return null;
			}
			catch (Exception) { return null; }
		}

	}
}




