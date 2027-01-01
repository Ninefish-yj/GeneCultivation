#if UNIT_TESTS
using Code.Combat.AI;
using Xunit;

public sealed partial class Actor
{
    internal TestKingdom kingdom = new TestKingdom();
    internal object attack_target;
    internal Actor DuelOpponent;
    internal bool Fighting, Inside, Magnet, Sleeping, Stunned, Frozen, Dead;
    internal bool isFighting() => Fighting;
    internal bool isAlive() => !Dead;
    internal bool isInsideSomething() => Inside;
    internal bool isInMagnet() => Magnet;
    internal bool isLying() => Sleeping;
    internal bool hasStatusStunned() => Stunned;
    internal bool hasStatus(string id) => id == "frozen" && Frozen;
}

internal sealed class TestKingdom
{
    internal TestKingdom Enemy;
    internal bool isEnemy(TestKingdom other) => Enemy == other;
}

namespace Code.Combat.Duel
{
    internal static class DuelArenaService
    {
        internal static bool IsDuelist(Actor actor) => actor?.DuelOpponent != null;
        internal static bool OpponentOf(Actor actor, out Actor opponent)
        {
            opponent = actor.DuelOpponent;
            return opponent != null && opponent.isAlive();
        }
    }
}

namespace GeneCultivation.Tests.Combat
{
    public class CombatTargetingTests
    {
        [Fact]
        public void AnotherKingdomDoesNotMeanEnemyEvenWithAStaleAttackTarget()
        {
            var neutral = new Actor();
            var caster = new Actor { Fighting = true, attack_target = neutral };
            Assert.False(CombatTargeting.IsEnemy(caster, neutral));
            Assert.Null(CombatTargeting.EngagementTarget(caster));
            neutral.kingdom = caster.kingdom;
            Assert.Null(CombatTargeting.EngagementTarget(caster));
            neutral.kingdom = null;
            Assert.Null(CombatTargeting.EngagementTarget(caster));
        }

        [Fact]
        public void EvenAnEnemyRequiresAnActiveActorTarget()
        {
            var enemy = new Actor();
            var caster = new Actor { attack_target = enemy };
            caster.kingdom.Enemy = enemy.kingdom;
            Assert.True(CombatTargeting.IsEnemy(caster, enemy));
            Assert.Null(CombatTargeting.EngagementTarget(caster));
            caster.Fighting = true;
            Assert.Same(enemy, CombatTargeting.EngagementTarget(caster));
            caster.attack_target = new object();
            Assert.Null(CombatTargeting.EngagementTarget(caster));
            caster.attack_target = null;
            Assert.Null(CombatTargeting.EngagementTarget(caster));
        }

        [Fact]
        public void DuelistsIgnoreSpectatorsAndKeepTheirSameKingdomOpponent()
        {
            var spectator = new Actor();
            var caster = new Actor { Fighting = true, attack_target = spectator };
            caster.kingdom.Enemy = spectator.kingdom;
            spectator.kingdom.Enemy = caster.kingdom;
            var opponent = new Actor { kingdom = caster.kingdom, DuelOpponent = caster };
            caster.DuelOpponent = opponent;
            Assert.Same(opponent, CombatTargeting.EngagementTarget(caster));
            Assert.Same(caster, CombatTargeting.EngagementTarget(opponent));
            Assert.False(CombatTargeting.IsEnemy(caster, spectator));
            Assert.False(CombatTargeting.IsEnemy(spectator, caster));
            opponent.Dead = true;
            Assert.Null(CombatTargeting.EngagementTarget(caster));
        }

        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public void NeitherEndCanBeAwayOrDead(bool casterAway)
        {
            var enemy = new Actor();
            var caster = new Actor { Fighting = true, attack_target = enemy };
            caster.kingdom.Enemy = enemy.kingdom;
            Actor away = casterAway ? caster : enemy;
            away.Inside = true;
            Assert.Null(CombatTargeting.EngagementTarget(caster));
            away.Inside = false;
            away.Magnet = true;
            Assert.Null(CombatTargeting.EngagementTarget(caster));
            away.Magnet = false;
            away.Dead = true;
            Assert.Null(CombatTargeting.EngagementTarget(caster));
        }

        [Fact]
        public void ControlledCastersCannotAutoCastButRemainAttackable()
        {
            var enemy = new Actor { Stunned = true };
            var caster = new Actor { Fighting = true, attack_target = enemy };
            caster.kingdom.Enemy = enemy.kingdom;
            Assert.Same(enemy, CombatTargeting.EngagementTarget(caster));
            caster.Sleeping = true;
            Assert.Null(CombatTargeting.EngagementTarget(caster));
            caster.Sleeping = false;
            caster.Stunned = true;
            Assert.Null(CombatTargeting.EngagementTarget(caster));
            caster.Stunned = false;
            caster.Frozen = true;
            Assert.Null(CombatTargeting.EngagementTarget(caster));
        }
    }
}
#endif
