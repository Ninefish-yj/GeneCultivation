
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>缩骨：吸气缩身钻进拳头大的孔洞，再从另一侧探出来。</summary>
    internal sealed class BoneShrinkSystem : AbilitySystem
    {
        internal BoneShrinkSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.75f, 1.2f, 5f);

            // 真实位移：钻进缝里换个位置
            bool shifted = AbilityShift.ShiftForAbility(pCtx.Caster, pCtx.Target, pCtx.Center, pCtx.Entry);
            Vector2 at = shifted ? pCtx.Caster.current_position : pCtx.Center;

            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 4f + pCtx.Stage * 0.8f);
            AbilityKit.AreaStatus(pCtx.Caster, at, radius, "slowness", 1.5f + pCtx.Stage * 0.3f);

            if (shifted)
            {
                AbilityKit.AreaDamage(pCtx.Caster, at, radius,
                    AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.10f + pCtx.Stage * 0.03f));
                AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.02f);
            }
            else
            {
                // 钻不进去，内脏被压得喘不上气
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 3f + pCtx.Stage * 0.5f);
            }
        }
    }
}
