
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class S193System : AbilitySystem
    {
        internal S193System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.SpawnField(pCtx, radius, 3f + pCtx.Stage, 1f);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 2.5f);
            try { AbilityShift.ScrambleInRadius(pCtx.Caster, pCtx.Center, radius); }
            catch (System.Exception ex) { Code.Core.DSDebug.Verbose("[S193] scramble " + ex.Message); }
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.2f);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 3f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "stunned", 1.5f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center,
                Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), "slowness", 1f);
        }
    }
}
