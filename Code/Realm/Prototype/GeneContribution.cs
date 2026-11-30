
using System.Collections.Generic;
using UnityEngine;
using Code.Core;

namespace Code.Realm.Prototype
{
    public class VanillaGeneContribution
    {
        public string GeneId;
        public int Level;
        public string Keyword;
        public float Weight;
        public List<PrototypeTag> Tags;
    }

    public static class GeneContributionCollector
    {
        public static List<VanillaGeneContribution> Collect(Actor actor)
        {
            var result = new List<VanillaGeneContribution>();
            if (actor == null) return result;
            try
            {
                var ids = GeneVanillaMapping.CollectVanillaGenes(actor);
                foreach (string geneId in ids)
                {
                    if (string.IsNullOrEmpty(geneId)) continue;
                    var c = new VanillaGeneContribution
                    {
                        GeneId = geneId,
                        Level = GeneVanillaMapping.GetGeneLevel(geneId),
                        Keyword = GeneVanillaMapping.MatchKeyword(geneId),
                        Tags = null
                    };
                    c.Weight = 1f + c.Level * 0.5f;
                    if (c.Keyword != null)
                    {
                        c.Tags = GeneVanillaMapping.GetTagsOf(c.Keyword);
                    }
                    result.Add(c);
                }
            }
            catch (System.Exception dsEx)
            {
                DSDebug.Verbose("[GeneCultivation] GeneContributionCollector 采集异常: " + dsEx.Message);
            }
            return result;
        }

        public static float[] AggregateTags(List<VanillaGeneContribution> contributions)
        {
            int count = System.Enum.GetValues(typeof(PrototypeTag)).Length;
            float[] aff = new float[count];
            if (contributions == null) return aff;
            foreach (var c in contributions)
            {
                if (c.Tags == null) continue;
                foreach (var tag in c.Tags)
                {
                    int ti = (int)tag;
                    if (ti >= 0 && ti < aff.Length) aff[ti] += c.Weight;
                }
            }
            return aff;
        }

        public static string TopTagsSummary(List<VanillaGeneContribution> contributions)
        {
            if (contributions == null || contributions.Count == 0) return "";
            var aff = AggregateTags(contributions);
            int[] order = new int[aff.Length];
            for (int i = 0; i < order.Length; i++) order[i] = i;
            System.Array.Sort(order, (a, b) => aff[b].CompareTo(aff[a]));
            var names = new List<string>();
            for (int i = 0; i < order.Length && i < 3; i++)
            {
                if (aff[order[i]] <= 0f) break;
                names.Add(((PrototypeTag)order[i]).ToString());
            }
            return string.Join("/", names);
        }
    }
}
