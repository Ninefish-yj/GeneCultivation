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
        #region 空间详情
        private void DrawDetailContent(float pWidth, float pViewH, float pOy)
        {
            UnitDimensionSpace space = CurrentSpace();
            if (space == null) return;
            float u = _layout.Unit;
            float gap = 11f * u;
            float y = 0f;
            string ownerName = DimensionRealmManager.GetOwnerDisplayName(space);
            string stageName = DimensionRealmManager.GetStageName(space);
            Color stage = StageColor(space.StageEnum);

            // ── 卡片 A：空间档案
            float cardAH = MeasureCardAHeight(pWidth, space);
            Rect ca = new Rect(0f, y, pWidth, cardAH);
            DrawGlassCard(Shift(ca, pOy), 14f * u, true);
            Vector2 ic = new Vector2(48f * u, y + 44f * u);
            float ir = 28f * u;
            DrawUnifiedIcon(new Rect(ic.x - ir, ic.y - ir, ir * 2f, ir * 2f), space, 2.0f);
            DrawText(new Rect(90f * u, y + 14f * u, pWidth - 100f * u, 28f * u),
                string.Format(UILocalization.Get("dim_space_title_fmt"), ownerName, stageName),
                IPx(21f, 15f), DSUITheme.AccentGold, TextAnchor.MiddleLeft, FontStyle.Bold);
            string stageLabel = UILocalization.Get("dim_space_stage") + "  " + stageName;
            float chipW = ChipWidth(stageLabel, IPx(11.5f, 10f), true);
            DrawChip(new Rect(90f * u, y + 42f * u, chipW, 21f * u + 6f * u), stageLabel, IPx(11.5f, 10f),
                DSUITheme.AccentGold, DSUITheme.InputBg, Alpha(DSUITheme.AccentGold, 0.58f), stage);
            DrawText(new Rect(10f * u, y + 86f * u, pWidth - 20f * u, 18f * u), UILocalization.Get("dim_space_owner"),
                IPx(11.5f, 10f), DSUITheme.BorderLight, TextAnchor.MiddleLeft, FontStyle.Bold);
            DrawText(new Rect(10f * u, y + 106f * u, pWidth - 20f * u, 22f * u), ownerName, IPx(13.5f, 11f), DSUITheme.BodyText,
                TextAnchor.MiddleLeft);
            DrawParagraph(10f * u, y + 138f * u + pOy, pWidth - 20f * u,
                UILocalization.Get(StageDescKey(space)), IPx(12.6f, 10.5f), DSUITheme.SecondaryText, 18.5f * u, 3);
            y += ca.height + gap;

            // ── 卡片 B：指标
            bool single = DetailSingleColumn(pWidth);
            float metricsH = MeasureMetricsHeight(pWidth);
            Rect cb = new Rect(0f, y, pWidth, metricsH);
            DrawGlassCard(Shift(cb, pOy), 14f * u, false);
            int mpx = IPx(11.6f, 10f);
            int vpx = IPx(15.5f, 11.5f);
            string[] labels =
            {
                UILocalization.Get("dim_space_level"), UILocalization.Get("dim_space_size"),
                UILocalization.Get("dim_space_energy"), UILocalization.Get("dim_space_multiplier"),
                UILocalization.Get("dim_space_upkeep"), UILocalization.Get("dim_space_income")
            };
            string[] values =
            {
                string.Format(UILocalization.Get("dim_space_level_fmt"), space.Level),
                string.Format(UILocalization.Get("dim_space_size_fmt"), space.Size),
                string.Format(UILocalization.Get("dim_space_energy_fmt"), space.Energy),
                string.Format(UILocalization.Get("dim_space_multiplier_fmt"),
                    DimensionRealmManager.GetSpaceTotalMultiplier(space), DimensionRealmManager.GetSpaceEffectiveMultiplier(space)),
                string.Format(UILocalization.Get("dim_space_upkeep_fmt"), DimensionRealmManager.GetSpaceUpkeep(space)),
                string.Format(UILocalization.Get("dim_space_income_fmt"), DimensionRealmManager.GetSpaceIncome(space))
            };
            Color[] cols = { DSUITheme.AccentGold, DSUITheme.TitleText, DSUITheme.AccentCyan, DSUITheme.AccentGold, DSUITheme.DangerRed, DSUITheme.SuccessGreen };
            if (single)
            {
                float rowH = 52f * u;
                for (int i = 0; i < 6; i++)
                {
                    float my = y + 10f * u + i * rowH;
                    if (i > 0) DrawTint(new Rect(8f * u, my - 1f + pOy, pWidth - 16f * u, 1f), Texture2D.whiteTexture, Alpha(DSUITheme.BorderDark, 0.30f));
                    DrawText(Shift(new Rect(14f * u, my + 2f * u, pWidth - 28f * u, 18f * u), pOy), labels[i], mpx, DSUITheme.SecondaryText, TextAnchor.MiddleLeft);
                    DrawText(Shift(new Rect(14f * u, my + 22f * u, pWidth - 28f * u, 24f * u), pOy), values[i], IPx(13f, 10.5f), cols[i],
                        TextAnchor.MiddleRight, FontStyle.Bold);
                }
            }
            else
            {
                float cellH = 56f * u;
                float cw = pWidth / 2f;
                for (int i = 0; i < 6; i++)
                {
                    int r = i / 2, c = i % 2;
                    float mx = c * cw;
                    float my = y + 12f * u + r * cellH;
                    if (c == 1) DrawTint(new Rect(mx - 4f * u, my + 8f * u + pOy, 1f, cellH - 18f * u), Texture2D.whiteTexture, Alpha(DSUITheme.BorderDark, 0.32f));
                    if (r > 0) DrawTint(new Rect(mx + 8f * u, my - 1f * u + pOy, cw - 20f * u, 1f), Texture2D.whiteTexture, Alpha(DSUITheme.BorderDark, 0.26f));
                    DrawText(Shift(new Rect(mx + 12f * u, my + 10f * u, cw - 24f * u, 18f * u), pOy), labels[i], mpx, DSUITheme.SecondaryText, TextAnchor.MiddleLeft);
                    DrawText(Shift(new Rect(mx + 8f * u, my + 26f * u, cw - 18f * u, 24f * u), pOy), values[i], vpx, cols[i],
                        TextAnchor.MiddleRight, FontStyle.Bold);
                }
            }
            y += cb.height + gap;

            // ── 卡片 C：状态横幅
            Rect sb = new Rect(0f, y, pWidth, 46f * u);
            bool ruin = space.IsHeirlessRuin;
            bool unstable = !ruin && !space.Stable;
            Color stColor = ruin || unstable ? DSUITheme.DangerRed : DSUITheme.SuccessGreen;
            string stText = ruin ? string.Format(UILocalization.Get("dim_space_ruin_fmt"), space.HeirlessYears)
                : (unstable ? string.Format(UILocalization.Get("dim_space_unstable_fmt"), space.UnstableYears)
                    : UILocalization.Get("dim_space_stable"));
            Rect sbR = Shift(sb, pOy);
            DSUIRoundArt.DrawRound(sbR, Alpha(stColor, 0.52f), 12f * u, 12);
            DSUIRoundArt.DrawRound(new Rect(sbR.x + 1f, sbR.y + 1f, sbR.width - 2f, sbR.height - 2f),
                ruin || unstable ? DSUITheme.InputBg : DSUITheme.InputBg, 11f * u, 12);
            DrawDiscExact(new Vector2(20f * u, sb.y + sb.height * 0.5f + pOy), 5f * u, stColor);
            DrawText(Shift(new Rect(34f * u, y, pWidth - 44f * u, sb.height), pOy), stText, IPx(13.5f, 11f), stColor,
                TextAnchor.MiddleLeft, FontStyle.Bold);
            y += sb.height + gap;

            // ── 卡片 D：居民
            DrawResidentsCard(pWidth, pOy, ref y, space);
            y += gap;
            // ── 卡片 E：封禁名单
            DrawBannedCard(pWidth, pOy, ref y, space);
            y += gap;
            // ── 卡片 F：可邀请
            DrawEligibleCard(pWidth, pOy, ref y, space);
        }

        private void DrawResidentsCard(float pWidth, float pOy, ref float pY, UnitDimensionSpace pSpace)
        {
            float u = _layout.Unit;
            float cardH = MeasureResidentsHeight(pWidth, pSpace);
            Rect card = new Rect(0f, pY, pWidth, cardH);
            DrawGlassCard(Shift(card, pOy), 14f * u, false);
            List<DimensionInhabitant> inhabitants = DimensionRealmManager.GetInhabitants(pSpace);
            DrawCardTitle(10f * u, pY + 8f * u, pWidth - 20f * u, UILocalization.Get("dim_space_residents"));
            DrawText(new Rect(pWidth * 0.45f, pY + 10f * u, pWidth * 0.5f - 10f * u, 22f * u),
                string.Format(UILocalization.Get("dim_space_residents_fmt"),
                    DimensionRealmManager.GetResidents(pSpace).Count, DimensionRealmManager.GetResidentCap(pSpace)),
                IPx(12f, 10f), DSUITheme.AccentGold, TextAnchor.MiddleRight, FontStyle.Bold);
            if (inhabitants == null || inhabitants.Count == 0)
            {
                DrawText(new Rect(12f * u, pY + 42f * u, pWidth - 24f * u, 24f * u), UILocalization.Get("dim_space_no_residents"),
                    IPx(12.5f, 10.5f), DSUITheme.SecondaryText, TextAnchor.MiddleLeft);
                pY += cardH;
                return;
            }

            float rowH = ResidentRowH(pWidth);
            bool compact = rowH > 52f * u;
            bool canBan = DimensionRealmRules.CanInvite(pSpace.StageEnum);
            int btnPx = IPx(10.8f, 9.5f);
            string rmText = UILocalization.Get("dim_space_remove");
            string banText = UILocalization.Get("dim_space_ban");
            float btnW = Mathf.Max(SmallButtonWidth(rmText, btnPx, u), SmallButtonWidth(banText, btnPx, u));
            float btnH = 22f * u;
            float ry = pY + 40f * u;
            for (int i = 0; i < inhabitants.Count; i++)
            {
                DimensionInhabitant dw = inhabitants[i];
                Rect rowContent = new Rect(10f * u, ry, pWidth - 20f * u, rowH - 6f * u);
                Rect row = Shift(rowContent, pOy);
                DSUIRoundArt.DrawRound(row, Alpha(DSUITheme.BorderDark, 0.26f), 10f * u, 12);
                DSUIRoundArt.DrawRound(new Rect(row.x + 1f, row.y + 1f, row.width - 2f, row.height - 2f), DSUITheme.InputBg, 9f * u, 12);
                Vector2 av = new Vector2(rowContent.x + 20f * u, rowContent.center.y);
                DrawDiscExact(new Vector2(av.x + pOy * 0f, av.y + pOy), 11f * u, DSUITheme.InputBg);
                DrawRingExact(new Vector2(av.x, av.y + pOy), 11f * u, Alpha(DSUITheme.BorderLight, 0.58f));
                string name = dw.ActorName ?? "";
                if (dw.IsOwner) name += "（" + UILocalization.Get("dim_space_resident_owner") + "）";
                string info = string.Format(UILocalization.Get("dim_space_resident_info_fmt"), dw.RealmTier, dw.Energy);

                float rightButtonsW = 0f;
                if (!dw.IsOwner)
                {
                    rightButtonsW = btnW + 6f * u + (canBan ? btnW + 6f * u : 0f);
                }
                float textW = rowContent.width - 50f * u - rightButtonsW - 10f * u;
                if (compact)
                {
                    DrawText(new Rect(rowContent.x + 40f * u, rowContent.y + 3f * u, textW, 18f * u), name,
                        IPx(13.5f, 11f), dw.IsOwner ? DSUITheme.AccentGold : DSUITheme.TitleText, TextAnchor.MiddleLeft, FontStyle.Bold);
                    DrawText(new Rect(rowContent.x + 40f * u, rowContent.y + 24f * u, rowContent.width - 52f * u, 16f * u),
                        info, IPx(10.8f, 9.5f), DSUITheme.SecondaryText, TextAnchor.MiddleLeft);
                }
                else
                {
                    DrawText(new Rect(rowContent.x + 40f * u, rowContent.y, 130f * u, rowContent.height), name,
                        IPx(14f, 11.5f), dw.IsOwner ? DSUITheme.AccentGold : DSUITheme.TitleText, TextAnchor.MiddleLeft, FontStyle.Bold);
                    float infoX = rowContent.x + 174f * u;
                    float infoMaxW = Mathf.Max(30f * u, rowContent.xMax - rightButtonsW - 8f * u - infoX);
                    DrawText(new Rect(infoX, rowContent.y, infoMaxW, rowContent.height), info, IPx(10.8f, 9.5f), DSUITheme.SecondaryText,
                        TextAnchor.MiddleLeft);
                }

                if (!dw.IsOwner)
                {
                    float bx = rowContent.xMax - 8f * u - rightButtonsW;
                    float by = compact ? rowContent.y + 5f * u : rowContent.center.y - btnH * 0.5f;
                    if (DrawSmallButton(new Rect(bx, by, btnW, btnH), pOy, rmText, DSUITheme.BodyText,
                        DSUITheme.InputBg, Alpha(DSUITheme.SecondaryText, 0.55f), btnPx))
                    {
                        bool ok = DimensionRealmManager.RemoveResident(pSpace.OwnerId, dw.ActorId);
                        Pulse("rm_" + dw.ActorId);
                        Notify(ok ? UILocalization.Get("dim_space_remove_done") + dw.ActorName : UILocalization.Get("dim_window_action_failed"));
                        Event.current.Use();
                    }
                    if (canBan)
                    {
                        bx += btnW + 6f * u;
                        if (DrawSmallButton(new Rect(bx, by, btnW, btnH), pOy, banText, DSUITheme.DangerRed,
                            DSUITheme.InputBg, Alpha(DSUITheme.DangerRed, 0.55f), btnPx))
                        {
                            bool ok = DimensionRealmManager.BanResident(pSpace.OwnerId, dw.ActorId);
                            Pulse("ban_" + dw.ActorId);
                            Notify(ok ? UILocalization.Get("dim_space_remove_done") + dw.ActorName : UILocalization.Get("dim_space_ban_owner"));
                            Event.current.Use();
                        }
                    }
                }
                ry += rowH;
            }
            pY += cardH;
        }

        private void DrawBannedCard(float pWidth, float pOy, ref float pY, UnitDimensionSpace pSpace)
        {
            float u = _layout.Unit;
            float cardH = MeasureBannedHeight(pSpace);
            Rect card = new Rect(0f, pY, pWidth, cardH);
            DrawGlassCard(Shift(card, pOy), 14f * u, false);
            DrawCardTitle(10f * u, pY + 8f * u, pWidth - 20f * u, UILocalization.Get("dim_space_banned"));
            List<long> banned = pSpace.Banned;
            if (banned == null || banned.Count == 0)
            {
                DrawText(new Rect(12f * u, pY + 42f * u, pWidth - 24f * u, 24f * u), UILocalization.Get("dim_space_no_banned"),
                    IPx(12.5f, 10.5f), DSUITheme.SecondaryText, TextAnchor.MiddleLeft);
                pY += cardH;
                return;
            }
            int btnPx = IPx(10.8f, 9.5f);
            string unban = UILocalization.Get("dim_space_unban");
            float btnW = SmallButtonWidth(unban, btnPx, u);
            float ry = pY + 38f * u;
            for (int i = 0; i < banned.Count; i++)
            {
                long id = banned[i];
                Actor actor = ActorLookup.ById(id);
                string name = actor != null && actor.isAlive() ? Code.Realm.TitleSuffixManager.GetBaseName(actor) : id.ToString();
                Rect rowContent = new Rect(10f * u, ry, pWidth - 20f * u, 36f * u);
                Rect row = Shift(rowContent, pOy);
                DSUIRoundArt.DrawRound(row, Alpha(DSUITheme.BorderDark, 0.24f), 9f * u, 12);
                DSUIRoundArt.DrawRound(new Rect(row.x + 1f, row.y + 1f, row.width - 2f, row.height - 2f), DSUITheme.InputBg, 8f * u, 12);
                DrawText(new Rect(rowContent.x + 12f * u, rowContent.y, rowContent.width - btnW - 30f * u, rowContent.height), name,
                    IPx(13f, 11f), DSUITheme.BodyText, TextAnchor.MiddleLeft);
                float bh = 22f * u;
                if (DrawSmallButton(new Rect(rowContent.xMax - 8f * u - btnW, rowContent.center.y - bh * 0.5f, btnW, bh), pOy,
                    unban, DSUITheme.AccentGold, DSUITheme.InputBg, Alpha(DSUITheme.AccentGold, 0.55f), btnPx))
                {
                    DimensionRealmManager.UnbanResident(pSpace.OwnerId, id);
                    Pulse("unban_" + id);
                    Notify(UILocalization.Get("dim_window_action_done"));
                    Event.current.Use();
                }
                ry += 42f * u;
            }
            pY += cardH;
        }

        private void DrawEligibleCard(float pWidth, float pOy, ref float pY, UnitDimensionSpace pSpace)
        {
            float u = _layout.Unit;
            float cardH = MeasureEligibleHeight(pWidth, pSpace);
            Rect card = new Rect(0f, pY, pWidth, cardH);
            DrawGlassCard(Shift(card, pOy), 14f * u, false);
            if (!DimensionRealmRules.CanInvite(pSpace.StageEnum))
            {
                GUIStyle st = Style(IPx(12.6f, 10.5f), FontStyle.Normal, TextAnchor.UpperLeft, true);
                GUI.color = DSUITheme.SecondaryText;
                GUI.Label(Shift(new Rect(12f * u, pY + 14f * u, pWidth - 24f * u, cardH - 24f * u), pOy),
                    UILocalization.Get("dim_space_invite_embryo_hint"), st);
                GUI.color = Color.white;
                pY += cardH;
                return;
            }

            List<Actor> eligible = DimensionRealmManager.GetEligibleResidents(pSpace.OwnerId);
            int current = DimensionRealmManager.GetResidents(pSpace).Count;
            int cap = DimensionRealmManager.GetResidentCap(pSpace);
            int count = eligible == null ? 0 : eligible.Count;
            bool capFull = current >= cap;
            DrawCardTitle(10f * u, pY + 8f * u, pWidth - 20f * u,
                string.Format(UILocalization.Get("dim_space_eligible_fmt"), count));
            float ry = pY + 40f * u;
            if (capFull)
            {
                DrawText(new Rect(12f * u, ry, pWidth - 24f * u, 24f * u),
                    string.Format(UILocalization.Get("dim_space_cap_full_fmt"), current, cap), IPx(12f, 10f), DSUITheme.DangerRed,
                    TextAnchor.MiddleLeft);
                ry += 26f * u;
            }
            if (count == 0)
            {
                GUIStyle st = Style(IPx(12.5f, 10.5f), FontStyle.Normal, TextAnchor.UpperLeft, true);
                GUI.color = DSUITheme.SecondaryText;
                GUI.Label(Shift(new Rect(12f * u, ry + 2f * u, pWidth - 24f * u, 40f * u), pOy),
                    UILocalization.Get("dim_space_no_eligible"), st);
                GUI.color = Color.white;
                pY += cardH;
                return;
            }

            float rowH = ResidentRowH(pWidth);
            bool compact = rowH > 52f * u;
            int btnPx = IPx(10.8f, 9.5f);
            string invText = UILocalization.Get("dim_space_invite");
            float btnW = SmallButtonWidth(invText, btnPx, u);
            float btnH = 22f * u;
            for (int i = 0; i < eligible.Count; i++)
            {
                Actor actor = eligible[i];
                if (actor == null) continue;
                string name = Code.Realm.TitleSuffixManager.GetBaseName(actor);
                string info = string.Format(UILocalization.Get("dim_space_resident_info_fmt"),
                    CultivationData.GetRealmTier(actor), CultivationData.GetEnergy(actor));
                Rect rowContent = new Rect(10f * u, ry, pWidth - 20f * u, rowH - 6f * u);
                Rect row = Shift(rowContent, pOy);
                DSUIRoundArt.DrawRound(row, Alpha(DSUITheme.BorderDark, 0.24f), 9f * u, 12);
                DSUIRoundArt.DrawRound(new Rect(row.x + 1f, row.y + 1f, row.width - 2f, row.height - 2f), DSUITheme.InputBg, 8f * u, 12);
                float rightW = capFull ? 0f : btnW + 8f * u;
                if (compact)
                {
                    DrawText(new Rect(rowContent.x + 12f * u, rowContent.y + 4f * u, rowContent.width - rightW - 24f * u, 18f * u), name,
                        IPx(13.5f, 11f), DSUITheme.TitleText, TextAnchor.MiddleLeft, FontStyle.Bold);
                    DrawText(new Rect(rowContent.x + 12f * u, rowContent.y + 25f * u, rowContent.width - 24f * u, 16f * u), info,
                        IPx(10.8f, 9.5f), DSUITheme.SecondaryText, TextAnchor.MiddleLeft);
                }
                else
                {
                    DrawText(new Rect(rowContent.x + 12f * u, rowContent.y, 80f * u, rowContent.height), name,
                        IPx(13.5f, 11f), DSUITheme.TitleText, TextAnchor.MiddleLeft, FontStyle.Bold);
                    DrawText(new Rect(rowContent.x + 96f * u, rowContent.y, Mathf.Max(30f * u, rowContent.width - 96f * u - rightW - 8f * u), rowContent.height),
                        info, IPx(10.8f, 9.5f), DSUITheme.SecondaryText, TextAnchor.MiddleLeft);
                }
                if (!capFull)
                {
                    float by = compact ? rowContent.y + 5f * u : rowContent.center.y - btnH * 0.5f;
                    if (DrawSmallButton(new Rect(rowContent.xMax - 8f * u - btnW, by, btnW, btnH), pOy, invText, DSUITheme.AccentGold,
                        DSUITheme.CardBgActive, Alpha(DSUITheme.AccentGold, 0.66f), btnPx))
                    {
                        bool ok = DimensionRealmManager.InviteResident(pSpace.OwnerId, actor.getID());
                        Pulse("inv_" + actor.getID());
                        Notify(ok ? UILocalization.Get("dim_space_invite_done") + name : UILocalization.Get("dim_window_action_failed"));
                        Event.current.Use();
                    }
                }
                ry += rowH;
            }
            pY += cardH;
        }
        #endregion
    }
}
