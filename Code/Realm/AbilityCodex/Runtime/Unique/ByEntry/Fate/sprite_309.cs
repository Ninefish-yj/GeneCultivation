
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class DieOfFateSystem : AbilitySystem
    {
        internal DieOfFateSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            int roll = Random.Range(1, 7);
            float scale = (0.8f + roll * 0.22f) * (0.7f + pCtx.Stage * 0.15f);
            float radius = Mathf.Clamp(pCtx.Entry.Radius * (0.8f + roll * 0.05f), 1.2f, 8f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.18f * scale);
            if (roll >= 5)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.5f);
            // 点数低时反震回来，把自己也推离原位。
            if (roll <= 2)
                AbilityKit.Knockback(pCtx.Caster, pCtx.Center, radius, 1.2f);
            if (pCtx.Stage >= 3 && roll == 1)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 5f);
        }
    }
}
