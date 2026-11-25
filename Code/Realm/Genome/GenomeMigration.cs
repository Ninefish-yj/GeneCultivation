// ============================================================
// 文件: GenomeMigration.cs
// 模组: 基因修炼 (GeneCultivation)
// 职责: 旧格式 → 新格式迁移（幂等 + 版本标记 + 旧键保留）
//
// 旧数据（v0.22.1 修正——业务源与图谱源合并，见下）：
//   - ds_elem_unlocked（K_ELEMENTS_UNLOCKED）：【业务真实源】已激活基因 id（觉醒/突变/登神/图谱窗口写）
//   - ds_gene_unlocked（K_GENE_UNLOCKED）：【图谱兜底源】基因图谱节点解锁记录（年度图谱检查写，与元素源独立不同步）
//   - gene_expr_{id}（K_GENE_EXPR_PREFIX）：每个基因的表达层级（0-5，两源共用，按 id 读写）
//
// 迁移版本：
//   v1/v2（v0.22.x）：12 位点 medium 染色体，填满开下一条（最多 8 条）——已废弃
//   v3（v0.26.7）：改为原版染色体型别固定承载（GenomeLayout）：
//       本质组 → chromosome_medium（24 位点），次本质组 → chromosome_small（18 位点）
//       位点 = 基因 Period - 1；旧档已填基因按 id 重新落位，表达层级沿用（旧位点优先，回退旧键）
//   v4（#285）：机制基因下线——清洗解锁串与染色体位点残留的 gene_mech_* id（GetById 返回 null 即剔除）
//
// 迁移原则：只保留仍有效的基因 id（旧 gene_* 作废于 v0.26.0，GetById 返回 null 直接丢弃）；
//   迁移后写 gc_genome_version，旧键保留（只读兼容回滚，不删）
// 时机：单位首次访问时惰性迁移（§5.1：绝不在加载全图时全量迁移）
// ============================================================

using System.Collections.Generic;
using Code.Data;

namespace Code.Realm.Genome
{
    /// <summary>旧档迁移（幂等：version == 当前版本直接返回）</summary>
    public static class GenomeMigration
    {
        public static void Migrate(Actor actor)
        {
            if (actor == null) return;
            var data = ActorDataAccessor.GetData(actor);
            if (data == null || data.custom_data_string == null) return;

            // 幂等：已迁移到当前版本则跳过
            string existing = null;
            data.custom_data_string.TryGetValue(GenomeData.GC_GENOME_VERSION, out existing);
            if (!string.IsNullOrEmpty(existing) && existing == GenomeData.CURRENT_VERSION) return;

            // ⓪ C2 旧档清洗：先剔除业务源/图谱源解锁串中已下线的 gene_mech_*（及作废 id），
            // 后续落位只保留定义表仍存在的 id；染色体位点残留随 ③ 重建布局一并丢弃。
            CultivationData.PurgeUnlockedMissingGenes(actor);

            // ① 旧档已填位点（直接解码，避开 GetChromosomes 的递归迁移）
            var oldLevels = new Dictionary<string, int>();
            string rawOld;
            if (data.custom_data_string.TryGetValue(GenomeData.GC_GENOME, out rawOld) && !string.IsNullOrEmpty(rawOld))
            {
                foreach (var chrom in GenomeCodec.DecodeNucleus(rawOld))
                {
                    if (chrom == null) continue;
                    foreach (var slot in chrom.Loci)
                    {
                        if (slot.IsEmpty || oldLevels.ContainsKey(slot.GeneId)) continue;
                        oldLevels[slot.GeneId] = slot.ExprLevel;
                    }
                }
            }

            // ② 待落位基因：位点基因 + 激活基因（业务源 + 图谱源），只保留仍有效的 id
            var geneIds = new List<string>();
            var seen = new HashSet<string>();
            foreach (var id in oldLevels.Keys)
                if (ElementDef.GetById(id) != null && seen.Add(id)) geneIds.Add(id);
            foreach (var id in MergeUnlockedGenes(actor))
                if (ElementDef.GetById(id) != null && seen.Add(id)) geneIds.Add(id);

            // ③ 规范布局落位（本质条 / 机制条各自按 Period 归位，占位冲突则顺延到本组空位）
            var chromosomes = GenomeLayout.BuildFor(actor);   // v0.39.44：优先按亚种染色体结构建布局
            foreach (var id in geneIds)
            {
                var info = ElementDef.GetById(id);
                var carrier = GenomeLayout.FindCarrier(chromosomes, GenomeLayout.TypeCodeOfGroup(info.Group));
                if (carrier == null) continue;
                PlaceGene(actor, carrier, info, id, oldLevels);
            }

            // 写新格式 + 版本标记
            GenomeData.SaveChromosomes(actor, chromosomes);
            GenomeData.SaveMeta(actor, GenomeCodec.GenomeMeta.Default());
            data.custom_data_string[GenomeData.GC_GENOME_VERSION] = GenomeData.CURRENT_VERSION;

            // 旧键保留不删（§5.1：只读兼容回滚）
            Code.Core.DSDebug.Verbose("[Genome] 旧档迁移完成 " + actor.getName() +
                                      " 落位基因=" + geneIds.Count +
                                      " 写入版本=" + GenomeData.CURRENT_VERSION);
        }

        /// <summary>落位（v0.26.23：位点随机，不再按 Period 固定槽位）——在承载条空位里等概率抽一个</summary>
        private static void PlaceGene(Actor actor, GenomeChromosome carrier, ElementDef.ElementInfo info,
                                      string geneId, Dictionary<string, int> oldLevels)
        {
            int level;
            if (!oldLevels.TryGetValue(geneId, out level)) level = CultivationData.GetGeneExpressionLevel(actor, geneId);
            // v0.26.21：旧位点若存的是 0（沉默），迁移成默认表达层级——0 会让加成乘率为 0
            if (level <= 0) level = GenomeDef.DefaultMountExpressionLevel;

            var free = new List<int>();
            for (int i = 0; i < carrier.Loci.Count; i++)
            {
                if (carrier.Loci[i].IsEmpty) free.Add(i);
            }
            if (free.Count == 0)
            {
                // 本组位点已满 → 丢弃（不无限扩容，保持原版染色体容量）
                Code.Core.DSDebug.Warning("[Genome] 承载位点已满，基因未落位: " + geneId);
                return;
            }
            int index = free[UnityEngine.Random.Range(0, free.Count)];
            carrier.Loci[index] = new LocusSlot(geneId, level);
        }

        /// <summary>
        /// 合并业务激活源与图谱解锁源（去重保序）：
        /// 业务真实数据在 ds_elem_unlocked（GetUnlockedElements），图谱记录在 ds_gene_unlocked（GetUnlockedGenes），
        /// 两套独立不同步，任一有值都应收录，避免基因丢失。
        /// </summary>
        private static List<string> MergeUnlockedGenes(Actor actor)
        {
            var merged = new List<string>();
            var seen = new HashSet<string>();

            List<string> biz = CultivationData.GetUnlockedElements(actor);
            List<string> graph = CultivationData.GetUnlockedGenes(actor);

            if (biz != null)
                foreach (var id in biz)
                    if (!string.IsNullOrEmpty(id) && seen.Add(id)) merged.Add(id);

            if (graph != null)
                foreach (var id in graph)
                    if (!string.IsNullOrEmpty(id) && seen.Add(id)) merged.Add(id);

            return merged;
        }
    }
}
