using UnityEngine;

namespace Code.Combat.Fx
{
    public static partial class CombatFx
    {
        public static void BladeDownfall(Vector2 pPos, Color pColor, int pTier)
        {
            try
            {
                Shockwave(pPos, pColor, pTier, 1.8f);
            }
            catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
        }
    }
}
