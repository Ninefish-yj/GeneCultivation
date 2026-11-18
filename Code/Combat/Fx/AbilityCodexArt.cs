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
                case "Flame": return CombatFxArt.GlyphFlame;
                case "Bolt": return CombatFxArt.GlyphBolt;
                case "IceCrystal": return CombatFxArt.GlyphIceCrystal;
                case "ShadowArc": return CombatFxArt.GlyphShadowArc;
                case "BloodDrop": return CombatFxArt.GlyphBloodDrop;
                case "Vapor": return CombatFxArt.GlyphVapor;
                case "Eye": return CombatFxArt.DetailedSoulLantern;
                case "Hourglass": return CombatFxArt.DetailedTimeHourglass;
                case "MetalEdge": return CombatFxArt.MetalSlash;
                case "Prism": return CombatFxArt.MegaBurst;
                case "Rock": return CombatFxArt.EarthRock;
                case "Sigil": return CombatFxArt.RuneRing;
                case "Star": return CombatFxArt.MangaBurstStar;
                case "Vine": return CombatFxArt.WoodVine;
                case "Wave": return CombatFxArt.WaterWave;
                case "WindEdge": return CombatFxArt.WindBlade;
                case "HolyRay": return CombatFxArt.HolyLight;
                case "Claw": return CombatFxArt.MetalSlash;
                case "BoneScythe": return CombatFxArt.DetailedSoulChain;
                default: return CombatFxArt.RuneRing;
            }
        }

        internal static Color Tint(AbilityCodexEntry pEntry)
        {
            uint rgb = pEntry != null ? pEntry.Rgb : 0xFFFFFF;
            return new Color(((rgb >> 16) & 255) / 255f, ((rgb >> 8) & 255) / 255f, (rgb & 255) / 255f, 1f);
        }
    }
}
