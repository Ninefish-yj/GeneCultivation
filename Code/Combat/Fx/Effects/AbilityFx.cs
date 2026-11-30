using System;
using UnityEngine;

namespace Code.Combat.Fx
{
    public static class AbilityFx
    {
        internal static float UnitScale(Actor a)
        {
            if (a == null || a.asset == null) return 1f;
            return Mathf.Max(0.3f, (float)a.asset.actor_size / 13f);
        }
    }
}
