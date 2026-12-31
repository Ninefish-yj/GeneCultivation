using System;

namespace Code.Realm.AbilityCodex
{
    /// <summary>OnPrepare 否决原因归类：纯判定，不含文案与上报通道。</summary>
    public enum PrepareRejectReason
    {
        /// <summary>钩子返回 false：施法条件不足。</summary>
        ConditionsNotMet = 0,

        /// <summary>钩子抛出异常：准备失败，按否决施法处理（异常由调用方上报，不得静默吞掉）。</summary>
        PrepareFailed = 1,
    }

    /// <summary>
    /// 施放前准备钩子（OnPrepare）的纯判定闸：把「钩子返回值 / 异常」折算成是否放行。
    /// 纯规则，不触碰 Actor / UnityEngine / 上报通道，可直接单测；
    /// 异常路径与 false 返回值同样否决——不扣费、不进入释放 / 蓄力流程。
    /// </summary>
    public static class AbilityPrepareGate
    {
        /// <summary>
        /// 判定结果：<see cref="Reject"/> 时 <see cref="Reason"/> 给出失败归类，供调用方映射玩家可见提示并上报异常。
        /// </summary>
        public sealed class Verdict
        {
            public bool Reject;
            public PrepareRejectReason? Reason;

            public static Verdict Continue => new Verdict { Reject = false, Reason = null };
        }

        /// <summary>
        /// 判定 OnPrepare 结果。
        /// </summary>
        /// <param name="pPrepareResult">钩子正常返回值（钩子未调用时传 false）。</param>
        /// <param name="pPrepareError">钩子抛出的异常；非 null 即按准备失败否决。</param>
        public static Verdict Evaluate(bool pPrepareResult, Exception pPrepareError)
        {
            if (pPrepareError != null)
                return new Verdict { Reject = true, Reason = PrepareRejectReason.PrepareFailed };
            if (!pPrepareResult)
                return new Verdict { Reject = true, Reason = PrepareRejectReason.ConditionsNotMet };
            return Verdict.Continue;
        }
    }
}
