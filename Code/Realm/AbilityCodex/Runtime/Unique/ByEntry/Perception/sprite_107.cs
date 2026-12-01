
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class PremonitionSystem : AbilitySystem
    {
        internal PremonitionSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 6f);
            float missing = 1f - pCtx.Caster.getHealthRatio();

            // 预感先给的是"避"，不是"打"。
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 3f + pCtx.Stage);

            if (missing > 0.45f)
            {
                // 伤势越重，那一瞬的预感越尖锐——把他从必死的位置拽回来。
                AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * (0.04f + missing * 0.06f));
                AbilityKit.SelfStatus(pCtx.Caster, "shield", 2.5f);
            }
            else
            {
                // 无伤时预感只剩模糊的一层，铺成一小片预警的场。
                AbilityKit.SpawnField(pCtx, radius * 0.6f, 2.5f + pCtx.Stage * 0.3f, 1f);
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius * 0.6f, "slowness", 1.8f);
            }

            // 代价：预见本身带来的头痛，让他的动作先乱一拍。
            AbilityKit.SelfStatus(pCtx.Caster, "weakened", 1.5f);
        }
    }
}
