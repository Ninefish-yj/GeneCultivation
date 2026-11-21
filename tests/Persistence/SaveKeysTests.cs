#if UNIT_TESTS
using System.Collections.Generic;
using System.Reflection;
using Code.Core.Persistence;
using Xunit;

namespace GeneCultivation.Tests.Persistence
{
    public class SaveKeysTests
    {
        /// <summary>
        /// 已发布键的冻结快照。改键 = 旧档丢数据；新增键必须同步更新此表，
        /// 让评审显式看到"存档契约变了"。
        /// </summary>
        private static readonly Dictionary<string, string> Expected = new Dictionary<string, string>
        {
            { "SchemaVersion", "ds_schema_version" },
            { "Energy", "ds_qi" },
            { "Turbulence", "ds_turb" },
            { "Tier", "ds_tier" },
            { "AnchorMind", "ds_anchor" },
            { "Domain", "ds_domain" },
            { "SanctuaryActive", "ds_sanctuary" },
            { "InDivineRealm", "ds_in_divine" },
            { "PermanentlyFallen", "ds_fallen" },
            { "EnlightenmentExp", "ds_enlight" },
            { "EnlightenmentDuration", "ds_enlight_dur" },
            { "LastYear", "ds_last_year" },
            { "CooldownPrefix", "ds_cd_" },
            { "Mastery", "ds_mastery" },
            { "PactControl", "ds_pact_control" },
            { "Faith", "ds_faith" },
            { "Martyrs", "ds_martyrs" },
            { "Piety", "ds_piety" },
            { "Apostates", "ds_apostates" },
            { "DivineFlaw", "ds_divine_flaw" },
            { "GeneEnergyCache", "ds_ge_cache" },
            { "LinkageDamage", "ds_link_dmg" },
            { "LinkageDefense", "ds_link_def" },
            { "LinkageHealth", "ds_link_hp" },
            { "LinkageSkill", "ds_link_skill" },
            { "GeneUnlocked", "ds_gene_unlocked" },
            { "Genome", "gc_genome" },
        };

        [Fact]
        public void PublicKeys_MatchFrozenSnapshot()
        {
            var fields = typeof(SaveKeys).GetFields(BindingFlags.Public | BindingFlags.Static);
            int constantCount = 0;

            foreach (var field in fields)
            {
                if (!field.IsLiteral) continue;
                constantCount++;

                Assert.True(Expected.TryGetValue(field.Name, out var expected),
                    $"新增存档键未登记：{field.Name}");
                Assert.Equal(expected, (string)field.GetRawConstantValue());
            }

            Assert.Equal(Expected.Count, constantCount);
        }
    }
}
#endif
