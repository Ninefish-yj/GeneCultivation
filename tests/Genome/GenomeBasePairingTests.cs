#if UNIT_TESTS
using System;
using System.Collections.Generic;
using Code.Realm.Genome;
using Xunit;

namespace GeneCultivation.Tests.Genome
{
    public class GenomeBasePairingTests
    {
        private static Dictionary<string, GeneBoundary?> Map(params (string id, GeneBoundary b)[] items)
        {
            var map = new Dictionary<string, GeneBoundary?>();
            foreach (var kv in items) map[kv.id] = kv.b;
            return map;
        }

        private static GeneBoundary B(char l, char r, char u, char d)
        {
            return new GeneBoundary(l, r, u, d);
        }

        private static GenomeChromosome Filled(string type, int loci, string geneId, GeneBoundary? b = null)
        {
            var c = new GenomeChromosome(type);
            for (int i = 0; i < loci; i++) c.Loci.Add(new LocusSlot(geneId));
            return c;
        }

        private static Func<string, GeneBoundary?> Resolver(Dictionary<string, GeneBoundary?> map)
        {
            return id =>
            {
                GeneBoundary? b;
                return map.TryGetValue(id, out b) ? b : null;
            };
        }

        [Fact]
        public void AllFilled_AndAllBasesMatch_IsPerfect()
        {
            var c = Filled("m", 24, "g", B('A', 'A', 'A', 'A'));
            c.VoidIndices.Add(5);
            c.AmplifierIndices.Add(9);
            var map = Map(("g", B('A', 'A', 'A', 'A')));

            var p = GenomeBasePairing.Evaluate(new List<GenomeChromosome> { c }, Resolver(map));

            Assert.Equal(22, p.RequiredLoci);
            Assert.Equal(22, p.FilledLoci);
            Assert.True(p.AllFilled);
            Assert.Equal(p.TotalPairs, p.MatchedPairs);
            Assert.True(p.IsPerfect);
        }

        [Fact]
        public void MissingNonVoidLocus_NotPerfect()
        {
            var c = Filled("m", 24, "g", B('A', 'A', 'A', 'A'));
            c.VoidIndices.Add(5);
            c.Loci[7] = LocusSlot.Empty();
            var map = Map(("g", B('A', 'A', 'A', 'A')));

            var p = GenomeBasePairing.Evaluate(new List<GenomeChromosome> { c }, Resolver(map));

            Assert.False(p.AllFilled);
            Assert.False(p.IsPerfect);
            Assert.True(p.MatchedPairs < p.TotalPairs);
        }

        [Fact]
        public void HorizontalMismatch_Fails()
        {
            var c = new GenomeChromosome("m");
            for (int i = 0; i < 24; i++) c.Loci.Add(new LocusSlot("g" + i));
            c.Loci[0] = new LocusSlot("left");   // right = A, down = A
            c.Loci[1] = new LocusSlot("right");  // left = C
            for (int i = 2; i < 24; i++) c.Loci[i] = new LocusSlot("ok");
            var map = Map(("left", B('C', 'A', 'A', 'A')), ("right", B('C', 'C', 'A', 'A')), ("ok", B('C', 'C', 'A', 'A')));

            var p = GenomeBasePairing.Evaluate(new List<GenomeChromosome> { c }, Resolver(map));

            Assert.True(p.AllFilled);
            Assert.False(p.IsPerfect);
            Assert.Equal(p.TotalPairs - 1, p.MatchedPairs);
        }

        [Fact]
        public void VerticalMismatch_Fails()
        {
            var c = new GenomeChromosome("s");
            for (int i = 0; i < 18; i++) c.Loci.Add(new LocusSlot("ok"));
            c.Loci[0] = new LocusSlot("top");    // down = A
            c.Loci[6] = new LocusSlot("bottom"); // up = G
            var map = Map(("top", B('C', 'C', 'A', 'A')), ("bottom", B('C', 'C', 'G', 'A')), ("ok", B('C', 'C', 'A', 'A')));

            var p = GenomeBasePairing.Evaluate(new List<GenomeChromosome> { c }, Resolver(map));

            Assert.False(p.IsPerfect);
            Assert.Equal(p.TotalPairs - 1, p.MatchedPairs);
        }

        [Fact]
        public void SynergySidesAlways_IsWildcard_OtherGenesStillCompareRealBases()
        {
            var c = new GenomeChromosome("s");
            for (int i = 0; i < 18; i++) c.Loci.Add(new LocusSlot("ok"));
            c.Loci[0] = new LocusSlot("gene_super_source"); // 万能序列
            c.Loci[1] = new LocusSlot("other");             // 真实碱基，left = G
            var map = Map(("gene_super_source", GeneBoundary.Wildcard()),
                ("other", B('G', 'C', 'C', 'C')),
                ("ok", B('C', 'C', 'C', 'C')));
            // 其它位置用 other/ok 配不上（ok right=C vs other left=G）会让失败；这里只验证 wildcard 邻边
            var onlyPair = new GenomeChromosome("s");
            onlyPair.Loci.Add(new LocusSlot("gene_super_source"));
            onlyPair.Loci.Add(new LocusSlot("other"));
            onlyPair.VoidIndices.AddRange(new[] { 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15, 16, 17 });

            var p = GenomeBasePairing.Evaluate(new List<GenomeChromosome> { onlyPair }, Resolver(map));

            Assert.True(p.IsPerfect);
            Assert.Equal(1, p.TotalPairs);
            Assert.Equal(1, p.MatchedPairs);
        }

        [Fact]
        public void VoidAndAmplifierLoci_AreExcluded_NoGenesNoChainsNoPairing()
        {
            var c = new GenomeChromosome("s");
            for (int i = 0; i < 18; i++) c.Loci.Add(new LocusSlot("ok"));
            c.VoidIndices.Add(0);
            c.AmplifierIndices.Add(6);
            // 即使模型残留非法基因，特殊位点也不参与必需位点/配对
            c.Loci[0] = new LocusSlot("bad");
            c.Loci[6] = new LocusSlot("bad");
            var map = Map(("ok", B('A', 'A', 'A', 'A')), ("bad", B('C', 'C', 'C', 'C')));

            var p = GenomeBasePairing.Evaluate(new List<GenomeChromosome> { c }, Resolver(map));

            Assert.Equal(16, p.RequiredLoci);
            Assert.Equal(16, p.FilledLoci);
            Assert.True(p.IsPerfect);
        }

        private static GenomeChromosome Grid12(string geneId)
        {
            var c = new GenomeChromosome("m");
            for (int i = 0; i < 12; i++) c.Loci.Add(new LocusSlot(geneId));
            return c;
        }

        [Fact]
        public void FullSynergy_FourSidesMatched_DoublesContribution()
        {
            var c = Grid12("ok");
            var map = Map(("ok", B('A', 'A', 'A', 'A')));
            Assert.True(GenomeBasePairing.IsFullSynergy(c, 7, Resolver(map)));
            Assert.Equal(2f, GenomeBasePairing.GetContributionMultiplier(c, 7, Resolver(map)));
        }

        [Fact]
        public void FullSynergy_OneSideMismatch_StaysSingle()
        {
            var c = Grid12("ok");
            c.Loci[8] = new LocusSlot("bad"); // 右邻左边界失配
            var map = Map(("ok", B('A', 'A', 'A', 'A')), ("bad", B('C', 'A', 'A', 'A')));
            Assert.False(GenomeBasePairing.IsFullSynergy(c, 7, Resolver(map)));
            Assert.Equal(1f, GenomeBasePairing.GetContributionMultiplier(c, 7, Resolver(map)));
        }

        [Fact]
        public void FullSynergy_NeighborVoidOrEmpty_Breaks()
        {
            var map = Map(("ok", B('A', 'A', 'A', 'A')));
            var withEmpty = Grid12("ok");
            withEmpty.Loci[8] = LocusSlot.Empty();
            Assert.False(GenomeBasePairing.IsFullSynergy(withEmpty, 7, Resolver(map)));
            Assert.Equal(1f, GenomeBasePairing.GetContributionMultiplier(withEmpty, 7, Resolver(map)));

            var withVoid = Grid12("ok");
            withVoid.Loci[8] = LocusSlot.Empty();
            withVoid.VoidIndices.Add(8);
            Assert.False(GenomeBasePairing.IsFullSynergy(withVoid, 7, Resolver(map)));
            Assert.Equal(1f, GenomeBasePairing.GetContributionMultiplier(withVoid, 7, Resolver(map)));
        }

        [Fact]
        public void FullSynergy_EdgeOutOfBounds_CountsAsSatisfied()
        {
            var c = new GenomeChromosome("m");
            for (int i = 0; i < 6; i++) c.Loci.Add(new LocusSlot("ok"));
            var map = Map(("ok", B('A', 'A', 'A', 'A')));
            // 1 行 6 列：0 号位左/上/下都越界，仅右邻匹配；右邻左边界匹配
            Assert.True(GenomeBasePairing.IsFullSynergy(c, 0, Resolver(map)));
            Assert.Equal(2f, GenomeBasePairing.GetContributionMultiplier(c, 0, Resolver(map)));
        }

        [Fact]
        public void FullSynergy_AmplifierNeighbor_ForcesConnection()
        {
            var c = Grid12("ok");
            c.Loci[8] = LocusSlot.Empty();
            c.AmplifierIndices.Add(8);
            var map = Map(("ok", B('A', 'A', 'A', 'A')));
            Assert.True(GenomeBasePairing.IsFullSynergy(c, 7, Resolver(map)));
            Assert.Equal(2f, GenomeBasePairing.GetContributionMultiplier(c, 7, Resolver(map)));
        }

        [Fact]
        public void FullSynergy_SuperGene_DoesNotDouble()
        {
            var c = Grid12("ok");
            c.Loci[7] = new LocusSlot("gene_super_source");
            var map = Map(("ok", B('A', 'A', 'A', 'A')), ("gene_super_source", GeneBoundary.Wildcard()));
            Assert.True(GenomeBasePairing.IsFullSynergy(c, 7, Resolver(map)));
            Assert.Equal(1f, GenomeBasePairing.GetContributionMultiplier(c, 7, Resolver(map)));
        }

        [Fact]
        public void FullSynergy_IsPerGene_NotConfusedWithPerfectLife()
        {
            var c = Grid12("ok");
            c.Loci[11] = LocusSlot.Empty(); // 远离 7 号位，7 号仍满协同，但整条未填满
            var map = Map(("ok", B('A', 'A', 'A', 'A')));
            Assert.Equal(2f, GenomeBasePairing.GetContributionMultiplier(c, 7, Resolver(map)));
            Assert.False(GenomeBasePairing.Evaluate(new List<GenomeChromosome> { c }, Resolver(map)).IsPerfect);
        }

        [Fact]
        public void DifferentChromosomes_DoNotPairAcross()
        {
            var m = Filled("m", 1, "a", B('A', 'A', 'A', 'A'));
            var s = Filled("s", 1, "b", B('C', 'C', 'C', 'C')); // 与 a 的右/下边界不同，若跨条配对会失配
            var map = Map(("a", B('A', 'A', 'A', 'A')), ("b", B('C', 'C', 'C', 'C')));

            var p = GenomeBasePairing.Evaluate(new List<GenomeChromosome> { m, s }, Resolver(map));

            Assert.Equal(0, p.TotalPairs);
            Assert.True(p.IsPerfect); // 两条各只有 1 位且已填满，无相邻对；跨条不产生配对
        }
    }
}
#endif
