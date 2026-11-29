// ============================================================
// 文件: sprite_198.cs
// 职责: 198 天地逆转：被动周身错位；翻转整片区域的上下左右，域中一切颠倒失据。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>198 天地逆转：被动周身错位；翻转整片区域的上下左右，域中一切颠倒失据。</summary>
    internal sealed class S198System : AbilitySystem
    {
        internal S198System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.SpawnField(pCtx, radius, 4f, 1f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 2.2f); // 上下易位，失据
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 3.5f);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.12f); // 颠倒落地，摔伤
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "stunned", 2f); // 自己也晕头转向
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 0.8f);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 1f);
        }
    }
}
