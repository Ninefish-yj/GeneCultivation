
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class TelekinesisSystem : AbilitySystem
    {
        internal TelekinesisSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.8f, 1.2f, 6f);
            bool hasTarget = pCtx.Target != null && pCtx.Target.isAlive();
            if (!hasTarget)
            {
                // 没有可抓的东西：只把周围的碎物掀开，替自己清场
                AbilityKit.Knockback(pCtx.Caster, pCtx.Center, radius, 1.2f);
                AbilityKit.SelfStatus(pCtx.Caster, "dodge", 1.2f);
                return;
            }

            if (!AbilityKit.ConsumeMark(pCtx, pCtx.Target))
            {
                // 先以意念锁住那件东西（钉下坐标），下一次才拽得动
                AbilityKit.Mark(pCtx, pCtx.Target);
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 2f);
                AbilityKit.SelfStatus(pCtx.Caster, "dodge", 1.2f);
                return;
            }

            // 锁定完成：把远处的东西与自己对调，它落进掌心，中间那段空间被省掉
            Vector2 hand = pCtx.Caster.current_position;
            bool swapped = false;
            try { swapped = AbilityShift.Swap(pCtx.Caster, pCtx.Target, AbilityShift.TintOf(pCtx.Entry)); }
            catch (System.Exception ex) { Code.Core.DSDebug.Verbose("[S168] telekinesis " + ex.Message); }

            Vector2 at = swapped ? hand : pCtx.Center;
            AbilityKit.AreaDamage(pCtx.Caster, at, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.24f);
            AbilityKit.AreaStatus(pCtx.Caster, at, radius, "stunned", 1f);
            AbilityKit.Knockback(pCtx.Caster, at, radius * 0.9f, 1.5f);

            // 隔空搬运耗神：手臂像真提了重物
            AbilityKit.SelfStatus(pCtx.Caster, swapped ? "slowness" : "weakened", 1.6f + pCtx.Stage * 0.3f);
        }
    }
}
