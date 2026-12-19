
using System;
using System.Collections.Generic;
using Code.UI;
using Code.Core;
using Code.Data;
using UnityEngine;
using ai;

namespace Code.Realm
{
    public static partial class RealmMechanics
    {

        private class DivineBlessingRecord
        {
            public long BlessedId;
            public long GodId;
            public float GrantedTime;
        }

        private static readonly List<DivineBlessingRecord> _divineBlessings = new List<DivineBlessingRecord>();

        private const int MAX_DIVINE_BLESSINGS = 5;

        public static bool GrantDivineBlessing(Actor god, Actor target)
        {
            if (god == null || !god.isAlive()) return false;
            if (target == null || !target.isAlive()) return false;

            int godTier = CultivationData.GetRealmTier(god);
            if (godTier < 13)
            {
                DSDebug.Warning($"[GeneCultivation] 神眷赐予失败：{god.getName()} 不是真神（需要13阶）");
                return false;
            }

            try
            {
                if (IsDivineBlessed(target))
                {
                    DSDebug.Verbose($"[GeneCultivation] {target.getName()} 已经是神眷者");
                    return false;
                }

                if (_divineBlessings.Count >= MAX_DIVINE_BLESSINGS)
                {
                    DSNotificationManager.NotifyWarning(string.Format(UILocalization.Get("divine_blessing_full"), MAX_DIVINE_BLESSINGS));
                    return false;
                }

                if (!target.hasTrait("strong")) target.addTrait("strong", false);
                if (!target.hasTrait("fast")) target.addTrait("fast", false);
                if (!target.hasTrait("genius")) Code.Core.Safe.Run("RealmMechanics", () => { target.addTrait("genius", false); });
                if (!target.hasTrait("blessed")) target.addTrait("blessed", false);
                if (!target.hasTrait("immortal")) target.addTrait("immortal", false);

                CultivationData.SetCooldown(target, "divine_blessed", 1);

                try
                {
                    string godName = GetStoredDivineName(god);
                    if (string.IsNullOrEmpty(godName)) godName = god.getName();
                    CultivationData.EnsureCustomDataInitialized(target);
                    ActorDataAccessor.GetData(target).custom_data_string["divine_blessed_by"] = godName;
                }
                catch (System.Exception dsEx) { Code.Core.Safe.Report("RealmMechanics", dsEx); }

                var record = new DivineBlessingRecord
                {
                    BlessedId = target.getID(),
                    GodId = god.getID(),
                    GrantedTime = World.world != null ? (float)World.world.getCurWorldTime() : 0f
                };
                _divineBlessings.Add(record);

                DSNotificationManager.NotifyMajor(UILocalization.Get("divine_blessing_link_title"), string.Format(UILocalization.Get("realm_divine_blessing_link"), Code.Realm.TitleSuffixManager.GetBaseName(god), Code.Realm.TitleSuffixManager.GetBaseName(target)));
                DSEventManager.RecordEvent(
                    DSEventType.Divine,
                    UILocalization.Get("divine_blessing_link_title"),
                    string.Format(UILocalization.Get("realm_divine_blessing_grant"), Code.Realm.TitleSuffixManager.GetBaseName(god), Code.Realm.TitleSuffixManager.GetBaseName(target)),
                    Code.Realm.TitleSuffixManager.GetBaseName(target),
                    target.getID(), 0, target, true);

                DSDebug.Verbose($"[GeneCultivation] {god.getName()} 赐予 {target.getName()} 神眷！");
                return true;
            }
            catch (Exception e)
            {
                Code.Core.Safe.Report("RealmMechanics", e);
                return false;
            }
        }

        public static bool IsDivineBlessed(Actor actor)
        {
            if (actor == null) return false;
            return CultivationData.GetCooldown(actor, "divine_blessed") > 0;
        }

        public static string GetStoredDivineName(Actor actor)
        {
            try
            {
                if (actor == null) return "";
                var data = ActorDataAccessor.GetData(actor);
                if (data == null || data.custom_data_string == null) return "";
                string east, west;
                data.custom_data_string.TryGetValue("divine_name", out east);
                data.custom_data_string.TryGetValue("divine_name_west", out west);
                if (string.IsNullOrEmpty(east) && string.IsNullOrEmpty(west)) return "";
                if (string.IsNullOrEmpty(east)) return west;
                if (string.IsNullOrEmpty(west)) return east;
                return east + " · " + west;
            }
            catch (System.Exception __safeEx) { Code.Core.Safe.Report("RealmMechanics", __safeEx); return ""; }
        }

        public static string GetLocalizedDivineName(Actor actor)
        {
            try
            {
                if (actor == null) return "";
                var data = ActorDataAccessor.GetData(actor);
                if (data == null || data.custom_data_string == null) return "";
                string east, west;
                data.custom_data_string.TryGetValue("divine_name", out east);
                data.custom_data_string.TryGetValue("divine_name_west", out west);
                bool en = Code.UI.UILocalization.IsEnglishUI;
                string preferred = en ? west : east;
                string fallback = en ? east : west;
                if (!string.IsNullOrEmpty(preferred)) return preferred;
                return fallback ?? "";
            }
            catch (System.Exception __safeEx) { Code.Core.Safe.Report("RealmMechanics", __safeEx); return ""; }
        }

        public static void GetStoredDivineNamePair(Actor actor, out string east, out string west)
        {
            east = west = "";
            try
            {
                if (actor == null) return;
                var data = ActorDataAccessor.GetData(actor);
                if (data == null || data.custom_data_string == null) return;
                data.custom_data_string.TryGetValue("divine_name", out east);
                data.custom_data_string.TryGetValue("divine_name_west", out west);
            }
            catch (System.Exception __safeEx) { Code.Core.Safe.Report("RealmMechanics", __safeEx); }
        }

        public static string GetBlessedByGod(Actor actor)
        {
            try
            {
                if (actor == null || !IsDivineBlessed(actor)) return "";
                var data = ActorDataAccessor.GetData(actor);
                if (data == null || data.custom_data_string == null) return "";
                string god;
                if (data.custom_data_string.TryGetValue("divine_blessed_by", out god)) return god ?? "";
                return "";
            }
            catch (System.Exception __safeEx) { Code.Core.Safe.Report("RealmMechanics", __safeEx); return ""; }
        }

        public static void CleanupDivineBlessings()
        {
            if (_divineBlessings.Count == 0) return;

            try
            {
                _divineBlessings.RemoveAll(record =>
                {
                    Actor blessed = SystemManagerExtensions.FindActorById(record.BlessedId);
                    return blessed == null || !blessed.isAlive();
                });
            }
            catch (Exception e)
            { Code.Core.Safe.Report("RealmMechanics", e); }
        }

    }
}
