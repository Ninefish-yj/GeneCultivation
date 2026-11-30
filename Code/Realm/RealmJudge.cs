
using System;
using System.Collections.Generic;
using System.Linq;
using Code.Core;
using Code.Data;
using Code.Traits;
using Code.UI;
using UnityEngine;

namespace Code.Realm
{
    public enum BreakthroughResult
    {
        Success,
        Fail_Mastery,
        Fail_GeneGraph,
        Fail_Qi,
        Fail_Turbulence,
        Fail_Enlightenment,
        Fail_Risk,
        Fail_AscensionLocked,
        Fail_GeneCollapse,
        Fail_LifetimeBanned,
        Fail_TierCap,
        AlreadyMax,
        Invalid
    }

    public static partial class RealmJudge
    {
        private static Actor FindActorById(long id)
        {
            try
            {
                if (World.world == null || World.world.units == null) return null;
                foreach (Actor actor in World.world.units.units_only_alive)
                {
                    if (actor != null && actor.getID() == id) return actor;
                }
            }
            catch (System.Exception dsEx) { Code.Core.DSDebug.Verbose("[GeneCultivation] FindActorById 异常: " + dsEx.Message); }
            return null;
        }
        private static readonly float[] _qiThresholds =
        {
            0f, 100f, 500f, 2500f, 12000f, 60000f, 300000f,
            1500000f, 7000000f, 30000000f, 120000000f, 450000000f,
            1500000000f, 5000000000f
        };

        public static float GetQiThreshold(int tier)
        {
            if (tier < 0 || tier > 13) return float.MaxValue;
            return _qiThresholds[tier];
        }

        public static void ClearPioneersInternal() { PioneerRegistry.Clear(); }
        public static void MarkLoadedFromSave() { PioneerRegistry.MarkLoadedFromSave(); }
        public static void SetPioneerInternal(int tier, string name) { PioneerRegistry.Set(tier, name); }
        public static Dictionary<int, string> GetAllPioneersInternal() { return PioneerRegistry.GetAll(); }
        public static void ResetPioneers() { PioneerRegistry.Reset(); }

        private static string ZergColor(Actor actor)
        {
            try { return Code.Compat.ZergCompat.IsZerg(actor) ? "#b388ff" : null; }
            catch (System.Exception) { return null; }
        }

        private static bool CheckAndRecordPioneer(Actor actor, int tier) { return PioneerRegistry.TryRecord(actor, tier); }


        public static void OnSkipTierPioneer(Actor actor, int tier, int fromTier)
        {
            try
            {
                if (actor == null || !actor.isAlive()) return;
                if (tier <= 0 || tier > 13) return;
                if (tier - fromTier <= 1) return;

                RealmEvents.OnBreakthrough(actor, tier);

                bool isFirst = CheckAndRecordPioneer(actor, tier);

                string tierName = UILocalization.GetTierName(tier);
                string actorName = TitleSuffixManager.ExtractBaseName(actor.getName());

                if (isFirst)
                {
                    DSNotificationManager.NotifyInfo(
                        DSEventTexts.GetSkipPioneerFullTitle(actorName, tier, fromTier), ZergColor(actor));

                    string skipEpilogue = UILocalization.Get("Divine_" + tier + "_epilogue");
                    if (string.IsNullOrEmpty(skipEpilogue) || skipEpilogue == "Divine_" + tier + "_epilogue") skipEpilogue = null;
                    string formattedSkipEpilogue = skipEpilogue != null ? string.Format(skipEpilogue, actorName) : null;
                    DSEventManager.RecordEvent(
                        DSEventType.Breakthrough,
                        DSEventTexts.GetSkipPioneerHistoryDesc(actorName, tier, tierName, fromTier),
                        formattedSkipEpilogue,
                        Code.Realm.TitleSuffixManager.GetBaseName(actor),
                        ActorDataAccessor.GetData(actor).id, tier, actor, true);


                    DSDebug.Verbose($"[GeneCultivation] {actorName} 跳阶首位突破：{fromTier}阶 -> {tier}阶{tierName}");
                }
                else
                {
                    if (tier >= 11)
                    {
                        DSNotificationManager.NotifyInfo(string.Format(UILocalization.Get("notify_breakthrough"), actorName, tier, tierName), ZergColor(actor));
                    }

                    string fromTierName = UILocalization.GetTierName(fromTier);
                    string skipHistoryTitle = string.Format(UILocalization.Get("notify_breakthrough"), actorName, tier, tierName);
                    string skipDesc = string.Format(UILocalization.Get("skip_breakthrough_history_desc"), fromTier, fromTierName);
                    string skipEpilogue = UILocalization.Get("Divine_" + tier + "_epilogue");
                    if (string.IsNullOrEmpty(skipEpilogue) || skipEpilogue == "Divine_" + tier + "_epilogue") skipEpilogue = null;
                    string skipHistoryDesc = skipDesc;
                    if (!string.IsNullOrEmpty(skipEpilogue))
                    {
                        string formattedSkipEpilogue = string.Format(skipEpilogue, actorName);
                        skipHistoryDesc += "\n" + formattedSkipEpilogue;
                    }
                    DSEventManager.RecordEvent(
                        DSEventType.Breakthrough,
                        skipHistoryTitle,
                        skipHistoryDesc,
                        Code.Realm.TitleSuffixManager.GetBaseName(actor),
                        ActorDataAccessor.GetData(actor).id, tier, actor, true);

                    DSDebug.Verbose($"[GeneCultivation] {actorName} 跳阶突破：{fromTier}阶 -> {tier}阶{tierName}");
                }
            }
            catch (Exception e)
            {
                DSDebug.Warning($"跳阶突破通知失败: {e.Message}");
            }
        }



        public class EraDominator
        {
            public string Name;
            public string ActorId;
            public float Energy;
            public int ElementCount;
            public long AscendTime;
            public int ElementGroup;
        }

        public static int GetTierCount(int tier) { return RealmTierCounter.GetCount(tier); }
        public static void RebuildTierCountCache() { RealmTierCounter.Rebuild(); }
        public static void MarkTierCacheDirty() { RealmTierCounter.MarkDirty(); }
    }
}
