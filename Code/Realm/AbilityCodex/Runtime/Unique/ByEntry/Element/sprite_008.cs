
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class FurnaceHeartSystem : AbilitySystem
    {
        internal FurnaceHeartSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float missing = 1f - pCtx.Caster.getHealthRatio();
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.8f, 1.2f, 7f);
            float damage = AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry);

            // 温度与情绪挂钩：越平静越凉，越愤怒越炽。
            AbilityKit.SelfStatus(pCtx.Caster, "rage", Mathf.Clamp(3f + missing * 4f + pCtx.Stage, 2f, 9f));
            AbilityKit.SpawnField(pCtx, radius, 2.5f + pCtx.Stage * 0.6f, 1f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "burning", 3f + pCtx.Stage);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, damage * (0.08f + missing * 0.12f));

            // 怒到极处炉火炸开，把近处的人掀倒
            if (missing > 0.5f)
                AbilityKit.Knockback(pCtx.Caster, pCtx.Center, radius * 1.3f, 2.0f);

            // 烧的是心事，越烧越空
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "burning", 4f);
        }
    }
}
