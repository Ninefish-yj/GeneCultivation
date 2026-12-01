
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>裂骨：把骨节拧到不可能的角度，反手绕到敌人背后，一肘砸在要害上。</summary>
    internal sealed class BoneBreakSystem : AbilitySystem
    {
        internal BoneBreakSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.6f, 1.2f, 4f);

            // 真实换位：与敌人对调身位，等于从他背后钻了出来
            bool moved = pCtx.Target != null
                && AbilityShift.Swap(pCtx.Caster, pCtx.Target, AbilityShift.TintOf(pCtx.Entry));
            if (!moved)
                moved = AbilityShift.ShiftForAbility(pCtx.Caster, pCtx.Target, pCtx.Center, pCtx.Entry);

            Vector2 hitAt = pCtx.Target != null ? pCtx.Target.current_position : pCtx.Center;

            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 2.5f + pCtx.Stage * 0.5f);
            AbilityKit.AreaDamage(pCtx.Caster, hitAt, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.16f + pCtx.Stage * 0.05f));
            AbilityKit.AreaStatus(pCtx.Caster, hitAt, radius, "stunned", 1f + pCtx.Stage * 0.3f);

            if (!moved)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 3f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 4f);
        }
    }
}
