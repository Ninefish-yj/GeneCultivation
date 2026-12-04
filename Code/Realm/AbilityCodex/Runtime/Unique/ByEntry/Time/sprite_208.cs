
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class CountdownSystem : AbilitySystem
    {
        internal CountdownSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            // Dot 语义：无论阶段都铺下倒计时场，由 OnTick 真正结算时间冲击
            AbilityKit.SpawnField(pCtx, radius, 3f + pCtx.Stage * 0.5f, 0.8f);
            if (AbilityKit.ConsumeMark(pCtx, pCtx.Target))
            {
                // 归零引爆：时间冲击定身
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.2f + pCtx.Stage * 0.08f));
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.4f + pCtx.Stage * 0.4f);
            }
            else
            {
                AbilityKit.Mark(pCtx, pCtx.Target);
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 3f + pCtx.Stage);
            }
            if (pCtx.Stage >= 3) AbilityKit.SelfStatus(pCtx.Caster, "stunned", 1.2f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            Vector2 anchor = AbilityKit.AnchorOf(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.8f, 1.2f, 6f);
            AbilityKit.AreaDamage(pCtx.Caster, anchor, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.05f);
            AbilityKit.AreaStatus(pCtx.Caster, anchor, radius, "slowness", 1f);
        }
    }
}
