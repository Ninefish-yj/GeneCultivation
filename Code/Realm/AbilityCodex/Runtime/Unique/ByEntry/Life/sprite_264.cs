
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class GenesisSystem : AbilitySystem
    {
        internal GenesisSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * (1.05f + pCtx.Stage * 0.1f), 1.2f, 7.5f);
            float missing = 1f - pCtx.Caster.getHealthRatio();
            // 分出自己的一部分命，泥塑木偶就活了
            Code.Realm.Prototype.SummonEngine.TrySummon(pCtx.Caster, pCtx.Target, pCtx.Entry,
                pCtx.Stage, pCtx.Center);
            // 造物落地的地方，土里立刻泛起生气
            AbilityKit.SpawnField(pCtx, radius, 5f + pCtx.Stage * 0.5f, 1f, true);
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * (0.02f + missing * 0.04f));
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.08f + pCtx.Stage * 0.03f));
            if (pCtx.Stage >= 2)
                // 造物初生时的震荡，让周围的人都站不稳
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 2f + pCtx.Stage * 0.5f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            Vector2 anchor = AbilityKit.AnchorOf(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.05f, 1.2f, 7.5f);
            AbilityKit.AreaDamage(pCtx.Caster, anchor, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.05f);
            if (pCtx.Stage >= 2)
                AbilityKit.SelfStatus(pCtx.Caster, "rage", 1f);
        }
    }
}
