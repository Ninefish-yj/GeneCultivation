
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class AbilityRuntimeState
    {
        internal int CastCount;
        internal float LastCastAt;
        internal float LastFxAt;     // 受击特效节流（每单位每能力独立）
        internal float LastNegateAt; // 免死冷却（每单位每能力独立）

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
