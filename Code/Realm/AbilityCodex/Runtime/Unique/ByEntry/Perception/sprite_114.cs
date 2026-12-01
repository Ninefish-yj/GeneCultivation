
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class SilentStepSystem : AbilitySystem
    {
        internal SilentStepSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 5f);

            // 脚步声被抹掉的同时，人也已经不在原处了。
            bool slipped = false;
            try { slipped = AbilityShift.ShiftForAbility(pCtx.Caster, pCtx.Target, pCtx.Center, pCtx.Entry); }
            catch (System.Exception ex) { Code.Core.DSDebug.Verbose("[S114] shift " + ex.Message); }
            if (!slipped)
                AbilityShift.ScrambleInRadius(pCtx.Caster, pCtx.Center, radius * 0.6f);

            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 3.5f + pCtx.Stage * 0.7f);
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 2f);

            // 抹除踪迹要全神贯注，越虚弱越漏得干净。
            float focus = 1f - pCtx.Caster.getHealthRatio();
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius * 0.7f, "slowness", 1.5f + focus * 1.5f);
            if (focus > 0.6f)
                AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.03f);
        }
    }
}
