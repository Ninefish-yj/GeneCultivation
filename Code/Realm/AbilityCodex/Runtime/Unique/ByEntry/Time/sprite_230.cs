
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class EndOfTimeSystem : AbilitySystem
    {
        internal EndOfTimeSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.8f + pCtx.Stage * 0.3f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 6f + pCtx.Stage);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 4f + pCtx.Stage * 0.5f);
            // 非阶段差异：意志薄弱（已受创）者会彻底坠入虚无
            if (pCtx.Target != null && pCtx.Target.isAlive() && pCtx.Target.getHealthRatio() < 0.5f)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "poisoned", 3f);
            if (pCtx.Stage >= 3) AbilityKit.SelfStatus(pCtx.Caster, "stunned", 1.5f);
        }
    }
}
