
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class EternalYearsSystem : AbilitySystem
    {
        internal EternalYearsSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float missing = 1f - pCtx.Caster.getHealthRatio();
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            // Shield 语义：把存在锚定在永恒一刻，护盾 + 回补
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 5f + pCtx.Stage * 2f);
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * (0.03f + pCtx.Stage * 0.01f));
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 2.5f + pCtx.Stage * 0.4f);
            // 非阶段差异：濒死时锚定更深，额外获得闪避窗口
            if (missing > 0.45f)
                AbilityKit.SelfStatus(pCtx.Caster, "dodge", 2.5f);
            if (pCtx.Stage >= 3) AbilityKit.SelfStatus(pCtx.Caster, "slowness", 6f);
        }

        internal override float OnStruck(AbilityCastContext pCtx, Actor pAttacker, float pIncomingDamage)
        {
            // "不老不死"：致命一击被永恒锚定抵消
            return AbilityStruckKit.NegateLethal(pCtx, pIncomingDamage, 25f, 0.15f);
        }
    }
}
