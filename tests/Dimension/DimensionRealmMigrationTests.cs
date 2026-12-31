#if UNIT_TESTS
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using Code.Data;
using Code.Dimension;
using Xunit;

namespace GeneCultivation.Tests
{
    /// <summary>旧 v1 单空间 meta → v2 次级空间迁移：归属规则、字段保留、幂等口径。</summary>
    public class DimensionRealmMigrationTests
    {
        [Fact]
        public void LegacySpace_ReadsDoNotAllocateForActorsWithoutFloatData()
        {
            var actor = new Actor();
            Assert.Equal(0f, CultivationData.GetDimensionSpaceEnergy(actor));
            Assert.Equal(0, CultivationData.GetDimensionSpaceLevel(actor));
            Assert.Equal(0, CultivationData.GetDimensionSpaceSize(actor));
            Assert.Null(actor.data.custom_data_float);
            Assert.Null(actor.data.custom_data_bool);
        }

        [Fact]
        public void LegacySpace_MixedActorsKeepTheirOwnValuesUntilCleared()
        {
            var unrelated = new Actor();
            unrelated.data.custom_data_float = new Dictionary<string, float> { ["other"] = 42f };
            var legacy = new Actor();
            legacy.data.custom_data_float = new Dictionary<string, float>
            {
                ["ds_dim_space_energy"] = 12.75f,
                ["ds_dim_space_level"] = 3f,
                ["ds_dim_space_size"] = 120f,
                ["other"] = 7f
            };
            var actors = new[] { new Actor(), unrelated, legacy };
            Assert.Equal(new[] { 0f, 0f, 12.75f }, System.Array.ConvertAll(actors, CultivationData.GetDimensionSpaceEnergy));
            Assert.Single(unrelated.data.custom_data_float);
            Assert.Equal(3, CultivationData.GetDimensionSpaceLevel(legacy));
            Assert.Equal(120, CultivationData.GetDimensionSpaceSize(legacy));

            CultivationData.SetDimensionSpaceEnergy(legacy, 0f);
            CultivationData.SetDimensionSpaceLevel(legacy, 0);
            CultivationData.SetDimensionSpaceSize(legacy, 0);
            Assert.Equal(0f, CultivationData.GetDimensionSpaceEnergy(legacy));
            Assert.Equal(0, CultivationData.GetDimensionSpaceLevel(legacy));
            Assert.Equal(0, CultivationData.GetDimensionSpaceSize(legacy));
            Assert.Equal(7f, legacy.data.custom_data_float["other"]);
        }

        [Fact]
        public void Migration_Owner_Stays_Original_When_Alive_And_Tier11()
        {
            var cands = new List<DimensionActorInfo>
            {
                new DimensionActorInfo(7, 13, 900f),
                new DimensionActorInfo(9, 11, 100f),
            };
            Assert.Equal(9, DimensionRealmRules.PickMigrationOwner(9, cands));
        }

        [Fact]
        public void Migration_Owner_Falls_Back_To_Highest_Tier_Then_Energy_Then_Lowest_Id()
        {
            var cands = new List<DimensionActorInfo>
            {
                new DimensionActorInfo(7, 12, 900f),
                new DimensionActorInfo(8, 13, 500f),
                new DimensionActorInfo(9, 13, 700f),
                new DimensionActorInfo(10, 13, 700f),
            };
            // 原主人(3)不在了 → 归阶位最高者；同阶比能量；再平取 id 最小
            Assert.Equal(9, DimensionRealmRules.PickMigrationOwner(3, cands));
            // 原主人还在但只有 10 阶（不够资格）→ 同样回退
            var withLowOriginal = new List<DimensionActorInfo>(cands) { new DimensionActorInfo(3, 10, 99999f) };
            Assert.Equal(9, DimensionRealmRules.PickMigrationOwner(3, withLowOriginal));
        }

        [Fact]
        public void Migration_Drops_When_No_Eligible_Survivor()
        {
            Assert.Equal(-1, DimensionRealmRules.PickMigrationOwner(3, new List<DimensionActorInfo>()));
            Assert.Equal(-1, DimensionRealmRules.PickMigrationOwner(3, new List<DimensionActorInfo>
            {
                new DimensionActorInfo(3, 10, 500f),
                new DimensionActorInfo(4, 9, 500f),
            }));
        }

        [Fact]
        public void MigrateV1_Preserves_Level_Energy_Bonus_Members_Bans_And_Normalizes_Fields()
        {
            var v1 = new DimensionV1Snapshot
            {
                Level = 4,
                Energy = 3200f,
                Size = 120,
                OwnerId = 5,
                OwnerName = "旧主",
                Bonus = 2.5f,
                UnstableYears = 1,
                LastEventYear = 88,
                LastTideYear = 86,
                PendingEventType = (int)DimensionPendingEvent.SpaceRift,
                PendingEventYear = 90,
                PendingEventX = 33f,
                PendingEventY = 44f,
                Banned = new List<long> { 11, 12, 5 },
                Members = new List<long> { 5, 11, 13, 14 },
            };
            var owner = new DimensionActorInfo(5, 12, 0f);
            UnitDimensionSpace s = DimensionSpaceMigration.MigrateV1(v1, owner, 85);

            Assert.Equal(5, s.OwnerId);
            Assert.Equal(DimensionSpaceStage.Projection, s.StageEnum);
            Assert.Equal(4, s.Level);
            Assert.Equal(3200f, s.Energy, 2);
            // 投影 Lv4 至少 60+60=120 格
            Assert.Equal(120, s.Size);
            Assert.Equal(2.5f, s.BaseBonus, 3);
            Assert.Equal(1, s.UnstableYears);
            Assert.False(s.Stable);
            Assert.Equal(88, s.LastEventYear);
            Assert.Equal(86, s.LastTideYear);
            Assert.Equal((int)DimensionPendingEvent.SpaceRift, s.PendingEventType);
            Assert.Equal(90, s.PendingEventYear);
            Assert.Equal(85, s.OpenedYear);
            // 主人不在居民/封禁列表里，封禁优先于居民
            Assert.DoesNotContain(5, s.Residents);
            Assert.DoesNotContain(11, s.Residents);
            Assert.Contains(13, s.Residents);
            Assert.Contains(14, s.Residents);
            Assert.Contains(11, s.Banned);
            Assert.Contains(12, s.Banned);
            Assert.DoesNotContain(5, s.Banned);
            Assert.False(s.IsHeirlessRuin);
        }

        [Fact]
        public void MigrateV1_Clamps_Bad_Values_And_Upgrades_Stage_Size()
        {
            var v1 = new DimensionV1Snapshot { Level = 0, Energy = -50f, Size = 5, Bonus = 99f, UnstableYears = -3 };
            UnitDimensionSpace s = DimensionSpaceMigration.MigrateV1(v1, new DimensionActorInfo(2, 13, 0f), 10);
            Assert.Equal(DimensionSpaceStage.Solidified, s.StageEnum);
            Assert.Equal(1, s.Level);
            Assert.Equal(0f, s.Energy, 2);
            Assert.Equal(100, s.Size);
            Assert.Equal(3.0f, s.BaseBonus, 3);
            Assert.Equal(0, s.UnstableYears);
            Assert.True(s.Stable);
        }

        [Fact]
        public void Current_Meta_Uses_Schema_Version_And_Space_Array_So_Migration_Is_Idempotent()
        {
            string p = Path.Combine(RepoRoot(), "Code", "Dimension", "DimensionRealmManager.Persistence.cs");
            string src = File.ReadAllText(p);
            Assert.Contains("SchemaVersion > DimensionRealmRules.SchemaVersion", src);
            // 写完 v4 后下次读到的是 v4，不再进入 v1 迁移分支
            Assert.Contains("SchemaVersion = DimensionRealmRules.SchemaVersion", src);
            Assert.Contains("Spaces = list", src);
            string models = File.ReadAllText(Path.Combine(RepoRoot(), "Code", "Dimension", "DimensionSpaceModels.cs"));
            Assert.Contains("OwnerAbilityId", models);
            Assert.Contains("HeirlessYears", models);
            Assert.Contains("OpenedYear", models);
        }

        [Fact]
        public void OldSchemas_KeepStage_AndOnlyMergeStoredEnergyOnce()
        {
            var s = new UnitDimensionSpace { OwnerId = 9, StageEnum = DimensionSpaceStage.Projection, Energy = 20,
                PromotionLockedEnergy = 35, PromotionPhase = (int)DimensionPromotionPhase.Preparing,
                Map = new DimensionSpaceMap { StoredEnergy = 12 } };
            DimensionSpaceMigration.UpgradeSpace(s, 3);
            DimensionSpaceMigration.UpgradeSpace(s, 4);
            Assert.Equal(32f, s.Energy);
            Assert.Equal(35, s.PromotionLockedEnergy);
            Assert.Null(s.Map);
            var legacy = new UnitDimensionSpace { OwnerId = 10, StageEnum = DimensionSpaceStage.Solidified };
            DimensionSpaceMigration.UpgradeSpace(legacy, 2);
            Assert.True(legacy.LegacyStageGranted);
            Assert.Equal(DimensionSpaceStage.Solidified, legacy.StageEnum);
        }

        [Fact]
        public void Inheritance_ReindexesSpace_WithoutLosingResidentsOrRegion()
        {
            var s = new UnitDimensionSpace { OwnerId = 2, HeirlessYears = 1, Residents = new List<long> { 3, 4 }, Region = new DimensionSpaceRegion() };
            var spaces = new Dictionary<long, UnitDimensionSpace> { [2] = s };
            var region = s.Region;
            DimensionSpaceMigration.TransferOwnership(spaces, s, 3);
            Assert.False(spaces.ContainsKey(2));
            Assert.Same(s, spaces[3]);
            Assert.Same(region, s.Region);
            Assert.Equal(4L, Assert.Single(s.Residents));
            Assert.False(s.IsHeirlessRuin);
            spaces[4] = new UnitDimensionSpace { OwnerId = 4 };
            Assert.Throws<System.InvalidOperationException>(() => DimensionSpaceMigration.TransferOwnership(spaces, s, 4));
            Assert.Same(s, spaces[3]);
        }

        private static string RepoRoot([System.Runtime.CompilerServices.CallerFilePath] string pSource = null)
        {
            if (!string.IsNullOrEmpty(pSource))
            {
                string fromSource = Path.GetFullPath(Path.Combine(Path.GetDirectoryName(pSource) ?? "", "..", ".."));
                if (Directory.Exists(Path.Combine(fromSource, "Locales"))) return fromSource;
            }
            return null;
        }
    }
}
#endif
