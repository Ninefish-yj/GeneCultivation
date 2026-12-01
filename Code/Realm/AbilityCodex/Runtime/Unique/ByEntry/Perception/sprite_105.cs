
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class WallSightSystem : AbilitySystem
    {
        internal WallSightSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            bool hasTarget = pCtx.Target != null && pCtx.Target.isAlive();

            // 第一段：视线先穿过去，把墙后那个人记住。
            bool peeked = hasTarget && AbilityKit.ConsumeMark(pCtx, pCtx.Target);
            if (hasTarget && !peeked) AbilityKit.Mark(pCtx, pCtx.Target);

            // 看到墙后埋伏的位置，就有底气直接挪过去贴住他。
            bool shifted = false;
            try { shifted = AbilityShift.ShiftForAbility(pCtx.Caster, pCtx.Target, pCtx.Center, pCtx.Entry); }
            catch (System.Exception ex) { Code.Core.DSDebug.Verbose("[S105] shift " + ex.Message); }
            if (!shifted) AbilityShift.ScrambleInRadius(pCtx.Caster, pCtx.Center, radius * 0.7f);

            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 2f + pCtx.Stage * 0.4f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 2.5f);

            if (!peeked) return;

            // 第二段：穿墙看准的那一击，落在毫无遮挡处。
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.2f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius * 0.8f, "stunned", 1.2f);
        }
    }
}
