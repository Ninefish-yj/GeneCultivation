// ============================================================
// 战斗表现层·程序化精灵工厂（v0.48.5）
// 运行时用 Texture2D 生成像素美术，零素材文件依赖。
// 统一由 BuildSprite 生成（带明暗/描边，Bilinear），
// 颜色由粒子的 Grad 渐变控制；alpha 由图元函数给出。
// ============================================================
using System;
using UnityEngine;

namespace Code.Combat.Fx
{
    internal static partial class CombatFxArt
    {
        /// <summary>命中星形（3 档大小）。</summary>
        private static Sprite[] _hitStars;
        internal static Sprite[] HitStars { get { EnsureInit(); return _hitStars; } }
        /// <summary>火花/斜条（5 变体）。</summary>
        private static Sprite[] _sparks;
        internal static Sprite[] Sparks { get { EnsureInit(); return _sparks; } }
        /// <summary>碎石块（4 变体）。</summary>
        private static Sprite[] _debris;
        internal static Sprite[] Debris { get { EnsureInit(); return _debris; } }
        /// <summary>尘土软斑（4 档）。</summary>
        private static Sprite[] _dust;
        internal static Sprite[] Dust { get { EnsureInit(); return _dust; } }
        /// <summary>细圆环（小/中/大）。</summary>
        private static Sprite[] _rings;
        internal static Sprite[] Rings { get { EnsureInit(); return _rings; } }
        /// <summary>粗冲击波环（小/中/大）。</summary>
        private static Sprite[] _shocks;
        internal static Sprite[] Shocks { get { EnsureInit(); return _shocks; } }
        /// <summary>四芒星闪（48px，原 9px 十字已重绘）。</summary>
        private static Sprite _glint;
        internal static Sprite Glint { get { EnsureInit(); return _glint; } }
        /// <summary>漫画小爆星（64px，小亮核 + 8 根长短交错的锥形芒）。</summary>
        private static Sprite _burst;
        internal static Sprite Burst { get { EnsureInit(); return _burst; } }
        /// <summary>纯白 1×1（暗幕/遮罩用）。</summary>
        private static Sprite _white;
        internal static Sprite White { get { EnsureInit(); return _white; } }

        // v0.50.1：旧线描图元库已移除，仅保留基础像素图元、Detailed* 精细图元与 Atom* 原子。
        private static Sprite _customCircle;
        internal static Sprite CustomCircle { get { EnsureInit(); return _customCircle; } }

        // ---- v0.58.0 精细图元库（160px，设计基准 128，主体+纹样+高光+碎屑多层构造；命名统一 Detailed*）----
        // 元素（12）
        private static Sprite _detailedFireVortex;
        internal static Sprite DetailedFireVortex { get { EnsureInit(); return _detailedFireVortex; } }      // 火焰漩涡
        private static Sprite _detailedIceLotus;
        internal static Sprite DetailedIceLotus { get { EnsureInit(); return _detailedIceLotus; } }        // 冰莲
        private static Sprite _detailedStormCloud;
        internal static Sprite DetailedStormCloud { get { EnsureInit(); return _detailedStormCloud; } }      // 雷暴云
        private static Sprite _detailedWaterSpout;
        internal static Sprite DetailedWaterSpout { get { EnsureInit(); return _detailedWaterSpout; } }      // 水龙卷
        private static Sprite _detailedWindCyclone;
        internal static Sprite DetailedWindCyclone { get { EnsureInit(); return _detailedWindCyclone; } }     // 风旋
        private static Sprite _detailedRockSpikes;
        internal static Sprite DetailedRockSpikes { get { EnsureInit(); return _detailedRockSpikes; } }      // 岩刺群
        private static Sprite _detailedMetalLotus;
        internal static Sprite DetailedMetalLotus { get { EnsureInit(); return _detailedMetalLotus; } }      // 金莲
        private static Sprite _detailedIceBladeArray;
        internal static Sprite DetailedIceBladeArray { get { EnsureInit(); return _detailedIceBladeArray; } } // 万刃剑阵
        private static Sprite _detailedMagnetField;
        internal static Sprite DetailedMagnetField { get { EnsureInit(); return _detailedMagnetField; } }     // 磁极镇域
        private static Sprite _detailedTectonicRift;
        internal static Sprite DetailedTectonicRift { get { EnsureInit(); return _detailedTectonicRift; } }   // 大地裂变
        private static Sprite _detailedSeaUpsideDown;
        internal static Sprite DetailedSeaUpsideDown { get { EnsureInit(); return _detailedSeaUpsideDown; } } // 沧海倒悬
        private static Sprite _detailedThunderPrison;
        internal static Sprite DetailedThunderPrison { get { EnsureInit(); return _detailedThunderPrison; } } // 雷狱囚笼
        private static Sprite _detailedSilentBurst;
        internal static Sprite DetailedSilentBurst { get { EnsureInit(); return _detailedSilentBurst; } }     // 静默域
        private static Sprite _detailedWorldTree;
        internal static Sprite DetailedWorldTree { get { EnsureInit(); return _detailedWorldTree; } }       // 世界树
        private static Sprite _detailedHolyWheel;
        internal static Sprite DetailedHolyWheel { get { EnsureInit(); return _detailedHolyWheel; } }       // 圣光轮
        private static Sprite _detailedAbyssRift;
        internal static Sprite DetailedAbyssRift { get { EnsureInit(); return _detailedAbyssRift; } }       // 深渊裂隙
        private static Sprite _detailedVoidDistortion;
        internal static Sprite DetailedVoidDistortion { get { EnsureInit(); return _detailedVoidDistortion; } }  // 空间扭曲
        private static Sprite _detailedSoulLantern;
        internal static Sprite DetailedSoulLantern { get { EnsureInit(); return _detailedSoulLantern; } }     // 魂灯
        // 兵器/动作（8）
        private static Sprite _detailedSpearThrust;
        internal static Sprite DetailedSpearThrust { get { EnsureInit(); return _detailedSpearThrust; } }     // 枪刺
        private static Sprite _detailedBowDraw;
        internal static Sprite DetailedBowDraw { get { EnsureInit(); return _detailedBowDraw; } }         // 弓张
        private static Sprite _detailedHammerSmash;
        internal static Sprite DetailedHammerSmash { get { EnsureInit(); return _detailedHammerSmash; } }     // 锤击
        private static Sprite _detailedDaggerCombo;
        internal static Sprite DetailedDaggerCombo { get { EnsureInit(); return _detailedDaggerCombo; } }     // 匕首连击
        private static Sprite _detailedWhipLash;
        internal static Sprite DetailedWhipLash { get { EnsureInit(); return _detailedWhipLash; } }        // 鞭击
        private static Sprite _detailedChainHook;
        internal static Sprite DetailedChainHook { get { EnsureInit(); return _detailedChainHook; } }       // 锁链钩
        private static Sprite _detailedShieldBash;
        internal static Sprite DetailedShieldBash { get { EnsureInit(); return _detailedShieldBash; } }      // 盾击
        private static Sprite _detailedSwordRain;
        internal static Sprite DetailedSwordRain { get { EnsureInit(); return _detailedSwordRain; } }       // 剑雨
        // 领域/状态/冲击（11）
        private static Sprite _detailedRuneMandal;
        internal static Sprite DetailedRuneMandal { get { EnsureInit(); return _detailedRuneMandal; } }      // 符文曼陀罗
        private static Sprite _detailedSealArray;
        internal static Sprite DetailedSealArray { get { EnsureInit(); return _detailedSealArray; } }       // 封印阵
        private static Sprite _detailedHealingBloom;
        internal static Sprite DetailedHealingBloom { get { EnsureInit(); return _detailedHealingBloom; } }    // 治疗花
        private static Sprite _detailedPoisonBloom;
        internal static Sprite DetailedPoisonBloom { get { EnsureInit(); return _detailedPoisonBloom; } }     // 毒花
        private static Sprite _detailedTimeHourglass;
        internal static Sprite DetailedTimeHourglass { get { EnsureInit(); return _detailedTimeHourglass; } }   // 时间沙漏
        private static Sprite _detailedSoulChain;
        internal static Sprite DetailedSoulChain { get { EnsureInit(); return _detailedSoulChain; } }       // 灵魂锁链
        private static Sprite _detailedBloodMoon;
        internal static Sprite DetailedBloodMoon { get { EnsureInit(); return _detailedBloodMoon; } }       // 血月
        private static Sprite _detailedStarChart;
        internal static Sprite DetailedStarChart { get { EnsureInit(); return _detailedStarChart; } }       // 星图
        private static Sprite _detailedGlassShatter;
        internal static Sprite DetailedGlassShatter { get { EnsureInit(); return _detailedGlassShatter; } }    // 玻璃碎裂
        private static Sprite _detailedCompositeShockRings;
        internal static Sprite DetailedCompositeShockRings { get { EnsureInit(); return _detailedCompositeShockRings; } } // 复合冲击环
        private static Sprite _detailedDebrisCone;
        internal static Sprite DetailedDebrisCone { get { EnsureInit(); return _detailedDebrisCone; } }      // 碎屑锥

        // ---- v0.51 原子库（12 通用 + 15 流派，作为第二层点缀）----
        private static Sprite _atomRing;
        internal static Sprite AtomRing { get { EnsureInit(); return _atomRing; } }        // 环
        private static Sprite _atomArc;
        internal static Sprite AtomArc { get { EnsureInit(); return _atomArc; } }         // 弧
        private static Sprite _atomShard;
        internal static Sprite AtomShard { get { EnsureInit(); return _atomShard; } }       // 碎片
        private static Sprite _atomChain;
        internal static Sprite AtomChain { get { EnsureInit(); return _atomChain; } }       // 锁链
        private static Sprite _atomBeam;
        internal static Sprite AtomBeam { get { EnsureInit(); return _atomBeam; } }        // 光束
        private static Sprite _atomPillar;
        internal static Sprite AtomPillar { get { EnsureInit(); return _atomPillar; } }      // 光柱
        private static Sprite _atomOrb;
        internal static Sprite AtomOrb { get { EnsureInit(); return _atomOrb; } }         // 光球
        private static Sprite _atomRune;
        internal static Sprite AtomRune { get { EnsureInit(); return _atomRune; } }        // 符文
        private static Sprite _atomSmoke;
        internal static Sprite AtomSmoke { get { EnsureInit(); return _atomSmoke; } }       // 烟团
        private static Sprite _atomSpark;
        internal static Sprite AtomSpark { get { EnsureInit(); return _atomSpark; } }       // 火花
        private static Sprite _atomCrack;
        internal static Sprite AtomCrack { get { EnsureInit(); return _atomCrack; } }       // 裂纹
        private static Sprite _atomWave;
        internal static Sprite AtomWave { get { EnsureInit(); return _atomWave; } }        // 波
        private static Sprite _atomBlade;
        internal static Sprite AtomBlade { get { EnsureInit(); return _atomBlade; } }      // 直刃
        private static Sprite _atomCrescent;
        internal static Sprite AtomCrescent { get { EnsureInit(); return _atomCrescent; } }  // 月牙弧
        private static Sprite _atomHalfMoon;
        internal static Sprite AtomHalfMoon { get { EnsureInit(); return _atomHalfMoon; } }  // 贴地半弧
        private static Sprite _atomArrow;
        internal static Sprite AtomArrow { get { EnsureInit(); return _atomArrow; } }       // 箭矢
        private static Sprite _atomDiscBlade;
        internal static Sprite AtomDiscBlade { get { EnsureInit(); return _atomDiscBlade; } }  // 回旋刃
        private static Sprite _atomCurrent;
        internal static Sprite AtomCurrent { get { EnsureInit(); return _atomCurrent; } }       // 电流折线
        private static Sprite _atomLink;
        internal static Sprite AtomLink { get { EnsureInit(); return _atomLink; } }          // 单链环
        private static Sprite _atomStrand;
        internal static Sprite AtomStrand { get { EnsureInit(); return _atomStrand; } }      // 细丝
        private static Sprite _atomClockHand;
        internal static Sprite AtomClockHand { get { EnsureInit(); return _atomClockHand; } }   // 钟针
        private static Sprite _atomSandFlow;
        internal static Sprite AtomSandFlow { get { EnsureInit(); return _atomSandFlow; } }    // 沙流
        private static Sprite _atomTimeRipple;
        internal static Sprite AtomTimeRipple { get { EnsureInit(); return _atomTimeRipple; } }  // 时停涟漪
        private static Sprite _atomPortal;
        internal static Sprite AtomPortal { get { EnsureInit(); return _atomPortal; } }      // 传送门
        private static Sprite _atomFoldSeam;
        internal static Sprite AtomFoldSeam { get { EnsureInit(); return _atomFoldSeam; } }    // 折空裂缝
        private static Sprite _atomGravityLens;
        internal static Sprite AtomGravityLens { get { EnsureInit(); return _atomGravityLens; } } // 引力透镜
        private static Sprite _atomFateThread;
        internal static Sprite AtomFateThread { get { EnsureInit(); return _atomFateThread; } }  // 命运丝线
        private static Sprite _atomConstellation;
        internal static Sprite AtomConstellation { get { EnsureInit(); return _atomConstellation; } } // 星象连线
        private static Sprite _atomDiceMark;
        internal static Sprite AtomDiceMark { get { EnsureInit(); return _atomDiceMark; } }    // 骰面印记
        private static Sprite _atomBoneSpike;
        internal static Sprite AtomBoneSpike { get { EnsureInit(); return _atomBoneSpike; } }   // 白骨突刺
        private static Sprite _atomUnderworldMist;
        internal static Sprite AtomUnderworldMist { get { EnsureInit(); return _atomUnderworldMist; } } // 冥河雾
        private static Sprite _atomSoulFlame;
        internal static Sprite AtomSoulFlame { get { EnsureInit(); return _atomSoulFlame; } }   // 引魂灯焰
        private static Sprite _atomVineWhip;
        internal static Sprite AtomVineWhip { get { EnsureInit(); return _atomVineWhip; } }    // 藤鞭
        private static Sprite _atomSporeCloud;
        internal static Sprite AtomSporeCloud { get { EnsureInit(); return _atomSporeCloud; } }  // 孢子云
        private static Sprite _atomHeartbeatRing;
        internal static Sprite AtomHeartbeatRing { get { EnsureInit(); return _atomHeartbeatRing; } } // 心跳环
        private static Sprite _domainVeil;
        internal static Sprite DomainVeil { get { EnsureInit(); return _domainVeil; } } // 领域罩内柔辉盘

        private static int _initState; // 0 未初始化 / 1 初始化中 / 2 已完成

        /// <summary>幂等初始化：失败后允许下次重试，不会永久停留在半初始化状态。</summary>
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
                _glint = Make(48, 48, (x, y) => MangaGlintAt(x, y, 48, 48), DesignPpu(9, 48));   // 四芒星闪（原 9×9 放大后像"叉"，提分辨率+改形）
                _burst = Make(64, 64, (x, y) => MiniBurstAt(x, y, 64, 64), DesignPpu(21, 64));   // 漫画小爆星（白核+8芒）
                _white = Make(1, 1, (x, y) => 1f);
                // v0.58.0：精细图元提高到 160px（设计基准仍 128，PPU 等比补偿，世界尺寸不变）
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
                _detailedSpearThrust = MakeDetailedSpearThrust(160, 160);
                _detailedBowDraw = MakeDetailedBowDraw(160, 160);
                _detailedHammerSmash = MakeDetailedHammerSmash(160, 160);
                _detailedDaggerCombo = MakeDetailedDaggerCombo(160, 160);
                _detailedWhipLash = MakeDetailedWhipLash(160, 160);
                _detailedChainHook = MakeDetailedChainHook(160, 160);
                _detailedShieldBash = MakeDetailedShieldBash(160, 160);
                _detailedSwordRain = MakeDetailedSwordRain(160, 160);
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
                // v0.51 原子库（96px 足够；作为主图元之外的第二层）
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
                _domainVeil = MakeDomainVeil(96, 96);
                // v0.59.42：位移断口环（落点涟漪专用，纯几何、不占帧书）
                _shiftRings = MakeShiftRings(160);
                // v0.54.0 手绘图元：法阵/瞳术/残留/氛围（非对称、逐笔描出）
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
                WarmFlipbooks();   // v0.57.0：火/雷/水/风/烟/爆 六类循环序列帧（启动时一次性烘焙）
                ScreenFxLayer.Warmup();   // v0.57.0：集中线贴图随图元一起上传
                // 若玩家放了 GameResources/ui/fx_circle.png，则整张法阵直接用该图（质量等同美术图）
                try { _customCircle = Code.UI.GeneIconCache.GetUiIcon("ui/fx_circle"); }
                catch (System.Exception dsEx) { _customCircle = null; Code.Core.DSDebug.Verbose("[CombatFxArt] 可选图 ui/fx_circle 加载失败: " + dsEx.Message); }
                ApplyExternalOverrides();   // GameResources/fx/<key>.png 优先于程序化图元
                FlushAtlas();   // 静态图元全部写入图集后统一上传（避免逐张 Apply）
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
