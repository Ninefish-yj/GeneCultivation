
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class AbsoluteDefenseSystem : AbilitySystem
    {
        internal AbsoluteDefenseSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            // 伤得越重，球壳收得越死（非阶段分支）
            bool hurt = pCtx.Caster.getHealthRatio() < 0.55f;

            AbilityKit.SelfStatus(pCtx.Caster, "shield", (hurt ? 10f : 7.5f) + pCtx.Stage);
            AbilityKit.SpawnField(pCtx, radius, 2.5f + pCtx.Stage * 0.3f, 1f);

            // 球壳闭合时把贴上来的人弹开
            AbilityKit.Knockback(pCtx.Caster, pCtx.Center, radius, hurt ? 2.2f : 1.5f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 2f);

            if (hurt)
                AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.05f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "rage", 3.5f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            Vector2 anchor = AbilityKit.AnchorOf(pCtx);
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 1f);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, anchor, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), "slowness", 1f);
        }

        internal override float OnStruck(AbilityCastContext pCtx, Actor pAttacker, float pIncomingDamage)
        {
            // 球里没有出口：撑不住的那一刻，这一击会被整个空间球吃掉
            float negate = AbilityStruckKit.NegateLethal(pCtx, pIncomingDamage, 18f, 0.04f);
            if (negate <= 0f) return 0f;
            return AbilityStruckKit.Reflect(pCtx, pAttacker, pIncomingDamage, 0.68f, 0.06f);
        }
    }
}
