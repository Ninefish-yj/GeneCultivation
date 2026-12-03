using System;
using UnityEngine;

namespace Code.Combat.Fx
{
    internal static partial class CombatFxArt
    {
        private static Sprite[] _hitStars;
        internal static Sprite[] HitStars { get { EnsureInit(); return _hitStars; } }
        private static Sprite[] _sparks;
        internal static Sprite[] Sparks { get { EnsureInit(); return _sparks; } }
        private static Sprite[] _debris;
        internal static Sprite[] Debris { get { EnsureInit(); return _debris; } }
        private static Sprite[] _dust;
        internal static Sprite[] Dust { get { EnsureInit(); return _dust; } }
        private static Sprite[] _rings;
        internal static Sprite[] Rings { get { EnsureInit(); return _rings; } }
        private static Sprite[] _shocks;
        internal static Sprite[] Shocks { get { EnsureInit(); return _shocks; } }
        private static Sprite _glint;
        internal static Sprite Glint { get { EnsureInit(); return _glint; } }
        private static Sprite _burst;
        internal static Sprite Burst { get { EnsureInit(); return _burst; } }
        private static Sprite _white;
        internal static Sprite White { get { EnsureInit(); return _white; } }

        private static Sprite _deepAwakenHex;
        internal static Sprite DeepAwakenHexRings { get { EnsureInit(); return _deepAwakenHex; } }

        private static Sprite _customCircle;
        internal static Sprite CustomCircle { get { EnsureInit(); return _customCircle; } }

        private static Sprite _detailedFireVortex;
        internal static Sprite DetailedFireVortex { get { EnsureInit(); return _detailedFireVortex; } }
        private static Sprite _detailedIceLotus;
        internal static Sprite DetailedIceLotus { get { EnsureInit(); return _detailedIceLotus; } }
        private static Sprite _detailedStormCloud;
        internal static Sprite DetailedStormCloud { get { EnsureInit(); return _detailedStormCloud; } }
        private static Sprite _detailedWaterSpout;
        internal static Sprite DetailedWaterSpout { get { EnsureInit(); return _detailedWaterSpout; } }
        private static Sprite _detailedWindCyclone;
        internal static Sprite DetailedWindCyclone { get { EnsureInit(); return _detailedWindCyclone; } }
        private static Sprite _detailedRockSpikes;
        internal static Sprite DetailedRockSpikes { get { EnsureInit(); return _detailedRockSpikes; } }
        private static Sprite _detailedMetalLotus;
        internal static Sprite DetailedMetalLotus { get { EnsureInit(); return _detailedMetalLotus; } }
        private static Sprite _detailedIceBladeArray;
        internal static Sprite DetailedIceBladeArray { get { EnsureInit(); return _detailedIceBladeArray; } }
        private static Sprite _detailedMagnetField;
        internal static Sprite DetailedMagnetField { get { EnsureInit(); return _detailedMagnetField; } }
        private static Sprite _detailedTectonicRift;
        internal static Sprite DetailedTectonicRift { get { EnsureInit(); return _detailedTectonicRift; } }
        private static Sprite _detailedSeaUpsideDown;
        internal static Sprite DetailedSeaUpsideDown { get { EnsureInit(); return _detailedSeaUpsideDown; } }
        private static Sprite _detailedThunderPrison;
        internal static Sprite DetailedThunderPrison { get { EnsureInit(); return _detailedThunderPrison; } }
        private static Sprite _detailedSilentBurst;
        internal static Sprite DetailedSilentBurst { get { EnsureInit(); return _detailedSilentBurst; } }
        private static Sprite _detailedWorldTree;
        internal static Sprite DetailedWorldTree { get { EnsureInit(); return _detailedWorldTree; } }
        private static Sprite _detailedHolyWheel;
        internal static Sprite DetailedHolyWheel { get { EnsureInit(); return _detailedHolyWheel; } }
        private static Sprite _detailedAbyssRift;
        internal static Sprite DetailedAbyssRift { get { EnsureInit(); return _detailedAbyssRift; } }
        private static Sprite _detailedVoidDistortion;
        internal static Sprite DetailedVoidDistortion { get { EnsureInit(); return _detailedVoidDistortion; } }
        private static Sprite _detailedSoulLantern;
        internal static Sprite DetailedSoulLantern { get { EnsureInit(); return _detailedSoulLantern; } }
        private static Sprite _detailedRuneMandal;
        internal static Sprite DetailedRuneMandal { get { EnsureInit(); return _detailedRuneMandal; } }
        private static Sprite _detailedSealArray;
        internal static Sprite DetailedSealArray { get { EnsureInit(); return _detailedSealArray; } }
        private static Sprite _detailedHealingBloom;
        internal static Sprite DetailedHealingBloom { get { EnsureInit(); return _detailedHealingBloom; } }
        private static Sprite _detailedPoisonBloom;
        internal static Sprite DetailedPoisonBloom { get { EnsureInit(); return _detailedPoisonBloom; } }
        private static Sprite _detailedTimeHourglass;
        internal static Sprite DetailedTimeHourglass { get { EnsureInit(); return _detailedTimeHourglass; } }
        private static Sprite _detailedSoulChain;
        internal static Sprite DetailedSoulChain { get { EnsureInit(); return _detailedSoulChain; } }
        private static Sprite _detailedBloodMoon;
        internal static Sprite DetailedBloodMoon { get { EnsureInit(); return _detailedBloodMoon; } }
        private static Sprite _detailedStarChart;
        internal static Sprite DetailedStarChart { get { EnsureInit(); return _detailedStarChart; } }
        private static Sprite _detailedGlassShatter;
        internal static Sprite DetailedGlassShatter { get { EnsureInit(); return _detailedGlassShatter; } }
        private static Sprite _detailedCompositeShockRings;
        internal static Sprite DetailedCompositeShockRings { get { EnsureInit(); return _detailedCompositeShockRings; } }
        private static Sprite _detailedDebrisCone;
        internal static Sprite DetailedDebrisCone { get { EnsureInit(); return _detailedDebrisCone; } }

        private static Sprite _atomRing;
        internal static Sprite AtomRing { get { EnsureInit(); return _atomRing; } }
        private static Sprite _atomArc;
        internal static Sprite AtomArc { get { EnsureInit(); return _atomArc; } }
        private static Sprite _atomShard;
        internal static Sprite AtomShard { get { EnsureInit(); return _atomShard; } }
        private static Sprite _atomChain;
        internal static Sprite AtomChain { get { EnsureInit(); return _atomChain; } }
        private static Sprite _atomBeam;
        internal static Sprite AtomBeam { get { EnsureInit(); return _atomBeam; } }
        private static Sprite _atomPillar;
        internal static Sprite AtomPillar { get { EnsureInit(); return _atomPillar; } }
        private static Sprite _atomOrb;
        internal static Sprite AtomOrb { get { EnsureInit(); return _atomOrb; } }
        private static Sprite _atomRune;
        internal static Sprite AtomRune { get { EnsureInit(); return _atomRune; } }
        private static Sprite _atomSmoke;
        internal static Sprite AtomSmoke { get { EnsureInit(); return _atomSmoke; } }
        private static Sprite _atomSpark;
        internal static Sprite AtomSpark { get { EnsureInit(); return _atomSpark; } }
        private static Sprite _atomCrack;
        internal static Sprite AtomCrack { get { EnsureInit(); return _atomCrack; } }
        private static Sprite _atomWave;
        internal static Sprite AtomWave { get { EnsureInit(); return _atomWave; } }
        private static Sprite _atomBlade;
        internal static Sprite AtomBlade { get { EnsureInit(); return _atomBlade; } }
        private static Sprite _atomCrescent;
        internal static Sprite AtomCrescent { get { EnsureInit(); return _atomCrescent; } }
        private static Sprite _atomHalfMoon;
        internal static Sprite AtomHalfMoon { get { EnsureInit(); return _atomHalfMoon; } }
        private static Sprite _atomArrow;
        internal static Sprite AtomArrow { get { EnsureInit(); return _atomArrow; } }
        private static Sprite _atomDiscBlade;
        internal static Sprite AtomDiscBlade { get { EnsureInit(); return _atomDiscBlade; } }
        private static Sprite _atomCurrent;
        internal static Sprite AtomCurrent { get { EnsureInit(); return _atomCurrent; } }
        private static Sprite _atomLink;
        internal static Sprite AtomLink { get { EnsureInit(); return _atomLink; } }
        private static Sprite _atomStrand;
        internal static Sprite AtomStrand { get { EnsureInit(); return _atomStrand; } }
        private static Sprite _atomClockHand;
        internal static Sprite AtomClockHand { get { EnsureInit(); return _atomClockHand; } }
        private static Sprite _atomSandFlow;
        internal static Sprite AtomSandFlow { get { EnsureInit(); return _atomSandFlow; } }
        private static Sprite _atomTimeRipple;
        internal static Sprite AtomTimeRipple { get { EnsureInit(); return _atomTimeRipple; } }
        private static Sprite _atomPortal;
        internal static Sprite AtomPortal { get { EnsureInit(); return _atomPortal; } }
        private static Sprite _atomFoldSeam;
        internal static Sprite AtomFoldSeam { get { EnsureInit(); return _atomFoldSeam; } }
        private static Sprite _atomGravityLens;
        internal static Sprite AtomGravityLens { get { EnsureInit(); return _atomGravityLens; } }
        private static Sprite _atomFateThread;
        internal static Sprite AtomFateThread { get { EnsureInit(); return _atomFateThread; } }
        private static Sprite _atomConstellation;
        internal static Sprite AtomConstellation { get { EnsureInit(); return _atomConstellation; } }
        private static Sprite _atomDiceMark;
        internal static Sprite AtomDiceMark { get { EnsureInit(); return _atomDiceMark; } }
        private static Sprite _atomBoneSpike;
        internal static Sprite AtomBoneSpike { get { EnsureInit(); return _atomBoneSpike; } }
        private static Sprite _atomUnderworldMist;
        internal static Sprite AtomUnderworldMist { get { EnsureInit(); return _atomUnderworldMist; } }
        private static Sprite _atomSoulFlame;
        internal static Sprite AtomSoulFlame { get { EnsureInit(); return _atomSoulFlame; } }
        private static Sprite _atomVineWhip;
        internal static Sprite AtomVineWhip { get { EnsureInit(); return _atomVineWhip; } }
        private static Sprite _atomSporeCloud;
        internal static Sprite AtomSporeCloud { get { EnsureInit(); return _atomSporeCloud; } }
        private static Sprite _atomHeartbeatRing;
        internal static Sprite AtomHeartbeatRing { get { EnsureInit(); return _atomHeartbeatRing; } }
        private static Sprite _domainVeil;
        internal static Sprite DomainVeil { get { EnsureInit(); return _domainVeil; } }

        private static int _initState;

        private static void EnsureInit()
        {
            if (_initState != 0) return;
            _initState = 1;
            try
            {
                _initState = Init() ? 2 : 0;
            }
            catch (Exception e)
            {
                _initState = 0;
                Code.Core.DSDebug.Error("[CombatFxArt] 初始化异常: " + e.Message);
            }
        }

        private static bool Init()
        {
            try
            {
                _hitStars = new[]
                {
                    Make(9, 9, (x, y) => Star5At(x, y, 9, 9, 4.2f)),
                    Make(13, 13, (x, y) => Star5At(x, y, 13, 13, 6.1f)),
                    Make(17, 17, (x, y) => Star5At(x, y, 17, 17, 8.0f))
                };
                _sparks = new[]
                {
                    Make(5, 5, (x, y) => Diamond(x, y, 5, 5, 1.6f)),
                    Make(7, 7, (x, y) => Diamond(x, y, 7, 7, 2.4f)),
                    Make(9, 9, (x, y) => Diamond(x, y, 9, 9, 3.2f)),
                    Make(3, 9, (x, y) => Bar(x, y, 3, 9, 0.9f)),
                    Make(5, 13, (x, y) => Bar(x, y, 5, 13, 1.5f))
                };
                _debris = new[]
                {
                    Make(7, 7, (x, y) => Hash(x, y, 7, 0.45f)),
                    Make(8, 8, (x, y) => Hash(x, y, 8, 0.40f)),
                    Make(9, 9, (x, y) => Hash(x, y, 9, 0.38f)),
                    Make(11, 11, (x, y) => Hash(x, y, 11, 0.34f))
                };
                _dust = new[]
                {
                    Make(9, 9, (x, y) => SoftDot(x, y, 9, 9, 4.2f)),
                    Make(13, 13, (x, y) => SoftDot(x, y, 13, 13, 6.0f)),
                    Make(17, 17, (x, y) => SoftDot(x, y, 17, 17, 8.0f)),
                    Make(23, 23, (x, y) => SoftDot(x, y, 23, 23, 11.0f))
                };
                _rings = new[]
                {
                    Make(17, 17, (x, y) => Ring(x, y, 17, 17, 8.0f, 0.62f, 1.0f)),
                    Make(25, 25, (x, y) => Ring(x, y, 25, 25, 12.0f, 0.66f, 1.0f)),
                    Make(33, 33, (x, y) => Ring(x, y, 33, 33, 16.0f, 0.70f, 1.0f))
                };
                _shocks = new[]
                {
                    Make(25, 25, (x, y) => Ring(x, y, 25, 25, 12.0f, 0.55f, 0.9f)),
                    Make(41, 41, (x, y) => Ring(x, y, 41, 41, 20.0f, 0.58f, 0.9f)),
                    Make(57, 57, (x, y) => Ring(x, y, 57, 57, 28.0f, 0.62f, 0.9f))
                };
                _glint = Make(48, 48, (x, y) => MangaGlintAt(x, y, 48, 48), DesignPpu(9, 48));
                _burst = Make(64, 64, (x, y) => MiniBurstAt(x, y, 64, 64), DesignPpu(21, 64));
                _white = Make(1, 1, (x, y) => 1f);
                _deepAwakenHex = Make(48, 48, (x, y) => HexRingsAt(x, y, 48, 48), DesignPpu(16, 48));
                _detailedFireVortex = MakeDetailedFireVortex(160, 160);
                _detailedIceLotus = MakeDetailedIceLotus(160, 160);
                _detailedStormCloud = MakeDetailedStormCloud(160, 160);
                _detailedWaterSpout = MakeDetailedWaterSpout(160, 160);
                _detailedWindCyclone = MakeDetailedWindCyclone(160, 160);
                _detailedRockSpikes = MakeDetailedRockSpikes(160, 160);
                _detailedMetalLotus = MakeDetailedMetalLotus(160, 160);
                _detailedWorldTree = MakeDetailedWorldTree(160, 160);
                _detailedHolyWheel = MakeDetailedHolyWheel(160, 160);
                _detailedAbyssRift = MakeDetailedAbyssRift(160, 160);
                _detailedVoidDistortion = MakeDetailedVoidDistortion(160, 160);
                _detailedSoulLantern = MakeDetailedSoulLantern(160, 160);
                _detailedRuneMandal = MakeDetailedRuneMandal(160, 160);
                _detailedSealArray = MakeDetailedSealArray(160, 160);
                _detailedHealingBloom = MakeDetailedHealingBloom(160, 160);
                _detailedPoisonBloom = MakeDetailedPoisonBloom(160, 160);
                _detailedTimeHourglass = MakeDetailedTimeHourglass(160, 160);
                _detailedSoulChain = MakeDetailedSoulChain(160, 160);
                _detailedBloodMoon = MakeDetailedBloodMoon(160, 160);
                _detailedStarChart = MakeDetailedStarChart(160, 160);
                _detailedGlassShatter = MakeDetailedGlassShatter(160, 160);
                _detailedCompositeShockRings = MakeDetailedCompositeShockRings(160, 160);
                _detailedDebrisCone = MakeDetailedDebrisCone(160, 160);
                _detailedIceBladeArray = MakeDetailedIceBladeArray(160, 160);
                _detailedMagnetField = MakeDetailedMagnetField(160, 160);
                _detailedTectonicRift = MakeDetailedTectonicRift(160, 160);
                _detailedSeaUpsideDown = MakeDetailedSeaUpsideDown(160, 160);
                _detailedThunderPrison = MakeDetailedThunderPrison(160, 160);
                _detailedSilentBurst = MakeDetailedSilentBurst(160, 160);
                _atomRing = MakeAtomRing(96, 96);
                _atomArc = MakeAtomArc(96, 96);
                _atomShard = MakeAtomShard(96, 96);
                _atomChain = MakeAtomChain(96, 96);
                _atomBeam = MakeAtomBeam(96, 96);
                _atomPillar = MakeAtomPillar(96, 96);
                _atomOrb = MakeAtomOrb(96, 96);
                _atomRune = MakeAtomRune(96, 96);
                _atomSmoke = MakeAtomSmoke(96, 96);
                _atomSpark = MakeAtomSpark(96, 96);
                _atomCrack = MakeAtomCrack(96, 96);
                _atomWave = MakeAtomWave(96, 96);
                _atomBlade = MakeAtomBlade(96, 96);
                _atomCrescent = MakeAtomCrescent(96, 96);
                _atomHalfMoon = MakeAtomHalfMoon(96, 96);
                _atomArrow = MakeAtomArrow(96, 96);
                _atomDiscBlade = MakeAtomDiscBlade(96, 96);
                _atomCurrent = MakeAtomCurrent(96, 96);
                _atomLink = MakeAtomLink(96, 96);
                _atomStrand = MakeAtomStrand(96, 96);
                _atomClockHand = MakeAtomClockHand(96, 96);
                _atomSandFlow = MakeAtomSandFlow(96, 96);
                _atomTimeRipple = MakeAtomTimeRipple(96, 96);
                _atomPortal = MakeAtomPortal(96, 96);
                _atomFoldSeam = MakeAtomFoldSeam(96, 96);
                _atomGravityLens = MakeAtomGravityLens(96, 96);
                _atomFateThread = MakeAtomFateThread(96, 96);
                _atomConstellation = MakeAtomConstellation(96, 96);
                _atomDiceMark = MakeAtomDiceMark(96, 96);
                _atomBoneSpike = MakeAtomBoneSpike(96, 96);
                _atomUnderworldMist = MakeAtomUnderworldMist(96, 96);
                _atomSoulFlame = MakeAtomSoulFlame(96, 96);
                _atomVineWhip = MakeAtomVineWhip(96, 96);
                _atomSporeCloud = MakeAtomSporeCloud(96, 96);
                _atomHeartbeatRing = MakeAtomHeartbeatRing(96, 96);
                _atomGroundDisc = MakeAtomGroundDisc(96, 96);
                _atomLightVolume = MakeAtomLightVolume(96, 96);
                _domainVeil = MakeDomainVeil(96, 96);
                _shiftRings = MakeShiftRings(160);
                _handRuneRing = MakeHandRuneRing(128, 128);
                _handDivineCircle = MakeHandDivineCircle(128, 128);
                _handDivineVision = MakeHandDivineVision(128, 128);
                _handBurst = MakeHandBurst(64, 64);
                _handCrack = MakeHandCrack(64, 64);
                _handRuneGlow = MakeHandRuneGlow(64, 64);
                _handAsh = MakeHandAsh(64, 64);
                _handEmber = MakeHandEmber(64, 64);
                _handScorch = MakeHandScorch(64, 64);
                _handWaterStain = MakeHandWaterStain(64, 64);
                _handVoidWarp = MakeHandVoidWarp(64, 64);
                _handSparkAir = MakeHandSparkAir(64, 64);
                _handMist = MakeHandMist(64, 64);
                _handEmbersFloat = MakeHandEmbersFloat(64, 64);
                _handSoulWisp = MakeHandSoulWisp(64, 64);
                _handCultivatorMark = MakeHandCultivatorMark(64, 64);
                WarmFlipbooks();
                ScreenFxLayer.Warmup();
                try { _customCircle = Code.UI.GeneIconCache.GetUiIcon("ui/fx_circle"); }
                catch (System.Exception dsEx) { _customCircle = null; Code.Core.DSDebug.Verbose("[CombatFxArt] 可选图 ui/fx_circle 加载失败: " + dsEx.Message); }
                ApplyExternalOverrides();
                FlushAtlas();
                return true;
            }
            catch (Exception e)
            {
                Code.Core.DSDebug.Error("[CombatFxArt] 精灵生成失败: " + e.Message);
                return false;
            }
        }

    }
}
