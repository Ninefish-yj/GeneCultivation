using System;
using System.Collections.Generic;
using Code.Data;
using Code.Realm;
using Code.Sect;
using UnityEngine;

namespace Code.UI
{
    /// <summary>新版超能组织面板（总览/成员/研究/行动/关系/传承），全部使用公共皮肤 DSUITheme / DSGUIStylePool / DSUIRoundArt。</summary>
    public partial class AbilityCodexPanel
    {
        private int _orgSubTab;
        private int _orgConflictMode;
        private string _orgTargetSectId = "";

        private static readonly string[] OrgSubTabKeys =
        {
            "org_tab_overview", "org_tab_members", "org_tab_research",
            "org_tab_actions", "org_tab_relations", "org_tab_succession"
        };

        private void DrawOrgPanel()
        {
            _genericScroll = DSTouchScroll.Handle(DSUIScroll.Begin(_genericScroll,
                new GUILayoutOption[] { GUILayout.Height(ContentHeight) }), GenericScrollArea());
            DrawPageIntro(UILocalization.Get("org_panel_title"), Bi(UILocalization.Get("codex_factions"), "Factions and camps across the map"));
            List<SectData> allSects = SectManager.GetAllSects();
            if (allSects.Count == 0)
            {
                GUILayout.Label(UILocalization.Get("org_no_orgs"),
                    DSGUIStylePool.Label(_currentFontSize, FontStyle.Normal, true), GUILayout.ExpandWidth(true));
                DSUIScroll.End();
                return;
            }
            if (string.IsNullOrEmpty(_selectedSectId) || SectManager.GetSect(_selectedSectId) == null)
                _selectedSectId = allSects[0].Id;

            float width = ListWidth;
            DrawOrgSelector(allSects, width);
            GUILayout.Space(SpacingMedium);
            DrawOrgTabs(width);
            GUILayout.Space(SpacingMedium);
            DrawOrgAccentBar();
            GUILayout.Space(SpacingLarge);

            SectData sect = SectManager.GetSect(_selectedSectId);
            SectOrgState state = SectOrgService.GetState(sect);
            switch (_orgSubTab)
            {
                case 0: DrawOrgOverview(sect, state); break;
                case 1: DrawOrgMembers(sect, state); break;
                case 2: DrawOrgResearch(sect, state); break;
                case 3: DrawOrgActions(sect, state); break;
                case 4: DrawOrgRelations(sect, state); break;
                default: DrawOrgSuccession(sect, state); break;
            }
            DSUIScroll.End();
        }

        private static void DrawOrgAccentBar()
        {
            Rect r = GUILayoutUtility.GetRect(10f, 3f, GUILayout.ExpandWidth(true));
            DSUIRoundArt.DrawRound(r, DSUITheme.AccentGold, 1.5f);
        }

        private void DrawOrgOverview(SectData pSect, SectOrgState pState)
        {
            int level = SectManager.GetSectLevel(pSect);
            GUILayout.BeginVertical(CosmicWidgets.PanelStyle(), GUILayout.ExpandWidth(true));
            DSGUIHelper.ColoredLabel(string.Format(UILocalization.Get("org_overview_level_fmt"), pSect.Name, level, pSect.FoundingYear),
                DSUITheme.TitleText, _currentFontSize, FontStyle.Bold);
            GUILayout.Space(SpacingMedium);
            DrawMetricPair(string.Format(UILocalization.Get("org_power_fmt"), Math.Round(SectManager.GetPower(pSect))),
                string.Format(UILocalization.Get("org_treasury_fmt"), Math.Round(SectOrgService.GetTreasury(pSect))),
                DSUITheme.BodyText, _currentFontSize);
            GUILayout.Space(SpacingSmall);
            float cap = SectPolicyRules.GetResearchCap(level);
            DrawMetricPair(string.Format(UILocalization.Get("org_research_data_fmt"), Math.Round(pState.ResearchData), Math.Round(cap)),
                string.Format(UILocalization.Get("org_reputation_fmt"), Math.Round(pState.Reputation)),
                DSUITheme.BodyText, _currentFontSize);
            GUILayout.Space(SpacingSmall);
            GUILayout.Label(string.Format(UILocalization.Get("org_action_slots_fmt"), SectPolicyRules.GetActionSlots(level,
                (SectRoute)pState.Route, (SectRoute)pState.SecondaryRoute, (SectDevelopmentPolicy)pState.DevelopmentPolicy)),
                DSGUIStylePool.Label(_currentFontSize, FontStyle.Normal, true), GUILayout.ExpandWidth(true));
            GUILayout.EndVertical();

            GUILayout.Space(SpacingMedium);
            DSGUIHelper.ColoredLabel(UILocalization.Get("org_route_label"), CosmicCanvas.Gold, _currentFontSize, FontStyle.Bold);
            GUILayout.Space(SpacingSmall);
            GUILayout.Label(UILocalization.Get(SectRouteRules.GetNameKey((SectRoute)pState.Route)) + " · "
                + UILocalization.Get(SectRouteRules.GetDescKey((SectRoute)pState.Route)),
                DSGUIStylePool.Label(_currentFontSize, FontStyle.Normal, true), GUILayout.ExpandWidth(true));
            GUILayout.Space(SpacingSmall);
            string secondaryText = pState.SecondaryRoute == 0 ? UILocalization.Get("org_route_secondary_none")
                : UILocalization.Get(SectRouteRules.GetNameKey((SectRoute)pState.SecondaryRoute));
            GUILayout.Label(UILocalization.Get("org_route_secondary_label") + "：" + secondaryText + " · "
                + UILocalization.Get("org_route_secondary_hint"),
                DSGUIStylePool.Label(_currentFontSize - 1, FontStyle.Normal, true), GUILayout.ExpandWidth(true));
            if (level >= SectRouteRules.SecondaryRouteUnlockLevel && pState.SecondaryRoute == 0)
            {
                float used = 0f;
                GUILayout.Space(SpacingSmall);
                GUILayout.BeginHorizontal();
                foreach (SectRoute r in SectRouteRules.AllRoutes)
                {
                    if ((int)r == pState.Route) continue;
                    if (FlowButton(ref used, ListWidth, UILocalization.Get("org_btn_set_secondary") + " · " + UILocalization.Get(SectRouteRules.GetNameKey(r)),
                        _currentFontSize - 2, false, 110f))
                    {
                        SectValidation val = SectOrgService.TrySetSecondaryRoute(pSect, r);
                        SetStatus(val.Ok ? string.Format(UILocalization.Get("org_sec_route_ok"), UILocalization.Get(SectRouteRules.GetNameKey(r)))
                            : string.Format(UILocalization.Get("org_validate_failed"), UILocalization.Get("org_error_" + val.ErrorCode)));
                    }
                }
                GUILayout.EndHorizontal();
            }

            DrawSeparator();
            DrawOrgPolicyRow(pSect, pState, 0, (int)pState.AllocationPolicy,
                new[] { "org_policy_alloc_Equal", "org_policy_alloc_Merit", "org_policy_alloc_Elite" });
            DrawOrgPolicyRow(pSect, pState, 1, (int)pState.ManagementPolicy,
                new[] { "org_policy_mgmt_Loose", "org_policy_mgmt_Strict" });
            DrawOrgPolicyRow(pSect, pState, 2, (int)pState.DevelopmentPolicy,
                new[] { "org_policy_dev_ResearchFirst", "org_policy_dev_ActionFirst", "org_policy_dev_ExpansionFirst" });
        }

        private void DrawOrgPolicyRow(SectData pSect, SectOrgState pState, int pAxis, int pCurrent, string[] pKeys)
        {
            if (pAxis > 0) GUILayout.Space(SpacingLarge);
            string axisKey = pAxis == 0 ? "org_policy_alloc_label" : (pAxis == 1 ? "org_policy_mgmt_label" : "org_policy_dev_label");
            GUILayout.Label(UILocalization.Get(axisKey), DSGUIStylePool.Label(_currentFontSize - 1, FontStyle.Normal, true),
                GUILayout.ExpandWidth(true));
            float used = 0f;
            GUILayout.Space(SpacingSmall);
            GUILayout.BeginHorizontal();
            for (int i = 0; i < pKeys.Length; i++)
            {
                bool selected = pCurrent == i;
                Color prev = GUI.color;
                GUI.color = selected ? DSUITheme.AccentGold : DSUITheme.BodyText;
                if (FlowButton(ref used, ListWidth, UILocalization.Get(pKeys[i]), _currentFontSize - 2, selected, 54f))
                {
                    SectAllocationPolicy a = (SectAllocationPolicy)(pAxis == 0 ? i : pState.AllocationPolicy);
                    SectManagementPolicy m = (SectManagementPolicy)(pAxis == 1 ? i : pState.ManagementPolicy);
                    SectDevelopmentPolicy d = (SectDevelopmentPolicy)(pAxis == 2 ? i : pState.DevelopmentPolicy);
                    SectValidation val = SectOrgService.TrySetPolicies(pSect, a, m, d);
                    SetStatus(val.Ok ? UILocalization.Get("org_policy_set_ok")
                        : string.Format(UILocalization.Get("org_policy_set_fail"), UILocalization.Get("org_error_" + val.ErrorCode)));
                }
                GUI.color = prev;
            }
            GUILayout.EndHorizontal();
        }

        private void DrawOrgMembers(SectData pSect, SectOrgState pState)
        {
            GUILayout.Label(UILocalization.Get("org_members_heading"),
                DSGUIStylePool.Label(_currentFontSize, FontStyle.Bold, true), GUILayout.ExpandWidth(true));
            GUILayout.Space(SpacingMedium);
            // 按钮可以在本次绘制中移除成员，继续绘制本帧的成员快照。
            foreach (long mid in new List<long>(pSect.MemberIds))
            {
                Actor m = SectManager.FindActor(mid);
                if (m == null || !m.isAlive()) continue;
                GUILayout.BeginVertical(CosmicWidgets.PanelStyle(), GUILayout.ExpandWidth(true));
                int rank = CultivationData.GetSectRank(m);
                float contrib = CultivationData.GetSectContribution(m);
                float loyalty = CultivationData.GetSectLoyalty(m);
                int squad = CultivationData.GetSectSquad(m);
                Color prev = GUI.color;
                GUI.color = loyalty < 35f ? DSUITheme.DangerRed : (m.getID() == pSect.MasterId ? DSUITheme.AccentGold : DSUITheme.BodyText);
                if (GUILayout.Button(string.Format(UILocalization.Get("org_member_row_fmt"),
                    TitleSuffixManager.GetBaseName(m), SectManager.GetRankName(rank), (int)Math.Round(contrib), (int)Math.Round(loyalty), squad),
                    DSGUIStylePool.Label(_currentFontSize - 1, FontStyle.Normal, true, TextAnchor.MiddleLeft),
                    GUILayout.MinHeight(UIScale.FitRow(_currentFontSize, 22f, 0f)), GUILayout.ExpandWidth(true)))
                {
                    ActionLibrary.openUnitWindow(m);
                }
                GUI.color = prev;
                float used = 0f;
                GUILayout.Space(SpacingSmall);
                GUILayout.BeginHorizontal();
                if (FlowButton(ref used, CodexCardWidth, UILocalization.Get("org_btn_squad_dec"), _currentFontSize - 3, false, 48f))
                    SectOrgService.SetSquad(m, Math.Max(0, squad - 1));
                if (FlowButton(ref used, CodexCardWidth, UILocalization.Get("org_btn_squad_inc"), _currentFontSize - 3, false, 48f))
                    SectOrgService.SetSquad(m, squad + 1);
                if (m.getID() != pSect.MasterId)
                {
                    if (FlowButton(ref used, CodexCardWidth, UILocalization.Get("sect_btn_appoint"), _currentFontSize - 3, false, 56f)) TryAppointMember(m);
                    if (FlowButton(ref used, CodexCardWidth, UILocalization.Get("sect_btn_expel"), _currentFontSize - 3, false, 52f)) ExpelMember(m);
                }
                GUILayout.EndHorizontal();
                GUILayout.EndVertical();
                GUILayout.Space(SpacingSmall);
            }
        }

        private void DrawOrgResearch(SectData pSect, SectOrgState pState)
        {
            GUILayout.Label(UILocalization.Get("org_research_heading"),
                DSGUIStylePool.Label(_currentFontSize, FontStyle.Bold, true), GUILayout.ExpandWidth(true));
            int level = SectManager.GetSectLevel(pSect);
            float treasury = SectOrgService.GetTreasury(pSect);
            foreach (SectRoute route in SectRouteRules.AllRoutes)
            {
                GUILayout.Space(SpacingMedium);
                GUILayout.Label(UILocalization.Get(SectRouteRules.GetNameKey(route)),
                    DSGUIStylePool.LabelColored(_currentFontSize, FontStyle.Bold, TextAnchor.MiddleLeft, DSUITheme.AccentCyan),
                    GUILayout.ExpandWidth(true));
                for (int layer = 1; layer <= SectResearchRules.NodesPerRoute; layer++)
                {
                    GUILayout.Space(SpacingSmall);
                    SectResearchNodeDef def = SectResearchRules.GetDef(route, layer);
                    bool unlocked = SectResearchRules.HasNode(pState.ResearchMask, route, layer);
                    string status = unlocked ? UILocalization.Get("org_research_unlocked") : UILocalization.Get("org_research_locked");
                    GUILayout.Label(UILocalization.Get(def.NameKey) + " · " + status,
                        DSGUIStylePool.Label(_currentFontSize - 1, FontStyle.Normal, true), GUILayout.ExpandWidth(true));
                    GUILayout.Space(SpacingSmall);
                    GUILayout.Label(UILocalization.Get(def.DescKey),
                        DSGUIStylePool.Label(_currentFontSize - 2, FontStyle.Normal, true), GUILayout.ExpandWidth(true));
                    GUILayout.Label(string.Format(UILocalization.Get("org_research_cost_fmt"), def.RequiredOrgLevel,
                        (int)def.CostTreasury, (int)def.CostResearch, UILocalization.Get(SectResearchRules.GetQualificationKey(def.Qualification))),
                        DSGUIStylePool.Label(_currentFontSize - 2, FontStyle.Normal, true), GUILayout.ExpandWidth(true));
                    GUILayout.Space(SpacingSmall);
                    if (!unlocked)
                    {
                        if (PillBtn(UILocalization.Get("org_btn_unlock"), _currentFontSize - 2, true, 54f))
                        {
                            SectUnlockValidation val = SectOrgService.TryUnlockResearch(pSect, route, layer);
                            SetStatus(val.Ok ? string.Format(UILocalization.Get("org_unlock_ok"), UILocalization.Get(def.NameKey))
                                : string.Format(UILocalization.Get("org_validate_failed"), UILocalization.Get("org_error_" + val.ErrorCode)));
                        }
                    }
                }
            }
        }

        private void DrawOrgActions(SectData pSect, SectOrgState pState)
        {
            int level = SectManager.GetSectLevel(pSect);
            GUILayout.Label(string.Format(UILocalization.Get("org_action_slots_fmt"), SectPolicyRules.GetActionSlots(level,
                (SectRoute)pState.Route, (SectRoute)pState.SecondaryRoute, (SectDevelopmentPolicy)pState.DevelopmentPolicy)),
                DSGUIStylePool.Label(_currentFontSize, FontStyle.Bold, true), GUILayout.ExpandWidth(true));
            GUILayout.Space(SpacingSmall);
            string queuedName = pState.QueuedAction == 0 ? UILocalization.Get("org_action_auto")
                : UILocalization.Get(SectActionRules.GetDef((SectActionType)pState.QueuedAction).NameKey);
            GUILayout.Label(string.Format(UILocalization.Get("org_action_queue_fmt"), queuedName),
                DSGUIStylePool.Label(_currentFontSize, FontStyle.Normal, true), GUILayout.ExpandWidth(true));
            GUILayout.Space(SpacingSmall);
            if (PillBtn(UILocalization.Get("org_action_auto"), _currentFontSize - 2, pState.QueuedAction == 0, 96f))
            {
                SectOrgService.TryQueueAction(pSect, SectActionType.None, "", SectConflictMode.Confront);
                SetStatus(UILocalization.Get("org_action_auto_ok"));
            }
            GUILayout.Space(SpacingSmall);
            SectData selectedTarget = SectManager.GetSect(_orgTargetSectId);
            if (selectedTarget == null || selectedTarget.Id == pSect.Id) _orgTargetSectId = "";
            string targetName = _orgTargetSectId.Length == 0 ? "" : selectedTarget.Name;
            GUILayout.Label(string.Format(UILocalization.Get("org_action_target_fmt"), targetName),
                DSGUIStylePool.Label(_currentFontSize - 1, FontStyle.Normal, true), GUILayout.ExpandWidth(true));
            float used = 0f;
            GUILayout.Space(SpacingSmall);
            GUILayout.BeginHorizontal();
            if (FlowButton(ref used, ListWidth, UILocalization.Get("org_action_btn_cycle_target"), _currentFontSize - 3, false, 72f)) CycleOrgTarget(pSect);
            if (FlowButton(ref used, ListWidth, UILocalization.Get("org_action_btn_cycle_mode"), _currentFontSize - 3, false, 72f)) _orgConflictMode = (_orgConflictMode + 1) % 3;
            GUILayout.EndHorizontal();
            GUILayout.Space(SpacingSmall);
            GUILayout.Label(string.Format(UILocalization.Get("org_action_mode_fmt"),
                UILocalization.Get(SectActionRules.GetConflictModeKey((SectConflictMode)_orgConflictMode))),
                DSGUIStylePool.Label(_currentFontSize - 2, FontStyle.Normal, true), GUILayout.ExpandWidth(true));
            GUILayout.Space(SpacingMedium);

            foreach (SectActionDef def in SectActionRules.AllDefs)
            {
                GUILayout.Space(SpacingMedium);
                string tag = def.Emergency ? UILocalization.Get("org_action_emergency_tag") : UILocalization.Get("org_action_routine_tag");
                GUILayout.Label(tag + " · " + UILocalization.Get(def.NameKey),
                    DSGUIStylePool.Label(_currentFontSize - 1, FontStyle.Bold, true), GUILayout.ExpandWidth(true));
                GUILayout.Space(SpacingSmall);
                GUILayout.Label(UILocalization.Get(def.DescKey),
                    DSGUIStylePool.Label(_currentFontSize - 2, FontStyle.Normal, true), GUILayout.ExpandWidth(true));
                GUILayout.Label(string.Format(UILocalization.Get("org_action_info_fmt"), def.MinOrgLevel, def.MinSquadSize, def.MaxSquadSize,
                    def.DurationYears, (int)Math.Round(def.BaseSuccess * 100f)),
                    DSGUIStylePool.Label(_currentFontSize - 2, FontStyle.Normal, true), GUILayout.ExpandWidth(true));
                GUILayout.Space(SpacingSmall);
                if (PillBtn(UILocalization.Get("org_btn_queue_action"), _currentFontSize - 2,
                    pState.QueuedAction == (int)def.Type, 54f))
                {
                    string target = def.Type == SectActionType.HostileConflict ? _orgTargetSectId : "";
                    SectValidation val = SectOrgService.TryQueueAction(pSect, def.Type, target, (SectConflictMode)_orgConflictMode);
                    SetStatus(val.Ok ? string.Format(UILocalization.Get("org_action_queued_ok"), UILocalization.Get(def.NameKey))
                        : string.Format(UILocalization.Get("org_validate_failed"), UILocalization.Get("org_error_" + val.ErrorCode)));
                }
            }

            GUILayout.Space(SpacingLarge);
            GUILayout.Label(UILocalization.Get("org_action_history_heading"),
                DSGUIStylePool.Label(_currentFontSize, FontStyle.Bold, true), GUILayout.ExpandWidth(true));
            if (pState.RecentActions.Count == 0)
            {
                GUILayout.Label(UILocalization.Get("org_action_history_empty"),
                    DSGUIStylePool.Label(_currentFontSize - 1, FontStyle.Normal, true), GUILayout.ExpandWidth(true));
            }
            for (int i = pState.RecentActions.Count - 1; i >= 0; i--)
            {
                GUILayout.Space(SpacingSmall);
                SectActionRecord rec = pState.RecentActions[i];
                string actionName = SectActionRules.IsValidAction((SectActionType)rec.ActionType)
                    ? UILocalization.Get(SectActionRules.GetDef((SectActionType)rec.ActionType).NameKey) : rec.ActionType.ToString();
                string outcomeName = !string.IsNullOrEmpty(rec.ErrorCode) ? UILocalization.Get("org_error_" + rec.ErrorCode) : UILocalization.Get(SectActionRules.GetOutcomeKey((SectActionOutcome)rec.Outcome));
                GUILayout.Label(string.Format(UILocalization.Get("org_action_record_fmt"), rec.Year, actionName, outcomeName,
                    (int)Math.Round(rec.TreasuryDelta), (int)Math.Round(rec.ResearchDelta), (int)Math.Round(rec.ReputationDelta), rec.CasualtyCount),
                    DSGUIStylePool.Label(_currentFontSize - 2, FontStyle.Normal, true), GUILayout.ExpandWidth(true));
            }
        }

        private void CycleOrgTarget(SectData pSelf)
        {
            List<SectData> others = SectManager.GetAllSects();
            others.RemoveAll(x => x == null || x.Id == pSelf.Id);
            if (others.Count == 0) { _orgTargetSectId = ""; return; }
            int idx = others.FindIndex(x => x.Id == _orgTargetSectId);
            _orgTargetSectId = others[(idx + 1) % others.Count].Id;
        }

        private void DrawOrgRelations(SectData pSect, SectOrgState pState)
        {
            GUILayout.Label(UILocalization.Get("org_relations_heading"),
                DSGUIStylePool.Label(_currentFontSize, FontStyle.Bold, true), GUILayout.ExpandWidth(true));
            GUILayout.Space(SpacingMedium);
            int shown = 0;
            foreach (SectData other in SectManager.GetAllSects())
            {
                if (other == null || other.Id == pSect.Id) continue;
                if (shown > 0) DrawSeparator();
                SectRelationEntry rel = SectOrgRelationService.FindRelation(pState, other.Id);
                float value = rel != null ? rel.Value : 0f;
                int years = rel != null ? rel.CooperationYears : 0;
                Color prev = GUI.color;
                GUI.color = value >= 40f ? DSUITheme.SuccessGreen : (value <= -50f ? DSUITheme.DangerRed : DSUITheme.BodyText);
                GUILayout.Label(string.Format(UILocalization.Get("org_relation_row_fmt"), other.Name, (int)Math.Round(value),
                    UILocalization.Get(SectRelationRules.GetStateKey(SectRelationRules.GetState(value))), years),
                    DSGUIStylePool.Label(_currentFontSize - 1, FontStyle.Normal, true), GUILayout.ExpandWidth(true));
                GUI.color = prev;
                shown++;
            }
            if (shown == 0)
                GUILayout.Label(UILocalization.Get("org_relations_empty"),
                    DSGUIStylePool.Label(_currentFontSize - 1, FontStyle.Normal, true), GUILayout.ExpandWidth(true));
        }

        private void DrawOrgSuccession(SectData pSect, SectOrgState pState)
        {
            GUILayout.Label(UILocalization.Get("org_succession_heading"),
                DSGUIStylePool.Label(_currentFontSize, FontStyle.Bold, true), GUILayout.ExpandWidth(true));
            Actor leader = SectManager.FindActor(pSect.MasterId);
            GUILayout.Label(string.Format(UILocalization.Get("org_succession_leader_fmt"), leader != null ? TitleSuffixManager.GetBaseName(leader) : "—"),
                DSGUIStylePool.Label(_currentFontSize, FontStyle.Normal, true), GUILayout.ExpandWidth(true));
            string heritorName = "—";
            foreach (long mid in pSect.MemberIds)
            {
                Actor m = SectManager.FindActor(mid);
                if (m != null && m.isAlive() && CultivationData.GetSectRank(m) == (int)SectRank.Heritor)
                {
                    heritorName = TitleSuffixManager.GetBaseName(m);
                    break;
                }
            }
            GUILayout.Label(string.Format(UILocalization.Get("org_succession_heritor_fmt"), heritorName),
                DSGUIStylePool.Label(_currentFontSize, FontStyle.Normal, true), GUILayout.ExpandWidth(true));
            GUILayout.Label(UILocalization.Get("org_succession_rule"),
                DSGUIStylePool.Label(_currentFontSize - 1, FontStyle.Normal, true), GUILayout.ExpandWidth(true));
            GUILayout.Label(UILocalization.Get("org_succession_split_hint"),
                DSGUIStylePool.Label(_currentFontSize - 1, FontStyle.Normal, true), GUILayout.ExpandWidth(true));
            GUILayout.Space(SpacingSmall);
            GUILayout.Label(UILocalization.Get("org_succession_abdicate_hint"),
                DSGUIStylePool.Label(_currentFontSize - 1, FontStyle.Normal, true), GUILayout.ExpandWidth(true));

            GUILayout.Space(SpacingMedium);
            foreach (long mid in pSect.MemberIds)
            {
                Actor m = SectManager.FindActor(mid);
                if (m == null || !m.isAlive() || m.getID() == pSect.MasterId) continue;
                GUILayout.Space(SpacingSmall);
                GUILayout.Label(string.Format(UILocalization.Get("org_succession_candidate_fmt"), TitleSuffixManager.GetBaseName(m),
                    SectManager.GetRankName(CultivationData.GetSectRank(m)), (int)Math.Round(CultivationData.GetSectContribution(m)),
                    UILocalization.GetTierName(CultivationData.GetRealmTier(m)), (int)Math.Round(CultivationData.GetSectLoyalty(m))),
                    DSGUIStylePool.Label(_currentFontSize - 1, FontStyle.Normal, true), GUILayout.ExpandWidth(true));
                GUILayout.Space(SpacingSmall);
                if (PillBtn(UILocalization.Get("org_btn_designate"), _currentFontSize - 3, false, 86f))
                {
                    if (SectPromotion.TryAppoint(m, SectRank.Heritor, out string reason))
                        SetStatus(string.Format(UILocalization.Get("org_designate_ok"), TitleSuffixManager.GetBaseName(m)));
                    else
                        SetStatus(string.Format(UILocalization.Get("org_designate_fail"), UILocalization.Get("org_error_" + reason)));
                }
            }
            GUILayout.Space(SpacingMedium);
            if (PillBtn(UILocalization.Get("sect_btn_abdicate"), _currentFontSize - 2, false, 86f)) AbdicateSectLeader(pSect);
        }
    }
}
