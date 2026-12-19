
using System.Collections.Generic;
using Code.Data;

namespace Code.Realm.AbilityCodex
{
    public static class AbilityCodexAffinity
    {
        private struct PeekEntry { public float At; public string Text; public int Count; }
        private static readonly Dictionary<long, PeekEntry> _peekCache = new Dictionary<long, PeekEntry>();

        public static AbilityCodexEntry RollForActor(Actor pActor)
        {
            if (pActor == null) return null;

            AbilityCodexEntry existing = AbilityCodexIdentity.Get(pActor);
            if (existing != null) return existing;

            var all = AbilityCodexDb.All;
            if (all == null || all.Count == 0) return null;

            float total = 0f;
            int realmTier = CultivationData.GetRealmTier(pActor);
            for (int i = 0; i < all.Count; i++) total += WeightOf(pActor, all[i], realmTier);
            if (total <= 0f) total = all.Count;

            float roll = UnityEngine.Random.value * total;
            AbilityCodexEntry picked = all[all.Count - 1];
            for (int i = 0; i < all.Count; i++)
            {
                roll -= WeightOf(pActor, all[i], realmTier);
                if (roll <= 0f) { picked = all[i]; break; }
            }

            AbilityCodexIdentity.Set(pActor, picked);
            AbilityCodexIdentity.RecordOrigin(pActor, false);
            UnlockGenes(pActor, picked);

            Code.Core.DSDebug.Verbose("[GeneCultivation] " + pActor.getName() + " 觉醒超能=" + picked.Name
                + "（" + picked.Series + "·" + picked.Tier + "阶·潜力" + AbilityQuality.GradeOf(picked, AbilityCodexDb.ByChain(picked.ChainKey)) + "）");
            return picked;
        }

        internal static float WeightOf(Actor pActor, AbilityCodexEntry pEntry, int pRealmTier)
        {
            if (pEntry == null) return 0f;
            // 潜力品质反向加权：F 最常见，SSS 最稀有（按同系链顶派生，不看当前阶位）。
            float weight = AbilityQuality.RarityWeight(pEntry, AbilityCodexDb.ByChain(pEntry.ChainKey));
            if (CultivationData.IsElementUnlocked(pActor, AbilityCodexGenes.EssenceGeneOf(pEntry))) weight *= 2.2f;

            if (IsSignatureSeries(pEntry.Series))
            {
                if (pRealmTier <= 3) weight *= 1.9f;
                else if (pRealmTier <= 6) weight *= 1.3f;
            }
            return weight;
        }

        private static bool IsSignatureSeries(AbilitySeries pSeries)
        {
            return pSeries == AbilitySeries.Machine
                || pSeries == AbilitySeries.Concept
                || pSeries == AbilitySeries.Fate
                || pSeries == AbilitySeries.Space
                || pSeries == AbilitySeries.Time;
        }

        public static string PeekForActor(Actor pActor, int pCount)
        {
            if (pActor == null || pCount <= 0) return string.Empty;
            float now = UnityEngine.Time.unscaledTime;
            long id = pActor.getID();

            PeekEntry cached;
            if (_peekCache.TryGetValue(id, out cached) && cached.Count == pCount && now - cached.At < 8f)
                return cached.Text;

            var all = AbilityCodexDb.All;
            if (all == null || all.Count == 0) return string.Empty;

            int tier = CultivationData.GetRealmTier(pActor);
            var scored = new List<KeyValuePair<float, AbilityCodexEntry>>(all.Count);
            for (int i = 0; i < all.Count; i++)
            {
                float w = WeightOf(pActor, all[i], tier);
                if (w > 0f) scored.Add(new KeyValuePair<float, AbilityCodexEntry>(w, all[i]));
            }
            scored.Sort((a, b) => b.Key.CompareTo(a.Key));

            var sb = new System.Text.StringBuilder();
            for (int i = 0; i < scored.Count && i < pCount; i++)
            {
                if (i > 0) sb.Append(" / ");
                sb.Append(scored[i].Value.Name);
            }
            string text = sb.ToString();

            if (_peekCache.Count > 256) PrunePeek(now);
            _peekCache[id] = new PeekEntry { At = now, Text = text, Count = pCount };
            return text;
        }

        private static void PrunePeek(float pNow)
        {
            var dead = new List<long>();
            foreach (var kv in _peekCache)
                if (pNow - kv.Value.At > 60f) dead.Add(kv.Key);
            for (int i = 0; i < dead.Count; i++) _peekCache.Remove(dead[i]);
            if (_peekCache.Count > 512) _peekCache.Clear();
        }

        private static void UnlockGenes(Actor pActor, AbilityCodexEntry pEntry)
        {
            try
            {
                string essence = AbilityCodexGenes.EssenceGeneOf(pEntry);
                if (!string.IsNullOrEmpty(essence)) CultivationData.UnlockElement(pActor, essence);
            }
            catch (System.Exception e) { Code.Core.Safe.Report("AbilityCodexAffinity", e); }

            Code.Core.Safe.Run("AbilityCodexAffinity", () => { Code.Realm.Genome.GenomeMutation.SyncAfterMutation(pActor); });
        }
    }
}
