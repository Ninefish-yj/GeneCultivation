using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class SilkCocoonSystem : AbilitySystem
    {
        internal SilkCocoonSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.7f, 1.2f, 5f);
            float hp = pCtx.Caster.getHealthRatio();
            float maxHp = pCtx.Caster.getMaxHealth();
            // 撑不住了才把茧结厚，把最后一点时间用来自愈
            bool deepCocoon = hp < 0.5f;

            AbilityKit.SelfStatus(pCtx.Caster, "shield", 5f + pCtx.Stage * 1.5f + (deepCocoon ? 2f : 0f));
            AbilityKit.SelfHeal(pCtx.Caster, maxHp * ((deepCocoon ? 0.09f : 0.05f) + pCtx.Stage * 0.02f));
            AbilityKit.SpawnField(pCtx, radius, 4f + pCtx.Stage, 1.2f);

            if (deepCocoon)
            {
                // 厚茧护到极致，但也把自己封在里面，一动不能动
                AbilityKit.SelfStatus(pCtx.Caster, "stunned", 2f);
            }
            else
            {
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 2f + pCtx.Stage);
            }
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            Vector2 anchor = AbilityKit.AnchorOf(pCtx);
            // 茧内缓慢恢复
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.01f);
            AbilityKit.AreaStatus(pCtx.Caster, anchor,
                Mathf.Clamp(pCtx.Entry.Radius * 0.7f, 1.2f, 5f), "slowness", 1.2f);
        }
    }
}
