
using System;
using System.Collections.Generic;
using Code.UI;
using Code.Core;
using Code.Data;
using UnityEngine;
using ai;

namespace Code.Realm
{
    public static partial class RealmMechanics
    {



        public static void OnAnnualTick()
        {
            try
            {
                CleanupExpiredAvatars();
                CleanupDivineBlessings();
            }
            catch (Exception e)
            {
                DSDebug.Warning($"[GeneCultivation] 年度机制清理异常: {e.Message}");
            }
        }

        private static readonly string[] DivineDomains = new string[]
        {
            "frost", "stone", "bulwark", "blood", "heal", "nature",
            "flame", "light", "field", "space", "impact", "time",
            "mind", "dream", "phantom", "soul", "data", "curse", "decay", "death"
        };

        private static readonly string[][] DivineNamesByDomain = BuildDomainNameTable(false);

        private static readonly string[][] DivineNamesByDomainWest = BuildDomainNameTable(true);

        private static string[][] BuildDomainNameTable(bool west)
        {
            string[][] table = new string[DivineDomains.Length][];
            for (int d = 0; d < DivineDomains.Length; d++)
            {
                table[d] = new string[12];
                for (int i = 0; i < 12; i++)
                {
                    string key = "god_domain_" + DivineDomains[d] + "_" + (i + 1) + (west ? "_west" : "");
                    table[d][i] = UILocalization.Get(key);
                    if (string.IsNullOrEmpty(table[d][i]))
                    {
                        string fallbackKey = "god_domain_" + DivineDomains[d] + "_" + (i + 1) + (west ? "" : "_west");
                        table[d][i] = UILocalization.Get(fallbackKey);
                    }
                }
            }
            return table;
        }

        private static readonly Dictionary<Code.Realm.Prototype.PrototypeTag, int> TagToDivineDomain = new Dictionary<Code.Realm.Prototype.PrototypeTag, int>
        {
            { Code.Realm.Prototype.PrototypeTag.Frost, 0 },
            { Code.Realm.Prototype.PrototypeTag.Frostbite, 0 },
            { Code.Realm.Prototype.PrototypeTag.Petrify, 1 },
            { Code.Realm.Prototype.PrototypeTag.Vibration, 1 },
            { Code.Realm.Prototype.PrototypeTag.Shield, 2 },
            { Code.Realm.Prototype.PrototypeTag.Thorns, 2 },
            { Code.Realm.Prototype.PrototypeTag.ElementResist, 2 },
            { Code.Realm.Prototype.PrototypeTag.Lifesteal, 3 },
            { Code.Realm.Prototype.PrototypeTag.Drain, 3 },
            { Code.Realm.Prototype.PrototypeTag.Blood, 3 },
            { Code.Realm.Prototype.PrototypeTag.Heal, 4 },
            { Code.Realm.Prototype.PrototypeTag.HealAlly, 4 },
            { Code.Realm.Prototype.PrototypeTag.Regeneration, 4 },
            { Code.Realm.Prototype.PrototypeTag.Blessing, 4 },
            { Code.Realm.Prototype.PrototypeTag.Entangle, 5 },
            { Code.Realm.Prototype.PrototypeTag.Burn, 6 },
            { Code.Realm.Prototype.PrototypeTag.Plasma, 7 },
            { Code.Realm.Prototype.PrototypeTag.Cleanse, 7 },
            { Code.Realm.Prototype.PrototypeTag.Gravity, 8 },
            { Code.Realm.Prototype.PrototypeTag.Magnetism, 8 },
            { Code.Realm.Prototype.PrototypeTag.Teleport, 9 },
            { Code.Realm.Prototype.PrototypeTag.Dodge, 9 },
            { Code.Realm.Prototype.PrototypeTag.Stun, 10 },
            { Code.Realm.Prototype.PrototypeTag.Knockback, 10 },
            { Code.Realm.Prototype.PrototypeTag.Berserk, 10 },
            { Code.Realm.Prototype.PrototypeTag.Crit, 10 },
            { Code.Realm.Prototype.PrototypeTag.Chain, 10 },
            { Code.Realm.Prototype.PrototypeTag.ArmorBreak, 10 },
            { Code.Realm.Prototype.PrototypeTag.MultiShot, 10 },
            { Code.Realm.Prototype.PrototypeTag.Sound, 10 },
            { Code.Realm.Prototype.PrototypeTag.Slow, 11 },
            { Code.Realm.Prototype.PrototypeTag.TimeSlow, 11 },
            { Code.Realm.Prototype.PrototypeTag.Telekinesis, 12 },
            { Code.Realm.Prototype.PrototypeTag.Fear, 13 },
            { Code.Realm.Prototype.PrototypeTag.Sleep, 13 },
            { Code.Realm.Prototype.PrototypeTag.Illusion, 14 },
            { Code.Realm.Prototype.PrototypeTag.Invisibility, 14 },
            { Code.Realm.Prototype.PrototypeTag.Clone, 14 },
            { Code.Realm.Prototype.PrototypeTag.Soul, 15 },
            { Code.Realm.Prototype.PrototypeTag.Poison, 17 },
            { Code.Realm.Prototype.PrototypeTag.Curse, 17 },
            { Code.Realm.Prototype.PrototypeTag.Aging, 18 },
            { Code.Realm.Prototype.PrototypeTag.Weakness, 18 },
            { Code.Realm.Prototype.PrototypeTag.Execute, 19 }
        };

        private static readonly int[] DomainToGroup = new int[]
        {
            0, 0, 0,
            1, 1, 1,
            2, 2,
            3, 3, 3,
            4,
            5, 5, 5, 5,
            6,
            7, 7, 7
        };

        private static readonly int[][] GroupDomains = new int[][]
        {
            new int[] { 0, 1, 2 },
            new int[] { 3, 4, 5 },
            new int[] { 6, 7 },
            new int[] { 8, 9, 10 },
            new int[] { 11 },
            new int[] { 12, 13, 14, 15 },
            new int[] { 16 },
            new int[] { 17, 18, 19 }
        };

        private static readonly int[] ChromosomeDefaultDomain = new int[]
        {
            1,
            4,
            6,
            8,
            11,
            12,
            16,
            18
        };

        private static readonly Dictionary<Code.Realm.Prototype.PrototypeTag, int> TagToDivineGroup = new Dictionary<Code.Realm.Prototype.PrototypeTag, int>
        {
            { Code.Realm.Prototype.PrototypeTag.Burn, 2 },
            { Code.Realm.Prototype.PrototypeTag.Plasma, 2 },
            { Code.Realm.Prototype.PrototypeTag.Frost, 0 },
            { Code.Realm.Prototype.PrototypeTag.Frostbite, 0 },
            { Code.Realm.Prototype.PrototypeTag.Slow, 4 },
            { Code.Realm.Prototype.PrototypeTag.TimeSlow, 4 },
            { Code.Realm.Prototype.PrototypeTag.Stun, 3 },
            { Code.Realm.Prototype.PrototypeTag.Knockback, 3 },
            { Code.Realm.Prototype.PrototypeTag.Gravity, 3 },
            { Code.Realm.Prototype.PrototypeTag.Berserk, 3 },
            { Code.Realm.Prototype.PrototypeTag.Crit, 3 },
            { Code.Realm.Prototype.PrototypeTag.Chain, 3 },
            { Code.Realm.Prototype.PrototypeTag.ArmorBreak, 3 },
            { Code.Realm.Prototype.PrototypeTag.MultiShot, 3 },
            { Code.Realm.Prototype.PrototypeTag.Poison, 7 },
            { Code.Realm.Prototype.PrototypeTag.Curse, 7 },
            { Code.Realm.Prototype.PrototypeTag.Aging, 7 },
            { Code.Realm.Prototype.PrototypeTag.Weakness, 7 },
            { Code.Realm.Prototype.PrototypeTag.Execute, 7 },
            { Code.Realm.Prototype.PrototypeTag.Lifesteal, 1 },
            { Code.Realm.Prototype.PrototypeTag.Drain, 1 },
            { Code.Realm.Prototype.PrototypeTag.Blood, 1 },
            { Code.Realm.Prototype.PrototypeTag.Heal, 1 },
            { Code.Realm.Prototype.PrototypeTag.HealAlly, 1 },
            { Code.Realm.Prototype.PrototypeTag.Regeneration, 1 },
            { Code.Realm.Prototype.PrototypeTag.Blessing, 1 },
            { Code.Realm.Prototype.PrototypeTag.Entangle, 1 },
            { Code.Realm.Prototype.PrototypeTag.Soul, 5 },
            { Code.Realm.Prototype.PrototypeTag.Fear, 5 },
            { Code.Realm.Prototype.PrototypeTag.Telekinesis, 5 },
            { Code.Realm.Prototype.PrototypeTag.Illusion, 5 },
            { Code.Realm.Prototype.PrototypeTag.Invisibility, 5 },
            { Code.Realm.Prototype.PrototypeTag.Sleep, 5 },
            { Code.Realm.Prototype.PrototypeTag.Clone, 5 },
            { Code.Realm.Prototype.PrototypeTag.Shield, 0 },
            { Code.Realm.Prototype.PrototypeTag.Thorns, 0 },
            { Code.Realm.Prototype.PrototypeTag.ElementResist, 0 },
            { Code.Realm.Prototype.PrototypeTag.Vibration, 0 },
            { Code.Realm.Prototype.PrototypeTag.Petrify, 0 },
            { Code.Realm.Prototype.PrototypeTag.Dodge, 3 },
            { Code.Realm.Prototype.PrototypeTag.Magnetism, 3 },
            { Code.Realm.Prototype.PrototypeTag.Sound, 3 },
            { Code.Realm.Prototype.PrototypeTag.Teleport, 3 },
            { Code.Realm.Prototype.PrototypeTag.Cleanse, 2 },
            { Code.Realm.Prototype.PrototypeTag.Summon, 5 }
        };

        private static int GroupOfSeries(Code.Realm.AbilityCodex.AbilitySeries pSeries)
        {
            switch (pSeries)
            {
                case Code.Realm.AbilityCodex.AbilitySeries.Beast: return 1;
                case Code.Realm.AbilityCodex.AbilitySeries.Body: return 0;
                case Code.Realm.AbilityCodex.AbilitySeries.Perception:
                case Code.Realm.AbilityCodex.AbilitySeries.Mind: return 5;
                case Code.Realm.AbilityCodex.AbilitySeries.Space:
                case Code.Realm.AbilityCodex.AbilitySeries.Time: return 4;
                case Code.Realm.AbilityCodex.AbilitySeries.Life: return 1;
                case Code.Realm.AbilityCodex.AbilitySeries.Death: return 7;
                case Code.Realm.AbilityCodex.AbilitySeries.Fate: return 4;
                case Code.Realm.AbilityCodex.AbilitySeries.Machine: return 3;
                case Code.Realm.AbilityCodex.AbilitySeries.Concept: return 7;
                default: return 0;
            }
        }

        private static int GetDivineNameGroupByPrototype(Actor god)
        {
            try
            {
                var entry = Code.Realm.AbilityCodex.AbilityCodexIdentity.Get(god);
                if (entry != null) return GroupOfSeries(entry.Series);
            }
            catch { }
            return GetDominantElementGroup(god);
        }

        private static int GetDivineDomainIndexByPrototype(Actor god)
        {
            try
            {
                var entry = Code.Realm.AbilityCodex.AbilityCodexIdentity.Get(god);
                if (entry != null)
                {
                    int group = GroupOfSeries(entry.Series);
                    if (group >= 0 && group < ChromosomeDefaultDomain.Length) return ChromosomeDefaultDomain[group];
                }
            }
            catch { }
            int fallback = GetDominantElementGroup(god);
            if (fallback < 0 || fallback > 7) fallback = UnityEngine.Random.Range(0, 8);
            return ChromosomeDefaultDomain[fallback];
        }

        private static bool TryPickFromDomain(int domain, out string east, out string west, int preferredSlot = -1)
        {
            east = west = null;
            if (domain < 0 || domain >= DivineDomains.Length) return false;
            int start = preferredSlot >= 0 ? preferredSlot : 0;
            string[] eastPool = DivineNamesByDomain[domain];
            string[] westPool = DivineNamesByDomainWest[domain];
            for (int k = 0; k < 12; k++)
            {
                int slot = (start + k) % 6;
                string e = eastPool[slot];
                string w = westPool[slot];
                if (DivineNameRegistry.IsTaken(e) || DivineNameRegistry.IsTaken(w)) continue;
                east = e; west = w;
                return true;
            }
            return false;
        }

        private static bool TryPickFromGroup(int domain, out string east, out string west)
        {
            east = west = null;
            if (domain < 0 || domain >= DomainToGroup.Length) return false;
            int group = DomainToGroup[domain];
            int[] domOrder = ShuffleOrder(GroupDomains[group].Length);
            for (int k = 0; k < domOrder.Length; k++)
            {
                int d = GroupDomains[group][domOrder[k]];
                if (d == domain) continue;
                if (TryPickFromDomain(d, out east, out west)) return true;
            }
            return false;
        }

        private static bool TryPickFromAll(out string east, out string west)
        {
            east = west = null;
            int[] domOrder = ShuffleOrder(DivineDomains.Length);
            for (int k = 0; k < domOrder.Length; k++)
            {
                if (TryPickFromDomain(domOrder[k], out east, out west)) return true;
            }
            return false;
        }

        private static bool GetFixedPrototypeName(Actor god, out string east, out string west)
        {
            east = west = null;
            return false;
        }

        private static int StableSlotFor(Actor god)
        {
            try
            {
                string codexId = Code.Realm.AbilityCodex.AbilityCodexIdentity.GetId(god);
                string seed = !string.IsNullOrEmpty(codexId) ? codexId : (god.getName() ?? "codex");
                int h = 0;
                for (int i = 0; i < seed.Length; i++) h = h * 31 + seed[i];
                return ((h % 6) + 6) % 6;
            }
            catch
            {
                return 0;
            }
        }

        private static string GetSuffixCn(int gen)
        {
            string[] s = { "", "·贰", "·叁", "·肆", "·伍", "·陆", "·柒", "·捌", "·玖", "·拾" };
            return gen < s.Length ? s[gen] : "·" + (gen + 1);
        }

        private static string GetSuffixRoman(int gen)
        {
            string[] s = { "", "·II", "·III", "·IV", "·V", "·VI", "·VII", "·VIII", "·IX", "·X" };
            return gen < s.Length ? s[gen] : "·" + (gen + 1);
        }

        private static bool PickUniqueDivineNamePair(Actor god, out string east, out string west)
        {
            east = west = null;
            try
            {
                if (GetFixedPrototypeName(god, out east, out west))
                {
                    string baseEast = east, baseWest = west;
                    int gen = 0;
                    while (gen < 9 && (DivineNameRegistry.IsTaken(east) || DivineNameRegistry.IsTaken(west)))
                    {
                        gen++;
                        east = baseEast + GetSuffixCn(gen);
                        west = baseWest + GetSuffixRoman(gen);
                    }
                    return true;
                }
                DivineNameRegistry.EnsureSwept();
                int domain = GetDivineDomainIndexByPrototype(god);
                if (TryPickFromDomain(domain, out east, out west, StableSlotFor(god))) return true;
                if (TryPickFromGroup(domain, out east, out west)) return true;
                if (TryPickFromAll(out east, out west)) return true;
                DSDebug.Warning("[GeneCultivation] 神名词库120神位已全部被占用，回退随机分配");
            }
            catch (Exception e)
            {
                DSDebug.Warning($"[GeneCultivation] 唯一神名对分配异常: {e.Message}");
            }
            int fallbackDomain = GetDivineDomainIndexByPrototype(god);
            int slot = StableSlotFor(god);
            east = DivineNamesByDomain[fallbackDomain][slot];
            west = DivineNamesByDomainWest[fallbackDomain][slot];
            return true;
        }

        private static int[] ShuffleOrder(int count)
        {
            int[] order = new int[count];
            for (int i = 0; i < count; i++) order[i] = i;
            for (int i = count - 1; i > 0; i--)
            {
                int j = UnityEngine.Random.Range(0, i + 1);
                int tmp = order[i]; order[i] = order[j]; order[j] = tmp;
            }
            return order;
        }

        public static void OnTrueGodAscended(Actor god)
        {
            if (god == null || !god.isAlive()) return;
            if (CultivationData.GetRealmTier(god) < 12) return;
            if (!string.IsNullOrEmpty(GetStoredDivineName(god))) return;

            try
            {

                string divineName = GrantDivineName(god);
                if (string.IsNullOrEmpty(divineName))
                {
                    DSDebug.Warning("[GeneCultivation] 真神神名获取失败，跳过氏族/神眷/宗教创建");
                    return;
                }

                try
                {
                    string eastFull, westFull;
                    GetStoredDivineNamePair(god, out eastFull, out westFull);
                    string fullName = GetLocalizedDivineName(god);
                    DSEventManager.RecordEvent(
                        DSEventType.Divine,
                        UILocalization.Get("judge_true_god_name_title"),
                        string.Format(UILocalization.Get("judge_true_god_name_desc"), fullName, Code.Realm.TitleSuffixManager.GetBaseName(god)),
                        Code.Realm.TitleSuffixManager.GetBaseName(god),
                        god.getID(),
                        13, god);
                }
                catch (Exception e)
                {
                    DSDebug.Warning($"[GeneCultivation] 神名加冕记录异常: {e.Message}");
                }

                ClanData clan = CreateDivineClan(god, divineName);
                if (clan == null)
                {
                    DSDebug.Warning("[GeneCultivation] 真神氏族创建失败");
                }

                int blessedCount = SelectAndBlessFollowers(god, clan);


                int elementGroup = GetDivineNameGroupByPrototype(god);

                string birthDesc = DSEventTexts.GetTrueGodBirthDesc(god.getName(), elementGroup);

                string birthLine = blessedCount > 0
                    ? string.Format(UILocalization.Get("realm_true_god_birth1"), divineName, blessedCount)
                    : string.Format(UILocalization.Get("realm_true_god_birth1_none"), divineName);
                string chronicleLine = blessedCount > 0
                    ? string.Format(UILocalization.Get("realm_true_god_birth2"), divineName, blessedCount)
                    : string.Format(UILocalization.Get("realm_true_god_birth2_none"), divineName);

                int godTier = CultivationData.GetRealmTier(god);

                DSNotificationManager.NotifyMajor(DSEventTexts.GetTrueGodBirthTitle(),
                    birthDesc + birthLine);
                DSEventManager.RecordEvent(
                    DSEventType.Divine,
                    DSEventTexts.GetTrueGodBirthTitle(),
                    birthDesc + chronicleLine,
                    Code.Realm.TitleSuffixManager.GetBaseName(god),
                    god.getID(),
                    godTier, null, true
                );
                DSDebug.Verbose($"[GeneCultivation] 真神 {god.getName()} 立教：神名={divineName}，神眷者={blessedCount}");
            }
            catch (Exception e)
            {
                DSDebug.Warning($"[GeneCultivation] 真神立教异常: {e.Message}");
            }
        }

        private static int GetDominantElementGroup(Actor actor)
        {
            try
            {
                var unlocked = CultivationData.GetUnlockedElements(actor);
                if (unlocked == null || unlocked.Count == 0) return 3;
                int[] groupCount = new int[8];
                foreach (string eid in unlocked)
                {
                    var elem = ElementDef.GetById(eid);
                    if (elem != null) groupCount[elem.Group]++;
                }
                int maxGroup = 0, maxCount = 0;
                for (int i = 0; i < 8; i++)
                {
                    if (groupCount[i] > maxCount) { maxCount = groupCount[i]; maxGroup = i; }
                }
                return maxGroup;
            }
            catch { return 3; }
        }

		public static void RestoreSpawnedGodDivineName(Actor god, string eastSnapshot, string westSnapshot)
		{
			if (god == null || !god.isAlive()) return;
			try
			{
				string east = eastSnapshot, west = westSnapshot;
				if (string.IsNullOrEmpty(east) || string.IsNullOrEmpty(west))
				{
					if (!PickUniqueDivineNamePair(god, out east, out west) || string.IsNullOrEmpty(east))
					{
						DSDebug.Warning("[GeneCultivation] 放置真神补授神名失败");
						return;
					}
				}

				CultivationData.EnsureCustomDataInitialized(god);
				var data = ActorDataAccessor.GetData(god);
				if (data?.custom_data_string == null) return;
				data.custom_data_string["divine_name"] = east;
				data.custom_data_string["divine_name_west"] = west;
				if (!DivineNameRegistry.Claim(east, god))
				{
					DSDebug.Warning($"[GeneCultivation] 东方神名 {east} 登记失败（可能已被其他单位占用）");
				}
				if (!DivineNameRegistry.Claim(west, god))
				{
					DSDebug.Warning($"[GeneCultivation] 西方神名 {west} 登记失败（可能已被其他单位占用）");
				}
			}
			catch (Exception dsEx)
			{
				DSDebug.Warning("[GeneCultivation] RestoreSpawnedGodDivineName 异常: " + dsEx.Message);
			}
		}

		private static string GrantDivineName(Actor god)
		{
            try
            {
                var data = ActorDataAccessor.GetData(god);
                string existing = null;
                if (CultivationData.GetCooldown(god, "divine_name") > 0 &&
                    data.custom_data_string != null &&
                    data.custom_data_string.TryGetValue("divine_name", out existing))
                {
                    if (!string.IsNullOrEmpty(existing)) return existing;
                }

                string east, west;
                if (!PickUniqueDivineNamePair(god, out east, out west) || string.IsNullOrEmpty(east))
                {
                    DSDebug.Warning("[GeneCultivation] 神名对分配失败");
                    return null;
                }

                try
                {
                    CultivationData.EnsureCustomDataInitialized(god);
                    ActorDataAccessor.GetData(god).custom_data_string["divine_name"] = east;
                    ActorDataAccessor.GetData(god).custom_data_string["divine_name_west"] = west;
                    if (!DivineNameRegistry.Claim(east, god))
                    {
                        DSDebug.Warning($"[GeneCultivation] 东方神名 {east} 登记失败（可能已被其他单位占用）");
                    }
                    if (!DivineNameRegistry.Claim(west, god))
                    {
                        DSDebug.Warning($"[GeneCultivation] 西方神名 {west} 登记失败（可能已被其他单位占用）");
                    }
                } catch (System.Exception dsEx) { Code.Core.DSDebug.Warning("[GeneCultivation] GrantDivineName 异常: " + dsEx.Message); }
                CultivationData.SetCooldown(god, "divine_name", 1);

                return east;
            }
            catch (Exception e)
            {
                DSDebug.Warning($"[GeneCultivation] 神名获取异常: {e.Message}");
                return null;
            }
        }

        private static ClanData CreateDivineClan(Actor god, string divineName)
        {
            try
            {
                ClanData clanData = new ClanData();
                long? nextId = Code.Core.DSReflectionHelper.GetNextId("clan");
                clanData.id = nextId ?? 0;
                clanData.name = divineName + UILocalization.Get("sect_god_cult");
                clanData.created_time = Code.Core.DSReflectionHelper.GetWorldTime();
                World.world.clans.loadObject(clanData);
                try { ActorDataAccessor.GetData(god).clan = clanData.id; } catch (System.Exception dsEx) { Code.Core.DSDebug.Warning("[GeneCultivation] CreateDivineClan 异常: " + dsEx.Message); }
                DSDebug.Verbose($"[GeneCultivation] 真神 {god.getName()} 创建氏族：{divineName}神教");
                return clanData;
            }
            catch (Exception e)
            {
                DSDebug.Warning($"[GeneCultivation] 氏族创建异常: {e.Message}");
                return null;
            }
        }

        private static int SelectAndBlessFollowers(Actor god, ClanData clan)
        {
            int blessedCount = 0;
            try
            {
                var candidates = new System.Collections.Generic.List<Actor>();
                foreach (var actor in World.world.units.units_only_alive)
                {
                    if (actor == null || !actor.isAlive()) continue;
                    if (actor.getID() == god.getID()) continue;
                    int tier = CultivationData.GetRealmTier(actor);
                    if (tier >= 1 && tier <= 10)
                    {
                        candidates.Add(actor);
                    }
                }

                if (candidates.Count == 0)
                {
                    DSDebug.Verbose("[GeneCultivation] 没有可点化的神眷者候选");
                    return 0;
                }

                int targetCount = UnityEngine.Random.Range(2, Mathf.Min(5, candidates.Count + 1));
                for (int i = candidates.Count - 1; i > 0; i--)
                {
                    int j = UnityEngine.Random.Range(0, i + 1);
                    var temp = candidates[i];
                    candidates[i] = candidates[j];
                    candidates[j] = temp;
                }

                for (int i = 0; i < targetCount && i < candidates.Count; i++)
                {
                    Actor follower = candidates[i];
                    if (GrantDivineBlessing(god, follower))
                    {
                        if (clan != null)
                        {
                            try { ActorDataAccessor.GetData(follower).clan = clan.id; } catch (System.Exception dsEx) { Code.Core.DSDebug.Warning("[GeneCultivation] SelectAndBlessFollowers 异常: " + dsEx.Message); }
                        }
                        blessedCount++;
                    }
                }

                DSDebug.Verbose($"[GeneCultivation] 真神 {god.getName()} 点化 {blessedCount} 名神眷者");
            }
            catch (Exception e)
            {
                DSDebug.Warning($"[GeneCultivation] 神眷选择异常: {e.Message}");
            }
            return blessedCount;
        }
    }
}
