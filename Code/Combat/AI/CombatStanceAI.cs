using System.Collections.Generic;
using UnityEngine;
using Code.Realm.AbilityCodex;

namespace Code.Combat.AI
{
    public static class CombatStanceAI
    {
        internal static readonly Dictionary<Actor, float> _nextMove = new Dictionary<Actor, float>();
        private const float MinStanceInterval = 1.6f;
        private const float StanceDeadband = 0.9f;
        private const float MaxStanceRange = 8f;

        public static void AdjustStance(Actor self, Actor enemy)
        {
            if (self == null || enemy == null) return;
            if (!self.isAlive() || !enemy.isAlive()) return;
            if (World.world == null || World.world.isPaused()) return;

            float now = Time.unscaledTime;
            if (_nextMove.TryGetValue(self, out float next) && now < next) return;

            AbilityCodexEntry entry = AbilityCodexIdentity.Get(self);
            if (entry == null) return;
            CombatStance stance = CombatStyle.StanceOf(entry);
            float ideal = CombatStyle.IdealDistance(stance);

            Vector2 me = self.current_position;
            Vector2 them = enemy.current_position;
            float dist = Vector2.Distance(me, them);
            if (dist > MaxStanceRange) return;
            float err = dist - ideal;

            Vector2 toEnemy = them - me;
            if (toEnemy.sqrMagnitude < 0.0001f) toEnemy = new Vector2(1f, 0f);
            toEnemy.Normalize();
            Vector2 perp = new Vector2(-toEnemy.y, toEnemy.x);
            int side = (self.GetHashCode() & 1) == 0 ? 1 : -1;
            float flank = FlankOffset(stance);
            Vector2 target = me + toEnemy * err + perp * (side * flank);

            if (Vector2.Distance(me, target) < StanceDeadband) return;

            WorldTile tile = World.world.GetTile(Mathf.FloorToInt(target.x), Mathf.FloorToInt(target.y));
            if (tile == null || self.current_tile == null || tile == self.current_tile) return;
            // 站位目标可能隔水或跨越数格，交给原版寻路，避免把远处地块当作下一步。
            if (self.goTo(tile) == ai.ExecuteEvent.True)
                _nextMove[self] = now + MinStanceInterval;
        }

        private static float FlankOffset(CombatStance stance)
        {
            switch (stance)
            {
                case CombatStance.Ranged: return 1.6f;
                case CombatStance.Control: return 1.3f;
                default: return 0.7f;
            }
        }

        public static void Prune()
        {
            if (_nextMove.Count <= 0) return;
            var dead = new List<Actor>();
            foreach (var k in _nextMove.Keys)
                if (k == null || !k.isAlive()) dead.Add(k);
            for (int i = 0; i < dead.Count; i++) _nextMove.Remove(dead[i]);
        }
    }
}
