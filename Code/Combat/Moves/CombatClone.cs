using System;
using UnityEngine;
using Code.Combat.Fx;

namespace Code.Combat.Moves
{
    public static class CombatClone
    {
        public static void Surround(Actor by, Vector2 targetPos, Vector2 dir, Color tint, int tier, int count)
        {
            if (by == null || count <= 0) return;
            try
            {
                float baseAng = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
                int n = Mathf.Clamp(count, 1, 4);
                for (int i = 0; i < n; i++)
                {
                    float side = (i % 2 == 0) ? 1f : -1f;
                    float spread = 104f + 22f * (i / 2);
                    float ang = (baseAng + side * spread) * Mathf.Deg2Rad;
                    float rad = 0.95f + 0.16f * (i / 2) + UnityEngine.Random.Range(-0.06f, 0.06f);
                    Vector2 at = targetPos + new Vector2(Mathf.Cos(ang), Mathf.Sin(ang)) * rad;

                    float delay = 0.10f + 0.11f * i;
                    Vector2 to = targetPos;
                    int tierLocal = tier;
                    CombatFxDirector.Schedule(delay, () =>
                    {
                        try
                        {
                            Vector2 d = to - at;
                            if (d.sqrMagnitude < 0.0001f) return;
                            d.Normalize();
                            CombatFxDirector.Afterimage(by, at, 0.58f, 0.30f, tint);
                            CombatFxDirector.SpeedLines(Vector2.Lerp(at, to, 0.55f), d, 3, 0.22f, tint);
                            CombatFxDirector.SlashArcAt(at, to, by, tint, tierLocal);
                        }
                        catch (Exception e) { Code.Core.DSDebug.Verbose("[CombatClone] strike: " + e.Message); }
                    });
                }

                float closeAt = 0.10f + 0.11f * (n - 1) + 0.12f;
                CombatFxDirector.Schedule(closeAt, () =>
                {
                    try
                    {
                        if (!CombatFxDirector.CanFull(targetPos)) return;
                        CombatFxDirector.Shockwave(targetPos, 2.4f + tier * 0.35f);
                    }
                    catch (Exception e) { Code.Core.DSDebug.Verbose("[CombatClone] close: " + e.Message); }
                });
            }
            catch (Exception e) { Code.Core.DSDebug.Verbose("[CombatClone] Surround: " + e.Message); }
        }

        public static int CountFor(int tier, MoveWeight weight)
        {
            if (weight == MoveWeight.Ultimate) return 4;
            if (tier >= 10) return 3;
            if (tier >= 6) return 2;
            return 1;
        }
    }
}
