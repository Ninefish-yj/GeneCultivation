// ============================================================
// 文件: sprite_014.cs
// 职责: 014 冰凌：从空气中凝出冰锥射出，凝得越锋利越耗施法者体温。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>014 冰凌：从空气中凝出冰锥射出，凝得越锋利越耗施法者体温。</summary>
    internal sealed class S014System : AbilitySystem
    {
        internal S014System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.5f, 1.2f, 5f);
            AbilityKit.Mark(pCtx, pCtx.Target); // 冰锥只认准一点
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.3f + pCtx.Stage * 0.05f));
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "frozen", 2f + pCtx.Stage * 0.5f);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius * 1.5f, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.09f); // 碎冰四溅
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "frozen", 2f); // 体温逼近冰点
        }
    }
}
