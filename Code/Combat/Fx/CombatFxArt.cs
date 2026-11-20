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
        // 任何图元首次被取用即完成初始化：演出可能早于 CombatFxDirector 首帧
        //（读档后首次觉醒、首年天劫等），此时直接取 null 数组会抛 NRE。
        static CombatFxArt() { EnsureInit(); }

        /// <summary>命中星形（3 档大小）。</summary>
        internal static Sprite[] HitStars;
        /// <summary>火花/斜条（5 变体）。</summary>
        internal static Sprite[] Sparks;
        /// <summary>碎石块（4 变体）。</summary>
        internal static Sprite[] Debris;
        /// <summary>尘土软斑（4 档）。</summary>
        internal static Sprite[] Dust;
        /// <summary>细圆环（小/中/大）。</summary>
        internal static Sprite[] Rings;
        /// <summary>粗冲击波环（小/中/大）。</summary>
        internal static Sprite[] Shocks;
        /// <summary>四芒星闪（48px，原 9px 十字已重绘）。</summary>
        internal static Sprite Glint;
        /// <summary>漫画小爆星（64px，小亮核 + 8 根长短交错的锥形芒）。</summary>
        internal static Sprite Burst;
        /// <summary>纯白 1×1（暗幕/遮罩用）。</summary>
        internal static Sprite White;

        // v0.50.1：旧线描图元库已移除，仅保留基础像素图元、Detailed* 精细图元与 Atom* 原子。
        internal static Sprite CustomCircle;

        // ---- v0.48.5 精细图元库（128px，主体+纹样+高光+碎屑多层构造；命名统一 Detailed*）----
        // 元素（12）
        internal static Sprite DetailedFireVortex;      // 火焰漩涡
        internal static Sprite DetailedIceLotus;        // 冰莲
        internal static Sprite DetailedStormCloud;      // 雷暴云
        internal static Sprite DetailedWaterSpout;      // 水龙卷
        internal static Sprite DetailedWindCyclone;     // 风旋
        internal static Sprite DetailedRockSpikes;      // 岩刺群
        internal static Sprite DetailedMetalLotus;      // 金莲
        internal static Sprite DetailedWorldTree;       // 世界树
        internal static Sprite DetailedHolyWheel;       // 圣光轮
        internal static Sprite DetailedAbyssRift;       // 深渊裂隙
        internal static Sprite DetailedVoidDistortion;  // 空间扭曲
        internal static Sprite DetailedSoulLantern;     // 魂灯
        // 兵器/动作（8）
        internal static Sprite DetailedSpearThrust;     // 枪刺
        internal static Sprite DetailedBowDraw;         // 弓张
        internal static Sprite DetailedHammerSmash;     // 锤击
        internal static Sprite DetailedDaggerCombo;     // 匕首连击
        internal static Sprite DetailedWhipLash;        // 鞭击
        internal static Sprite DetailedChainHook;       // 锁链钩
        internal static Sprite DetailedShieldBash;      // 盾击
        internal static Sprite DetailedSwordRain;       // 剑雨
        // 领域/状态/冲击（11）
        internal static Sprite DetailedRuneMandal;      // 符文曼陀罗
        internal static Sprite DetailedSealArray;       // 封印阵
        internal static Sprite DetailedHealingBloom;    // 治疗花
        internal static Sprite DetailedPoisonBloom;     // 毒花
        internal static Sprite DetailedTimeHourglass;   // 时间沙漏
        internal static Sprite DetailedSoulChain;       // 灵魂锁链
        internal static Sprite DetailedBloodMoon;       // 血月
        internal static Sprite DetailedStarChart;       // 星图
        internal static Sprite DetailedGlassShatter;    // 玻璃碎裂
        internal static Sprite DetailedCompositeShockRings; // 复合冲击环
        internal static Sprite DetailedDebrisCone;      // 碎屑锥

        // ---- v0.51 原子库（12 通用 + 15 流派，作为第二层点缀）----
        internal static Sprite AtomRing;        // 环
        internal static Sprite AtomArc;         // 弧
        internal static Sprite AtomShard;       // 碎片
        internal static Sprite AtomChain;       // 锁链
        internal static Sprite AtomBeam;        // 光束
        internal static Sprite AtomPillar;      // 光柱
        internal static Sprite AtomOrb;         // 光球
        internal static Sprite AtomRune;        // 符文
        internal static Sprite AtomSmoke;       // 烟团
        internal static Sprite AtomSpark;       // 火花
        internal static Sprite AtomCrack;       // 裂纹
        internal static Sprite AtomWave;        // 波
        internal static Sprite AtomClockHand;   // 钟针
        internal static Sprite AtomSandFlow;    // 沙流
        internal static Sprite AtomTimeRipple;  // 时停涟漪
        internal static Sprite AtomPortal;      // 传送门
        internal static Sprite AtomFoldSeam;    // 折空裂缝
        internal static Sprite AtomGravityLens; // 引力透镜
        internal static Sprite AtomFateThread;  // 命运丝线
        internal static Sprite AtomConstellation; // 星象连线
        internal static Sprite AtomDiceMark;    // 骰面印记
        internal static Sprite AtomBoneSpike;   // 白骨突刺
        internal static Sprite AtomUnderworldMist; // 冥河雾
        internal static Sprite AtomSoulFlame;   // 引魂灯焰
        internal static Sprite AtomVineWhip;    // 藤鞭
        internal static Sprite AtomSporeCloud;  // 孢子云
        internal static Sprite AtomHeartbeatRing; // 心跳环

        private static int _initState; // 0 未初始化 / 1 初始化中 / 2 已完成

        /// <summary>幂等初始化：失败后允许下次重试，不会永久停留在半初始化状态。</summary>
        internal static void EnsureInit()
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
                HitStars = new[]
                {
                    Make(9, 9, (x, y) => Star5At(x, y, 9, 9, 4.2f)),
                    Make(13, 13, (x, y) => Star5At(x, y, 13, 13, 6.1f)),
                    Make(17, 17, (x, y) => Star5At(x, y, 17, 17, 8.0f))
                };
                Sparks = new[]
                {
                    Make(5, 5, (x, y) => Diamond(x, y, 5, 5, 1.6f)),
                    Make(7, 7, (x, y) => Diamond(x, y, 7, 7, 2.4f)),
                    Make(9, 9, (x, y) => Diamond(x, y, 9, 9, 3.2f)),
                    Make(3, 9, (x, y) => Bar(x, y, 3, 9, 0.9f)),
                    Make(5, 13, (x, y) => Bar(x, y, 5, 13, 1.5f))
                };
                Debris = new[]
                {
                    Make(7, 7, (x, y) => Hash(x, y, 7, 0.45f)),
                    Make(8, 8, (x, y) => Hash(x, y, 8, 0.40f)),
                    Make(9, 9, (x, y) => Hash(x, y, 9, 0.38f)),
                    Make(11, 11, (x, y) => Hash(x, y, 11, 0.34f))
                };
                Dust = new[]
                {
                    Make(9, 9, (x, y) => SoftDot(x, y, 9, 9, 4.2f)),
                    Make(13, 13, (x, y) => SoftDot(x, y, 13, 13, 6.0f)),
                    Make(17, 17, (x, y) => SoftDot(x, y, 17, 17, 8.0f)),
                    Make(23, 23, (x, y) => SoftDot(x, y, 23, 23, 11.0f))
                };
                Rings = new[]
                {
                    Make(17, 17, (x, y) => Ring(x, y, 17, 17, 8.0f, 0.62f, 1.0f)),
                    Make(25, 25, (x, y) => Ring(x, y, 25, 25, 12.0f, 0.66f, 1.0f)),
                    Make(33, 33, (x, y) => Ring(x, y, 33, 33, 16.0f, 0.70f, 1.0f))
                };
                Shocks = new[]
                {
                    Make(25, 25, (x, y) => Ring(x, y, 25, 25, 12.0f, 0.55f, 0.9f)),
                    Make(41, 41, (x, y) => Ring(x, y, 41, 41, 20.0f, 0.58f, 0.9f)),
                    Make(57, 57, (x, y) => Ring(x, y, 57, 57, 28.0f, 0.62f, 0.9f))
                };
                Glint = Make(48, 48, (x, y) => MangaGlintAt(x, y, 48, 48), DesignPpu(9, 48));   // 四芒星闪（原 9×9 放大后像"叉"，提分辨率+改形）
                Burst = Make(64, 64, (x, y) => MiniBurstAt(x, y, 64, 64), DesignPpu(21, 64));   // 漫画小爆星（白核+8芒）
                White = Make(1, 1, (x, y) => 1f);
                // v0.48.5：精细图元库（全部 128px，世界尺寸由粒子 Px 控制，PPU 100）
                DetailedFireVortex = MakeDetailedFireVortex(128, 128);
                DetailedIceLotus = MakeDetailedIceLotus(128, 128);
                DetailedStormCloud = MakeDetailedStormCloud(128, 128);
                DetailedWaterSpout = MakeDetailedWaterSpout(128, 128);
                DetailedWindCyclone = MakeDetailedWindCyclone(128, 128);
                DetailedRockSpikes = MakeDetailedRockSpikes(128, 128);
                DetailedMetalLotus = MakeDetailedMetalLotus(128, 128);
                DetailedWorldTree = MakeDetailedWorldTree(128, 128);
                DetailedHolyWheel = MakeDetailedHolyWheel(128, 128);
                DetailedAbyssRift = MakeDetailedAbyssRift(128, 128);
                DetailedVoidDistortion = MakeDetailedVoidDistortion(128, 128);
                DetailedSoulLantern = MakeDetailedSoulLantern(128, 128);
                DetailedSpearThrust = MakeDetailedSpearThrust(128, 128);
                DetailedBowDraw = MakeDetailedBowDraw(128, 128);
                DetailedHammerSmash = MakeDetailedHammerSmash(128, 128);
                DetailedDaggerCombo = MakeDetailedDaggerCombo(128, 128);
                DetailedWhipLash = MakeDetailedWhipLash(128, 128);
                DetailedChainHook = MakeDetailedChainHook(128, 128);
                DetailedShieldBash = MakeDetailedShieldBash(128, 128);
                DetailedSwordRain = MakeDetailedSwordRain(128, 128);
                DetailedRuneMandal = MakeDetailedRuneMandal(128, 128);
                DetailedSealArray = MakeDetailedSealArray(128, 128);
                DetailedHealingBloom = MakeDetailedHealingBloom(128, 128);
                DetailedPoisonBloom = MakeDetailedPoisonBloom(128, 128);
                DetailedTimeHourglass = MakeDetailedTimeHourglass(128, 128);
                DetailedSoulChain = MakeDetailedSoulChain(128, 128);
                DetailedBloodMoon = MakeDetailedBloodMoon(128, 128);
                DetailedStarChart = MakeDetailedStarChart(128, 128);
                DetailedGlassShatter = MakeDetailedGlassShatter(128, 128);
                DetailedCompositeShockRings = MakeDetailedCompositeShockRings(128, 128);
                DetailedDebrisCone = MakeDetailedDebrisCone(128, 128);
                // v0.51 原子库（96px 足够；作为主图元之外的第二层）
                AtomRing = MakeAtomRing(96, 96);
                AtomArc = MakeAtomArc(96, 96);
                AtomShard = MakeAtomShard(96, 96);
                AtomChain = MakeAtomChain(96, 96);
                AtomBeam = MakeAtomBeam(96, 96);
                AtomPillar = MakeAtomPillar(96, 96);
                AtomOrb = MakeAtomOrb(96, 96);
                AtomRune = MakeAtomRune(96, 96);
                AtomSmoke = MakeAtomSmoke(96, 96);
                AtomSpark = MakeAtomSpark(96, 96);
                AtomCrack = MakeAtomCrack(96, 96);
                AtomWave = MakeAtomWave(96, 96);
                AtomClockHand = MakeAtomClockHand(96, 96);
                AtomSandFlow = MakeAtomSandFlow(96, 96);
                AtomTimeRipple = MakeAtomTimeRipple(96, 96);
                AtomPortal = MakeAtomPortal(96, 96);
                AtomFoldSeam = MakeAtomFoldSeam(96, 96);
                AtomGravityLens = MakeAtomGravityLens(96, 96);
                AtomFateThread = MakeAtomFateThread(96, 96);
                AtomConstellation = MakeAtomConstellation(96, 96);
                AtomDiceMark = MakeAtomDiceMark(96, 96);
                AtomBoneSpike = MakeAtomBoneSpike(96, 96);
                AtomUnderworldMist = MakeAtomUnderworldMist(96, 96);
                AtomSoulFlame = MakeAtomSoulFlame(96, 96);
                AtomVineWhip = MakeAtomVineWhip(96, 96);
                AtomSporeCloud = MakeAtomSporeCloud(96, 96);
                AtomHeartbeatRing = MakeAtomHeartbeatRing(96, 96);
                // 若玩家放了 GameResources/ui/fx_circle.png，则整张法阵直接用该图（质量等同美术图）
                try { CustomCircle = Code.UI.GeneIconCache.GetUiIcon("ui/fx_circle"); }
                catch (System.Exception dsEx) { CustomCircle = null; Code.Core.DSDebug.Verbose("[CombatFxArt] 可选图 ui/fx_circle 加载失败: " + dsEx.Message); }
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
