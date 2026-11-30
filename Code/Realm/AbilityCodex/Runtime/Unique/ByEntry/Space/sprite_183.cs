
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class S183System : AbilitySystem
    {
        internal S183System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.9f, 1.2f, 6.5f);
            bool hasTarget = pCtx.Target != null && pCtx.Target.isAlive();
            float gap = hasTarget
                ? Vector2.Distance(pCtx.Caster.current_position, pCtx.Target.current_position)
                : 99f;
            bool far = gap > 4.5f;

            Vector2 from = pCtx.Caster.current_position;
            bool warped = false;
            try { warped = AbilityShift.ShiftForAbility(pCtx.Caster, pCtx.Target, pCtx.Center, pCtx.Entry); }
            catch (System.Exception ex) { Code.Core.DSDebug.Verbose("[S183] warp " + ex.Message); }

            Vector2 at = warped && pCtx.Caster != null ? pCtx.Caster.current_position : pCtx.Center;

            // 起跳点塌成一小块乱流，把还站在那里的人掀开
            AbilityKit.Knockback(pCtx.Caster, from, radius, 1.3f);
            AbilityKit.AreaDamage(pCtx.Caster, at, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.18f);

            if (far && warped)
            {
                // 长距离跃迁：落点周围的空间被撞得发麻，一圈人被压住
                AbilityKit.AreaStatus(pCtx.Caster, at, radius, "stunned", 1.4f);
                // 他自己也几乎失去意识
                AbilityKit.SelfStatus(pCtx.Caster, "slowness", 3.6f);
            }
            else
            {
                // 短距跃迁：收得干净，只留一道闪光
                AbilityKit.SelfStatus(pCtx.Caster, "dodge", 3f);
                AbilityKit.AreaStatus(pCtx.Caster, at, radius, "slowness", 2.5f);
            }

            if (pCtx.Stage >= 3)
                AbilityKit.AreaDamage(pCtx.Caster, at, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.1f);
        }
    }
}
