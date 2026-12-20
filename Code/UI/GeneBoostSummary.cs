
using System;
using System.Collections.Generic;
using UnityEngine;
using Code.Core;
using Code.Data;
using Code.Realm;

namespace Code.UI
{
    public static class GeneBoostSummary
    {
        public struct BoostLine
        {
            public string Label;
            public string Value;
            public bool Active;
        }

        private static readonly string[] BoostKeys = { "health", "damage", "speed", "mana", "stamina", "intelligence", "armor", "warfare" };
        private static readonly string[] LinkKeys = { "damage", "health", "speed", "armor", "mana" };
        private static readonly string[] CoreStatIds = { "damage", "armor", "health", "attack_speed", "range", "speed" };
        private static readonly string[] CoreStatKeys = { "boost_en_dmg", "boost_en_armor", "boost_en_hp", "boost_en_atkspd", "boost_en_range", "boost_en_speed" };

        private static List<BoostLine> TrySummarizeStats(Actor actor)
        {
            try
            {
                if (actor.stats == null) return null;
                var list = new List<BoostLine>();
                for (int i = 0; i < CoreStatIds.Length; i++)
                {
                    float v;
                    try { v = actor.stats[CoreStatIds[i]]; }
                    catch (System.Exception __safeEx) { Code.Core.Safe.Report("GeneBoostSummary", __safeEx); continue; }
                    if (float.IsNaN(v) || float.IsInfinity(v)) continue;
                    list.Add(new BoostLine
                    {
                        Label = StripSource(UILocalization.Get(CoreStatKeys[i])),
                        Value = v.ToString("0.#"),
                        Active = true
                    });
                }
                return list.Count > 0 ? list : null;
            }
            catch (System.Exception __safeEx) { Code.Core.Safe.Report("GeneBoostSummary", __safeEx); return null; }
        }

        public static List<BoostLine> Summarize(Actor actor)
        {
            var lines = new List<BoostLine>();
            if (actor == null) return lines;
            bool en = UILocalization.IsEnglishUI;

            AddPct(lines, en ? "Gene: ATK" : UILocalization.Get("boost_gene_atk"),
                GeneExpressionSystem.GetIndividualEffectSum(actor, GeneEffectType.AttackBonus));
            AddPct(lines, en ? "Gene: DEF" : UILocalization.Get("boost_gene_def"),
                GeneExpressionSystem.GetIndividualEffectSum(actor, GeneEffectType.DefenseBonus));
            AddPct(lines, en ? "Gene: SPD" : UILocalization.Get("boost_gene_spd"),
                GeneExpressionSystem.GetIndividualEffectSum(actor, GeneEffectType.SpeedBonus));
            AddPct(lines, en ? "Gene: HP" : UILocalization.Get("boost_gene_hp"),
                GeneExpressionSystem.GetIndividualEffectSum(actor, GeneEffectType.HealthBonus));
            AddPct(lines, en ? "Gene: Energy Max" : UILocalization.Get("boost_gene_enmax"),
                GeneExpressionSystem.GetIndividualEffectSum(actor, GeneEffectType.EnergyMaxBonus));

            float atkSpd = Code.Core.AttackSpeedUtil.GetGenePercentBonus(GeneEnergyCalculator.GetAttackSpeedBonus(actor));
            float rng = Mathf.Min(0.3f, GeneEnergyCalculator.GetRangeBonus(actor) * 0.05f);
            float spd = Mathf.Min(0.3f, GeneEnergyCalculator.GetSpeedBonus(actor) * 0.05f);
            AddPct(lines, en ? "Energy: AtkSpd" : UILocalization.Get("boost_en_atkspd"), atkSpd);
            AddPct(lines, en ? "Energy: Range" : UILocalization.Get("boost_en_range"), rng);
            AddPct(lines, en ? "Energy: Speed" : UILocalization.Get("boost_en_speed"), spd);
            AddPct(lines, en ? "Energy: DMG" : UILocalization.Get("boost_en_dmg"), GeneEnergyCalculator.GetDamageBonus(actor));
            AddPct(lines, en ? "Energy: HP" : UILocalization.Get("boost_en_hp"), GeneEnergyCalculator.GetHealthBonus(actor));
            AddPct(lines, en ? "Energy: Armor" : UILocalization.Get("boost_en_armor"), GeneEnergyCalculator.GetArmorBonus(actor));

            var data = ActorDataAccessor.GetData(actor);
            if (data != null && data.custom_data_float != null)
            {
                for (int i = 0; i < BoostKeys.Length; i++)
                {
                    if (data.custom_data_float.TryGetValue("ds_boost_" + BoostKeys[i], out float bv) && bv > 0f)
                    {
                        AddValue(lines, (en ? "Synergy: " : UILocalization.Get("boost_synergy")) + BoostKeys[i], bv);
                    }
                }

                float all = 0f;
                data.custom_data_float.TryGetValue("ds_link_all", out all);
                for (int i = 0; i < LinkKeys.Length; i++)
                {
                    float link = 0f;
                    data.custom_data_float.TryGetValue("ds_link_" + LinkKeys[i], out link);
                    float total = link + all;
                    if (total > 0f) AddPct(lines, (en ? "Link: " : UILocalization.Get("boost_link")) + LinkKeys[i], total);
                }
            }

            return lines;
        }

        private static string StripSource(string label)
        {
            if (string.IsNullOrEmpty(label)) return label;
            int i = label.LastIndexOf(':');
            int j = label.LastIndexOf('：');
            int k = Mathf.Max(i, j);
            return k >= 0 && k + 1 < label.Length ? label.Substring(k + 1).Trim() : label;
        }

        private static void AddPct(List<BoostLine> lines, string label, float value)
        {
            if (value <= 0.0005f) return;
            lines.Add(new BoostLine { Label = StripSource(label), Value = "+" + (value * 100f).ToString("0.#"), Active = true });
        }

        private static void AddValue(List<BoostLine> lines, string label, float value)
        {
            if (value <= 0.0005f) return;
            lines.Add(new BoostLine { Label = StripSource(label), Value = "+" + value.ToString("0.#"), Active = true });
        }

        public static void Draw(Actor actor)
        {
            if (actor == null) return;
            bool en = UILocalization.IsEnglishUI;

            var lines = Summarize(actor);
            if (lines.Count == 0)
            {
                GUI.color = new Color(0.5f, 0.5f, 0.5f);
                GUILayout.Label(en ? "No active gene boosts (awaken first)" : UILocalization.Get("boost_none"), DSGUIStylePool.Label(9));
                GUI.color = Color.white;
                return;
            }

            Rect sepRect = GUILayoutUtility.GetRect(1f, 1f, (GUILayoutOption[])(object)new GUILayoutOption[1] { GUILayout.ExpandWidth(true) });
            GUI.DrawTexture(sepRect, Texture2D.whiteTexture);
            GUILayout.Space(6f);
            int show = Mathf.Min(14, lines.Count);
            for (int i = 0; i < show; i++)
            {
                var line = lines[i];
                GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
                GUI.color = new Color(0.8f, 0.85f, 0.9f);
                GUILayout.Label(line.Label, DSGUIStylePool.Label(9), (GUILayoutOption[])(object)new GUILayoutOption[1] { GUILayout.ExpandWidth(true) });
                GUI.color = new Color(0.9f, 0.75f, 0.4f);
                GUILayout.Label(line.Value, DSGUIStylePool.Label(Code.Core.GeneCultivationConfig.ScaleFont(9), FontStyle.Bold, true), (GUILayoutOption[])(object)new GUILayoutOption[2] { GUILayout.MinWidth(70f), GUILayout.ExpandWidth(true) });
                GUI.color = Color.white;
                GUILayout.EndHorizontal();
            }
            if (lines.Count > show)
            {
                GUI.color = new Color(0.5f, 0.55f, 0.5f);
                GUILayout.Label(en ? "+" + (lines.Count - show) + " more" : "+" + (lines.Count - show) + UILocalization.Get("boost_more"), DSGUIStylePool.Label(8));
                GUI.color = Color.white;
            }
        }
    }
}
