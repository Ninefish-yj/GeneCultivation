using System;
using System.Collections.Generic;

namespace Code.Dimension
{
    internal sealed partial class DimensionDiplomacy
    {
        internal static bool Active(WarData w) => w.winner == WarWinner.Nobody && w.died_time <= 0;
        private static bool Includes(WarData w, long id) => w.list_attackers.Contains(id) || w.list_defenders.Contains(id);

        private static DiplomacyRelationData Relation(SavedMap map, long a, long b)
        {
            long high = Math.Max(a, b), low = Math.Min(a, b);
            return map.relations.Find(r => r.kingdom1_id == high && r.kingdom2_id == low);
        }

        private static void Peace(SavedMap map, long a, long b, double now)
        {
            var relation = Relation(map, a, b);
            if (relation == null)
            {
                long high = Math.Max(a, b), low = Math.Min(a, b);
                relation = new DiplomacyRelationData
                {
                    id = map.mapStats.getNextId("diplomacy"), kingdom1_id = high, kingdom2_id = low,
                    rel_id = high + "_" + low, created_time = now
                };
                map.relations.Add(relation);
            }
            relation.timestamp_last_war_ended = now;
        }

        private static void Start(SavedMap map, KingdomData attacker, KingdomData defender, double now, string type = "normal")
        {
            bool total = defender == null;
            var war = new WarData
            {
                id = map.mapStats.getNextId("war"), created_time = now,
                name = total ? attacker.name : attacker.name + " × " + defender.name,
                started_by_kingdom_id = attacker.id, started_by_kingdom_name = attacker.name,
                started_by_actor_id = attacker.kingID,
                started_by_actor_name = map.actors_data.Find(a => a.id == attacker.kingID)?.name ?? string.Empty,
                main_attacker = attacker.id, main_defender = defender?.id ?? -1,
                war_type = total ? "spite" : type, winner = WarWinner.Nobody
            };
            if (total)
            {
                war.list_attackers.Add(attacker.id);
                AddDefenders(map, war, now);
            }
            else
            {
                foreach (var k in Bloc(map, attacker)) war.list_attackers.Add(k.id);
                foreach (var k in Bloc(map, defender)) war.list_defenders.Add(k.id);
            }
            foreach (var k in map.kingdoms)
                if (Includes(war, k.id)) k.timestamp_last_war = now;
            map.wars.Add(war);
            map.mapStats.warsStarted++;
        }

        // 原版全面战争按当前世界动态枚举防守方。本地战斗和战损使用显式名单。
        private static void AddDefenders(SavedMap map, WarData war, double now)
        {
            foreach (var k in map.kingdoms)
                if (k.died_time <= 0 && k.id != war.main_attacker && !Includes(war, k.id))
                {
                    war.list_defenders.Add(k.id);
                    k.timestamp_last_war = now;
                }
        }

        internal static void BeforeAccretion(SavedMap part)
        {
            foreach (var w in part.wars)
            {
                if (!Active(w) || w.war_type != "spite") continue;
                AddDefenders(part, w, part.mapStats.world_time);
                var defender = part.kingdoms.Find(k => k.died_time <= 0 && w.list_defenders.Contains(k.id));
                if (defender == null) End(part, w, WarWinner.Attackers, part.mapStats.world_time);
                else
                {
                    w.main_defender = defender.id;
                    w.war_type = "normal";
                }
            }
        }

        private static void End(SavedMap map, WarData war, WarWinner winner, double now)
        {
            war.winner = winner;
            // 原版以正数识别已结束的战争。暂停在创世时也允许玩家立即停战。
            war.died_time = Math.Max(0.001, now);
            foreach (var k in map.kingdoms)
                if (Includes(war, k.id)) k.timestamp_last_war = now;
            foreach (long attacker in war.list_attackers)
                foreach (long defender in war.list_defenders)
                    Peace(map, attacker, defender, now);
            if (winner == WarWinner.Peace) map.mapStats.peacesMade++;
        }

        internal static void StopWars(SavedMap map, double now)
        {
            foreach (var war in map.wars)
                if (Active(war)) End(map, war, WarWinner.Peace, now);
        }

        private void Resolve(double now)
        {
            foreach (var war in _map.wars)
            {
                if (!Active(war)) continue;
                if (war.war_type == "spite") AddDefenders(_map, war, now);
                bool attacking = Armed(war.list_attackers);
                bool defending = Armed(war.list_defenders);
                if (!attacking || !defending)
                    End(_map, war, attacking ? WarWinner.Attackers : defending ? WarWinner.Defenders : WarWinner.Peace, now);
                else if (now - war.created_time >= Year * SimGlobals.m.minimum_age_before_war_stop)
                    End(_map, war, WarWinner.Peace, now);
            }

            bool Armed(List<long> side) =>
                side.Exists(id => _forces.TryGetValue(id, out var f) && f.Soldiers > 0);
        }

        private void TrimHistory()
        {
            if (_map.wars.Count <= 20) return;
            var history = _map.wars.FindAll(w => !Active(w) && !w.favorite);
            history.Sort((a, b) => a.died_time.CompareTo(b.died_time));
            foreach (var old in history)
            {
                if (_map.wars.Count <= 20) break;
                _map.wars.Remove(old);
            }
        }
    }
}
