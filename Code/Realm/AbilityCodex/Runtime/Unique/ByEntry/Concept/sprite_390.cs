
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class AbsoluteSystem : AbilitySystem
    {
        internal AbsoluteSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 3f + pCtx.Stage * 0.5f);
            bool defend = Random.value < 0.55f;
            if (defend)
            {
                AbilityKit.SelfStatus(pCtx.Caster, "shield", 2.5f);
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center,
                    Mathf.Clamp(pCtx.Entry.Radius * 0.8f, 1.2f, 5.5f), "weakened", 2f);
            }
            else
            {
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center,
                    Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 6f),
                    AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.35f);
            }
            AbilityKit.SelfStatus(pCtx.Caster, "weakened", 3f);
        }
    }
}
