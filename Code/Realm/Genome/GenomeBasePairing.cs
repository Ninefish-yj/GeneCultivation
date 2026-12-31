using System;
using System.Collections.Generic;

namespace Code.Realm.Genome
{
    /// <summary>原版基因四向边界碱基；AlwaysMatch 对应原版 synergy_sides_always（恒匹配）。</summary>
    public struct GeneBoundary
    {
        public char Left;
        public char Right;
        public char Up;
        public char Down;
        public bool AlwaysMatch;
        public bool IsBad;

        public GeneBoundary(char left, char right, char up, char down, bool alwaysMatch = false, bool isBad = false)
        {
            Left = left;
            Right = right;
            Up = up;
            Down = down;
            AlwaysMatch = alwaysMatch;
            IsBad = isBad;
        }

        public static GeneBoundary Wildcard()
        {
            return new GeneBoundary('\0', '\0', '\0', '\0', true);
        }

        public static bool IsBase(char c)
        {
            return c == 'A' || c == 'C' || c == 'G' || c == 'T';
        }
    }

    /// <summary>碱基配对进度：n/m = 已正确配对的相邻基因对数 / 相邻基因对总数。</summary>
    public struct BasePairingProgress
    {
        public int RequiredLoci;
        public int FilledLoci;
        public int TotalPairs;
        public int MatchedPairs;

        public bool AllFilled
        {
            get { return RequiredLoci > 0 && FilledLoci >= RequiredLoci; }
        }

        public bool IsPerfect
        {
            get { return AllFilled && MatchedPairs >= TotalPairs; }
        }
    }

    /// <summary>
    /// 完美生命「碱基对正确配对」纯规则：
    /// - 每条染色体按原版 6 列网格（index = x + y * 6）独立判定，不跨染色体配对；
    /// - 虚空位（VoidIndices）与原版扩增位（AmplifierIndices，不可放置基因）不参与；
    /// - 其余位点必须全部放置基因，且每对相邻非特殊位点的四向接边碱基一致：
    ///   水平 左基因.right == 右基因.left；垂直 上基因.down == 下基因.up；
    /// - 基因 AlwaysMatch（原版 synergy_sides_always，目前仅 gene_super_source）恒匹配，不参与失配；
    /// - 任一非虚空位点空缺或任一相邻接边不匹配 → 不达标。
    /// </summary>
    public static class GenomeBasePairing
    {
        public const int Columns = GenomeDef.LociColumns;

        public static BasePairingProgress Evaluate(IReadOnlyList<GenomeChromosome> chromosomes,
            Func<string, GeneBoundary?> pBoundaryResolver)
        {
            var progress = new BasePairingProgress();
            if (chromosomes == null) return progress;

            for (int c = 0; c < chromosomes.Count; c++)
            {
                var chromosome = chromosomes[c];
                if (chromosome == null || chromosome.Loci == null) continue;
                int lociCount = chromosome.Loci.Count;

                for (int i = 0; i < lociCount; i++)
                {
                    if (IsExcluded(chromosome, i)) continue;
                    progress.RequiredLoci++;
                    if (!chromosome.Loci[i].IsEmpty) progress.FilledLoci++;
                }

                for (int i = 0; i < lociCount; i++)
                {
                    if (IsExcluded(chromosome, i)) continue;
                    int x = i % Columns;
                    if (x < Columns - 1 && i + 1 < lociCount)
                        EvaluatePair(chromosome, i, i + 1, false, pBoundaryResolver, ref progress);
                    if (i + Columns < lociCount)
                        EvaluatePair(chromosome, i, i + Columns, true, pBoundaryResolver, ref progress);
                }
            }
            return progress;
        }

        /// <summary>
        /// 原版满协同（hasFullSynergyAt）纯规则（单条染色体独立判定，6 列网格）：
        /// - 当前位必须是普通非空位；当前/邻居坏基因取消满协同；
        /// - 四邻全为虚空位（无可连接邻居）→ 否；
        /// - 每方向：越界（边缘 bound）算满足；扩增位算强制满足；邻居 super（AlwaysMatch）算强制满足；
        ///   虚空位或空位断开不算满足；其余要求相邻基因非空且该方向边界碱基相等
        ///   （左：当前.Left==邻居.Right；右：当前.Right==邻居.Left；上：当前.Up==邻居.Down；下：当前.Down==邻居.Up）；
        /// - 四方向都满足才返回 true。当前基因 AlwaysMatch（超能基因）由 GetContributionMultiplier 保证不翻倍。
        /// </summary>
        public static bool IsFullSynergy(GenomeChromosome pChromosome, int pLocusIndex,
            Func<string, GeneBoundary?> pBoundaryResolver)
        {
            if (pChromosome == null || pChromosome.Loci == null) return false;
            if (pLocusIndex < 0 || pLocusIndex >= pChromosome.Loci.Count) return false;
            if (IsExcluded(pChromosome, pLocusIndex)) return false;
            var currentSlot = pChromosome.Loci[pLocusIndex];
            if (currentSlot.IsEmpty) return false;
            if (pBoundaryResolver == null) return false;
            var currentBoundary = pBoundaryResolver(currentSlot.GeneId);
            if (!currentBoundary.HasValue || currentBoundary.Value.IsBad) return false;

            int lociCount = pChromosome.Loci.Count;
            int x = pLocusIndex % Columns;
            int y = pLocusIndex / Columns;
            int validNeighbors = 0;
            int voidNeighbors = 0;
            for (int d = 0; d < 4; d++)
            {
                int nx = x + DirectionX(d), ny = y + DirectionY(d);
                if (!IsValidCell(pChromosome, nx, ny, lociCount)) continue;
                validNeighbors++;
                int ni = ny * Columns + nx;
                if (IsVoid(pChromosome, ni)) voidNeighbors++;
            }
            if (validNeighbors == 0 || voidNeighbors == validNeighbors) return false;

            for (int d = 0; d < 4; d++)
            {
                int nx = x + DirectionX(d), ny = y + DirectionY(d);
                if (!IsValidCell(pChromosome, nx, ny, lociCount)) continue; // 越界边缘算满足
                int ni = ny * Columns + nx;
                if (IsAmplifier(pChromosome, ni)) continue; // 扩增位强制满足
                if (IsVoid(pChromosome, ni)) return false;   // 虚空位断开
                var neighborSlot = pChromosome.Loci[ni];
                if (neighborSlot.IsEmpty) return false;      // 空位断开
                var neighbor = pBoundaryResolver(neighborSlot.GeneId);
                if (!neighbor.HasValue || neighbor.Value.IsBad) return false;
                if (currentBoundary.Value.AlwaysMatch || neighbor.Value.AlwaysMatch) continue;
                if (!SidesMatch(currentBoundary.Value, neighbor.Value, d)) return false;
            }
            return true;
        }

        /// <summary>单基因属性贡献倍率：普通位点满协同 ×2；超能基因（AlwaysMatch）不翻倍；其余 ×1。</summary>
        public static float GetContributionMultiplier(GenomeChromosome pChromosome, int pLocusIndex,
            Func<string, GeneBoundary?> pBoundaryResolver)
        {
            if (pChromosome == null || pChromosome.Loci == null) return 1f;
            if (pLocusIndex < 0 || pLocusIndex >= pChromosome.Loci.Count) return 1f;
            if (IsExcluded(pChromosome, pLocusIndex)) return 1f;
            var slot = pChromosome.Loci[pLocusIndex];
            if (slot.IsEmpty) return 1f;
            var boundary = pBoundaryResolver != null ? pBoundaryResolver(slot.GeneId) : null;
            if (!boundary.HasValue) return 1f;
            if (boundary.Value.AlwaysMatch) return 1f;
            return IsFullSynergy(pChromosome, pLocusIndex, pBoundaryResolver) ? 2f : 1f;
        }

        private static int DirectionX(int pDirection)
        {
            switch (pDirection) { case 2: return -1; case 3: return 1; default: return 0; }
        }

        private static int DirectionY(int pDirection)
        {
            switch (pDirection) { case 0: return -1; case 1: return 1; default: return 0; }
        }

        private static bool IsValidCell(GenomeChromosome pChromosome, int pX, int pY, int pLociCount)
        {
            if (pX < 0 || pX >= Columns || pY < 0) return false;
            int index = pY * Columns + pX;
            return index >= 0 && index < pLociCount;
        }

        private static bool IsVoid(GenomeChromosome pChromosome, int pIndex)
        {
            return pChromosome.VoidIndices != null && pChromosome.VoidIndices.Contains(pIndex);
        }

        private static bool IsAmplifier(GenomeChromosome pChromosome, int pIndex)
        {
            return pChromosome.AmplifierIndices != null && pChromosome.AmplifierIndices.Contains(pIndex);
        }

        private static bool SidesMatch(GeneBoundary pCurrent, GeneBoundary pNeighbor, int pDirection)
        {
            // 0=Up 1=Down 2=Left 3=Right
            switch (pDirection)
            {
                case 0: return GeneBoundary.IsBase(pCurrent.Up) && pCurrent.Up == pNeighbor.Down;
                case 1: return GeneBoundary.IsBase(pCurrent.Down) && pCurrent.Down == pNeighbor.Up;
                case 2: return GeneBoundary.IsBase(pCurrent.Left) && pCurrent.Left == pNeighbor.Right;
                default: return GeneBoundary.IsBase(pCurrent.Right) && pCurrent.Right == pNeighbor.Left;
            }
        }

        public static string FormatProgress(BasePairingProgress pProgress)
        {
            return pProgress.MatchedPairs + "/" + pProgress.TotalPairs;
        }

        public static bool IsExcluded(GenomeChromosome pChromosome, int pLocusIndex)
        {
            if (pChromosome == null || pLocusIndex < 0) return true;
            if (pChromosome.VoidIndices != null && pChromosome.VoidIndices.Contains(pLocusIndex)) return true;
            if (pChromosome.AmplifierIndices != null && pChromosome.AmplifierIndices.Contains(pLocusIndex)) return true;
            return false;
        }

        private static void EvaluatePair(GenomeChromosome pChromosome, int pLeftOrUp, int pRightOrDown,
            bool pVertical, Func<string, GeneBoundary?> pBoundaryResolver, ref BasePairingProgress pProgress)
        {
            if (IsExcluded(pChromosome, pRightOrDown)) return;
            var a = pChromosome.Loci[pLeftOrUp];
            var b = pChromosome.Loci[pRightOrDown];
            pProgress.TotalPairs++;
            if (a.IsEmpty || b.IsEmpty) return;

            if (pBoundaryResolver == null) return;
            GeneBoundary? ba = pBoundaryResolver(a.GeneId);
            GeneBoundary? bb = pBoundaryResolver(b.GeneId);
            if (!ba.HasValue || !bb.HasValue) return;

            GeneBoundary left = ba.Value;
            GeneBoundary right = bb.Value;
            if (left.AlwaysMatch || right.AlwaysMatch)
            {
                pProgress.MatchedPairs++;
                return;
            }

            bool matched = pVertical
                ? GeneBoundary.IsBase(left.Down) && left.Down == right.Up
                : GeneBoundary.IsBase(left.Right) && left.Right == right.Left;
            if (matched) pProgress.MatchedPairs++;
        }
    }
}
