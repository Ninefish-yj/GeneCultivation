// ============================================================
// 文件: sprite_107.cs
// 职责: 107 预感：危险未至身先避，濒危时预感转为回护。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>107 预感：危险未至身先避，濒危时预感转为回护。</summary>
    internal sealed class S107System : AbilitySystem
    {
        internal S107System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 3f + pCtx.Stage);
            if (pCtx.Stage >= 2)
                AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.05f); // 提前半息避开致命处
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 5f); // 预感越多，对当下越麻木
        }
    }
}
