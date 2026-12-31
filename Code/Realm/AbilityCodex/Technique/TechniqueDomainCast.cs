using Code.Combat.AI;
using Code.Data;
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>
    /// 全 290 超能领域 · 战斗释放（AI 侧）与玩家侧共用入口。
    ///
    /// 用户 2026-12-24 口径纠正：「应该是战斗的时候释放领域技吧」——领域技是战斗中主动释放的招式，
    /// 不再由境界自动开域/常驻。本类只做两件事：
    ///   ① <see cref="Tick"/>：由 <see cref="CombatBrain.Tick"/> 按节拍调用，扫描存活修行者，
    ///      对「境界达标 + 持有可用领域技 + 冷却已好 + 同域未在场 + 2~7 格内有敌人」的单位择机对敌释放（<see cref="TryCast"/>）；
    ///   ② <see cref="TryCast"/>：走正常 <see cref="TechniqueCaster.Cast"/>（境界/途径/冷却/代价照常校验），
    ///      场域类以自身脚下为中心展开（TechniqueCaster 的 selfCentered），并按招式 Duration 留场结算；
    ///      场域到期/单位死亡后由 <see cref="AbilitySystemManager"/> 收域并同步 ds_domain。
    /// 判定纯逻辑在 <see cref="TechniqueDomainRule.CanCastDomain"/>（可单测）；本类不吞异常、不改结算数值。
    /// </summary>
    internal static class TechniqueDomainCast
    {
        /// <summary>扫描节拍（秒）：约 2.5 次/秒扫一遍存活单位，只对达到领域门槛且有身份的修行者做后续判定。</summary>
        private const float ScanInterval = 0.4f;

        private static float _scanClock;

        /// <summary>由 <see cref="CombatBrain.Tick"/> 每拍驱动（世界暂停时 pDt=0 直接返回）。</summary>
        internal static void Tick(float pDt)
        {
            if (pDt <= 0f || World.world == null || World.world.isPaused()) return;
            _scanClock += pDt;
            if (_scanClock < ScanInterval) return;
            _scanClock = 0f;
            MapBox world = World.world;
            if (world.units == null || world.units.units_only_alive == null) return;
            var units = world.units.units_only_alive;
            for (int i = 0; i < units.Count; i++) TryCast(units[i]);
        }

        /// <summary>
        /// 尝试让该单位在战斗中释放自己的领域技。返回 true = 本拍已成功起域。
        /// 条件：存活、境界 ≥ 领域门槛、持有可用领域技（注册表合成领域）、冷却已好、同域未在场、最近敌人 2~7 格。
        /// </summary>
        internal static bool TryCast(Actor pCaster)
        {
            if (pCaster == null || !pCaster.isAlive()) return false;
            int tier = CultivationData.GetRealmTier(pCaster);
            if (tier < TechniqueDomainRule.RealmGate) return false;
            AbilityCodexEntry identity = AbilityCodexIdentity.Get(pCaster);
            if (identity == null) return false;

            AbilityDomainSpec spec = TechniqueDomainRule.ResolveSpec(identity, tier);
            if (spec == null) return false;
            TechniqueDef def = TechniqueDb.Get(spec.TechniqueId);
            if (def == null) return false;
            if (!TechniqueDb.CanUse(pCaster, def)) return false;

            bool active = AbilitySystemManager.HasFieldOf(pCaster, def.Id);
            bool ready = CooldownReady(pCaster, def);
            float dist;
            Actor enemy = NearestEnemy(pCaster, out dist);
            if (!TechniqueDomainRule.CanCastDomain(true, true, true, ready, active, dist)) return false;

            string reason;
            return TechniqueCaster.Cast(pCaster, def, enemy, out reason);
        }

        /// <summary>冷却是否已好（与 TechniqueCaster 同一口径：LastCastAt + Cooldown）。</summary>
        internal static bool CooldownReady(Actor pCaster, TechniqueDef pDef)
        {
            if (pCaster == null || pDef == null) return false;
            if (pDef.Cooldown <= 0f) return true;
            AbilityRuntimeState state = AbilityRuntimeState.Of(pCaster, pDef.Id);
            if (state == null || state.LastCastAt <= 0f) return true;
            return Time.realtimeSinceStartup - state.LastCastAt >= pDef.Cooldown;
        }

        /// <summary>自身 9 格内最近的敌人（无敌人时 pDist = float.MaxValue）。</summary>
        internal static Actor NearestEnemy(Actor pCaster, out float pDist)
        {
            pDist = float.MaxValue;
            if (pCaster == null || World.world == null) return null;
            // 决斗台（战斗手感升级 · 样板 A）：台上只认对手——旁观者更近也不换目标。
            Actor duelOpponent;
            if (Code.Combat.Duel.DuelArenaService.OpponentOf(pCaster, out duelOpponent))
            {
                pDist = Vector2.Distance(pCaster.current_position, duelOpponent.current_position);
                return duelOpponent;
            }
            WorldTile tile = World.world.GetTileSimple((int)pCaster.current_position.x, (int)pCaster.current_position.y);
            if (tile == null) return null;
            var nearby = Code.Core.WorldQuery.SnapshotNearby(tile, 8, 9f, false);
            if (nearby == null) return null;
            Actor best = null;
            float bestDist = float.MaxValue;
            for (int i = 0; i < nearby.Count; i++)
            {
                Actor a = nearby[i];
                if (a == null || !a.isAlive() || ReferenceEquals(a, pCaster)) continue;
                if (!CombatBrain.IsEnemy(pCaster, a)) continue;
                float d = Vector2.Distance(pCaster.current_position, a.current_position);
                if (d < bestDist) { bestDist = d; best = a; }
            }
            pDist = bestDist;
            return best;
        }
    }
}
