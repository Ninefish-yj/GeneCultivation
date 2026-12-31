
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
        public const string KeyTechnique = "ds_codex_technique";
        /// <summary>主超能觉醒时随机落定的品质（F..SSS/九律/主宰）；普通超能品质恒取条目自带 Quality，不写此键。</summary>
        public const string KeyQuality = "ds_codex_quality";
        /// <summary>单位持有这条超能的当前阶位（自进化原地 +1 后写回）；旧档缺此键时按条目初始阶位 Tier 迁移。</summary>
        public const string KeyTier = "ds_codex_tier";

        public static string GetId(Actor pActor)
        {
            if (pActor == null) return null;
            var data = ActorDataAccessor.GetData(pActor);
            if (data == null || data.custom_data_string == null) return null;
            string id;
            return data.custom_data_string.TryGetValue(KeyAbility, out id) && !string.IsNullOrEmpty(id) ? id : null;
        }

        public static AbilityCodexEntry Get(Actor pActor)
        {
            return AbilityCodexDb.Get(GetId(pActor));
        }

        public static string GetBaseId(Actor pActor)
        {
            return GetString(pActor, KeyBase);
        }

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

            string previous;
            data.custom_data_string.TryGetValue(KeyAbility, out previous);
            if (string.IsNullOrEmpty(pId))
            {
                data.custom_data_string.Remove(KeyAbility);
                data.custom_data_string.Remove(KeyTier);
                data.custom_data_string.Remove(KeyQuality);
            }
            else
            {
                if (!string.Equals(previous, pId, System.StringComparison.Ordinal))
                {
                    // 换成另一条超能：新条目从自身初始阶位起算，清掉旧阶位与旧主超能品质（自进化不会走这里，只原地升阶）。
                    data.custom_data_string.Remove(KeyTier);
                    data.custom_data_string.Remove(KeyQuality);
                }
                string existingBase;
                if (!data.custom_data_string.TryGetValue(KeyBase, out existingBase))
                    data.custom_data_string[KeyBase] = pId;
                data.custom_data_string[KeyAbility] = pId;
            }
            Version++;
        }

        public static void SetRaw(Actor pActor, string pKey, string pValue)
        {
            if (pActor == null || string.IsNullOrEmpty(pKey)) return;
            CultivationData.EnsureCustomDataInitialized(pActor);
            var data = ActorDataAccessor.GetData(pActor);
            if (data == null || data.custom_data_string == null) return;
            if (string.IsNullOrEmpty(pValue)) data.custom_data_string.Remove(pKey);
            else data.custom_data_string[pKey] = pValue;
        }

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
                Code.Core.Safe.Run("AbilityCodexIdentity", () => { now = World.world.map_stats.year; });
                data.custom_data_string[KeyAwakenYear] = now.ToString();
            }
        }

        public static bool IsEvolved(Actor pActor)
        {
            string origin = GetString(pActor, KeyOrigin);
            return origin == "evolved";
        }

        /// <summary>读取单位这条超能的当前阶位（自进化原地 +1）。旧档缺键/非法/越界时回落条目初始阶位并按品质封顶夹紧。</summary>
        public static int GetTier(Actor pActor)
        {
            AbilityCodexEntry entry = Get(pActor);
            if (entry == null) return 0;
            return AbilityQuality.CurrentTier(entry, GetQuality(pActor), GetTierRaw(pActor));
        }

        /// <summary>原始持久化阶位（未写/非法返回 0，表示旧档缺省）。</summary>
        public static int GetTierRaw(Actor pActor)
        {
            string raw = GetString(pActor, KeyTier);
            int value;
            return int.TryParse(raw, out value) && value > 0 ? value : 0;
        }

        /// <summary>写入单位当前阶位（由自进化流程原地 +1 使用，不换条目）。</summary>
        public static void SetTier(Actor pActor, int pTier)
        {
            if (pActor == null) return;
            SetRaw(pActor, KeyTier, pTier > 0 ? pTier.ToString() : null);
            Version++;
        }

        /// <summary>
        /// 旧档兼容迁移（幂等）：旧档只有 ds_codex_ability 时，按条目初始阶位补齐 ds_codex_tier 并落盘；返回迁移后的当前阶位。
        /// </summary>
        public static int EnsureTier(Actor pActor)
        {
            AbilityCodexEntry entry = Get(pActor);
            if (entry == null) return 0;
            int raw = GetTierRaw(pActor);
            int current = AbilityQuality.CurrentTier(entry, GetQuality(pActor), raw);
            if (raw != current) SetRaw(pActor, KeyTier, current.ToString());
            return current;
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

        /// <summary>读取单位持久化的超能品质（仅主超能会写入）；未写/非法返回 null。</summary>
        public static string GetQuality(Actor pActor)
        {
            return AbilityQuality.NormalizeGrade(GetString(pActor, KeyQuality));
        }

        /// <summary>写入单位超能品质（主超能觉醒随机结果）；非法/空值移除该键。</summary>
        public static void SetQuality(Actor pActor, string pGrade)
        {
            SetRaw(pActor, KeyQuality, AbilityQuality.NormalizeGrade(pGrade));
        }

        /// <summary>读取单位已绑技巧；读不到/无法解析/空白回落 <see cref="TechniqueId.None"/>。事实来源即本 key。</summary>
        public static TechniqueId GetTechnique(Actor pActor)
        {
            return TechniqueIds.Parse(GetString(pActor, KeyTechnique));
        }

        /// <summary>写入技巧；<see cref="TechniqueId.None"/> 时移除 key（未绑定）。</summary>
        public static void SetTechnique(Actor pActor, TechniqueId pTechnique)
        {
            SetRaw(pActor, KeyTechnique, TechniqueIds.ToIdString(pTechnique));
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
