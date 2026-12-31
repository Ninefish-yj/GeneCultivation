#if UNIT_TESTS
using System.Collections.Generic;
using Code.Realm.Genome;
using Xunit;

namespace GeneCultivation.Tests.Genome
{
    public class GeneRegulationCoreTests
    {
        private static readonly Dictionary<string, GeneRegulationCore.GeneInfo> Table = BuildTable();

        private static Dictionary<string, GeneRegulationCore.GeneInfo> BuildTable()
        {
            var t = new Dictionary<string, GeneRegulationCore.GeneInfo>();
            AddKind(t, "gene_ess_fire");
            AddKind(t, "gene_ess_water");
            AddKind(t, "gene_ess_poison");
            return t;
        }

        private static void AddKind(Dictionary<string, GeneRegulationCore.GeneInfo> t, string kind)
        {
            for (int g = 1; g <= 6; g++)
                t[kind + "_" + g] = new GeneRegulationCore.GeneInfo { Kind = kind, Grade = g };
        }

        private static bool Resolve(string id, out GeneRegulationCore.GeneInfo info)
        {
            return Table.TryGetValue(id, out info);
        }

        private static GenomeChromosome Chrom(int loci)
        {
            var c = new GenomeChromosome("chromosome_medium");
            for (int i = 0; i < loci; i++) c.Loci.Add(LocusSlot.Empty());
            return c;
        }

        private static GenomeChromosome FlatChrom(int standardLoci)
        {
            return Chrom(standardLoci);
        }

        private static List<GenomeChromosome> TwoChroms()
        {
            var m = Chrom(24);
            m.VoidIndices.Add(23);
            m.AmplifierIndices.AddRange(new[] { 21, 22 });
            var s = Chrom(18);
            s.VoidIndices.Add(17);
            return new List<GenomeChromosome> { m, s };
        }

        [Fact]
        public void ParseAndWithGrade_RoundTrip()
        {
            string kind;
            int grade;
            Assert.True(GeneRegulationCore.TryParseGrade("gene_ess_fire_3", out kind, out grade));
            Assert.Equal("gene_ess_fire", kind);
            Assert.Equal(3, grade);
            Assert.Equal("gene_ess_fire_4", GeneRegulationCore.WithGrade(kind, grade + 1));
            Assert.False(GeneRegulationCore.TryParseGrade("gene_ess_fire_7", out kind, out grade));
            Assert.False(GeneRegulationCore.TryParseGrade("mv_fire_1", out kind, out grade));
            Assert.False(GeneRegulationCore.TryParseGrade(null, out kind, out grade));
        }

        [Fact]
        public void TryMountFirstFree_AnyGeneOnAnyChromosome()
        {
            var chroms = TwoChroms();
            for (int i = 0; i <= 20; i++) chroms[0].Loci[i] = new LocusSlot("gene_ess_fire_1");
            Assert.True(GeneRegulationCore.TryMountFirstFree(chroms, "gene_ess_poison_1"));
            Assert.Equal("gene_ess_poison_1", chroms[1].Loci[0].GeneId);
            chroms[0].Loci[10] = LocusSlot.Empty();
            Assert.True(GeneRegulationCore.TryMountFirstFree(chroms, "gene_ess_water_6"));
            Assert.Equal("gene_ess_water_6", chroms[0].Loci[10].GeneId);
        }

        [Fact]
        public void TryMountFirstFree_SkipsVoidAndAmplifier()
        {
            var chroms = TwoChroms();
            for (int i = 0; i <= 20; i++) chroms[0].Loci[i] = new LocusSlot("gene_ess_fire_1");
            Assert.True(GeneRegulationCore.TryMountFirstFree(chroms, "gene_ess_poison_1"));
            int mounted = 0;
            for (int k = 0; k < 16; k++)
                if (GeneRegulationCore.TryMountFirstFree(chroms, "gene_ess_fire_" + ((k % 6) + 1))) mounted++;
            Assert.Equal(16, mounted);
            for (int i = 0; i < 24; i++)
                if (!chroms[0].Loci[i].IsEmpty)
                    Assert.True(GeneRegulationCore.IsStandardLocus(chroms[0], i));
            Assert.False(GeneRegulationCore.TryMountFirstFree(chroms, "gene_ess_fire_1"));
        }

        [Fact]
        public void TryMountFirstFree_ReturnsFalseWhenNoStandardSlot()
        {
            var chroms = TwoChroms();
            for (int i = 0; i < chroms[0].Loci.Count; i++)
                if (GeneRegulationCore.IsStandardLocus(chroms[0], i)) chroms[0].Loci[i] = new LocusSlot("gene_ess_fire_1");
            for (int i = 0; i < chroms[1].Loci.Count; i++)
                if (GeneRegulationCore.IsStandardLocus(chroms[1], i)) chroms[1].Loci[i] = new LocusSlot("gene_ess_poison_1");
            Assert.False(GeneRegulationCore.TryMountFirstFree(chroms, "gene_ess_water_1"));
        }

        [Fact]
        public void TryRegulateNext_LowestGradeFirst_CoreTieBreak()
        {
            var chroms = TwoChroms();
            chroms[0].Loci[0] = new LocusSlot("gene_ess_fire_1");
            chroms[0].Loci[1] = new LocusSlot("gene_ess_water_2");
            GeneRegulationCore.RegulationChange ch;
            Assert.True(GeneRegulationCore.TryRegulateNext(chroms, Resolve, "gene_ess_fire", out ch));
            Assert.True(ch.GradeUp);
            Assert.Equal("gene_ess_fire_1", ch.OldGeneId);
            Assert.Equal("gene_ess_fire_2", ch.NewGeneId);
            Assert.Equal("gene_ess_fire_2", chroms[0].Loci[0].GeneId);
            Assert.Equal(0, ch.ChromIndex);
            Assert.Equal(0, ch.LocusIndex);
        }

        [Fact]
        public void TryRegulateNext_WithoutCore_PicksLowestGradeThenOrder()
        {
            var chroms = TwoChroms();
            chroms[0].Loci[4] = new LocusSlot("gene_ess_fire_2");
            chroms[0].Loci[2] = new LocusSlot("gene_ess_water_1");
            chroms[0].Loci[6] = new LocusSlot("gene_ess_fire_1");
            GeneRegulationCore.RegulationChange ch;
            Assert.True(GeneRegulationCore.TryRegulateNext(chroms, Resolve, null, out ch));
            Assert.Equal("gene_ess_water_1", ch.OldGeneId);
            Assert.Equal("gene_ess_water_2", ch.NewGeneId);
        }

        [Fact]
        public void TryRegulateNext_ReturnsFalseWhenEverythingMaxed()
        {
            var chroms = TwoChroms();
            chroms[0].Loci[0] = new LocusSlot("gene_ess_fire_6");
            GeneRegulationCore.RegulationChange ch;
            Assert.False(GeneRegulationCore.TryRegulateNext(chroms, Resolve, "gene_ess_fire", out ch));
        }

        [Fact]
        public void TryUpgradeKindGrade_UpgradesHeldKindOnly()
        {
            var chroms = TwoChroms();
            chroms[0].Loci[0] = new LocusSlot("gene_ess_fire_1");
            chroms[0].Loci[1] = new LocusSlot("gene_ess_water_4");
            GeneRegulationCore.RegulationChange ch;
            Assert.True(GeneRegulationCore.TryUpgradeKindGrade(chroms, Resolve, "gene_ess_fire", out ch));
            Assert.True(ch.GradeUp);
            Assert.Equal("gene_ess_fire_2", chroms[0].Loci[0].GeneId);
            Assert.Equal("gene_ess_water_4", chroms[0].Loci[1].GeneId);
            Assert.False(GeneRegulationCore.TryUpgradeKindGrade(chroms, Resolve, "gene_ess_poison", out ch));
        }

        [Fact]
        public void CountPendingSteps_MatchesGradesUntilSix()
        {
            var chroms = TwoChroms();
            chroms[0].Loci[0] = new LocusSlot("gene_ess_fire_1");
            chroms[0].Loci[1] = new LocusSlot("gene_ess_water_6");
            Assert.Equal(5, GeneRegulationCore.CountPendingSteps(chroms, Resolve));
        }

        [Theory]
        [InlineData(12)]
        [InlineData(24)]
        [InlineData(30)]
        public void DynamicTargets_FiveToTwelve_CoverAllOrdinaryLoci(int ordinaryLoci)
        {
            var chroms = new List<GenomeChromosome> { FlatChrom(ordinaryLoci) };
            for (int i = 0; i < ordinaryLoci; i++)
                chroms[0].Loci[i] = new LocusSlot(i % 2 == 0 ? "gene_ess_fire_1" : "gene_ess_water_1");

            Assert.Equal(ordinaryLoci, GeneRegulationCore.CountOrdinaryLoci(chroms));
            Assert.Equal((ordinaryLoci + 7) / 8, GeneRegulationCore.StepsPerGain(chroms));
            Assert.Equal(0, GeneRegulationCore.CumulativeTargetSteps(chroms, 4));
            Assert.Equal(ordinaryLoci, GeneRegulationCore.CumulativeTargetSteps(chroms, 12));

            int previous = 0;
            int done = 0;
            for (int tier = 5; tier <= 12; tier++)
            {
                int target = GeneRegulationCore.CumulativeTargetSteps(chroms, tier);
                Assert.True(target >= previous);
                previous = target;
                done += GeneRegulationCore.RunStepsToCumulative(chroms, Resolve, "gene_ess_fire", target, done);
            }

            Assert.Equal(ordinaryLoci, done);
            for (int i = 0; i < ordinaryLoci; i++)
            {
                string kind;
                int grade;
                Assert.True(GeneRegulationCore.TryParseGrade(chroms[0].Loci[i].GeneId, out kind, out grade));
                Assert.True(grade >= 2, "位点 " + i + " 未被调控覆盖");
            }
        }

        [Fact]
        public void AnnualGainSpeed_ScalesWithGenomeSize_AndCoversByTrueGod()
        {
            var small = new List<GenomeChromosome> { FlatChrom(12) };
            var big = new List<GenomeChromosome> { FlatChrom(30) };
            for (int i = 0; i < 30; i++) big[0].Loci[i] = new LocusSlot("gene_ess_fire_1");
            Assert.Equal(2, GeneRegulationCore.StepsPerGain(small));
            Assert.Equal(4, GeneRegulationCore.StepsPerGain(big));
            Assert.True(GeneRegulationCore.CumulativeTargetSteps(big, 12) == 30);
            Assert.Equal(30, GeneRegulationCore.RunStepsToCumulative(big, Resolve, null, 30, 0));
        }

        [Fact]
        public void FillEmptyOrdinaryLoci_OnlyFillsEmpty_DoesNotTouchExisting()
        {
            var chroms = TwoChroms();
            chroms[0].Loci[0] = new LocusSlot("gene_ess_fire_3");
            chroms[0].Loci[5] = new LocusSlot("gene_ess_water_2");
            chroms[0].Loci[1] = new LocusSlot("gene_super_source"); // 已占用，候选不得重复
            var candidates = new List<string> { "gene_super_source", "gene_a", "gene_b", "gene_c" };

            int filled = GeneRegulationCore.FillEmptyOrdinaryLoci(chroms, candidates);

            // 普通位点 = 24-3 + 18-1 = 38；已占 3，空 35；候选仅 3 个未重复，填 3 个。
            Assert.Equal(3, filled);
            Assert.Equal("gene_ess_fire_3", chroms[0].Loci[0].GeneId);
            Assert.Equal("gene_ess_water_2", chroms[0].Loci[5].GeneId);
            Assert.True(chroms[0].Loci[23].IsEmpty);
            Assert.True(chroms[0].Loci[21].IsEmpty);
            Assert.True(chroms[1].Loci[17].IsEmpty);
            Assert.False(chroms[0].Loci[2].IsEmpty);
            Assert.False(chroms[0].Loci[3].IsEmpty);
            Assert.False(chroms[0].Loci[4].IsEmpty);
            Assert.True(chroms[1].Loci[0].IsEmpty);
        }

        [Fact]
        public void TrueGod_AfterRegulationAndFillEmpty_CanReachPerfectLife()
        {
            var chroms = new List<GenomeChromosome> { FlatChrom(12) };
            for (int i = 0; i < 12; i++)
                chroms[0].Loci[i] = new LocusSlot(i % 2 == 0 ? "gene_ess_fire_1" : "gene_ess_water_1");

            int done = GeneRegulationCore.RunStepsToCumulative(chroms, Resolve, "gene_ess_fire", 12, 0);
            Assert.Equal(12, done);

            // 留出几个空普通位，真神收尾用万能序列补空位
            chroms[0].Loci[2] = LocusSlot.Empty();
            chroms[0].Loci[7] = LocusSlot.Empty();
            int filled = GeneRegulationCore.FillEmptyOrdinaryLoci(chroms, new List<string> { "gene_super_source_1", "gene_super_source_2" });
            Assert.Equal(2, filled);

            var progress = GenomeBasePairing.Evaluate(chroms, id =>
                new GeneBoundary { Left = 'A', Right = 'A', Up = 'A', Down = 'A', AlwaysMatch = id.StartsWith("gene_super_source") });
            Assert.True(progress.IsPerfect, progress.MatchedPairs + "/" + progress.TotalPairs + " required=" + progress.RequiredLoci + " filled=" + progress.FilledLoci);
        }

        [Fact]
        public void TrueGodSource_Guards_FinalizeFillsAndTriesGrant_WarnsIfNotPerfect()
        {
            string sys = System.IO.File.ReadAllText(System.IO.Path.Combine(RepoRoot(), "Code", "Realm", "Genome", "GeneRegulationSystem.cs"));
            Assert.Contains("FillEmptyOrdinaryLoci", sys);
            Assert.Contains("PerfectLifeGrant.Evaluate", sys);
            Assert.Contains("PerfectLifeGrant.TryGrant", sys);
            Assert.Contains("DSDebug.Warning", sys);
            Assert.Contains("FinalizeTrueGod", sys);
            Assert.Contains("CumulativeTargetSteps", sys);
            Assert.Contains("StepsPerGain", sys);
            Assert.DoesNotContain("SetExpressionLevel", sys);
        }

        private static string RepoRoot()
        {
            var dir = new System.IO.DirectoryInfo(System.AppContext.BaseDirectory);
            while (dir != null)
            {
                if (System.IO.File.Exists(System.IO.Path.Combine(dir.FullName, "GeneCultivation.csproj"))) return dir.FullName;
                dir = dir.Parent;
            }
            return System.Environment.CurrentDirectory;
        }

        [Fact]
        public void RegulatedGenome_SurvivesCodecRoundTrip()
        {
            var chroms = TwoChroms();
            chroms[0].Loci[0] = new LocusSlot("gene_ess_fire_1");
            GeneRegulationCore.RegulationChange ch;
            Assert.True(GeneRegulationCore.TryRegulateNext(chroms, Resolve, "gene_ess_fire", out ch));
            Assert.True(ch.GradeUp);
            string encoded = GenomeCodec.EncodeNucleus(chroms);
            var decoded = GenomeCodec.DecodeNucleus(encoded);
            Assert.Equal("gene_ess_fire_2", decoded[0].Loci[0].GeneId);
            Assert.True(decoded[0].IsVoid(23));
            Assert.True(decoded[0].IsAmplifier(21));
        }
    }
}
#endif
