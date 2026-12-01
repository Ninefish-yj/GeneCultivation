
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class PointSystem : AbilitySystem
    {
        internal PointSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.7f, 1.2f, 5f);
            Vector2 from = pCtx.Caster.current_position;

            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 6f + pCtx.Stage);
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 3f + pCtx.Stage * 0.4f);

            // 缩成一点后四处弹跳：真的会被弹到别处，不是站着加个闪避
            bool bounced = false;
            try { bounced = AbilityShift.ShiftForAbility(pCtx.Caster, pCtx.Target, pCtx.Center, pCtx.Entry); }
            catch (System.Exception ex) { Code.Core.DSDebug.Verbose("[S178] point " + ex.Message); }

            // 压缩时把原来的位置"抽空"，周围的人被空气挤开
            AbilityKit.Knockback(pCtx.Caster, from, radius, 1.4f);

            if (!bounced)
            {
                // 周围太挤，弹不出去：只能原地缩着，行动更迟缓
                AbilityKit.SelfStatus(pCtx.Caster, "slowness", 3.2f);
            }
            if (pCtx.Stage >= 3)
            {
                // 压到极限意识模糊
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 4f);
            }
        }
    }
}
