
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class MistVeilSystem : AbilitySystem
    {
        internal MistVeilSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.95f, 1.2f, 8f);

            // 雾靠他的呼吸维持：气息越稳雾越持久，喘起来雾就散了。
            float breath = pCtx.Caster.getHealthRatio();
            AbilityKit.SelfStatus(pCtx.Caster, "dodge",
                Mathf.Max(2.5f, Mathf.Max(2f, pCtx.Entry.Duration) * (0.55f + breath * 0.65f)) + pCtx.Stage);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 2f + pCtx.Stage * 0.4f);
            // 雾靠呼吸维持，得一直吐着才在
            AbilityKit.SpawnField(pCtx, radius * 0.7f, 3f + pCtx.Stage * 0.5f, 1.2f);

            if (pCtx.Stage >= 2)
                AbilityKit.Mark(pCtx, pCtx.Target);
            // 屏息过久缺氧，动弹都慢
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 5f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            Vector2 anchor = AbilityKit.AnchorOf(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.95f, 1.2f, 8f);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 0.8f);
            AbilityKit.AreaStatus(pCtx.Caster, anchor, radius, "slowness", 0.8f);
        }
    }
}
