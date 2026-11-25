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
                case "RuneRing": return CombatFxArt.HandRuneRing;
                case "DivineCircle": return CombatFxArt.HandDivineCircle;
                case "DivineVision": return CombatFxArt.HandDivineVision;
                case "Burst": return CombatFxArt.HandBurst;
                case "HandCrack": return CombatFxArt.HandCrack;
                case "HandRuneGlow": return CombatFxArt.HandRuneGlow;
                case "HandAsh": return CombatFxArt.HandAsh;
                case "HandEmber": return CombatFxArt.HandEmber;
                case "HandScorch": return CombatFxArt.HandScorch;
                case "HandWaterStain": return CombatFxArt.HandWaterStain;
                case "HandVoidWarp": return CombatFxArt.HandVoidWarp;
                case "HandSparkAir": return CombatFxArt.HandSparkAir;
                case "HandMist": return CombatFxArt.HandMist;
                case "HandEmbersFloat": return CombatFxArt.HandEmbersFloat;
                case "HandSoulWisp": return CombatFxArt.HandSoulWisp;
                case "HandCultivatorMark": return CombatFxArt.HandCultivatorMark;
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
                case "DetailedIceBladeArray": return CombatFxArt.DetailedIceBladeArray;
                case "DetailedMagnetField": return CombatFxArt.DetailedMagnetField;
                case "DetailedTectonicRift": return CombatFxArt.DetailedTectonicRift;
                case "DetailedSeaUpsideDown": return CombatFxArt.DetailedSeaUpsideDown;
                case "DetailedThunderPrison": return CombatFxArt.DetailedThunderPrison;
                case "DetailedSilentBurst": return CombatFxArt.DetailedSilentBurst;
                // v0.51 原子库
                case "AtomRing": return CombatFxArt.AtomRing;
                case "AtomArc": return CombatFxArt.AtomArc;
                case "AtomShard": return CombatFxArt.AtomShard;
                case "AtomChain": return CombatFxArt.AtomChain;
                case "AtomBeam": return CombatFxArt.AtomBeam;
                case "AtomPillar": return CombatFxArt.AtomPillar;
                case "AtomOrb": return CombatFxArt.AtomOrb;
                case "AtomRune": return CombatFxArt.AtomRune;
                case "AtomSmoke": return CombatFxArt.AtomSmoke;
                case "AtomSpark": return CombatFxArt.AtomSpark;
                case "AtomCrack": return CombatFxArt.AtomCrack;
                case "AtomWave": return CombatFxArt.AtomWave;
                case "AtomBlade": return CombatFxArt.AtomBlade;
                case "AtomCrescent": return CombatFxArt.AtomCrescent;
                case "AtomHalfMoon": return CombatFxArt.AtomHalfMoon;
                case "AtomArrow": return CombatFxArt.AtomArrow;
                case "AtomDiscBlade": return CombatFxArt.AtomDiscBlade;
                case "AtomCurrent": return CombatFxArt.AtomCurrent;
                case "AtomLink": return CombatFxArt.AtomLink;
                case "AtomStrand": return CombatFxArt.AtomStrand;
                case "AtomClockHand": return CombatFxArt.AtomClockHand;
                case "AtomSandFlow": return CombatFxArt.AtomSandFlow;
                case "AtomTimeRipple": return CombatFxArt.AtomTimeRipple;
                case "AtomPortal": return CombatFxArt.AtomPortal;
                case "AtomFoldSeam": return CombatFxArt.AtomFoldSeam;
                case "AtomGravityLens": return CombatFxArt.AtomGravityLens;
                case "AtomFateThread": return CombatFxArt.AtomFateThread;
                case "AtomConstellation": return CombatFxArt.AtomConstellation;
                case "AtomDiceMark": return CombatFxArt.AtomDiceMark;
                case "AtomBoneSpike": return CombatFxArt.AtomBoneSpike;
                case "AtomUnderworldMist": return CombatFxArt.AtomUnderworldMist;
                case "AtomSoulFlame": return CombatFxArt.AtomSoulFlame;
                case "AtomVineWhip": return CombatFxArt.AtomVineWhip;
                case "AtomSporeCloud": return CombatFxArt.AtomSporeCloud;
                case "AtomHeartbeatRing": return CombatFxArt.AtomHeartbeatRing;
                // v0.59.42：位移断口环（图库实机预览与导出用；不在技能规格表里，属效果图元）
                case "ShiftRing0": return CombatFxArt.ShiftRings != null && CombatFxArt.ShiftRings.Length > 0 ? CombatFxArt.ShiftRings[0] : null;
                case "ShiftRing1": return CombatFxArt.ShiftRings != null && CombatFxArt.ShiftRings.Length > 1 ? CombatFxArt.ShiftRings[1] : null;
                case "ShiftRing2": return CombatFxArt.ShiftRings != null && CombatFxArt.ShiftRings.Length > 2 ? CombatFxArt.ShiftRings[2] : null;
                default: return null;
            }
        }

        /// <summary>v0.57.0：元素类图元（火/雷/水/风/烟/爆）返回循环序列帧。</summary>
        internal static bool TryResolveFrames(string pKey, out FxFlipbook pBook)
        {
            return CombatFxArt.TryFlipForKey(pKey, out pBook);
        }

        internal static Color Tint(AbilityCodexEntry pEntry)
        {
            uint rgb = pEntry != null ? pEntry.Rgb : 0xFFFFFF;
            return new Color(((rgb >> 16) & 255) / 255f, ((rgb >> 8) & 255) / 255f, (rgb & 255) / 255f, 1f);
        }
    }
}
