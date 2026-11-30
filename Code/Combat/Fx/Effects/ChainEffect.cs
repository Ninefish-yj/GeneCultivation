using System;
using System.Collections.Generic;
using UnityEngine;

namespace Code.Combat.Fx
{
    public static partial class CombatFxDirector
    {
        public static void ChainArc(Actor victim)
        {
            try
            {
                if (victim == null || !victim.isAlive()) return;
                Vector2 pos = AnchorOf(victim, victim.current_position);
                if (!CanFull(pos)) return;
                pos.y += FxAnchors.BodyCenterOffset;
                CombatFxSound.Play(CombatFxSound.HitMetal, pos);
            }
            catch (Exception e)
            {
                Code.Core.DSDebug.Verbose("[CombatFx] ChainArc: " + e.Message);
            }
        }
    }
}
