
using System;
using Code.Core;
using System.Collections.Generic;
using System.Text;
using Code.Data;
using Code.Realm;
using Code.UI;
using UnityEngine;
using Code.Events;
using Code.Traits;

namespace Code.Sect
{

    public class SectData
    {
        public string Id;
        public string Name;
        public long MasterId;
        public int FoundingYear;
        public List<long> MemberIds = new List<long>();
        public float TotalContribution;
        /// <summary>组织库藏（记在首领 actor 身上持久化；此处为运行时缓存）</summary>
        public float Treasury;
        public int HeritageGen;
        public string AncestorName;
        public int AncestorTier;
        public int Breaks;
        public int BreakYear;
    }

    public static class SectManager
    {
        private static readonly Dictionary<string, SectData> _sects = new Dictionary<string, SectData>();
        private static readonly List<SectArchive> _archives = new List<SectArchive>();
        private static readonly HashSet<string> _usedSectNames = new HashSet<string>();
        private static int _sectNameCounter;
        private static bool _archiveNamesSeeded;
        public const int SECT_ARCHIVE_WINDOW_YEARS = 50;
        public const float SECT_REVIVE_CHANCE = 0.3f;

        public static bool Enabled => Code.Core.GeneCultivationConfig.EnableSectSystem;

        public static void ClearRuntime()
        {
            _sects.Clear();
            SectOrgStore.ClearRuntime();
            DSDebug.Verbose("[GeneCultivation] 异能组织运行时已清空（开关关闭）");
        }

        public static void SetArchives(List<SectArchive> list)
        {
            _archives.Clear();
            if (list != null) _archives.AddRange(list);
        }

        public static List<SectArchive> GetArchives()
        {
            return _archives;
        }

        public static List<SectArchive> PruneArchives(List<SectArchive> list)
        {
            var result = new List<SectArchive>();
            if (list == null) return result;
            int currentYear = GetCurrentYear();
            foreach (var a in list)
            {
                if (a == null || string.IsNullOrEmpty(a.Name)) continue;
                if (a.DeathYear > 0 && currentYear - a.DeathYear > SECT_ARCHIVE_WINDOW_YEARS) continue;
                result.Add(a);
            }
            return result;
        }

        public static void RecordSectArchive(SectData sect)
        {
            if (sect == null) return;
            try
            {
                var a = new SectArchive
                {
                    Name = sect.Name,
                    AncestorName = sect.AncestorName,
                    AncestorTier = sect.AncestorTier,
                    Breaks = sect.Breaks,
                    BreakYear = sect.BreakYear,
                    DeathYear = GetCurrentYear()
                };
                _archives.RemoveAll(x => x != null && x.Name == a.Name);
                _archives.Add(a);
                DSDebug.Verbose($"组织 {sect.Name} 灭亡，档案已留存（{SECT_ARCHIVE_WINDOW_YEARS}年内可死灰复燃）");
            }
            catch (Exception e)
            { Code.Core.Safe.Report("Sect", e); }
        }

        private static SectArchive PickReviveArchive()
        {
            var candidates = new List<SectArchive>();
            foreach (var a in _archives)
            {
                if (a == null || string.IsNullOrEmpty(a.Name)) continue;
                if (a.DeathYear > 0 && GetCurrentYear() - a.DeathYear <= SECT_ARCHIVE_WINDOW_YEARS)
                    candidates.Add(a);
            }
            if (candidates.Count == 0) return null;
            if (UnityEngine.Random.value > SECT_REVIVE_CHANCE) return null;
            return candidates[UnityEngine.Random.Range(0, candidates.Count)];
        }

        public static void Init()
        {
            if (!Enabled) { _sects.Clear(); SectOrgStore.ClearRuntime(); return; }
            _sects.Clear();
            RebuildFromActors();
            foreach (var kv in _sects) _usedSectNames.Add(kv.Value.Name);
            DSDebug.Verbose("组织系统初始化完成");
        }

        public static void RebuildFromActors()
        {
            if (!Enabled) { _sects.Clear(); return; }
            if (World.world == null || World.world.units == null) return;
            _sects.Clear();
            SectOrgStore.ClearRuntime();

            foreach (var actor in World.world.units.units_only_alive)
            {
                if (actor == null) continue;
                string sectId = CultivationData.GetSectId(actor);
                if (string.IsNullOrEmpty(sectId)) continue;

                if (!_sects.ContainsKey(sectId))
                {
                    _sects[sectId] = new SectData { Id = sectId, Name = sectId };
                }
                SectData sect = _sects[sectId];
                long id = actor.getID();
                if (!sect.MemberIds.Contains(id))
                    sect.MemberIds.Add(id);

                if (CultivationData.GetSectRank(actor) == (int)SectRank.Leader)
                {
                    sect.MasterId = id;
                    sect.Name = CultivationData.GetSectName(actor) ?? sect.Name;
                    sect.FoundingYear = CultivationData.GetSectFoundedYear(actor);
                    sect.AncestorName = CultivationData.GetSectAncestorName(actor);
                    sect.TotalContribution = CultivationData.GetSectContribution(actor);
                    sect.Treasury = CultivationData.GetSectTreasury(actor);
                    sect.HeritageGen = CultivationData.GetHeritageGen(actor);
                    sect.Breaks = CultivationData.GetSectBreaks(actor);
                    sect.BreakYear = CultivationData.GetSectBreakYear(actor);
                    if (sect.HeritageGen <= 0) sect.HeritageGen = 1;
                }
            }

            foreach (var sect in _sects.Values)
            {
                if (sect.MasterId > 0) continue;
                Actor heir = null;
                int best = -1;
                foreach (long mid in sect.MemberIds)
                {
                    Actor m = FindActorById(mid);
                    if (m == null || !m.isAlive()) continue;
                    int tier = CultivationData.GetRealmTier(m);
                    if (tier > best) { best = tier; heir = m; }
                }
                if (heir == null) continue;
                sect.MasterId = heir.getID();
                if (string.IsNullOrEmpty(sect.Name) || sect.Name.StartsWith("sect_"))
                {
                    string n = CultivationData.GetSectName(heir);
                    if (!string.IsNullOrEmpty(n) && !n.StartsWith("sect_")) sect.Name = n;
                    else sect.Name = Code.Realm.TitleSuffixManager.GetBaseName(heir) + UILocalization.Get("sect_common_suffix_1");
                }
                if (sect.FoundingYear <= 0) sect.FoundingYear = GetCurrentYear();
                if (string.IsNullOrEmpty(sect.AncestorName))
                {
                    foreach (long mid in sect.MemberIds)
                    {
                        Actor m = FindActorById(mid);
                        if (m == null) continue;
                        string ancestor = CultivationData.GetSectAncestorName(m);
                        if (!string.IsNullOrEmpty(ancestor)) { sect.AncestorName = ancestor; break; }
                    }
                }
                if (!string.IsNullOrEmpty(sect.AncestorName))
                    CultivationData.SetSectAncestorName(heir, sect.AncestorName);
                if (sect.HeritageGen <= 0) sect.HeritageGen = Mathf.Max(1, CultivationData.GetHeritageGen(heir));
                int oldBreaks = 0, oldBreakYear = 0;
                foreach (long mid in sect.MemberIds)
                {
                    Actor m = FindActorById(mid);
                    if (m == null) continue;
                    int b = CultivationData.GetSectBreaks(m);
                    int y = CultivationData.GetSectBreakYear(m);
                    if (b > oldBreaks) oldBreaks = b;
                    if (y > oldBreakYear) oldBreakYear = y;
                }
                int currentYear = GetCurrentYear();
                if (oldBreakYear == 0 || oldBreakYear < currentYear)
                {
                    sect.Breaks = oldBreaks + 1;
                    sect.BreakYear = currentYear;
                }
                else
                {
                    sect.Breaks = oldBreaks;
                    sect.BreakYear = oldBreakYear;
                }
                CultivationData.SetSectBreaks(heir, sect.Breaks);
                CultivationData.SetSectBreakYear(heir, sect.BreakYear);
                CultivationData.SetSectTreasury(heir, sect.Treasury);
                DSDebug.Verbose($"组织 {sect.Name} 首领缺失，推举 {heir.getName()} 为临时首领（传承断裂第{sect.Breaks}次）");
            }
            SectOrgService.OnWorldRebuilt();
        }

        public static string GenerateRandomSectName()
        {
            if (!_archiveNamesSeeded)
            {
                _archiveNamesSeeded = true;
                foreach (var a in _archives) _usedSectNames.Add(a.Name);
            }
            string[] commonPrefixes = { UILocalization.Get("sect_common_prefix_1"), UILocalization.Get("sect_common_prefix_2"), UILocalization.Get("sect_common_prefix_3"), UILocalization.Get("sect_common_prefix_4"), UILocalization.Get("sect_common_prefix_5"), UILocalization.Get("sect_common_prefix_6"), UILocalization.Get("sect_common_prefix_7"), UILocalization.Get("sect_common_prefix_8"), UILocalization.Get("sect_common_prefix_9"), UILocalization.Get("sect_common_prefix_10") };
            string[] commonCores = { UILocalization.Get("sect_common_prefix_11"), UILocalization.Get("sect_common_prefix_12"), UILocalization.Get("sect_common_prefix_13"), UILocalization.Get("sect_common_prefix_14"), UILocalization.Get("sect_common_prefix_15"), UILocalization.Get("sect_common_prefix_16"), UILocalization.Get("sect_common_prefix_17"), UILocalization.Get("sect_common_prefix_19"), UILocalization.Get("sect_common_prefix_20"), UILocalization.Get("sect_common_prefix_21"), UILocalization.Get("sect_common_prefix_22"), UILocalization.Get("sect_common_prefix_23"), UILocalization.Get("sect_common_prefix_24"), UILocalization.Get("sect_common_prefix_25"), UILocalization.Get("sect_common_prefix_26"), UILocalization.Get("sect_common_prefix_27"), UILocalization.Get("sect_common_prefix_28"), UILocalization.Get("sect_common_prefix_29"), UILocalization.Get("sect_common_prefix_30"), UILocalization.Get("sect_common_prefix_31"), UILocalization.Get("sect_common_prefix_32"), UILocalization.Get("sect_common_prefix_33"), UILocalization.Get("sect_common_prefix_34"), UILocalization.Get("sect_common_prefix_35"), UILocalization.Get("sect_common_prefix_36"), UILocalization.Get("sect_common_prefix_37"), UILocalization.Get("sect_common_prefix_38"), UILocalization.Get("sect_common_prefix_39"), UILocalization.Get("sect_common_prefix_40"), UILocalization.Get("sect_common_prefix_41"), UILocalization.Get("sect_common_prefix_42"), UILocalization.Get("sect_common_prefix_43"), UILocalization.Get("sect_common_prefix_44"), UILocalization.Get("sect_common_prefix_45"), UILocalization.Get("sect_common_prefix_46"), UILocalization.Get("sect_common_prefix_47"), UILocalization.Get("sect_common_prefix_48"), UILocalization.Get("sect_common_prefix_49"), UILocalization.Get("sect_common_prefix_50") };
            string[] commonSuffixes = { UILocalization.Get("sect_common_suffix_1"), UILocalization.Get("sect_common_suffix_2"), UILocalization.Get("sect_common_suffix_3"), UILocalization.Get("sect_common_suffix_4"), UILocalization.Get("sect_common_suffix_5"), UILocalization.Get("sect_common_suffix_6"), UILocalization.Get("sect_common_suffix_7"), UILocalization.Get("sect_common_suffix_8"), UILocalization.Get("sect_common_suffix_9"), UILocalization.Get("sect_common_suffix_10") };

            for (int attempt = 0; attempt < 8; attempt++)
            {
                string prefix = commonPrefixes[UnityEngine.Random.Range(0, commonPrefixes.Length)];
                string suffix = commonSuffixes[UnityEngine.Random.Range(0, commonSuffixes.Length)];
                string name;
                if (UnityEngine.Random.value < 0.15f)
                {
                    name = prefix + suffix;
                }
                else if (UnityEngine.Random.value < 0.3f)
                {
                    string c1 = commonCores[UnityEngine.Random.Range(0, commonCores.Length)];
                    string c2;
                    do { c2 = commonCores[UnityEngine.Random.Range(0, commonCores.Length)]; } while (c2 == c1);
                    name = prefix + c1 + c2 + suffix;
                }
                else
                {
                    name = prefix + commonCores[UnityEngine.Random.Range(0, commonCores.Length)] + suffix;
                }
                if (_usedSectNames.Add(name)) return name;
            }
            return Code.UI.UILocalization.Tr("超能" + (++_sectNameCounter) + "组织", "Superpower Order " + (++_sectNameCounter));
        }

        public static SectData FoundSect(Actor founder, string sectName, SectRoute route = SectRoute.None)
        {
            if (!Enabled) return null;
            if (founder == null) return null;
            int tier = CultivationData.GetRealmTier(founder);
            if (tier < 1)
            {
                DSDebug.Verbose("创立组织失败：需要1阶以上超能者");
                return null;
            }
            if (!string.IsNullOrEmpty(CultivationData.GetSectId(founder)))
            {
                DSDebug.Verbose("创立组织失败：已属于其他组织");
                return null;
            }

            List<Actor> recruits = FindRecruits(founder, 2);
            if (recruits.Count < 2)
            {
                DSDebug.Verbose("创立组织失败：组织至少需要3人（创始人+2名成员）");
                return null;
            }

            SectArchive revive = null;
            if (string.IsNullOrEmpty(sectName))
            {
                revive = PickReviveArchive();
                if (revive != null)
                {
                    sectName = revive.Name;
                    DSDebug.Verbose($"组织 {sectName} 死灰复燃，{founder.getName()} 继承旧传承（断裂累计第{revive.Breaks + 1}次）");
                }
                else
                {
                    sectName = GenerateRandomSectName();
                }
            }

            string sectId = "sect_" + founder.getID() + "_" + DateTime.Now.Ticks;
            var sect = new SectData
            {
                Id = sectId,
                Name = sectName,
                MasterId = founder.getID(),
                FoundingYear = GetCurrentYear(),
                HeritageGen = 1,
                AncestorName = revive != null ? revive.AncestorName : founder.getName(),
                AncestorTier = revive != null ? revive.AncestorTier : tier,
                Breaks = revive != null ? revive.Breaks + 1 : 0,
                BreakYear = revive != null ? GetCurrentYear() : 0
            };
            if (revive != null) _archives.Remove(revive);
            sect.MemberIds.Add(founder.getID());
            _sects[sectId] = sect;
            _usedSectNames.Add(sect.Name);

            CultivationData.SetSectId(founder, sectId);
            CultivationData.SetSectRank(founder, (int)SectRank.Leader);
            CultivationData.SetHeritageGen(founder, 1);
            CultivationData.SetMasterId(founder, "");
            CultivationData.SetSectName(founder, sectName);
            CultivationData.SetSectFoundedYear(founder, sect.FoundingYear);
            CultivationData.SetSectJoinYear(founder, sect.FoundingYear);
            CultivationData.SetSectTreasury(founder, 0f);
            CultivationData.SetSectAncestorName(founder, founder.getName());
            Code.Traits.TraitManager.ApplySectTrait(founder, (int)SectRank.Leader, true);
            SectOrgService.OnSectFounded(sect, founder, revive != null, route);

            foreach (Actor r in recruits)
                JoinSect(r, sectId, SectRank.Member);

            DSDebug.Verbose(string.Format("[GeneCultivation] {0} 创立组织 [{1}]（{2}人），超能体系={3}",
                founder.getName(), sectName, sect.MemberIds.Count, ""));

            if (revive != null)
            {
                DSEventManager.RecordEvent(DSEventType.Faction,
                    string.Format(UILocalization.Get("sect_revive_title"), sectName),
                    string.Format(UILocalization.Get("sect_revive_desc"),
                        TitleSuffixManager.GetBaseName(founder), sectName, sect.Breaks),
                    TitleSuffixManager.GetBaseName(founder), founder.getID(), tier, founder);
            }
            return sect;
        }

        public static bool JoinSect(Actor actor, string sectId, SectRank rank = SectRank.Probationary)
        {
            if (!Enabled) return false;
            if (actor == null || string.IsNullOrEmpty(sectId)) return false;
            if (!_sects.ContainsKey(sectId)) return false;
            if (!string.IsNullOrEmpty(CultivationData.GetSectId(actor))) return false;

            var sect = _sects[sectId];
            long id = actor.getID();
            if (!sect.MemberIds.Contains(id))
                sect.MemberIds.Add(id);

            CultivationData.SetSectId(actor, sectId);
            CultivationData.SetSectRank(actor, (int)rank);
            CultivationData.SetSectJoinYear(actor, GetCurrentYear());
            Code.Traits.TraitManager.ApplySectTrait(actor, (int)rank, false);
            CultivationData.SetSectName(actor, sect.Name);
            if (!string.IsNullOrEmpty(sect.AncestorName))
                CultivationData.SetSectAncestorName(actor, sect.AncestorName);
            CultivationData.SetSectBreaks(actor, sect.Breaks);
            CultivationData.SetSectBreakYear(actor, sect.BreakYear);

            if (sect.MasterId > 0)
            {
                Actor master = FindActorById(sect.MasterId);
                if (master != null)
                {
                    int masterGen = CultivationData.GetHeritageGen(master);
                    CultivationData.SetHeritageGen(actor, masterGen);
                    CultivationData.SetMasterId(actor, master.getID().ToString());
                }
            }
            SectOrgService.OnMemberJoined(actor, sect, rank);
            return true;
        }

        public static void EnsureSectMembership(Actor actor)
        {
            if (!Enabled) return;
            if (actor == null || World.world == null) return;
            try
            {
                if (!CultivationData.IsAscended(actor)) return;
                int tier = CultivationData.GetRealmTier(actor);
                if (tier < 3) return;

                string sid = CultivationData.GetSectId(actor);
                if (!string.IsNullOrEmpty(sid))
                {
                    if (_sects.ContainsKey(sid)) return;
                    CultivationData.SetSectId(actor, "");
                    CultivationData.SetSectRank(actor, 0);
                }

                var candidates = new List<SectData>();
                foreach (var s in _sects.Values)
                    if (s.MemberIds.Count > 0 && s.MemberIds.Count < 50) candidates.Add(s);

                if (candidates.Count > 0)
                {
                    var pool = candidates;
                    float joinChance = 0.3f + (tier * 0.07f);
                    if (UnityEngine.Random.value < joinChance && JoinSect(actor, pool[UnityEngine.Random.Range(0, pool.Count)].Id, SectRank.Member))
                        DSDebug.Verbose($"[GeneCultivation] {actor.getName()}（{tier}阶）自动加入组织");
                    return;
                }

                float foundChance = 0.03f + (tier * 0.02f);
                if (UnityEngine.Random.value < foundChance && FoundSect(actor, null) != null)
                    DSDebug.Verbose($"[GeneCultivation] {actor.getName()}（{tier}阶）自动创建组织（概率{foundChance:P0}）");
            }
            catch (Exception e)
            { Code.Core.Safe.Report("Sect", e); }
        }

        /// <summary>按职级 → 境界 → 传承代数 评分挑选继任者；exclude 为需排除的首领本人。</summary>
        public static Actor PickSuccessor(SectData sect, Actor exclude)
        {
            if (sect == null) return null;
            var candidates = new List<SectSuccessionCandidate>();
            long excludeId = exclude != null ? exclude.getID() : 0;
            foreach (long mid in sect.MemberIds)
            {
                if (mid == excludeId) continue;
                Actor m = FindActorById(mid);
                if (m == null || !m.isAlive()) continue;
                candidates.Add(new SectSuccessionCandidate
                {
                    ActorId = mid.ToString(),
                    Rank = CultivationData.GetSectRank(m),
                    Contribution = CultivationData.GetSectContribution(m),
                    Tier = CultivationData.GetRealmTier(m),
                    Loyalty = CultivationData.GetSectLoyalty(m),
                });
            }
            SectSuccessionDecision decision = SectSuccessionRules.PickSuccession(candidates, excludeId.ToString());
            if (!decision.HasHeir) return null;
            if (!long.TryParse(decision.HeirActorId, out long heirId)) return null;
            return FindActorById(heirId);
        }

        public static void OnLeaderDied(Actor deadLeader)
        {
            if (!Enabled) return;
            if (deadLeader == null) return;
            try
            {
                string sectId = CultivationData.GetSectId(deadLeader);
                if (string.IsNullOrEmpty(sectId) || !_sects.ContainsKey(sectId)) return;
                SectData sect = _sects[sectId];
                if (sect.MasterId != deadLeader.getID()) return;

                Actor heir = PickSuccessor(sect, deadLeader);
                if (heir == null)
                {
                    RecordSectArchive(sect);
                    SectOrgStore.Remove(sect);
                    _sects.Remove(sectId);
                    DSDebug.Verbose($"[GeneCultivation] 组织 [{sect.Name}] 首领 {deadLeader.getName()} 陨落且无继任者，组织灭门归档");
                    DSEventManager.RecordEvent(DSEventType.Faction,
                        string.Format(UILocalization.Get("sect_ruin_title"), sect.Name),
                        string.Format(UILocalization.Get("sect_ruin_desc"),
                            TitleSuffixManager.GetBaseName(deadLeader), sect.Name),
                        TitleSuffixManager.GetBaseName(deadLeader), deadLeader.getID(),
                        CultivationData.GetRealmTier(deadLeader), deadLeader);
                    return;
                }

                int newGen = Mathf.Max(1, CultivationData.GetHeritageGen(deadLeader) + 1);
                SectOrgState successionState = SectOrgSuccessionService.TransferOnSuccession(sect, deadLeader, heir);
                CultivationData.SetSectName(heir, sect.Name);
                CultivationData.SetSectFoundedYear(heir, sect.FoundingYear);
                CultivationData.SetSectAncestorName(heir, sect.AncestorName);
                CultivationData.SetSectBreaks(heir, sect.Breaks);
                CultivationData.SetSectBreakYear(heir, sect.BreakYear);
                // 库藏随传承移交新首领
                CultivationData.SetSectTreasury(heir, sect.Treasury);
                CultivationData.SetHeritageGen(heir, newGen);
                CultivationData.SetSectRank(heir, (int)SectRank.Leader);
                CultivationData.SetMasterId(heir, "");
                Code.Traits.TraitManager.ApplySectTrait(heir, (int)SectRank.Leader, false);
                sect.MasterId = heir.getID();
                sect.HeritageGen = newGen;
                SectOrgSuccessionService.RefreshAll(sect, successionState);
                DSDebug.Verbose($"[GeneCultivation] 首领 {deadLeader.getName()} 陨落，{heir.getName()} 继任组织 [{sect.Name}] 第{newGen}任首领");
                DSEventManager.RecordEvent(DSEventType.Faction,
                    string.Format(UILocalization.Get("sect_succession_title"), sect.Name),
                    string.Format(UILocalization.Get("sect_succession_desc"),
                        TitleSuffixManager.GetBaseName(deadLeader), TitleSuffixManager.GetBaseName(heir), sect.Name, newGen),
                    TitleSuffixManager.GetBaseName(heir), heir.getID(), CultivationData.GetRealmTier(heir), heir);
            }
            catch (Exception e) { Code.Core.Safe.Report("Sect", e); }
        }

        public static List<SectData> GetAllSects()
        {
            return new List<SectData>(_sects.Values);
        }

        public static SectData GetSect(string sectId)
        {
            if (string.IsNullOrEmpty(sectId)) return null;
            return _sects.ContainsKey(sectId) ? _sects[sectId] : null;
        }

        /// <summary>按 id 取存活 actor（供事件、晋升、UI 复用）。</summary>
        public static Actor FindActor(long id)
        {
            if (id <= 0) return null;
            return FindActorById(id);
        }

        /// <summary>统计组织内持有指定职位的存活成员数。</summary>
        public static int CountHolders(SectData sect, SectRank rank)
        {
            if (sect == null) return 0;
            int count = 0;
            foreach (long mid in sect.MemberIds)
            {
                Actor m = FindActorById(mid);
                if (m == null || !m.isAlive()) continue;
                if ((SectRank)CultivationData.GetSectRank(m) == rank) count++;
            }
            return count;
        }

        /// <summary>成员个人贡献之和（不含库藏）。</summary>
        public static float GetMemberContributionSum(SectData sect)
        {
            if (sect == null) return 0f;
            float sum = 0f;
            foreach (long mid in sect.MemberIds)
            {
                Actor m = FindActorById(mid);
                if (m == null || !m.isAlive()) continue;
                sum += CultivationData.GetSectContribution(m);
            }
            return sum;
        }

        /// <summary>组织实力 = 库藏 + 成员个人贡献之和（组织等级评定依据）。</summary>
        public static float GetPower(SectData sect)
        {
            if (sect == null) return 0f;
            return sect.Treasury + GetMemberContributionSum(sect);
        }

        /// <summary>组织等级（1~5）。</summary>
        public static int GetSectLevel(SectData sect) => SectLevel.GetLevel(GetPower(sect));

        /// <summary>
        /// 逐出组织：清空个人组织数据并移出成员列表（首领不可由该接口逐出）。
        /// 返回是否成功。
        /// </summary>
        public static bool RemoveMember(Actor actor)
        {
            if (!Enabled || actor == null) return false;
            string sectId = CultivationData.GetSectId(actor);
            if (string.IsNullOrEmpty(sectId)) return false;
            SectData sect = GetSect(sectId);
            if (sect == null) return false;
            if (sect.MasterId == actor.getID()) return false;

            sect.MemberIds.Remove(actor.getID());
            CultivationData.SetSectId(actor, "");
            CultivationData.SetSectRank(actor, 0);
            CultivationData.SetSectName(actor, null);
            CultivationData.SetSectJoinYear(actor, 0);
            foreach (string traitId in Code.Traits.TraitManager.GetSectTraitIds())
            {
                if (actor.hasTrait(traitId)) actor.removeTrait(traitId);
            }
            SectOrgService.OnMemberLeft(actor);
            DSDebug.Verbose($"[GeneCultivation] {actor.getName()} 被逐出组织 [{sect.Name}]");
            DSEventManager.RecordEvent(DSEventType.Faction,
                string.Format(UILocalization.Get("sect_expel_title"), sect.Name),
                string.Format(UILocalization.Get("sect_expel_desc"), TitleSuffixManager.GetBaseName(actor), sect.Name),
                TitleSuffixManager.GetBaseName(actor), actor.getID(), CultivationData.GetRealmTier(actor), actor);
            return true;
        }

        /// <summary>年度世界层组织节拍：世界事件（互助/招徒/争锋）+ AI 首领补任。</summary>
        public static void RunAnnualWorldTick()
        {
            if (!Enabled) return;
            try
            {
                SectOrgService.RunAnnualWorldTick();
                foreach (var sect in _sects.Values)
                {
                    SectPromotion.AppointVacancies(sect);
                }
            }
            catch (Exception e) { Code.Core.Safe.Report("Sect", e); }
        }

        public static string GetRankName(int rank)
        {
            switch (rank)
            {
                case 1: return UILocalization.Get("sect_rank_probation");
                case 2: return UILocalization.Get("sect_rank_member");
                case 3: return UILocalization.Get("sect_rank_senior");
                case 4: return UILocalization.Get("sect_rank_captain");
                case 5: return UILocalization.Get("sect_rank_commander");
                case 6: return UILocalization.Get("sect_rank_leader");
                case 7: return UILocalization.Get("sect_rank_deputy");
                case 8: return UILocalization.Get("sect_rank_guardian");
                case 9: return UILocalization.Get("sect_rank_advisor");
                case 10: return UILocalization.Get("sect_rank_heritor");
                case 11: return UILocalization.Get("sect_rank_founder");
                default: return UILocalization.Get("sect_rank_none");
            }
        }

        public static float GetAnnualContribution(int rank)
        {
            if (!Enabled) return 0f;
            switch (rank)
            {
                case 1: return 5f;
                case 2: return 10f;
                case 3: return 15f;
                case 4: return 20f;
                case 5: return 25f;
                case 6: return 30f;
                case 7: return 28f;
                case 8: return 18f;
                case 9: return 12f;
                case 10: return 22f;
                case 11: return 35f;
                default: return 0f;
            }
        }

        private static string GetSectName(string sectId)
        {
            if (string.IsNullOrEmpty(sectId)) return UILocalization.Get("sect_rank_none");
            return _sects.ContainsKey(sectId) ? _sects[sectId].Name : sectId;
        }

        private static int GetCurrentYear()
        {
            if (World.world == null) return 0;
            return (int)(World.world.getCurWorldTime() / 365.0);
        }

        private static List<Actor> FindRecruits(Actor founder, int count)
        {
            var result = new List<Actor>();
            if (World.world == null || World.world.units == null) return result;
            // 单遍收集符合条件的飞升无组织散修，按单位列表顺序取前 count；旧第二遍仅补足首遍中断后漏掉的同类，
            // 条件相同，单遍取前 count 与原两遍结果一致。
            foreach (var actor in World.world.units.units_only_alive)
            {
                if (actor == null || actor == founder) continue;
                if (!CultivationData.IsAscended(actor)) continue;
                if (!string.IsNullOrEmpty(CultivationData.GetSectId(actor))) continue;
                result.Add(actor);
                if (result.Count >= count) break;
            }
            return result;
        }

        internal static void RemoveSectRuntime(string pSectId)
        {
            if (string.IsNullOrEmpty(pSectId)) return;
            _sects.Remove(pSectId);
        }

        /// <summary>低忠诚成员另立新组织：保留原组织主名/路线不变，新组织由分立成员组成并继承部分库藏。</summary>
        public static SectData CreateSplitSect(SectData pParent, Actor pFounder, List<Actor> pMembers, float pInitialTreasury)
        {
            if (pParent == null || pFounder == null || pMembers == null) throw new ArgumentNullException(nameof(pParent));
            if (CultivationData.GetSectId(pFounder) != pParent.Id)
                throw new InvalidOperationException("分裂失败：发起人不在原组织内");
            if (pMembers.Count < 3) throw new InvalidOperationException("分裂失败：至少需要 3 名成员");
            if (pInitialTreasury < 0f) throw new ArgumentOutOfRangeException(nameof(pInitialTreasury));

            string name = GenerateRandomSectName();
            string id = "sect_split_" + pFounder.getID() + "_" + DateTime.Now.Ticks;
            var sect = new SectData
            {
                Id = id,
                Name = name,
                MasterId = pFounder.getID(),
                FoundingYear = GetCurrentYear(),
                HeritageGen = Mathf.Max(1, pParent.HeritageGen + 1),
                AncestorName = pParent.AncestorName,
                AncestorTier = pParent.AncestorTier,
                Breaks = pParent.Breaks,
                BreakYear = GetCurrentYear(),
                Treasury = pInitialTreasury,
            };
            _sects[id] = sect;
            _usedSectNames.Add(name);
            foreach (Actor m in pMembers)
            {
                if (m == null || !m.isAlive()) continue;
                if (CultivationData.GetSectId(m) != pParent.Id)
                    throw new InvalidOperationException("分裂失败：成员 " + m.getID() + " 不属于原组织");
                bool isFounder = m == pFounder;
                SectRank rank = isFounder ? SectRank.Leader : SectRank.Member;
                pParent.MemberIds.Remove(m.getID());
                CultivationData.SetSectId(m, id);
                CultivationData.SetSectRank(m, (int)rank);
                CultivationData.SetSectName(m, name);
                CultivationData.SetSectFoundedYear(m, sect.FoundingYear);
                CultivationData.SetSectJoinYear(m, sect.FoundingYear);
                CultivationData.SetHeritageGen(m, isFounder ? 1 : sect.HeritageGen);
                CultivationData.SetMasterId(m, isFounder ? "" : pFounder.getID().ToString());
                CultivationData.SetSectAncestorName(m, sect.AncestorName);
                CultivationData.SetSectBreaks(m, sect.Breaks);
                CultivationData.SetSectBreakYear(m, sect.BreakYear);
                CultivationData.SetSectTreasury(m, isFounder ? pInitialTreasury : 0f);
                Code.Traits.TraitManager.ApplySectTrait(m, (int)rank, isFounder);
                sect.MemberIds.Add(m.getID());
                SectOrgService.OnMemberJoined(m, sect, rank);
            }
            SectOrgService.OnSectFounded(sect, pFounder, false, SectRoute.None);
            return sect;
        }

        public static void CleanupEmptySects()
        {
            if (!Enabled) return;
            var dead = new List<string>();
            foreach (var kv in _sects)
            {
                bool alive = false;
                foreach (long mid in kv.Value.MemberIds)
                {
                    Actor m = FindActorById(mid);
                    if (m != null && m.isAlive()) { alive = true; break; }
                }
                if (!alive) dead.Add(kv.Key);
            }
            foreach (string id in dead)
            {
                if (_sects.TryGetValue(id, out SectData gone)) RecordSectArchive(gone);
                _sects.Remove(id);
                DSDebug.Verbose("已清理空组织: " + id);
            }
        }

        private static Actor FindActorById(long id)
        {
            return SystemManagerExtensions.FindActorById(id);
        }
    }
}



