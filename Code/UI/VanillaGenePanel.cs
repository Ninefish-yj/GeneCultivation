
using System;
using System.Collections.Generic;
using UnityEngine;
using Code.Realm.Prototype;

namespace Code.UI
{
    public static class VanillaGenePanel
    {
        public static bool DrawSourceLine(Actor actor)
        {
            var contributions = GeneContributionCollector.Collect(actor);
            bool en = UILocalization.CurrentLanguage == "en";
            if (contributions == null || contributions.Count == 0)
            {
                GUI.color = new Color(0.5f, 0.5f, 0.5f);
                GUILayout.Label(en ? "No vanilla genes on subspecies" : UILocalization.Get("bridge_no_genes"), DSGUIStylePool.Label(9, FontStyle.Normal, true));
                GUI.color = Color.white;
                return false;
            }

            string topTags = GeneContributionCollector.TopTagsSummary(contributions);
            GUI.color = new Color(0.6f, 0.85f, 0.75f);
            GUILayout.Label(en
                ? "Vanilla genes: " + contributions.Count + "  ->  " + topTags
                : string.Format(UILocalization.Get("bridge_source_line"), contributions.Count, topTags),
                DSGUIStylePool.Label(9, FontStyle.Normal, true));
            GUI.color = Color.white;
            return true;
        }
    }
}
