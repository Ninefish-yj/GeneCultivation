
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class ResonanceSystem : AbilitySystem
    {
        internal ResonanceSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.5f, 7f);

            // 共鸣是"听"，最先落下的是情绪的场。
            AbilityKit.SpawnField(pCtx, radius, 3.5f + pCtx.Stage * 0.5f, 1f);

            // 听懂同伴的情绪，就能把那股情绪安抚回去。
            AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center, radius, pCtx.Caster.getMaxHealth() * 0.05f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 2.5f);

            // 情绪洪流冲垮他自己时，反而激出一层护体。
            if (pCtx.Caster.getHealthRatio() < 0.5f)
                AbilityKit.SelfStatus(pCtx.Caster, "shield", 3f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            Vector2 anchor = AbilityKit.AnchorOf(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.5f, 7f);
            AbilityKit.AreaHeal(pCtx.Caster, anchor, radius, pCtx.Caster.getMaxHealth() * 0.008f);
            AbilityKit.AreaStatus(pCtx.Caster, anchor, radius, "slow", 1f);
        }
    }
}
