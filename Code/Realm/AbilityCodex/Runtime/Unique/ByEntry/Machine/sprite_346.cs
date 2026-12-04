
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class ClockworkSystem : AbilitySystem
    {
        internal ClockworkSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            // 发条：上紧后不停手，场里的发条机关持续补刀
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 4f + pCtx.Stage);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 2f + pCtx.Stage * 0.4f);
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.7f, 1.2f, 5f);
            AbilityKit.SpawnField(pCtx, radius, 2.5f + pCtx.Stage * 0.5f, 0.6f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            Vector2 anchor = AbilityKit.AnchorOf(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.7f, 1.2f, 5f);
            AbilityKit.AreaDamage(pCtx.Caster, anchor, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.05f);
            if (pCtx.Target != null)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Target.current_position, 2f, "slowness", 1f);
        }
    }
}
