
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class SilentBurstSystem : AbilitySystem
    {
        internal SilentBurstSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 8f);
            float damage = AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry);

            // 静爆要"引爆"一个已经存在的压差：先攥拳压住空气，第二下才炸。
            if (!AbilityKit.ConsumeMark(pCtx, pCtx.Target))
            {
                AbilityKit.Mark(pCtx, pCtx.Target);
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius * 0.8f, "slowness", 2f);
                return;
            }

            float wide = Mathf.Clamp(radius * (1.1f + pCtx.Stage * 0.1f), 1.2f, 9f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, wide, damage * (0.28f + pCtx.Stage * 0.06f));
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, wide, "stunned", 1.5f + pCtx.Stage * 0.5f);

            // 看不见的波把人掀翻——这一条没有声音，只有位移
            int thrown = AbilityKit.Knockback(pCtx.Caster, pCtx.Center, wide, 2.2f);
            if (thrown > 0)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, wide, "weakened", 2.5f);

            // 每一次静爆都短暂夺走他的听觉
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "stunned", 1f);
        }
    }
}
