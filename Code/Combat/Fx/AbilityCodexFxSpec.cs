// ============================================================
// 文件: AbilityCodexFxSpec.cs
// 职责: 二/三段演出参数表与查询。一段返回 null，走原有逻辑（零回归）。
// ============================================================

using System.Collections.Generic;
using UnityEngine;

namespace Code.Combat.Fx
{
    internal sealed class CodexStageFx
    {
        internal readonly string EntryId;
        internal readonly int Stage;
        internal readonly string Art;
        internal readonly string SubArt;
        internal readonly float Scale;
        internal readonly float TimeMult;
        internal readonly uint Rgb;
        internal readonly string[] AddArt;
        internal readonly bool Capped;

        internal CodexStageFx(string pEntryId, int pStage, string pArt, string pSubArt,
            float pScale, float pTimeMult, uint pRgb, string pAddArt, bool pCapped)
        {
            EntryId = pEntryId;
            Stage = pStage;
            Art = pArt;
            SubArt = pSubArt;
            Scale = pScale;
            TimeMult = pTimeMult;
            Rgb = pRgb;
            AddArt = string.IsNullOrEmpty(pAddArt) ? new string[0] : pAddArt.Split('|');
            Capped = pCapped;
        }

        internal Color Tint
        {
            get
            {
                return new Color(((Rgb >> 16) & 255) / 255f, ((Rgb >> 8) & 255) / 255f, (Rgb & 255) / 255f, 1f);
            }
        }
    }

    internal static class AbilityCodexFxSpecs
    {
        private static readonly Dictionary<string, CodexStageFx[]> ByEntry =
            new Dictionary<string, CodexStageFx[]>(396);

        static AbilityCodexFxSpecs()
        {
            Add(AbilityCodexFxSpecData.Element);
            Add(AbilityCodexFxSpecData.Beast);
            Add(AbilityCodexFxSpecData.Body);
            Add(AbilityCodexFxSpecData.Perception);
            Add(AbilityCodexFxSpecData.Mind);
            Add(AbilityCodexFxSpecData.Space);
            Add(AbilityCodexFxSpecData.Time);
            Add(AbilityCodexFxSpecData.Life);
            Add(AbilityCodexFxSpecData.Death);
            Add(AbilityCodexFxSpecData.Fate);
            Add(AbilityCodexFxSpecData.Machine);
            Add(AbilityCodexFxSpecData.Concept);
        }

        /// <summary>取二/三段演出参数；一段或数据缺失返回 null。</summary>
        internal static CodexStageFx Of(string pEntryId, int pStage)
        {
            if (string.IsNullOrEmpty(pEntryId) || pStage < 2) return null;
            CodexStageFx[] stages;
            if (!ByEntry.TryGetValue(pEntryId, out stages)) return null;
            int index = pStage - 2;
            return index >= 0 && index < stages.Length ? stages[index] : null;
        }

        private static void Add(CodexStageFx[] pItems)
        {
            if (pItems == null) return;
            for (int i = 0; i < pItems.Length; i++)
            {
                CodexStageFx fx = pItems[i];
                if (fx == null || string.IsNullOrEmpty(fx.EntryId)) continue;
                CodexStageFx[] stages;
                if (!ByEntry.TryGetValue(fx.EntryId, out stages))
                {
                    stages = new CodexStageFx[2];
                    ByEntry[fx.EntryId] = stages;
                }
                int index = fx.Stage - 2;
                if (index >= 0 && index < stages.Length) stages[index] = fx;
            }
        }
    }
}
