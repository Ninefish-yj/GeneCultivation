// ============================================================
// 文件: TrueGodManager.Reincarnation.cs
// 职责: TrueGodManager 的 神系回归池与召唤 部分（v0.48.0 机械拆分）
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
	}
}
