// ============================================================
// 文件: sprite_215.cs
// 职责: 215 时光回溯：让一片区域的时间倒回数息之前，伤者随之回退。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>215 时光回溯：让一片区域的时间倒回数息之前，伤者随之回退。</summary>
    internal sealed class S215System : AbilitySystem
    {
        internal S215System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.SpawnField(pCtx, radius, 4.5f + pCtx.Stage * 0.5f, 0.9f);
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * (0.05f + pCtx.Stage * 0.02f)); // 倒回受伤之前
            if (pCtx.Stage >= 2)
                AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.05f); // 回溯范围扩大到同袍
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "slowness", 3f); // 记忆被倒卷，前尘尽失
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.9f, 1.2f, 6f);
            AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.03f + pCtx.Stage * 0.01f));
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 0.9f); // 回溯中的动作被拖慢
        }
    }
}
