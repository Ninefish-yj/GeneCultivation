// ============================================================
// 文件: sprite_177.cs
// 职责: 177 空间刃：被动步履轻快；把空间切成薄刃，窄域内无视护甲地斩落。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>177 空间刃：被动步履轻快；把空间切成薄刃，窄域内无视护甲地斩落。</summary>
    internal sealed class S177System : AbilitySystem
    {
        internal S177System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.55f, 1f, 4.5f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.42f);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 3.5f); // 一刀裂空，护甲形同虚设
            if (pCtx.Stage >= 3)
            {
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.2f); // 斩开天地，断其动作
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 5f); // 刃也割伤自身神魂
            }
        }
    }
}
