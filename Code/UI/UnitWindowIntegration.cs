using System;
using Code.UI;
using System.Collections.Generic;
using HarmonyLib;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using Code.Data;
using Code.Core;
using Code.Dimension;
using Code.Realm;
using Code.Realm.AbilityCodex;

namespace Code.UI
{
    [HarmonyPatch(typeof(UnitWindow), nameof(UnitWindow.showStatsRows))]
    public static class UnitWindowIntegration
    {
        private static float _lastExLog;
        /// <summary>
        /// 最近一次 showStatsRows 的 UnitWindow 实例；供技能栏在「单位窗确实是当前窗口」时取真实面板矩形。
        /// 原版在进入操控模式时会关闭单位窗，此时技能栏走底部居中 Docked，不再假造 460×430 面板。
        /// </summary>
        internal static UnitWindow ActiveWindow;

        /// <summary>
        /// 取当前原版单位面板的真实 GUI 矩形（左上原点）；仅当单位窗是 ScrollWindow 的当前窗口时成立。
        /// 反编译依据（ScrollWindow）：
        ///   · 原版窗口根节点 localPosition 居中停靠（0,-6），根节点本身不等于可见面板尺寸；
        ///   · 真实可见面板是 transform.GetChild(0) 的 _bg_rect（宽用于隐藏位计算），所以取它的世界角点；
        ///   · canvas_windows 使用 CanvasScaler.ScaleWithScreenSize（285×420 基准），世界角点转屏幕像素已含缩放；
        ///     用 Canvas 实际 renderMode 决定相机：Overlay 传 null，ScreenSpaceCamera/World 传 canvas.worldCamera（或主相机）。
        /// 窗口未开 / 非当前窗口 / 无面板子节点 / 无可用相机时返回 false（调用方走 Docked，不硬贴估算常量）。
        /// </summary>
        internal static bool TryGetActivePanelRect(out UiBox pGuiRect)
        {
            pGuiRect = default(UiBox);
            UnitWindow win = ActiveWindow;
            if (win == null || !win.gameObject.activeInHierarchy) return false;
            if (!ScrollWindow.isWindowActive() || !ReferenceEquals(ScrollWindow.getCurrentWindow(), win)) return false;
            if (win.transform.childCount == 0) return false;
            RectTransform rt = win.transform.GetChild(0) as RectTransform;
            if (rt == null) return false;

            Canvas canvas = rt.GetComponentInParent<Canvas>();
            if (canvas == null) return false;
            Camera cam = null;
            if (canvas.renderMode != RenderMode.ScreenSpaceOverlay)
            {
                cam = canvas.worldCamera != null ? canvas.worldCamera : Camera.main;
                if (cam == null) return false;
            }

            var corners = new Vector3[4];
            rt.GetWorldCorners(corners);
            Vector2 min = new Vector2(float.MaxValue, float.MaxValue);
            Vector2 max = new Vector2(float.MinValue, float.MinValue);
            for (int i = 0; i < 4; i++)
            {
                Vector2 sp = RectTransformUtility.WorldToScreenPoint(cam, corners[i]);
                if (sp.x < min.x) min.x = sp.x;
                if (sp.y < min.y) min.y = sp.y;
                if (sp.x > max.x) max.x = sp.x;
                if (sp.y > max.y) max.y = sp.y;
            }
            return TechniqueUiLayout.TryScreenRectToGui(Screen.width, Screen.height,
                min.x, min.y, max.x, max.y, out pGuiRect);
        }

        internal static Actor GetUnitActor(UnitWindow window)
        {
            if (window == null) return null;
            try
            {
                var actorProp = typeof(UnitWindow).GetProperty("actor",
                    System.Reflection.BindingFlags.Public |
                    System.Reflection.BindingFlags.NonPublic |
                    System.Reflection.BindingFlags.Instance);
                if (actorProp != null)
                {
                    var actor = actorProp.GetValue(window, null) as Actor;
                    if (actor != null) return actor;
                }
            }
            catch (System.Exception __safeEx) { Code.Core.Safe.Report("UnitWindowIntegratio", __safeEx); }
            try
            {
                var actorField = typeof(UnitWindow).GetField("actor",
                    System.Reflection.BindingFlags.Public |
                    System.Reflection.BindingFlags.NonPublic |
                    System.Reflection.BindingFlags.Instance);
                if (actorField != null)
                {
                    var actor = actorField.GetValue(window) as Actor;
                    if (actor != null) return actor;
                }
            }
            catch (System.Exception __safeEx) { Code.Core.Safe.Report("UnitWindowIntegratio", __safeEx); }
            try
            {
                var getActor = typeof(UnitWindow).GetMethod("GetActor",
                    System.Reflection.BindingFlags.Public |
                    System.Reflection.BindingFlags.NonPublic |
                    System.Reflection.BindingFlags.Instance);
                if (getActor != null) return getActor.Invoke(window, null) as Actor;
            }
            catch (System.Exception __safeEx) { Code.Core.Safe.Report("UnitWindowIntegratio", __safeEx); }
            return null;
        }

        [HarmonyPostfix]
        public static void Postfix(UnitWindow __instance)
        {
            ActiveWindow = __instance;
            try
            {
                Code.Core.Safe.Run("UnitWindowIntegratio", () => { UnitOwnStatsRows.ClearOwnRows(); });

                Actor actor = null;
                try
                {
                    var actorField = typeof(UnitWindow).GetField("actor",
                        System.Reflection.BindingFlags.Public |
                        System.Reflection.BindingFlags.NonPublic |
                        System.Reflection.BindingFlags.Instance);
                    if (actorField != null)
                    {
                        actor = actorField.GetValue(__instance) as Actor;
                    }
                }
                catch (System.Exception __safeEx) { Code.Core.Safe.Report("UnitWindowIntegratio", __safeEx); }
                if (actor == null) actor = GetUnitActor(__instance);
                if (actor == null || !actor.isAlive())
                {
                    return;
                }
            if (actor.asset == null) return;
                UnitRealmHintOverlay overlay = null;
                try
                {
                    overlay = UnitRealmHintOverlay.EnsureAttached(__instance);
                    if (overlay != null) overlay.BindActor(actor);
                }
                catch (System.Exception __safeEx) { Code.Core.Safe.Report("UnitWindowIntegratio", __safeEx); }

                int tier = Data.CultivationData.GetRealmTier(actor);
                string realmText = Safe(() => BuildRealmText(actor, tier));
                KeyValueField realmRow = ShowStatRow(__instance, UILocalization.Get("unit_realm"), realmText,
                    null, MetaType.None, -1L, false, null, null, null, false);
                if (realmRow != null && overlay != null)
                {
                    try
                    {
                        overlay.BindRow(realmRow.GetComponent<RectTransform>());
                        var trigger = realmRow.gameObject.GetComponent<UnitRealmHintTrigger>();
                        if (trigger == null) trigger = realmRow.gameObject.AddComponent<UnitRealmHintTrigger>();
                        trigger.Bind(overlay);
                    }
                    catch (System.Exception __safeEx) { Code.Core.Safe.Report("UnitWindowIntegratio", __safeEx); }
                }
                var codexEntry = Code.Realm.AbilityCodex.AbilityCodexIdentity.Get(actor);
                if (codexEntry != null)
                {
                    string stageName = Code.Realm.AbilityCodex.AbilityCodexStages.NameOf(actor);
                    string codexName = UILocalization.IsEnglishUI && !string.IsNullOrEmpty(codexEntry.NameEn) ? codexEntry.NameEn : codexEntry.Name;
                    ShowStatRow(__instance, UILocalization.Get("unit_prototype"),
                        string.IsNullOrEmpty(stageName) ? codexName : stageName,
                        null, MetaType.None, -1L, false, null, null, null, false);
                    string qualityLabel = Safe(() => AbilityQuality.QualityLabel(codexEntry,
                        AbilityCodexIdentity.GetQuality(actor)));
                    if (!string.IsNullOrEmpty(qualityLabel))
                        ShowStatRow(__instance, UILocalization.Get("unit_ability_quality"), qualityLabel,
                            null, MetaType.None, -1L, false, null, null, null, false);
                    // 九律状态只读行：失律 / 烬期·涸期 / 供能如常 + 本源承认阶段（初承 / 加深承认 / 圆满承认）；不加新面板。
                    string nineLawText = Safe(() => BuildNineLawStateText(actor, codexEntry.Id));
                    if (!string.IsNullOrEmpty(nineLawText))
                        ShowStatRow(__instance, UILocalization.Get("unit_ninelaw_state"), nineLawText,
                            null, MetaType.None, -1L, false, null, null, null, false);
                    float rage = Code.Combat.RageSystem.Current(actor, Time.realtimeSinceStartup);
                    ShowStatRow(__instance, UILocalization.Get("unit_rage"),
                        Mathf.RoundToInt(rage) + " / " + Mathf.RoundToInt(Code.Combat.RageSystem.MaxRage),
                        null, MetaType.None, -1L, false, null, null, null, false);
                }
                else
                {
                    string peek = Safe(() => Code.Realm.AbilityCodex.AbilityCodexAffinity.PeekForActor(actor, 3));
                    if (!string.IsNullOrEmpty(peek))
                    {
                        ShowStatRow(__instance, UILocalization.Get("unit_awaken_preview"), peek,
                            null, MetaType.None, -1L, false, null, null, null, false);
                    }
                }
                if (Code.Realm.TranscendentSpeciesSystem.IsTranscendent(actor))
                {
                    string title = Code.Realm.TitleSuffixManager.GetDisplayTitle(actor);
                    string speciesName = !string.IsNullOrEmpty(title) ? title + UILocalization.Get("unit_descendant_suffix") : UILocalization.Get("unit_species_transcendent");
                    ShowStatRow(__instance, UILocalization.Get("unit_species"), speciesName,
                        null, MetaType.None, -1L, false, null, null, null, false);
                }
                string godLine = Safe(() => BuildGodNameLine(actor, tier));
                if (!string.IsNullOrEmpty(godLine))
                {
                    ShowStatRow(__instance, UILocalization.Get("unit_god_name"), godLine,
                        null, MetaType.None, -1L, false, null, null, null, false);
                }
                if (tier >= 11)
                {
                    float faith = Data.CultivationData.GetFaith(actor);
                    float need = Code.Core.GeneCultivationConfig.GodhoodFaithThreshold;
                    string faithText = (tier == 11 && need > 0f)
                        ? string.Format("{0:F0} / {1:F0}", faith, need)
                        : string.Format("{0:F0}", faith);
                    int martyrs = Data.CultivationData.GetMartyrs(actor);
                    if (martyrs > 0)
                        faithText += "  " + string.Format(UILocalization.Get("unit_martyr"), martyrs);
                    int apostates = Data.CultivationData.GetApostates(actor);
                    if (apostates > 0)
                        faithText += "  " + string.Format(UILocalization.Get("unit_apostate"), apostates);
                    ShowStatRow(__instance, UILocalization.Get("unit_faith"), faithText,
                        null, MetaType.None, -1L, false, null, null, null, false);
                }
                string pietyText = Safe(() => BuildPietyText(actor, tier));
                if (!string.IsNullOrEmpty(pietyText))
                {
                    ShowStatRow(__instance, UILocalization.Get("unit_piety"), pietyText,
                        null, MetaType.None, -1L, false, null, null, null, false);
                }
                string deityText = Safe(() => BuildDeityText(actor, tier));
                if (!string.IsNullOrEmpty(deityText))
                {
                    ShowStatRow(__instance, UILocalization.Get("unit_deity"), deityText,
                        null, MetaType.None, -1L, false, null, null, null, false);
                }
                float turb = Data.CultivationData.GetTurbulence(actor);
                string turbStatus = turb >= 70 ? UILocalization.Get("turb_critical") : turb >= 50 ? UILocalization.Get("turb_warning") : UILocalization.Get("turb_stable");
                string turbText = string.Format("{0:F1}/100 {1}", turb, turbStatus);
                ShowStatRow(__instance, UILocalization.Get("unit_turbulence"), turbText,
                    null, MetaType.None, -1L, false, null, null, null, false);
                if (tier < 13)
                {
                    float mastery = Data.CultivationData.GetMastery(actor);
                    string masteryStatus = mastery >= 100 ? UILocalization.Get("mastery_complete") : mastery >= 70 ? UILocalization.Get("mastery_high") : mastery >= 30 ? UILocalization.Get("mastery_medium") : UILocalization.Get("mastery_low");
                    string masteryText = string.Format("{0:F1}/100 {1}", mastery, masteryStatus);
                    ShowStatRow(__instance, UILocalization.Get("unit_mastery"), masteryText,
                        null, MetaType.None, -1L, false, null, null, null, false);
                }
                if (tier <= 13)
                {
                    string geneText = Safe(() => BuildGeneGraphText(actor, tier));
                    if (!string.IsNullOrEmpty(geneText))
                    {
                        ShowStatRow(__instance, UILocalization.Get("unit_gene_graph"), geneText,
                            null, MetaType.None, -1L, false, null, null, null, false);
                    }
                }
                string pairingText = Safe(() => BuildGenePairingText(actor));
                if (!string.IsNullOrEmpty(pairingText))
                {
                    ShowStatRow(__instance, UILocalization.Get("unit_gene_pairing"), pairingText,
                        null, MetaType.None, -1L, false, null, null, null, false);
                }
                string statusText = Safe(() => BuildStatusText(actor));
                if (!string.IsNullOrEmpty(statusText))
                {
                    ShowStatRow(__instance, UILocalization.Get("unit_ability_status"), statusText,
                        null, MetaType.None, -1L, false, null, null, null, false);
                }
                string sectText = Safe(() => BuildSectText(actor));
                if (!string.IsNullOrEmpty(sectText))
                {
                    ShowStatRow(__instance, UILocalization.Get("unit_sect"), sectText,
                        null, MetaType.None, -1L, false, null, null, null, false);
                }
                if (tier > 0 && tier < 13)
                {
                    float enlightExp = Data.CultivationData.GetEnlightenmentExp(actor);
                    int msTier;
                    float enlightNeeded = Data.CultivationData.NextEnlightenmentMilestone(tier + 1, out msTier);
                    string enlightText = UILocalization.IsEnglishUI
                        ? string.Format("{0:F0} / {1:F0} (Tier {2})", enlightExp, enlightNeeded, msTier)
                        : string.Format("{0:F0} / {1:F0}（{2} 阶）", enlightExp, enlightNeeded, msTier);
                    ShowStatRow(__instance, UILocalization.Get("unit_enlightenment_exp"), enlightText,
                        null, MetaType.None, -1L, false, null, null, null, false);
                }
                string titleText = Safe(() => BuildTitleText(actor, tier));
                if (!string.IsNullOrEmpty(titleText))
                {
                    ShowStatRow(__instance, UILocalization.Get("unit_title"), titleText,
                        null, MetaType.None, -1L, false, null, null, null, false);
                }
                if (tier >= 13)
                {
                    try
                    {
                        if (Event.current != null)
                        {
                            GUILayout.Space(6);
                            if (GUILayout.Button(UILocalization.Get("unit_move_to_sanctuary"), DSGUIStylePool.Button(12, FontStyle.Bold), GUILayout.MinHeight(DSGUIStylePool.BtnHeight(12)), GUILayout.ExpandWidth(true)))
                            {
                                Code.Realm.TrueGodManager.TrueGodData moved = Code.Realm.TrueGodManager.MoveGodToSanctuary(actor);
                                if (moved != null)
                                {
                                    Code.Core.DSNotificationManager.NotifyInfo(Code.UI.UILocalization.Get("unit_move_to_sanctuary_ok"));
                                }
                                else
                                {
                                    Code.Core.DSNotificationManager.NotifyInfo(Code.UI.UILocalization.Get("unit_move_to_sanctuary_fail"));
                                }
                            }
                        }
                    }
                    catch (Exception moveEx)
                    { Code.Core.Safe.Report("UnitWindowIntegratio", moveEx); }
                }
            }
            catch (Exception e)
            {
                try
                {
                    float now = UnityEngine.Time.realtimeSinceStartup;
                    if (now - _lastExLog > 10f)
                    {
                        _lastExLog = now;
                        string stack = e.StackTrace ?? "";
                        int nl = stack.IndexOf('\n');
                        string first = nl > 0 ? stack.Substring(0, nl) : stack;
                        DSDebug.Warning("[GeneCultivation] 单位窗口集成异常: " + e.GetType().Name + " @ " + first.Trim());
                    }
                }
                catch (Exception) { }
            }
        }
        private static string Safe(Func<string> pBuild)
        {
            try { return pBuild(); }
            catch (System.Exception __safeEx) { Code.Core.Safe.Report("UnitWindowIntegratio", __safeEx); return null; }
        }

        /// <summary>
        /// 九律状态只读文案：火 / 水 / 雷九律条目输出；失律断供 / 烬期·涸期虚弱 / 承用如常，后缀本源承认阶段。
        /// 纯读取注册表快照与承认阶段规则，不触发任何结算 / 演出。
        /// </summary>
        private static string BuildNineLawStateText(Actor pActor, string pEntryId)
        {
            if (pActor == null || !NineLawSeverRegistry.IsNineLawEntry(pEntryId)) return null;
            var snap = NineLawSeverRegistry.Snapshot(pActor, pEntryId);
            bool fire = snap.Branch == NineLawSeverBranch.Fire;
            bool water = snap.Branch == NineLawSeverBranch.Water;
            string state;
            if (snap.IsDisrupted)
                state = fire ? UILocalization.Tr("失律断供·烬期", "Disrupted · Ember")
                    : water ? UILocalization.Tr("失律断供·涸期", "Disrupted · Drought")
                    : UILocalization.Tr("失律断供·雷竭", "Disrupted · Thunder Wane");
            else if (snap.IsWeak)
                state = fire ? UILocalization.Tr("承用虚弱·烬期", "Weary · Ember")
                    : water ? UILocalization.Tr("承用虚弱·涸期", "Weary · Drought")
                    : UILocalization.Tr("承用虚弱·雷竭", "Weary · Thunder Wane");
            else
                state = UILocalization.Tr("承用如常", "Steady");

            string recog = RecognitionLabel(AbilityRecognition.StageOfActor(pActor));
            return string.IsNullOrEmpty(recog) ? state : state + " · " + recog;
        }

        private static string RecognitionLabel(AbilityRecognitionStage pStage)
        {
            switch (pStage)
            {
                case AbilityRecognitionStage.Deepened: return UILocalization.Tr("加深承认", "Deepened");
                case AbilityRecognitionStage.Full: return UILocalization.Tr("圆满承认", "Fully recognized");
                case AbilityRecognitionStage.Initial: return UILocalization.Tr("初承", "Recognized");
                default: return null;
            }
        }

        private static KeyValueField ShowStatRow(UnitWindow window, string label, object value, string value2, MetaType meta, long id, bool hasTooltip, string tipName, string tipDesc, TooltipDataGetter getter, bool showIfDefault)
        {
            if (window == null || string.IsNullOrEmpty(label)) return null;
            try
            {
                return UnitOwnStatsRows.AddRow(window, label, value == null ? "" : value.ToString());
            }
            catch (Exception e)
            {
                Code.Core.Safe.Report("UnitWindowIntegratio", e);
                return null;
            }
        }
        private static string BuildGenePairingText(Actor actor)
        {
            if (actor == null) return "";
            if (!Code.Realm.Genome.GenomeData.IsInitialized(actor)) return "";
            var progress = Code.Realm.Genome.PerfectLifeGrant.Evaluate(actor);
            string state = progress.IsPerfect
                ? UILocalization.Get("unit_gene_pairing_ok")
                : UILocalization.Get("unit_gene_pairing_not");
            return string.Format(UILocalization.Get("unit_gene_pairing_value"),
                progress.MatchedPairs, progress.TotalPairs, state);
        }

        private static string BuildGeneGraphText(Actor actor, int tier)
        {
            try
            {
                if (tier <= 0) return UILocalization.Get("unit_not_awakened");
                var nodes = Code.Realm.GeneGraphManager.GetNodesByTier(tier);
                if (nodes == null || nodes.Count == 0) return "";
                bool isEnglish = UILocalization.IsEnglishUI;
                List<string> nodeTexts = new List<string>();
                int unlockedCount = 0;
                foreach (var node in nodes)
                {
                    bool unlocked = Data.CultivationData.IsGeneUnlocked(actor, node.Id);
                    if (unlocked) unlockedCount++;
                    string nodeName = isEnglish ? node.NameEn : node.NameZh;
                    if (!unlocked)
                    {
                        nodeTexts.Add(string.Format("<color=#808080>{0}</color>", nodeName));
                        continue;
                    }
                    nodeTexts.Add(string.Format("<color=#66CC66>{0}</color>", nodeName));
                }
                string progress = string.Format("{0}/{1}", unlockedCount, nodes.Count);
                int totalUnlocked = Data.CultivationData.GetUnlockedGenes(actor).Count;
                int totalGenes = Code.ElementDef.Count;
                string totalProgress = UILocalization.IsEnglishUI
                    ? string.Format("Total genes: {0}/{1}", totalUnlocked, totalGenes)
                    : string.Format("总基因: {0}/{1}", totalUnlocked, totalGenes);
                return totalProgress + (isEnglish ? "  |  Current realm: " : "  |  本境界: ") + progress + "  " + string.Join(" ", nodeTexts.ToArray());
            }
            catch (Exception e)
            {
                Code.Core.Safe.Report("UnitWindowIntegratio", e);
                return "";
            }
        }
        private static string BuildStatusText(Actor actor)
        {
            try
            {
            List<string> statuses = new List<string>();
            float enlightDur = Data.CultivationData.GetEnlightenmentDuration(actor);
            if (enlightDur > 0f)
            {
                statuses.Add(string.Format(UILocalization.Get("status_enlightenment_fmt"), enlightDur));
            }
            float turb = Data.CultivationData.GetTurbulence(actor);
            if (turb >= 70f)
            {
                statuses.Add(UILocalization.Get("status_outofcontrol"));
            }
            if (Code.Dimension.DimensionRealmManager.IsInDimension(actor))
            {
                statuses.Add(UILocalization.Get("status_projection"));
            }
            if (actor.hasStatus("ds_era_weakened"))
            {
                statuses.Add(UILocalization.Get("judge_challenge_failed_title"));
            }
            return string.Join(" ", statuses.ToArray());
            }
            catch (System.Exception __safeEx) { Code.Core.Safe.Report("UnitWindowIntegratio", __safeEx); return ""; }
        }
        private static string BuildRealmText(Actor actor, int tier)
        {
            return GetTierName(tier);
        }
        private static string BuildGodNameLine(Actor actor, int tier)
        {
            try
            {
                if (tier >= 13)
                {
                    string divineName = Code.Realm.RealmMechanics.GetStoredDivineName(actor);
                    return string.IsNullOrEmpty(divineName) ? "" : divineName;
                }
                if (Code.Realm.RealmMechanics.IsDivineBlessed(actor))
                {
                    string god = Code.Realm.RealmMechanics.GetBlessedByGod(actor);
                    return string.IsNullOrEmpty(god)
                        ? UILocalization.Get("unit_god_blessed_unknown")
                        : string.Format(UILocalization.Get("unit_god_blessed_by"), god);
                }
                return "";
            }
            catch (System.Exception __safeEx) { Code.Core.Safe.Report("UnitWindowIntegratio", __safeEx); return ""; }
        }

        public static string GetTierName(int tier)
        {
            return UILocalization.GetTierName(tier);
        }
        private static string BuildSectText(Actor actor)
        {
            try
            {
                string sectId = Data.CultivationData.GetSectId(actor);
                if (string.IsNullOrEmpty(sectId)) return "";
                var sect = Sect.SectManager.GetSect(sectId);
                if (sect == null) return "";
                int rank = Data.CultivationData.GetSectRank(actor);
                string rankName = rank switch
                {
                    1 => UILocalization.Get("sect_rank_probation"),
                    2 => UILocalization.Get("sect_rank_member"),
                    3 => UILocalization.Get("sect_rank_senior"),
                    4 => UILocalization.Get("sect_rank_captain"),
                    5 => UILocalization.Get("sect_rank_commander"),
                    6 => UILocalization.Get("sect_rank_leader"),
                    7 => UILocalization.Get("sect_rank_deputy"),
                    8 => UILocalization.Get("sect_rank_guardian"),
                    9 => UILocalization.Get("sect_rank_advisor"),
                    10 => UILocalization.Get("sect_rank_heritor"),
                    11 => UILocalization.Get("sect_rank_founder"),
                    _ => UILocalization.Get("sect_rank_member")
                };
                float contribution = Data.CultivationData.GetSectContribution(actor);
                string baseText = string.Format(UILocalization.Get("sect_format"), sect.Name, rankName, UILocalization.Get("unit_contribution"), contribution);
                // 下一职级缺口：贡献 / 境界 / 年资；已居高位则提示贡献可用于突破护道
                var gap = Code.Sect.SectPromotion.GetNextRankGap(actor);
                if (gap != null)
                {
                    string gapText = string.Format(UILocalization.Get("sect_gap_fmt"),
                        gap.RankName,
                        Mathf.Max(0f, gap.NeedContrib - gap.HaveContrib).ToString("F0"),
                        Mathf.Max(0, gap.NeedTier - gap.HaveTier),
                        Mathf.Max(0, gap.NeedTenure - gap.HaveTenure));
                    return baseText + "\n" + gapText;
                }
                return baseText + "\n" + UILocalization.Get("sect_contrib_high_rank");
            }
            catch (System.Exception __safeEx) { Code.Core.Safe.Report("UnitWindowIntegratio", __safeEx); return ""; }
        }

        private static string BuildPietyText(Actor actor, int tier)
        {
            try
            {
                if (actor == null || actor.religion == null) return "";
                if (tier >= 11) return "";
                float piety = Data.CultivationData.GetPiety(actor);
                var believerTier = VanillaIntegration.TierOfPiety(piety);
                return string.Format("{0} {1:F0}", PietyTierName(believerTier), piety);
            }
            catch (System.Exception __safeEx) { Code.Core.Safe.Report("UnitWindowIntegratio", __safeEx); return ""; }
        }

        private static string BuildDeityText(Actor actor, int tier)
        {
            try
            {
                if (actor == null || actor.religion == null) return "";
                if (tier >= 11) return "";
                string deity = Code.Realm.ReligionDeityResolver.ResolveDeityName(actor.religion, out _);
                return !string.IsNullOrEmpty(deity) ? deity : actor.religion.name;
            }
            catch (System.Exception __safeEx) { Code.Core.Safe.Report("UnitWindowIntegratio", __safeEx); return ""; }
        }

        private static string PietyTierName(VanillaIntegration.BelieverTier tier)
        {
            bool isEnglish = UILocalization.IsEnglishUI;
            switch (tier)
            {
                case VanillaIntegration.BelieverTier.Saint:   return isEnglish ? "Saint"          : "圣徒";
                case VanillaIntegration.BelieverTier.Zealot: return isEnglish ? "Zealot"        : "狂信徒";
                case VanillaIntegration.BelieverTier.Devout: return isEnglish ? "Devout"       : "虔信徒";
                case VanillaIntegration.BelieverTier.True:   return isEnglish ? "True Believer" : "真信徒";
                case VanillaIntegration.BelieverTier.Lay:    return isEnglish ? "Lay Believer"  : "泛信徒";
                default:                                      return isEnglish ? "Nominal"      : "伪信徒";
            }
        }
        private static string BuildTitleText(Actor actor, int tier)
        {
            try
            {
                string suffix = "";
                if (string.IsNullOrEmpty(suffix)) return "";
                return suffix;
            }
            catch (System.Exception __safeEx) { Code.Core.Safe.Report("UnitWindowIntegratio", __safeEx); return ""; }
        }
    }

    [HarmonyPatch(typeof(UnitWindow), nameof(UnitWindow.OnEnable))]
    public static class UnitWindowTreeButtonPatch
    {
        private static GameObject _treeButton;

        [HarmonyPrefix]
        public static void Prefix(UnitWindow __instance)
        {
            try
            {
                if (UnitWindowIntegration.GetUnitActor(__instance) == null) return;
                if (_treeButton == null) CreateTreeButton(__instance);
                UpdateButtonVisibility(__instance);
            }
            catch (Exception e)
            { Code.Core.Safe.Report("UnitWindowIntegratio", e); }
        }

        private static void CreateTreeButton(UnitWindow window)
        {
            try
            {
                Transform background = window.transform.Find("Background");
                if (background == null) return;

                const float buttonX = 156f;
                const float buttonY = 44f;
                const float buttonSize = 32f;

                Sprite iconSprite = null;
                Code.Core.Safe.Run("UnitWindowIntegratio", () => { iconSprite = SpriteTextureLoader.getSprite("ui/Icons/skills/iconSkillDodge"); });
                if (iconSprite == null)
                {
                    Code.Core.Safe.Run("UnitWindowIntegratio", () => { iconSprite = SpriteTextureLoader.getSprite("ui/iconBook"); });
                }

                var buttonObj = new GameObject("AbilityTreeButton",
                    typeof(RectTransform), typeof(Image), typeof(Button));
                buttonObj.transform.SetParent(background, false);
                var rectTransform = buttonObj.GetComponent<RectTransform>();
                rectTransform.anchoredPosition = new Vector2(buttonX, -buttonY);
                rectTransform.sizeDelta = new Vector2(buttonSize, buttonSize);
                rectTransform.localScale = Vector3.one;

                var image = buttonObj.GetComponent<Image>();
                if (iconSprite != null) image.sprite = iconSprite;
                else image.color = new Color(0.5f, 0.5f, 0.5f, 0.8f);

                var button = buttonObj.GetComponent<Button>();
                button.onClick.AddListener(() =>
                {
                    var unitActor = UnitWindowIntegration.GetUnitActor(window);
                    if (unitActor != null && unitActor.isAlive())
                    {
                        AbilityTreeWindow.Show(unitActor);
                    }
                });

                try
                {
                    var tipButton = buttonObj.AddComponent<TipButton>();
                    if (tipButton != null)
                    {
                        tipButton.textOnClick = UILocalization.IsEnglishUI
                            ? "Ability Tree" : UILocalization.Get("unit_prototype");
                    }
                }
                catch (Exception e) { Code.Core.Safe.Report("UnitWindowIntegratio", e); }

                try
                {
                    var dragHandler = buttonObj.AddComponent<DraggableUguiButton>();
                    if (dragHandler != null)
                    {
                        dragHandler.PrefsPrefix = "DS_PrototypeButton";
                        dragHandler.DefaultPosition = new Vector2(buttonX, -buttonY);
                    }
                }
                catch (Exception e) { Code.Core.Safe.Report("UnitWindowIntegratio", e); }

                _treeButton = buttonObj;
                DSDebug.Verbose("[GeneCultivation] 单位窗口超能树按钮已创建");
            }
            catch (Exception e)
            { Code.Core.Safe.Report("UnitWindowIntegratio", e); }
        }

        private static void UpdateButtonVisibility(UnitWindow window)
        {
            try
            {
                bool shouldShow = false;
                var actor = UnitWindowIntegration.GetUnitActor(window);
                if (actor != null && actor.isAlive()) shouldShow = true;
                if (_treeButton != null) _treeButton.SetActive(shouldShow);
            }
            catch (Exception e)
            { Code.Core.Safe.Report("UnitWindowIntegratio", e); }
        }
    }
}

