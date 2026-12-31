using System;

namespace Code.Combat
{
    /// <summary>
    /// 受控状态判定纯规则（不依赖 Actor / WorldBox，供单测直接复用）。
    /// 判定口径与 <see cref="Code.Core.DSStatusManager.STATUS_ROOTED"/> 对齐：
    /// 定身（ds_rooted 前缀）、眩晕（stun 子串）、冰冻（frozen 子串）视为受控状态。
    /// </summary>
    public static class StatusControlRules
    {
        /// <summary>定身状态 id，与 DSStatusManager.STATUS_ROOTED 保持一致。</summary>
        public const string RootedStatusId = "ds_rooted";

        /// <summary>判断状态 id 是否属于受控状态（定身 / 眩晕 / 冰冻）。</summary>
        public static bool IsControlStatus(string pID)
        {
            if (string.IsNullOrEmpty(pID)) return false;
            return pID.StartsWith(RootedStatusId, StringComparison.Ordinal)
                || pID.IndexOf("stun", StringComparison.OrdinalIgnoreCase) >= 0
                || pID.IndexOf("frozen", StringComparison.OrdinalIgnoreCase) >= 0;
        }
    }
}
