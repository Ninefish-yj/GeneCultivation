
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class AbilityRuntimeState
    {
        internal int CastCount;
        internal float LastCastAt;
        internal float LastNegateAt; // 免死冷却（每单位每能力独立）
        internal float LastPassiveAt; // 途径被动触发冷却（每单位每能力独立）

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

        /// <summary>余温只在窗口内有效：超窗的旧标记直接作废，避免隔很久的一次命中触发复燃。</summary>
        internal bool ConsumeMarkWithin(long pVictimId, float pWindow)
        {
            float at;
            if (!_marks.TryGetValue(pVictimId, out at)) return false;
            _marks.Remove(pVictimId);
            return Time.realtimeSinceStartup - at <= pWindow;
        }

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
