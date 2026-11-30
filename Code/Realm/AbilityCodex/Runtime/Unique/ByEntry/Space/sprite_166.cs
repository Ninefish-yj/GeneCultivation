
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class BlinkSystem : AbilitySystem
    {
        internal BlinkSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);

            bool shifted = false;
            try { shifted = AbilityShift.ShiftForAbility(pCtx.Caster, pCtx.Target, pCtx.Center, pCtx.Entry); }
            catch (System.Exception ex) { Code.Core.DSDebug.Verbose("[S166] blink " + ex.Message); }

            Vector2 at = shifted && pCtx.Caster != null ? pCtx.Caster.current_position : pCtx.Center;
            AbilityKit.AreaDamage(pCtx.Caster, at, radius * 0.85f, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.16f);

            if (shifted)
            {
                // 跳过空间后落点周遭的人会被错位的空气带歪
                AbilityKit.SelfStatus(pCtx.Caster, "dodge", 1.6f + pCtx.Stage * 0.3f);
                AbilityKit.AreaStatus(pCtx.Caster, at, radius * 0.8f, "slowness", 1.8f);
            }
            else
            {
                // 落点被实心挡住：闪现没成，只能把近身的人推开再找落脚处
                AbilityKit.Knockback(pCtx.Caster, pCtx.Center, radius, 1.4f);
                AbilityKit.SelfStatus(pCtx.Caster, "dodge", 0.9f);
            }

            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, at, radius, "stunned", 0.9f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "slowness", 2.5f);
        }
    }
}
