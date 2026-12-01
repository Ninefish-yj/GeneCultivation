using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class SimianArmSystem : AbilitySystem
    {
        internal SimianArmSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.85f, 1.2f, 7f);
            float damage = AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry);
            bool caught = AbilityKit.ConsumeMark(pCtx, pCtx.Target);
            float dist = pCtx.Target != null && pCtx.Target.isAlive()
                ? Vector2.Distance(pCtx.Caster.current_position, pCtx.Target.current_position)
                : 99f;

            // 手臂再长也有尽头：够不着的只能先记下位置
            if (dist > 5.5f)
            {
                AbilityKit.Mark(pCtx, pCtx.Target);
                AbilityKit.SelfStatus(pCtx.Caster, "slowness", 2f);
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 1.5f);
                return;
            }

            // 一把攥住衣领，把人从远处拽到面前
            AbilityShift.Swap(pCtx.Caster, pCtx.Target, AbilityShift.TintOf(pCtx.Entry));
            Vector2 grabbedAt = pCtx.Target != null && pCtx.Target.isAlive()
                ? pCtx.Target.current_position
                : pCtx.Center;
            AbilityKit.AreaDamage(pCtx.Caster, grabbedAt, radius,
                damage * (0.17f + pCtx.Stage * 0.03f + (caught ? 0.07f : 0f)));
            AbilityKit.AreaStatus(pCtx.Caster, grabbedAt, radius, "stunned", 1.2f + pCtx.Stage * 0.25f);

            // 伸长时血液逆流，双臂麻得端不住杯子
            AbilityKit.SelfStatus(pCtx.Caster, "slowness", 2f + pCtx.Stage);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 6f);
        }
    }
}
