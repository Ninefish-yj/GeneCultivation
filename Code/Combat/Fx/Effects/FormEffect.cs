using UnityEngine;

namespace Code.Combat.Fx
{
    public static partial class CombatFx
    {
        public static void Play(FxForm pForm, Vector2 pPos, Color pColor, int pTier, string pElement = null)
        {
            FxChoreography.Play(pForm, pPos, pColor, pTier, pElement);
            VanillaBase(pPos, pColor, pTier, pElement);
        }

        public static void VanillaBase(Vector2 pPos, Color pColor, int pTier, string pElement)
        {
            try
            {
                if (World.world == null) return;
                if (pTier < 6) return;
                string fx = pTier >= 12 ? "fx_plasma_ball_explosion" : "fx_fireball_explosion";
                EffectsLibrary.spawnAt(fx, new Vector3(pPos.x, pPos.y, 0f), Mathf.Lerp(0.35f, 0.85f, Mathf.Clamp01(pTier / 13f)));
            }
            catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
        }
    }
}
