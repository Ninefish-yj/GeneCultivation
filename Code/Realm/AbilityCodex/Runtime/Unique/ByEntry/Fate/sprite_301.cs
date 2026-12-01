
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class WagerSystem : AbilitySystem
    {
        internal WagerSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            float power = AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry);
            bool win = Random.value < 0.45f + pCtx.Stage * 0.1f;
            if (win)
            {
                // 赌赢：押中目标，标记"注定"。
                AbilityKit.SelfStatus(pCtx.Caster, "rage", 3f + pCtx.Stage);
                AbilityKit.Mark(pCtx, pCtx.Target);
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, power * 0.14f);
            }
            else
            {
                // 赌输：被命运掀翻，真的被推开。
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 3f);
                AbilityKit.Knockback(pCtx.Caster, pCtx.Center, radius, 1.4f);
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 2f);
            }
            if (pCtx.Stage >= 3)
                AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.03f);
        }
    }
}
