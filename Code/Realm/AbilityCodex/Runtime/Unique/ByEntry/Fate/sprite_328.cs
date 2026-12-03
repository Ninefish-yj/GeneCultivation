
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class ScaleOfFateSystem : AbilitySystem
    {
        internal ScaleOfFateSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.9f, 1.2f, 6f);
            float mine = pCtx.Caster.getHealthRatio();
            float theirs = pCtx.Target != null && pCtx.Target.isAlive() ? pCtx.Target.getHealthRatio() : 0.5f;
            // 秤盘落下，双方先被定住，再论轻重。
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.2f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, RootedStatusResolver.Derive(pCtx.Entry, "ds_rooted"), 1f);
            if (mine + 0.08f * pCtx.Stage >= theirs)
            {
                // 重者胜：那一端沉了下去。
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                    AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.20f);
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 4f);
            }
            else
            {
                // 轻者败：他得先把自己的分量补回来。
                AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.05f);
                AbilityKit.SelfStatus(pCtx.Caster, "shield", 3f);
            }
        }
    }
}
