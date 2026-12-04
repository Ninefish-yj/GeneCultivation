
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class FlowerGuardSystem : AbilitySystem
    {
        internal FlowerGuardSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.05f, 1.2f, 7f);
            // 花是从地里长出来的活物，不是幻影
            Code.Realm.Prototype.SummonEngine.TrySummon(pCtx.Caster, pCtx.Target, pCtx.Entry,
                pCtx.Stage, pCtx.Center);
            // 巨花护在身侧，靠近的先被花藤卷住
            AbilityKit.SpawnField(pCtx, radius, 4f + pCtx.Stage, 1f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.4f + pCtx.Stage * 0.3f);
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 3f + pCtx.Stage);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            Vector2 anchor = AbilityKit.AnchorOf(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            // 咬合：贴在花身边的人持续掉血
            AbilityKit.AreaDamage(pCtx.Caster, anchor, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.06f);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, anchor, radius, "slowness", 1f);
        }
    }
}
