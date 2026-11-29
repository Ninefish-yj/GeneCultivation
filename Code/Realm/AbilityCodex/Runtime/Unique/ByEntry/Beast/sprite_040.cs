// ============================================================
// 文件: sprite_040.cs
// 职责: 040 乌鸦衔信：群鸦盘旋遮蔽视野，替主人探路与传递耳目。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>040 乌鸦衔信：群鸦盘旋遮蔽视野，替主人探路与传递耳目。</summary>
    internal sealed class S040System : AbilitySystem
    {
        internal S040System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.9f, 1.2f, 7f);
            AbilityKit.SpawnField(pCtx, radius, 4f + pCtx.Stage, 1.1f); // 鸦群盘旋成一片黑云
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 2.5f + pCtx.Stage * 0.5f); // 借鸦影藏身
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 7f); // 影子被乌鸦啄食，日渐淡薄
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            if (pCtx.Stage < 2) return; // 二段起鸦群才有余力遮蔽视野
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.9f, 1.2f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 1f);
        }
    }
}
