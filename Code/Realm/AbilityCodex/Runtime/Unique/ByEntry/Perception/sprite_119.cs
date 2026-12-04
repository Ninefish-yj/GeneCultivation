
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class SensoryDeprivationSystem : AbilitySystem
    {
        internal SensoryDeprivationSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            string status = AbilityKit.SafeStatus(pCtx.Entry.StatusId);
            if (status == "shield" || status == "rage" || status == "dodge") status = null;

            // 切断一种感官，黑暗与寂静会在这片区域里持续一小会儿。
            AbilityKit.SpawnField(pCtx, radius, 3f + pCtx.Stage * 0.4f, 1f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, status ?? "stunned", 2f + pCtx.Stage * 0.7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 3f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 2.5f + pCtx.Stage * 0.5f);

            // 剥夺他人感官，自己对应的那一种也会跟着迟钝。
            if (pCtx.Caster.getHealthRatio() < 0.5f)
                AbilityKit.SelfStatus(pCtx.Caster, "slowness", 2f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            Vector2 anchor = AbilityKit.AnchorOf(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, anchor, radius, "slowness", 1f);
            AbilityKit.AreaDamage(pCtx.Caster, anchor, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.02f);
        }
    }
}
