// ============================================================
// 文件: AbilityCodexArt.cs
// 职责: 图鉴图元键 → CombatFxArt 精灵；每条超能显式指定自己的图元键。
// ============================================================

using Code.Realm.AbilityCodex;
using UnityEngine;

namespace Code.Combat.Fx
{
    internal static class AbilityCodexArt
    {
        internal static Sprite Resolve(string pKey)
        {
            return TryResolve(pKey) ?? CombatFxArt.DetailedRuneMandal;
        }

        /// <summary>已知图元键返回精灵，未知键（如 RuneRing/DivineCircle）返回 null。</summary>
        internal static Sprite TryResolve(string pKey)
        {
            switch (pKey)
            {
                case "DetailedFireVortex": return CombatFxArt.DetailedFireVortex;
                case "DetailedIceLotus": return CombatFxArt.DetailedIceLotus;
                case "DetailedStormCloud": return CombatFxArt.DetailedStormCloud;
                case "DetailedWaterSpout": return CombatFxArt.DetailedWaterSpout;
                case "DetailedWindCyclone": return CombatFxArt.DetailedWindCyclone;
                case "DetailedRockSpikes": return CombatFxArt.DetailedRockSpikes;
                case "DetailedMetalLotus": return CombatFxArt.DetailedMetalLotus;
                case "DetailedWorldTree": return CombatFxArt.DetailedWorldTree;
                case "DetailedHolyWheel": return CombatFxArt.DetailedHolyWheel;
                case "DetailedAbyssRift": return CombatFxArt.DetailedAbyssRift;
                case "DetailedVoidDistortion": return CombatFxArt.DetailedVoidDistortion;
                case "DetailedSoulLantern": return CombatFxArt.DetailedSoulLantern;
                case "DetailedBloodMoon": return CombatFxArt.DetailedBloodMoon;
                case "DetailedTimeHourglass": return CombatFxArt.DetailedTimeHourglass;
                case "DetailedStarChart": return CombatFxArt.DetailedStarChart;
                case "DetailedSoulChain": return CombatFxArt.DetailedSoulChain;
                case "DetailedCompositeShockRings": return CombatFxArt.DetailedCompositeShockRings;
                case "DetailedPoisonBloom": return CombatFxArt.DetailedPoisonBloom;
                case "DetailedHealingBloom": return CombatFxArt.DetailedHealingBloom;
                case "DetailedRuneMandal": return CombatFxArt.DetailedRuneMandal;
                case "DetailedSealArray": return CombatFxArt.DetailedSealArray;
                case "DetailedGlassShatter": return CombatFxArt.DetailedGlassShatter;
                case "DetailedDebrisCone": return CombatFxArt.DetailedDebrisCone;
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
