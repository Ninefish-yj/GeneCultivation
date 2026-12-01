using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class ChameleonSystem : AbilitySystem
    {
        internal ChameleonSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.8f, 1.2f, 6f);
            float dist = pCtx.Target != null && pCtx.Target.isAlive()
                ? Vector2.Distance(pCtx.Caster.current_position, pCtx.Target.current_position)
                : 99f;

            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 4f + pCtx.Stage);
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 2f + pCtx.Stage * 0.4f);

            if (dist < 2.5f)
            {
                // 被人盯上了：趁乱换色挪开位置，颜色跟着环境走
                AbilityShift.ScrambleInRadius(pCtx.Caster, pCtx.Center, Mathf.Max(2f, radius), 4);
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 1.5f + pCtx.Stage * 0.3f);
            }
            else
            {
                // 没人注意：静静贴着背景站定，调息让皮色与砖石一致
                AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.03f);
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 2f);
            }

            // 变色牵动情绪，久了认不出镜中的自己
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 5f);
        }
    }
}
