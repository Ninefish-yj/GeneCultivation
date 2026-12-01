#if UNIT_TESTS
using System.Collections.Generic;
using Code.Realm.AbilityCodex;
using Xunit;

namespace GeneCultivation.Tests.Realm
{
    /// <summary>技巧层·纯逻辑核：枚举往返、空注册表回退、空槽/空技能空安全、平分按枚举序。</summary>
    public class CodexTechniqueTests
    {
        private static CodexSkill Skill(string pArt = "AtomBeam", uint pRgb = 0xFF0000u)
        {
            return new CodexSkill("技巧技能", "阶段技能", AbilityEffectKind.Damage, AbilityFxPattern.Burst,
                pArt, null, pRgb, 1f, 1f, null, 1);
        }

        [Theory]
        [InlineData(TechniqueId.Melee, "melee")]
        [InlineData(TechniqueId.Ranged, "ranged")]
        [InlineData(TechniqueId.Field, "field")]
        [InlineData(TechniqueId.Summon, "summon")]
        [InlineData(TechniqueId.Boon, "boon")]
        [InlineData(TechniqueId.Hex, "hex")]
        [InlineData(TechniqueId.Mobility, "mobility")]
        [InlineData(TechniqueId.Oracle, "oracle")]
        public void IdString_RoundTrip(TechniqueId pId, string pRaw)
        {
            Assert.Equal(pRaw, TechniqueIds.ToIdString(pId));
            Assert.Equal(pId, TechniqueIds.Parse(pRaw));
        }

        [Theory]
        [InlineData("")]
        [InlineData("   ")]
        [InlineData("unknown")]
        [InlineData("school")]
        public void Parse_EmptyOrUnknown_None(string pRaw)
        {
            Assert.Equal(TechniqueId.None, TechniqueIds.Parse(pRaw));
        }

        [Fact]
        public void Parse_IsCaseInsensitive_AndTrims()
        {
            Assert.Equal(TechniqueId.Oracle, TechniqueIds.Parse(" ORACLE "));
            Assert.Equal(TechniqueId.Hex, TechniqueIds.Parse("Hex"));
        }

        [Fact]
        public void None_StringIsEmpty_AndDisplayNameFallback()
        {
            Assert.Equal(string.Empty, TechniqueIds.ToIdString(TechniqueId.None));
            Assert.Equal("未绑定", TechniqueIds.DisplayName(TechniqueId.None));
        }

        [Fact]
        public void EmptyRegistry_AllChainFallsBackToNull()
        {
            Assert.Null(AbilityCodexTechniques.Of("sprite_999"));
            Assert.Null(AbilityCodexTechniques.SlotAt("sprite_999", TechniqueId.Hex));
            Assert.Null(AbilityCodexTechniques.SkillAt("sprite_999", TechniqueId.Hex, 0));
            Assert.Null(AbilityCodexTechniques.SkillAt(null, TechniqueId.Melee, 2));
        }

        [Fact]
        public void Slot_EmptySkill_OutOfRange_ReturnsNull_NoCrossClamp()
        {
            CodexSkill first = Skill();
            var slot = new CodexTechniqueSlot(TechniqueId.Hex, "咒蚀控场", first, null, null);
            var set = CodexTechniqueSet.Of("sprite_999", slot);

            Assert.Same(first, set.SlotAt(TechniqueId.Hex).SkillAt(0));
            Assert.Null(set.SlotAt(TechniqueId.Hex).SkillAt(1));   // 空技能
            Assert.Null(set.SlotAt(TechniqueId.Hex).SkillAt(2));   // 空技能
            Assert.Null(set.SlotAt(TechniqueId.Hex).SkillAt(5));   // 越界不钳制到首尾
            Assert.Null(set.SlotAt(TechniqueId.Hex).SkillAt(-1));
            Assert.Null(set.SlotAt(TechniqueId.Melee));            // 未开放槽
        }

        [Fact]
        public void Pick_HighestScoreWins_RegardlessOfOrder()
        {
            var scored = new List<KeyValuePair<TechniqueId, float>>
            {
                new KeyValuePair<TechniqueId, float>(TechniqueId.Mobility, 1f),
                new KeyValuePair<TechniqueId, float>(TechniqueId.Hex, 1f),
                new KeyValuePair<TechniqueId, float>(TechniqueId.Melee, 2f),
            };
            Assert.Equal(TechniqueId.Melee, TechniqueAffinityRules.Pick(scored));
        }

        [Fact]
        public void Pick_Tie_BreaksByEnumOrder()
        {
            // 插入顺序 Hex 在前，但平分时枚举序更小的 Melee 落定。
            var scored = new List<KeyValuePair<TechniqueId, float>>
            {
                new KeyValuePair<TechniqueId, float>(TechniqueId.Hex, 1f),
                new KeyValuePair<TechniqueId, float>(TechniqueId.Melee, 1f),
            };
            Assert.Equal(TechniqueId.Melee, TechniqueAffinityRules.Pick(scored));
        }

        [Fact]
        public void Pick_EmptyOrNone_ReturnsNone()
        {
            Assert.Equal(TechniqueId.None, TechniqueAffinityRules.Pick(null));
            var onlyNone = new List<KeyValuePair<TechniqueId, float>>
            {
                new KeyValuePair<TechniqueId, float>(TechniqueId.None, 5f),
            };
            Assert.Equal(TechniqueId.None, TechniqueAffinityRules.Pick(onlyNone));
        }
    }
}
#endif
