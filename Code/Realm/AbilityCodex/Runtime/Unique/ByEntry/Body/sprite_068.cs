
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>轻身：身体失去重量，踏风掠行，掠过之处把人带得东倒西歪。</summary>
    internal sealed class LightBodySystem : AbilitySystem
    {
        internal LightBodySystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.8f, 1.2f, 4.5f);

            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 2.5f + pCtx.Stage * 0.7f);

            // 真实位移：借风起步，落点取决于有没有目标可借力
            bool launched = AbilityShift.ShiftForAbility(pCtx.Caster, pCtx.Target, pCtx.Center, pCtx.Entry);
            Vector2 at = launched ? pCtx.Caster.current_position : pCtx.Center;

            AbilityKit.Knockback(pCtx.Caster, at, radius, 1.0f + pCtx.Stage * 0.2f);
            AbilityKit.AreaStatus(pCtx.Caster, at, radius, "slowness", 1.5f + pCtx.Stage * 0.4f);

            if (!launched)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 2f);
        }
    }
}
