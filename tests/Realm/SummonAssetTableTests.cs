#if UNIT_TESTS
using System.Collections.Generic;
using Code.Realm.AbilityCodex;
using Xunit;

namespace GeneCultivation.Tests.Realm
{
    /// <summary>
    /// 召唤技巧 → 原版生物资产映射表回归（2026-12-27 核定）：
    /// 名册 17 条 Summon 槽技巧（火 3 + 水 14）与直召条目 sprite_281 全部有非空映射；
    /// 每个映射 id 必须落在反编译核实过的原版生物白名单内；火系入火系池、水系入水系池；
    /// 未命中条目走 SummonEngine 既有系别兜底，表本身不提供兜底。纯数据校验，不依赖 Unity。
    /// </summary>
    public class SummonAssetTableTests
    {
        // 火系 Summon 槽的前置途径 id（与 TechniqueRows013/016/LordFire 对齐）。
        private static readonly HashSet<string> _fireEntries =
            new HashSet<string> { "sprite_082", "sprite_122", "sprite_136" };

        [Fact]
        public void EverySummonSlotTechnique_HasVerifiedVanillaMapping()
        {
            foreach (TechniqueRow r in TechniqueRoster.All)
            {
                if (r.Kind != TechniqueId.Summon) continue;
                Assert.True(SummonAssetTable.TryGet(r.Id, out var assetId), r.Id + " 缺召唤资产映射");
                Assert.False(string.IsNullOrEmpty(assetId), r.Id + " 映射为空");
                Assert.True(SummonAssetTable.IsVerifiedVanilla(assetId), r.Id + " 映射到未核实原版 id：" + assetId);
            }
        }

        [Fact]
        public void EveryEffectSummonCodexEntry_IsMapped()
        {
            foreach (AbilityCodexEntry e in AbilityCodexDb.All)
            {
                if (e.EffectKind != AbilityEffectKind.Summon) continue;
                Assert.True(SummonAssetTable.TryGet(e.Id, out var assetId), e.Id + " 直召条目缺映射");
                Assert.True(SummonAssetTable.IsVerifiedVanilla(assetId), e.Id + " 映射到未核实原版 id：" + assetId);
            }
        }

        [Fact]
        public void FireSummonRows_MapToFirePool_WaterRows_MapToWaterPool()
        {
            HashSet<string> firePool = new HashSet<string>(SummonAssetTable.FirePool);
            HashSet<string> waterPool = new HashSet<string>(SummonAssetTable.WaterPool);
            foreach (TechniqueRow r in TechniqueRoster.All)
            {
                if (r.Kind != TechniqueId.Summon) continue;
                string assetId = SummonAssetTable.All[r.Id];
                bool isFire = _fireEntries.Contains(r.RequireEntryId);
                bool inPool = isFire ? firePool.Contains(assetId) : waterPool.Contains(assetId);
                Assert.True(inPool, r.Id + "（" + r.RequireEntryId + "）→ " + assetId + " 不属于对应系别生物池");
            }
        }

        [Fact]
        public void TableEntries_AllVerifiedVanilla_NoTemplateIds()
        {
            foreach (KeyValuePair<string, string> kv in SummonAssetTable.All)
            {
                Assert.True(SummonAssetTable.IsVerifiedVanilla(kv.Value), kv.Key + " → " + kv.Value);
                Assert.False(kv.Value.StartsWith("$"), kv.Key + " 映射到内部模板：" + kv.Value);
            }
        }

        [Fact]
        public void Fallback_UnknownEntry_ReturnsFalse()
        {
            Assert.False(SummonAssetTable.TryGet(null, out _));
            Assert.False(SummonAssetTable.TryGet(string.Empty, out _));
            Assert.False(SummonAssetTable.TryGet("tq_does_not_exist", out _));
        }

        [Fact]
        public void RosterCounts_StayInAgreement()
        {
            int summonSlot = 0;
            foreach (TechniqueRow r in TechniqueRoster.All)
                if (r.Kind == TechniqueId.Summon) summonSlot++;

            Assert.Equal(17, summonSlot);
            // 表内 = 17 条技巧 + 1 条直召条目 sprite_281。
            Assert.Equal(18, SummonAssetTable.All.Count);
            Assert.True(SummonAssetTable.TryGet("sprite_281", out _));
        }
    }
}
#endif
