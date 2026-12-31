#if UNIT_TESTS
using System;
using System.IO;
using System.Text;
using Xunit;

namespace GeneCultivation.Tests.UI
{
    /// <summary>
    /// 维度空间窗口死字段 / 旧 Cosmos 主题清理守卫（纯源码扫描，不依赖 Unity 实例）。
    /// 背景：用户要求该窗口统一走 DSUITheme / DSGUIStylePool / DSUIRoundArt 等现役公共样式，
    /// 去掉自造暗紫宇宙渐变、鎏金程序化贴图、艺术字体与旧 Cosmos 回退主题；
    /// 旧纹理字段、宇宙背景生成、星图装饰方法与已清理字段不得再出现在 DimensionRealmWindow*.cs 源码中。
    /// </summary>
    public class DimensionRealmWindowDeadFieldGuardTests
    {
        /// <summary>旧死字段、旧纹理与旧宇宙主题方法（全仓窗口源码中不得再出现）。</summary>
        private static readonly string[] RemovedIdentifiers =
        {
            "_entryActor", "_panelContentHeight", "_discTex", "_sparkTex", "_lastCanvasRect", "BuildSparkTex",
            "_ringTex", "_glowTex", "_diamondTex", "_cosWhiteTex", "_fadeTex",
            "_cosmosBgTex", "_starDefs", "GenerateCosmosBackground", "DrawCosmosBackground", "DrawTwinklingStars",
            "InitCosmosTextures", "EnsureCosmosStyles", "CosmosArtFont", "BuildRadialTex", "BuildRingTex",
            "BuildDiamondTex", "BuildFadeTex", "DrawConstellation", "DrawPanelBottomFade", "Cosmic."
        };

        private static readonly string[] SourceFileNames =
        {
            "DimensionRealmWindow.cs",
            "DimensionRealmWindow.Canvas.cs",
            "DimensionRealmWindow.Skin.cs",
            "DimensionRealmWindow.FlowUI.cs",
            "DimensionRealmWindow.Panels.cs",
            "DimensionRealmWindow.Panels.Detail.cs",
            "DimensionRealmWindow.Panels.Actions.cs",
            "DimensionRealmWindow.RegionMap.cs",
            "DimensionRealmWindow.Travel.cs"
        };

        [Fact]
        public void Removed_Fields_And_Old_Cosmos_Theme_AbsentFromSource()
        {
            foreach (string fileName in SourceFileNames)
            {
                string source = ReadSource(fileName);
                foreach (string name in RemovedIdentifiers)
                {
                    Assert.False(source.Contains(name, StringComparison.Ordinal),
                        $"{fileName} 不应再包含旧死字段/旧 Cosmos 主题残留 {name}");
                }
            }
        }

        [Fact]
        public void Window_Uses_Public_Skin_And_Shared_Controls_Only()
        {
            string window = ReadSource("DimensionRealmWindow.cs");
            string theme = ReadSource("DimensionRealmWindow.Skin.cs");
            string canvas = ReadSource("DimensionRealmWindow.Canvas.cs");
            string flow = ReadSource("DimensionRealmWindow.FlowUI.cs");
            string panels = ReadSource("DimensionRealmWindow.Panels.cs");
            string detail = ReadSource("DimensionRealmWindow.Panels.Detail.cs");
            string actions = ReadSource("DimensionRealmWindow.Panels.Actions.cs");
            string miniMap = ReadSource("DimensionRealmWindow.RegionMap.cs");

            // 窗口底板取公共 DSUITheme，不再绘制自造宇宙背景。
            Assert.Contains("DSUITheme.WindowBg", window);
            Assert.Contains("DSUITheme.WindowBgTexture", window);
            Assert.Contains("CosmicCanvas.DrawStars", window);
            Assert.Contains("CosmicCanvas.DrawHairlineWithDiamond", flow);
            Assert.DoesNotContain("CosmicCanvas.DrawBackdrop", window);

            // 样式与颜色全部来自公共池/主题。
            Assert.Contains("DSGUIStylePool.LabelExact", theme);
            Assert.Contains("DSUITheme.CardBg", theme);
            Assert.Contains("DSUITheme.BorderLight", theme);
            Assert.Contains("DSUIRoundArt.DrawFrame", theme);
            Assert.Contains("DSUIRoundArt.DrawCircleOutline", theme);
            Assert.Contains("DSUIRoundArt.DrawRound", panels);
            Assert.Contains("DSUITheme.CardBg", canvas);
            Assert.Contains("DSUITheme.AccentGold", flow);
            Assert.Contains("DSUITheme.InputBg", panels);
            Assert.Contains("DSUITheme.CardBg", detail);
            Assert.Contains("DSUITheme.CardBg", actions);
            Assert.Contains("DSUITheme.WindowBg", miniMap);

            // 小地图和空状态共用卡片样式，星盘的装饰不进入小地图。
            Assert.Contains("DrawSideLiveMiniMap(spaces)", canvas);
            Assert.Contains("DrawGlassCard(pArea", miniMap);
            Assert.Contains("DrawGlassCard(pRect", canvas);
            Assert.DoesNotContain("new GUIStyle(", theme);
            Assert.DoesNotContain("Font.CreateDynamicFontFromOSFont", theme);
            Assert.DoesNotContain("_starAnimationTime", miniMap);
        }

        #region 基础设施

        private static string ReadSource(string fileName)
        {
            string path = Path.Combine(RepoRoot(), "Code", "UI", fileName);
            return File.ReadAllText(path, Encoding.UTF8);
        }

        private static string RepoRoot()
        {
            DirectoryInfo dir = new DirectoryInfo(AppContext.BaseDirectory);
            while (dir != null)
            {
                if (File.Exists(Path.Combine(dir.FullName, "Code", "UI", "UIScale.cs"))) return dir.FullName;
                dir = dir.Parent;
            }
            throw new DirectoryNotFoundException("找不到仓库根（Code/UI/UIScale.cs）");
        }

        #endregion
    }
}
#endif
