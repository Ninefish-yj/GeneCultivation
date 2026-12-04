
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>巨盾：体表拱起厚重角质，正面箭雨全钉在盾上；背面仍是空门。</summary>
    internal sealed class LivingShieldSystem : AbilitySystem
    {
        internal LivingShieldSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.9f, 1.2f, 6f);
            float hard = 6f + pCtx.Stage * 1.5f;

            AbilityKit.SelfStatus(pCtx.Caster, "shield", hard);
            AbilityKit.SelfStatus(pCtx.Caster, "slowness", 3f + pCtx.Stage * 1.2f);
            AbilityKit.SpawnField(pCtx, radius, hard * 0.7f, 1f);

            // 箭钉在盾上折了士气：近处的人越打越虚
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 2f + pCtx.Stage * 0.5f);
            AbilityKit.Knockback(pCtx.Caster, pCtx.Center, radius * 0.8f, 1.2f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            Vector2 anchor = AbilityKit.AnchorOf(pCtx);
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 1.5f);
            AbilityKit.AreaStatus(pCtx.Caster, anchor,
                Mathf.Clamp(pCtx.Entry.Radius * 0.9f, 1.2f, 6f), "slowness", 0.8f);
        }

        internal override float OnStruck(AbilityCastContext pCtx, Actor pAttacker, float pIncomingDamage)
        {
            return AbilityStruckKit.Reflect(pCtx, pAttacker, pIncomingDamage, 0.70f, 0.25f);
        }
    }
}
