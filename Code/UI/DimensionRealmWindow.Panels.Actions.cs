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
            public string Desc;
            public string Note;
            public string Key;
            public bool Enabled;
            public Color Accent;
            public Func<bool> Action;
        }

        private List<ActionCardSpec> BuildActionCards(UnitDimensionSpace space)
        {
            var cards = new List<ActionCardSpec>();
            if (space == null) return cards;
            string owner = DimensionRealmManager.GetOwnerDisplayName(space);
            int chargeCost = DimensionRealmManager.GetSpaceChargeCost(space);
            int upgradeCost = DimensionRealmRules.UpgradeCostFor(space.Level);
            bool canLife = DimensionRealmRules.CanCreateLifeform(space.StageEnum);
            string lifeNote = canLife ? null : UILocalization.Get("dim_window_lifeform_solidified_only");

            cards.Add(new ActionCardSpec
            {
                Title = UILocalization.Get("dim_window_charge"),
                Desc = string.Format(UILocalization.Get("dim_window_charge_desc"), owner, chargeCost, DimensionRealmRules.ChargeYield, space.Energy),
                Key = "charge", Enabled = true, Accent = DSUITheme.AccentCyan,
                Action = () => DimensionRealmManager.ChargeSpace(space.OwnerId)
            });
            cards.Add(new ActionCardSpec
            {
                Title = UILocalization.Get("dim_window_upgrade"),
                Desc = string.Format(UILocalization.Get("dim_window_upgrade_desc"), upgradeCost, space.Level + 1, space.Level,
                    DimensionRealmManager.GetSpaceTotalMultiplier(space), DimensionRealmManager.GetSpaceUpkeep(space)),
                Key = "upgrade", Enabled = true, Accent = DSUITheme.AccentGold,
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
                Note = lifeNote, Key = "lifeform", Enabled = canLife, Accent = DSUITheme.SuccessGreen,
                Action = () => DimensionRealmManager.CreateLifeform(space.OwnerId)
            });

            // 5) 进入 / 返回真实区域（维度之门/空间锚点）：优先当前选中单位；未选中则用空间之主。
            Actor target = GetSelectedActor();
            if (target == null || (target.getID() != space.OwnerId
                && (space.Residents == null || !space.Residents.Contains(target.getID()))))
                target = DimensionRealmManager.GetOwnerActor(space);
            bool inside = target != null && DimensionRealmManager.IsActorInsideSpaceRegion(target.getID());
            bool canTravel = target != null && target.isAlive() && (inside || (!space.IsHeirlessRuin
                && space.Region?.Carved == true && !DimensionRealmManager.IsBanned(space.OwnerId, target.getID())
                && DimensionRealmRules.StageForTier(CultivationData.GetRealmTier(target)) != DimensionSpaceStage.None));
            string targetName = target != null ? Code.Realm.TitleSuffixManager.GetBaseName(target) : owner;
            long targetId = target != null ? target.getID() : -1;
            cards.Add(new ActionCardSpec
            {
                Title = UILocalization.Get(inside ? "dim_window_exit_space" : "dim_window_enter_space"),
                Desc = string.Format(UILocalization.Get(inside ? "dim_window_exit_space_desc" : "dim_window_enter_space_desc"), targetName),
                Note = canTravel ? null : UILocalization.Get("dim_window_travel_blocked"),
                Key = inside ? "exit" : "enter", Enabled = canTravel, Accent = DSUITheme.AccentCyan,
                Action = () => inside
                    ? DimensionRealmManager.ExitSpace(targetId)
                    : DimensionRealmManager.EnterSpace(space.OwnerId, targetId)
            });

            // 6) 晋升：资格 + 主动准备 + 主动仪式 + 风险（旧档阶段不降级）。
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
                    Actor ownerActor = DimensionRealmManager.GetOwnerActor(space);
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
            return cards;
        }

        private void DrawActionsContent(float pWidth, float pViewH, float pOy)
        {
            UnitDimensionSpace space = CurrentSpace();
            if (space == null) return;
            float u = _layout.Unit;
            float gap = 11f * u;
            List<ActionCardSpec> cards = BuildActionCards(space);
            int count = cards.Count;
            float[] cardH = new float[count];
            float natural = 0f;
            for (int i = 0; i < count; i++)
            {
                ActionCardSpec c = cards[i];
                cardH[i] = MeasureActionCardHeight(pWidth, c.Desc, c.Enabled, c.Note);
                natural += cardH[i] + (i > 0 ? gap : 0f);
            }
            float footerH = 50f * u;
            bool pinnedFooter = natural + gap + footerH <= pViewH;

            float y = 0f;
            for (int i = 0; i < count; i++)
            {
                ActionCardSpec c = cards[i];
                Rect cardContent = new Rect(0f, y, pWidth, cardH[i]);
                Rect card = Shift(cardContent, pOy);
                bool hover = cardContent.Contains(_panelLocalMouse);
                DrawGlassCard(card, 14f * u, i == 1 || hover);
                Color accent = c.Accent;
                Vector2 bc = new Vector2(34f * u, y + 34f * u + pOy);
                DSUIRoundArt.DrawDisc(new Rect(bc.x - 18f * u, bc.y - 18f * u, 36f * u, 36f * u), DSUITheme.InputBg);
                DrawRingExact(bc, 18f * u, Alpha(accent, 0.68f));
                DrawText(new Rect(card.x + 16f * u, card.y + 16f * u, 36f * u, 36f * u), (i + 1).ToString("00"), IPx(12.5f, 10f),
                    accent, TextAnchor.MiddleCenter, FontStyle.Bold, false, true);
                DrawText(Shift(new Rect(62f * u, y + 12f * u, pWidth - 80f * u, 26f * u), pOy), c.Title, IPx(18.5f, 13.5f),
                    DSUITheme.AccentGold, TextAnchor.MiddleLeft, FontStyle.Bold);
                float descY = y + 46f * u;
                if (!c.Enabled && !string.IsNullOrEmpty(c.Note))
                {
                    int npx = IPx(10.5f, 9.5f);
                    float nw = pWidth - 62f * u - 16f * u;
                    float nh = TextH(c.Note, npx, nw);
                    DrawText(Shift(new Rect(62f * u, y + 41f * u, nw, nh + 2f * u), pOy), c.Note, npx, DSUITheme.SecondaryText,
                        TextAnchor.UpperLeft, FontStyle.Normal, true);
                    descY = y + 41f * u + nh + 5f * u;
                }
                float descW = Mathf.Max(60f, pWidth - 78f * u - 96f * u);
                DrawParagraph(62f * u, descY + pOy, descW, c.Desc, IPx(12.3f, 10.5f),
                    c.Enabled ? DSUITheme.BodyText : DSUITheme.SecondaryText, 17.5f * u, 0);

                float bw = 78f * u, bh = 26f * u;
                Rect bbContent = new Rect(pWidth - 18f * u - bw, y + cardH[i] - 10f * u - bh, bw, bh);
                bool just = Fresh(c.Key);
                string btnText = just ? UILocalization.Get("dim_window_executed") : UILocalization.Get("dim_window_execute");
                if (c.Enabled)
                {
                    if (DrawSmallButton(bbContent, pOy, btnText, DSUITheme.AccentGold,
                        DSUITheme.CardBgActive, Alpha(DSUITheme.AccentGold, 0.72f), IPx(12f, 10f)))
                    {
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
                    Rect bb = Shift(bbContent, pOy);
                    DSUIRoundArt.DrawRound(bb, Alpha(DSUITheme.SecondaryText, 0.34f), 13f * u, 12);
                    DSUIRoundArt.DrawRound(new Rect(bb.x + 1f, bb.y + 1f, bb.width - 2f, bb.height - 2f), DSUITheme.InputBg, 12f * u, 12);
                    DrawText(bb, btnText, IPx(12f, 10f), DSUITheme.SecondaryText, TextAnchor.MiddleCenter, FontStyle.Bold);
                }
                y += cardH[i] + gap;
            }

            float footerY = pinnedFooter ? pViewH - footerH : natural + gap;
            Rect ft = Shift(new Rect(0f, footerY, pWidth, footerH), pOy);
            DSUIRoundArt.DrawRound(ft, Alpha(DSUITheme.BorderLight, 0.55f), 12f * u, 12);
            DSUIRoundArt.DrawRound(new Rect(ft.x + 1f, ft.y + 1f, ft.width - 2f, ft.height - 2f), DSUITheme.InputBg, 11f * u, 12);
            DrawText(new Rect(12f * u, footerY + 9f * u, pWidth - 24f * u, 18f * u), UILocalization.Get("dim_ui_nav_actions"),
                IPx(11.5f, 10f), DSUITheme.BorderLight, TextAnchor.MiddleLeft, FontStyle.Bold);
            DrawText(new Rect(12f * u, footerY + 27f * u, pWidth - 24f * u, 18f * u), UILocalization.Get("dim_window_executed"),
                IPx(11f, 9.5f), DSUITheme.SecondaryText, TextAnchor.MiddleLeft);
        }
        #endregion
    }
}
