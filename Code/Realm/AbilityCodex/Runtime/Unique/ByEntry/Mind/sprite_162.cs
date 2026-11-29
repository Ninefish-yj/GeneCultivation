// ============================================================
// 文件: sprite_162.cs
// 职责: 162 心狱：把目标困进其自造的恐惧幻境反复受刑，三段施法者也难走出心之牢笼。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>162 心狱：把目标困进其自造的恐惧幻境反复受刑，三段施法者也难走出心之牢笼。</summary>
    internal sealed class S162System : AbilitySystem
    {
        internal S162System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.2f, 1.6f, 8f);
            AbilityKit.SpawnField(pCtx, radius, 4f + pCtx.Stage, 1f); // 幻境锁死，无法脱身
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 2f); // 反复经历最怕的一幕
            if (pCtx.Stage >= 2)
                AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.04f); // 从他人恐惧中汲取
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 8f); // 自己也难走出
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.05f, 1.4f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 0.8f); // 刑期反复重演
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 1.2f);
        }
    }
}
