// ============================================================
// 图鉴超能定相：觉醒时按基因亲和与阶位稀有度抽取一条超能。
// v0.50.0 起取代 GeneAffinityBridge.RollPrototype 的 398 原型抽取。
// ============================================================

using Code.Data;

namespace Code.Realm.AbilityCodex
{
    public static class AbilityCodexAffinity
    {
        /// <summary>已定相则原样返回；否则抽取并写入单位，同时解锁对应本源/机制基因。</summary>
        public static AbilityCodexEntry RollForActor(Actor pActor)
        {
            if (pActor == null) return null;

            AbilityCodexEntry existing = AbilityCodexIdentity.Get(pActor);
            if (existing != null) return existing;

            var all = AbilityCodexDb.All;
            if (all == null || all.Count == 0) return null;

            float total = 0f;
            for (int i = 0; i < all.Count; i++) total += WeightOf(pActor, all[i]);
            if (total <= 0f) total = all.Count;

            float roll = UnityEngine.Random.value * total;
            AbilityCodexEntry picked = all[all.Count - 1];
            for (int i = 0; i < all.Count; i++)
            {
                roll -= WeightOf(pActor, all[i]);
                if (roll <= 0f) { picked = all[i]; break; }
            }

            AbilityCodexIdentity.Set(pActor, picked);
            AbilityCodexIdentity.RecordOrigin(pActor, false);
            UnlockGenes(pActor, picked);

            Code.Core.DSDebug.Verbose("[GeneCultivation] " + pActor.getName() + " 觉醒超能=" + picked.Name
                + "（" + picked.Series + "·" + picked.Tier + "阶）");
            return picked;
        }

        private static float WeightOf(Actor pActor, AbilityCodexEntry pEntry)
        {
            if (pEntry == null) return 0f;
            float weight = RarityWeight(pEntry.Tier);
            if (CultivationData.IsElementUnlocked(pActor, AbilityCodexGenes.EssenceGeneOf(pEntry))) weight *= 2.2f;
            if (CultivationData.IsElementUnlocked(pActor, AbilityCodexGenes.MechanismGeneOf(pEntry))) weight *= 1.6f;
            return weight;
        }

        /// <summary>阶位越高越稀有：1 阶最常见，9 阶极罕见。</summary>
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

                string mechanism = AbilityCodexGenes.MechanismGeneOf(pEntry);
                if (!string.IsNullOrEmpty(mechanism)) CultivationData.UnlockElement(pActor, mechanism);
            }
            catch (System.Exception e) { Code.Core.DSDebug.Warning("[GeneCultivation] 超能基因解锁异常: " + e.Message); }

            try { Code.Realm.Genome.GenomeMutation.SyncAfterMutation(pActor); } catch { }
        }
    }
}
