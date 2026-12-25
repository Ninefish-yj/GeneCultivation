using System;
using System.Collections.Generic;
using Code.Realm.AbilityCodex;
using Xunit;

namespace GeneCultivation.Tests
{
    /// <summary>
    /// 全 145 超能领域 · 严格认定 / 注册表 / 战斗释放 / 运行时收域（DomainSustain）纯逻辑测试。
    /// 口径（2026-12-24；2026-12-25 追加水系九律样板 9 条）：真领域 = Kind=Field && Pattern=Field && tier≥6 && Duration>0 && 非语义剔除表；
    /// 145 超能每条一个专属领域（17 条真域技行 + 128 条合成领域 dm_sprite_XXX）；领域技是战斗释放招式（不再自动开域），
    /// 存续时长不固定、由 DomainSustain 运行时条件驱动收域。
    /// </summary>
    public class TechniqueDomainRuleTests
    {
        [Fact]
        public void StrictDomainScope_34FieldRows_Only17AreRealDomains()
        {
            int fieldRows = 0, domains = 0;
            var excluded = new List<string>();
            for (int i = 0; i < TechniqueRoster.All.Length; i++)
            {
                TechniqueRow r = TechniqueRoster.All[i];
                if (r.RequireRealmTier >= 6 && r.Pattern == AbilityFxPattern.Field)
                {
                    fieldRows++;
                    if (r.IsDomain) domains++;
                    else excluded.Add(r.Id);
                    Assert.Equal(r.IsDomain, TechniqueDomainScope.IsDomain(r.Id, r.Kind, r.Pattern, r.RequireRealmTier, r.Duration));
                }
                else
                {
                    Assert.False(r.IsDomain, r.Id + " 硬条件不满足不应为领域");
                }
                if (r.Kind == TechniqueId.Hex) Assert.False(r.IsDomain, r.Id + " Hex 控制阵永远不算领域");
            }
            Assert.Equal(34, fieldRows);
            Assert.Equal(17, domains);
            Assert.Equal(17, excluded.Count);
            // 7 条 Hex 控制阵 + 10 条大范围 AoE/天降打击全部被剔除且永不回来
            string[] hex = { "tq_luming_duanli", "tq_tianlujiangshi_fenglu", "tq_huofenglin_fengzhu", "tq_tianchi_rewo", "tq_longnu_fengfeng", "tq_yanlongjiang_suoqiong", "tq_fenjie_fengjie" };
            string[] aoe = { "tq_tianfen", "tq_jinran_ranshenhuozhu", "tq_jinran_yunuchenghui", "tq_luqing_xiefu", "tq_yanlongjiang_tianzhu", "tq_jiehui_piaohui", "tq_jiehui_liewang", "tq_jieyanlinshi_tianlu", "tq_wanyan_guiyu", "tq_zhongyan_huojin" };
            foreach (string id in hex) { TechniqueRow r = TechniqueRoster.Find(id); Assert.Equal(TechniqueId.Hex, r.Kind); Assert.False(r.IsDomain); Assert.Contains(id, excluded); }
            foreach (string id in aoe) { TechniqueRow r = TechniqueRoster.Find(id); Assert.Equal(TechniqueId.Field, r.Kind); Assert.False(r.IsDomain); Assert.Contains(id, excluded); }
            // 17 条真领域逐条
            var real = new HashSet<string>();
            for (int i = 0; i < TechniqueRoster.All.Length; i++) if (TechniqueRoster.All[i].IsDomain) real.Add(TechniqueRoster.All[i].Id);
            string[] expect = {
                "tq_liuwen", "tq_xuxin", "tq_jiaofeng", "tq_rongku", "tq_yuanhuo", "tq_xinlu", "tq_buxi", "tq_guiwei",
                "tq_lunyan_huanneizhuan", "tq_tianlujiangshi_koujie", "tq_jiehui_diechang", "tq_jieyan_huohuo",
                "tq_jieyanlinshi_sanhuan", "tq_fenjie_huojie", "tq_yanhuang_wanfu", "tq_zhongyan_jinlu", "tq_fenshi_jiaotu" };
            Assert.Equal(expect.Length, real.Count);
            foreach (string id in expect) Assert.Contains(id, real);
        }

        [Fact]
        public void Registry_CoversAll145Entries_WithDistinctDomainIdentity()
        {
            Assert.Equal(145, AbilityDomainRegistry.Count);
            Assert.Equal(145, AbilityDomainRegistry.All.Length);
            var entries = new HashSet<string>();
            var names = new HashSet<string>();
            var fxs = new HashSet<string>();
            var techniques = new HashSet<string>();
            var themes = new HashSet<string>();
            var palettes = new HashSet<string>();
            int fromRoster = 0;
            for (int i = 0; i < AbilityDomainRegistry.All.Length; i++)
            {
                AbilityDomainSpec s = AbilityDomainRegistry.All[i];
                Assert.Equal("sprite_" + (i + 1).ToString("000"), s.EntryId);
                Assert.True(entries.Add(s.EntryId), "entry 重复 " + s.EntryId);
                Assert.True(names.Add(s.DomainNameZh), "领域名重复 " + s.DomainNameZh);
                Assert.True(fxs.Add(s.FxId), "fx 重复 " + s.FxId);
                Assert.True(techniques.Add(s.TechniqueId), "技法 id 重复 " + s.TechniqueId);
                Assert.True(themes.Add(s.PaletteKey + "|" + s.ThemeTag), "视觉主题重复 " + s.EntryId + " " + s.ThemeTag);
                palettes.Add(s.PaletteKey);
                Assert.True(s.Gate >= 6 && s.Gate <= 9, s.EntryId + " Gate 越界");
                Assert.True(s.RadiusTiles >= 4.5f && s.RadiusTiles <= 7f, s.EntryId + " Radius 越界");
                Assert.False(string.IsNullOrEmpty(s.ThemeNote), s.EntryId + " 缺语义说明");
                if (s.FromRoster)
                {
                    fromRoster++;
                    Assert.StartsWith("tq_", s.TechniqueId);
                    Assert.Equal("px-tech-" + s.TechniqueId.Substring(3), s.FxId);
                    TechniqueRow row = TechniqueRoster.Find(s.TechniqueId);
                    Assert.NotNull(row.Id);
                    Assert.True(row.IsDomain, s.TechniqueId + " 应为真域技行");
                    Assert.Equal(s.Gate, row.RequireRealmTier);
                    Assert.Equal(s.EntryId, row.RequireEntryId);
                }
                else
                {
                    Assert.Equal("dm_" + s.EntryId, s.TechniqueId);
                    Assert.Equal("px-tech-dm_" + s.EntryId, s.FxId);
                    Assert.Equal(6, s.Gate);
                    Assert.Null(TechniqueRoster.Find(s.TechniqueId).Id);   // 合成行不进名册
                }
                Assert.Equal(s, AbilityDomainRegistry.Get(s.EntryId));
                Assert.Equal(s, AbilityDomainRegistry.ByTechniqueId(s.TechniqueId));
                string fx; Assert.True(AbilityDomainRegistry.TryGetFx(s.TechniqueId, out fx)); Assert.Equal(s.FxId, fx);
                Assert.True(AbilityDomainRegistry.IsDomainFx(s.FxId));
            }
            Assert.Equal(17, fromRoster);
            Assert.Equal(145 - 17, 145 - fromRoster);
            // 23 套同系色族全部用到：火系暖色族 A~N（14）+ 水系冷色族 O~W（9）
            Assert.Equal(23, palettes.Count);
        }

        [Fact]
        public void ResolveSpec_EveryEntry_HasOwnDomain_AtOrAboveGate_AndNullBelowSix()
        {
            for (int i = 0; i < AbilityDomainRegistry.All.Length; i++)
            {
                AbilityDomainSpec s = AbilityDomainRegistry.All[i];
                AbilityCodexEntry entry = AbilityCodexDb.Get(s.EntryId);
                Assert.NotNull(entry);
                // 5 阶及以下一律不开域（领域技只能在六阶及以上释放）
                for (int tier = 1; tier <= 5; tier++)
                {
                    Assert.Null(TechniqueDomainRule.ResolveSpec(entry, tier));
                    Assert.Null(TechniqueDomainRule.ResolveTechniqueId(s.EntryId, tier));
                }
                // 达到规格门槛即解析到自己的领域（合成领域 6；真域技行按行门槛 6~9）
                for (int tier = s.Gate; tier <= 12; tier++)
                {
                    AbilityDomainSpec got = TechniqueDomainRule.ResolveSpec(entry, tier);
                    Assert.NotNull(got);
                    Assert.Equal(s.EntryId, got.EntryId);
                    Assert.Equal(s.TechniqueId, TechniqueDomainRule.ResolveTechniqueId(entry, tier));
                }
                if (s.Gate > 6) Assert.Null(TechniqueDomainRule.ResolveSpec(entry, 6));
                // 真域技行可解析回名册行；合成领域 ResolveRow 返回 default
                TechniqueRow row = TechniqueDomainRule.ResolveRow(entry, s.Gate);
                if (s.FromRoster) Assert.Equal(s.TechniqueId, row.Id);
                else Assert.Null(row.Id);
            }
            Assert.Null(TechniqueDomainRule.ResolveSpec((AbilityCodexEntry)null, 9));
            Assert.Null(TechniqueDomainRule.ResolveSpec("sprite_999", 9));
        }

        [Fact]
        public void LordEntry_PrefersOwnSovereignDomain()
        {
            // 主超能 sprite_136 有自己的领域「万火朝宗域」（dm_sprite_136），优先于下位 sprite_001 的留温
            AbilityDomainSpec spec = TechniqueDomainRule.ResolveSpec("sprite_136", 9);
            Assert.NotNull(spec);
            Assert.Equal("sprite_136", spec.EntryId);
            Assert.Equal("dm_sprite_136", spec.TechniqueId);
            Assert.Equal("px-tech-dm_sprite_136", spec.FxId);
            Assert.True(spec.Gate <= 9);
        }

        [Fact]
        public void AllDomains_Are17StrictRosterRows()
        {
            Assert.Equal(17, TechniqueDomainRule.AllDomains.Count);
            for (int i = 0; i < TechniqueDomainRule.AllDomains.Count; i++)
                Assert.True(TechniqueDomainRule.AllDomains[i].IsDomain);
            Assert.Equal(145, TechniqueDomainRule.AllSpecs.Count);
        }

        [Fact]
        public void IsDomainTechniqueId_Covers145_AndRejectsAoeHexAndOrdinary()
        {
            int n = 0;
            for (int i = 0; i < AbilityDomainRegistry.All.Length; i++)
                if (TechniqueDomainRule.IsDomainTechniqueId(AbilityDomainRegistry.All[i].TechniqueId)) n++;
            Assert.Equal(145, n);
            // 被剔除的 AoE / Hex 不算领域
            Assert.False(TechniqueDomainRule.IsDomainTechniqueId("tq_tianfen"));
            Assert.False(TechniqueDomainRule.IsDomainTechniqueId("tq_jinran_ranshenhuozhu"));
            Assert.False(TechniqueDomainRule.IsDomainTechniqueId("tq_wanyan_guiyu"));
            Assert.False(TechniqueDomainRule.IsDomainTechniqueId("tq_luming_duanli"));
            Assert.False(TechniqueDomainRule.IsDomainTechniqueId("tq_fenjie_fengjie"));
            Assert.False(TechniqueDomainRule.IsDomainTechniqueId("tq_liaoren"));
            Assert.False(TechniqueDomainRule.IsDomainTechniqueId(null));
        }

        // ================= 战斗释放条件 =================

        [Fact]
        public void CanCastDomain_TrueWhenAllCombatConditionsMet()
        {
            Assert.True(TechniqueDomainRule.CanCastDomain(true, true, true, true, false, 2f));
            Assert.True(TechniqueDomainRule.CanCastDomain(true, true, true, true, false, 4.5f));
            Assert.True(TechniqueDomainRule.CanCastDomain(true, true, true, true, false, 7f));
        }

        [Fact]
        public void CanCastDomain_FalseForDead_Cooldown_NoEnemy_OutOfRange_AlreadyActive_LowRealm()
        {
            Assert.False(TechniqueDomainRule.CanCastDomain(false, true, true, true, false, 4f));          // 死亡不放
            Assert.False(TechniqueDomainRule.CanCastDomain(true, false, true, true, false, 4f));         // 无可用领域技
            Assert.False(TechniqueDomainRule.CanCastDomain(true, true, false, true, false, 4f));         // 低阶不放
            Assert.False(TechniqueDomainRule.CanCastDomain(true, true, true, false, false, 4f));         // 冷却中不放
            Assert.False(TechniqueDomainRule.CanCastDomain(true, true, true, true, true, 4f));           // 同域在场不叠开
            Assert.False(TechniqueDomainRule.CanCastDomain(true, true, true, true, false, float.MaxValue)); // 无敌人不放
            Assert.False(TechniqueDomainRule.CanCastDomain(true, true, true, true, false, 1.99f));       // 太贴近不放
            Assert.False(TechniqueDomainRule.CanCastDomain(true, true, true, true, false, 7.01f));       // 超出中距不放
        }

        // ================= 运行时收域 DomainSustain =================

        [Fact]
        public void InitialBudget_IsNotFixed_VariesWithRealmGateQualityEnergy_AndClamped()
        {
            float baseline = DomainSustain.InitialBudgetSeconds(6, 6, 1, 1f);
            float highRealm = DomainSustain.InitialBudgetSeconds(9, 6, 1, 1f);
            float highGate = DomainSustain.InitialBudgetSeconds(6, 9, 1, 1f);
            float highQuality = DomainSustain.InitialBudgetSeconds(6, 6, 11, 1f);
            float lowEnergy = DomainSustain.InitialBudgetSeconds(6, 6, 1, 0f);
            float allHigh = DomainSustain.InitialBudgetSeconds(12, 9, 11, 1f);
            Assert.True(highRealm > baseline);
            Assert.True(highGate > baseline);
            Assert.True(highQuality > baseline);
            Assert.True(lowEnergy < baseline);
            Assert.True(allHigh > highRealm);
            Assert.True(allHigh <= DomainSustain.MaxBudgetSeconds);
            Assert.True(DomainSustain.InitialBudgetSeconds(1, 1, 0, 0f) >= DomainSustain.MinBudgetSeconds);
            // 同阶同技巧下不同品质/能量得到不同持续预算（非固定时长）
            var seen = new HashSet<float>();
            for (int q = 1; q <= 11; q++) seen.Add(DomainSustain.InitialBudgetSeconds(7, 7, q, 0.8f));
            for (int e = 0; e <= 10; e++) seen.Add(DomainSustain.InitialBudgetSeconds(7, 7, 5, e / 10f));
            Assert.True(seen.Count >= 8);
        }

        [Fact]
        public void AdvanceSustain_DrainsByCombatState_AndEnergyEmptyFaster()
        {
            float combat = DomainSustain.AdvanceSustain(10f, 1f, true, false);
            float peace = DomainSustain.AdvanceSustain(10f, 1f, false, false);
            float empty = DomainSustain.AdvanceSustain(10f, 1f, true, true);
            Assert.True(combat < peace);                       // 战斗中维持消耗更快
            Assert.True(empty < combat);                       // 灵力耗尽更快收域
            Assert.Equal(0f, DomainSustain.AdvanceSustain(0.01f, 1f, true, false));   // 夹到 0，不穿负
            Assert.Equal(0f, DomainSustain.AdvanceSustain(5f, 0f, true, false) - 5f); // dt=0 不扣
            Assert.Equal(0f, DomainSustain.AdvanceSustain(2f, 10f, true, true));      // 耗尽归零
        }

        [Fact]
        public void Evaluate_CoversEveryRuntimeClosePath()
        {
            // 存活 + 贴场 + 战斗中 + 有预算 → 不关
            Assert.Equal(DomainCloseReason.None, DomainSustain.Evaluate(true, false, true, true, 0f, 5f, false, false, false, false));
            // 死亡
            Assert.Equal(DomainCloseReason.CasterDead, DomainSustain.Evaluate(false, false, true, true, 0f, 5f, true, true, true, true));
            // 失能（眩晕/冰冻）
            Assert.Equal(DomainCloseReason.CasterIncapacitated, DomainSustain.Evaluate(true, true, true, true, 0f, 5f, false, false, false, false));
            // 离场（远离领域锚点）
            Assert.Equal(DomainCloseReason.LeftField, DomainSustain.Evaluate(true, false, false, true, 0f, 5f, false, false, false, false));
            // 维持耗尽
            Assert.Equal(DomainCloseReason.SustainExhausted, DomainSustain.Evaluate(true, false, true, true, 0f, 0f, false, false, false, false));
            // 脱战宽限内不关，超过宽限才关
            Assert.Equal(DomainCloseReason.None, DomainSustain.Evaluate(true, false, true, false, DomainSustain.OutOfCombatGrace - 0.01f, 5f, false, false, false, false));
            Assert.Equal(DomainCloseReason.OutOfCombat, DomainSustain.Evaluate(true, false, true, false, DomainSustain.OutOfCombatGrace, 5f, false, false, false, false));
            // 被更强者压制 / 被覆盖 / 被驱散 / 战场结束
            Assert.Equal(DomainCloseReason.SuppressedByStronger, DomainSustain.Evaluate(true, false, true, true, 0f, 5f, true, false, false, false));
            Assert.Equal(DomainCloseReason.Overwritten, DomainSustain.Evaluate(true, false, true, true, 0f, 5f, false, true, false, false));
            Assert.Equal(DomainCloseReason.Dispelled, DomainSustain.Evaluate(true, false, true, true, 0f, 5f, false, false, true, false));
            Assert.Equal(DomainCloseReason.BattleEnded, DomainSustain.Evaluate(true, false, true, true, 0f, 5f, false, false, false, true));
            Assert.True(DomainSustain.ShouldClose(DomainCloseReason.SustainExhausted));
            Assert.False(DomainSustain.ShouldClose(DomainCloseReason.None));
        }

        [Fact]
        public void Evaluate_IsSingleShot_PerReason_AndSustainDurationIsNotFixed()
        {
            // 同一组收域条件重复求值结果恒定（调用方按返回值摘除在场登记 → 收域只触发一次，不会反复收）
            for (int i = 0; i < 5; i++)
            {
                Assert.Equal(DomainCloseReason.SustainExhausted, DomainSustain.Evaluate(true, false, true, true, 0f, 0f, false, false, false, false));
                Assert.Equal(DomainCloseReason.CasterDead, DomainSustain.Evaluate(false, false, true, true, 0f, 5f, false, false, false, false));
            }
            // 不同施法者/技巧的维持时长不同（模拟逐拍推进，直到预算耗尽）
            int framesA = SimulateFrames(DomainSustain.InitialBudgetSeconds(6, 6, 1, 1f), true, false);
            int framesB = SimulateFrames(DomainSustain.InitialBudgetSeconds(9, 8, 9, 1f), true, false);
            int framesC = SimulateFrames(DomainSustain.InitialBudgetSeconds(6, 6, 1, 0.2f), true, false);
            int framesD = SimulateFrames(DomainSustain.InitialBudgetSeconds(6, 6, 1, 0.2f), true, true);
            Assert.True(framesA > 0 && framesB > framesA, "高境界高门槛高品应更持久：" + framesA + " vs " + framesB);
            Assert.True(framesC < framesA, "低灵力应更短：" + framesC + " vs " + framesA);
            Assert.True(framesD < framesC, "灵力耗尽应更快收域：" + framesD + " vs " + framesC);
        }

        private static int SimulateFrames(float budget, bool inCombat, bool energyEmpty)
        {
            float left = budget;
            int frames = 0;
            const float dt = 0.1f;
            while (left > 0f && frames < 100000)
            {
                left = DomainSustain.AdvanceSustain(left, dt, inCombat, energyEmpty);
                frames++;
            }
            return frames;
        }

        [Fact]
        public void SupersedeReason_SameCasterOverwrites_OnlyStrongerOverlapsSuppress()
        {
            Assert.Equal(DomainCloseReason.Overwritten, DomainSustain.SupersedeReason(true, true, 6, 9));    // 同施法者重施，低境界也覆盖旧的
            Assert.Equal(DomainCloseReason.Overwritten, DomainSustain.SupersedeReason(true, false, 6, 9));   // 同施法者不重叠也覆盖
            Assert.Equal(DomainCloseReason.SuppressedByStronger, DomainSustain.SupersedeReason(false, true, 8, 7));  // 更强且重叠 → 压制
            Assert.Equal(DomainCloseReason.None, DomainSustain.SupersedeReason(false, true, 7, 7));          // 同阶不压制
            Assert.Equal(DomainCloseReason.None, DomainSustain.SupersedeReason(false, true, 6, 7));          // 弱于旧域不压制
            Assert.Equal(DomainCloseReason.None, DomainSustain.SupersedeReason(false, false, 9, 6));         // 不重叠不压制
        }

        [Fact]
        public void EnergyRatio_IsClampedToUnitRange()
        {
            Assert.Equal(0f, DomainSustain.EnergyRatio(0f, 6));
            Assert.Equal(0.5f, DomainSustain.EnergyRatio(300f, 6), 3);
            Assert.Equal(1f, DomainSustain.EnergyRatio(99999f, 6));
            Assert.Equal(0f, DomainSustain.EnergyRatio(-5f, 6));
        }
    }
}
