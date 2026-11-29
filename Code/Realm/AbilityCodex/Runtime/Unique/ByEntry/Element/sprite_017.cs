// ============================================================
// 文件: sprite_017.cs
// 职责: 017 霜花：在目标脚下绽放一朵冰花，花盛开时冻结其下的一切。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>017 霜花：在目标脚下绽放一朵冰花，花盛开时冻结其下的一切。</summary>
    internal sealed class S017System : AbilitySystem
    {
        internal S017System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * (1.05f + pCtx.Stage * 0.05f), 1.2f, 9f);
            AbilityKit.SpawnField(pCtx, radius, 4f + pCtx.Stage, 1f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "slowness", 6f); // 热情随霜花凋零，喜恶渐失
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.05f, 1.2f, 9f);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.04f); // 冰瓣割裂
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "frozen", 1.2f); // 花开花谢间冻结
        }
    }
}
