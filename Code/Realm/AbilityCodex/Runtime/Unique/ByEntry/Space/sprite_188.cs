// ============================================================
// 文件: sprite_188.cs
// 职责: 188 双身：被动周身错位；在近处投出一具实体分身，二身合击，本体借势狂化。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>188 双身：被动周身错位；在近处投出一具实体分身，二身合击，本体借势狂化。</summary>
    internal sealed class S188System : AbilitySystem
    {
        internal S188System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.SpawnField(pCtx, radius, 4f + pCtx.Stage, 1f); // 分身驻留的错位域
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 4f);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 2.5f); // 两面夹击，敌手顾此失彼
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 8f); // 意识分裂，难辨主次
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center,
                Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f),
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.05f); // 二身轮番出手
        }
    }
}
