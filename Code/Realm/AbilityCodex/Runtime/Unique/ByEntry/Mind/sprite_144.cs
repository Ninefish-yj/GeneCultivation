using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class EuphoriaSystem : AbilitySystem
    {
        internal EuphoriaSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            // 气血充盈者飘得最高，冲得最猛
            bool reckless = pCtx.Target != null && pCtx.Target.isAlive()
                && pCtx.Target.getHealthRatio() > 0.7f;

            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "rage", 3f + pCtx.Stage);
            // 亢奋时判断力崩坏，破绽比平时更大
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 3f + pCtx.Stage * 0.8f);
            // 让敌人飘起来，自己也跟着飘
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 3f + pCtx.Stage);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 1.5f + pCtx.Stage * 0.3f);

            if (reckless)
            {
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                    AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.14f + pCtx.Stage * 0.04f));
            }
            else
            {
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 3f);
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1f);
            }

            // 亢奋到脚下发飘，连站稳都难
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius * 0.8f, "slowness", 4f + pCtx.Stage);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "slowness", 5f);
        }
    }
}
