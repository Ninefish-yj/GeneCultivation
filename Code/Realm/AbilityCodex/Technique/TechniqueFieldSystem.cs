using Code.Combat;
using Code.Combat.Fx;
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>
    /// 场域招式的结算：把"伤害圈"改成"地面状态层"。
    /// 三件事分开做——进场一次冲击、留在场内按节拍承用、走出去只带走身上的火；
    /// 场地本身由原版火系统接管（给可燃格点火，让它自己烧），不靠每帧发伤害数字撑场面。
    /// 六阶起才有这条链；五阶以下由施放器拦在落点层。
    /// </summary>
    internal sealed class TechniqueFieldSystem : AbilitySystem
    {
        private const float EnterShockRatio = 0.25f;
        private const float StayTickRatio = 0.06f;
        private const int IgnitePerTick = 2;

        private readonly float _radius;
        private readonly string _statusId;
        private readonly float _statusDuration;
        private readonly string _element;

        internal TechniqueFieldSystem(AbilityCodexEntry pEntry, TechniqueDef pDef, float pRadius)
            : base(pEntry)
        {
            _radius = Mathf.Max(1.2f, pRadius);
            _statusId = pDef != null ? pDef.StatusId : null;
            _statusDuration = pDef != null ? Mathf.Clamp(pDef.StatusDuration, 1f, 4f) : 1.5f;
            _element = pDef != null && pDef.Kind == TechniqueId.Field ? "fire" : null;
        }

        /// <summary>首跳全额交给 <see cref="AbilityKit.ExecuteDefault"/>，这里不重复。</summary>
        internal override void OnCast(AbilityCastContext pCtx) { }

        /// <summary>每逢节拍让脚下这片地自己烧起来：只点可燃、已经在烧的不重复点。</summary>
        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            if (pCtx == null || pCtx.Caster == null || World.world == null) return;
            Vector2 center = AbilityKit.AnchorOf(pCtx);
            IgniteGround(center, _radius, IgnitePerTick);
            // 符文按节拍续生：覆盖整场存续，不在中段空掉（纯演出钩子，不改结算）。
            TechniqueShow.FieldRuneTick(pCtx.Entry, center, _radius);
        }

        /// <summary>踏进来：一次冲击，再点上火。之后靠"仍在场内"续着。</summary>
        internal override void OnFieldEnter(AbilityCastContext pCtx, Actor pActor)
        {
            if (!Hostile(pCtx, pActor)) return;
            float damage = AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * EnterShockRatio;
            AbilityKit.AreaDamage(pCtx.Caster, pActor.current_position, 0.6f, damage);
            AbilityKit.AreaStatus(pCtx.Caster, pActor.current_position, 0.6f, _statusId, _statusDuration);
        }

        /// <summary>还在场里：小额续伤 + 续火，人站在火里就一直被烧，不走不停。</summary>
        internal override void OnFieldStay(AbilityCastContext pCtx, Actor pActor, float pDt)
        {
            if (!Hostile(pCtx, pActor)) return;
            float damage = AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * StayTickRatio;
            AbilityKit.AreaDamage(pCtx.Caster, pActor.current_position, 0.6f, damage);
            AbilityKit.AreaStatus(pCtx.Caster, pActor.current_position, 0.6f, _statusId,
                Mathf.Min(_statusDuration, 1.2f));
        }

        /// <summary>
        /// 走出去：不主动灭火。火是地的事，人身上沾的那点让它自己烧完——
        /// 场域是"这块地在烧"，不是"我给你挂了个 debuff"。
        /// </summary>
        internal override void OnFieldExit(AbilityCastContext pCtx, Actor pActor) { }

        /// <summary>只对敌对单位起效；自己人和无主单位不烧。</summary>
        private static bool Hostile(AbilityCastContext pCtx, Actor pActor)
        {
            if (pCtx == null || pActor == null || !pActor.isAlive()) return false;
            if (pActor == pCtx.Caster) return false;
            try { return Code.Combat.AI.CombatBrain.IsEnemy(pCtx.Caster, pActor); }
            catch (System.Exception __safeEx) { Code.Core.Safe.Report("TechniqueField", __safeEx); return false; }
        }

        /// <summary>在半径内挑可燃格点火；不可燃、已着火、液体一律跳过。</summary>
        private static void IgniteGround(Vector2 pCenter, float pRadius, int pCount)
        {
            if (World.world == null || pCount <= 0) return;
            for (int i = 0; i < pCount; i++)
            {
                Vector2 at = pCenter + Random.insideUnitCircle * pRadius;
                WorldTile tile = null;
                try { tile = World.world.GetTileSimple((int)at.x, (int)at.y); }
                catch (System.Exception __safeEx) { Code.Core.Safe.Report("TechniqueField", __safeEx); tile = null; }
                if (tile == null || tile.Type == null) continue;
                if (!tile.Type.burnable || tile.isOnFire()) continue;
                try { ActionLibrary.burnTile(null, null, tile); }
                catch (System.Exception __safeEx) { Code.Core.Safe.Report("TechniqueField", __safeEx); }
            }
        }
    }
}
