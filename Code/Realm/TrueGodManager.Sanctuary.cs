// ============================================================
// 文件: TrueGodManager.Sanctuary.cs
// 职责: TrueGodManager 的 圣所移动与入池清理 部分（v0.48.0 机械拆分）
// ============================================================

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
	}
}
