
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class LieDetectorSystem : AbilitySystem
    {
        internal LieDetectorSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.05f, 1.2f, 8f);
            bool hasTarget = pCtx.Target != null && pCtx.Target.isAlive();

            // 第一段：把这一片空间变成"听得见谎"的地方。
            bool caught = hasTarget && AbilityKit.ConsumeMark(pCtx, pCtx.Target);
            if (hasTarget && !caught) AbilityKit.Mark(pCtx, pCtx.Target);

            AbilityKit.SpawnField(pCtx, radius, 4f + pCtx.Stage * 0.5f, 1f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 3.5f + pCtx.Stage * 0.4f);

            if (!caught) return;

            // 第二段：那一句"失拍"被抓住，谎言当场断在喉咙里。
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.4f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.18f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            Vector2 anchor = AbilityKit.AnchorOf(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.05f, 1.2f, 8f);
            AbilityKit.AreaStatus(pCtx.Caster, anchor, radius, "weakened", 1f);
            AbilityKit.AreaDamage(pCtx.Caster, anchor, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.02f);
        }
    }
}
