
using System;
using System.Collections.Generic;
using Code.Core;
using Code.Data;
using Code.Realm;
using Code.Traits;
using Code.UI;
using UnityEngine;

namespace Code.Sect
{
    /// <summary>
    /// 组织晋升 / 任命 / 贡献收支 / 突破兑换 的业务服务。
    /// 分层：本类只负责规则与数据变更，UI 展示与世界事件分别由 UI 层、SectEvents 调用。
    /// </summary>
    public static class SectPromotion
    {
        // 突破贡献兑换口径：每 50 贡献折算一档加成；单场突破最多兑换 5 档（250 贡献）。
        private const float ExchangeCostPerStep = 50f;
        private const float ExchangeBonusPerStep = 0.03f;
        private const int ExchangeMaxSteps = 5;
        // AI 自动兑换阈值：风险/成功率低于该值且贡献充足时才自动花费
        private const float AiAutoRiskThreshold = 0.30f;
        private const float AiAutoSuccessThreshold = 0.35f;
        private const float AiAutoSpend = 100f;

        /// <summary>成员入会年资（年）；旧档缺 join year 时回退为组织成立年差。</summary>
        public static int GetTenure(Actor actor)
        {
            if (actor == null) return 0;
            int year = CurrentYear();
            int join = CultivationData.GetSectJoinYear(actor);
            if (join <= 0) join = CultivationData.GetSectFoundedYear(actor);
            if (join <= 0) return 0;
            return Math.Max(0, year - join);
        }

        /// <summary>检查是否满足某职级口径（贡献 / 境界 / 年资），不扣减任何贡献。</summary>
        public static bool MeetsRequirement(Actor actor, SectRankRequirement req, out string missing)
        {
            missing = null;
            if (actor == null || req == null) return false;
            float contrib = CultivationData.GetSectContribution(actor);
            int tier = CultivationData.GetRealmTier(actor);
            int tenure = GetTenure(actor);

            if (contrib < req.RequiredContribution) { missing = "contrib"; return false; }
            if (tier < req.MinTier) { missing = "tier"; return false; }
            if (tenure < req.MinTenure) { missing = "tenure"; return false; }
            return true;
        }

        /// <summary>年度评定：自动晋升链（见习→正式→资深→队长→指挥官）。</summary>
        public static bool EvaluateAnnual(Actor actor)
        {
            if (!SectManager.Enabled || actor == null || !actor.isAlive()) return false;
            string sid = CultivationData.GetSectId(actor);
            if (string.IsNullOrEmpty(sid)) return false;
            var sect = SectManager.GetSect(sid);
            if (sect == null) return false;

            SectRank rank = (SectRank)CultivationData.GetSectRank(actor);
            var req = SectRankDefinitions.GetAutoRequirement(rank);
            if (req == null) return false;

            if (!MeetsRequirement(actor, req, out _)) return false;
            return ApplyPromotion(actor, sect, req, false);
        }

        /// <summary>
        /// 任命制职位授职（玩家手动 / AI 首领补任共用）。
        /// 校验：同组织、来源职级合法、人数未满、口径达标、贡献可负担。
        /// </summary>
        public static bool TryAppoint(Actor actor, SectRank target, out string failReason)
        {
            failReason = null;
            if (!SectManager.Enabled) { failReason = "disabled"; return false; }
            if (actor == null || !actor.isAlive()) { failReason = "invalid"; return false; }
            var req = SectRankDefinitions.GetAppointedRequirement(target);
            if (req == null) { failReason = "not_appointed"; return false; }

            string sid = CultivationData.GetSectId(actor);
            var sect = SectManager.GetSect(sid);
            if (sect == null) { failReason = "no_sect"; return false; }

            SectRank current = (SectRank)CultivationData.GetSectRank(actor);
            if (!SectRankDefinitions.IsSourceRank(target, current)) { failReason = "source_rank"; return false; }
            if (req.MaxHolders > 0 && SectManager.CountHolders(sect, target) >= req.MaxHolders) { failReason = "holders_full"; return false; }
            if (!MeetsRequirement(actor, req, out string missing)) { failReason = missing; return false; }
            if (CultivationData.GetSectContribution(actor) < req.PromotionCost) { failReason = "poor"; return false; }

            return ApplyPromotion(actor, sect, req, true);
        }

        /// <summary>
        /// AI 首领年度补任：为空缺的任命制职位挑选最合适成员补授。
        /// 每组织每年至多补任一人，避免刷屏；返回是否发生了授职。
        /// </summary>
        public static bool AppointVacancies(SectData sect)
        {
            if (!SectManager.Enabled || sect == null) return false;
            Actor leader = SectManager.FindActor(sect.MasterId);
            if (leader == null) return false;
            // 仅有首领本人在任才推动任命；概率控制低频
            if (UnityEngine.Random.value > 0.5f) return false;

            foreach (SectRank target in SectRankDefinitions.AppointedTargets)
            {
                var req = SectRankDefinitions.GetAppointedRequirement(target);
                if (req.MaxHolders > 0 && SectManager.CountHolders(sect, target) >= req.MaxHolders) continue;

                Actor best = null;
                int bestScore = -1;
                foreach (long mid in sect.MemberIds)
                {
                    Actor m = SectManager.FindActor(mid);
                    if (m == null || !m.isAlive() || m == leader) continue;
                    SectRank mr = (SectRank)CultivationData.GetSectRank(m);
                    if (!SectRankDefinitions.IsSourceRank(target, mr)) continue;
                    if (!MeetsRequirement(m, req, out _)) continue;
                    int score = CultivationData.GetRealmTier(m) * 1000 + (int)CultivationData.GetSectContribution(m);
                    if (score > bestScore) { bestScore = score; best = m; }
                }
                if (best == null) continue;
                if (TryAppoint(best, target, out _)) return true;
            }
            return false;
        }

        /// <summary>首领禅让：在任首领退为荣誉创始人，指定最佳成员继任新首领。</summary>
        public static bool AbdicateLeader(Actor oldLeader)
        {
            if (!SectManager.Enabled || oldLeader == null || !oldLeader.isAlive()) return false;
            string sid = CultivationData.GetSectId(oldLeader);
            var sect = SectManager.GetSect(sid);
            if (sect == null || sect.MasterId != oldLeader.getID()) return false;

            Actor heir = SectManager.PickSuccessor(sect, oldLeader);
            if (heir == null) return false;

            // 组织状态 JSON 随领袖移交，并保留继承顺序（指定继承者→副领袖→高贡献指挥官→竞争）
            SectOrgState state = SectOrgSuccessionService.TransferOnSuccession(sect, oldLeader, heir);
            // 老首领留任创始人荣誉身份（Founder trait 与新首领 Leader trait 并存区分）
            CultivationData.SetSectRank(oldLeader, (int)SectRank.Founder);
            TraitManager.ApplySectTrait(oldLeader, (int)SectRank.Founder, true);

            CultivationData.SetSectRank(heir, (int)SectRank.Leader);
            TraitManager.ApplySectTrait(heir, (int)SectRank.Leader, false);
            sect.MasterId = heir.getID();
            SectOrgSuccessionService.RefreshAll(sect, state);

            DSDebug.Verbose($"[GeneCultivation] {oldLeader.getName()} 禅让创始人荣誉身份，{heir.getName()} 继任组织 [{sect.Name}] 首领");
            DSEventManager.RecordEvent(DSEventType.Faction,
                string.Format(UILocalization.Get("sect_abdicate_title"), sect.Name),
                string.Format(UILocalization.Get("sect_abdicate_desc"),
                    TitleSuffixManager.GetBaseName(oldLeader), TitleSuffixManager.GetBaseName(heir), sect.Name),
                TitleSuffixManager.GetBaseName(heir), heir.getID(), CultivationData.GetRealmTier(heir), heir);
            return true;
        }

        // 晋升/任命落地：扣贡献、写职位、挂特质、记事件。
        private static bool ApplyPromotion(Actor actor, SectData sect, SectRankRequirement req, bool appointed)
        {
            float contrib = CultivationData.GetSectContribution(actor);
            if (contrib < req.PromotionCost) return false;
            CultivationData.SetSectContribution(actor, contrib - req.PromotionCost);

            SectRank oldRank = (SectRank)CultivationData.GetSectRank(actor);
            CultivationData.SetSectRank(actor, (int)req.Target);
            TraitManager.ApplySectTrait(actor, (int)req.Target, false);
            SectOrgService.RefreshMemberTraits(actor, sect, SectOrgService.GetState(sect));

            DSDebug.Verbose($"[GeneCultivation] {actor.getName()} 组织职位 {SectManager.GetRankName((int)oldRank)} → {SectManager.GetRankName((int)req.Target)}（消耗贡献 {req.PromotionCost:F0}）");
            DSEventManager.RecordEvent(DSEventType.Faction,
                string.Format(UILocalization.Get("sect_promote_title"), sect.Name, SectManager.GetRankName((int)req.Target)),
                string.Format(UILocalization.Get("sect_promote_desc"),
                    TitleSuffixManager.GetBaseName(actor), SectManager.GetRankName((int)req.Target), sect.Name),
                TitleSuffixManager.GetBaseName(actor), actor.getID(), CultivationData.GetRealmTier(actor), actor);
            return true;
        }

        /// <summary>突破成功后归入组织库藏的份额（个人 +100 贡献不变，另按 20% 入库）。</summary>
        public static void OnBreakthroughSuccess(Actor actor)
        {
            if (!SectManager.Enabled || actor == null) return;
            string sid = CultivationData.GetSectId(actor);
            var sect = SectManager.GetSect(sid);
            if (sect == null) return;
            Actor leader = SectManager.FindActor(sect.MasterId);
            if (leader != null)
            {
                CultivationData.AddSectTreasury(leader, 20f);
                sect.Treasury = CultivationData.GetSectTreasury(leader);
            }
        }

        /// <summary>年度组织库藏回流：每名成员年度贡献的 20% 归入组织库。</summary>
        public static void FlowAnnualTreasury(Actor actor, float annualContribution)
        {
            if (!SectManager.Enabled || actor == null || annualContribution <= 0f) return;
            string sid = CultivationData.GetSectId(actor);
            var sect = SectManager.GetSect(sid);
            if (sect == null) return;
            Actor leader = SectManager.FindActor(sect.MasterId);
            if (leader != null)
            {
                CultivationData.AddSectTreasury(leader, annualContribution * 0.20f);
                sect.Treasury = CultivationData.GetSectTreasury(leader);
            }
        }

        /// <summary>
        /// 普通突破：消耗个人贡献兑换风险减免。
        /// 每 50 贡献减 3% 风险，上限 250 贡献 / 15%；不兑换则数值原样返回。
        /// AI 自动：风险 ≥ 30% 且贡献 ≥ 100 时花费 100 换 6% 减免。
        /// </summary>
        public static float ApplyRiskSupport(Actor actor, float riskChance, out float spent)
        {
            spent = 0f;
            if (!SectManager.Enabled || actor == null) return riskChance;
            float contrib = CultivationData.GetSectContribution(actor);
            int steps = 0;

            if (riskChance >= AiAutoRiskThreshold && contrib >= AiAutoSpend)
            {
                steps = Math.Min(ExchangeMaxSteps, Mathf.FloorToInt(AiAutoSpend / ExchangeCostPerStep));
            }
            if (steps <= 0) return riskChance;

            spent = steps * ExchangeCostPerStep;
            CultivationData.SetSectContribution(actor, contrib - spent);
            float reduced = riskChance - steps * ExchangeBonusPerStep;
            return Mathf.Max(0.03f, reduced);
        }

        /// <summary>
        /// 深度觉醒突破：消耗个人贡献兑换成功率加成。
        /// 每 50 贡献 +3% 成功率，上限 250 贡献 / 15%；AI 自动阈值 35% 成功率、100 贡献。
        /// </summary>
        public static float ApplySuccessSupport(Actor actor, float successRate, out float spent)
        {
            spent = 0f;
            if (!SectManager.Enabled || actor == null) return successRate;
            float contrib = CultivationData.GetSectContribution(actor);
            int steps = 0;

            if (successRate < AiAutoSuccessThreshold && contrib >= AiAutoSpend)
            {
                steps = Math.Min(ExchangeMaxSteps, Mathf.FloorToInt(AiAutoSpend / ExchangeCostPerStep));
            }
            if (steps <= 0) return successRate;

            spent = steps * ExchangeCostPerStep;
            CultivationData.SetSectContribution(actor, contrib - spent);
            float boosted = successRate + steps * ExchangeBonusPerStep;
            return Mathf.Min(0.90f, boosted);
        }

        /// <summary>组织等级给全员的突破风险减免（无组织返回 0）。</summary>
        public static float GetLevelBreakthroughReduction(Actor actor)
        {
            if (!SectManager.Enabled || actor == null) return 0f;
            var sect = SectManager.GetSect(CultivationData.GetSectId(actor));
            if (sect == null) return 0f;
            int level = SectManager.GetSectLevel(sect);
            Actor leader = SectManager.FindActor(sect.MasterId);
            if (leader == null) return SectLevel.GetBreakthroughBonus(level);
            SectOrgState state = SectOrgService.GetState(sect);
            return SectOrgBonusRules.GetBreakthroughBonus(state, level, CultivationData.GetSectRank(actor));
        }

        /// <summary>下一职级缺口描述（供单位面板展示贡献用途与差距）；已居高位返回 null。</summary>
        public sealed class RankGap
        {
            public SectRank Next;
            public string RankName;
            public float NeedContrib;
            public float HaveContrib;
            public int NeedTier;
            public int HaveTier;
            public int NeedTenure;
            public int HaveTenure;
            public float Cost;
            public bool Ready;
        }

        public static RankGap GetNextRankGap(Actor actor)
        {
            if (!SectManager.Enabled || actor == null) return null;
            SectRank rank = (SectRank)CultivationData.GetSectRank(actor);
            var req = SectRankDefinitions.GetAutoRequirement(rank);
            if (req == null) return null;

            var gap = new RankGap
            {
                Next = req.Target,
                RankName = SectManager.GetRankName((int)req.Target),
                NeedContrib = req.RequiredContribution,
                HaveContrib = CultivationData.GetSectContribution(actor),
                NeedTier = req.MinTier,
                HaveTier = CultivationData.GetRealmTier(actor),
                NeedTenure = req.MinTenure,
                HaveTenure = GetTenure(actor),
                Cost = req.PromotionCost,
            };
            gap.Ready = gap.HaveContrib >= gap.NeedContrib && gap.HaveTier >= gap.NeedTier && gap.HaveTenure >= gap.NeedTenure;
            return gap;
        }

        private static int CurrentYear()
        {
            if (World.world == null) return 0;
            return (int)(World.world.getCurWorldTime() / 365.0);
        }
    }
}
