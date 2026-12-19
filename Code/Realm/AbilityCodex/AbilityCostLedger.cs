using System.Collections.Generic;
using Code.Core;
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class CostLedgerEntry
    {
        public float DebtFlesh;
        public float DebtMind;
        public float DebtSense;
        public int TierFlesh;
        public int TierMind;
        public int TierSense;
        public float LastTime;

        public float DebtOf(CostBucket b)
        {
            switch (b)
            {
                case CostBucket.Flesh: return DebtFlesh;
                case CostBucket.Mind: return DebtMind;
                case CostBucket.Sense: return DebtSense;
                default: return 0f;
            }
        }

        public void SetDebt(CostBucket b, float v)
        {
            switch (b)
            {
                case CostBucket.Flesh: DebtFlesh = v; break;
                case CostBucket.Mind: DebtMind = v; break;
                case CostBucket.Sense: DebtSense = v; break;
            }
        }

        public int TierOf(CostBucket b)
        {
            switch (b)
            {
                case CostBucket.Flesh: return TierFlesh;
                case CostBucket.Mind: return TierMind;
                case CostBucket.Sense: return TierSense;
                default: return 0;
            }
        }

        public void SetTier(CostBucket b, int t)
        {
            switch (b)
            {
                case CostBucket.Flesh: TierFlesh = t; break;
                case CostBucket.Mind: TierMind = t; break;
                case CostBucket.Sense: TierSense = t; break;
            }
        }
    }

    internal static class AbilityCostLedger
    {
        internal static readonly Dictionary<Actor, CostLedgerEntry> _ledger =
            new Dictionary<Actor, CostLedgerEntry>(64);

        internal static int LedgerCount => _ledger.Count;

        /// <summary>
        /// 只读快照：按当前时刻推算衰减后的债务与档位，供界面显示。
        /// 不写回账本，界面刷新不会影响机制层。
        /// </summary>
        internal static bool TrySnapshot(Actor pActor, CostBucket pBucket, out float pDebt, out int pTier)
        {
            pDebt = 0f;
            pTier = 0;
            CostLedgerEntry e;
            if (pActor == null || !_ledger.TryGetValue(pActor, out e)) return false;
            float elapsed = Mathf.Max(0f, Time.unscaledTime - e.LastTime);
            float raw = AbilityCostLedgerCore.ApplyDecay(e.DebtOf(pBucket), pBucket, elapsed);
            pDebt = raw;
            pTier = AbilityCostLedgerCore.TierOf(raw);
            return true;
        }

        internal static bool TryGetLedger(Actor pActor, out CostLedgerEntry pEntry)
        {
            if (pActor == null) { pEntry = null; return false; }
            return _ledger.TryGetValue(pActor, out pEntry);
        }

        internal static void Clear()
        {
            _ledger.Clear();
        }

        public static int Charge(Actor pSelf, AbilityCodexEntry pEntry)
        {
            if (pSelf == null || pEntry == null) return 0;
            CostBucket bucket = AbilityCostLedgerCore.BucketOf(pEntry.CostKind);
            if (bucket == CostBucket.None || pEntry.CostValue <= 0f) return 0;

            float now = Time.unscaledTime;
            CostLedgerEntry e;
            if (!_ledger.TryGetValue(pSelf, out e))
            {
                e = new CostLedgerEntry { LastTime = now };
                _ledger[pSelf] = e;
            }

            float elapsed = Mathf.Max(0f, now - e.LastTime);
            e.LastTime = now;
            e.DebtFlesh = AbilityCostLedgerCore.ApplyDecay(e.DebtFlesh, CostBucket.Flesh, elapsed);
            e.DebtMind = AbilityCostLedgerCore.ApplyDecay(e.DebtMind, CostBucket.Mind, elapsed);
            e.DebtSense = AbilityCostLedgerCore.ApplyDecay(e.DebtSense, CostBucket.Sense, elapsed);

            float debt = AbilityCostLedgerCore.Cap(e.DebtOf(bucket) + pEntry.CostValue);
            e.SetDebt(bucket, debt);

            int tier = AbilityCostLedgerCore.TierOf(debt);
            int prev = e.TierOf(bucket);
            if (tier == prev)
            {
                if (tier >= 2) RefreshDeep(pSelf, bucket);
                return 0;
            }
            e.SetTier(bucket, tier);
            if (tier > prev)
            {
                ApplyBacklash(pSelf, bucket, tier);
                return tier;
            }
            return 0;
        }

        private static void RefreshDeep(Actor pSelf, CostBucket pBucket)
        {
            string id = AbilityCostLedgerCore.StatusIdOf(pBucket, 2);
            if (id == null) return;
            try { DSStatusManager.SafeAddStatusEffect(pSelf, id, AbilityCostLedgerCore.DeepDuration); }
            catch (System.Exception ex) { Code.Core.Safe.Report("AbilityCostLedger", ex); }
        }

        private static void ApplyBacklash(Actor pSelf, CostBucket pBucket, int pTier)
        {
            string id = AbilityCostLedgerCore.StatusIdOf(pBucket, pTier);
            if (id != null)
            {
                float dur = pTier <= 1 ? AbilityCostLedgerCore.LightDuration : AbilityCostLedgerCore.DeepDuration;
                try { DSStatusManager.SafeAddStatusEffect(pSelf, id, dur); }
                catch (System.Exception ex) { Code.Core.Safe.Report("AbilityCostLedger", ex); }
            }
            if (pTier < 3) return;

            switch (pBucket)
            {
                case CostBucket.Flesh:
                    AbilityCostEngine.LoseHealth(pSelf, 0.05f);
                    break;
                case CostBucket.Mind:
                    Code.Core.Safe.Run("AbilityCostLedger", () => { DSStatusManager.SafeAddStatusEffect(pSelf, "confused", 60f); });
                    Code.Core.Safe.Run("AbilityCostLedger", () => { DSStatusManager.SafeAddStatusEffect(pSelf, "cursed", 120f); });
                    break;
                case CostBucket.Sense:
                    Code.Core.Safe.Run("AbilityCostLedger", () => { DSStatusManager.SafeAddStatusEffect(pSelf, "cursed", 120f); });
                    break;
            }
        }
    }
}
