using Code.Combat.Duel;

namespace Code.Combat.AI
{
    /// <summary>范围效果只检查敌我。自动施法和战斗走位还要求原版正在交战或有指定决斗对手。</summary>
    internal static class CombatTargeting
    {
        // 维度旅客通过原版 isInsideSomething 隔离，不能在主图参与战斗。
        internal static bool OnMap(Actor actor) =>
            actor != null && actor.isAlive() && !actor.isInsideSomething() && !actor.isInMagnet();

        internal static bool IsEnemy(Actor actor, Actor target)
        {
            if (ReferenceEquals(actor, target) || !OnMap(actor) || !OnMap(target)) return false;
            if (DuelArenaService.IsDuelist(actor))
                return DuelArenaService.OpponentOf(actor, out Actor opponent) && ReferenceEquals(target, opponent);
            if (DuelArenaService.IsDuelist(target)) return false;
            return HostileKingdoms(actor, target);
        }

        private static bool HostileKingdoms(Actor actor, Actor target) =>
            actor.kingdom != null && target.kingdom != null && actor.kingdom.isEnemy(target.kingdom);

        internal static Actor EngagementTarget(Actor actor)
        {
            if (actor == null || !actor.isAlive()) return null;
            Actor target;
            if (DuelArenaService.IsDuelist(actor))
            {
                if (!DuelArenaService.OpponentOf(actor, out target)) return null;
            }
            else
            {
                if (!actor.isFighting()) return null;
                target = actor.attack_target as Actor;
            }
            if (!IsEnemy(actor, target)) return null;
            if (actor.isLying() || actor.hasStatusStunned() || actor.hasStatus("frozen")) return null;
            return target;
        }
    }
}
