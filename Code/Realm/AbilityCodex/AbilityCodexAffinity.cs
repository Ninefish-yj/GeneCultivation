// ============================================================
// 图鉴超能定相：觉醒时按基因亲和与阶位稀有度抽取一条超能。
// v0.50.0 起取代 GeneAffinityBridge.RollPrototype 的 398 原型抽取。
// ============================================================

using System.Collections.Generic;
using Code.Data;

namespace Code.Realm.AbilityCodex
{
    public static class AbilityCodexAffinity
    {
        private struct PeekEntry { public float At; public string Text; public int Count; }
        private static readonly Dictionary<long, PeekEntry> _peekCache = new Dictionary<long, PeekEntry>();

        /// <summary>已定相则原样返回；否则抽取并写入单位，同时解锁对应本源/机制基因。</summary>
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
                + "（" + picked.Series + "·" + picked.Tier + "阶）");
            return picked;
        }

        private static float WeightOf(Actor pActor, AbilityCodexEntry pEntry, int pRealmTier)
        {
            if (pEntry == null) return 0f;
            float weight = RarityWeight(pEntry.Tier);
            if (CultivationData.IsElementUnlocked(pActor, AbilityCodexGenes.EssenceGeneOf(pEntry))) weight *= 2.2f;
            if (CultivationData.IsElementUnlocked(pActor, AbilityCodexGenes.MechanismGeneOf(pEntry))) weight *= 1.6f;

            // v0.59.35：低阶先把"本模组独有"的系推到台前。
            // 火水风雷是所有修仙/武道 mod 共有的第一印象；机械/概念/命运/时空/时间才是这里的辨识度。
            // 1~3 阶 ×1.9，4~6 阶 ×1.3，7 阶起回到 1（高境界按稀有度正常抽）。
            if (IsSignatureSeries(pEntry.Series))
            {
                if (pRealmTier <= 3) weight *= 1.9f;
                else if (pRealmTier <= 6) weight *= 1.3f;
            }
            return weight;
        }

        /// <summary>本模组独有、且其他修仙/武道模组基本没有的系。</summary>
        private static bool IsSignatureSeries(AbilitySeries pSeries)
        {
            return pSeries == AbilitySeries.Machine
                || pSeries == AbilitySeries.Concept
                || pSeries == AbilitySeries.Fate
                || pSeries == AbilitySeries.Space
                || pSeries == AbilitySeries.Time;
        }

        /// <summary>
        /// 只读预览：按当前亲和返回最可能觉醒的前 N 条超能（不写入、不解锁）。
        /// 单位窗用它把"基因 → 超能"的因果摆在第一屏，而不是让玩家先看属性。
        /// 结果按单位缓存 8 秒，避免窗口刷新时反复排序 396 条。
        /// </summary>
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
            if (_peekCache.Count > 512) _peekCache.Clear();   // 兜底：极端人口下不无限长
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
