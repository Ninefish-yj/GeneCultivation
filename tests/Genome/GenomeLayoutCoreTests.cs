#if UNIT_TESTS
using System.Collections.Generic;
using System.IO;
using System.Text;
using Code.Realm.Genome;
using Xunit;

namespace GeneCultivation.Tests.Genome
{
    public class GenomeLayoutCoreTests
    {
        private static int Expected(string vanillaTypeId)
        {
            if (vanillaTypeId == GenomeDef.VanillaMedium) return 24;
            if (vanillaTypeId == GenomeDef.VanillaSmall) return 18;
            return 0;
        }

        [Fact]
        public void FromVanillaShape_CapturesRandomVoidAndAmplifier_AndCodecPersists()
        {
            var chrom = GenomeLayoutCore.FromVanillaShape(GenomeDef.VanillaMedium, 24,
                new[] { 3, 18, 99, 3 }, new[] { 1, 18, 22 });

            Assert.Equal(GenomeDef.VanillaMedium, chrom.VanillaTypeId);
            Assert.Equal(24, chrom.Loci.Count);
            Assert.Equal(new List<int> { 3, 18 }, chrom.VoidIndices);
            Assert.Equal(new List<int> { 1, 22 }, chrom.AmplifierIndices);
            Assert.All(chrom.Loci, s => Assert.True(s.IsEmpty));

            string encoded = GenomeCodec.EncodeNucleus(new List<GenomeChromosome> { chrom });
            var decoded = GenomeCodec.DecodeNucleus(encoded);
            Assert.Equal(GenomeDef.VanillaMedium, decoded[0].VanillaTypeId);
            Assert.Equal(new List<int> { 3, 18 }, decoded[0].VoidIndices);
            Assert.Equal(new List<int> { 1, 22 }, decoded[0].AmplifierIndices);
        }

        [Fact]
        public void ShuffledVanillaIndices_AreStableAcrossSaveLoadAndSync()
        {
            int[] voids = { 18, 3, 5 };
            int[] amps = { 22, 1, 11 };
            var chrom = GenomeLayoutCore.FromVanillaShape(GenomeDef.VanillaMedium, 24, voids, amps);
            var list = new List<GenomeChromosome> { chrom };
            chrom.Loci[8] = new LocusSlot("kept");
            Assert.Equal(new[] { 3, 5, 18 }, chrom.VoidIndices);
            Assert.Equal(new[] { 1, 11, 22 }, chrom.AmplifierIndices);
            Assert.Equal(18, voids[0]);
            Assert.Equal(22, amps[0]);
            Assert.False(GenomeLayoutCore.Normalize(list, Expected).Changed);
            var decoded = GenomeCodec.DecodeNucleus(GenomeCodec.EncodeNucleus(list));
            Assert.False(GenomeLayoutCore.Normalize(decoded, Expected).Changed);
            var otherOrder = GenomeLayoutCore.FromVanillaShape(GenomeDef.VanillaMedium, 24,
                new[] { 5, 18, 3 }, new[] { 11, 1, 22 });
            Assert.False(GenomeLayoutCore.SyncShapes(decoded, new[] { otherOrder }).Changed);
            Assert.Equal("kept", decoded[0].Loci[8].GeneId);
        }

        [Theory]
        [InlineData("a:24:18;3:22;1|b:18::", true)]
        [InlineData("a:24:18;3:22;2|b:18::", false)]
        [InlineData("a:24:22;1:18;3|b:18::", false)]
        [InlineData("a:24:18;3:22;1", false)]
        [InlineData("b:18::|a:24:18;3:22;1", false)]
        [InlineData("a:18:18;3:22;1|b:18::", false)]
        public void LegacySignature_IgnoresOnlyIndexOrder(string old, bool same)
        {
            var meta = GenomeCodec.GenomeMeta.Default();
            meta.ShapeSig = old;
            string saved = GenomeCodec.DecodeMeta(GenomeCodec.EncodeMeta(meta)).ShapeSig;
            Assert.Equal(same, GenomeLayoutCore.MatchesLegacyShape(saved, "a:24:3;18:1;22|b:18::"));
        }

        [Fact]
        public void InvalidSavedIndices_AreStillRepairedOnce()
        {
            var chrom = GenomeLayoutCore.FromVanillaShape(GenomeDef.VanillaSmall, 18, null, null);
            chrom.VoidIndices.AddRange(new[] { 17, -1, 0, 0, 18 });
            chrom.AmplifierIndices.AddRange(new[] { 4, 0, 4, 1 });
            var list = new List<GenomeChromosome> { chrom };
            Assert.True(GenomeLayoutCore.Normalize(list, Expected).Changed);
            Assert.Equal(new[] { 0, 17 }, chrom.VoidIndices);
            Assert.Equal(new[] { 1, 4 }, chrom.AmplifierIndices);
            Assert.False(GenomeLayoutCore.Normalize(list, Expected).Changed);
        }

        [Fact]
        public void CanPlaceAt_RejectsVoidAndAmplifier_AllowsStandard()
        {
            var chrom = GenomeLayoutCore.FromVanillaShape(GenomeDef.VanillaSmall, 18, new[] { 4 }, new[] { 9 });

            Assert.False(GenomeLayoutCore.CanPlaceAt(chrom, 4));
            Assert.False(GenomeLayoutCore.CanPlaceAt(chrom, 9));
            Assert.True(GenomeLayoutCore.CanPlaceAt(chrom, 0));
            Assert.False(GenomeLayoutCore.CanPlaceAt(chrom, 18));
            Assert.False(GenomeLayoutCore.CanPlaceAt(chrom, -1));
        }

        [Fact]
        public void Normalize_ResizesToAssetLoci_AndRescuesOverflowGene()
        {
            var chrom = GenomeLayoutCore.FromVanillaShape(GenomeDef.VanillaSmall, 20, null, null);
            chrom.Loci[18] = new LocusSlot("overflow_gene");
            chrom.Loci[19] = new LocusSlot("overflow_gene2");

            var report = GenomeLayoutCore.Normalize(new List<GenomeChromosome> { chrom }, Expected);

            Assert.True(report.Changed);
            Assert.Equal(1, report.LengthAdjusted);
            Assert.Equal(18, chrom.Loci.Count);
            Assert.Equal(2, report.RescuedGenes);
            Assert.Contains(chrom.Loci, s => s.GeneId == "overflow_gene");
            Assert.Contains(chrom.Loci, s => s.GeneId == "overflow_gene2");
        }

        [Fact]
        public void Normalize_OldArchive_GeneInsideVoidOrAmplifier_IsMigratedToLegalSlot_NotLost()
        {
            var old = GenomeLayoutCore.FromVanillaShape(GenomeDef.VanillaMedium, 24, new[] { 5 }, new[] { 9 });
            old.Loci[5] = new LocusSlot("void_gene");
            old.Loci[9] = new LocusSlot("amp_gene");
            old.Loci[0] = new LocusSlot("kept");

            var report = GenomeLayoutCore.Normalize(new List<GenomeChromosome> { old }, Expected);

            Assert.True(report.Changed);
            Assert.Equal(2, report.RescuedGenes);
            Assert.Equal(0, report.ClearedGenes);
            Assert.True(old.Loci[5].IsEmpty);
            Assert.True(old.Loci[9].IsEmpty);
            Assert.Equal("kept", old.Loci[0].GeneId);
            var rescued = new List<string>();
            for (int i = 0; i < old.Loci.Count; i++)
            {
                if (old.Loci[i].IsEmpty) continue;
                Assert.False(old.IsVoid(i));
                Assert.False(old.IsAmplifier(i));
                rescued.Add(old.Loci[i].GeneId);
            }
            Assert.Contains("void_gene", rescued);
            Assert.Contains("amp_gene", rescued);
        }

        [Fact]
        public void Normalize_SpecialSlotGene_WithNoFreeLegalSlot_IsClearedAndCounted()
        {
            var old = GenomeLayoutCore.FromVanillaShape(GenomeDef.VanillaSmall, 18, new[] { 17 }, new[] { 16 });
            for (int i = 0; i < 16; i++) old.Loci[i] = new LocusSlot("g" + i);
            old.Loci[17] = new LocusSlot("overflow");

            var report = GenomeLayoutCore.Normalize(new List<GenomeChromosome> { old }, Expected);

            Assert.True(report.Changed);
            Assert.Equal(0, report.RescuedGenes);
            Assert.Equal(1, report.ClearedGenes);
            Assert.True(old.Loci[17].IsEmpty);
        }

        [Fact]
        public void Normalize_DedupsAndDisjointsIndices_AndKeepsSpecialSlotsEmpty()
        {
            var c = new GenomeChromosome(GenomeDef.VanillaMedium);
            for (int i = 0; i < 24; i++) c.Loci.Add(LocusSlot.Empty());
            c.VoidIndices.AddRange(new[] { 4, 4, 99, -1 });
            c.AmplifierIndices.AddRange(new[] { 4, 10, 10 });
            c.Loci[4] = new LocusSlot("stray");

            var report = GenomeLayoutCore.Normalize(new List<GenomeChromosome> { c }, Expected);

            Assert.True(report.Changed);
            Assert.Equal(new List<int> { 4 }, c.VoidIndices);
            Assert.Equal(new List<int> { 10 }, c.AmplifierIndices);
            Assert.True(c.Loci[4].IsEmpty);
            Assert.Contains(c.Loci, s => s.GeneId == "stray");
        }

        [Fact]
        public void EditReload_RoundTrip_ReadsNewGene_AfterNormalize()
        {
            // 模拟「改位点 → SaveChromosomes 写 gc_genome → 重新解码/规范化读回新值」
            var saved = GenomeLayoutCore.FromVanillaShape(GenomeDef.VanillaMedium, 24, new[] { 23 }, new[] { 10 });
            saved.Loci[3] = new LocusSlot("gene_old");
            saved.SetLocusGene(3, "gene_new");
            Assert.Equal("gene_new", saved.Loci[3].GeneId);

            string encoded = GenomeCodec.EncodeNucleus(new List<GenomeChromosome> { saved });
            var reloaded = GenomeCodec.DecodeNucleus(encoded);
            GenomeLayoutCore.Normalize(reloaded, Expected);

            Assert.Equal("gene_new", reloaded[0].Loci[3].GeneId);
            Assert.Equal(new List<int> { 23 }, reloaded[0].VoidIndices);
            Assert.Equal(new List<int> { 10 }, reloaded[0].AmplifierIndices);
        }

        [Fact]
        public void SingleGroup_AnyGeneFitsAnyOrdinarySlotOnEitherCarrier()
        {
            var medium = GenomeLayoutCore.FromVanillaShape(GenomeDef.VanillaMedium, 24, new[] { 23 }, new[] { 21, 22 });
            var small = GenomeLayoutCore.FromVanillaShape(GenomeDef.VanillaSmall, 18, new[] { 17 }, null);
            medium.Loci[0] = new LocusSlot("gene_ess_poison_6");
            small.Loci[14] = new LocusSlot("gene_ess_fire_6");
            Assert.True(GenomeLayoutCore.CanPlaceAt(medium, 0));
            Assert.True(GenomeLayoutCore.CanPlaceAt(small, 14));
            Assert.Equal("gene_ess_poison_6", medium.Loci[0].GeneId);
            Assert.Equal("gene_ess_fire_6", small.Loci[14].GeneId);
        }

        [Fact]
        public void SyncShapes_EmptyToMany_AnyCountAndTypes_IncludingTinyAndBig_AndMoreThanEight()
        {
            var shapes = new List<GenomeChromosome>();
            string[] types = { "chromosome_tiny", "chromosome_big", "chromosome_small", "chromosome_medium" };
            for (int i = 0; i < 10; i++)
                shapes.Add(GenomeLayoutCore.FromVanillaShape(types[i % types.Length], 12 + (i % 3) * 6,
                    new[] { 2 }, new[] { 5 }));
            var current = new List<GenomeChromosome>();

            var report = GenomeLayoutCore.SyncShapes(current, shapes);

            Assert.True(report.Changed);
            Assert.Equal(10, report.Added);
            Assert.Equal(10, current.Count);
            for (int i = 0; i < 10; i++)
            {
                Assert.Equal(types[i % types.Length], current[i].VanillaTypeId);
                Assert.Equal(12 + (i % 3) * 6, current[i].Loci.Count);
                Assert.Contains(2, current[i].VoidIndices);
                Assert.Contains(5, current[i].AmplifierIndices);
            }
        }

        [Fact]
        public void SyncShapes_AddedAndRemovedCarriers_PreservesRescuableGenesAndTypes()
        {
            var old0 = GenomeLayoutCore.FromVanillaShape("chromosome_medium", 24, new[] { 23 }, new[] { 22 });
            old0.Loci[0] = new LocusSlot("keep0");
            old0.Loci[1] = new LocusSlot("move1");
            var old1 = GenomeLayoutCore.FromVanillaShape("chromosome_small", 18, new[] { 17 }, null);
            old1.Loci[0] = new LocusSlot("deleted_carrier_gene");
            var current = new List<GenomeChromosome> { old0, old1 };
            var live = new List<GenomeChromosome>
            {
                GenomeLayoutCore.FromVanillaShape("chromosome_small", 18, new[] { 17 }, null),
                GenomeLayoutCore.FromVanillaShape("chromosome_tiny", 12, new[] { 11 }, null),
                GenomeLayoutCore.FromVanillaShape("chromosome_big", 30, new[] { 29 }, null)
            };

            var report = GenomeLayoutCore.SyncShapes(current, live);

            Assert.True(report.Changed);
            Assert.Equal(3, current.Count);
            Assert.Equal("chromosome_small", current[0].VanillaTypeId);
            Assert.Equal("chromosome_tiny", current[1].VanillaTypeId);
            Assert.Equal("chromosome_big", current[2].VanillaTypeId);
            Assert.Equal(0, report.ClearedGenes);
            Assert.Equal(0, report.Removed);
            Assert.Equal(1, report.Added);
            var ids = new List<string>();
            foreach (var c in current)
                foreach (var slot in c.Loci)
                    if (!slot.IsEmpty) ids.Add(slot.GeneId);
            Assert.Contains("keep0", ids);
            Assert.Contains("move1", ids);
            Assert.Contains("deleted_carrier_gene", ids);
            Assert.Equal(3, ids.Count);
        }

        [Fact]
        public void SyncShapes_EmptyVanillaShapes_KeepsExistingArchiveInsteadOfWiping()
        {
            var existing = GenomeLayoutCore.FromVanillaShape("chromosome_big", 30, new[] { 4 }, null);
            existing.Loci[0] = new LocusSlot("old");
            var current = new List<GenomeChromosome> { existing };

            var report = GenomeLayoutCore.SyncShapes(current, new List<GenomeChromosome>());

            Assert.False(report.Changed);
            Assert.Single(current);
            Assert.Equal("old", current[0].Loci[0].GeneId);
        }

        [Fact]
        public void Source_NoHardcodedMediumSmallOrEightCarrierCap()
        {
            string data = ReadSource(Path.Combine("Code", "Realm", "Genome", "GenomeData.cs"));
            string migration = ReadSource(Path.Combine("Code", "Realm", "Genome", "GenomeMigration.cs"));
            string codec = ReadSource(Path.Combine("Code", "Realm", "Genome", "GenomeCodec.cs"));
            string layout = ReadSource(Path.Combine("Code", "Realm", "Genome", "GenomeLayout.cs"));
            Assert.DoesNotContain("FindCarrier", data);
            Assert.DoesNotContain("VanillaMedium", data);
            Assert.DoesNotContain("VanillaSmall", data);
            Assert.DoesNotContain("FindCarrier", migration);
            Assert.DoesNotContain("VanillaMedium", migration);
            Assert.DoesNotContain("VanillaSmall", migration);
            Assert.DoesNotContain("MaxChromosomeCount", codec);
            Assert.Contains("BuildFromVanillaNucleus", layout);
            Assert.Contains("new Nucleus()", layout);
            Assert.Contains("createFrom(actor.asset)", layout);
            Assert.DoesNotContain("CreateChromosome(GenomeDef.VanillaMedium)", layout);
            Assert.DoesNotContain("CreateChromosome(GenomeDef.VanillaSmall)", layout);
        }

        [Fact]
        public void Source_NewGenomeUsesVanillaChromosomeConstructor_NoHardcodedLociOrLegacyLayout()
        {
            string layout = ReadSource(Path.Combine("Code", "Realm", "Genome", "GenomeLayout.cs"));
            Assert.Contains("new Chromosome(normalized, true)", layout);
            Assert.Contains("_loci_empty", layout);
            Assert.Contains("_loci_amplifiers", layout);
            Assert.Contains("amount_loci", layout);
            Assert.DoesNotContain("EssenceLoci", layout);
            Assert.DoesNotContain("MechanismLoci", layout);
            Assert.DoesNotContain("SealLocusIndex", layout);
            Assert.DoesNotContain("AlignTo", layout);
            Assert.DoesNotContain("IsCanonical", layout);
            Assert.DoesNotContain("BuildTemplate", layout);
            Assert.DoesNotContain("VanillaTypeOfGroup", layout);
            Assert.DoesNotContain("EssenceGroup", layout);
            Assert.DoesNotContain("MechanismGroup", layout);

            string elementDef = ReadSource(Path.Combine("Code", "Realm", "ElementDef.cs"));
            Assert.DoesNotContain("EssenceGroup", elementDef);
            Assert.DoesNotContain("MechanismGroup", elementDef);
            Assert.DoesNotContain("Group = 1", elementDef);

            string core = ReadSource(Path.Combine("Code", "Realm", "Genome", "GenomeLayoutCore.cs"));
            Assert.DoesNotContain("SealLocusIndex", core);
            Assert.DoesNotContain("= 24", core);
            Assert.DoesNotContain("= 18", core);

            string bridge = ReadSource(Path.Combine("Code", "Realm", "Genome", "GenomeEditorBridge.cs"));
            string editor = ReadSource(Path.Combine("Code", "Realm", "Genome", "GenomeEditorChromosomes.cs"));
            Assert.Contains("canAddToLocus(locusIndex)", editor);
            Assert.Contains("GenomeBridge_LocusDropGuard", bridge);
            Assert.Contains("canAddGene()", bridge);
            Assert.DoesNotContain("PersistLocus(", bridge);
            Assert.DoesNotContain("PersistLocus(", editor);

            string model = ReadSource(Path.Combine("Code", "Realm", "Genome", "GenomeModel.cs"));
            Assert.Contains("VoidIndices.Contains(i) || AmplifierIndices.Contains(i)", model);
            Assert.Contains("gene_library.get(\"empty\")", model);
        }

        private static string ReadSource(string relPath)
        {
            string path = Path.Combine(RepoRoot(), relPath);
            return File.ReadAllText(path, Encoding.UTF8);
        }

        private static string RepoRoot()
        {
            var dir = new DirectoryInfo(System.AppContext.BaseDirectory);
            while (dir != null)
            {
                if (File.Exists(Path.Combine(dir.FullName, "GeneCultivation.csproj"))) return dir.FullName;
                dir = dir.Parent;
            }
            return System.Environment.CurrentDirectory;
        }
    }
}
#endif
