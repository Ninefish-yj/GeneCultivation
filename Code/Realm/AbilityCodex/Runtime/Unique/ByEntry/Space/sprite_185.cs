
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class MirrorSpaceSystem : AbilitySystem
    {
        internal MirrorSpaceSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            bool hasTarget = pCtx.Target != null && pCtx.Target.isAlive();

            // 镜面翻转：自己与对方的站位像照镜子一样对调
            bool flipped = false;
            if (hasTarget)
            {
                try { flipped = AbilityShift.Swap(pCtx.Caster, pCtx.Target, AbilityShift.TintOf(pCtx.Entry)); }
                catch (System.Exception ex) { Code.Core.DSDebug.Verbose("[S185] mirror " + ex.Message); }
            }

            Vector2 at = flipped && pCtx.Caster != null ? pCtx.Caster.current_position : pCtx.Center;
            AbilityKit.SpawnField(pCtx, radius, 4.5f + pCtx.Stage * 0.4f, 1f);
            AbilityKit.AreaDamage(pCtx.Caster, at, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.14f);

            if (flipped)
            {
                // 镜像里躲开了这一下：闪避窗口长
                AbilityKit.SelfStatus(pCtx.Caster, "dodge", 3f);
                AbilityKit.AreaStatus(pCtx.Caster, at, radius, "slowness", 3f);
            }
            else
            {
                // 没有可参照的对象：镜面只能翻自己，方向感错乱
                AbilityKit.SelfStatus(pCtx.Caster, "slowness", 3.2f);
                AbilityKit.Knockback(pCtx.Caster, pCtx.Center, radius, 1.2f);
            }

            if (pCtx.Stage >= 3)
                AbilityKit.AreaStatus(pCtx.Caster, at, radius, "stunned", 1f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            Vector2 anchor = AbilityKit.AnchorOf(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaDamage(pCtx.Caster, anchor, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.04f);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, anchor, radius, "weakened", 1f);
        }
    }
}
