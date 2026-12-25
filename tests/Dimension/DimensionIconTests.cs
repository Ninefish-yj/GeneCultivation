using System.IO;
using Code.Dimension;
using Xunit;

namespace GeneCultivation.Tests
{
    /// <summary>
    /// 维度空间图标口径守卫：每个次级空间节点主图标 = 空间主人主超能对应的维度空间图标
    /// （ui/dimension_icons/&lt;entryId&gt;），阶段只用外环/角标区分；未命中兜底 ui/ability_icons/&lt;id&gt;，
    /// 未知/无主超能最终兜底 ui/ds_dimension_space。
    /// </summary>
    public class DimensionIconTests
    {
        [Fact]
        public void DimensionIconDb_Maps_EntryId_To_Dimension_Icon_Path()
        {
            Assert.Equal("ui/dimension_icons/sprite_001", DimensionIconDb.GetPath("sprite_001"));
            Assert.Equal("ui/dimension_icons/sprite_145", DimensionIconDb.GetPath("sprite_145"));
            Assert.True(DimensionIconDb.Has("sprite_001"));
            Assert.False(DimensionIconDb.Has("not_an_ability"));
            Assert.False(DimensionIconDb.Has(""));
            Assert.False(DimensionIconDb.Has(null));
            Assert.Equal(string.Empty, DimensionIconDb.GetPath(""));
            Assert.Equal(string.Empty, DimensionIconDb.GetPath("sprite_999"));
            Assert.Equal(145, DimensionIconDb.Count);
            Assert.Equal("ui/dimension_icons/", DimensionIconDb.RelDir);
            Assert.Equal("ui/ds_dimension_space", DimensionIconDb.FallbackRel);
        }

        [Fact]
        public void Cache_Fallback_Order_Is_Dimension_Then_Ability_Then_Legacy_Icon()
        {
            string src = File.ReadAllText(Path.Combine(RepoRoot(), "Code", "UI", "DimensionIconCache.cs"));
            int iDim = src.IndexOf("DimensionIconDb.GetPath", System.StringComparison.Ordinal);
            int iAbility = src.IndexOf("AbilityIconCache.Get", System.StringComparison.Ordinal);
            int iLegacy = src.IndexOf("DimensionIconDb.FallbackRel", System.StringComparison.Ordinal);
            Assert.True(iDim >= 0 && iAbility > iDim && iLegacy > iAbility, "图标兜底顺序必须是 dimension_icons → ability_icons → ds_dimension_space");
            Assert.Contains("Get(UnitDimensionSpace", src);
            Assert.Contains("GetByActor(Actor", src);
        }

        [Fact]
        public void Space_Persists_Owner_Ability_Id_For_Ruin_And_Inheritance_Fallback()
        {
            string models = File.ReadAllText(Path.Combine(RepoRoot(), "Code", "Dimension", "DimensionSpaceModels.cs"));
            Assert.Contains("OwnerAbilityId", models);
            string mgr = File.ReadAllText(Path.Combine(RepoRoot(), "Code", "Dimension", "DimensionRealmManager.Spaces.cs"));
            Assert.Contains("AbilityCodexIdentity.GetId", mgr);
            Assert.Contains("GetSpaceIconEntryId", mgr);
            // 承继时更新为新主超能；无主遗迹期间保留原主人超能 id
            Assert.Contains("RefreshOwnerAbility(pSpace, heir)", mgr);
        }

        [Fact]
        public void Space_Nodes_Use_Owner_Ability_Dimension_Icon_Not_Generic_Emblem()
        {
            string root = RepoRoot();
            string dir = Path.Combine(root, "Code", "UI");
            bool usedCache = false;
            foreach (string f in Directory.GetFiles(dir, "DimensionRealmWindow*.cs"))
            {
                string src = File.ReadAllText(f);
                if (src.Contains("DimensionIconCache.Get(")) usedCache = true;
            }
            Assert.True(usedCache, "维度空间窗口必须通过 DimensionIconCache.Get(space) 取节点主图标（主人主超能的维度空间图标）");
        }

        private static string RepoRoot([System.Runtime.CompilerServices.CallerFilePath] string pSource = null)
        {
            if (!string.IsNullOrEmpty(pSource))
            {
                string fromSource = Path.GetFullPath(Path.Combine(Path.GetDirectoryName(pSource) ?? "", "..", ".."));
                if (Directory.Exists(Path.Combine(fromSource, "Locales"))) return fromSource;
            }
            return null;
        }
    }
}