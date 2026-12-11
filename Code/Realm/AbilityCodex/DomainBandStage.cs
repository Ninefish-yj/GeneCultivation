namespace Code.Realm.AbilityCodex
{
    /// <summary>
    /// 境界档 → 领域视觉规格段号的纯阈值映射（不依赖 Actor / UnityEngine，便于单测）。
    /// 领域资格只看境界：<see cref="MinRealmTier"/> 阶以下不构成领域，返回 0（无规格段），
    /// 不会套任何领域特效。分界复用 <see cref="Code.Combat.Moves.UltimateMechanic.BandOf"/>，
    /// 与终极技档位、描边分档一致：档1（6–8 初成）→ 段1；档2（9–10 进阶）→ 段2；
    /// 档3（11–12 登神·真神）→ 段3；档4（13 超神）→ 段3 封顶（现有规格仅三套，无第四套）。
    /// </summary>
    internal static class DomainBandStage
    {
        /// <summary>拥有领域的最低境界阶；与 <see cref="AbilityDomainRules.MinRealmTier"/> 同源。</summary>
        private const int MinRealmTier = 6;

        /// <summary>按境界阶返回领域规格段号（1/2/3）；未达领域境界返回 0（无领域规格）。</summary>
        internal static int Of(int pTier)
        {
            if (pTier < MinRealmTier) return 0;
            int band = Code.Combat.Moves.UltimateMechanic.BandOf(pTier);
            if (band >= 3) return 3;
            if (band == 2) return 2;
            return 1;
        }
    }
}
