using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>百会：肩、肘、膝一齐发难，四面八方都是落点；用完全是肌肉的酸胀。</summary>
    internal sealed class HundredMeetingsSystem : AbilitySystem
    {
        internal HundredMeetingsSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.5f, 8f);
            float damage = AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry);

            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, damage * (0.14f + pCtx.Stage * 0.04f));

            // 这一记落在肩、肘还是膝上，对手只能各凭运气
            int limb = UnityEngine.Random.Range(0, 3);
            if (limb == 0)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.2f + pCtx.Stage * 0.3f);
            else if (limb == 1)
                AbilityKit.Knockback(pCtx.Caster, pCtx.Center, radius, 2f + pCtx.Stage * 0.3f);
            else
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 3f + pCtx.Stage * 0.4f);

            if (pCtx.Stage >= 2)
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius * 0.6f, damage * 0.08f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 6f);
        }
    }
}
