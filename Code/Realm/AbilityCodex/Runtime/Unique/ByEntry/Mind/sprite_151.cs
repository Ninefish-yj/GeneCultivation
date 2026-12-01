using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class MindLinkSystem : AbilitySystem
    {
        internal MindLinkSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.1f, 1.4f, 8f);
            float damage = AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry);
            // 再次落到同一个目标身上，链接才真正结成
            bool linked = AbilityKit.ConsumeMark(pCtx, pCtx.Target);

            if (!linked)
            {
                AbilityKit.Mark(pCtx, pCtx.Target);
                // 先铺一层浅链接，把同伴的伤分走一部分
                AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center, radius, damage * 0.10f);
                AbilityKit.SelfStatus(pCtx.Caster, "slowness", 1.5f);
                if (pCtx.Stage >= 2)
                    AbilityKit.SelfStatus(pCtx.Caster, "shield", 3f);
                return;
            }

            AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center, radius, damage * (0.16f + pCtx.Stage * 0.03f));
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * (0.04f + pCtx.Stage * 0.015f));
            // 共享感知：能提前看到对方的动作
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 2f + pCtx.Stage * 0.6f);

            // 链得太远会断——自己贴过去把线接上（真实位移）
            if (pCtx.Target != null && pCtx.Target.isAlive())
            {
                float dist = Vector2.Distance(pCtx.Caster.current_position, pCtx.Target.current_position);
                if (dist > 4f)
                    AbilityShift.ShiftForAbility(pCtx.Caster, pCtx.Target, pCtx.Center, pCtx.Entry);
            }

            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 3f + pCtx.Stage);
            if (pCtx.Stage >= 3)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius * 0.8f, "stunned", 1.2f);
        }
    }
}
