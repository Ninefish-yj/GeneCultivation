// ============================================================
// 文件: sprite_138.cs
// 职责: 138 镜像：错位镜像留在原地，目标对自己的影子出手；三段时施法者也难辨己身。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>138 镜像：错位镜像留在原地，目标对自己的影子出手；三段时施法者也难辨己身。</summary>
    internal sealed class S138System : AbilitySystem
    {
        internal S138System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.1f, 1.6f, 8f);
            AbilityKit.SpawnField(pCtx, radius, 3f + pCtx.Stage, 1f); // 镜像分身钉在原地
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.2f); // 对镜像出手，动作迟疑
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 2f); // 周身错位，攻击自然落偏
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 2.5f); // 真假难辨，索性放慢
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "stunned", 1f); // 自己也难认哪个是己身
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.9f, 1.4f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 0.8f); // 镜像不断重排，目标持续错认
        }
    }
}
