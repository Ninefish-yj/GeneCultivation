// ============================================================
// 文件: sprite_155.cs
// 职责: 155 梦魇：侵入梦境制造无法醒来的恐怖，目标伤得越重陷得越深；三段施法者夜夜难眠。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>155 梦魇：侵入梦境制造无法醒来的恐怖，目标伤得越重陷得越深；三段施法者夜夜难眠。</summary>
    internal sealed class S155System : AbilitySystem
    {
        internal S155System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.9f, 1.2f, 6f);
            float depth = pCtx.Target != null && pCtx.Target.getHealthRatio() < 0.5f ? 1.4f : 1f;
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", (2.5f + pCtx.Stage) * depth); // 梦中挣扎，醒不过来
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 4f + pCtx.Stage); // 恐惧持续侵蚀
            if (pCtx.Stage >= 2)
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.12f); // 梦中受刑
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "slowness", 6f); // 自己也难脱梦魇
        }
    }
}
