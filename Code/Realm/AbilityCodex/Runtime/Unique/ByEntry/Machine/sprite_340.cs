
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class DisassembleSystem : AbilitySystem
    {
        internal DisassembleSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            // 拆解：对已锁定的结构弱点补一刀，残血目标直接解体
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.7f, 1.2f, 5f);
            bool armed = pCtx.Target != null && AbilityKit.ConsumeMark(pCtx, pCtx.Target);
            if (pCtx.Target != null)
                AbilityKit.Mark(pCtx, pCtx.Target);
            bool weak = pCtx.Target != null && pCtx.Target.getHealthRatio() < 0.4f;
            float dmg = AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (weak ? 0.42f : 0.2f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, dmg);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.3f);
            if (armed)
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Target.current_position, 2f, dmg * 0.5f);
        }
    }
}
