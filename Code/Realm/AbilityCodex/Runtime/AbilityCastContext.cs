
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
        internal readonly int Stage;
        internal readonly TechniqueId Technique;
        internal readonly CodexSkill TechniqueSkill;

        internal AbilityCastContext(Actor pCaster, Actor pTarget, Vector2 pCenter,
            AbilityCodexEntry pEntry, AbilitySystem pSystem, AbilityRuntimeState pState, int pStage,
            TechniqueId pTechnique = TechniqueId.None, CodexSkill pTechniqueSkill = null)
        {
            Caster = pCaster;
            Target = pTarget;
            Center = pCenter;
            Entry = pEntry;
            System = pSystem;
            State = pState;
            Stage = pStage;
            Technique = pTechnique;
            TechniqueSkill = pTechniqueSkill;
        }
    }
}
