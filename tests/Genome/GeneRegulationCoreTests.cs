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
            AddKind(t, "gene_ess_fire", 0, 1);
            AddKind(t, "gene_ess_water", 0, 2);
            AddKind(t, "gene_ess_poison", 1, 1);
            return t;
        }

        private static void AddKind(Dictionary<string, GeneRegulationCore.GeneInfo> t, string kind, int group, int period)
        {
            for (int g = 1; g <= 6; g++)
            {
                t[kind + "_" + g] = new GeneRegulationCore.GeneInfo { Kind = kind, Grade = g, Group = group, Period = period };
            }
        }

        private static bool Resolve(string id, out GeneRegulationCore.GeneInfo info)
        {
            return Table.TryGetValue(id, out info);
        }

        private static GenomeChromosome Chrom(int loci, string type)
        {
            var c = new GenomeChromosome(type);
            for (int i = 0; i < loci; i++) c.Loci.Add(LocusSlot.Empty());
            return c;
        }

        private static List<GenomeChromosome> TwoChroms()
        {
            var m = Chrom(24, "m");
            m.VoidIndices.Add(23);
            m.AmplifierIndices.AddRange(new[] { 21, 22 });
            var s = Chrom(18, "s");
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
        public void ChromosomeIndexOf_MatchesGroup()
        {
            var chroms = TwoChroms();
            Assert.Equal(0, GeneRegulationCore.ChromosomeIndexOf(chroms, 0));
            Assert.Equal(1, GeneRegulationCore.ChromosomeIndexOf(chroms, 1));
        }

        [Fact]
        public void NormalizeLoci_MovesMisfiledGeneBackToCanonical()
        {
            var chroms = TwoChroms();
            chroms[0].Loci[10] = new LocusSlot("gene_ess_water_2", 2); // 水规范位点应为 1
            int moved = GeneRegulationCore.NormalizeLoci(chroms, Resolve);
            Assert.Equal(1, moved);
            Assert.Equal("gene_ess_water_2", chroms[0].Loci[1].GeneId);
            Assert.Equal(2, chroms[0].Loci[1].ExprLevel);
            Assert.True(chroms[0].Loci[10].IsEmpty);
        }

        [Fact]
        public void NormalizeLoci_SkipsWhenCanonicalOccupied()
        {
            var chroms = TwoChroms();
            chroms[0].Loci[1] = new LocusSlot("mv_unknown_1", 1); // 不可解析的占位基因，不会被挪走
            chroms[0].Loci[10] = new LocusSlot("gene_ess_water_1", 1);
            Assert.Equal(0, GeneRegulationCore.NormalizeLoci(chroms, Resolve));
            Assert.Equal("gene_ess_water_1", chroms[0].Loci[10].GeneId);
            Assert.Equal("mv_unknown_1", chroms[0].Loci[1].GeneId);
        }

        [Fact]
        public void NormalizeLoci_CascadesWhenOccupantCanMove()
        {
            var chroms = TwoChroms();
            chroms[0].Loci[1] = new LocusSlot("gene_ess_fire_1", 1);   // 规范位 0
            chroms[0].Loci[10] = new LocusSlot("gene_ess_water_1", 1); // 规范位 1
            Assert.Equal(2, GeneRegulationCore.NormalizeLoci(chroms, Resolve));
            Assert.Equal("gene_ess_fire_1", chroms[0].Loci[0].GeneId);
            Assert.Equal("gene_ess_water_1", chroms[0].Loci[1].GeneId);
            Assert.True(chroms[0].Loci[10].IsEmpty);
        }

        [Fact]
        public void TryMountAtCanonical_UsesCanonicalThenSkipsVoidAndAmplifier()
        {
            var chroms = TwoChroms();
            // 先占满本质染色体全部标准空位（0..20）
            for (int i = 0; i <= 20; i++) chroms[0].Loci[i] = new LocusSlot("gene_ess_fire_1", 1);
            // 机制染色体：前 16 个标准位, 17 虚空
            Assert.True(GeneRegulationCore.TryMountAtCanonical(chroms, Resolve, "gene_ess_poison_1", 2));
            Assert.Equal("gene_ess_poison_1", chroms[1].Loci[0].GeneId);
            // 再放 16 个水基因，必须避开 21/22 扩增位、23 虚空位与 17 虚空位
            int mounted = 0;
            for (int k = 0; k < 16; k++)
            {
                if (GeneRegulationCore.TryMountAtCanonical(chroms, Resolve, "gene_ess_fire_" + ((k % 6) + 1), 1)) mounted++;
            }
            Assert.Equal(16, mounted); // 机制染色体标准位 0..16 共 17 位, 第 0 位已被 poison 占, 剩 16
            for (int i = 0; i < 24; i++)
            {
                if (!chroms[0].Loci[i].IsEmpty)
                    Assert.True(GeneRegulationCore.IsStandardLocus(chroms[0], i));
            }
            Assert.False(GeneRegulationCore.TryMountAtCanonical(chroms, Resolve, "gene_ess_fire_1", 1));
        }

        [Fact]
        public void TryMountAtCanonical_ReturnsFalseWhenNoStandardSlot()
        {
            var chroms = TwoChroms();
            for (int i = 0; i < chroms[0].Loci.Count; i++)
            {
                if (GeneRegulationCore.IsStandardLocus(chroms[0], i)) chroms[0].Loci[i] = new LocusSlot("gene_ess_fire_1", 1);
            }
            for (int i = 0; i < chroms[1].Loci.Count; i++)
            {
                if (GeneRegulationCore.IsStandardLocus(chroms[1], i)) chroms[1].Loci[i] = new LocusSlot("gene_ess_poison_1", 1);
            }
            Assert.False(GeneRegulationCore.TryMountAtCanonical(chroms, Resolve, "gene_ess_water_1", 1));
        }

        [Fact]
        public void RaiseExpressionFloor_OnlyRaises()
        {
            var chroms = TwoChroms();
            chroms[0].Loci[0] = new LocusSlot("gene_ess_fire_1", 1);
            chroms[0].Loci[1] = new LocusSlot("gene_ess_water_1", 5);
            int changed = GeneRegulationCore.RaiseExpressionFloor(chroms, 3);
            Assert.Equal(1, changed);
            Assert.Equal(3, chroms[0].Loci[0].ExprLevel);
            Assert.Equal(5, chroms[0].Loci[1].ExprLevel);
            Assert.Equal(0, GeneRegulationCore.RaiseExpressionFloor(chroms, 3));
        }

        [Fact]
        public void TryRegulateNext_CoreKindAndLowestExpressionFirst()
        {
            var chroms = TwoChroms();
            chroms[0].Loci[0] = new LocusSlot("gene_ess_fire_1", 2);   // 本命
            chroms[0].Loci[1] = new LocusSlot("gene_ess_water_1", 1); // 非本命，表达更低
            GeneRegulationCore.RegulationChange ch;
            Assert.True(GeneRegulationCore.TryRegulateNext(chroms, Resolve, "gene_ess_fire", out ch));
            Assert.False(ch.GradeUp);
            Assert.Equal("gene_ess_fire_1", ch.OldGeneId);
            Assert.Equal(2, ch.OldExpr);
            Assert.Equal(3, ch.NewExpr);
            Assert.Equal(3, chroms[0].Loci[0].ExprLevel);
            Assert.Equal(0, ch.ChromIndex);
            Assert.Equal(0, ch.LocusIndex);
        }

        [Fact]
        public void TryRegulateNext_WithoutCore_PicksLowestExpressionThenLocusOrder()
        {
            var chroms = TwoChroms();
            chroms[0].Loci[4] = new LocusSlot("gene_ess_fire_1", 2);
            chroms[0].Loci[2] = new LocusSlot("gene_ess_water_1", 2);
            chroms[0].Loci[6] = new LocusSlot("gene_ess_fire_2", 1);
            GeneRegulationCore.RegulationChange ch;
            Assert.True(GeneRegulationCore.TryRegulateNext(chroms, Resolve, null, out ch));
            Assert.Equal("gene_ess_fire_2", ch.OldGeneId);
            Assert.Equal(2, ch.NewExpr);
        }

        [Fact]
        public void TryRegulateNext_GradeUpWhenExpressionMaxed()
        {
            var chroms = TwoChroms();
            chroms[0].Loci[0] = new LocusSlot("gene_ess_fire_2", 5);
            GeneRegulationCore.RegulationChange ch;
            Assert.True(GeneRegulationCore.TryRegulateNext(chroms, Resolve, "gene_ess_fire", out ch));
            Assert.True(ch.GradeUp);
            Assert.Equal("gene_ess_fire_2", ch.OldGeneId);
            Assert.Equal("gene_ess_fire_3", ch.NewGeneId);
            Assert.Equal(5, ch.NewExpr);
            Assert.Equal("gene_ess_fire_3", chroms[0].Loci[0].GeneId);
            Assert.Equal(5, chroms[0].Loci[0].ExprLevel);
        }

        [Fact]
        public void TryRegulateNext_ReturnsFalseWhenEverythingMaxed()
        {
            var chroms = TwoChroms();
            chroms[0].Loci[0] = new LocusSlot("gene_ess_fire_6", 5);
            GeneRegulationCore.RegulationChange ch;
            Assert.False(GeneRegulationCore.TryRegulateNext(chroms, Resolve, "gene_ess_fire", out ch));
        }

        [Fact]
        public void TryUpgradeKindGrade_UpgradesHeldKindOnly()
        {
            var chroms = TwoChroms();
            chroms[0].Loci[0] = new LocusSlot("gene_ess_fire_1", 3);
            chroms[0].Loci[1] = new LocusSlot("gene_ess_water_4", 3);
            GeneRegulationCore.RegulationChange ch;
            Assert.True(GeneRegulationCore.TryUpgradeKindGrade(chroms, Resolve, "gene_ess_fire", out ch));
            Assert.True(ch.GradeUp);
            Assert.Equal("gene_ess_fire_2", chroms[0].Loci[0].GeneId);
            Assert.Equal(3, chroms[0].Loci[0].ExprLevel);
            Assert.False(GeneRegulationCore.TryUpgradeKindGrade(chroms, Resolve, "gene_ess_poison", out ch));
        }

        [Fact]
        public void CountPendingSteps_MatchesStepsUntilMax()
        {
            var chroms = TwoChroms();
            chroms[0].Loci[0] = new LocusSlot("gene_ess_fire_1", 3); // 2 表达格 + 5 等阶格 = 7
            chroms[0].Loci[1] = new LocusSlot("gene_ess_water_6", 5); // 0
            Assert.Equal(7, GeneRegulationCore.CountPendingSteps(chroms, Resolve));
        }

        [Fact]
        public void RegulatedGenome_SurvivesCodecRoundTrip()
        {
            var chroms = TwoChroms();
            chroms[0].Loci[0] = new LocusSlot("gene_ess_fire_1", 5);
            GeneRegulationCore.RegulationChange ch;
            Assert.True(GeneRegulationCore.TryRegulateNext(chroms, Resolve, "gene_ess_fire", out ch));
            Assert.True(ch.GradeUp);
            string encoded = GenomeCodec.EncodeNucleus(chroms);
            var decoded = GenomeCodec.DecodeNucleus(encoded);
            Assert.Equal("gene_ess_fire_2", decoded[0].Loci[0].GeneId);
            Assert.Equal(5, decoded[0].Loci[0].ExprLevel);
            Assert.True(decoded[0].IsVoid(23));
            Assert.True(decoded[0].IsAmplifier(21));
        }
    }
}
#endif