
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class RemoteViewSystem : AbilitySystem
    {
        internal RemoteViewSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.2f, 1.4f, 8f);
            bool hasTarget = pCtx.Target != null && pCtx.Target.isAlive();

            // 意识离体，先凝成一只"眼"留在远处替自己看。
            Code.Realm.Prototype.SummonEngine.TrySummon(pCtx.Caster, pCtx.Target, pCtx.Entry, 1, pCtx.Center);

            // 第一段：远处被看见的那个人，位置已经落到他脑子里。
            bool focused = hasTarget && AbilityKit.ConsumeMark(pCtx, pCtx.Target);
            if (hasTarget && !focused) AbilityKit.Mark(pCtx, pCtx.Target);

            // 身体留在原地毫无防备——只能靠提前挪开的半步。
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 2.5f + pCtx.Stage * 0.6f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 2f);

            if (!focused) return;

            // 第二段：看准了远处那处空隙，回头一刀正落在那儿。
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.18f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 3f);
        }
    }
}
