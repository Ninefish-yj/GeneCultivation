using System;
using System.Collections.Generic;
using System.IO;

namespace Code.Dimension
{
    // 只在独立维度结算。双方同一拍出手，遍历单位结束后才移除阵亡者。
    internal sealed class DimensionCasualties
    {
        private readonly SavedMap _map;
        private readonly HashSet<long> _dead = new HashSet<long>();
        private readonly Dictionary<long, long> _equipment = new Dictionary<long, long>();
        private readonly HashSet<long> _cancelled = new HashSet<long>();

        internal DimensionCasualties(SavedMap map) => _map = map;

        internal static bool CanFight(ActorData a) =>
            a.id > 0 && a.health > 0 && a.transportID <= 0 && a.civ_kingdom_id > 0 &&
            a.profession == UnitProfession.Warrior && !DimensionTraveler.IsTraveler(a) &&
            !DimensionInvaderRules.IsTemporary(a);

        internal void Exchange(ActorData actor, ActorData foe)
        {
            if (!CanFight(actor) || !CanFight(foe) || actor.id == foe.id || actor.civ_kingdom_id == foe.civ_kingdom_id)
                throw new InvalidOperationException($"维度交战单位无效 {actor.id}/{foe.id}");
            foreach (var war in _map.wars)
            {
                if (!DimensionDiplomacy.Active(war)) continue;
                bool attacking = war.list_attackers.Contains(actor.civ_kingdom_id) &&
                    war.list_defenders.Contains(foe.civ_kingdom_id);
                if (!attacking && !(war.list_defenders.Contains(actor.civ_kingdom_id) &&
                    war.list_attackers.Contains(foe.civ_kingdom_id))) continue;
                actor.health--;
                foe.health--;
                if (actor.health == 0) Fall(actor, foe, war, attacking);
                if (foe.health == 0) Fall(foe, actor, war, !attacking);
                return;
            }
            throw new InvalidOperationException($"维度交战双方未处于战争中 {actor.civ_kingdom_id}/{foe.civ_kingdom_id}");
        }

        private void Fall(ActorData victim, ActorData killer, WarData war, bool attacker)
        {
            _dead.Add(victim.id);
            if (victim.saved_items != null)
                foreach (long item in victim.saved_items)
                    if (item > 0) _equipment[item] = victim.cityID;
            _map.mapStats.deaths++;
            _map.mapStats.deaths_weapon++;
            if (attacker) war.dead_attackers++;
            else war.dead_defenders++;
            war.renown++;
            war.total_deaths++;
            war.deaths_weapon++;
            killer.kills++;
            Record(victim, false);
            Record(killer, true);
        }

        private void Record(ActorData actor, bool kill)
        {
            Count(_map.kingdoms, actor.civ_kingdom_id);
            Count(_map.cities, actor.cityID);
            Count(_map.armies, actor.army);
            Count(_map.families, actor.family);
            Count(_map.clans, actor.clan);
            Count(_map.subspecies, actor.subspecies);
            Count(_map.religions, actor.religion);
            Count(_map.cultures, actor.culture);
            Count(_map.languages, actor.language);

            void Count<T>(List<T> table, long id) where T : MetaObjectData
            {
                if (id <= 0) return;
                foreach (var row in table)
                {
                    if (row.id != id) continue;
                    if (kill) row.total_kills++;
                    else
                    {
                        row.total_deaths++;
                        row.deaths_weapon++;
                    }
                    break;
                }
            }
        }

        internal void Flush(Action<long> forget)
        {
            if (_dead.Count == 0) return;
            foreach (long id in _dead) forget(id);
            _map.actors_data.RemoveAll(a => _dead.Contains(a.id));
            _map.mapStats.population = _map.actors_data.Count;
            foreach (var plot in _map.plots)
                if (_dead.Contains(plot.id_initiator_actor) || _dead.Contains(plot.id_target_actor))
                    _cancelled.Add(plot.id);
            _map.plots.RemoveAll(p => _cancelled.Contains(p.id));

            // 父母、创始人和历任统领属于历史记录，保留原编号。
            foreach (var a in _map.actors_data)
            {
                if (_dead.Contains(a.lover)) a.lover = -1;
                if (_dead.Contains(a.best_friend_id)) a.best_friend_id = -1;
                if (_dead.Contains(a.transportID)) a.transportID = -1;
                if (_cancelled.Contains(a.plot)) a.plot = -1;
                if (_equipment.Count > 0 && a.saved_items != null)
                    foreach (long id in a.saved_items) _equipment.Remove(id);
            }
            foreach (var city in _map.cities)
            {
                if (_dead.Contains(city.leaderID)) city.leaderID = -1;
                if (_equipment.Count > 0 && city.equipment != null)
                    foreach (var type in EquipmentTypes)
                        foreach (long id in Storage(city.equipment, type)) _equipment.Remove(id);
            }
            foreach (var k in _map.kingdoms) if (_dead.Contains(k.kingID)) k.kingID = -1;
            foreach (var f in _map.families) if (_dead.Contains(f.alpha_id)) f.alpha_id = -1;
            foreach (var c in _map.clans) if (_dead.Contains(c.chief_id)) c.chief_id = -1;
            foreach (var army in _map.armies) if (_dead.Contains(army.id_captain)) army.id_captain = -1;
            if (_equipment.Count > 0) ReturnEquipment();
            _equipment.Clear();
            _cancelled.Clear();
            _dead.Clear();
        }

        // 原版 LongListJsonConverter 会替换列表，离线地图没有执行 CityEquipment.loadFromSave
        // 重建内部字典。直接使用序列化字段，避免读档后装备进入旧列表。
        private static readonly EquipmentType[] EquipmentTypes = (EquipmentType[])Enum.GetValues(typeof(EquipmentType));

        private static List<long> Storage(CityEquipment equipment, EquipmentType type) => type switch
        {
            EquipmentType.Weapon => equipment.item_storage_weapons,
            EquipmentType.Helmet => equipment.item_storage_helmets,
            EquipmentType.Armor => equipment.item_storage_armor,
            EquipmentType.Boots => equipment.item_storage_boots,
            EquipmentType.Ring => equipment.item_storage_rings,
            EquipmentType.Amulet => equipment.item_storage_amulets,
            _ => throw new ArgumentOutOfRangeException(nameof(type))
        };

        private void ReturnEquipment()
        {
            foreach (var item in _map.items)
            {
                if (!_equipment.TryGetValue(item.id, out long owner)) continue;
                var city = _map.cities.Find(c => c.id == owner);
                if (city == null) continue;
                var asset = AssetManager.items.get(item.asset_id);
                if (asset == null) throw new InvalidDataException("无法归还维度阵亡者的未知装备 " + item.asset_id);
                if (city.equipment == null) city.equipment = new CityEquipment();
                Storage(city.equipment, asset.equipment_type).Add(item.id);
                _equipment.Remove(item.id);
            }
            // 没有存活持有者且没有所属城市的遗物不留在物品表中。
            _map.items.RemoveAll(item => _equipment.ContainsKey(item.id));
        }
    }
}
