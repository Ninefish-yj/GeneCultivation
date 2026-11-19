// ============================================================
// 文件: AbilityRuntimeState.cs
// 职责: 每（单位 × 子系统）一份运行时状态，隔离各单位的独立机制数据。
// ============================================================

using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class AbilityRuntimeState
    {
        internal int CastCount;
        internal float LastCastAt;

        private readonly Dictionary<long, float> _marks = new Dictionary<long, float>();

        internal void Mark(long pVictimId)
        {
            _marks[pVictimId] = Time.realtimeSinceStartup;
        }

        internal bool HasMark(long pVictimId)
        {
            return _marks.ContainsKey(pVictimId);
        }

        internal bool ConsumeMark(long pVictimId)
        {
            return _marks.Remove(pVictimId);
        }

        // 参考蛊真人模组的缓存生命周期：按单位对象弱引用，单位被回收时状态自动释放；
        // 避免旧世界单位的 id 在新世界复用后继承错误的施法计数/印记。
        private static ConditionalWeakTable<Actor, Dictionary<string, AbilityRuntimeState>> ByActor =
            new ConditionalWeakTable<Actor, Dictionary<string, AbilityRuntimeState>>();

        internal static void Reset()
        {
            ByActor = new ConditionalWeakTable<Actor, Dictionary<string, AbilityRuntimeState>>();
        }

        internal static AbilityRuntimeState Of(Actor pActor, string pSystemId)
        {
            if (pActor == null || string.IsNullOrEmpty(pSystemId)) return null;
            Dictionary<string, AbilityRuntimeState> perSystem = ByActor.GetOrCreateValue(pActor);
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
