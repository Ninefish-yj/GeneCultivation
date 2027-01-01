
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
        private const string K_SECT_ID = "ds_sect_id";
        private const string K_SECT_RANK = "ds_sect_rank";
        private const string K_SECT_CONTRIB = "ds_sect_contrib";
        private const string K_HERITAGE_GEN = "ds_heritage_gen";
        private const string K_MASTER_ID = "ds_master_id";
        private const string K_SECT_NAME = "ds_sect_name";
        private const string K_SECT_FOUNDED = "ds_sect_founded";
        private const string K_SECT_ANCESTOR = "ds_sect_ancestor";
        private const string K_SECT_BREAKS = "ds_sect_breaks";
        private const string K_SECT_BREAK_YEAR = "ds_sect_break_year";
        // 入会年份（用于年资评定）；组织库藏（记在首领 actor 身上，随存档持久化）
        private const string K_SECT_JOIN_YEAR = "ds_sect_join_year";
        private const string K_SECT_YEAR_SECONDS = "ds_sect_year_seconds";
        private const string K_SECT_TREASURY = "ds_sect_treasury";
        // 新组织系统：领袖持有的组织状态 JSON；成员持有的忠诚与小隊归属
        private const string K_ORG_STATE = "ds_sect_org_state";
        private const string K_SECT_LOYALTY = "ds_sect_loyalty";
        private const string K_SECT_SQUAD = "ds_sect_squad";

        public static string GetSectId(Actor actor)
        {
            if (actor == null) return "";
            var data = ActorDataAccessor.GetData(actor);
            if (data == null || data.custom_data_string == null) return "";
            data.custom_data_string.TryGetValue(K_SECT_ID, out string val);
            return val ?? "";
        }
        public static void SetSectId(Actor actor, string v)
        {
            if (actor == null || ActorDataAccessor.GetData(actor) == null) return;
            var d0 = ActorDataAccessor.GetData(actor);
            if (d0 == null) return;
            EnsureCustomDataInitialized(actor);
            d0.custom_data_string[K_SECT_ID] = v ?? "";
        }
        public static int GetSectRank(Actor actor)
        {
            if (actor == null) return 0;
            var d0 = ActorDataAccessor.GetData(actor);
            if (d0 == null) return 0;
            d0.custom_data_int.TryGetValue(K_SECT_RANK, out int val);
            return val;
        }
        public static void SetSectRank(Actor actor, int v)
        {
            if (actor == null || ActorDataAccessor.GetData(actor) == null) return;
            var d0 = ActorDataAccessor.GetData(actor);
            if (d0 == null) return;
            EnsureCustomDataInitialized(actor);
            d0.custom_data_int[K_SECT_RANK] = v;
        }
        public static float GetSectContribution(Actor actor)
        {
            if (actor == null) return 0f;
            var d0 = ActorDataAccessor.GetData(actor);
            if (d0 == null) return 0f;
            d0.custom_data_float.TryGetValue(K_SECT_CONTRIB, out float val);
            return val;
        }
        public static void SetSectContribution(Actor actor, float v)
        {
            if (actor == null || ActorDataAccessor.GetData(actor) == null) return;
            var d0 = ActorDataAccessor.GetData(actor);
            if (d0 == null) return;
            EnsureCustomDataInitialized(actor);
            d0.custom_data_float[K_SECT_CONTRIB] = v;
        }
        public static void AddSectContribution(Actor actor, float amount)
        {
            if (actor == null || ActorDataAccessor.GetData(actor) == null) return;
            SetSectContribution(actor, GetSectContribution(actor) + amount);
        }
        public static int GetHeritageGen(Actor actor)
        {
            if (actor == null) return 0;
            var d0 = ActorDataAccessor.GetData(actor);
            if (d0 == null) return 0;
            d0.custom_data_int.TryGetValue(K_HERITAGE_GEN, out int val);
            return val;
        }
        public static void SetHeritageGen(Actor actor, int v)
        {
            if (actor == null || ActorDataAccessor.GetData(actor) == null) return;
            var d0 = ActorDataAccessor.GetData(actor);
            if (d0 == null) return;
            EnsureCustomDataInitialized(actor);
            d0.custom_data_int[K_HERITAGE_GEN] = v;
        }

        public static void SetMasterId(Actor actor, string v)
        {
            if (actor == null || ActorDataAccessor.GetData(actor) == null) return;
            var d0 = ActorDataAccessor.GetData(actor);
            if (d0 == null) return;
            EnsureCustomDataInitialized(actor);
            d0.custom_data_string[K_MASTER_ID] = v ?? "";
        }

        public static string GetSectName(Actor actor)
        {
            if (actor == null) return null;
            var d0 = ActorDataAccessor.GetData(actor);
            if (d0 == null) return null;
            d0.custom_data_string.TryGetValue(K_SECT_NAME, out string val);
            return string.IsNullOrEmpty(val) ? null : val;
        }
        public static void SetSectName(Actor actor, string v)
        {
            if (actor == null || ActorDataAccessor.GetData(actor) == null) return;
            var d0 = ActorDataAccessor.GetData(actor);
            if (d0 == null) return;
            EnsureCustomDataInitialized(actor);
            d0.custom_data_string[K_SECT_NAME] = v ?? "";
        }
        internal static void MigrateSectYears(Actor actor)
        {
            var data = ActorDataAccessor.GetData(actor);
            data.get(K_SECT_YEAR_SECONDS, out int yearSeconds);
            if (yearSeconds == SectAnnualRules.WorldYearSeconds) return;
            if (yearSeconds != 0)
                throw new InvalidOperationException("组织成员年份单位不受支持 " + yearSeconds);

            // 旧存档的 0 可以是真实的入会年，因此必须区分缺少键与明确写入的 0。
            data.get(K_SECT_JOIN_YEAR, out int join, -1);
            data.get(K_SECT_FOUNDED, out int founding, -1);
            data.get(K_SECT_BREAK_YEAR, out int lastBreak, -1);
            if (join >= 0) SetSectJoinYear(actor, SectAnnualRules.LegacyYear(join));
            if (founding >= 0) SetSectFoundedYear(actor, SectAnnualRules.LegacyYear(founding));
            if (lastBreak > 0 || (lastBreak == 0 && GetSectBreaks(actor) > 0))
                SetSectBreakYear(actor, SectAnnualRules.LegacyYear(lastBreak));
            data.set(K_SECT_YEAR_SECONDS, SectAnnualRules.WorldYearSeconds);
        }

        internal static void SetMembershipYears(Actor actor, SectData sect, int joinedYear)
        {
            SetSectFoundedYear(actor, sect.FoundingYear);
            SetSectJoinYear(actor, joinedYear);
            SetSectBreakYear(actor, sect.BreakYear);
            ActorDataAccessor.GetData(actor).set(K_SECT_YEAR_SECONDS, SectAnnualRules.WorldYearSeconds);
        }

        public static int GetSectFoundedYear(Actor actor)
        {
            if (actor == null) return 0;
            var d0 = ActorDataAccessor.GetData(actor);
            if (d0 == null) return 0;
            d0.custom_data_int.TryGetValue(K_SECT_FOUNDED, out int val);
            return val;
        }
        public static void SetSectFoundedYear(Actor actor, int v)
        {
            if (actor == null || ActorDataAccessor.GetData(actor) == null) return;
            var d0 = ActorDataAccessor.GetData(actor);
            if (d0 == null) return;
            EnsureCustomDataInitialized(actor);
            d0.custom_data_int[K_SECT_FOUNDED] = v;
        }
        public static string GetSectAncestorName(Actor actor)
        {
            if (actor == null) return null;
            var d0 = ActorDataAccessor.GetData(actor);
            if (d0 == null) return null;
            d0.custom_data_string.TryGetValue(K_SECT_ANCESTOR, out string val);
            return string.IsNullOrEmpty(val) ? null : val;
        }
        public static void SetSectAncestorName(Actor actor, string v)
        {
            if (actor == null || ActorDataAccessor.GetData(actor) == null) return;
            var d0 = ActorDataAccessor.GetData(actor);
            if (d0 == null) return;
            EnsureCustomDataInitialized(actor);
            d0.custom_data_string[K_SECT_ANCESTOR] = v ?? "";
        }
        public static int GetSectBreaks(Actor actor)
        {
            if (actor == null) return 0;
            var d0 = ActorDataAccessor.GetData(actor);
            if (d0 == null) return 0;
            d0.custom_data_int.TryGetValue(K_SECT_BREAKS, out int val);
            return val;
        }
        public static void SetSectBreaks(Actor actor, int v)
        {
            if (actor == null || ActorDataAccessor.GetData(actor) == null) return;
            var d0 = ActorDataAccessor.GetData(actor);
            if (d0 == null) return;
            EnsureCustomDataInitialized(actor);
            d0.custom_data_int[K_SECT_BREAKS] = v;
        }
        public static int GetSectBreakYear(Actor actor)
        {
            if (actor == null) return 0;
            var d0 = ActorDataAccessor.GetData(actor);
            if (d0 == null) return 0;
            d0.custom_data_int.TryGetValue(K_SECT_BREAK_YEAR, out int val);
            return val;
        }
        public static void SetSectBreakYear(Actor actor, int v)
        {
            if (actor == null || ActorDataAccessor.GetData(actor) == null) return;
            var d0 = ActorDataAccessor.GetData(actor);
            if (d0 == null) return;
            EnsureCustomDataInitialized(actor);
            d0.custom_data_int[K_SECT_BREAK_YEAR] = v;
        }
        public static int GetSectJoinYear(Actor actor)
        {
            if (actor == null) return 0;
            var d0 = ActorDataAccessor.GetData(actor);
            if (d0 == null) return 0;
            d0.custom_data_int.TryGetValue(K_SECT_JOIN_YEAR, out int val);
            return val;
        }
        public static void SetSectJoinYear(Actor actor, int v)
        {
            if (actor == null || ActorDataAccessor.GetData(actor) == null) return;
            var d0 = ActorDataAccessor.GetData(actor);
            if (d0 == null) return;
            EnsureCustomDataInitialized(actor);
            d0.custom_data_int[K_SECT_JOIN_YEAR] = v;
        }
        public static float GetSectTreasury(Actor actor)
        {
            if (actor == null) return 0f;
            var d0 = ActorDataAccessor.GetData(actor);
            if (d0 == null) return 0f;
            d0.custom_data_float.TryGetValue(K_SECT_TREASURY, out float val);
            return val;
        }
        public static void SetSectTreasury(Actor actor, float v)
        {
            if (actor == null || ActorDataAccessor.GetData(actor) == null) return;
            var d0 = ActorDataAccessor.GetData(actor);
            if (d0 == null) return;
            EnsureCustomDataInitialized(actor);
            d0.custom_data_float[K_SECT_TREASURY] = Mathf.Max(0f, v);
        }
        public static void AddSectTreasury(Actor actor, float amount)
        {
            if (actor == null || ActorDataAccessor.GetData(actor) == null) return;
            SetSectTreasury(actor, GetSectTreasury(actor) + amount);
        }


        public static string GetOrgStateJson(Actor actor)
        {
            if (actor == null) return "";
            var d0 = ActorDataAccessor.GetData(actor);
            if (d0 == null || d0.custom_data_string == null) return "";
            d0.custom_data_string.TryGetValue(K_ORG_STATE, out string val);
            return val ?? "";
        }
        public static void SetOrgStateJson(Actor actor, string json)
        {
            if (actor == null || ActorDataAccessor.GetData(actor) == null) return;
            EnsureCustomDataInitialized(actor);
            ActorDataAccessor.GetData(actor).custom_data_string[K_ORG_STATE] = json ?? "";
        }
        public static float GetSectLoyalty(Actor actor)
        {
            if (actor == null) return SectOrgMigration.DefaultLoyalty;
            var d0 = ActorDataAccessor.GetData(actor);
            if (d0 == null) return SectOrgMigration.DefaultLoyalty;
            if (!d0.custom_data_float.TryGetValue(K_SECT_LOYALTY, out float val))
                return SectOrgMigration.DefaultLoyalty;
            return val;
        }
        public static void SetSectLoyalty(Actor actor, float v)
        {
            if (actor == null || ActorDataAccessor.GetData(actor) == null) return;
            EnsureCustomDataInitialized(actor);
            ActorDataAccessor.GetData(actor).custom_data_float[K_SECT_LOYALTY] = Mathf.Clamp(v, 0f, 100f);
        }
        public static int GetSectSquad(Actor actor)
        {
            if (actor == null) return 0;
            var d0 = ActorDataAccessor.GetData(actor);
            if (d0 == null) return 0;
            d0.custom_data_int.TryGetValue(K_SECT_SQUAD, out int val);
            return val;
        }
        public static void SetSectSquad(Actor actor, int v)
        {
            if (actor == null || ActorDataAccessor.GetData(actor) == null) return;
            EnsureCustomDataInitialized(actor);
            ActorDataAccessor.GetData(actor).custom_data_int[K_SECT_SQUAD] = v < 0 ? 0 : v;
        }
    }
}
