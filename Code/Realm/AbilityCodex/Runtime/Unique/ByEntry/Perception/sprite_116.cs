
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class FarSightSystem : AbilitySystem
    {
        internal FarSightSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.4f, 1.6f, 9f);
            bool hasTarget = pCtx.Target != null && pCtx.Target.isAlive();

            // 视线铺到地平线尽头，整片地界都成了自己的视野。
            AbilityKit.SpawnField(pCtx, radius, 3.5f + pCtx.Stage * 0.5f, 1f);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 1.5f + pCtx.Stage * 0.3f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 2f);

            // 第一段：远处那个人被"框"住，跑多远都在框里。
            bool aimed = hasTarget && AbilityKit.ConsumeMark(pCtx, pCtx.Target);
            if (hasTarget && !aimed) AbilityKit.Mark(pCtx, pCtx.Target);
            if (!aimed) return;

            // 第二段：框住之后，距离不再是他的掩护。
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.24f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius * 0.8f, "slowness", 3f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            Vector2 anchor = AbilityKit.AnchorOf(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.2f, 1.4f, 8f);
            AbilityKit.AreaDamage(pCtx.Caster, anchor, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.03f);
            AbilityKit.AreaStatus(pCtx.Caster, anchor, radius, "weakened", 0.8f);
        }
    }
}
