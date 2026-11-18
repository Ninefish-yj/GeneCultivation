// ============================================================
// 文件: CultivationData.Realm.cs
// 职责: CultivationData 的 境界、觉醒、掌控度与冷却 部分（v0.48.0 机械拆分）
// ============================================================

using System;
using System.Collections.Generic;
using UnityEngine;
using Code.Core;
using Code.Realm;
using Code.Sect;

namespace Code.Data
{
    public static partial class CultivationData
    {
        public static int GetRealmTier(Actor actor)
        {
            var data = GetDataOnce(actor);
            if (data == null) return 0;
            if (data.custom_data_int == null) return 0;
            data.custom_data_int.TryGetValue(K_TIER, out int val);
            return val;
        }
        /// <summary>v0.28.75：强制写入阶位（绕过跳阶限制，仅供特质同步兜底）</summary>
        public static void ForceRealmTier(Actor actor, int value)
        {
            try
            {
                var data = GetDataOnce(actor);
                if (data == null) return;
                EnsureCustomDataInitialized(actor);
                if (data.custom_data_int == null) return;
                int clamped = Mathf.Clamp(value, 0, 13);
                data.custom_data_int[K_TIER] = clamped;
                try { Code.Realm.HighTierFlight.SyncActor(actor, clamped); } catch (System.Exception __dsEx) { Code.Core.DSDebug.Verbose("[CultivationData] 已忽略异常: " + __dsEx.Message); }
                try { Code.Realm.TitleSuffixManager.StoreRealmLabel(actor, clamped); } catch (System.Exception __dsEx) { Code.Core.DSDebug.Verbose("[CultivationData] 已忽略异常: " + __dsEx.Message); }
            }
            catch (System.Exception __dsEx) { Code.Core.DSDebug.Verbose("[CultivationData] 已忽略异常: " + __dsEx.Message); }
        }
        public static void SetRealmTier(Actor actor, int value, bool allowBigJump = false, bool suppressBirth = false)
        {
            var data = GetDataOnce(actor);
            if (data == null) return;
            EnsureCustomDataInitialized(actor);
            if (data.custom_data_int == null) return;
            int old = data.custom_data_int.TryGetValue(K_TIER, out int oldVal) ? oldVal : 0;
            int clamped = Mathf.Clamp(value, 0, 13);
            // v0.28.50：阶位变化时同步写入"境界标签"字段（与称号同一种存储方式）
            try { Code.Realm.TitleSuffixManager.StoreRealmLabel(actor, clamped); } catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }

            // 跳阶限制（调试面板/特质同步可绕过）：
            // 1. 不能跳3阶及以上（最多跳2阶）
            // 2. 真神（13阶）不能跳阶到达（必须从12阶正常突破）
            if (!allowBigJump && clamped > old)
            {
                int jump = clamped - old;
                if (jump > 2) clamped = old + 2;
                if (clamped == 13 && old < 12) clamped = 12;
            }

            if (old == clamped) return;
            data.custom_data_int[K_TIER] = clamped;

            // v0.47.76：突破到12阶真神级即完整加冕（神名/氏族/神眷/纪元），13阶只加被动
            // suppressBirth：圣所放置/存档恢复场景跳过完整诞生链（切纪元/弹通知/重复存档在点击帧内执行易崩溃）
            if (clamped >= 12 && clamped > old && !suppressBirth)
            {
                try { Realm.RealmJudge.HandleTrueGodCoronation(actor); } catch (System.Exception __dsEx) { Code.Core.DSDebug.Verbose("[CultivationData] 已忽略异常: " + __dsEx.Message); }   // 12阶：真神加冕
            }
            if (clamped >= 13 && clamped > old && !suppressBirth)
            {
                try { Realm.RealmJudge.HandleOvergodBirth(actor); } catch (System.Exception __dsEx) { Code.Core.DSDebug.Verbose("[CultivationData] 已忽略异常: " + __dsEx.Message); }        // 13阶：超神诞生
            }
            
            // 高位阶名额限制检查（跳阶突破/调试设阶也走这里）
            // 正常突破和深度觉醒突破在RealmJudge里已检查，这里兜底防止跳阶突破绕过
            if (clamped >= 11 && clamped > old && !suppressBirth)
            {
                try
                {
                    if (!Realm.RealmJudge.EnsureTierSlot(clamped, actor))
                    {
                        // 名额已满且无法腾出位置，回退到旧境界
                        data.custom_data_int[K_TIER] = old;
                        DSDebug.Warning($"[GeneCultivation] {actor.getName()} 突破到{clamped}阶失败：名额已满且无法腾出位置");
                        return;
                    }
                }
                catch (System.Exception dsEx) { Code.Core.DSDebug.Warning("[GeneCultivation] SetRealmTier 名额检查异常: " + dsEx.Message); }
            }
            
            // 境界提升时记录突破统计和历史最高境界（仅提升时，跌落不计）
            if (clamped > old)
            {
                // v0.21.16 修复跨存档回归池恒空：真神(12)/超神(13)突破瞬间自动入池（AutoEnshrineGod 此前无调用点，
                // 导致"记住的单位"在神系回归池 UI 不显示、念诵也召不出——真神以上突破即入池，跨存档可召回）
                if (clamped >= 12) { try { Code.Realm.TrueGodManager.AutoEnshrineGod(actor); } catch (System.Exception dsEx) { Code.Core.DSDebug.Warning("[GeneCultivation] SetRealmTier 入池异常: " + dsEx.Message); } }
                try { AddBreakthrough(actor); } catch (System.Exception dsEx) { Code.Core.DSDebug.Warning("[GeneCultivation] SetRealmTier 异常: " + dsEx.Message); }
                try { UpdateHighestTierReached(actor, clamped); } catch (System.Exception dsEx) { Code.Core.DSDebug.Warning("[GeneCultivation] SetRealmTier 异常: " + dsEx.Message); }
                try { DSGlobalStats.IncrementBreakthroughCount(); } catch (System.Exception dsEx) { Code.Core.DSDebug.Warning("[GeneCultivation] SetRealmTier 异常: " + dsEx.Message); }
                // 跳阶检测：如果一次提升超过1阶，记录跳阶信息
                if (clamped - old > 1)
                {
                    try
                    {
                        string skipRecord = old + "->" + clamped;
                        string existing = data.custom_data_string != null && data.custom_data_string.TryGetValue(K_SKIP_TIER_RECORD, out string ex) ? ex : "";
                        if (!string.IsNullOrEmpty(existing)) existing += ",";
                        existing += skipRecord;
                        if (data.custom_data_string != null)
                        {
                            data.custom_data_string[K_SKIP_TIER_RECORD] = existing;
                        }
                        DSDebug.Verbose($"[GeneCultivation] 单位{actor.getName()}跳阶：{old}阶 -> {clamped}阶");
                        // 跳阶首位突破通知：使用特殊的越级突破文案
                        try { Code.Realm.RealmJudge.OnSkipTierPioneer(actor, clamped, old); } catch (System.Exception dsEx) { Code.Core.DSDebug.Warning("[GeneCultivation] SetRealmTier 异常: " + dsEx.Message); }
                    } catch (System.Exception dsEx) { Code.Core.DSDebug.Warning("[GeneCultivation] SetRealmTier 异常: " + dsEx.Message); }
                }
            }
            // 境界变化自动刷新称号（觉醒/突破/调试设阶均触发）
            try { Code.Realm.TitleSuffixManager.UpdateTitleSuffix(actor); } catch (System.Exception dsEx) { Code.Core.DSDebug.Warning("[GeneCultivation] SetRealmTier 异常: " + dsEx.Message); }
            
            // 标记境界计数缓存为脏（突破/跌落时更新缓存）
            try { Code.Realm.RealmJudge.MarkTierCacheDirty(); } catch (System.Exception ex) { DSDebug.Warning("[GeneCultivation] 操作失败: " + ex.Message); }
            // 境界变化：自动收藏（高阶/突破/组织高层）+ 组织自动归属（5阶起）
            try { Code.Core.AutoFavoriteManager.CheckAndAutoFavorite(actor); } catch (System.Exception dsEx) { Code.Core.DSDebug.Warning("[GeneCultivation] SetRealmTier 异常: " + dsEx.Message); }
            try { Code.Sect.SectManager.EnsureSectMembership(actor); } catch (System.Exception dsEx) { Code.Core.DSDebug.Warning("[GeneCultivation] SetRealmTier 异常: " + dsEx.Message); }
            //  种族升华（正常突破/调试设阶/直接设境界统一生效）：
            //   4阶（突变者）黑色方碑影响+基因优化；11阶（登神级）脱离种族+完美生命
            if (clamped >= 4) {
                Code.Core.DSDebug.Verbose("[GeneCultivation] 检查4阶方碑: tier=" + clamped + " monolithDone=" + GetMonolithDone(actor));
                if (!GetMonolithDone(actor)) {
                    try { Code.Realm.TranscendentSpeciesSystem.ApplyMonolithEvolution(actor); }
                    catch (System.Exception dsEx) { Code.Core.DSDebug.Warning("[GeneCultivation] SetRealmTier 方碑异常: " + dsEx.Message); }
                }
            }
            if (clamped >= 10) { try { Code.Realm.TranscendentSpeciesSystem.ApplyTranscendence(actor); } catch (System.Exception dsEx) { Code.Core.DSDebug.Warning("[GeneCultivation] SetRealmTier 异常: " + dsEx.Message); } }
            
            // 调用阶位特性（所有阶位的属性加成/被动/技能等）
            if (clamped > old)
            {
                try { Code.Realm.RealmFeatures.ApplyRealmFeaturesForTier(actor, clamped); } 
                catch (System.Exception dsEx) { Code.Core.DSDebug.Warning("[GeneCultivation] SetRealmTier 阶位特性异常: " + dsEx.Message); }
            }

            // v0.47.0：同步高阶位登记表（飞行/环境免疫热路径靠它做 O(1) 判定，不再每次查 tier 字典）
            try
            {
                int finalTier = data.custom_data_int.TryGetValue(K_TIER, out int fin) ? fin : 0;
                Code.Realm.HighTierFlight.SyncActor(actor, finalTier);
            }
            catch (System.Exception __dsEx) { Code.Core.DSDebug.Verbose("[CultivationData] 已忽略异常: " + __dsEx.Message); }
        }
        /// <summary>
        /// v0.26.71：**静默**写入境界——只改数据，不触发任何突破链。
        /// 用于跨存档放置/存档恢复：`SetRealmTier` 会连带跑
        ///   ①12阶以上自动入池 ②突破统计与跳阶播报 ③4阶黑色方碑进化（重造亚种+基因优化）
        ///   ④11阶种族升华（脱离种族/完美生命） ⑤阶位特性应用
        /// 这些会让"放回来的单位"变成另一个角色，所以恢复场景必须走这条静默路径。
        /// </summary>
        public static void RestoreRealmTierQuiet(Actor actor, int tier)
        {
            try
            {
                if (actor == null) return;
                var data = GetDataOnce(actor);
                if (data == null) return;
                EnsureCustomDataInitialized(actor);
                if (data.custom_data_int == null) return;
                int clamped = Mathf.Clamp(tier, 0, 13);
                data.custom_data_int[K_TIER] = clamped;
                try { Code.Realm.HighTierFlight.SyncActor(actor, clamped); } catch (System.Exception __dsEx) { Code.Core.DSDebug.Verbose("[CultivationData] 已忽略异常: " + __dsEx.Message); }
                if (clamped >= 1) SetAwakened(actor, true);
                try { Code.Realm.TitleSuffixManager.UpdateTitleSuffix(actor); } catch (System.Exception __dsEx) { Code.Core.DSDebug.Verbose("[CultivationData] 已忽略异常: " + __dsEx.Message); }
                try { Code.Realm.RealmJudge.MarkTierCacheDirty(); } catch (System.Exception __dsEx) { Code.Core.DSDebug.Verbose("[CultivationData] 已忽略异常: " + __dsEx.Message); }
            }
            catch (Exception e)
            {
                Code.Core.DSDebug.Warning("[GeneCultivation] RestoreRealmTierQuiet 异常: " + e.Message);
            }
        }
        public static float GetAnchorMind(Actor actor)
        {
            if (actor == null) return 0f;
            var d0 = ActorDataAccessor.GetData(actor);
            if (d0 == null) return 0f;
            d0.custom_data_float.TryGetValue(K_ANCHOR_MIND, out float val);
            return val;
        }
        /// <summary>v0.32.3：突破到下一阶所需的深度觉醒经验（与 RealmJudge 判定同源，避免 UI 显示旧数值）</summary>
        /// <summary>
        /// v0.37.4: 面板用——返回"下一个有意义门槛"及其对应阶位。
        /// 低阶本身无门槛（return 0），但玩家仍需要看到目标，所以往上看最近的里程碑。
        /// </summary>
        public static float NextEnlightenmentMilestone(int pNextTier, out int pMilestoneTier)
        {
            float d = Mathf.Clamp(Code.Core.GeneCultivationConfig.DifficultyScale, 0.5f, 3.0f);
            if (pNextTier >= 13) { pMilestoneTier = 13; return 400000f * d; }   // 成神
            if (pNextTier >= 12) { pMilestoneTier = 12; return 300000f * d; }
            if (pNextTier >= 10) { pMilestoneTier = 10; return 80000f * d; }
            pMilestoneTier = 8;
            return 20000f * d;
        }

        public static float EnlightenmentNeedFor(int pNextTier)
        {
            float d = Mathf.Clamp(Code.Core.GeneCultivationConfig.DifficultyScale, 0.5f, 3.0f);   // v0.33.0：难度直接缩放到门槛
            if (pNextTier >= 12) return 300000f * d;
            if (pNextTier >= 10) return 80000f * d;
            if (pNextTier >= 8) return 20000f * d;
            return 0f;
        }
        public static float GetEnlightenmentExp(Actor actor)
        {
            if (actor == null) return 0f;
            var d0 = ActorDataAccessor.GetData(actor);
            if (d0 == null) return 0f;
            d0.custom_data_float.TryGetValue(K_ENLIGHTENMENT_EXP, out float val);
            return val;
        }
        public static void SetEnlightenmentExp(Actor actor, float value)
        {
            if (actor == null || ActorDataAccessor.GetData(actor) == null) return;
            var d0 = ActorDataAccessor.GetData(actor);
            if (d0 == null) return;
            EnsureCustomDataInitialized(actor);
            d0.custom_data_float[K_ENLIGHTENMENT_EXP] = Mathf.Max(0f, value);
        }

        // 深度觉醒状态持续时间（年）
        public static float GetEnlightenmentDuration(Actor actor)
        {
            if (actor == null) return 0f;
            var d0 = ActorDataAccessor.GetData(actor);
            if (d0 == null) return 0f;
            d0.custom_data_float.TryGetValue(K_ENLIGHT_DURATION, out float val);
            return val;
        }
        public static void SetEnlightenmentDuration(Actor actor, float value)
        {
            if (actor == null || ActorDataAccessor.GetData(actor) == null) return;
            var d0 = ActorDataAccessor.GetData(actor);
            if (d0 == null) return;
            EnsureCustomDataInitialized(actor);
            d0.custom_data_float[K_ENLIGHT_DURATION] = Mathf.Max(0f, value);
        }
        public static bool IsEnlightenmentActive(Actor actor)
        {
            return GetEnlightenmentDuration(actor) > 0f;
        }


        // ============================================================
        //  能力掌控度系统（现代超能体系，替代印记系统）
        //  存储于custom_data_float，key = "ds_mastery"
        //  0=未掌握，100=完全掌控，达到100才能突破到下一阶
        //  通过使用境界技能和年度修炼提升
        // ============================================================

        /// <summary>获取当前境界的能力掌控度 0~100</summary>
        public static float GetMastery(Actor actor)
        {
            if (actor == null) return 0f;
            var d0 = ActorDataAccessor.GetData(actor);
            if (d0 == null) return 0f;
            d0.custom_data_float.TryGetValue(K_MASTERY, out float val);
            return val;
        }

        /// <summary>设置能力掌控度</summary>
        public static void SetMastery(Actor actor, float value)
        {
            if (actor == null || ActorDataAccessor.GetData(actor) == null) return;
            var d0 = ActorDataAccessor.GetData(actor);
            if (d0 == null) return;
            EnsureCustomDataInitialized(actor);
            d0.custom_data_float[K_MASTERY] = Mathf.Clamp(value, 0f, 100f);
        }

        /// <summary>增加能力掌控度（使用技能或修炼时调用）</summary>
        public static void AddMastery(Actor actor, float amount)
        {
            if (actor == null || ActorDataAccessor.GetData(actor) == null) return;
            float current = GetMastery(actor);
            SetMastery(actor, current + amount);
        }

        /// <summary>是否完全掌控当前境界（掌控度>=100）</summary>
        public static bool HasCompleteMastery(Actor actor)
        {
            return GetMastery(actor) >= 100f;
        }

        /// <summary>突破后重置掌控度为0（开始掌握新境界的能力）</summary>
        public static void ResetMasteryOnBreakthrough(Actor actor)
        {
            SetMastery(actor, 0f);
        }

        // ---------- 《超能协定》超能控制力（v0.25.86）----------
        // 与"能力掌控度"（0~100、突破重置、封顶）不同：控制力是**跨阶位累积、不封顶**的属性，
        // 门禁口径见 Code.Realm.SuperpowerPact（晋升 n 阶需 C ≥ Fib(n+2)，1 阶免检）。

        /// <summary>获取超能控制力（0~∞，不封顶）</summary>
        public static float GetPactControl(Actor actor)
        {
            if (actor == null) return 0f;
            var d0 = ActorDataAccessor.GetData(actor);
            if (d0 == null) return 0f;
            d0.custom_data_float.TryGetValue(K_PACT_CONTROL, out float val);
            return val < 0f ? 0f : val;
        }

        /// <summary>设置超能控制力（下限 0，不封顶）</summary>
        public static void SetPactControl(Actor actor, float value)
        {
            if (actor == null || ActorDataAccessor.GetData(actor) == null) return;
            var d0 = ActorDataAccessor.GetData(actor);
            if (d0 == null) return;
            EnsureCustomDataInitialized(actor);
            d0.custom_data_float[K_PACT_CONTROL] = Mathf.Max(0f, value);
        }

        /// <summary>增加超能控制力</summary>
        public static void AddPactControl(Actor actor, float amount)
        {
            if (actor == null || ActorDataAccessor.GetData(actor) == null) return;
            SetPactControl(actor, GetPactControl(actor) + amount);
        }

        // ============================================================
        //  冷却计时器
        // ============================================================

        public static int GetCooldown(Actor actor, string key)
        {
            if (actor == null) return 0;
            var data = ActorDataAccessor.GetData(actor);
            if (data == null || data.custom_data_int == null) return 0;
            data.custom_data_int.TryGetValue(CooldownKey(key), out int val);
            return val;
        }
        public static void SetCooldown(Actor actor, string key, int value)
        {
            if (actor == null) return;
            var data = ActorDataAccessor.GetData(actor);
            if (data == null) return;
            EnsureCustomDataInitialized(actor);
            data = ActorDataAccessor.GetData(actor);
            if (data == null || data.custom_data_int == null) return;
            data.custom_data_int[CooldownKey(key)] = Mathf.Max(0, value);
        }
        public static void DecrementCooldown(Actor actor, string key)
        {
            int cd = GetCooldown(actor, key);
            if (cd > 0) SetCooldown(actor, key, cd - 1);
        }

    }
}
