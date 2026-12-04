
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class WorldTreeSystem : AbilitySystem
    {
        internal WorldTreeSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * (1.35f + pCtx.Stage * 0.12f), 2f, 9.5f);
            float missing = 1f - pCtx.Caster.getHealthRatio();
            // 通天巨树整棵立起来，是实打实召出的东西
            Code.Realm.Prototype.SummonEngine.TrySummon(pCtx.Caster, pCtx.Target, pCtx.Entry,
                pCtx.Stage, pCtx.Center);
            // 树荫铺成一片持续治愈的领域
            AbilityKit.SpawnField(pCtx, radius, 7f, 1f, true);
            AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.14f + missing * 0.08f));
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 5f + pCtx.Stage);
            if (pCtx.Stage >= 3)
                // 召唤耗尽生命力，用后几乎枯竭
                AbilityKit.SelfStatus(pCtx.Caster, "slowness", 6f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            Vector2 anchor = AbilityKit.AnchorOf(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.3f, 2f, 9.5f);
            AbilityKit.AreaHeal(pCtx.Caster, anchor, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.08f);
            if (pCtx.Stage >= 2)
                // 根须从地下探出，缠住树荫下的敌人
                AbilityKit.AreaStatus(pCtx.Caster, anchor, radius, RootedStatusResolver.Derive(pCtx.Entry, "ds_rooted"), 1f);
        }
    }
}
