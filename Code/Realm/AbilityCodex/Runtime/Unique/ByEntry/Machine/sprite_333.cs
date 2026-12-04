
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class OverclockSystem : AbilitySystem
    {
        internal OverclockSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            // 过载：把自身脉冲频率推到极限，短时间内高频多段输出
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 3f + pCtx.Stage * 1.3f);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 1.8f + pCtx.Stage * 0.4f);
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.9f, 1.2f, 5.5f);
            AbilityKit.SpawnField(pCtx, radius, 1.8f + pCtx.Stage * 0.35f, 0.32f);
            if (pCtx.Caster.getHealthRatio() < 0.45f)
                AbilityKit.SelfStatus(pCtx.Caster, "rage", 1.5f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            Vector2 anchor = AbilityKit.AnchorOf(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.9f, 1.2f, 5.5f);
            float rate = pCtx.Caster.getHealthRatio() < 0.45f ? 0.055f : 0.032f;
            AbilityKit.AreaDamage(pCtx.Caster, anchor, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * rate);
        }
    }
}
