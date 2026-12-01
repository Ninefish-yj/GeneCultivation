using System;
using System.Collections.Generic;
using UnityEngine;

namespace Code.Combat.Fx
{
    public static partial class CombatFxDirector
    {
        public static void AscensionCeremony(Actor actor)
        {
            try
            {
                if (actor == null) return;
                Vector2 pos = AnchorOf(actor, actor.current_position);
                if (!CanFull(pos)) return;
                pos.y += FxAnchors.BodyCenterOffset;
                Color gold = new Color(1f, 0.85f, 0.3f);
                CombatFxCinema.SlowMo(0.25f, 1.2f);
                CombatFxCinema.Freeze(0.35f);
                CombatFxCinema.Dim(0.5f, new Color(0.02f, 0.02f, 0.06f), 0.5f, vignette: true);
                _ascendVeilTimer = 1.1f;
                CombatFxCore.Spawn(CombatFxArt.Shocks[2], pos, 0.12f, 0.9f, FxLayer.Cine, 10)
                    .Color(gold, new Color(gold.r, gold.g, gold.b, 0f))
                    .Sized(0.2f, 0.5f);
                CombatFxCore.Spawn(CombatFxArt.Rings[2], pos, 0.12f, 1.1f, FxLayer.Cine, 5)
                    .Color(new Color(1f, 0.95f, 0.7f), new Color(1f, 0.8f, 0.3f, 0f))
                    .Sized(0.25f, 0.62f);
                for (int i = 0; i < 10; i++)
                {
                    float ang = UnityEngine.Random.Range(0f, Mathf.PI * 2f);
                    float spd = UnityEngine.Random.Range(3f, 8f);
                    CombatFxCore.Spawn(CombatFxArt.HitStars[UnityEngine.Random.Range(0, CombatFxArt.HitStars.Length)],
                        pos, 0.1f, UnityEngine.Random.Range(0.5f, 0.9f), FxLayer.Cine, 20)
                        .Color(gold, new Color(gold.r, gold.g, gold.b, 0f)).Sized(0.035f, 0.012f)
                        .Moving(new Vector2(Mathf.Cos(ang), Mathf.Sin(ang)) * spd, UnityEngine.Random.Range(2f, 5f), 0.5f, 0f);
                }
                DragonSerpentFx.Start(actor, new Color(0.75f, 0.9f, 1f), gold, 2.4f);
                MusicBox.playSound("event:/SFX/POWERS/Inspiration", pos.x, pos.y, false, false);
                MusicBox.playSound("event:/SFX/EXPLOSIONS/ExplosionMeteorite", pos.x, pos.y, false, false);
            }
            catch (Exception e)
            {
                Code.Core.DSDebug.Verbose("[CombatFx] AscensionCeremony: " + e.Message);
            }
        }
    }
}
