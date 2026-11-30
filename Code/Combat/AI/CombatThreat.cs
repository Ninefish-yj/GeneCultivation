using UnityEngine;

namespace Code.Combat.AI
{
    public static class CombatThreat
    {
        public static float Value(Actor a)
        {
            if (a == null || !a.isAlive()) return 0f;
            float hp = Mathf.Max(0f, a.data.health);
            float maxHp = Mathf.Max(1f, a.getMaxHealth());
            int level = Mathf.Max(1, a.data.level);
            int tier = Code.Data.CultivationData.GetRealmTier(a);
            float might = 1f + tier * 0.35f;
            float effectiveHp = Mathf.Max(1f, hp * (0.6f + 0.6f * (hp / maxHp)));
            float output = level * (0.8f + tier * 0.25f);
            return Mathf.Sqrt(effectiveHp) * Mathf.Sqrt(output) * might;
        }

        public static float Ratio(Actor self, Actor enemy)
        {
            float mine = Value(self);
            float theirs = Value(enemy);
            if (mine <= 0f) return 10f;
            return theirs / mine;
        }

        public static bool WantsUltimate(Actor self, Actor enemy)
        {
            if (self == null || !self.isAlive()) return false;
            float hpPct = self.data.health / Mathf.Max(1f, self.getMaxHealth());
            if (hpPct < 0.3f) return true;
            if (enemy != null && Ratio(self, enemy) >= 2f) return true;
            return false;
        }

        public static bool WantsEngage(Actor self, Actor enemy, float dist)
        {
            if (self == null || enemy == null) return false;
            float ratio = Ratio(self, enemy);
            float threshold = 2.2f + (ratio > 1.5f ? 1.2f : 0f);
            return dist < threshold;
        }

        public static bool WantsFlee(Actor self, Actor enemy)
        {
            if (self == null || !self.isAlive()) return false;
            float hpPct = self.data.health / Mathf.Max(1f, self.getMaxHealth());
            if (hpPct >= 0.25f) return false;
            if (enemy == null) return false;
            return Ratio(self, enemy) >= 1.6f;
        }
    }
}
