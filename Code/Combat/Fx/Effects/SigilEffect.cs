using UnityEngine;

namespace Code.Combat.Fx
{
    public static partial class CombatFx
    {
        public static void SigilDomain(Vector2 pPos, string pElement, Color pColor, int pTier, float pRadius, float pLife = 1.4f, string pCategory = null, string pEntryName = null)
        {
            try { ElementSigilFx.ShowDomain(pPos, pElement, pColor, pTier, pRadius, pLife, pCategory, pEntryName); } catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
        }
    }
}
