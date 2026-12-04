
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class CageSystem : AbilitySystem
    {
        internal CageSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.5f, 7f);
            bool locked = pCtx.Target != null && pCtx.Target.isAlive()
                && Vector2.Distance(pCtx.Caster.current_position, pCtx.Target.current_position) <= radius;

            AbilityKit.SpawnField(pCtx, radius, 4f + pCtx.Stage, 1f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.5f + pCtx.Stage * 0.4f);
            // 笼壁合围的一瞬把里面的人顶向笼壁，撞上就动不了
            AbilityKit.Knockback(pCtx.Caster, pCtx.Center, radius, locked ? 1.6f : 0.9f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.12f);

            if (!locked)
            {
                // 空笼：白费力气，构建囚笼的消耗压在自己身上
                AbilityKit.SelfStatus(pCtx.Caster, "slowness", 3f);
            }
            if (pCtx.Stage >= 3)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "frozen", 1f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            Vector2 anchor = AbilityKit.AnchorOf(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.5f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, anchor, radius, "stunned", 0.8f);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaDamage(pCtx.Caster, anchor, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.025f);
        }
    }
}
