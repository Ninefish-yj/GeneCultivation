
using System;
using System.Collections.Generic;
using System.Globalization;

namespace Code.Realm.Genome
{
    public static class GenomeCodec
    {

        public static string EncodeNucleus(List<GenomeChromosome> chromosomes)
        {
            if (chromosomes == null || chromosomes.Count == 0) return "";
            var parts = new List<string>();
            foreach (var c in chromosomes)
            {
                if (c == null) continue;
                parts.Add(EncodeChromosome(c));
            }
            return string.Join("|", parts);
        }

        public static List<GenomeChromosome> DecodeNucleus(string raw)
        {
            var result = new List<GenomeChromosome>();
            if (string.IsNullOrEmpty(raw)) return result;

            try
            {
                string[] blocks = raw.Split('|');
                foreach (var block in blocks)
                {
                    if (string.IsNullOrEmpty(block)) continue;
                    var chrom = DecodeChromosome(block);
                    if (chrom == null) continue;
                    result.Add(chrom);
                }
            }
            catch (Exception e)
            {
                Code.Core.DSDebug.Warning("[Genome] gc_genome 解码失败，重置: " + e.Message);
                return new List<GenomeChromosome>();
            }
            return result;
        }

        private static string EncodeChromosome(GenomeChromosome c)
        {
            var loci = new List<string>();
            foreach (var slot in c.Loci)
            {
                if (slot.IsEmpty) loci.Add("empty");
                else loci.Add(slot.GeneId);
            }
            string amps = string.Join(";", c.AmplifierIndices);
            string voids = string.Join(";", c.VoidIndices);
            return c.VanillaTypeId + "@" + string.Join(",", loci) + "@" + amps + "@" + voids;
        }

        private static GenomeChromosome DecodeChromosome(string block)
        {
            try
            {
                string[] fields = block.Split('@');
                if (fields.Length < 2) return null;

                string vanillaTypeId = GenomeDef.NormalizeVanillaType(fields[0]);
                if (string.IsNullOrEmpty(vanillaTypeId)) return null;

                var chrom = new GenomeChromosome(vanillaTypeId);

                string[] lociTokens = fields[1].Split(',');
                if (lociTokens.Length > GenomeDef.MaxLociPerChromosome) return null;
                foreach (var tok in lociTokens)
                {
                    if (string.IsNullOrEmpty(tok)) { chrom.Loci.Add(LocusSlot.Empty()); continue; }
                    if (tok == "empty") { chrom.Loci.Add(LocusSlot.Empty()); continue; }
                    // 新格式只有 geneId；旧档 geneId:数字 仍解析，数字忽略不报错。
                    int atIdx = tok.IndexOf(':');
                    string geneId = atIdx >= 0 ? tok.Substring(0, atIdx) : tok;
                    if (string.IsNullOrEmpty(geneId)) { chrom.Loci.Add(LocusSlot.Empty()); continue; }
                    chrom.Loci.Add(new LocusSlot(geneId));
                }

                if (fields.Length >= 3) ParseIndices(fields[2], chrom.AmplifierIndices);
                if (fields.Length >= 4) ParseIndices(fields[3], chrom.VoidIndices);

                return chrom;
            }
            catch (Exception e)
            {
                Code.Core.DSDebug.Verbose("[Genome] 单条染色体解码失败丢弃: " + e.Message);
                return null;
            }
        }

        private static void ParseIndices(string raw, List<int> target)
        {
            if (string.IsNullOrEmpty(raw)) return;
            foreach (var tok in raw.Split(';'))
            {
                int idx;
                if (int.TryParse(tok, NumberStyles.Integer, CultureInfo.InvariantCulture, out idx))
                {
                    if (idx >= 0 && idx < GenomeDef.MaxLociPerChromosome)
                        target.Add(idx);
                }
            }
        }


        public struct GenomeMeta
        {
            public int UnlockedCount;
            public float FillProgress;
            public int Seed;
            public string ShapeSig;

            public static GenomeMeta Default() => new GenomeMeta { UnlockedCount = 1, FillProgress = 0f, Seed = 0, ShapeSig = "" };
        }

        public static string EncodeMeta(GenomeMeta meta)
        {
            string baseMeta = meta.UnlockedCount + GenomeDef.MetaSeparator +
                   meta.FillProgress.ToString("0.###", CultureInfo.InvariantCulture) + GenomeDef.MetaSeparator +
                   meta.Seed;
            if (string.IsNullOrEmpty(meta.ShapeSig)) return baseMeta;
            return baseMeta + GenomeDef.MetaSeparator + meta.ShapeSig;
        }

        public static GenomeMeta DecodeMeta(string raw)
        {
            var meta = GenomeMeta.Default();
            if (string.IsNullOrEmpty(raw)) return meta;
            try
            {
                string[] parts = raw.Split(GenomeDef.MetaSeparator[0]);
                if (parts.Length >= 1)
                {
                    int count;
                    if (int.TryParse(parts[0], NumberStyles.Integer, CultureInfo.InvariantCulture, out count))
                        meta.UnlockedCount = Math.Max(1, count);
                }
                if (parts.Length >= 2)
                {
                    float p;
                    if (float.TryParse(parts[1], NumberStyles.Float, CultureInfo.InvariantCulture, out p))
                        meta.FillProgress = Math.Max(0f, Math.Min(1f, p));
                }
                if (parts.Length >= 3)
                {
                    int seed;
                    if (int.TryParse(parts[2], NumberStyles.Integer, CultureInfo.InvariantCulture, out seed))
                        meta.Seed = seed;
                }
                if (parts.Length >= 4)
                {
                    meta.ShapeSig = "";
                    for (int i = 3; i < parts.Length; i++)
                    {
                        if (i > 3) meta.ShapeSig += GenomeDef.MetaSeparator;
                        meta.ShapeSig += parts[i];
                    }
                }
            }
            catch (Exception e)
            {
                Code.Core.DSDebug.Verbose("[Genome] 元数据解码失败回退默认: " + e.Message);
            }
            return meta;
        }
    }
}
