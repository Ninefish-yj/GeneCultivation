// ============================================================
// 文件: TrueGodManager.Spawn.cs
// 职责: TrueGodManager 的 真神生成与快照恢复 部分（v0.48.0 机械拆分）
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
