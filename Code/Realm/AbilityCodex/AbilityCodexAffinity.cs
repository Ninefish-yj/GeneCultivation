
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
            AbilityCodexTechniqueAffinity.BindForActor(pActor, picked);
            UnlockGenes(pActor, picked);

            Code.Core.DSDebug.Verbose("[GeneCultivation] " + pActor.getName() + " 觉醒超能=" + picked.Name
                + "（" + picked.Series + "·" + picked.Tier + "阶）");
            return picked;
        }

        internal static float WeightOf(Actor pActor, AbilityCodexEntry pEntry, int pRealmTier)
        {
            if (pEntry == null) return 0f;
            float weight = RarityWeight(pEntry.Tier);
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

        private static float RarityWeight(int pTier)
        {
            switch (pTier)
            {
                case 1: return 1f;
                case 2: return 0.45f;
                case 3: return 0.16f;
                case 4: return 0.05f;
                case 5: return 0.016f;
                case 6: return 0.005f;
                case 7: return 0.0015f;
                case 8: return 0.0005f;
                default: return 0.00015f;
            }
        }

        private static void UnlockGenes(Actor pActor, AbilityCodexEntry pEntry)
        {
            try
            {
                string essence = AbilityCodexGenes.EssenceGeneOf(pEntry);
                if (!string.IsNullOrEmpty(essence)) CultivationData.UnlockElement(pActor, essence);
            }
            catch (System.Exception e) { Code.Core.DSDebug.Warning("[GeneCultivation] 超能基因解锁异常: " + e.Message); }

            try { Code.Realm.Genome.GenomeMutation.SyncAfterMutation(pActor); } catch { }
        }
    }
}
