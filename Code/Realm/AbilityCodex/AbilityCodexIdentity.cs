// ============================================================
// 图鉴超能身份：单位当前持有的唯一超能（ds_codex_ability）。
// v0.50.0 起彻底取代旧的 ds_prototype 原型体系，不兼容旧存档。
// ============================================================

using Code.Data;

namespace Code.Realm.AbilityCodex
{
    public static class AbilityCodexIdentity
    {
        public const string KeyAbility = "ds_codex_ability";
        public const string KeyBase = "ds_codex_base";
        public const string KeyOrigin = "ds_codex_origin";
        public const string KeyEvolveCount = "ds_codex_evolve_count";
        public const string KeyAwakenYear = "ds_codex_awaken_year";

        /// <summary>当前超能 Id（sprite_XXX），无则 null。</summary>
        public static string GetId(Actor pActor)
        {
            if (pActor == null) return null;
            var data = ActorDataAccessor.GetData(pActor);
            if (data == null || data.custom_data_string == null) return null;
            string id;
            return data.custom_data_string.TryGetValue(KeyAbility, out id) && !string.IsNullOrEmpty(id) ? id : null;
        }

        /// <summary>当前超能条目，无则 null。</summary>
        public static AbilityCodexEntry Get(Actor pActor)
        {
            return AbilityCodexDb.Get(GetId(pActor));
        }

        /// <summary>觉醒初始超能 Id（三段名称的锚点）；缺失返回 null。</summary>
        public static string GetBaseId(Actor pActor)
        {
            return GetString(pActor, KeyBase);
        }

        /// <summary>已持有超能但缺少初始锚点时补写（旧存档兼容）。</summary>
        public static void EnsureBase(Actor pActor)
        {
            string cur = GetId(pActor);
            if (string.IsNullOrEmpty(cur)) return;
            CultivationData.EnsureCustomDataInitialized(pActor);
            var data = ActorDataAccessor.GetData(pActor);
            if (data == null || data.custom_data_string == null) return;
            string existingBase;
            if (!data.custom_data_string.TryGetValue(KeyBase, out existingBase))
                data.custom_data_string[KeyBase] = cur;
        }

        public static bool Has(Actor pActor)
        {
            return Get(pActor) != null;
        }

        public static void Set(Actor pActor, AbilityCodexEntry pEntry)
        {
            Set(pActor, pEntry == null ? null : pEntry.Id);
        }

        public static void Set(Actor pActor, string pId)
        {
            if (pActor == null) return;
            CultivationData.EnsureCustomDataInitialized(pActor);
            var data = ActorDataAccessor.GetData(pActor);
            if (data == null || data.custom_data_string == null) return;

            if (string.IsNullOrEmpty(pId))
            {
                data.custom_data_string.Remove(KeyAbility);
            }
            else
            {
                // 首次赋予时锚定觉醒初始超能，进化后仍可按其找回三段名称。
                string existingBase;
                if (!data.custom_data_string.TryGetValue(KeyBase, out existingBase))
                    data.custom_data_string[KeyBase] = pId;
                data.custom_data_string[KeyAbility] = pId;
            }
            Version++;
        }

        /// <summary>写入任意图鉴身份附加键（快照恢复用）。</summary>
        public static void SetRaw(Actor pActor, string pKey, string pValue)
        {
            if (pActor == null || string.IsNullOrEmpty(pKey)) return;
            CultivationData.EnsureCustomDataInitialized(pActor);
            var data = ActorDataAccessor.GetData(pActor);
            if (data == null || data.custom_data_string == null) return;
            if (string.IsNullOrEmpty(pValue)) data.custom_data_string.Remove(pKey);
            else data.custom_data_string[pKey] = pValue;
        }

        /// <summary>表现层缓存失效版本号；只增不减。</summary>
        public static int Version { get; private set; }

        public static void RecordOrigin(Actor pActor, bool pEvolved)
        {
            if (pActor == null) return;
            CultivationData.EnsureCustomDataInitialized(pActor);
            var data = ActorDataAccessor.GetData(pActor);
            if (data == null || data.custom_data_string == null) return;

            data.custom_data_string[KeyOrigin] = pEvolved ? "evolved" : "awakened";
            int count = GetEvolveCount(pActor) + (pEvolved ? 1 : 0);
            data.custom_data_string[KeyEvolveCount] = count.ToString();
            if (!data.custom_data_string.TryGetValue(KeyAwakenYear, out string year) || string.IsNullOrEmpty(year))
            {
                int now = 0;
                try { now = World.world.map_stats.year; } catch { }
                data.custom_data_string[KeyAwakenYear] = now.ToString();
            }
        }

        public static bool IsEvolved(Actor pActor)
        {
            string origin = GetString(pActor, KeyOrigin);
            return origin == "evolved";
        }

        public static int GetEvolveCount(Actor pActor)
        {
            string raw = GetString(pActor, KeyEvolveCount);
            int value;
            return int.TryParse(raw, out value) ? value : 0;
        }

        public static int GetAwakenYear(Actor pActor)
        {
            string raw = GetString(pActor, KeyAwakenYear);
            int value;
            return int.TryParse(raw, out value) ? value : 0;
        }

        private static string GetString(Actor pActor, string pKey)
        {
            if (pActor == null) return null;
            var data = ActorDataAccessor.GetData(pActor);
            if (data == null || data.custom_data_string == null) return null;
            string value;
            return data.custom_data_string.TryGetValue(pKey, out value) ? value : null;
        }
    }
}
