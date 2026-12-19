
using System;

namespace Code.Realm
{
    public static class UnitIdentity
    {
        public const string KEY_UID = "ds_uid";

        public static string GetUid(Actor actor)
        {
            try
            {
                if (actor == null) return "";
                var data = Code.Data.ActorDataAccessor.GetData(actor);
                if (data?.custom_data_string == null) return "";
                return data.custom_data_string.TryGetValue(KEY_UID, out string uid) && !string.IsNullOrEmpty(uid) ? uid : "";
            }
            catch (System.Exception __safeEx) { Code.Core.Safe.Report("UnitIdentity", __safeEx); return ""; }
        }

        public static string EnsureUid(Actor actor)
        {
            try
            {
                if (actor == null) return "";
                string existing = GetUid(actor);
                if (!string.IsNullOrEmpty(existing)) return existing;

                Code.Data.CultivationData.EnsureCustomDataInitialized(actor);
                var data = Code.Data.ActorDataAccessor.GetData(actor);
                if (data?.custom_data_string == null) return "";

                string uid = Guid.NewGuid().ToString("N");
                data.custom_data_string[KEY_UID] = uid;
                return uid;
            }
            catch (System.Exception __safeEx) { Code.Core.Safe.Report("UnitIdentity", __safeEx); return ""; }
        }

        public static void SetUid(Actor actor, string uid)
        {
            if (string.IsNullOrEmpty(uid)) return;
            try
            {
                if (actor == null) return;
                Code.Data.CultivationData.EnsureCustomDataInitialized(actor);
                var data = Code.Data.ActorDataAccessor.GetData(actor);
                if (data?.custom_data_string == null) return;
                data.custom_data_string[KEY_UID] = uid;
            }
            catch (System.Exception __safeEx) { Code.Core.Safe.Report("UnitIdentity", __safeEx); }
        }
    }
}
