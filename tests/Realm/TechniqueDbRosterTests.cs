#if UNIT_TESTS
using System;
using System.Collections.Generic;
using System.Linq;
using Code.Realm.AbilityCodex;
using Xunit;

namespace GeneCultivation.Tests
{
    /// <summary>
    /// 技巧名册的硬约束：火篇 483 条（九律 48 + 其余 126 条超能 385 + 火主御火 5 + 驭火链 45）
    /// + 水系 499 条（九律 55 + 泉脉传承链 24 + 同源超能 370 + 驭水链 45 + 水主御水 5）
    /// + 雷篇 462 条（样板 16 + 雷主直控 5 + 雷九律 27 + 同源 369 + 驭雷链 45）= 1444 条；
    /// 条数与品质规则、id/名唯一、归属合法、数值落在引擎 clamp 内、状态全在白名单。
    /// 290 条领域技全部由注册表合成，不进本名册；走纯数据行表（TechniqueRow），不依赖 Unity，红一条就说明名册与代码走偏了。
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

        // 九律分布：8/6/7/5/5/5/5/4/3 = 48（领域技已迁出名册）
        private static readonly int[] Expected = { 8, 6, 7, 5, 5, 5, 5, 4, 3 };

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
        public void Total_Is_1444()
        {
            Assert.Equal(1444, TechniqueRoster.All.Length);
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
            var errs = new List<string>();
            var lostDomain = new HashSet<string>
            {
                "sprite_036", "sprite_045", "sprite_123", "sprite_124", "sprite_125",
                "sprite_131", "sprite_132", "sprite_134", "sprite_135",
            };
            for (int id = 10; id <= 135; id++)
            {
                string eid = "sprite_" + id.ToString("000");
                AbilityCodexEntry e = AbilityCodexDb.Get(eid);
                Assert.NotNull(e);
                string grade = AbilityQuality.GradeOf(e);
                int want;
                Assert.True(ExtraRule.TryGetValue(grade, out want), eid + " 未知品质 " + grade);
                int got;
                count.TryGetValue(eid, out got);
                // 名册不含合成领域技：这 9 条原本各挂 1 条真域技行，迁走后名册少 1 条（领域技仍由注册表合成 def 可施放）。
                int wantRoster = want - (lostDomain.Contains(eid) ? 1 : 0);
                if (got != wantRoster) errs.Add(eid + " grade=" + grade + " want=" + wantRoster + " got=" + got);
                extraTotal += got;
            }
            Assert.True(errs.Count == 0, string.Join("; ", errs));
            Assert.Equal(385, extraTotal);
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
            // 水系泉脉传承链：sprite_147..152 每条 4 条（A 级配招密度），共 24 条
            int springTotal = 0;
            for (int id = 147; id <= 152; id++)
            {
                int got;
                count.TryGetValue("sprite_" + id.ToString("000"), out got);
                Assert.Equal(4, got);
                springTotal += got;
            }
            Assert.Equal(24, springTotal);
            // 水系同源超能：sprite_153..281（120 铺量 + 驭水链 9）每条都必须有技巧，条数按品质梯度（与火系同款）
            int waterExtraTotal = 0;
            for (int id = 153; id <= 281; id++)
            {
                string eid = "sprite_" + id.ToString("000");
                AbilityCodexEntry e = AbilityCodexDb.Get(eid);
                Assert.NotNull(e);
                int want;
                Assert.True(ExtraRule.TryGetValue(AbilityQuality.GradeOf(e), out want), eid + " 未知品质");
                int got;
                count.TryGetValue(eid, out got);
                Assert.Equal(want, got);
                waterExtraTotal += got;
            }
            Assert.Equal(415, waterExtraTotal); // 370 + 驭水链 9 条 × SSS 密度 5 = 415
            // 主超能直控技巧组：火主 sprite_136 御火 5 条、水主 sprite_146 御水 5 条、雷主 sprite_290 5 条（御雷/听雷 + 聚雷/驱雷/万雷）。
            Assert.Equal(5, count["sprite_136"]);
            Assert.Equal(5, count["sprite_146"]);
            Assert.Equal(5, count["sprite_290"]);
            // 雷系样板：sprite_282..289 每条 2 条样板技巧（样板低密度）。
            for (int id = 282; id <= 289; id++)
                Assert.Equal(2, count["sprite_" + id.ToString("000")]);
            // 雷之九律 291..299：每条 3 条技巧。
            for (int id = 291; id <= 299; id++)
                Assert.Equal(3, count["sprite_" + id.ToString("000")]);
            // 雷系同源 300..417：按品质密度（F/E/D 2、C/B 3、A/S 4、SS/SSS 5），合计 369。
            int thunderExtraTotal = 0;
            for (int id = 300; id <= 417; id++)
            {
                string eid = "sprite_" + id.ToString("000");
                AbilityCodexEntry e = AbilityCodexDb.Get(eid);
                Assert.NotNull(e);
                int want;
                Assert.True(ExtraRule.TryGetValue(AbilityQuality.GradeOf(e), out want), eid + " 未知品质");
                int got;
                count.TryGetValue(eid, out got);
                Assert.Equal(want, got);
                thunderExtraTotal += got;
            }
            Assert.Equal(369, thunderExtraTotal);
            // 驭雷链 418..426 / 驭火链 427..435：每条 5 条技巧。
            for (int id = 418; id <= 435; id++)
                Assert.Equal(5, count["sprite_" + id.ToString("000")]);
            Assert.Equal(435, count.Count);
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
        public void Six_Tier_Field_Rows_Are_Not_Domains()
        {
            int strictDomains = 0;
            for (int i = 0; i < TechniqueRoster.All.Length; i++)
            {
                TechniqueRow r = TechniqueRoster.All[i];
                Assert.Equal(TechniqueDomainScope.IsDomain(r.Id), r.IsDomain);
                if (r.IsDomain) strictDomains++;
                // 名册内六阶场域形态行（AoE/控制阵等）一律不是领域技
                if (r.RequireRealmTier >= 6 && r.Pattern == AbilityFxPattern.Field)
                    Assert.False(r.IsDomain, r.Id + " 名册行不应判为领域技");
            }
            // 领域技不进名册：名册 1444 行 IsDomain 全 false
            Assert.Equal(0, strictDomains);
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
            // 每条途径名册条数 + 该条目注册表合成的 1 条领域技（dm_sprite_XXX）必须 ≤ 9 格。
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
                int extra = spec != null ? 1 : 0;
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
#endif
