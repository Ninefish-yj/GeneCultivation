using System.Collections.Generic;

namespace Code.Realm
{
    /// <summary>
    /// 单位个人突破受限原因登记（纯逻辑，无 Actor / Unity 依赖）：
    /// 突破/年度自动突破失败条件只在单位面板（境界悬浮提示）展示，不走全局播报。
    /// </summary>
    public static class RealmUnitFeedback
    {
        private static readonly Dictionary<long, BreakthroughResult> _blocked = new Dictionary<long, BreakthroughResult>();

        /// <summary>记录一次突破判定结果：Success / AlreadyMax / Invalid 视为无阻塞并清除旧记录；其余保留为当前受限原因。</summary>
        public static void RecordOutcome(long pActorId, BreakthroughResult pResult)
        {
            if (pResult == BreakthroughResult.Success || pResult == BreakthroughResult.AlreadyMax || pResult == BreakthroughResult.Invalid)
            {
                _blocked.Remove(pActorId);
                return;
            }
            _blocked[pActorId] = pResult;
        }

        public static void Clear(long pActorId) { _blocked.Remove(pActorId); }

        public static bool TryGetRecorded(long pActorId, out BreakthroughResult pReason)
        {
            return _blocked.TryGetValue(pActorId, out pReason);
        }

        /// <summary>
        /// 面板展示用受限原因：已满 13 阶返回 AlreadyMax；当前阶已达天赋上限直接返回 Fail_TalentCap（无需等判定记录）；
        /// 否则取最近一次记录的阻塞原因（过期的 Fail_TalentCap 记录会被忽略）；无阻塞返回 Invalid。
        /// </summary>
        public static BreakthroughResult ResolvePanelBlock(long pActorId, int pCurrentTier, int pTalentCap)
        {
            if (pCurrentTier >= RealmTalentLimit.MaxCap) return BreakthroughResult.AlreadyMax;
            if (pCurrentTier >= pTalentCap) return BreakthroughResult.Fail_TalentCap;
            BreakthroughResult recorded;
            if (_blocked.TryGetValue(pActorId, out recorded) && recorded != BreakthroughResult.Fail_TalentCap)
                return recorded;
            return BreakthroughResult.Invalid;
        }

        /// <summary>突破受限原因 → 本地化提示 key（9 语言已配齐）。</summary>
        public static string BreakthroughFailKey(BreakthroughResult pReason)
        {
            switch (pReason)
            {
                case BreakthroughResult.Success: return "breakthrough_success";
                case BreakthroughResult.Fail_TalentCap: return "breakthrough_fail_talent_cap";
                case BreakthroughResult.Fail_Faith: return "breakthrough_fail_faith";
                case BreakthroughResult.Fail_Godhood: return "breakthrough_fail_godhood";
                case BreakthroughResult.Fail_TierSlot: return "breakthrough_fail_slot";
                case BreakthroughResult.Fail_Qi: return "breakthrough_fail_qi";
                case BreakthroughResult.Fail_Mastery: return "breakthrough_fail_mastery";
                case BreakthroughResult.Fail_Turbulence: return "breakthrough_fail_turbulence";
                case BreakthroughResult.Fail_Enlightenment: return "breakthrough_fail_enlightenment";
                case BreakthroughResult.Fail_GeneGraph: return "breakthrough_fail_gene_graph";
                case BreakthroughResult.Fail_LifetimeBanned: return "breakthrough_fail_lifetime_banned";
                case BreakthroughResult.Fail_TierCap: return "breakthrough_fail_tier_cap";
                case BreakthroughResult.Fail_AscensionLocked: return "breakthrough_fail_ascension";
                case BreakthroughResult.Fail_Risk: return "breakthrough_fail_risk";
                case BreakthroughResult.Fail_GeneCollapse: return "breakthrough_fail_gene_collapse";
                case BreakthroughResult.AlreadyMax: return "breakthrough_fail_already_max";
                default: return "breakthrough_fail_invalid";
            }
        }

        public static void ResetForTests() { _blocked.Clear(); }
    }
}
