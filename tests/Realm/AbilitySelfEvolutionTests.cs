#if UNIT_TESTS
using System;
using System.Collections.Generic;
using System.IO;
using Code.Realm.AbilityCodex;
using Xunit;

namespace GeneCultivation.Tests.Realm
{
    /// <summary>
    /// 超能「自进化」口径自检：
    ///   1) 每条 AbilityCodexEntry 永久独立（泉眼/细涧/深潭/暗涌/江潮/沧海、燧石/引薪/燎薪 各自独立，不互为进化阶段）；
    ///   2) 进化 = 同一条超能自身当前阶位 +1（不换条目、不改名），上限 = 该超能自带品质对应的封顶阶位；
    ///   3) 品质显式落在条目上（不再由同 ChainId 链顶派生）；ChainId 仅作同源分组标签；
    ///   4) 旧档兼容迁移：缺 ds_codex_tier 时回落条目初始阶位 Tier；
    ///   5) 九律并列独立、不得互化，自身也可按同一规则在品质封顶内升阶；
    ///   6) 主超能统辖本系全体超能（三主各 144），同源条目之间无上下位；
    ///   7) 伤害/战力读取点按单位当前阶位（走 AbilityCodexIdentity.GetTier / BuildAtTier / DamageOfAtTier）。
    /// </summary>
    public class AbilitySelfEvolutionTests
    {
        private const string FireLordId = "sprite_136";
        private const string WaterLordId = "sprite_146";
        private const string ThunderLordId = "sprite_290";

        private static string RepoRoot()
        {
            string dir = AppContext.BaseDirectory;
            for (int i = 0; i < 12 && !string.IsNullOrEmpty(dir); i++)
            {
                if (Directory.Exists(Path.Combine(dir, "GameResources")) && Directory.Exists(Path.Combine(dir, "Code"))) return dir;
                dir = Path.GetDirectoryName(dir.TrimEnd(Path.DirectorySeparatorChar));
            }
            return null;
        }

        private static string Read(string pRel)
        {
            string root = RepoRoot();
            Assert.False(string.IsNullOrEmpty(root), "找不到仓库根");
            return File.ReadAllText(Path.Combine(root, pRel));
        }

        private static AbilityCodexEntry Make(string id, int tier, string quality, string chain)
        {
            return new AbilityCodexEntry(id, id, id, AbilitySeries.Element, tier,
                AbilityCostKind.None, 0f, AbilityEffectKind.Damage, AbilityFxPattern.Burst,
                "a", "b", 0xFF0000, 1f, 1f, 1f, "", 0f, false,
                "", "", "", "", "", null, quality, chain);
        }

        // ---------------- 自进化：原地 +1，不换条目 ----------------
        [Fact]
        public void SelfEvolution_IncrementsOwnTier_WithinQualityCeiling_WithoutSwitchingEntry()
        {
            // 泉眼（sprite_147，初始 1 阶，自带品质 A → 封顶 6）：旧档缺省阶位 0 → 当前 1 阶。
            AbilityCodexEntry spring = AbilityCodexDb.Get("sprite_147");
            Assert.Equal("泉眼", spring.Name);
            Assert.Equal("water_spring", spring.ChainId);
            Assert.Equal("A", spring.Quality);
            Assert.Equal(6, AbilityQuality.CeilingTier(spring));
            Assert.Equal(1, AbilityQuality.CurrentTier(spring, 0));       // 旧档迁移：缺省取条目基准 Tier
            Assert.Equal(2, AbilityQuality.NextTier(spring, 0));          // 自进化：自身 1 → 2 阶
            Assert.Equal(3, AbilityQuality.NextTier(spring, 2));
            Assert.Equal(6, AbilityQuality.NextTier(spring, 5));
            Assert.Equal(0, AbilityQuality.NextTier(spring, 6));          // 到达品质封顶，不可再升
            Assert.Equal(6, AbilityQuality.CurrentTier(spring, 99));      // 越界值被品质封顶夹紧
            Assert.Equal(1, AbilityQuality.CurrentTier(spring, -3));
            Assert.Equal(5, AbilityQuality.RemainingSteps(spring, 1));
            Assert.Equal(0, AbilityQuality.RemainingSteps(spring, 6));
            Assert.False(AbilityQuality.IsPotentialRealized(spring, 1));
            Assert.True(AbilityQuality.IsPotentialRealized(spring, 6));

            // 升阶过程中条目身份恒定：名字/同源标签不变，仍是同一条超能（不会变成细涧）。
            Assert.Equal("sprite_147", spring.Id);
            Assert.NotEqual("细涧", spring.Name);
            Assert.Equal("细涧", AbilityCodexDb.Get("sprite_148").Name);
        }

        [Fact]
        public void SiblingEntries_AreIndependent_NotEvolutionStagesOfEachOther()
        {
            // 泉脉六条各自独立：初始阶位 1..6，品质同为 A（封顶 6），各自只能在自身阶位上限内升阶。
            string[] names = { "泉眼", "细涧", "深潭", "暗涌", "江潮", "沧海" };
            for (int i = 0; i < 6; i++)
            {
                AbilityCodexEntry e = AbilityCodexDb.Get("sprite_" + (147 + i).ToString("000"));
                Assert.Equal(names[i], e.Name);
                Assert.Equal(i + 1, e.Tier);
                Assert.Equal("A", e.Quality);
                Assert.Equal(6, AbilityQuality.CeilingTier(e));
                Assert.Equal(i + 1, AbilityQuality.CurrentTier(e, 0));
                int next = AbilityQuality.NextTier(e, 0);
                if (i + 1 < 6) Assert.Equal(i + 2, next);
                else Assert.Equal(0, next); // 沧海初始即 6 阶封顶，无升阶空间
            }

            // 燧石 / 引薪 / 燎薪 三条各自独立，品质同为 D（封顶 3）：零阶起步的燧石可自升到 3 阶，不改成引薪/燎薪。
            string[] flintNames = { "燧石", "引薪", "燎薪" };
            for (int i = 0; i < 3; i++)
            {
                AbilityCodexEntry e = AbilityCodexDb.Get("sprite_" + (13 + i).ToString("000"));
                Assert.Equal(flintNames[i], e.Name);
                Assert.Equal(i + 1, e.Tier);
                Assert.Equal("D", e.Quality);
                Assert.Equal(3, AbilityQuality.CeilingTier(e));
            }
            AbilityCodexEntry flint = AbilityCodexDb.Get("sprite_013");
            Assert.Equal(1, AbilityQuality.CurrentTier(flint, 0));
            Assert.Equal(2, AbilityQuality.NextTier(flint, 1));
            Assert.Equal(3, AbilityQuality.NextTier(flint, 2));
            Assert.Equal(0, AbilityQuality.NextTier(flint, 3));
            Assert.Equal("燧石", flint.Name);
        }

        [Fact]
        public void QualityCeiling_MapsEachGradeToCappedTier()
        {
            Assert.Equal(1, AbilityQuality.CeilingTierOfGrade("F", 1));
            Assert.Equal(2, AbilityQuality.CeilingTierOfGrade("E", 1));
            Assert.Equal(3, AbilityQuality.CeilingTierOfGrade("D", 1));
            Assert.Equal(4, AbilityQuality.CeilingTierOfGrade("C", 1));
            Assert.Equal(5, AbilityQuality.CeilingTierOfGrade("B", 1));
            Assert.Equal(6, AbilityQuality.CeilingTierOfGrade("A", 1));
            Assert.Equal(7, AbilityQuality.CeilingTierOfGrade("S", 1));
            Assert.Equal(8, AbilityQuality.CeilingTierOfGrade("SS", 1));
            Assert.Equal(9, AbilityQuality.CeilingTierOfGrade("SSS", 1));
            Assert.Equal(10, AbilityQuality.CeilingTierOfGrade("九律", 1));
            Assert.Equal(11, AbilityQuality.CeilingTierOfGrade("主宰", 9));
            // 封顶不低于初始阶位。
            Assert.Equal(7, AbilityQuality.CeilingTierOfGrade("F", 7));

            // F 级（残烬 sprite_012，初始 1）：封顶 1，无升阶空间。
            AbilityCodexEntry ash = AbilityCodexDb.Get("sprite_012");
            Assert.Equal("F", ash.Quality);
            Assert.Equal(1, AbilityQuality.CeilingTier(ash));
            Assert.Equal(0, AbilityQuality.RemainingSteps(ash, 0));
            Assert.True(AbilityQuality.IsPotentialRealized(ash, 0));
            Assert.Equal(0, AbilityQuality.NextTier(ash, 0));

            // SSS（终炎 sprite_134，初始 9）：封顶 9。
            AbilityCodexEntry endFlame = AbilityCodexDb.Get("sprite_134");
            Assert.Equal("SSS", endFlame.Quality);
            Assert.Equal(9, AbilityQuality.CeilingTier(endFlame));
            Assert.Equal(0, AbilityQuality.NextTier(endFlame, 8));
        }

        // ---------------- 九律：并列独立、不可互化、可自身升阶 ----------------
        [Fact]
        public void NineLaws_AreIndependent_NotConvertible_ButSelfEvolvable()
        {
            for (int i = 1; i <= 9; i++)
            {
                string fireId = "sprite_" + i.ToString("000");
                string waterId = "sprite_" + (136 + i).ToString("000");
                AbilityCodexEntry fireLaw = AbilityCodexDb.Get(fireId);
                AbilityCodexEntry waterLaw = AbilityCodexDb.Get(waterId);
                Assert.Equal("九律", fireLaw.Quality);
                Assert.Equal("九律", waterLaw.Quality);
                Assert.Equal(fireLaw.Tier, waterLaw.Tier);
                Assert.Equal("fire_law_" + i.ToString("00"), fireLaw.ChainId);
                Assert.Equal("water_law_" + i.ToString("00"), waterLaw.ChainId);
                Assert.Single(AbilityCodexDb.ByChain(fireLaw.ChainId));
                Assert.Single(AbilityCodexDb.ByChain(waterLaw.ChainId));

                // 九律自身可在「九律」品质封顶（10 阶）内原地升阶。
                Assert.Equal(10, AbilityQuality.CeilingTier(fireLaw));
                Assert.Equal(10, AbilityQuality.CeilingTier(waterLaw));
                int nextFire = AbilityQuality.NextTier(fireLaw, 0);
                Assert.Equal(Math.Min(fireLaw.Tier + 1, 10), nextFire > 0 ? nextFire : fireLaw.Tier);
                Assert.Equal(10, AbilityQuality.NextTier(fireLaw, 9));
                Assert.Equal(0, AbilityQuality.NextTier(fireLaw, 10));
                Assert.Equal("九律", fireLaw.Quality); // 升阶不改品质、不改条目

                // 九律之间、九律与同源组之间没有任何统辖/上下位（不能从一条律进化/转换到另一条律）。
                foreach (AbilityCodexEntry other in AbilityCodexDb.BySeries(AbilitySeries.Element))
                {
                    if (other.Id == fireLaw.Id || other.Id == waterLaw.Id) continue;
                    if (AbilityHierarchy.IsLordEntry(other)) continue; // 主超能统辖本支全体，属统辖关系而非九律互化
                    Assert.False(AbilityHierarchy.IsSuperior(fireLaw.Id, other.Id), fireLaw.Id + " 不应统辖 " + other.Id);
                    Assert.False(AbilityHierarchy.IsSuperior(other.Id, fireLaw.Id), other.Id + " 不应统辖 " + fireLaw.Id);
                    Assert.False(AbilityHierarchy.IsSuperior(waterLaw.Id, other.Id), waterLaw.Id + " 不应统辖 " + other.Id);
                    Assert.False(AbilityHierarchy.IsSuperior(other.Id, waterLaw.Id), other.Id + " 不应统辖 " + waterLaw.Id);
                }
            }
        }

        // ---------------- 主超能统辖本系全体（唯一层级关系） ----------------
        [Fact]
        public void LordGovernsWholeBranch_SameOriginEntriesHaveNoHierarchyBetweenThem()
        {
            AbilityCodexEntry fireLord = AbilityCodexDb.Get(FireLordId);
            AbilityCodexEntry waterLord = AbilityCodexDb.Get(WaterLordId);
            Assert.Equal("主宰", fireLord.Quality);
            Assert.Equal("主宰", waterLord.Quality);
            Assert.Equal(11, AbilityQuality.CeilingTier(fireLord));
            Assert.Equal(11, AbilityQuality.CeilingTier(waterLord));

            Assert.Equal(144, AbilityHierarchy.Subordinates(FireLordId).Count);
            Assert.Equal(144, AbilityHierarchy.Subordinates(WaterLordId).Count);
            Assert.Equal(144, AbilityHierarchy.Subordinates(ThunderLordId).Count);
            Assert.Equal(144, AbilityHierarchy.DirectSubordinates(FireLordId).Count);
            Assert.Equal(144, AbilityHierarchy.DirectSubordinates(WaterLordId).Count);
            Assert.Equal(144, AbilityHierarchy.DirectSubordinates(ThunderLordId).Count);
            Assert.Empty(AbilityHierarchy.Superiors(FireLordId));
            Assert.Empty(AbilityHierarchy.Superiors(WaterLordId));
            Assert.Empty(AbilityHierarchy.Superiors(ThunderLordId));

            foreach (AbilityCodexEntry e in AbilityCodexDb.All)
            {
                bool isWater = AbilityCodexBranches.BranchIdOf(e) == "water";
                bool isThunder = AbilityCodexBranches.BranchIdOf(e) == "thunder";
                string lord = isWater ? WaterLordId : isThunder ? ThunderLordId : FireLordId;
                if (AbilityHierarchy.IsLordEntry(e))
                {
                    Assert.Empty(AbilityHierarchy.Superiors(e.Id));
                    Assert.Empty(AbilityHierarchy.DirectSuperiors(e.Id));
                    continue;
                }
                // 每条普通超能的唯一上级 = 本支主超能。
                Assert.Equal(1, AbilityHierarchy.Superiors(e.Id).Count);
                Assert.Equal(lord, AbilityHierarchy.Superiors(e.Id)[0].Id);
                Assert.Equal(1, AbilityHierarchy.DirectSuperiors(e.Id).Count);
                Assert.Equal(lord, AbilityHierarchy.DirectSuperiors(e.Id)[0].Id);
                Assert.True(AbilityHierarchy.IsSubordinate(lord, e.Id));
                // 普通超能不统辖任何条目。
                Assert.Empty(AbilityHierarchy.DirectSubordinates(e.Id));
                Assert.Empty(AbilityHierarchy.Subordinates(e.Id));
            }

            // 同源兄弟之间不再互为上下位：泉眼/细涧/深潭…、燧石/引薪/燎薪、灯芯/长明、炉星/炉壁… 全部并列。
            Assert.False(AbilityHierarchy.IsSuperior("sprite_148", "sprite_147"));
            Assert.False(AbilityHierarchy.IsSuperior("sprite_147", "sprite_148"));
            Assert.False(AbilityHierarchy.IsSuperior("sprite_152", "sprite_151"));
            Assert.False(AbilityHierarchy.IsSubordinate("sprite_014", "sprite_013"));
            Assert.False(AbilityHierarchy.IsSuperior("sprite_015", "sprite_014"));
            Assert.False(AbilityHierarchy.IsSuperior("sprite_011", "sprite_010"));
            Assert.False(AbilityHierarchy.IsSuperior("sprite_039", "sprite_038"));

            // 主超能统辖本系全部（含九律、各同源组），不跨支。
            foreach (AbilityCodexEntry e in AbilityCodexDb.BySeries(AbilitySeries.Element))
            {
                if (AbilityHierarchy.IsLordEntry(e)) continue;
                bool isWater = AbilityCodexBranches.BranchIdOf(e) == "water";
                bool isThunder = AbilityCodexBranches.BranchIdOf(e) == "thunder";
                Assert.Equal(isWater ? WaterLordId : isThunder ? ThunderLordId : FireLordId,
                    AbilityHierarchy.RootOf(AbilitySeries.Element, isWater ? "water" : isThunder ? "thunder" : "fire").Id);
                Assert.Equal(isWater, AbilityHierarchy.IsSubordinate(WaterLordId, e.Id));
                Assert.Equal(isThunder, AbilityHierarchy.IsSubordinate(ThunderLordId, e.Id));
                Assert.Equal(!isWater && !isThunder, AbilityHierarchy.IsSubordinate(FireLordId, e.Id));
            }

            // 技巧库主超能总揽全系名册技巧（含自身直控 5 条）：火主 483、水主 499、雷主 462；普通条目仅自身。
            var fireRows = new List<TechniqueRow>();
            TechniqueLibrary.FilterRows(fireLord, TechniqueRoster.All, fireRows);
            Assert.Equal(483, fireRows.Count);
            var waterRows = new List<TechniqueRow>();
            TechniqueLibrary.FilterRows(waterLord, TechniqueRoster.All, waterRows);
            Assert.Equal(499, waterRows.Count);
            var thunderRows = new List<TechniqueRow>();
            TechniqueLibrary.FilterRows(AbilityCodexDb.Get(ThunderLordId), TechniqueRoster.All, thunderRows);
            Assert.Equal(462, thunderRows.Count);
            Assert.True(TechniqueLibrary.EntryAllowsTechnique(fireLord, "sprite_013")); // 燧石仍是火主统辖下
            Assert.True(TechniqueLibrary.EntryAllowsTechnique(waterLord, "sprite_147"));
            Assert.False(TechniqueLibrary.EntryAllowsTechnique(AbilityCodexDb.Get("sprite_147"), "sprite_148"));
        }

        [Fact]
        public void HierarchySummaryLine_UsesGovernanceWording_NotSuperiorSubordinate()
        {
            Assert.Equal("统辖：144 条本系超能", AbilityHierarchy.SummaryLine(FireLordId));
            Assert.Equal("统辖：144 条本系超能", AbilityHierarchy.SummaryLine(WaterLordId));
            Assert.Equal("统辖：144 条本系超能", AbilityHierarchy.SummaryLine(ThunderLordId));
            Assert.Equal("所属：火主", AbilityHierarchy.SummaryLine("sprite_013"));
            Assert.Equal("所属：水主", AbilityHierarchy.SummaryLine("sprite_147"));
            string src = Read("Code/Realm/AbilityCodex/AbilityHierarchy.cs");
            Assert.DoesNotContain("上位：", src);
            Assert.DoesNotContain("下位：", src);
            Assert.Contains("统辖：", src);
            Assert.Contains("所属：", src);
        }

        // ---------------- 伤害/战力读取点：按单位当前阶位 ----------------
        [Fact]
        public void ResolutionPlan_UsesGivenUnitCurrentTier_NotEntryBaseTier()
        {
            AbilityCodexEntry spring = AbilityCodexDb.Get("sprite_147"); // 初始 1 阶
            float baseDamage = AbilityResolutionPlan.DamageOfAtTier(spring, spring.Tier, 0f);
            float evolvedDamage = AbilityResolutionPlan.DamageOfAtTier(spring, 4, 0f);
            Assert.True(evolvedDamage > baseDamage, "当前阶位越高伤害基数越大");
            Assert.Equal(AbilityResolutionPlan.DamageOf(spring, 0f), baseDamage);
            Assert.Equal(baseDamage, AbilityResolutionPlan.DamageOfAtTier(spring, 0, 0f)); // 0 → 兜底条目初始阶位
            Assert.Equal(evolvedDamage, AbilityResolutionPlan.DamageOfAtTier(spring, 4, 0f));

            AbilityResolutionPlan p1 = AbilityResolutionPlan.BuildAtTier(spring, 1);
            AbilityResolutionPlan p4 = AbilityResolutionPlan.BuildAtTier(spring, 4);
            Assert.True(p4.Heal > p1.Heal, "治疗量随当前阶位提升");
            Assert.Equal(p1.Element, p4.Element);
            Assert.Equal("water", p4.Element);
        }

        // ---------------- 旧档迁移 + 持久化 + 进化原地写回（源码守卫） ----------------
        [Fact]
        public void LegacySave_Migration_And_PersistedTier_Contract_InSource()
        {
            string identity = Read("Code/Realm/AbilityCodex/AbilityCodexIdentity.cs");
            // 保留旧键 ds_codex_ability；新增阶位键 ds_codex_tier。
            Assert.Contains("KeyAbility = \"ds_codex_ability\"", identity);
            Assert.Contains("KeyTier = \"ds_codex_tier\"", identity);
            Assert.Contains("KeyOrigin = \"ds_codex_origin\"", identity);
            Assert.Contains("KeyEvolveCount = \"ds_codex_evolve_count\"", identity);
            Assert.Contains("KeyAwakenYear = \"ds_codex_awaken_year\"", identity);
            // 读阶位：缺省/非法回落条目初始阶位（AbilityQuality.CurrentTier），并提供旧档迁移补齐 EnsureTier。
            Assert.Contains("AbilityQuality.CurrentTier(entry, GetQuality(pActor), GetTierRaw(pActor))", identity);
            Assert.Contains("public static int EnsureTier(Actor pActor)", identity);
            Assert.Contains("ds_codex_ability", identity);
            // 换条目时清掉旧阶位（自进化不换条目，只 SetTier）。
            Assert.Contains("data.custom_data_string.Remove(KeyTier)", identity);

            string evolution = Read("Code/Realm/AbilityCodex/AbilityCodexEvolution.cs");
            // TryEvolve 原地升阶：SetTier 写回，不再 Set 成另一条目、不再取 GetEvolveTarget / NextInChain。
            Assert.Contains("AbilityCodexIdentity.SetTier(pActor, targetTier)", evolution);
            Assert.Contains("AbilityQuality.NextTier(current, storedGrade, currentTier)", evolution);
            Assert.Contains("AbilityCodexIdentity.RecordOrigin(pActor, true)", evolution);
            Assert.DoesNotContain("AbilityCodexIdentity.Set(pActor, target)", evolution);
            Assert.DoesNotContain("GetEvolveTarget", evolution);
            Assert.DoesNotContain("NextInChain", evolution);
            Assert.Contains("EnsureTier(actor)", evolution); // AnnualSweep 里对旧档做迁移

            string quality = Read("Code/Realm/AbilityCodex/AbilityQuality.cs");
            Assert.DoesNotContain("NextInChain", quality);
            Assert.Contains("public static int NextTier(", quality);
            Assert.Contains("public static int CeilingTierOfGrade(", quality);

            // 单位实际读取点：伤害/战力/领域品质用单位当前阶位或条目自带品质，不再读 entry.Tier 当战力。
            Assert.Contains("AbilityCodexIdentity.GetTier(pCaster)", Read("Code/Realm/AbilityCodex/Runtime/AbilityKit.cs"));
            Assert.Contains("AbilityResolutionPlan.BuildAtTier(pEntry, tier,", Read("Code/Realm/AbilityCodex/Runtime/AbilityKit.cs"));
            Assert.Contains("AbilityCodexIdentity.GetTier(actor)", Read("Code/Realm/SuperpowerPact.cs"));
            Assert.Contains("BuildAtTier", Read("Code/Realm/AbilityCodex/Runtime/AbilityResolutionPlan.cs"));
            Assert.Contains("DamageOfAtTier", Read("Code/Realm/AbilityCodex/Runtime/AbilityResolutionPlan.cs"));

            // 神祇回归复制持久化字段时包含 ds_codex_tier。
            Assert.Contains("AbilityCodexIdentity.KeyTier", Read("Code/Realm/TrueGodManager.Spawn.cs"));
        }

        [Fact]
        public void Ui_UsesEntryQualityAndCurrentTier_NotChainDerivedQuality()
        {
            string panel = Read("Code/UI/AbilityCodexPanel.Abilities.cs");
            Assert.Contains("AbilityQuality.QualityLabel(pEntry)", panel);
            Assert.DoesNotContain("AbilityQuality.QualityLabel(pEntry, __chain)", panel);
            Assert.DoesNotContain("AbilityQuality.GradeOf(pEntry, AbilityCodexDb.ByChain", panel);
            string tree = Read("Code/UI/AbilityTreeWindow.Shell.cs");
            Assert.Contains("AbilityCodexIdentity.GetTier(_actor)", tree);
            Assert.Contains("AbilityQuality.QualityLabel(e2, __stored)", tree);
            string unit = Read("Code/UI/UnitWindowIntegration.cs");
            Assert.Contains("AbilityQuality.QualityLabel(codexEntry,", unit);
            Assert.DoesNotContain("AbilityCodexDb.ByChain(codexEntry.ChainKey)", unit);
        }
    }
}
#endif