#if UNIT_TESTS
using System;
using System.Collections.Generic;
using System.Linq;
using Code.Combat.Fx.PixelFx;
using Code.Realm.AbilityCodex;
using Xunit;

namespace GeneCultivation.Tests.Realm
{
    /// <summary>
    /// 雷系全篇与驭火链落地验收（2026-12-29 定稿）：三系 435 条 / 435 领域 / 435 图标 / 名册 1444；
    /// 雷九律 291..299、雷主直控 5、驭雷链 418..426、驭火链 427..435 与品质分布。
    /// </summary>
    public class ThunderFireExpansionTests
    {
        [Fact]
        public void ThreeBranches_Each145_Total435_AndQualityDistribution()
        {
            var all = AbilityCodexDb.BySeries(AbilitySeries.Element);
            Assert.Equal(435, all.Count);
            Assert.Equal(145, all.Count(e => AbilityCodexBranches.BranchIdOf(e) == "fire"));
            Assert.Equal(145, all.Count(e => AbilityCodexBranches.BranchIdOf(e) == "water"));
            Assert.Equal(145, all.Count(e => AbilityCodexBranches.BranchIdOf(e) == "thunder"));
            Assert.Equal(435, AbilityDomainRegistry.All.Length);
            Assert.Equal(435, AbilityIconDb.Count);

            var q = new Dictionary<string, int>();
            foreach (var e in all) { string g = AbilityQuality.GradeOf(e); q[g] = (q.TryGetValue(g, out int n) ? n : 0) + 1; }
            string[] order = { "F", "E", "D", "C", "B", "A", "S", "SS", "SSS", "九律", "主宰" };
            int[] expect = { 54, 51, 48, 45, 42, 39, 36, 33, 57, 27, 3 };
            for (int i = 0; i < order.Length; i++)
                Assert.Equal(expect[i], q.TryGetValue(order[i], out int c) ? c : 0);
        }

        [Fact]
        public void ThunderNineLaws_NamesAndSealTexts_AndRuntimeBranch()
        {
            string[] names = { "引电", "蓄雷", "驰霆", "穿骨", "霆原", "心雷", "殛天", "余电不熄", "归元" };
            string[] seals = { "引电", "蓄雷", "驰霆", "穿骨", "霆原", "心雷", "殛天", "余电", "归元" };
            for (int i = 0; i < 9; i++)
            {
                AbilityCodexEntry e = AbilityCodexDb.Get("sprite_" + (291 + i).ToString("000"));
                Assert.NotNull(e);
                Assert.Equal(names[i], e.Name);
                Assert.Equal("九律", e.Quality);
                Assert.Equal(seals[i], PxSealGlyphs.ThunderTexts[i]);
                Assert.Equal(0, PxSealGlyphs.Indices(seals[i]).Count(x => x < 0));
                Assert.Equal("thunder_law_" + (i + 1).ToString("00"), e.ChainId);
            }
            Assert.Equal(9, PxSealGlyphs.ThunderTexts.Length);
        }

        [Fact]
        public void ThunderLordDirect_5Rows_NamesAndGateTiers()
        {
            string[] ids = { "tq_lord_command", "tq_lord_summon", "tq_zhulei_julei", "tq_zhulei_qulei", "tq_zhulei_wanlei" };
            int[] gates = { 9, 9, 10, 10, 11 };
            var rows = new Dictionary<string, TechniqueRow>();
            foreach (TechniqueRow r in TechniqueRoster.All) if (r.RequireEntryId == "sprite_290") rows[r.Id] = r;
            Assert.Equal(5, rows.Count);
            for (int i = 0; i < ids.Length; i++)
            {
                Assert.True(rows.ContainsKey(ids[i]), "缺雷主直控技巧 " + ids[i]);
                Assert.Equal(gates[i], rows[ids[i]].RequireRealmTier);
                Assert.True(PxTechniqueTable.TryGet(ids[i], out PxLayerSpec[] layers));
                Assert.Single(layers);
                Assert.NotNull(PxEffects.MetaOf(layers[0].Fx));
            }
            Assert.Equal("雷主·万雷", rows["tq_zhulei_wanlei"].NameZh);
            Assert.NotEqual("万雷听令", rows["tq_zhulei_wanlei"].NameZh);
        }

        [Fact]
        public void DriveChains_ThunderAndFire_9Each_AllSSS_5Techniques()
        {
            string[] thunder = { "雷鞭", "雷蛇", "雷蟒", "雷蛟", "雷轮", "雷翼", "雷幕", "雷牢", "万雷听令" };
            string[] fire = { "火鞭", "焰蛇", "焚蟒", "炎蛟", "火轮", "焰翼", "炎幕", "火牢", "万火听令" };
            AssertDrive("thunder_drive", 418, thunder, "万雷听令域");
            AssertDrive("fire_drive", 427, fire, "万火听令域");
        }

        private static void AssertDrive(string chain, int start, string[] names, string topDomainName)
        {
            var list = AbilityCodexDb.ByChain(chain);
            Assert.Equal(9, list.Count);
            for (int i = 0; i < 9; i++)
            {
                AbilityCodexEntry e = list[i];
                Assert.Equal("sprite_" + (start + i).ToString("000"), e.Id);
                Assert.Equal(names[i], e.Name);
                Assert.Equal(i + 1, e.Tier);
                Assert.Equal("SSS", e.Quality);
                Assert.False(Code.Realm.AbilityCodex.TechniqueDomainScope.IsDomain(e.Id));
                Assert.Equal(5, TechniqueRoster.All.Count(r => r.RequireEntryId == e.Id));
                AbilityDomainSpec spec = AbilityDomainRegistry.Get(e.Id);
                Assert.NotNull(spec);
                Assert.NotNull(PxEffects.MetaOf(spec.FxId));
            }
            Assert.Equal(topDomainName, AbilityDomainRegistry.Get("sprite_" + (start + 8).ToString("000")).DomainNameZh);
            // 与现役 426/435 对应领域名唯一、与火主「万火朝宗域」不重名。
            Assert.NotEqual(AbilityDomainRegistry.Get("sprite_136").DomainNameZh, topDomainName);
        }
    }
}
#endif
