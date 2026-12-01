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
                MusicBox.playSound("event:/SFX/HIT/HitMetal", pos.x, pos.y, false, false);
            }
            catch (Exception e)
            {
                Code.Core.DSDebug.Verbose("[CombatFx] ChainArc: " + e.Message);
            }
        }
    }
}
