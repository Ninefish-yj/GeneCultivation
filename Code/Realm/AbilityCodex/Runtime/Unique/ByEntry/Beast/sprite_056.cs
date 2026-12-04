using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class WebTrapSystem : AbilitySystem
    {
        internal WebTrapSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.95f, 1.4f, 8f);
            float damage = AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry);
            float dist = pCtx.Target != null && pCtx.Target.isAlive()
                ? Vector2.Distance(pCtx.Caster.current_position, pCtx.Target.current_position)
                : 99f;

            AbilityKit.SpawnField(pCtx, radius, 5f + pCtx.Stage, 1f);

            if (dist < 2.5f)
            {
                // 踩在网心：越挣越紧，直接被粘死当场
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, RootedStatusResolver.Derive(pCtx.Entry, "ds_rooted"), 2f + pCtx.Stage * 0.5f);
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.5f);
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, damage * 0.1f);
            }
            else
            {
                // 只是蹚到网边：粘住脚踝，挣脱得费些力气
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, RootedStatusResolver.Derive(pCtx.Entry, "ds_rooted"), 1f + pCtx.Stage * 0.3f);
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 2f + pCtx.Stage);
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 2f);
            }

            // 织网抽干他的体力，收网后手一直在抖
            AbilityKit.SelfStatus(pCtx.Caster, "slowness", 2f + pCtx.Stage * 0.5f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            Vector2 anchor = AbilityKit.AnchorOf(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.95f, 1.4f, 8f);
            AbilityKit.AreaStatus(pCtx.Caster, anchor, radius, "slowness", 1f);
            AbilityKit.AreaDamage(pCtx.Caster, anchor, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.03f);
        }
    }
}
