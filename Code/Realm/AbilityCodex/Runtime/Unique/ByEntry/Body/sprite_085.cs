// ============================================================
// 文件: sprite_085.cs
// 职责: 085 换血：强行把自己的血与敌交换，稀释对方体力，二段血差反噬，三段染上敌性。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>085 换血：强行把自己的血与敌交换，稀释对方体力，二段血差反噬，三段染上敌性。</summary>
    internal sealed class S085System : AbilitySystem
    {
        internal S085System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 3f + pCtx.Stage); // 对方的血被稀释
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * (0.05f + pCtx.Stage * 0.025f)); // 换回的血补进自身
            if (pCtx.Stage >= 2)
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.10f); // 血型相冲
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "poisoned", 5f); // 染上敌人的血性与执念
        }
    }
}
