// ============================================================
// 文件: AbilityCastContext.cs
// 职责: 一次超能施法的只读上下文，由主系统构造、子系统消费。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class AbilityCastContext
    {
        internal readonly Actor Caster;
        internal readonly Actor Target;
        internal readonly Vector2 Center;
        internal readonly AbilityCodexEntry Entry;
        internal readonly AbilitySystem System;
        internal readonly AbilityRuntimeState State;
        internal readonly int Stage;   // 1~3，由主系统解析

        internal AbilityCastContext(Actor pCaster, Actor pTarget, Vector2 pCenter,
            AbilityCodexEntry pEntry, AbilitySystem pSystem, AbilityRuntimeState pState, int pStage)
        {
            Caster = pCaster;
            Target = pTarget;
            Center = pCenter;
            Entry = pEntry;
            System = pSystem;
            State = pState;
            Stage = pStage;
        }
    }
}
