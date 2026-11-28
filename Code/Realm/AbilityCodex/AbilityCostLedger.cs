// ============================================================
// 文件: AbilityCostLedger.cs
// 归属: 超能图鉴 · 代价账本
// 职责: 每个单位一本账——按《万物有价》三类账户累计欠账，
//       跨过档位触发反噬（浅/深层状态 + 档3致命回索）。
//       档位：账越深反噬越重；心灵账户不衰减，深档近似永久（反噬律：不可逆）。
// 生命周期: 世界销毁由 CombatFxDirector.ClearAll 调 Clear；
//           死单位条目由 StaticDictionaryCleaner 分片清走（PruneActorDict）；
//           衰减是惰性结算（记账时按时间差折算），无常驻 Update。
// ============================================================
using System.Collections.Generic;
using Code.Core;
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>单个单位的代价账本：三个账户的欠账、已施加的反噬档、上次记账时间。</summary>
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

        /// <summary>当前在册记账单位数（调试面板只读监控）。</summary>
        internal static int LedgerCount => _ledger.Count;

        /// <summary>读取某单位的账本条目；无账返回 false（调试面板只读，不写账）。</summary>
        internal static bool TryGetLedger(Actor pActor, out CostLedgerEntry pEntry)
        {
            if (pActor == null) { pEntry = null; return false; }
            return _ledger.TryGetValue(pActor, out pEntry);
        }

        /// <summary>世界切换/清场（CombatFxDirector.ClearAll 调用）。</summary>
        internal static void Clear()
        {
            _ledger.Clear();
        }

        /// <summary>
        /// 施放超能后记账（由 AbilityCostEngine.Pay 在即时代价落地后调用）。
        /// 返回本次新跨入的反噬档（0=无跨档）。档位提升施加反噬；
        /// 已在深档（2/3）时刷新深层状态——心灵账户不衰减，深档会一直续着。
        /// </summary>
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

            // 惰性衰减：三个账户各自按时间差折算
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
            return 0;   // 衰减跌破档位：记录降档，状态靠自身时长到期
        }

        private static void RefreshDeep(Actor pSelf, CostBucket pBucket)
        {
            string id = AbilityCostLedgerCore.StatusIdOf(pBucket, 2);
            if (id == null) return;
            try { DSStatusManager.SafeAddStatusEffect(pSelf, id, AbilityCostLedgerCore.DeepDuration); }
            catch (System.Exception ex) { DSDebug.Verbose("[CostLedger] refresh " + ex.Message); }
        }

        /// <summary>反噬落地：浅/深层状态 + 档3 各账户的"致命回索"。</summary>
        private static void ApplyBacklash(Actor pSelf, CostBucket pBucket, int pTier)
        {
            string id = AbilityCostLedgerCore.StatusIdOf(pBucket, pTier);
            if (id != null)
            {
                float dur = pTier <= 1 ? AbilityCostLedgerCore.LightDuration : AbilityCostLedgerCore.DeepDuration;
                try { DSStatusManager.SafeAddStatusEffect(pSelf, id, dur); }
                catch (System.Exception ex) { DSDebug.Verbose("[CostLedger] backlash " + ex.Message); }
            }
            if (pTier < 3) return;

            switch (pBucket)
            {
                case CostBucket.Flesh:
                    // 血肉账户的回索：账到顶的那一下，再吐 5% 上限生命
                    AbilityCostEngine.LoseHealth(pSelf, 0.05f);
                    break;
                case CostBucket.Mind:
                    // 心灵账户的回索：自我溶解——神智混乱 + 被诅咒
                    try { DSStatusManager.SafeAddStatusEffect(pSelf, "confused", 60f); } catch { }
                    try { DSStatusManager.SafeAddStatusEffect(pSelf, "cursed", 120f); } catch { }
                    break;
                case CostBucket.Sense:
                    // 感官账户的回索：世界变得又远又钝
                    try { DSStatusManager.SafeAddStatusEffect(pSelf, "cursed", 120f); } catch { }
                    break;
            }
        }
    }
}
