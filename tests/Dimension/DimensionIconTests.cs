#if UNIT_TESTS
using System.Collections.Generic;
using System.IO;
using Code.Dimension;
using Xunit;

namespace GeneCultivation.Tests
{
    /// <summary>
    /// 维度空间通用图标口径守卫：按「3 阶段 × 4 状态」共用 12 张语义化通用图（dim_&lt;stage&gt;_&lt;state&gt;.png），
    /// 不按 OwnerAbilityId / 超能 entryId 一一配图；唯一路径、无回退链、无蓝晶体、资源缺失直接报错。
    /// </summary>
    public class DimensionIconTests
    {
        [Fact]
        public void IconDb_Has_Exactly_12_Generic_Icons_And_Maps_Stage_State_Uniquely()
        {
            Assert.Equal(12, DimensionIconDb.Count);
            Assert.Equal("ui/dimension_icons/", DimensionIconDb.RelDir);
            Assert.Equal(12, DimensionIconDb.AllNames.Count);
            var seen = new HashSet<string>();
            foreach (DimensionSpaceStage stage in new[] { DimensionSpaceStage.Embryo, DimensionSpaceStage.Projection, DimensionSpaceStage.Solidified })
            {
                foreach (DimensionSpaceVisualState state in new[]
                {
                    DimensionSpaceVisualState.Stable, DimensionSpaceVisualState.Unstable,
                    DimensionSpaceVisualState.Threat, DimensionSpaceVisualState.HeirlessRuin
                })
                {
                    string name = DimensionIconDb.ResolveIconName(stage, state);
                    Assert.True(seen.Add(name), "阶段+状态映射重复: " + name);
                    Assert.True(DimensionIconDb.Has(name));
                    Assert.Equal("ui/dimension_icons/" + name, DimensionIconDb.GetPath(stage, state));
                    Assert.Equal("ui/dimension_icons/" + name, DimensionIconDb.GetPathByName(name));
                }
            }
            Assert.Equal(12, seen.Count);
            Assert.False(DimensionIconDb.Has("sprite_001"));
            Assert.False(DimensionIconDb.Has(""));
            Assert.False(DimensionIconDb.Has(null));
            Assert.Equal(string.Empty, DimensionIconDb.GetPathByName("not_exist"));
            Assert.Throws<System.ArgumentOutOfRangeException>(() => DimensionIconDb.ResolveIconName(DimensionSpaceStage.None, DimensionSpaceVisualState.Stable));
        }

        [Fact]
        public void Space_Icon_Resolves_From_Stage_And_Status_Not_OwnerAbility()
        {
            var s = new UnitDimensionSpace { OwnerId = 1, StageEnum = DimensionSpaceStage.Projection, Stable = true, OwnerAbilityId = "sprite_037" };
            Assert.Equal("dim_projection_stable", DimensionIconDb.ResolveIconName(s));
            s.UnstableYears = 1; s.Stable = false;
            Assert.Equal("dim_projection_unstable", DimensionIconDb.ResolveIconName(s));
            s.PendingEventType = (int)DimensionPendingEvent.SpaceRift;
            Assert.Equal("dim_projection_threat", DimensionIconDb.ResolveIconName(s));
            s.PendingEventType = (int)DimensionPendingEvent.VoidInvasion;
            Assert.Equal("dim_projection_threat", DimensionIconDb.ResolveIconName(s));
            s.HeirlessYears = 1;
            Assert.Equal("dim_projection_ruin", DimensionIconDb.ResolveIconName(s));
            // 同阶段同状态：不同 OwnerAbilityId 共用同一张图
            s.PendingEventType = 0; s.HeirlessYears = 0; s.UnstableYears = 0; s.Stable = true;
            s.OwnerAbilityId = "sprite_999";
            Assert.Equal("dim_projection_stable", DimensionIconDb.ResolveIconName(s));
            s.StageEnum = DimensionSpaceStage.Solidified;
            Assert.Equal("dim_solidified_stable", DimensionIconDb.ResolveIconName(s));
        }

        [Fact]
        public void All_12_Generic_Dimension_Icon_Png_Files_Exist_NonEmpty_No_Sprite_Leftovers()
        {
            string dir = Path.Combine(RepoRoot(), "GameResources", "ui", "dimension_icons");
            var onDisk = new HashSet<string>();
            var images = new HashSet<string>();
            foreach (string f in Directory.GetFiles(dir, "*.png"))
            {
                byte[] bytes = File.ReadAllBytes(f);
                Assert.True(images.Add(System.Convert.ToBase64String(bytes)), "重复图标 " + f);
                Assert.Equal(new byte[] { 137, 80, 78, 71, 13, 10, 26, 10 }, bytes[0..8]);
                Assert.Equal(new byte[] { 0, 0, 0, 128, 0, 0, 0, 128 }, bytes[16..24]);
                Assert.Equal(new byte[] { 8, 6 }, bytes[24..26]); // 8-bit RGBA
                onDisk.Add(Path.GetFileNameWithoutExtension(f));
            }
            Assert.Equal(12, onDisk.Count);
            Assert.DoesNotContain(onDisk, n => n.StartsWith("sprite_"));
            foreach (string name in DimensionIconDb.AllNames)
            {
                Assert.Contains(name, onDisk);
                Assert.True(DimensionIconDb.Has(name));
            }
            foreach (string name in onDisk)
                Assert.True(DimensionIconDb.Has(name), "磁盘上有登记表之外的多余图标: " + name);
        }

        [Fact]
        public void Panels_Scroll_As_A_Group_And_Map_Uses_The_Same_State_As_Icons()
        {
            string dir = Path.Combine(RepoRoot(), "Code", "UI");
            string Panel(string name) => File.ReadAllText(Path.Combine(dir, "DimensionRealmWindow." + name + ".cs"));
            string panels = Panel("Panels");
            Assert.Contains("GUI.BeginClip(view)", panels);
            Assert.Contains("GUI.BeginGroup(new Rect(0f, -_panelScroll.y", panels);
            Assert.Contains("GUI.EndGroup()", panels);
            foreach (string name in new[] { "Panels", "Panels.Detail", "Panels.Actions" })
                Assert.DoesNotContain("Shift(", Panel(name));
            foreach (string name in new[] { "Panels", "Panels.Detail", "RegionMap" })
                Assert.Contains("SpaceStateColor(", Panel(name));
            Assert.Contains("DimensionIconDb.ResolveVisualState(", Panel("Status"));
            Assert.Contains("SpaceStateLabel(", Panel("RegionMap"));
            Assert.Contains("StatusHeight(", Panel("Panels.Detail"));
            Assert.Contains("StatusHeight(", panels);
        }

        [Fact]
        public void IconDb_And_Cache_Source_Have_No_Fallback_Or_Legacy_Blue_Crystal()
        {
            string db = File.ReadAllText(Path.Combine(RepoRoot(), "Code", "Dimension", "DimensionIconDb.cs"));
            Assert.DoesNotContain("FallbackRel", db);
            Assert.DoesNotContain("ability_icons", db);
            Assert.DoesNotContain("ds_dimension_space", db);
            string cache = File.ReadAllText(Path.Combine(RepoRoot(), "Code", "UI", "DimensionIconCache.cs"));
            Assert.DoesNotContain("AbilityIconCache.Get", cache);
            Assert.DoesNotContain("ability_icons", cache);
            Assert.DoesNotContain("ds_dimension_space", cache);
            Assert.DoesNotContain("FallbackRel", cache);
            Assert.DoesNotContain("GetByEntry", cache);
            Assert.DoesNotContain("GetByActor", cache);
            Assert.Contains("DimensionIconDb.ResolveIconName", cache);
            Assert.Contains("GeneIconCache.GetUiIcon", cache);
            Assert.Contains("Get(UnitDimensionSpace", cache);
            Assert.Contains("throw new InvalidOperationException", cache);
        }

        [Fact]
        public void PowerTab_UsesDedicatedPortalWithoutTheLegacyBlueCrystal()
        {
            string src = File.ReadAllText(Path.Combine(RepoRoot(), "Code", "UI", "AbilityCodexPowerTab.cs"));
            Assert.Contains("SpriteTextureLoader.getSprite(\"ui/ds_dimension_space\")", src);
            Assert.DoesNotContain("TryLoadSprite(\"ui/ds_dimension_space\"", src);
            // 新入口沿用旧资源路径，按旧文件内容识别误恢复。
            var icon = File.ReadAllBytes(Path.Combine(RepoRoot(), "GameResources", "ui", "ds_dimension_space.png"));
            Assert.NotEmpty(icon);
            Assert.NotEqual("C55F843E7A8629AF74DE45E2E267E5F4B1EDD5914AE71AFD0345CBC8D9FDEAA1",
                System.Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(icon)));
        }

        [Fact]
        public void OwnerAbilityId_Kept_As_Business_Field_But_Not_Used_For_Icon_Selection()
        {
            string models = File.ReadAllText(Path.Combine(RepoRoot(), "Code", "Dimension", "DimensionSpaceModels.cs"));
            Assert.Contains("public string OwnerAbilityId", models);
            string spaces = File.ReadAllText(Path.Combine(RepoRoot(), "Code", "Dimension", "DimensionRealmManager.Spaces.cs"));
            Assert.Contains("AbilityCodexIdentity.GetId", spaces);
            Assert.DoesNotContain("GetSpaceIconEntryId", spaces);
            Assert.Contains("GetSpaceIconName", spaces);
            string persist = File.ReadAllText(Path.Combine(RepoRoot(), "Code", "Dimension", "DimensionRealmManager.Persistence.cs"));
            Assert.Contains("ResolveOwnerAbilityIdsOnLoad", persist);
            Assert.DoesNotContain("DimensionIconDb.Has", persist);
        }

        [Fact]
        public void Space_Nodes_Use_Generic_Dimension_Icon_Cache()
        {
            string dir = Path.Combine(RepoRoot(), "Code", "UI");
            bool usedCache = false;
            foreach (string f in Directory.GetFiles(dir, "DimensionRealmWindow*.cs"))
            {
                if (File.ReadAllText(f).Contains("DimensionIconCache.Get(")) usedCache = true;
            }
            Assert.True(usedCache, "维度空间窗口必须通过 DimensionIconCache.Get(space) 取通用阶段+状态图标");
        }

        private static string RepoRoot([System.Runtime.CompilerServices.CallerFilePath] string pSource = null)
        {
            if (!string.IsNullOrEmpty(pSource))
            {
                string fromSource = System.IO.Path.GetFullPath(System.IO.Path.Combine(System.IO.Path.GetDirectoryName(pSource) ?? "", "..", ".."));
                if (Directory.Exists(System.IO.Path.Combine(fromSource, "Locales"))) return fromSource;
            }
            return null;
        }
    }
}
#endif
