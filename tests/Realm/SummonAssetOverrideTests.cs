#if UNIT_TESTS
using System.Collections.Generic;
using System.IO;
using System.Text;
using System;
using Code.Realm.AbilityCodex;
using Xunit;

namespace GeneCultivation.Tests.Realm
{
    /// <summary>
    /// 召唤资产 override 透传回归（2026-12-28）：
    /// 13 条水系 EffectKind.Summon 技巧在施放链路上，由 AbilityKit 把 SummonAssetTable 的映射结果
    /// 作为 overrideAssetId 显式传入 SummonEngine.TrySummon；表未命中回退 null，引擎既有兜底保留。
    /// 纯数据 + 源码守卫（不依赖 Unity / Actor）。
    /// </summary>
    public class SummonAssetOverrideTests
    {
        /// <summary>13 条水系真召唤技巧：技巧行 id → 映射原版生物 id（与 SummonAssetTable 一致）。</summary>
        private static readonly Dictionary<string, string> _waterSummon =
            new Dictionary<string, string>
            {
                { "tq_hongfeng_xiezhu", "crocodile" },
                { "tq_yuanshui_juxing", "frog" },
                { "tq_wanchuan_guicha", "crab" },
                { "tq_guihai_hepu", "turtle" },
                { "tq_zaohuashui_yuling", "seal" },
                { "tq_xiantian_chumang", "snake" },
                { "tq_wanxiangliu_baizhuang", "acid_blob" },
                { "tq_shuizu_bailiuzhao", "piranha" },
                { "tq_yuanhai_naliu", "penguin" },
                { "tq_taiyi_hundun", "worm" },
                { "tq_wujinhai_liantian", "crocodile" },
                { "tq_ling_shuijun", "crab" },
                { "tq_ling_wangyang", "seal" },
            };

        [Fact]
        public void ThirteenWaterSummonRows_MapToExpectedVanillaAssets()
        {
            Assert.Equal(13, _waterSummon.Count);
            var rosterIds = new HashSet<string>();
            foreach (TechniqueRow row in TechniqueRoster.All)
            {
                if (row.EffectKind != AbilityEffectKind.Summon) continue;
                rosterIds.Add(row.Id);
                Assert.True(SummonAssetTable.TryGet(row.Id, out string asset), row.Id + " 缺映射");
                Assert.True(SummonAssetTable.IsVerifiedVanilla(asset), row.Id + " 映射未核实：" + asset);
                Assert.True(_waterSummon.ContainsKey(row.Id), row.Id + " 不在 13 条水系召唤名册");
                Assert.True(_waterSummon[row.Id] == asset, row.Id + " 映射不符");
            }
            foreach (string id in _waterSummon.Keys)
                Assert.True(rosterIds.Contains(id), "名册缺少技巧：" + id);
        }

        [Fact]
        public void DirectCodexEntry_Sprite281_ResolvesToSeal()
        {
            Assert.True(SummonAssetTable.TryGet("sprite_281", out string asset));
            Assert.Equal("seal", asset);
            Assert.True(SummonAssetTable.IsVerifiedVanilla(asset));
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("tq_does_not_exist")]
        public void UnknownEntry_FallsBackToNullOverride(string pId)
        {
            Assert.False(SummonAssetTable.TryGet(pId, out string asset));
            Assert.Null(asset);
        }

        [Fact]
        public void AbilityKit_PassesTableAssetAsOverrideAssetId()
        {
            string text = ReadSource(Path.Combine("Code", "Realm", "AbilityCodex", "Runtime", "AbilityKit.cs"));
            Assert.Contains("SummonAssetTable.TryGet(pEntry.Id, out overrideAssetId)", text);
            Assert.Contains("SummonEngine.TrySummon(pCaster, pTarget, pEntry, overrideAssetId: overrideAssetId)", text);
        }

        [Fact]
        public void SummonEngine_ForwardsOverrideAssetIdToSpawn()
        {
            string text = ReadSource(Path.Combine("Code", "Realm", "Prototype", "SummonEngine.cs"));
            Assert.Contains("string overrideAssetId = null", text);
            Assert.Contains("SpawnOne(owner, target, anchor, pEntry, overrideAssetId)", text);
            // override 仅在库内存在时才替换，缺失回落映射表 / 系别兜底。
            Assert.Contains("AssetManager.actor_library.has(overrideAssetId)", text);
        }

        private static string ReadSource(string pRelative)
        {
            DirectoryInfo dir = new DirectoryInfo(AppContext.BaseDirectory);
            while (dir != null)
            {
                if (File.Exists(Path.Combine(dir.FullName, "Code", "UI", "UIScale.cs")))
                    return File.ReadAllText(Path.Combine(dir.FullName, pRelative), Encoding.UTF8);
                dir = dir.Parent;
            }
            throw new DirectoryNotFoundException("找不到仓库根（Code/UI/UIScale.cs）");
        }
    }
}
#endif
