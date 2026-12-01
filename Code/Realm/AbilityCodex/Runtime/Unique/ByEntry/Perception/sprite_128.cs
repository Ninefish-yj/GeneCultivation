
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class DestinySightSystem : AbilitySystem
    {
        internal DestinySightSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            bool hasTarget = pCtx.Target != null && pCtx.Target.isAlive();

            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 3f + pCtx.Stage * 0.6f);

            // 第一段：把对方步伐的"轨"提前看住。
            bool traced = hasTarget && AbilityKit.ConsumeMark(pCtx, pCtx.Target);
            if (hasTarget && !traced) AbilityKit.Mark(pCtx, pCtx.Target);

            // 看见落点就直接站到那儿去——这才是命轨视真正值钱的地方。
            bool placed = false;
            if (hasTarget)
            {
                try { placed = AbilityShift.ShiftForAbility(pCtx.Caster, pCtx.Target, pCtx.Center, pCtx.Entry); }
                catch (System.Exception ex) { Code.Core.DSDebug.Verbose("[S128] shift " + ex.Message); }
            }
            if (!placed) AbilityKit.SelfStatus(pCtx.Caster, "rage", 2f + pCtx.Stage * 0.4f);

            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 3f);
            if (!traced) return;

            // 第二段：他走到的地方，刀已经等在那里。
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.2f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1f);
        }
    }
}
