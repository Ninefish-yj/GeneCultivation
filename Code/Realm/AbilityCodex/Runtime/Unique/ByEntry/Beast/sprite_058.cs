using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class WhaleBreathSystem : AbilitySystem
    {
        internal WhaleBreathSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.8f, 1.2f, 6f);
            float hp = pCtx.Caster.getHealthRatio();

            AbilityKit.SelfStatus(pCtx.Caster, "shield", 6f + pCtx.Stage * 2f);
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.04f);
            // 一口长息喷出去，把围上来的人整个推开
            AbilityKit.Knockback(pCtx.Caster, pCtx.Center, radius, 2.0f + pCtx.Stage * 0.2f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 2f + pCtx.Stage * 0.5f);

            if (hp > 0.6f)
                // 气足：憋得住，胸口那口气顶着他不退
                AbilityKit.SelfStatus(pCtx.Caster, "rage", 2f + pCtx.Stage);
            else
                // 气短：肺里火辣辣，撑不了太久
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 2.5f + pCtx.Stage * 0.5f);
        }
    }
}
