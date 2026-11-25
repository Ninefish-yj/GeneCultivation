// ============================================================
// v0.43.0: 基因元素伤害联动
//   核心思路：攻击者的主元素 = 他身上最强的本质基因系
//   这个系的基因等级越高，所有攻击的伤害就越高
//   → 玩家玩火系 build 就全堆火基因，伤害拉满
//   → 基因不再是无关痛痒的小补丁，而是build核心
//
//   伤害倍率公式：
//     Ⅰ级基因 → +10% 伤害
//     Ⅱ级基因 → +25% 伤害
//     Ⅲ级基因 → +45% 伤害
//     Ⅳ级基因 → +80% 伤害
//     Ⅴ级基因 → +115% 伤害
//     Ⅵ级基因 → +160% 伤害
//
//   缓存：和 ElementTraceFx 一样按单位缓存 2 秒，避免每次命中都遍历基因
// ============================================================

using System.Collections.Generic;
using UnityEngine;
using Code.Data;
using Code.Combat.Fx;

namespace Code.Realm.Genome
{
    public static class GeneElementSynergy
    {
        // 元素系 → 伤害加成（按最高基因等级，Ⅰ..Ⅵ 平滑外推）
        private static float LevelToDamageBonus(int level)
        {
            switch (level)
            {
                case 1: return 0.10f;  // +10%
                case 2: return 0.25f;  // +25%
                case 3: return 0.45f;  // +45%
                case 4: return 0.80f;  // +80%
                case 5: return 1.15f;  // +115%
                case 6: return 1.60f;  // +160%
                default: return 0f;
            }
        }

        // 按单位缓存（2秒TTL，和 ElementTraceFx 对齐）
        internal struct CacheEntry
        {
            public float Bonus;
            public float Expire;
        }
        internal static readonly Dictionary<long, CacheEntry> _cache = new Dictionary<long, CacheEntry>();
        private const float CACHE_TTL = 2f;
        private const int PRUNE_AT = 256;
        private static readonly List<long> _pruneBuf = new List<long>();

        /// <summary>获取攻击者的元素伤害加成（0~0.8）</summary>
        public static float GetDamageBonus(Actor attacker)
        {
            if (attacker == null || !attacker.isAlive()) return 0f;

            long id = attacker.data.id;
            float now = Time.unscaledTime;
            CacheEntry e;
            if (_cache.TryGetValue(id, out e) && now < e.Expire) return e.Bonus;

            e = new CacheEntry { Expire = now + CACHE_TTL, Bonus = ComputeBonus(attacker) };
            _cache[id] = e;

            if (_cache.Count > PRUNE_AT) Prune(now);
            return e.Bonus;
        }

        private static float ComputeBonus(Actor attacker)
        {
            try
            {
                // 1. 取攻击者的主元素（和命中特效用的同一个）
                string element = ElementTraceFx.PrimaryElement(attacker);
                if (string.IsNullOrEmpty(element)) return 0f;

                // 2. 把元素系映射回基因 base id（比如 fire → gene_ess_fire）
                string baseGeneId = ElementToBaseGene(element);
                if (baseGeneId == null) return 0f;

                // 3. 查这个基因的最高等级
                int level = GetHighestGeneLevel(attacker, baseGeneId);
                if (level <= 0) return 0f;

                // 基础伤害加成：基因等级 → 0.10 / 0.25 / 0.45 / 0.80
                float baseBonus = LevelToDamageBonus(level);

                // 4. 双向联动：超能反过来强化基因（build对口加成）
                //    觉醒的超能本质基因 == 身上带的本质基因 → 说明build配对口了
                //    伤害加成再 ×1.5（build闭环：基因→超能→基因→超能…）
                float affinityMul = GetPrototypeAffinityMul(attacker, baseGeneId);
                return baseBonus * affinityMul;
            }
            catch (System.Exception)
            {
                return 0f;
            }
        }

        /// <summary>
        /// 超能亲和倍率：觉醒的超能和身上的主基因同系 → ×1.5
        /// （v0.43.0 双向联动：基因→超能伤害加成，超能反过来强化基因效果）
        /// 注意：proto.EssGeneId 是带等级的（如 gene_ess_fire_2），比较时要忽略后缀等级
        /// </summary>
        private static float GetPrototypeAffinityMul(Actor attacker, string baseGeneId)
        {
            try
            {
                var entry = Code.Realm.AbilityCodex.AbilityCodexIdentity.Get(attacker);
                if (entry == null) return 1f;
                string protoGene = Code.Realm.AbilityCodex.AbilityCodexGenes.EssenceGeneOf(entry);
                if (string.IsNullOrEmpty(protoGene)) return 1f;
                // 比较前缀（忽略后面的 _1.._6 等级后缀）
                // 比如 baseGeneId="gene_ess_fire"，protoGene="gene_ess_fire_2" → 同系
                if (protoGene.StartsWith(baseGeneId + "_"))
                    return 1.5f;
                return 1f;
            }
            catch (System.Exception)
            {
                return 1f;
            }
        }

        /// <summary>元素系 → 基因 base id 映射</summary>
        private static string ElementToBaseGene(string element)
        {
            switch (element)
            {
                case "fire":     return "gene_ess_fire";
                case "ice":      return "gene_ess_frost";
                case "thunder":  return "gene_ess_thunder";
                case "water":    return "gene_ess_water";
                case "wind":     return "gene_ess_wind";
                case "earth":    return "gene_ess_earth";
                case "wood":     return "gene_ess_wood";
                case "metal":    return "gene_ess_metal";
                case "light":    return "gene_ess_light";
                case "dark":     return "gene_ess_shadow";
                case "space":    return "gene_ess_spacetime";
                case "spirit":   return "gene_ess_psychic";
                case "blood":    return "gene_ess_blood";
                default:         return null;
            }
        }

        /// <summary>查单位身上带的某类基因的最高等级（比如 gene_ess_fire → 找 fire_1..6 中最高的）</summary>
        private static int GetHighestGeneLevel(Actor actor, string baseGeneId)
        {
            try
            {
                // 复用现有接口：取单位已解锁的基因 id 列表
                var geneIds = CultivationData.GetUnlockedElements(actor);
                if (geneIds == null) return 0;

                int best = 0;
                foreach (string geneId in geneIds)
                {
                    if (string.IsNullOrEmpty(geneId)) continue;
                    // 匹配 baseGeneId_等级 格式
                    if (geneId.StartsWith(baseGeneId + "_"))
                    {
                        int lvl;
                        string suffix = geneId.Substring(baseGeneId.Length + 1);
                        if (int.TryParse(suffix, out lvl) && lvl > best)
                            best = lvl;
                    }
                }
                return best;
            }
            catch (System.Exception)
            {
                return 0;
            }
        }

        private static void Prune(float now)
        {
            _pruneBuf.Clear();
            foreach (var kv in _cache)
            {
                if (now >= kv.Value.Expire) _pruneBuf.Add(kv.Key);
            }
            for (int i = 0; i < _pruneBuf.Count; i++) _cache.Remove(_pruneBuf[i]);
            _pruneBuf.Clear();

            if (_cache.Count > PRUNE_AT * 2) _cache.Clear();
        }
    }
}
