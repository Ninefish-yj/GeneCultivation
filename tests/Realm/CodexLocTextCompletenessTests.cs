#if UNIT_TESTS
using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using Code.Combat.Fx.PixelFx;
using Code.Realm.AbilityCodex;
using Xunit;

namespace GeneCultivation.Tests.Realm
{
    /// <summary>
    /// 图鉴条目（火 145 + 水 145 + 雷 145，合计 435）
    /// 文案完整性与本地化一致性自检：
    ///   1) 机制/画面/代价/克制/注/评语逐条非空、不含占位标记；英文名不含中文；
    ///   2) 火/水/雷编号分段与本支归属一致（火 001..136+427..435 / 145，水 137..281 / 145，雷 282..426 / 145）；
    ///   3) 9 个语言包 key 集合完全一致（非中文界面走英文摘要兜底，条目长文本仅中文源，见 AbilityCodexDisplay）；
    ///   4) 英文摘要不含中文残留；
    ///   5) 抽样代表条目声明的数值/状态/图元与实现数据一致；
    ///   6) 中文说明只讲机制不写数值：不含阿拉伯数字与百分号（倍率/时长/冷却/半径/概率只留参数区与英文摘要）。
    /// </summary>
    public class CodexLocTextCompletenessTests
    {
        private static readonly string[] PlaceholderTokens =
            { "TODO", "XXX", "xxx", "待补", "占位", "示例", "??" };

        private static readonly Regex Cjk = new Regex(@"[一-鿿]", RegexOptions.Compiled);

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

        private static bool IsWater(AbilityCodexEntry e)
        {
            return AbilityCodexBranches.BranchIdOf(e) == "water";
        }

        [Fact]
        public void AllElementEntries_TextFieldsComplete_NoPlaceholder_NameEnHasNoCjk()
        {
            var entries = AbilityCodexDb.BySeries(AbilitySeries.Element);
            Assert.Equal(435, entries.Count);

            foreach (AbilityCodexEntry e in entries)
            {
                Assert.False(string.IsNullOrWhiteSpace(e.Name), e.Id + " 中文名为空");
                Assert.False(string.IsNullOrWhiteSpace(e.NameEn), e.Id + " 英文名为空");
                Assert.False(string.IsNullOrWhiteSpace(e.Mechanism), e.Id + " 机制说明为空");
                Assert.False(string.IsNullOrWhiteSpace(e.Scene), e.Id + " 画面为空");
                Assert.False(string.IsNullOrWhiteSpace(e.CostText), e.Id + " 代价为空");
                Assert.False(string.IsNullOrWhiteSpace(e.Counter), e.Id + " 克制为空");
                Assert.False(string.IsNullOrWhiteSpace(e.Note), e.Id + " 注为空");
                Assert.False(string.IsNullOrWhiteSpace(e.Appraisal), e.Id + " 评语为空");

                Assert.False(Cjk.IsMatch(e.NameEn), e.Id + " 英文名含中文：" + e.NameEn);

                string[] prose = { e.Mechanism, e.Scene, e.CostText, e.Counter, e.Note, e.Appraisal, e.NameEn };
                foreach (string text in prose)
                {
                    foreach (string token in PlaceholderTokens)
                        Assert.False(text.Contains(token), e.Id + " 含占位标记 " + token);
                }

                // 描述性字段长度下限（代价标签允许短文案，仅要求非空）。
                Assert.InRange(e.Mechanism.Length, 4, 200);
                Assert.InRange(e.Scene.Length, 4, 200);
                Assert.InRange(e.Counter.Length, 4, 120);
                Assert.InRange(e.Note.Length, 4, 120);
            }
        }

        [Fact]
        public void FireAndWater_IdsPartitioned_136And145()
        {
            var entries = AbilityCodexDb.BySeries(AbilitySeries.Element);
            int fire = 0, water = 0, thunder = 0;
            foreach (AbilityCodexEntry e in entries)
            {
                int num = int.Parse(e.Id.Substring("sprite_".Length));
                string bid = AbilityCodexBranches.BranchIdOf(e);
                if (bid == "water")
                {
                    water++;
                    Assert.True(num >= 137 && num <= 281, e.Id + " 水系编号越界");
                }
                else if (bid == "thunder")
                {
                    thunder++;
                    Assert.True(num >= 282 && num <= 426, e.Id + " 雷系编号越界");
                }
                else
                {
                    fire++;
                    Assert.True((num >= 1 && num <= 136) || (num >= 427 && num <= 435), e.Id + " 火系编号越界");
                }
            }
            Assert.Equal(145, fire);
            Assert.Equal(145, water);
            Assert.Equal(145, thunder);
        }

        [Fact]
        public void Locales_NineLanguages_ShareIdenticalKeys()
        {
            string root = RepoRoot();
            Assert.False(string.IsNullOrEmpty(root), "找不到仓库根");
            string dir = Path.Combine(root, "Locales");
            string[] files = Directory.GetFiles(dir, "*.json");
            Assert.Equal(9, files.Length);

            HashSet<string> baseline = null;
            foreach (string file in files)
            {
                string raw = File.ReadAllText(file).TrimStart('﻿');
                var parsed = MiniJson.Parse(raw) as Dictionary<string, object>;
                Assert.NotNull(parsed);
                var keys = new HashSet<string>(parsed.Keys);
                if (baseline == null) baseline = keys;
                else
                {
                    Assert.True(baseline.Count == keys.Count, Path.GetFileName(file) + " key 数不一致");
                    foreach (string k in baseline)
                        Assert.True(keys.Contains(k), Path.GetFileName(file) + " 缺 key：" + k);
                }
            }
            Assert.NotNull(baseline);
        }

        [Fact]
        public void EnglishSummary_ContainsNoCjk()
        {
            foreach (AbilityCodexEntry e in AbilityCodexDb.BySeries(AbilitySeries.Element))
            {
                string summary = AbilityCodexDisplay.EnglishSummary(e);
                Assert.False(Cjk.IsMatch(summary), e.Id + " 英文摘要含中文：" + summary);
            }
        }

        [Fact]
        public void ChineseProse_NoHardNumbersOrPercent()
        {
            // 中文说明只讲机制、不写数值：Mechanism/Scene/CostText/Counter/Note/Appraisal 不得出现阿拉伯数字与百分号；
            // 伤害倍率 / 时长 / 冷却 / 半径 / 概率等数值只留在参数区（Power/Radius/Duration/StatusDuration 等）与英文摘要。
            // 白名单：寸/尺/丈/步/次/段/层/阶/律等描写性量级词与中文数字属于文学表述，不算参数泄漏。
            var entries = AbilityCodexDb.BySeries(AbilitySeries.Element);
            Assert.Equal(435, entries.Count);
            Regex digit = new Regex(@"\d");
            foreach (AbilityCodexEntry e in entries)
            {
                string[] prose = { e.Mechanism, e.Scene, e.CostText, e.Counter, e.Note, e.Appraisal };
                foreach (string v in prose)
                {
                    Assert.False(digit.IsMatch(v), e.Id + " 中文说明含数值: " + v);
                    Assert.False(v.Contains("%") || v.Contains("％"), e.Id + " 中文说明含百分比: " + v);
                }
            }
        }

        [Fact]
        public void RepresentativeEntries_DeclaredParamsMatchData()
        {
            // 引火（sprite_001，火系九律之一）：无代价、单次爆裂、附着燃烧 3.0s。
            AbilityCodexEntry ember = AbilityCodexDb.Get("sprite_001");
            Assert.Equal("引火", ember.Name);
            Assert.Equal("Ember Touch", ember.NameEn);
            Assert.Equal(AbilityCostKind.None, ember.CostKind);
            Assert.Equal(0f, ember.CostValue);
            Assert.Equal(AbilityEffectKind.Damage, ember.EffectKind);
            Assert.Equal(AbilityFxPattern.Burst, ember.Pattern);
            Assert.Equal("burning", ember.StatusId);
            Assert.Equal(3.0f, ember.StatusDuration, 3);
            Assert.Equal(0.85f, ember.Power, 3);
            Assert.Equal(2.0f, ember.Radius, 3);
            Assert.Equal(2.5f, ember.Duration, 3);

            // 露珠（sprite_153，水系同源「泉脉」旁支）：体温 0.01、治疗、自身护盾 3.0s。
            AbilityCodexEntry dew = AbilityCodexDb.Get("sprite_153");
            Assert.Equal("露珠", dew.Name);
            Assert.Equal("Dewdrop", dew.NameEn);
            Assert.Equal(AbilityCostKind.BodyHeat, dew.CostKind);
            Assert.Equal(0.01f, dew.CostValue, 3);
            Assert.Equal(AbilityEffectKind.Heal, dew.EffectKind);
            Assert.Equal(AbilityFxPattern.Burst, dew.Pattern);
            Assert.Equal("shield", dew.StatusId);
            Assert.Equal(3.0f, dew.StatusDuration, 3);
            Assert.Equal(0.55f, dew.Power, 3);
            Assert.Equal(1.4f, dew.Radius, 3);
            Assert.Equal(2.5f, dew.Duration, 3);
            Assert.Equal("WaterDew", dew.Art);
            Assert.Equal("WaterRipple", dew.SecondaryArt);

            // 两位主超能：本支统辖，主宰档。
            AbilityCodexEntry fireLord = AbilityCodexDb.Get("sprite_136");
            Assert.Equal("火主", fireLord.Name);
            Assert.Equal("fire_lord_01", fireLord.ChainId);
            Assert.Equal("主宰", fireLord.Quality);

            AbilityCodexEntry waterLord = AbilityCodexDb.Get("sprite_146");
            Assert.Equal("水主", waterLord.Name);
            Assert.Equal("water_lord_01", waterLord.ChainId);
            Assert.Equal("主宰", waterLord.Quality);
        }
    }
}
#endif
