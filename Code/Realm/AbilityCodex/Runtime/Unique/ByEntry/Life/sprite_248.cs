
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class GroupHealSystem : AbilitySystem
    {
        internal GroupHealSystem(AbilityCodexEntry pEntry) : base(pEntry) { }
        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.5f, 7f);
            // 张开双臂，绿光如水波一层层推开
            AbilityKit.SpawnField(pCtx, radius, 4f + pCtx.Stage, 1f, true);
            AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.14f);
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 3f + pCtx.Stage);
            if (pCtx.Target != null && pCtx.Target.isAlive() && pCtx.Target != pCtx.Caster)
                // 有人倒在哪，光就往哪边多铺一层
                AbilityKit.AreaHeal(pCtx.Caster, pCtx.Target.current_position, 2.6f,
                    AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.10f);
            else
                // 没有伤员时把余下的光收回自身
                AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.04f);
            if (pCtx.Stage >= 3)
                // 救一片人的代价：自己也快站不住了
                AbilityKit.SelfStatus(pCtx.Caster, "slowness", 4f);
        }
        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            Vector2 anchor = AbilityKit.AnchorOf(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.5f, 7f);
            AbilityKit.AreaHeal(pCtx.Caster, anchor, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.05f + pCtx.Stage * 0.02f));
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, anchor, radius, "weakened", 1f);
        }
    }
}
