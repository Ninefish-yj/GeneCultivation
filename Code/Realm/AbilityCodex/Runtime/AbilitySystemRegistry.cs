// ============================================================
// 文件: AbilitySystemRegistry.cs
// 职责: 为 396 条图鉴各建一个子系统实例；独特条目可登记覆写工厂。
// ============================================================

using System;
using System.Collections.Generic;

namespace Code.Realm.AbilityCodex
{
    internal static class AbilitySystemRegistry
    {
        private static readonly Dictionary<string, AbilitySystem> Systems =
            new Dictionary<string, AbilitySystem>(396);
        private static readonly Dictionary<string, Func<AbilityCodexEntry, AbilitySystem>> Overrides =
            new Dictionary<string, Func<AbilityCodexEntry, AbilitySystem>>();

        static AbilitySystemRegistry()
        {
            IReadOnlyList<AbilityCodexEntry> all = AbilityCodexDb.All;
            for (int i = 0; i < all.Count; i++)
            {
                AbilityCodexEntry entry = all[i];
                if (entry == null || string.IsNullOrEmpty(entry.Id)) continue;
                Systems[entry.Id] = new AbilitySystem(entry);
            }
            UniqueAbilitySystems.Register();
        }

        internal static AbilitySystem Resolve(string pEntryId)
        {
            if (string.IsNullOrEmpty(pEntryId)) return null;
            AbilitySystem system;
            return Systems.TryGetValue(pEntryId, out system) ? system : null;
        }

        /// <summary>独特条目：登记 / 替换某条超能的子系统工厂（P4 批次接入时使用）。</summary>
        internal static void Override(string pEntryId, Func<AbilityCodexEntry, AbilitySystem> pFactory)
        {
            if (string.IsNullOrEmpty(pEntryId) || pFactory == null) return;
            AbilityCodexEntry entry = AbilityCodexDb.Get(pEntryId);
            if (entry == null) return;
            AbilitySystem system = pFactory(entry);
            if (system != null) Systems[pEntryId] = system;
        }

        internal static int Count { get { return Systems.Count; } }
    }
}
