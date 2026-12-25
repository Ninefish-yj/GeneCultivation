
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
                _leftScrollPosition = DSUIScroll.Begin(_leftScrollPosition, GUIStyle.none,
                    GUILayout.ExpandWidth(true), GUILayout.ExpandHeight(true));
                try
                {
                    switch (_navIndex)
                    {
                        case 0: DrawOverviewPanel(); break;
                        case 1: DrawMembersPanel(); break;
                        default: DrawFunctionsPanel(); break;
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

        #region 概览页
        private void DrawOverviewPanel()
        {
            DrawPanelHeading(UILocalization.Get("dimension_overview"));

            StatLine(string.Format(UILocalization.Get("dim_window_level"), DimensionRealmManager.GetRealmLevel()));
            StatLine(string.Format(UILocalization.Get("dim_window_energy"), DimensionRealmManager.GetRealmEnergy()));
            StatLine(string.Format(UILocalization.Get("dim_window_size"), DimensionRealmManager.GetRealmSize()));
            StatLine(string.Format(UILocalization.Get("dim_window_multiplier"),
                DimensionRealmManager.GetTotalCultivationMultiplier(),
                DimensionRealmManager.GetEffectiveCultivationMultiplier()));
            StatLine(string.Format(UILocalization.Get("dim_window_upkeep"), DimensionRealmManager.GetAnnualUpkeep()));
            if (DimensionRealmManager.GetRealmEnergyStable())
                StatLine(UILocalization.Get("dim_window_stable"));
            else
                StatLine(string.Format(UILocalization.Get("dim_window_unstable_fmt"), DimensionRealmManager.GetUnstableYears()));
            StatLine(UILocalization.Get("dim_window_biome"));

            string owner = DimensionRealmManager.GetOwnerName();
            if (string.IsNullOrEmpty(owner)) owner = UILocalization.Get("dim_window_owner_none");
            StatLine(string.Format(UILocalization.Get("dim_window_owner"), owner));

            GUILayout.Space(8f);
            GoldRuleLayout();
            GUILayout.Space(8f);
            GUI.color = Cosmic.Muted;
            GUILayout.Label(UILocalization.Get("dim_window_hint"), _cosSmallStyle, GUILayout.ExpandWidth(true));
            GUI.color = Color.white;
        }
        #endregion

        #region 成员页
        private void DrawMembersPanel()
        {
            // 行高：设计下限 34 / 38 屏幕像素，字号放大到装不下时自动顶开（1.0 档视觉不变）。
            float rowH = UIScale.FitRow(13, 34f, 12f);
            float rowH2 = UIScale.FitRow(13, 38f, 12f);
            DrawPanelHeading(UILocalization.Get("dim_window_in_space_label"));

            List<DimensionInhabitant> inhabitants = DimensionRealmManager.GetAllInhabitants();
            if (inhabitants != null && inhabitants.Count > 0)
            {
                foreach (var inhabitant in inhabitants)
                {
                    bool selected = inhabitant.ActorId == _selectedInhabitantId;
                    string row = inhabitant.ActorName + "  ·  "
                        + string.Format(UILocalization.Get("dim_window_inhabitant_info"), inhabitant.RealmTier, inhabitant.Energy);
                    if (row.Length > 16) row = row.Substring(0, 16) + "…";

                    GUILayout.BeginHorizontal();
                    if (GUILayout.Button(row, selected ? _cosRowActiveStyle : _cosRowStyle,
                        GUILayout.ExpandWidth(true), GUILayout.Height(rowH)))
                    {
                        _selectedInhabitantId = inhabitant.ActorId;
                        _selectedActor = SystemManagerExtensions.FindActorById(inhabitant.ActorId);
                    }

                    string rmKey = "rm_" + inhabitant.ActorId;
                    string rmText = Mark(rmKey, UILocalization.Get("dim_window_remove_inhabitant"));
                    if (GUILayout.Button(rmText,
                        _cosDangerStyle, GUILayout.Width(UIScale.FitTextW(_cosDangerStyle, rmText, 78f, 16f)), GUILayout.Height(rowH)))
                    {
                        Actor target = SystemManagerExtensions.FindActorById(inhabitant.ActorId);
                        if (target != null && DimensionRealmManager.UnregisterInhabitant(target))
                        {
                            if (_selectedInhabitantId == inhabitant.ActorId)
                            {
                                _selectedInhabitantId = -1;
                                _selectedActor = null;
                            }
                            _lastActionStamp++;
                            _lastActionTime = Time.time;
                            _lastActionText = UILocalization.Get("dim_window_remove_inhabitant");
                            Pulse(rmKey);
                            Notify(UILocalization.Get("dim_window_remove_done") + inhabitant.ActorName);
                        }
                    }
                    GUILayout.EndHorizontal();
                    GUILayout.Space(3f);
                }
            }
            else
            {
                GUI.color = Cosmic.Muted;
                GUILayout.Label(UILocalization.Get("dim_window_no_units"), _cosSmallStyle, GUILayout.ExpandWidth(true));
                GUI.color = Color.white;
            }

            GUILayout.Space(10f);
            List<Actor> eligible = DimensionRealmManager.GetEligibleActors();
            DrawPanelHeading(string.Format(UILocalization.Get("dim_window_eligible"),
                eligible != null ? eligible.Count : 0));
            if (eligible != null)
            {
                foreach (var actor in eligible)
                {
                    bool selected = _selectedActor != null && _selectedActor.getID() == actor.getID();
                    string row = Code.Realm.TitleSuffixManager.GetBaseName(actor) + "  ·  "
                        + string.Format(UILocalization.Get("dim_window_eligible_info"), CultivationData.GetRealmTier(actor));
                    if (row.Length > 16) row = row.Substring(0, 16) + "…";

                    GUILayout.BeginHorizontal();
                    if (GUILayout.Button(row, selected ? _cosRowActiveStyle : _cosRowStyle,
                        GUILayout.ExpandWidth(true), GUILayout.Height(rowH2)))
                    {
                        _selectedActor = actor;
                        _selectedInhabitantId = -1;
                    }

                    string enKey = "en_" + actor.getID();
                    string enText = Mark(enKey, UILocalization.Get("dim_window_enter_row"));
                    if (GUILayout.Button(enText,
                        _cosButtonStyle, GUILayout.Width(UIScale.FitTextW(_cosButtonStyle, enText, 64f, 16f)), GUILayout.Height(rowH2)))
                    {
                        _selectedActor = actor;
                        _selectedInhabitantId = -1;
                        Code.Core.Safe.Run("DimensionRealmWindow", () => { DimensionRealmManager.ToggleDimension(actor); });
                        _lastActionStamp++;
                        _lastActionTime = Time.time;
                        _lastActionText = Code.Realm.TitleSuffixManager.GetBaseName(actor);
                        Pulse(enKey);
                        Notify(UILocalization.Get("dim_window_enter_done") + "「"
                            + Code.Realm.TitleSuffixManager.GetBaseName(actor) + "」");
                    }
                    GUILayout.EndHorizontal();
                    GUILayout.Space(3f);
                }
            }
        }
        #endregion

        #region 功能页
        private void DrawFunctionsPanel()
        {
            DrawPanelHeading(UILocalization.Get("dimension_functions"));

            DrawFunctionCardFlow(UILocalization.Get("dimension_cultivation_room"),
                UILocalization.Get("dim_window_cultivation_buff"),
                _selectedActor != null && DimensionRealmManager.IsInDimension(_selectedActor), null);

            DrawFunctionCardFlow(UILocalization.Get("dim_window_turbulence_field"),
                UILocalization.Get("dim_window_turbulence_desc"),
                _selectedActor != null && DimensionRealmManager.IsInDimension(_selectedActor), null);

            DrawFunctionCardFlow(UILocalization.Get("dim_window_divine_scan"),
                UILocalization.Get("dim_window_divine_scan_desc"), true, null);

            DrawFunctionCardFlow(UILocalization.Get("dim_window_upgrade"),
                string.Format(UILocalization.Get("dim_window_upgrade_desc"),
                    DimensionRealmManager.GetRealmLevel(),
                    DimensionRealmManager.GetTotalCultivationMultiplier(),
                    DimensionRealmManager.GetAnnualUpkeep()), false,
                () => { if (_selectedActor != null) DimensionRealmManager.UpgradeRealm(_selectedActor); }, false, true);

            DrawFunctionCardFlow(UILocalization.Get("dim_window_charge"),
                string.Format(UILocalization.Get("dim_window_charge_desc"),
                    DimensionRealmManager.GetChargeCost(),
                    DimensionRealmRules.ChargeYield,
                    _selectedActor != null ? CultivationData.GetEnergy(_selectedActor) : 0f), false,
                () => { if (_selectedActor != null) DimensionRealmManager.ChargeEnergy(_selectedActor); }, false, true);

            int tier = _selectedActor != null ? CultivationData.GetRealmTier(_selectedActor) : 0;
            if (tier >= 13)
            {
                DrawFunctionCardFlow(UILocalization.Get("dim_window_create_life"),
                    string.Format(UILocalization.Get("dim_window_create_life_desc"), DimensionRealmManager.GetRealmEnergy()), false,
                    () => { if (_selectedActor != null) DimensionRealmManager.CreateEnergyLifeform(_selectedActor); }, false, true);
            }

            if (_selectedActor != null && !DimensionRealmManager.IsOwner(_selectedActor))
            {
                DrawFunctionCardFlow(UILocalization.Get("dim_window_ban_inhabitant"),
                    UILocalization.Get("dim_window_ban_inhabitant_desc"), false,
                    () => { if (_selectedActor != null) DimensionRealmManager.BanSelectedInhabitant(_selectedActor.getID()); }, false, true);
            }

            if (_selectedActor != null && DimensionRealmManager.IsBanned(_selectedActor.getID()))
            {
                DrawFunctionCardFlow(UILocalization.Get("dim_window_unban_inhabitant"),
                    UILocalization.Get("dim_window_unban_inhabitant_desc"), false,
                    () => { if (_selectedActor != null) DimensionRealmManager.UnbanInhabitant(_selectedActor.getID()); }, false, true);
            }

            DrawFunctionCardFlow(UILocalization.Get("dim_window_bonus_tune"),
                string.Format(UILocalization.Get("dim_window_bonus_tune_desc"),
                    DimensionRealmManager.GetCultivationBonus(),
                    DimensionRealmManager.GetTotalCultivationMultiplier(),
                    DimensionRealmManager.GetAnnualUpkeep()), false,
                () => { DimensionRealmManager.CycleCultivationBonus(); });
        }

        private void DrawFunctionCardFlow(string pTitle, string pDesc, bool pIsActive, Action pOnClick,
            bool pPassive = false, bool pNeedSelection = false)
        {
            GUILayout.BeginVertical(_cosCardStyle, GUILayout.ExpandWidth(true));
            GUI.color = Cosmic.Gold;
            GUILayout.Label(pTitle, DSGUIStylePool.Label(15, FontStyle.Bold, true), GUILayout.ExpandWidth(true));
            GUI.color = Cosmic.Body;
            GUILayout.Label(pDesc, _cosSmallStyle, GUILayout.ExpandWidth(true));
            GUI.color = Color.white;

            if (pIsActive)
            {
                GUI.color = Cosmic.Success;
                GUILayout.Label(UILocalization.Get("dim_window_activated"), _cosSmallStyle, GUILayout.ExpandWidth(true));
                GUI.color = Color.white;
            }

            if (pPassive)
            {
                GUI.color = pIsActive ? Cosmic.Success : Cosmic.Muted;
                GUILayout.Label(pIsActive ? UILocalization.Get("dim_window_passive_on") : UILocalization.Get("dim_window_passive_off"),
                    _cosSmallStyle, GUILayout.ExpandWidth(true));
                GUI.color = Color.white;
            }
            else if (pOnClick != null)
            {
                bool justExecuted = _lastActionStamp > 0 && _lastActionTime > 0f
                    && string.Equals(_lastActionText, pTitle) && (Time.time - _lastActionTime) < 1.6f;
                string btnText = justExecuted ? UILocalization.Get("dim_window_executed") : UILocalization.Get("dim_window_execute");
                GUILayout.Space(4f);
                if (GUILayout.Button(btnText, justExecuted ? _cosRowActiveStyle : _cosButtonStyle,
                    GUILayout.Height(UIScale.FitRow(justExecuted ? 13 : 12, 30f, 12f)), GUILayout.ExpandWidth(true)))
                {
                    if (pNeedSelection && _selectedActor == null)
                    {
                        Notify(UILocalization.Get("dim_window_need_select"));
                    }
                    else
                    {
                        try { pOnClick(); }
                        catch (Exception ex) { Code.Core.Safe.Report("DimensionRealmWindow", ex); }
                        _lastActionStamp++;
                        _lastActionTime = Time.time;
                        _lastActionText = pTitle;
                        Notify(UILocalization.Get("dim_window_action_done") + "「" + pTitle + "」");
                    }
                }
            }
            GUILayout.Space(2f);
            GUILayout.EndVertical();
        }
        #endregion
    }
}
