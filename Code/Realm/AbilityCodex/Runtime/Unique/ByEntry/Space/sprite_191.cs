
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class RecallSystem : AbilitySystem
    {
        internal RecallSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.7f, 1.2f, 5f);
            bool recalled = pCtx.Target != null && pCtx.Target.isAlive()
                && AbilityKit.ConsumeMark(pCtx, pCtx.Target);

            if (recalled)
            {
                // 之前留过印记：心念一动，身体被硬拽回印记处
                bool back = false;
                try { back = AbilityShift.ShiftForAbility(pCtx.Caster, pCtx.Target, pCtx.Center, pCtx.Entry); }
                catch (System.Exception ex) { Code.Core.DSDebug.Verbose("[S191] recall " + ex.Message); }

                Vector2 at = back && pCtx.Caster != null ? pCtx.Caster.current_position : pCtx.Center;
                AbilityKit.AreaDamage(pCtx.Caster, at, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.16f);
                AbilityKit.Knockback(pCtx.Caster, at, radius, 1.5f);
                AbilityKit.SelfStatus(pCtx.Caster, "dodge", 3.5f);
                AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.08f);
                // 强行挪动身体：落地晕一阵
                AbilityKit.SelfStatus(pCtx.Caster, back ? "slowness" : "weakened", 2.4f);
            }
            else
            {
                // 还没留过印记：先把印记钉在此处，顺便把近身的人拖慢
                if (pCtx.Target != null && pCtx.Target.isAlive()) AbilityKit.Mark(pCtx, pCtx.Target);
                AbilityKit.SpawnField(pCtx, radius, 3f, 1f);
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 2.5f);
                AbilityKit.SelfStatus(pCtx.Caster, "dodge", 2f);
            }

            if (pCtx.Stage >= 3)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1f);
        }
    }
}
