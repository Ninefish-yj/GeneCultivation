// ============================================================
// 文件: sprite_197.cs
// 职责: 197 宇宙泡：被动似被星光映过；造出微型空间泡，把自己与敌人隔离其中。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>197 宇宙泡：被动似被星光映过；造出微型空间泡，把自己与敌人隔离其中。</summary>
    internal sealed class S197System : AbilitySystem
    {
        internal S197System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.85f, 1.2f, 6.5f);
            AbilityKit.SpawnField(pCtx, radius, 5f + pCtx.Stage, 0.8f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1f); // 自成一体，敌人被隔在泡中
            if (pCtx.Stage >= 2)
                AbilityKit.SelfStatus(pCtx.Caster, "shield", 4f); // 泡壁护身
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 6f); // 界中我为尊，却困于泡泡
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center,
                Mathf.Clamp(pCtx.Entry.Radius * 0.85f, 1.2f, 6.5f), "stunned", 0.9f);
        }
    }
}
