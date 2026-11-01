// ============================================================
// 文件: UnitIdentity.cs
// 模组: 基因修炼 (GeneCultivation)
// 职责: v0.26.57 —— 单位跨存档稳定身份（UID）。
//
// 为什么需要：跨存档机制（圣所/回归池/神名占用）此前以"名字"为键。
//   名字会被 ± 称号、±境界后缀、其他模组改名、同名单位影响 → 身份不稳。
//   UID 与显示名完全解耦：存在 custom_data_string["ds_uid"]，跟随整档快照/存档一起走。
// ============================================================

using System;

namespace Code.Realm
{
    /// <summary>单位跨存档唯一标识（存 custom_data_string，不参与任何展示）</summary>
    public static class UnitIdentity
    {
        public const string KEY_UID = "ds_uid";

        /// <summary>读取 UID（没有返回空串，不生成）</summary>
        public static string GetUid(Actor actor)
        {
            try
            {
                if (actor == null) return "";
                var data = Code.Data.ActorDataAccessor.GetData(actor);
                if (data?.custom_data_string == null) return "";
                return data.custom_data_string.TryGetValue(KEY_UID, out string uid) && !string.IsNullOrEmpty(uid) ? uid : "";
            }
            catch (Exception) { return ""; }
        }

        /// <summary>确保 UID 存在（没有就生成一个并写入），返回 UID</summary>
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
            catch (Exception) { return ""; }
        }

        /// <summary>写入指定 UID（放置还原时用，恢复同一身份）</summary>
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
            catch (Exception) { }
        }
    }
}
