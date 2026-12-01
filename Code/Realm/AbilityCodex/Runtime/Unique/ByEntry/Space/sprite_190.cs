
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class CoordinatePinSystem : AbilitySystem
    {
        internal CoordinatePinSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            bool hasTarget = pCtx.Target != null && pCtx.Target.isAlive();

            if (!hasTarget)
            {
                // 没东西可钉：先在自己脚下立一道坐标，等人靠近
                AbilityKit.SpawnField(pCtx, radius, 4f, 1f);
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 2f);
                AbilityKit.SelfStatus(pCtx.Caster, "dodge", 1.2f);
                return;
            }

            if (!AbilityKit.ConsumeMark(pCtx, pCtx.Target))
            {
                // 第一次：在目标身上钉下空间坐标，此后多远都能定位
                AbilityKit.Mark(pCtx, pCtx.Target);
                AbilityKit.SpawnField(pCtx, radius, 4f, 1f);
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Target.current_position, radius, "slowness", 3f);
                AbilityKit.SelfStatus(pCtx.Caster, "dodge", 1.2f);
                return;
            }

            // 第二次：顺着坐标直接挪到目标身侧，钉住的这点被拽实
            bool jumped = false;
            try { jumped = AbilityShift.ShiftForAbility(pCtx.Caster, pCtx.Target, pCtx.Center, pCtx.Entry); }
            catch (System.Exception ex) { Code.Core.DSDebug.Verbose("[S190] coordinate pin " + ex.Message); }

            Vector2 at = pCtx.Target.current_position;
            AbilityKit.AreaDamage(pCtx.Caster, at, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.14f);
            AbilityKit.AreaStatus(pCtx.Caster, at, radius, "stunned", 1.2f);
            AbilityKit.Knockback(pCtx.Caster, at, radius, 1.4f);

            // 钉住别人的坐标，自己的感知也被拴着
            AbilityKit.SelfStatus(pCtx.Caster, jumped ? "slowness" : "weakened", 2.2f);
        }
    }
}
