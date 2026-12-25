using System;
using System.Collections.Generic;
using System.Linq;
using Code.Realm.AbilityCodex;
using Xunit;

namespace GeneCultivation.Tests
{
    /// <summary>
    /// 技巧名册的硬约束：火篇 450 条（九律 56 + 其余 126 条超能 394）+ 水系九律 55 条（8/7/8/6/6/6/5/5/4）= 505 条；
    /// 条数与品质规则、id/名唯一、归属合法、数值落在引擎 clamp 内、状态全在白名单。
    /// 走纯数据行表（TechniqueRow），不依赖 Unity，红一条就说明名册与代码走偏了。
    /// </summary>
    public class TechniqueRosterTests
    {
        private static readonly string[] Whitelist =
        {
            "burning", "poisoned", "frozen", "stunned", "slowness", "shield",
            "rage", "dodge", "weakened", "slow", "ds_rooted",
        };

        private static readonly string[] Entries =
        {
            "sprite_001", "sprite_002", "sprite_003", "sprite_004", "sprite_005",
            "sprite_006", "sprite_007", "sprite_008", "sprite_009",
        };

        // 九律分布：9/7/8/6/6/6/5/5/4 = 56
        private static readonly int[] Expected = { 9, 7, 8, 6, 6, 6, 5, 5, 4 };

        // 水系九律分布：8/7/8/6/6/6/5/5/4 = 55（引露比火系引火少 1 条：水系每条超能另挂 1 条合成领域 dm_sprite_XXX，吃满 9 格上栏上限）
        private static readonly string[] WaterEntries =
        {
            "sprite_137", "sprite_138", "sprite_139", "sprite_140", "sprite_141",
            "sprite_142", "sprite_143", "sprite_144", "sprite_145",
        };
        private static readonly int[] WaterExpected = { 8, 7, 8, 6, 6, 6, 5, 5, 4 };

        // 其余超能按品质配招：F/E/D=2, C/B=3, A/S=4, SS/SSS=5
        private static readonly Dictionary<string, int> ExtraRule = new Dictionary<string, int>
        {
            { "F", 2 }, { "E", 2 }, { "D", 2 }, { "C", 3 }, { "B", 3 },
            { "A", 4 }, { "S", 4 }, { "SS", 5 }, { "SSS", 5 },
        };

        [Fact]
        public void Total_Is_505()
        {
            Assert.Equal(505, TechniqueRoster.All.Length);
        }

        [Fact]
        public void Law_Distribution_Matches_Roster()
        {
            var count = new Dictionary<string, int>();
            for (int i = 0; i < TechniqueRoster.All.Length; i++)
            {
                string entry = TechniqueRoster.All[i].RequireEntryId;
                int n;
                count.TryGetValue(entry, out n);
                count[entry] = n + 1;
            }
            for (int i = 0; i < Entries.Length; i++)
            {
                int got;
                count.TryGetValue(Entries[i], out got);
                Assert.Equal(Expected[i], got);
            }
            // 其余超能：sprite_010~135 每条都必须有技巧，且条数符合品质梯度
            int extraTotal = 0;
            for (int id = 10; id <= 135; id++)
            {
                string eid = "sprite_" + id.ToString("000");
                AbilityCodexEntry e = AbilityCodexDb.Get(eid);
                Assert.NotNull(e);
                string grade = AbilityQuality.GradeOf(e, AbilityCodexDb.ByChain(e.ChainKey));
                int want;
                Assert.True(ExtraRule.TryGetValue(grade, out want), eid + " 未知品质 " + grade);
                int got;
                count.TryGetValue(eid, out got);
                Assert.Equal(want, got);
                extraTotal += got;
            }
            Assert.Equal(394, extraTotal);
            // 水系九律：sprite_137..145 按 8/7/8/6/6/6/5/5/4 分布，与火系九律同款密度
            int waterTotal = 0;
            for (int i = 0; i < WaterEntries.Length; i++)
            {
                int got;
                count.TryGetValue(WaterEntries[i], out got);
                Assert.Equal(WaterExpected[i], got);
                waterTotal += got;
            }
            Assert.Equal(55, waterTotal);
            Assert.Equal(9 + 126 + 9, count.Count);
        }

        [Fact]
        public void Ids_And_Names_Are_Unique()
        {
            var ids = new HashSet<string>();
            var names = new HashSet<string>();
            for (int i = 0; i < TechniqueRoster.All.Length; i++)
            {
                TechniqueRow r = TechniqueRoster.All[i];
                Assert.False(string.IsNullOrEmpty(r.Id));
                Assert.True(r.Id.StartsWith("tq_"), r.Id);
                Assert.True(ids.Add(r.Id), "重复 id：" + r.Id);
                Assert.True(names.Add(r.NameZh), "重名：" + r.NameZh);
            }
        }

        [Fact]
        public void Every_Row_Has_Text_And_Art()
        {
            for (int i = 0; i < TechniqueRoster.All.Length; i++)
            {
                TechniqueRow r = TechniqueRoster.All[i];
                Assert.False(string.IsNullOrWhiteSpace(r.NameZh), r.Id);
                Assert.False(string.IsNullOrWhiteSpace(r.NameEn), r.Id);
                Assert.False(string.IsNullOrWhiteSpace(r.DescZh), r.Id);
                Assert.False(string.IsNullOrWhiteSpace(r.Art), r.Id);
                Assert.False(string.IsNullOrWhiteSpace(r.SecondaryArt), r.Id);
                Assert.True(r.Rgb != 0, r.Id);
                Assert.NotEqual(TechniqueId.None, r.Kind);
            }
        }

        [Fact]
        public void Values_Fit_Engine_Clamps()
        {
            for (int i = 0; i < TechniqueRoster.All.Length; i++)
            {
                TechniqueRow r = TechniqueRoster.All[i];
                Assert.True(r.RequireRealmTier >= 1 && r.RequireRealmTier <= 13, r.Id + " 门槛越界");
                Assert.True(r.Tier >= 1 && r.Tier <= 6, r.Id + " 阶位越界");
                Assert.True(r.Radius >= 1.2f && r.Radius <= 7f, r.Id + " radius=" + r.Radius);
                Assert.True(r.Cooldown >= 0f, r.Id);
                Assert.True(r.Power >= 0f, r.Id);
                if (string.IsNullOrEmpty(r.StatusId)) continue;
                bool ok = false;
                for (int k = 0; k < Whitelist.Length; k++) if (Whitelist[k] == r.StatusId) ok = true;
                Assert.True(ok, r.Id + " 状态不在白名单：" + r.StatusId);
            }
        }

        [Fact]
        public void Status_Durations_Fit_Per_Scope_Clamp()
        {
            for (int i = 0; i < TechniqueRoster.All.Length; i++)
            {
                TechniqueRow r = TechniqueRoster.All[i];
                if (string.IsNullOrEmpty(r.StatusId)) continue;
                if (r.Pattern == AbilityFxPattern.Field)
                    Assert.True(r.StatusDuration >= 1f && r.StatusDuration <= 4f, r.Id + " 场域状态=" + r.StatusDuration);
                else
                    Assert.True(r.StatusDuration >= 0.5f && r.StatusDuration <= 12f, r.Id + " 状态=" + r.StatusDuration);
            }
        }

        [Fact]
        public void Six_Tier_Field_Techniques_Cover_Eight_Domains()
        {
            var nineLawHit = new HashSet<string>();
            int nineLawDomains = 0;
            int allDomains = 0;
            for (int i = 0; i < TechniqueRoster.All.Length; i++)
            {
                TechniqueRow r = TechniqueRoster.All[i];
                if (r.IsDomain) allDomains++;
                if (r.RequireRealmTier < 6 || r.Pattern != AbilityFxPattern.Field) continue;
                if (!r.RequireEntryId.StartsWith("sprite_00")) continue;
                nineLawDomains++;
                nineLawHit.Add(r.RequireEntryId);
            }
            // 九律原有的 9 条六阶场域薄壳一条不少
            Assert.Equal(9, nineLawDomains);
            Assert.Equal(9, nineLawHit.Count);
            Assert.True(allDomains >= 9);
            // IsDomain 严格口径：Kind=Field + Pattern=Field + 门槛≥6 + Duration>0 + 语义剔除表（大范围 AoE / Hex 控制阵不算）
            int strictDomains = 0;
            for (int i = 0; i < TechniqueRoster.All.Length; i++)
            {
                TechniqueRow r = TechniqueRoster.All[i];
                bool expect = r.Kind == TechniqueId.Field && r.Pattern == AbilityFxPattern.Field
                    && r.RequireRealmTier >= 6 && r.Duration > 0f && !TechniqueDomainScope.NonFieldSemanticIds.Contains(r.Id);
                Assert.Equal(expect, r.IsDomain);
                if (r.IsDomain) strictDomains++;
            }
            Assert.Equal(17, strictDomains);   // 34 条六阶 Pattern=Field 行里：真领域 17（Hex 7 + AoE 10 已剔除）
        }

        [Fact]
        public void Cost_Kinds_Are_Legal()
        {
            for (int i = 0; i < TechniqueRoster.All.Length; i++)
            {
                TechniqueRow r = TechniqueRoster.All[i];
                if (r.CostKind == AbilityCostKind.None) Assert.Equal(0f, r.CostValue);
                else Assert.True(r.CostValue > 0f && r.CostValue <= 0.5f, r.Id + " 耗值=" + r.CostValue);
            }
        }

        [Fact]
        public void All_Techniques_Including_Domains_Fit_The_Bar()
        {
            // 战斗释放口径：领域技与普通技巧一样可绑上技巧栏（不再剔除 IsDomain）。
            // 每条途径名册条数 + 该条目可能新增的 1 条合成领域（dm_sprite_XXX，仅 FromRoster=false 条目）必须 ≤ 9 格。
            var slotted = new Dictionary<string, int>();
            for (int i = 0; i < TechniqueRoster.All.Length; i++)
            {
                TechniqueRow r = TechniqueRoster.All[i];
                int n;
                slotted.TryGetValue(r.RequireEntryId, out n);
                slotted[r.RequireEntryId] = n + 1;
            }
            foreach (KeyValuePair<string, int> kv in slotted)
            {
                AbilityDomainSpec spec = AbilityDomainRegistry.Get(kv.Key);
                int extra = spec != null && !spec.FromRoster ? 1 : 0;
                Assert.True(kv.Value + extra <= 9, kv.Key + " 可上栏 " + (kv.Value + extra) + " 条，超过 9 格");
            }
        }

        [Fact]
        public void Find_Resolves_ById_And_Misses_Cleanly()
        {
            Assert.Equal("tq_liaoren", TechniqueRoster.Find("tq_liaoren").Id);
            Assert.Null(TechniqueRoster.Find("tq_nope").Id);
            Assert.Null(TechniqueRoster.Find(null).Id);
        }
    }
}