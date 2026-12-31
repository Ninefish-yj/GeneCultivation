#if UNIT_TESTS
using System;
using System.Collections.Generic;
using System.IO;
using Code.Combat.Fx.PixelFx;
using Code.Realm.AbilityCodex;
using Xunit;

namespace GeneCultivation.Tests.Realm
{
    /// <summary>
    /// 九律断供 / 承认接线的源码守卫（运行时依赖 Actor / UnityEngine，无法在纯逻辑集内直测，按规则守口径）：
    ///   1) 场域节拍在九律失律斩断期内过断供闸（OnTick 停驻留结算，场域时长照常走）；
    ///   2) 注册表暴露只读快照 / 一次性斩断事件 / 九律条目判定；
    ///   3) 单位详情只读行接快照与承认阶段；语言包 key 九语一致；
    ///   4) 反噬顺序：先过斩断闸（拦重复反卷）→ 付不起才登记失律并反卷一记。
    /// </summary>
    public class NineLawSeverWiringTests
    {
        private static string RepoRoot()
        {
            string dir = AppContext.BaseDirectory;
            for (int i = 0; i < 12 && !string.IsNullOrEmpty(dir); i++)
            {
                if (Directory.Exists(Path.Combine(dir, "GameResources")) && Directory.Exists(Path.Combine(dir, "Code"))) return dir;
                dir = Path.GetDirectoryName(dir.TrimEnd(Path.DirectorySeparatorChar));
            }
            return null;
        }

        private static string Read(string pRel)
        {
            string root = RepoRoot();
            Assert.False(string.IsNullOrEmpty(root), "找不到仓库根");
            return File.ReadAllText(Path.Combine(root, pRel));
        }

        [Fact]
        public void FieldTick_IsGatedBySeverBreak_BeforeOnTick()
        {
            string manager = Read("Code/Realm/AbilityCodex/Runtime/AbilitySystemManager.cs");
            Assert.Contains("NineLawSeverRegistry.TickSuppressed(pField.Ctx.Caster, id)", manager);
            // 闸在 OnTick 调用之前。
            int gate = manager.IndexOf("TickSuppressed");
            int tick = manager.IndexOf("system.OnTick(pField.Ctx, pStep)");
            Assert.True(gate > 0 && tick > gate, "断供闸必须先于场域节拍 OnTick");
        }

        [Fact]
        public void Registry_ExposesSnapshot_EventConsume_AndNineLawGuard()
        {
            string registry = Read("Code/Realm/AbilityCodex/Runtime/Unique/ByEntry/Element/NineLawSever/NineLawSeverRegistry.cs");
            Assert.Contains("internal static NineLawSeverRules.NineLawSeverState Snapshot(", registry);
            Assert.Contains("internal static bool TryConsumeBreakEvent(", registry);
            Assert.Contains("internal static bool IsNineLawEntry(", registry);
            Assert.Contains("internal static bool TickSuppressed(", registry);

            string rules = Read("Code/Realm/AbilityCodex/Runtime/Unique/ByEntry/Element/NineLawSever/NineLawSeverRules.cs");
            Assert.Contains("public static NineLawSeverState Snapshot(", rules);
            Assert.Contains("public static bool ConsumeBreakEvent(", rules);
            Assert.Contains("public bool IsDisrupted", rules);
            Assert.Contains("public bool IsSupplied", rules);
            Assert.Contains("public bool IsWeak", rules);
        }

        [Fact]
        public void UnitWindow_ShowsReadOnlyNineLawRow_WithRecognitionStage()
        {
            string unit = Read("Code/UI/UnitWindowIntegration.cs");
            Assert.Contains("BuildNineLawStateText(actor, codexEntry.Id)", unit);
            Assert.Contains("NineLawSeverRegistry.Snapshot(pActor, pEntryId)", unit);
            Assert.Contains("AbilityRecognition.StageOfActor(pActor)", unit);
            Assert.Contains("unit_ninelaw_state", unit);
        }

        [Fact]
        public void Locales_ShareNineLawStateKey()
        {
            string root = RepoRoot();
            string[] files = Directory.GetFiles(Path.Combine(root, "Locales"), "*.json");
            Assert.Equal(9, files.Length);
            foreach (string file in files)
            {
                string raw = File.ReadAllText(file).TrimStart('﻿');
                var parsed = (Dictionary<string, object>)MiniJson.Parse(raw);
                Assert.True(parsed.ContainsKey("unit_ninelaw_state"), Path.GetFileName(file) + " 缺 unit_ninelaw_state");
            }
        }

        [Fact]
        public void Recognition_Facade_DelegatesToPureRules()
        {
            string facade = Read("Code/Realm/AbilityCodex/AbilityRecognition.cs");
            Assert.Contains("AbilityRecognitionRules.StageOf(", facade);
            Assert.Contains("AbilityCodexIdentity.GetTier(pActor)", facade);
            string pure = Read("Code/Realm/AbilityCodex/AbilityRecognitionRules.cs");
            // 纯规则集不接运行时身份 / 世界状态（注释里出现「Actor」字样不算依赖）。
            Assert.DoesNotContain("AbilityCodexIdentity", pure);
            Assert.DoesNotContain("World.world", pure);
            Assert.DoesNotContain("using UnityEngine", pure);
        }

        [Theory]
        [InlineData("EmberTouchSystem.cs", false)]    // 001 引火
        [InlineData("SelfKindlingSystem.cs", false)] // 002 薪火
        [InlineData("BurningWindSystem.cs", false)]  // 003 焚风
        [InlineData("MeltBoneSystem.cs", false)]     // 004 熔骨
        [InlineData("PrairieFireSystem.cs", false)]  // 005 燎原
        [InlineData("HeartFlameSystem.cs", false)]    // 006 心火
        [InlineData("SkyBurnSystem.cs", false)]      // 007 焚天
        [InlineData("UndyingEmberSystem.cs", false)] // 008 余烬不熄（受击）
        [InlineData("NirvanaSystem.cs", false)]      // 009 涅槃（受击）
        [InlineData("DewTouchSystem.cs", true)]       // 137 引露
        [InlineData("GatheringFlowSystem.cs", true)] // 138 汇流
        [InlineData("SeepingCorrosionSystem.cs", true)] // 139 渗蚀
        [InlineData("DrowningNeedleSystem.cs", true)]   // 140 潜针
        [InlineData("SpreadingTideSystem.cs", true)]    // 141 漫潮
        [InlineData("AbyssalPressureSystem.cs", true)] // 142 沉渊
        [InlineData("SkyfallDelugeSystem.cs", true)]    // 143 倾天
        [InlineData("ReturningWaveSystem.cs", true)]     // 144 回澜（受击）
        [InlineData("ReturnToTheDeepSystem.cs", true)]  // 145 归墟（受击）
        public void AllNineLawSystems_GateEntry_WithSeverManifest(string pFile, bool pWater)
        {
            string dir = "Code/Realm/AbilityCodex/Runtime/Unique/ByEntry/Element/" + (pWater ? "Water/" : "");
            string src = Read(dir + pFile);
            Assert.Contains("SeverMayManifest", src);
        }

        [Theory]
        [InlineData("SelfKindlingSystem.cs")]   // 火·薪火（反噬名册）
        [InlineData("GatheringFlowSystem.cs")]  // 水·汇流（反噬名册）
        public void BacklashSystems_GateBreak_BeforePay_AndRegisterBreakOnce(string pFile)
        {
            string path = "Code/Realm/AbilityCodex/Runtime/Unique/ByEntry/Element/"
                + (pFile.StartsWith("Gathering") ? "Water/" : "") + pFile;
            string src = Read(path);
            // 斩断闸先于代价闸：斩断期内后续命中直接返回，不重复反卷。
            int gate = src.IndexOf("SeverMayManifest");
            int pay = src.IndexOf("SeverTryPay");
            int backlash = src.IndexOf("ApplyBacklash");
            Assert.True(gate >= 0 && pay > gate, pFile + " 斩断闸必须先于代价闸");
            Assert.True(backlash > pay, pFile + " 反卷必须在付不起登记失律之后");
        }
    }
}
#endif
