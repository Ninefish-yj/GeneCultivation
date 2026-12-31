#if UNIT_TESTS
using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using Code.Combat.Fx;
using Code.Combat.Fx.PixelFx;
using Code.Realm.AbilityCodex;
using Xunit;

namespace GeneCultivation.Tests
{
    /// <summary>
    /// 领域技彻底统一生成（口径 C）迁移校验：
    /// 435 条领域技全部由注册表合成 dm_sprite_XXX；旧名册 17 条真域技行（tq_*）的数据快照原样进合成 def 管线，
    /// 存档旧 id 经 <see cref="TechniqueIdMigration"/> 改写为新 id；17 套已验收领域场换挂接 id 后仍可播，实现类不变。
    /// </summary>
    public class AbilityDomainMigrationTests
    {
        /// <summary>
        /// 17 条旧域技行迁移对照表：超能条目 id、旧名册 id、新技法 id、新 fx id、原 PxTech 实现类名、旧门槛（= 注册表 spec Gate）。
        /// </summary>
        private sealed class MigrationRow
        {
            public readonly string EntryId;
            public readonly string OldId;
            public readonly string NewTechId;
            public readonly string NewFxId;
            public readonly string PxClassName;
            public MigrationRow(string entryId, string oldId, string newTechId, string newFxId, string pxClassName)
            {
                EntryId = entryId; OldId = oldId; NewTechId = newTechId; NewFxId = newFxId; PxClassName = pxClassName;
            }
        }

        private static readonly MigrationRow[] Migrated =
        {
            new MigrationRow("sprite_001", "tq_liuwen", "dm_sprite_001", "px-tech-dm_sprite_001", "PxTechLiuwen"),
            new MigrationRow("sprite_002", "tq_xuxin", "dm_sprite_002", "px-tech-dm_sprite_002", "PxTechXuxin"),
            new MigrationRow("sprite_003", "tq_jiaofeng", "dm_sprite_003", "px-tech-dm_sprite_003", "PxTechJiaofeng"),
            new MigrationRow("sprite_004", "tq_rongku", "dm_sprite_004", "px-tech-dm_sprite_004", "PxTechRongku"),
            new MigrationRow("sprite_005", "tq_yuanhuo", "dm_sprite_005", "px-tech-dm_sprite_005", "PxTechYuanhuo"),
            new MigrationRow("sprite_006", "tq_xinlu", "dm_sprite_006", "px-tech-dm_sprite_006", "PxTechXinlu"),
            new MigrationRow("sprite_008", "tq_buxi", "dm_sprite_008", "px-tech-dm_sprite_008", "PxTechBuxi"),
            new MigrationRow("sprite_009", "tq_guiwei", "dm_sprite_009", "px-tech-dm_sprite_009", "PxTechGuiwei"),
            new MigrationRow("sprite_036", "tq_lunyan_huanneizhuan", "dm_sprite_036", "px-tech-dm_sprite_036", "PxTechLunyanHuanneizhuan"),
            new MigrationRow("sprite_045", "tq_tianlujiangshi_koujie", "dm_sprite_045", "px-tech-dm_sprite_045", "PxTechTianlujiangshiKoujie"),
            new MigrationRow("sprite_123", "tq_jiehui_diechang", "dm_sprite_123", "px-tech-dm_sprite_123", "PxTechJiehuiDiechang"),
            new MigrationRow("sprite_124", "tq_jieyan_huohuo", "dm_sprite_124", "px-tech-dm_sprite_124", "PxTechJieyanHuohuo"),
            new MigrationRow("sprite_125", "tq_jieyanlinshi_sanhuan", "dm_sprite_125", "px-tech-dm_sprite_125", "PxTechJieyanlinshiSanhuan"),
            new MigrationRow("sprite_131", "tq_fenjie_huojie", "dm_sprite_131", "px-tech-dm_sprite_131", "PxTechFenjieHuojie"),
            new MigrationRow("sprite_132", "tq_yanhuang_wanfu", "dm_sprite_132", "px-tech-dm_sprite_132", "PxTechYanhuangWanfu"),
            new MigrationRow("sprite_134", "tq_zhongyan_jinlu", "dm_sprite_134", "px-tech-dm_sprite_134", "PxTechZhongyanJinlu"),
            new MigrationRow("sprite_135", "tq_fenshi_jiaotu", "dm_sprite_135", "px-tech-dm_sprite_135", "PxTechFenshiJiaotu"),
        };

        [Fact]
        public void LegacySnapshots_Are17_AndCarryFullRowData()
        {
            Assert.Equal(17, AbilityDomainLegacyDefs.Count);
            foreach (MigrationRow row in Migrated)
            {
                Assert.True(AbilityDomainLegacyDefs.TryGet(row.EntryId, out AbilityDomainLegacyDefs.Snapshot snap), row.EntryId + " 缺迁移快照");
                Assert.False(string.IsNullOrEmpty(snap.NameZh), row.EntryId + " 缺名称");
                Assert.False(string.IsNullOrEmpty(snap.NameEn), row.EntryId + " 缺英文名");
                Assert.False(string.IsNullOrEmpty(snap.DescZh), row.EntryId + " 缺说明");
                Assert.True(snap.Power > 0f, row.EntryId + " Power 异常");
                Assert.True(snap.Radius >= 1.2f && snap.Radius <= 7f, row.EntryId + " Radius 越界");
                Assert.True(snap.Duration > 0f, row.EntryId + " Duration 异常");
                Assert.True(snap.Cooldown >= 8f, row.EntryId + " Cooldown 异常");
                Assert.False(string.IsNullOrEmpty(snap.Art), row.EntryId + " 缺图元");
                Assert.True(snap.RequireRealmTier >= 6 && snap.RequireRealmTier <= 9, row.EntryId + " Gate 越界");
            }
        }

        [Fact]
        public void RegistrySpecs_ForMigratedRows_MatchSnapshotGate_AndNewIds()
        {
            foreach (MigrationRow row in Migrated)
            {
                AbilityDomainSpec spec = AbilityDomainRegistry.Get(row.EntryId);
                Assert.NotNull(spec);
                Assert.Equal(row.NewTechId, spec.TechniqueId);
                Assert.Equal(row.NewFxId, spec.FxId);
                Assert.Equal(row.NewTechId, TechniqueDomainRule.ResolveTechniqueId(row.EntryId, spec.Gate));
                Assert.True(AbilityDomainRegistry.IsDomainFx(spec.FxId));

                Assert.True(AbilityDomainLegacyDefs.TryGet(row.EntryId, out AbilityDomainLegacyDefs.Snapshot snap));
                // 门槛沿用旧行 RequireRealmTier，迁移不改境界要求
                Assert.Equal(snap.RequireRealmTier, spec.Gate);
                // 合成 def 名称/描述由快照带出（见 AbilityDomainDefs 快照支），注册表 spec.DomainNameZh 为领域短名，不参与面板显示
                Assert.False(string.IsNullOrEmpty(snap.NameZh));
                Assert.False(string.IsNullOrEmpty(snap.DescZh));
            }
        }

        [Fact]
        public void MigrationMap_Is17_OldToNew_AndNewIdsResolveToRegistry()
        {
            Assert.Equal(17, TechniqueIdMigration.Count);
            foreach (MigrationRow row in Migrated)
            {
                Assert.Equal(row.NewTechId, TechniqueIdMigration.Migrate(row.OldId));
                Assert.NotNull(AbilityDomainRegistry.ByTechniqueId(row.NewTechId));
            }
            // 未命中的旧/普通 id 原样返回
            Assert.Equal("tq_liaoren", TechniqueIdMigration.Migrate("tq_liaoren"));
            Assert.Null(TechniqueIdMigration.Migrate(null));
            Assert.Equal("", TechniqueIdMigration.Migrate(""));
        }

        [Fact]
        public void SeventeenMigratedDomainFx_AreRegistered_PlayedByOriginalClasses()
        {
            foreach (MigrationRow row in Migrated)
            {
                PxEffectMeta meta = PxEffects.MetaOf(row.NewFxId);
                Assert.NotNull(meta);
                IPxEffect fx = PxEffects.Create(row.NewFxId);
                Assert.NotNull(fx);
                Assert.Equal(row.PxClassName, fx.GetType().Name);
                Assert.True(PxEffects.IsPersistent(row.NewFxId), row.NewFxId + " 应为常驻领域场");
            }
        }

        [Fact]
        public void Registry_IsOneDomainPerEntry_281Unique()
        {
            Assert.Equal(435, AbilityDomainRegistry.All.Length);
            var entries = new HashSet<string>();
            var techniques = new HashSet<string>();
            var fxs = new HashSet<string>();
            foreach (AbilityDomainSpec spec in AbilityDomainRegistry.All)
            {
                Assert.True(entries.Add(spec.EntryId), "条目领域重复: " + spec.EntryId);
                Assert.True(techniques.Add(spec.TechniqueId), "技法 id 重复: " + spec.TechniqueId);
                Assert.True(fxs.Add(spec.FxId), "fx id 重复: " + spec.FxId);
                Assert.Same(spec, AbilityDomainRegistry.Get(spec.EntryId));
            }
            Assert.Equal(435, entries.Count);
            Assert.Equal(435, techniques.Count);
            Assert.Equal(435, fxs.Count);
        }

        [Fact]
        public void NoFromRosterSymbolRemainsInSource()
        {
            string root = RepoRoot();
            foreach (string file in Directory.GetFiles(Path.Combine(root, "Code"), "*.cs", SearchOption.AllDirectories))
            {
                if (file.Contains("bin/") || file.Contains("obj/")) continue;
                string text = File.ReadAllText(file);
                Assert.DoesNotContain("FromRoster", text);
            }
        }

        private static string RepoRoot()
        {
            DirectoryInfo dir = new DirectoryInfo(AppContext.BaseDirectory);
            while (dir != null)
            {
                if (File.Exists(Path.Combine(dir.FullName, "Code", "Combat", "Fx", "PixelFx", "PxEffect.cs")))
                    return dir.FullName;
                dir = dir.Parent;
            }
            throw new DirectoryNotFoundException("找不到仓库根（Code/Combat/Fx/PxEffect.cs）");
        }
    }
}
#endif
