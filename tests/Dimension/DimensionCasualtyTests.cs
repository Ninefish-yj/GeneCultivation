#if UNIT_TESTS
using System;
using System.Collections.Generic;
using Xunit;

namespace Code.Dimension
{
    public sealed class DimensionCasualtyTests
    {
        private readonly SavedMap _map = new();
        private readonly ActorData _attacker = new() { id = 4, x = 1, health = 1,
            profession = UnitProfession.Warrior, civ_kingdom_id = 1, cityID = 3 };
        private readonly ActorData _defender = new() { id = 5, x = 2, health = 2,
            profession = UnitProfession.Warrior, civ_kingdom_id = 2 };
        private readonly WarData _war = new() { id = 9, list_attackers = { 1 }, list_defenders = { 2 } };
        private readonly DimensionCasualties _casualties;
        private readonly List<long> _forgotten = new();

        public DimensionCasualtyTests()
        {
            _map.actors_data.AddRange(new[] { _attacker, _defender });
            _map.kingdoms.Add(new KingdomData { id = 1, kingID = 4 });
            _map.kingdoms.Add(new KingdomData { id = 2, kingID = 5 });
            _map.cities.Add(new CityData { id = 3, leaderID = 4, founder_id = 4 });
            _map.wars.Add(_war);
            _casualties = new DimensionCasualties(_map);
        }

        [Fact]
        public void IndependentMapAllowsMutualDeathAndFlushesOnceAfterEnumeration()
        {
            _defender.health = 1;
            var grid = new DimensionLiveGrid(new DimensionRleTerrainMap {
                ZonesX = 1, ZonesY = 1, TileIds = _map.tileMap, TileArray = _map.tileArray, TileAmounts = _map.tileAmounts
            }, _ => true);
            var settlement = new DimensionSettlement(_map, grid, _ => false);
            settlement.EnableGuardPursuit();
            settlement.EnableLocalCombat(_casualties);
            int tick = DimensionEcology.StepsPerSecond;
            settlement.Begin(tick);
            foreach (var actor in _map.actors_data) settlement.Act(actor, tick);
            Assert.Equal(2, _map.actors_data.Count);
            _casualties.Flush(_forgotten.Add);
            _casualties.Flush(_forgotten.Add);
            Assert.Empty(_map.actors_data);
            Assert.Equal(2, _forgotten.Count);
            Assert.Equal(0, _map.mapStats.population);
            Assert.Equal(2, _map.mapStats.deaths);
            Assert.Equal(2, _map.mapStats.deaths_weapon);
            Assert.Equal(1, _war.dead_attackers);
            Assert.Equal(1, _war.dead_defenders);
            Assert.Equal(2, _war.total_deaths);
            Assert.Equal(2, _war.deaths_weapon);
            Assert.Equal(2, _war.renown);
            Assert.All(_map.kingdoms, k => { Assert.Equal(1, k.total_deaths); Assert.Equal(1, k.total_kills); });
        }

        [Fact]
        public void DefendingKillerCreditsOnlyCurrentWarAndPreservesHistoricalReferences()
        {
            _map.wars.Insert(0, new WarData { died_time = 20, list_attackers = { 1 }, list_defenders = { 2 } });
            _attacker.army = _attacker.family = _attacker.clan = 6;
            _map.armies.Add(new ArmyData { id = 6, id_captain = 4 });
            _map.families.Add(new FamilyData { id = 6, alpha_id = 4, main_founder_id_1 = 4 });
            _map.clans.Add(new ClanData { id = 6, chief_id = 4 });
            _map.plots.Add(new PlotData { id = 7, id_target_actor = 4 });
            _map.plots.Add(new PlotData { id = 8, id_target_actor = 5 });
            var child = new ActorData { id = 33, best_friend_id = 4, parent_id_1 = 4, plot = 7 };
            _map.actors_data.Add(child);
            _defender.lover = 4;
            _casualties.Exchange(_defender, _attacker);
            _casualties.Flush(_forgotten.Add);
            Assert.Equal(4, Assert.Single(_forgotten));
            Assert.Equal(1, _defender.kills);
            Assert.Equal(1, _defender.health);
            Assert.Equal(0, _map.wars[0].total_deaths);
            Assert.Equal(1, _war.dead_attackers);
            Assert.Equal(0, _war.dead_defenders);
            Assert.Equal(2, _map.mapStats.population);
            Assert.Equal(1, _map.armies[0].deaths_weapon);
            Assert.Equal(1, _map.families[0].total_deaths);
            Assert.Equal(1, _map.clans[0].total_deaths);
            Assert.Equal(-1, _map.armies[0].id_captain);
            Assert.Equal(-1, _map.families[0].alpha_id);
            Assert.Equal(-1, _map.clans[0].chief_id);
            Assert.Equal(-1, _map.cities[0].leaderID);
            Assert.Equal(-1, _map.kingdoms[0].kingID);
            Assert.Equal(-1, _defender.lover);
            Assert.Equal(-1, child.best_friend_id);
            Assert.Equal(-1, child.plot);
            Assert.Equal(8, Assert.Single(_map.plots).id);
            Assert.Equal(4, child.parent_id_1);
            Assert.Equal(4, _map.cities[0].founder_id);
            Assert.Equal(4, _map.families[0].main_founder_id_1);
        }

        [Fact]
        public void EquipmentReturnsOnceAndOnlyUnownedItemsAreRemoved()
        {
            _attacker.saved_items = new() { 10, 11, 12 };
            _defender.saved_items = new() { 13 };
            _defender.health = 1;
            _map.actors_data.Add(new ActorData { id = 6, saved_items = new() { 12 } });
            _map.cities[0].equipment = new CityEquipment { item_storage_weapons = new() { 11 } };
            for (int id = 10; id <= 14; id++) _map.items.Add(new ItemData { id = id });
            _map.items[0].asset_id = "ring";
            _casualties.Exchange(_attacker, _defender);
            _casualties.Flush(_forgotten.Add);
            Assert.Equal(11, Assert.Single(_map.cities[0].equipment.item_storage_weapons));
            Assert.Equal(10, Assert.Single(_map.cities[0].equipment.item_storage_rings));
            Assert.Equal(4, _map.items.Count);
            Assert.DoesNotContain(_map.items, item => item.id == 13);
        }

        [Fact]
        public void PeaceTravelAndTransportCannotConsumeHealth()
        {
            _war.winner = WarWinner.Peace;
            Assert.Throws<InvalidOperationException>(() => _casualties.Exchange(_attacker, _defender));
            _war.winner = WarWinner.Nobody;
            _defender.transportID = 99;
            Assert.False(DimensionCasualties.CanFight(_defender));
            _defender.transportID = -1;
            _defender.set("ds_dim_traveler_origin", 56);
            Assert.False(DimensionCasualties.CanFight(_defender));
            Assert.Throws<InvalidOperationException>(() => _casualties.Exchange(_attacker, _defender));
            Assert.Equal(1, _attacker.health);
            Assert.Equal(2, _defender.health);
        }
    }
}
#endif
