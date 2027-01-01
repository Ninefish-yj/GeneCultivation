#if UNIT_TESTS
using Xunit;

namespace Code.Dimension
{
    public sealed class DimensionDiplomacyTests
    {
        private readonly SavedMap _map = new();
        private readonly DimensionLiveGrid _grid;
        private readonly DimensionDiplomacy _engine;

        public DimensionDiplomacyTests()
        {
            _grid = new DimensionLiveGrid(new DimensionRleTerrainMap
            {
                ZonesX = 1, ZonesY = 1, TileIds = _map.tileMap, TileArray = _map.tileArray, TileAmounts = _map.tileAmounts
            }, t => t != "deep_ocean");
            _engine = new DimensionDiplomacy(_map, _grid, _ => false);
        }

        private KingdomData Country(int id, int soldiers, int culture = -1)
        {
            var k = new KingdomData { id = id, name = "K" + id, capitalID = id, id_culture = culture };
            _map.kingdoms.Add(k);
            var city = new CityData { id = id, kingdomID = id };
            city.zones.Add(new ZoneData { x = id, y = 1 });
            _map.cities.Add(city);
            for (int i = 0; i < soldiers; i++)
                _map.actors_data.Add(new ActorData
                {
                    id = _map.mapStats.getNextId("unit"), x = 8 * id + i % 5, y = 9 + i / 5,
                    profession = UnitProfession.Warrior, health = 10, age_overgrowth = 20,
                    cityID = id, civ_kingdom_id = id, asset_id = "human"
                });
            return k;
        }

        [Fact]
        public void NormalWarUsesClosestReachableTargetAndOneCanonicalTruceAfterRebuild()
        {
            Country(1, 12);
            Country(3, 10);
            Country(2, 10);
            _engine.Month(240);
            Assert.Empty(_map.wars);
            _engine.Month(300);
            var w = Assert.Single(_map.wars);
            Assert.Equal(1, w.main_attacker);
            Assert.Equal(2, w.main_defender);
            Assert.Equal(1, _map.mapStats.warsStarted);
            _map.mapStats.world_time = 305;
            Assert.True(DimensionDiplomacy.ApplyPower(_map, "friendship", 16, 8));
            Assert.Equal(WarWinner.Peace, w.winner);
            Assert.Equal(305, w.died_time);
            Assert.Equal("2_1", Assert.Single(_map.relations).rel_id);
            var rebuilt = new DimensionDiplomacy(_map, _grid, _ => false);
            rebuilt.Month(600);
            Assert.Single(_map.wars);
            rebuilt.Month(660);
            Assert.Equal(2, _map.wars.Count);
            DimensionDiplomacy.StopWars(_map, 665);
            DimensionDiplomacy.StopWars(_map, 666);
            Assert.Equal(665, Assert.Single(_map.relations).timestamp_last_war_ended);
            Assert.Equal(2, _map.mapStats.peacesMade);
        }

        [Fact]
        public void AllianceGrowsJoinsWarThenDissolvesWithoutLeavingForeignKeys()
        {
            Country(1, 12, 77);
            Country(2, 8, 77);
            _engine.Month(300);
            var treaty = Assert.Single(_map.alliances);
            Country(3, 5, 77);
            _engine.Month(480);
            Assert.Equal(3, treaty.kingdoms.Count);
            Country(4, 11);
            _engine.Month(540);
            var war = Assert.Single(_map.wars);
            Assert.Equal(new long[] {1, 2, 3}, war.list_attackers);
            Assert.Equal(4, war.main_defender);
            _map.mapStats.world_time = 541;
            Assert.True(DimensionDiplomacy.ApplyPower(_map, "friendship", 24, 8));
            Assert.Equal(WarWinner.Peace, war.winner);
            Assert.Equal(3, _map.relations.Count);
            for (int i = 1; i <= 3; i++)
                Assert.True(DimensionDiplomacy.ApplyPower(_map, "discord", i * 8, 8));
            Assert.Empty(_map.alliances);
            Assert.Equal(1, _map.mapStats.alliancesDissolved);
            Assert.All(_map.kingdoms, k => Assert.Equal(-1, k.allianceID));
        }

        [Fact]
        public void TotalWarRemainsLocalAndBecomesExplicitAtAccretion()
        {
            Country(1, 12);
            Country(2, 7);
            Country(3, 6);
            _engine.Month(300);
            _map.mapStats.world_time = 301;
            Assert.False(DimensionDiplomacy.ApplyPower(_map, "spite", 0, 0));
            Assert.True(DimensionDiplomacy.ApplyPower(_map, "spite", 8, 8));
            Assert.False(DimensionDiplomacy.ApplyPower(_map, "spite", 8, 8));
            Assert.Equal(WarWinner.Merged, _map.wars[0].winner);
            var total = _map.wars[1];
            Assert.Equal("spite", total.war_type);
            Country(4, 1);
            _engine.Month(305);
            Assert.Equal(new long[] {2, 3, 4}, total.list_defenders);
            DimensionDiplomacy.BeforeAccretion(_map);
            Assert.Equal("normal", total.war_type);
            Assert.Contains(total.main_defender, total.list_defenders);
            Assert.Equal(3, total.list_defenders.Count);
        }

        [Fact]
        public void LocalLawAndDisconnectedTerrainBlockNewWars()
        {
            Country(1, 12);
            Country(2, 11);
            new DimensionDiplomacy(_map, _grid, cell => cell % 64 == 14).Month(300);
            Assert.Empty(_map.wars);
            var law = DimensionLaws.Option(_map, WorldLawLibrary.world_law_diplomacy);
            law.boolVal = false;
            _engine.Month(360);
            Assert.False(DimensionDiplomacy.ApplyPower(_map, "spite", 8, 8));
            Assert.Empty(_map.wars);
            law.boolVal = true;
            _engine.Month(420);
            law.boolVal = false;
            _engine.Month(425);
            Assert.Equal(WarWinner.Peace, Assert.Single(_map.wars).winner);
        }

        [Fact]
        public void SameIdsOnDifferentMapsDoNotCompleteTwoClickPowers()
        {
            Country(1, 2);
            Country(2, 2);
            var other = new DimensionDiplomacyTests();
            var a = other.Country(1, 2);
            var b = other.Country(2, 2);
            var selection = new DimensionDiplomacy.Selection();
            Assert.False(selection.Click(_map, "unity", 8, 8).changed);
            Assert.False(selection.Click(other._map, "unity", 16, 8).changed);
            Assert.Empty(other._map.alliances);
            Assert.True(selection.Click(other._map, "unity", 8, 8).changed);
            Assert.Equal(AllianceType.Forced, Assert.Single(other._map.alliances).alliance_type);
            Assert.Equal(a.allianceID, b.allianceID);
            Assert.Empty(_map.alliances);
            Assert.False(selection.Click(other._map, "whisper_of_war", 8, 8).changed);
            Assert.True(selection.Click(other._map, "whisper_of_war", 16, 8).changed);
            Assert.Equal(-1, a.allianceID);
            var war = Assert.Single(other._map.wars);
            Assert.Equal("whisper_of_war", war.war_type);
            Assert.Equal(new long[] { 1 }, war.list_attackers);
            Assert.Equal(new long[] { 2 }, war.list_defenders);
            Assert.False(selection.Click(other._map, "unity", 8, 8).changed);
            Assert.Equal("unity_in_war", selection.Click(other._map, "unity", 16, 8).key);
            Assert.Empty(_map.wars);
        }

        [Fact]
        public void HistoryLimitKeepsActiveAndFavoriteWars()
        {
            for (int i = 0; i < 24; i++)
                _map.wars.Add(new WarData { id = i + 1, winner = WarWinner.Peace, died_time = i + 1, favorite = i == 0 });
            Country(1, 2);
            Country(2, 2);
            _map.mapStats.id_war = 25;
            _map.mapStats.world_time = 590;
            Assert.True(DimensionDiplomacy.ApplyPower(_map, "spite", 8, 8));
            _engine.Month(600);
            Assert.Equal(20, _map.wars.Count);
            Assert.Contains(_map.wars, w => w.id == 1);
            Assert.DoesNotContain(_map.wars, w => w.id == 6);
            Assert.True(DimensionDiplomacy.Active(_map.wars[19]));
        }

        [Fact]
        public void CombatRemovesLastDefenderThenClosesWarOnce()
        {
            Country(1, 1);
            Country(2, 1);
            _map.mapStats.world_time = 120;
            Assert.True(DimensionDiplomacy.ApplyPower(_map, "spite", 8, 8));
            var attacker = _map.actors_data[0];
            var defender = _map.actors_data[1];
            defender.x = attacker.x + 1;
            defender.health = 1;
            var deaths = new DimensionCasualties(_map);
            var town = new DimensionSettlement(_map, _grid, _ => false);
            town.EnableGuardPursuit();
            town.EnableLocalCombat(deaths);
            town.Begin(480);
            foreach (var unit in _map.actors_data) town.Act(unit, 480);
            deaths.Flush(id => Assert.Equal(defender.id, id));
            Assert.Equal(9, Assert.Single(_map.actors_data).health);
            _engine.Month(125);
            _engine.Month(130);
            var war = Assert.Single(_map.wars);
            Assert.Equal(WarWinner.Attackers, war.winner);
            Assert.Equal(125, war.died_time);
            Assert.Equal(1, war.dead_defenders);
            Assert.Empty(war.died_defenders);
            Assert.Equal(1, _map.mapStats.deaths_weapon);
            Assert.Single(_map.relations);
        }
    }
}
#endif
