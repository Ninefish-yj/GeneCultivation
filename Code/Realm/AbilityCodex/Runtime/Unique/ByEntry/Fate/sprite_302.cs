
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class KarmaSystem : AbilitySystem
    {
        internal KarmaSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            float power = AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry);
            bool repaid = AbilityKit.ConsumeMark(pCtx, pCtx.Target);
            if (!repaid)
            {
                // 先"看"因果：标记旧事，暂不报应。
                AbilityKit.Mark(pCtx, pCtx.Target);
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 2.5f);
                return;
            }
            // 旧账现前：定身并结算。
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, power * (0.16f + pCtx.Stage * 0.05f));
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.2f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 3f);
            if (pCtx.Stage >= 3)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "poisoned", 4f);
        }
    }
}
