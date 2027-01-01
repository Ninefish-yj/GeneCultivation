#if UNIT_TESTS
using System.Linq;
using Xunit;

namespace Code.Dimension
{
    public sealed class DimensionDiplomacyRecruitmentTests
    {
        private readonly SavedMap _map = new SavedMap();
        private readonly CityData _city = new CityData { id = 4, kingdomID = 2 };
        private readonly KingdomData _kingdom = new KingdomData { id = 2, capitalID = 4 };
        private readonly DimensionLiveGrid _grid;

        public DimensionDiplomacyRecruitmentTests()
        {
            _map.cities.Add(_city);
            _map.kingdoms.Add(_kingdom);
            _grid = new DimensionLiveGrid(new DimensionRleTerrainMap
            {
                ZonesX = 1, ZonesY = 1, TileIds = _map.tileMap, TileArray = _map.tileArray,
                TileAmounts = _map.tileAmounts
            }, tile => tile != "deep_ocean");
        }

        private ActorData Resident()
        {
            var a = new ActorData
            {
                id = _map.mapStats.getNextId("unit"), cityID = 4, civ_kingdom_id = 2, asset_id = "human",
                age_overgrowth = 20, health = 100, profession = UnitProfession.Unit
            };
            _map.actors_data.Add(a);
            return a;
        }

        private void Update(double now) => new DimensionDiplomacy(_map, _grid, _ => false).Month(now);

        [Fact]
        public void AppointmentsAndArmyLinksSurviveReloadAndCaptainLoss()
        {
            for (int i = 0; i < 8; i++) Resident();
            Update(595);
            Assert.Empty(_map.armies);
            Update(600);
            var army = Assert.Single(_map.armies);
            Assert.Equal(_city.id, army.id_city);
            Assert.Equal(_kingdom.id, army.id_kingdom);
            Assert.Equal(600d, army.created_time);
            Assert.Equal(600d, _kingdom.timestamp_king_rule);
            Assert.Equal(_kingdom.kingID, _map.actors_data.Single(a => a.profession == UnitProfession.King).id);
            Assert.Equal(_city.leaderID, _map.actors_data.Single(a => a.profession == UnitProfession.Leader).id);
            Assert.Equal(_city.leaderID, _city.last_leader_id);
            Assert.Equal(2, _map.actors_data.Count(a => a.profession == UnitProfession.Warrior && a.army == army.id));
            Assert.Equal(4, _map.actors_data.Count(a => a.profession == UnitProfession.Unit));
            _map.actors_data.RemoveAll(a => a.id == army.id_captain);
            army.id_captain = -1;
            Resident();
            Update(660);
            Assert.Same(army, Assert.Single(_map.armies));
            Assert.Contains(_map.actors_data, a => a.id == army.id_captain && a.army == army.id);
            Assert.Equal(2, _map.actors_data.Count(a => a.army == army.id));
            Assert.Equal(1, _city.total_leaders);
            Assert.Equal(1, _kingdom.total_kings);
        }

        [Fact]
        public void FounderCanStillBuildAndArmyLawOnlyControlsRecruitment()
        {
            var founder = Resident();
            _kingdom.kingID = founder.id;
            Update(600);
            Assert.Equal(UnitProfession.Unit, founder.profession);
            Assert.True(_city.leaderID <= 0);
            for (int i = 0; i < 7; i++) Resident();
            DimensionLaws.Option(_map, WorldLawLibrary.world_law_civ_army).boolVal = false;
            Update(660);
            Assert.Equal(UnitProfession.King, founder.profession);
            Assert.True(_city.leaderID > 0 && _city.leaderID != founder.id);
            Assert.Empty(_map.armies);
            DimensionLaws.Option(_map, WorldLawLibrary.world_law_civ_army).boolVal = true;
            Update(720);
            Assert.Single(_map.armies);
            Assert.Equal(2, _map.actors_data.Count(a => a.profession == UnitProfession.Warrior));
        }

        [Fact]
        public void ChildrenVisitorsAndAssignedResidentsCannotBeDraftedOrAppointed()
        {
            Resident().age_overgrowth = 0;
            Resident().set("ds_dim_traveler_origin", 3);
            Resident().transportID = 8;
            Resident().army = 9;
            Resident().plot = 4;
            Resident().health = 0;
            Resident().civ_kingdom_id = 1;
            _map.clans.Add(new ClanData { chief_id = Resident().id });
            var protectedResidents = _map.actors_data.ToArray();
            for (int i = 0; i < 8; i++) Resident();
            Update(600);
            Assert.All(protectedResidents, a => Assert.Equal(UnitProfession.Unit, a.profession));
            Assert.All(protectedResidents, a => Assert.True(a.id != _kingdom.kingID && a.id != _city.leaderID));
            Assert.Single(_map.armies);
        }
    }
}
#endif
