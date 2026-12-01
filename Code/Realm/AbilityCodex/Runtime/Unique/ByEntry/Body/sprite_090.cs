using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>换心：把心脏与致命伤对换，刀口出现在无关紧要处；心跳从此乱了套。</summary>
    internal sealed class HeartSwapSystem : AbilitySystem
    {
        internal HeartSwapSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float missing = 1f - pCtx.Caster.getHealthRatio();
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.6f, 1.2f, 4f);

            AbilityKit.SelfHeal(pCtx.Caster,
                pCtx.Caster.getMaxHealth() * (0.10f + missing * 0.20f + pCtx.Stage * 0.02f));
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 4f + pCtx.Stage * 1.5f);
            AbilityKit.SelfStatus(pCtx.Caster, "slowness", 3f + pCtx.Stage);

            // 伤势换得出去，也推得到对手身上
            if (pCtx.Target != null)
            {
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Target.current_position, radius,
                    AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.10f);
                AbilityKit.Mark(pCtx, pCtx.Target);
            }

            // 心跳乱得厉害时整个人都在抖（血量分支，非 Stage）
            if (missing > 0.6f)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 6f);
        }

        internal override float OnStruck(AbilityCastContext pCtx, Actor pAttacker, float pIncomingDamage)
        {
            return AbilityStruckKit.NegateLethal(pCtx, pIncomingDamage, 22f - pCtx.Stage * 2f, 0.10f);
        }
    }
}
