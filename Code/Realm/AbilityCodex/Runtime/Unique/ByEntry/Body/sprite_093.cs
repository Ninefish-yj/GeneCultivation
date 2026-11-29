// ============================================================
// 文件: sprite_093.cs
// 职责: 093 血影分身：以血凝出分身协同围攻，本体借势狂战，三段分身耗血致虚。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>093 血影分身：以血凝出分身协同围攻，本体借势狂战，三段分身耗血致虚。</summary>
    internal sealed class S093System : AbilitySystem
    {
        internal S093System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 3.5f + pCtx.Stage * 0.8f); // 血影联动，本体出手更凶
            AbilityKit.SpawnField(pCtx, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), 3f + pCtx.Stage, 1f);
            Code.Realm.Prototype.SummonEngine.TrySummon(pCtx.Caster, pCtx.Target, pCtx.Entry, pCtx.Stage, pCtx.Center, "ghost"); // 血影分身落地围敌
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 6f); // 分身皆由本体精血所化
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.9f, 1.2f, 6f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.04f + pCtx.Stage * 0.01f));
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 0.8f); // 血影缠身
        }
    }
}
