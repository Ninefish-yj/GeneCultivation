
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class BrimstoneSystem : AbilitySystem
    {
        internal BrimstoneSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.9f, 1.2f, 7f);
            float damage = AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry);

            // 带硫的黄焰：烧的时候疼，火熄了伤口还在滋滋不愈——所以是持续伤害。
            AbilityKit.SpawnField(pCtx, radius, 3f + pCtx.Stage * 0.6f, 0.9f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "burning", 3f + pCtx.Stage);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "poisoned", 4f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, damage * 0.14f);

            // 黄焰炸开的一瞬把人推离火心
            if (pCtx.Stage >= 2)
                AbilityKit.Knockback(pCtx.Caster, pCtx.Center, radius, 1.2f);
            // 硫烟日积月累损伤他的呼吸道
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "poisoned", 6f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            Vector2 anchor = AbilityKit.AnchorOf(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.9f, 1.2f, 7f);
            AbilityKit.AreaDamage(pCtx.Caster, anchor, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.05f);
            AbilityKit.AreaStatus(pCtx.Caster, anchor, radius, "burning", 1.2f);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, anchor, radius, "poisoned", 1.6f);
        }
    }
}
