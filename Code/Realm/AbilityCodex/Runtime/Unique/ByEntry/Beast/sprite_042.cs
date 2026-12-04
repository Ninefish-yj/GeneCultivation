using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class StagLeapSystem : AbilitySystem
    {
        internal StagLeapSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.6f, 1.2f, 5f);
            float damage = AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry);
            float dist = pCtx.Target != null && pCtx.Target.isAlive()
                ? Vector2.Distance(pCtx.Caster.current_position, pCtx.Target.current_position)
                : 0f;

            bool shifted = AbilityShift.ShiftForAbility(pCtx.Caster, pCtx.Target, pCtx.Center, pCtx.Entry);
            Vector2 at = shifted ? pCtx.Caster.current_position : pCtx.Center;

            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 3f + pCtx.Stage * 0.8f);
            AbilityKit.SpawnField(pCtx, radius, 1.5f + pCtx.Stage * 0.6f, 0.6f);

            if (dist > 3f)
            {
                // 远跃：借落地的冲势踏在敌人身上
                AbilityKit.AreaDamage(pCtx.Caster, at, radius, damage * 0.12f);
                AbilityKit.AreaStatus(pCtx.Caster, at, radius, "weakened", 2f + pCtx.Stage * 0.4f);
                AbilityKit.Knockback(pCtx.Caster, at, radius, 1.0f);
            }
            else
            {
                // 近跃：轻巧落地，只扬起一阵尘把人推开
                AbilityKit.AreaStatus(pCtx.Caster, at, radius, "slowness", 2f);
                AbilityKit.Knockback(pCtx.Caster, at, radius, 0.8f);
            }

            // 每一跳都压在膝盖上
            AbilityKit.SelfStatus(pCtx.Caster, "slowness", 2f + pCtx.Stage * 0.5f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            Vector2 anchor = AbilityKit.AnchorOf(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.5f, 1.2f, 5f);
            AbilityKit.AreaStatus(pCtx.Caster, anchor, radius, "slowness", 0.9f);
        }
    }
}
