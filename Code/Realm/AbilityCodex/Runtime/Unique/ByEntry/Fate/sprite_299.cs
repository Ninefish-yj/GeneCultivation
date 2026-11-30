
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class MisfortuneSystem : AbilitySystem
    {
        internal MisfortuneSystem(AbilityCodexEntry pEntry) : base(pEntry) { }
        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            float power = AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry);
            bool marked = AbilityKit.ConsumeMark(pCtx, pCtx.Target);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 3f + pCtx.Stage * 0.5f);
            if (!marked)
            {
                // 第一层只"引"霉运：标记目标，不立刻伤人。
                AbilityKit.Mark(pCtx, pCtx.Target);
                AbilityKit.SelfStatus(pCtx.Caster, "dodge", 1.5f);
                return;
            }
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, power * (0.22f + pCtx.Stage * 0.06f));
            // 霉运发作的形态本身随机：踩空跌倒，或暗中中毒。
            if (Random.value < 0.5f)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.2f);
            if (pCtx.Stage >= 3)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "poisoned", 4f);
        }
    }
}
