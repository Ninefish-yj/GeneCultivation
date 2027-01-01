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
#region 空间操作
        private sealed class ActionCardSpec
        {
            public string Title;
            public string ButtonText;
            public string Desc;
            public string Note;
            public string Key;
            public bool Enabled;
            public Color Accent;
            public Func<bool> Action;
            public Action Navigate;
            public float Height, TitleHeight, DescriptionHeight, NoteHeight;
            public float ButtonWidth, ButtonHeight;
        }

        private List<ActionCardSpec> BuildActionCards(UnitDimensionSpace space)
        {
            var cards = new List<ActionCardSpec>();
            if (space == null) return cards;
            Rect? frame = DimensionRealmManager.SceneFrame(space);
            cards.Add(new ActionCardSpec
            {
                Title = UILocalization.Get("dim_focus_space"),
                Desc = UILocalization.Get("dim_focus_space_desc"),
                Note = UILocalization.Get("dim_minimap_unavailable"),
                Key = "focus_space", Enabled = frame.HasValue && DimensionSceneCamera.CanFocusSpace,
                Accent = DSUITheme.AccentCyan, Navigate = () => DimensionSceneCamera.Focus(frame.Value)
            });
            cards.Add(new ActionCardSpec
            {
                Title = UILocalization.Get("dim_focus_home"),
                Desc = UILocalization.Get("dim_focus_home_desc"),
                Key = "focus_home", Enabled = DimensionSceneCamera.CanFocusHome,
                Accent = DSUITheme.AccentCyan, Navigate = DimensionSceneCamera.FocusHome
            });
            int dispatchIndex = cards.Count;
            string owner = DimensionRealmManager.GetOwnerDisplayName(space);
            int chargeCost = DimensionRealmManager.GetSpaceChargeCost(space);
            int upgradeCost = DimensionRealmRules.UpgradeCostFor(space.Level);
            Actor ownerActor = DimensionRealmManager.GetOwnerActor(space);
            float ownerEnergy = ownerActor != null ? CultivationData.GetEnergy(ownerActor) : 0f;
            bool canLife = DimensionRealmRules.CanCreateLifeform(space.StageEnum);
            string lifeNote = canLife ? null : UILocalization.Get("dim_window_lifeform_solidified_only");
            float lifeCost = DimensionRealmRules.LifeformCostFor(space.Level);

            cards.Add(new ActionCardSpec
            {
                Title = UILocalization.Get("dim_window_management"),
                ButtonText = UILocalization.Get(space.ManualManagement ? "dim_window_mode_manual" : "dim_window_mode_auto"),
                Desc = UILocalization.Format(space.ManualManagement ? "dim_window_mode_manual_desc" : "dim_window_mode_auto_desc",
                    space.LastAutoChargeCount),
                Key = "management", Enabled = true, Accent = space.ManualManagement ? DSUITheme.AccentGold : DSUITheme.AccentCyan,
                Action = () => DimensionRealmManager.ToggleSpaceAutonomy(space.OwnerId)
            });
            cards.Add(new ActionCardSpec
            {
                Title = UILocalization.Get("dim_window_charge"),
                Desc = string.Format(UILocalization.Get("dim_window_charge_desc"), owner, chargeCost, DimensionRealmRules.ChargeYield, space.Energy),
                Note = ownerActor == null ? UILocalization.Get("dim_window_owner_required") :
                    ownerEnergy < chargeCost ? string.Format(UILocalization.Get("dim_window_charge_need_energy"), chargeCost, ownerEnergy) : null,
                Key = "charge", Enabled = ownerActor != null && ownerEnergy >= chargeCost, Accent = DSUITheme.AccentCyan,
                Action = () => DimensionRealmManager.ChargeSpace(space.OwnerId)
            });
            cards.Add(new ActionCardSpec
            {
                Title = UILocalization.Get("dim_window_upgrade"),
                Desc = string.Format(UILocalization.Get("dim_window_upgrade_desc"), upgradeCost, space.Level + 1, space.Level,
                    DimensionRealmManager.GetSpaceTotalMultiplier(space), DimensionRealmManager.GetSpaceUpkeep(space)),
                Note = ownerActor == null ? UILocalization.Get("dim_window_owner_required") :
                    space.Energy < upgradeCost ? string.Format(UILocalization.Get("dim_window_upgrade_need_energy"), upgradeCost, space.Energy) : null,
                Key = "upgrade", Enabled = ownerActor != null && space.Energy >= upgradeCost, Accent = DSUITheme.AccentGold,
                Action = () => DimensionRealmManager.UpgradeSpace(space.OwnerId)
            });
            cards.Add(new ActionCardSpec
            {
                Title = UILocalization.Get("dim_window_bonus_tune"),
                Desc = string.Format(UILocalization.Get("dim_window_bonus_tune_desc"), space.BaseBonus,
                    DimensionRealmManager.GetSpaceTotalMultiplier(space), DimensionRealmManager.GetSpaceUpkeep(space)),
                Key = "bonus", Enabled = true, Accent = DSUITheme.AccentPurple,
                Action = () => DimensionRealmManager.CycleBaseBonus(space.OwnerId)
            });
            cards.Add(new ActionCardSpec
            {
                Title = UILocalization.Get("dim_window_create_life"),
                Desc = string.Format(UILocalization.Get("dim_window_create_life_desc"), space.Energy),
                Note = !canLife ? lifeNote : ownerActor == null ? UILocalization.Get("dim_window_owner_required") :
                    space.Energy < lifeCost ? string.Format(UILocalization.Get("dim_window_life_need_energy"), lifeCost, space.Energy) : null,
                Key = "lifeform", Enabled = canLife && ownerActor != null && space.Energy >= lifeCost, Accent = DSUITheme.SuccessGreen,
                Action = () => DimensionRealmManager.CreateLifeform(space.OwnerId)
            });

            // 派遣与召回共用一张卡片，优先处理已选成员。
            Actor target = GetSelectedActor();
            if (target == null || (target.getID() != space.OwnerId
                && (space.Residents == null || !space.Residents.Contains(target.getID()))))
                target = DimensionRealmManager.GetOwnerActor(space);
            long targetId = target != null ? target.getID() : -1;
            bool isAway = targetId > 0 && DimensionRealmManager.IsAwayIn(space, targetId);
            bool canTravel = !DimensionRealmManager.IsTravelPending &&
                (isAway || DimensionRealmManager.CanEnter(space, target));
            string targetName = target != null ? Code.Realm.TitleSuffixManager.GetBaseName(target) : owner;
            cards.Insert(dispatchIndex, new ActionCardSpec
            {
                Title = UILocalization.Get(isAway ? "dim_window_exit_space" : "dim_window_enter_space"),
                Desc = string.Format(UILocalization.Get(isAway ? "dim_window_exit_space_desc" : "dim_window_enter_space_desc"), targetName),
                Note = canTravel ? null : UILocalization.Get("dim_window_travel_blocked"),
                Key = "dispatch", Enabled = canTravel, Accent = DSUITheme.AccentCyan,
                Action = () => DimensionRealmManager.EnterSpace(space.OwnerId, targetId)
            });

            // 手动操作与年度管理共用晋升状态，手动准备的仪式由玩家决定何时举行。
            DimensionPromotionPhase phase = DimensionRealmManager.GetPromotionPhase(space);
            DimensionSpaceStage next = DimensionPromotionRules.NextStage(space.StageEnum);
            bool maxStage = next == DimensionSpaceStage.None;
            bool prepared = space.PromotionPhase == (int)DimensionPromotionPhase.Preparing;
            float chance = DimensionPromotionRules.SuccessChance(space) * 100f;
            if (prepared)
            {
                string nextName = DimensionRealmManager.GetStageName(next);
                bool canRitual = phase == DimensionPromotionPhase.RitualReady;
                cards.Add(new ActionCardSpec
                {
                    Title = UILocalization.Get("dim_window_promotion_ritual"),
                    Desc = string.Format(UILocalization.Get("dim_window_promotion_ritual_desc"),
                        nextName, Mathf.RoundToInt(chance), space.PromotionLockedEnergy),
                    Note = canRitual ? null : UILocalization.Get("dim_window_promotion_blocked"),
                    Key = "promotion", Enabled = canRitual, Accent = DSUITheme.AccentGold,
                    Action = () => DimensionRealmManager.PerformPromotionRitual(space.OwnerId)
                });
            }
            else
            {
                int cost = DimensionRealmManager.GetPromotionPrepareCost(space);
                string nextName = maxStage ? "" : DimensionRealmManager.GetStageName(next);
                string desc = maxStage
                    ? UILocalization.Get("dim_window_promotion_max")
                    : string.Format(UILocalization.Get("dim_window_promotion_prepare_desc"),
                        nextName, cost, Mathf.RoundToInt(chance), space.Energy);
                bool canPrepare = phase == DimensionPromotionPhase.Eligible;
                string note = null;
                if (maxStage) note = UILocalization.Get("dim_window_promotion_max");
                else if (!canPrepare)
                {
                    int tier = ownerActor != null ? CultivationData.GetRealmTier(ownerActor) : 0;
                    if (!DimensionPromotionRules.IsTierQualified(tier, next))
                        note = UILocalization.Get("dim_window_promotion_need_tier");
                    else note = UILocalization.Get("dim_window_promotion_blocked");
                }
                cards.Add(new ActionCardSpec
                {
                    Title = UILocalization.Get("dim_window_promotion_prepare"),
                    Desc = desc, Note = note, Key = "promotion", Enabled = canPrepare, Accent = DSUITheme.AccentGold,
                    Action = () => DimensionRealmManager.PreparePromotion(space.OwnerId)
                });
            }
            AppendLawCards(cards, space);
            return cards;
        }

        // 按钮与标题并排，正文和条件各占整行。测量结果只在本次绘制内使用。
        private float MeasureActionsContent(float width, List<ActionCardSpec> cards)
        {
            float u = _layout.Unit, total = 0f, textW = width - 28f * u;
            int buttonPx = IPx(14f, 11f);
            float buttonW = Mathf.Max(84f * u, SmallButtonWidth(UILocalization.Get("dim_window_execute"), buttonPx, u),
                SmallButtonWidth(UILocalization.Get("dim_window_executed"), buttonPx, u));
            foreach (ActionCardSpec c in cards)
            {
                float preferred = c.ButtonText == null ? buttonW : Mathf.Max(84f * u, SmallButtonWidth(c.ButtonText, buttonPx, u));
                c.ButtonWidth = Mathf.Min(textW * 0.40f, preferred);
                c.ButtonHeight = Mathf.Max(30f, 34f * u);
                c.TitleHeight = Mathf.Max(c.ButtonHeight, TextH(c.Title, IPx(17f, 13f),
                    textW - c.ButtonWidth - 12f * u, FontStyle.Bold));
                c.DescriptionHeight = string.IsNullOrEmpty(c.Desc) ? 0f : TextH(c.Desc, IPx(14f, 11f), textW);
                if (!c.Enabled && !string.IsNullOrEmpty(c.Note) && c.Note != c.Desc)
                    c.NoteHeight = TextH(c.Note, IPx(13f, 10f), textW);
                c.Height = 34f * u + c.TitleHeight + c.DescriptionHeight
                    + (c.NoteHeight > 0f ? 6f * u + c.NoteHeight : 0f);
                total += c.Height + 10f * u;
            }
            return Mathf.Max(0f, total - 10f * u);
        }

        private void DrawActionsContent(float pWidth, List<ActionCardSpec> cards)
        {
            float u = _layout.Unit, y = 0f, pad = 14f * u, textW = pWidth - 2f * pad;
            foreach (ActionCardSpec c in cards)
            {
                var card = new Rect(0f, y, pWidth, c.Height);
                var bb = new Rect(pWidth - pad - c.ButtonWidth, y + 12f * u + (c.TitleHeight - c.ButtonHeight) / 2f,
                    c.ButtonWidth, c.ButtonHeight);
                bool just = Fresh(c.Key);
                DrawGlassCard(card, 8f * u, just || (c.Enabled && card.Contains(_panelLocalMouse)));
                CosmicCanvas.DrawVLine(new Rect(1f, y + pad, 2f, c.Height - 2f * pad),
                    c.Enabled ? c.Accent : DSUITheme.BorderDark);
                DrawText(new Rect(pad, y + 12f * u, textW - c.ButtonWidth - 12f * u, c.TitleHeight),
                    c.Title, IPx(17f, 13f), c.Enabled ? DSUITheme.TitleText : DSUITheme.SecondaryText,
                    TextAnchor.MiddleLeft, FontStyle.Bold, true);
                float descY = y + 20f * u + c.TitleHeight;
                DrawText(new Rect(pad, descY, textW, c.DescriptionHeight), c.Desc, IPx(14f, 11f),
                    c.Enabled ? DSUITheme.BodyText : DSUITheme.SecondaryText, TextAnchor.UpperLeft, FontStyle.Normal, true);
                if (c.NoteHeight > 0f)
                    DrawText(new Rect(pad, descY + c.DescriptionHeight + 6f * u, textW, c.NoteHeight),
                        c.Note, IPx(13f, 10f), DSUITheme.WarningOrange, TextAnchor.UpperLeft, FontStyle.Normal, true);
                string btnText = c.ButtonText ?? UILocalization.Get(just ? "dim_window_executed" : "dim_window_execute");
                if (c.Enabled)
                {
                    if (DrawSmallButton(bb, btnText, DSUITheme.AccentGold,
                        DSUITheme.CardBgActive, Alpha(DSUITheme.AccentGold, 0.72f), IPx(14f, 11f)))
                    {
                        if (c.Navigate != null)
                        {
                            c.Navigate();
                            Hide();
                            Event.current.Use();
                            return;
                        }
                        bool success = c.Action != null && c.Action();
                        DimensionRealmActionFeedback feedback = DimensionRealmActionFeedback.Apply(success);
                        if (!success) Notify(UILocalization.Get("dim_window_action_failed"));
                        if (feedback.Pulse) Pulse(c.Key);
                        if (feedback.NotifyDone) Notify(UILocalization.Get("dim_window_action_done") + "「" + c.Title + "」");
                        Event.current.Use();
                    }
                }
                else
                {
                    DSUIRoundArt.DrawFrame(bb, DSUITheme.InputBg, DSUITheme.BorderDark, 7f * u);
                    DrawText(bb, btnText, IPx(14f, 11f), DSUITheme.DimText, TextAnchor.MiddleCenter, FontStyle.Bold);
                }
                y += c.Height + 10f * u;
            }
        }
        #endregion
    }
}
