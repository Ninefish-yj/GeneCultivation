
using System.Collections.Generic;
using Code.Core;
using Code.UI;
using UnityEngine;

namespace Code.Realm
{
    public static class RealmBreakthroughFx
    {        public static void PlayBreakthroughAscension(Actor actor, int tier, bool force = false)
        {
            try
            {
                if (actor == null || !actor.isAlive()) return;
                if (World.world == null || !MapBox.isRenderGameplay()) return;
                if (!force && Code.Core.AnnualTickManager.IsHighSpeed) return;

                Vector2 pos = actor.current_position;

                if (tier == 1)
                {
                    PlayAwakeningGlimmer(pos);
                    return;
                }

                float scale;
                Color pillar;
                bool domain = false, shock = false, slowMo = false;

                if (tier <= 3)      { scale = 0.275f; pillar = new Color(1f, 0.9f, 0.5f); }
                else if (tier <= 6) { scale = 0.5f;   pillar = new Color(0.55f, 0.8f, 1f); domain = true; }
                else if (tier <= 9) { scale = 0.625f; pillar = new Color(1f, 0.95f, 0.7f); shock = true; }
                else if (tier <= 12){ scale = 0.75f;  pillar = new Color(0.75f, 0.7f, 1f); shock = true; slowMo = true; }
                else                { scale = 0.95f; pillar = new Color(1f, 0.85f, 0.25f); shock = true; slowMo = true; }

                var core = Code.Combat.Fx.CombatFxCore.Spawn(Code.Combat.Fx.CombatFxArt.Burst,
                    pos + new Vector2(0f, 0.2f), 0.08f, 0.55f, Code.Combat.Fx.FxLayer.Over, 11);
                if (core != null)
                {
                    core.Sized(0.18f * scale, 1.5f * scale);
                    core.Color(new Color(1f, 1f, 1f, 0.95f), pillar, new Color(0f, 0f, 0f, 0f));
                    core.Spin = (UnityEngine.Random.value - 0.5f) * 40f;
                    core.Fps = 10f;
                }

                int sparks = 4 + Mathf.Min(6, tier / 2);
                for (int i = 0; i < sparks; i++)
                {
                    var sp = Code.Combat.Fx.CombatFxCore.Spawn(
                        Code.Combat.Fx.CombatFxArt.Sparks[UnityEngine.Random.Range(0, Code.Combat.Fx.CombatFxArt.Sparks.Length)],
                        pos + new Vector2((UnityEngine.Random.value - 0.5f) * scale, 0.1f),
                        0.1f, UnityEngine.Random.Range(0.6f, 1.1f), Code.Combat.Fx.FxLayer.Over, 12);
                    if (sp != null)
                    {
                        sp.Sized(0.03f * scale, 0.015f * scale);
                        sp.Moving(new Vector2((UnityEngine.Random.value - 0.5f) * 1.5f, UnityEngine.Random.Range(2.5f, 5f) * scale), 0f, 0.6f, 0f);
                        sp.Color(pillar, new Color(pillar.r, pillar.g, pillar.b, 0f));
                    }
                }

                if (domain)
                {
                    Code.Combat.Fx.CombatFxDirector.DomainCircle(pos, 1.2f * scale, pillar);
                }

                if (shock)
                {
                    Code.Combat.Fx.CombatFxDirector.Shockwave(pos, 1.6f * scale);
                }

                if (slowMo)
                {
                    Code.Combat.Fx.CombatSpotlight.Focus(actor, null, tier >= 13 ? 2.2f : 1.4f);
                    Code.Combat.Fx.CombatFxCinema.SlowMo(0.35f, 0.28f);
                    Code.Combat.Fx.BreakthroughCameraFx.Play(actor, tier);
                }

                if (tier >= 13)
                {
                    Code.Combat.Fx.CombatFxDirector.Schedule(0.18f, () =>
                    {
                        if (World.world == null) return;
                        Code.Combat.Fx.CombatFxDirector.Shockwave(pos, 2.2f * scale);
                    });
                }
            }
            catch (System.Exception ascEx)
            {
                Code.Core.DSDebug.Warning("[GeneCultivation] 突破升级动画异常: " + ascEx.Message);
            }
        }

        internal static void PlayAwakeningGlimmer(Vector2 pos)
        {
            try
            {
                var sparksArr = Code.Combat.Fx.CombatFxArt.Sparks;
                if (sparksArr == null || sparksArr.Length == 0) return;

                for (int i = 0; i < 3; i++)
                {
                    var sp = Code.Combat.Fx.CombatFxCore.Spawn(
                        sparksArr[UnityEngine.Random.Range(0, sparksArr.Length)],
                        pos + new Vector2((UnityEngine.Random.value - 0.5f) * 0.30f, 0.12f),
                        0.03f, UnityEngine.Random.Range(0.5f, 0.8f), Code.Combat.Fx.FxLayer.Over, 12);
                    if (sp != null)
                    {
                        sp.Sized(0.3f, 0.15f);
                        sp.Moving(new Vector2((UnityEngine.Random.value - 0.5f) * 0.3f, UnityEngine.Random.Range(0.275f, 0.45f)), 0f, 0.6f, 0f);
                        sp.Color(new Color(1f, 0.9f, 0.5f), new Color(1f, 0.85f, 0.4f, 0f));
                    }
                }
            }
            catch (System.Exception glEx)
            {
                Code.Core.DSDebug.Warning("[GeneCultivation] 觉醒初醒微光异常: " + glEx.Message);
            }
        }
    }
}
