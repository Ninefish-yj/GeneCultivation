
using System;
using System.Collections.Generic;
using Code.UI;
using UnityEngine;
using Code.Data;
using Code.Core;
using Code.Dimension;

namespace Code.UI
{
    public partial class DimensionRealmWindow
    {
        private void DrawPanelContent(Rect pPanel)
        {
            if (pPanel.width <= 1f) return;
            DrawGlassPanel(pPanel);

            Rect inner = new Rect(pPanel.x + 14f, pPanel.y + 12f, pPanel.width - 28f, pPanel.height - 24f);
            GUILayout.BeginArea(inner);
            try
            {
                _panelScroll = DSUIScroll.Begin(_panelScroll, GUIStyle.none,
                    GUILayout.ExpandWidth(true), GUILayout.ExpandHeight(true));
                try
                {
                    switch (_page)
                    {
                        case RealmPage.World: DrawWorldPanel(); break;
                        case RealmPage.Detail: DrawDetailPanel(); break;
                        default: DrawActionsPanel(); break;
                    }
                }
                finally
                {
                    DSUIScroll.End();
                }
            }
            catch (Exception e)
            {
                DSUIScroll.CloseAll();
                Code.Core.Safe.Report("DimensionRealmWindow", e);
            }
            finally
            {
                GUILayout.EndArea();
            }
        }

        private void DrawPanelHeading(string pTitle)
        {
            GUI.color = Cosmic.Gold;
            GUILayout.Label(pTitle, _cosPanelTitleStyle, GUILayout.ExpandWidth(true));
            GUI.color = Color.white;
            GoldRuleLayout();
            GUILayout.Space(6f);
        }

        private void GoldRuleLayout()
        {
            Color old = GUI.color;
            GUI.color = Cosmic.GoldFaint;
            GUILayout.Box("", _cosRuleStyle, GUILayout.ExpandWidth(true), GUILayout.Height(1f));
            GUI.color = old;
        }

        private void StatLine(string pText)
        {
            GUILayout.BeginHorizontal();
            GUI.color = Cosmic.Gold;
            GUILayout.Label("▸", _cosGlyphStyle, GUILayout.Width(14f));
            GUI.color = Cosmic.Body;
            GUILayout.Label(pText, _cosBodyStyle, GUILayout.ExpandWidth(true));
            GUI.color = Color.white;
            GUILayout.EndHorizontal();
            GUILayout.Space(2f);
        }

        private static string StageDescKey(UnitDimensionSpace pSpace)
        {
            return DimensionRealmRules.StageLocaleKey(pSpace.StageEnum) + "_desc";
        }

        #region 世界主维度空间概览
        private void DrawWorldPanel()
        {
            DrawPanelHeading(UILocalization.Get("dim_ui_title"));

            float veil = DimensionRealmManager.GetVeilIntegrity();
            StatLine(UILocalization.Get("dim_world_veil") + ": "
                + string.Format(UILocalization.Get("dim_world_veil_fmt"), veil));
            GUI.color = DimensionRealmManager.IsVeilThin() ? Cosmic.Danger : Cosmic.Success;
            GUILayout.Label(UILocalization.Get(DimensionRealmManager.IsVeilThin()
                ? "dim_world_veil_thin" : "dim_world_veil_steady"), _cosSmallStyle, GUILayout.ExpandWidth(true));
            GUI.color = Color.white;

            StatLine(UILocalization.Get("dim_world_space_count") + ": "
                + string.Format(UILocalization.Get("dim_world_space_count_fmt"), DimensionRealmManager.GetSpaceCount())
                + "    " + string.Format(UILocalization.Get("dim_world_unstable_count_fmt"),
                    DimensionRealmManager.GetUnstableSpaceCount()));
            StatLine(string.Format(UILocalization.Get("dim_world_resident_total_fmt"),
                DimensionRealmManager.GetInhabitantCount()));

            GUILayout.Space(6f);
            if (GUILayout.Button(UILocalization.Get("dim_ui_view_selected"), _cosButtonStyle,
                GUILayout.Height(UIScale.FitRow(12, 30f, 12f)), GUILayout.ExpandWidth(true)))
            {
                ViewSelectedActorSpace();
            }

            GUILayout.Space(10f);
            List<UnitDimensionSpace> spaces = DimensionRealmManager.GetAllSpaces();
            if (spaces == null || spaces.Count == 0)
            {
                GUI.color = Cosmic.Muted;
                GUILayout.Label(UILocalization.Get("dim_world_empty"), _cosSmallStyle, GUILayout.ExpandWidth(true));
                GUI.color = Color.white;
                return;
            }

            float rowH = UIScale.FitRow(13, 38f, 12f);
            for (int i = 0; i < spaces.Count; i++)
            {
                UnitDimensionSpace space = spaces[i];
                bool selected = space.OwnerId == _selectedOwnerId;
                string ownerName = DimensionRealmManager.GetOwnerDisplayName(space);
                string stageName = DimensionRealmManager.GetStageName(space);
                string stableText = space.Stable
                    ? UILocalization.Get("dim_world_node_stable")
                    : UILocalization.Get("dim_world_node_unstable");
                int dwellerCount = DimensionRealmManager.GetInhabitants(space).Count;
                string row = string.Format(UILocalization.Get("dim_world_node_row_fmt"),
                    ownerName, stageName, space.Level, stableText, dwellerCount);
                if (space.IsHeirlessRuin)
                    row += "\n" + string.Format(UILocalization.Get("dim_world_heirless_fmt"), space.HeirlessYears);

                GUILayout.BeginHorizontal();
                Rect iconRect = GUILayoutUtility.GetRect(44f, 44f, GUILayout.Width(44f));
                DrawSpaceIcon(iconRect, space);

                if (GUILayout.Button(row, selected ? _cosRowActiveStyle : _cosRowStyle,
                    GUILayout.ExpandWidth(true), GUILayout.Height(rowH)))
                {
                    SelectSpace(space);
                    _page = RealmPage.Detail;
                }
                GUILayout.EndHorizontal();
                GUILayout.Space(3f);
            }

            GUILayout.Space(8f);
            GoldRuleLayout();
            GUILayout.Space(8f);
            GUI.color = Cosmic.Muted;
            GUILayout.Label(UILocalization.Get("dim_world_hint"), _cosSmallStyle, GUILayout.ExpandWidth(true));
            GUI.color = Color.white;
        }
        #endregion

        #region 空间详情
        private void DrawDetailPanel()
        {
            UnitDimensionSpace space = CurrentSpace();
            if (space == null)
            {
                DrawPanelHeading(UILocalization.Get("dim_ui_nav_space"));
                GUI.color = Cosmic.Muted;
                GUILayout.Label(UILocalization.Get("dim_window_need_select"), _cosSmallStyle, GUILayout.ExpandWidth(true));
                GUI.color = Color.white;
                return;
            }

            string ownerName = DimensionRealmManager.GetOwnerDisplayName(space);
            string stageName = DimensionRealmManager.GetStageName(space);
            DrawPanelHeading(string.Format(UILocalization.Get("dim_space_title_fmt"), ownerName, stageName));

            GUILayout.BeginHorizontal();
            Rect headIcon = GUILayoutUtility.GetRect(56f, 56f, GUILayout.Width(56f));
            DrawSpaceIcon(headIcon, space);
    GUILayout.BeginVertical();
            GUI.color = Cosmic.Gold;
            GUILayout.Label(UILocalization.Get("dim_space_owner") + ": " + ownerName, _cosBodyStyle, GUILayout.ExpandWidth(true));
            GUI.color = Cosmic.Body;
            GUILayout.Label(UILocalization.Get("dim_space_stage") + ": " + stageName, _cosSmallStyle, GUILayout.ExpandWidth(true));
            GUI.color = Color.white;
            GUILayout.EndVertical();
            GUILayout.EndHorizontal();

            GUI.color = Cosmic.Muted;
            GUILayout.Label(UILocalization.Get(StageDescKey(space)), _cosSmallStyle, GUILayout.ExpandWidth(true));
            GUI.color = Color.white;

            StatLine(UILocalization.Get("dim_space_level") + ": "
                + string.Format(UILocalization.Get("dim_space_level_fmt"), space.Level));
            StatLine(UILocalization.Get("dim_space_size") + ": "
                + string.Format(UILocalization.Get("dim_space_size_fmt"), space.Size));
            StatLine(UILocalization.Get("dim_space_energy") + ": "
                + string.Format(UILocalization.Get("dim_space_energy_fmt"), space.Energy));
            StatLine(UILocalization.Get("dim_space_multiplier") + ": "
                + string.Format(UILocalization.Get("dim_space_multiplier_fmt"),
                    DimensionRealmManager.GetSpaceTotalMultiplier(space),
                    DimensionRealmManager.GetSpaceEffectiveMultiplier(space)));
            StatLine(UILocalization.Get("dim_space_upkeep") + ": "
                + string.Format(UILocalization.Get("dim_space_upkeep_fmt"), DimensionRealmManager.GetSpaceUpkeep(space)));
            StatLine(UILocalization.Get("dim_space_income") + ": "
                + string.Format(UILocalization.Get("dim_space_income_fmt"), DimensionRealmManager.GetSpaceIncome(space)));

            if (space.IsHeirlessRuin)
            {
                GUI.color = Cosmic.Danger;
                StatLine(string.Format(UILocalization.Get("dim_space_ruin_fmt"), space.HeirlessYears));
            }
            else if (!space.Stable)
            {
                GUI.color = Cosmic.Danger;
                StatLine(string.Format(UILocalization.Get("dim_space_unstable_fmt"), space.UnstableYears));
            }
            else
            {
                GUI.color = Cosmic.Success;
                StatLine(UILocalization.Get("dim_space_stable"));
            }
            GUI.color = Color.white;

            DrawResidentsSection(space);
            DrawBannedSection(space);
            DrawEligibleSection(space);
        }

        private void DrawResidentsSection(UnitDimensionSpace pSpace)
        {
            GUILayout.Space(10f);
            GoldRuleLayout();
            GUILayout.Space(6f);

            List<DimensionInhabitant> inhabitants = DimensionRealmManager.GetInhabitants(pSpace);
            int cap = DimensionRealmManager.GetResidentCap(pSpace);
            GUILayout.Label(UILocalization.Get("dim_space_residents") + "  "
                + string.Format(UILocalization.Get("dim_space_residents_fmt"),
                    DimensionRealmManager.GetResidents(pSpace).Count, cap), _cosPanelTitleStyle, GUILayout.ExpandWidth(true));

    if (inhabitants == null || inhabitants.Count == 0)
            {
                GUI.color = Cosmic.Muted;
                GUILayout.Label(UILocalization.Get("dim_space_no_residents"), _cosSmallStyle, GUILayout.ExpandWidth(true));
                GUI.color = Color.white;
                return;
            }

            float rowH = UIScale.FitRow(13, 38f, 12f);
            bool canBan = DimensionRealmRules.CanInvite(pSpace.StageEnum);
            for (int i = 0; i < inhabitants.Count; i++)
            {
                DimensionInhabitant dw = inhabitants[i];
                string info = string.Format(UILocalization.Get("dim_space_resident_info_fmt"), dw.RealmTier, dw.Energy);
                GUILayout.BeginHorizontal();
                GUI.color = dw.IsOwner ? Cosmic.Gold : Cosmic.Text;
                GUILayout.Label(dw.ActorName + (dw.IsOwner ? "（" + UILocalization.Get("dim_space_resident_owner") + "）" : ""),
                    _cosBodyStyle, GUILayout.ExpandWidth(true));
                GUI.color = Cosmic.Body;
                GUILayout.Label(info, _cosSmallStyle, GUILayout.Width(120f));
                GUI.color = Color.white;

                if (!dw.IsOwner)
                {
                    if (GUILayout.Button(UILocalization.Get("dim_space_remove"), _cosDangerStyle,
                        GUILayout.Width(UIScale.FitTextW(_cosDangerStyle, UILocalization.Get("dim_space_remove"), 72f, 16f)),
                        GUILayout.Height(rowH)))
                    {
                        bool ok = DimensionRealmManager.RemoveResident(pSpace.OwnerId, dw.ActorId);
                        Pulse("rm_" + dw.ActorId);
                        Notify(ok ? UILocalization.Get("dim_space_remove_done") + dw.ActorName
                            : UILocalization.Get("dim_window_action_failed"));
                    }
                    if (canBan)
                    {
                        if (GUILayout.Button(UILocalization.Get("dim_space_ban"), _cosDangerStyle,
                            GUILayout.Width(UIScale.FitTextW(_cosDangerStyle, UILocalization.Get("dim_space_ban"), 72f, 16f)),
                            GUILayout.Height(rowH)))
                        {
                            bool ok = DimensionRealmManager.BanResident(pSpace.OwnerId, dw.ActorId);
                            Pulse("ban_" + dw.ActorId);
                            Notify(ok ? UILocalization.Get("dim_space_remove_done") + dw.ActorName
                                : UILocalization.Get("dim_space_ban_owner"));
                        }
                    }
                }
                GUILayout.EndHorizontal();
                GUILayout.Space(3f);
            }
        }

        private void DrawBannedSection(UnitDimensionSpace pSpace)
        {
            GUILayout.Space(10f);
            GoldRuleLayout();
            GUILayout.Space(6f);
            GUILayout.Label(UILocalization.Get("dim_space_banned"), _cosPanelTitleStyle, GUILayout.ExpandWidth(true));

            List<long> banned = pSpace.Banned;
            if (banned == null || banned.Count == 0)
            {
                GUI.color = Cosmic.Muted;
                GUILayout.Label(UILocalization.Get("dim_space_no_banned"), _cosSmallStyle, GUILayout.ExpandWidth(true));
                GUI.color = Color.white;
                return;
            }

            float rowH = UIScale.FitRow(13, 38f, 12f);
            for (int i = 0; i < banned.Count; i++)
            {
                long id = banned[i];
                Actor actor = ActorLookup.ById(id);
                string name = actor != null && actor.isAlive()
                    ? Code.Realm.TitleSuffixManager.GetBaseName(actor)
                    : id.ToString();
                GUILayout.BeginHorizontal();
                GUI.color = Cosmic.Body;
                GUILayout.Label(name, _cosBodyStyle, GUILayout.ExpandWidth(true));
                GUI.color = Color.white;
                if (GUILayout.Button(UILocalization.Get("dim_space_unban"), _cosButtonStyle,
                    GUILayout.Width(UIScale.FitTextW(_cosButtonStyle, UILocalization.Get("dim_space_unban"), 72f, 16f)),
                    GUILayout.Height(rowH)))
                {
                    DimensionRealmManager.UnbanResident(pSpace.OwnerId, id);
                    Pulse("unban_" + id);
                    Notify(UILocalization.Get("dim_window_action_done"));
                }
                GUILayout.EndHorizontal();
                GUILayout.Space(3f);
            }
        }

        private void DrawEligibleSection(UnitDimensionSpace pSpace)
        {
            GUILayout.Space(10f);
            GoldRuleLayout();
            GUILayout.Space(6f);

            if (!DimensionRealmRules.CanInvite(pSpace.StageEnum))
            {
                GUI.color = Cosmic.Muted;
                GUILayout.Label(UILocalization.Get("dim_space_invite_embryo_hint"), _cosSmallStyle, GUILayout.ExpandWidth(true));
                GUI.color = Color.white;
                return;
            }

            List<Actor> eligible = DimensionRealmManager.GetEligibleResidents(pSpace.OwnerId);
            int current = DimensionRealmManager.GetResidents(pSpace).Count;
            int cap = DimensionRealmManager.GetResidentCap(pSpace);
    GUILayout.Label(string.Format(UILocalization.Get("dim_space_eligible_fmt"), eligible.Count),
                _cosPanelTitleStyle, GUILayout.ExpandWidth(true));

            if (current >= cap)
            {
                GUI.color = Cosmic.Danger;
                GUILayout.Label(string.Format(UILocalization.Get("dim_space_cap_full_fmt"), current, cap),
                    _cosSmallStyle, GUILayout.ExpandWidth(true));
                GUI.color = Color.white;
            }

            if (eligible == null || eligible.Count == 0)
            {
                GUI.color = Cosmic.Muted;
                GUILayout.Label(UILocalization.Get("dim_space_no_eligible"), _cosSmallStyle, GUILayout.ExpandWidth(true));
                GUI.color = Color.white;
                return;
            }

            float rowH = UIScale.FitRow(13, 38f, 12f);
            bool capFull = current >= cap;
            for (int i = 0; i < eligible.Count; i++)
            {
                Actor actor = eligible[i];
                if (actor == null) continue;
                string name = Code.Realm.TitleSuffixManager.GetBaseName(actor);
                string info = string.Format(UILocalization.Get("dim_space_resident_info_fmt"),
                    CultivationData.GetRealmTier(actor), CultivationData.GetEnergy(actor));
                GUILayout.BeginHorizontal();
                GUI.color = Cosmic.Text;
                GUILayout.Label(name, _cosBodyStyle, GUILayout.ExpandWidth(true));
                GUI.color = Cosmic.Body;
                GUILayout.Label(info, _cosSmallStyle, GUILayout.Width(120f));
                GUI.color = Color.white;
                if (capFull)
                {
                    GUILayout.Space(UIScale.FitTextW(_cosButtonStyle, UILocalization.Get("dim_space_invite"), 72f, 16f));
                }
                else if (GUILayout.Button(UILocalization.Get("dim_space_invite"), _cosButtonStyle,
                    GUILayout.Width(UIScale.FitTextW(_cosButtonStyle, UILocalization.Get("dim_space_invite"), 72f, 16f)),
                    GUILayout.Height(rowH)))
                {
                    bool ok = DimensionRealmManager.InviteResident(pSpace.OwnerId, actor.getID());
                    Pulse("inv_" + actor.getID());
                    Notify(ok ? UILocalization.Get("dim_space_invite_done") + name
                        : UILocalization.Get("dim_window_action_failed"));
                }
                GUILayout.EndHorizontal();
                GUILayout.Space(3f);
            }
        }
        #endregion

        #region 空间操作
        private void DrawActionsPanel()
        {
            UnitDimensionSpace space = CurrentSpace();
    if (space == null)
            {
                DrawPanelHeading(UILocalization.Get("dim_ui_nav_actions"));
                GUI.color = Cosmic.Muted;
                GUILayout.Label(UILocalization.Get("dim_window_need_select"), _cosSmallStyle, GUILayout.ExpandWidth(true));
                GUI.color = Color.white;
                return;
            }

            string ownerName = DimensionRealmManager.GetOwnerDisplayName(space);

            int chargeCost = DimensionRealmManager.GetSpaceChargeCost(space);
            DrawActionCard(
                UILocalization.Get("dim_window_charge"),
                string.Format(UILocalization.Get("dim_window_charge_desc"),
                    ownerName, chargeCost, DimensionRealmRules.ChargeYield, space.Energy),
                true, "charge", () =>
                {
                    bool ok = DimensionRealmManager.ChargeSpace(space.OwnerId);
                    if (!ok) Notify(UILocalization.Get("dim_window_action_failed"));
                });

            int upgradeCost = DimensionRealmRules.UpgradeCostFor(space.Level);
            DrawActionCard(
                UILocalization.Get("dim_window_upgrade"),
                string.Format(UILocalization.Get("dim_window_upgrade_desc"),
                    upgradeCost, space.Level + 1, space.Level,
                    DimensionRealmManager.GetSpaceTotalMultiplier(space),
                    DimensionRealmManager.GetSpaceUpkeep(space)),
                true, "upgrade", () =>
                {
                    bool ok = DimensionRealmManager.UpgradeSpace(space.OwnerId);
                    if (!ok) Notify(UILocalization.Get("dim_window_action_failed"));
                });

            DrawActionCard(
                UILocalization.Get("dim_window_bonus_tune"),
                string.Format(UILocalization.Get("dim_window_bonus_tune_desc"),
                    space.BaseBonus, DimensionRealmManager.GetSpaceTotalMultiplier(space),
                    DimensionRealmManager.GetSpaceUpkeep(space)),
                true, "bonus", () => DimensionRealmManager.CycleBaseBonus(space.OwnerId));

            bool canLifeform = DimensionRealmRules.CanCreateLifeform(space.StageEnum);
            DrawActionCard(
                UILocalization.Get("dim_window_create_life"),
                string.Format(UILocalization.Get("dim_window_create_life_desc"), space.Energy),
                canLifeform, "lifeform", () =>
                {
                    bool ok = DimensionRealmManager.CreateLifeform(space.OwnerId);
                    if (!ok) Notify(UILocalization.Get("dim_window_action_failed"));
                },
                canLifeform ? null : UILocalization.Get("dim_window_lifeform_solidified_only"));
        }

        private void DrawActionCard(string pTitle, string pDesc, bool pEnabled, string pPulseKey,
            Action pOnClick, string pDisabledNote = null)
        {
            GUILayout.BeginVertical(_cosCardStyle, GUILayout.ExpandWidth(true));
            GUI.color = Cosmic.Gold;
            GUILayout.Label(pTitle, DSGUIStylePool.Label(15, FontStyle.Bold, true), GUILayout.ExpandWidth(true));
            GUI.color = Cosmic.Body;
            GUILayout.Label(pDesc, _cosSmallStyle, GUILayout.ExpandWidth(true));
            GUI.color = Color.white;

            if (!pEnabled)
            {
                GUI.color = Cosmic.Muted;
                GUILayout.Label(pDisabledNote, _cosSmallStyle, GUILayout.ExpandWidth(true));
                GUI.color = Color.white;
            }
            else
            {
                bool justExecuted = Fresh(pPulseKey);
                string btnText = justExecuted ? UILocalization.Get("dim_window_executed") : UILocalization.Get("dim_window_execute");
                GUILayout.Space(4f);
                if (GUILayout.Button(btnText, justExecuted ? _cosRowActiveStyle : _cosButtonStyle,
                    GUILayout.Height(UIScale.FitRow(justExecuted ? 13 : 12, 30f, 12f)), GUILayout.ExpandWidth(true)))
                {
                    try { pOnClick(); }
                    catch (Exception ex) { Code.Core.Safe.Report("DimensionRealmWindow", ex); }
                    Pulse(pPulseKey);
                    Notify(UILocalization.Get("dim_window_action_done") + "「" + pTitle + "」");
                }
            }
            GUILayout.Space(2f);
            GUILayout.EndVertical();
        }
        #endregion
    }
}
