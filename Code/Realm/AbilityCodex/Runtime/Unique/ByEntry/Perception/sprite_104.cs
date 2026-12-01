
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class MicroSightSystem : AbilitySystem
    {
        internal MicroSightSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.55f, 1.2f, 5f);
            bool hasTarget = pCtx.Target != null && pCtx.Target.isAlive();

            // 第一段：把视野缩到一根毛发那么细，先看清再动手。
            bool focused = hasTarget && AbilityKit.ConsumeMark(pCtx, pCtx.Target);
            if (hasTarget && !focused) AbilityKit.Mark(pCtx, pCtx.Target);

            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 1.4f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 2.5f + pCtx.Stage * 0.4f);
            // 看准了才出手，省下的力气补回自己身上。
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.025f);

            if (!focused) return;

            // 第二段：细到极处的视野直接落到肌理缝隙上。
            float seam = hasTarget && pCtx.Target.getHealthRatio() < 0.6f ? 1.35f : 1f;
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.24f * seam);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slow", 2f);
        }
    }
}
