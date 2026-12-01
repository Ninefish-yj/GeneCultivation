
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class TouchReadSystem : AbilitySystem
    {
        internal TouchReadSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.8f, 1.2f, 6f);
            bool hasTarget = pCtx.Target != null && pCtx.Target.isAlive();

            // 第一段：摸到什么就记住什么，记忆本身就是一条可以拽回来的线。
            bool read = hasTarget && AbilityKit.ConsumeMark(pCtx, pCtx.Target);
            if (hasTarget && !read) AbilityKit.Mark(pCtx, pCtx.Target);

            // 读得越多，他越清楚自己身上那些旧伤该怎么补。
            float insight = 1f - pCtx.Caster.getHealthRatio();
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * (0.03f + insight * 0.05f));
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 2.5f);

            if (!read) return;

            // 第二段：读出对方最近的经历，他的动作已经被"预读"过一步。
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 3f + pCtx.Stage * 0.5f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.16f);
        }
    }
}
