#if UNIT_TESTS
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using Code.Combat.Fx.PixelFx;
using Code.Realm.AbilityCodex;
using Xunit;

namespace GeneCultivation.Tests.Realm
{
    /// <summary>
    /// 雷系样板（sprite_282..290，共 9 条）专属自检：作为后续风/土/光/本源篇章/精神/时空/血肉/机械/命运系按同模板铺开的样板。
    /// 口径：条目数据 + 技巧名册（每条 2 条，共 18 条）+ 注册表合成领域技（dm_sprite_282..290）+ 技巧/领域 fx 已注册。
    /// 本类只守雷系样板自身契约；火/水既有 281 条、全图鉴 290 条与 955 条名册的基线由其余全局测试覆盖。
    /// </summary>
    public class ThunderSampleTests
    {
        private static readonly Regex Cjk = new Regex(@"[一-鿿]", RegexOptions.Compiled);

        private static readonly HashSet<string> LegalStatus = new HashSet<string>
        {
            "burning", "poisoned", "frozen", "stunned", "slowness",
            "shield", "rage", "dodge", "weakened", "slow", "ds_rooted"
        };

        private static readonly string[] SampleIds =
        {
            "sprite_282", "sprite_283", "sprite_284", "sprite_285", "sprite_286",
            "sprite_287", "sprite_288", "sprite_289", "sprite_290"
        };

        // 样板规格：阶位 / 品质 / 效果 / 形态 / 状态（与 AbilityCodexData.Element.Thunder.cs 对齐）。
        private static readonly Dictionary<string, int> ExpectTier = new Dictionary<string, int>
        {
            { "sprite_282", 1 }, { "sprite_283", 2 }, { "sprite_284", 3 }, { "sprite_285", 4 },
            { "sprite_286", 5 }, { "sprite_287", 6 }, { "sprite_288", 7 }, { "sprite_289", 8 },
            { "sprite_290", 9 }
        };

        private static readonly Dictionary<string, string> ExpectQuality = new Dictionary<string, string>
        {
            { "sprite_282", "F" }, { "sprite_283", "E" }, { "sprite_284", "D" }, { "sprite_285", "C" },
            { "sprite_286", "B" }, { "sprite_287", "A" }, { "sprite_288", "S" }, { "sprite_289", "SS" },
            { "sprite_290", "主宰" }
        };

        private static readonly HashSet<string> SampleTechniqueSuffixes = new HashSet<string>
        {
            "arc_slash", "arc_shot", "drop_launch", "drop_beam", "chain_leap", "chain_dart",
            "lash_wrap", "lash_trip", "cloud_veil", "cloud_drizzle", "veins_guard", "veins_charge",
            "step_dash", "step_afterglow", "pillar_strike", "pillar_pin", "lord_command", "lord_summon"
        };

        [Fact]
        public void NineSampleEntries_Exist_ThunderBranch_AndFieldsComplete()
        {
            foreach (string id in SampleIds)
            {
                AbilityCodexEntry e = AbilityCodexDb.Get(id);
                Assert.NotNull(e);
                Assert.Equal(AbilitySeries.Element, e.Series);
                Assert.Equal("thunder", AbilityCodexBranches.BranchIdOf(e));

                Assert.False(string.IsNullOrWhiteSpace(e.Name), id + " 中文名空");
                Assert.False(string.IsNullOrWhiteSpace(e.NameEn), id + " 英文名为空");
                Assert.False(string.IsNullOrWhiteSpace(e.Mechanism), id + " 机制为空");
                Assert.False(string.IsNullOrWhiteSpace(e.Scene), id + " 画面为空");
                Assert.False(string.IsNullOrWhiteSpace(e.CostText), id + " 代价为空");
                Assert.False(string.IsNullOrWhiteSpace(e.Counter), id + " 克制为空");
                Assert.False(string.IsNullOrWhiteSpace(e.Note), id + " 注为空");
                Assert.False(string.IsNullOrWhiteSpace(e.Appraisal), id + " 评语为空");
                Assert.False(Cjk.IsMatch(e.NameEn), id + " 英文名含中文：" + e.NameEn);

                Assert.Equal(ExpectTier[id], e.Tier);
                Assert.Equal(ExpectQuality[id], e.Quality);
                Assert.True(e.Art.Contains("Thunder") || e.Art.Contains("Lightning") || e.Art.Contains("Bolt"),
                    id + " 主图元不含雷系关键词：" + e.Art);
                Assert.True(e.Rgb != 0, id + " 配色为 0");

                Assert.True(e.Power > 0f && e.Power <= 5f, id + " 伤害倍率越界：" + e.Power);
                Assert.True(e.Radius >= 1.2f && e.Radius <= 7f, id + " 半径越界：" + e.Radius);
                Assert.True(e.Duration >= 0.5f && e.Duration <= 12f, id + " 时长越界：" + e.Duration);

                if (!string.IsNullOrEmpty(e.StatusId))
                    Assert.True(LegalStatus.Contains(e.StatusId), id + " 状态不在白名单：" + e.StatusId);
            }
        }

        [Fact]
        public void SampleRoster_TwoPerEntry_ReferencesValid_AndFxRegistered()
        {
            // 全雷篇 462 条逐条核：须在演出表、fx 已注册；样板 282..289 各 2 条、雷主 290 共 5 条（御雷/听雷 + 聚雷/驱雷/万雷）。
            var thunderTechniqueIds = new HashSet<string>();
            var sampleRows = new List<TechniqueRow>();
            int thunderTotal = 0;
            foreach (TechniqueRow row in TechniqueRoster.All)
            {
                AbilityCodexEntry e = AbilityCodexDb.Get(row.RequireEntryId);
                if (e == null || AbilityCodexBranches.BranchIdOf(e) != "thunder") continue;
                thunderTotal++;
                Assert.True(row.Id.StartsWith("tq_"), row.Id);
                Assert.True(thunderTechniqueIds.Add(row.Id), "重复技巧 id：" + row.Id);

                Assert.True(PxTechniqueTable.TryGet(row.Id, out PxLayerSpec[] layers), row.Id + " 不在技巧演出表");
                Assert.Single(layers);
                Assert.True(layers[0].Fx.StartsWith("px-tech-"), row.Id + " fx 前缀异常：" + layers[0].Fx);
                Assert.NotNull(PxEffects.MetaOf(layers[0].Fx));

                if (SampleIds.Contains(row.RequireEntryId) && !row.Id.StartsWith("tq_zhulei_julei") && !row.Id.StartsWith("tq_zhulei_qulei") && !row.Id.StartsWith("tq_zhulei_wanlei"))
                    sampleRows.Add(row);
            }

            Assert.Equal(462, thunderTotal);
            Assert.Equal(18, sampleRows.Count);
            foreach (string id in SampleIds)
            {
                int n = 0;
                foreach (TechniqueRow row in sampleRows) if (row.RequireEntryId == id) n++;
                Assert.True(n == 2, id + " 样板技巧条数应为 2");
            }
            int lordDirect = 0;
            foreach (TechniqueRow row in TechniqueRoster.All) if (row.RequireEntryId == "sprite_290") lordDirect++;
            Assert.Equal(5, lordDirect);

            // 样板原始 18 条 fx 后缀与样板名册对齐。
            foreach (TechniqueRow row in sampleRows)
            {
                string suffix = row.Id.Substring("tq_".Length);
                Assert.True(SampleTechniqueSuffixes.Contains(suffix), "未登记样板技巧：" + row.Id);
            }
        }

        [Fact]
        public void Registry_KeepsBase281_AndAddsNineThunderDomains()
        {
            var entryIds = new HashSet<string>();
            var fxIds = new HashSet<string>();
            foreach (AbilityDomainSpec spec in AbilityDomainRegistry.All)
            {
                entryIds.Add(spec.EntryId);
                fxIds.Add(spec.FxId);
            }

            Assert.Equal(435, AbilityDomainRegistry.All.Length);

            // 基底 281 条火/水领域保持原样（sprite_001..281 各有合成领域），外加雷系 282..426 与驭火链 427..435。
            for (int num = 1; num <= 435; num++)
            {
                string id = "sprite_" + num.ToString("000");
                Assert.True(entryIds.Contains(id), "基底条目缺领域：" + id);
                Assert.True(fxIds.Contains("px-tech-dm_sprite_" + num.ToString("000")), "基底领域 fx 缺失：" + id);
            }

            // 雷系样板 9 条各自有合成领域，领域 fx 已注册。
            foreach (string id in SampleIds)
            {
                Assert.True(entryIds.Contains(id), "雷系条目缺领域：" + id);
                int num = int.Parse(id.Substring("sprite_".Length));
                string domainFx = "px-tech-dm_sprite_" + num.ToString("000");
                Assert.True(fxIds.Contains(domainFx), id + " 领域 fx 缺失：" + domainFx);
                Assert.NotNull(PxEffects.MetaOf(domainFx));
            }
        }

        [Fact]
        public void ThunderLord_IsBranchRoot_GovernsEightNormalEntries()
        {
            AbilityCodexEntry lord = AbilityCodexDb.Get("sprite_290");
            Assert.NotNull(lord);
            Assert.Equal("主宰", lord.Quality);
            Assert.True(AbilityHierarchy.IsLordEntry(lord));
            Assert.Empty(AbilityHierarchy.Superiors("sprite_290"));
            Assert.Equal(144, AbilityHierarchy.Subordinates("sprite_290").Count);
            Assert.Equal(144, AbilityHierarchy.DirectSubordinates("sprite_290").Count);

            foreach (string id in SampleIds)
            {
                if (id == "sprite_290") continue;
                Assert.Equal("sprite_290", AbilityHierarchy.RootOf(AbilitySeries.Element, "thunder").Id);
                Assert.True(AbilityHierarchy.IsSubordinate("sprite_290", id), id + " 不归雷主管辖");
            }
        }

        // 18 条雷系技巧 fx → 专属源码文件（fx id 与 PxTechniqueTable.RowsThunder 对齐）。
        private static readonly Dictionary<string, string> ThunderFxSources =
            new Dictionary<string, string>(StringComparer.Ordinal)
            {
                { "px-tech-arc_slash", "PxTechArcSlash.cs" },
                { "px-tech-arc_shot", "PxTechArcShot.cs" },
                { "px-tech-drop_launch", "PxTechDropLaunch.cs" },
                { "px-tech-drop_bolt", "PxTechDropBolt.cs" },
                { "px-tech-chain_leap", "PxTechChainLeap.cs" },
                { "px-tech-chain_dart", "PxTechChainDart.cs" },
                { "px-tech-lash_wrap", "PxTechLashWrap.cs" },
                { "px-tech-lash_trip", "PxTechLashTrip.cs" },
                { "px-tech-cloud_veil", "PxTechCloudVeil.cs" },
                { "px-tech-cloud_drizzle", "PxTechCloudDrizzle.cs" },
                { "px-tech-veins_guard", "PxTechVeinsGuard.cs" },
                { "px-tech-veins_charge", "PxTechVeinsCharge.cs" },
                { "px-tech-step_dash", "PxTechStepDash.cs" },
                { "px-tech-step_afterglow", "PxTechStepAfterglow.cs" },
                { "px-tech-pillar_strike", "PxTechPillarStrike.cs" },
                { "px-tech-pillar_pin", "PxTechPillarPin.cs" },
                { "px-tech-lord_command", "PxTechLordCommand.cs" },
                { "px-tech-lord_summon", "PxTechLordSummon.cs" }
            };

        private static readonly string[] ThunderMotifMarkers =
            { "Bolt(", "BodyArcs", "Cloud(", "GroundVeins", "Impact(", "Sparks(", "SpeedLines(", "Zigzag" };

        [Fact]
        public void Thunder_Technique_Motifs_Are_Dedicated_Not_Ellipse_Assembly()
        {
            string dir = Path.Combine(RepoRoot(), "Code", "Combat", "Fx", "PixelFx");
            foreach (var kv in ThunderFxSources)
            {
                // 注册可创建，且不是通用占位反馈。
                Assert.True(PxEffects.MetaOf(kv.Key) != null, "雷系 fx 脱离注册集: " + kv.Key);
                Assert.True(PxEffects.Create(kv.Key) != null, "雷系 fx 无法创建: " + kv.Key);
                Assert.False(PxPassiveFxTable.GenericPlaceholderFx.Contains(kv.Key),
                    kv.Key + " 仍用通用占位反馈");

                string text = File.ReadAllText(Path.Combine(dir, kv.Value));
                // 源码守卫：不得退化成纯圆盘/圆环/椭圆拼装。
                Assert.DoesNotContain("p.Disc(", text);
                Assert.DoesNotContain("p.Circle(", text);
                Assert.DoesNotContain("p.Ellipse(", text);
                // 必须落到专属雷系母题（折线电弧/绕体弧/云团/雷纹阵/命中爆裂/速度线等）。
                Assert.True(ThunderMotifMarkers.Any(m => text.Contains(m)),
                    kv.Value + " 缺专属雷系母题");
            }
        }

        private static string RepoRoot()
        {
            DirectoryInfo dir = new DirectoryInfo(AppContext.BaseDirectory);
            while (dir != null)
            {
                if (File.Exists(Path.Combine(dir.FullName, "Code", "Combat", "Fx", "PixelFx", "PxEffect.cs")))
                    return dir.FullName;
                dir = dir.Parent;
            }
            throw new DirectoryNotFoundException("找不到仓库根（Code/Combat/Fx/PixelFx/PxEffect.cs）");
        }
    }
}
#endif
