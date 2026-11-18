// ============================================================
// 文件: GeneTooltipSafetyPatch.cs
// 模组: 基因修炼 (GeneCultivation)
// 职责: v0.26.9 —— 修 Chromosome.getNotConnectedText 的越界崩溃（Player.log 实测）
//
// 现场（Player.log）：
//   ArgumentOutOfRangeException: Index was out of range
//     at System.Text.StringBuilder.set_Chars
//     at StringBuilderPool.set_Item
//     at Chromosome.getNotConnectedText(char pChar, double pTime)
//     at Chromosome.getSynergyTooltipText(int pLocusIndex)
//     at TooltipLibrary.showGeneDNASequence(...)
//
// 原版实现（Chromosome.cs:718）：
//   string name = NucleobaseHelper.getFullNucleobaseName(pChar);   // 非 A/C/G/T → getText("") = ""
//   int index = (int)((pTime + pChar * 100) * 8.0 % name.Length);  // % 0 → NaN → (int)NaN = 越界值
//   builder[index] = '?';                                          // → ArgumentOutOfRangeException
// 触发条件：位点基因的 genetic_code_* 为空字符——原版「empty / bad / temp」等
//   非核酸基因从不生成 DNA 码（GeneLibrary.regenerateBasicDNACodesWithLifeSeed 会跳过
//   show_genepool_nucleobases=false 的基因）。模组染色体的空位点正是 empty 基因，
//   因此基因页签里把鼠标移到空位点，tooltip 每帧刷一次异常。
//
// 处理：只拦"非 A/C/G/T"的调用，返回占位串；合法基因一律走原版（观感/数值零改动）。
// ============================================================

using HarmonyLib;

namespace Code.Realm.Genome
{
    /// <summary>空/非法遗传码的 DNA 连接文本兜底（防原版 %0 → NaN → StringBuilder 越界）</summary>
    [HarmonyPatch(typeof(Chromosome), "getNotConnectedText")]
    public static class ChromosomeNotConnectedTextPatch
    {
        /// <summary>非法遗传码占位（与原版「未连接」灰字同款）</summary>
        private const string Placeholder = "<color=#444444>???????</color>";

        // 形参名必须与原版一致（pChar / pTime），否则 Harmony 抛 IL Compile Error（v0.26.4 事故）
        private static bool Prefix(char pChar, ref string __result)
        {
            if (pChar == 'A' || pChar == 'C' || pChar == 'G' || pChar == 'T') return true;
            __result = Placeholder;
            return false;
        }
    }
}
