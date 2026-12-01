
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class TouchOfDeathSystem : AbilitySystem
    {
        internal TouchOfDeathSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.55f, 1.2f, 4f);
            // 一触即死取决于目标还剩多少命，而不是他自己的修为高低
            bool nearDeath = pCtx.Target != null && pCtx.Target.getHealthRatio() < 0.3f;
            float damage = AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (nearDeath ? 0.5f : 0.16f) * (1f + pCtx.Stage * 0.1f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, damage);
            if (nearDeath)
            {
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 2f);
                AbilityKit.Mark(pCtx, pCtx.Target);
            }
            else
            {
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 3f);
            }
            // 以命换命：触完自己也元气大伤
            AbilityKit.SelfStatus(pCtx.Caster, "weakened", 2f + pCtx.Stage);
        }
    }
}
