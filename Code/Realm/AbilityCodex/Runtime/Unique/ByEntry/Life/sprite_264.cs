// ============================================================
// 文件: sprite_264.cs
// 职责: 264 造物：泥塑木偶受命苏醒，围域撕咬并以狂热驱动自身；三段造物反噬。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>264 造物：泥塑木偶受命苏醒，围域撕咬并以狂热驱动自身；三段造物反噬。</summary>
    internal sealed class S264System : AbilitySystem
    {
        internal S264System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * (1.05f + pCtx.Stage * 0.1f), 1.2f, 7.5f);
            AbilityKit.SpawnField(pCtx, radius, 5f + pCtx.Stage * 0.5f, 1f);
            Code.Realm.Prototype.SummonEngine.TrySummon(pCtx.Caster, pCtx.Target, pCtx.Entry, pCtx.Stage, pCtx.Center); // 造物仆从活化
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 3f + pCtx.Stage); // 造物受命，施法者随之亢奋
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.08f + pCtx.Stage * 0.03f));
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 2f); // 二段：造物越多，压制越强
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 8f); // 造物反噬，须时时看管
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.05f, 1.2f, 7.5f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.05f);
            if (pCtx.Stage >= 2)
                AbilityKit.SelfStatus(pCtx.Caster, "rage", 1f);
        }
    }
}
