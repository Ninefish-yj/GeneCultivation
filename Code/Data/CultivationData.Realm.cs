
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
            try { Code.Realm.TitleSuffixManager.StoreRealmLabel(actor, clamped); } catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }

            if (!allowBigJump && clamped > old)
            {
                int jump = clamped - old;
                if (jump > 2) clamped = old + 2;
                if (clamped == 13 && old < 12) clamped = 12;
            }

            if (old == clamped) return;
            data.custom_data_int[K_TIER] = clamped;

            if (clamped >= 12 && clamped > old && !suppressBirth)
            {
                try { Realm.RealmJudge.HandleTrueGodCoronation(actor); } catch (System.Exception __dsEx) { Code.Core.DSDebug.Verbose("[CultivationData] 已忽略异常: " + __dsEx.Message); }
            }
            if (clamped >= 13 && clamped > old && !suppressBirth)
            {
                try { Realm.RealmJudge.HandleOvergodBirth(actor); } catch (System.Exception __dsEx) { Code.Core.DSDebug.Verbose("[CultivationData] 已忽略异常: " + __dsEx.Message); }
            }

            if (clamped >= 11 && clamped > old && !suppressBirth)
            {
                try
                {
                    if (!Realm.RealmJudge.EnsureTierSlot(clamped, actor))
                    {
                        data.custom_data_int[K_TIER] = old;
                        DSDebug.Warning($"[GeneCultivation] {actor.getName()} 突破到{clamped}阶失败：名额已满且无法腾出位置");
                        return;
                    }
                }
                catch (System.Exception dsEx) { Code.Core.DSDebug.Warning("[GeneCultivation] SetRealmTier 名额检查异常: " + dsEx.Message); }
            }

            if (clamped > old)
            {
                if (clamped >= 12) { try { Code.Realm.TrueGodManager.AutoEnshrineGod(actor); } catch (System.Exception dsEx) { Code.Core.DSDebug.Warning("[GeneCultivation] SetRealmTier 入池异常: " + dsEx.Message); } }
                try { AddBreakthrough(actor); } catch (System.Exception dsEx) { Code.Core.DSDebug.Warning("[GeneCultivation] SetRealmTier 异常: " + dsEx.Message); }
                try { UpdateHighestTierReached(actor, clamped); } catch (System.Exception dsEx) { Code.Core.DSDebug.Warning("[GeneCultivation] SetRealmTier 异常: " + dsEx.Message); }
                try { DSGlobalStats.IncrementBreakthroughCount(); } catch (System.Exception dsEx) { Code.Core.DSDebug.Warning("[GeneCultivation] SetRealmTier 异常: " + dsEx.Message); }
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
                        try { Code.Realm.RealmJudge.OnSkipTierPioneer(actor, clamped, old); } catch (System.Exception dsEx) { Code.Core.DSDebug.Warning("[GeneCultivation] SetRealmTier 异常: " + dsEx.Message); }
                    } catch (System.Exception dsEx) { Code.Core.DSDebug.Warning("[GeneCultivation] SetRealmTier 异常: " + dsEx.Message); }
                }
            }
            try { Code.Realm.TitleSuffixManager.UpdateTitleSuffix(actor); } catch (System.Exception dsEx) { Code.Core.DSDebug.Warning("[GeneCultivation] SetRealmTier 异常: " + dsEx.Message); }

            try { Code.Realm.RealmJudge.MarkTierCacheDirty(); } catch (System.Exception ex) { DSDebug.Warning("[GeneCultivation] 操作失败: " + ex.Message); }
            try { Code.Core.AutoFavoriteManager.CheckAndAutoFavorite(actor); } catch (System.Exception dsEx) { Code.Core.DSDebug.Warning("[GeneCultivation] SetRealmTier 异常: " + dsEx.Message); }
            try { Code.Sect.SectManager.EnsureSectMembership(actor); } catch (System.Exception dsEx) { Code.Core.DSDebug.Warning("[GeneCultivation] SetRealmTier 异常: " + dsEx.Message); }
            if (clamped >= 4) {
                Code.Core.DSDebug.Verbose("[GeneCultivation] 检查4阶方碑: tier=" + clamped + " monolithDone=" + GetMonolithDone(actor));
                if (!GetMonolithDone(actor)) {
                    try { Code.Realm.TranscendentSpeciesSystem.ApplyMonolithEvolution(actor); }
                    catch (System.Exception dsEx) { Code.Core.DSDebug.Warning("[GeneCultivation] SetRealmTier 方碑异常: " + dsEx.Message); }
                }
            }
            if (clamped >= 10) { try { Code.Realm.TranscendentSpeciesSystem.ApplyTranscendence(actor); } catch (System.Exception dsEx) { Code.Core.DSDebug.Warning("[GeneCultivation] SetRealmTier 异常: " + dsEx.Message); } }

            if (clamped > old)
            {
                try { Code.Realm.RealmFeatures.ApplyRealmFeaturesForTier(actor, clamped); }
                catch (System.Exception dsEx) { Code.Core.DSDebug.Warning("[GeneCultivation] SetRealmTier 阶位特性异常: " + dsEx.Message); }
            }

            try
            {
                int finalTier = data.custom_data_int.TryGetValue(K_TIER, out int fin) ? fin : 0;
                Code.Realm.HighTierFlight.SyncActor(actor, finalTier);
            }
            catch (System.Exception __dsEx) { Code.Core.DSDebug.Verbose("[CultivationData] 已忽略异常: " + __dsEx.Message); }
        }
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
        public static float NextEnlightenmentMilestone(int pNextTier, out int pMilestoneTier)
        {
            float d = Mathf.Clamp(Code.Core.GeneCultivationConfig.DifficultyScale, 0.5f, 3.0f);
            if (pNextTier >= 13) { pMilestoneTier = 13; return 400000f * d; }
            if (pNextTier >= 12) { pMilestoneTier = 12; return 300000f * d; }
            if (pNextTier >= 10) { pMilestoneTier = 10; return 80000f * d; }
            pMilestoneTier = 8;
            return 20000f * d;
        }

        public static float EnlightenmentNeedFor(int pNextTier)
        {
            float d = Mathf.Clamp(Code.Core.GeneCultivationConfig.DifficultyScale, 0.5f, 3.0f);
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



        public static float GetMastery(Actor actor)
        {
            if (actor == null) return 0f;
            var d0 = ActorDataAccessor.GetData(actor);
            if (d0 == null) return 0f;
            d0.custom_data_float.TryGetValue(K_MASTERY, out float val);
            return val;
        }

        public static void SetMastery(Actor actor, float value)
        {
            if (actor == null || ActorDataAccessor.GetData(actor) == null) return;
            var d0 = ActorDataAccessor.GetData(actor);
            if (d0 == null) return;
            EnsureCustomDataInitialized(actor);
            d0.custom_data_float[K_MASTERY] = Mathf.Clamp(value, 0f, 100f);
        }

        public static void AddMastery(Actor actor, float amount)
        {
            if (actor == null || ActorDataAccessor.GetData(actor) == null) return;
            float current = GetMastery(actor);
            SetMastery(actor, current + amount);
        }

        public static bool HasCompleteMastery(Actor actor)
        {
            return GetMastery(actor) >= 100f;
        }

        public static void ResetMasteryOnBreakthrough(Actor actor)
        {
            SetMastery(actor, 0f);
        }


        public static float GetPactControl(Actor actor)
        {
            if (actor == null) return 0f;
            var d0 = ActorDataAccessor.GetData(actor);
            if (d0 == null) return 0f;
            d0.custom_data_float.TryGetValue(K_PACT_CONTROL, out float val);
            return val < 0f ? 0f : val;
        }

        public static void SetPactControl(Actor actor, float value)
        {
            if (actor == null || ActorDataAccessor.GetData(actor) == null) return;
            var d0 = ActorDataAccessor.GetData(actor);
            if (d0 == null) return;
            EnsureCustomDataInitialized(actor);
            d0.custom_data_float[K_PACT_CONTROL] = Mathf.Max(0f, value);
        }

        public static void AddPactControl(Actor actor, float amount)
        {
            if (actor == null || ActorDataAccessor.GetData(actor) == null) return;
            SetPactControl(actor, GetPactControl(actor) + amount);
        }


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
