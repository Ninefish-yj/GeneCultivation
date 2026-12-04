
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class MuddyFlowSystem : AbilitySystem
    {
        internal MuddyFlowSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * (1f + pCtx.Stage * 0.05f), 1.2f, 9f);
            float damage = AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry);

            // 探手入河一搅，清水翻成泥浆：水里的敌人什么都看不清。
            AbilityKit.SpawnField(pCtx, radius, 4f + pCtx.Stage, 0.9f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 3f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 2.5f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, damage * 0.06f);
            // 搅浑时谁也瞄不准他，包括他自己
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 2f);

            // 浊流同样灌进他的七窍
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 6f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            Vector2 anchor = AbilityKit.AnchorOf(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 9f);
            AbilityKit.AreaStatus(pCtx.Caster, anchor, radius, "slowness", 1.2f);
            AbilityKit.AreaStatus(pCtx.Caster, anchor, radius, "weakened", 1.5f);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaDamage(pCtx.Caster, anchor, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.03f);
        }
    }
}
