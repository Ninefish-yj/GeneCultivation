
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class PhaseSystem : AbilitySystem
    {
        internal PhaseSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.9f, 1.2f, 6f);

            // 穿墙：空间系穿行无视墙体，真的从墙这一头移到另一头
            bool phased = false;
            try { phased = AbilityShift.ShiftForAbility(pCtx.Caster, pCtx.Target, pCtx.Center, pCtx.Entry); }
            catch (System.Exception ex) { Code.Core.DSDebug.Verbose("[S169] phase " + ex.Message); }

            Vector2 at = phased && pCtx.Caster != null ? pCtx.Caster.current_position : pCtx.Center;
            AbilityKit.SpawnField(pCtx, radius, 3f, 1f);
            AbilityKit.AreaDamage(pCtx.Caster, at, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.12f);

            if (phased)
            {
                // 与墙"融合"过的身体最脆，但最难被打中
                AbilityKit.SelfStatus(pCtx.Caster, "dodge", 2.8f + pCtx.Stage * 0.4f);
                AbilityKit.AreaStatus(pCtx.Caster, at, radius * 0.85f, "slowness", 2f);
            }
            else
            {
                // 墙太厚，卡在半途：把身周的人挤开，重新凝实
                AbilityKit.Knockback(pCtx.Caster, pCtx.Center, radius, 1.6f);
                AbilityKit.SelfStatus(pCtx.Caster, "slowness", 2.4f);
            }

            if (pCtx.Stage >= 3)
                AbilityKit.AreaStatus(pCtx.Caster, at, radius, "stunned", 1.2f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            Vector2 anchor = AbilityKit.AnchorOf(pCtx);
            // 穿墙时墙里残留的空间碎屑持续割伤附近的人
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.9f, 1.2f, 6f);
            AbilityKit.AreaDamage(pCtx.Caster, anchor, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.04f);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, anchor, radius, "weakened", 1f);
        }
    }
}
