using Code.Combat;
using Code.Combat.Fx;
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>
    /// 进场一次冲击，留场按节拍施加招式状态。仅火系领域点燃可燃地面。
    /// 六阶起才有这条链；五阶以下由施放器拦在落点层。
    /// </summary>
    internal sealed class TechniqueFieldSystem : AbilitySystem
    {
        private const float EnterShockRatio = 0.25f;
        private const float StayTickRatio = 0.06f;
        private const int IgnitePerTick = 2;

        private readonly float _radius;
        private readonly bool _ignitesGround;
        private readonly string _statusId;
        private readonly float _statusDuration;

        internal TechniqueFieldSystem(AbilityCodexEntry pEntry, TechniqueDef pDef, float pRadius)
            : base(pEntry)
        {
            _radius = Mathf.Max(1.2f, pRadius);
            _ignitesGround = AbilityResolutionPlan.IgnitesField(pEntry);
            _statusId = pDef != null ? pDef.StatusId : null;
            _statusDuration = pDef != null ? Mathf.Clamp(pDef.StatusDuration, 1f, 4f) : 1.5f;
        }

        /// <summary>首跳全额交给 <see cref="AbilityKit.ExecuteDefault"/>，这里不重复。</summary>
        internal override void OnCast(AbilityCastContext pCtx) { }

        /// <summary>火系每个节拍点燃可燃地面，已经在烧的不重复点。</summary>
        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            if (!_ignitesGround || pCtx == null || pCtx.Caster == null || World.world == null) return;
            Vector2 center = AbilityKit.AnchorOf(pCtx);
            IgniteGround(center, _radius, IgnitePerTick);
            // 旧图元符文节拍已摘除：纯领域场常驻像素层自带符环，不再叠旧程序化符文。
        }

        /// <summary>进场时造成一次冲击并施加招式状态。</summary>
        internal override void OnFieldEnter(AbilityCastContext pCtx, Actor pActor)
        {
            if (!Hostile(pCtx, pActor)) return;
            float damage = AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * EnterShockRatio;
            AbilityKit.AreaDamage(pCtx.Caster, pActor.current_position, 0.6f, damage);
            AbilityKit.AreaStatus(pCtx.Caster, pActor.current_position, 0.6f, _statusId, _statusDuration);
        }

        /// <summary>留场时造成小额伤害并刷新状态。</summary>
        internal override void OnFieldStay(AbilityCastContext pCtx, Actor pActor, float pDt)
        {
            if (!Hostile(pCtx, pActor)) return;
            float damage = AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * StayTickRatio;
            AbilityKit.AreaDamage(pCtx.Caster, pActor.current_position, 0.6f, damage);
            AbilityKit.AreaStatus(pCtx.Caster, pActor.current_position, 0.6f, _statusId,
                Mathf.Min(_statusDuration, 1.2f));
        }

        /// <summary>离场后，身上已有的状态自然到期。</summary>
        internal override void OnFieldExit(AbilityCastContext pCtx, Actor pActor) { }

        /// <summary>只对敌对单位起效。</summary>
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
