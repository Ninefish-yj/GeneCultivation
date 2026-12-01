
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class HearSoulSystem : AbilitySystem
    {
        internal HearSoulSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            // 听魂的实质是往目标身上留下可被追索的魂记
            AbilityKit.Mark(pCtx, pCtx.Target);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 3f + pCtx.Stage);
            // 贴近尸体时残念直接冲进脑海，远处只能远远听个大概
            if (pCtx.Target != null && Vector2.Distance(pCtx.Caster.current_position, pCtx.Target.current_position) < 3f)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1f);
            else
                AbilityKit.SelfStatus(pCtx.Caster, "dodge", 2f);
            if (pCtx.Stage >= 2)
                AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.04f);
        }
    }
}
