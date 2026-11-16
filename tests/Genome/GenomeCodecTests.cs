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
            var c = Chromosome("m", new LocusSlot("gene_a", 3), LocusSlot.Empty());
            c.AmplifierIndices.AddRange(new[] { 1, 2 });
            c.VoidIndices.Add(4);

            var encoded = GenomeCodec.EncodeNucleus(new List<GenomeChromosome> { c });

            Assert.Equal("m@gene_a:3,empty@1;2@4", encoded);
        }

        [Fact]
        public void EncodeDecode_RoundTrip_PreservesData()
        {
            var c = Chromosome("s", new LocusSlot("gene_x", 5), LocusSlot.Empty());
            c.AmplifierIndices.Add(0);
            c.VoidIndices.Add(17);

            var decoded = GenomeCodec.DecodeNucleus(GenomeCodec.EncodeNucleus(new List<GenomeChromosome> { c }));

            Assert.Single(decoded);
            Assert.Equal("s", decoded[0].TypeCode);
            Assert.Equal(2, decoded[0].Loci.Count);
            Assert.Equal("gene_x", decoded[0].Loci[0].GeneId);
            Assert.Equal(5, decoded[0].Loci[0].ExprLevel);
            Assert.True(decoded[0].Loci[1].IsEmpty);
            Assert.Equal(new List<int> { 0 }, decoded[0].AmplifierIndices);
            Assert.Equal(new List<int> { 17 }, decoded[0].VoidIndices);
        }

        [Fact]
        public void Decode_MalformedBlocks_AreDropped()
        {
            var decoded = GenomeCodec.DecodeNucleus("x@a|m@bad|m@gene:abc|s@gene_a:1");

            Assert.Single(decoded);
            Assert.Equal("s", decoded[0].TypeCode);
            Assert.Equal("gene_a", decoded[0].Loci[0].GeneId);
        }

        [Fact]
        public void Decode_TooManyChromosomes_Truncates()
        {
            var list = new List<GenomeChromosome>();
            for (int i = 0; i < 10; i++) list.Add(Chromosome("m", new LocusSlot("g" + i, 1)));

            var decoded = GenomeCodec.DecodeNucleus(GenomeCodec.EncodeNucleus(list));

            Assert.Equal(GenomeDef.MaxChromosomeCount, decoded.Count);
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
            Assert.Equal(GenomeDef.MaxChromosomeCount, high.UnlockedCount);
            Assert.Equal(1f, high.FillProgress);

            var low = GenomeCodec.DecodeMeta("0;-1;x");
            Assert.Equal(1, low.UnlockedCount);
            Assert.Equal(0f, low.FillProgress);
            Assert.Equal(0, low.Seed);

            Assert.Equal(1, GenomeCodec.DecodeMeta(null).UnlockedCount);
        }

        [Fact]
        public void LocusSlot_ClampsExpressionLevel()
        {
            Assert.Equal(GenomeDef.MaxExpressionLevel, new LocusSlot("g", 99).ExprLevel);
            Assert.Equal(GenomeDef.MinExpressionLevel, new LocusSlot("g", -1).ExprLevel);
            Assert.Equal("", new LocusSlot(null, 2).GeneId);
        }

        [Fact]
        public void GenomeChromosome_InvalidType_FallsBackToMedium()
        {
            var c = new GenomeChromosome("x");

            Assert.Equal("m", c.TypeCode);
            Assert.Equal("chromosome_medium", c.VanillaType);
        }

        [Fact]
        public void SetLocusGene_EmptyClearsLevel_AndIgnoresOutOfRange()
        {
            var c = Chromosome("m", new LocusSlot("g", 4));

            c.SetLocusGene(0, "");
            Assert.True(c.Loci[0].IsEmpty);
            Assert.Equal(0, c.Loci[0].ExprLevel);

            c.SetLocusGene(99, "x");
            Assert.Single(c.Loci);
        }
    }
}
#endif
