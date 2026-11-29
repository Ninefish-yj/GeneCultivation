// ============================================================
// 文件: sprite_163.cs
// 职责: 163 人格分裂：分裂出另一个自己协同作战，双身错位难辨；三段再无统一的自我。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>163 人格分裂：分裂出另一个自己协同作战，双身错位难辨；三段再无统一的自我。</summary>
    internal sealed class S163System : AbilitySystem
    {
        internal S163System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.15f, 1.6f, 8f);
            AbilityKit.SpawnField(pCtx, radius, 3.5f + pCtx.Stage, 0.9f); // 分裂出的"我"留在战场
            Code.Realm.Prototype.SummonEngine.TrySummon(pCtx.Caster, pCtx.Target, pCtx.Entry, pCtx.Stage, pCtx.Center, "ghost"); // 虚影分身协同作战；人形替身待自定义单位骨架落地后替换
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 4f + pCtx.Stage * 1.2f); // 双身并肩，出手更狠
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 2.5f); // 双身错位，敌人难以锁定
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 6f); // 自我分裂，难以为继
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.4f, 7f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.03f); // 另一个我持续出手
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 0.9f); // 身影交替，难以命中
        }
    }
}
