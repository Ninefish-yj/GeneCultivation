using System;
using System.IO;
using System.Text;
using Code.Realm;
using Xunit;

namespace GeneCultivation.Tests.Realm
{
    public class RealmAbilityTableTests
    {
        private static string RepoRoot()
        {
            var dir = new DirectoryInfo(AppContext.BaseDirectory);
            while (dir != null)
            {
                if (File.Exists(Path.Combine(dir.FullName, "GeneCultivation.csproj")))
                    return dir.FullName;
                dir = dir.Parent;
            }
            throw new InvalidOperationException("找不到仓库根目录");
        }

        [Fact]
        public void Defaults_AreValid()
        {
            var defs = RealmAbilityTable.Defaults();
            string error;
            Assert.True(RealmAbilityTable.Validate(defs, out error), error);
            Assert.Equal(9, defs.Length);
            Assert.Equal("ds_ability_energy_bolt", defs[0].Id);
            Assert.Equal("ds_ability_reshape_land", defs[defs.Length - 1].Id);
        }

        [Fact]
        public void SerializeThenParse_RoundTrips()
        {
            var original = RealmAbilityTable.Defaults();
            var parsed = RealmAbilityTable.Parse(RealmAbilityTable.ToTsv(original));

            Assert.Equal(original.Length, parsed.Length);
            for (int i = 0; i < original.Length; i++)
            {
                Assert.Equal(original[i].Id, parsed[i].Id);
                Assert.Equal(original[i].RequiredTier, parsed[i].RequiredTier);
                Assert.Equal(original[i].Type, parsed[i].Type);
                Assert.Equal(original[i].Cooldown, parsed[i].Cooldown, 3);
                Assert.Equal(original[i].EnergyCost, parsed[i].EnergyCost, 3);
                Assert.Equal(original[i].NameEn, parsed[i].NameEn);
            }
        }

        [Fact]
        public void Parse_RejectsWrongColumnCount()
        {
            Assert.Throws<FormatException>(() => RealmAbilityTable.Parse("a\tb\tc"));
        }

        [Fact]
        public void Parse_RejectsInvalidType()
        {
            string text = "x\t1\t2\t10\tNotAType\tk\t\tN\tk\t\tD";
            Assert.Throws<FormatException>(() => RealmAbilityTable.Parse(text));
        }

        [Fact]
        public void Validate_RejectsDuplicateId()
        {
            var a = RealmAbilityTable.Defaults()[0];
            var b = RealmAbilityTable.Defaults()[1];
            b.Id = a.Id;
            string error;
            Assert.False(RealmAbilityTable.Validate(new[] { a, b }, out error));
            Assert.Contains("重复", error);
        }

        [Fact]
        public void ShippedTable_MatchesDefaults()
        {
            string path = Path.Combine(RepoRoot(), "GameResources", "Data", "realm_abilities.tsv");
            Assert.True(File.Exists(path), "缺少技能数据表: " + path);

            var shipped = RealmAbilityTable.Parse(File.ReadAllText(path, Encoding.UTF8));
            string error;
            Assert.True(RealmAbilityTable.Validate(shipped, out error), error);

            string shippedTsv = RealmAbilityTable.ToTsv(shipped).Replace("\r\n", "\n");
            string defaultTsv = RealmAbilityTable.ToTsv(RealmAbilityTable.Defaults()).Replace("\r\n", "\n");
            Assert.Equal(defaultTsv, shippedTsv);
        }

        [Fact]
        public void LoadOrFallback_WithoutRoot_UsesDefaults()
        {
            bool fromFile;
            var defs = RealmAbilityTable.LoadOrFallback(null, out fromFile);
            Assert.False(fromFile);
            Assert.Equal(RealmAbilityTable.Defaults().Length, defs.Length);
        }
    }
}
