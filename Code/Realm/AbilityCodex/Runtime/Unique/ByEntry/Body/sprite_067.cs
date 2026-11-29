// ============================================================
// 文件: sprite_067.cs
// 职责: 067 铁布衫：护体越硬关节越死，三段几乎挪不动。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>067 铁布衫：护体越硬关节越死，三段几乎挪不动。</summary>
    internal sealed class IronShirtSystem : AbilitySystem
    {
        internal IronShirtSystem(AbilityCodexEntry pEntry) : base(pEntry) { }
        internal override void OnCast(AbilityCastContext pCtx)
        {
            float duration = Mathf.Max(2f, pCtx.Entry.Duration) + pCtx.Stage;
            AbilityKit.SelfStatus(pCtx.Caster, "shield", duration);
            AbilityKit.SelfStatus(pCtx.Caster, "slowness", 2f + pCtx.Stage * 1.5f);
            if (pCtx.Stage >= 2) AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius * 0.6f, 1.2f, 4f), "weakened", 2f);
            if (pCtx.Stage >= 3) AbilityKit.SelfStatus(pCtx.Caster, "slow", 4f);
        }
    }
}
