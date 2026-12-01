
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class IntersticeSystem : AbilitySystem
    {
        internal IntersticeSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 6f);
            bool hurt = pCtx.Caster.getHealthRatio() < 0.6f;

            // 往空气里一闪，整个人从原地挪进空间夹层，外面的攻击落空
            bool hidden = false;
            try { hidden = AbilityShift.ShiftForAbility(pCtx.Caster, pCtx.Target, pCtx.Center, pCtx.Entry); }
            catch (System.Exception ex) { Code.Core.DSDebug.Verbose("[S175] interstice " + ex.Message); }

            Vector2 at = hidden && pCtx.Caster != null ? pCtx.Caster.current_position : pCtx.Center;

            if (hidden)
            {
                AbilityKit.SelfStatus(pCtx.Caster, "dodge", 5f + pCtx.Stage * 0.8f);
                AbilityKit.SelfStatus(pCtx.Caster, "rage", 2.5f);
                AbilityKit.AreaStatus(pCtx.Caster, at, radius, "slowness", 2.4f);
            }
            else
            {
                // 夹层进不去，只能贴着缝边硬撑：闪避短、还被人看见
                AbilityKit.SelfStatus(pCtx.Caster, "dodge", 2.2f);
                AbilityKit.Knockback(pCtx.Caster, pCtx.Center, radius, 1.2f);
            }

            if (hurt)
            {
                // 里面没有空气：撑得越久越缺氧，出来先喘口气
                AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.04f);
                AbilityKit.SelfStatus(pCtx.Caster, "slowness", 3f);
            }
        }
    }
}
