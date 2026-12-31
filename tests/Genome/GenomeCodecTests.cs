#if UNIT_TESTS
using System.Collections.Generic;
using Code.Realm.Genome;
using Xunit;

namespace GeneCultivation.Tests.Genome
{
    public class GenomeCodecTests
    {
        private static GenomeChromosome Chromosome(string type, params LocusSlot[] loci)
        {
            var c = new GenomeChromosome(type);
            c.Loci.AddRange(loci);
            return c;
        }

        [Fact]
        public void EncodeNucleus_NullOrEmpty_ReturnsEmpty()
        {
            Assert.Equal("", GenomeCodec.EncodeNucleus(null));
            Assert.Equal("", GenomeCodec.EncodeNucleus(new List<GenomeChromosome>()));
        }

        [Fact]
        public void Encode_UsesExpectedFormat()
        {
            var c = Chromosome("m", new LocusSlot("gene_a"), LocusSlot.Empty());
            c.AmplifierIndices.AddRange(new[] { 1, 2 });
            c.VoidIndices.Add(4);

            var encoded = GenomeCodec.EncodeNucleus(new List<GenomeChromosome> { c });

            Assert.Equal("chromosome_medium@gene_a,empty@1;2@4", encoded);
        }

        [Fact]
        public void EncodeDecode_RoundTrip_PreservesData()
        {
            var c = Chromosome("s", new LocusSlot("gene_x"), LocusSlot.Empty());
            c.AmplifierIndices.Add(0);
            c.VoidIndices.Add(17);

            var decoded = GenomeCodec.DecodeNucleus(GenomeCodec.EncodeNucleus(new List<GenomeChromosome> { c }));

            Assert.Single(decoded);
            Assert.Equal(GenomeDef.VanillaSmall, decoded[0].VanillaTypeId);
            Assert.Equal(2, decoded[0].Loci.Count);
            Assert.Equal("gene_x", decoded[0].Loci[0].GeneId);
            Assert.True(decoded[0].Loci[1].IsEmpty);
            Assert.Equal(new List<int> { 0 }, decoded[0].AmplifierIndices);
            Assert.Equal(new List<int> { 17 }, decoded[0].VoidIndices);
        }

        [Fact]
        public void Decode_MalformedBlocks_AreDropped()
        {
            var decoded = GenomeCodec.DecodeNucleus("x@a|novalid|m@bad|m@gene:abc|s@gene_a:1");

            // 未知载体 x@a 与无字段块丢弃；旧 geneId:数字 后缀兼容保留基因，不丢数据。
            Assert.Equal(3, decoded.Count);
            Assert.Equal("bad", decoded[0].Loci[0].GeneId);
            Assert.Equal("gene", decoded[1].Loci[0].GeneId);
            Assert.Equal(GenomeDef.VanillaSmall, decoded[2].VanillaTypeId);
            Assert.Equal("gene_a", decoded[2].Loci[0].GeneId);
        }

        [Fact]
        public void Decode_ManyChromosomes_ArbitraryTypes_RoundTripsAll()
        {
            var list = new List<GenomeChromosome>();
            string[] types = { "chromosome_tiny", "chromosome_small", "chromosome_medium", "chromosome_big" };
            for (int i = 0; i < 12; i++) list.Add(Chromosome(types[i % types.Length], new LocusSlot("g" + i)));

            var decoded = GenomeCodec.DecodeNucleus(GenomeCodec.EncodeNucleus(list));

            Assert.Equal(12, decoded.Count);
            for (int i = 0; i < 12; i++)
            {
                Assert.Equal(types[i % types.Length], decoded[i].VanillaTypeId);
                Assert.Equal("g" + i, decoded[i].Loci[0].GeneId);
            }
        }

        [Fact]
        public void Decode_OutOfRangeIndices_AreFiltered()
        {
            var decoded = GenomeCodec.DecodeNucleus("m@empty@-1;64;2@999");

            Assert.Single(decoded);
            Assert.Equal(new List<int> { 2 }, decoded[0].AmplifierIndices);
            Assert.Empty(decoded[0].VoidIndices);
        }

        [Fact]
        public void Meta_RoundTrip_PreservesValues()
        {
            var encoded = GenomeCodec.EncodeMeta(new GenomeCodec.GenomeMeta
            {
                UnlockedCount = 3,
                FillProgress = 0.5f,
                Seed = 42
            });

            Assert.Equal("3;0.5;42", encoded);

            var meta = GenomeCodec.DecodeMeta(encoded);
            Assert.Equal(3, meta.UnlockedCount);
            Assert.Equal(0.5f, meta.FillProgress);
            Assert.Equal(42, meta.Seed);
        }

        [Fact]
        public void Meta_ClampsAndFallsBack()
        {
            var high = GenomeCodec.DecodeMeta("99;2;7");
            Assert.Equal(99, high.UnlockedCount);
            Assert.Equal(1f, high.FillProgress);

            var low = GenomeCodec.DecodeMeta("0;-1;x");
            Assert.Equal(1, low.UnlockedCount);
            Assert.Equal(0f, low.FillProgress);
            Assert.Equal(0, low.Seed);

            Assert.Equal(1, GenomeCodec.DecodeMeta(null).UnlockedCount);
        }

        [Fact]
        public void LocusSlot_KeepsOnlyGeneId()
        {
            Assert.Equal("g", new LocusSlot("g").GeneId);
            Assert.Equal("", new LocusSlot(null).GeneId);
            Assert.True(new LocusSlot("").IsEmpty);
        }

        [Fact]
        public void Decode_LegacyGeneExpressionSuffix_KeepsGene_NoDataLoss()
        {
            var decoded = GenomeCodec.DecodeNucleus("m@gene_ess_fire_2:4,empty");
            Assert.Single(decoded);
            Assert.Equal("gene_ess_fire_2", decoded[0].Loci[0].GeneId);
            Assert.True(decoded[0].Loci[1].IsEmpty);
        }

        [Fact]
        public void GenomeChromosome_InvalidType_FallsBackToMedium()
        {
            var c = new GenomeChromosome("x");

            Assert.Equal(GenomeDef.VanillaMedium, c.VanillaTypeId);
            Assert.Equal("chromosome_medium", c.VanillaTypeId);
        }

        [Fact]
        public void SetLocusGene_EmptyClearsSlot_AndIgnoresOutOfRange()
        {
            var c = Chromosome("m", new LocusSlot("g"));

            c.SetLocusGene(0, "");
            Assert.True(c.Loci[0].IsEmpty);

            c.SetLocusGene(99, "x");
            Assert.Single(c.Loci);
        }
    }
}
#endif
