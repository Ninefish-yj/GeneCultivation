
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class TimePrisonSystem : AbilitySystem
    {
        internal TimePrisonSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            // Control 语义：循环牢笼铺场，硬控 + 减速
            AbilityKit.SpawnField(pCtx, radius, 4f + pCtx.Stage * 0.6f, 0.8f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 2f + pCtx.Stage * 0.5f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 3f + pCtx.Stage * 0.5f);
            // 非阶段差异：已在循环中的目标再被拉回一次，额外结算
            if (AbilityKit.ConsumeMark(pCtx, pCtx.Target))
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.12f + pCtx.Stage * 0.04f));
            else
                AbilityKit.Mark(pCtx, pCtx.Target);
            if (pCtx.Stage >= 3) AbilityKit.SelfStatus(pCtx.Caster, "stunned", 1.5f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            Vector2 anchor = AbilityKit.AnchorOf(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.9f, 1.2f, 6f);
            AbilityKit.AreaStatus(pCtx.Caster, anchor, radius, "stunned", 0.8f);
            AbilityKit.AreaDamage(pCtx.Caster, anchor, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.04f);
        }
    }
}
