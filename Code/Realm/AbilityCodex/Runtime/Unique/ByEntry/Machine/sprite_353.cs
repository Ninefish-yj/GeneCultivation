
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class ForceFieldSystem : AbilitySystem
    {
        internal ForceFieldSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            // 力场：屏障外扩的瞬间把靠近者推出去
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 4.5f + pCtx.Stage * 1.5f);
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.1f, 1.5f, 7f);
            AbilityKit.Knockback(pCtx.Caster, pCtx.Center, radius, 1.8f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 2f);
        }

        internal override float OnStruck(AbilityCastContext pCtx, Actor pAttacker, float pIncomingDamage)
        {
            float reduce = pIncomingDamage > pCtx.Caster.getMaxHealth() * 0.12f ? 0.55f : 0.75f;
            return AbilityStruckKit.Reflect(pCtx, pAttacker, pIncomingDamage, reduce, 0.12f);
        }
    }
}
