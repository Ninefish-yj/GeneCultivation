#if UNIT_TESTS
using System.Collections.Generic;
using Code.Realm.AbilityCodex;
using Xunit;

namespace GeneCultivation.Tests.Realm
{
    /// <summary>
    /// 召唤盘点回归（2026-12-26 核定，见 docs/代码地图.md §7）：
    /// 290 条新口径图鉴里只有 sprite_281「万水听令」一条 EffectKind == Summon；
    /// 旧 396 条图鉴的 9 条 Summon 未实装条目（036 壁虎断尾 等）与 282 怨灵已随 e6b20222 清空，
    /// 编号现由元素系条目复用；现役召唤入口是技巧层 Summon 槽的 13 条水系技巧（EffectKind == Summon）。
    /// 走纯数据表（AbilityCodexDb + TechniqueRoster），不依赖 Unity。
    /// </summary>
    public class SummonRosterTests
    {
        [Fact]
        public void CodexEntries_EffectKindSummon_OnlySprite281()
        {
            var summon = new List<AbilityCodexEntry>();
            foreach (AbilityCodexEntry e in AbilityCodexDb.All)
                if (e.EffectKind == AbilityEffectKind.Summon) summon.Add(e);

            Assert.Single(summon);
            Assert.Equal("sprite_281", summon[0].Id);
            Assert.Equal("万水听令", summon[0].Name);
            Assert.Equal("water_drive", summon[0].ChainId);
            Assert.Equal(AbilitySeries.Element, summon[0].Series);
        }

        [Fact]
        public void OldSummonTableEntries_AreGoneInCurrent290Codex()
        {
            Assert.Equal(435, AbilityCodexDb.Count);
            // 旧 9 条 Summon 条目 + 怨灵不在当前图鉴（291 段已顺延给雷之九律「引电」；新增 291..435 无 Summon 条目）。
            Assert.NotNull(AbilityCodexDb.Get("sprite_291"));
            Assert.Equal("引电", AbilityCodexDb.Get("sprite_291").Name);
            Assert.Null(AbilityCodexDb.Get("sprite_000"));
            string[] recycled = { "sprite_036", "sprite_040", "sprite_044", "sprite_188", "sprite_241", "sprite_246", "sprite_260", "sprite_275" };
            var oldNames = new HashSet<string> { "壁虎断尾", "乌鸦衔信", "蜂群", "双身", "种子库", "护花", "世界树", "尸变", "还魂", "怨灵" };
            foreach (string id in recycled)
            {
                AbilityCodexEntry e = AbilityCodexDb.Get(id);
                Assert.NotNull(e);
                Assert.False(oldNames.Contains(e.Name), id + " 仍沿用旧 Summon 条目名：" + e.Name);
                Assert.NotEqual(AbilityEffectKind.Summon, e.EffectKind);
            }
        }

        [Fact]
        public void SummonSlotTechniques_17Total_13EffectSummon_AllWater()
        {
            var slot = new List<TechniqueRow>();
            var effect = new List<TechniqueRow>();
            foreach (TechniqueRow r in TechniqueRoster.All)
            {
                if (r.Kind == TechniqueId.Summon) slot.Add(r);
                if (r.EffectKind == AbilityEffectKind.Summon) effect.Add(r);
            }

            Assert.Equal(17, slot.Count);
            Assert.Equal(13, effect.Count);
            Assert.Equal(13, slot.Count - 4); // 另 4 条只借 Summon 演出形态、结算为 Dot/Damage

            var effectEntryIds = new HashSet<string>();
            foreach (TechniqueRow r in effect)
            {
                // 13 条召唤技巧全部挂水系条目（2026-12-26 盘点）。
                Assert.True(string.CompareOrdinal(r.RequireEntryId, "sprite_137") >= 0, r.Id + " 归属非水系条目：" + r.RequireEntryId);
                Assert.Equal(TechniqueId.Summon, r.Kind);
                effectEntryIds.Add(r.RequireEntryId);
            }
            Assert.Contains("sprite_231", effectEntryIds);
            Assert.Contains("sprite_281", effectEntryIds);
            for (int i = 263; i <= 272; i++) Assert.Contains("sprite_" + i.ToString("000"), effectEntryIds);

            var shapeOnly = new List<string>();
            foreach (TechniqueRow r in slot)
                if (r.EffectKind != AbilityEffectKind.Summon) shapeOnly.Add(r.RequireEntryId);
            shapeOnly.Sort(string.CompareOrdinal);
            Assert.Equal(new[] { "sprite_082", "sprite_122", "sprite_136", "sprite_146" }, shapeOnly.ToArray());
        }
    }
}
#endif