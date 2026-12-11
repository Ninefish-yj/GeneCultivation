namespace Code.Realm.AbilityCodex
{
    /// <summary>
    /// 境界档 → 领域视觉规格段号的纯阈值映射（不依赖 Actor / UnityEngine，便于单测）。
    /// 分界复用 <see cref="Code.Combat.Moves.UltimateMechanic.BandOf"/>，与终极技档位、描边分档一致：
    /// 档1（6–8 初成）→ 段1；档2（9–10 进阶）→ 段2；档3（11–12 登神·真神）→ 段3；
    /// 档4（13 超神）→ 段3 封顶（现有规格仅三套，无第四套）；未达领域境界兜底段1。
    /// </summary>
    internal static class DomainBandStage
    {
        /// <summary>按境界阶返回既有三段特效规格的段号（1/2/3）。</summary>
        internal static int Of(int pTier)
        {
            int band = Code.Combat.Moves.UltimateMechanic.BandOf(pTier);
            if (band >= 3) return 3;
            if (band == 2) return 2;
            return 1;
        }
    }
}
