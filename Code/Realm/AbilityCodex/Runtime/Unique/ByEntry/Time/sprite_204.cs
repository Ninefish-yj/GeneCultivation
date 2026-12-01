
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class TimeSkipSystem : AbilitySystem
    {
        internal TimeSkipSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            // Move 语义：跳跃落点炸出一圈时间冲击，把周围敌人推开（自身位移由 Move 管线执行）
            AbilityKit.Knockback(pCtx.Caster, pCtx.Center, radius * 0.8f, 2f + pCtx.Stage * 0.5f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius * 0.7f, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.16f);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 2f + pCtx.Stage * 0.5f);
            // 非阶段差异：跳跃落点是否留下残影，随机决定
            if (Random.value < 0.5f)
            {
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius * 0.7f, "slowness", 2.5f);
            }
            else
            {
                AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.04f);
            }
            if (pCtx.Stage >= 3) AbilityKit.SelfStatus(pCtx.Caster, "weakened", 4f);
        }
    }
}
