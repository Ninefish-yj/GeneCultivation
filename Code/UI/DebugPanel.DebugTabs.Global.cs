using System;
using System.Collections.Generic;
using System.Text;
using Code.Core;
using Code.Data;
using Code.Realm;
using Code.Traits;
using UnityEngine;

namespace Code.UI
{
    public partial class DebugPanel
    {
        private void DrawGlobalData()
        {
            var snap = DSGlobalStats.GetStatsSnapshot();

            GUILayout.Label(UILocalization.Get("debug_global_overview"), GUILayout.MinHeight(DSGUIStylePool.BtnHeight(13, 6f)));
            DrawStatusRow(UILocalization.Get("stats_total_awakened"), string.Format("{0} / {1} ({2:F1}%)",
                snap.TotalAwakened, snap.TotalPopulation, snap.AwakenedRatio * 100f), Color.cyan);
            DrawStatusRow(UILocalization.Get("stats_total_breakthroughs"), snap.TotalBreakthroughs.ToString(), Color.yellow);
            DrawStatusRow(UILocalization.Get("stats_total_awakenings"), snap.TotalAwakenings.ToString(), Color.green);
            DrawStatusRow(UILocalization.Get("stats_total_disasters"), snap.TotalDisasters.ToString(), Color.red);
            DrawStatusRow(UILocalization.Get("stats_total_ability_uses"), snap.TotalAbilityUses.ToString(), Color.magenta);
            DrawStatusRow(UILocalization.Get("stats_avg_turbulence"), string.Format("{0:F1}", snap.AverageTurbulence),
                snap.AverageTurbulence >= 50f ? Color.red : Color.green);
            DrawStatusRow(UILocalization.Get("stats_highest_tier"), snap.HighestTierReached > 0
                ? snap.HighestTierReached + " - " + UILocalization.GetTierName(snap.HighestTierReached)
                : UILocalization.Tr("无", "None"), Color.yellow);
            DrawStatusRow(UILocalization.Get("stats_total_kills"), string.Format("{0} / {1}", snap.TotalKills, snap.TotalAbilityKills), Color.white);

            GUILayout.Space(8f);
            GUILayout.Label(UILocalization.Get("debug_global_dist"), GUILayout.MinHeight(DSGUIStylePool.BtnHeight(13, 6f)));

            int lowTier = DSGlobalStats.GetLowTierCount(snap.TierDistribution);
            int midTier = DSGlobalStats.GetMidTierCount(snap.TierDistribution);
            int highTier = DSGlobalStats.GetHighTierCount(snap.TierDistribution);
            int ultraTier = DSGlobalStats.GetUltraTierCount(snap.TierDistribution);
            int trueTier = DSGlobalStats.GetTrueTierCount(snap.TierDistribution);
            DrawStatusRow(UILocalization.Get("stats_tier_low"), lowTier.ToString(), Color.gray);
            DrawStatusRow(UILocalization.Get("stats_tier_mid"), midTier.ToString(), Color.cyan);
            DrawStatusRow(UILocalization.Get("stats_tier_high"), highTier.ToString(), Color.yellow);
            DrawStatusRow(UILocalization.Get("stats_tier_ultra"), ultraTier.ToString(), Color.magenta);
            DrawStatusRow(UILocalization.Get("stats_tier_truegod"), trueTier.ToString(), Color.red);

            GUILayout.Space(4f);
            int maxTierCount = 1;
            for (int i = 1; i <= 13; i++) if (snap.TierDistribution[i] > maxTierCount) maxTierCount = snap.TierDistribution[i];

            for (int t = 1; t <= 13; t++)
            {
                if (snap.TierDistribution[t] == 0) continue;
                float pct = snap.TotalAwakened > 0 ? (float)snap.TierDistribution[t] / snap.TotalAwakened * 100f : 0f;
                GUILayout.BeginHorizontal();
                string tierLabel = t + " " + UILocalization.GetTierName(t);
                var tierStyle = DSGUIStylePool.Label(11, FontStyle.Normal, true);
                GUILayout.Label(tierLabel, tierStyle, GUILayout.MinWidth(UIScale.FitTextW(tierStyle, tierLabel, 120f, 12f)), GUILayout.ExpandWidth(true));
                float barWidth = (float)snap.TierDistribution[t] / maxTierCount * 180f;
                GUI.color = new Color(0.4f, 0.7f, 1f);
                GUILayout.Box("", GUILayout.Width(Mathf.Max(barWidth, 4f)), GUILayout.MinHeight(14f));
                GUI.color = Color.white;
                GUILayout.Label(string.Format("{0} ({1:F1}%)", snap.TierDistribution[t], pct), DSGUIStylePool.Label(11, FontStyle.Normal, true), GUILayout.MinWidth(80f), GUILayout.ExpandWidth(true));
                GUILayout.EndHorizontal();
            }

            GUILayout.Space(8f);
            GUILayout.Label(UILocalization.Get("stats_gene_dist"), GUILayout.MinHeight(DSGUIStylePool.BtnHeight(13, 6f)));

            DrawStatusRow(UILocalization.Get("stats_total_linkages"), snap.TotalGeneLinkages.ToString(), Color.yellow);

            GUILayout.Space(4f);
            if (snap.GeneDistribution != null && snap.GeneDistribution.Count > 0)
            {
                int maxElemCount = 1;
                foreach (var kv in snap.GeneDistribution)
                    if (kv.Value > maxElemCount) maxElemCount = kv.Value;

                var sortedElems = new List<KeyValuePair<string, int>>(snap.GeneDistribution);
                sortedElems.Sort((a, b) => b.Value.CompareTo(a.Value));

                foreach (var kv in sortedElems)
                {
                    var elemInfo = ElementDef.GetById(kv.Key);
                    string elemName = elemInfo != null ? elemInfo.NameZh : kv.Key;
                    GUILayout.BeginHorizontal();
                    var elemStyle = DSGUIStylePool.Label(11, FontStyle.Normal, true);
                    GUILayout.Label(elemName, elemStyle, GUILayout.MinWidth(UIScale.FitTextW(elemStyle, elemName, 80f, 12f)), GUILayout.ExpandWidth(true));
                    float barWidth = (float)kv.Value / maxElemCount * 180f;
                    GUI.color = new Color(0.6f, 0.8f, 1f);
                    GUILayout.Box("", GUILayout.Width(Mathf.Max(barWidth, 4f)), GUILayout.MinHeight(14f));
                    GUI.color = Color.white;
                    GUILayout.Label(kv.Value.ToString(), DSGUIStylePool.Label(11, FontStyle.Normal, true), GUILayout.MinWidth(40f), GUILayout.ExpandWidth(true));
                    GUILayout.EndHorizontal();
                }
            }
            else
            {
                GUILayout.Label(UILocalization.Get("stats_no_gene_data"), GUILayout.MinHeight(DSGUIStylePool.BtnHeight(13, 6f)));
            }

            GUILayout.Space(8f);
            GUILayout.Label(UILocalization.Get("debug_global_sects"), GUILayout.MinHeight(DSGUIStylePool.BtnHeight(13, 6f)));
            try
            {
                var sects = Sect.SectManager.GetAllSects();
                if (sects != null && sects.Count > 0)
                {
                    int totalSectMembers = 0;
                    float totalSectTier = 0f;
                    int sectTierCount = 0;
                    foreach (var s in sects)
                    {
                        if (s == null || s.MemberIds == null) continue;
                        totalSectMembers += s.MemberIds.Count;
                        foreach (long mid in s.MemberIds)
                        {
                            try
                            {
                                Actor m = SystemManagerExtensions.FindActorById(mid);
                                if (m != null && m.isAlive())
                                {
                                    totalSectTier += CultivationData.GetRealmTier(m);
                                    sectTierCount++;
                                }
                            }
                            catch (System.Exception __safeEx) { Code.Core.Safe.Report("DebugPanel", __safeEx); }
                        }
                    }
                    float avgSectTier = sectTierCount > 0 ? totalSectTier / sectTierCount : 0f;
                    DrawStatusRow(UILocalization.Get("stats_sect_total"), string.Format("{0} / {1}", sects.Count, totalSectMembers), Color.cyan);
                    DrawStatusRow(UILocalization.Get("stats_sect_avg_tier"), string.Format("{0:F1}", avgSectTier), Color.yellow);

                    GUILayout.Space(4f);
                    foreach (var s in sects)
                    {
                        if (s == null) continue;
                        DrawStatusRow(s.Name, string.Format("{0} members, Heritage: {1}", s.MemberIds != null ? s.MemberIds.Count : 0, s.HeritageGen), Color.white);
                    }
                }
                else
                {
                    GUILayout.Label("(none)", GUILayout.MinHeight(DSGUIStylePool.BtnHeight(13, 6f)));
                }
            }
            catch (Exception e) { Code.Core.Safe.Report("DebugPanel", e); }

            GUILayout.Space(4f);
            GUILayout.Label(UILocalization.Get("stats_disaster"), GUILayout.MinHeight(DSGUIStylePool.BtnHeight(13, 6f)));
            DrawStatusRow(UILocalization.Get("stats_total_disasters"), snap.TotalDisasters.ToString(), Color.red);
            DrawStatusRow(UILocalization.Get("stats_active_rifts"), snap.ActiveRifts.ToString(), Color.yellow);
            DrawStatusRow(UILocalization.Get("stats_barrier"), string.Format("{0:F1}% ({1})",
                snap.BarrierIntegrity, Disaster.DisasterManager.GetBarrierStatus()),
                snap.BarrierIntegrity > 50f ? Color.green : Color.red);

            GUILayout.Space(8f);
            GUILayout.Label(UILocalization.Get("stats_truegod_era"), GUILayout.MinHeight(DSGUIStylePool.BtnHeight(13, 6f)));
            try
            {
                int currentEra = RealmJudge.GetCurrentEra();
                string eraName = RealmJudge.GetEraName(currentEra);
                var dominator = RealmJudge.GetCurrentDominator();

                DrawStatusRow(UILocalization.Get("stats_current_era"), string.Format(UILocalization.Get("debug_current_era"), currentEra), Color.cyan);
                DrawStatusRow(UILocalization.Get("stats_era_name"), eraName, Color.cyan);
                if (dominator != null)
                {
                    DrawStatusRow(UILocalization.Get("stats_era_dominator"), string.Format(UILocalization.Get("debug_dominator_info"), dominator.Name, dominator.Energy, dominator.ElementCount), Color.yellow);
                }
                else
                {
                    DrawStatusRow(UILocalization.Get("stats_era_dominator"), UILocalization.Get("stats_chaos_no_master"), Color.gray);
                }

                GUILayout.Space(4f);
                GUILayout.Label(UILocalization.Get("debug_era_history"), GUILayout.MinHeight(DSGUIStylePool.BtnHeight(13, 6f)));
                for (int era = currentEra; era >= Mathf.Max(1, currentEra - 2); era--)
                {
                    var history = RealmJudge.GetEraHistory(era);
                    string eraDisplayName = RealmJudge.GetEraName(era);
                    if (history != null && history.Count > 0)
                    {
                        var lastDom = history[history.Count - 1];
                        DrawStatusRow(string.Format(UILocalization.Get("debug_era_item"), era), string.Format(UILocalization.Get("debug_era_dominator"), lastDom.Name, history.Count), new Color(0.7f, 0.7f, 0.9f));
                    }
                    else
                    {
                        DrawStatusRow(string.Format(UILocalization.Get("debug_era_item"), era), UILocalization.Get("stats_chaos_no_master"), Color.gray);
                    }
                }
            }
            catch (Exception e) { Code.Core.Safe.Report("DebugPanel", e); }

            GUILayout.Space(8f);
            GUILayout.Label(UILocalization.Get("debug_global_pantheon"), GUILayout.MinHeight(DSGUIStylePool.BtnHeight(13, 6f)));
            try
            {
                var gods = TrueGodManager.GetAllTrueGods();
                if (gods != null && gods.Count > 0)
                {
                    foreach (var g in gods)
                    {
                        if (g == null) continue;
                        DrawStatusRow(g.Name, string.Format("{0} · Qi:{1:F0}", g.Race, g.Qi), Color.yellow);
                    }
                }
                else
                {
                    GUILayout.Label("(none)", GUILayout.MinHeight(DSGUIStylePool.BtnHeight(13, 6f)));
                }

                GUILayout.Space(4f);
                if (GUILayout.Button(UILocalization.Get("debug_global_clear"), GUILayout.MinHeight(DSGUIStylePool.BtnHeight(13))))
                {
                    TrueGodManager.ClearAllTrueGods();
                    SetStatus("Pantheon cleared");
                }
            }
            catch (Exception e) { Code.Core.Safe.Report("DebugPanel", e); }

            GUILayout.Space(8f);
            if (GUILayout.Button(UILocalization.Get("stats_export"), GUILayout.MinHeight(DSGUIStylePool.BtnHeight(13))))
            {
                ExportGlobalStats(snap);
                SetStatus(UILocalization.Get("stats_export_done"));
            }
        }

        private void ExportGlobalStats(GlobalStatsSnapshot snap)
        {
            try
            {
                var sb = new System.Text.StringBuilder();
                sb.AppendLine(UILocalization.Get("debug_export_header"));
                sb.AppendLine(string.Format(UILocalization.Get("debug_total_awakened"), snap.TotalAwakened, snap.TotalPopulation, snap.AwakenedRatio * 100f));
                sb.AppendLine(string.Format(UILocalization.Get("debug_total_breakthroughs"), snap.TotalBreakthroughs));
                sb.AppendLine(string.Format(UILocalization.Get("debug_total_awakenings"), snap.TotalAwakenings));
                sb.AppendLine(string.Format(UILocalization.Get("debug_total_disasters"), snap.TotalDisasters));
                sb.AppendLine(string.Format(UILocalization.Get("debug_total_ability_uses"), snap.TotalAbilityUses));
                sb.AppendLine(string.Format(UILocalization.Get("debug_avg_turbulence"), snap.AverageTurbulence));
                sb.AppendLine(string.Format(UILocalization.Get("debug_highest_tier"), snap.HighestTierReached));
                sb.AppendLine(string.Format(UILocalization.Get("debug_total_kills"), snap.TotalKills, snap.TotalAbilityKills));
                sb.AppendLine(string.Format(UILocalization.Get("debug_total_combos"), snap.TotalGeneLinkages));
                int totalGeneUsers = 0;
                foreach (var kv in snap.GeneDistribution) totalGeneUsers += kv.Value;
                sb.AppendLine(string.Format("Gene Users: {0}", totalGeneUsers));
                sb.AppendLine(string.Format(UILocalization.Get("debug_total_sects"), snap.TotalSects));
                sb.AppendLine(string.Format(UILocalization.Get("debug_active_rifts"), snap.ActiveRifts));
                sb.AppendLine(string.Format(UILocalization.Get("debug_barrier_integrity"), snap.BarrierIntegrity));
                sb.AppendLine(string.Format(UILocalization.Get("debug_true_god_count"), snap.TrueGodCount));
                sb.AppendLine(string.Format(UILocalization.Get("debug_current_era_info"), RealmJudge.GetCurrentEra(), RealmJudge.GetEraName(RealmJudge.GetCurrentEra())));
                var dom = RealmJudge.GetCurrentDominator();
                if (dom != null) sb.AppendLine(string.Format(UILocalization.Get("debug_era_dominator_info"), dom.Name, dom.Energy, dom.ElementCount));

                sb.AppendLine(UILocalization.Get("debug_tier_distribution"));
                for (int t = 1; t <= 13; t++)
                {
                    if (snap.TierDistribution[t] > 0)
                        sb.AppendLine(string.Format(UILocalization.Get("debug_tier_item"), t, UILocalization.GetTierName(t), snap.TierDistribution[t]));
                }

                sb.AppendLine(UILocalization.Get("debug_element_distribution"));
                if (snap.GeneDistribution != null)
                {
                    foreach (var kv in snap.GeneDistribution)
                    {
                        var elemInfo = ElementDef.GetById(kv.Key);
                        string name = elemInfo != null ? elemInfo.NameZh : kv.Key;
                        sb.AppendLine($"  {name}: {kv.Value}");
                    }
                }

                sb.AppendLine("==============================================");
                DSDebug.Verbose(sb.ToString());
            }
            catch (Exception e)
            { Code.Core.Safe.Report("DebugPanel", e); }
        }

        private void ExportRawData(Actor actor)
        {
            try
            {
                StringBuilder sb = new StringBuilder();
                sb.AppendLine(string.Format(UILocalization.Get("debug_raw_data_header"), Code.Realm.TitleSuffixManager.GetBaseName(actor), actor.id));
                sb.AppendLine(string.Format(UILocalization.Get("debug_raw_tier"), CultivationData.GetRealmTier(actor)));
                sb.AppendLine(string.Format(UILocalization.Get("debug_raw_energy"), CultivationData.GetEnergy(actor)));
                sb.AppendLine(string.Format(UILocalization.Get("debug_raw_turbulence"), CultivationData.GetTurbulence(actor)));
                sb.AppendLine(string.Format(UILocalization.Get("debug_raw_affinity"), ""));
                sb.AppendLine(string.Format(UILocalization.Get("debug_raw_sect"), CultivationData.GetSectId(actor)));
                sb.AppendLine(string.Format(UILocalization.Get("debug_raw_sect_rank"), CultivationData.GetSectRank(actor)));
                sb.AppendLine(string.Format(UILocalization.Get("debug_raw_anchor"), CultivationData.GetAnchorMind(actor)));
                sb.AppendLine(string.Format(UILocalization.Get("debug_raw_enlightenment"), CultivationData.GetEnlightenmentExp(actor)));
                sb.AppendLine(string.Format(UILocalization.Get("debug_raw_enlightenment_duration"), CultivationData.GetEnlightenmentDuration(actor)));

                sb.AppendLine(UILocalization.Get("debug_mod_traits"));
                if (actor.traits != null)
                {
                    foreach (ActorTrait trait in actor.traits)
                        if (trait != null && trait.id != null && trait.id.StartsWith("ds_"))
                            sb.AppendLine($"  {trait.id}");
                }

                DSDebug.Verbose(sb.ToString());
            }
            catch (Exception e)
            { Code.Core.Safe.Report("DebugPanel", e); }
        }
    }
}
