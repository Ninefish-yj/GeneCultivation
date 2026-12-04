
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class WheelOfDestinySystem : AbilitySystem
    {
        internal WheelOfDestinySystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.1f, 1.5f, 8f);
            AbilityKit.SpawnField(pCtx, radius, 3f + pCtx.Stage, 1f);
            // 轮子先"停住"全场，保证这一转一定控得住。
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, RootedStatusResolver.Derive(pCtx.Entry, "ds_rooted"), 1.4f);
            int roll = Random.Range(0, 3);
            if (roll == 0)
            {
                // 转出杀机。
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                    AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.16f);
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.4f);
            }
            else if (roll == 1)
            {
                // 转出生机。
                AbilityKit.SelfStatus(pCtx.Caster, "shield", 3f);
                AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center, radius, pCtx.Caster.getMaxHealth() * 0.04f);
            }
            else
            {
                // 转出错位。
                AbilityKit.Knockback(pCtx.Caster, pCtx.Center, radius, 1.8f);
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 3f);
            }
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            Vector2 anchor = AbilityKit.AnchorOf(pCtx);
            AbilityKit.AreaStatus(pCtx.Caster, anchor, Mathf.Clamp(pCtx.Entry.Radius, 1.4f, 7f), "slowness", 0.9f);
        }
    }
}
