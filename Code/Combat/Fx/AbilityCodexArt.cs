
using Code.Realm.AbilityCodex;
using UnityEngine;

namespace Code.Combat.Fx
{
    internal static class AbilityCodexArt
    {
        internal static Sprite Resolve(string pKey)
        {
            return TryResolve(pKey) ?? CombatFxArt.HandRuneRing;
        }

        internal static Sprite TryResolve(string pKey)
        {
            switch (pKey)
            {
                case "RuneRing": return CombatFxArt.HandRuneRing;
                case "HandDivineCircle": return CombatFxArt.HandDivineCircle;
                case "HandRuneGlow": return CombatFxArt.HandRuneGlow;
                case "HandAsh": return CombatFxArt.HandAsh;
                case "HandEmber": return CombatFxArt.HandEmber;
                case "HandScorch": return CombatFxArt.HandScorch;
                case "HandEmbersFloat": return CombatFxArt.HandEmbersFloat;
                case "DetailedFireVortex": return CombatFxArt.DetailedFireVortex;
                case "AtomBeam": return CombatFxArt.AtomBeam;
                default: return null;
            }
        }

        internal static Color Tint(AbilityCodexEntry pEntry)
        {
            uint rgb = pEntry != null ? pEntry.Rgb : 0xFFFFFF;
            return new Color(((rgb >> 16) & 255) / 255f, ((rgb >> 8) & 255) / 255f, (rgb & 255) / 255f, 1f);
        }
    }
}
