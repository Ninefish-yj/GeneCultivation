
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class DestinedDeathSystem : AbilitySystem
    {
        internal DestinedDeathSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.7f, 1.2f, 5f);
            float theirs = pCtx.Target != null && pCtx.Target.isAlive() ? pCtx.Target.getHealthRatio() : 0.5f;
            // 命数已尽者，命运本身就会成为凶器。
            bool doomed = theirs < 0.4f;
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (doomed ? 0.42f : 0.14f) * pCtx.Stage);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", doomed ? 2f : 0.8f);
            if (doomed)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "poisoned", 4f);
            else
                // 命数未尽，只能先记下，留待下次。
                AbilityKit.Mark(pCtx, pCtx.Target);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 5f);
        }
    }
}
