
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class NamingSystem : AbilitySystem
    {
        internal NamingSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.8f, 1.2f, 6f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 4f + pCtx.Stage * 0.5f);
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 2f);

            if (pCtx.Target != null)
            {
                Vector2 at = pCtx.Target.current_position;
                AbilityKit.AreaDamage(pCtx.Caster, at, Mathf.Max(1.4f, radius * 0.7f),
                    AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.08f);
            }
            else
            {
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 2f);
            }
        }
    }
}
