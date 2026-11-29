// ============================================================
// 文件: sprite_187.cs
// 职责: 187 狭间：被动诸邪稍缓；把一片空间压至极窄，夹在其中者动弹不得、骨裂作响。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>187 狭间：被动诸邪稍缓；把一片空间压至极窄，夹在其中者动弹不得、骨裂作响。</summary>
    internal sealed class S187System : AbilitySystem
    {
        internal S187System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.8f, 1f, 5.5f);
            AbilityKit.SpawnField(pCtx, radius, 4f, 0.9f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.2f);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.1f); // 缝隙挤压，骨裂
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 6f); // 自身也几被压扁
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.8f, 1f, 5.5f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.04f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 0.8f);
        }
    }
}
