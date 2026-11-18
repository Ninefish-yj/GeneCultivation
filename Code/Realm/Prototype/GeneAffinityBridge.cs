// ============================================================
// 基因亲和桥（v0.17.0 新增系统）——三系统联动的桥接层
//
//  原版基因 ──桥A──▶ 我的基因（觉醒定相：染色体亲和决定初始基因构成）
//  原版基因 ──桥C──▶ 我的超能（天生亲和：标签亲和决定超能权重与触发强度）
//
// 设计约束（用户确认）：
//  1. 现有三系统内部零改动，本文件是唯一新增桥接层
//  2. 原版基因只读不写（规避"原版基因强兼崩溃"教训——仅遍历 nucleus.chromosomes 读 GeneAsset.id）
//  3. 亲和度缓存到 custom_data_float（ds_affinity_* / ds_tagaff_*），与现有 ds_* 模式一致
//  4. 单一职责：读原版基因 → 算亲和 → 写缓存；消费方（觉醒/超能引擎）自行读取
// ============================================================

using System.Collections.Generic;
using UnityEngine;
using Code.Core;
using Code.Data;

namespace Code.Realm.Prototype
{
    public static class GeneAffinityBridge
    {
        // custom_data 键
        public const string KEY_PROTOTYPE = "ds_prototype";          // 超能ID（string）
        public const string KEY_TAGAFF_PREFIX = "ds_tagaff_";        // 标签亲和（float，按标签名）

        // 原版基因 id → 标签映射已抽至 GeneVanillaMapping（数据知识单一职责）

        // v0.47.9：标签名/键/缓冲全部复用。
        // 实测觉醒是最贵的单次操作之一：RollPrototype 对 398 个候选各查 2 次标签亲和，
        // 而 GetTagAffinity 每次都拼 "ds_tagaff_" + tag.ToString() → 单次觉醒约 800 次字符串拼接 + 800 次装箱枚举转字符串。
        private static int _tagCount = -1;
        private static string[] _tagKeyCache;      // (int)tag → 存储键（懒建，共 30 个左右）
        private static float[] _tagAffBuf;         // SyncAffinities 复用缓冲
        private static float[] _tagAffLookupBuf;   // RollPrototype 复用缓冲
        private static float[] _weightsBuf;        // RollPrototype 权重复用缓冲

        private static int TagCount
        {
            get
            {
                if (_tagCount < 0) _tagCount = System.Enum.GetValues(typeof(PrototypeTag)).Length;
                return _tagCount;
            }
        }

        private static string TagKey(PrototypeTag tag)
        {
            int idx = (int)tag;
            if (_tagKeyCache == null) _tagKeyCache = new string[TagCount];
            if (idx >= 0 && idx < _tagKeyCache.Length)
            {
                string k = _tagKeyCache[idx];
                if (k == null)
                {
                    k = KEY_TAGAFF_PREFIX + tag.ToString();
                    _tagKeyCache[idx] = k;
                }
                return k;
            }
            return KEY_TAGAFF_PREFIX + tag.ToString();
        }

        /// <summary>
        /// 核心：同步亲和度。
        /// 遍历原版基因一次，计算：
        ///   - 标签亲和（ds_tagaff_{tag}）：超能触发概率/强度的天生加成
        /// 仅在觉醒（或显式调用）时执行，亲和度缓存持久化于 custom_data。
        /// </summary>
        public static void SyncAffinities(Actor actor)
        {
            if (actor == null) return;
            var data = ActorDataAccessor.GetData(actor);
            if (data == null) return;
            CultivationData.EnsureCustomDataInitialized(actor);
            if (data.custom_data_float == null) return;

            try
            {
                // 标签亲和（枚举到 float）——复用缓冲
                int tagCount = TagCount;
                if (_tagAffBuf == null || _tagAffBuf.Length < tagCount) _tagAffBuf = new float[tagCount];
                float[] tagAff = _tagAffBuf;
                System.Array.Clear(tagAff, 0, tagCount);

                var genes = GeneVanillaMapping.CollectVanillaGenes(actor);
                foreach (string geneId in genes)
                {
                    if (string.IsNullOrEmpty(geneId)) continue;
                    int level = GeneVanillaMapping.GetGeneLevel(geneId);
                    float weight = 1f + level * 0.5f;   // 等级越高亲和越强（_1=1.5，_5=3.5）

                    // 标签亲和
                    string kw = GeneVanillaMapping.MatchKeyword(geneId);
                    var tags = GeneVanillaMapping.GetTagsOf(kw);
                    if (tags != null)
                    {
                        foreach (var tag in tags)
                        {
                            int ti = (int)tag;
                            if (ti >= 0 && ti < tagCount) tagAff[ti] += weight;
                        }
                    }
                }

                // 写缓存（归一化：标签亲和上限 5，防止堆叠爆炸）
                for (int i = 0; i < tagCount; i++)
                {
                    data.custom_data_float[TagKey((PrototypeTag)i)] = Mathf.Min(5f, tagAff[i]);
                }

                if (Code.Core.DSDebug.EnableVerboseLog)
                {
                    DSDebug.Verbose("[GeneCultivation] GeneAffinityBridge 亲和同步完成: " + actor.getName() +
                        " 标签亲和=" + string.Join(",", tagAff));
                }
            }
            catch (System.Exception dsEx)
            {
                DSDebug.Warning("[GeneCultivation] GeneAffinityBridge 亲和同步异常: " + dsEx.Message);
            }
        }

        /// <summary>读标签亲和（未同步返回 0）</summary>
        public static float GetTagAffinity(Actor actor, PrototypeTag tag)
        {
            if (actor == null) return 0f;
            var data = ActorDataAccessor.GetData(actor);
            if (data == null || data.custom_data_float == null) return 0f;
            data.custom_data_float.TryGetValue(TagKey(tag), out float v);
            return v;
        }

        /// <summary>
        /// 觉醒定相（消费方）：按亲和度加权分配元素系超能。
        /// 权重 = 基础1 + 标签亲和(主标签+副标签)×0.5
        /// 已有超能不覆盖（终身锁定）。
        /// </summary>
        public static string RollPrototype(Actor actor)
        {
            if (actor == null) return null;
            var data = ActorDataAccessor.GetData(actor);
            if (data == null) return null;
            CultivationData.EnsureCustomDataInitialized(actor);

            // 已有超能：终身锁定不更换
            if (data.custom_data_string != null &&
                data.custom_data_string.TryGetValue(KEY_PROTOTYPE, out string existing) &&
                !string.IsNullOrEmpty(existing))
            {
                return existing;
            }

            try
            {
                var candidates = PrototypeRegistry.Elements;
                if (candidates == null || candidates.Count == 0) return null;

                // v0.47.9：一次读出全部标签亲和（原本每个候选调两次 GetTagAffinity，每次拼字符串）
                int tagCount = TagCount;
                if (_tagAffLookupBuf == null || _tagAffLookupBuf.Length < tagCount) _tagAffLookupBuf = new float[tagCount];
                float[] aff = _tagAffLookupBuf;
                System.Array.Clear(aff, 0, tagCount);
                if (data.custom_data_float != null)
                {
                    for (int t = 0; t < tagCount; t++)
                    {
                        data.custom_data_float.TryGetValue(TagKey((PrototypeTag)t), out aff[t]);
                    }
                }

                int n = candidates.Count;
                if (_weightsBuf == null || _weightsBuf.Length < n) _weightsBuf = new float[n];
                float[] weights = _weightsBuf;
                float totalWeight = 0f;
                for (int i = 0; i < n; i++)
                {
                    var def = candidates[i];
                    if (def == null) { weights[i] = 0f; continue; }
                    float w = 1f;
                    int mi = (int)def.MainTag;
                    int si = (int)def.SubTag;
                    if (mi >= 0 && mi < tagCount) w += aff[mi] * 0.5f;
                    if (si >= 0 && si < tagCount) w += aff[si] * 0.25f;
                    // v0.26.23（用户定稿）：基因 → 超能觉醒倾向——
                    // 已拥有该超能的本质/机制原素基因，觉醒倾向显著加权（本质 ×2.2 / 机制 ×1.6，可叠乘）
                    w *= GeneAffinityWeight(actor, def);
                    // 稀有度加权（v0.18.22）：品质越高越难天生觉醒（化神约 1.5%）
                    w *= PrototypeEvolution.GetRarityWeight(PrototypeEvolution.GetTier(def));
                    weights[i] = w;
                    totalWeight += w;
                }

                if (totalWeight <= 0f) return null;

                float roll = Random.value * totalWeight;
                float acc = 0f;
                for (int i = 0; i < n; i++)
                {
                    acc += weights[i];
                    if (roll <= acc)
                    {
                        string chosenId = candidates[i].Id;
                        data.custom_data_string[KEY_PROTOTYPE] = chosenId;
                        PrototypeEvolution.RecordAwakened(actor);   // 记录来源=天生觉醒 + 觉醒年份（God 视角区分进阶）
                        // v0.26.23（用户定稿）：觉醒的超能反过来影响基因——直接给出该超能的本质 + 机制原素基因
                        UnlockGenesOfPrototype(actor, candidates[i]);
                        DSDebug.Verbose("[GeneCultivation] 觉醒定相: " + actor.getName() + " 觉醒超能=" + candidates[i].NameZh + "(" + chosenId + ")");
                        return chosenId;
                    }
                }
            }
            catch (System.Exception dsEx)
            {
                DSDebug.Warning("[GeneCultivation] GeneAffinityBridge 超能分配异常: " + dsEx.Message);
            }
            return null;
        }

        // ---------- v0.26.23：基因 ↔ 超能 双向影响 ----------

        /// <summary>已拥有该超能的本质/机制原素基因时给觉醒权重加成（本质 ×2.2 / 机制 ×1.6，可叠乘）</summary>
        private static float GeneAffinityWeight(Actor actor, PrototypeDef def)
        {
            float mul = 1f;
            try
            {
                if (!string.IsNullOrEmpty(def.EssGeneId) && CultivationData.IsElementUnlocked(actor, def.EssGeneId))
                    mul *= 2.2f;
                if (!string.IsNullOrEmpty(def.MechGeneId) && CultivationData.IsElementUnlocked(actor, def.MechGeneId))
                    mul *= 1.6f;
            }
            catch { }
            return mul;
        }

        /// <summary>觉醒该超能后，把它的本质 + 机制原素基因记到该单位身上（若尚未拥有）</summary>
        private static void UnlockGenesOfPrototype(Actor actor, PrototypeDef def)
        {
            try
            {
                if (def == null || actor == null) return;
                if (!string.IsNullOrEmpty(def.EssGeneId) && ElementDef.GetById(def.EssGeneId) != null &&
                    CultivationData.UnlockElement(actor, def.EssGeneId))
                {
                    DSDebug.Verbose("[GeneCultivation] 觉醒反哺基因: " + actor.getName() + " +" + def.EssGeneId);
                }
                if (!string.IsNullOrEmpty(def.MechGeneId) && ElementDef.GetById(def.MechGeneId) != null &&
                    CultivationData.UnlockElement(actor, def.MechGeneId))
                {
                    DSDebug.Verbose("[GeneCultivation] 觉醒反哺基因: " + actor.getName() + " +" + def.MechGeneId);
                }
                // 立刻尝试入位点（有位点就挂上，没位点留待年度填点）
                try { Code.Realm.Genome.GenomeMutation.SyncAfterMutation(actor); } catch { }
            }
            catch (System.Exception e)
            {
                DSDebug.Verbose("[GeneCultivation] 觉醒反哺基因失败: " + e.Message);
            }
        }
    }
}
