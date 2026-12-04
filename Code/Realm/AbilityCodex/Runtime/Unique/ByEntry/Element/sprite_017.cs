
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class FrostFlowerSystem : AbilitySystem
    {
        internal FrostFlowerSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * (1.05f + pCtx.Stage * 0.04f), 1.2f, 9f);
            float damage = AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry);

            AbilityKit.SpawnField(pCtx, radius, 3.5f + pCtx.Stage, 1f);

            // 花期短暂：先埋一朵花苞，等它完全绽放才冻得住其下的一切。
            if (AbilityKit.ConsumeMark(pCtx, pCtx.Target))
            {
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "frozen", 2f + pCtx.Stage * 0.3f);
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, damage * 0.16f);
            }
            else
            {
                AbilityKit.Mark(pCtx, pCtx.Target);
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 2f);
            }

            // 寒意顺着经络回流，冻僵他的指尖
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "slowness", 6f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            Vector2 anchor = AbilityKit.AnchorOf(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.05f, 1.2f, 9f);
            AbilityKit.AreaStatus(pCtx.Caster, anchor, radius, "frozen", 0.9f);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaDamage(pCtx.Caster, anchor, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.04f);
        }
    }
}
