
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class S163System : AbilitySystem
    {
        internal S163System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.15f, 1.6f, 8f);
            AbilityKit.SpawnField(pCtx, radius, 3.5f + pCtx.Stage, 0.9f);
            Code.Realm.Prototype.SummonEngine.TrySummon(pCtx.Caster, pCtx.Target, pCtx.Entry, pCtx.Stage, pCtx.Center, "ghost");
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 4f + pCtx.Stage * 1.2f);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 2.5f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 6f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.4f, 7f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.03f);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 0.9f);
        }
    }
}
