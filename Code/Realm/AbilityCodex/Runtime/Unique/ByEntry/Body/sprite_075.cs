// ============================================================
// 文件: sprite_075.cs
// 职责: 075 兽皮：皮如粗革刀剑难伤，长时护体并缓慢自愈，三段皮肤失去知觉。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>075 兽皮：皮如粗革刀剑难伤，长时护体并缓慢自愈，三段皮肤失去知觉。</summary>
    internal sealed class S075System : AbilitySystem
    {
        internal S075System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 4.5f + pCtx.Stage * 1.5f);
            if (pCtx.Stage >= 2)
                AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * (0.03f + pCtx.Stage * 0.01f)); // 皮革般愈合
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 6f); // 冷热不辨，身体迟钝
        }
    }
}
