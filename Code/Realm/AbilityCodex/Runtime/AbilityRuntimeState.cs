// ============================================================
// 文件: AbilityRuntimeState.cs
// 职责: 每（单位 × 子系统）一份运行时状态，隔离各单位的独立机制数据。
// 说明: 首期只统计施法次数与时间；P3 再扩展力场/标记/层数。
// ============================================================

using System.Collections.Generic;

namespace Code.Realm.AbilityCodex
{
    internal sealed class AbilityRuntimeState
    {
        internal int CastCount;
        internal float LastCastAt;

        private static readonly Dictionary<long, Dictionary<string, AbilityRuntimeState>> ByActor =
            new Dictionary<long, Dictionary<string, AbilityRuntimeState>>();

        internal static AbilityRuntimeState Of(Actor pActor, string pSystemId)
        {
            if (pActor == null || string.IsNullOrEmpty(pSystemId)) return null;
            long actorId = pActor.getID();
            Dictionary<string, AbilityRuntimeState> perSystem;
            if (!ByActor.TryGetValue(actorId, out perSystem))
            {
                perSystem = new Dictionary<string, AbilityRuntimeState>();
                ByActor[actorId] = perSystem;
            }
            AbilityRuntimeState state;
            if (!perSystem.TryGetValue(pSystemId, out state))
            {
                state = new AbilityRuntimeState();
                perSystem[pSystemId] = state;
            }
            return state;
        }
    }
}
