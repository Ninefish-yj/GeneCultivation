
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class AllSeeingInstantSystem : AbilitySystem
    {
        internal AllSeeingInstantSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.15f, 1.4f, 8f);
            float missing = 1f - pCtx.Caster.getHealthRatio();

            // 一瞬之内洞悉全场，最直接的收益是"什么都躲得开"。
            AbilityKit.SpawnField(pCtx, radius, 2f + pCtx.Stage * 0.4f, 0.8f);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 1.5f + pCtx.Stage * 0.4f);

            // 看懂了自己身上的伤，顺手把最要命的那处按住。
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * (0.03f + missing * 0.05f));

            // 信息过载时反而无法行动：清醒的人被灌得发懵，虚弱的人先被逼出狠劲。
            if (missing > 0.55f)
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                    AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.14f);
            else
                AbilityKit.SelfStatus(pCtx.Caster, "stunned", 0.8f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            Vector2 anchor = AbilityKit.AnchorOf(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.1f, 1.4f, 7f);
            AbilityKit.AreaDamage(pCtx.Caster, anchor, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.05f);
            AbilityKit.AreaStatus(pCtx.Caster, anchor, radius, "weakened", 1f);
        }
    }
}
