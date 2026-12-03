
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class FateRewriteSystem : AbilitySystem
    {
        internal FateRewriteSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.7f, 1.2f, 5f);
            float power = AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry);
            bool rewritten = AbilityKit.ConsumeMark(pCtx, pCtx.Target);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", rewritten ? 2.2f : 1.2f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, RootedStatusResolver.Derive(pCtx.Entry, "ds_rooted"), 1.2f);
            if (!rewritten)
            {
                // 第一层：先刻下可被改写的命格。
                AbilityKit.Mark(pCtx, pCtx.Target);
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, power * 0.08f);
                return;
            }
            // 命格已刻好，这一刀把"今晚获胜"改成"今晚败亡"。
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, power * 0.22f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 6f);
        }
    }
}
