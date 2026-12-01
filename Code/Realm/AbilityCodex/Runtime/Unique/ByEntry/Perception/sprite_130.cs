
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class SoulXRaySystem : AbilitySystem
    {
        internal SoulXRaySystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.85f, 1.2f, 6f);
            bool hasTarget = pCtx.Target != null && pCtx.Target.isAlive();

            // 直视灵魂：外壳之下的东西全部暴露。
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 5f + pCtx.Stage * 0.6f);

            // 第一段：先记住这个灵魂的样子，善恶有据可循。
            bool seen = hasTarget && AbilityKit.ConsumeMark(pCtx, pCtx.Target);
            if (hasTarget && !seen) AbilityKit.Mark(pCtx, pCtx.Target);

            // 看清了本心，他自己的心神反而安定一分。
            float calm = 1f - pCtx.Caster.getHealthRatio();
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * (0.03f + calm * 0.04f));
            if (!seen) return;

            // 第二段：灵魂被看透的人，连闪避的念头都藏不住。
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.28f + pCtx.Stage * 0.04f));
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.2f);
        }
    }
}
