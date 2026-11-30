using UnityEngine;

namespace Code.Combat.Fx
{
    public static partial class CombatFx
    {
        public static int BeamPenetrate(Actor pAttacker, Vector2 pFrom, Vector2 pDir, float pLength, float pWidth, float pDamage, int pTier)
        {
            int hits = 0;
            try
            {
                if (pAttacker == null || pLength <= 0f || pDamage <= 0f) return 0;
                Vector2 d = pDir.sqrMagnitude > 0.0001f ? pDir.normalized : Vector2.right;
                var units = World.world != null ? World.world.units.units_only_alive : null;
                if (units == null) return 0;

                foreach (var u in units)
                {
                    if (u == null || !u.isAlive() || u == pAttacker) continue;
                    Vector2 rel = u.current_position - pFrom;
                    float t = Vector2.Dot(rel, d);
                    if (t < 0f || t > pLength) continue;
                    float perp = Mathf.Abs(Vector2.Dot(rel, new Vector2(-d.y, d.x)));
                    if (perp > Mathf.Max(0.4f, pWidth)) continue;

                    float mul;
                    bool hostile = false;
                    try { hostile = pAttacker.kingdom != null && u.kingdom != null && pAttacker.kingdom.isEnemy(u.kingdom); } catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
                    if (!hostile) continue;
                    if (!CombatTargeting.SameSide(pAttacker, u)) mul = 1f;
                    else if (Code.Compat.ZergCompat.IsZerg(pAttacker) && Code.Compat.ZergCompat.IsZerg(u)) mul = 0f;
                    else mul = Code.Core.GeneCultivationConfig.EnableFriendlyFire ? 0.3f : 0f;

                    if (mul <= 0f) continue;
                    try
                    {
                        u.getHit(pDamage * mul, false, AttackType.Other, pAttacker, false, false, true);
                        hits++;
                    }
                    catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
                }
            }
            catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
            return hits;
        }
    }
}
