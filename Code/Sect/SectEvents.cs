
using System;
using System.Collections.Generic;
using Code.Core;
using Code.Data;
using Code.Realm;
using Code.UI;
using UnityEngine;

namespace Code.Sect
{
    /// <summary>
    /// 组织层世界事件：同门互助、招徒考核、组织争锋。
    /// 低频限流（每年每类有限额）、有明确触发条件与可观察结果，全部写入 DSEventManager 历史。
    /// 本类只做事件编排与结果落地，规则口径见 SectRankDefinitions / SectLevel。
    /// </summary>
    public static class SectEvents
    {
        private const int AidRadius = 6;          // 互助邻近半径（格）
        private const int RecruitRadius = 8;     // 招徒邻近半径
        private const int MaxAidPerSect = 2;      // 每组织每年互助上限
        private const float AidChance = 0.35f;    // 互助触发概率
        private const float RecruitChance = 0.25f; // 单组织每年招徒概率
        private const float RivalryChance = 0.45f;  // 争锋年度触发概率
        private const int RivalryMinLevel = 2;   // 可参与争锋的组织等级
        private const float RivalryReward = 100f; // 胜方库藏奖励

        private static int _lastTickYear = -1;

        public static void OnAnnualTick()
        {
            if (!SectManager.Enabled) return;
            int year = CurrentYear();
            if (year <= 0 || year == _lastTickYear) return;
            _lastTickYear = year;

            try
            {
                AidEvents();
                RecruitEvents();
                RivalryEvent();
            }
            catch (Exception e) { Code.Core.Safe.Report("SectEvents", e); }
        }

        // 同门互助：高阶成员就近指点低阶同修，低阶获得能量与掌控度增长。
        private static void AidEvents()
        {
            foreach (var sect in SectManager.GetAllSects())
            {
                if (sect.MemberIds.Count < 2) continue;
                int aidCount = 0;
                foreach (long highId in sect.MemberIds)
                {
                    if (aidCount >= MaxAidPerSect) break;
                    Actor high = SectManager.FindActor(highId);
                    if (high == null || !high.isAlive()) continue;
                    int highTier = CultivationData.GetRealmTier(high);
                    if (highTier < 4) continue;

                    foreach (long lowId in sect.MemberIds)
                    {
                        if (aidCount >= MaxAidPerSect) break;
                        if (lowId == highId) continue;
                        Actor low = SectManager.FindActor(lowId);
                        if (low == null || !low.isAlive()) continue;
                        int lowTier = CultivationData.GetRealmTier(low);
                        if (lowTier <= 0 || lowTier >= highTier - 1) continue;
                        if (!Nearby(high, low, AidRadius)) continue;
                        if (UnityEngine.Random.value > AidChance) continue;

                        int diff = highTier - lowTier;
                        float energyGain = 10f + diff * 5f;
                        CultivationData.SetEnergy(low, CultivationData.GetEnergy(low) + energyGain);
                        CultivationData.AddMastery(low, 5f);
                        aidCount++;

                        DSDebug.Verbose($"[GeneCultivation] 互助：{high.getName()} 指点 {low.getName()}（组织 {sect.Name}）");
                        DSEventManager.RecordEvent(DSEventType.Faction,
                            string.Format(UILocalization.Get("sect_event_aid_title"), sect.Name),
                            string.Format(UILocalization.Get("sect_event_aid_desc"),
                                TitleSuffixManager.GetBaseName(high), TitleSuffixManager.GetBaseName(low), sect.Name, energyGain.ToString("F0")),
                            TitleSuffixManager.GetBaseName(low), low.getID(), lowTier, low);
                    }
                }
            }
        }

        // 招徒考核：组织就近物色无组织的高阶散修，通过境界考核后入门。
        private static void RecruitEvents()
        {
            if (World.world == null || World.world.units == null) return;
            foreach (var sect in SectManager.GetAllSects())
            {
                if (UnityEngine.Random.value > RecruitChance) continue;

                Actor candidate = null;
                foreach (Actor u in World.world.units.units_only_alive)
                {
                    if (u == null || !u.isAlive()) continue;
                    if (!CultivationData.IsAscended(u)) continue;
                    if (!string.IsNullOrEmpty(CultivationData.GetSectId(u))) continue;
                    if (CultivationData.GetRealmTier(u) < 3) continue;

                    foreach (long mid in sect.MemberIds)
                    {
                        Actor member = SectManager.FindActor(mid);
                        if (member == null || !member.isAlive()) continue;
                        if (Nearby(member, u, RecruitRadius)) { candidate = u; break; }
                    }
                    if (candidate != null) break;
                }
                if (candidate == null) continue;

                // 考核口径：境界 ≥3 即通过，收为见习成员
                if (SectManager.JoinSect(candidate, sect.Id, SectRank.Probationary))
                {
                    DSDebug.Verbose($"[GeneCultivation] 招徒：{candidate.getName()} 考核通过，加入组织 [{sect.Name}]");
                    DSEventManager.RecordEvent(DSEventType.Faction,
                        string.Format(UILocalization.Get("sect_event_recruit_title"), sect.Name),
                        string.Format(UILocalization.Get("sect_event_recruit_desc"),
                            TitleSuffixManager.GetBaseName(candidate), sect.Name, CultivationData.GetRealmTier(candidate)),
                        TitleSuffixManager.GetBaseName(candidate), candidate.getID(),
                        CultivationData.GetRealmTier(candidate), candidate);
                }
            }
        }

        // 年度争锋：在成规模组织中随机挑一对触发。
        private static void RivalryEvent()
        {
            var eligible = new List<SectData>();
            foreach (var s in SectManager.GetAllSects())
            {
                if (s.MemberIds.Count >= 2 && SectManager.GetSectLevel(s) >= RivalryMinLevel) eligible.Add(s);
            }
            if (eligible.Count < 2) return;
            if (UnityEngine.Random.value > RivalryChance) return;

            SectData a = eligible[UnityEngine.Random.Range(0, eligible.Count)];
            SectData b;
            do { b = eligible[UnityEngine.Random.Range(0, eligible.Count)]; } while (b.Id == a.Id);
            RunRivalry(a, b);
        }

        /// <summary>
        /// 组织争锋结算（年度事件与玩家手动挑战共用）：各推代表按境界+贡献评分，
        /// 胜方库藏增厚并世界层通报。返回是否完成结算。
        /// </summary>
        public static bool RunRivalry(SectData a, SectData b)
        {
            if (a == null || b == null || a.Id == b.Id) return false;
            Actor repA = BestRepresentative(a);
            Actor repB = BestRepresentative(b);
            if (repA == null || repB == null) return false;

            int scoreA = Score(repA);
            int scoreB = Score(repB);
            SectData winner = scoreA >= scoreB ? a : b;
            SectData loser = scoreA >= scoreB ? b : a;
            Actor repW = scoreA >= scoreB ? repA : repB;
            Actor repL = scoreA >= scoreB ? repB : repA;

            Actor leaderW = SectManager.FindActor(winner.MasterId);
            if (leaderW != null) CultivationData.AddSectTreasury(leaderW, RivalryReward);
            winner.Treasury = CultivationData.GetSectTreasury(leaderW);

            DSDebug.Verbose($"[GeneCultivation] 争锋：[{a.Name}] {repA.getName()} vs [{b.Name}] {repB.getName()}，胜方 [{winner.Name}]");
            string title = string.Format(UILocalization.Get("sect_event_rivalry_title"), a.Name, b.Name);
            string desc = string.Format(UILocalization.Get("sect_event_rivalry_desc"),
                TitleSuffixManager.GetBaseName(repW), winner.Name, TitleSuffixManager.GetBaseName(repL),
                loser.Name, RivalryReward.ToString("F0"));
            DSEventManager.RecordEvent(DSEventType.Faction, title, desc,
                TitleSuffixManager.GetBaseName(repW), repW.getID(), CultivationData.GetRealmTier(repW), repW);
            DSNotificationManager.NotifyMajor(title, desc);
            return true;
        }

        private static Actor BestRepresentative(SectData sect)
        {
            Actor best = null;
            int bestScore = -1;
            foreach (long mid in sect.MemberIds)
            {
                Actor m = SectManager.FindActor(mid);
                if (m == null || !m.isAlive()) continue;
                int s = Score(m);
                if (s > bestScore) { bestScore = s; best = m; }
            }
            return best;
        }

        // 代表实力评分：境界为主，个人贡献为辅。
        private static int Score(Actor actor)
        {
            return CultivationData.GetRealmTier(actor) * 1000 + (int)CultivationData.GetSectContribution(actor);
        }

        private static bool Nearby(Actor x, Actor y, int radius)
        {
            if (x == null || y == null) return false;
            float dx = x.current_position.x - y.current_position.x;
            float dy = x.current_position.y - y.current_position.y;
            return dx * dx + dy * dy <= radius * radius;
        }

        private static int CurrentYear()
        {
            if (World.world == null) return 0;
            return (int)(World.world.getCurWorldTime() / 365.0);
        }
    }
}
