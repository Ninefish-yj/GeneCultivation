
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class TimeReversalSystem : AbilitySystem
    {
        internal TimeReversalSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float missing = 1f - pCtx.Caster.getHealthRatio();
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            // Heal 语义：把已发生的伤势逆转回来，护盾 + 范围回补
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * (0.1f + missing * 0.25f + pCtx.Stage * 0.02f));
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 5f + pCtx.Stage * 0.8f);
            AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.12f);
            // 非阶段差异：濒死者逆转幅度更大，并获得短暂闪避
            if (missing > 0.55f)
                AbilityKit.SelfStatus(pCtx.Caster, "dodge", 2.5f);
            if (pCtx.Stage >= 3) AbilityKit.SelfStatus(pCtx.Caster, "slowness", 3f);
        }

        internal override float OnStruck(AbilityCastContext pCtx, Actor pAttacker, float pIncomingDamage)
        {
            // "仿佛从未发生"：致命一击被逆转
            return AbilityStruckKit.NegateLethal(pCtx, pIncomingDamage, 22f, 0.18f);
        }
    }
}
