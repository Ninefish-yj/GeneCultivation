
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class DislocationSystem : AbilitySystem
    {
        internal DislocationSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.85f, 1.2f, 6f);
            bool marked = AbilityKit.ConsumeMark(pCtx, pCtx.Target);
            if (!marked)
            {
                // 先钉住目标的空间锚点，下一次才能把它"拆错位"
                AbilityKit.Mark(pCtx, pCtx.Target);
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 2f);
                AbilityKit.SelfStatus(pCtx.Caster, "dodge", 1f);
                return;
            }

            // 锚点被拆开的一瞬，目标身上的一块空间被挪到了别处：位置真的会乱
            int scattered = 0;
            try { scattered = AbilityShift.ScrambleInRadius(pCtx.Caster, pCtx.Center, radius); }
            catch (System.Exception ex) { Code.Core.DSDebug.Verbose("[S180] dislocation " + ex.Message); }

            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 4f + pCtx.Stage * 0.5f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.22f);

            if (scattered == 0)
            {
                // 周围没人可错位：只剩自己身上的错位感
                AbilityKit.SelfStatus(pCtx.Caster, "slowness", 2.4f);
            }
            if (pCtx.Stage >= 3)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1f);
        }
    }
}
