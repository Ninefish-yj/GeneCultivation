using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>
    /// 失律 / 烬期 / 涸期运行时接线：按「单位 × 本源系」隔离一份 <see cref="NineLawSeverRules.State"/>。
    /// 规则与阈值全部在纯逻辑类 <see cref="NineLawSeverRules"/>；本类只负责 Actor 身份落键、时钟取值与衰减值透传，
    /// 不做结算判定。状态挂在 <see cref="ConditionalWeakTable{TKey,TValue}"/> 上，随单位回收自动释放；
    /// 世界重建时由 <see cref="ClearAll"/> 随 <see cref="AbilityRuntimeState"/> 一并清空。
    /// </summary>
    internal static class NineLawSeverRegistry
    {
        private static ConditionalWeakTable<Actor, Dictionary<NineLawSeverBranch, NineLawSeverRules.State>> _table =
            new ConditionalWeakTable<Actor, Dictionary<NineLawSeverBranch, NineLawSeverRules.State>>();

        /// <summary>世界重建 / 换图时清空全部失律与虚弱状态（避免旧单位状态残留）。</summary>
        internal static void ClearAll()
        {
            _table = new ConditionalWeakTable<Actor, Dictionary<NineLawSeverBranch, NineLawSeverRules.State>>();
        }

        /// <summary>按条目归属判定本源系：sprite_291..299 = 雷之九律，sprite_137..145 = 水之九律，其余九律归火。</summary>
        internal static NineLawSeverBranch BranchOf(AbilityCodexEntry pEntry)
        {
            return BranchOfEntryId(pEntry == null ? null : pEntry.Id);
        }

        /// <summary>按条目 id 字符串解析本源系：sprite_291..299 = 雷之九律，sprite_137..145 = 水之九律，其余九律归火。</summary>
        internal static NineLawSeverBranch BranchOfEntryId(string pEntryId)
        {
            if (pEntryId == null) return NineLawSeverBranch.Fire;
            const string prefix = "sprite_";
            if (!pEntryId.StartsWith(prefix, System.StringComparison.Ordinal)) return NineLawSeverBranch.Fire;
            int suffix;
            if (!int.TryParse(pEntryId.Substring(prefix.Length), out suffix)) return NineLawSeverBranch.Fire;
            if (suffix >= 291 && suffix <= 299) return NineLawSeverBranch.Thunder;
            if (suffix >= 137 && suffix <= 145) return NineLawSeverBranch.Water;
            return NineLawSeverBranch.Fire;
        }

        /// <summary>该条目是否为火 / 水 / 雷九律之一（sprite_001..009、sprite_137..145、sprite_291..299）；其余超能不走九律断供闸。</summary>
        internal static bool IsNineLawEntry(string pEntryId)
        {
            if (string.IsNullOrEmpty(pEntryId)) return false;
            const string prefix = "sprite_";
            if (!pEntryId.StartsWith(prefix, System.StringComparison.Ordinal)) return false;
            int suffix;
            if (!int.TryParse(pEntryId.Substring(prefix.Length), out suffix)) return false;
            return (suffix >= 1 && suffix <= 9) || (suffix >= 137 && suffix <= 145) || (suffix >= 291 && suffix <= 299);
        }

        private static NineLawSeverRules.State StateOf(Actor pCaster, NineLawSeverBranch pBranch)
        {
            if (pCaster == null) return null;
            Dictionary<NineLawSeverBranch, NineLawSeverRules.State> dict = _table.GetOrCreateValue(pCaster);
            NineLawSeverRules.State state;
            if (!dict.TryGetValue(pBranch, out state))
            {
                state = new NineLawSeverRules.State();
                dict[pBranch] = state;
            }
            return state;
        }

        private static double Now { get { return Time.realtimeSinceStartup; } }

        /// <summary>显化前闸：失律斩断期内返回 false（本次不显化）。</summary>
        internal static bool MayManifest(Actor pCaster, NineLawSeverBranch pBranch)
        {
            return NineLawSeverRules.MayManifest(StateOf(pCaster, pBranch), Now);
        }

        /// <summary>便捷重载：按条目解析本源系。</summary>
        internal static bool MayManifest(AbilityCastContext pCtx)
        {
            if (pCtx == null) return true;
            return MayManifest(pCtx.Caster, BranchOf(pCtx.Entry));
        }

        /// <summary>斩断期判定：失律斩断期内返回 true（被动显化与命中 / 受击演出一并停播）；虚弱期返回 false。</summary>
        internal static bool IsBroken(Actor pCaster, NineLawSeverBranch pBranch)
        {
            return NineLawSeverRules.IsDisabled(StateOf(pCaster, pBranch), Now);
        }

        /// <summary>便捷重载：按条目 id 解析本源系后判定斩断期。</summary>
        internal static bool IsBroken(Actor pCaster, string pEntryId)
        {
            return IsBroken(pCaster, BranchOfEntryId(pEntryId));
        }

        /// <summary>气血代价是否付得起（纯规则判定，不记账）。</summary>
        internal static bool CanPay(Actor pCaster, NineLawSeverBranch pBranch, float pCostRatio)
        {
            if (pCaster == null) return false;
            return NineLawSeverRules.CanPayCost(pCaster.getHealthRatio(), pCostRatio);
        }

        /// <summary>付不起：登记失律（斩断期 + 连带虚弱期）。</summary>
        internal static void RegisterBreak(Actor pCaster, NineLawSeverBranch pBranch)
        {
            NineLawSeverRules.RegisterBreak(StateOf(pCaster, pBranch), Now);
        }

        /// <summary>一次成功显化后记账（重度承用计数 / 虚弱期触发）。</summary>
        internal static void RecordManifestation(Actor pCaster, NineLawSeverBranch pBranch)
        {
            NineLawSeverRules.RecordManifestation(StateOf(pCaster, pBranch), Now);
        }

        /// <summary>虚弱期伤害系数（正常 1，虚弱期按规则衰减）。</summary>
        internal static float DamageMul(Actor pCaster, NineLawSeverBranch pBranch)
        {
            return NineLawSeverRules.DamageMul(StateOf(pCaster, pBranch), Now);
        }

        /// <summary>虚弱期时长系数（正常 1，虚弱期按规则衰减）。</summary>
        internal static float DurationMul(Actor pCaster, NineLawSeverBranch pBranch)
        {
            return NineLawSeverRules.DurationMul(StateOf(pCaster, pBranch), Now);
        }

        /// <summary>读只读状态快照（失律 / 烬期·涸期 / 断供 / 衰减系数 / 待消费斩断事件），供系统、演出层与面板统一读取。</summary>
        internal static NineLawSeverRules.NineLawSeverState Snapshot(Actor pCaster, NineLawSeverBranch pBranch)
        {
            return NineLawSeverRules.Snapshot(StateOf(pCaster, pBranch), pBranch, Now);
        }

        /// <summary>便捷重载：按条目解析本源系后读快照。</summary>
        internal static NineLawSeverRules.NineLawSeverState Snapshot(Actor pCaster, string pEntryId)
        {
            return Snapshot(pCaster, BranchOfEntryId(pEntryId));
        }

        /// <summary>
        /// 一次性消费「失律斩断」事件：自上次消费后又发生断供时返回 true 并带回发生时刻；无事件返回 false。
        /// 演出层挂点：本任务不新造粗糙特效，仅把事件位留好，后续专属演出在此订阅。
        /// </summary>
        internal static bool TryConsumeBreakEvent(Actor pCaster, NineLawSeverBranch pBranch, out double pBreakAt)
        {
            return NineLawSeverRules.ConsumeBreakEvent(StateOf(pCaster, pBranch), out pBreakAt);
        }

        /// <summary>便捷重载：按条目解析本源系后消费斩断事件。</summary>
        internal static bool TryConsumeBreakEvent(Actor pCaster, string pEntryId, out double pBreakAt)
        {
            return TryConsumeBreakEvent(pCaster, BranchOfEntryId(pEntryId), out pBreakAt);
        }

        /// <summary>
        /// 场域节拍闸：九律条目在失律斩断期内停驻留结算（不造成被动伤害 / 状态 / 铺场）；
        /// 非九律条目或未斩断时放行。场域自身剩余时长照常走，不被挂起延长。
        /// </summary>
        internal static bool TickSuppressed(Actor pCaster, string pEntryId)
        {
            if (!IsNineLawEntry(pEntryId)) return false;
            return IsBroken(pCaster, pEntryId);
        }
    }
}
