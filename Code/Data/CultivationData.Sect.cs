// ============================================================
// 文件: CultivationData.Sect.cs
// 职责: CultivationData 的 组织系统数据 部分（v0.48.0 机械拆分）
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
        // ============================================================
        //  组织系统数据
        // ============================================================
        private const string K_SECT_ID = "ds_sect_id";
        private const string K_SECT_RANK = "ds_sect_rank";
        private const string K_SECT_CONTRIB = "ds_sect_contrib";
        private const string K_HERITAGE_GEN = "ds_heritage_gen";
        private const string K_MASTER_ID = "ds_master_id";
        private const string K_SECT_NAME = "ds_sect_name";       // 组织名（随首领单位存档，纯随档不跨档）
        private const string K_SECT_FOUNDED = "ds_sect_founded"; // 组织创立年份
        private const string K_SECT_ANCESTOR = "ds_sect_ancestor"; // 组织创始人姓名
        private const string K_SECT_BREAKS = "ds_sect_breaks";       // 传承断裂次数
        private const string K_SECT_BREAK_YEAR = "ds_sect_break_year"; // 最近断裂年份（防重复计数）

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
        /// <summary>累加组织贡献（年度职位贡献 + 突破奖励）</summary>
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

        //  组织元数据（随首领单位存档  组织纯随档，绝不跨存档）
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

    }
}
