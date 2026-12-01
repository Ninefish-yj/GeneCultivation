
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>骨刺：骨针从皮肉里顶出来，既当兵器又当甲，扎得近身者站不住。</summary>
    internal sealed class BoneSpikeSystem : AbilitySystem
    {
        internal BoneSpikeSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.8f + (pCtx.Stage >= 2 ? 0.6f : 0f), 1.2f, 7f);

            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.22f + pCtx.Stage * 0.05f));
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 3f + pCtx.Stage);
            AbilityKit.Knockback(pCtx.Caster, pCtx.Center, radius, 1f + pCtx.Stage * 0.25f);

            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.2f + pCtx.Stage * 0.4f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "slowness", 4f);
        }

        internal override float OnStruck(AbilityCastContext pCtx, Actor pAttacker, float pIncomingDamage)
        {
            return AbilityStruckKit.Reflect(pCtx, pAttacker, pIncomingDamage, 0.85f, 0.20f);
        }
    }
}
