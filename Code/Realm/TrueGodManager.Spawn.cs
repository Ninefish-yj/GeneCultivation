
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
		private static string GetTierName(int tier)
		{
			if (tier == 13) return "超神级";
			if (tier == 12) return "真神级";
			if (tier == 11) return "登神级";
			return "T" + tier;
		}

		public static Actor SpawnTrueGod(TrueGodData godData, string bornSource = "summon")
		{
			if (godData == null || World.world == null) return null;

			if (IsGodPresentInWorld(godData))
			{
				DSDebug.Warning($"[圣所] {godData.Name} 已在当前世界存活，拒绝重复放置");
				return null;
			}

			bool prevSuspended = _autoSanctuaryInProgress;
			_autoSanctuaryInProgress = true;
			try
			{
				Actor god = null;

				if (godData.ActorSnapshot != null)
				{
					god = RestoreFullSnapshot(godData);
					if (god != null && god.isAlive())
					{
						string east = ReadDivineName(god, "divine_name");
						string west = ReadDivineName(god, "divine_name_west");
						Code.Realm.RealmMechanics.RestoreSpawnedGodDivineName(god, east, west);

						FinalizeSpawnedGod(god, godData, bornSource);
						VerifySpawnedGod(god, godData);
						DSDebug.Verbose($"[TrueGodManager] 真神 {godData.Name} 已整档恢复（移动完成）");
						return god;
					}
					DSDebug.Warning($"[TrueGodManager] 整档恢复失败（{_lastRestoreError ?? "快照恢复返回 null 或单位已死亡"}），回退业务字段重建——这是「放出来不是同一个单位」的根源：降级路径会用 spawnNewUnit 新造身体，外观/基因按字段近似还原");
				}

				if (godData.ActorSnapshot == null)
				{
					DSDebug.Warning($"[TrueGodManager] {godData.Name} 没有整档快照（v0.18.52 之前的旧记录）→ 只能降级重建：新身体，外观不会与原单位一致");
				}
				god = SpawnTrueGodLegacy(godData);
				if (god != null && god.isAlive())
				{
					FinalizeSpawnedGod(god, godData, bornSource);
					VerifySpawnedGod(god, godData);
				}
				_autoSanctuaryInProgress = prevSuspended;
				return god;
			}
			catch (Exception e)
			{
				Code.Core.Safe.Report("TrueGod", e);
				_autoSanctuaryInProgress = prevSuspended;
				return null;
			}
		}

		private static void VerifySpawnedGod(Actor god, TrueGodData godData)
		{
			if (god == null || !god.isAlive() || godData == null) return;
			try
			{
				int beforeTier = CultivationData.GetRealmTier(god);
				int wantTier = Mathf.Clamp(godData.RealmTier, 1, 13);
				if (beforeTier < wantTier)
				{
					CultivationData.RestoreRealmTierQuiet(god, wantTier);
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
							Code.Core.Safe.Run("TrueGod", () => { CultivationData.UnlockElement(god, elementId); });
						}
						geneCount = CultivationData.GetUnlockedElements(god)?.Count ?? 0;
					}
				}
				catch (System.Exception __safeEx) { Code.Core.Safe.Report("TrueGod", __safeEx); }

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
				catch (System.Exception __safeEx) { Code.Core.Safe.Report("TrueGod", __safeEx); }

				bool hasProto = false;
				Code.Core.Safe.Run("TrueGod", () => { hasProto = Code.Realm.AbilityCodex.AbilityCodexIdentity.Has(god); });

				Code.Core.Safe.Run("TrueGod", () => { if (!CultivationData.IsAwakened(god)) CultivationData.SetAwakened(god, true); });

				if (!string.IsNullOrEmpty(godData.ActorUid)) UnitIdentity.SetUid(god, godData.ActorUid);

				int afterTier = CultivationData.GetRealmTier(god);
				DSDebug.Verbose($"[真神放置] {godData.Name} 记录阶级={godData.RealmTier} 放置前阶级={beforeTier} 修正后阶级={afterTier} 基因={geneCount} 基因组={(hasGenome ? "有" : "无")} 超能={(hasProto ? "有" : "无")}");
				if (afterTier < wantTier)
				{
					DSDebug.Warning($"[真神放置] {godData.Name} 境界写入失败（期望 {wantTier}，实得 {afterTier}），该单位可能会从低阶重新突破");
				}
			}
			catch (Exception ex)
			{ Code.Core.Safe.Report("TrueGod", ex); }
		}
		private static void FinalizeSpawnedGod(Actor god, TrueGodData godData, string bornSource)
		{
			if (god == null || !god.isAlive()) return;
			try
			{
				int tier = CultivationData.GetRealmTier(god);
				int wantTier = (godData.RealmTier >= 1 && godData.RealmTier <= 13) ? godData.RealmTier : 11;
				if (tier < wantTier)
				{
					CultivationData.RestoreRealmTierQuiet(god, wantTier);
				}

				bool hasProto = Code.Realm.AbilityCodex.AbilityCodexIdentity.Has(god);
				try
				{
					if (!hasProto && godData.ActorSnapshot?.custom_data_string != null)
					{
						string abilityId = null;
						godData.ActorSnapshot.custom_data_string.TryGetValue(Code.Realm.AbilityCodex.AbilityCodexIdentity.KeyAbility, out abilityId);
						if (!string.IsNullOrEmpty(abilityId) && Code.Realm.AbilityCodex.AbilityCodexDb.Get(abilityId) != null)
						{
							Code.Realm.AbilityCodex.AbilityCodexIdentity.Set(god, abilityId);
							foreach (string k in new[] { Code.Realm.AbilityCodex.AbilityCodexIdentity.KeyBase, Code.Realm.AbilityCodex.AbilityCodexIdentity.KeyOrigin, Code.Realm.AbilityCodex.AbilityCodexIdentity.KeyEvolveCount, Code.Realm.AbilityCodex.AbilityCodexIdentity.KeyAwakenYear, Code.Realm.AbilityCodex.AbilityCodexIdentity.KeyQuality, Code.Realm.AbilityCodex.AbilityCodexIdentity.KeyTier })
							{
								string v = null;
								if (godData.ActorSnapshot.custom_data_string.TryGetValue(k, out v) && !string.IsNullOrEmpty(v))
									Code.Realm.AbilityCodex.AbilityCodexIdentity.SetRaw(god, k, v);
							}
							hasProto = true;
						}
					}
					if (!hasProto && godData.UnlockedElements != null && godData.UnlockedElements.Count > 0)
					{
						Code.Realm.AbilityCodex.AbilityCodexAffinity.RollForActor(god);
					}
					Code.Realm.AbilityCodex.AbilityCodexEntry godEntry = Code.Realm.AbilityCodex.AbilityCodexIdentity.Get(god);
				}
				catch (System.Exception ex) { Code.Core.Safe.Report("TrueGod", ex); }

				Code.Core.Safe.Run("TrueGod", () => { if (!CultivationData.IsAwakened(god)) CultivationData.SetAwakened(god, true); });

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
				catch (System.Exception __safeEx) { Code.Core.Safe.Report("TrueGod", __safeEx); }
			}
			catch (System.Exception ex)
			{ Code.Core.Safe.Report("TrueGod", ex); }
		}

		public static bool HasSanctuaryRecord(string name)
		{
			if (string.IsNullOrEmpty(name)) return false;
			try
			{
				lock (_lock) { if (!_initialized) Init(); }
				string baseName = Code.Realm.TitleSuffixManager.StripOurDecorations(name);
				if (string.IsNullOrEmpty(baseName)) baseName = name;
				return _globalData.TrueGods.Any(g => g.Name == name || g.Name == baseName);
			}
			catch (System.Exception __safeEx) { Code.Core.Safe.Report("TrueGod", __safeEx); return false; }
		}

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
			catch (System.Exception __safeEx) { Code.Core.Safe.Report("TrueGod", __safeEx); return false; }
		}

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

				RepairSnapshotData(data);
				RepairSnapshotData(subspeciesData);
				RepairSnapshotData(languageData);
				RepairSnapshotData(cultureData);
				RepairSnapshotData(clanData);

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
					catch (System.Exception __safeEx) { Code.Core.Safe.Report("TrueGod", __safeEx); subspeciesData = null; }
				}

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

				data.id = ms.getNextId("unit");
				WorldTile tile = FindSpawnTile();
				if (tile == null) { _lastRestoreError = "找不到可生成地块"; return null; }
				if (World.world.cities.get(data.cityID) == null) data.cityID = -1;
				data.homeBuildingID = -1;
				data.transportID = -1;
				data.x = tile.pos.x;
				data.y = tile.pos.y;

				data.army = -1;
				data.plot = -1;
				data.religion = -1;
				data.family = -1;
				data.lover = -1;
				data.best_friend_id = -1;
				data.civ_kingdom_id = -1;

				if (subspeciesData == null)
				{
					data.subspecies = -1;
					try
					{
						if (!string.IsNullOrEmpty(godData.Race) && AssetManager.actor_library.get(godData.Race) != null)
							data.asset_id = godData.Race;
					}
					catch (System.Exception __safeEx) { Code.Core.Safe.Report("TrueGod", __safeEx); }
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
					catch (System.Exception __safeEx) { Code.Core.Safe.Report("TrueGod", __safeEx); }
				}

				Actor restored = World.world.units.loadObject(data);

				if (restored == null) restored = GetActorById(data.id);
				if (restored != null && !restored.isAlive())
				{
					Code.Core.Safe.Run("TrueGod", () => { restored.revive(); });
					Code.Core.Safe.Run("TrueGod", () => { World.world.units.somethingChanged(); });
					DSDebug.Verbose($"[真神恢复] {godData.Name} 载入后处于死亡态，已强制复活（revive）");
				}
				if (restored == null || !restored.isAlive())
				{
					_lastRestoreError = "loadObject 返回 null 或对象无法恢复为存活状态";
					Code.Core.Safe.Run("TrueGod", () => { if (restored != null) World.world.units.removeObject(restored); });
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
				catch (System.Exception __safeEx) { Code.Core.Safe.Report("TrueGod", __safeEx); }
				return restored;
			}
			catch (Exception e)
			{
				_lastRestoreError = e.GetType().Name + ": " + e.Message;
				Code.Core.Safe.Report("TrueGod", e);
				return null;
			}
		}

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
			catch (System.Exception __safeEx) { Code.Core.Safe.Report("TrueGod", __safeEx); }
			return null;
		}

		private static Actor SpawnTrueGodLegacy(TrueGodData godData)
		{
			if (godData == null || World.world == null) return null;

			try
			{
				string assetId = godData.Race;
				if (string.IsNullOrEmpty(assetId) || assetId == "Unknown")
				{
					assetId = PickRandomRaceId();
					if (string.IsNullOrEmpty(assetId)) return null;
				}

				WorldTile tile = FindSpawnTile();
				if (tile == null) { _lastRestoreError = "找不到可生成地块"; return null; }

				Actor god = World.world.units.spawnNewUnit(assetId, tile, false, true, 6f, null, false, true);
				if (god == null || !god.isAlive()) return null;

				god.setName(godData.Name);

				RestoreGenome(god, godData.Genome);

				int restoreTier = (godData.RealmTier >= 11 && godData.RealmTier <= 13) ? godData.RealmTier : 11;
				CultivationData.RestoreRealmTierQuiet(god, restoreTier);
				{
					int wroteTier = CultivationData.GetRealmTier(god);
					if (wroteTier < restoreTier)
					{
						DSDebug.Error($"[TrueGodManager] {godData.Name} 降级重建时境界写入失败（期望 {restoreTier}，实得 {wroteTier}）——该单位会从低阶重新突破");
						CultivationData.RestoreRealmTierQuiet(god, restoreTier);
					}
				}
				CultivationData.SetEnergy(god, godData.Qi);
				CultivationData.SetMastery(god, godData.Mastery);
				CultivationData.SetTurbulence(god, godData.Turbulence);
				if (godData.UnlockedElements != null)
				{
					foreach (string elementId in godData.UnlockedElements)
					{
						Code.Core.Safe.Run("TrueGod", () => { CultivationData.UnlockElement(god, elementId); });
					}
				}

				RestoreTraits(god, godData.Traits);

				Code.Realm.RealmMechanics.RestoreSpawnedGodDivineName(god, godData.DivineName, godData.DivineNameWest);

				DSDebug.Verbose($"[TrueGodManager] 真神 {godData.Name} 已按原种族 {assetId} 放置（基因+特质+神名已复刻）");
				return god;
			}
			catch (Exception e)
			{
				Code.Core.Safe.Report("TrueGod", e);
				return null;
			}
		}

		private static void RestoreGenome(Actor god, List<ChromosomeData> genome)
		{
			try
			{
				if (god == null || genome == null || genome.Count == 0) return;
				if (god.current_tile == null) return;

				Subspecies sp = World.world.subspecies.newSpecies(god.asset, god.current_tile);
				if (sp == null || sp.nucleus == null) return;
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
				catch (System.Exception __safeEx) { Code.Core.Safe.Report("TrueGod", __safeEx); }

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
					try
					{
						var ampField = typeof(Chromosome).GetField("_loci_amplifiers",
							System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
						if (ampField != null && cd.super_loci != null && cd.super_loci.Count > 0)
						{
							((List<int>)ampField.GetValue(chr)).AddRange(cd.super_loci);
						}
					}
					catch (System.Exception __safeEx) { Code.Core.Safe.Report("TrueGod", __safeEx); }
					try
					{
						var emptyField = typeof(Chromosome).GetField("_loci_empty",
							System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
						if (emptyField != null && cd.void_loci != null && cd.void_loci.Count > 0)
						{
							((List<int>)emptyField.GetValue(chr)).AddRange(cd.void_loci);
						}
					}
					catch (System.Exception __safeEx) { Code.Core.Safe.Report("TrueGod", __safeEx); }
					sp.nucleus.addChromosome(chr);
				}
				sp.nucleus.setDirty();

				god.setSubspecies(sp);
				DSDebug.Verbose($"[TrueGodManager] 真神 {god.getName()} 基因序列已复刻（{genome.Count} 条染色体）");
			}
			catch (Exception e)
			{ Code.Core.Safe.Report("TrueGod", e); }
		}

		private static void RestoreTraits(Actor god, List<string> traits)
		{
			if (god == null || traits == null) return;
			foreach (string traitId in traits)
			{
				if (string.IsNullOrEmpty(traitId)) continue;
				try { god.addTrait(traitId, false); }
				catch (System.Exception __safeEx) { Code.Core.Safe.Report("TrueGod", __safeEx); }
			}
		}

		private static List<string> ReadSavedTraits(Actor actor)
		{
			try
			{
				ActorData data = actor.getData() as ActorData;
				if (data == null || data.saved_traits == null) return null;
				return new List<string>(data.saved_traits);
			}
			catch (System.Exception __safeEx) { Code.Core.Safe.Report("TrueGod", __safeEx); return null; }
		}

		private static string ReadDivineName(Actor actor, string key)
		{
			try
			{
				var data = ActorDataAccessor.GetData(actor);
				if (data == null || data.custom_data_string == null) return null;
				return data.custom_data_string.TryGetValue(key, out string v) ? v : null;
			}
			catch (System.Exception __safeEx) { Code.Core.Safe.Report("TrueGod", __safeEx); return null; }
		}

		private static string ReadAssetId(Actor actor)
		{
			try
			{
				if (actor == null) return null;
				ActorData data = actor.getData() as ActorData;
				if (data == null) return null;
				return string.IsNullOrEmpty(data.asset_id) ? null : data.asset_id;
			}
			catch (System.Exception __safeEx) { Code.Core.Safe.Report("TrueGod", __safeEx); return null; }
		}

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
			catch (System.Exception __safeEx) { Code.Core.Safe.Report("TrueGod", __safeEx); return null; }
		}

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
			catch (System.Exception __safeEx) { Code.Core.Safe.Report("TrueGod", __safeEx); return null; }
		}
	}
}
